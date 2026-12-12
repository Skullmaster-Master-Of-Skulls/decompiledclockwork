using System;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Represents the method that will handle <see cref="E:MailBee.SmtpMail.Smtp.SendingMessage" /> event.
	/// </summary>
	// Token: 0x02000143 RID: 323
	// (Invoke) Token: 0x06000B65 RID: 2917
	public delegate void SmtpSendingMessageEventHandler(object sender, SmtpSendingMessageEventArgs e);
}
