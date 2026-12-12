using System;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.Xml;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Security.Xml
{
	// Token: 0x02000280 RID: 640
	public class SecurityTokenReferenceTransform : Transform
	{
		// Token: 0x06001283 RID: 4739 RVA: 0x000515E3 File Offset: 0x000505E3
		public SecurityTokenReferenceTransform()
			: this(null)
		{
		}

		// Token: 0x06001284 RID: 4740 RVA: 0x000515EC File Offset: 0x000505EC
		public SecurityTokenReferenceTransform(string canonicalizationMethod)
			: this(canonicalizationMethod, null)
		{
		}

		// Token: 0x06001285 RID: 4741 RVA: 0x000515F6 File Offset: 0x000505F6
		public SecurityTokenReferenceTransform(string canonicalizationMethod, string prefixList)
		{
			if (canonicalizationMethod == null || canonicalizationMethod.Length == 0)
			{
				canonicalizationMethod = "http://www.w3.org/2001/10/xml-exc-c14n#";
			}
			base.Algorithm = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-soap-message-security-1.0#STR-Transform";
			this._canonicalizationMethod = new CanonicalizationMethod(canonicalizationMethod, prefixList);
			this._transform = MessageSignature.CreateTransform(canonicalizationMethod, prefixList);
		}

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x06001286 RID: 4742 RVA: 0x00051635 File Offset: 0x00050635
		public override Type[] InputTypes
		{
			get
			{
				return SecurityTokenReferenceTransform._inputTypes;
			}
		}

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x06001287 RID: 4743 RVA: 0x0005163C File Offset: 0x0005063C
		public override Type[] OutputTypes
		{
			get
			{
				return SecurityTokenReferenceTransform._outputTypes;
			}
		}

		// Token: 0x06001288 RID: 4744 RVA: 0x00051644 File Offset: 0x00050644
		public override void LoadInnerXml(XmlNodeList nodeList)
		{
			this._canonicalizationMethod = null;
			this._transform = null;
			if (nodeList != null)
			{
				foreach (object obj in nodeList)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode is XmlElement)
					{
						XmlElement xmlElement = xmlNode as XmlElement;
						if (xmlElement.LocalName == "TransformationParameters" && xmlElement.NamespaceURI == "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd")
						{
							foreach (object obj2 in xmlElement.ChildNodes)
							{
								XmlNode xmlNode2 = (XmlNode)obj2;
								if (xmlNode2 is XmlElement)
								{
									XmlElement xmlElement2 = xmlNode2 as XmlElement;
									if (xmlElement2.NamespaceURI == "http://www.w3.org/2000/09/xmldsig#" && xmlElement2.LocalName == "CanonicalizationMethod")
									{
										this._canonicalizationMethod = new CanonicalizationMethod(xmlElement2);
										if (this._canonicalizationMethod.Algorithm != null && this._canonicalizationMethod.Algorithm.Length > 0)
										{
											this._transform = MessageSignature.CreateTransform(this._canonicalizationMethod.Algorithm, this._canonicalizationMethod.PrefixList);
										}
									}
								}
							}
						}
						if (this._transform == null)
						{
							throw new CryptographicException(SR.GetString("WSE556"));
						}
					}
				}
			}
		}

		// Token: 0x06001289 RID: 4745 RVA: 0x000517EC File Offset: 0x000507EC
		private XmlNode ReplaceReferencedToken(XmlElement node)
		{
			if (!(node.LocalName == "SecurityTokenReference") || !(node.NamespaceURI == "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd"))
			{
				foreach (object obj in node.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode is XmlElement)
					{
						XmlElement xmlElement = xmlNode as XmlElement;
						node.AppendChild(this.ReplaceReferencedToken(xmlElement));
					}
				}
				return node;
			}
			SecurityTokenReference securityTokenReference = new SecurityTokenReference(node);
			if (securityTokenReference.Reference != null && securityTokenReference.Reference.Length > 0)
			{
				SoapContext soapContext = SoapContext.Current;
				string text = securityTokenReference.Reference.Trim();
				if (text.Length > 0 && text[0] == '#')
				{
					text = text.Substring(1);
				}
				return Utility.GetIdElement(soapContext.Envelope, text);
			}
			KeyInfo keyInfo = new KeyInfo();
			keyInfo.AddClause(securityTokenReference);
			SecurityToken tokenFromKeyInfo = SecurityTokenManager.GetTokenFromKeyInfo(keyInfo);
			if (tokenFromKeyInfo == null)
			{
				throw new SecurityFault(SecurityFormatException.InvalidSecurityTokenReferenceInTransform, SoapException.ClientFaultCode);
			}
			if (!(tokenFromKeyInfo is BinarySecurityToken))
			{
				throw new SecurityFault(SecurityFormatException.InvalidSecurityTokenReferenceInTransform, SoapException.ClientFaultCode);
			}
			return ((BinarySecurityToken)tokenFromKeyInfo).GetSTRTransformXml(node.OwnerDocument, node.Prefix, node.NamespaceURI);
		}

		// Token: 0x0600128A RID: 4746 RVA: 0x0005194C File Offset: 0x0005094C
		public override void LoadInput(object obj)
		{
			if (obj is Stream)
			{
				this._transform.LoadInput(obj);
				return;
			}
			if (obj is XmlElement)
			{
				XmlElement xmlElement = this.ReplaceReferencedToken(obj as XmlElement) as XmlElement;
				this._transform.LoadInput(xmlElement);
				return;
			}
			if (obj is XmlDocument)
			{
				XmlDocument xmlDocument = obj as XmlDocument;
				xmlDocument.PreserveWhitespace = true;
				XmlElement xmlElement2 = this.ReplaceReferencedToken(xmlDocument.DocumentElement) as XmlElement;
				this._transform.LoadInput(xmlElement2);
				return;
			}
			if (obj is XmlNodeList)
			{
				XmlNodeList xmlNodeList = obj as XmlNodeList;
				CanonicalXmlNodeList canonicalXmlNodeList = new CanonicalXmlNodeList();
				XmlDocument xmlDocument2 = new XmlDocument();
				xmlDocument2.PreserveWhitespace = true;
				foreach (object obj2 in xmlNodeList)
				{
					XmlNode xmlNode = (XmlNode)obj2;
					if (xmlNode is XmlElement)
					{
						canonicalXmlNodeList.Add(this.ReplaceReferencedToken(xmlDocument2.ImportNode(xmlNode, true) as XmlElement));
					}
					else
					{
						canonicalXmlNodeList.Add(xmlNode);
					}
				}
				this._transform.LoadInput(canonicalXmlNodeList);
				return;
			}
			throw new ArgumentException(SR.GetString("WSE2464"));
		}

		// Token: 0x0600128B RID: 4747 RVA: 0x00051A8C File Offset: 0x00050A8C
		protected override XmlNodeList GetInnerXml()
		{
			XmlDocument xmlDocument = new XmlDocument();
			if (this._canonicalizationMethod != null)
			{
				XmlElement xmlElement = xmlDocument.CreateElement("wsse", "TransformationParameters", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd");
				xmlElement.AppendChild(this._canonicalizationMethod.GetXml(xmlDocument));
				xmlDocument.AppendChild(xmlElement);
			}
			return xmlDocument.ChildNodes;
		}

		// Token: 0x0600128C RID: 4748 RVA: 0x00051AE0 File Offset: 0x00050AE0
		public override object GetOutput()
		{
			object obj = null;
			XmlDocument xmlDocument = null;
			obj = this._transform.GetOutput();
			if (obj is Stream)
			{
				xmlDocument = new XmlDocument();
				xmlDocument.PreserveWhitespace = true;
				xmlDocument.Load(obj as Stream);
				if (!xmlDocument.DocumentElement.HasAttribute("xmlns"))
				{
					XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("xmlns");
					xmlAttribute.InnerText = string.Empty;
					xmlDocument.DocumentElement.Attributes.Prepend(xmlAttribute);
				}
				obj = new MemoryStream();
				xmlDocument.Save(obj as MemoryStream);
			}
			else if (obj is XmlDocument)
			{
				xmlDocument = obj as XmlDocument;
				xmlDocument.PreserveWhitespace = true;
				if (!xmlDocument.DocumentElement.HasAttribute("xmlns"))
				{
					XmlAttribute xmlAttribute2 = xmlDocument.CreateAttribute("xmlns");
					xmlAttribute2.InnerText = string.Empty;
					xmlDocument.DocumentElement.Attributes.Prepend(xmlAttribute2);
				}
			}
			else if (obj is XmlNodeList)
			{
				XmlNodeList xmlNodeList = obj as XmlNodeList;
				foreach (object obj2 in xmlNodeList)
				{
					XmlNode xmlNode = (XmlNode)obj2;
					if (xmlNode is XmlElement)
					{
						XmlElement xmlElement = xmlNode as XmlElement;
						if (!xmlElement.HasAttribute("xmlns"))
						{
							XmlAttribute xmlAttribute3 = xmlDocument.CreateAttribute("xmlns");
							xmlAttribute3.InnerText = string.Empty;
							xmlElement.Attributes.Prepend(xmlAttribute3);
						}
					}
				}
			}
			return obj;
		}

		// Token: 0x0600128D RID: 4749 RVA: 0x00051C70 File Offset: 0x00050C70
		public override object GetOutput(Type type)
		{
			if (type != typeof(Stream) && type != typeof(XmlDocument) && type != typeof(XmlNodeList))
			{
				throw new ArgumentException(SR.GetString("WSE2463"), "type");
			}
			return this._transform.GetOutput(type);
		}

		// Token: 0x04000B1C RID: 2844
		public const string SecurityTokenReferenceTransformUrl = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-soap-message-security-1.0#STR-Transform";

		// Token: 0x04000B1D RID: 2845
		private static readonly Type[] _inputTypes = new Type[]
		{
			typeof(Stream),
			typeof(XmlNodeList),
			typeof(XmlDocument),
			typeof(XmlElement)
		};

		// Token: 0x04000B1E RID: 2846
		private static readonly Type[] _outputTypes = new Type[]
		{
			typeof(Stream),
			typeof(XmlNodeList),
			typeof(XmlDocument)
		};

		// Token: 0x04000B1F RID: 2847
		private CanonicalizationMethod _canonicalizationMethod;

		// Token: 0x04000B20 RID: 2848
		private Transform _transform;
	}
}
