using System;
using System.Runtime.Serialization;
using a;
using MailBee.Mime;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// The exception that is thrown when the SMTP server responds with a negative reply
	/// (<i>4xx</i> or <i>5xx</i>, such as <i>501</i>) during send mail operation.
	/// </summary>
	// Token: 0x0200016C RID: 364
	public abstract class MailBeeSmtpSendNegativeResponseException : MailBeeSmtpNegativeResponseException, IMailBeeSmtpSendNeedsResetException
	{
		// Token: 0x06000C43 RID: 3139 RVA: 0x00031ACA File Offset: 0x00030ACA
		internal MailBeeSmtpSendNegativeResponseException(int A_0, ai A_1, at A_2, MailMessage A_3, string A_4, EmailAddressCollection A_5)
			: base(A_0, A_1, A_2)
		{
			this.a = A_3;
			this.c = A_4;
			this.b = A_5;
		}

		// Token: 0x06000C44 RID: 3140 RVA: 0x00031AED File Offset: 0x00030AED
		protected MailBeeSmtpSendNegativeResponseException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <summary>
		/// Gets the mail message which is being sent.
		/// </summary>
		/// <value>A reference to the <see cref="P:MailBee.SmtpMail.MailBeeSmtpSendNegativeResponseException.MailMessage" /> object representing the message which is being sent.</value>
		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06000C45 RID: 3141 RVA: 0x00031AF7 File Offset: 0x00030AF7
		public MailMessage MailMessage
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>
		/// Gets the list of recipients the message is addressed to.
		/// </summary>
		/// <value>A reference to the <see cref="T:MailBee.Mime.EmailAddressCollection" /> object
		/// which contains the list of all recipients to the message.</value>
		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06000C46 RID: 3142 RVA: 0x00031AFF File Offset: 0x00030AFF
		public EmailAddressCollection ActualRecipients
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>
		/// Gets the e-mail address of the sender of the mail message.
		/// </summary>
		/// <value>The pure e-mail address (<i>user@domain.com</i>, i.e. without display name or remarks)
		/// which was submitted to the SMTP server as the address of the message sender.</value>
		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06000C47 RID: 3143 RVA: 0x00031B07 File Offset: 0x00030B07
		public string ActualSenderEmail
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x040008A3 RID: 2211
		private new MailMessage a;

		// Token: 0x040008A4 RID: 2212
		private EmailAddressCollection b;

		// Token: 0x040008A5 RID: 2213
		private string c;
	}
}
