using System;

namespace System.Web
{
	/// <summary>Specifies why the <see cref="T:System.AppDomain" /> class shut down.</summary>
	// Token: 0x020000B6 RID: 182
	public enum ApplicationShutdownReason
	{
		/// <summary>No shutdown reason was provided. </summary>
		// Token: 0x040004C5 RID: 1221
		None,
		/// <summary>The hosting environment shut down the application domain.</summary>
		// Token: 0x040004C6 RID: 1222
		HostingEnvironment,
		/// <summary>A change was made to the Global.asax file. </summary>
		// Token: 0x040004C7 RID: 1223
		ChangeInGlobalAsax,
		/// <summary>A change was made to the application-level configuration file.</summary>
		// Token: 0x040004C8 RID: 1224
		ConfigurationChange,
		/// <summary>A call was made to <see cref="M:System.Web.HttpRuntime.UnloadAppDomain" />. </summary>
		// Token: 0x040004C9 RID: 1225
		UnloadAppDomainCalled,
		/// <summary>A change was made in the code access security policy file. </summary>
		// Token: 0x040004CA RID: 1226
		ChangeInSecurityPolicyFile,
		/// <summary>A change was made to the Bin folder or to files in it. </summary>
		// Token: 0x040004CB RID: 1227
		BinDirChangeOrDirectoryRename,
		/// <summary>A change was made to the App_Browsers folder or to files in it. </summary>
		// Token: 0x040004CC RID: 1228
		BrowsersDirChangeOrDirectoryRename,
		/// <summary>A change was made to the App_Code folder or to files in it. </summary>
		// Token: 0x040004CD RID: 1229
		CodeDirChangeOrDirectoryRename,
		/// <summary>A change was made to the App_GlobalResources folder or to files in it. </summary>
		// Token: 0x040004CE RID: 1230
		ResourcesDirChangeOrDirectoryRename,
		/// <summary>The maximum idle time limit was reached. </summary>
		// Token: 0x040004CF RID: 1231
		IdleTimeout,
		/// <summary>A change was made to the physical path of the application. </summary>
		// Token: 0x040004D0 RID: 1232
		PhysicalApplicationPathChanged,
		/// <summary>A call was made to <see cref="M:System.Web.HttpRuntime.Close" />. </summary>
		// Token: 0x040004D1 RID: 1233
		HttpRuntimeClose,
		/// <summary>An <see cref="T:System.AppDomain" /> initialization error occurred. </summary>
		// Token: 0x040004D2 RID: 1234
		InitializationError,
		/// <summary>The maximum number of dynamic recompiles of resources was reached.</summary>
		// Token: 0x040004D3 RID: 1235
		MaxRecompilationsReached,
		/// <summary>The compilation system shut the application domain. The <see cref="F:System.Web.ApplicationShutdownReason.BuildManagerChange" /> member is introduced in the .NET Framework version 3.5.  For more information, see .NET Framework Versions and Dependencies.</summary>
		// Token: 0x040004D4 RID: 1236
		BuildManagerChange
	}
}
