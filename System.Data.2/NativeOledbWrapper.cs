using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

// Token: 0x0200000B RID: 11
[CLSCompliant(false)]
internal class NativeOledbWrapper
{
	// Token: 0x0600008F RID: 143 RVA: 0x00004084 File Offset: 0x00003484
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[HandleProcessCorruptedStateExceptions]
	[ResourceExposure(ResourceScope.None)]
	internal unsafe static int IChapteredRowsetReleaseChapter(IntPtr ptr, IntPtr chapter)
	{
		int num = -2147418113;
		uint num2 = 0;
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
				num = calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.IntPtr,System.UInt64,System.UInt32 modopt(System.Runtime.CompilerServices.IsLong)*), ptr2, num3, &num2, (IntPtr)(*(*(long*)ptr2 + 32L)));
				IChapteredRowset* ptr4 = ptr2;
				uint num4 = calli(System.UInt32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.IntPtr), ptr4, (IntPtr)(*(*(long*)ptr4 + 16L)));
			}
		}
		return num;
	}

	// Token: 0x06000090 RID: 144 RVA: 0x00004108 File Offset: 0x00003508
	[ResourceExposure(ResourceScope.None)]
	[HandleProcessCorruptedStateExceptions]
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

	// Token: 0x06000091 RID: 145 RVA: 0x00004184 File Offset: 0x00003584
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[HandleProcessCorruptedStateExceptions]
	[ResourceExposure(ResourceScope.None)]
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

	// Token: 0x06000092 RID: 146 RVA: 0x000041FC File Offset: 0x000035FC
	[ResourceExposure(ResourceScope.None)]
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
		int num3;
		if (num != 0UL)
		{
			byte b4 = *(byte*)ptr2;
			byte b5 = *(byte*)ptr;
			if (b4 >= b5)
			{
				long num2 = (long)(ptr2 - ptr);
				while (b4 <= b5)
				{
					if (num == 1UL)
					{
						goto IL_00E2;
					}
					num -= 1UL;
					ptr = (void*)((byte*)ptr + 1L);
					b4 = num2[(byte*)ptr];
					b5 = *(byte*)ptr;
					if (b4 < b5)
					{
						break;
					}
				}
			}
			num3 = 1;
			goto IL_00E5;
		}
		IL_00E2:
		num3 = 0;
		IL_00E5:
		return (byte)num3 != 0;
	}

	// Token: 0x06000093 RID: 147 RVA: 0x000042F4 File Offset: 0x000036F4
	[ResourceExposure(ResourceScope.None)]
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

	// Token: 0x0400008F RID: 143
	internal static int SizeOfPROPVARIANT = 24;
}
