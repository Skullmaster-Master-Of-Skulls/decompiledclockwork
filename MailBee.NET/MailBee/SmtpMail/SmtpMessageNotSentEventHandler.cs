using System;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Represents the method that will handle <see cref="E:MailBee.SmtpMail.Smtp.MessageNotSent" /> event.
	/// </summary>
	// Token: 0x0200014F RID: 335
	// (Invoke) Token: 0x06000BB0 RID: 2992
	public delegate void SmtpMessageNotSentEventHandler(object sender, SmtpMessageNotSentEventArgs e);
}
