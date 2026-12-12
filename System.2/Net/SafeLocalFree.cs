using System;
using System.Security;
using Microsoft.Win32.SafeHandles;

namespace System.Net
{
	// Token: 0x020001F1 RID: 497
	[SuppressUnmanagedCodeSecurity]
	internal sealed class SafeLocalFree : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x060012F1 RID: 4849 RVA: 0x00064054 File Offset: 0x00062254
		private SafeLocalFree()
			: base(true)
		{
		}

		// Token: 0x060012F2 RID: 4850 RVA: 0x0006405D File Offset: 0x0006225D
		private SafeLocalFree(bool ownsHandle)
			: base(ownsHandle)
		{
		}

		// Token: 0x060012F3 RID: 4851 RVA: 0x00064068 File Offset: 0x00062268
		public static SafeLocalFree LocalAlloc(int cb)
		{
			SafeLocalFree safeLocalFree = UnsafeNclNativeMethods.SafeNetHandles.LocalAlloc(0, (UIntPtr)((ulong)((long)cb)));
			if (safeLocalFree.IsInvalid)
			{
				safeLocalFree.SetHandleAsInvalid();
				throw new OutOfMemoryException();
			}
			return safeLocalFree;
		}

		// Token: 0x060012F4 RID: 4852 RVA: 0x00064098 File Offset: 0x00062298
		protected override bool ReleaseHandle()
		{
			return UnsafeNclNativeMethods.SafeNetHandles.LocalFree(this.handle) == IntPtr.Zero;
		}

		// Token: 0x04001523 RID: 5411
		private const int LMEM_FIXED = 0;

		// Token: 0x04001524 RID: 5412
		private const int NULL = 0;

		// Token: 0x04001525 RID: 5413
		public static SafeLocalFree Zero = new SafeLocalFree(false);
	}
}
