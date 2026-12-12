using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000F1 RID: 241
	internal class XObjectWrapper : IXmlNode
	{
		// Token: 0x06000CBE RID: 3262 RVA: 0x000322CE File Offset: 0x000304CE
		public XObjectWrapper(XObject xmlObject)
		{
			this._xmlObject = xmlObject;
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000CBF RID: 3263 RVA: 0x000322DD File Offset: 0x000304DD
		public object WrappedNode
		{
			get
			{
				return this._xmlObject;
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000CC0 RID: 3264 RVA: 0x000322E5 File Offset: 0x000304E5
		public virtual XmlNodeType NodeType
		{
			get
			{
				return this._xmlObject.NodeType;
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000CC1 RID: 3265 RVA: 0x000322F2 File Offset: 0x000304F2
		public virtual string LocalName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06000CC2 RID: 3266 RVA: 0x000322F5 File Offset: 0x000304F5
		public virtual List<IXmlNode> ChildNodes
		{
			get
			{
				return XmlNodeConverter.EmptyChildNodes;
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06000CC3 RID: 3267 RVA: 0x000322FC File Offset: 0x000304FC
		public virtual List<IXmlNode> Attributes
		{
			get
			{
				return XmlNodeConverter.EmptyChildNodes;
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06000CC4 RID: 3268 RVA: 0x00032303 File Offset: 0x00030503
		public virtual IXmlNode ParentNode
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06000CC5 RID: 3269 RVA: 0x00032306 File Offset: 0x00030506
		// (set) Token: 0x06000CC6 RID: 3270 RVA: 0x00032309 File Offset: 0x00030509
		public virtual string Value
		{
			get
			{
				return null;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06000CC7 RID: 3271 RVA: 0x00032310 File Offset: 0x00030510
		public virtual IXmlNode AppendChild(IXmlNode newChild)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06000CC8 RID: 3272 RVA: 0x00032317 File Offset: 0x00030517
		public virtual string NamespaceUri
		{
			get
			{
				return null;
			}
		}

		// Token: 0x040003D4 RID: 980
		private readonly XObject _xmlObject;
	}
}
