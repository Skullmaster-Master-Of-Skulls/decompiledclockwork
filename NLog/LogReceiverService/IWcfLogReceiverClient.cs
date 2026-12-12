using System;
using System.ComponentModel;
using System.Net;
using System.ServiceModel;
using System.ServiceModel.Description;

namespace NLog.LogReceiverService
{
	/// <summary>
	/// Client of <see cref="T:NLog.LogReceiverService.ILogReceiverServer" />
	/// </summary>
	// Token: 0x0200012F RID: 303
	public interface IWcfLogReceiverClient : ICommunicationObject
	{
		/// <summary>
		/// Occurs when the log message processing has completed.
		/// </summary>
		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06000A76 RID: 2678
		// (remove) Token: 0x06000A77 RID: 2679
		event EventHandler<AsyncCompletedEventArgs> ProcessLogMessagesCompleted;

		/// <summary>
		/// Occurs when Open operation has completed.
		/// </summary>
		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06000A78 RID: 2680
		// (remove) Token: 0x06000A79 RID: 2681
		event EventHandler<AsyncCompletedEventArgs> OpenCompleted;

		/// <summary>
		/// Occurs when Close operation has completed.
		/// </summary>
		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06000A7A RID: 2682
		// (remove) Token: 0x06000A7B RID: 2683
		event EventHandler<AsyncCompletedEventArgs> CloseCompleted;

		/// <summary>
		/// Enables the user to configure client and service credentials as well as service credential authentication settings for use on the client side of communication.
		/// </summary>
		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000A7C RID: 2684
		ClientCredentials ClientCredentials { get; }

		/// <summary>
		/// Gets the underlying <see cref="T:System.ServiceModel.IClientChannel" /> implementation.
		/// </summary>
		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000A7D RID: 2685
		IClientChannel InnerChannel { get; }

		/// <summary>
		/// Gets the target endpoint for the service to which the WCF client can connect.
		/// </summary>
		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000A7E RID: 2686
		ServiceEndpoint Endpoint { get; }

		/// <summary>
		/// Opens the client asynchronously.
		/// </summary>
		// Token: 0x06000A7F RID: 2687
		void OpenAsync();

		/// <summary>
		/// Opens the client asynchronously.
		/// </summary>
		/// <param name="userState">User-specific state.</param>
		// Token: 0x06000A80 RID: 2688
		void OpenAsync(object userState);

		/// <summary>
		/// Closes the client asynchronously.
		/// </summary>
		// Token: 0x06000A81 RID: 2689
		void CloseAsync();

		/// <summary>
		/// Closes the client asynchronously.
		/// </summary>
		/// <param name="userState">User-specific state.</param>
		// Token: 0x06000A82 RID: 2690
		void CloseAsync(object userState);

		/// <summary>
		/// Processes the log messages asynchronously.
		/// </summary>
		/// <param name="events">The events to send.</param>
		// Token: 0x06000A83 RID: 2691
		void ProcessLogMessagesAsync(NLogEvents events);

		/// <summary>
		/// Processes the log messages asynchronously.
		/// </summary>
		/// <param name="events">The events to send.</param>
		/// <param name="userState">User-specific state.</param>
		// Token: 0x06000A84 RID: 2692
		void ProcessLogMessagesAsync(NLogEvents events, object userState);

		/// <summary>
		/// Begins processing of log messages.
		/// </summary>
		/// <param name="events">The events to send.</param>
		/// <param name="callback">The callback.</param>
		/// <param name="asyncState">Asynchronous state.</param>
		/// <returns>
		/// IAsyncResult value which can be passed to <see cref="M:NLog.LogReceiverService.ILogReceiverOneWayClient.EndProcessLogMessages(System.IAsyncResult)" />.
		/// </returns>
		// Token: 0x06000A85 RID: 2693
		IAsyncResult BeginProcessLogMessages(NLogEvents events, AsyncCallback callback, object asyncState);

		/// <summary>
		/// Ends asynchronous processing of log messages.
		/// </summary>
		/// <param name="result">The result.</param>
		// Token: 0x06000A86 RID: 2694
		void EndProcessLogMessages(IAsyncResult result);

		/// <summary>
		/// Instructs the inner channel to display a user interface if one is required to initialize the channel prior to using it.
		/// </summary>
		// Token: 0x06000A87 RID: 2695
		void DisplayInitializationUI();

		/// <summary>
		/// Gets or sets the cookie container.
		/// </summary>
		/// <value>The cookie container.</value>
		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000A88 RID: 2696
		// (set) Token: 0x06000A89 RID: 2697
		CookieContainer CookieContainer { get; set; }
	}
}
