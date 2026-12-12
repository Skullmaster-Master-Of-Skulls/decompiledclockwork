using System;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x020000F1 RID: 241
	internal sealed class DocumentXPathNodeIterator_Empty : XPathNodeIterator
	{
		// Token: 0x06001101 RID: 4353 RVA: 0x00048658 File Offset: 0x00046858
		internal DocumentXPathNodeIterator_Empty(DocumentXPathNavigator nav)
		{
			this.nav = nav.Clone();
		}

		// Token: 0x06001102 RID: 4354 RVA: 0x0004866C File Offset: 0x0004686C
		internal DocumentXPathNodeIterator_Empty(DocumentXPathNodeIterator_Empty other)
		{
			this.nav = other.nav.Clone();
		}

		// Token: 0x06001103 RID: 4355 RVA: 0x00048685 File Offset: 0x00046885
		public override XPathNodeIterator Clone()
		{
			return new DocumentXPathNodeIterator_Empty(this);
		}

		// Token: 0x06001104 RID: 4356 RVA: 0x0004868D File Offset: 0x0004688D
		public override bool MoveNext()
		{
			return false;
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06001105 RID: 4357 RVA: 0x00048690 File Offset: 0x00046890
		public override XPathNavigator Current
		{
			get
			{
				return this.nav;
			}
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06001106 RID: 4358 RVA: 0x00048698 File Offset: 0x00046898
		public override int CurrentPosition
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06001107 RID: 4359 RVA: 0x0004869B File Offset: 0x0004689B
		public override int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x040004C2 RID: 1218
		private XPathNavigator nav;
	}
}
