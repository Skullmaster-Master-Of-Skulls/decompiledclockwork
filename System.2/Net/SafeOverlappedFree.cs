using System;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace System.Net
{
	// Token: 0x020001F3 RID: 499
	[ComVisible(false)]
	internal sealed class SafeOverlappedFree : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x060012F9 RID: 4857 RVA: 0x000640E5 File Offset: 0x000622E5
		private SafeOverlappedFree()
			: base(true)
		{
		}

		// Token: 0x060012FA RID: 4858 RVA: 0x000640EE File Offset: 0x000622EE
		private SafeOverlappedFree(bool ownsHandle)
			: base(ownsHandle)
		{
		}

		// Token: 0x060012FB RID: 4859 RVA: 0x000640F8 File Offset: 0x000622F8
		public static SafeOverlappedFree Alloc()
		{
			SafeOverlappedFree safeOverlappedFree = UnsafeNclNativeMethods.SafeNetHandlesSafeOverlappedFree.LocalAlloc(64, (UIntPtr)((ulong)((long)Win32.OverlappedSize)));
			if (safeOverlappedFree.IsInvalid)
			{
				safeOverlappedFree.SetHandleAsInvalid();
				throw new OutOfMemoryException();
			}
			return safeOverlappedFree;
		}

		// Token: 0x060012FC RID: 4860 RVA: 0x00064130 File Offset: 0x00062330
		public static SafeOverlappedFree Alloc(SafeCloseSocket socketHandle)
		{
			SafeOverlappedFree safeOverlappedFree = SafeOverlappedFree.Alloc();
			safeOverlappedFree._socketHandle = socketHandle;
			return safeOverlappedFree;
		}

		// Token: 0x060012FD RID: 4861 RVA: 0x0006414C File Offset: 0x0006234C
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public void Close(bool resetOwner)
		{
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
			}
			finally
			{
				if (resetOwner)
				{
					this._socketHandle = null;
				}
				base.Close();
			}
		}

		// Token: 0x060012FE RID: 4862 RVA: 0x00064184 File Offset: 0x00062384
		protected override bool ReleaseHandle()
		{
			SafeCloseSocket socketHandle = this._socketHandle;
			if (socketHandle != null && !socketHandle.IsInvalid)
			{
				socketHandle.Dispose();
			}
			return UnsafeNclNativeMethods.SafeNetHandles.LocalFree(this.handle) == IntPtr.Zero;
		}

		// Token: 0x04001526 RID: 5414
		private const int LPTR = 64;

		// Token: 0x04001527 RID: 5415
		internal static readonly SafeOverlappedFree Zero = new SafeOverlappedFree(false);

		// Token: 0x04001528 RID: 5416
		private SafeCloseSocket _socketHandle;
	}
}
