using System;
using System.Xml;

namespace Microsoft.Web.Services3.Xml
{
	// Token: 0x02000009 RID: 9
	public abstract class OpenAttributeUriString : OpenAttributeElement
	{
		// Token: 0x06000029 RID: 41 RVA: 0x00002594 File Offset: 0x00001594
		protected OpenAttributeUriString()
		{
		}

		// Token: 0x0600002A RID: 42 RVA: 0x0000259C File Offset: 0x0000159C
		protected OpenAttributeUriString(string uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			this._uri = uri;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x000025B9 File Offset: 0x000015B9
		protected void GetXmlElements(XmlDocument document, XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			element.InnerText = this._uri;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000025D8 File Offset: 0x000015D8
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
			this._uri = Utility.GetNodeText(element, true);
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600002D RID: 45 RVA: 0x0000266B File Offset: 0x0000166B
		public string Value
		{
			get
			{
				return this._uri;
			}
		}

		// Token: 0x040002FD RID: 765
		private string _uri;
	}
}
