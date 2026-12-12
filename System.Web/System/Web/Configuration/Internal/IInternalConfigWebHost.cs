using System;
using System.Runtime.InteropServices;

namespace System.Web.Configuration.Internal
{
	/// <summary>Defines interfaces used by internal .NET Framework infrastructure for accessing and manipulating Host configuration files.</summary>
	// Token: 0x02000780 RID: 1920
	[ComVisible(false)]
	public interface IInternalConfigWebHost
	{
		/// <summary>Sets the current site identifier of a configuration object based on the application virtual path and the application configuration path.</summary>
		/// <param name="configPath">A string representing the path to the application's configuration file.</param>
		/// <param name="siteID">The application's site Identifier. For more information, see ASP.NET Configuration Overview.</param>
		/// <param name="vpath">The application's virtual path as a string. For more information, see ASP.NET Web Site Paths.</param>
		// Token: 0x06005C35 RID: 23605
		void GetSiteIDAndVPathFromConfigPath(string configPath, out string siteID, out string vpath);

		/// <summary>Returns a value representing the path to a configuration file associated with the provided site identifier and application's virtual path.</summary>
		/// <param name="siteID">The application's site identifier. For more information, see ASP.NET Configuration Overview.</param>
		/// <param name="vpath">The application's virtual path as a string. For more information, see ASP.NET Web Site Paths.</param>
		/// <returns>A string representing the path to a configuration file.</returns>
		// Token: 0x06005C36 RID: 23606
		string GetConfigPathFromSiteIDAndVPath(string siteID, string vpath);
	}
}
