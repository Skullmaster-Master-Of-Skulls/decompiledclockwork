using System;
using System.Xml;

namespace Microsoft.Web.Services3.Xml
{
	// Token: 0x02000013 RID: 19
	public abstract class OpenElement : OpenElementElement
	{
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00004177 File Offset: 0x00003177
		public AttributeList AnyAttributes
		{
			get
			{
				return this._anyAttribute;
			}
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00004180 File Offset: 0x00003180
		protected override void GetXmlAttributes(XmlDocument document, XmlElement element)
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

		// Token: 0x06000096 RID: 150 RVA: 0x00004208 File Offset: 0x00003208
		protected override void LoadXmlAttributes(XmlElement element)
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

		// Token: 0x0400031C RID: 796
		private AttributeList _anyAttribute = new AttributeList();
	}
}
