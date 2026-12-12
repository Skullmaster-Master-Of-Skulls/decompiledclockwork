using System;

namespace System.Web.Http
{
	/// <summary>Specifies whether error details, such as exception messages and stack traces, should be included in error messages.</summary>
	// Token: 0x020000C2 RID: 194
	public enum IncludeErrorDetailPolicy
	{
		/// <summary>Use the default behavior for the host environment. For ASP.NET hosting, use the value from the customErrors element in the Web.config file. For self-hosting, use the value <see cref="F:System.Web.Http.IncludeErrorDetailPolicy.LocalOnly" />.</summary>
		// Token: 0x04000151 RID: 337
		Default,
		/// <summary>Only include error details when responding to a local request. </summary>
		// Token: 0x04000152 RID: 338
		LocalOnly,
		/// <summary>Always include error details.</summary>
		// Token: 0x04000153 RID: 339
		Always,
		/// <summary>Never include error details. </summary>
		// Token: 0x04000154 RID: 340
		Never
	}
}
