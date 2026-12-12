using System;
using System.Runtime.InteropServices;

namespace System.Web.Hosting
{
	// Token: 0x02000791 RID: 1937
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("692D0723-C338-4D09-9057-C71F0F47DA87")]
	[ComImport]
	internal interface ICustomRuntime
	{
		// Token: 0x06005C83 RID: 23683
		void Start([In] IntPtr reserved0, [In] int reserved1);

		// Token: 0x06005C84 RID: 23684
		void ResolveModules([In] IntPtr pResolveModuleData, [In] int resolveModuleDataSize);

		// Token: 0x06005C85 RID: 23685
		void Stop([In] IntPtr reserved0, [In] int reserved1);
	}
}
