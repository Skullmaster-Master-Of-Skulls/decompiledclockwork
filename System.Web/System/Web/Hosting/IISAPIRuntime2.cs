using System;
using System.Runtime.InteropServices;

namespace System.Web.Hosting
{
	// Token: 0x020007BF RID: 1983
	[Guid("15eb8d20-d4ed-4855-a276-91a75a696955")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	internal interface IISAPIRuntime2
	{
		// Token: 0x06005F09 RID: 24329
		void StartProcessing();

		// Token: 0x06005F0A RID: 24330
		void StopProcessing();

		// Token: 0x06005F0B RID: 24331
		[return: MarshalAs(UnmanagedType.I4)]
		int ProcessRequest([In] IntPtr ecb, [MarshalAs(UnmanagedType.I4)] [In] int useProcessModel);

		// Token: 0x06005F0C RID: 24332
		void DoGCCollect();
	}
}
