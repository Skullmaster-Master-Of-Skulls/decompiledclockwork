using System;
using System.Data;
using a;
using a.d;
using a.n;
using MailBee.Mime;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Contains the event data for <see cref="E:MailBee.SmtpMail.Smtp.TransientErrorOccurred" /> event.
	/// </summary>
	// Token: 0x02000152 RID: 338
	public class SmtpTransientErrorOccurredEventArgs : CommonEventArgs
	{
		// Token: 0x06000BC4 RID: 3012 RVA: 0x000313F8 File Offset: 0x000303F8
		internal SmtpTransientErrorOccurredEventArgs(MailMessage A_0, string A_1, EmailAddressCollection A_2, MailBeeSmtpNegativeResponseException A_3, global::a.d.k A_4, string A_5, global::a.n.a A_6, bc A_7)
			: base(A_7)
		{
			this.a = A_0;
			this.c = A_1;
			this.b = A_2;
			this.d = A_3;
			this.e = A_4;
			this.f = A_5;
			this.g = A_6;
			this.h = true;
		}

		/// <summary>
		/// Gets the mail message which could not be sent.
		/// </summary>
		/// <value>A reference to the <see cref="P:MailBee.SmtpMail.SmtpTransientErrorOccurredEventArgs.MailMessage" /> object representing the message which could not be sent.</value>
		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000BC5 RID: 3013 RVA: 0x00031449 File Offset: 0x00030449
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
		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000BC6 RID: 3014 RVA: 0x00031451 File Offset: 0x00030451
		public EmailAddressCollection IntendedRecipients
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
		/// <remarks>Since <see cref="M:MailBee.SmtpMail.Smtp.Send" /> method can be used to send messages from an e-mail address different
		/// from the address specified by <see cref="P:MailBee.Mime.MailMessage.From" /> property,
		/// the developer can use <see cref="P:MailBee.SmtpMail.SmtpTransientErrorOccurredEventArgs.ActualSenderEmail" /> property to obtain
		/// the actual address the message was sent from.</remarks>
		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000BC7 RID: 3015 RVA: 0x00031459 File Offset: 0x00030459
		public string ActualSenderEmail
		{
			get
			{
				return this.c;
			}
		}

		/// <summary>
		/// Gets the exception describing the error which prevented the message from being sent.
		/// </summary>
		/// <value>A reference to the exception.</value>
		/// <remarks>The error reason of <see cref="E:MailBee.SmtpMail.Smtp.TransientErrorOccurred" /> events if always negative response from an SMTP server (it's pretty specific type of errors).
		/// Other errors like connection failures, network issues, etc won't case this event occur. So you can be sure that you have SMTP error code,
		/// human-readable description returned by the SMTP server, etc.</remarks>
		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000BC8 RID: 3016 RVA: 0x00031461 File Offset: 0x00030461
		public MailBeeSmtpNegativeResponseException Reason
		{
			get
			{
				return this.d;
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
		/// is an instance of <see cref="T:MailBee.SmtpMail.SmtpMessageNotSentEventArgs" /> class) returns
		/// <see cref="T:System.Data.DataRow" /> used for mail merge of the message which could not be sent.</para>
		/// <para>For mail merge over <see cref="T:System.Data.IDataReader" /> jobs, see <see cref="P:MailBee.SmtpMail.SmtpTransientErrorOccurredEventArgs.MergeDataReader" /> property.</para>
		/// </remarks>
		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000BC9 RID: 3017 RVA: 0x00031469 File Offset: 0x00030469
		public DataTable MergeTable
		{
			get
			{
				if (this.e != null)
				{
					return this.e.c();
				}
				return null;
			}
		}

		/// <summary>
		/// Gets the index of the data row used for mail merge of this message.
		/// </summary>
		/// <value>The index of the data row in <see cref="P:MailBee.SmtpMail.SmtpTransientErrorOccurredEventArgs.MergeTable" /> data table used for mail merge of this message,
		/// or zero if this mail message was not composed as a merge of <see cref="T:System.Data.DataTable" /> data with mail template.</value>
		/// <remarks>
		/// <para>For mail merge operations, <c>e.MergeTable[e.MergeRowIndex]</c> (in C# syntax, assuming <c>e</c>
		/// is an instance of <see cref="T:MailBee.SmtpMail.SmtpMessageNotSentEventArgs" /> class) returns
		/// <see cref="T:System.Data.DataRow" /> used for mail merge of the message which could not be sent.</para>
		/// <para>This property returns zero for mail merge over <see cref="T:System.Data.IDataReader" /> jobs.</para>
		/// </remarks>
		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000BCA RID: 3018 RVA: 0x00031480 File Offset: 0x00030480
		public int MergeRowIndex
		{
			get
			{
				if (this.e != null)
				{
					return this.e.a();
				}
				return 0;
			}
		}

		/// <summary>
		/// Gets the reference to the data reader used for mail merge of this message.
		/// </summary>
		/// <remarks>See <see cref="P:MailBee.SmtpMail.SmtpSendingMessageEventArgs.MergeDataReader" /> for explanations.</remarks>
		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06000BCB RID: 3019 RVA: 0x00031497 File Offset: 0x00030497
		public IDataReader MergeDataReader
		{
			get
			{
				if (this.e != null)
				{
					return this.e.e();
				}
				return null;
			}
		}

		/// <summary>
		/// Gets the array of all fields' values of the current row of the data reader.
		/// </summary>
		/// <remarks>See <see cref="P:MailBee.SmtpMail.SmtpSendingMessageEventArgs.MergeDataReaderRowValues" /> for explanations.</remarks>
		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06000BCC RID: 3020 RVA: 0x000314AE File Offset: 0x000304AE
		public object[] MergeDataReaderRowValues
		{
			get
			{
				if (this.e != null)
				{
					return this.e.d();
				}
				return null;
			}
		}

		/// <summary>
		/// Gets the array of all fields' names of the current row of the data reader.
		/// </summary>
		/// <remarks>See <see cref="P:MailBee.SmtpMail.SmtpSendingMessageEventArgs.MergeDataReaderColumnNames" /> for explanations.</remarks>
		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06000BCD RID: 3021 RVA: 0x000314C5 File Offset: 0x000304C5
		public string[] MergeDataReaderColumnNames
		{
			get
			{
				if (this.e != null)
				{
					return this.e.b();
				}
				return null;
			}
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06000BCE RID: 3022 RVA: 0x000314DC File Offset: 0x000304DC
		internal global::a.d.k Merge
		{
			get
			{
				return this.e;
			}
		}

		/// <summary>
		/// Gets the tag assigned by the developer to <see cref="T:MailBee.SmtpMail.SendMailJob" /> of processing the given message.
		/// </summary>
		/// <value>A string assigned by the developer to <see cref="T:MailBee.SmtpMail.SendMailJob" /> object associated with the given message, or empty string if tag was not assigned.</value>
		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000BCF RID: 3023 RVA: 0x000314E4 File Offset: 0x000304E4
		public string Tag
		{
			get
			{
				return this.f;
			}
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06000BD0 RID: 3024 RVA: 0x000314EC File Offset: 0x000304EC
		internal global::a.n.a AddrCheck
		{
			get
			{
				return this.g;
			}
		}

		/// <summary>
		/// Gets or sets if MailBee must continue sending attempts with another SMTP server at its disposal.
		/// </summary>
		/// <value>If <b>true</b>, another server will be retried. If <b>false</b>, no more sending attempts with other servers will be made. The default value is <b>true</b> for sends via SMTP relay
		/// and <b>false</b> for direct sends via DNS MX lookup.</value>
		/// <remarks>You can analyze <see cref="P:MailBee.SmtpMail.SmtpTransientErrorOccurredEventArgs.Reason" /> in more detail to decide whether to keep trying or not.</remarks>
		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06000BD1 RID: 3025 RVA: 0x000314F4 File Offset: 0x000304F4
		// (set) Token: 0x06000BD2 RID: 3026 RVA: 0x000314FC File Offset: 0x000304FC
		public bool Continue
		{
			get
			{
				return this.h;
			}
			set
			{
				this.h = value;
			}
		}

		// Token: 0x04000868 RID: 2152
		private MailMessage a;

		// Token: 0x04000869 RID: 2153
		private EmailAddressCollection b;

		// Token: 0x0400086A RID: 2154
		private string c;

		// Token: 0x0400086B RID: 2155
		private MailBeeSmtpNegativeResponseException d;

		// Token: 0x0400086C RID: 2156
		private global::a.d.k e;

		// Token: 0x0400086D RID: 2157
		private string f;

		// Token: 0x0400086E RID: 2158
		private global::a.n.a g;

		// Token: 0x0400086F RID: 2159
		private bool h;
	}
}
