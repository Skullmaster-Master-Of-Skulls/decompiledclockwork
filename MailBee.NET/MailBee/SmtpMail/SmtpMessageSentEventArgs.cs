using System;
using System.Data;
using a;
using a.d;
using a.n;
using MailBee.Mime;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Contains the event data for <see cref="E:MailBee.SmtpMail.Smtp.MessageSent" /> event.
	/// </summary>
	// Token: 0x0200014E RID: 334
	public class SmtpMessageSentEventArgs : CommonEventArgs
	{
		// Token: 0x06000BA1 RID: 2977 RVA: 0x00031208 File Offset: 0x00030208
		internal SmtpMessageSentEventArgs(MailMessage A_0, string A_1, EmailAddressCollection A_2, EmailAddressCollection A_3, EmailAddressCollection A_4, global::a.d.k A_5, string A_6, global::a.n.a A_7, bc A_8)
			: base(A_8)
		{
			this.a = A_0;
			this.e = A_1;
			this.b = A_2;
			this.c = A_3;
			this.d = A_4;
			this.f = A_5;
			this.g = A_6;
			this.h = A_7;
		}

		/// <summary>
		/// Gets the mail message which was sent.
		/// </summary>
		/// <value>A reference to the <see cref="P:MailBee.SmtpMail.SmtpMessageSentEventArgs.MailMessage" /> object representing the message which was sent.</value>
		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06000BA2 RID: 2978 RVA: 0x0003125A File Offset: 0x0003025A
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
		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06000BA3 RID: 2979 RVA: 0x00031262 File Offset: 0x00030262
		public EmailAddressCollection IntendedRecipients
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>
		/// Gets the list of recipients the message was successfully delivered to.
		/// </summary>
		/// <value>A reference to the <see cref="T:MailBee.Mime.EmailAddressCollection" /> object
		/// which contains the list of all recipients which received the message.</value>
		/// <remarks>The list of recipients returned by this property indicates which
		/// recipients have been accepted by SMTP servers the message was submitted to.
		/// <note>Although a particular domain's SMTP server may successfully accept the message for delivery
		/// (and the recipients of this domain will be added into <see cref="P:MailBee.SmtpMail.SmtpMessageSentEventArgs.SuccessfulRecipients" />)
		/// list), it still does not guarantee the server itself will deliver the message to the
		/// recipients. Many servers accept non-existent recipient e-mail addresses when
		/// the message is being submitted, and then send bounced message back to the sender
		/// if certain e-mail address is invalid.</note></remarks>
		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06000BA4 RID: 2980 RVA: 0x0003126A File Offset: 0x0003026A
		public EmailAddressCollection SuccessfulRecipients
		{
			get
			{
				return this.c;
			}
		}

		/// <summary>
		/// Gets the list of recipients the message was not delivered to.
		/// </summary>
		/// <value>A reference to the <see cref="T:MailBee.Mime.EmailAddressCollection" /> object
		/// which contains the list of all recipients which did not receive the message.</value>
		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000BA5 RID: 2981 RVA: 0x00031272 File Offset: 0x00030272
		public EmailAddressCollection FailedRecipients
		{
			get
			{
				return this.d;
			}
		}

		/// <summary>
		/// Gets the e-mail address of the sender of the mail message.
		/// </summary>
		/// <value>The pure e-mail address (<i>user@domain.com</i>, i.e. without display name or remarks)
		/// which was submitted to the SMTP server as the address of the message sender.</value>
		/// <remarks>Since <see cref="M:MailBee.SmtpMail.Smtp.Send" /> method can be used to send messages from an e-mail address different
		/// from the address specified by <see cref="P:MailBee.Mime.MailMessage.From" /> property,
		/// the developer can use <see cref="P:MailBee.SmtpMail.SmtpMessageSentEventArgs.ActualSenderEmail" /> property to obtain
		/// the actual address the message was sent from.</remarks>
		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06000BA6 RID: 2982 RVA: 0x0003127A File Offset: 0x0003027A
		public string ActualSenderEmail
		{
			get
			{
				return this.e;
			}
		}

		/// <summary>
		/// Gets the reference to the data table used for mail merge of this message.
		/// </summary>
		/// <value>A reference to the data table used for mail merge of this message,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if this mail message
		/// was not composed as a merge of <see cref="T:System.Data.DataTable" /> data with mail template.</value>
		/// <remarks>
		/// <para>For mail merge over <see cref="T:System.Data.DataTable" /> operations, <c>e.MergeTable[e.MergeRowIndex]</c> (in C# syntax, assuming <c>e</c>
		/// is an instance of <see cref="T:MailBee.SmtpMail.SmtpMessageSentEventArgs" /> class) returns
		/// <see cref="T:System.Data.DataRow" /> used for mail merge of the message sent.</para>
		/// <para>For mail merge over <see cref="T:System.Data.IDataReader" /> jobs, see <see cref="P:MailBee.SmtpMail.SmtpMessageSentEventArgs.MergeDataReader" /> property.</para>
		/// </remarks>
		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000BA7 RID: 2983 RVA: 0x00031282 File Offset: 0x00030282
		public DataTable MergeTable
		{
			get
			{
				if (this.f != null)
				{
					return this.f.c();
				}
				return null;
			}
		}

		/// <summary>
		/// Gets the index of the data row used for mail merge of this message.
		/// </summary>
		/// <value>The index of the data row in <see cref="P:MailBee.SmtpMail.SmtpMessageSentEventArgs.MergeTable" /> data table used for mail merge of this message,
		/// or zero if this mail message was not composed as a merge of <see cref="T:System.Data.DataTable" /> data with mail template.</value>
		/// <remarks>
		/// <para>For mail merge operations, <c>e.MergeTable[e.MergeRowIndex]</c> (in C# syntax, assuming <c>e</c>
		/// is an instance of <see cref="T:MailBee.SmtpMail.SmtpMessageSentEventArgs" /> class) returns
		/// <see cref="T:System.Data.DataRow" /> used for mail merge of the message sent.</para>
		/// <para>This property returns zero for mail merge over <see cref="T:System.Data.IDataReader" /> jobs.</para>
		/// </remarks>
		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06000BA8 RID: 2984 RVA: 0x00031299 File Offset: 0x00030299
		public int MergeRowIndex
		{
			get
			{
				if (this.f != null)
				{
					return this.f.a();
				}
				return 0;
			}
		}

		/// <summary>
		/// Gets the reference to the data reader used for mail merge of this message.
		/// </summary>
		/// <remarks>See <see cref="P:MailBee.SmtpMail.SmtpSendingMessageEventArgs.MergeDataReader" /> for explanations.</remarks>
		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06000BA9 RID: 2985 RVA: 0x000312B0 File Offset: 0x000302B0
		public IDataReader MergeDataReader
		{
			get
			{
				if (this.f != null)
				{
					return this.f.e();
				}
				return null;
			}
		}

		/// <summary>
		/// Gets the array of all fields' values of the current row of the data reader.
		/// </summary>
		/// <remarks>See <see cref="P:MailBee.SmtpMail.SmtpSendingMessageEventArgs.MergeDataReaderRowValues" /> for explanations.</remarks>
		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06000BAA RID: 2986 RVA: 0x000312C7 File Offset: 0x000302C7
		public object[] MergeDataReaderRowValues
		{
			get
			{
				if (this.f != null)
				{
					return this.f.d();
				}
				return null;
			}
		}

		/// <summary>
		/// Gets the array of all fields' names of the current row of the data reader.
		/// </summary>
		/// <remarks>See <see cref="P:MailBee.SmtpMail.SmtpSendingMessageEventArgs.MergeDataReaderColumnNames" /> for explanations.</remarks>
		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000BAB RID: 2987 RVA: 0x000312DE File Offset: 0x000302DE
		public string[] MergeDataReaderColumnNames
		{
			get
			{
				if (this.f != null)
				{
					return this.f.b();
				}
				return null;
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06000BAC RID: 2988 RVA: 0x000312F5 File Offset: 0x000302F5
		internal global::a.d.k Merge
		{
			get
			{
				return this.f;
			}
		}

		/// <summary>
		/// Gets the tag assigned by the developer to <see cref="T:MailBee.SmtpMail.SendMailJob" /> of processing the given message.
		/// </summary>
		/// <value>A string assigned by the developer to <see cref="T:MailBee.SmtpMail.SendMailJob" /> object associated with the given message, or empty string if tag was not assigned.</value>
		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06000BAD RID: 2989 RVA: 0x000312FD File Offset: 0x000302FD
		public string Tag
		{
			get
			{
				return this.g;
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06000BAE RID: 2990 RVA: 0x00031305 File Offset: 0x00030305
		internal global::a.n.a AddrCheck
		{
			get
			{
				return this.h;
			}
		}

		// Token: 0x04000859 RID: 2137
		private MailMessage a;

		// Token: 0x0400085A RID: 2138
		private EmailAddressCollection b;

		// Token: 0x0400085B RID: 2139
		private EmailAddressCollection c;

		// Token: 0x0400085C RID: 2140
		private EmailAddressCollection d;

		// Token: 0x0400085D RID: 2141
		private string e;

		// Token: 0x0400085E RID: 2142
		private global::a.d.k f;

		// Token: 0x0400085F RID: 2143
		private string g;

		// Token: 0x04000860 RID: 2144
		private global::a.n.a h;
	}
}
