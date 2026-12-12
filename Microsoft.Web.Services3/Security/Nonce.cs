using System;
using System.Security.Cryptography;
using System.Xml;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x02000185 RID: 389
	public class Nonce : IXmlElement
	{
		// Token: 0x06000C4E RID: 3150 RVA: 0x00036716 File Offset: 0x00035716
		public Nonce(XmlElement element)
		{
			this.LoadXml(element);
		}

		// Token: 0x06000C4F RID: 3151 RVA: 0x00036725 File Offset: 0x00035725
		public Nonce(int size)
		{
			this._nonce = new byte[size];
			Nonce.Generator.GetBytes(this._nonce);
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000C50 RID: 3152 RVA: 0x00036749 File Offset: 0x00035749
		public string Value
		{
			get
			{
				if (this._value == null)
				{
					this._value = Convert.ToBase64String(this._nonce);
				}
				return this._value;
			}
		}

		// Token: 0x06000C51 RID: 3153 RVA: 0x0003676A File Offset: 0x0003576A
		public byte[] GetValueBytes()
		{
			return this._nonce.Clone() as byte[];
		}

		// Token: 0x06000C52 RID: 3154 RVA: 0x0003677C File Offset: 0x0003577C
		public void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "Nonce" || (element.NamespaceURI != "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd" && element.NamespaceURI != "http://schemas.xmlsoap.org/ws/2005/02/sc"))
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "Nonce", element.LocalName, element.NamespaceURI }));
			}
			this._value = element.InnerXml;
			this._nonce = Convert.FromBase64String(this._value);
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x0003681C File Offset: 0x0003581C
		public XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("wsse", "Nonce", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd");
			xmlElement.InnerText = this.Value;
			return xmlElement;
		}

		// Token: 0x06000C54 RID: 3156 RVA: 0x0003685C File Offset: 0x0003585C
		public XmlElement GetXml(XmlDocument document, bool useSCNamespace)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement;
			if (useSCNamespace)
			{
				xmlElement = document.CreateElement("wssc", "Nonce", "http://schemas.xmlsoap.org/ws/2005/02/sc");
			}
			else
			{
				xmlElement = document.CreateElement("wsse", "Nonce", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd");
			}
			xmlElement.InnerText = this.Value;
			return xmlElement;
		}

		// Token: 0x04000788 RID: 1928
		private static readonly RandomNumberGenerator Generator = new RNGCryptoServiceProvider();

		// Token: 0x04000789 RID: 1929
		private byte[] _nonce;

		// Token: 0x0400078A RID: 1930
		private string _value;
	}
}
