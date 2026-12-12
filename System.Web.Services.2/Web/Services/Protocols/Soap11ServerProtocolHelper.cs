using System;
using System.Net;
using System.Threading;
using System.Web.Services.Configuration;
using System.Web.Services.Description;
using System.Web.Services.Diagnostics;
using System.Xml;

namespace System.Web.Services.Protocols
{
	// Token: 0x020000F8 RID: 248
	internal class Soap11ServerProtocolHelper : SoapServerProtocolHelper
	{
		// Token: 0x06000856 RID: 2134 RVA: 0x0003CAB1 File Offset: 0x0003ACB1
		internal Soap11ServerProtocolHelper(SoapServerProtocol protocol)
			: base(protocol)
		{
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x0003CABA File Offset: 0x0003ACBA
		internal Soap11ServerProtocolHelper(SoapServerProtocol protocol, string requestNamespace)
			: base(protocol, requestNamespace)
		{
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000858 RID: 2136 RVA: 0x0002DE54 File Offset: 0x0002C054
		internal override SoapProtocolVersion Version
		{
			get
			{
				return SoapProtocolVersion.Soap11;
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000859 RID: 2137 RVA: 0x0002DE54 File Offset: 0x0002C054
		internal override WebServiceProtocols Protocol
		{
			get
			{
				return WebServiceProtocols.HttpSoap;
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x0600085A RID: 2138 RVA: 0x0003CAC4 File Offset: 0x0003ACC4
		internal override string EnvelopeNs
		{
			get
			{
				return "http://schemas.xmlsoap.org/soap/envelope/";
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x0600085B RID: 2139 RVA: 0x0003CACB File Offset: 0x0003ACCB
		internal override string EncodingNs
		{
			get
			{
				return "http://schemas.xmlsoap.org/soap/encoding/";
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x0600085C RID: 2140 RVA: 0x0003CAD2 File Offset: 0x0003ACD2
		internal override string HttpContentType
		{
			get
			{
				return "text/xml";
			}
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x0003CADC File Offset: 0x0003ACDC
		internal override SoapServerMethod RouteRequest()
		{
			string text = base.ServerProtocol.Request.Headers["SOAPAction"];
			if (text == null)
			{
				throw new SoapException(Res.GetString("UnableToHandleRequestActionRequired0"), new XmlQualifiedName("Client", "http://schemas.xmlsoap.org/soap/envelope/"));
			}
			object obj;
			if (base.ServerType.routingOnSoapAction)
			{
				if (text.StartsWith("\"", StringComparison.Ordinal) && text.EndsWith("\"", StringComparison.Ordinal))
				{
					text = text.Substring(1, text.Length - 2);
				}
				obj = HttpUtility.UrlDecode(text);
			}
			else
			{
				try
				{
					obj = base.GetRequestElement();
				}
				catch (SoapException)
				{
					throw;
				}
				catch (Exception ex)
				{
					if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
					{
						throw;
					}
					throw new SoapException(Res.GetString("TheRootElementForTheRequestCouldNotBeDetermined0"), new XmlQualifiedName("Server", "http://schemas.xmlsoap.org/soap/envelope/"), ex);
				}
			}
			TraceMethod traceMethod = (Tracing.On ? new TraceMethod(this, "RouteRequest", new object[0]) : null);
			if (Tracing.On)
			{
				Tracing.Enter("RouteRequest", traceMethod, new TraceMethod(base.ServerType, "GetMethod", new object[] { obj }), Tracing.Details(base.ServerProtocol.Request));
			}
			SoapServerMethod method = base.ServerType.GetMethod(obj);
			if (Tracing.On)
			{
				Tracing.Exit("RouteRequest", traceMethod);
			}
			if (method != null)
			{
				return method;
			}
			if (base.ServerType.routingOnSoapAction)
			{
				throw new SoapException(Res.GetString("WebHttpHeader", new object[]
				{
					"SOAPAction",
					(string)obj
				}), new XmlQualifiedName("Client", "http://schemas.xmlsoap.org/soap/envelope/"));
			}
			throw new SoapException(Res.GetString("TheRequestElementXmlnsWasNotRecognized2", new object[]
			{
				((XmlQualifiedName)obj).Name,
				((XmlQualifiedName)obj).Namespace
			}), new XmlQualifiedName("Client", "http://schemas.xmlsoap.org/soap/envelope/"));
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x0003CCD4 File Offset: 0x0003AED4
		internal override void WriteFault(XmlWriter writer, SoapException soapException, HttpStatusCode statusCode)
		{
			if (statusCode != HttpStatusCode.InternalServerError)
			{
				return;
			}
			if (soapException == null)
			{
				return;
			}
			SoapServerMessage message = base.ServerProtocol.Message;
			writer.WriteStartDocument();
			writer.WriteStartElement("soap", "Envelope", "http://schemas.xmlsoap.org/soap/envelope/");
			writer.WriteAttributeString("xmlns", "soap", null, "http://schemas.xmlsoap.org/soap/envelope/");
			writer.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
			writer.WriteAttributeString("xmlns", "xsd", null, "http://www.w3.org/2001/XMLSchema");
			if (base.ServerProtocol.ServerMethod != null)
			{
				SoapHeaderHandling.WriteHeaders(writer, base.ServerProtocol.ServerMethod.outHeaderSerializer, message.Headers, base.ServerProtocol.ServerMethod.outHeaderMappings, SoapHeaderDirection.Fault, base.ServerProtocol.ServerMethod.use == SoapBindingUse.Encoded, base.ServerType.serviceNamespace, base.ServerType.serviceDefaultIsEncoded, "http://schemas.xmlsoap.org/soap/envelope/");
			}
			else
			{
				SoapHeaderHandling.WriteUnknownHeaders(writer, message.Headers, "http://schemas.xmlsoap.org/soap/envelope/");
			}
			writer.WriteStartElement("Body", "http://schemas.xmlsoap.org/soap/envelope/");
			writer.WriteStartElement("Fault", "http://schemas.xmlsoap.org/soap/envelope/");
			writer.WriteStartElement("faultcode", "");
			XmlQualifiedName xmlQualifiedName = Soap11ServerProtocolHelper.TranslateFaultCode(soapException.Code);
			if (xmlQualifiedName.Namespace != null && xmlQualifiedName.Namespace.Length > 0 && writer.LookupPrefix(xmlQualifiedName.Namespace) == null)
			{
				writer.WriteAttributeString("xmlns", "q0", null, xmlQualifiedName.Namespace);
			}
			writer.WriteQualifiedName(xmlQualifiedName.Name, xmlQualifiedName.Namespace);
			writer.WriteEndElement();
			writer.WriteStartElement("faultstring", "");
			if (soapException.Lang != null && soapException.Lang.Length != 0)
			{
				writer.WriteAttributeString("xml", "lang", "http://www.w3.org/XML/1998/namespace", soapException.Lang);
			}
			writer.WriteString(base.ServerProtocol.GenerateFaultString(soapException));
			writer.WriteEndElement();
			string actor = soapException.Actor;
			if (actor.Length > 0)
			{
				writer.WriteElementString("faultactor", "", actor);
			}
			if (!(soapException is SoapHeaderException))
			{
				if (soapException.Detail == null)
				{
					writer.WriteStartElement("detail", "");
					writer.WriteEndElement();
				}
				else
				{
					soapException.Detail.WriteTo(writer);
				}
			}
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.Flush();
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x0003CF28 File Offset: 0x0003B128
		private static XmlQualifiedName TranslateFaultCode(XmlQualifiedName code)
		{
			if (code.Namespace == "http://schemas.xmlsoap.org/soap/envelope/")
			{
				return code;
			}
			if (code.Namespace == "http://www.w3.org/2003/05/soap-envelope")
			{
				if (code.Name == "Receiver")
				{
					return SoapException.ServerFaultCode;
				}
				if (code.Name == "Sender")
				{
					return SoapException.ClientFaultCode;
				}
				if (code.Name == "MustUnderstand")
				{
					return SoapException.MustUnderstandFaultCode;
				}
				if (code.Name == "VersionMismatch")
				{
					return SoapException.VersionMismatchFaultCode;
				}
			}
			return code;
		}
	}
}
