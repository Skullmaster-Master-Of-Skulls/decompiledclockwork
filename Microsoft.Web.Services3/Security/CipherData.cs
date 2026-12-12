using System;
using System.Xml;
using Microsoft.Web.Services3.Mime;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x02000163 RID: 355
	internal class CipherData : IXmlElement
	{
		// Token: 0x06000B03 RID: 2819 RVA: 0x0002FCFC File Offset: 0x0002ECFC
		public CipherData()
		{
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x0002FD04 File Offset: 0x0002ED04
		public CipherData(byte[] cipherValue)
		{
			this._cipherValue = cipherValue.Clone() as byte[];
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x0002FD1D File Offset: 0x0002ED1D
		public CipherData(XmlElement element)
		{
			this.LoadXml(element);
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000B06 RID: 2822 RVA: 0x0002FD2C File Offset: 0x0002ED2C
		// (set) Token: 0x06000B07 RID: 2823 RVA: 0x0002FD34 File Offset: 0x0002ED34
		public byte[] CipherValue
		{
			get
			{
				return this._cipherValue;
			}
			set
			{
				this._cipherValue = value;
			}
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x0002FD40 File Offset: 0x0002ED40
		public XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("xenc", "CipherData", "http://www.w3.org/2001/04/xmlenc#");
			if (this._cipherValue != null)
			{
				XmlElement xmlElement2 = document.CreateElement("xenc", "CipherValue", "http://www.w3.org/2001/04/xmlenc#");
				XopDocument xopDocument = document as XopDocument;
				if (xopDocument != null)
				{
					XopContentsNode xopContentsNode = xopDocument.CreateBinaryNode(this._cipherValue);
					xmlElement2.AppendChild(xopContentsNode);
				}
				else
				{
					xmlElement2.InnerText = Convert.ToBase64String(this._cipherValue);
				}
				xmlElement.AppendChild(xmlElement2);
			}
			return xmlElement;
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x0002FDCC File Offset: 0x0002EDCC
		public void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.NamespaceURI != "http://www.w3.org/2001/04/xmlenc#" || element.LocalName != "CipherData")
			{
				throw new ArgumentException(SR.GetString("WSE2217"));
			}
			foreach (object obj in element.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode is XmlElement)
				{
					XmlElement xmlElement = xmlNode as XmlElement;
					string namespaceURI;
					if ((namespaceURI = xmlElement.NamespaceURI) != null && namespaceURI == "http://www.w3.org/2001/04/xmlenc#" && xmlElement.LocalName == "CipherValue")
					{
						this._cipherValue = Convert.FromBase64String(Utility.GetNodeText(xmlElement, true));
					}
				}
			}
			if (this._cipherValue == null)
			{
				throw new SecurityFault("An error was discovered processing the <Security> header", SecurityFault.InvalidSecurityCode);
			}
		}

		// Token: 0x04000714 RID: 1812
		private byte[] _cipherValue;
	}
}
