using System;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Represents the method that will handle <see cref="E:MailBee.SmtpMail.Smtp.MessageSubmittedToPickupFolder" /> event.
	/// </summary>
	// Token: 0x02000159 RID: 345
	// (Invoke) Token: 0x06000C07 RID: 3079
	public delegate void SmtpMessageSubmittedToPickupFolderEventHandler(object sender, SmtpMessageSubmittedToPickupFolderEventArgs e);
}
