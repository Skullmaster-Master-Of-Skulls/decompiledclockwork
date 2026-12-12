using System;

namespace MailBee
{
	/// <summary>
	/// Represents the method that will handle <b>Connected</b> events (such as
	/// <see cref="E:MailBee.SmtpMail.Smtp.Connected">Smtp.Connected</see>,
	/// <see cref="E:MailBee.Pop3Mail.Pop3.Connected">Pop3.Connected</see> or
	/// <see cref="E:MailBee.ImapMail.Imap.Connected">Imap.Connected</see>).
	/// </summary>
	// Token: 0x02000059 RID: 89
	// (Invoke) Token: 0x06000370 RID: 880
	public delegate void ConnectedEventHandler(object sender, ConnectedEventArgs e);
}
