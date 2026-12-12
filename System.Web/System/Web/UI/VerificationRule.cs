using System;

namespace System.Web.UI
{
	/// <summary>Specifies how conditional expressions defined by an <see cref="T:System.Web.UI.VerificationAttribute" /> instance are used in verification.</summary>
	// Token: 0x02000326 RID: 806
	public enum VerificationRule
	{
		/// <summary>The conditional expression specified in an <see cref="T:System.Web.UI.VerificationAttribute" /> instance is required.</summary>
		// Token: 0x04001D83 RID: 7555
		Required,
		/// <summary>The conditional expression specified in an <see cref="T:System.Web.UI.VerificationAttribute" /> instance is prohibited.</summary>
		// Token: 0x04001D84 RID: 7556
		Prohibited,
		/// <summary>The conditional expression specified in an <see cref="T:System.Web.UI.VerificationAttribute" /> instance must have a left hand side that is not an empty string ("").</summary>
		// Token: 0x04001D85 RID: 7557
		NotEmptyString
	}
}
