using System;
using System.IO;
using System.Net;
using System.Threading;
using System.Web;
using System.Xml;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents an abstract, hanging service request.
	/// </summary>
	// Token: 0x02000123 RID: 291
	internal abstract class HangingServiceRequestBase : ServiceRequestBase
	{
		/// <summary>
		/// Occurs when the hanging request is disconnected.
		/// </summary>
		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000E3D RID: 3645 RVA: 0x0002BC3D File Offset: 0x0002AC3D
		// (remove) Token: 0x06000E3E RID: 3646 RVA: 0x0002BC56 File Offset: 0x0002AC56
		internal event HangingServiceRequestBase.HangingRequestDisconnectHandler OnDisconnect;

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.HangingServiceRequestBase" /> class.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="handler">Callback delegate to handle response objects</param>
		/// <param name="heartbeatFrequency">Frequency at which we expect heartbeats, in milliseconds.</param>
		// Token: 0x06000E3F RID: 3647 RVA: 0x0002BC6F File Offset: 0x0002AC6F
		internal HangingServiceRequestBase(ExchangeService service, HangingServiceRequestBase.HandleResponseObject handler, int heartbeatFrequency)
			: base(service)
		{
			this.responseHandler = handler;
			this.heartbeatFrequencyMilliseconds = heartbeatFrequency;
		}

		/// <summary>
		/// Exectures the request.
		/// </summary>
		// Token: 0x06000E40 RID: 3648 RVA: 0x0002BC94 File Offset: 0x0002AC94
		internal void InternalExecute()
		{
			lock (this.lockObject)
			{
				this.response = base.ValidateAndEmitRequest(out this.request);
				this.InternalOnConnect();
			}
		}

		/// <summary>
		/// Parses the responses.
		/// </summary>
		/// <param name="state">The state.</param>
		// Token: 0x06000E41 RID: 3649 RVA: 0x0002BCE0 File Offset: 0x0002ACE0
		private void ParseResponses(object state)
		{
			try
			{
				Guid empty = Guid.Empty;
				HangingTraceStream hangingTraceStream = null;
				MemoryStream memoryStream = null;
				try
				{
					bool flag = base.Service.IsTraceEnabledFor(TraceFlags.EwsResponse);
					using (Stream responseStream = this.response.GetResponseStream())
					{
						responseStream.ReadTimeout = 2 * this.heartbeatFrequencyMilliseconds;
						hangingTraceStream = new HangingTraceStream(responseStream, base.Service);
						if (flag)
						{
							memoryStream = new MemoryStream();
							hangingTraceStream.SetResponseCopy(memoryStream);
						}
						EwsServiceMultiResponseXmlReader ewsServiceMultiResponseXmlReader = EwsServiceMultiResponseXmlReader.Create(hangingTraceStream, base.Service);
						while (this.IsConnected)
						{
							object obj = null;
							if (flag)
							{
								try
								{
									obj = base.ReadResponse(ewsServiceMultiResponseXmlReader);
								}
								finally
								{
									base.Service.TraceXml(TraceFlags.EwsResponse, memoryStream);
								}
								memoryStream.Close();
								memoryStream = new MemoryStream();
								hangingTraceStream.SetResponseCopy(memoryStream);
							}
							else
							{
								obj = base.ReadResponse(ewsServiceMultiResponseXmlReader);
							}
							this.responseHandler(obj);
						}
					}
				}
				catch (TimeoutException ex)
				{
					this.Disconnect(HangingRequestDisconnectReason.Timeout, ex);
				}
				catch (IOException ex2)
				{
					this.Disconnect(HangingRequestDisconnectReason.Exception, ex2);
				}
				catch (HttpException ex3)
				{
					this.Disconnect(HangingRequestDisconnectReason.Exception, ex3);
				}
				catch (WebException ex4)
				{
					this.Disconnect(HangingRequestDisconnectReason.Exception, ex4);
				}
				catch (ObjectDisposedException ex5)
				{
					this.Disconnect(HangingRequestDisconnectReason.Exception, ex5);
				}
				catch (NotSupportedException)
				{
					this.Disconnect(HangingRequestDisconnectReason.UserInitiated, null);
				}
				catch (XmlException ex6)
				{
					this.Disconnect(HangingRequestDisconnectReason.UserInitiated, ex6);
				}
				finally
				{
					if (memoryStream != null)
					{
						memoryStream.Dispose();
						memoryStream = null;
					}
				}
			}
			catch (ServiceLocalException ex7)
			{
				this.Disconnect(HangingRequestDisconnectReason.Exception, ex7);
			}
		}

		/// <summary>
		/// Gets a value indicating whether this instance is connected.
		/// </summary>
		/// <value><c>true</c> if this instance is connected; otherwise, <c>false</c>.</value>
		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000E42 RID: 3650 RVA: 0x0002BF34 File Offset: 0x0002AF34
		// (set) Token: 0x06000E43 RID: 3651 RVA: 0x0002BF3C File Offset: 0x0002AF3C
		internal bool IsConnected { get; private set; }

		/// <summary>
		/// Disconnects the request.
		/// </summary>
		// Token: 0x06000E44 RID: 3652 RVA: 0x0002BF48 File Offset: 0x0002AF48
		internal void Disconnect()
		{
			lock (this.lockObject)
			{
				this.request.Abort();
				this.response.Close();
				this.Disconnect(HangingRequestDisconnectReason.UserInitiated, null);
			}
		}

		/// <summary>
		/// Disconnects the request with the specified reason and exception.
		/// </summary>
		/// <param name="reason">The reason.</param>
		/// <param name="exception">The exception.</param>
		// Token: 0x06000E45 RID: 3653 RVA: 0x0002BF9C File Offset: 0x0002AF9C
		internal void Disconnect(HangingRequestDisconnectReason reason, Exception exception)
		{
			if (this.IsConnected)
			{
				this.response.Close();
				this.InternalOnDisconnect(reason, exception);
			}
		}

		/// <summary>
		/// Perform any bookkeeping needed when we connect 
		/// </summary>
		// Token: 0x06000E46 RID: 3654 RVA: 0x0002BFB9 File Offset: 0x0002AFB9
		private void InternalOnConnect()
		{
			if (!this.IsConnected)
			{
				this.IsConnected = true;
				base.Service.ProcessHttpResponseHeaders(TraceFlags.EwsResponseHttpHeaders, this.response);
				ThreadPool.QueueUserWorkItem(new WaitCallback(this.ParseResponses));
			}
		}

		/// <summary>
		/// Perform any bookkeeping needed when we disconnect (cleanly or forcefully)
		/// </summary>
		/// <param name="reason"></param>
		/// <param name="exception"></param>
		// Token: 0x06000E47 RID: 3655 RVA: 0x0002BFEF File Offset: 0x0002AFEF
		private void InternalOnDisconnect(HangingRequestDisconnectReason reason, Exception exception)
		{
			if (this.IsConnected)
			{
				this.IsConnected = false;
				this.OnDisconnect(this, new HangingRequestDisconnectEventArgs(reason, exception));
			}
		}

		/// <summary>
		/// Reads any preamble data not part of the core response.
		/// </summary>
		/// <param name="ewsXmlReader">The EwsServiceXmlReader.</param>
		// Token: 0x06000E48 RID: 3656 RVA: 0x0002C013 File Offset: 0x0002B013
		protected override void ReadPreamble(EwsServiceXmlReader ewsXmlReader)
		{
		}

		// Token: 0x0400091B RID: 2331
		private const int BufferSize = 4096;

		/// <summary>
		/// Test switch to log all bytes that come across the wire.
		/// Helpful when parsing fails before certain bytes hit the trace logs.
		/// </summary>
		// Token: 0x0400091C RID: 2332
		internal static bool LogAllWireBytes;

		/// <summary>
		/// Callback delegate to handle response objects
		/// </summary>
		// Token: 0x0400091D RID: 2333
		private HangingServiceRequestBase.HandleResponseObject responseHandler;

		/// <summary>
		/// Response from the server.
		/// </summary>
		// Token: 0x0400091E RID: 2334
		private IEwsHttpWebResponse response;

		/// <summary>
		/// Request to the server.
		/// </summary>
		// Token: 0x0400091F RID: 2335
		private IEwsHttpWebRequest request;

		/// <summary>
		/// Expected minimum frequency in responses, in milliseconds.
		/// </summary>
		// Token: 0x04000920 RID: 2336
		protected int heartbeatFrequencyMilliseconds;

		/// <summary>
		/// lock object
		/// </summary>
		// Token: 0x04000921 RID: 2337
		private object lockObject = new object();

		/// <summary>
		/// Callback delegate to handle asynchronous responses.
		/// </summary>
		/// <param name="response">Response received from the server</param>
		// Token: 0x02000124 RID: 292
		// (Invoke) Token: 0x06000E4B RID: 3659
		internal delegate void HandleResponseObject(object response);

		/// <summary>
		/// Delegate method to handle a hanging request disconnection.
		/// </summary>
		/// <param name="sender">The object invoking the delegate.</param>
		/// <param name="args">Event data.</param>
		// Token: 0x02000125 RID: 293
		// (Invoke) Token: 0x06000E4F RID: 3663
		internal delegate void HangingRequestDisconnectHandler(object sender, HangingRequestDisconnectEventArgs args);
	}
}
