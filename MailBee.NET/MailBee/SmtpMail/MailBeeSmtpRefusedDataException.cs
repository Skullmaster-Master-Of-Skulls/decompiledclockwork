using System;
using System.Runtime.Serialization;
using a;
using MailBee.Mime;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// The exception that is thrown when the SMTP server refuses the message data submitted
	/// by the client or even refuses to start receiving the message data from the client.
	/// </summary>
	/// <remarks>The developer can use <see cref="P:MailBee.MailBeeEmailProtocolNegativeResponseException.ResponseString" /> and
	/// <see cref="P:MailBee.MailBeeException.ErrorCode" /> property values to obtain more
	/// detailed information about the error.</remarks>
	// Token: 0x0200016F RID: 367
	[Serializable]
	public class MailBeeSmtpRefusedDataException : MailBeeSmtpSendNegativeResponseException
	{
		// Token: 0x06000C4E RID: 3150 RVA: 0x00031B71 File Offset: 0x00030B71
		internal MailBeeSmtpRefusedDataException(int A_0, ai A_1, at A_2, MailMessage A_3, string A_4, EmailAddressCollection A_5)
			: base(A_0, A_1, A_2, A_3, A_4, A_5)
		{
		}

		// Token: 0x06000C4F RID: 3151 RVA: 0x00031B82 File Offset: 0x00030B82
		protected MailBeeSmtpRefusedDataException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
