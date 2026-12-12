using System;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// When implemented by an exception class, indicates RSET command was issued to the SMTP
	/// server to reset SMTP session and prepare it for sending another message.
	/// </summary>
	/// <remarks>If the SMTP server returned a negative response during send mail operation
	/// and the connection was not closed, MailBee sends RSET command to the SMTP server
	/// in order to prepare the session for subsequent commands.
	/// </remarks>
	// Token: 0x02000167 RID: 359
	public interface IMailBeeSmtpSendNeedsResetException : IMailBeeSmtpSendException
	{
	}
}
