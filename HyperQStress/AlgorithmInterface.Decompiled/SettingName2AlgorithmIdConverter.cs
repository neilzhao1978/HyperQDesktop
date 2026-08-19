using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

public class SettingName2AlgorithmIdConverter
{
	private Hashtable _pName2Int;

	private Hashtable _pInt2Name;

	private unsafe void Add2Converter(sbyte* name, int key)
	{
		string text = null;
		text = Marshal.PtrToStringAnsi((IntPtr)name);
		_pName2Int.Add(text, key);
		_pInt2Name.Add(key, text);
	}

	public unsafe SettingName2AlgorithmIdConverter()
	{
		_pName2Int = new Hashtable();
		_pInt2Name = new Hashtable();
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x2767f00a_002Eunnamed_002Dglobal_002D0), 71);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x2767f00a_002Eunnamed_002Dglobal_002D1), 26);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x2767f00a_002Eunnamed_002Dglobal_002D2), 30);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x2767f00a_002Eunnamed_002Dglobal_002D3), 28);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x2767f00a_002Eunnamed_002Dglobal_002D4), 29);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x2767f00a_002Eunnamed_002Dglobal_002D5), 22);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x2767f00a_002Eunnamed_002Dglobal_002D6), 141);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x2767f00a_002Eunnamed_002Dglobal_002D7), 53);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x2767f00a_002Eunnamed_002Dglobal_002D8), 62);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x2767f00a_002Eunnamed_002Dglobal_002D9), 63);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x2767f00a_002Eunnamed_002Dglobal_002D10), 64);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x2767f00a_002Eunnamed_002Dglobal_002D11), 65);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x2767f00a_002Eunnamed_002Dglobal_002D12), 66);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x2767f00a_002Eunnamed_002Dglobal_002D13), 51);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x2767f00a_002Eunnamed_002Dglobal_002D14), 52);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x2767f00a_002Eunnamed_002Dglobal_002D15), 68);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x2767f00a_002Eunnamed_002Dglobal_002D16), 54);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x2767f00a_002Eunnamed_002Dglobal_002D17), 67);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x2767f00a_002Eunnamed_002Dglobal_002D18), 145);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x2767f00a_002Eunnamed_002Dglobal_002D19), 212);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x2767f00a_002Eunnamed_002Dglobal_002D20), 217);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x2767f00a_002Eunnamed_002Dglobal_002D21), 3);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0x2767f00a_002Eunnamed_002Dglobal_002D22), 199);
	}

	public int GetIdForName(string name)
	{
		object obj = null;
		obj = _pName2Int[name];
		if (obj == null)
		{
			return -1;
		}
		return (int)obj;
	}

	public string GetNameForId(int key)
	{
		object obj = null;
		return (string)_pInt2Name[key];
	}
}
