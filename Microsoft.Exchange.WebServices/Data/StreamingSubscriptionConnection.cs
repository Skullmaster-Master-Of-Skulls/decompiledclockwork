using System;
using System.Collections.Generic;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a connection to an ongoing stream of events.
	/// </summary>
	// Token: 0x020002BE RID: 702
	public sealed class StreamingSubscriptionConnection : IDisposable
	{
		/// <summary>
		/// Occurs when notifications are received from the server.
		/// </summary>
		// Token: 0x14000007 RID: 7
		// (add) Token: 0x060018F9 RID: 6393 RVA: 0x00044079 File Offset: 0x00043079
		// (remove) Token: 0x060018FA RID: 6394 RVA: 0x00044092 File Offset: 0x00043092
		public event StreamingSubscriptionConnection.NotificationEventDelegate OnNotificationEvent;

		/// <summary>
		/// Occurs when a subscription encounters an error.
		/// </summary>
		// Token: 0x14000008 RID: 8
		// (add) Token: 0x060018FB RID: 6395 RVA: 0x000440AB File Offset: 0x000430AB
		// (remove) Token: 0x060018FC RID: 6396 RVA: 0x000440C4 File Offset: 0x000430C4
		public event StreamingSubscriptionConnection.SubscriptionErrorDelegate OnSubscriptionError;

		/// <summary>
		/// Occurs when a streaming subscription connection is disconnected from the server.
		/// </summary>
		// Token: 0x14000009 RID: 9
		// (add) Token: 0x060018FD RID: 6397 RVA: 0x000440DD File Offset: 0x000430DD
		// (remove) Token: 0x060018FE RID: 6398 RVA: 0x000440F6 File Offset: 0x000430F6
		public event StreamingSubscriptionConnection.SubscriptionErrorDelegate OnDisconnect;

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.StreamingSubscriptionConnection" /> class.
		/// </summary>
		/// <param name="service">The ExchangeService instance this connection uses to connect to the server.</param>
		/// <param name="lifetime">The maximum time, in minutes, the connection will remain open. Lifetime must be between 1 and 30.</param>
		// Token: 0x060018FF RID: 6399 RVA: 0x00044110 File Offset: 0x00043110
		public StreamingSubscriptionConnection(ExchangeService service, int lifetime)
		{
			EwsUtilities.ValidateParam(service, "service");
			EwsUtilities.ValidateClassVersion(service, ExchangeVersion.Exchange2010_SP1, base.GetType().Name);
			if (lifetime < 1 || lifetime > 30)
			{
				throw new ArgumentOutOfRangeException("lifetime");
			}
			this.session = service;
			this.subscriptions = new Dictionary<string, StreamingSubscription>();
			this.connectionTimeout = lifetime;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.StreamingSubscriptionConnection" /> class.
		/// </summary>
		/// <param name="service">The ExchangeService instance this connection uses to connect to the server.</param>
		/// <param name="subscriptions">The streaming subscriptions this connection is receiving events for.</param>
		/// <param name="lifetime">The maximum time, in minutes, the connection will remain open. Lifetime must be between 1 and 30.</param>
		// Token: 0x06001900 RID: 6400 RVA: 0x00044178 File Offset: 0x00043178
		public StreamingSubscriptionConnection(ExchangeService service, IEnumerable<StreamingSubscription> subscriptions, int lifetime)
			: this(service, lifetime)
		{
			EwsUtilities.ValidateParamCollection(subscriptions, "subscriptions");
			foreach (StreamingSubscription streamingSubscription in subscriptions)
			{
				this.subscriptions.Add(streamingSubscription.Id, streamingSubscription);
			}
		}

		/// <summary>
		/// Getting the current subscriptions in this connection.
		/// </summary>
		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x06001901 RID: 6401 RVA: 0x000441E0 File Offset: 0x000431E0
		public IEnumerable<StreamingSubscription> CurrentSubscriptions
		{
			get
			{
				List<StreamingSubscription> list = new List<StreamingSubscription>();
				lock (this.lockObject)
				{
					list.AddRange(this.subscriptions.Values);
				}
				return list;
			}
		}

		/// <summary>
		/// Adds a subscription to this connection.
		/// </summary>
		/// <param name="subscription">The subscription to add.</param>
		/// <exception cref="T:System.InvalidOperationException">Thrown when AddSubscription is called while connected.</exception>
		// Token: 0x06001902 RID: 6402 RVA: 0x0004422C File Offset: 0x0004322C
		public void AddSubscription(StreamingSubscription subscription)
		{
			this.ThrowIfDisposed();
			EwsUtilities.ValidateParam(subscription, "subscription");
			this.ValidateConnectionState(false, Strings.CannotAddSubscriptionToLiveConnection);
			lock (this.lockObject)
			{
				if (!this.subscriptions.ContainsKey(subscription.Id))
				{
					this.subscriptions.Add(subscription.Id, subscription);
				}
			}
		}

		/// <summary>
		/// Removes the specified streaming subscription from the connection.
		/// </summary>
		/// <param name="subscription">The subscription to remove.</param>
		/// <exception cref="T:System.InvalidOperationException">Thrown when RemoveSubscription is called while connected.</exception>
		// Token: 0x06001903 RID: 6403 RVA: 0x000442A8 File Offset: 0x000432A8
		public void RemoveSubscription(StreamingSubscription subscription)
		{
			this.ThrowIfDisposed();
			EwsUtilities.ValidateParam(subscription, "subscription");
			this.ValidateConnectionState(false, Strings.CannotRemoveSubscriptionFromLiveConnection);
			lock (this.lockObject)
			{
				this.subscriptions.Remove(subscription.Id);
			}
		}

		/// <summary>
		/// Opens this connection so it starts receiving events from the server.
		/// This results in a long-standing call to EWS.
		/// </summary>
		/// <exception cref="T:System.InvalidOperationException">Thrown when Open is called while connected.</exception>
		// Token: 0x06001904 RID: 6404 RVA: 0x00044310 File Offset: 0x00043310
		public void Open()
		{
			lock (this.lockObject)
			{
				this.ThrowIfDisposed();
				this.ValidateConnectionState(false, Strings.CannotCallConnectDuringLiveConnection);
				if (this.subscriptions.Count == 0)
				{
					throw new ServiceLocalException(Strings.NoSubscriptionsOnConnection);
				}
				this.currentHangingRequest = new GetStreamingEventsRequest(this.session, new HangingServiceRequestBase.HandleResponseObject(this.HandleServiceResponseObject), this.subscriptions.Keys, this.connectionTimeout);
				this.currentHangingRequest.OnDisconnect += this.OnRequestDisconnect;
				this.currentHangingRequest.InternalExecute();
			}
		}

		/// <summary>
		/// Called when the request is disconnected.
		/// </summary>
		/// <param name="sender">The sender.</param>
		/// <param name="args">The <see cref="T:Microsoft.Exchange.WebServices.Data.HangingRequestDisconnectEventArgs" /> instance containing the event data.</param>
		// Token: 0x06001905 RID: 6405 RVA: 0x000443C8 File Offset: 0x000433C8
		private void OnRequestDisconnect(object sender, HangingRequestDisconnectEventArgs args)
		{
			this.InternalOnDisconnect(args.Exception);
		}

		/// <summary>
		/// Closes this connection so it stops receiving events from the server.
		/// This terminates a long-standing call to EWS.
		/// </summary>
		/// <exception cref="T:System.InvalidOperationException">Thrown when Close is called while not connected.</exception>
		// Token: 0x06001906 RID: 6406 RVA: 0x000443D8 File Offset: 0x000433D8
		public void Close()
		{
			lock (this.lockObject)
			{
				this.ThrowIfDisposed();
				this.ValidateConnectionState(true, Strings.CannotCallDisconnectWithNoLiveConnection);
				this.currentHangingRequest.Disconnect();
			}
		}

		/// <summary>
		/// Internal helper method called when the request disconnects.
		/// </summary>
		/// <param name="ex">The exception that caused the disconnection. May be null.</param>
		// Token: 0x06001907 RID: 6407 RVA: 0x00044430 File Offset: 0x00043430
		private void InternalOnDisconnect(Exception ex)
		{
			if (this.OnDisconnect != null)
			{
				this.OnDisconnect(this, new SubscriptionErrorEventArgs(null, ex));
			}
			this.currentHangingRequest = null;
		}

		/// <summary>
		/// Gets a value indicating whether this connection is opened
		/// </summary>
		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x06001908 RID: 6408 RVA: 0x00044454 File Offset: 0x00043454
		public bool IsOpen
		{
			get
			{
				this.ThrowIfDisposed();
				return this.currentHangingRequest != null && this.currentHangingRequest.IsConnected;
			}
		}

		/// <summary>
		/// Validates the state of the connection.
		/// </summary>
		/// <param name="isConnectedExpected">Value indicating whether we expect to be currently connected.</param>
		/// <param name="errorMessage">The error message.</param>
		// Token: 0x06001909 RID: 6409 RVA: 0x00044471 File Offset: 0x00043471
		private void ValidateConnectionState(bool isConnectedExpected, string errorMessage)
		{
			if ((isConnectedExpected && !this.IsOpen) || (!isConnectedExpected && this.IsOpen))
			{
				throw new ServiceLocalException(errorMessage);
			}
		}

		/// <summary>
		/// Handles the service response object.
		/// </summary>
		/// <param name="response">The response.</param>
		// Token: 0x0600190A RID: 6410 RVA: 0x00044490 File Offset: 0x00043490
		private void HandleServiceResponseObject(object response)
		{
			GetStreamingEventsResponse getStreamingEventsResponse = response as GetStreamingEventsResponse;
			if (getStreamingEventsResponse == null)
			{
				throw new ArgumentException();
			}
			if (getStreamingEventsResponse.Result == ServiceResult.Success || getStreamingEventsResponse.Result == ServiceResult.Warning)
			{
				if (getStreamingEventsResponse.Results.Notifications.Count > 0)
				{
					this.IssueNotificationEvents(getStreamingEventsResponse);
					return;
				}
			}
			else if (getStreamingEventsResponse.Result == ServiceResult.Error)
			{
				if (getStreamingEventsResponse.ErrorSubscriptionIds == null || getStreamingEventsResponse.ErrorSubscriptionIds.Count == 0)
				{
					this.IssueGeneralFailure(getStreamingEventsResponse);
					return;
				}
				this.IssueSubscriptionFailures(getStreamingEventsResponse);
			}
		}

		/// <summary>
		/// Issues the subscription failures.
		/// </summary>
		/// <param name="gseResponse">The GetStreamingEvents response.</param>
		// Token: 0x0600190B RID: 6411 RVA: 0x00044508 File Offset: 0x00043508
		private void IssueSubscriptionFailures(GetStreamingEventsResponse gseResponse)
		{
			ServiceResponseException ex = new ServiceResponseException(gseResponse);
			foreach (string text in gseResponse.ErrorSubscriptionIds)
			{
				StreamingSubscription streamingSubscription = null;
				lock (this.lockObject)
				{
					if (this.subscriptions != null && this.subscriptions.ContainsKey(text))
					{
						streamingSubscription = this.subscriptions[text];
					}
				}
				if (streamingSubscription != null)
				{
					SubscriptionErrorEventArgs e = new SubscriptionErrorEventArgs(streamingSubscription, ex);
					if (this.OnSubscriptionError != null)
					{
						this.OnSubscriptionError(this, e);
					}
				}
				if (gseResponse.ErrorCode != ServiceError.ErrorMissedNotificationEvents)
				{
					lock (this.lockObject)
					{
						if (this.subscriptions != null && this.subscriptions.ContainsKey(text))
						{
							this.subscriptions.Remove(text);
						}
					}
				}
			}
		}

		/// <summary>
		/// Issues the general failure.
		/// </summary>
		/// <param name="gseResponse">The GetStreamingEvents response.</param>
		// Token: 0x0600190C RID: 6412 RVA: 0x00044620 File Offset: 0x00043620
		private void IssueGeneralFailure(GetStreamingEventsResponse gseResponse)
		{
			SubscriptionErrorEventArgs e = new SubscriptionErrorEventArgs(null, new ServiceResponseException(gseResponse));
			if (this.OnSubscriptionError != null)
			{
				this.OnSubscriptionError(this, e);
			}
		}

		/// <summary>
		/// Issues the notification events.
		/// </summary>
		/// <param name="gseResponse">The GetStreamingEvents response.</param>
		// Token: 0x0600190D RID: 6413 RVA: 0x00044650 File Offset: 0x00043650
		private void IssueNotificationEvents(GetStreamingEventsResponse gseResponse)
		{
			foreach (GetStreamingEventsResults.NotificationGroup notificationGroup in gseResponse.Results.Notifications)
			{
				StreamingSubscription streamingSubscription = null;
				lock (this.lockObject)
				{
					if (this.subscriptions != null && this.subscriptions.ContainsKey(notificationGroup.SubscriptionId))
					{
						streamingSubscription = this.subscriptions[notificationGroup.SubscriptionId];
					}
				}
				if (streamingSubscription != null)
				{
					NotificationEventArgs e = new NotificationEventArgs(streamingSubscription, notificationGroup.Events);
					if (this.OnNotificationEvent != null)
					{
						this.OnNotificationEvent(this, e);
					}
				}
			}
		}

		/// <summary>
		/// Finalizes an instance of the StreamingSubscriptionConnection class.
		/// </summary>
		// Token: 0x0600190E RID: 6414 RVA: 0x00044718 File Offset: 0x00043718
		~StreamingSubscriptionConnection()
		{
			this.Dispose(false);
		}

		/// <summary>
		/// Frees resources associated with this StreamingSubscriptionConnection.
		/// </summary>
		// Token: 0x0600190F RID: 6415 RVA: 0x00044748 File Offset: 0x00043748
		public void Dispose()
		{
			this.Dispose(true);
		}

		/// <summary>
		/// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
		/// </summary>
		/// <param name="suppressFinalizer">Value indicating whether to suppress the garbage collector's finalizer..</param>
		// Token: 0x06001910 RID: 6416 RVA: 0x00044754 File Offset: 0x00043754
		private void Dispose(bool suppressFinalizer)
		{
			if (suppressFinalizer)
			{
				GC.SuppressFinalize(this);
			}
			lock (this.lockObject)
			{
				if (!this.isDisposed)
				{
					if (this.currentHangingRequest != null)
					{
						this.currentHangingRequest = null;
					}
					this.subscriptions = null;
					this.session = null;
					this.isDisposed = true;
				}
			}
		}

		/// <summary>
		/// Throws if disposed.
		/// </summary>
		// Token: 0x06001911 RID: 6417 RVA: 0x000447BC File Offset: 0x000437BC
		private void ThrowIfDisposed()
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
		}

		/// <summary>
		/// Mapping of streaming id to subscriptions currently on the connection.
		/// </summary>
		// Token: 0x040013E2 RID: 5090
		private Dictionary<string, StreamingSubscription> subscriptions;

		/// <summary>
		/// connection lifetime, in minutes
		/// </summary>
		// Token: 0x040013E3 RID: 5091
		private int connectionTimeout;

		/// <summary>
		/// ExchangeService instance used to make the EWS call.
		/// </summary>
		// Token: 0x040013E4 RID: 5092
		private ExchangeService session;

		/// <summary>
		/// Value indicating whether the class is disposed.
		/// </summary>
		// Token: 0x040013E5 RID: 5093
		private bool isDisposed;

		/// <summary>
		/// Currently used instance of a GetStreamingEventsRequest connected to EWS.
		/// </summary>
		// Token: 0x040013E6 RID: 5094
		private GetStreamingEventsRequest currentHangingRequest;

		/// <summary>
		/// Lock object
		/// </summary>
		// Token: 0x040013E7 RID: 5095
		private object lockObject = new object();

		/// <summary>
		/// Represents a delegate that is invoked when notifications are received from the server
		/// </summary>
		/// <param name="sender">The StreamingSubscriptionConnection instance that received the events.</param>
		/// <param name="args">The event data.</param>
		// Token: 0x020002BF RID: 703
		// (Invoke) Token: 0x06001913 RID: 6419
		public delegate void NotificationEventDelegate(object sender, NotificationEventArgs args);

		/// <summary>
		/// Represents a delegate that is invoked when an error occurs within a streaming subscription connection.
		/// </summary>
		/// <param name="sender">The StreamingSubscriptionConnection instance within which the error occurred.</param>
		/// <param name="args">The event data.</param>
		// Token: 0x020002C0 RID: 704
		// (Invoke) Token: 0x06001917 RID: 6423
		public delegate void SubscriptionErrorDelegate(object sender, SubscriptionErrorEventArgs args);
	}
}
