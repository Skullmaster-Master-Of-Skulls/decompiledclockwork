using System;
using System.ComponentModel;
using System.Net;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;

namespace NLog.LogReceiverService
{
	/// <summary>
	/// Log Receiver Client facade. It allows the use either of the one way or two way 
	/// service contract using WCF through its unified interface.
	/// </summary>
	/// <remarks>
	/// Delegating methods are generated with Resharper.
	/// 1. change ProxiedClient to private field (instead of public property)
	/// 2. delegate members
	/// 3. change ProxiedClient back to public property.
	///
	/// </remarks>
	// Token: 0x02000138 RID: 312
	public sealed class WcfLogReceiverClient : IWcfLogReceiverClient, ICommunicationObject
	{
		/// <summary>
		/// The client getting proxied
		/// </summary>
		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000AD5 RID: 2773 RVA: 0x000195A8 File Offset: 0x000177A8
		// (set) Token: 0x06000AD6 RID: 2774 RVA: 0x000195B0 File Offset: 0x000177B0
		public IWcfLogReceiverClient ProxiedClient { get; private set; }

		/// <summary>
		/// Do we use one-way or two-way messaging?
		/// </summary>
		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000AD7 RID: 2775 RVA: 0x000195B9 File Offset: 0x000177B9
		// (set) Token: 0x06000AD8 RID: 2776 RVA: 0x000195C1 File Offset: 0x000177C1
		public bool UseOneWay { get; private set; }

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LogReceiverService.WcfLogReceiverClient" /> class.
		/// </summary>
		/// <param name="useOneWay">Whether to use the one way or two way WCF client.</param>
		// Token: 0x06000AD9 RID: 2777 RVA: 0x000195CC File Offset: 0x000177CC
		public WcfLogReceiverClient(bool useOneWay)
		{
			this.UseOneWay = useOneWay;
			IWcfLogReceiverClient wcfLogReceiverClient2;
			if (!useOneWay)
			{
				IWcfLogReceiverClient wcfLogReceiverClient = new WcfLogReceiverTwoWayClient();
				wcfLogReceiverClient2 = wcfLogReceiverClient;
			}
			else
			{
				wcfLogReceiverClient2 = new WcfLogReceiverOneWayClient();
			}
			this.ProxiedClient = wcfLogReceiverClient2;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LogReceiverService.WcfLogReceiverClient" /> class.
		/// </summary>
		/// <param name="useOneWay">Whether to use the one way or two way WCF client.</param>
		/// <param name="endpointConfigurationName">Name of the endpoint configuration.</param>
		// Token: 0x06000ADA RID: 2778 RVA: 0x00019600 File Offset: 0x00017800
		public WcfLogReceiverClient(bool useOneWay, string endpointConfigurationName)
		{
			this.UseOneWay = useOneWay;
			IWcfLogReceiverClient wcfLogReceiverClient2;
			if (!useOneWay)
			{
				IWcfLogReceiverClient wcfLogReceiverClient = new WcfLogReceiverTwoWayClient(endpointConfigurationName);
				wcfLogReceiverClient2 = wcfLogReceiverClient;
			}
			else
			{
				wcfLogReceiverClient2 = new WcfLogReceiverOneWayClient(endpointConfigurationName);
			}
			this.ProxiedClient = wcfLogReceiverClient2;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LogReceiverService.WcfLogReceiverClient" /> class.
		/// </summary>
		/// <param name="useOneWay">Whether to use the one way or two way WCF client.</param>
		/// <param name="endpointConfigurationName">Name of the endpoint configuration.</param>
		/// <param name="remoteAddress">The remote address.</param>
		// Token: 0x06000ADB RID: 2779 RVA: 0x00019634 File Offset: 0x00017834
		public WcfLogReceiverClient(bool useOneWay, string endpointConfigurationName, string remoteAddress)
		{
			this.UseOneWay = useOneWay;
			IWcfLogReceiverClient wcfLogReceiverClient2;
			if (!useOneWay)
			{
				IWcfLogReceiverClient wcfLogReceiverClient = new WcfLogReceiverTwoWayClient(endpointConfigurationName, remoteAddress);
				wcfLogReceiverClient2 = wcfLogReceiverClient;
			}
			else
			{
				wcfLogReceiverClient2 = new WcfLogReceiverOneWayClient(endpointConfigurationName, remoteAddress);
			}
			this.ProxiedClient = wcfLogReceiverClient2;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LogReceiverService.WcfLogReceiverClient" /> class.
		/// </summary>
		/// <param name="useOneWay">Whether to use the one way or two way WCF client.</param>
		/// <param name="endpointConfigurationName">Name of the endpoint configuration.</param>
		/// <param name="remoteAddress">The remote address.</param>
		// Token: 0x06000ADC RID: 2780 RVA: 0x0001966C File Offset: 0x0001786C
		public WcfLogReceiverClient(bool useOneWay, string endpointConfigurationName, EndpointAddress remoteAddress)
		{
			this.UseOneWay = useOneWay;
			IWcfLogReceiverClient wcfLogReceiverClient2;
			if (!useOneWay)
			{
				IWcfLogReceiverClient wcfLogReceiverClient = new WcfLogReceiverTwoWayClient(endpointConfigurationName, remoteAddress);
				wcfLogReceiverClient2 = wcfLogReceiverClient;
			}
			else
			{
				wcfLogReceiverClient2 = new WcfLogReceiverOneWayClient(endpointConfigurationName, remoteAddress);
			}
			this.ProxiedClient = wcfLogReceiverClient2;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LogReceiverService.WcfLogReceiverClient" /> class.
		/// </summary>
		/// <param name="useOneWay">Whether to use the one way or two way WCF client.</param>
		/// <param name="binding">The binding.</param>
		/// <param name="remoteAddress">The remote address.</param>
		// Token: 0x06000ADD RID: 2781 RVA: 0x000196A4 File Offset: 0x000178A4
		public WcfLogReceiverClient(bool useOneWay, Binding binding, EndpointAddress remoteAddress)
		{
			this.UseOneWay = useOneWay;
			IWcfLogReceiverClient wcfLogReceiverClient2;
			if (!useOneWay)
			{
				IWcfLogReceiverClient wcfLogReceiverClient = new WcfLogReceiverTwoWayClient(binding, remoteAddress);
				wcfLogReceiverClient2 = wcfLogReceiverClient;
			}
			else
			{
				wcfLogReceiverClient2 = new WcfLogReceiverOneWayClient(binding, remoteAddress);
			}
			this.ProxiedClient = wcfLogReceiverClient2;
		}

		/// <summary>
		/// Causes a communication object to transition immediately from its current state into the closed state.  
		/// </summary>
		// Token: 0x06000ADE RID: 2782 RVA: 0x000196D9 File Offset: 0x000178D9
		public void Abort()
		{
			this.ProxiedClient.Abort();
		}

		/// <summary>
		/// Begins an asynchronous operation to close a communication object.
		/// </summary>
		/// <returns>
		/// The <see cref="T:System.IAsyncResult" /> that references the asynchronous close operation. 
		/// </returns>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate that receives notification of the completion of the asynchronous close operation.</param><param name="state">An object, specified by the application, that contains state information associated with the asynchronous close operation.</param><exception cref="T:System.ServiceModel.CommunicationObjectFaultedException"><see cref="M:System.ServiceModel.ICommunicationObject.BeginClose" /> was called on an object in the <see cref="F:System.ServiceModel.CommunicationState.Faulted" /> state.</exception><exception cref="T:System.TimeoutException">The default timeout elapsed before the <see cref="T:System.ServiceModel.ICommunicationObject" /> was able to close gracefully.</exception>
		// Token: 0x06000ADF RID: 2783 RVA: 0x000196E6 File Offset: 0x000178E6
		public IAsyncResult BeginClose(AsyncCallback callback, object state)
		{
			return this.ProxiedClient.BeginClose(callback, state);
		}

		/// <summary>
		/// Begins an asynchronous operation to close a communication object with a specified timeout.
		/// </summary>
		/// <returns>
		/// The <see cref="T:System.IAsyncResult" /> that references the asynchronous close operation.
		/// </returns>
		/// <param name="timeout">The <see cref="T:System.Timespan" /> that specifies how long the send operation has to complete before timing out.</param><param name="callback">The <see cref="T:System.AsyncCallback" /> delegate that receives notification of the completion of the asynchronous close operation.</param><param name="state">An object, specified by the application, that contains state information associated with the asynchronous close operation.</param><exception cref="T:System.ServiceModel.CommunicationObjectFaultedException"><see cref="M:System.ServiceModel.ICommunicationObject.BeginClose" /> was called on an object in the <see cref="F:System.ServiceModel.CommunicationState.Faulted" /> state.</exception><exception cref="T:System.TimeoutException">The specified timeout elapsed before the <see cref="T:System.ServiceModel.ICommunicationObject" /> was able to close gracefully.</exception>
		// Token: 0x06000AE0 RID: 2784 RVA: 0x000196F5 File Offset: 0x000178F5
		public IAsyncResult BeginClose(TimeSpan timeout, AsyncCallback callback, object state)
		{
			return this.ProxiedClient.BeginClose(timeout, callback, state);
		}

		/// <summary>
		/// Begins an asynchronous operation to open a communication object.
		/// </summary>
		/// <returns>
		/// The <see cref="T:System.IAsyncResult" /> that references the asynchronous open operation. 
		/// </returns>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate that receives notification of the completion of the asynchronous open operation.</param><param name="state">An object, specified by the application, that contains state information associated with the asynchronous open operation.</param><exception cref="T:System.ServiceModel.CommunicationException">The <see cref="T:System.ServiceModel.ICommunicationObject" /> was unable to be opened and has entered the <see cref="F:System.ServiceModel.CommunicationState.Faulted" /> state.</exception><exception cref="T:System.TimeoutException">The default open timeout elapsed before the <see cref="T:System.ServiceModel.ICommunicationObject" /> was able to enter the <see cref="F:System.ServiceModel.CommunicationState.Opened" /> state and has entered the <see cref="F:System.ServiceModel.CommunicationState.Faulted" /> state.</exception>
		// Token: 0x06000AE1 RID: 2785 RVA: 0x00019705 File Offset: 0x00017905
		public IAsyncResult BeginOpen(AsyncCallback callback, object state)
		{
			return this.ProxiedClient.BeginOpen(callback, state);
		}

		/// <summary>
		/// Begins an asynchronous operation to open a communication object within a specified interval of time.
		/// </summary>
		/// <returns>
		/// The <see cref="T:System.IAsyncResult" /> that references the asynchronous open operation. 
		/// </returns>
		/// <param name="timeout">The <see cref="T:System.Timespan" /> that specifies how long the send operation has to complete before timing out.</param><param name="callback">The <see cref="T:System.AsyncCallback" /> delegate that receives notification of the completion of the asynchronous open operation.</param><param name="state">An object, specified by the application, that contains state information associated with the asynchronous open operation.</param><exception cref="T:System.ServiceModel.CommunicationException">The <see cref="T:System.ServiceModel.ICommunicationObject" /> was unable to be opened and has entered the <see cref="F:System.ServiceModel.CommunicationState.Faulted" /> state.</exception><exception cref="T:System.TimeoutException">The specified timeout elapsed before the <see cref="T:System.ServiceModel.ICommunicationObject" /> was able to enter the <see cref="F:System.ServiceModel.CommunicationState.Opened" /> state and has entered the <see cref="F:System.ServiceModel.CommunicationState.Faulted" /> state.</exception>
		// Token: 0x06000AE2 RID: 2786 RVA: 0x00019714 File Offset: 0x00017914
		public IAsyncResult BeginOpen(TimeSpan timeout, AsyncCallback callback, object state)
		{
			return this.ProxiedClient.BeginOpen(timeout, callback, state);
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
		// Token: 0x06000AE3 RID: 2787 RVA: 0x00019724 File Offset: 0x00017924
		public IAsyncResult BeginProcessLogMessages(NLogEvents events, AsyncCallback callback, object asyncState)
		{
			return this.ProxiedClient.BeginProcessLogMessages(events, callback, asyncState);
		}

		/// <summary>
		/// Enables the user to configure client and service credentials as well as service credential authentication settings for use on the client side of communication.
		/// </summary>
		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000AE4 RID: 2788 RVA: 0x00019734 File Offset: 0x00017934
		public ClientCredentials ClientCredentials
		{
			get
			{
				return this.ProxiedClient.ClientCredentials;
			}
		}

		/// <summary>
		/// Causes a communication object to transition from its current state into the closed state.  
		/// </summary>
		/// <param name="timeout">The <see cref="T:System.Timespan" /> that specifies how long the send operation has to complete before timing out.</param><exception cref="T:System.ServiceModel.CommunicationObjectFaultedException"><see cref="M:System.ServiceModel.ICommunicationObject.Close" /> was called on an object in the <see cref="F:System.ServiceModel.CommunicationState.Faulted" /> state.</exception><exception cref="T:System.TimeoutException">The timeout elapsed before the <see cref="T:System.ServiceModel.ICommunicationObject" /> was able to close gracefully.</exception>
		// Token: 0x06000AE5 RID: 2789 RVA: 0x00019741 File Offset: 0x00017941
		public void Close(TimeSpan timeout)
		{
			this.ProxiedClient.Close(timeout);
		}

		/// <summary>
		/// Causes a communication object to transition from its current state into the closed state.  
		/// </summary>
		/// <exception cref="T:System.ServiceModel.CommunicationObjectFaultedException"><see cref="M:System.ServiceModel.ICommunicationObject.Close" /> was called on an object in the <see cref="F:System.ServiceModel.CommunicationState.Faulted" /> state.</exception><exception cref="T:System.TimeoutException">The default close timeout elapsed before the <see cref="T:System.ServiceModel.ICommunicationObject" /> was able to close gracefully.</exception>
		// Token: 0x06000AE6 RID: 2790 RVA: 0x0001974F File Offset: 0x0001794F
		public void Close()
		{
			this.ProxiedClient.Close();
		}

		/// <summary>
		/// Closes the client asynchronously.
		/// </summary>
		/// <param name="userState">User-specific state.</param>
		// Token: 0x06000AE7 RID: 2791 RVA: 0x0001975C File Offset: 0x0001795C
		public void CloseAsync(object userState)
		{
			this.ProxiedClient.CloseAsync(userState);
		}

		/// <summary>
		/// Closes the client asynchronously.
		/// </summary>
		// Token: 0x06000AE8 RID: 2792 RVA: 0x0001976A File Offset: 0x0001796A
		public void CloseAsync()
		{
			this.ProxiedClient.CloseAsync();
		}

		/// <summary>
		/// Occurs when Close operation has completed.
		/// </summary>
		// Token: 0x14000012 RID: 18
		// (add) Token: 0x06000AE9 RID: 2793 RVA: 0x00019777 File Offset: 0x00017977
		// (remove) Token: 0x06000AEA RID: 2794 RVA: 0x00019785 File Offset: 0x00017985
		public event EventHandler<AsyncCompletedEventArgs> CloseCompleted
		{
			add
			{
				this.ProxiedClient.CloseCompleted += value;
			}
			remove
			{
				this.ProxiedClient.CloseCompleted -= value;
			}
		}

		/// <summary>
		/// Occurs when the communication object completes its transition from the closing state into the closed state.
		/// </summary>
		// Token: 0x14000013 RID: 19
		// (add) Token: 0x06000AEB RID: 2795 RVA: 0x00019793 File Offset: 0x00017993
		// (remove) Token: 0x06000AEC RID: 2796 RVA: 0x000197A1 File Offset: 0x000179A1
		public event EventHandler Closed
		{
			add
			{
				this.ProxiedClient.Closed += value;
			}
			remove
			{
				this.ProxiedClient.Closed -= value;
			}
		}

		/// <summary>
		/// Occurs when the communication object first enters the closing state.
		/// </summary>
		// Token: 0x14000014 RID: 20
		// (add) Token: 0x06000AED RID: 2797 RVA: 0x000197AF File Offset: 0x000179AF
		// (remove) Token: 0x06000AEE RID: 2798 RVA: 0x000197BD File Offset: 0x000179BD
		public event EventHandler Closing
		{
			add
			{
				this.ProxiedClient.Closing += value;
			}
			remove
			{
				this.ProxiedClient.Closing -= value;
			}
		}

		/// <summary>
		/// Instructs the inner channel to display a user interface if one is required to initialize the channel prior to using it.
		/// </summary>
		// Token: 0x06000AEF RID: 2799 RVA: 0x000197CB File Offset: 0x000179CB
		public void DisplayInitializationUI()
		{
			this.ProxiedClient.DisplayInitializationUI();
		}

		/// <summary>
		/// Gets or sets the cookie container.
		/// </summary>
		/// <value>The cookie container.</value>
		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000AF0 RID: 2800 RVA: 0x000197D8 File Offset: 0x000179D8
		// (set) Token: 0x06000AF1 RID: 2801 RVA: 0x000197E5 File Offset: 0x000179E5
		public CookieContainer CookieContainer
		{
			get
			{
				return this.ProxiedClient.CookieContainer;
			}
			set
			{
				this.ProxiedClient.CookieContainer = value;
			}
		}

		/// <summary>
		/// Completes an asynchronous operation to close a communication object.
		/// </summary>
		/// <param name="result">The <see cref="T:System.IAsyncResult" /> that is returned by a call to the <see cref="M:System.ServiceModel.ICommunicationObject.BeginClose" /> method.</param><exception cref="T:System.ServiceModel.CommunicationObjectFaultedException"><see cref="M:System.ServiceModel.ICommunicationObject.BeginClose" /> was called on an object in the <see cref="F:System.ServiceModel.CommunicationState.Faulted" /> state.</exception><exception cref="T:System.TimeoutException">The timeout elapsed before the <see cref="T:System.ServiceModel.ICommunicationObject" /> was able to close gracefully.</exception>
		// Token: 0x06000AF2 RID: 2802 RVA: 0x000197F3 File Offset: 0x000179F3
		public void EndClose(IAsyncResult result)
		{
			this.ProxiedClient.EndClose(result);
		}

		/// <summary>
		/// Completes an asynchronous operation to open a communication object.
		/// </summary>
		/// <param name="result">The <see cref="T:System.IAsyncResult" /> that is returned by a call to the <see cref="M:System.ServiceModel.ICommunicationObject.BeginOpen" /> method.</param><exception cref="T:System.ServiceModel.CommunicationException">The <see cref="T:System.ServiceModel.ICommunicationObject" /> was unable to be opened and has entered the <see cref="F:System.ServiceModel.CommunicationState.Faulted" /> state.</exception><exception cref="T:System.TimeoutException">The timeout elapsed before the <see cref="T:System.ServiceModel.ICommunicationObject" /> was able to enter the <see cref="F:System.ServiceModel.CommunicationState.Opened" /> state and has entered the <see cref="F:System.ServiceModel.CommunicationState.Faulted" /> state.</exception>
		// Token: 0x06000AF3 RID: 2803 RVA: 0x00019801 File Offset: 0x00017A01
		public void EndOpen(IAsyncResult result)
		{
			this.ProxiedClient.EndOpen(result);
		}

		/// <summary>
		/// Gets the target endpoint for the service to which the WCF client can connect.
		/// </summary>
		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000AF4 RID: 2804 RVA: 0x0001980F File Offset: 0x00017A0F
		public ServiceEndpoint Endpoint
		{
			get
			{
				return this.ProxiedClient.Endpoint;
			}
		}

		/// <summary>
		/// Ends asynchronous processing of log messages.
		/// </summary>
		/// <param name="result">The result.</param>
		// Token: 0x06000AF5 RID: 2805 RVA: 0x0001981C File Offset: 0x00017A1C
		public void EndProcessLogMessages(IAsyncResult result)
		{
			this.ProxiedClient.EndProcessLogMessages(result);
		}

		/// <summary>
		/// Occurs when the communication object first enters the faulted state.
		/// </summary>
		// Token: 0x14000015 RID: 21
		// (add) Token: 0x06000AF6 RID: 2806 RVA: 0x0001982A File Offset: 0x00017A2A
		// (remove) Token: 0x06000AF7 RID: 2807 RVA: 0x00019838 File Offset: 0x00017A38
		public event EventHandler Faulted
		{
			add
			{
				this.ProxiedClient.Faulted += value;
			}
			remove
			{
				this.ProxiedClient.Faulted -= value;
			}
		}

		/// <summary>
		/// Gets the underlying <see cref="T:System.ServiceModel.IClientChannel" /> implementation.
		/// </summary>
		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000AF8 RID: 2808 RVA: 0x00019846 File Offset: 0x00017A46
		public IClientChannel InnerChannel
		{
			get
			{
				return this.ProxiedClient.InnerChannel;
			}
		}

		/// <summary>
		/// Causes a communication object to transition from the created state into the opened state.  
		/// </summary>
		/// <exception cref="T:System.ServiceModel.CommunicationException">The <see cref="T:System.ServiceModel.ICommunicationObject" /> was unable to be opened and has entered the <see cref="F:System.ServiceModel.CommunicationState.Faulted" /> state.</exception><exception cref="T:System.TimeoutException">The default open timeout elapsed before the <see cref="T:System.ServiceModel.ICommunicationObject" /> was able to enter the <see cref="F:System.ServiceModel.CommunicationState.Opened" /> state and has entered the <see cref="F:System.ServiceModel.CommunicationState.Faulted" /> state.</exception>
		// Token: 0x06000AF9 RID: 2809 RVA: 0x00019853 File Offset: 0x00017A53
		public void Open()
		{
			this.ProxiedClient.Open();
		}

		/// <summary>
		/// Causes a communication object to transition from the created state into the opened state within a specified interval of time.
		/// </summary>
		/// <param name="timeout">The <see cref="T:System.Timespan" /> that specifies how long the send operation has to complete before timing out.</param><exception cref="T:System.ServiceModel.CommunicationException">The <see cref="T:System.ServiceModel.ICommunicationObject" /> was unable to be opened and has entered the <see cref="F:System.ServiceModel.CommunicationState.Faulted" /> state.</exception><exception cref="T:System.TimeoutException">The specified timeout elapsed before the <see cref="T:System.ServiceModel.ICommunicationObject" /> was able to enter the <see cref="F:System.ServiceModel.CommunicationState.Opened" /> state and has entered the <see cref="F:System.ServiceModel.CommunicationState.Faulted" /> state.</exception>
		// Token: 0x06000AFA RID: 2810 RVA: 0x00019860 File Offset: 0x00017A60
		public void Open(TimeSpan timeout)
		{
			this.ProxiedClient.Open(timeout);
		}

		/// <summary>
		/// Opens the client asynchronously.
		/// </summary>
		// Token: 0x06000AFB RID: 2811 RVA: 0x0001986E File Offset: 0x00017A6E
		public void OpenAsync()
		{
			this.ProxiedClient.OpenAsync();
		}

		/// <summary>
		/// Opens the client asynchronously.
		/// </summary>
		/// <param name="userState">User-specific state.</param>
		// Token: 0x06000AFC RID: 2812 RVA: 0x0001987B File Offset: 0x00017A7B
		public void OpenAsync(object userState)
		{
			this.ProxiedClient.OpenAsync(userState);
		}

		/// <summary>
		/// Occurs when Open operation has completed.
		/// </summary>
		// Token: 0x14000016 RID: 22
		// (add) Token: 0x06000AFD RID: 2813 RVA: 0x00019889 File Offset: 0x00017A89
		// (remove) Token: 0x06000AFE RID: 2814 RVA: 0x00019897 File Offset: 0x00017A97
		public event EventHandler<AsyncCompletedEventArgs> OpenCompleted
		{
			add
			{
				this.ProxiedClient.OpenCompleted += value;
			}
			remove
			{
				this.ProxiedClient.OpenCompleted -= value;
			}
		}

		/// <summary>
		/// Occurs when the communication object completes its transition from the opening state into the opened state.
		/// </summary>
		// Token: 0x14000017 RID: 23
		// (add) Token: 0x06000AFF RID: 2815 RVA: 0x000198A5 File Offset: 0x00017AA5
		// (remove) Token: 0x06000B00 RID: 2816 RVA: 0x000198B3 File Offset: 0x00017AB3
		public event EventHandler Opened
		{
			add
			{
				this.ProxiedClient.Opened += value;
			}
			remove
			{
				this.ProxiedClient.Opened -= value;
			}
		}

		/// <summary>
		/// Occurs when the communication object first enters the opening state.
		/// </summary>
		// Token: 0x14000018 RID: 24
		// (add) Token: 0x06000B01 RID: 2817 RVA: 0x000198C1 File Offset: 0x00017AC1
		// (remove) Token: 0x06000B02 RID: 2818 RVA: 0x000198CF File Offset: 0x00017ACF
		public event EventHandler Opening
		{
			add
			{
				this.ProxiedClient.Opening += value;
			}
			remove
			{
				this.ProxiedClient.Opening -= value;
			}
		}

		/// <summary>
		/// Processes the log messages asynchronously.
		/// </summary>
		/// <param name="events">The events to send.</param>
		// Token: 0x06000B03 RID: 2819 RVA: 0x000198DD File Offset: 0x00017ADD
		public void ProcessLogMessagesAsync(NLogEvents events)
		{
			this.ProxiedClient.ProcessLogMessagesAsync(events);
		}

		/// <summary>
		/// Processes the log messages asynchronously.
		/// </summary>
		/// <param name="events">The events to send.</param>
		/// <param name="userState">User-specific state.</param>
		// Token: 0x06000B04 RID: 2820 RVA: 0x000198EB File Offset: 0x00017AEB
		public void ProcessLogMessagesAsync(NLogEvents events, object userState)
		{
			this.ProxiedClient.ProcessLogMessagesAsync(events, userState);
		}

		/// <summary>
		/// Occurs when the log message processing has completed.
		/// </summary>
		// Token: 0x14000019 RID: 25
		// (add) Token: 0x06000B05 RID: 2821 RVA: 0x000198FA File Offset: 0x00017AFA
		// (remove) Token: 0x06000B06 RID: 2822 RVA: 0x00019908 File Offset: 0x00017B08
		public event EventHandler<AsyncCompletedEventArgs> ProcessLogMessagesCompleted
		{
			add
			{
				this.ProxiedClient.ProcessLogMessagesCompleted += value;
			}
			remove
			{
				this.ProxiedClient.ProcessLogMessagesCompleted -= value;
			}
		}

		/// <summary>
		/// Gets the current state of the communication-oriented object.
		/// </summary>
		/// <returns>
		/// The value of the <see cref="T:System.ServiceModel.CommunicationState" /> of the object.
		/// </returns>
		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000B07 RID: 2823 RVA: 0x00019916 File Offset: 0x00017B16
		public CommunicationState State
		{
			get
			{
				return this.ProxiedClient.State;
			}
		}

		/// <summary>
		/// Causes a communication object to transition from its current state into the closed state.
		/// </summary>
		// Token: 0x06000B08 RID: 2824 RVA: 0x00019923 File Offset: 0x00017B23
		public void CloseCommunicationObject()
		{
			this.ProxiedClient.Close();
		}
	}
}
