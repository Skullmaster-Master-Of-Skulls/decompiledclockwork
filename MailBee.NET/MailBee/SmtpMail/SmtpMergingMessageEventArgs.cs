using System;
using System.Data;
using a;
using a.d;
using a.n;
using MailBee.Mime;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Contains the event data for <see cref="E:MailBee.SmtpMail.Smtp.MergingMessage" /> event.
	/// </summary>
	// Token: 0x02000154 RID: 340
	public class SmtpMergingMessageEventArgs : CommonEventArgs
	{
		// Token: 0x06000BD7 RID: 3031 RVA: 0x00031508 File Offset: 0x00030508
		internal SmtpMergingMessageEventArgs(MailMessage A_0, string A_1, EmailAddressCollection A_2, DeliveryNotificationOptions A_3, global::a.d.k A_4, string A_5, global::a.n.a A_6, bc A_7)
			: base(A_7)
		{
			this.a = A_0;
			this.b = A_1;
			this.c = A_2;
			this.d = A_3;
			this.e = A_4;
			this.f = A_5;
			this.g = A_6;
			this.h = true;
		}

		/// <summary>
		/// Gets the mail message template which is about to be merged with the data from a database table row.
		/// </summary>
		/// <value>A reference to the <see cref="T:MailBee.Mime.MailMessage" /> object representing the mail message template.</value>
		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06000BD8 RID: 3032 RVA: 0x00031559 File Offset: 0x00030559
		public MailMessage TemplateMessage
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>
		/// Gets the actual sender's e-mail address template which is about to be merged with the data from a database table row.
		/// </summary>
		/// <value>The string representing the template of the actual sender's e-mail address.</value>
		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06000BD9 RID: 3033 RVA: 0x00031561 File Offset: 0x00030561
		public string TemplateSenderEmail
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>
		/// Gets the actual recipients template which is about to be merged with the data from a database table row.
		/// </summary>
		/// <value>A reference to the <see cref="T:MailBee.Mime.EmailAddressCollection" /> object representing the actual recipients template.</value>
		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06000BDA RID: 3034 RVA: 0x00031569 File Offset: 0x00030569
		public EmailAddressCollection TemplateRecipients
		{
			get
			{
				return this.c;
			}
		}

		/// <summary>
		/// Gets the delivery status notification template which is about to be merged with the data from a database table row.
		/// </summary>
		/// <value>A reference to the <see cref="T:MailBee.SmtpMail.DeliveryNotificationOptions" /> object representing the DSN settings specified for the message.</value>
		/// <remarks>If the message is submitted to the pickup folder rather than sent out, DSN settings are ignored.</remarks>
		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06000BDB RID: 3035 RVA: 0x00031571 File Offset: 0x00030571
		public DeliveryNotificationOptions TemplateDeliveryNotification
		{
			get
			{
				return this.d;
			}
		}

		/// <summary>
		/// Gets the data table whose row is about to be merged with the mail message template.
		/// </summary>
		/// <value>A reference to the <see cref="T:System.Data.DataTable" /> object representing the data table for mail merge in case
		/// if this is a "mail merge over <see cref="T:System.Data.DataTable" />" job, or a null reference (<b>Nothing</b> in Visual Basic)
		/// for "mail merge over <see cref="T:System.Data.IDataReader" />" jobs</value>
		/// <remarks>For "mail merge over <see cref="T:System.Data.IDataReader" />" jobs, see <see cref="P:MailBee.SmtpMail.SmtpMergingMessageEventArgs.MergeDataReader" /> property.</remarks>
		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06000BDC RID: 3036 RVA: 0x00031579 File Offset: 0x00030579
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
		/// Gets the index of the data table row which is about to be merged with the mail message template.
		/// </summary>
		/// <value>An integer value representing an index of the row in <see cref="P:MailBee.SmtpMail.SmtpMergingMessageEventArgs.MergeTable" /> object to be used for mail merge, or 0 if the input was <see cref="T:System.Data.IDataReader" /> rather than <see cref="T:System.Data.DataTable" />.</value>
		/// <remarks>The developer can obtain a reference to the <see cref="T:System.Data.DataRow" /> object as follows (in C# syntax): <c>e.MergeTable.Rows[e.MergeRowIndex]</c> where
		/// <c>e</c> is an <see cref="T:MailBee.SmtpMail.SmtpMergingMessageEventArgs" /> object instance.</remarks>
		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06000BDD RID: 3037 RVA: 0x00031590 File Offset: 0x00030590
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
		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06000BDE RID: 3038 RVA: 0x000315A7 File Offset: 0x000305A7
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
		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06000BDF RID: 3039 RVA: 0x000315BE File Offset: 0x000305BE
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
		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06000BE0 RID: 3040 RVA: 0x000315D5 File Offset: 0x000305D5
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

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06000BE1 RID: 3041 RVA: 0x000315EC File Offset: 0x000305EC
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
		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06000BE2 RID: 3042 RVA: 0x000315F4 File Offset: 0x000305F4
		public string Tag
		{
			get
			{
				return this.f;
			}
		}

		/// <summary>
		/// Gets or sets whether the current data row will be merged with the mail template.
		/// </summary>
		/// <value>If <b>true</b>, the data row designated by <see cref="P:MailBee.SmtpMail.SmtpMergingMessageEventArgs.MergeRowIndex" /> will be merged
		/// with the mail template and the resulting message will be sent out or submitted to the pickup folder;
		/// otherwise, this data row will be skipped so that no e-mail message for this data row will be sent or
		/// submitted to the pickup folder. The default value is <b>true</b>.</value>
		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06000BE3 RID: 3043 RVA: 0x000315FC File Offset: 0x000305FC
		// (set) Token: 0x06000BE4 RID: 3044 RVA: 0x00031604 File Offset: 0x00030604
		public bool MergeIt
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

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06000BE5 RID: 3045 RVA: 0x0003160D File Offset: 0x0003060D
		internal global::a.n.a AddrCheck
		{
			get
			{
				return this.g;
			}
		}

		// Token: 0x04000870 RID: 2160
		private MailMessage a;

		// Token: 0x04000871 RID: 2161
		private string b;

		// Token: 0x04000872 RID: 2162
		private EmailAddressCollection c;

		// Token: 0x04000873 RID: 2163
		private DeliveryNotificationOptions d;

		// Token: 0x04000874 RID: 2164
		private global::a.d.k e;

		// Token: 0x04000875 RID: 2165
		private string f;

		// Token: 0x04000876 RID: 2166
		private global::a.n.a g;

		// Token: 0x04000877 RID: 2167
		private bool h;
	}
}
