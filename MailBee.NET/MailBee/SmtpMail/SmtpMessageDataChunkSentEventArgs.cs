using System;
using a;
using MailBee.Mime;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Contains the event data for <see cref="E:MailBee.SmtpMail.Smtp.MessageDataChunkSent" /> event.
	/// </summary>
	// Token: 0x0200014A RID: 330
	public class SmtpMessageDataChunkSentEventArgs : CommonEventArgs
	{
		// Token: 0x06000B8E RID: 2958 RVA: 0x00031168 File Offset: 0x00030168
		internal SmtpMessageDataChunkSentEventArgs(MailMessage A_0, int A_1, int A_2, int A_3, bc A_4)
			: base(A_4)
		{
			this.d = A_0;
			this.a = A_1;
			this.b = A_2;
			this.c = A_3;
		}

		/// <summary>
		/// Gets the number of bytes sent to the server during the operation which raised the
		/// current event.
		/// </summary>
		/// <value>The number of bytes sent to the server during the operation which raised the
		/// current event.</value>
		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000B8F RID: 2959 RVA: 0x0003118F File Offset: 0x0003018F
		public int BytesJustSent
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>
		/// Gets the total length (in bytes) of the already sent data of the message currently
		/// being sent.
		/// </summary>
		/// <value>The total length (in bytes) of the already received data of the message currently
		/// being sent, including the bytes just sent.</value>
		/// <remarks>If the message is being sent in multiple SMTP sessions (such as to many SMTP MX servers
		/// in direct send mode), this value applies to the current SMTP session only. Message
		/// data traffic produced during previous SMTP sessions is not counted.
		/// </remarks>
		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06000B90 RID: 2960 RVA: 0x00031197 File Offset: 0x00030197
		public int TotalBytesSent
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>
		/// Gets the length (in bytes) of the message data being sent.
		/// </summary>
		/// <value>The length (in bytes) of the message data to be sent.</value>
		/// <remarks><para>The following formula can be used to determine percentage
		/// of sending the message data to the SMTP server:</para>
		/// <para><c>sendProgress = (DataTotalLength * 100) / TotalBytesSent</c>.</para></remarks>
		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06000B91 RID: 2961 RVA: 0x0003119F File Offset: 0x0003019F
		public int DataTotalLength
		{
			get
			{
				return this.c;
			}
		}

		/// <summary>
		/// Gets the mail message which is being sent.
		/// </summary>
		/// <value>A reference to the <see cref="P:MailBee.SmtpMail.SmtpMessageDataChunkSentEventArgs.MailMessage" /> object representing the message which is being sent.</value>
		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06000B92 RID: 2962 RVA: 0x000311A7 File Offset: 0x000301A7
		public MailMessage MailMessage
		{
			get
			{
				return this.d;
			}
		}

		// Token: 0x04000850 RID: 2128
		private int a;

		// Token: 0x04000851 RID: 2129
		private int b;

		// Token: 0x04000852 RID: 2130
		private int c;

		// Token: 0x04000853 RID: 2131
		private MailMessage d;
	}
}
