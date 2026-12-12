using System;
using System.Runtime.Serialization;

namespace MailBee
{
	/// <summary>
	/// The exception that is thrown when certain job in a batch of scheduled jobs fails and the component
	/// is configured to cancel processing in this case.
	/// </summary>
	/// <remarks>
	/// This exception typically occurs when <see cref="T:MailBee.SmtpMail.Smtp" /> component performs sending out
	/// multiple messages (bulk mail merge) and sending of certain mail message fails. This exception
	/// won't occur, however, if the component is allowed to skip failed messages and proceed
	/// (<see cref="P:MailBee.SmtpMail.Smtp.StopJobsOnError" /> is <b>false</b>).
	/// </remarks>
	// Token: 0x02000028 RID: 40
	[Serializable]
	public class MailBeeBatchException : MailBeeException
	{
		// Token: 0x0600011D RID: 285 RVA: 0x0000798D File Offset: 0x0000698D
		internal MailBeeBatchException(int A_0)
			: base(A_0)
		{
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00007996 File Offset: 0x00006996
		protected MailBeeBatchException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
