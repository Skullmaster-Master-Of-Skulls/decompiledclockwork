using System;
using System.Xml;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x020001A3 RID: 419
	public class SignatureConfirmation : IXmlElement
	{
		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000D4C RID: 3404 RVA: 0x0003C165 File Offset: 0x0003B165
		public XmlElement TargetElement
		{
			get
			{
				return this._targetElement;
			}
		}

		// Token: 0x06000D4D RID: 3405 RVA: 0x0003C170 File Offset: 0x0003B170
		public SignatureConfirmation()
		{
		}

		// Token: 0x06000D4E RID: 3406 RVA: 0x0003C1A8 File Offset: 0x0003B1A8
		public SignatureConfirmation(string signatureValue)
		{
			if (signatureValue == null)
			{
				throw new ArgumentNullException("signatureValue");
			}
			this._signatureValue = signatureValue;
		}

		// Token: 0x06000D4F RID: 3407 RVA: 0x0003C1F4 File Offset: 0x0003B1F4
		public SignatureConfirmation(byte[] signatureValue)
		{
			if (signatureValue == null || signatureValue.Length == 0)
			{
				throw new ArgumentNullException("signatureValue");
			}
			this._signatureValue = Convert.ToBase64String(signatureValue);
		}

		// Token: 0x06000D50 RID: 3408 RVA: 0x0003C24C File Offset: 0x0003B24C
		public SignatureConfirmation(XmlElement element)
		{
			this.LoadXml(element);
		}

		// Token: 0x06000D51 RID: 3409 RVA: 0x0003C28C File Offset: 0x0003B28C
		private void CheckValid()
		{
			if (this._id == null || this._id.Length == 0)
			{
				throw new SecurityFormatException(SR.GetString("WSE023", new object[] { "SignatureConfirmation", "Id" }));
			}
		}

		// Token: 0x06000D52 RID: 3410 RVA: 0x0003C2D8 File Offset: 0x0003B2D8
		public XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("wsse11", "SignatureConfirmation", "http://docs.oasis-open.org/wss/oasis-wss-wssecurity-secext-1.1.xsd");
			XmlAttribute xmlAttribute = document.CreateAttribute("wsu", "Id", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd");
			xmlAttribute.InnerText = this._id;
			xmlElement.Attributes.Append(xmlAttribute);
			if (this._signatureValue != null && this._signatureValue.Length > 0)
			{
				XmlAttribute xmlAttribute2 = document.CreateAttribute("Value");
				xmlAttribute2.InnerText = this._signatureValue;
				xmlElement.Attributes.Append(xmlAttribute2);
			}
			this._targetElement = xmlElement;
			return xmlElement;
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000D53 RID: 3411 RVA: 0x0003C37B File Offset: 0x0003B37B
		// (set) Token: 0x06000D54 RID: 3412 RVA: 0x0003C383 File Offset: 0x0003B383
		public string Id
		{
			get
			{
				return this._id;
			}
			set
			{
				if (this._id == null || this._id.Length == 0)
				{
					throw new ArgumentNullException("Id");
				}
				this._id = value;
			}
		}

		// Token: 0x06000D55 RID: 3413 RVA: 0x0003C3AC File Offset: 0x0003B3AC
		public void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "SignatureConfirmation" || element.NamespaceURI != "http://docs.oasis-open.org/wss/oasis-wss-wssecurity-secext-1.1.xsd")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "SignatureConfirmation", element.LocalName, element.NamespaceURI }));
			}
			this._id = null;
			this._signatureValue = null;
			string attribute = element.GetAttribute("Id", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd");
			if (attribute != null || attribute.Length > 0)
			{
				this._id = attribute;
			}
			string attribute2 = element.GetAttribute("Value");
			if (attribute2 != null && attribute2.Length > 0)
			{
				this.SignatureValue = attribute2;
			}
			this.CheckValid();
			this._targetElement = element;
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000D56 RID: 3414 RVA: 0x0003C47B File Offset: 0x0003B47B
		// (set) Token: 0x06000D57 RID: 3415 RVA: 0x0003C483 File Offset: 0x0003B483
		public string SignatureValue
		{
			get
			{
				return this._signatureValue;
			}
			set
			{
				this._signatureValue = value;
			}
		}

		// Token: 0x040007FA RID: 2042
		private string _id = "SignatureConfirmation-" + Guid.NewGuid().ToString();

		// Token: 0x040007FB RID: 2043
		private string _signatureValue;

		// Token: 0x040007FC RID: 2044
		private XmlElement _targetElement;
	}
}
