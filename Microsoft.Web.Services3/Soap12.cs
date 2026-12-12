using System;
using System.Collections;
using System.Reflection;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.Web.Services3.Diagnostics;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000042 RID: 66
	public sealed class Soap12 : Soap
	{
		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000213 RID: 531 RVA: 0x00008A43 File Offset: 0x00007A43
		public override string NamespaceURI
		{
			get
			{
				return "http://www.w3.org/2003/05/soap-envelope";
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000214 RID: 532 RVA: 0x00008A4A File Offset: 0x00007A4A
		public string RpcNamespaceURI
		{
			get
			{
				return "http://www.w3.org/2003/05/soap-envelope";
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000215 RID: 533 RVA: 0x00008A51 File Offset: 0x00007A51
		public override string EncodingStyle
		{
			get
			{
				return "http://www.w3.org/2003/05/soap-encoding";
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000216 RID: 534 RVA: 0x00008A58 File Offset: 0x00007A58
		public override string Prefix
		{
			get
			{
				return "env";
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000217 RID: 535 RVA: 0x00008A5F File Offset: 0x00007A5F
		public override string ActorNext
		{
			get
			{
				return "http://www.w3.org/2003/05/soap-envelope/role/next";
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000218 RID: 536 RVA: 0x00008A66 File Offset: 0x00007A66
		public override Uri ActorNextUri
		{
			get
			{
				return Soap12._actorNextURI;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000219 RID: 537 RVA: 0x00008A6D File Offset: 0x00007A6D
		public override string ContentType
		{
			get
			{
				return "application/soap+xml";
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600021A RID: 538 RVA: 0x00008A74 File Offset: 0x00007A74
		public override XmlQualifiedName[] ExcludedAttributesList
		{
			get
			{
				return Soap12._excludedAttributes;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600021B RID: 539 RVA: 0x00008A7B File Offset: 0x00007A7B
		public override string AttributeNameActor
		{
			get
			{
				return "role";
			}
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00008A84 File Offset: 0x00007A84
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
			SoapFaultSubCode soapFaultSubCode = null;
			string text3 = string.Empty;
			string text4 = string.Empty;
			foreach (object obj in element.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlElement xmlElement2 = xmlNode as XmlElement;
				if (xmlElement2 != null && xmlElement2.NamespaceURI == this.NamespaceURI)
				{
					if (xmlElement2.LocalName == "Code")
					{
						using (IEnumerator enumerator2 = xmlElement2.ChildNodes.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								object obj2 = enumerator2.Current;
								XmlNode xmlNode2 = (XmlNode)obj2;
								XmlElement xmlElement3 = xmlNode2 as XmlElement;
								if (xmlElement3 != null && xmlElement3.NamespaceURI == this.NamespaceURI)
								{
									if (xmlElement3.LocalName == "Value")
									{
										qualifiedName = QualifiedName.FromXmlElement(xmlElement3);
									}
									else if (xmlElement3.LocalName == "Subcode")
									{
										foreach (object obj3 in xmlElement3)
										{
											XmlNode xmlNode3 = (XmlNode)obj3;
											XmlElement xmlElement4 = xmlNode3 as XmlElement;
											if (xmlElement4 != null && xmlElement4.NamespaceURI == this.NamespaceURI && xmlElement4.LocalName == "Value")
											{
												soapFaultSubCode = new SoapFaultSubCode(QualifiedName.FromXmlElement(xmlElement4));
											}
										}
									}
								}
							}
							continue;
						}
					}
					if (xmlElement2.LocalName == "Reason")
					{
						using (IEnumerator enumerator4 = xmlElement2.ChildNodes.GetEnumerator())
						{
							while (enumerator4.MoveNext())
							{
								object obj4 = enumerator4.Current;
								XmlNode xmlNode4 = (XmlNode)obj4;
								XmlElement xmlElement5 = xmlNode4 as XmlElement;
								if (xmlElement5 != null && xmlElement5.NamespaceURI == this.NamespaceURI && xmlElement5.LocalName == "Text")
								{
									text3 = xmlElement5.GetAttribute("lang", "http://www.w3.org/XML/1998/namespace");
									text2 = Utility.GetNodeText(xmlElement5, true);
								}
							}
							continue;
						}
					}
					if (xmlElement2.LocalName == "Node")
					{
						text = Utility.GetNodeText(xmlElement2, true);
					}
					else if (xmlElement2.LocalName == "Role")
					{
						text4 = Utility.GetNodeText(xmlElement2, true);
					}
					else if (xmlElement2.LocalName == "Detail")
					{
						xmlElement = xmlElement2;
					}
				}
			}
			if (qualifiedName == null || text2.Length == 0)
			{
				throw new SoapFormatException(SR.GetString("WSE2109"));
			}
			return new SoapException(text2, qualifiedName, text, text4, text3, xmlElement, soapFaultSubCode, null);
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00008E44 File Offset: 0x00007E44
		protected override string GetEncodedStringFromBoolean(bool value)
		{
			if (!value)
			{
				return "false";
			}
			return "true";
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00008E54 File Offset: 0x00007E54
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
			if (ex is XmlException)
			{
				ex = new SoapHeaderException("The message is not a valid XML message", Soap12FaultCodes.SenderFaultCode, ex);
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
					ex = new SoapHeaderException("Server unavailable, please try later", Soap12FaultCodes.ReceiverFaultCode, ex);
				}
			}
			else if (ex is SoapHeaderException && ((SoapHeaderException)ex).Code == SoapException.ServerFaultCode)
			{
				EventLog.WriteLog(ex);
			}
			SoapException ex2 = ex as SoapException;
			XmlElement xmlElement = document.CreateElement(this.Prefix, "Fault", this.NamespaceURI);
			if (ex2.Code != null)
			{
				XmlQualifiedName xmlQualifiedName = ex2.Code;
				SoapFaultSubCode soapFaultSubCode = ex2.SubCode;
				XmlQualifiedName xmlQualifiedName2 = this.ConvertToSoap12Code(xmlQualifiedName);
				if (xmlQualifiedName2 == null)
				{
					soapFaultSubCode = new SoapFaultSubCode(xmlQualifiedName, soapFaultSubCode);
					xmlQualifiedName = Soap12FaultCodes.SenderFaultCode;
				}
				else
				{
					xmlQualifiedName = xmlQualifiedName2;
				}
				XmlElement xmlElement2 = document.CreateElement(this.Prefix, "Code", this.NamespaceURI);
				xmlElement.AppendChild(xmlElement2);
				XmlElement xmlElement3 = document.CreateElement(this.Prefix, "Value", this.NamespaceURI);
				xmlElement2.AppendChild(xmlElement3);
				new QualifiedName(xmlQualifiedName).GetInnerXml(document, xmlElement3);
				if (soapFaultSubCode != null)
				{
					xmlElement2.AppendChild(this.GetSubCodeElement(document, soapFaultSubCode));
				}
			}
			if (ex2.Message != null && ex2.Message.Length > 0)
			{
				XmlElement xmlElement4 = document.CreateElement(this.Prefix, "Reason", this.NamespaceURI);
				XmlElement xmlElement5 = document.CreateElement(this.Prefix, "Text", this.NamespaceURI);
				string text = document.GetPrefixOfNamespace("http://www.w3.org/XML/1998/namespace");
				if (text == null || text.Length == 0)
				{
					text = "xml";
				}
				XmlAttribute xmlAttribute = document.CreateAttribute(text, "lang", "http://www.w3.org/XML/1998/namespace");
				if (ex2.Lang != null && ex2.Lang.Length > 0)
				{
					xmlAttribute.InnerText = ex2.Lang;
				}
				else
				{
					xmlAttribute.InnerText = "en";
				}
				xmlElement5.Attributes.Append(xmlAttribute);
				xmlElement5.InnerText = Utility.GetFaultString(ex2);
				xmlElement4.AppendChild(xmlElement5);
				xmlElement.AppendChild(xmlElement4);
			}
			string text2 = ex2.Actor;
			if (text2 == null || text2.Length == 0)
			{
				text2 = actor;
			}
			if (text2 != null && text2.Length > 0)
			{
				XmlElement xmlElement6 = document.CreateElement(this.Prefix, "Node", this.NamespaceURI);
				xmlElement6.InnerText = text2;
				xmlElement.AppendChild(xmlElement6);
			}
			if (ex2.Role != null && ex2.Role.Length > 0)
			{
				XmlElement xmlElement7 = document.CreateElement(this.Prefix, "Role", this.NamespaceURI);
				xmlElement7.InnerText = ex2.Role;
				xmlElement.AppendChild(xmlElement7);
			}
			if (ex2.Detail != null)
			{
				xmlElement.AppendChild(document.ImportNode(ex2.Detail, true));
			}
			return xmlElement;
		}

		// Token: 0x0600021F RID: 543 RVA: 0x00009164 File Offset: 0x00008164
		private XmlElement GetSubCodeElement(XmlDocument document, SoapFaultSubCode subCode)
		{
			XmlElement xmlElement = document.CreateElement(this.Prefix, "Subcode", this.NamespaceURI);
			XmlElement xmlElement2 = document.CreateElement(this.Prefix, "Value", this.NamespaceURI);
			new QualifiedName(subCode.Code).GetInnerXml(document, xmlElement2);
			xmlElement.AppendChild(xmlElement2);
			if (subCode.SubCode != null)
			{
				xmlElement.AppendChild(this.GetSubCodeElement(document, subCode.SubCode));
			}
			return xmlElement;
		}

		// Token: 0x06000220 RID: 544 RVA: 0x000091D8 File Offset: 0x000081D8
		public bool GetRelay(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			string attribute = element.GetAttribute("relay", this.NamespaceURI);
			return attribute != null && attribute.Length > 0 && SoapHelper.GetBooleanFromEncodedString(attribute);
		}

		// Token: 0x06000221 RID: 545 RVA: 0x0000921C File Offset: 0x0000821C
		private XmlQualifiedName ConvertToSoap12Code(XmlQualifiedName faultCode)
		{
			if (Utility.CompareXmlQualifiedName(faultCode, Soap12FaultCodes.SenderFaultCode) || Utility.CompareXmlQualifiedName(faultCode, Soap12FaultCodes.ReceiverFaultCode) || Utility.CompareXmlQualifiedName(faultCode, Soap12FaultCodes.VersionMismatchFaultCode) || Utility.CompareXmlQualifiedName(faultCode, Soap12FaultCodes.MustUnderstandFaultCode) || Utility.CompareXmlQualifiedName(faultCode, Soap12FaultCodes.DataEncodingUnknownFaultCode))
			{
				return faultCode;
			}
			if (Utility.CompareXmlQualifiedName(faultCode, SoapException.ClientFaultCode))
			{
				return Soap12FaultCodes.SenderFaultCode;
			}
			if (Utility.CompareXmlQualifiedName(faultCode, SoapException.ServerFaultCode))
			{
				return Soap12FaultCodes.ReceiverFaultCode;
			}
			if (Utility.CompareXmlQualifiedName(faultCode, SoapException.MustUnderstandFaultCode))
			{
				return Soap12FaultCodes.MustUnderstandFaultCode;
			}
			if (Utility.CompareXmlQualifiedName(faultCode, SoapException.VersionMismatchFaultCode))
			{
				return Soap12FaultCodes.VersionMismatchFaultCode;
			}
			return null;
		}

		// Token: 0x06000222 RID: 546 RVA: 0x000092BC File Offset: 0x000082BC
		public void SetRelay(XmlDocument document, XmlElement element, bool relay)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			XmlAttribute xmlAttribute = document.CreateAttribute(this.Prefix, "relay", this.NamespaceURI);
			xmlAttribute.InnerText = this.GetEncodedStringFromBoolean(relay);
			element.Attributes.Append(xmlAttribute);
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000223 RID: 547 RVA: 0x00009317 File Offset: 0x00008317
		public override SoapProtocolVersion SoapVersion
		{
			get
			{
				return SoapProtocolVersion.Soap12;
			}
		}

		// Token: 0x04000392 RID: 914
		private const string _prefix = "env";

		// Token: 0x04000393 RID: 915
		private const string _actorNext = "http://www.w3.org/2003/05/soap-envelope/role/next";

		// Token: 0x04000394 RID: 916
		private const string _namespaceURI = "http://www.w3.org/2003/05/soap-envelope";

		// Token: 0x04000395 RID: 917
		private const string _rpcNamespaceURI = "http://www.w3.org/2003/05/soap-envelope";

		// Token: 0x04000396 RID: 918
		private const string _encodingStyle = "http://www.w3.org/2003/05/soap-encoding";

		// Token: 0x04000397 RID: 919
		private const string _mediaType = "application/soap+xml";

		// Token: 0x04000398 RID: 920
		private const string _langAttributeNamespace = "http://www.w3.org/XML/1998/namespace";

		// Token: 0x04000399 RID: 921
		private const string _xml = "xml";

		// Token: 0x0400039A RID: 922
		private const string _en = "en";

		// Token: 0x0400039B RID: 923
		private static XmlQualifiedName[] _excludedAttributes = new XmlQualifiedName[]
		{
			new XmlQualifiedName("Id", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd"),
			new XmlQualifiedName("role", "http://www.w3.org/2003/05/soap-envelope"),
			new XmlQualifiedName("mustUnderstand", "http://www.w3.org/2003/05/soap-envelope")
		};

		// Token: 0x0400039C RID: 924
		private static readonly Uri _actorNextURI = new Uri("http://www.w3.org/2003/05/soap-envelope/role/next");
	}
}
