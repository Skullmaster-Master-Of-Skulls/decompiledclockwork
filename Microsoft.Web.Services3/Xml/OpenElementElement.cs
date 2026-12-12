using System;
using System.Xml;

namespace Microsoft.Web.Services3.Xml
{
	// Token: 0x02000012 RID: 18
	public abstract class OpenElementElement : IXmlElement
	{
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600008C RID: 140 RVA: 0x0000404D File Offset: 0x0000304D
		public ElementList AnyElements
		{
			get
			{
				return this._anyElements;
			}
		}

		// Token: 0x0600008D RID: 141
		public abstract XmlElement GetXml(XmlDocument document);

		// Token: 0x0600008E RID: 142 RVA: 0x00004055 File Offset: 0x00003055
		protected virtual void GetXmlAttributes(XmlDocument document, XmlElement element)
		{
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00004058 File Offset: 0x00003058
		protected virtual void GetXmlElements(XmlDocument document, XmlElement element)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			foreach (object obj in this.AnyElements)
			{
				XmlElement xmlElement = (XmlElement)obj;
				element.AppendChild(document.ImportNode(xmlElement, true));
			}
		}

		// Token: 0x06000090 RID: 144
		public abstract void LoadXml(XmlElement element);

		// Token: 0x06000091 RID: 145 RVA: 0x000040D8 File Offset: 0x000030D8
		protected virtual void LoadXmlAttributes(XmlElement element)
		{
		}

		// Token: 0x06000092 RID: 146 RVA: 0x000040DC File Offset: 0x000030DC
		protected virtual void LoadXmlElements(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			this.AnyElements.Clear();
			foreach (object obj in element.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode is XmlElement)
				{
					this.AnyElements.Add(xmlNode as XmlElement);
				}
			}
		}

		// Token: 0x0400031B RID: 795
		private ElementList _anyElements = new ElementList();
	}
}
