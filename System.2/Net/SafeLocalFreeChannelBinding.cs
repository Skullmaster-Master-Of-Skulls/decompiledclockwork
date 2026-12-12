using System;
using System.Security;
using System.Security.Authentication.ExtendedProtection;

namespace System.Net
{
	// Token: 0x02000202 RID: 514
	[SuppressUnmanagedCodeSecurity]
	internal class SafeLocalFreeChannelBinding : ChannelBinding
	{
		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06001348 RID: 4936 RVA: 0x00065C80 File Offset: 0x00063E80
		public override int Size
		{
			get
			{
				return this.size;
			}
		}

		// Token: 0x06001349 RID: 4937 RVA: 0x00065C88 File Offset: 0x00063E88
		public static SafeLocalFreeChannelBinding LocalAlloc(int cb)
		{
			SafeLocalFreeChannelBinding safeLocalFreeChannelBinding = UnsafeNclNativeMethods.SafeNetHandles.LocalAllocChannelBinding(0, (UIntPtr)((ulong)((long)cb)));
			if (safeLocalFreeChannelBinding.IsInvalid)
			{
				safeLocalFreeChannelBinding.SetHandleAsInvalid();
				throw new OutOfMemoryException();
			}
			safeLocalFreeChannelBinding.size = cb;
			return safeLocalFreeChannelBinding;
		}

		// Token: 0x0600134A RID: 4938 RVA: 0x00065CBF File Offset: 0x00063EBF
		protected override bool ReleaseHandle()
		{
			return UnsafeNclNativeMethods.SafeNetHandles.LocalFree(this.handle) == IntPtr.Zero;
		}

		// Token: 0x04001543 RID: 5443
		private const int LMEM_FIXED = 0;

		// Token: 0x04001544 RID: 5444
		private int size;
	}
}
