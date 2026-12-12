using System;

namespace MailBee
{
	/// <summary>
	/// Represents the method that will handle <b>ErrorOccurred</b> events (such as
	/// <see cref="E:MailBee.SmtpMail.Smtp.ErrorOccurred">Smtp.ErrorOccurred</see>,
	/// <see cref="E:MailBee.Pop3Mail.Pop3.ErrorOccurred">Pop3.ErrorOccurred</see> or
	/// <see cref="E:MailBee.ImapMail.Imap.ErrorOccurred">Imap.ErrorOccurred</see>).
	/// </summary>
	// Token: 0x02000032 RID: 50
	// (Invoke) Token: 0x06000165 RID: 357
	public delegate void ErrorEventHandler(object sender, ErrorEventArgs e);
}
