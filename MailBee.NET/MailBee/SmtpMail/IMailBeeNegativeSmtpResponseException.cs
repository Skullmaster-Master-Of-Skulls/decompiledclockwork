using System;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// When implemented by an exception class, indicates the SMTP server returned negative response.
	/// The response data is available in text (i.e. string) form, and SMTP response status code is also available.
	/// </summary>
	// Token: 0x0200015B RID: 347
	public interface IMailBeeNegativeSmtpResponseException : IMailBeeNegativeTextResponseException
	{
		/// <summary>
		/// Gets a 3-digit SMTP response status code. 
		/// </summary>
		/// <value>An integer value in the range 400 to 599 returned by the SMTP server
		/// to indicate failure of the requested operation.</value>
		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06000C17 RID: 3095
		int ResponseCode { get; }

		/// <summary>
		/// Gets the status of whether the failure is permanent (the client should not retry
		/// later) or transient (the client may retry later).
		/// </summary>
		/// <value><b>true</b> if the failure is transient, and the client may try
		/// again at a later time; <b>false</b> if the client should not try to send the same
		/// command with the same parameters later.</value>
		/// <remarks>
		/// <para>Transient errors correspond to <i>4xx</i> status code, while permanent errors - to
		/// <i>5xx</i>.</para>
		/// <para>Typical case of a transient error is "Server is busy, try later". "Account does
		/// not exist" is a typical example of a permanent error. "Account is over quota"
		/// can be both permanent or transient error, depending on the mail server implementation.</para>
		/// </remarks>
		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06000C18 RID: 3096
		bool IsTransientError { get; }
	}
}
