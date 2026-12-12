using System;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Represents the method that will handle <see cref="E:MailBee.SmtpMail.Smtp.MessageDataChunkSent" /> event.
	/// </summary>
	// Token: 0x02000149 RID: 329
	// (Invoke) Token: 0x06000B8B RID: 2955
	public delegate void SmtpMessageDataChunkSentEventHandler(object sender, SmtpMessageDataChunkSentEventArgs e);
}
