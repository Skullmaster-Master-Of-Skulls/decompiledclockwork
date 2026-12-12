using System;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace NLog.LogReceiverService
{
	/// <summary>
	/// Log Receiver Client using WCF.
	/// </summary>
	/// <remarks>
	/// This will be removed when ILogReceiverClient is removed.
	/// This provides an implementation of the legacy interface.</remarks>
	// Token: 0x02000137 RID: 311
	[Obsolete("This may be removed in a future release.  Use WcfLogReceiverOneWayClient.")]
	public sealed class WcfILogReceiverClient : WcfLogReceiverClientBase<ILogReceiverClient>, ILogReceiverClient
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LogReceiverService.WcfILogReceiverClient" /> class.
		/// </summary>
		// Token: 0x06000ACE RID: 2766 RVA: 0x0001955B File Offset: 0x0001775B
		public WcfILogReceiverClient()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LogReceiverService.WcfILogReceiverClient" /> class.
		/// </summary>
		/// <param name="endpointConfigurationName">Name of the endpoint configuration.</param>
		// Token: 0x06000ACF RID: 2767 RVA: 0x00019563 File Offset: 0x00017763
		public WcfILogReceiverClient(string endpointConfigurationName)
			: base(endpointConfigurationName)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LogReceiverService.WcfILogReceiverClient" /> class.
		/// </summary>
		/// <param name="endpointConfigurationName">Name of the endpoint configuration.</param>
		/// <param name="remoteAddress">The remote address.</param>
		// Token: 0x06000AD0 RID: 2768 RVA: 0x0001956C File Offset: 0x0001776C
		public WcfILogReceiverClient(string endpointConfigurationName, string remoteAddress)
			: base(endpointConfigurationName, remoteAddress)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LogReceiverService.WcfLogReceiverOneWayClient" /> class.
		/// </summary>
		/// <param name="endpointConfigurationName">Name of the endpoint configuration.</param>
		/// <param name="remoteAddress">The remote address.</param>
		// Token: 0x06000AD1 RID: 2769 RVA: 0x00019576 File Offset: 0x00017776
		public WcfILogReceiverClient(string endpointConfigurationName, EndpointAddress remoteAddress)
			: base(endpointConfigurationName, remoteAddress)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LogReceiverService.WcfLogReceiverOneWayClient" /> class.
		/// </summary>
		/// <param name="binding">The binding.</param>
		/// <param name="remoteAddress">The remote address.</param>
		// Token: 0x06000AD2 RID: 2770 RVA: 0x00019580 File Offset: 0x00017780
		public WcfILogReceiverClient(Binding binding, EndpointAddress remoteAddress)
			: base(binding, remoteAddress)
		{
		}

		/// <summary>
		/// Begins processing of log messages.
		/// </summary>
		/// <param name="events">The events to send.</param>
		/// <param name="callback">The callback.</param>
		/// <param name="asyncState">Asynchronous state.</param>
		/// <returns>
		/// IAsyncResult value which can be passed to <see cref="M:NLog.LogReceiverService.ILogReceiverOneWayClient.EndProcessLogMessages(System.IAsyncResult)" />.
		/// </returns>
		// Token: 0x06000AD3 RID: 2771 RVA: 0x0001958A File Offset: 0x0001778A
		public override IAsyncResult BeginProcessLogMessages(NLogEvents events, AsyncCallback callback, object asyncState)
		{
			return base.Channel.BeginProcessLogMessages(events, callback, asyncState);
		}

		/// <summary>
		/// Ends asynchronous processing of log messages.
		/// </summary>
		/// <param name="result">The result.</param>
		// Token: 0x06000AD4 RID: 2772 RVA: 0x0001959A File Offset: 0x0001779A
		public override void EndProcessLogMessages(IAsyncResult result)
		{
			base.Channel.EndProcessLogMessages(result);
		}
	}
}
