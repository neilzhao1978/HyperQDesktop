using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

public class AlgorithmSettingName2IdConverter
{
	private Hashtable _pName2Int;

	private unsafe void Add2Converter(sbyte* name, int key)
	{
		string text = null;
		text = Marshal.PtrToStringAnsi((IntPtr)name);
		_pName2Int.Add(text, key);
	}

	public unsafe AlgorithmSettingName2IdConverter()
	{
		_pName2Int = new Hashtable();
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0xa5a2ede4_002Eunnamed_002Dglobal_002D0), 12);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0xa5a2ede4_002Eunnamed_002Dglobal_002D1), 13);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0xa5a2ede4_002Eunnamed_002Dglobal_002D2), 15);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0xa5a2ede4_002Eunnamed_002Dglobal_002D3), 17);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0xa5a2ede4_002Eunnamed_002Dglobal_002D4), 21);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0xa5a2ede4_002Eunnamed_002Dglobal_002D5), 41);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0xa5a2ede4_002Eunnamed_002Dglobal_002D6), 43);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0xa5a2ede4_002Eunnamed_002Dglobal_002D7), 23);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0xa5a2ede4_002Eunnamed_002Dglobal_002D8), 24);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0xa5a2ede4_002Eunnamed_002Dglobal_002D9), 25);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0xa5a2ede4_002Eunnamed_002Dglobal_002D10), 73);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0xa5a2ede4_002Eunnamed_002Dglobal_002D11), 31);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0xa5a2ede4_002Eunnamed_002Dglobal_002D12), 32);
		Add2Converter((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003FA0xa5a2ede4_002Eunnamed_002Dglobal_002D13), 27);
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

	public Hashtable GetNameCollection()
	{
		return _pName2Int;
	}
}
