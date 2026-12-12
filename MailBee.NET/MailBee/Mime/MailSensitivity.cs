using System;

namespace MailBee.Mime
{
	/// <summary>
	/// Defines the available values for <see cref="P:MailBee.Mime.MailMessage.Sensitivity">MailMessage.Sensitivity</see> property.
	/// </summary>
	// Token: 0x0200053B RID: 1339
	public enum MailSensitivity
	{
		/// <summary>
		/// No sensitivity is set.
		/// </summary>
		// Token: 0x04001E56 RID: 7766
		None,
		/// <summary>
		/// The normal sensitivity.
		/// </summary>
		// Token: 0x04001E57 RID: 7767
		Normal,
		/// <summary>
		/// The sensitivity is set to <i>Personal</i>, as specified by Outlook clients.
		/// </summary>
		// Token: 0x04001E58 RID: 7768
		Personal,
		/// <summary>
		/// The sensitivity is set to <i>Private</i>, as specified by Outlook clients.
		/// </summary>
		// Token: 0x04001E59 RID: 7769
		Private,
		/// <summary>
		/// The sensitivity is set to <i>CompanyConfidential</i>, as specified by Outlook clients.
		/// </summary>
		// Token: 0x04001E5A RID: 7770
		Confidential
	}
}
