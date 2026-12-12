using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;

// Token: 0x02000009 RID: 9
[CLSCompliant(false)]
internal class NativeOledbWrapper
{
	// Token: 0x06000072 RID: 114 RVA: 0x001D5D04 File Offset: 0x001D5104
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal unsafe static int IChapteredRowsetReleaseChapter(IntPtr ptr, IntPtr chapter)
	{
		int num = -2147418113;
		uint num2 = 0U;
		ulong num3 = chapter.ToPointer();
		IChapteredRowset* ptr2 = null;
		IUnknown* ptr3 = (IUnknown*)ptr.ToPointer();
		RuntimeHelpers.PrepareConstrainedRegions();
		try
		{
		}
		finally
		{
			num = calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.IntPtr,_GUID modopt(System.Runtime.CompilerServices.IsConst)* modopt(System.Runtime.CompilerServices.IsImplicitlyDereferenced),System.Void**), ptr3, ref <Module>.IID_IChapteredRowset, (void**)(&ptr2), (IntPtr)(*(*(long*)ptr3)));
			if (null != ptr2)
			{
				num = calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.IntPtr,System.UInt64,System.UInt32 modopt(System.Runtime.CompilerServices.IsLong)*), ptr2, num3, (uint*)(&num2), (IntPtr)(*(*(long*)ptr2 + 32L)));
				IChapteredRowset* ptr4 = ptr2;
				uint num4 = calli(System.UInt32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.IntPtr), ptr4, (IntPtr)(*(*(long*)ptr4 + 16L)));
			}
		}
		return num;
	}

	// Token: 0x06000073 RID: 115 RVA: 0x001D5D88 File Offset: 0x001D5188
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal unsafe static int ITransactionAbort(IntPtr ptr)
	{
		int num = -2147418113;
		ITransactionLocal* ptr2 = null;
		IUnknown* ptr3 = (IUnknown*)ptr.ToPointer();
		RuntimeHelpers.PrepareConstrainedRegions();
		try
		{
		}
		finally
		{
			num = calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.IntPtr,_GUID modopt(System.Runtime.CompilerServices.IsConst)* modopt(System.Runtime.CompilerServices.IsImplicitlyDereferenced),System.Void**), ptr3, ref <Module>.IID_ITransactionLocal, (void**)(&ptr2), (IntPtr)(*(*(long*)ptr3)));
			if (null != ptr2)
			{
				num = calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.IntPtr,BOID*,System.Int32,System.Int32), ptr2, null, 0, 0, (IntPtr)(*(*(long*)ptr2 + 32L)));
				ITransactionLocal* ptr4 = ptr2;
				uint num2 = calli(System.UInt32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.IntPtr), ptr4, (IntPtr)(*(*(long*)ptr4 + 16L)));
			}
		}
		return num;
	}

	// Token: 0x06000074 RID: 116 RVA: 0x001D5E04 File Offset: 0x001D5204
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal unsafe static int ITransactionCommit(IntPtr ptr)
	{
		int num = -2147418113;
		ITransactionLocal* ptr2 = null;
		IUnknown* ptr3 = (IUnknown*)ptr.ToPointer();
		RuntimeHelpers.PrepareConstrainedRegions();
		try
		{
		}
		finally
		{
			num = calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.IntPtr,_GUID modopt(System.Runtime.CompilerServices.IsConst)* modopt(System.Runtime.CompilerServices.IsImplicitlyDereferenced),System.Void**), ptr3, ref <Module>.IID_ITransactionLocal, (void**)(&ptr2), (IntPtr)(*(*(long*)ptr3)));
			if (null != ptr2)
			{
				num = calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.IntPtr,System.Int32,System.UInt32 modopt(System.Runtime.CompilerServices.IsLong),System.UInt32 modopt(System.Runtime.CompilerServices.IsLong)), ptr2, 0, 2, 0, (IntPtr)(*(*(long*)ptr2 + 24L)));
				ITransactionLocal* ptr4 = ptr2;
				uint num2 = calli(System.UInt32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.IntPtr), ptr4, (IntPtr)(*(*(long*)ptr4 + 16L)));
			}
		}
		return num;
	}

	// Token: 0x06000075 RID: 117 RVA: 0x001D5E7C File Offset: 0x001D527C
	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool MemoryCompare(IntPtr buf1, IntPtr buf2, int count)
	{
		Debug.Assert(buf1 != buf2, "buf1 and buf2 are the same");
		byte b;
		if (buf1.ToInt64() >= buf2.ToInt64() && buf2.ToInt64() + (long)count > buf1.ToInt64())
		{
			b = 0;
		}
		else
		{
			b = 1;
		}
		Debug.Assert(b != 0, "overlapping region buf1");
		byte b2;
		if (buf2.ToInt64() >= buf1.ToInt64() && buf1.ToInt64() + (long)count > buf2.ToInt64())
		{
			b2 = 0;
		}
		else
		{
			b2 = 1;
		}
		Debug.Assert(b2 != 0, "overlapping region buf2");
		byte b3 = ((0 <= count) ? 1 : 0);
		Debug.Assert(b3 != 0, "negative count");
		ulong num = (ulong)((long)count);
		void* ptr = buf2.ToPointer();
		void* ptr2 = buf1.ToPointer();
		int num2;
		if (num != 0UL)
		{
			sbyte b4 = *(sbyte*)ptr2;
			sbyte b5 = *(sbyte*)ptr;
			if (b4 >= b5)
			{
				while (b4 <= b5)
				{
					if (num == 1UL)
					{
						goto IL_00E1;
					}
					num -= 1UL;
					ptr2 = (void*)((byte*)ptr2 + 1L);
					ptr = (void*)((byte*)ptr + 1L);
					b4 = *(sbyte*)ptr2;
					b5 = *(sbyte*)ptr;
					if (b4 < b5)
					{
						break;
					}
				}
			}
			num2 = 1;
			goto IL_00E4;
		}
		IL_00E1:
		num2 = 0;
		IL_00E4:
		return (byte)num2 != 0;
	}

	// Token: 0x06000076 RID: 118 RVA: 0x001D5F70 File Offset: 0x001D5370
	internal static void MemoryCopy(IntPtr dst, IntPtr src, int count)
	{
		Debug.Assert(dst != src, "dst and src are the same");
		byte b;
		if (dst.ToInt64() >= src.ToInt64() && src.ToInt64() + (long)count > dst.ToInt64())
		{
			b = 0;
		}
		else
		{
			b = 1;
		}
		Debug.Assert(b != 0, "overlapping region dst");
		byte b2;
		if (src.ToInt64() >= dst.ToInt64() && dst.ToInt64() + (long)count > src.ToInt64())
		{
			b2 = 0;
		}
		else
		{
			b2 = 1;
		}
		Debug.Assert(b2 != 0, "overlapping region src");
		byte b3 = ((0 <= count) ? 1 : 0);
		Debug.Assert(b3 != 0, "negative count");
		cpblk(dst.ToPointer(), src.ToPointer(), (long)count);
	}

	// Token: 0x0400006B RID: 107
	internal static int SizeOfPROPVARIANT = 24;
}
