using System;
using System.Xml;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x02000162 RID: 354
	internal class CanonicalizationMethod
	{
		// Token: 0x06000AFC RID: 2812 RVA: 0x0002FB06 File Offset: 0x0002EB06
		public CanonicalizationMethod(string algorithm)
			: this(algorithm, null)
		{
		}

		// Token: 0x06000AFD RID: 2813 RVA: 0x0002FB10 File Offset: 0x0002EB10
		public CanonicalizationMethod(string algorithm, string prefixList)
		{
			this._algorithm = algorithm;
			this._prefixList = prefixList;
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x0002FB26 File Offset: 0x0002EB26
		public CanonicalizationMethod(XmlElement element)
		{
			this.LoadXml(element);
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000AFF RID: 2815 RVA: 0x0002FB35 File Offset: 0x0002EB35
		public string Algorithm
		{
			get
			{
				return this._algorithm;
			}
		}

		// Token: 0x06000B00 RID: 2816 RVA: 0x0002FB40 File Offset: 0x0002EB40
		public XmlElement GetXml(XmlDocument document)
		{
			XmlElement xmlElement = document.CreateElement("ds", "CanonicalizationMethod", "http://www.w3.org/2000/09/xmldsig#");
			if (this._algorithm != null)
			{
				xmlElement.SetAttribute("Algorithm", this._algorithm);
			}
			else
			{
				xmlElement.SetAttribute("Algorithm", "http://www.w3.org/2001/10/xml-exc-c14n#");
			}
			if (this._prefixList != null && this._prefixList.Length > 0)
			{
				XmlElement xmlElement2 = document.CreateElement("ec", "InclusiveNamespaces", "http://www.w3.org/2001/10/xml-exc-c14n#");
				xmlElement2.SetAttribute("PrefixList", this._prefixList);
				xmlElement.AppendChild(xmlElement2);
			}
			return xmlElement;
		}

		// Token: 0x06000B01 RID: 2817 RVA: 0x0002FBD4 File Offset: 0x0002EBD4
		public void LoadXml(XmlElement element)
		{
			if (element.LocalName != "CanonicalizationMethod" || element.NamespaceURI != "http://www.w3.org/2000/09/xmldsig#")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "CanonicalizationMethod", element.LocalName, element.NamespaceURI }));
			}
			this._algorithm = null;
			this._prefixList = null;
			this._algorithm = element.GetAttribute("Algorithm");
			foreach (object obj in element.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode is XmlElement)
				{
					XmlElement xmlElement = xmlNode as XmlElement;
					if (xmlElement.LocalName.Equals("InclusiveNamespaces") && xmlElement.NamespaceURI.Equals("http://www.w3.org/2001/10/xml-exc-c14n#") && xmlElement.HasAttribute("PrefixList"))
					{
						this._prefixList = xmlElement.GetAttribute("PrefixList");
						break;
					}
				}
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000B02 RID: 2818 RVA: 0x0002FCF4 File Offset: 0x0002ECF4
		public string PrefixList
		{
			get
			{
				return this._prefixList;
			}
		}

		// Token: 0x04000712 RID: 1810
		private string _algorithm;

		// Token: 0x04000713 RID: 1811
		private string _prefixList;
	}
}
