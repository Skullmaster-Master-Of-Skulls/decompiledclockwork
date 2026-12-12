using System;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Represents the method that will handle <see cref="E:MailBee.SmtpMail.Smtp.MessageSent" /> event.
	/// </summary>
	// Token: 0x0200014D RID: 333
	// (Invoke) Token: 0x06000B9E RID: 2974
	public delegate void SmtpMessageSentEventHandler(object sender, SmtpMessageSentEventArgs e);
}
