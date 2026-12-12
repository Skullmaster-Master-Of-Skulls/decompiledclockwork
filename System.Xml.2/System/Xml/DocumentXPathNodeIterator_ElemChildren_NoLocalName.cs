using System;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x020000F5 RID: 245
	internal class DocumentXPathNodeIterator_ElemChildren_NoLocalName : DocumentXPathNodeIterator_ElemDescendants
	{
		// Token: 0x06001117 RID: 4375 RVA: 0x0004883E File Offset: 0x00046A3E
		internal DocumentXPathNodeIterator_ElemChildren_NoLocalName(DocumentXPathNavigator nav, string nsAtom)
			: base(nav)
		{
			this.nsAtom = nsAtom;
		}

		// Token: 0x06001118 RID: 4376 RVA: 0x0004884E File Offset: 0x00046A4E
		internal DocumentXPathNodeIterator_ElemChildren_NoLocalName(DocumentXPathNodeIterator_ElemChildren_NoLocalName other)
			: base(other)
		{
			this.nsAtom = other.nsAtom;
		}

		// Token: 0x06001119 RID: 4377 RVA: 0x00048863 File Offset: 0x00046A63
		public override XPathNodeIterator Clone()
		{
			return new DocumentXPathNodeIterator_ElemChildren_NoLocalName(this);
		}

		// Token: 0x0600111A RID: 4378 RVA: 0x0004886B File Offset: 0x00046A6B
		protected override bool Match(XmlNode node)
		{
			return Ref.Equal(node.NamespaceURI, this.nsAtom);
		}

		// Token: 0x040004C6 RID: 1222
		private string nsAtom;
	}
}
