using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Services;

namespace System.Data.ProviderBase
{
	// Token: 0x020002CE RID: 718
	internal class WrappedIUnknown : SafeHandle
	{
		// Token: 0x06002B50 RID: 11088 RVA: 0x0011D674 File Offset: 0x0011CA74
		internal WrappedIUnknown()
			: base(IntPtr.Zero, true)
		{
		}

		// Token: 0x06002B51 RID: 11089 RVA: 0x0011D690 File Offset: 0x0011CA90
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

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x06002B52 RID: 11090 RVA: 0x0011D6D8 File Offset: 0x0011CAD8
		public override bool IsInvalid
		{
			get
			{
				return IntPtr.Zero == this.handle;
			}
		}

		// Token: 0x06002B53 RID: 11091 RVA: 0x0011D6F8 File Offset: 0x0011CAF8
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

		// Token: 0x06002B54 RID: 11092 RVA: 0x0011D750 File Offset: 0x0011CB50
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
