using System;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Represents the method that will handle <see cref="E:MailBee.SmtpMail.Smtp.SubmittingMessageToPickupFolder" /> event.
	/// </summary>
	// Token: 0x02000157 RID: 343
	// (Invoke) Token: 0x06000BF0 RID: 3056
	public delegate void SmtpSubmittingMessageToPickupFolderEventHandler(object sender, SmtpSubmittingMessageToPickupFolderEventArgs e);
}
