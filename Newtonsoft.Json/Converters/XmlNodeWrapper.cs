using System;
using System.Collections.Generic;
using System.Xml;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000E4 RID: 228
	internal class XmlNodeWrapper : IXmlNode
	{
		// Token: 0x06000C57 RID: 3159 RVA: 0x00031B48 File Offset: 0x0002FD48
		public XmlNodeWrapper(XmlNode node)
		{
			this._node = node;
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000C58 RID: 3160 RVA: 0x00031B57 File Offset: 0x0002FD57
		public object WrappedNode
		{
			get
			{
				return this._node;
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000C59 RID: 3161 RVA: 0x00031B5F File Offset: 0x0002FD5F
		public XmlNodeType NodeType
		{
			get
			{
				return this._node.NodeType;
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000C5A RID: 3162 RVA: 0x00031B6C File Offset: 0x0002FD6C
		public virtual string LocalName
		{
			get
			{
				return this._node.LocalName;
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000C5B RID: 3163 RVA: 0x00031B7C File Offset: 0x0002FD7C
		public List<IXmlNode> ChildNodes
		{
			get
			{
				if (this._childNodes == null)
				{
					if (!this._node.HasChildNodes)
					{
						this._childNodes = XmlNodeConverter.EmptyChildNodes;
					}
					else
					{
						this._childNodes = new List<IXmlNode>(this._node.ChildNodes.Count);
						foreach (object obj in this._node.ChildNodes)
						{
							XmlNode xmlNode = (XmlNode)obj;
							this._childNodes.Add(XmlNodeWrapper.WrapNode(xmlNode));
						}
					}
				}
				return this._childNodes;
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000C5C RID: 3164 RVA: 0x00031C2C File Offset: 0x0002FE2C
		protected virtual bool HasChildNodes
		{
			get
			{
				return this._node.HasChildNodes;
			}
		}

		// Token: 0x06000C5D RID: 3165 RVA: 0x00031C3C File Offset: 0x0002FE3C
		internal static IXmlNode WrapNode(XmlNode node)
		{
			XmlNodeType nodeType = node.NodeType;
			if (nodeType == XmlNodeType.Element)
			{
				return new XmlElementWrapper((XmlElement)node);
			}
			if (nodeType == XmlNodeType.DocumentType)
			{
				return new XmlDocumentTypeWrapper((XmlDocumentType)node);
			}
			if (nodeType != XmlNodeType.XmlDeclaration)
			{
				return new XmlNodeWrapper(node);
			}
			return new XmlDeclarationWrapper((XmlDeclaration)node);
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000C5E RID: 3166 RVA: 0x00031C8C File Offset: 0x0002FE8C
		public List<IXmlNode> Attributes
		{
			get
			{
				if (this._attributes == null)
				{
					if (!this.HasAttributes)
					{
						this._attributes = XmlNodeConverter.EmptyChildNodes;
					}
					else
					{
						this._attributes = new List<IXmlNode>(this._node.Attributes.Count);
						foreach (object obj in this._node.Attributes)
						{
							XmlAttribute xmlAttribute = (XmlAttribute)obj;
							this._attributes.Add(XmlNodeWrapper.WrapNode(xmlAttribute));
						}
					}
				}
				return this._attributes;
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000C5F RID: 3167 RVA: 0x00031D34 File Offset: 0x0002FF34
		private bool HasAttributes
		{
			get
			{
				XmlElement xmlElement = this._node as XmlElement;
				if (xmlElement != null)
				{
					return xmlElement.HasAttributes;
				}
				XmlAttributeCollection attributes = this._node.Attributes;
				return attributes != null && attributes.Count > 0;
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000C60 RID: 3168 RVA: 0x00031D70 File Offset: 0x0002FF70
		public IXmlNode ParentNode
		{
			get
			{
				XmlAttribute xmlAttribute = this._node as XmlAttribute;
				XmlNode xmlNode = ((xmlAttribute != null) ? xmlAttribute.OwnerElement : this._node.ParentNode);
				if (xmlNode == null)
				{
					return null;
				}
				return XmlNodeWrapper.WrapNode(xmlNode);
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000C61 RID: 3169 RVA: 0x00031DAB File Offset: 0x0002FFAB
		// (set) Token: 0x06000C62 RID: 3170 RVA: 0x00031DB8 File Offset: 0x0002FFB8
		public string Value
		{
			get
			{
				return this._node.Value;
			}
			set
			{
				this._node.Value = value;
			}
		}

		// Token: 0x06000C63 RID: 3171 RVA: 0x00031DC8 File Offset: 0x0002FFC8
		public IXmlNode AppendChild(IXmlNode newChild)
		{
			XmlNodeWrapper xmlNodeWrapper = (XmlNodeWrapper)newChild;
			this._node.AppendChild(xmlNodeWrapper._node);
			this._childNodes = null;
			this._attributes = null;
			return newChild;
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000C64 RID: 3172 RVA: 0x00031DFD File Offset: 0x0002FFFD
		public string NamespaceUri
		{
			get
			{
				return this._node.NamespaceURI;
			}
		}

		// Token: 0x040003CE RID: 974
		private readonly XmlNode _node;

		// Token: 0x040003CF RID: 975
		private List<IXmlNode> _childNodes;

		// Token: 0x040003D0 RID: 976
		private List<IXmlNode> _attributes;
	}
}
