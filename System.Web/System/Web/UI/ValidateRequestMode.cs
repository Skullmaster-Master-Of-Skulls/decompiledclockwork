using System;

namespace System.Web.UI
{
	/// <summary>Specifies the type of request validation for a control.</summary>
	// Token: 0x0200023B RID: 571
	public enum ValidateRequestMode
	{
		/// <summary>Request validation uses the same behavior as its parent control.</summary>
		// Token: 0x04001856 RID: 6230
		Inherit,
		/// <summary>Request validation is disabled.</summary>
		// Token: 0x04001857 RID: 6231
		Disabled,
		/// <summary>Request validation is enabled.</summary>
		// Token: 0x04001858 RID: 6232
		Enabled
	}
}
