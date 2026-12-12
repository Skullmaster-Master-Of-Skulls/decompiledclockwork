using System;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Represents the method that will handle <see cref="E:MailBee.SmtpMail.Smtp.MessageSenderSubmitted" /> event.
	/// </summary>
	// Token: 0x02000145 RID: 325
	// (Invoke) Token: 0x06000B79 RID: 2937
	public delegate void SmtpMessageSenderSubmittedEventHandler(object sender, SmtpMessageSenderSubmittedEventArgs e);
}
