using System;

namespace MailBee
{
	/// <summary>
	/// Represents the method that will handle <b>LogNewEntry</b> events (such as
	/// <see cref="E:MailBee.SmtpMail.Smtp.LogNewEntry">Smtp.LogNewEntry</see>,
	/// <see cref="E:MailBee.Pop3Mail.Pop3.LogNewEntry">Pop3.LogNewEntry</see> or
	/// <see cref="E:MailBee.ImapMail.Imap.LogNewEntry">Imap.LogNewEntry</see>).
	/// </summary>
	// Token: 0x02000034 RID: 52
	// (Invoke) Token: 0x0600016C RID: 364
	public delegate void LogNewEntryEventHandler(object sender, LogNewEntryEventArgs e);
}
