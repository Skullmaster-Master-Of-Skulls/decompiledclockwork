using System;

namespace MailBee
{
	/// <summary>
	/// Represents the method that will handle <b>SocketCreating</b> events (such as
	/// <see cref="E:MailBee.SmtpMail.Smtp.SocketCreating">Smtp.SocketCreating</see>,
	/// <see cref="E:MailBee.Pop3Mail.Pop3.SocketCreating">Pop3.SocketCreating</see> or
	/// <see cref="E:MailBee.ImapMail.Imap.SocketCreating">Imap.SocketCreating</see>).
	/// </summary>
	// Token: 0x0200003A RID: 58
	// (Invoke) Token: 0x0600017D RID: 381
	public delegate void SocketCreatingEventHandler(object sender, SocketCreatingEventArgs e);
}
