using System;
using System.IO;
using System.Net;
using System.Web.Services.Protocols;
using Microsoft.Web.Services3.Addressing;
using Microsoft.Web.Services3.Messaging;
using Microsoft.Web.Services3.Mime;

namespace Microsoft.Web.Services3.Xml
{
	// Token: 0x0200028C RID: 652
	internal class SoapEnvelopeWriter : XmlWrappingWriter
	{
		// Token: 0x06001302 RID: 4866 RVA: 0x00053BE0 File Offset: 0x00052BE0
		public SoapEnvelopeWriter(SoapClientMessage message)
			: base(null, true, true)
		{
			WebServicesClientProtocol webServicesClientProtocol = message.Client as WebServicesClientProtocol;
			this._stream = message.Stream;
			this._pipeline = webServicesClientProtocol.Pipeline;
			this._proxy = webServicesClientProtocol;
			SoapContext soapContext = new SoapContext();
			webServicesClientProtocol.RequestSoapContext.CopyTo(soapContext);
			if (soapContext.OperationState == null)
			{
				soapContext.OperationState = new StateManager();
			}
			else
			{
				soapContext.OperationState = new StateManager(soapContext.OperationState);
			}
			this._envelope = new SoapEnvelope(webServicesClientProtocol.SoapVersion, soapContext, true);
			if (webServicesClientProtocol.RequestEncoding != null)
			{
				this._envelope.Encoding = webServicesClientProtocol.RequestEncoding;
			}
			AddressingHeaders addressing = this._envelope.Context.Addressing;
			string action = SoapHelper.GetAction(message);
			if (action != null)
			{
				addressing.Action = action;
			}
			this._envelope.Context.SetContentType(message.ContentType);
			base.Writer = this._envelope.GetDocumentWriter();
		}

		// Token: 0x06001303 RID: 4867 RVA: 0x00053CD4 File Offset: 0x00052CD4
		protected override void Finish()
		{
			base.Writer.Close();
			this._envelope.PostLoad(false);
			if (!this._pipeline.ProcessOutputMessage(this._envelope))
			{
				if (this._proxy.AsyncResult != null)
				{
					this._proxy.AsyncResult.Dispose();
					this._proxy.AsyncResult = null;
				}
				return;
			}
			this._proxy.CurrentOperationState = this._envelope.Context.OperationState;
			this._proxy.RequestSoapContext.SessionState = this._envelope.Context.SessionState;
			if (!(this._envelope.Context.WebRequest is HttpWebRequest))
			{
				this._proxy.AsyncResult = new WebServicesClientAsyncResult(this._proxy, this._envelope);
				return;
			}
			if (this._proxy.RequireMtom)
			{
				SoapContext context = this._envelope.Context;
				string text = MtomHelper.CreateBoundary();
				string contentIdForPart = MtomHelper.GetContentIdForPart(0);
				string text2 = ContentType.Compose(SoapHelper.GetContentType(this._envelope.SoapVersion), this._envelope.Encoding);
				string text3 = MtomHelper.CreateMtomContentType(text, contentIdForPart, text2);
				context.WebRequest.ContentType = text3;
				this._envelope.SaveToXopPackage(this._stream, text2, text, contentIdForPart);
				return;
			}
			ISoapFormatter soapFormatter = new SoapPlainFormatter();
			soapFormatter.Serialize(this._envelope, this._stream);
		}

		// Token: 0x04000B3C RID: 2876
		private Stream _stream;

		// Token: 0x04000B3D RID: 2877
		private SoapEnvelope _envelope;

		// Token: 0x04000B3E RID: 2878
		private Pipeline _pipeline;

		// Token: 0x04000B3F RID: 2879
		private WebServicesClientProtocol _proxy;
	}
}
