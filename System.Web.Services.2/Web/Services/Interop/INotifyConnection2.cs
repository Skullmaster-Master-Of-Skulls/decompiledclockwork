using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Web.Services.Interop
{
	// Token: 0x02000132 RID: 306
	[Guid("1AF04045-6659-4aaa-9F4B-2741AC56224B")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	internal interface INotifyConnection2
	{
		// Token: 0x06000A3A RID: 2618
		[return: MarshalAs(UnmanagedType.Interface)]
		INotifySink2 RegisterNotifySource([MarshalAs(UnmanagedType.Interface)] [In] INotifySource2 in_pNotifySource);

		// Token: 0x06000A3B RID: 2619
		void UnregisterNotifySource([MarshalAs(UnmanagedType.Interface)] [In] INotifySource2 in_pNotifySource);
	}
}
