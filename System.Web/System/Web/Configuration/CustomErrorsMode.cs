using System;

namespace System.Web.Configuration
{
	/// <summary>Specifies the values for the custom errors modality.</summary>
	// Token: 0x020006CD RID: 1741
	public enum CustomErrorsMode
	{
		/// <summary>Enables custom errors on remote clients only. Custom errors are shown only to remote clients and ASP.NET errors are shown to the local host.</summary>
		// Token: 0x04002C22 RID: 11298
		RemoteOnly,
		/// <summary>Enables custom errors. If no <see cref="P:System.Web.Configuration.CustomErrorsSection.DefaultRedirect" /> is specified, standard errors are issued. </summary>
		// Token: 0x04002C23 RID: 11299
		On,
		/// <summary>Disables custom errors, allowing display of standard errors.</summary>
		// Token: 0x04002C24 RID: 11300
		Off
	}
}
