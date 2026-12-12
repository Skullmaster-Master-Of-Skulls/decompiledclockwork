using System;
using System.Net;
using System.Web.Services.Configuration;
using System.Xml;

namespace System.Web.Services.Protocols
{
	// Token: 0x0200011C RID: 284
	internal abstract class SoapServerProtocolHelper
	{
		// Token: 0x060009B3 RID: 2483 RVA: 0x00043B48 File Offset: 0x00041D48
		protected SoapServerProtocolHelper(SoapServerProtocol protocol)
		{
			this.protocol = protocol;
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x00043B57 File Offset: 0x00041D57
		protected SoapServerProtocolHelper(SoapServerProtocol protocol, string requestNamespace)
		{
			this.protocol = protocol;
			this.requestNamespace = requestNamespace;
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x00043B70 File Offset: 0x00041D70
		internal static SoapServerProtocolHelper GetHelper(SoapServerProtocol protocol, string envelopeNs)
		{
			SoapServerProtocolHelper soapServerProtocolHelper;
			if (envelopeNs == "http://schemas.xmlsoap.org/soap/envelope/")
			{
				soapServerProtocolHelper = new Soap11ServerProtocolHelper(protocol, envelopeNs);
			}
			else if (envelopeNs == "http://www.w3.org/2003/05/soap-envelope")
			{
				soapServerProtocolHelper = new Soap12ServerProtocolHelper(protocol, envelopeNs);
			}
			else
			{
				soapServerProtocolHelper = new Soap11ServerProtocolHelper(protocol, envelopeNs);
			}
			return soapServerProtocolHelper;
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x00043BB4 File Offset: 0x00041DB4
		internal HttpStatusCode SetResponseErrorCode(HttpResponse response, SoapException soapException)
		{
			if (soapException.SubCode != null && soapException.SubCode.Code == Soap12FaultCodes.UnsupportedMediaTypeFaultCode)
			{
				response.StatusCode = 415;
				soapException.ClearSubCode();
			}
			else if (SoapException.IsClientFaultCode(soapException.Code))
			{
				global::System.Web.Services.Protocols.ServerProtocol.SetHttpResponseStatusCode(response, 500);
				for (Exception ex = soapException; ex != null; ex = ex.InnerException)
				{
					if (ex is XmlException)
					{
						response.StatusCode = 400;
					}
				}
			}
			else
			{
				global::System.Web.Services.Protocols.ServerProtocol.SetHttpResponseStatusCode(response, 500);
			}
			response.StatusDescription = HttpWorkerRequest.GetStatusDescription(response.StatusCode);
			return (HttpStatusCode)response.StatusCode;
		}

		// Token: 0x060009B7 RID: 2487
		internal abstract void WriteFault(XmlWriter writer, SoapException soapException, HttpStatusCode statusCode);

		// Token: 0x060009B8 RID: 2488
		internal abstract SoapServerMethod RouteRequest();

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x060009B9 RID: 2489
		internal abstract SoapProtocolVersion Version { get; }

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x060009BA RID: 2490
		internal abstract WebServiceProtocols Protocol { get; }

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x060009BB RID: 2491
		internal abstract string EnvelopeNs { get; }

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x060009BC RID: 2492
		internal abstract string EncodingNs { get; }

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x060009BD RID: 2493
		internal abstract string HttpContentType { get; }

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x060009BE RID: 2494 RVA: 0x00043C50 File Offset: 0x00041E50
		internal string RequestNamespace
		{
			get
			{
				return this.requestNamespace;
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x060009BF RID: 2495 RVA: 0x00043C58 File Offset: 0x00041E58
		protected SoapServerProtocol ServerProtocol
		{
			get
			{
				return this.protocol;
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x060009C0 RID: 2496 RVA: 0x00043C60 File Offset: 0x00041E60
		protected SoapServerType ServerType
		{
			get
			{
				return (SoapServerType)this.protocol.ServerType;
			}
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x00043C74 File Offset: 0x00041E74
		protected XmlQualifiedName GetRequestElement()
		{
			SoapServerMessage message = this.ServerProtocol.Message;
			long position = message.Stream.Position;
			XmlReader xmlReader = this.protocol.GetXmlReader();
			xmlReader.MoveToContent();
			this.requestNamespace = xmlReader.NamespaceURI;
			if (!xmlReader.IsStartElement("Envelope", this.requestNamespace))
			{
				throw new InvalidOperationException(Res.GetString("WebMissingEnvelopeElement"));
			}
			if (xmlReader.IsEmptyElement)
			{
				throw new InvalidOperationException(Res.GetString("WebMissingBodyElement"));
			}
			xmlReader.ReadStartElement("Envelope", this.requestNamespace);
			xmlReader.MoveToContent();
			while (!xmlReader.EOF && !xmlReader.IsStartElement("Body", this.requestNamespace))
			{
				xmlReader.Skip();
			}
			if (xmlReader.EOF)
			{
				throw new InvalidOperationException(Res.GetString("WebMissingBodyElement"));
			}
			XmlQualifiedName xmlQualifiedName;
			if (xmlReader.IsEmptyElement)
			{
				xmlQualifiedName = XmlQualifiedName.Empty;
			}
			else
			{
				xmlReader.ReadStartElement("Body", this.requestNamespace);
				xmlReader.MoveToContent();
				xmlQualifiedName = new XmlQualifiedName(xmlReader.LocalName, xmlReader.NamespaceURI);
			}
			message.Stream.Position = position;
			return xmlQualifiedName;
		}

		// Token: 0x040005E5 RID: 1509
		private SoapServerProtocol protocol;

		// Token: 0x040005E6 RID: 1510
		private string requestNamespace;
	}
}
