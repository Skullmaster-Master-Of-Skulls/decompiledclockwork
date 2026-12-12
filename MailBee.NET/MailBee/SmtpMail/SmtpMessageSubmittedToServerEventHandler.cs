using System;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Represents the method that will handle <see cref="E:MailBee.SmtpMail.Smtp.MessageSubmittedToServer" /> event.
	/// </summary>
	// Token: 0x0200014B RID: 331
	// (Invoke) Token: 0x06000B94 RID: 2964
	public delegate void SmtpMessageSubmittedToServerEventHandler(object sender, SmtpMessageSubmittedToServerEventArgs e);
}
