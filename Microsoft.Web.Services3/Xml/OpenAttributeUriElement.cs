using System;
using System.Xml;

namespace Microsoft.Web.Services3.Xml
{
	// Token: 0x0200000B RID: 11
	public abstract class OpenAttributeUriElement : OpenAttributeElement
	{
		// Token: 0x0600003F RID: 63 RVA: 0x00002940 File Offset: 0x00001940
		protected OpenAttributeUriElement(Uri uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			this._uri = uri;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002964 File Offset: 0x00001964
		protected OpenAttributeUriElement(OpenAttributeUriElement uri)
		{
			this._uri = uri._uri;
			foreach (object obj in uri.AnyAttributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				base.AnyAttributes.Add(xmlAttribute);
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x000029D8 File Offset: 0x000019D8
		protected OpenAttributeUriElement(XmlElement element)
		{
			this.LoadXml(element);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000029E7 File Offset: 0x000019E7
		protected void GetXmlElements(XmlDocument document, XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			element.InnerText = this._uri.ToString();
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002A08 File Offset: 0x00001A08
		protected void LoadXmlElements(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.ChildNodes.Count > 1)
			{
				throw new FormatException(SR.GetString("WSE906", new object[] { element.LocalName }));
			}
			if (element.ChildNodes.Count == 1 && !(element.FirstChild is XmlText))
			{
				throw new FormatException(SR.GetString("WSE906", new object[] { element.LocalName }));
			}
			this._uri = new Uri(Utility.GetNodeText(element, true));
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000044 RID: 68 RVA: 0x00002AA0 File Offset: 0x00001AA0
		public Uri Value
		{
			get
			{
				return this._uri;
			}
		}

		// Token: 0x04000300 RID: 768
		private Uri _uri;
	}
}
