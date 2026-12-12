using System;
using System.ServiceModel;

namespace NLog.LogReceiverService
{
	/// <summary>
	/// Service contract for Log Receiver server.
	/// </summary>
	// Token: 0x0200012D RID: 301
	[ServiceContract(Namespace = "http://nlog-project.org/ws/")]
	public interface ILogReceiverServer
	{
		/// <summary>
		/// Processes the log messages.
		/// </summary>
		/// <param name="events">The events.</param>
		// Token: 0x06000A73 RID: 2675
		[OperationContract]
		void ProcessLogMessages(NLogEvents events);
	}
}
