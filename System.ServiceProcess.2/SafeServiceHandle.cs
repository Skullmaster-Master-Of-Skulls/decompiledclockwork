using System;
using System.ServiceProcess;
using Microsoft.Win32.SafeHandles;

// Token: 0x02000002 RID: 2
internal class SafeServiceHandle : SafeHandleZeroOrMinusOneIsInvalid
{
	// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
	internal SafeServiceHandle(IntPtr handle, bool ownsHandle)
		: base(ownsHandle)
	{
		base.SetHandle(handle);
	}

	// Token: 0x06000002 RID: 2 RVA: 0x00002060 File Offset: 0x00000260
	protected override bool ReleaseHandle()
	{
		return SafeNativeMethods.CloseServiceHandle(this.handle);
	}
}
