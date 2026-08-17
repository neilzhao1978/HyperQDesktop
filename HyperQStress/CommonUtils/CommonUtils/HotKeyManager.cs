using System;
using System.Collections;
using System.Windows.Forms;

namespace CommonUtils
{
	public class HotKeyManager : NativeWindow, IDisposable
	{
		private struct HotKeyRegister
		{
			public readonly Form Form;
			public readonly int VirtualKey;
			public readonly int KeyMod;
			public readonly EventHandler EventHandler;
			public readonly int ID;

			public HotKeyRegister(int id, Form form, EventHandler eventHandler, int virtualKey, int keyMod)
			{
				Form = form;
				EventHandler = eventHandler;
				VirtualKey = virtualKey;
				KeyMod = keyMod;
				ID = id;
			}
		}

		private readonly Hashtable _registerHotKeys = new Hashtable();
		private static HotKeyManager _hotKeyManager;

		public static HotKeyManager GetInstance()
		{
			if (_hotKeyManager == null)
			{
				_hotKeyManager = new HotKeyManager();
			}
			return _hotKeyManager;
		}

		public HotKeyManager()
		{
			CreateParams cp = new CreateParams();
			CreateHandle(cp);
		}

		public void Dispose()
		{
			UnregisterHotKeys();
			if (base.Handle != (IntPtr)0)
			{
				DestroyHandle();
			}
		}

		protected override void WndProc(ref Message m)
		{
			bool Handled = false;
			if (m.Msg == 786)
			{
				ProcessHotKeys(ref m, ref Handled);
			}
			if (!Handled)
			{
				base.WndProc(ref m);
			}
		}

		private void ProcessHotKeys(ref Message msg, ref bool Handled)
		{
			if (_registerHotKeys.ContainsKey((int)msg.WParam))
			{
				HotKeyRegister hotKeyRegister = (HotKeyRegister)_registerHotKeys[(int)msg.WParam];
				if (Form.ActiveForm == hotKeyRegister.Form)
				{
					Handled = true;
					hotKeyRegister.EventHandler(this, EventArgs.Empty);
				}
			}
		}

		public bool Register(Form form, EventHandler eventHandler, Keys key)
		{
			if (key == Keys.None)
			{
				return false;
			}
			if (eventHandler == null)
			{
				return false;
			}
			return Register(form, eventHandler, (int)key, 0);
		}

		public bool Register(Form form, EventHandler eventHandler, Shortcut hotkey)
		{
			if (hotkey == Shortcut.None)
			{
				return false;
			}
			if (eventHandler == null)
			{
				return false;
			}
			return Register(form, eventHandler, GetKey(hotkey), GetMode(hotkey));
		}

		public bool Register(Form form, EventHandler eventHandler, int virtualKey, int keyMod)
		{
			int hotKeyId = GetType().GetHashCode() + _registerHotKeys.Count;
			if (User32.RegisterHotKey(base.Handle, hotKeyId, keyMod, virtualKey))
			{
				HotKeyRegister hotKeyRegister = new HotKeyRegister(hotKeyId, form, eventHandler, virtualKey, keyMod);
				_registerHotKeys.Add(hotKeyId, hotKeyRegister);
				return true;
			}
			return false;
		}

		public void Unregister(Form form, EventHandler eventHandler, Keys key)
		{
			if (key == Keys.None || eventHandler == null)
			{
				return;
			}
			foreach (HotKeyRegister registeredHotKey in _registerHotKeys.Values)
			{
				if (registeredHotKey.Form == form && registeredHotKey.VirtualKey == (int)key)
				{
					User32.UnregisterHotKey(base.Handle, registeredHotKey.ID);
					break;
				}
			}
		}

		public void Unregister(Form form, EventHandler eventHandler, Shortcut hotkey)
		{
			if (hotkey == Shortcut.None || eventHandler == null)
			{
				return;
			}
			foreach (HotKeyRegister registeredHotKey in _registerHotKeys.Values)
			{
				if (registeredHotKey.Form == form && registeredHotKey.VirtualKey == GetKey(hotkey) && registeredHotKey.KeyMod == GetMode(hotkey))
				{
					User32.UnregisterHotKey(base.Handle, registeredHotKey.ID);
					break;
				}
			}
		}

		private void UnregisterHotKeys()
		{
			foreach (HotKeyRegister registeredHotKey in _registerHotKeys.Values)
			{
				User32.UnregisterHotKey(base.Handle, registeredHotKey.ID);
			}
		}

		private static int GetMode(Shortcut hotkey)
		{
			int mode = 0;
			if ((hotkey & (Shortcut)262144) == (Shortcut)262144)
			{
				mode++;
			}
			if ((hotkey & (Shortcut)65536) == (Shortcut)65536)
			{
				mode += 4;
			}
			if ((hotkey & (Shortcut)131072) == (Shortcut)131072)
			{
				mode += 2;
			}
			return mode;
		}

		private static int GetKey(Shortcut hotkey)
		{
			if ((hotkey & (Shortcut)262144) == (Shortcut)262144)
			{
				return (int)(hotkey - 262144);
			}
			if ((hotkey & (Shortcut)65536) == (Shortcut)65536)
			{
				return (int)(hotkey - 65536);
			}
			if ((hotkey & (Shortcut)131072) == (Shortcut)131072)
			{
				return (int)(hotkey - 131072);
			}
			return (int)hotkey;
		}
	}
}
