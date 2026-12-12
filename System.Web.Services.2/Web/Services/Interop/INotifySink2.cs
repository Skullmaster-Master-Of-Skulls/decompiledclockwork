using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Web.Services.Interop
{
	// Token: 0x02000133 RID: 307
	[Guid("C43CC2F3-90AF-4e93-9112-DFB8B36749B5")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	internal interface INotifySink2
	{
		// Token: 0x06000A3C RID: 2620
		void OnSyncCallOut([In] CallId callId, out IntPtr out_ppBuffer, [In] [Out] ref int inout_pBufferSize);

		// Token: 0x06000A3D RID: 2621
		void OnSyncCallEnter([In] CallId callId, [MarshalAs(UnmanagedType.LPArray)] [In] byte[] in_pBuffer, [In] int in_BufferSize);

		// Token: 0x06000A3E RID: 2622
		void OnSyncCallReturn([In] CallId callId, [MarshalAs(UnmanagedType.LPArray)] [In] byte[] in_pBuffer, [In] int in_BufferSize);

		// Token: 0x06000A3F RID: 2623
		void OnSyncCallExit([In] CallId callId, out IntPtr out_ppBuffer, [In] [Out] ref int inout_pBufferSize);
	}
}
