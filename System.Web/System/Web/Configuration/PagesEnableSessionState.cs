using System;

namespace System.Web.Configuration
{
	/// <summary>Used to determine session-state activation for a single Web page or an entire Web application.</summary>
	// Token: 0x02000722 RID: 1826
	public enum PagesEnableSessionState
	{
		/// <summary>Session state is disabled.</summary>
		// Token: 0x04002EB5 RID: 11957
		False,
		/// <summary>Session state is enabled, but not writable.</summary>
		// Token: 0x04002EB6 RID: 11958
		ReadOnly,
		/// <summary>Session state is enabled.</summary>
		// Token: 0x04002EB7 RID: 11959
		True
	}
}
