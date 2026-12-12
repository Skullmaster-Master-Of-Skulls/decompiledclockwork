using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Web.Hosting
{
	/// <summary>Defines a method used to create an <see cref="T:System.AppDomain" /> instance for a Web-application manager and a method used to stop all <see cref="T:System.AppDomain" /> instances for a Web-application manager.</summary>
	// Token: 0x0200079E RID: 1950
	[Guid("02998279-7175-4d59-aa5a-fb8e44d4ca9d")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface IAppManagerAppDomainFactory
	{
		/// <summary>Creates a new application domain for the specified Web application.</summary>
		/// <param name="appId">The unique identifier for the new application.</param>
		/// <param name="appPath">The path to the new application's files.</param>
		/// <returns>A new application domain for the specified Web application.</returns>
		// Token: 0x06005CA9 RID: 23721
		[SecurityPermission(SecurityAction.LinkDemand, Unrestricted = true)]
		[return: MarshalAs(UnmanagedType.Interface)]
		object Create([MarshalAs(UnmanagedType.BStr)] [In] string appId, [MarshalAs(UnmanagedType.BStr)] [In] string appPath);

		/// <summary>Stops all application domains associated with this application manager. </summary>
		// Token: 0x06005CAA RID: 23722
		[SecurityPermission(SecurityAction.LinkDemand, Unrestricted = true)]
		void Stop();
	}
}
