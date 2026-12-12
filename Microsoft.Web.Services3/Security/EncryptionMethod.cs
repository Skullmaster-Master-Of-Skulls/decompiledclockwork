using System;
using System.Xml;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x02000172 RID: 370
	public sealed class EncryptionMethod : IXmlElement
	{
		// Token: 0x06000B8D RID: 2957 RVA: 0x0003264C File Offset: 0x0003164C
		public EncryptionMethod(string algorithm)
		{
			if (algorithm == null || algorithm.Length == 0)
			{
				throw new ArgumentNullException("algorithm");
			}
			this._algorithm = algorithm;
		}

		// Token: 0x06000B8E RID: 2958 RVA: 0x00032671 File Offset: 0x00031671
		public EncryptionMethod(XmlElement element)
		{
			this.LoadXml(element);
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000B8F RID: 2959 RVA: 0x00032680 File Offset: 0x00031680
		public string Algorithm
		{
			get
			{
				return this._algorithm;
			}
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x00032688 File Offset: 0x00031688
		public XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("xenc", "EncryptionMethod", "http://www.w3.org/2001/04/xmlenc#");
			xmlElement.SetAttribute("Algorithm", this._algorithm);
			if (this._parameters != null && this._parameters.Length != 0)
			{
				xmlElement.InnerXml = this._parameters;
			}
			return xmlElement;
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x000326EC File Offset: 0x000316EC
		public void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "EncryptionMethod" || element.NamespaceURI != "http://www.w3.org/2001/04/xmlenc#")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "EncryptionMethod", element.LocalName, element.NamespaceURI }));
			}
			this._algorithm = element.GetAttribute("Algorithm");
			this._parameters = element.InnerXml;
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06000B92 RID: 2962 RVA: 0x0003277A File Offset: 0x0003177A
		// (set) Token: 0x06000B93 RID: 2963 RVA: 0x00032782 File Offset: 0x00031782
		public string Parameters
		{
			get
			{
				return this._parameters;
			}
			set
			{
				this._parameters = value;
			}
		}

		// Token: 0x0400073C RID: 1852
		private string _algorithm;

		// Token: 0x0400073D RID: 1853
		private string _parameters;
	}
}
