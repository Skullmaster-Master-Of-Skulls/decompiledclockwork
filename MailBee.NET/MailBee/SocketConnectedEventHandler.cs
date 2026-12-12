using System;

namespace MailBee
{
	/// <summary>
	/// Represents the method that will handle <b>SocketConnected</b> events (such as
	/// <see cref="E:MailBee.SmtpMail.Smtp.SocketConnected">Smtp.SocketConnected</see>,
	/// <see cref="E:MailBee.Pop3Mail.Pop3.SocketConnected">Pop3.SocketConnected</see> or
	/// <see cref="E:MailBee.ImapMail.Imap.SocketConnected">Imap.SocketConnected</see>).
	/// </summary>
	// Token: 0x0200003C RID: 60
	// (Invoke) Token: 0x06000187 RID: 391
	public delegate void SocketConnectedEventHandler(object sender, SocketConnectedEventArgs e);
}
