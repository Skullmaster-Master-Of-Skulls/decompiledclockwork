using System;
using System.Runtime.Serialization;
using a;

namespace MailBee.Pop3Mail
{
	/// <summary>
	/// The exception that is thrown when the POP3 server responds with a negative reply to
	/// an optional POP3 command.
	/// </summary>
	/// <remarks>
	/// <para>This exception is never thrown in the application code. Instead, MailBee catches
	/// it, and raises <see cref="E:MailBee.Pop3Mail.Pop3.ErrorOccurred" /> event passing the exception instance as
	/// the <i>Reason</i> parameter value.</para>
	/// <para>This exception indicates the POP3 server does not support an optional POP3 command which
	/// was sent to the server by MailBee. For instance, MailBee may try to send <i>CAPA</i> command
	/// in order to learn the server capabilities. The POP3 server, however, may not support it.
	/// In this case, MailBee continues normal execution and tries another methods to perform
	/// the current task or disables POP3 extensions which could be supported if the failed
	/// command succeeded. However, <see cref="E:MailBee.Pop3Mail.Pop3.ErrorOccurred" /> event is still raised to let
	/// the application code know that some features will be disabled.</para>
	/// </remarks>
	// Token: 0x02000581 RID: 1409
	public class MailBeePop3OptionalCommandNotSupportedException : MailBeePop3NegativeResponseException
	{
		// Token: 0x06002F49 RID: 12105 RVA: 0x000DFF01 File Offset: 0x000DEF01
		internal MailBeePop3OptionalCommandNotSupportedException(int A_0, ai A_1, at A_2)
			: base(A_0, A_1, A_2)
		{
		}

		// Token: 0x06002F4A RID: 12106 RVA: 0x000DFF0C File Offset: 0x000DEF0C
		protected MailBeePop3OptionalCommandNotSupportedException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
