using System;
using System.Runtime.InteropServices;

namespace System.Web.Configuration
{
	// Token: 0x02000707 RID: 1799
	internal interface IGac
	{
		// Token: 0x060056E1 RID: 22241
		[DispId(13)]
		void GacInstall([MarshalAs(UnmanagedType.BStr)] string assemblyPath);
	}
}
