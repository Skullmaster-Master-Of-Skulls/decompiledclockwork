using System;
using System.Xml;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000E1 RID: 225
	internal class XmlElementWrapper : XmlNodeWrapper, IXmlElement, IXmlNode
	{
		// Token: 0x06000C47 RID: 3143 RVA: 0x00031A51 File Offset: 0x0002FC51
		public XmlElementWrapper(XmlElement element)
			: base(element)
		{
			this._element = element;
		}

		// Token: 0x06000C48 RID: 3144 RVA: 0x00031A64 File Offset: 0x0002FC64
		public void SetAttributeNode(IXmlNode attribute)
		{
			XmlNodeWrapper xmlNodeWrapper = (XmlNodeWrapper)attribute;
			this._element.SetAttributeNode((XmlAttribute)xmlNodeWrapper.WrappedNode);
		}

		// Token: 0x06000C49 RID: 3145 RVA: 0x00031A8F File Offset: 0x0002FC8F
		public string GetPrefixOfNamespace(string namespaceUri)
		{
			return this._element.GetPrefixOfNamespace(namespaceUri);
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000C4A RID: 3146 RVA: 0x00031A9D File Offset: 0x0002FC9D
		public bool IsEmpty
		{
			get
			{
				return this._element.IsEmpty;
			}
		}

		// Token: 0x040003CB RID: 971
		private readonly XmlElement _element;
	}
}
