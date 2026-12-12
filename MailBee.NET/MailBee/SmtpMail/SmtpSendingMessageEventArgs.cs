using System;
using System.Data;
using a;
using a.d;
using MailBee.Mime;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Contains the event data for <see cref="E:MailBee.SmtpMail.Smtp.SendingMessage" /> event.
	/// </summary>
	// Token: 0x02000144 RID: 324
	public class SmtpSendingMessageEventArgs : CommonEventArgs
	{
		// Token: 0x06000B68 RID: 2920 RVA: 0x00030FDD File Offset: 0x0002FFDD
		internal SmtpSendingMessageEventArgs(MailMessage A_0, string A_1, EmailAddressCollection A_2, DeliveryNotificationOptions A_3, global::a.d.k A_4, string A_5, bc A_6)
			: base(A_6)
		{
			this.a = A_0;
			this.c = A_1;
			this.b = A_2;
			this.d = A_3;
			this.e = A_4;
			this.f = A_5;
			this.g = true;
		}

		/// <summary>
		/// Gets the mail message which is about to be sent.
		/// </summary>
		/// <value>A reference to the <see cref="P:MailBee.SmtpMail.SmtpSendingMessageEventArgs.MailMessage" /> object representing the mail message to be sent.</value>
		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000B69 RID: 2921 RVA: 0x0003101B File Offset: 0x0003001B
		public MailMessage MailMessage
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>
		/// Gets or sets the list of recipients the message is addressed to.
		/// </summary>
		/// <value>A reference to the <see cref="T:MailBee.Mime.EmailAddressCollection" /> object
		/// which contains the list of all recipients to the message.</value>
		/// <remarks>
		/// <para>Since MailBee allows sending messages to e-mail addresses different
		/// from the addresses specified by <see cref="P:MailBee.Mime.MailMessage.To" />,
		/// <see cref="P:MailBee.Mime.MailMessage.Cc" />, and <see cref="P:MailBee.Mime.MailMessage.Bcc" /> properties,
		/// the developer can use <see cref="P:MailBee.SmtpMail.SmtpSendingMessageEventArgs.ActualRecipients" /> property to obtain
		/// the actual addresses the message is sent to.</para>
		/// <para>The developer may also set this property to change the recipients of the mail message.
		/// Passing a null reference (<b>Nothing</b> in Visual Basic) will make the message be sent
		/// to the recipients returned by <see cref="M:MailBee.Mime.MailMessage.GetAllRecipients" /> method.</para>
		/// </remarks>
		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000B6A RID: 2922 RVA: 0x00031023 File Offset: 0x00030023
		// (set) Token: 0x06000B6B RID: 2923 RVA: 0x0003102B File Offset: 0x0003002B
		public EmailAddressCollection ActualRecipients
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		/// <summary>
		/// Gets or sets the e-mail address of the sender of the mail message.
		/// </summary>
		/// <value>The pure e-mail address (<i>user@domain.com</i>, i.e. without display name or remarks)
		/// of the message sender.</value>
		/// <remarks>
		/// <para>Since MailBee allows sending messages from an e-mail address different
		/// from the address specified by <see cref="P:MailBee.Mime.MailMessage.From" /> property,
		/// the developer can use <see cref="P:MailBee.SmtpMail.SmtpSendingMessageEventArgs.ActualSenderEmail" /> property to obtain
		/// the actual address the message is sent from.</para>
		/// <para>The developer may also set this address to change the sender of the mail message.
		/// Passing a null reference (<b>Nothing</b> in Visual Basic) will make the message be sent
		/// from <see cref="P:MailBee.Mime.MailMessage.From" /> address.</para>
		/// </remarks>
		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000B6C RID: 2924 RVA: 0x00031034 File Offset: 0x00030034
		// (set) Token: 0x06000B6D RID: 2925 RVA: 0x0003103C File Offset: 0x0003003C
		public string ActualSenderEmail
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		/// <summary>
		/// Gets the delivery status notification settings of the mail message to be sent.
		/// </summary>
		/// <value>A reference to the <see cref="T:MailBee.SmtpMail.DeliveryNotificationOptions" /> object representing the DSN settings specified for the message.</value>
		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000B6E RID: 2926 RVA: 0x00031045 File Offset: 0x00030045
		public DeliveryNotificationOptions DeliveryNotification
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
		/// is an instance of <see cref="T:MailBee.SmtpMail.SmtpSendingMessageEventArgs" /> class) returns
		/// <see cref="T:System.Data.DataRow" /> used for mail merge of the message being sent.</para>
		/// <para>For mail merge over <see cref="T:System.Data.IDataReader" /> jobs, see <see cref="P:MailBee.SmtpMail.SmtpSendingMessageEventArgs.MergeDataReader" /> property.</para>
		/// </remarks>
		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06000B6F RID: 2927 RVA: 0x0003104D File Offset: 0x0003004D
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
		/// <value>The index of the data row in <see cref="P:MailBee.SmtpMail.SmtpSendingMessageEventArgs.MergeTable" /> data table used for mail merge of this message,
		/// or zero if this mail message was not composed as a merge of <see cref="T:System.Data.DataTable" /> data with mail template.</value>
		/// <remarks>
		/// <para>For mail merge operations, <c>e.MergeTable[e.MergeRowIndex]</c> (in C# syntax, assuming <c>e</c>
		/// is an instance of <see cref="T:MailBee.SmtpMail.SmtpSendingMessageEventArgs" /> class) returns
		/// <see cref="T:System.Data.DataRow" /> used for mail merge of the message being sent.</para>
		/// <para>This property returns zero for mail merge over <see cref="T:System.Data.IDataReader" /> jobs.</para>
		/// </remarks>
		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06000B70 RID: 2928 RVA: 0x00031064 File Offset: 0x00030064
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
		/// <value>A reference to the data reader if it was passed as an input, or a null reference (<b>Nothing</b> in Visual Basic)
		/// if the input wasn't a data reader.</value>
		/// <remarks>
		/// Note that you must not advance the position of data reader (such as with <see cref="M:System.Data.IDataReader.Read" /> method).
		/// MailBee will do this itself.
		/// Also, if the mail merge process is multi-threaded, you cannot use this property to access the current row. Another thread
		/// may already use the reader to read the next data row. Use <see cref="P:MailBee.SmtpMail.SmtpSendingMessageEventArgs.MergeDataReaderRowValues" /> and <see cref="P:MailBee.SmtpMail.SmtpSendingMessageEventArgs.MergeDataReaderColumnNames" />
		/// propeties to read the field values corresponding to the current row.</remarks>
		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06000B71 RID: 2929 RVA: 0x0003107B File Offset: 0x0003007B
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
		/// <value>A reference to the result of <see cref="M:System.Data.IDataRecord.GetValues(System.Object[])" /> call made at the moment when the component extracted data
		/// from the current data row, or a null reference (<b>Nothing</b> in Visual Basic) in case if the input wasn't <see cref="T:System.Data.IDataReader" />.</value>
		/// <remarks>This property is useful in case of multi-threaded mail merge when the <see cref="T:System.Data.IDataReader" /> could have already advance to next records
		/// to the moment when this event occurs. It guarantees that the data in this array will correspond to that e-mail address for which this event was raised.</remarks>
		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000B72 RID: 2930 RVA: 0x00031092 File Offset: 0x00030092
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
		/// <value>A reference to the string array where each item is the result of <see cref="M:System.Data.IDataRecord.GetName(System.Int32)" /> call for each column, made at the moment when the component extracted data
		/// from the current data row, or a null reference (<b>Nothing</b> in Visual Basic) in case if the input wasn't <see cref="T:System.Data.IDataReader" />.</value>
		/// <remarks>
		/// <para>Can be used in conjunction with <see cref="P:MailBee.SmtpMail.SmtpSendingMessageEventArgs.MergeDataReaderRowValues" /> property to access elements by their names, such as
		/// with <c>e.MergeDataReaderRowValues[Array.IndexOf(e.MergeDataReaderColumnNames, "id")]</c> call (in C# syntax, assuming <c>e</c> is <see cref="T:MailBee.SmtpMail.SmtpSendingMessageEventArgs" /> instance).
		/// </para>
		/// <para>If you know the index of the field you need to access, you can use it directly, such as <c>e.MergeDataReaderRowValues[0]</c>.</para>
		/// </remarks>
		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000B73 RID: 2931 RVA: 0x000310A9 File Offset: 0x000300A9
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

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000B74 RID: 2932 RVA: 0x000310C0 File Offset: 0x000300C0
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
		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000B75 RID: 2933 RVA: 0x000310C8 File Offset: 0x000300C8
		public string Tag
		{
			get
			{
				return this.f;
			}
		}

		/// <summary>
		/// Gets or sets whether this message will be sent.
		/// </summary>
		/// <value>If <b>true</b>, the message will be sent; otherwise, it will be ignored. The default value is <b>true</b>.</value>
		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000B76 RID: 2934 RVA: 0x000310D0 File Offset: 0x000300D0
		// (set) Token: 0x06000B77 RID: 2935 RVA: 0x000310D8 File Offset: 0x000300D8
		public bool SendIt
		{
			get
			{
				return this.g;
			}
			set
			{
				this.g = value;
			}
		}

		// Token: 0x04000842 RID: 2114
		private MailMessage a;

		// Token: 0x04000843 RID: 2115
		private EmailAddressCollection b;

		// Token: 0x04000844 RID: 2116
		private string c;

		// Token: 0x04000845 RID: 2117
		private DeliveryNotificationOptions d;

		// Token: 0x04000846 RID: 2118
		private global::a.d.k e;

		// Token: 0x04000847 RID: 2119
		private string f;

		// Token: 0x04000848 RID: 2120
		private bool g;
	}
}
