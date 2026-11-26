using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace HyperQAnalysisRest.UI.Dialogs
{
	// How a bsp.properties value is edited.
	internal enum PropertyKind
	{
		Text,
		Integer,
		Decimal,
		Switch,          // 1 / 0, a check box
		Choice,          // a fixed list of values
		Password,        // masked text
		ReadOnly,        // shown, not edited here (FILES_DIRECTORY: the launcher sets it)
		Folder,          // a folder path, typed or picked with 浏览…; relative to the exe folder
		EnsConnection,   // ENS_CONNECTION_STRING, edited as server / port / database / user / password
		Bound            // shown read-only, follows another key (BoundTo / BoundValue) and is written
		                 // with it: REPORT_TEMPLATE, the template of REPORT_FORMAT
	}

	// One bsp.properties key on a page of the settings dialog.
	internal sealed class PropertyField
	{
		public string Key;
		public string Caption;
		public string Page;
		public PropertyKind Kind;
		public string Unit;
		public string Hint;
		public double Min = double.MinValue;
		public double Max = double.MaxValue;
		// value → text shown, for Choice.
		public string[][] Choices;
		// Empty is allowed: the program then uses its own default (or, for an optional key, the
		// line is left out).
		public bool Optional;
		// Read only when the program starts (language, graph options, the database connection).
		public bool NeedsRestart;
		// Changes the lead results: the open test is analysed again.
		public bool Recalculate;
		// What the program uses while the key is missing from the file; shown then, and
		// written (with Comment above it) when the dialog is confirmed.
		public string Default = string.Empty;
		// The comment line(s) written above the key when it is added to the file.
		public string Comment;
		// False for a key the template leaves commented out: while missing it shows its
		// default, and is added to the file only when it is changed.
		public bool AddWhenMissing = true;
		// Bound: the key this one follows, and its value for a value of that key (null when that
		// value is unknown: the file's own value is kept).
		public string BoundTo;
		public Func<string, string> BoundValue;

		internal Control Editor;
		internal TextBox[] Parts;
		internal string Loaded;
		internal string Shown;
		internal bool Missing;
	}

	/// <summary>
	/// The pages of the settings dialog and the bsp.properties keys behind them. Every key in the
	/// file is shown: the dialog's own fields (added with AddRow), the described fields
	/// (PropertyField), and on the page 其他设置 any further key found in the file, as plain text
	/// with the comment above it as its hint. So a key added to the file later still appears,
	/// and the dialog and the file cannot drift apart again. Keys the dialog must not show
	/// (the licence, the login) are passed as hidden. The Stress and Rest analyzers carry the
	/// same file, apart from the namespace.
	/// </summary>
	internal sealed class PropertySettings
	{
		public const string OtherPage = "其他设置";
		private const int EditorWidth = 220;
		private const int WideEditorWidth = 300;

		private readonly string _propFile;
		private readonly Func<string, string> _read;
		private readonly Func<string, string, bool> _save;
		private readonly List<PropertyField> _fields;
		private readonly List<string> _pages = new List<string>();
		private readonly Dictionary<string, List<Control[]>> _rows = new Dictionary<string, List<Control[]>>();
		private Font _font;

		public PropertySettings(string propFile, Func<string, string> read, Func<string, string, bool> save, IEnumerable<PropertyField> fields)
		{
			_propFile = propFile;
			_read = read;
			_save = save;
			_fields = fields.ToList();
		}

		/// <summary>One of the dialog's own fields, on <paramref name="page"/> before the described ones.</summary>
		public void AddRow(string page, Control caption, Control editor, Control unit)
		{
			Rows(page).Add(new Control[] { caption, editor, unit, null });
		}

		/// <summary>
		/// Adds a text field for every key in the file that is neither one of the dialog's own
		/// (<paramref name="handled"/>), nor described, nor hidden.
		/// </summary>
		public void AddUnknownKeys(IEnumerable<string> handled, IEnumerable<string> hidden)
		{
			HashSet<string> known = new HashSet<string>(handled.Concat(hidden).Concat(_fields.Select(f => f.Key)), StringComparer.OrdinalIgnoreCase);
			foreach (KeyValuePair<string, string> entry in FileKeys(_propFile))
			{
				if (known.Add(entry.Key))
				{
					_fields.Add(new PropertyField
					{
						Key = entry.Key, Caption = entry.Key, Page = OtherPage, Kind = PropertyKind.Text,
						Hint = entry.Value, Optional = true, NeedsRestart = true
					});
				}
			}
		}

		// The keys of the file in order, each with the comment lines just above it.
		private static IEnumerable<KeyValuePair<string, string>> FileKeys(string propFile)
		{
			List<KeyValuePair<string, string>> keys = new List<KeyValuePair<string, string>>();
			if (!File.Exists(propFile))
			{
				return keys;
			}
			List<string> comment = new List<string>();
			foreach (string raw in File.ReadAllLines(propFile))
			{
				string line = raw.Trim();
				if (line.Length == 0)
				{
					comment.Clear();
				}
				else if (line.StartsWith("#"))
				{
					string text = line.TrimStart('#').Trim();
					// A commented-out key ("#USER_DB_PATH ...") is not a description.
					if (!Regex.IsMatch(text, "^[A-Z][A-Z0-9_]+(\\s|$)"))
					{
						comment.Add(text);
					}
				}
				else
				{
					int end = line.IndexOfAny(new[] { ' ', '\t' });
					keys.Add(new KeyValuePair<string, string>(end < 0 ? line : line.Substring(0, end), string.Join(" ", comment)));
					comment.Clear();
				}
			}
			return keys;
		}

		/// <summary>The tabs, one per page in the order pages were first used; call after DialogLayout set the font.</summary>
		public TabControl BuildTabs(Font font)
		{
			_font = font;
			foreach (PropertyField field in _fields)
			{
				CreateEditor(field);
			}
			BindFields();
			TabControl tabs = new TabControl { Name = "settingsTabs", Margin = new Padding(0, 0, 0, 4) };
			Size largest = Size.Empty;
			foreach (string page in _pages)
			{
				TableLayoutPanel grid = BuildGrid(page);
				TabPage tab = new TabPage(page) { UseVisualStyleBackColor = true, Padding = new Padding(12, 10, 12, 6) };
				tab.Controls.Add(grid);
				tabs.TabPages.Add(tab);
				Size preferred = grid.GetPreferredSize(Size.Empty);
				largest = new Size(Math.Max(largest.Width, preferred.Width), Math.Max(largest.Height, preferred.Height));
			}
			// The tab strip and the page padding around the largest page.
			tabs.Size = new Size(Math.Max(largest.Width + 40, 480), largest.Height + 60);
			return tabs;
		}

		// A Bound field shows what its key's value gives, and changes with it.
		private void BindFields()
		{
			foreach (PropertyField field in _fields.Where(f => f.Kind == PropertyKind.Bound))
			{
				PropertyField source = Source(field);
				Control editor = source?.Editor;
				if (editor is ComboBox combo)
				{
					combo.SelectedIndexChanged += (s, e) => ShowBound(field);
				}
				else if (editor != null)
				{
					editor.TextChanged += (s, e) => ShowBound(field);
				}
			}
		}

		private PropertyField Source(PropertyField bound)
		{
			return _fields.FirstOrDefault(f => f != bound && f.Key.Equals(bound.BoundTo, StringComparison.OrdinalIgnoreCase));
		}

		// The value of a Bound field for its key's current value; the file's value (or the default)
		// when that value gives none.
		private string BoundText(PropertyField field)
		{
			PropertyField source = Source(field);
			string value = (source != null && field.BoundValue != null) ? field.BoundValue(Current(source)) : null;
			if (value != null)
			{
				return value;
			}
			return (field.Loaded ?? string.Empty).Length > 0 ? field.Loaded : field.Default;
		}

		private void ShowBound(PropertyField field)
		{
			if (field.Editor != null)
			{
				field.Editor.Text = BoundText(field);
			}
		}

		private List<Control[]> Rows(string page)
		{
			if (!_rows.TryGetValue(page, out List<Control[]> rows))
			{
				rows = new List<Control[]>();
				_rows[page] = rows;
				_pages.Add(page);
			}
			return rows;
		}

		private void CreateEditor(PropertyField field)
		{
			List<Control[]> rows = Rows(field.Page);
			Control unit = (field.Unit != null) ? new Label { Text = field.Unit, AutoSize = true } : null;
			switch (field.Kind)
			{
			case PropertyKind.Switch:
				field.Editor = new CheckBox { Text = "启用", AutoSize = true };
				break;
			case PropertyKind.Choice:
				{
					ComboBox combo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = EditorWidth };
					foreach (string[] choice in field.Choices)
					{
						combo.Items.Add(choice[1]);
					}
					field.Editor = combo;
					break;
				}
			case PropertyKind.EnsConnection:
				{
					string[] captions = { field.Caption, "端口", "数据库名", "用户名", "密码" };
					field.Parts = new TextBox[captions.Length];
					for (int i = 0; i < captions.Length; i++)
					{
						field.Parts[i] = new TextBox { Width = (i == 1) ? 80 : EditorWidth, UseSystemPasswordChar = i == 4 };
						rows.Add(new Control[] { Caption(captions[i]), field.Parts[i], null, null });
					}
					if (field.Hint != null)
					{
						rows.Add(new Control[] { null, HintLabel(field.Hint), null, null });
					}
					return;
				}
			default:
				{
					bool wide = field.Kind == PropertyKind.Text || field.Kind == PropertyKind.ReadOnly || field.Kind == PropertyKind.Folder || field.Kind == PropertyKind.Bound;
					TextBox box = new TextBox
					{
						Width = wide ? WideEditorWidth : 100,
						ReadOnly = field.Kind == PropertyKind.ReadOnly || field.Kind == PropertyKind.Bound,
						UseSystemPasswordChar = field.Kind == PropertyKind.Password
					};
					field.Editor = box;
					if (field.Kind == PropertyKind.Folder)
					{
						// 浏览… sits where a unit would; the box stays editable (or can be cleared).
						Button browse = new Button { Text = "浏览…", AutoSize = true, UseVisualStyleBackColor = true };
						browse.Click += (s, e) => BrowseFolder(box, field.Caption);
						unit = browse;
					}
					break;
				}
			}
			rows.Add(new Control[] { Caption(field.Caption), field.Editor, unit, null });
			if (!string.IsNullOrEmpty(field.Hint))
			{
				rows.Add(new Control[] { null, HintLabel(field.Hint), null, null });
			}
		}

		// The folder picker of a Folder field. It opens at the folder the box names (a relative
		// path counts from the exe folder, as the program reads it), else at the exe folder, and
		// puts the chosen folder's full path into the box.
		private static void BrowseFolder(TextBox box, string caption)
		{
			using (FolderBrowserDialog dialog = new FolderBrowserDialog
			{
				Description = "选择" + caption.TrimEnd(':', '：'),
				ShowNewFolderButton = true
			})
			{
				string start = Application.StartupPath;
				try
				{
					string typed = box.Text.Trim();
					if (typed.Length > 0)
					{
						string full = Path.GetFullPath(Path.Combine(Application.StartupPath, typed));
						if (Directory.Exists(full))
						{
							start = full;
						}
					}
				}
				catch (Exception)
				{
					// A path that cannot be parsed: start at the exe folder.
				}
				dialog.SelectedPath = start;
				if (dialog.ShowDialog(box.FindForm()) == DialogResult.OK && dialog.SelectedPath.Length > 0)
				{
					box.Text = dialog.SelectedPath;
				}
			}
		}

		private Label Caption(string text)
		{
			string trimmed = text.TrimEnd(':', '：');
			return new Label { Text = trimmed + (trimmed.Any(c => c >= '⺀') ? "：" : ":"), AutoSize = true };
		}

		private static Label HintLabel(string text)
		{
			return new Label
			{
				Text = text, AutoSize = true, ForeColor = SystemColors.GrayText,
				MaximumSize = new Size(WideEditorWidth + 60, 0)
			};
		}

		// Captions in one column, the editors in the next with their unit right after them;
		// a hint sits under its field in the editor column.
		private TableLayoutPanel BuildGrid(string page)
		{
			TableLayoutPanel grid = new TableLayoutPanel
			{
				ColumnCount = 2, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
				Location = new Point(12, 10), Margin = Padding.Empty, Padding = Padding.Empty,
				BackColor = Color.Transparent
			};
			grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
			grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
			foreach (Control[] row in _rows[page])
			{
				int index = grid.RowCount++;
				grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
				Control caption = row[0], editor = row[1], unit = row[2];
				if (caption != null)
				{
					Plain(caption);
					caption.ForeColor = SystemColors.ControlText;
					caption.Anchor = AnchorStyles.Left;
					caption.Margin = new Padding(0, 4, 16, 4);
					grid.Controls.Add(caption, 0, index);
				}
				Plain(editor);
				editor.Anchor = AnchorStyles.Left;
				bool hint = caption == null && editor is Label;
				editor.Margin = hint ? new Padding(0, 0, 0, 6) : new Padding(0, 4, 0, 4);
				if (hint)
				{
					editor.ForeColor = SystemColors.GrayText;
				}
				if (unit == null)
				{
					grid.Controls.Add(editor, 1, index);
					continue;
				}
				Plain(unit);
				if (!(unit is Button))
				{
					unit.ForeColor = SystemColors.GrayText;
				}
				unit.Anchor = AnchorStyles.Left;
				unit.Margin = new Padding(8, 0, 0, 0);
				FlowLayoutPanel withUnit = new FlowLayoutPanel
				{
					AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false,
					Anchor = AnchorStyles.Left, Margin = editor.Margin, Padding = Padding.Empty,
					BackColor = Color.Transparent
				};
				editor.Margin = Padding.Empty;
				withUnit.Controls.Add(editor);
				withUnit.Controls.Add(unit);
				grid.Controls.Add(withUnit, 1, index);
			}
			return grid;
		}

		// The dialog's font, whatever font the designer gave the control.
		private void Plain(Control control)
		{
			control.Font = _font;
			if (control is Label label)
			{
				label.BackColor = Color.Transparent;
			}
		}

		/// <summary>The values in the file into the editors.</summary>
		public void Load()
		{
			HashSet<string> inFile = new HashSet<string>(FileKeys(_propFile).Select(k => k.Key), StringComparer.OrdinalIgnoreCase);
			foreach (PropertyField field in _fields)
			{
				field.Missing = !inFile.Contains(field.Key);
				field.Loaded = (_read(field.Key) ?? string.Empty).Trim();
				// A key the file lacks (a file from before the key existed) shows the value the
				// program uses meanwhile.
				Show(field, (field.Missing && field.Loaded.Length == 0) ? field.Default : field.Loaded);
				// What the editor shows for it: only a value that differs from this is written,
				// so a reordered connection string is not rewritten.
				field.Shown = Current(field);
			}
			// A Bound field shows what its key gives, which can differ from the file (an older
			// file, a hand edit); measured against the file's value, 确定 then puts it right.
			foreach (PropertyField field in _fields.Where(f => f.Kind == PropertyKind.Bound))
			{
				ShowBound(field);
				field.Shown = field.Missing ? string.Empty : field.Loaded;
			}
		}

		/// <summary>The described keys the file lacks although they have a value to write.</summary>
		public IEnumerable<string> MissingKeys()
		{
			return _fields.Where(f => f.Missing && f.AddWhenMissing && f.Kind != PropertyKind.ReadOnly && Current(f).Length > 0).Select(f => f.Key);
		}

		private void Show(PropertyField field, string value)
		{
			switch (field.Kind)
			{
			case PropertyKind.Switch:
				((CheckBox)field.Editor).Checked = value == "1" || value.Equals("true", StringComparison.OrdinalIgnoreCase);
				break;
			case PropertyKind.Choice:
				{
					ComboBox combo = (ComboBox)field.Editor;
					int index = Array.FindIndex(field.Choices, c => c[0].Equals(value, StringComparison.OrdinalIgnoreCase));
					if (index < 0 && value.Length > 0)
					{
						// A value the list does not know is kept as it is.
						field.Choices = field.Choices.Concat(new[] { new[] { value, value } }).ToArray();
						combo.Items.Add(value);
						index = field.Choices.Length - 1;
					}
					combo.SelectedIndex = index;
					break;
				}
			case PropertyKind.Bound:
				ShowBound(field);
				break;
			case PropertyKind.EnsConnection:
				{
					Dictionary<string, string> parts = ParseConnection(value);
					field.Parts[0].Text = Part(parts, "Host", "Server");
					field.Parts[1].Text = Part(parts, "Port");
					field.Parts[2].Text = Part(parts, "Database");
					field.Parts[3].Text = Part(parts, "Username", "User Id", "User Name", "UserId");
					field.Parts[4].Text = Part(parts, "Password");
					break;
				}
			default:
				field.Editor.Text = value;
				break;
			}
		}

		/// <summary>Restores every described field to <paramref name="defaults"/> (key → value) where one is given.</summary>
		public void ShowDefaults(IDictionary<string, string> defaults)
		{
			foreach (PropertyField field in _fields)
			{
				if (defaults.TryGetValue(field.Key, out string value))
				{
					Show(field, value);
				}
			}
		}

		// The value an editor holds, as it would be written.
		private string Current(PropertyField field)
		{
			switch (field.Kind)
			{
			case PropertyKind.Switch:
				return ((CheckBox)field.Editor).Checked ? "1" : "0";
			case PropertyKind.Choice:
				{
					int index = ((ComboBox)field.Editor).SelectedIndex;
					return (index < 0) ? field.Loaded : field.Choices[index][0];
				}
			case PropertyKind.EnsConnection:
				return BuildConnection(field);
			default:
				return field.Editor.Text.Trim();
			}
		}

		/// <summary>False, with the message and the field to fix, when a value is not acceptable.</summary>
		public bool Validate(out string message, out Control focus)
		{
			foreach (PropertyField field in _fields)
			{
				string value = Current(field);
				focus = field.Editor ?? field.Parts?[0];
				string caption = field.Caption.TrimEnd(':', '：');
				if (field.Kind == PropertyKind.Integer || field.Kind == PropertyKind.Decimal)
				{
					if (value.Length == 0)
					{
						if (field.Optional)
						{
							continue;
						}
						message = caption + "不能为空";
						return false;
					}
					bool parsed = (field.Kind == PropertyKind.Integer)
						? int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int _)
						: double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out double _);
					double number = parsed ? double.Parse(value, CultureInfo.InvariantCulture) : 0;
					if (!parsed || number < field.Min || number > field.Max)
					{
						message = caption + "必须是 " + field.Min.ToString(CultureInfo.InvariantCulture) + " 到 " + field.Max.ToString(CultureInfo.InvariantCulture) + " 之间的" + ((field.Kind == PropertyKind.Integer) ? "整数" : "数值");
						return false;
					}
				}
				else if (field.Kind == PropertyKind.EnsConnection)
				{
					string port = field.Parts[1].Text.Trim();
					if (port.Length > 0 && (!int.TryParse(port, out int portNumber) || portNumber < 1 || portNumber > 65535))
					{
						message = "数据库端口必须是 1 到 65535 之间的整数";
						focus = field.Parts[1];
						return false;
					}
				}
				else if (!field.Optional && field.Kind != PropertyKind.ReadOnly && field.Kind != PropertyKind.Bound && field.Kind != PropertyKind.Switch && value.Length == 0)
				{
					message = caption + "不能为空";
					return false;
				}
			}
			message = null;
			focus = null;
			return true;
		}

		/// <summary>
		/// The number a described field's editor holds, as Validate reads it; false when the key
		/// is not described or its editor holds no number.
		/// </summary>
		public bool TryNumber(string key, out double value, out Control editor)
		{
			PropertyField field = _fields.FirstOrDefault(f => string.Equals(f.Key, key, StringComparison.OrdinalIgnoreCase));
			editor = field?.Editor;
			value = 0;
			return field != null && field.Editor != null && double.TryParse(Current(field), NumberStyles.Float, CultureInfo.InvariantCulture, out value);
		}

		/// <summary>What saving changed.</summary>
		public sealed class SaveResult
		{
			public bool Changed;
			public bool NeedsRestart;
			public bool Recalculate;
			public List<string> Failed = new List<string>();
			// Keys the file lacked and now has.
			public List<string> Added = new List<string>();
		}

		// Adds "# comment" and "KEY value" at the end of the file, in its own line ending and
		// without a byte order mark, as the runtime template is written.
		private bool AppendKey(PropertyField field, string value)
		{
			try
			{
				string text = File.Exists(_propFile) ? File.ReadAllText(_propFile) : string.Empty;
				string newline = text.Contains("\r\n") ? "\r\n" : "\n";
				StringBuilder builder = new StringBuilder();
				if (text.Length > 0 && !text.EndsWith("\n"))
				{
					builder.Append(newline);
				}
				if (!string.IsNullOrEmpty(field.Comment))
				{
					foreach (string line in field.Comment.Split('\n'))
					{
						builder.Append("# ").Append(line.Trim()).Append(newline);
					}
				}
				builder.Append(field.Key).Append(' ').Append(value).Append(newline);
				File.AppendAllText(_propFile, builder.ToString(), new UTF8Encoding(false));
				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}

		/// <summary>Writes every changed value into the file (comments and other lines stay).</summary>
		public SaveResult Save()
		{
			SaveResult result = new SaveResult();
			foreach (PropertyField field in _fields)
			{
				if (field.Kind == PropertyKind.ReadOnly)
				{
					continue;
				}
				string value = Current(field);
				if (field.Missing && value.Length > 0 && (field.AddWhenMissing || value != field.Shown))
				{
					// The file gets the key back, with its explanation, so it lists what the
					// dialog shows.
					if (!AppendKey(field, value))
					{
						result.Failed.Add(field.Key);
						continue;
					}
					field.Missing = false;
					result.Added.Add(field.Key);
					result.Changed = true;
					if (value == field.Shown)
					{
						field.Loaded = value;
						continue;
					}
				}
				else if (value == field.Shown)
				{
					continue;
				}
				else if (!_save(field.Key, value))
				{
					result.Failed.Add(field.Key);
					continue;
				}
				field.Loaded = value;
				field.Shown = value;
				result.Changed = true;
				result.NeedsRestart |= field.NeedsRestart;
				result.Recalculate |= field.Recalculate;
			}
			return result;
		}

		// "Host=a;Port=5432;..." → name → value, names compared without case.
		private static Dictionary<string, string> ParseConnection(string value)
		{
			Dictionary<string, string> parts = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			foreach (string piece in value.Split(';'))
			{
				int equals = piece.IndexOf('=');
				if (equals > 0)
				{
					parts[piece.Substring(0, equals).Trim()] = piece.Substring(equals + 1).Trim();
				}
			}
			return parts;
		}

		private static string Part(Dictionary<string, string> parts, params string[] names)
		{
			foreach (string name in names)
			{
				if (parts.TryGetValue(name, out string value))
				{
					return value;
				}
			}
			return string.Empty;
		}

		// The connection string with the five values from the boxes; any further setting the
		// line had (a timeout, SSL) is kept. An empty server means no connection: empty value.
		private static string BuildConnection(PropertyField field)
		{
			string host = field.Parts[0].Text.Trim();
			if (host.Length == 0)
			{
				return string.Empty;
			}
			Dictionary<string, string> parts = ParseConnection(field.Loaded ?? string.Empty);
			foreach (string alias in new[] { "Server", "User Id", "User Name", "UserId" })
			{
				parts.Remove(alias);
			}
			StringBuilder builder = new StringBuilder();
			Append(builder, "Host", host);
			Append(builder, "Port", field.Parts[1].Text.Trim());
			Append(builder, "Database", field.Parts[2].Text.Trim());
			Append(builder, "Username", field.Parts[3].Text.Trim());
			Append(builder, "Password", field.Parts[4].Text);
			foreach (KeyValuePair<string, string> part in parts)
			{
				if (!new[] { "Host", "Port", "Database", "Username", "Password" }.Contains(part.Key, StringComparer.OrdinalIgnoreCase))
				{
					Append(builder, part.Key, part.Value);
				}
			}
			return builder.ToString();
		}

		private static void Append(StringBuilder builder, string name, string value)
		{
			if (value.Length == 0)
			{
				return;
			}
			if (builder.Length > 0)
			{
				builder.Append(';');
			}
			builder.Append(name).Append('=').Append(value);
		}
	}
}
