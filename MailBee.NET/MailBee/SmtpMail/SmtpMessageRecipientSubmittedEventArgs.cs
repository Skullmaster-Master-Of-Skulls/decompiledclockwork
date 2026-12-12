using System;
using a;
using MailBee.Mime;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Contains the event data for <see cref="E:MailBee.SmtpMail.Smtp.MessageRecipientSubmitted" /> event.
	/// </summary>
	// Token: 0x02000148 RID: 328
	public class SmtpMessageRecipientSubmittedEventArgs : CommonEventArgs
	{
		// Token: 0x06000B83 RID: 2947 RVA: 0x00031108 File Offset: 0x00030108
		internal SmtpMessageRecipientSubmittedEventArgs(MailMessage A_0, string A_1, bool A_2, bool A_3, string A_4, bc A_5)
			: base(A_5)
		{
			this.a = A_0;
			this.b = A_1;
			this.c = A_2;
			this.d = A_3;
			this.e = A_4;
		}

		/// <summary>
		/// Gets the mail message which is being sent.
		/// </summary>
		/// <value>A reference to the <see cref="P:MailBee.SmtpMail.SmtpMessageRecipientSubmittedEventArgs.MailMessage" /> object representing the message which is being sent.</value>
		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000B84 RID: 2948 RVA: 0x00031137 File Offset: 0x00030137
		public MailMessage MailMessage
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>
		/// Gets the e-mail address of the recipient of the mail message.
		/// </summary>
		/// <value>The pure e-mail address (<i>user@domain.com</i>, i.e. without display name or remarks)
		/// of the mail message recipient which was accepted or refused by the SMTP server.</value>
		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000B85 RID: 2949 RVA: 0x0003113F File Offset: 0x0003013F
		public string RecipientEmail
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>
		/// Gets the status of submission of the recipient e-mail address to the SMTP server.
		/// </summary>
		/// <value><b>true</b> if the recipient e-mail address was accepted by the SMTP
		/// server; <b>false</b> is the SMTP server rejected this address.</value>
		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06000B86 RID: 2950 RVA: 0x00031147 File Offset: 0x00030147
		public bool Result
		{
			get
			{
				return this.c;
			}
		}

		/// <summary>
		/// Gets or sets whether to proceed with sending this message if the server rejected the given recipient.
		/// </summary>
		/// <value>If <b>true</b> or <see cref="P:MailBee.SmtpMail.SmtpMessageRecipientSubmittedEventArgs.Result" /> is <b>true</b>, will proceed with sending the message;
		/// if <b>false</b> and <see cref="P:MailBee.SmtpMail.SmtpMessageRecipientSubmittedEventArgs.Result" /> is also <b>false</b>, MailBee throw <see cref="T:MailBee.SmtpMail.MailBeeSmtpRefusedRecipientException" />. The default value
		/// is <see cref="P:MailBee.SmtpMail.SmtpServer.AllowRefusedRecipients">SmtpServer.AllowRefusedRecipients</see>.</value>
		/// <remarks>
		/// <para>You can set this property value to <b>false</b> in case if you encounter
		/// that an important recipient was rejected by the server (this requires you to allow failed recipients first
		/// by setting <see cref="P:MailBee.SmtpMail.SmtpServer.AllowRefusedRecipients">SmtpServer.AllowRefusedRecipients</see> to <b>true</b>.</para>
		/// <para>Or, you can leave <see cref="P:MailBee.SmtpMail.SmtpServer.AllowRefusedRecipients">SmtpServer.AllowRefusedRecipients</see> in its default state <b>false</b>
		/// (so that failed recipients would generally not be allowed) but set <see cref="P:MailBee.SmtpMail.SmtpMessageRecipientSubmittedEventArgs.AllowRefusedRecipient" />
		/// to <b>true</b> for some particular recipients which you find not important.</para>
		/// </remarks>
		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06000B87 RID: 2951 RVA: 0x0003114F File Offset: 0x0003014F
		// (set) Token: 0x06000B88 RID: 2952 RVA: 0x00031157 File Offset: 0x00030157
		public bool AllowRefusedRecipient
		{
			get
			{
				return this.d;
			}
			set
			{
				this.d = value;
			}
		}

		/// <summary>
		/// Gets the string containing the status line of the SMTP server response.
		/// </summary>
		/// <value>The status string of the SMTP server response to the recipient submission attempt.</value>
		/// <remarks>
		/// <para>This value can be used to determine why the server refused a certain recipient.</para>
		/// <para>Examples of the values returned by this property:
		/// <list type="bullet">
		/// <item><description><i>250 good@address.com accepted</i> (positive)</description></item>
		/// <item><description><i>501 bad@@@address.com syntax error</i> (negative)</description></item>
		/// </list>
		/// </para></remarks>
		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000B89 RID: 2953 RVA: 0x00031160 File Offset: 0x00030160
		public string ServerStatusMessage
		{
			get
			{
				return this.e;
			}
		}

		// Token: 0x0400084B RID: 2123
		private MailMessage a;

		// Token: 0x0400084C RID: 2124
		private string b;

		// Token: 0x0400084D RID: 2125
		private bool c;

		// Token: 0x0400084E RID: 2126
		private bool d;

		// Token: 0x0400084F RID: 2127
		private string e;
	}
}
