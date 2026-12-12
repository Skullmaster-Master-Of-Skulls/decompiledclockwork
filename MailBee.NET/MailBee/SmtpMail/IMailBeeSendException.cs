using System;
using MailBee.Mime;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// When implemented by an exception class, indicates the exception is related to send mail
	/// operation. The list of the recipients, the sender e-mail address, and the mail
	/// message itself is available.
	/// </summary>
	// Token: 0x02000165 RID: 357
	public interface IMailBeeSendException
	{
		/// <summary>
		/// Gets the mail message which is being sent.
		/// </summary>
		/// <value>A reference to the <see cref="P:MailBee.SmtpMail.IMailBeeSendException.MailMessage" /> object representing the message which is being sent.</value>
		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06000C2E RID: 3118
		MailMessage MailMessage { get; }

		/// <summary>
		/// Gets the list of recipients the message is addressed to.
		/// </summary>
		/// <value>A reference to the <see cref="T:MailBee.Mime.EmailAddressCollection" /> object
		/// which contains the list of all recipients to the message.</value>
		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06000C2F RID: 3119
		EmailAddressCollection ActualRecipients { get; }

		/// <summary>
		/// Gets the e-mail address of the sender of the mail message.
		/// </summary>
		/// <value>The pure e-mail address (<i>user@domain.com</i>, i.e. without display name or remarks)
		/// which was submitted to the SMTP server as the address of the message sender.</value>
		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06000C30 RID: 3120
		string ActualSenderEmail { get; }
	}
}
