using System;
using System.Text;

namespace MailBee
{
	/// <summary>
	/// When implemented by an exception class, indicates the server returned negative response,
	/// and the response data is available in text (i.e. string) form.
	/// </summary>
	// Token: 0x02000061 RID: 97
	public interface IMailBeeNegativeTextResponseException : IMailBeeNegativeResponseException
	{
		/// <summary>
		/// Gets the encoding which was used to convert response bytes received from the server
		/// into a string.
		/// </summary>
		/// <value>The <see cref="T:System.Text.Encoding" /> which was used to convert response bytes received from the server
		/// into a string.</value>
		/// <remarks>This encoding is taken from <b>ResponseEncoding</b> property value (such as
		/// <see cref="P:MailBee.Pop3Mail.Pop3.ResponseEncoding">Pop3.ResponseEncoding</see>,
		/// <see cref="P:MailBee.ImapMail.Imap.ResponseEncoding">Imap.ResponseEncoding</see> or
		/// <see cref="P:MailBee.SmtpMail.Smtp.ResponseEncoding">Smtp.ResponseEncoding</see>).</remarks>
		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000390 RID: 912
		Encoding ResponseEncoding { get; }

		/// <summary>
		/// Gets the string which contains the negative response data.
		/// </summary>
		/// <value>The string which contains the negative response data.</value>
		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000391 RID: 913
		string ResponseString { get; }
	}
}
