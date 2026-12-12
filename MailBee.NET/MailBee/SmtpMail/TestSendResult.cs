using System;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Provides values returned by <see cref="M:MailBee.SmtpMail.Smtp.TestSend(MailBee.SmtpMail.SendFailureThreshold)" /> method as
	/// the result of test send operation.
	/// </summary>
	// Token: 0x02000142 RID: 322
	public enum TestSendResult
	{
		/// <summary>
		/// Successful completion.
		/// </summary>
		// Token: 0x0400082D RID: 2093
		OK,
		/// <summary>
		/// No sender was specified.
		/// </summary>
		// Token: 0x0400082E RID: 2094
		NoSender,
		/// <summary>
		/// No recipients were specified.
		/// </summary>
		// Token: 0x0400082F RID: 2095
		NoRecipients,
		/// <summary>
		/// Sender e-mail address was refused by the SMTP server.
		/// </summary>
		// Token: 0x04000830 RID: 2096
		BadSender,
		/// <summary>
		/// Recipient e-mail was refused by the SMTP server.
		/// </summary>
		// Token: 0x04000831 RID: 2097
		BadRecipient,
		/// <summary>
		/// No recipients have been accepted by the SMTP server.
		/// </summary>
		// Token: 0x04000832 RID: 2098
		NoAcceptedRecipients,
		/// <summary>
		/// ESMTP or POP-before-SMTP authentication failed because
		/// no user account name and/or password was provided.
		/// </summary>
		// Token: 0x04000833 RID: 2099
		NoCredentials,
		/// <summary>
		/// No suitable ESMTP authentication method is supported by the SMTP server.
		/// </summary>
		// Token: 0x04000834 RID: 2100
		NoSupportedAuth,
		/// <summary>
		/// The requested authentication method is not supported by the SMTP server.
		/// </summary>
		// Token: 0x04000835 RID: 2101
		BadAuthMethod,
		/// <summary>
		/// ESMTP or POP-before-SMTP authentication failed because
		/// invalid user account name and/or password was provided.
		/// </summary>
		// Token: 0x04000836 RID: 2102
		BadCredentials,
		/// <summary>
		/// The SMTP server returned negative response.
		/// </summary>
		// Token: 0x04000837 RID: 2103
		NegativeSmtpResponse,
		/// <summary>
		/// The POP3 server returned negative response during POP-before-SMTP authentication.
		/// </summary>
		// Token: 0x04000838 RID: 2104
		NegativePop3Response,
		/// <summary>
		/// The SMTP server name could not be resolved into IP address.
		/// </summary>
		// Token: 0x04000839 RID: 2105
		SmtpResolveHostError,
		/// <summary>
		/// There was connection error with the SMTP server.
		/// </summary>
		// Token: 0x0400083A RID: 2106
		SmtpConnectionError,
		/// <summary>
		/// The POP3 server name could not be resolved into IP address. POP-before-SMTP authentication
		/// could not start.
		/// </summary>
		// Token: 0x0400083B RID: 2107
		Pop3ResolveHostError,
		/// <summary>
		/// There was connection error with the POP3 server during POP-before-SMTP authentication.
		/// </summary>
		// Token: 0x0400083C RID: 2108
		Pop3ConnectionError,
		/// <summary>
		/// Recipient was specified as <i>jdoe</i> (or <i>jdoe@</i>) rather than <i>jdoe@domain.com</i>,
		/// and <see cref="P:MailBee.Global.LocalSmtpMXServerName" /> is set to an empty string.
		/// </summary>
		// Token: 0x0400083D RID: 2109
		NoDomainInRecipientEmail,
		/// <summary>
		/// No MX or A records have been found for a recipient domain. This domain cannot accept mail. 
		/// </summary>
		// Token: 0x0400083E RID: 2110
		NoMXRecord,
		/// <summary>
		/// The DNS server responded with an error on DNS MX lookup query from MailBee.
		/// </summary>
		// Token: 0x0400083F RID: 2111
		DnsProtocolError,
		/// <summary>
		/// There was connection error with the DNS server.
		/// </summary>
		// Token: 0x04000840 RID: 2112
		DnsConnectionError,
		/// <summary>
		/// Other error.
		/// </summary>
		// Token: 0x04000841 RID: 2113
		UnknownError
	}
}
