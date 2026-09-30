// BSP_Engine_Algorithm.dll -- decompiled HyperQ (RCQ) decision logic. REFERENCE ONLY, does not compile.
//
// Extracted from the ilspycmd 8.2 (-lv CSharp7_3) output for the deployment binary
// bin\x86\Debug\net48\BSP_Engine_Algorithm.dll (x86, mixed-mode C++/CLI). The C++ classes
// (RCQ, RCQData, BspAlgorithm, ...) are native structs, so ILSpy emits every method as a
// static function in <Module> named Class_002EMethod with `this` as P_0 and every field
// access as a byte offset. See README.md for the field-offset key and the plain-language
// description of the algorithm.
//
// Functions below, in call order: BspAlgorithm.RecalcRCQ (managed entry from
// HyperQEngineAdaptor.RecalcRCQ) -> RCQ.CalcRCQParams -> GetTimeFrame / CalcRelThreshold /
// CalcRCQPerLead (BuildSNRArray, BuildDiffArray, GetNanRatio, GetSNR) / CalcRCQ (per-lead
// status) / HyperQInterpretation (patient summary) / InterpolateRCQ / ExtendTimeFrame.
// Then the config plumbing: SetConfigProperty -> Set_Field, Update_config_params -> RCQ.LoadConfig
// -> Get_Field, and SetDefaultValues (the engine defaults, keyed by struct offset).
//
  internal unsafe static RCQ* RCQ_002E_003D(RCQ* P_0, RCQ* A_0)
  {
    // IL cpblk instruction
    System.Runtime.CompilerServices.Unsafe.CopyBlock(P_0, A_0, 164);
    return P_0;
  }

  internal unsafe static RCQData* RCQData_002E_007Bctor_007D(RCQData* P_0, int nSeg)
  {
    *(int*)((byte*)P_0 + 124) = 0;
    RCQData_002EallocArrays(P_0, nSeg);
    return P_0;
  }

  internal unsafe static void RCQData_002E_007Bdtor_007D(RCQData* P_0)
  {
    RCQData_002EfreeArrays(P_0);
  }

  internal unsafe static void RCQData_002EupdateSize(RCQData* P_0, int newSize)
  {
    if (newSize > *(int*)((byte*)P_0 + 124))
    {
      RCQData_002EfreeArrays(P_0);
      RCQData_002EallocArrays(P_0, newSize);
    }
  }

  internal unsafe static void RCQData_002EallocArrays(RCQData* P_0, int len)
  {
    RCQData_002EfreeArrays(P_0);
    for (int i = 0; i < 12; i++)
    {
      *(int*)((byte*)P_0 + 24 + i * 4) = (int)calloc((uint)len, 4u);
      *(int*)((byte*)P_0 + 72 + i * 4) = (int)calloc((uint)len, 4u);
    }
    *(int*)((byte*)P_0 + 120) = (int)calloc((uint)len, 4u);
    *(int*)((byte*)P_0 + 124) = len;
  }

  internal unsafe static void RCQData_002EfreeArrays(RCQData* P_0)
  {
    if (*(int*)((byte*)P_0 + 124) > 0)
    {
      for (int i = 0; i < 12; i++)
      {
        free((void*)(int)(*(uint*)((byte*)P_0 + 24 + i * 4)));
        free((void*)(int)(*(uint*)((byte*)P_0 + 72 + i * 4)));
      }
      free((void*)(int)(*(uint*)((byte*)P_0 + 120)));
      *(int*)((byte*)P_0 + 124) = 0;
    }
  }

  internal unsafe static void BspAlgorithm_002EInitConfig(BspAlgorithm* P_0, int SamplingRate)
  {
    SetDefaultValues(SamplingRate);
  }

  [return: MarshalAs(UnmanagedType.U1)]
  internal unsafe static bool BspAlgorithm_002ESetConfigProperty(BspAlgorithm* P_0, int Prop, float value)
  {
    int num = (int)stackalloc byte[__CxxQueryExceptionSize() * 1];
    System.Runtime.CompilerServices.Unsafe.SkipInit(out bool result);
    bool result2;
    try
    {
      Set_Field(Prop, value);
      BspAlgorithm_002EUpdate_config_params(P_0);
      result = true;
      return result;
    }
    catch when (((Func<bool>)delegate
    {
      // Could not convert BlockContainer to single expression
      uint exceptionCode = (uint)Marshal.GetExceptionCode();
      return (byte)__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), null, 0, null) != 0;
    }).Invoke())
    {
      uint num2 = 0u;
      int num3 = __CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
      try
      {
        try
        {
          sprintf_s((sbyte*)P_0, 1000u, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_003F_C_0040_0DF_0040KJEPNHDD_0040Failed_003F5to_003F5set_003F5config_003F5property_003F4_003F5_0040), __arglist(Prop, (double)value));
          result2 = false;
        }
        catch when (((Func<bool>)delegate
        {
          // Could not convert BlockContainer to single expression
          num2 = (uint)__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
          return (byte)num2 != 0;
        }).Invoke())
        {
          goto IL_006c;
        }
        goto end_IL_0042;
        IL_006c:
        if (num2 != 0)
        {
          throw;
        }
        return result;
        end_IL_0042:;
      }
      finally
      {
        __CxxUnregisterExceptionObject((void*)num, (int)num2);
      }
    }
    return result2;
  }

  [return: MarshalAs(UnmanagedType.U1)]
  internal unsafe static bool BspAlgorithm_002ESetConfigProperty(BspAlgorithm* P_0, int Prop, bool* value)
  {
    int num = (int)stackalloc byte[__CxxQueryExceptionSize() * 1];
    System.Runtime.CompilerServices.Unsafe.SkipInit(out bool result);
    bool result2;
    try
    {
      Set_Field(Prop, value);
      BspAlgorithm_002EUpdate_config_params(P_0);
      result = true;
      return result;
    }
    catch when (((Func<bool>)delegate
    {
      // Could not convert BlockContainer to single expression
      uint exceptionCode = (uint)Marshal.GetExceptionCode();
      return (byte)__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), null, 0, null) != 0;
    }).Invoke())
    {
      uint num2 = 0u;
      int num3 = __CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
      try
      {
        try
        {
          sprintf_s((sbyte*)P_0, 1000u, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_003F_C_0040_0BM_0040FPNLHEID_0040Failed_003F5to_003F5set_003F5invalid_003F5leads_0040), __arglist());
          result2 = false;
        }
        catch when (((Func<bool>)delegate
        {
          // Could not convert BlockContainer to single expression
          num2 = (uint)__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
          return (byte)num2 != 0;
        }).Invoke())
        {
          goto IL_0069;
        }
        goto end_IL_0042;
        IL_0069:
        if (num2 != 0)
        {
          throw;
        }
        return result;
        end_IL_0042:;
      }
      finally
      {
        __CxxUnregisterExceptionObject((void*)num, (int)num2);
      }
    }
    return result2;
  }

  internal unsafe static float BspAlgorithm_002EGetConfigProperty(BspAlgorithm* P_0, int Property)
  {
    return Get_Field(Property);
  }

  internal unsafe static void BspAlgorithm_002EUpdate_config_params(BspAlgorithm* P_0)
  {
    *(int*)((byte*)P_0 + 291272) = (int)(double)Get_Field(1);
    *(int*)((byte*)P_0 + 291288) = (int)(double)Get_Field(144);
    *(int*)((byte*)P_0 + 291560) = *(int*)((byte*)P_0 + 291272) * 10;
    *(int*)((byte*)P_0 + 291564) = *(int*)((byte*)P_0 + 291560) + *(int*)((byte*)P_0 + 291288);
    *(int*)((byte*)P_0 + 291292) = (int)(double)Get_Field(91);
    *(int*)((byte*)P_0 + 291296) = (int)(double)Get_Field(94);
    *(float*)((byte*)P_0 + 291300) = Get_Field(95);
    *(int*)((byte*)P_0 + 291284) = (int)(double)Get_Field(14);
    *(int*)((byte*)P_0 + 291696) = (int)(double)Get_Field(7);
    *(float*)((byte*)P_0 + 291316) = Get_Field(12);
    RCQ_002ELoadConfig((RCQ*)((byte*)P_0 + 118784));
    STDiagnosis_002EInitiateParams((STDiagnosis*)((byte*)P_0 + 118948));
    for (int i = 0; i < 12; i++)
    {
      ((byte*)P_0 + 291304)[i] = 0;
    }
  }

  internal unsafe static void BspAlgorithm_002EGetRCQ(BspAlgorithm* P_0, RCQSummary* retRCQ)
  {
    if (((byte*)P_0)[1000] != 0)
    {
      for (int i = 0; i < 12; i++)
      {
        *(float*)((byte*)retRCQ + i * 4) = *(float*)((byte*)P_0 + 290804 + i * 4);
        *(float*)((byte*)retRCQ + 48 + i * 4) = *(float*)((byte*)P_0 + 290852 + i * 4);
        *(float*)((byte*)retRCQ + 144 + i * 4) = *(float*)((byte*)P_0 + 290948 + i * 4);
        *(float*)((byte*)retRCQ + 96 + i * 4) = *(float*)((byte*)P_0 + 290900 + i * 4);
        *(int*)((byte*)retRCQ + 240 + i * 8 + 4 * 0) = *(int*)((byte*)P_0 + 291044 + i * 8 + 4 * 0);
        *(int*)((byte*)retRCQ + 240 + i * 8 + 4) = *(int*)((byte*)P_0 + 291044 + i * 8 + 4);
        *(int*)((byte*)retRCQ + 336 + i * 4) = *(int*)((byte*)P_0 + 291140 + i * 4);
        *(int*)((byte*)retRCQ + 384 + i * 4) = *(int*)((byte*)P_0 + 291188 + i * 4);
        *(int*)((byte*)retRCQ + 192 + i * 4) = *(int*)((byte*)P_0 + 290996 + i * 4);
        ((byte*)retRCQ + 432)[i] = ((byte*)P_0 + 291236)[i];
      }
      *(int*)((byte*)retRCQ + 452) = *(int*)((byte*)P_0 + 291256);
    }
  }

  [return: MarshalAs(UnmanagedType.U1)]
  internal unsafe static bool BspAlgorithm_002ERecalcRCQ(BspAlgorithm* P_0, float** hqRMS, float** hqNoise, float* HR, int* QRS_Pos, float StressOnset, float StressOffset, float MPHR, int nSegments, RCQSummary* retRCQ)
  {
    int num = (int)stackalloc byte[__CxxQueryExceptionSize() * 1];
    if (((byte*)P_0)[1000] == 0)
    {
      BspAlgorithm_002EWriteError(P_0, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_003F_C_0040_0BG_0040DMJMEENB_0040HASP_003F5was_003F5not_003F5detected_0040));
      return false;
    }
    if (!BspAlgorithm_002EInitEngine(P_0))
    {
      return false;
    }
    RCQData_002EupdateSize((RCQData*)((byte*)P_0 + 290676), nSegments);
    *(float*)((byte*)P_0 + 290680) = StressOnset;
    *(float*)((byte*)P_0 + 290684) = StressOffset;
    *(int*)((byte*)P_0 + 290676) = nSegments;
    *(float*)((byte*)P_0 + 290688) = MPHR;
    *(int*)((byte*)P_0 + 290692 + 4 * 0) = *(int*)((byte*)QRS_Pos + 4 * 0);
    *(int*)((byte*)P_0 + 290696) = QRS_Pos[1];
    memcpy((void*)(int)(*(uint*)((byte*)P_0 + 290796)), HR, (uint)(nSegments * 4));
    for (int i = 0; i < 12; i++)
    {
      memcpy((void*)(int)(*(uint*)((byte*)P_0 + 290700 + i * 4)), (void*)(int)(*(uint*)((byte*)hqRMS + i * 4)), (uint)(nSegments * 4));
      memcpy((void*)(int)(*(uint*)((byte*)P_0 + 290748 + i * 4)), (void*)(int)(*(uint*)((byte*)hqNoise + i * 4)), (uint)(nSegments * 4));
    }
    bool result;
    try
    {
      RCQ_002ESetApplicationType((RCQ*)((byte*)P_0 + 118784), 101);
      RCQ_002ECalcRCQParams((RCQ*)((byte*)P_0 + 118784), (RCQData*)((byte*)P_0 + 290676), (RCQSummary*)((byte*)P_0 + 290804));
    }
    catch when (((Func<bool>)delegate
    {
      // Could not convert BlockContainer to single expression
      uint exceptionCode = (uint)Marshal.GetExceptionCode();
      return (byte)__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), null, 0, null) != 0;
    }).Invoke())
    {
      uint num2 = 0u;
      int num3 = __CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
      try
      {
        try
        {
          BspAlgorithm_002EWriteError(P_0, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_003F_C_0040_0CA_0040GENDACMD_0040Failed_003F5to_003F5calculate_003F5rcq_003F5summary_0040));
          result = false;
        }
        catch when (((Func<bool>)delegate
        {
          // Could not convert BlockContainer to single expression
          num2 = (uint)__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
          return (byte)num2 != 0;
        }).Invoke())
        {
          goto IL_015c;
        }
        goto end_IL_013a;
        IL_015c:
        if (num2 != 0)
        {
          throw;
        }
        goto end_IL_0129;
        end_IL_013a:;
      }
      finally
      {
        __CxxUnregisterExceptionObject((void*)num, (int)num2);
      }
      goto IL_0170;
      end_IL_0129:;
    }
    for (int j = 0; j < 12; j++)
    {
      *(float*)((byte*)retRCQ + j * 4) = *(float*)((byte*)P_0 + 290804 + j * 4);
      *(float*)((byte*)retRCQ + 48 + j * 4) = *(float*)((byte*)P_0 + 290852 + j * 4);
      *(float*)((byte*)retRCQ + 144 + j * 4) = *(float*)((byte*)P_0 + 290948 + j * 4);
      *(float*)((byte*)retRCQ + 96 + j * 4) = *(float*)((byte*)P_0 + 290900 + j * 4);
      *(int*)((byte*)retRCQ + 240 + j * 8 + 4 * 0) = *(int*)((byte*)P_0 + 291044 + j * 8 + 4 * 0);
      *(int*)((byte*)retRCQ + 240 + j * 8 + 4) = *(int*)((byte*)P_0 + 291044 + j * 8 + 4);
      *(int*)((byte*)retRCQ + 336 + j * 4) = *(int*)((byte*)P_0 + 291140 + j * 4);
      *(int*)((byte*)retRCQ + 384 + j * 4) = *(int*)((byte*)P_0 + 291188 + j * 4);
      *(int*)((byte*)retRCQ + 192 + j * 4) = *(int*)((byte*)P_0 + 290996 + j * 4);
      ((byte*)retRCQ + 432)[j] = ((byte*)P_0 + 291236)[j];
    }
    *(float*)((byte*)retRCQ + 444) = *(float*)((byte*)P_0 + 291248);
    *(float*)((byte*)retRCQ + 448) = *(float*)((byte*)P_0 + 291252);
    *(int*)((byte*)retRCQ + 452) = *(int*)((byte*)P_0 + 291256);
    memcpy((byte*)retRCQ + 456, (byte*)P_0 + 291260, 12u);
    return true;
    IL_0170:
    return result;
  }

  internal static void SetDefaultValues(int SamplingRate)
  {
    int num = 150;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref Main_Config) = SamplingRate;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 4)) = 10;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 8)) = System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 4)) * SamplingRate;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 12)) = SamplingRate * 2;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 16)) = SamplingRate / 250;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 60)) = SamplingRate / 5;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 268)) = 0.9f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 272)) = 0.95f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 280)) = 0.95f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 276)) = 0.9f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 64)) = 1;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 65)) = 0;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 92)) = 0;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 40)) = SamplingRate / 2;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 44)) = 50;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 48)) = 0.15258789f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 56)) = 5;
    for (int i = 0; i < 5; i++)
    {
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 20), i * 4)) = System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY04H, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref MainLeadInd, i * 4));
    }
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 52)) = 300f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 120)) = SamplingRate * 2 + 1;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 124)) = (int)((double)(SamplingRate * num) / 1000.0) * 2 + 1;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 128)) = SamplingRate;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 172)) = 8;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 180)) = 5000f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 184)) = 1;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 96)) = (int)((double)SamplingRate / 5.0) - 1;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 100)) = (int)((double)(SamplingRate / 1000) * 350.0);
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 104)) = SamplingRate * 4;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 108)) = 1f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 116)) = (int)((double)SamplingRate / 1000.0 * (double)num);
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 112)) = 100f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 196)) = (int)((double)SamplingRate / 5.0);
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 200)) = (int)((double)SamplingRate / 2.0);
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 232)) = 5;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 236)) = 0.48f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 204)) = 20;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 208)) = System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 196)) - 60;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 212)) = 3;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 216)) = 6;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 220)) = 3;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 224)) = 15;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 228)) = 10;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 240)) = 5;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 244)) = 3;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 248)) = 0.15f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 252)) = 10f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 256)) = 29f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 260)) = 5;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 264)) = (int)(50.0 * (double)SamplingRate / 1000.0);
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 524)) = 1;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 528)) = 5;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 532)) = 5;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 536)) = 10;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 540)) = 50;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 544)) = 100;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 548)) = 140;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 324)) = 100;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 328)) = 50;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 284)) = 1;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 288)) = 8;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 292)) = 0f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 296)) = 5f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 304)) = 3;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 308)) = 61;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 312)) = 150f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 316)) = 250f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 348)) = (int)(60.0 * (double)SamplingRate / 1000.0);
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 352)) = (int)(-10.0 * (double)SamplingRate / 1000.0);
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 356)) = 1f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 360)) = -100f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 364)) = 3;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 368)) = 1f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 372)) = 0.5f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 376)) = 0.5f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 380)) = 2;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 384)) = -1f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 388)) = 3;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 392)) = 1f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 396)) = 1f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 400)) = 0.6f;
    for (int i = 0; i < 12; i++)
    {
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 404), i)) = 0;
    }
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 416)) = 2;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 420)) = 0.25f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 424)) = 0.8f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 428)) = 150;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 432)) = 0;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 436)) = 150;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 440)) = 0;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 444)) = 1;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 448)) = 0;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 452)) = 0;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 456)) = 0;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 457)) = 0;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 460)) = -100;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 464)) = 20;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 468)) = 0.8f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 472)) = 0f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 476)) = 0.2f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 480)) = 50f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 484)) = 1f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 492)) = 120;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 496)) = 3;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 500)) = 2;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 504)) = 9;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 488)) = 1.5f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 508)) = 4096;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 512)) = 50;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 516)) = 0.9f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 520)) = 0.7f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 552)) = 10;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 556)) = 1024;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 560)) = 0.5f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 564)) = 6;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 568)) = 60;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 572)) = 0.7f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 576)) = 0f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 580)) = 2.7f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 584)) = 1f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 68)) = 12f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 72)) = 12f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 76)) = 0.5f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 80)) = 40f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 84)) = 60f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 88)) = 2f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 592)) = 3;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 596)) = 40f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 600)) = 0;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 604)) = 1f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 608)) = 0f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 612)) = 2.5f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 616)) = 10f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 620)) = 0f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 624)) = 0;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 628)) = 0;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 632)) = 3;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 636)) = 0f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 640)) = 4f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 644)) = 0f;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 648)) = 3;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 652)) = 2;
    System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 656)) = 9;
  }

  internal unsafe static void Set_Field(int field, bool* value)
  {
    if (field == 141)
    {
      for (int i = 0; i < 12; i++)
      {
        System.Runtime.CompilerServices.Unsafe.As<BSPconfig, bool>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 404), i)) = value[i];
      }
    }
  }

  internal static void Set_Field(int field, float value)
  {
    switch (field)
    {
    case 1:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref Main_Config) = (int)(double)value;
      SetDefaultValues(System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref Main_Config));
      break;
    case 3:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 44)) = (int)(double)value;
      break;
    case 4:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 48)) = value;
      break;
    case 5:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 180)) = value;
      break;
    case 8:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 92)) = (int)(double)value;
      break;
    case 15:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 196)) = (int)(double)value;
      break;
    case 17:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 200)) = (int)(double)value;
      break;
    case 19:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 52)) = value;
      break;
    case 18:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 272)) = value;
      break;
    case 12:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 268)) = value;
      break;
    case 13:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 276)) = value;
      break;
    case 20:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 280)) = value;
      break;
    case 21:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 216)) = (int)(double)value;
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 340)) = System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 216));
      break;
    case 33:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 220)) = (int)(double)value;
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 344)) = (int)(double)value;
      break;
    case 22:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 348)) = (int)(double)value;
      break;
    case 23:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 352)) = (int)(double)value;
      break;
    case 24:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 364)) = (int)(double)value;
      break;
    case 25:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 368)) = value;
      break;
    case 26:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 372)) = value;
      break;
    case 27:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 400)) = value;
      break;
    case 28:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 384)) = value;
      break;
    case 29:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 388)) = (int)(double)value;
      break;
    case 30:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 380)) = (int)(double)value;
      break;
    case 31:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 392)) = value;
      break;
    case 32:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 396)) = value;
      break;
    case 34:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 416)) = (int)(double)value;
      break;
    case 41:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 224)) = (int)(double)value;
      break;
    case 42:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 476)) = value;
      break;
    case 43:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 304)) = (int)(double)value;
      break;
    case 44:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 228)) = (int)(double)value;
      break;
    case 51:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 460)) = (int)(double)value;
      break;
    case 52:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 464)) = (int)(double)value;
      break;
    case 53:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 492)) = (int)(double)value;
      break;
    case 54:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 468)) = value;
      break;
    case 61:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 472)) = value;
      break;
    case 62:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 480)) = value;
      break;
    case 63:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 484)) = value;
      break;
    case 64:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 496)) = (int)(double)value;
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 500)) = (int)(double)value - 1;
      break;
    case 65:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 500)) = (int)(double)value;
      break;
    case 66:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 504)) = (int)(double)value;
      break;
    case 69:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 488)) = value;
      break;
    case 71:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 356)) = value;
      break;
    case 72:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 360)) = value;
      break;
    case 73:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 376)) = value;
      break;
    case 80:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 232)) = (int)(double)value;
      break;
    case 81:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 236)) = value;
      break;
    case 82:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 204)) = (int)(double)value;
      break;
    case 83:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 208)) = (int)(double)value;
      break;
    case 84:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 60)) = (int)(double)value;
      break;
    case 85:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 212)) = (int)(double)value;
      break;
    case 86:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 324)) = (int)(double)value;
      break;
    case 87:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 172)) = (int)(double)value;
      break;
    case 88:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 328)) = (int)(double)value;
      break;
    case 91:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 96)) = (int)(double)value;
      break;
    case 92:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 100)) = (int)(double)value;
      break;
    case 93:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 508)) = (int)(double)value;
      break;
    case 94:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 512)) = (int)(double)value;
      break;
    case 95:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 516)) = value;
      break;
    case 96:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 520)) = value;
      break;
    case 101:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 128)) = (int)(double)value;
      break;
    case 102:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 120)) = (int)(double)value;
      break;
    case 103:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 124)) = (int)(double)value;
      break;
    case 145:
    {
      byte b8 = (byte)(((double)value != 0.0) ? 1 : 0);
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, byte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 184)) = b8;
      break;
    }
    case 104:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 104)) = (int)(double)value;
      break;
    case 105:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 108)) = value;
      break;
    case 106:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 116)) = (int)(double)value;
      break;
    case 107:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 112)) = value;
      break;
    case 108:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 56)) = (int)(double)value;
      break;
    case 111:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 420)) = value;
      break;
    case 115:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 424)) = value;
      break;
    case 112:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 428)) = (int)(double)value;
      break;
    case 113:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 432)) = (int)(double)value;
      break;
    case 114:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 436)) = (int)(double)value;
      break;
    case 67:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 440)) = (int)(double)value;
      break;
    case 68:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 444)) = (int)(double)value;
      break;
    case 70:
    {
      byte b7 = (byte)(((double)value != 0.0) ? 1 : 0);
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, byte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 448)) = b7;
      break;
    }
    case 45:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 452)) = (int)(double)value;
      break;
    case 46:
    {
      byte b6 = (byte)(((double)value != 0.0) ? 1 : 0);
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, byte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 456)) = b6;
      break;
    }
    case 47:
    {
      byte b5 = (byte)(((double)value != 0.0) ? 1 : 0);
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, byte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 457)) = b5;
      break;
    }
    case 131:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 264)) = (int)(double)value;
      break;
    case 132:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 260)) = (int)(double)value;
      break;
    case 133:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 240)) = (int)(double)value;
      break;
    case 134:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 248)) = value;
      break;
    case 135:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 252)) = value;
      break;
    case 136:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 256)) = value;
      break;
    case 150:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 524)) = (int)(double)value;
      break;
    case 151:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 528)) = (int)(double)value;
      break;
    case 152:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 532)) = (int)(double)value;
      break;
    case 153:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 536)) = (int)(double)value;
      break;
    case 154:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 540)) = (int)(double)value;
      break;
    case 155:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 544)) = (int)(double)value;
      break;
    case 156:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 548)) = (int)(double)value;
      break;
    case 180:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 552)) = (int)(double)value;
      break;
    case 181:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 556)) = (int)(double)value;
      break;
    case 182:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 560)) = value;
      break;
    case 191:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 564)) = (int)(double)value;
      break;
    case 192:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 568)) = (int)(double)value;
      break;
    case 193:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 572)) = value;
      break;
    case 194:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 576)) = value;
      break;
    case 195:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 580)) = value;
      break;
    case 196:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 584)) = value;
      break;
    case 190:
    {
      byte b4 = (byte)(((double)value != 0.0) ? 1 : 0);
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, byte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 64)) = b4;
      break;
    }
    case 199:
    {
      byte b3 = (byte)(((double)value != 0.0) ? 1 : 0);
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, byte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 65)) = b3;
      break;
    }
    case 183:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 68)) = value;
      break;
    case 184:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 72)) = value;
      break;
    case 185:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 76)) = value;
      break;
    case 157:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 80)) = value;
      break;
    case 158:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 84)) = value;
      break;
    case 159:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 88)) = value;
      break;
    case 200:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 592)) = (int)(double)value;
      break;
    case 201:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 596)) = value;
      break;
    case 202:
    {
      byte b2 = (byte)(((double)value != 0.0) ? 1 : 0);
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, byte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 600)) = b2;
      break;
    }
    case 203:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 604)) = value;
      break;
    case 204:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 608)) = value;
      break;
    case 205:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 612)) = value;
      break;
    case 206:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 616)) = value;
      break;
    case 207:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 620)) = value;
      break;
    case 208:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 624)) = (int)(double)value;
      break;
    case 209:
    {
      byte b = (byte)(((double)value != 0.0) ? 1 : 0);
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, byte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 628)) = b;
      break;
    }
    case 210:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 632)) = (int)(double)value;
      break;
    case 211:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 636)) = value;
      break;
    case 212:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 640)) = value;
      break;
    case 217:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 584)) = value;
      break;
    case 213:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 644)) = 0f;
      break;
    case 214:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 648)) = (int)(double)value;
      break;
    case 215:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 652)) = (int)(double)value;
      break;
    case 216:
      System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 656)) = (int)(double)value;
      break;
    case 2:
    case 6:
    case 7:
    case 9:
    case 10:
    case 11:
    case 14:
    case 16:
    case 35:
    case 36:
    case 37:
    case 38:
    case 39:
    case 40:
    case 48:
    case 49:
    case 50:
    case 55:
    case 56:
    case 57:
    case 58:
    case 59:
    case 60:
    case 74:
    case 75:
    case 76:
    case 77:
    case 78:
    case 79:
    case 89:
    case 90:
    case 97:
    case 98:
    case 99:
    case 100:
    case 109:
    case 110:
    case 116:
    case 117:
    case 118:
    case 119:
    case 120:
    case 121:
    case 122:
    case 123:
    case 124:
    case 125:
    case 126:
    case 127:
    case 128:
    case 129:
    case 130:
    case 137:
    case 138:
    case 139:
    case 140:
    case 141:
    case 142:
    case 143:
    case 144:
    case 146:
    case 147:
    case 148:
    case 149:
    case 160:
    case 161:
    case 162:
    case 163:
    case 164:
    case 165:
    case 166:
    case 167:
    case 168:
    case 169:
    case 170:
    case 171:
    case 172:
    case 173:
    case 174:
    case 175:
    case 176:
    case 177:
    case 178:
    case 179:
    case 186:
    case 187:
    case 188:
    case 189:
    case 197:
    case 198:
      break;
    }
  }

  internal static float Get_Field(int field)
  {
    switch (field)
    {
    case 1:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref Main_Config);
    case 2:
      return 12f;
    case 3:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 44));
    case 4:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 48));
    case 5:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 180));
    case 7:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 16));
    case 8:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 92));
    case 11:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 4));
    case 14:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 40));
    case 15:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 196));
    case 16:
      return 375f;
    case 17:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 200));
    case 19:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 52));
    case 12:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 268));
    case 13:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 276));
    case 18:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 272));
    case 20:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 280));
    case 21:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 216));
    case 33:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 220));
    case 22:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 348));
    case 23:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 352));
    case 24:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 364));
    case 25:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 368));
    case 26:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 372));
    case 27:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 400));
    case 28:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 384));
    case 29:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 388));
    case 30:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 380));
    case 31:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 392));
    case 32:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 396));
    case 34:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 416));
    case 41:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 224));
    case 42:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 476));
    case 43:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 304));
    case 44:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 228));
    case 51:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 460));
    case 52:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 464));
    case 53:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 492));
    case 54:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 468));
    case 61:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 472));
    case 62:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 480));
    case 63:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 484));
    case 64:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 496));
    case 65:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 500));
    case 66:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 504));
    case 69:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 488));
    case 71:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 356));
    case 72:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 360));
    case 73:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 376));
    case 80:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 232));
    case 81:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 236));
    case 82:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 204));
    case 83:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 208));
    case 84:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 60));
    case 85:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 212));
    case 86:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 324));
    case 87:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 172));
    case 88:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 328));
    case 91:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 96));
    case 92:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 100));
    case 93:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 508));
    case 94:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 512));
    case 95:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 516));
    case 96:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 520));
    case 101:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 128));
    case 102:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 120));
    case 103:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 124));
    case 145:
      return (int)System.Runtime.CompilerServices.Unsafe.As<BSPconfig, byte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 184));
    case 104:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 104));
    case 105:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 108));
    case 106:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 116));
    case 107:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 112));
    case 108:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 56));
    case 111:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 420));
    case 115:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 424));
    case 112:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 428));
    case 113:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 432));
    case 114:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 436));
    case 67:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 440));
    case 68:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 444));
    case 70:
      return (int)System.Runtime.CompilerServices.Unsafe.As<BSPconfig, byte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 448));
    case 45:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 452));
    case 46:
      return (int)System.Runtime.CompilerServices.Unsafe.As<BSPconfig, byte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 456));
    case 47:
      return (int)System.Runtime.CompilerServices.Unsafe.As<BSPconfig, byte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 457));
    case 131:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 264));
    case 132:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 260));
    case 133:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 240));
    case 134:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 248));
    case 135:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 252));
    case 136:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 256));
    case 142:
      return 500f;
    case 143:
      return (float)((double)(System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 120)) - 1) / 2.0);
    case 144:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 12));
    case 150:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 524));
    case 151:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 528));
    case 152:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 532));
    case 153:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 536));
    case 154:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 540));
    case 155:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 544));
    case 156:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 548));
    case 180:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 552));
    case 181:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 556));
    case 182:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 560));
    case 191:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 564));
    case 192:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 568));
    case 193:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 572));
    case 194:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 576));
    case 195:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 580));
    case 196:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 584));
    case 190:
      return (int)System.Runtime.CompilerServices.Unsafe.As<BSPconfig, byte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 64));
    case 199:
      return (int)System.Runtime.CompilerServices.Unsafe.As<BSPconfig, byte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 65));
    case 183:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 68));
    case 184:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 72));
    case 185:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 76));
    case 157:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 80));
    case 158:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 84));
    case 159:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 88));
    case 200:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 592));
    case 201:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 596));
    case 202:
      return (int)System.Runtime.CompilerServices.Unsafe.As<BSPconfig, byte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 600));
    case 203:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 604));
    case 204:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 608));
    case 205:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 612));
    case 206:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 616));
    case 207:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 620));
    case 208:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 624));
    case 209:
      return (int)System.Runtime.CompilerServices.Unsafe.As<BSPconfig, byte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 628));
    case 210:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 632));
    case 211:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 636));
    case 212:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 640));
    case 217:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 584));
    case 213:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 644));
    case 214:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 648));
    case 215:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 652));
    case 216:
      return System.Runtime.CompilerServices.Unsafe.As<BSPconfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref Main_Config, 656));
    default:
      return std_002Enumeric_limits_003Cfloat_003E_002Equiet_NaN();
    }
  }

  internal unsafe static RCQ* RCQ_002E_007Bctor_007D(RCQ* P_0)
  {
    CMedian_003Cfloat_002C0_003E_002E_007Bctor_007D((CMedian_003Cfloat_002C0_003E*)((byte*)P_0 + 136));
    try
    {
      *(int*)((byte*)P_0 + 64) = 0;
      RCQ_002EallocLocalMem(P_0, 1000);
      return P_0;
    }
    catch
    {
      //try-fault
      ___CxxCallUnwindDtor((UIntPtr/*delegate*<void*, void>*/)(void*)(ulong)(UIntPtr/*delegate*<CMedian<float,0>*, void>*/)(&CMedian_003Cfloat_002C0_003E_002E_007Bdtor_007D), (byte*)P_0 + 136);
      throw;
    }
  }

  internal unsafe static void RCQ_002E_007Bdtor_007D(RCQ* P_0)
  {
    try
    {
      RCQ_002EfreeArrays(P_0);
    }
    catch
    {
      //try-fault
      ___CxxCallUnwindDtor((UIntPtr/*delegate*<void*, void>*/)(void*)(ulong)(UIntPtr/*delegate*<CMedian<float,0>*, void>*/)(&CMedian_003Cfloat_002C0_003E_002E_007Bdtor_007D), (byte*)P_0 + 136);
      throw;
    }
    CMedian_003Cfloat_002C0_003E_002E_007Bdtor_007D((CMedian_003Cfloat_002C0_003E*)((byte*)P_0 + 136));
  }

  internal unsafe static void RCQ_002EfreeArrays(RCQ* P_0)
  {
    if (*(int*)((byte*)P_0 + 64) > 0)
    {
      free((void*)(int)(*(uint*)((byte*)P_0 + 32)));
      free((void*)(int)(*(uint*)((byte*)P_0 + 36)));
      free((void*)(int)(*(uint*)((byte*)P_0 + 40)));
      free((void*)(int)(*(uint*)((byte*)P_0 + 44)));
      free((void*)(int)(*(uint*)((byte*)P_0 + 48)));
      free((void*)(int)(*(uint*)((byte*)P_0 + 52)));
      free((void*)(int)(*(uint*)((byte*)P_0 + 56)));
      free((void*)(int)(*(uint*)((byte*)P_0 + 60)));
      *(int*)((byte*)P_0 + 64) = 0;
    }
  }

  internal unsafe static void RCQ_002EallocLocalMem(RCQ* P_0, int length)
  {
    RCQ_002EfreeArrays(P_0);
    *(int*)((byte*)P_0 + 32) = (int)calloc((uint)length, 4u);
    *(int*)((byte*)P_0 + 36) = (int)calloc((uint)length, 4u);
    *(int*)((byte*)P_0 + 40) = (int)calloc((uint)length, 4u);
    *(int*)((byte*)P_0 + 44) = (int)calloc((uint)length, 4u);
    *(int*)((byte*)P_0 + 48) = (int)calloc((uint)length, 4u);
    *(int*)((byte*)P_0 + 52) = (int)calloc((uint)length, 4u);
    *(int*)((byte*)P_0 + 56) = (int)calloc((uint)length, 4u);
    *(int*)((byte*)P_0 + 60) = (int)calloc((uint)length, 4u);
    *(int*)((byte*)P_0 + 64) = length;
  }

  internal unsafe static void RCQ_002EvalidateArrays(RCQ* P_0, int length)
  {
    if (length > *(int*)((byte*)P_0 + 64))
    {
      if (*(int*)P_0 == 100)
      {
        length *= 2;
      }
      RCQ_002EallocLocalMem(P_0, length);
    }
  }

  internal unsafe static void RCQ_002EInitiateParams(RCQ* P_0, int AppType)
  {
    RCQ_002ELoadConfig(P_0);
    *(int*)P_0 = AppType;
    CMedian_003Cfloat_002C0_003E_002ESetMedianLength((CMedian_003Cfloat_002C0_003E*)((byte*)P_0 + 136), 5);
  }

  internal unsafe static void RCQ_002ELoadConfig(RCQ* P_0)
  {
    *(float*)((byte*)P_0 + 104) = Get_Field(115);
    *(float*)((byte*)P_0 + 68) = Get_Field(63);
    *(float*)((byte*)P_0 + 72) = Get_Field(62);
    *(float*)((byte*)P_0 + 76) = Get_Field(61);
    *(float*)((byte*)P_0 + 80) = Get_Field(69);
    *(int*)((byte*)P_0 + 84) = (int)(double)Get_Field(67);
    *(int*)((byte*)P_0 + 88) = (int)(double)Get_Field(68);
    byte b = (byte)(((double)Get_Field(70) != 0.0) ? 1 : 0);
    ((byte*)P_0)[92] = b;
    byte b2 = (byte)(((double)Get_Field(46) != 0.0) ? 1 : 0);
    ((byte*)P_0)[132] = b2;
    *(float*)((byte*)P_0 + 108) = Get_Field(183);
    *(float*)((byte*)P_0 + 112) = Get_Field(184);
    *(float*)((byte*)P_0 + 116) = Get_Field(185);
    byte b3 = (byte)(((double)Get_Field(47) != 0.0) ? 1 : 0);
    ((byte*)P_0)[133] = b3;
    *(float*)((byte*)P_0 + 120) = Get_Field(157);
    *(float*)((byte*)P_0 + 124) = Get_Field(158);
    *(float*)((byte*)P_0 + 128) = Get_Field(159);
  }

  internal unsafe static void RCQ_002ESetApplicationType(RCQ* P_0, int AppType)
  {
    *(int*)P_0 = AppType;
  }

  [return: MarshalAs(UnmanagedType.U1)]
  internal unsafe static bool RCQ_002ECalcRCQParams(RCQ* P_0, RCQData* hqData, RCQSummary* RCQval)
  {
    int num = (int)(double)Get_Field(41);
    *(int*)((byte*)P_0 + 28) = (int)floor((double)num / 2.0);
    RCQ_002EInitiateRCQ(P_0, RCQval);
    *(float*)((byte*)P_0 + 96) = *(float*)((byte*)hqData + 4);
    *(float*)((byte*)P_0 + 100) = *(float*)((byte*)hqData + 8);
    ((byte*)P_0)[134] = 0;
    RCQ_002EvalidateArrays(P_0, *(int*)hqData);
    if (*(int*)P_0 == 100)
    {
      if (!RCQ_002EGetTimeFrame(P_0, hqData, *(int*)((byte*)P_0 + 28)))
      {
        return false;
      }
      *(int*)((byte*)P_0 + 4) = *(int*)((byte*)P_0 + 12);
      if (*(int*)((byte*)P_0 + 8 + 4 * 0) >= *(int*)((byte*)P_0 + 12))
      {
        return false;
      }
      RCQ_002ECalcRCQPerLead(P_0, hqData, RCQval, num - 1);
      RCQ_002ECalcRCQ(P_0, RCQval);
      *(float*)((byte*)RCQval + 444) = *(float*)((byte*)P_0 + 72);
      *(float*)((byte*)RCQval + 448) = *(float*)((byte*)P_0 + 68);
      return true;
    }
    if (!RCQ_002EGetTimeFrame(P_0, hqData, 0))
    {
      return false;
    }
    RCQ_002ECalcRelThreshold(P_0, hqData);
    RCQ_002ECalcRCQPerLead(P_0, hqData, RCQval, *(int*)((byte*)P_0 + 28));
    RCQ_002ECalcRCQ(P_0, RCQval);
    RCQ_002EHyperQInterpretation(P_0, hqData, RCQval);
    if (*(int*)((byte*)RCQval + 452) == 7)
    {
      RCQ_002EInterpolateRCQ(P_0, hqData, RCQval);
      RCQ_002ECalcRCQPerLead(P_0, hqData, RCQval, *(int*)((byte*)P_0 + 28));
      RCQ_002ECalcRCQ(P_0, RCQval);
      RCQ_002EHyperQInterpretation(P_0, hqData, RCQval);
    }
    else if (*(int*)((byte*)RCQval + 452) == 2 && ((byte*)P_0)[132] == 1 && RCQ_002EExtendTimeFrame(P_0, hqData, RCQval) >= 0)
    {
      RCQ_002ECalcRCQ(P_0, RCQval);
      ((byte*)P_0)[134] = 1;
      RCQ_002EHyperQInterpretation(P_0, hqData, RCQval);
      if (*(int*)((byte*)RCQval + 452) == 10)
      {
        *(int*)((byte*)RCQval + 452) = 12;
      }
    }
    *(float*)((byte*)RCQval + 456 + 4 * 0) = *(int*)((byte*)P_0 + 8 + 4 * 0);
    *(float*)((byte*)RCQval + 460) = *(int*)((byte*)P_0 + 12);
    *(float*)((byte*)RCQval + 456 + 4 * 2) = *(float*)((byte*)P_0 + 72);
    *(float*)((byte*)RCQval + 444) = *(float*)((byte*)P_0 + 72);
    *(float*)((byte*)RCQval + 448) = *(float*)((byte*)P_0 + 68);
    return true;
  }

  internal unsafe static void RCQ_002ECalcRCQPerLead(RCQ* P_0, RCQData* hqData, RCQSummary* RCQval, int shift)
  {
    System.Runtime.CompilerServices.Unsafe.SkipInit(out float num);
    System.Runtime.CompilerServices.Unsafe.SkipInit(out int num2);
    for (int i = 0; i < 12; i++)
    {
      RCQ_002EBuildSNRArray(P_0, hqData, i, (float*)(int)(*(uint*)((byte*)P_0 + 40)));
      int len = RCQ_002EBuildDiffArray(P_0, hqData, i, shift, (float*)(int)(*(uint*)((byte*)P_0 + 36)));
      if (Math_003Cfloat_003E_002EmaxArr((float*)(int)(*(uint*)((byte*)P_0 + 36)), len, &num, &num2))
      {
        float num3 = *(float*)(*(int*)((byte*)hqData + 24 + i * 4) + (*(int*)((byte*)P_0 + 8 + 4 * 0) + num2) * 4);
        float num4 = (float)((double)(*(float*)(*(int*)((byte*)hqData + 24 + i * 4) + (*(int*)((byte*)P_0 + 8 + 4 * 0) + num2) * 4)) - (double)(*(float*)(*(int*)((byte*)P_0 + 36) + num2 * 4)));
        *(float*)((byte*)RCQval + i * 4) = (float)((double)num3 - (double)num4);
        *(float*)((byte*)RCQval + 48 + i * 4) = (float)(1.0 - (double)num4 / (double)num3);
        *(int*)((byte*)RCQval + 240 + i * 8 + 4 * 0) = *(int*)((byte*)P_0 + 8 + 4 * 0) + num2;
        *(int*)((byte*)RCQval + 240 + i * 8 + 4) = *(int*)(*(int*)((byte*)P_0 + 44) + num2 * 4);
        *(int*)((byte*)RCQval + 336 + i * 4) = *(int*)((byte*)P_0 + 8 + 4 * 0) + num2;
        *(int*)((byte*)RCQval + 384 + i * 4) = *(int*)(*(int*)((byte*)P_0 + 44) + num2 * 4);
      }
      else
      {
        *(float*)((byte*)RCQval + i * 4) = 0f;
        *(float*)((byte*)RCQval + 48 + i * 4) = 0f;
        *(int*)((byte*)RCQval + 240 + i * 8 + 4 * 0) = 0;
        *(int*)((byte*)RCQval + 240 + i * 8 + 4) = 0;
        *(int*)((byte*)RCQval + 336 + i * 4) = 0;
        *(int*)((byte*)RCQval + 384 + i * 4) = 0;
      }
      *(float*)((byte*)RCQval + 96 + i * 4) = RCQ_002EGetNanRatio(P_0, hqData, i);
      *(float*)((byte*)RCQval + 144 + i * 4) = RCQ_002EGetSNR(P_0, (float*)(int)(*(uint*)((byte*)P_0 + 40)));
    }
  }

  internal unsafe static int RCQ_002EConvertTimeToSeg(RCQ* P_0, float TestTime)
  {
    return (int)floor((double)(float)(1.0 * (double)TestTime / 10.0));
  }

  internal unsafe static float RCQ_002EHyperQInterpretation(RCQ* P_0, RCQData* hqData, RCQSummary* RCQval)
  {
    int num = (int)(double)Get_Field(112);
    int num2 = (int)(double)Get_Field(113);
    int num3 = (int)(double)Get_Field(114);
    float num4 = Get_Field(111);
    int num5 = (int)(double)Get_Field(53);
    int num6 = (int)(double)Get_Field(64);
    int num7 = (int)(double)Get_Field(65);
    float result = -1f;
    *(int*)((byte*)RCQval + 452) = -1;
    *(float*)((byte*)RCQval + 456 + 4 * 0) = std_002Enumeric_limits_003Cfloat_003E_002Equiet_NaN();
    *(float*)((byte*)RCQval + 460) = std_002Enumeric_limits_003Cfloat_003E_002Equiet_NaN();
    *(float*)((byte*)RCQval + 456 + 4 * 2) = std_002Enumeric_limits_003Cfloat_003E_002Equiet_NaN();
    bool flag = false;
    bool flag2 = false;
    int num8 = RCQ_002EConvertTimeToSeg(P_0, *(float*)((byte*)P_0 + 96));
    int num9 = RCQ_002EConvertTimeToSeg(P_0, *(float*)((byte*)P_0 + 100));
    if ((double)(*(float*)((byte*)P_0 + 96)) >= (double)(float)num)
    {
      flag = true;
    }
    if ((double)(float)(*(int*)hqData * 10) - (double)(*(float*)((byte*)P_0 + 100)) >= (double)(float)num2)
    {
      flag2 = true;
    }
    int num10 = 0;
    int num11 = 0;
    System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0M_0040M _0024ArrayType_0024_0024_0024BY0M_0040M);
    for (int i = 0; i < 12; i++)
    {
      if (*(int*)((byte*)RCQval + 192 + i * 4) == 1)
      {
        System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY0M_0040M, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY0M_0040M, num10 * 4)) = *(float*)((byte*)RCQval + 48 + i * 4);
        num10++;
      }
      if (*(int*)((byte*)RCQval + 192 + i * 4) == -1 || *(int*)((byte*)RCQval + 192 + i * 4) == -2)
      {
        num11++;
      }
    }
    if (!RCQ_002EisValidTimeFrame(P_0))
    {
      *(int*)((byte*)RCQval + 452) = 13;
      *(float*)((byte*)RCQval + 456 + 4 * 0) = *(int*)((byte*)P_0 + 8 + 4 * 0);
      *(float*)((byte*)RCQval + 460) = *(int*)((byte*)P_0 + 12);
      return result;
    }
    if ((double)(*(float*)((byte*)P_0 + 100)) - (double)(*(float*)((byte*)P_0 + 96)) < (double)(float)num3)
    {
      *(int*)((byte*)RCQval + 452) = 6;
      *(float*)((byte*)RCQval + 456 + 4 * 0) = *(int*)((byte*)P_0 + 8 + 4 * 0);
      *(float*)((byte*)RCQval + 460) = *(int*)((byte*)P_0 + 12);
      return result;
    }
    if (*(int*)((byte*)hqData + 20) - *(int*)((byte*)hqData + 16 + 4 * 0) + 1 > num5)
    {
      *(int*)((byte*)RCQval + 452) = 1;
      *(float*)((byte*)RCQval + 456 + 4 * 0) = (float)((double)num5 + 1.0);
      *(float*)((byte*)RCQval + 460) = *(int*)((byte*)hqData + 20) - *(int*)((byte*)hqData + 16 + 4 * 0) + 1;
      return result;
    }
    if (num10 >= num6)
    {
      *(int*)((byte*)RCQval + 452) = 11;
      Math_003Cfloat_003E_002ESort((float*)(&_0024ArrayType_0024_0024_0024BY0M_0040M), null, num10);
      *(float*)((byte*)RCQval + 456 + 4 * 0) = *(float*)((byte*)P_0 + 72);
      *(float*)((byte*)RCQval + 460) = Math_003Cfloat_003E_002Eround(100.0 * (double)System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY0M_0040M, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY0M_0040M, (num10 - num6) * 4)));
      *(float*)((byte*)RCQval + 456 + 4 * 2) = num10;
      return *(float*)((byte*)RCQval + 460);
    }
    CMedian_003Cfloat_002C0_003E_002EMedianFilter((CMedian_003Cfloat_002C0_003E*)((byte*)P_0 + 136), (float*)(int)(*(uint*)((byte*)hqData + 120)), *(int*)hqData, (float*)(int)(*(uint*)((byte*)P_0 + 32)), -1);
    for (int j = 0; j < *(int*)hqData; j++)
    {
      if ((double)abs((float)((double)(*(float*)(*(int*)((byte*)P_0 + 32) + j * 4)) - (double)(*(float*)(*(int*)((byte*)hqData + 120) + j * 4)))) < 10.0)
      {
        *(float*)(*(int*)((byte*)P_0 + 32) + j * 4) = *(float*)(*(int*)((byte*)hqData + 120) + j * 4);
        if ((double)(*(float*)(*(int*)((byte*)P_0 + 32) + j * 4)) == 0.0)
        {
          *(float*)(*(int*)((byte*)P_0 + 32) + j * 4) = std_002Enumeric_limits_003Cfloat_003E_002Equiet_NaN();
        }
      }
    }
    System.Runtime.CompilerServices.Unsafe.SkipInit(out float num12);
    System.Runtime.CompilerServices.Unsafe.SkipInit(out int num13);
    System.Runtime.CompilerServices.Unsafe.SkipInit(out float num14);
    System.Runtime.CompilerServices.Unsafe.SkipInit(out int num15);
    if (Math_003Cfloat_003E_002EmaxArr((float*)(*(int*)((byte*)P_0 + 32) + num8 * 4), num9 - num8 + 1, &num12, &num13) && Math_003Cfloat_003E_002EminArr((float*)(int)(*(uint*)((byte*)P_0 + 32)), num8, &num14, &num15) && ((byte*)P_0)[134] == 0 && ((double)num12 <= (double)num14 * (1.0 + (double)num4) || (double)num12 < (double)(*(float*)((byte*)P_0 + 104)) * (double)(*(float*)((byte*)hqData + 12))))
    {
      *(int*)((byte*)RCQval + 452) = 2;
      *(float*)((byte*)RCQval + 456 + 4 * 0) = *(float*)(*(int*)((byte*)hqData + 120) + num9 * 4);
      *(float*)((byte*)RCQval + 460) = *(float*)((byte*)hqData + 12);
      *(float*)((byte*)RCQval + 456 + 4 * 2) = (float)((double)(*(float*)(*(int*)((byte*)hqData + 120) + num8 * 4)) * (1.0 + (double)num4));
      return result;
    }
    if (!flag)
    {
      *(int*)((byte*)RCQval + 452) = 3;
      *(float*)((byte*)RCQval + 456 + 4 * 0) = *(float*)((byte*)P_0 + 96);
      *(float*)((byte*)RCQval + 460) = num;
      return result;
    }
    if (!flag2)
    {
      *(int*)((byte*)RCQval + 452) = 4;
      *(float*)((byte*)RCQval + 456 + 4 * 0) = (float)((double)(float)(*(int*)hqData * 10) - (double)(*(float*)((byte*)P_0 + 100)));
      *(float*)((byte*)RCQval + 460) = num2;
      return result;
    }
    if (num10 > num7)
    {
      *(int*)((byte*)RCQval + 452) = 12;
      *(float*)((byte*)RCQval + 456 + 4 * 0) = num10;
      *(float*)((byte*)RCQval + 460) = num7;
      return result;
    }
    if (num10 > 0 && num10 + num11 > num7)
    {
      *(int*)((byte*)RCQval + 452) = 7;
      *(float*)((byte*)RCQval + 456 + 4 * 0) = num10 + num11;
      *(float*)((byte*)RCQval + 460) = num7;
      return result;
    }
    if (num10 == 0 && num10 + num11 > num7 + 1)
    {
      *(int*)((byte*)RCQval + 452) = 7;
      *(float*)((byte*)RCQval + 456 + 4 * 0) = num11;
      *(float*)((byte*)RCQval + 460) = (float)((double)(float)num7 + 1.0);
      return result;
    }
    *(int*)((byte*)RCQval + 452) = 10;
    *(float*)((byte*)RCQval + 456 + 4 * 0) = *(float*)((byte*)P_0 + 72);
    *(float*)((byte*)RCQval + 460) = num10;
    return result;
  }

  internal unsafe static void RCQ_002ECalcRCQ(RCQ* P_0, RCQSummary* RCQval)
  {
    float num = Get_Field(42);
    for (int i = 0; i < 12; i++)
    {
      if (RCQ_002EisValidTimeFrame(P_0) || *(int*)P_0 == 100)
      {
        if ((double)(float)Math_003Cfloat_003E_002Eround((double)(*(float*)((byte*)RCQval + i * 4)) * 10.0) >= 10.0 * (double)(*(float*)((byte*)P_0 + 68)))
        {
          ((byte*)RCQval + 432)[i] = 1;
        }
        else
        {
          ((byte*)RCQval + 432)[i] = 0;
        }
        if (_isnan(*(float*)((byte*)RCQval + 144 + i * 4)) == 1)
        {
          *(int*)((byte*)RCQval + 192 + i * 4) = -1;
        }
        else if ((double)(*(float*)((byte*)RCQval + 144 + i * 4)) >= (double)(*(float*)((byte*)P_0 + 76)) && (double)(float)Math_003Cfloat_003E_002Eround((double)(*(float*)((byte*)RCQval + 48 + i * 4)) * 100.0) >= (double)(*(float*)((byte*)P_0 + 72)) && ((byte*)RCQval + 432)[i] == 1)
        {
          *(int*)((byte*)RCQval + 192 + i * 4) = 1;
        }
        else if (*(int*)P_0 == 100)
        {
          if ((double)(*(float*)((byte*)RCQval + 144 + i * 4)) < (double)(*(float*)((byte*)P_0 + 76)))
          {
            *(int*)((byte*)RCQval + 192 + i * 4) = -1;
          }
          else
          {
            *(int*)((byte*)RCQval + 192 + i * 4) = 0;
          }
        }
        else if ((double)(*(float*)((byte*)RCQval + 144 + i * 4)) < (double)(*(float*)((byte*)P_0 + 76)) || (double)(*(float*)((byte*)RCQval + 96 + i * 4)) > (double)num)
        {
          if (((byte*)P_0)[133] != 0 && (i == 2 || i == 4 || i == 3 || i == 5))
          {
            *(int*)((byte*)RCQval + 192 + i * 4) = 0;
          }
          else
          {
            *(int*)((byte*)RCQval + 192 + i * 4) = -1;
          }
        }
        else
        {
          *(int*)((byte*)RCQval + 192 + i * 4) = 0;
        }
      }
      else
      {
        *(int*)((byte*)RCQval + 192 + i * 4) = 0;
      }
    }
  }

  [return: MarshalAs(UnmanagedType.U1)]
  internal unsafe static bool RCQ_002EisValidTimeFrame(RCQ* P_0)
  {
    if (*(int*)((byte*)P_0 + 12) - *(int*)((byte*)P_0 + 8 + 4 * 0) >= 2)
    {
      return true;
    }
    return false;
  }

  [return: MarshalAs(UnmanagedType.U1)]
  internal unsafe static bool RCQ_002EGetTimeFrame(RCQ* P_0, RCQData* hqData, int GlobalShift)
  {
    int num = (int)(double)Get_Field(51);
    int num2 = (int)(double)Get_Field(52);
    int num3 = 5;
    float num4 = 5f;
    if ((double)(*(float*)((byte*)P_0 + 96)) < 0.0)
    {
      return false;
    }
    int num5 = ((0 <= Math_003Cdouble_003E_002Eround(1.0 * (double)(*(float*)((byte*)P_0 + 96)) / 10.0) + GlobalShift) ? (Math_003Cdouble_003E_002Eround(1.0 * (double)(*(float*)((byte*)P_0 + 96)) / 10.0) + GlobalShift) : 0);
    *(int*)((byte*)P_0 + 16) = num5;
    int num6 = ((0 <= Math_003Cdouble_003E_002Eround(1.0 * ((double)(*(float*)((byte*)P_0 + 96)) + (double)(float)num) / 10.0) + GlobalShift) ? (Math_003Cdouble_003E_002Eround(1.0 * ((double)(*(float*)((byte*)P_0 + 96)) + (double)(float)num) / 10.0) + GlobalShift) : 0);
    *(int*)((byte*)P_0 + 8 + 4 * 0) = num6;
    int num7;
    if ((double)(*(float*)((byte*)P_0 + 100)) < (double)(*(float*)((byte*)P_0 + 96)))
    {
      *(int*)((byte*)P_0 + 12) = *(int*)hqData;
      num7 = *(int*)((byte*)P_0 + 12);
    }
    else
    {
      int num8 = Math_003Cfloat_003E_002Eround((float)(1.0 * ((double)(*(float*)((byte*)P_0 + 100)) + (double)(float)num2) / 10.0));
      int num9 = ((num8 + GlobalShift >= *(int*)hqData) ? (*(int*)hqData) : (num8 + GlobalShift));
      *(int*)((byte*)P_0 + 12) = num9;
      num7 = ((Math_003Cdouble_003E_002Eround(1.0 * (double)(*(float*)((byte*)P_0 + 100)) / 10.0) >= *(int*)hqData) ? (*(int*)hqData) : Math_003Cdouble_003E_002Eround(1.0 * (double)(*(float*)((byte*)P_0 + 100)) / 10.0));
    }
    if ((double)(*(float*)((byte*)hqData + 12)) > 0.0 && *(int*)((byte*)P_0 + 88) != 0)
    {
      float num10 = RCQ_002ECalcTargetHR(P_0, hqData);
      if ((double)num10 > 0.0)
      {
        int num11 = ((*(int*)((byte*)P_0 + 8 + 4 * 0) <= Math_003Cdouble_003E_002Eround(1.0 * (double)(*(float*)((byte*)P_0 + 96)) / 10.0) + GlobalShift) ? (Math_003Cdouble_003E_002Eround(1.0 * (double)(*(float*)((byte*)P_0 + 96)) / 10.0) + GlobalShift) : (*(int*)((byte*)P_0 + 8 + 4 * 0)));
        int num12 = num11;
        bool flag = false;
        int num13 = ((num3 / 2 <= num11) ? num11 : (num3 / 2));
        int num14 = ((num7 >= *(int*)hqData - num3 / 2) ? (*(int*)hqData - num3 / 2) : num7);
        for (int i = num13; i < num14; i++)
        {
          if (flag)
          {
            break;
          }
          float num15 = Math_003Cfloat_003E_002EMedian((float*)(*(int*)((byte*)hqData + 120) + (i - num3 / 2) * 4), num3);
          float num16 = ((!((double)abs((float)((double)(*(float*)(*(int*)((byte*)hqData + 120) + i * 4)) - (double)num15)) > (double)num4)) ? (*(float*)(*(int*)((byte*)hqData + 120) + i * 4)) : num15);
          if ((double)num16 < (double)num10 || _isnan(num16) != 0)
          {
            num12 = i;
          }
          else
          {
            flag = true;
          }
        }
        if (num12 == num7 - 1)
        {
          num12++;
        }
        int num17 = ((num12 + GlobalShift + num2 / 10 >= *(int*)((byte*)P_0 + 12)) ? (*(int*)((byte*)P_0 + 12)) : (num12 + GlobalShift + num2 / 10));
        *(int*)((byte*)P_0 + 12) = num17;
      }
    }
    return RCQ_002EisValidTimeFrame(P_0);
  }

  internal unsafe static void RCQ_002EInitiateRCQ(RCQ* P_0, RCQSummary* RCQval)
  {
    for (int i = 0; i < 12; i++)
    {
      *(float*)((byte*)RCQval + 144 + i * 4) = 0f;
      *(float*)((byte*)RCQval + 48 + i * 4) = 0f;
      *(float*)((byte*)RCQval + 96 + i * 4) = 0f;
      *(float*)((byte*)RCQval + i * 4) = 0f;
      ((byte*)RCQval + 432)[i] = 0;
      *(int*)((byte*)RCQval + 192 + i * 4) = 0;
    }
    *(int*)((byte*)RCQval + 452) = -1;
  }

  internal unsafe static void RCQ_002EInterpolateRCQ(RCQ* P_0, RCQData* hqData, RCQSummary* RCQval)
  {
    for (int i = 0; i < *(int*)hqData; i++)
    {
      *(float*)(*(int*)((byte*)P_0 + 52) + i * 4) = i;
    }
    System.Runtime.CompilerServices.Unsafe.SkipInit(out Interpolation interpolation);
    System.Runtime.CompilerServices.Unsafe.SkipInit(out float num4);
    System.Runtime.CompilerServices.Unsafe.SkipInit(out int num5);
    for (int j = 0; j < 12; j++)
    {
      int num = 0;
      bool flag = true;
      int num2 = -1;
      int num3 = -1;
      if (!((double)(*(float*)((byte*)RCQval + 96 + j * 4)) < 0.5))
      {
        continue;
      }
      for (int k = 0; k < *(int*)hqData; k++)
      {
        if (_isnan(*(float*)(*(int*)((byte*)hqData + 24 + j * 4) + k * 4)) == 0)
        {
          if (num2 == -1)
          {
            num2 = k;
          }
          num3 = k;
          *(float*)(*(int*)((byte*)P_0 + 48) + num * 4) = k;
          *(float*)(*(int*)((byte*)P_0 + 60) + num * 4) = *(float*)(*(int*)((byte*)hqData + 24 + j * 4) + k * 4);
          num++;
        }
      }
      if (num3 - num2 <= 4)
      {
        continue;
      }
      for (int l = 1; l < num; l++)
      {
        if ((double)(*(float*)(*(int*)((byte*)P_0 + 60) + l * 4)) - (double)(*(float*)(*(int*)((byte*)P_0 + 60) + (l - 1) * 4)) > 1.0 || (double)(*(float*)(*(int*)((byte*)P_0 + 60) + l * 4)) - (double)(*(float*)(*(int*)((byte*)P_0 + 60) + (l - 1) * 4)) < -2.0)
        {
          flag = false;
        }
      }
      if (!flag)
      {
        continue;
      }
      Interpolation_002Epcinterp(&interpolation, (float*)(int)(*(uint*)((byte*)P_0 + 48)), (float*)(int)(*(uint*)((byte*)P_0 + 60)), num, (float*)(*(int*)((byte*)P_0 + 52) + num2 * 4), (float*)(*(int*)((byte*)P_0 + 56) + num2 * 4), num3 - num2);
      Math_003Cfloat_003E_002EminArr((float*)(*(int*)((byte*)P_0 + 56) + num2 * 4), num3 - num2, &num4, &num5);
      if ((double)num4 > 0.0)
      {
        for (int m = num2; m < num3; m++)
        {
          *(float*)(*(int*)((byte*)hqData + 24 + j * 4) + m * 4) = *(float*)(*(int*)((byte*)P_0 + 56) + m * 4);
        }
      }
    }
  }

  internal unsafe static float RCQ_002ECalcTargetHR(RCQ* P_0, RCQData* hqData)
  {
    float num = 0f;
    int num2 = RCQ_002EConvertTimeToSeg(P_0, *(float*)((byte*)P_0 + 96));
    int num3 = 0;
    float num4 = 0f;
    for (int i = 0; i < num2; i++)
    {
      if (_isnan(*(float*)(*(int*)((byte*)hqData + 120) + i * 4)) == 0 && (double)(*(float*)(*(int*)((byte*)hqData + 120) + i * 4)) > 0.0)
      {
        num4 = (float)((double)num4 + (double)(*(float*)(*(int*)((byte*)hqData + 120) + i * 4)));
        num3++;
      }
    }
    if (num3 == 0)
    {
      return 0f;
    }
    num = (float)(1.0 * (double)num4 / (double)num3);
    return RCQ_002ECalcTargetHR(P_0, num, *(float*)((byte*)hqData + 12));
  }

  internal unsafe static float RCQ_002ECalcTargetHR(RCQ* P_0, float restHR, float MPHR)
  {
    float num = Get_Field(54);
    if ((double)num > 1.0)
    {
      num = (float)((double)num / 100.0);
    }
    float num2 = (float)((double)MPHR - (double)restHR);
    return (float)((double)restHR + (double)num * (double)num2);
  }

  internal unsafe static void RCQ_002ECalcRelThreshold(RCQ* P_0, RCQData* hqData)
  {
    if ((double)(*(float*)((byte*)hqData + 12)) > 0.0 && *(int*)((byte*)P_0 + 84) > 0)
    {
      System.Runtime.CompilerServices.Unsafe.SkipInit(out float num);
      System.Runtime.CompilerServices.Unsafe.SkipInit(out int num2);
      Math_003Cfloat_003E_002EmaxArr((float*)(int)(*(uint*)((byte*)hqData + 120)), *(int*)hqData, &num, &num2);
      double num3 = (double)num / (0.85 * (double)(*(float*)((byte*)hqData + 12)));
      double num4 = ((!(40.0 > (double)(*(float*)((byte*)P_0 + 72)) * num3 * num3)) ? ((double)(*(float*)((byte*)P_0 + 72)) * num3 * num3) : 40.0);
      float num5 = (float)num4;
      float num6 = ((!((double)(*(float*)((byte*)P_0 + 72)) < (double)num5)) ? num5 : (*(float*)((byte*)P_0 + 72)));
      *(float*)((byte*)P_0 + 72) = num6;
      float num7 = ((!((double)(*(float*)((byte*)P_0 + 104)) < 0.800000011920929)) ? 0.8f : (*(float*)((byte*)P_0 + 104)));
      *(float*)((byte*)P_0 + 104) = num7;
    }
    float num8 = Get_Field(62);
    if ((double)(*(float*)((byte*)hqData + 12)) > 0.0 && (double)(*(float*)((byte*)P_0 + 120)) > 0.0 && (double)(*(float*)((byte*)P_0 + 120)) < 120.0 && (double)(*(float*)((byte*)P_0 + 124)) >= (double)num8)
    {
      float num9 = (float)(220.0 - (double)(*(float*)((byte*)hqData + 12)) - (double)(*(float*)((byte*)P_0 + 120)));
      *(float*)((byte*)P_0 + 72) = (float)((double)(*(float*)((byte*)P_0 + 72)) - ((double)(*(float*)((byte*)P_0 + 124)) - (double)num8) * (1.0 / (1.0 + exp((double)(0f - *(float*)((byte*)P_0 + 128)) * (double)num9)) - 1.0));
    }
  }

  internal unsafe static void RCQ_002EBuildSNRArray(RCQ* P_0, RCQData* hqData, int LeadInd, float* SNRArr)
  {
    for (int i = 0; i < *(int*)hqData; i++)
    {
      *(float*)((byte*)SNRArr + i * 4) = (float)((double)(*(float*)(*(int*)((byte*)hqData + 24 + LeadInd * 4) + i * 4)) / (double)(*(float*)(*(int*)((byte*)hqData + 72 + LeadInd * 4) + i * 4)));
      if ((double)(*(float*)(*(int*)((byte*)hqData + 72 + LeadInd * 4) + i * 4)) > (double)(*(float*)((byte*)P_0 + 80)))
      {
        *(float*)(*(int*)((byte*)hqData + 24 + LeadInd * 4) + i * 4) = std_002Enumeric_limits_003Cfloat_003E_002Equiet_NaN();
      }
      if (((byte*)P_0)[92] != 0)
      {
        double num = ((!(0.01 > (double)(*(float*)(*(int*)((byte*)hqData + 24 + LeadInd * 4) + i * 4)) - (double)(*(float*)(*(int*)((byte*)hqData + 72 + LeadInd * 4) + i * 4)))) ? ((double)(*(float*)(*(int*)((byte*)hqData + 24 + LeadInd * 4) + i * 4)) - (double)(*(float*)(*(int*)((byte*)hqData + 72 + LeadInd * 4) + i * 4))) : 0.01);
        *(float*)(*(int*)((byte*)hqData + 24 + LeadInd * 4) + i * 4) = (float)num;
      }
    }
  }

  internal unsafe static int RCQ_002EBuildDiffArray(RCQ* P_0, RCQData* hqData, int LeadInd, int shift, float* diffArr)
  {
    int num = shift + (int)floor((double)(*(float*)((byte*)P_0 + 96)) / 10.0);
    int num2 = 0;
    System.Runtime.CompilerServices.Unsafe.SkipInit(out float num4);
    System.Runtime.CompilerServices.Unsafe.SkipInit(out int num5);
    for (int i = *(int*)((byte*)P_0 + 8 + 4 * 0); i < *(int*)((byte*)P_0 + 12); i++)
    {
      *(int*)(*(int*)((byte*)P_0 + 44) + num2 * 4) = -1;
      int num3 = ((i <= shift - *(int*)((byte*)P_0 + 28) + (int)floor((double)(*(float*)((byte*)P_0 + 96)) / 10.0)) ? (shift - *(int*)((byte*)P_0 + 28) + (int)floor((double)(*(float*)((byte*)P_0 + 96)) / 10.0)) : i);
      int len = *(int*)((byte*)P_0 + 12) - num3 + 1;
      if (Math_003Cfloat_003E_002EminArr((float*)(*(int*)((byte*)hqData + 24 + LeadInd * 4) + num3 * 4), len, &num4, &num5))
      {
        *(float*)((byte*)diffArr + num2 * 4) = (float)((double)(*(float*)(*(int*)((byte*)hqData + 24 + LeadInd * 4) + i * 4)) - (double)num4);
        *(int*)(*(int*)((byte*)P_0 + 44) + num2 * 4) = num3 + num5;
      }
      else
      {
        *(float*)((byte*)diffArr + num2 * 4) = 0f;
      }
      num2++;
    }
    return num2;
  }

  internal unsafe static float RCQ_002EGetNanRatio(RCQ* P_0, RCQData* hqData, int LeadInd)
  {
    int num = *(int*)((byte*)P_0 + 12) - *(int*)((byte*)P_0 + 8 + 4 * 0) + 1;
    int num2 = 0;
    for (int i = *(int*)((byte*)P_0 + 8 + 4 * 0); i < *(int*)((byte*)P_0 + 12); i++)
    {
      if (_isnan(*(float*)(*(int*)((byte*)hqData + 24 + LeadInd * 4) + i * 4)) == 1)
      {
        num2++;
      }
    }
    return (float)(1.0 * (double)num2 / (double)num);
  }

  internal unsafe static float RCQ_002EGetSNR(RCQ* P_0, float* snrArr)
  {
    float num = std_002Enumeric_limits_003Cfloat_003E_002Equiet_NaN();
    System.Runtime.CompilerServices.Unsafe.SkipInit(out int num2);
    if (!Math_003Cfloat_003E_002EmaxArr(snrArr, *(int*)((byte*)P_0 + 12), &num, &num2))
    {
      num = std_002Enumeric_limits_003Cfloat_003E_002Equiet_NaN();
    }
    if (_isnan(num) == 1 || *(int*)((byte*)P_0 + 8 + 4 * 0) < 2)
    {
      num2 = 0;
      bool flag = false;
      while (!flag && num2 < *(int*)((byte*)P_0 + 12))
      {
        if (_isnan(*(float*)((byte*)snrArr + num2 * 4)) == 0)
        {
          num = *(float*)((byte*)snrArr + num2 * 4);
          flag = true;
        }
        num2++;
      }
    }
    return num;
  }

  internal unsafe static int RCQ_002EExtendTimeFrame(RCQ* P_0, RCQData* hqData, RCQSummary* RCQval)
  {
    int num = (int)(0.85 * (double)(*(float*)((byte*)hqData + 12)));
    float* ptr = (float*)(int)(*(uint*)((byte*)hqData + 120));
    int num2 = -1;
    int num3 = *(int*)((byte*)P_0 + 16);
    int num4 = ((0 <= Math_003Cdouble_003E_002Eround(1.0 * (double)(*(float*)((byte*)P_0 + 100)) / 10.0)) ? Math_003Cdouble_003E_002Eround(1.0 * (double)(*(float*)((byte*)P_0 + 100)) / 10.0) : 0);
    System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY01M _0024ArrayType_0024_0024_0024BY01M);
    if (!Math_003Cfloat_003E_002ELinearFit((float*)((byte*)ptr + num3 * 4), num4 - num3, (float*)(&_0024ArrayType_0024_0024_0024BY01M)))
    {
      return -1;
    }
    num2 = num3 + (int)(1.0 * ((double)(float)num - (double)System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY01M, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY01M, 4))) / (double)System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY01M, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY01M, 4 * 0)));
    if (num2 - num4 > 18)
    {
      num2 = num4 + 18;
    }
    for (int i = 0; i < 12; i++)
    {
      if (*(int*)((byte*)RCQval + 192 + i * 4) != 0)
      {
        continue;
      }
      int num5 = *(int*)((byte*)RCQval + 240 + i * 8 + 4 * 0);
      if (Math_003Cfloat_003E_002ELinearFit((float*)(*(int*)((byte*)hqData + 24 + i * 4) + num5 * 4), num4 - num5, (float*)(&_0024ArrayType_0024_0024_0024BY01M)))
      {
        float num6 = (float)((double)System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY01M, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY01M, 4 * 0)) * (double)(float)(num2 - num3) + (double)System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY01M, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY01M, 4)));
        if ((double)num6 < 0.0)
        {
          num6 = 0f;
        }
        float num7 = (float)((double)(*(float*)(*(int*)((byte*)hqData + 24 + i * 4) + num5 * 4)) - (double)num6);
        float num8 = (float)(1.0 - (double)num6 / (double)(*(float*)(*(int*)((byte*)hqData + 24 + i * 4) + num5 * 4)));
        if ((double)num7 > (double)(*(float*)((byte*)RCQval + i * 4)))
        {
          *(float*)((byte*)RCQval + i * 4) = num7;
        }
        if ((double)num8 > (double)(*(float*)((byte*)RCQval + 48 + i * 4)))
        {
          *(float*)((byte*)RCQval + 48 + i * 4) = num8;
        }
      }
    }
    return 1;
  }

  internal unsafe static void RCQ_002EDetectSupineStand(RCQ* P_0, RCQData* hqData, RCQSummary* RCQval)
  {
    int num = (int)(double)Get_Field(183);
    int num2 = (int)(double)Get_Field(184);
    float num3 = Get_Field(185);
    bool flag = ((num > 0 && num2 > 0 && (double)num3 > 0.0) ? true : false);
    bool flag2 = flag;
    if (!flag2)
    {
      return;
    }
    System.Runtime.CompilerServices.Unsafe.SkipInit(out float num4);
    System.Runtime.CompilerServices.Unsafe.SkipInit(out int num5);
    for (int i = 0; i < 12; i++)
    {
      if (*(int*)((byte*)RCQval + 240 + i * 8 + 4 * 0) - *(int*)((byte*)P_0 + 8 + 4 * 0) < num && Math_003Cfloat_003E_002EminArr((float*)(*(int*)((byte*)hqData + 24 + i * 4) + *(int*)((byte*)RCQval + 240 + i * 8 + 4 * 0) * 4), num2, &num4, &num5) && ((double)(*(float*)(*(int*)((byte*)hqData + 24 + i * 4) + *(int*)((byte*)RCQval + 240 + i * 8 + 4 * 0) * 4)) - (double)num4) / (double)(*(float*)(*(int*)((byte*)hqData + 24 + i * 4) + *(int*)((byte*)RCQval + 240 + i * 8 + 4 * 0) * 4)) >= (double)num3)
      {
        *(int*)((byte*)RCQval + 192 + i * 4) = -2;
      }
    }
    RCQ_002EHyperQInterpretation(P_0, hqData, RCQval);
  }

