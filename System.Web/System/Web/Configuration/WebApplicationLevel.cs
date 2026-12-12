using System;

namespace System.Web.Configuration
{
	/// <summary>Specifies the path level of a Web-application configuration file.</summary>
	// Token: 0x02000770 RID: 1904
	public enum WebApplicationLevel
	{
		/// <summary>Specifies that the configuration file is in a global directory in relation to the current ASP.NET Web application.</summary>
		// Token: 0x04003048 RID: 12360
		AboveApplication = 10,
		/// <summary>Specifies that the configuration file is in the root directory of the current ASP.NET Web application.</summary>
		// Token: 0x04003049 RID: 12361
		AtApplication = 20,
		/// <summary>Specifies that the configuration file is in a sub-directory of the current ASP.NET Web application.</summary>
		// Token: 0x0400304A RID: 12362
		BelowApplication = 30
	}
}
