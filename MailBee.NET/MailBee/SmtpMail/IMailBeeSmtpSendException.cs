using System;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// When implemented by an exception class, indicates the exception is related to send mail
	/// to an SMTP server.
	/// </summary>
	// Token: 0x02000166 RID: 358
	public interface IMailBeeSmtpSendException : IMailBeeSendException
	{
	}
}
