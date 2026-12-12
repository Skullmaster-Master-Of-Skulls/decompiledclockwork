using System;
using System.Threading;

namespace System.Net
{
	// Token: 0x0200020A RID: 522
	internal sealed class Semaphore : WaitHandle
	{
		// Token: 0x06001373 RID: 4979 RVA: 0x00066594 File Offset: 0x00064794
		internal Semaphore(int initialCount, int maxCount)
		{
			lock (this)
			{
				this.Handle = UnsafeNclNativeMethods.CreateSemaphore(IntPtr.Zero, initialCount, maxCount, IntPtr.Zero);
			}
		}

		// Token: 0x06001374 RID: 4980 RVA: 0x000665E8 File Offset: 0x000647E8
		internal bool ReleaseSemaphore()
		{
			return UnsafeNclNativeMethods.ReleaseSemaphore(this.Handle, 1, IntPtr.Zero);
		}
	}
}
