using System;
using System.Collections.Specialized;
using System.Xml;

namespace Microsoft.Web.Services3
{
	// Token: 0x0200002F RID: 47
	internal class MessagePartHeaders
	{
		// Token: 0x06000192 RID: 402 RVA: 0x000074A6 File Offset: 0x000064A6
		public MessagePartHeaders()
		{
		}

		// Token: 0x06000193 RID: 403 RVA: 0x000074BC File Offset: 0x000064BC
		public MessagePartHeaders(SoapEnvelope envelope)
		{
			if (envelope.Header != null && envelope.Header.HasChildNodes)
			{
				foreach (object obj in envelope.Header.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode is XmlElement)
					{
						XmlElement xmlElement = xmlNode as XmlElement;
						this.Add(xmlElement);
					}
				}
			}
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00007550 File Offset: 0x00006550
		public void Add(XmlElement header)
		{
			XmlQualifiedName xmlQualifiedName = new XmlQualifiedName(header.LocalName, header.NamespaceURI);
			XmlElement[] array = this.GetHeaders(xmlQualifiedName);
			if (array == null)
			{
				array = new XmlElement[] { header };
			}
			else if (array.Length >= 1)
			{
				XmlElement[] array2 = new XmlElement[array.Length + 1];
				Array.Copy(array, 0, array2, 0, array.Length);
				array2[array.Length] = header;
				array = array2;
			}
			this._headers[xmlQualifiedName] = array;
		}

		// Token: 0x06000195 RID: 405 RVA: 0x000075BB File Offset: 0x000065BB
		public bool Contains(XmlQualifiedName qname)
		{
			return this._headers.Contains(qname);
		}

		// Token: 0x06000196 RID: 406 RVA: 0x000075C9 File Offset: 0x000065C9
		public XmlElement[] GetHeaders(XmlQualifiedName qname)
		{
			return this._headers[qname] as XmlElement[];
		}

		// Token: 0x04000360 RID: 864
		private HybridDictionary _headers = new HybridDictionary();
	}
}
