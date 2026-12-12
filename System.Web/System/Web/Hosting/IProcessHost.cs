using System;
using System.Runtime.InteropServices;

namespace System.Web.Hosting
{
	/// <summary>Defines the set of process-wide functionality that every host of the application manager must implement.</summary>
	// Token: 0x020007D6 RID: 2006
	[Guid("0ccd465e-3114-4ca3-ad50-cea561307e93")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface IProcessHost
	{
		/// <summary>Starts the specified application</summary>
		/// <param name="appId">The unique application ID.</param>
		/// <param name="appPath">The virtual path to the application.</param>
		/// <param name="runtimeInterface">A runtime manager interface.</param>
		// Token: 0x06006026 RID: 24614
		void StartApplication([MarshalAs(UnmanagedType.LPWStr)] [In] string appId, [MarshalAs(UnmanagedType.LPWStr)] [In] string appPath, [MarshalAs(UnmanagedType.Interface)] out object runtimeInterface);

		/// <summary>Terminates the specified application.</summary>
		/// <param name="appId">The application to terminate.</param>
		// Token: 0x06006027 RID: 24615
		void ShutdownApplication([MarshalAs(UnmanagedType.LPWStr)] [In] string appId);

		/// <summary>Sends a request to terminate all applications in an application domain.</summary>
		// Token: 0x06006028 RID: 24616
		void Shutdown();

		/// <summary>Gets an <see cref="T:System.Web.Hosting.AppDomainInfoEnum" /> interface.</summary>
		/// <param name="appDomainInfoEnum">The <see cref="T:System.Web.Hosting.AppDomainInfoEnum" /> interface.</param>
		// Token: 0x06006029 RID: 24617
		void EnumerateAppDomains([MarshalAs(UnmanagedType.Interface)] out IAppDomainInfoEnum appDomainInfoEnum);
	}
}
