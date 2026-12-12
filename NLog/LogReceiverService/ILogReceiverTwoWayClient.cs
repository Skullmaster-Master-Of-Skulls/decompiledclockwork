using System;
using System.ServiceModel;

namespace NLog.LogReceiverService
{
	/// <summary>
	/// Service contract for Log Receiver client.
	/// </summary>
	// Token: 0x0200012E RID: 302
	[ServiceContract(Namespace = "http://nlog-project.org/ws/", ConfigurationName = "NLog.LogReceiverService.ILogReceiverClient")]
	public interface ILogReceiverTwoWayClient
	{
		/// <summary>
		/// Begins processing of log messages.
		/// </summary>
		/// <param name="events">The events.</param>
		/// <param name="callback">The callback.</param>
		/// <param name="asyncState">Asynchronous state.</param>
		/// <returns>
		/// IAsyncResult value which can be passed to <see cref="M:NLog.LogReceiverService.ILogReceiverTwoWayClient.EndProcessLogMessages(System.IAsyncResult)" />.
		/// </returns>
		// Token: 0x06000A74 RID: 2676
		[OperationContract(AsyncPattern = true, Action = "http://nlog-project.org/ws/ILogReceiverServer/ProcessLogMessages", ReplyAction = "http://nlog-project.org/ws/ILogReceiverServer/ProcessLogMessagesResponse")]
		IAsyncResult BeginProcessLogMessages(NLogEvents events, AsyncCallback callback, object asyncState);

		/// <summary>
		/// Ends asynchronous processing of log messages.
		/// </summary>
		/// <param name="result">The result.</param>
		// Token: 0x06000A75 RID: 2677
		void EndProcessLogMessages(IAsyncResult result);
	}
}
