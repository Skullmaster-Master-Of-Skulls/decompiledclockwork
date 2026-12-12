using System;
using System.Data;
using a;
using a.d;
using a.n;
using MailBee.Mime;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Contains the event data for <see cref="E:MailBee.SmtpMail.Smtp.MessageNotSent" /> event.
	/// </summary>
	// Token: 0x02000150 RID: 336
	public class SmtpMessageNotSentEventArgs : CommonEventArgs
	{
		// Token: 0x06000BB3 RID: 2995 RVA: 0x0003130D File Offset: 0x0003030D
		internal SmtpMessageNotSentEventArgs(MailMessage A_0, string A_1, EmailAddressCollection A_2, MailBeeException A_3, global::a.d.k A_4, string A_5, global::a.n.a A_6, bc A_7)
			: base(A_7)
		{
			this.a = A_0;
			this.c = A_1;
			this.b = A_2;
			this.d = A_3;
			this.e = A_4;
			this.f = A_5;
			this.g = A_6;
		}

		/// <summary>
		/// Gets the mail message which could not be sent.
		/// </summary>
		/// <value>A reference to the <see cref="P:MailBee.SmtpMail.SmtpMessageNotSentEventArgs.MailMessage" /> object representing the message which could not be sent.</value>
		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000BB4 RID: 2996 RVA: 0x0003134C File Offset: 0x0003034C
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
		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06000BB5 RID: 2997 RVA: 0x00031354 File Offset: 0x00030354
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
		/// the developer can use <see cref="P:MailBee.SmtpMail.SmtpMessageNotSentEventArgs.ActualSenderEmail" /> property to obtain
		/// the actual address the message was sent from.</remarks>
		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06000BB6 RID: 2998 RVA: 0x0003135C File Offset: 0x0003035C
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
		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000BB7 RID: 2999 RVA: 0x00031364 File Offset: 0x00030364
		public MailBeeException Reason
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
		/// <para>For mail merge over <see cref="T:System.Data.IDataReader" /> jobs, see <see cref="P:MailBee.SmtpMail.SmtpMessageNotSentEventArgs.MergeDataReader" /> property.</para>
		/// </remarks>
		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000BB8 RID: 3000 RVA: 0x0003136C File Offset: 0x0003036C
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
		/// <value>The index of the data row in <see cref="P:MailBee.SmtpMail.SmtpMessageNotSentEventArgs.MergeTable" /> data table used for mail merge of this message,
		/// or zero if this mail message was not composed as a merge of <see cref="T:System.Data.DataTable" /> data with mail template.</value>
		/// <remarks>
		/// <para>For mail merge operations, <c>e.MergeTable[e.MergeRowIndex]</c> (in C# syntax, assuming <c>e</c>
		/// is an instance of <see cref="T:MailBee.SmtpMail.SmtpMessageNotSentEventArgs" /> class) returns
		/// <see cref="T:System.Data.DataRow" /> used for mail merge of the message which could not be sent.</para>
		/// <para>This property returns zero for mail merge over <see cref="T:System.Data.IDataReader" /> jobs.</para>
		/// </remarks>
		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000BB9 RID: 3001 RVA: 0x00031383 File Offset: 0x00030383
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
		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000BBA RID: 3002 RVA: 0x0003139A File Offset: 0x0003039A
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
		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000BBB RID: 3003 RVA: 0x000313B1 File Offset: 0x000303B1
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
		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000BBC RID: 3004 RVA: 0x000313C8 File Offset: 0x000303C8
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

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000BBD RID: 3005 RVA: 0x000313DF File Offset: 0x000303DF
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
		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000BBE RID: 3006 RVA: 0x000313E7 File Offset: 0x000303E7
		public string Tag
		{
			get
			{
				return this.f;
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000BBF RID: 3007 RVA: 0x000313EF File Offset: 0x000303EF
		internal global::a.n.a AddrCheck
		{
			get
			{
				return this.g;
			}
		}

		// Token: 0x04000861 RID: 2145
		private MailMessage a;

		// Token: 0x04000862 RID: 2146
		private EmailAddressCollection b;

		// Token: 0x04000863 RID: 2147
		private string c;

		// Token: 0x04000864 RID: 2148
		private MailBeeException d;

		// Token: 0x04000865 RID: 2149
		private global::a.d.k e;

		// Token: 0x04000866 RID: 2150
		private string f;

		// Token: 0x04000867 RID: 2151
		private global::a.n.a g;
	}
}
