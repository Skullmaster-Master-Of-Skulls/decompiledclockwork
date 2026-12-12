using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace System.Web.Configuration
{
	// Token: 0x02000701 RID: 1793
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("9e3aaeb4-d1cd-11d2-bab9-00c04f8eceae")]
	[ComImport]
	internal interface IAssemblyCacheItem
	{
		// Token: 0x060056B8 RID: 22200
		void CreateStream([MarshalAs(UnmanagedType.LPWStr)] string pszName, uint dwFormat, uint dwFlags, uint dwMaxSize, out IStream ppStream);

		// Token: 0x060056B9 RID: 22201
		void IsNameEqual(IAssemblyName pName);

		// Token: 0x060056BA RID: 22202
		void Commit(uint dwFlags);

		// Token: 0x060056BB RID: 22203
		void MarkAssemblyVisible(uint dwFlags);
	}
}
