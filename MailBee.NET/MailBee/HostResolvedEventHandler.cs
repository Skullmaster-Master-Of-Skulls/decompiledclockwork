using System;

namespace MailBee
{
	/// <summary>
	/// Represents the method that will handle <b>HostResolved</b> events (such as
	/// <see cref="E:MailBee.SmtpMail.Smtp.HostResolved">Smtp.HostResolved</see>,
	/// <see cref="E:MailBee.Pop3Mail.Pop3.HostResolved">Pop3.HostResolved</see> or
	/// <see cref="E:MailBee.ImapMail.Imap.HostResolved">Imap.HostResolved</see>).
	/// </summary>
	// Token: 0x02000038 RID: 56
	// (Invoke) Token: 0x06000177 RID: 375
	public delegate void HostResolvedEventHandler(object sender, HostResolvedEventArgs e);
}
