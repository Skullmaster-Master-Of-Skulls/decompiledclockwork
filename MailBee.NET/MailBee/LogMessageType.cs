using System;

namespace MailBee
{
	/// <summary>
	/// Specifies the type of the log entry.
	/// </summary>
	// Token: 0x02000070 RID: 112
	public enum LogMessageType
	{
		/// <summary>
		/// The log entry is an informational or error message.
		/// </summary>
		// Token: 0x04000178 RID: 376
		Info,
		/// <summary>
		/// The log entry contains data received from the network.
		/// </summary>
		// Token: 0x04000179 RID: 377
		Recv,
		/// <summary>
		/// The log entry contains data sent to the network.
		/// </summary>
		// Token: 0x0400017A RID: 378
		Send,
		/// <summary>
		/// This log entry is a result of <see cref="M:MailBee.Logger.WriteLine(System.String)" /> method called
		/// by the application. MailBee itself never calls this method.
		/// </summary>
		// Token: 0x0400017B RID: 379
		User
	}
}
