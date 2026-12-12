using System;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x020000F6 RID: 246
	internal sealed class DocumentXPathNodeIterator_ElemChildren_AndSelf_NoLocalName : DocumentXPathNodeIterator_ElemChildren_NoLocalName
	{
		// Token: 0x0600111B RID: 4379 RVA: 0x0004887E File Offset: 0x00046A7E
		internal DocumentXPathNodeIterator_ElemChildren_AndSelf_NoLocalName(DocumentXPathNavigator nav, string nsAtom)
			: base(nav, nsAtom)
		{
		}

		// Token: 0x0600111C RID: 4380 RVA: 0x00048888 File Offset: 0x00046A88
		internal DocumentXPathNodeIterator_ElemChildren_AndSelf_NoLocalName(DocumentXPathNodeIterator_ElemChildren_AndSelf_NoLocalName other)
			: base(other)
		{
		}

		// Token: 0x0600111D RID: 4381 RVA: 0x00048891 File Offset: 0x00046A91
		public override XPathNodeIterator Clone()
		{
			return new DocumentXPathNodeIterator_ElemChildren_AndSelf_NoLocalName(this);
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x0004889C File Offset: 0x00046A9C
		public override bool MoveNext()
		{
			if (this.CurrentPosition == 0)
			{
				DocumentXPathNavigator documentXPathNavigator = (DocumentXPathNavigator)this.Current;
				XmlNode xmlNode = (XmlNode)documentXPathNavigator.UnderlyingObject;
				if (xmlNode.NodeType == XmlNodeType.Element && this.Match(xmlNode))
				{
					base.SetPosition(1);
					return true;
				}
			}
			return base.MoveNext();
		}
	}
}
