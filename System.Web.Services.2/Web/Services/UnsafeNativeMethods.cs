using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Web.Services.Interop;

namespace System.Web.Services
{
	// Token: 0x02000007 RID: 7
	[ComVisible(false)]
	[SuppressUnmanagedCodeSecurity]
	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	internal class UnsafeNativeMethods
	{
		// Token: 0x06000007 RID: 7 RVA: 0x000020FD File Offset: 0x000002FD
		private UnsafeNativeMethods()
		{
		}

		// Token: 0x06000008 RID: 8
		[DllImport("ole32.dll", ExactSpelling = true)]
		internal static extern int CoCreateInstance([In] ref Guid clsid, [MarshalAs(UnmanagedType.Interface)] object punkOuter, int context, [In] ref Guid iid, [MarshalAs(UnmanagedType.Interface)] out object punk);

		// Token: 0x06000009 RID: 9 RVA: 0x00002105 File Offset: 0x00000305
		internal static INotifySink2 RegisterNotifySource(INotifyConnection2 connection, INotifySource2 source)
		{
			return connection.RegisterNotifySource(source);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x0000210E File Offset: 0x0000030E
		internal static void UnregisterNotifySource(INotifyConnection2 connection, INotifySource2 source)
		{
			connection.UnregisterNotifySource(source);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002117 File Offset: 0x00000317
		internal static void OnSyncCallOut(INotifySink2 sink, CallId callId, out IntPtr out_ppBuffer, ref int inout_pBufferSize)
		{
			sink.OnSyncCallOut(callId, out out_ppBuffer, ref inout_pBufferSize);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002122 File Offset: 0x00000322
		internal static void OnSyncCallEnter(INotifySink2 sink, CallId callId, byte[] in_pBuffer, int in_BufferSize)
		{
			sink.OnSyncCallEnter(callId, in_pBuffer, in_BufferSize);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x0000212D File Offset: 0x0000032D
		internal static void OnSyncCallReturn(INotifySink2 sink, CallId callId, byte[] in_pBuffer, int in_BufferSize)
		{
			sink.OnSyncCallReturn(callId, in_pBuffer, in_BufferSize);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002138 File Offset: 0x00000338
		internal static void OnSyncCallExit(INotifySink2 sink, CallId callId, out IntPtr out_ppBuffer, ref int inout_pBufferSize)
		{
			sink.OnSyncCallExit(callId, out out_ppBuffer, ref inout_pBufferSize);
		}
	}
}
