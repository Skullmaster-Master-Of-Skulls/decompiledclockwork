using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Services;

namespace System.Data.ProviderBase
{
	// Token: 0x0200024F RID: 591
	internal class WrappedIUnknown : SafeHandle
	{
		// Token: 0x06002075 RID: 8309 RVA: 0x00280678 File Offset: 0x0027FA78
		internal WrappedIUnknown()
			: base(IntPtr.Zero, true)
		{
		}

		// Token: 0x06002076 RID: 8310 RVA: 0x00280698 File Offset: 0x0027FA98
		internal WrappedIUnknown(object unknown)
			: this()
		{
			if (unknown != null)
			{
				RuntimeHelpers.PrepareConstrainedRegions();
				try
				{
				}
				finally
				{
					this.handle = Marshal.GetIUnknownForObject(unknown);
				}
			}
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06002077 RID: 8311 RVA: 0x002806E8 File Offset: 0x0027FAE8
		public override bool IsInvalid
		{
			get
			{
				return IntPtr.Zero == this.handle;
			}
		}

		// Token: 0x06002078 RID: 8312 RVA: 0x00280708 File Offset: 0x0027FB08
		internal object ComWrapper()
		{
			object obj = null;
			bool flag = false;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				base.DangerousAddRef(ref flag);
				IntPtr intPtr = base.DangerousGetHandle();
				obj = EnterpriseServicesHelper.WrapIUnknownWithComObject(intPtr);
			}
			finally
			{
				if (flag)
				{
					base.DangerousRelease();
				}
			}
			return obj;
		}

		// Token: 0x06002079 RID: 8313 RVA: 0x00280768 File Offset: 0x0027FB68
		protected override bool ReleaseHandle()
		{
			IntPtr handle = this.handle;
			this.handle = IntPtr.Zero;
			if (IntPtr.Zero != handle)
			{
				Marshal.Release(handle);
			}
			return true;
		}
	}
}
