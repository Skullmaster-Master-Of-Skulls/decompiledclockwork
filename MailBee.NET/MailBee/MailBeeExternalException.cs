using System;
using System.Runtime.Serialization;

namespace MailBee
{
	/// <summary>
	/// The exception that is thrown when an error occurs in the code outside MailBee.
	/// </summary>
	/// <remarks>Usually, this exception is thrown in the following scenario. Let's say
	/// the application is subscribed to a certain MailBee event. Now MailBee raises this event
	/// and starts executing the event handler supplied by the developer.
	/// If the event handler code (external code to MailBee) throws an exception, MailBee's
	/// event raiser catches this exception and throws <see cref="T:MailBee.MailBeeExternalException" />
	/// specifying the original exception in <see cref="P:System.Exception.InnerException" /> property value.
	/// </remarks>
	// Token: 0x02000025 RID: 37
	[Serializable]
	public class MailBeeExternalException : MailBeeLocalException, IMailBeeFatalException
	{
		// Token: 0x06000116 RID: 278 RVA: 0x00007949 File Offset: 0x00006949
		internal MailBeeExternalException(int A_0, Exception A_1)
			: base(A_0, A_1)
		{
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00007953 File Offset: 0x00006953
		protected MailBeeExternalException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
