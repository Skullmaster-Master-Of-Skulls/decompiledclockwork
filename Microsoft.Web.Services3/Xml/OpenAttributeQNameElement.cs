using System;
using System.Xml;

namespace Microsoft.Web.Services3.Xml
{
	// Token: 0x02000019 RID: 25
	public abstract class OpenAttributeQNameElement : QualifiedNameElement
	{
		// Token: 0x060000F8 RID: 248 RVA: 0x000055A0 File Offset: 0x000045A0
		protected OpenAttributeQNameElement(string name, string ns)
			: base(name, ns)
		{
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x000055B5 File Offset: 0x000045B5
		protected OpenAttributeQNameElement(string prefix, string name, string ns)
			: base(prefix, name, ns)
		{
		}

		// Token: 0x060000FA RID: 250 RVA: 0x000055CB File Offset: 0x000045CB
		protected OpenAttributeQNameElement(XmlQualifiedName qname)
			: base(qname)
		{
		}

		// Token: 0x060000FB RID: 251 RVA: 0x000055DF File Offset: 0x000045DF
		protected OpenAttributeQNameElement(string prefix, XmlQualifiedName qname)
			: base(prefix, qname)
		{
		}

		// Token: 0x060000FC RID: 252 RVA: 0x000055F4 File Offset: 0x000045F4
		protected OpenAttributeQNameElement(XmlElement element)
			: base(element)
		{
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000FD RID: 253 RVA: 0x00005608 File Offset: 0x00004608
		public AttributeList AnyAttributes
		{
			get
			{
				return this._anyAttributes;
			}
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00005610 File Offset: 0x00004610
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

		// Token: 0x060000FF RID: 255 RVA: 0x00005698 File Offset: 0x00004698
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

		// Token: 0x0400032A RID: 810
		private AttributeList _anyAttributes = new AttributeList();
	}
}
