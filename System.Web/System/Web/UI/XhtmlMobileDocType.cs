using System;

namespace System.Web.UI
{
	/// <summary>Specifies the type of XHTML for the <see cref="T:System.Web.UI.XhtmlTextWriter" /> class to render to the page or control.</summary>
	// Token: 0x02000334 RID: 820
	public enum XhtmlMobileDocType
	{
		/// <summary>Specifies the XHTML Basic format. This format does not support frames and styles.</summary>
		// Token: 0x04001DAD RID: 7597
		XhtmlBasic,
		/// <summary>Specifies the XHTML Mobile Profile format.</summary>
		// Token: 0x04001DAE RID: 7598
		XhtmlMobileProfile,
		/// <summary>Specifies the WML 2.0 format.</summary>
		// Token: 0x04001DAF RID: 7599
		Wml20
	}
}
