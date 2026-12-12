using System;
using Microsoft.Web.Services3.Addressing;
using Microsoft.Web.Services3.Messaging;

namespace Microsoft.Web.Services3
{
	// Token: 0x0200005D RID: 93
	internal class WebServicesClientAsyncResult : AsyncResult, IDisposable
	{
		// Token: 0x06000350 RID: 848 RVA: 0x0000CF73 File Offset: 0x0000BF73
		public WebServicesClientAsyncResult(WebServicesClientProtocol client, SoapEnvelope envelope)
			: this(client, envelope, null, null)
		{
		}

		// Token: 0x06000351 RID: 849 RVA: 0x0000CF80 File Offset: 0x0000BF80
		public WebServicesClientAsyncResult(WebServicesClientProtocol client, SoapEnvelope envelope, AsyncCallback callback, object state)
			: base(callback, state)
		{
			AddressingHeaders addressing = envelope.Context.Addressing;
			if (addressing.ReplyTo == null)
			{
				addressing.ReplyTo = WSAddressing.AnonymousRole;
			}
			EndpointReference endpointReference = new EndpointReference(addressing.ReplyTo);
			if (endpointReference.ReferenceProperties == null)
			{
				endpointReference.ReferenceProperties = new ReferenceProperties();
			}
			endpointReference.ReferenceProperties.RelatesTo = new RelatesTo(addressing.MessageID.Value);
			ISoapTransport transport = SoapTransport.GetTransport(client.Destination);
			if (transport == null)
			{
				throw new NotSupportedException(SR.GetString("WSE808", new object[] { client.Destination.TransportAddress.Scheme }));
			}
			this._channel = transport.GetInputChannel(endpointReference, SoapChannelCapabilities.None);
			this._request = envelope;
			try
			{
				EndpointReference destination = client.Destination;
				this._outputChannel = transport.GetOutputChannel(destination, SoapChannelCapabilities.None);
				envelope.Context.Channel = this._outputChannel;
				if (addressing.MessageID == null)
				{
					addressing.SetMessageID(new Uri("urn:uuid:" + Guid.NewGuid()));
				}
				this._outputChannel.BeginSend(envelope, new AsyncCallback(this.OnSendComplete), null);
			}
			catch
			{
				if (this._outputChannel != null && !this._outputChannel.IsClosed)
				{
					this._outputChannel.Close();
				}
				if (this._channel != null && !this._channel.IsClosed)
				{
					this._channel.Close();
				}
				throw;
			}
		}

		// Token: 0x06000352 RID: 850 RVA: 0x0000D11C File Offset: 0x0000C11C
		~WebServicesClientAsyncResult()
		{
			this.Dispose(false);
		}

		// Token: 0x06000353 RID: 851 RVA: 0x0000D14C File Offset: 0x0000C14C
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06000354 RID: 852 RVA: 0x0000D158 File Offset: 0x0000C158
		private void Dispose(bool disposing)
		{
			if (this._channel != null && !this._channel.IsClosed)
			{
				this._channel.Close();
			}
			if (this._outputChannel != null && !this._outputChannel.IsClosed)
			{
				this._outputChannel.Close();
			}
			if (disposing)
			{
				GC.SuppressFinalize(this);
			}
		}

		// Token: 0x06000355 RID: 853 RVA: 0x0000D1B0 File Offset: 0x0000C1B0
		private void OnReceiveComplete(IAsyncResult result)
		{
			try
			{
				this._response = this._channel.EndReceive(result);
				if (this._response != null)
				{
					this._response.Context.Channel = this._channel;
					base.Complete(result.CompletedSynchronously);
				}
			}
			catch (Exception ex)
			{
				base.Complete(result.CompletedSynchronously, ex);
			}
			finally
			{
				if (this._channel != null && !this._channel.IsClosed)
				{
					this._channel.Close();
				}
				if (this._outputChannel != null && !this._outputChannel.IsClosed)
				{
					this._outputChannel.Close();
				}
			}
		}

		// Token: 0x06000356 RID: 854 RVA: 0x0000D26C File Offset: 0x0000C26C
		private void OnSendComplete(IAsyncResult result)
		{
			try
			{
				if (result is CompletedAsyncResult)
				{
					AsyncResult.End(result);
				}
				else
				{
					this._outputChannel.EndSend(result);
				}
				this._channel.BeginReceive(new AsyncCallback(this.OnReceiveComplete), null);
			}
			catch (Exception ex)
			{
				if (this._channel != null && !this._channel.IsClosed)
				{
					this._channel.Close();
				}
				if (this._outputChannel != null && !this._outputChannel.IsClosed)
				{
					this._outputChannel.Close();
				}
				base.Complete(result.CompletedSynchronously, ex);
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000357 RID: 855 RVA: 0x0000D310 File Offset: 0x0000C310
		public SoapEnvelope Request
		{
			get
			{
				return this._request;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000358 RID: 856 RVA: 0x0000D318 File Offset: 0x0000C318
		public SoapEnvelope Response
		{
			get
			{
				return this._response;
			}
		}

		// Token: 0x040003E3 RID: 995
		private ISoapInputChannel _channel;

		// Token: 0x040003E4 RID: 996
		private ISoapOutputChannel _outputChannel;

		// Token: 0x040003E5 RID: 997
		private SoapEnvelope _response;

		// Token: 0x040003E6 RID: 998
		private SoapEnvelope _request;
	}
}
