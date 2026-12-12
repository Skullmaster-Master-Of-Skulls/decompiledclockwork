using System;
using System.Runtime.InteropServices;

namespace System.Web.Hosting
{
	/// <summary>Provides methods that ASP.NET uses to invoke the application-preload feature in IIS 7.0.</summary>
	// Token: 0x020007DF RID: 2015
	[Guid("AE54F424-71BC-4da5-AA2F-8C0CD53496FC")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface IApplicationPreloadManager
	{
		/// <summary>Calls IIS 7.0 to get information that is required in order to preload an application. </summary>
		/// <param name="preloadUtil">The handle to an unmanaged interface in IIS 7.0 that ASP.NET calls to get information. </param>
		// Token: 0x06006049 RID: 24649
		void SetApplicationPreloadUtil([MarshalAs(UnmanagedType.Interface)] [In] IApplicationPreloadUtil preloadUtil);

		/// <summary>Called by IIS 7.0 to notify ASP.NET whether an application should be preloaded.</summary>
		/// <param name="context">The application context.</param>
		/// <param name="appId">The unique ID of the application. </param>
		/// <param name="enabled">
		///       <see langword="true" /> to indicate that the application should be preloaded; otherwise, <see langword="false" />. </param>
		// Token: 0x0600604A RID: 24650
		void SetApplicationPreloadState([MarshalAs(UnmanagedType.LPWStr)] [In] string context, [MarshalAs(UnmanagedType.LPWStr)] [In] string appId, [MarshalAs(UnmanagedType.Bool)] [In] bool enabled);
	}
}
