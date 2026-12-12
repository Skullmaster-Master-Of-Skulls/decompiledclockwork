using System;
using System.ServiceModel;

namespace NLog.LogReceiverService
{
	/// <summary>
	/// Service contract for Log Receiver server.
	/// </summary>
	// Token: 0x0200012C RID: 300
	[ServiceContract(Namespace = "http://nlog-project.org/ws/")]
	public interface ILogReceiverOneWayServer
	{
		/// <summary>
		/// Processes the log messages.
		/// </summary>
		/// <param name="events">The events.</param>
		// Token: 0x06000A72 RID: 2674
		[OperationContract(IsOneWay = true)]
		void ProcessLogMessages(NLogEvents events);
	}
}
