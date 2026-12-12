using System;
using System.Security.Cryptography;
using System.Security.Cryptography.Xml;
using System.Xml;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x0200017C RID: 380
	public sealed class KeyInfoHelper
	{
		// Token: 0x06000BED RID: 3053 RVA: 0x00034155 File Offset: 0x00033155
		private KeyInfoHelper()
		{
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x00034160 File Offset: 0x00033160
		public static XmlElement GetXmlKeyInfo(XmlDocument document, KeyInfo keyInfo)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			if (keyInfo == null)
			{
				throw new ArgumentNullException("keyInfo");
			}
			XmlElement xmlElement = document.CreateElement("KeyInfo", "http://www.w3.org/2000/09/xmldsig#");
			if (keyInfo.Id != null)
			{
				xmlElement.SetAttribute("Id", keyInfo.Id);
			}
			foreach (object obj in keyInfo)
			{
				KeyInfoClause keyInfoClause = (KeyInfoClause)obj;
				if (keyInfoClause is SecurityTokenReference)
				{
					XmlElement xmlElement2 = ((SecurityTokenReference)keyInfoClause).GetXml(document);
					xmlElement.AppendChild(xmlElement2);
				}
				else
				{
					XmlElement xmlElement2 = keyInfoClause.GetXml();
					xmlElement.AppendChild(document.ImportNode(xmlElement2, true));
				}
			}
			return xmlElement;
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x00034230 File Offset: 0x00033230
		public static KeyInfo LoadXmlKeyInfo(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			KeyInfo keyInfo = new KeyInfo();
			if (element.HasAttribute("Id"))
			{
				keyInfo.Id = element.GetAttribute("Id");
			}
			for (int i = 0; i < element.ChildNodes.Count; i++)
			{
				XmlElement xmlElement = element.ChildNodes[i] as XmlElement;
				if (xmlElement != null)
				{
					string text = xmlElement.NamespaceURI + " " + xmlElement.LocalName;
					if (text == "http://www.w3.org/2000/09/xmldsig# KeyValue")
					{
						XmlNodeList childNodes = xmlElement.ChildNodes;
						for (int j = 0; j < xmlElement.ChildNodes.Count; j++)
						{
							XmlElement xmlElement2 = xmlElement.ChildNodes[j] as XmlElement;
							if (xmlElement2 != null)
							{
								text = text + "/" + xmlElement2.LocalName;
								break;
							}
						}
					}
					KeyInfoClause keyInfoClause = (KeyInfoClause)CryptoConfig.CreateFromName(text);
					if (keyInfoClause == null)
					{
						if (xmlElement.NamespaceURI == "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd" && xmlElement.LocalName == "SecurityTokenReference")
						{
							keyInfoClause = new SecurityTokenReference(xmlElement);
						}
						else
						{
							keyInfoClause = new KeyInfoNode();
							keyInfoClause.LoadXml(xmlElement);
						}
					}
					else
					{
						keyInfoClause.LoadXml(xmlElement);
					}
					keyInfo.AddClause(keyInfoClause);
				}
			}
			return keyInfo;
		}
	}
}
