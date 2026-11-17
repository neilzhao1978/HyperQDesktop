using System;
using System.Runtime.InteropServices;

namespace AlgorithmInterface
{
    /// <summary>
    /// Unmanaged memory for the pointers the adaptor API hands out (<c>float*</c>, <c>bool*</c>, ...). The analyzers
    /// keep such a pointer while they copy from it, so the memory must not move: it is allocated once and freed
    /// with its owner. Zero-filled.
    /// </summary>
    internal sealed class NativeBuffer : IDisposable
    {
        private IntPtr _memory;
        public readonly int Bytes;

        public NativeBuffer(int bytes)
        {
            Bytes = Math.Max(bytes, 1);
            _memory = Marshal.AllocHGlobal(Bytes);
            Clear();
        }

        public IntPtr Pointer { get { return _memory; } }

        public unsafe void Clear()
        {
            byte* p = (byte*)_memory;
            for (int i = 0; i < Bytes; i++) p[i] = 0;
        }

        public void Dispose()
        {
            if (_memory != IntPtr.Zero)
            {
                Marshal.FreeHGlobal(_memory);
                _memory = IntPtr.Zero;
            }
            GC.SuppressFinalize(this);
        }

        ~NativeBuffer()
        {
            if (_memory != IntPtr.Zero) Marshal.FreeHGlobal(_memory);
        }
    }

    /// <summary>A fixed array of float arrays in unmanaged memory, with a table of their pointers (<c>float**</c>).</summary>
    internal sealed class NativeFloatArrays : IDisposable
    {
        private readonly NativeBuffer _values;
        private readonly NativeBuffer _table;
        public readonly int Count, Length;

        public unsafe NativeFloatArrays(int count, int length)
        {
            Count = count;
            Length = length;
            _values = new NativeBuffer(count * length * sizeof(float));
            _table = new NativeBuffer(count * IntPtr.Size);
            float** table = (float**)_table.Pointer;
            for (int i = 0; i < count; i++) table[i] = (float*)_values.Pointer + i * length;
        }

        public unsafe float* this[int index] { get { return (float*)_values.Pointer + index * Length; } }

        public unsafe float** Table { get { return (float**)_table.Pointer; } }

        public unsafe void Fill(int index, float value)
        {
            float* p = this[index];
            for (int i = 0; i < Length; i++) p[i] = value;
        }

        public void Clear() { _values.Clear(); }

        public void Dispose()
        {
            _values.Dispose();
            _table.Dispose();
        }
    }
}
