using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.Web.Services3.Addressing;
using Microsoft.Web.Services3.Mime;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000B6 RID: 182
	public class SoapHttpTransport : SoapTransport, ISoapTransport
	{
		// Token: 0x060005C6 RID: 1478 RVA: 0x00017A7C File Offset: 0x00016A7C
		[Conditional("DEBUG")]
		internal static void Debug(string text)
		{
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x00017A7E File Offset: 0x00016A7E
		public SoapHttpTransport()
			: this(null)
		{
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x00017A87 File Offset: 0x00016A87
		public SoapHttpTransport(XmlNodeList configData)
		{
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x00017A90 File Offset: 0x00016A90
		public virtual ISoapInputChannel GetInputChannel(EndpointReference endpoint, SoapChannelCapabilities capabilities)
		{
			if (endpoint == null)
			{
				throw new ArgumentNullException("endpoint");
			}
			if (endpoint.TransportAddress.Scheme != Uri.UriSchemeHttp && endpoint.TransportAddress.Scheme != Uri.UriSchemeHttps)
			{
				throw new ArgumentException(SR.GetString("WSE814", new object[] { endpoint.TransportAddress.Scheme }));
			}
			if (capabilities != SoapChannelCapabilities.None)
			{
				throw new NotSupportedException(SR.GetString("WSE802"));
			}
			if (endpoint.ReferenceProperties == null || endpoint.ReferenceProperties.RelatesTo == null)
			{
				throw new ArgumentException(SR.GetString("WSE2129"));
			}
			ISoapInputChannel soapInputChannel;
			lock (base.InputChannels.SyncRoot)
			{
				SoapHttpInputChannel soapHttpInputChannel = new SoapHttpInputChannel(endpoint, this);
				soapHttpInputChannel.Closed += this.OnChannelClosed;
				base.InputChannels.Add(soapHttpInputChannel);
				soapInputChannel = soapHttpInputChannel;
			}
			return soapInputChannel;
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x00017BA0 File Offset: 0x00016BA0
		public virtual ISoapOutputChannel GetOutputChannel(EndpointReference endpoint, SoapChannelCapabilities capabilities)
		{
			if (endpoint == null)
			{
				throw new ArgumentNullException("endpoint");
			}
			if (endpoint.TransportAddress.Scheme != Uri.UriSchemeHttp && endpoint.TransportAddress.Scheme != Uri.UriSchemeHttps)
			{
				throw new ArgumentException(SR.GetString("WSE814", new object[] { endpoint.TransportAddress.Scheme }));
			}
			if (endpoint.TransportAddress.Equals(WSAddressing.AnonymousRole) || endpoint.TransportAddress.Equals(WSAddressing.AnyRole))
			{
				throw new ArgumentException(SR.GetString("WSE804"));
			}
			if (capabilities != SoapChannelCapabilities.None)
			{
				throw new NotSupportedException(SR.GetString("WSE802"));
			}
			return new SoapHttpOutputChannel(endpoint, this);
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060005CB RID: 1483 RVA: 0x00017C63 File Offset: 0x00016C63
		public string SoapBindingTransportUri
		{
			get
			{
				return "http://schemas.xmlsoap.org/soap/http";
			}
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x00017C6C File Offset: 0x00016C6C
		private void OnChannelClosed(object sender, EventArgs args)
		{
			lock (base.InputChannels.SyncRoot)
			{
				base.InputChannels.Remove((SoapHttpInputChannel)sender);
			}
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x00017CB8 File Offset: 0x00016CB8
		private Encoding GetEncoding(string contentType)
		{
			string charset = ContentType.GetCharset(contentType);
			Encoding encoding = null;
			try
			{
				if (charset != null && charset.Length > 0)
				{
					encoding = Encoding.GetEncoding(charset);
				}
			}
			catch (Exception)
			{
			}
			if (encoding != null)
			{
				return encoding;
			}
			return new ASCIIEncoding();
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x00017D00 File Offset: 0x00016D00
		private string ReadResponse(WebResponse response, Stream stream)
		{
			Encoding encoding = this.GetEncoding(response.ContentType);
			if (encoding == null)
			{
				encoding = Encoding.Default;
			}
			StreamReader streamReader = new StreamReader(stream, encoding, true);
			string text;
			try
			{
				text = streamReader.ReadToEnd();
			}
			finally
			{
				streamReader.Close();
			}
			return text;
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x00017D50 File Offset: 0x00016D50
		private string CreateResponseExceptionString(WebResponse response, Stream stream)
		{
			string text = this.ReadResponse(response, stream);
			if (text.Length > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("The request failed with the error message");
				stringBuilder.Append("\r\n--\r\n");
				stringBuilder.Append(text);
				stringBuilder.Append("\r\n--");
				stringBuilder.Append(".");
				return stringBuilder.ToString();
			}
			return string.Empty;
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x00017DBC File Offset: 0x00016DBC
		internal void Send(SoapEnvelope message, EndpointReference destination, SoapHttpChannelOptions options)
		{
			if (message == null)
			{
				throw new ArgumentNullException("envelope");
			}
			if (destination == null)
			{
				throw new ArgumentNullException("to");
			}
			if (destination.TransportAddress.Scheme != Uri.UriSchemeHttp && destination.TransportAddress.Scheme != Uri.UriSchemeHttps)
			{
				throw new ArgumentException(SR.GetString("WSE814", new object[] { destination.TransportAddress.Scheme }));
			}
			HttpWebRequest httpWebRequest = WebRequest.Create(destination.TransportAddress) as HttpWebRequest;
			if (options != null)
			{
				options.ExportTo(httpWebRequest);
			}
			bool flag = SoapHttpTransport.SendHttpRequest(message, httpWebRequest);
			Stream stream = null;
			HttpWebResponse httpWebResponse;
			try
			{
				httpWebResponse = httpWebRequest.GetResponse() as HttpWebResponse;
				if (httpWebResponse.StatusCode == HttpStatusCode.Accepted || (httpWebResponse.StatusCode == HttpStatusCode.OK && this.IsEmptyResponse(httpWebResponse, ref stream)))
				{
					if (stream != null)
					{
						stream.Close();
					}
					httpWebResponse.Close();
					httpWebResponse = null;
				}
				else if (!SoapHttpTransport.IsSupportedContentType(httpWebResponse.ContentType))
				{
					this.OnBadResponseContentType(httpWebResponse, stream, null);
				}
			}
			catch (WebException ex)
			{
				httpWebResponse = ex.Response as HttpWebResponse;
				if (httpWebResponse == null)
				{
					throw;
				}
				if (httpWebResponse.StatusCode != HttpStatusCode.InternalServerError)
				{
					httpWebResponse = null;
					throw;
				}
				if (!SoapHttpTransport.IsSupportedContentType(httpWebResponse.ContentType))
				{
					httpWebResponse = null;
					throw;
				}
			}
			if (httpWebResponse != null)
			{
				if (stream == null)
				{
					stream = httpWebResponse.GetResponseStream();
				}
				SoapEnvelope soapEnvelope;
				if (flag)
				{
					soapEnvelope = this.DeserializeMtomHttpResponse(httpWebResponse, stream);
				}
				else
				{
					soapEnvelope = this.DeserializePlainHttpResponse(httpWebResponse, stream, message.SoapVersion);
				}
				httpWebResponse.Close();
				httpWebResponse = null;
				if (soapEnvelope != null)
				{
					AddressingHeaders addressing = soapEnvelope.Context.Addressing;
					if (addressing.Action == null)
					{
						if (soapEnvelope.Fault == null)
						{
							addressing.Action = message.Context.Addressing.Action + "Response";
						}
						else
						{
							addressing.Action = "http://schemas.xmlsoap.org/ws/2004/08/addressing/fault";
						}
					}
					if (addressing.To == null)
					{
						if (soapEnvelope.Fault != null && message.Context.Addressing.FaultTo != null)
						{
							addressing.To = new To(message.Context.Addressing.FaultTo.Address.Value);
						}
						else if (message.Context.Addressing.ReplyTo != null)
						{
							addressing.To = new To(message.Context.Addressing.ReplyTo.Address.Value);
						}
						else if (message.Context.Addressing.From != null)
						{
							addressing.To = new To(message.Context.Addressing.From.Address.Value);
						}
						else
						{
							addressing.To = new To(WSAddressing.AnonymousRole);
						}
					}
					if (addressing.RelatesTo == null)
					{
						addressing.RelatesTo = new RelatesTo(message.Context.Addressing.MessageID.Value);
					}
					if (base.DispatchMessage(soapEnvelope) || soapEnvelope.Fault == null)
					{
					}
				}
			}
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x000180E0 File Offset: 0x000170E0
		private bool IsEmptyResponse(HttpWebResponse webResponse, ref Stream responseStream)
		{
			if (webResponse.ContentLength > 0L)
			{
				return false;
			}
			if (webResponse.ContentLength == 0L)
			{
				return true;
			}
			responseStream = webResponse.GetResponseStream();
			byte[] array = new byte[1];
			if (responseStream.Read(array, 0, 1) > 0)
			{
				responseStream = new BufferedInputStream(responseStream, array);
				return false;
			}
			return true;
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x00018130 File Offset: 0x00017130
		private void OnBadResponseContentType(HttpWebResponse webResponse, Stream responseStream, string expectedContentType)
		{
			string contentType = webResponse.ContentType;
			if (responseStream == null)
			{
				responseStream = webResponse.GetResponseStream();
			}
			string text = string.Empty;
			if (responseStream.CanRead)
			{
				text = this.CreateResponseExceptionString(webResponse, responseStream);
			}
			webResponse.Close();
			webResponse = null;
			if (expectedContentType != null)
			{
				if (text != null && text.Length > 0)
				{
					throw new SoapFormatException(SR.GetString("WSE839", new object[] { contentType, expectedContentType }) + "\r\n" + text);
				}
				throw new SoapFormatException(SR.GetString("WSE839", new object[] { contentType, expectedContentType }));
			}
			else
			{
				if (text != null && text.Length > 0)
				{
					throw new SoapFormatException(SR.GetString("WSE805", new object[] { contentType }) + "\r\n" + text);
				}
				throw new SoapFormatException(SR.GetString("WSE805", new object[] { contentType }));
			}
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x00018220 File Offset: 0x00017220
		private SoapEnvelope DeserializePlainHttpResponse(HttpWebResponse webResponse, Stream responseStream, SoapProtocolVersion requestSoapVersion)
		{
			if (!SoapHelper.IsSoapContentType(webResponse.ContentType))
			{
				this.OnBadResponseContentType(webResponse, responseStream, SoapHelper.GetContentType(requestSoapVersion));
			}
			SoapEnvelope soapEnvelope = new SoapEnvelope();
			soapEnvelope.Load(responseStream);
			return soapEnvelope;
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x00018258 File Offset: 0x00017258
		private SoapEnvelope DeserializeMtomHttpResponse(HttpWebResponse webResponse, Stream responseStream)
		{
			if (!MtomHelper.IsXopContentType(webResponse.ContentType))
			{
				this.OnBadResponseContentType(webResponse, responseStream, MtomHelper.BaseMtomContentType);
			}
			SoapEnvelope soapEnvelope = new SoapEnvelope(SoapProtocolVersion.Default, null, true);
			string text = soapEnvelope.LoadFromXopPackage(webResponse.ContentType, responseStream);
			soapEnvelope.Context.SetContentType(text);
			soapEnvelope.CompleteLoadFromXopPackage(true);
			return soapEnvelope;
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x000182AA File Offset: 0x000172AA
		private static bool IsSupportedContentType(string contentType)
		{
			return MtomHelper.IsXopContentType(contentType) || SoapHelper.IsSoapContentType(contentType);
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x000182BC File Offset: 0x000172BC
		private static bool SendHttpRequest(SoapEnvelope message, HttpWebRequest webRequest)
		{
			MessageOptimizationState messageOptimizationState = message.Context.OperationState.Get<MessageOptimizationState>();
			bool flag = messageOptimizationState != null && messageOptimizationState.ShouldOptimize;
			if (flag)
			{
				SoapHttpTransport.SendMtomHttpRequest(message, webRequest);
			}
			else
			{
				SoapHttpTransport.SendPlainHttpRequest(message, webRequest);
			}
			return flag;
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x000182FC File Offset: 0x000172FC
		private static void SendMtomHttpRequest(SoapEnvelope message, HttpWebRequest webRequest)
		{
			string text = ContentType.Compose(SoapHelper.GetContentType(message.SoapVersion), message.Encoding);
			string action = SoapHelper.GetAction(message.Context.Addressing);
			if (message.SoapVersion == SoapProtocolVersion.Soap11 || message.SoapVersion == SoapProtocolVersion.Default)
			{
				webRequest.Headers["SOAPAction"] = action;
			}
			else
			{
				text = ContentType.Compose(text, null, action);
			}
			string text2 = MtomHelper.CreateBoundary();
			string contentIdForPart = MtomHelper.GetContentIdForPart(0);
			string text3 = MtomHelper.CreateMtomContentType(text2, contentIdForPart, text);
			webRequest.ContentType = text3;
			webRequest.Method = "POST";
			Stream requestStream = webRequest.GetRequestStream();
			message.SaveToXopPackage(requestStream, text, text2, contentIdForPart);
			requestStream.Close();
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x000183A4 File Offset: 0x000173A4
		private static void SendPlainHttpRequest(SoapEnvelope message, HttpWebRequest webRequest)
		{
			webRequest.ContentType = ContentType.Compose(SoapHelper.GetContentType(message.SoapVersion), message.Encoding);
			SoapHelper.SetAction(webRequest, message);
			webRequest.Method = "POST";
			Stream requestStream = webRequest.GetRequestStream();
			message.Save(requestStream);
			requestStream.Close();
		}

		// Token: 0x040004F1 RID: 1265
		private const string soapBindingTransportUri = "http://schemas.xmlsoap.org/soap/http";
	}
}
