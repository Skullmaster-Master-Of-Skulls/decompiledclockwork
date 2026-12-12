using System;
using System.Runtime.Serialization;
using a;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// The exception that is thrown when the SMTP server responds with a negative reply to
	/// an optional SMTP command.
	/// </summary>
	/// <remarks>
	/// <para>This exception is never thrown in the application code. Instead, MailBee catches
	/// it, and raises <see cref="E:MailBee.SmtpMail.Smtp.ErrorOccurred" /> event passing the exception instance as
	/// the <i>Reason</i> parameter value.</para>
	/// <para>This exception indicates the SMTP server does not support an optional SMTP command which
	/// was sent to the server by MailBee. For instance, MailBee may try to send <i>EHLO</i> command
	/// in order to to initiate SMTP session and learn the server capabilities. The SMTP server, however, may not support it.
	/// In this case, MailBee continues normal execution and tries regular <i>HELO</i> command to
	/// initiate SMTP session (although ESMTP extensions, which could be supported if the failed
	/// command succeeded, will now be disabled). However, <see cref="E:MailBee.SmtpMail.Smtp.ErrorOccurred" /> event is still raised to let
	/// the application code know that some features will be disabled.</para>
	/// </remarks>
	// Token: 0x0200015D RID: 349
	[Serializable]
	public class MailBeeSmtpOptionalCommandNotSupportedException : MailBeeSmtpNegativeResponseException
	{
		// Token: 0x06000C1D RID: 3101 RVA: 0x000318E0 File Offset: 0x000308E0
		internal MailBeeSmtpOptionalCommandNotSupportedException(int A_0, ai A_1, at A_2)
			: base(A_0, A_1, A_2)
		{
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x000318EB File Offset: 0x000308EB
		protected MailBeeSmtpOptionalCommandNotSupportedException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
