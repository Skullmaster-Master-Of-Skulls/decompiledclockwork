using System;
using System.Runtime.InteropServices;

namespace System.Web.Hosting
{
	// Token: 0x0200078D RID: 1933
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("A0BBBDFF-5AF5-42E3-9753-34441F764A6B")]
	[ComImport]
	internal interface ICustomRuntimeManager
	{
		// Token: 0x06005C7F RID: 23679
		[return: MarshalAs(UnmanagedType.Interface)]
		ICustomRuntimeRegistrationToken Register([MarshalAs(UnmanagedType.Interface)] [In] ICustomRuntime customRuntime);
	}
}
