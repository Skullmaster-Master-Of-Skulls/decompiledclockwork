using System;
using System.Runtime.Serialization;
using a;
using MailBee.Mime;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// An abstract parent for all exceptions that are thrown when the component determines
	/// the message could not be submitted to the SMTP server even before starting the actual submission.
	/// </summary>
	/// <remarks>For instance, if the message source data size exceeds the maximum size of
	/// the message allowed by the SMTP server for submission, it makes no sense to start
	/// the actual submission. The server would reject the message anyway.</remarks>
	// Token: 0x02000168 RID: 360
	public abstract class MailBeeSmtpMessageNotAllowedException : MailBeeEmailProtocolException, IMailBeeSmtpSendException
	{
		// Token: 0x06000C31 RID: 3121 RVA: 0x000319D8 File Offset: 0x000309D8
		internal MailBeeSmtpMessageNotAllowedException(int A_0, ai A_1, MailMessage A_2, string A_3, EmailAddressCollection A_4)
			: base(A_0, A_1)
		{
			this.a = A_2;
			this.c = A_3;
			this.b = A_4;
		}

		// Token: 0x06000C32 RID: 3122 RVA: 0x000319F9 File Offset: 0x000309F9
		protected MailBeeSmtpMessageNotAllowedException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <summary>
		/// Gets the mail message which is being sent.
		/// </summary>
		/// <value>A reference to the <see cref="P:MailBee.SmtpMail.MailBeeSmtpMessageNotAllowedException.MailMessage" /> object representing the message which is being sent.</value>
		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06000C33 RID: 3123 RVA: 0x00031A03 File Offset: 0x00030A03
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
		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06000C34 RID: 3124 RVA: 0x00031A0B File Offset: 0x00030A0B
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
		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06000C35 RID: 3125 RVA: 0x00031A13 File Offset: 0x00030A13
		public string ActualSenderEmail
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x04000899 RID: 2201
		private MailMessage a;

		// Token: 0x0400089A RID: 2202
		private EmailAddressCollection b;

		// Token: 0x0400089B RID: 2203
		private string c;
	}
}
