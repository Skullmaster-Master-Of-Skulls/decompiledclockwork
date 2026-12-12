using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Specifies the display behavior of error messages in validation controls.</summary>
	// Token: 0x0200050E RID: 1294
	public enum ValidatorDisplay
	{
		/// <summary>Validator content never displayed inline.</summary>
		// Token: 0x040024F8 RID: 9464
		None,
		/// <summary>Validator content physically part of the page layout.</summary>
		// Token: 0x040024F9 RID: 9465
		Static,
		/// <summary>Validator content dynamically added to the page when validation fails.</summary>
		// Token: 0x040024FA RID: 9466
		Dynamic
	}
}
