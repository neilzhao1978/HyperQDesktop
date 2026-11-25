using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using log4net;
using Microsoft.Win32;

namespace License
{
	/// <summary>
	/// The recordings whose analysis has already been paid for, so that analysing one again
	/// (重分析, a deleted or lost _bsp, a batch re-run, the analyzer's own re-analysis) costs no
	/// licence test. A recording is charged once per ledger:
	///   "Stress" / "Rest" = the analyzers' registry soft licence, "Launcher" = the launcher's points.
	///
	/// Protection against using this to analyse other recordings for free:
	/// - A recording is known by a SHA-256 of its whole content (the XML plus its .ful / .dat), not by
	///   its name or its _bsp: renaming a file keeps it, and any other recording, or the same one with
	///   one byte changed, is a new recording and is charged. A copied or forged _bsp proves nothing.
	/// - Each entry is a registry value (HKCU, beside the test counter) whose data is an HMAC-SHA256 of
	///   the ledger and the fingerprint, keyed by a secret in this assembly and the machine's network
	///   key (the one the licence machine id is built from). An entry typed in by hand, copied from
	///   another PC, or moved to another ledger does not verify and is ignored (logged), so that
	///   recording is charged as usual.
	/// The Stress and Rest licence projects carry the same file.
	/// </summary>
	public static class AnalyzedRecordings
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(AnalyzedRecordings));

		public const string StressLedger = "Stress";
		public const string RestLedger = "Rest";
		public const string LauncherLedger = "Launcher";

		private const string LedgerSubKey = "Recordings";
		private const string LauncherPath = "Software\\BSP\\HyperQ Launcher";
		private const string SignatureVersion = "v1";

		// Mixed with the machine's network key; never written anywhere. (The packaged License.dll is
		// protected with ConfuserEx's constant encryption when built with -Obfuscate.)
		private static readonly byte[] Secret = Encoding.UTF8.GetBytes("HyperQ|charged-recording|7f3c91e2-5b6d-4a08-b4e1-29d6c0a8f513");

		private static readonly object _lock = new object();
		private static byte[] _key;

		public static string LedgerOf(ProductType productType)
		{
			return productType == ProductType.Stress ? StressLedger : RestLedger;
		}

		/// <summary>
		/// SHA-256 over the whole recording: the metadata file, the data file when it is another file,
		/// and a .ful / .dat with the metadata file's name beside it. Each part is prefixed with its
		/// length, so parts cannot be shifted from one file to the other. Null when the files cannot be read.
		/// </summary>
		public static string Fingerprint(string metaFile, string dataFile)
		{
			try
			{
				List<string> parts = new List<string>();
				AddPart(parts, metaFile);
				AddPart(parts, dataFile);
				if (!string.IsNullOrEmpty(metaFile))
				{
					AddPart(parts, Path.ChangeExtension(metaFile, ".ful"));
					AddPart(parts, Path.ChangeExtension(metaFile, ".dat"));
				}
				if (parts.Count == 0)
				{
					return null;
				}
				using (SHA256 sha = SHA256.Create())
				{
					byte[] buffer = new byte[1 << 20];
					foreach (string part in parts)
					{
						using (FileStream stream = new FileStream(part, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
						{
							byte[] length = BitConverter.GetBytes(stream.Length);
							sha.TransformBlock(length, 0, length.Length, null, 0);
							int read;
							while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
							{
								sha.TransformBlock(buffer, 0, read, null, 0);
							}
						}
					}
					sha.TransformFinalBlock(new byte[0], 0, 0);
					return ToHex(sha.Hash);
				}
			}
			catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is NotSupportedException)
			{
				_log.Warn("Cannot fingerprint recording " + metaFile + ": " + ex.Message);
				return null;
			}
		}

		private static void AddPart(List<string> parts, string file)
		{
			if (string.IsNullOrEmpty(file) || !File.Exists(file))
			{
				return;
			}
			string full = Path.GetFullPath(file);
			foreach (string part in parts)
			{
				if (string.Equals(part, full, StringComparison.OrdinalIgnoreCase))
				{
					return;
				}
			}
			parts.Add(full);
		}

		/// <summary>True when this recording has been charged in this ledger on this machine.</summary>
		public static bool IsCharged(string ledger, string fingerprint)
		{
			if (string.IsNullOrEmpty(fingerprint))
			{
				return false;
			}
			try
			{
				lock (_lock)
				{
					using (RegistryKey key = Registry.CurrentUser.OpenSubKey(PathOf(ledger)))
					{
						string stored = key?.GetValue(fingerprint) as string;
						if (stored == null)
						{
							return false;
						}
						if (FixedTimeEquals(stored, Sign(ledger, fingerprint)))
						{
							return true;
						}
						_log.Warn("Ignored a charged-recording entry that does not verify (" + ledger + ", " + fingerprint.Substring(0, Math.Min(12, fingerprint.Length)) + "...)");
						return false;
					}
				}
			}
			catch (Exception ex)
			{
				_log.Warn("Cannot read the charged recordings of " + ledger + ": " + ex.Message);
				return false;
			}
		}

		/// <summary>Records that this recording has been charged. A failure is logged; the charge stands.</summary>
		public static void RecordCharge(string ledger, string fingerprint)
		{
			if (string.IsNullOrEmpty(fingerprint))
			{
				return;
			}
			try
			{
				lock (_lock)
				{
					using (RegistryKey key = Registry.CurrentUser.CreateSubKey(PathOf(ledger)))
					{
						key.SetValue(fingerprint, Sign(ledger, fingerprint), RegistryValueKind.String);
					}
				}
			}
			catch (Exception ex)
			{
				_log.Error("Cannot record the charged recording in " + ledger + ": " + ex.Message);
			}
		}

		private static string PathOf(string ledger)
		{
			string root;
			switch (ledger)
			{
			case StressLedger:
				root = RegistryHelper.Keys.GetTestCounterPath(ProductType.Stress);
				break;
			case RestLedger:
				root = RegistryHelper.Keys.GetTestCounterPath(ProductType.Rest);
				break;
			case LauncherLedger:
				root = LauncherPath;
				break;
			default:
				throw new ArgumentException("Unknown ledger " + ledger);
			}
			return root + "\\" + LedgerSubKey;
		}

		private static string Sign(string ledger, string fingerprint)
		{
			using (HMACSHA256 hmac = new HMACSHA256(Key()))
			{
				return ToHex(hmac.ComputeHash(Encoding.UTF8.GetBytes(SignatureVersion + "|" + ledger + "|" + fingerprint.ToUpperInvariant())));
			}
		}

		private static byte[] Key()
		{
			if (_key == null)
			{
				string machine = MachineId.GetNetworkKey() ?? "";
				using (SHA256 sha = SHA256.Create())
				{
					byte[] machineBytes = Encoding.UTF8.GetBytes(machine);
					byte[] material = new byte[Secret.Length + machineBytes.Length];
					Buffer.BlockCopy(Secret, 0, material, 0, Secret.Length);
					Buffer.BlockCopy(machineBytes, 0, material, Secret.Length, machineBytes.Length);
					_key = sha.ComputeHash(material);
				}
			}
			return _key;
		}

		private static bool FixedTimeEquals(string a, string b)
		{
			if (a.Length != b.Length)
			{
				return false;
			}
			int diff = 0;
			for (int i = 0; i < a.Length; i++)
			{
				diff |= char.ToUpperInvariant(a[i]) ^ char.ToUpperInvariant(b[i]);
			}
			return diff == 0;
		}

		private static string ToHex(byte[] bytes)
		{
			StringBuilder builder = new StringBuilder(bytes.Length * 2);
			foreach (byte b in bytes)
			{
				builder.Append(b.ToString("X2"));
			}
			return builder.ToString();
		}
	}
}
