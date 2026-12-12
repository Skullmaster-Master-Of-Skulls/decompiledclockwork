using System;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x020000F3 RID: 243
	internal class DocumentXPathNodeIterator_AllElemChildren : DocumentXPathNodeIterator_ElemDescendants
	{
		// Token: 0x0600110F RID: 4367 RVA: 0x000487AE File Offset: 0x000469AE
		internal DocumentXPathNodeIterator_AllElemChildren(DocumentXPathNavigator nav)
			: base(nav)
		{
		}

		// Token: 0x06001110 RID: 4368 RVA: 0x000487B7 File Offset: 0x000469B7
		internal DocumentXPathNodeIterator_AllElemChildren(DocumentXPathNodeIterator_AllElemChildren other)
			: base(other)
		{
		}

		// Token: 0x06001111 RID: 4369 RVA: 0x000487C0 File Offset: 0x000469C0
		public override XPathNodeIterator Clone()
		{
			return new DocumentXPathNodeIterator_AllElemChildren(this);
		}

		// Token: 0x06001112 RID: 4370 RVA: 0x000487C8 File Offset: 0x000469C8
		protected override bool Match(XmlNode node)
		{
			return node.NodeType == XmlNodeType.Element;
		}
	}
}
