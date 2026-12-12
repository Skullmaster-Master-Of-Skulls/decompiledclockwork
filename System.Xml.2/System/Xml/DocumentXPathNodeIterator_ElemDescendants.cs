using System;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x020000F2 RID: 242
	internal abstract class DocumentXPathNodeIterator_ElemDescendants : XPathNodeIterator
	{
		// Token: 0x06001108 RID: 4360 RVA: 0x0004869E File Offset: 0x0004689E
		internal DocumentXPathNodeIterator_ElemDescendants(DocumentXPathNavigator nav)
		{
			this.nav = (DocumentXPathNavigator)nav.Clone();
			this.level = 0;
			this.position = 0;
		}

		// Token: 0x06001109 RID: 4361 RVA: 0x000486C5 File Offset: 0x000468C5
		internal DocumentXPathNodeIterator_ElemDescendants(DocumentXPathNodeIterator_ElemDescendants other)
		{
			this.nav = (DocumentXPathNavigator)other.nav.Clone();
			this.level = other.level;
			this.position = other.position;
		}

		// Token: 0x0600110A RID: 4362
		protected abstract bool Match(XmlNode node);

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x0600110B RID: 4363 RVA: 0x000486FB File Offset: 0x000468FB
		public override XPathNavigator Current
		{
			get
			{
				return this.nav;
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x0600110C RID: 4364 RVA: 0x00048703 File Offset: 0x00046903
		public override int CurrentPosition
		{
			get
			{
				return this.position;
			}
		}

		// Token: 0x0600110D RID: 4365 RVA: 0x0004870B File Offset: 0x0004690B
		protected void SetPosition(int pos)
		{
			this.position = pos;
		}

		// Token: 0x0600110E RID: 4366 RVA: 0x00048714 File Offset: 0x00046914
		public override bool MoveNext()
		{
			for (;;)
			{
				if (this.nav.MoveToFirstChild())
				{
					this.level++;
				}
				else
				{
					if (this.level == 0)
					{
						break;
					}
					while (!this.nav.MoveToNext())
					{
						this.level--;
						if (this.level == 0)
						{
							return false;
						}
						if (!this.nav.MoveToParent())
						{
							return false;
						}
					}
				}
				XmlNode xmlNode = (XmlNode)this.nav.UnderlyingObject;
				if (xmlNode.NodeType == XmlNodeType.Element && this.Match(xmlNode))
				{
					goto Block_5;
				}
			}
			return false;
			Block_5:
			this.position++;
			return true;
		}

		// Token: 0x040004C3 RID: 1219
		private DocumentXPathNavigator nav;

		// Token: 0x040004C4 RID: 1220
		private int level;

		// Token: 0x040004C5 RID: 1221
		private int position;
	}
}
