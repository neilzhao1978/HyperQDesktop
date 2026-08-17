using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using log4net;

namespace CommonUtils
{
	public class MAPI
	{
		private enum HowTo
		{
			MAPI_ORIG,
			MAPI_TO,
			MAPI_CC,
			MAPI_BCC
		}

		private static readonly ILog _log = LogManager.GetLogger(typeof(MAPI));

		private readonly string[] errors = new string[27]
		{
			"OK [0]", "User abort [1]", "General MAPI failure [2]", "MAPI login failure [3]", "Disk full [4]", "Insufficient memory [5]", "Access denied [6]", "-unknown- [7]", "Too many sessions [8]", "Too many files were specified [9]",
			"Too many recipients were specified [10]", "A specified attachment was not found [11]", "Attachment open failure [12]", "Attachment write failure [13]", "Unknown recipient [14]", "Bad recipient type [15]", "No messages [16]", "Invalid message [17]", "Text too large [18]", "Invalid session [19]",
			"Type not supported [20]", "A recipient was specified ambiguously [21]", "Message in use [22]", "Network failure [23]", "Invalid edit fields [24]", "Invalid recipients [25]", "Not supported [26]"
		};
		private List<MapiRecipDesc> m_recipients = new List<MapiRecipDesc>();
		private List<string> m_attachments = new List<string>();
		private int m_lastError;
		private const int MAPI_LOGON_UI = 1;
		private const int MAPI_DIALOG = 8;
		private const int maxAttachments = 20;

		public bool AddRecipientTo(string email)
		{
			return AddRecipient(email, HowTo.MAPI_TO);
		}

		public bool AddRecipientCC(string email)
		{
			return AddRecipient(email, HowTo.MAPI_TO);
		}

		public bool AddRecipientBCC(string email)
		{
			return AddRecipient(email, HowTo.MAPI_TO);
		}

		public void AddAttachment(string strAttachmentFileName)
		{
			m_attachments.Add(strAttachmentFileName);
		}

		public int SendMailPopup(string strSubject, string strBody)
		{
			return SendMail(strSubject, strBody, 9);
		}

		public int SendMailDirect(string strSubject, string strBody)
		{
			return SendMail(strSubject, strBody, 1);
		}

		[DllImport("MAPI32.DLL")]
		private static extern int MAPISendMail(IntPtr sess, IntPtr hwnd, MapiMessage message, int flg, int rsv);

		private int SendMail(string strSubject, string strBody, int how)
		{
			MapiMessage msg = new MapiMessage();
			msg.subject = strSubject;
			msg.noteText = strBody;
			msg.recips = GetRecipients(out msg.recipCount);
			msg.files = GetAttachments(out msg.fileCount);
			m_lastError = MAPISendMail(new IntPtr(0), new IntPtr(0), msg, how, 0);
			if (m_lastError > 1)
			{
				_log.Error("MAPISendMail failed! " + GetLastError());
			}
			Cleanup(ref msg);
			return m_lastError;
		}

		private bool AddRecipient(string email, HowTo howTo)
		{
			MapiRecipDesc recipient = new MapiRecipDesc();
			recipient.recipClass = (int)howTo;
			recipient.name = email;
			m_recipients.Add(recipient);
			return true;
		}

		private IntPtr GetRecipients(out int recipCount)
		{
			recipCount = 0;
			if (m_recipients.Count == 0)
			{
				return IntPtr.Zero;
			}
			int recipDescSize = Marshal.SizeOf(typeof(MapiRecipDesc));
			IntPtr recipientsPtr = Marshal.AllocHGlobal(m_recipients.Count * recipDescSize);
			int currentPtr = (int)recipientsPtr;
			foreach (MapiRecipDesc recipient in m_recipients)
			{
				Marshal.StructureToPtr((object)recipient, (IntPtr)currentPtr, fDeleteOld: false);
				currentPtr += recipDescSize;
			}
			recipCount = m_recipients.Count;
			return recipientsPtr;
		}

		private IntPtr GetAttachments(out int fileCount)
		{
			fileCount = 0;
			if (m_attachments == null)
			{
				return IntPtr.Zero;
			}
			if (m_attachments.Count <= 0 || m_attachments.Count > 20)
			{
				return IntPtr.Zero;
			}
			int fileDescSize = Marshal.SizeOf(typeof(MapiFileDesc));
			IntPtr attachmentsPtr = Marshal.AllocHGlobal(m_attachments.Count * fileDescSize);
			MapiFileDesc fileDesc = new MapiFileDesc();
			fileDesc.position = -1;
			int currentPtr = (int)attachmentsPtr;
			foreach (string attachment in m_attachments)
			{
				fileDesc.name = Path.GetFileName(attachment);
				fileDesc.path = attachment;
				Marshal.StructureToPtr((object)fileDesc, (IntPtr)currentPtr, fDeleteOld: false);
				currentPtr += fileDescSize;
			}
			fileCount = m_attachments.Count;
			return attachmentsPtr;
		}

		private void Cleanup(ref MapiMessage msg)
		{
			int structSize = Marshal.SizeOf(typeof(MapiRecipDesc));
			int currentPtr = 0;
			if (msg.recips != IntPtr.Zero)
			{
				currentPtr = (int)msg.recips;
				for (int i = 0; i < msg.recipCount; i++)
				{
					Marshal.DestroyStructure((IntPtr)currentPtr, typeof(MapiRecipDesc));
					currentPtr += structSize;
				}
				Marshal.FreeHGlobal(msg.recips);
			}
			if (msg.files != IntPtr.Zero)
			{
				structSize = Marshal.SizeOf(typeof(MapiFileDesc));
				currentPtr = (int)msg.files;
				for (int j = 0; j < msg.fileCount; j++)
				{
					Marshal.DestroyStructure((IntPtr)currentPtr, typeof(MapiFileDesc));
					currentPtr += structSize;
				}
				Marshal.FreeHGlobal(msg.files);
			}
			m_recipients.Clear();
			m_attachments.Clear();
			m_lastError = 0;
		}

		public string GetLastError()
		{
			if (m_lastError <= 26)
			{
				return errors[m_lastError];
			}
			return "MAPI error [" + m_lastError + "]";
		}
	}
}
