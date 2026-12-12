using System;
using System.Net;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.Web.Services3.Mime;

namespace Microsoft.Web.Services3.Xml
{
	// Token: 0x0200028B RID: 651
	internal class SoapEnvelopeReaderWrapper
	{
		// Token: 0x06001300 RID: 4864 RVA: 0x00053970 File Offset: 0x00052970
		public SoapEnvelopeReaderWrapper(SoapClientMessage message, string messageContentType)
		{
			SoapEnvelope soapEnvelope = null;
			WebServicesClientProtocol webServicesClientProtocol = message.Client as WebServicesClientProtocol;
			SoapContext requestSoapContext = webServicesClientProtocol.RequestSoapContext;
			if (webServicesClientProtocol.RequestSoapContext.WebRequest is HttpWebRequest)
			{
				if (message.Stream == null)
				{
					throw new ApplicationException(SR.GetString("WSE2101"));
				}
				if (webServicesClientProtocol.RequireMtom)
				{
					if (messageContentType == null || !MtomHelper.IsXopContentType(messageContentType))
					{
						throw new FormatException(SR.GetString("WSE839", new object[]
						{
							messageContentType,
							MtomHelper.BaseMtomContentType
						}));
					}
					soapEnvelope = new SoapEnvelope(SoapProtocolVersion.Default, null, true);
					string text = soapEnvelope.LoadFromXopPackage(messageContentType, message.Stream);
					soapEnvelope.Context.SetContentType(text);
				}
				else
				{
					string contentType = message.ContentType;
					if (!SoapHelper.IsSoapContentType(contentType))
					{
						throw new FormatException(SR.GetString("WSE839", new object[]
						{
							contentType,
							SoapHelper.GetContentType(webServicesClientProtocol.SoapVersion)
						}));
					}
					soapEnvelope = new SoapEnvelope();
					try
					{
						soapEnvelope.Load(message.Stream);
					}
					catch (Exception ex)
					{
						throw new ResponseProcessingException(SR.GetString("WSE910"), ex, soapEnvelope);
					}
					soapEnvelope.Context.SetContentType(message.ContentType);
				}
			}
			else
			{
				AsyncResult.End(webServicesClientProtocol.AsyncResult);
				soapEnvelope = webServicesClientProtocol.AsyncResult.Response;
			}
			if (soapEnvelope != null)
			{
				try
				{
					soapEnvelope.Context.MessageState = new StateManager();
					if (webServicesClientProtocol.CurrentOperationState == null)
					{
						soapEnvelope.Context.OperationState = new StateManager();
					}
					else
					{
						soapEnvelope.Context.OperationState = webServicesClientProtocol.CurrentOperationState;
					}
					if (webServicesClientProtocol.RequestSoapContext.SessionState == null)
					{
						soapEnvelope.Context.SessionState = new StateManager();
					}
					else
					{
						soapEnvelope.Context.SessionState = webServicesClientProtocol.RequestSoapContext.SessionState;
					}
					webServicesClientProtocol.SetResponseSoapContext(soapEnvelope.Context);
					soapEnvelope.Context.IsIntermediary = requestSoapContext.IsIntermediary;
					soapEnvelope.Context.IsRequest = false;
					soapEnvelope.Context.IsOneWay = true;
					soapEnvelope.Context.Security.RequestSecurity = requestSoapContext.Security;
					webServicesClientProtocol.Pipeline.ProcessInputMessage(soapEnvelope);
					this._reader = soapEnvelope.GetDocumentReader();
					return;
				}
				catch (Exception ex2)
				{
					throw new ResponseProcessingException(SR.GetString("WSE910"), ex2, soapEnvelope);
				}
			}
			throw new ApplicationException(SR.GetString("WSE911"));
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06001301 RID: 4865 RVA: 0x00053BD8 File Offset: 0x00052BD8
		internal XmlReader Reader
		{
			get
			{
				return this._reader;
			}
		}

		// Token: 0x04000B3B RID: 2875
		private XmlReader _reader;
	}
}
