using System;

namespace MailBee
{
	/// <summary>
	/// Represents the method that will handle <b>TlsStarted</b> events (such as
	/// <see cref="E:MailBee.SmtpMail.Smtp.TlsStarted">Smtp.TlsStarted</see>,
	/// <see cref="E:MailBee.Pop3Mail.Pop3.TlsStarted">Pop3.TlsStarted</see> or
	/// <see cref="E:MailBee.ImapMail.Imap.TlsStarted">Imap.TlsStarted</see>).
	/// </summary>
	// Token: 0x0200005D RID: 93
	// (Invoke) Token: 0x06000381 RID: 897
	public delegate void TlsStartedEventHandler(object sender, TlsStartedEventArgs e);
}
