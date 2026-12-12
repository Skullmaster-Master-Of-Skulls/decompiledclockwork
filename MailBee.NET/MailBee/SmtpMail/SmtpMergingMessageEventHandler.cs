using System;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Represents the method that will handle <see cref="E:MailBee.SmtpMail.Smtp.MergingMessage" /> event.
	/// </summary>
	// Token: 0x02000153 RID: 339
	// (Invoke) Token: 0x06000BD4 RID: 3028
	public delegate void SmtpMergingMessageEventHandler(object sender, SmtpMergingMessageEventArgs e);
}
