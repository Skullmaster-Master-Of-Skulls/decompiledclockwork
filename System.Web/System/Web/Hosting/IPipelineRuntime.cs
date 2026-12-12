using System;
using System.Runtime.InteropServices;

namespace System.Web.Hosting
{
	// Token: 0x020007B8 RID: 1976
	[Guid("c96cb854-aec2-4208-9ada-a86a96860cb6")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	internal interface IPipelineRuntime
	{
		// Token: 0x06005ECB RID: 24267
		void StartProcessing();

		// Token: 0x06005ECC RID: 24268
		void StopProcessing();

		// Token: 0x06005ECD RID: 24269
		void InitializeApplication([In] IntPtr appContext);

		// Token: 0x06005ECE RID: 24270
		IntPtr GetAsyncCompletionDelegate();

		// Token: 0x06005ECF RID: 24271
		IntPtr GetAsyncDisconnectNotificationDelegate();

		// Token: 0x06005ED0 RID: 24272
		IntPtr GetExecuteDelegate();

		// Token: 0x06005ED1 RID: 24273
		IntPtr GetDisposeDelegate();

		// Token: 0x06005ED2 RID: 24274
		IntPtr GetRoleDelegate();

		// Token: 0x06005ED3 RID: 24275
		IntPtr GetPrincipalDelegate();
	}
}
