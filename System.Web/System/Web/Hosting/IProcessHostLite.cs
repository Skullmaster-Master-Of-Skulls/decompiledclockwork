using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;

namespace System.Web.Hosting
{
	// Token: 0x020007D7 RID: 2007
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("E2A1F244-70EB-483A-ACC8-DE6ACE5BF8B1")]
	[ComImport]
	internal interface IProcessHostLite
	{
		// Token: 0x0600602A RID: 24618
		[return: MarshalAs(UnmanagedType.Interface)]
		IObjectHandle GetCustomLoader([MarshalAs(UnmanagedType.LPWStr)] [In] string appId, [MarshalAs(UnmanagedType.LPWStr)] [In] string appConfigPath, [MarshalAs(UnmanagedType.Interface)] out IProcessHostSupportFunctions supportFunctions, [MarshalAs(UnmanagedType.Interface)] out AppDomain newlyCreatedAppDomain);

		// Token: 0x0600602B RID: 24619
		void ReportCustomLoaderError([MarshalAs(UnmanagedType.LPWStr)] [In] string appId, [In] int hr, [MarshalAs(UnmanagedType.Interface)] [In] AppDomain newlyCreatedAppDomain);

		// Token: 0x0600602C RID: 24620
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetFullExceptionMessage([In] int hr, [In] IntPtr pErrorInfo);
	}
}
