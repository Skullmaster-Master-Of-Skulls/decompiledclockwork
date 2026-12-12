using System;

namespace System.Web.Configuration
{
	/// <summary>Specifies the authentication mode to use in a Web application.</summary>
	// Token: 0x0200077C RID: 1916
	public enum XhtmlConformanceMode
	{
		/// <summary>Reverts a number of rendering changes made for conformance to the v1.1 rendering behavior. </summary>
		// Token: 0x0400307B RID: 12411
		Transitional,
		/// <summary>XHTML 1.0 Transitional </summary>
		// Token: 0x0400307C RID: 12412
		Legacy,
		/// <summary>XHTML 1.0 Strict conformance </summary>
		// Token: 0x0400307D RID: 12413
		Strict
	}
}
