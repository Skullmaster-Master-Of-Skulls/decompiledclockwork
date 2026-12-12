using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000F3 RID: 243
	internal class XElementWrapper : XContainerWrapper, IXmlElement, IXmlNode
	{
		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000CD0 RID: 3280 RVA: 0x00032390 File Offset: 0x00030590
		private XElement Element
		{
			get
			{
				return (XElement)base.WrappedNode;
			}
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x0003239D File Offset: 0x0003059D
		public XElementWrapper(XElement element)
			: base(element)
		{
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x000323A8 File Offset: 0x000305A8
		public void SetAttributeNode(IXmlNode attribute)
		{
			XObjectWrapper xobjectWrapper = (XObjectWrapper)attribute;
			this.Element.Add(xobjectWrapper.WrappedNode);
			this._attributes = null;
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000CD3 RID: 3283 RVA: 0x000323D4 File Offset: 0x000305D4
		public override List<IXmlNode> Attributes
		{
			get
			{
				if (this._attributes == null)
				{
					if (!this.Element.HasAttributes && !this.HasImplicitNamespaceAttribute(this.NamespaceUri))
					{
						this._attributes = XmlNodeConverter.EmptyChildNodes;
					}
					else
					{
						this._attributes = new List<IXmlNode>();
						foreach (XAttribute xattribute in this.Element.Attributes())
						{
							this._attributes.Add(new XAttributeWrapper(xattribute));
						}
						string namespaceUri = this.NamespaceUri;
						if (this.HasImplicitNamespaceAttribute(namespaceUri))
						{
							this._attributes.Insert(0, new XAttributeWrapper(new XAttribute("xmlns", namespaceUri)));
						}
					}
				}
				return this._attributes;
			}
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x000324A8 File Offset: 0x000306A8
		private bool HasImplicitNamespaceAttribute(string namespaceUri)
		{
			if (!string.IsNullOrEmpty(namespaceUri))
			{
				IXmlNode parentNode = this.ParentNode;
				if (namespaceUri != ((parentNode != null) ? parentNode.NamespaceUri : null) && string.IsNullOrEmpty(this.GetPrefixOfNamespace(namespaceUri)))
				{
					bool flag = false;
					if (this.Element.HasAttributes)
					{
						foreach (XAttribute xattribute in this.Element.Attributes())
						{
							if (xattribute.Name.LocalName == "xmlns" && string.IsNullOrEmpty(xattribute.Name.NamespaceName) && xattribute.Value == namespaceUri)
							{
								flag = true;
							}
						}
					}
					if (!flag)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x00032578 File Offset: 0x00030778
		public override IXmlNode AppendChild(IXmlNode newChild)
		{
			IXmlNode xmlNode = base.AppendChild(newChild);
			this._attributes = null;
			return xmlNode;
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000CD6 RID: 3286 RVA: 0x00032588 File Offset: 0x00030788
		// (set) Token: 0x06000CD7 RID: 3287 RVA: 0x00032595 File Offset: 0x00030795
		public override string Value
		{
			get
			{
				return this.Element.Value;
			}
			set
			{
				this.Element.Value = value;
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000CD8 RID: 3288 RVA: 0x000325A3 File Offset: 0x000307A3
		public override string LocalName
		{
			get
			{
				return this.Element.Name.LocalName;
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000CD9 RID: 3289 RVA: 0x000325B5 File Offset: 0x000307B5
		public override string NamespaceUri
		{
			get
			{
				return this.Element.Name.NamespaceName;
			}
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x000325C7 File Offset: 0x000307C7
		public string GetPrefixOfNamespace(string namespaceUri)
		{
			return this.Element.GetPrefixOfNamespace(namespaceUri);
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000CDB RID: 3291 RVA: 0x000325DA File Offset: 0x000307DA
		public bool IsEmpty
		{
			get
			{
				return this.Element.IsEmpty;
			}
		}

		// Token: 0x040003D5 RID: 981
		private List<IXmlNode> _attributes;
	}
}
