using System;
using System.Runtime.Serialization;
using a;
using a.d;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// The exception that is thrown when the SMTP server responds with a negative reply
	/// (<i>4xx</i> or <i>5xx</i>, such as <i>501</i>).
	/// </summary>
	// Token: 0x0200015C RID: 348
	[Serializable]
	public class MailBeeSmtpNegativeResponseException : MailBeeEmailProtocolNegativeResponseException, IMailBeeNegativeSmtpResponseException
	{
		// Token: 0x06000C19 RID: 3097 RVA: 0x000318A7 File Offset: 0x000308A7
		internal MailBeeSmtpNegativeResponseException(int A_0, ai A_1, at A_2)
			: base(A_0, A_1, A_2)
		{
		}

		// Token: 0x06000C1A RID: 3098 RVA: 0x000318B2 File Offset: 0x000308B2
		protected MailBeeSmtpNegativeResponseException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <summary>
		/// Gets a 3-digit SMTP response status code. 
		/// </summary>
		/// <value>An integer value in the range 400 to 599 returned by the SMTP server
		/// to indicate failure of the requested operation.</value>
		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06000C1B RID: 3099 RVA: 0x000318BC File Offset: 0x000308BC
		public int ResponseCode
		{
			get
			{
				return ((global::a.d.j)this.a).a;
			}
		}

		/// <summary>
		/// Gets the status of whether the failure is permanent (the client should not retry
		/// later) or transient (the client may retry later).
		/// </summary>
		/// <value><b>true</b> if the failure is transient, and the client may try
		/// again at a later time; <b>false</b> if the client should not try to send the same
		/// command with the same parameters later.</value>
		/// <remarks>
		/// <para>Transient errors correspond to <i>4xx</i> status code, while permanent errors - to
		/// <i>5xx</i>.</para>
		/// <para>Typical case of a transient error is "Server is busy, try later". "Account does
		/// not exist" is a typical example of a permanent error. "Account is over quota"
		/// can be both permanent or transient error, depending on the mail server implementation.</para>
		/// </remarks>
		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06000C1C RID: 3100 RVA: 0x000318CE File Offset: 0x000308CE
		public bool IsTransientError
		{
			get
			{
				return ((global::a.d.j)this.a).b();
			}
		}
	}
}
