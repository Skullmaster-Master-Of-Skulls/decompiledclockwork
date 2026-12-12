using System;
using System.Net;
using System.Web;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.Web.Services3.Addressing;
using Microsoft.Web.Services3.Mime;

namespace Microsoft.Web.Services3
{
	// Token: 0x0200004B RID: 75
	public sealed class SoapHelper
	{
		// Token: 0x060002BC RID: 700 RVA: 0x0000AF2D File Offset: 0x00009F2D
		private SoapHelper()
		{
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060002BD RID: 701 RVA: 0x0000AF35 File Offset: 0x00009F35
		public static Soap DefaultSoap
		{
			get
			{
				return SoapHelper._soap11;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060002BE RID: 702 RVA: 0x0000AF3C File Offset: 0x00009F3C
		public static Soap11 Soap11
		{
			get
			{
				return SoapHelper._soap11;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060002BF RID: 703 RVA: 0x0000AF43 File Offset: 0x00009F43
		public static Soap12 Soap12
		{
			get
			{
				return SoapHelper._soap12;
			}
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000AF4C File Offset: 0x00009F4C
		public static string GetActorAttribute(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			SoapEnvelope soapEnvelope = element.OwnerDocument as SoapEnvelope;
			string text = string.Empty;
			if (soapEnvelope != null)
			{
				text = soapEnvelope.CurrentSoap.GetActorAttribute(element);
			}
			else
			{
				Soap soap = SoapHelper.GetSoap(element);
				if (soap != null)
				{
					soap.GetActorAttribute(element);
				}
			}
			return text;
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0000AFA0 File Offset: 0x00009FA0
		public static string GetAction(AddressingHeaders addressing)
		{
			if (addressing == null)
			{
				throw new ArgumentNullException("addressing");
			}
			if (addressing.Action.Value.StartsWith("\"", StringComparison.Ordinal))
			{
				return StringHelper.EscapeString(addressing.Action.Value);
			}
			return StringHelper.EscapeString("\"" + addressing.Action.Value + "\"");
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0000B004 File Offset: 0x0000A004
		public static string GetAction(SoapMessage message)
		{
			if (message == null)
			{
				throw new ArgumentNullException("message");
			}
			string text;
			if (message.SoapVersion == SoapProtocolVersion.Soap12)
			{
				text = ContentType.GetAction(message.ContentType);
			}
			else
			{
				text = message.Action;
				if (text != null && text.StartsWith("\"", StringComparison.Ordinal))
				{
					text = text.Substring(1, text.Length - 2);
				}
			}
			return text;
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0000B064 File Offset: 0x0000A064
		public static string GetAction(HttpContext httpContext)
		{
			if (httpContext == null)
			{
				throw new ArgumentNullException("httpContext");
			}
			string text = httpContext.Request.Headers["SOAPAction"];
			if (text != null)
			{
				if (text.StartsWith("\"", StringComparison.Ordinal))
				{
					return text.Substring(1, text.Length - 2);
				}
				return text;
			}
			else
			{
				text = new ContentTypeParser(httpContext.Request.ContentType).Parameters["action"];
				if (text != null)
				{
					return text;
				}
				return null;
			}
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0000B0E0 File Offset: 0x0000A0E0
		public static string GetActorNext(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			if (document is SoapEnvelope)
			{
				return ((SoapEnvelope)document).CurrentSoap.ActorNext;
			}
			Soap soap = SoapHelper.GetSoap(document);
			if (soap == null)
			{
				return string.Empty;
			}
			return soap.ActorNext;
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0000B12A File Offset: 0x0000A12A
		public static string GetContentType(SoapProtocolVersion soapVersion)
		{
			if (soapVersion == SoapProtocolVersion.Soap12)
			{
				return SoapHelper._soap12.ContentType;
			}
			return SoapHelper._soap11.ContentType;
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0000B148 File Offset: 0x0000A148
		public static bool GetMustUnderstand(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			SoapEnvelope soapEnvelope = element.OwnerDocument as SoapEnvelope;
			bool flag = false;
			if (soapEnvelope != null)
			{
				flag = soapEnvelope.CurrentSoap.GetMustUnderstand(element);
			}
			else
			{
				Soap soap = SoapHelper.GetSoap(element);
				if (soap != null)
				{
					flag = soap.GetMustUnderstand(element);
				}
			}
			return flag;
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0000B196 File Offset: 0x0000A196
		public static string GetEncodedStringFromBoolean(bool value)
		{
			if (!value)
			{
				return "false";
			}
			return "true";
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0000B1A8 File Offset: 0x0000A1A8
		public static bool GetBooleanFromEncodedString(string value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("encodedString");
			}
			if (value == "0" || value == "false")
			{
				return false;
			}
			if (value == "1" || value == "true")
			{
				return true;
			}
			throw new ArgumentException(SR.GetString("WSE2113"));
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0000B20C File Offset: 0x0000A20C
		public static bool GetRelay(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			SoapEnvelope soapEnvelope = element.OwnerDocument as SoapEnvelope;
			Soap soap;
			if (soapEnvelope != null)
			{
				soap = soapEnvelope.CurrentSoap;
			}
			else
			{
				soap = SoapHelper.GetSoap(element);
			}
			return soap is Soap12 && SoapHelper.Soap12.GetRelay(element);
		}

		// Token: 0x060002CA RID: 714 RVA: 0x0000B25D File Offset: 0x0000A25D
		public static Soap GetSoap(string namespaceURI)
		{
			if (namespaceURI == SoapHelper.Soap11.NamespaceURI)
			{
				return SoapHelper._soap11;
			}
			if (namespaceURI == SoapHelper.Soap12.NamespaceURI)
			{
				return SoapHelper._soap12;
			}
			return null;
		}

		// Token: 0x060002CB RID: 715 RVA: 0x0000B290 File Offset: 0x0000A290
		private static Soap GetSoap(XmlElement element)
		{
			if (element.OwnerDocument != null)
			{
				return SoapHelper.GetSoap(element.OwnerDocument);
			}
			return null;
		}

		// Token: 0x060002CC RID: 716 RVA: 0x0000B2A7 File Offset: 0x0000A2A7
		private static Soap GetSoap(XmlDocument document)
		{
			if (document.DocumentElement != null && document.DocumentElement.NamespaceURI != null && document.DocumentElement.NamespaceURI.Length > 0)
			{
				return SoapHelper.GetSoap(document.DocumentElement.NamespaceURI);
			}
			return null;
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0000B2E3 File Offset: 0x0000A2E3
		public static bool IsSoapNamespace(string namespaceUri)
		{
			return namespaceUri == SoapHelper._soap11.NamespaceURI || namespaceUri == SoapHelper._soap12.NamespaceURI;
		}

		// Token: 0x060002CE RID: 718 RVA: 0x0000B309 File Offset: 0x0000A309
		public static bool IsSoapContentType(string contentType)
		{
			return SoapHelper.IsSoap11ContentType(contentType) || SoapHelper.IsSoap12ContentType(contentType);
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0000B31B File Offset: 0x0000A31B
		public static bool IsSoap11ContentType(string contentType)
		{
			return ContentType.MatchesBase(contentType, SoapHelper._soap11.ContentType);
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0000B32D File Offset: 0x0000A32D
		public static bool IsSoap12ContentType(string contentType)
		{
			return ContentType.MatchesBase(contentType, SoapHelper._soap12.ContentType);
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0000B33F File Offset: 0x0000A33F
		public static bool IsActorNext(Uri actor)
		{
			return SoapHelper._soap11.IsActorNext(actor) || SoapHelper._soap12.IsActorNext(actor);
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0000B35C File Offset: 0x0000A35C
		public static bool IsActorNext(XmlElement element, Uri actor)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			SoapEnvelope soapEnvelope = element.OwnerDocument as SoapEnvelope;
			if (soapEnvelope != null)
			{
				return soapEnvelope.CurrentSoap.IsActorNext(actor);
			}
			Soap soap = SoapHelper.GetSoap(element);
			return soap != null && soap.IsActorNext(actor);
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0000B3A6 File Offset: 0x0000A3A6
		public static bool IsBodyElement(XmlNode element)
		{
			return element != null && element is XmlElement && (SoapHelper._soap11.IsBodyElement(element as XmlElement) || SoapHelper._soap12.IsBodyElement(element as XmlElement)) && SoapHelper.IsEnvelopeElement(element.ParentNode);
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0000B3E4 File Offset: 0x0000A3E4
		public static bool IsEnvelopeElement(XmlNode element)
		{
			return element != null && element is XmlElement && (SoapHelper._soap11.IsEnvelopeElement(element as XmlElement) || SoapHelper._soap12.IsEnvelopeElement(element as XmlElement)) && element == element.OwnerDocument.DocumentElement;
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x0000B430 File Offset: 0x0000A430
		public static bool IsHeaderElement(XmlNode element)
		{
			return element != null && element is XmlElement && (SoapHelper._soap11.IsHeaderElement(element as XmlElement) || SoapHelper._soap12.IsHeaderElement(element as XmlElement)) && SoapHelper.IsEnvelopeElement(element.ParentNode);
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x0000B46E File Offset: 0x0000A46E
		public static bool IsFaultElement(XmlElement element)
		{
			return SoapHelper._soap11.IsFaultElement(element) || SoapHelper._soap12.IsFaultElement(element);
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x0000B48A File Offset: 0x0000A48A
		public static bool IsMustUnderstandAttribute(XmlAttribute attribute)
		{
			return SoapHelper._soap11.IsMustUnderstandAttribute(attribute) || SoapHelper._soap12.IsMustUnderstandAttribute(attribute);
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0000B4A6 File Offset: 0x0000A4A6
		public static bool Matches(SoapProtocolVersion soapVersion1, SoapProtocolVersion soapVersion2)
		{
			if (soapVersion1 == SoapProtocolVersion.Default)
			{
				return soapVersion2 != SoapProtocolVersion.Soap12;
			}
			if (soapVersion2 == SoapProtocolVersion.Default)
			{
				return soapVersion1 != SoapProtocolVersion.Soap12;
			}
			return soapVersion1 == soapVersion2;
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0000B4C4 File Offset: 0x0000A4C4
		public static void SetAction(WebRequest request, SoapEnvelope message)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			if (message == null)
			{
				throw new ArgumentNullException("message");
			}
			string action = SoapHelper.GetAction(message.Context.Addressing);
			if (message.SoapVersion == SoapProtocolVersion.Soap11 || message.SoapVersion == SoapProtocolVersion.Default)
			{
				request.Headers["SOAPAction"] = action;
				return;
			}
			request.ContentType = ContentType.Compose(request.ContentType, null, action);
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0000B534 File Offset: 0x0000A534
		public static void SetActorAttribute(XmlDocument document, XmlElement element, string actor)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (document is SoapEnvelope)
			{
				SoapEnvelope soapEnvelope = document as SoapEnvelope;
				soapEnvelope.CurrentSoap.SetActorAttribute(document, element, actor);
				return;
			}
			Soap soap = SoapHelper.GetSoap(document);
			if (soap != null)
			{
				soap.SetActorAttribute(document, element, actor);
			}
		}

		// Token: 0x060002DB RID: 731 RVA: 0x0000B580 File Offset: 0x0000A580
		public static void SetMustUnderstand(XmlDocument document, XmlElement element, bool mustUnderstand)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (document is SoapEnvelope)
			{
				SoapEnvelope soapEnvelope = document as SoapEnvelope;
				soapEnvelope.CurrentSoap.SetMustUnderstand(document, element, mustUnderstand);
				return;
			}
			Soap soap = SoapHelper.GetSoap(document);
			if (soap != null)
			{
				soap.SetMustUnderstand(document, element, mustUnderstand);
			}
		}

		// Token: 0x060002DC RID: 732 RVA: 0x0000B5CC File Offset: 0x0000A5CC
		public static void SetRelay(XmlDocument document, XmlElement element, bool relay)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			Soap soap;
			if (document is SoapEnvelope)
			{
				SoapEnvelope soapEnvelope = document as SoapEnvelope;
				soap = soapEnvelope.CurrentSoap;
			}
			else
			{
				soap = SoapHelper.GetSoap(document);
			}
			if (soap is Soap12)
			{
				SoapHelper.Soap12.SetRelay(document, element, relay);
			}
		}

		// Token: 0x060002DD RID: 733 RVA: 0x0000B620 File Offset: 0x0000A620
		internal static string TryGetIdFromElement(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			string namespaceURI;
			string text;
			if ((namespaceURI = element.NamespaceURI) != null && (namespaceURI == "http://www.w3.org/2000/09/xmldsig#" || namespaceURI == "http://www.w3.org/2001/04/xmlenc#"))
			{
				text = element.GetAttribute("Id");
			}
			else
			{
				text = element.GetAttribute("Id", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd");
			}
			return text;
		}

		// Token: 0x040003CA RID: 970
		private static Soap11 _soap11 = new Soap11();

		// Token: 0x040003CB RID: 971
		private static Soap12 _soap12 = new Soap12();
	}
}
