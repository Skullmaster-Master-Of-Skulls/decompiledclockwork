using System;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Specifies whether <see cref="M:MailBee.SmtpMail.Smtp.TestSend(MailBee.SmtpMail.SendFailureThreshold)" /> method should report error if sending
	/// failed to at least one recipient, or to all recipients.
	/// </summary>
	// Token: 0x02000141 RID: 321
	public enum SendFailureThreshold
	{
		/// <summary>
		/// Use the same rules which are used when sending with <see cref="M:MailBee.SmtpMail.Smtp.Send" />
		/// methods. In "send to SMTP relay server" mode, <see cref="P:MailBee.SmtpMail.SmtpServer.AllowRefusedRecipients" />
		/// value is used. In direct send mode (through DNS MX lookup), failed recipients
		/// would be always allowed.
		/// </summary>
		// Token: 0x04000829 RID: 2089
		Default,
		/// <summary>
		/// Report error if at least one recipient is refused by the SMTP server, or any other
		/// error occurred (such as failed to resolve a domain into IP address,
		/// find SMTP MX server name for a domain, connect to an SMTP MX server, etc).
		/// Other recipients are not tested (i.e. the method completes once a failed recipient
		/// detected).
		/// </summary>
		// Token: 0x0400082A RID: 2090
		AnyRecipientsFailed,
		/// <summary>
		/// Report error if all recipients of the message failed, and the message cannot be
		/// sent to anybody of them.
		/// </summary>
		// Token: 0x0400082B RID: 2091
		AllRecipientsFailed
	}
}
