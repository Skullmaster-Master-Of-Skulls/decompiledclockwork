using System;

namespace System.Web.UI
{
	/// <summary>Specifies reporting levels for an accessibility rule defined by an <see cref="T:System.Web.UI.VerificationAttribute" /> instance.</summary>
	// Token: 0x02000327 RID: 807
	public enum VerificationReportLevel
	{
		/// <summary>The verification rule represented by the <see cref="T:System.Web.UI.VerificationAttribute" /> instance is an error.</summary>
		// Token: 0x04001D87 RID: 7559
		Error,
		/// <summary>The verification rule represented by the <see cref="T:System.Web.UI.VerificationAttribute" /> instance is a warning.</summary>
		// Token: 0x04001D88 RID: 7560
		Warning,
		/// <summary>The verification rule represented by the <see cref="T:System.Web.UI.VerificationAttribute" /> instance is a guideline.</summary>
		// Token: 0x04001D89 RID: 7561
		Guideline
	}
}
