using System;

namespace MailBee
{
	/// <summary>
	/// Represents the method that will handle <b>LoggedIn</b> events (such as
	/// <see cref="E:MailBee.SmtpMail.Smtp.LoggedIn">Smtp.LoggedIn</see>,
	/// <see cref="E:MailBee.Pop3Mail.Pop3.LoggedIn">Pop3.LoggedIn</see> or
	/// <see cref="E:MailBee.ImapMail.Imap.LoggedIn">Imap.LoggedIn</see>).
	/// </summary>
	// Token: 0x0200005F RID: 95
	// (Invoke) Token: 0x06000389 RID: 905
	public delegate void LoggedInEventHandler(object sender, LoggedInEventArgs e);
}
