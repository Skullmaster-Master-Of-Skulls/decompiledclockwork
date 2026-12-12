using System;

namespace System.Web.Hosting
{
	// Token: 0x020007C1 RID: 1985
	internal class RecyclableArrayHelper
	{
		// Token: 0x06005F1A RID: 24346 RVA: 0x00148254 File Offset: 0x00146454
		internal static int[] GetIntegerArray(int minimumLength)
		{
			if (minimumLength <= 128)
			{
				return (int[])RecyclableArrayHelper.s_IntegerArrayAllocator.GetBuffer();
			}
			return new int[minimumLength];
		}

		// Token: 0x06005F1B RID: 24347 RVA: 0x00148274 File Offset: 0x00146474
		internal static IntPtr[] GetIntPtrArray(int minimumLength)
		{
			if (minimumLength <= 128)
			{
				return (IntPtr[])RecyclableArrayHelper.s_IntPtrArrayAllocator.GetBuffer();
			}
			return new IntPtr[minimumLength];
		}

		// Token: 0x06005F1C RID: 24348 RVA: 0x00148294 File Offset: 0x00146494
		internal static void ReuseIntegerArray(int[] array)
		{
			if (array != null && array.Length == 128)
			{
				RecyclableArrayHelper.s_IntegerArrayAllocator.ReuseBuffer(array);
			}
		}

		// Token: 0x06005F1D RID: 24349 RVA: 0x001482AE File Offset: 0x001464AE
		internal static void ReuseIntPtrArray(IntPtr[] array)
		{
			if (array != null && array.Length == 128)
			{
				RecyclableArrayHelper.s_IntPtrArrayAllocator.ReuseBuffer(array);
			}
		}

		// Token: 0x04003192 RID: 12690
		private const int ARRAY_SIZE = 128;

		// Token: 0x04003193 RID: 12691
		private const int MAX_FREE_ARRAYS = 64;

		// Token: 0x04003194 RID: 12692
		private static IntegerArrayAllocator s_IntegerArrayAllocator = new IntegerArrayAllocator(128, 64);

		// Token: 0x04003195 RID: 12693
		private static IntPtrArrayAllocator s_IntPtrArrayAllocator = new IntPtrArrayAllocator(128, 64);
	}
}
