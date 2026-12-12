using System;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Represents the method that will handle <see cref="E:MailBee.SmtpMail.Smtp.MessageRecipientSubmitted" /> event.
	/// </summary>
	// Token: 0x02000147 RID: 327
	// (Invoke) Token: 0x06000B80 RID: 2944
	public delegate void SmtpMessageRecipientSubmittedEventHandler(object sender, SmtpMessageRecipientSubmittedEventArgs e);
}
