using System;
using System.Runtime.InteropServices;

namespace System.Web.Configuration
{
	// Token: 0x020006FF RID: 1791
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("7c23ff90-33af-11d3-95da-00a024a85b51")]
	[ComImport]
	internal interface IApplicationContext
	{
		// Token: 0x060056AE RID: 22190
		void SetContextNameObject(IAssemblyName pName);

		// Token: 0x060056AF RID: 22191
		void GetContextNameObject(out IAssemblyName ppName);

		// Token: 0x060056B0 RID: 22192
		void Set([MarshalAs(UnmanagedType.LPWStr)] string szName, int pvValue, uint cbValue, uint dwFlags);

		// Token: 0x060056B1 RID: 22193
		void Get([MarshalAs(UnmanagedType.LPWStr)] string szName, out int pvValue, ref uint pcbValue, uint dwFlags);

		// Token: 0x060056B2 RID: 22194
		void GetDynamicDirectory(out int wzDynamicDir, ref uint pdwSize);
	}
}
