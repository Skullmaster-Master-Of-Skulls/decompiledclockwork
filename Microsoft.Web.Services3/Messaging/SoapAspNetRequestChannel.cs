using System;
using System.IO;
using System.Web;
using System.Web.Services.Protocols;
using Microsoft.Web.Services3.Addressing;
using Microsoft.Web.Services3.Configuration;
using Microsoft.Web.Services3.Messaging.Configuration;
using Microsoft.Web.Services3.Mime;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000B1 RID: 177
	public sealed class SoapAspNetRequestChannel : SoapChannel, ISoapDuplexChannel, ISoapInputChannel, ISoapOutputChannel, ISoapChannel
	{
		// Token: 0x06000573 RID: 1395 RVA: 0x0001626F File Offset: 0x0001526F
		internal SoapAspNetRequestChannel(EndpointReference endpoint, EndpointReference remoteEP, SoapAspNetTransport transport)
		{
			this._context = HttpContext.Current;
			this._localEndpoint = endpoint.Clone() as EndpointReference;
			this._transport = transport;
			this._remoteEndpoint = remoteEP;
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x000162A1 File Offset: 0x000152A1
		public override void Close()
		{
			this.Close(202);
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x000162AE File Offset: 0x000152AE
		public IAsyncResult BeginReceive(AsyncCallback callback, object state)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x000162B5 File Offset: 0x000152B5
		public SoapEnvelope EndReceive(IAsyncResult result)
		{
			throw new NotSupportedException();
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000577 RID: 1399 RVA: 0x000162BC File Offset: 0x000152BC
		public EndpointReference LocalEndpoint
		{
			get
			{
				return this._localEndpoint;
			}
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x000162C4 File Offset: 0x000152C4
		public SoapEnvelope Receive()
		{
			if (this.IsClosed)
			{
				throw new InvalidOperationException(SR.GetString("WSE801"));
			}
			SoapEnvelope soapEnvelope = this.DeserializeMessage(this._context.Request.InputStream, this._context.Request.ContentType);
			AddressingHeaders addressing = soapEnvelope.Context.Addressing;
			if (addressing.To == null)
			{
				addressing.To = this._context.Request.Url;
			}
			string action = SoapHelper.GetAction(this._context);
			if (action != null && action.Length > 0)
			{
				addressing.SetSoapAction(action);
			}
			addressing.SetRequestHeaders(this._localEndpoint.Via, this._remoteEndpoint.Via);
			soapEnvelope.Context.Channel = this;
			return soapEnvelope;
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x0001638D File Offset: 0x0001538D
		public IAsyncResult BeginSend(SoapEnvelope message, AsyncCallback callback, object state)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x00016394 File Offset: 0x00015394
		public void EndSend(IAsyncResult result)
		{
			throw new NotSupportedException();
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x0001639B File Offset: 0x0001539B
		public EndpointReference RemoteEndpoint
		{
			get
			{
				return this._remoteEndpoint;
			}
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x000163A4 File Offset: 0x000153A4
		public void Send(SoapEnvelope message)
		{
			if (message == null)
			{
				throw new ArgumentNullException("message");
			}
			if (!this.IsClosed)
			{
				base.Close();
				if (message.Fault != null)
				{
					this._context.Response.StatusCode = 500;
				}
				else
				{
					this._context.Response.StatusCode = 200;
				}
				this.SerializeMessage(message, this._context.Response.OutputStream);
			}
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x00016418 File Offset: 0x00015418
		public void Close(int statusCode)
		{
			base.Close();
			this._context.Response.StatusCode = statusCode;
			if (statusCode != 202)
			{
				this._context.Response.Flush();
			}
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x0001644C File Offset: 0x0001544C
		private SoapEnvelope DeserializeMessage(Stream stream, string contentType)
		{
			MtomReceiveMode mtomReceiveMode = WebServicesConfiguration.MessagingConfiguration.MtomReceiveMode;
			SoapEnvelope soapEnvelope;
			if (MtomHelper.IsXopContentType(contentType) && mtomReceiveMode != MtomReceiveMode.Never)
			{
				soapEnvelope = new SoapEnvelope(SoapProtocolVersion.Default, null, true);
				string text = soapEnvelope.LoadFromXopPackage(contentType, stream);
				soapEnvelope.Context.SetContentType(text);
				soapEnvelope.CompleteLoadFromXopPackage(true);
				soapEnvelope.Context.OperationState.Set<MessageOptimizationState>(new MessageOptimizationState(true));
			}
			else
			{
				if (!SoapHelper.IsSoapContentType(contentType) || mtomReceiveMode == MtomReceiveMode.Always)
				{
					throw new MtomNotMatchedException();
				}
				soapEnvelope = new SoapEnvelope();
				soapEnvelope.Load(stream);
				soapEnvelope.Context.SetContentType(ContentType.Compose(soapEnvelope.CurrentSoap.ContentType, soapEnvelope.Encoding));
			}
			return soapEnvelope;
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x000164F4 File Offset: 0x000154F4
		private void SerializeMessage(SoapEnvelope message, Stream stream)
		{
			HttpResponse response = this._context.Response;
			string text = ContentType.Compose(SoapHelper.GetContentType(message.SoapVersion), message.Encoding);
			MessageOptimizationState messageOptimizationState = message.Context.OperationState.Get<MessageOptimizationState>();
			bool flag = messageOptimizationState != null && messageOptimizationState.ShouldOptimize;
			if (flag)
			{
				string text2 = MtomHelper.CreateBoundary();
				string contentIdForPart = MtomHelper.GetContentIdForPart(0);
				string text3 = MtomHelper.CreateMtomContentType(text2, contentIdForPart, text);
				response.ContentType = text3;
				message.SaveToXopPackage(stream, text, text2, contentIdForPart);
			}
			else
			{
				response.ContentType = text;
				message.Save(stream);
			}
			stream.Close();
		}

		// Token: 0x040004CC RID: 1228
		private HttpContext _context;

		// Token: 0x040004CD RID: 1229
		private EndpointReference _localEndpoint;

		// Token: 0x040004CE RID: 1230
		private EndpointReference _remoteEndpoint;

		// Token: 0x040004CF RID: 1231
		private SoapAspNetTransport _transport;
	}
}
