using System;
using System.Xml;

namespace Microsoft.Web.Services3.Xml
{
	// Token: 0x02000018 RID: 24
	public abstract class QualifiedNameElement : IXmlElement
	{
		// Token: 0x060000ED RID: 237 RVA: 0x000053F1 File Offset: 0x000043F1
		protected QualifiedNameElement(string name, string ns)
		{
			this._qname = new QualifiedName(name, ns);
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00005406 File Offset: 0x00004406
		protected QualifiedNameElement(string prefix, string name, string ns)
		{
			this._qname = new QualifiedName(prefix, name, ns);
		}

		// Token: 0x060000EF RID: 239 RVA: 0x0000541C File Offset: 0x0000441C
		protected QualifiedNameElement(XmlQualifiedName qname)
		{
			this._qname = new QualifiedName(qname);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00005430 File Offset: 0x00004430
		protected QualifiedNameElement(string prefix, XmlQualifiedName qname)
		{
			this._qname = new QualifiedName(prefix, qname);
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00005445 File Offset: 0x00004445
		protected QualifiedNameElement(XmlElement element)
		{
			this.LoadXml(element);
		}

		// Token: 0x060000F2 RID: 242
		public abstract XmlElement GetXml(XmlDocument document);

		// Token: 0x060000F3 RID: 243 RVA: 0x00005454 File Offset: 0x00004454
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
			this._qname.GetInnerXml(document, element);
		}

		// Token: 0x060000F4 RID: 244
		public abstract void LoadXml(XmlElement element);

		// Token: 0x060000F5 RID: 245 RVA: 0x00005480 File Offset: 0x00004480
		protected virtual void LoadXmlAttributes(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			foreach (object obj in element.Attributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				if (xmlAttribute.Prefix != "xmlns")
				{
					throw new FormatException(SR.GetString("WSE905", new object[] { element.LocalName }));
				}
			}
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00005514 File Offset: 0x00004514
		protected virtual void LoadXmlElements(XmlElement element)
		{
			if (element.ChildNodes.Count > 1)
			{
				throw new FormatException(SR.GetString("WSE904", new object[] { element.LocalName }));
			}
			if (element.ChildNodes.Count == 1 && !(element.FirstChild is XmlText))
			{
				throw new FormatException(SR.GetString("WSE904", new object[] { element.LocalName }));
			}
			this._qname = QualifiedName.FromXmlElement(element);
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x00005598 File Offset: 0x00004598
		public QualifiedName Value
		{
			get
			{
				return this._qname;
			}
		}

		// Token: 0x04000329 RID: 809
		private QualifiedName _qname;
	}
}
