using System;
using System.Security.Permissions;
using System.Web.Configuration;

namespace System.Web.Hosting
{
	/// <summary>Retrieves information about the application host.</summary>
	// Token: 0x020007AE RID: 1966
	public interface IApplicationHost
	{
		/// <summary>Gets the application's root virtual path.</summary>
		/// <returns>The application's root virtual path.</returns>
		// Token: 0x06005DA4 RID: 23972
		[SecurityPermission(SecurityAction.LinkDemand, Unrestricted = true)]
		[SecurityPermission(SecurityAction.InheritanceDemand, Unrestricted = true)]
		string GetVirtualPath();

		/// <summary>Gets the application's root physical path.</summary>
		/// <returns>The physical path of the application root.</returns>
		// Token: 0x06005DA5 RID: 23973
		[SecurityPermission(SecurityAction.LinkDemand, Unrestricted = true)]
		[SecurityPermission(SecurityAction.InheritanceDemand, Unrestricted = true)]
		string GetPhysicalPath();

		/// <summary>Enables creation of an <see cref="T:System.Web.Configuration.IConfigMapPath" /> interface in the target application domain.</summary>
		/// <returns>An object that is used to map virtual and physical paths of the configuration file.</returns>
		// Token: 0x06005DA6 RID: 23974
		[SecurityPermission(SecurityAction.LinkDemand, Unrestricted = true)]
		[SecurityPermission(SecurityAction.InheritanceDemand, Unrestricted = true)]
		IConfigMapPathFactory GetConfigMapPathFactory();

		/// <summary>Gets the token for the application host configuration (.config) file.</summary>
		/// <returns>A Windows handle that contains the Windows security token for the application's root. The token can be used to open and read the application configuration file.</returns>
		// Token: 0x06005DA7 RID: 23975
		[SecurityPermission(SecurityAction.LinkDemand, Unrestricted = true)]
		[SecurityPermission(SecurityAction.InheritanceDemand, Unrestricted = true)]
		IntPtr GetConfigToken();

		/// <summary>Gets the site name.</summary>
		/// <returns>The site name.</returns>
		// Token: 0x06005DA8 RID: 23976
		[SecurityPermission(SecurityAction.LinkDemand, Unrestricted = true)]
		[SecurityPermission(SecurityAction.InheritanceDemand, Unrestricted = true)]
		string GetSiteName();

		/// <summary>Gets the site ID.</summary>
		/// <returns>The site ID.</returns>
		// Token: 0x06005DA9 RID: 23977
		[SecurityPermission(SecurityAction.LinkDemand, Unrestricted = true)]
		[SecurityPermission(SecurityAction.InheritanceDemand, Unrestricted = true)]
		string GetSiteID();

		/// <summary>Indicates that a message was received.</summary>
		// Token: 0x06005DAA RID: 23978
		[SecurityPermission(SecurityAction.LinkDemand, Unrestricted = true)]
		[SecurityPermission(SecurityAction.InheritanceDemand, Unrestricted = true)]
		void MessageReceived();
	}
}
