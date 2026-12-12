using System;
using System.Reflection;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.Web.Services3.Diagnostics;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3
{
	// Token: 0x0200003F RID: 63
	public sealed class Soap11 : Soap
	{
		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000203 RID: 515 RVA: 0x00008673 File Offset: 0x00007673
		public override string NamespaceURI
		{
			get
			{
				return "http://schemas.xmlsoap.org/soap/envelope/";
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000204 RID: 516 RVA: 0x0000867A File Offset: 0x0000767A
		public override string EncodingStyle
		{
			get
			{
				return "http://schemas.xmlsoap.org/soap/encoding/";
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000205 RID: 517 RVA: 0x00008681 File Offset: 0x00007681
		public override string Prefix
		{
			get
			{
				return "soap";
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000206 RID: 518 RVA: 0x00008688 File Offset: 0x00007688
		public override string ActorNext
		{
			get
			{
				return "http://schemas.xmlsoap.org/soap/actor/next";
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000207 RID: 519 RVA: 0x0000868F File Offset: 0x0000768F
		public override Uri ActorNextUri
		{
			get
			{
				return Soap11._actorNextURI;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000208 RID: 520 RVA: 0x00008696 File Offset: 0x00007696
		public override string ContentType
		{
			get
			{
				return "text/xml";
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000209 RID: 521 RVA: 0x0000869D File Offset: 0x0000769D
		public override string AttributeNameActor
		{
			get
			{
				return "actor";
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600020A RID: 522 RVA: 0x000086A4 File Offset: 0x000076A4
		public override XmlQualifiedName[] ExcludedAttributesList
		{
			get
			{
				return Soap11._excludedAttributes;
			}
		}

		// Token: 0x0600020B RID: 523 RVA: 0x000086AC File Offset: 0x000076AC
		public override Exception FromFaultXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "Fault" || element.NamespaceURI != this.NamespaceURI)
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "Fault", element.LocalName, element.NamespaceURI }));
			}
			string text = string.Empty;
			QualifiedName qualifiedName = null;
			XmlElement xmlElement = null;
			string text2 = string.Empty;
			foreach (object obj in element.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlElement xmlElement2 = xmlNode as XmlElement;
				if (xmlElement2 != null)
				{
					if (xmlElement2.LocalName == "faultactor")
					{
						text = Utility.GetNodeText(xmlElement2, true);
					}
					else if (xmlElement2.LocalName == "faultcode")
					{
						qualifiedName = QualifiedName.FromXmlElement(xmlElement2);
					}
					else if (xmlElement2.LocalName == "detail")
					{
						xmlElement = xmlElement2;
					}
					else if (xmlElement2.LocalName == "faultstring")
					{
						text2 = Utility.GetNodeText(xmlElement2, true);
					}
				}
			}
			if (xmlElement != null)
			{
				return new SoapException(text2, qualifiedName, text, xmlElement);
			}
			return new SoapHeaderException(text2, qualifiedName, text);
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00008818 File Offset: 0x00007818
		protected override string GetEncodedStringFromBoolean(bool value)
		{
			if (!value)
			{
				return "0";
			}
			return "1";
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00008828 File Offset: 0x00007828
		public override XmlElement GetFaultXml(XmlDocument document, Exception ex, string actor)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			if (ex == null)
			{
				throw new ArgumentNullException("ex");
			}
			XmlElement xmlElement = document.CreateElement(this.Prefix, "Fault", this.NamespaceURI);
			if (ex is XmlException)
			{
				ex = new SoapHeaderException("The message is not a valid XML message", SoapException.ClientFaultCode, ex);
			}
			else if (!(ex is SoapException))
			{
				if (ex is TargetInvocationException && ex.InnerException is SoapException)
				{
					ex = ex.InnerException;
				}
				else
				{
					EventLog.WriteError(ex.ToString());
					ex = new SoapHeaderException("Server unavailable, please try later", SoapException.ServerFaultCode, ex);
				}
			}
			else if (ex is SoapHeaderException && ((SoapHeaderException)ex).Code == SoapException.ServerFaultCode)
			{
				EventLog.WriteLog(ex);
			}
			SoapException ex2 = ex as SoapException;
			if (ex2.Code != null)
			{
				XmlElement xmlElement2 = document.CreateElement("faultcode");
				xmlElement.AppendChild(xmlElement2);
				new QualifiedName(ex2.Code).GetInnerXml(document, xmlElement2);
			}
			if (ex2.Message != null)
			{
				XmlElement xmlElement2 = document.CreateElement("faultstring");
				xmlElement2.InnerText = Utility.GetFaultString(ex2);
				xmlElement.AppendChild(xmlElement2);
			}
			string text = ex2.Actor;
			if (text == null || text.Length == 0)
			{
				text = actor;
			}
			if (text != null && text.Length != 0)
			{
				XmlElement xmlElement2 = document.CreateElement("faultactor");
				xmlElement2.InnerText = text;
				xmlElement.AppendChild(xmlElement2);
			}
			if (!(ex2 is SoapHeaderException))
			{
				if (ex2.Detail == null)
				{
					xmlElement.AppendChild(document.CreateElement("detail"));
				}
				else
				{
					xmlElement.AppendChild(document.ImportNode(ex2.Detail, true));
				}
			}
			return xmlElement;
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600020E RID: 526 RVA: 0x000089C6 File Offset: 0x000079C6
		public override SoapProtocolVersion SoapVersion
		{
			get
			{
				return SoapProtocolVersion.Soap11;
			}
		}

		// Token: 0x04000380 RID: 896
		private const string _prefix = "soap";

		// Token: 0x04000381 RID: 897
		private const string _actorNext = "http://schemas.xmlsoap.org/soap/actor/next";

		// Token: 0x04000382 RID: 898
		private const string _namespaceURI = "http://schemas.xmlsoap.org/soap/envelope/";

		// Token: 0x04000383 RID: 899
		private const string _encodingStyle = "http://schemas.xmlsoap.org/soap/encoding/";

		// Token: 0x04000384 RID: 900
		private const string _contentType = "text/xml";

		// Token: 0x04000385 RID: 901
		private static XmlQualifiedName[] _excludedAttributes = new XmlQualifiedName[]
		{
			new XmlQualifiedName("Id", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd"),
			new XmlQualifiedName("actor", "http://schemas.xmlsoap.org/soap/envelope/"),
			new XmlQualifiedName("mustUnderstand", "http://schemas.xmlsoap.org/soap/envelope/")
		};

		// Token: 0x04000386 RID: 902
		private static readonly Uri _actorNextURI = new Uri("http://schemas.xmlsoap.org/soap/actor/next");
	}
}
