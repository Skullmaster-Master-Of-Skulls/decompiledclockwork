using System;
using System.Xml;

namespace Microsoft.Web.Services3.Xml
{
	// Token: 0x02000008 RID: 8
	public abstract class OpenAttributeElement : IXmlElement
	{
		// Token: 0x06000022 RID: 34 RVA: 0x0000245F File Offset: 0x0000145F
		protected OpenAttributeElement()
		{
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002472 File Offset: 0x00001472
		protected OpenAttributeElement(XmlElement element)
		{
			this.LoadXml(element);
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000024 RID: 36 RVA: 0x0000248C File Offset: 0x0000148C
		public AttributeList AnyAttributes
		{
			get
			{
				return this._anyAttributes;
			}
		}

		// Token: 0x06000025 RID: 37
		public abstract XmlElement GetXml(XmlDocument document);

		// Token: 0x06000026 RID: 38 RVA: 0x00002494 File Offset: 0x00001494
		protected virtual void GetXmlAttributes(XmlDocument document, XmlElement element)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			foreach (object obj in this.AnyAttributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				element.Attributes.Append((XmlAttribute)document.ImportNode(xmlAttribute, true));
			}
		}

		// Token: 0x06000027 RID: 39
		public abstract void LoadXml(XmlElement element);

		// Token: 0x06000028 RID: 40 RVA: 0x0000251C File Offset: 0x0000151C
		protected virtual void LoadXmlAttributes(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			this.AnyAttributes.Clear();
			foreach (object obj in element.Attributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				this.AnyAttributes.Add(xmlAttribute);
			}
		}

		// Token: 0x040002FC RID: 764
		private AttributeList _anyAttributes = new AttributeList();
	}
}
