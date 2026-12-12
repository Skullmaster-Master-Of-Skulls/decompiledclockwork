using System;

namespace MailBee
{
	/// <summary>
	/// Represents the method that will handle events which occur on sending or receiving data
	/// to/from the server (such as
	/// <see cref="E:MailBee.SmtpMail.Smtp.DataSent">Smtp.DataSent</see>,
	/// <see cref="E:MailBee.SmtpMail.Smtp.DataReceived">Smtp.DataReceived</see>,
	/// <see cref="E:MailBee.Pop3Mail.Pop3.DataSent">Pop3.DataSent</see>,
	/// <see cref="E:MailBee.Pop3Mail.Pop3.DataReceived">Pop3.DataReceived</see>,
	/// <see cref="E:MailBee.ImapMail.Imap.DataSent">Imap.DataSent</see>,
	/// <see cref="E:MailBee.ImapMail.Imap.DataReceived">Imap.DataReceived</see>).
	/// </summary>
	// Token: 0x0200003E RID: 62
	// (Invoke) Token: 0x0600018F RID: 399
	public delegate void DataTransferEventHandler(object sender, DataTransferEventArgs e);
}
