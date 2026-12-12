using System;

namespace MailBee
{
	/// <summary>
	/// Represents the method that will handle <b>Disconnected</b> events (such as
	/// <see cref="E:MailBee.SmtpMail.Smtp.Disconnected">Smtp.Disconnected</see>,
	/// <see cref="E:MailBee.Pop3Mail.Pop3.Disconnected">Pop3.Disconnected</see> or
	/// <see cref="E:MailBee.ImapMail.Imap.Disconnected">Imap.Disconnected</see>).
	/// </summary>
	// Token: 0x0200005B RID: 91
	// (Invoke) Token: 0x06000378 RID: 888
	public delegate void DisconnectedEventHandler(object sender, DisconnectedEventArgs e);
}
