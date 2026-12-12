using System;
using System.Runtime.InteropServices;

namespace System.Web.Hosting
{
	/// <summary>Provides information about the application domain.</summary>
	// Token: 0x020007DB RID: 2011
	[Guid("5BC9C234-6CD7-49bf-A07A-6FDB7F22DFFF")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface IAppDomainInfo
	{
		/// <summary>Gets the application domain ID.</summary>
		/// <returns>The unique application domain ID.</returns>
		// Token: 0x06006035 RID: 24629
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetId();

		/// <summary>Gets the root virtual path of the application domain.</summary>
		/// <returns>The root virtual path of the application domain.</returns>
		// Token: 0x06006036 RID: 24630
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetVirtualPath();

		/// <summary>Gets the physical path of the application domain.</summary>
		/// <returns>The physical path of the application domain.</returns>
		// Token: 0x06006037 RID: 24631
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetPhysicalPath();

		/// <summary>Gets the site ID of the application domain.</summary>
		/// <returns>The site ID of the application domain.</returns>
		// Token: 0x06006038 RID: 24632
		[return: MarshalAs(UnmanagedType.I4)]
		int GetSiteId();

		/// <summary>Gets the state of the application domain.</summary>
		/// <returns>
		///     <see langword="true" /> if the application domain is idle; otherwise, <see langword="false" />.</returns>
		// Token: 0x06006039 RID: 24633
		[return: MarshalAs(UnmanagedType.Bool)]
		bool IsIdle();
	}
}
