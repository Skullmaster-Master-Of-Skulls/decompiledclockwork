using System;

namespace System.Xml.XPath
{
	// Token: 0x020002EE RID: 750
	internal class XmlEmptyNavigator : XPathNavigator
	{
		// Token: 0x06002D1F RID: 11551 RVA: 0x000EC045 File Offset: 0x000EA245
		private XmlEmptyNavigator()
		{
		}

		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x06002D20 RID: 11552 RVA: 0x000EC04D File Offset: 0x000EA24D
		public static XmlEmptyNavigator Singleton
		{
			get
			{
				if (XmlEmptyNavigator.singleton == null)
				{
					XmlEmptyNavigator.singleton = new XmlEmptyNavigator();
				}
				return XmlEmptyNavigator.singleton;
			}
		}

		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x06002D21 RID: 11553 RVA: 0x000EC06B File Offset: 0x000EA26B
		public override XPathNodeType NodeType
		{
			get
			{
				return XPathNodeType.All;
			}
		}

		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x06002D22 RID: 11554 RVA: 0x000EC06F File Offset: 0x000EA26F
		public override string NamespaceURI
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x06002D23 RID: 11555 RVA: 0x000EC076 File Offset: 0x000EA276
		public override string LocalName
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x06002D24 RID: 11556 RVA: 0x000EC07D File Offset: 0x000EA27D
		public override string Name
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x06002D25 RID: 11557 RVA: 0x000EC084 File Offset: 0x000EA284
		public override string Prefix
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x170009F2 RID: 2546
		// (get) Token: 0x06002D26 RID: 11558 RVA: 0x000EC08B File Offset: 0x000EA28B
		public override string BaseURI
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x170009F3 RID: 2547
		// (get) Token: 0x06002D27 RID: 11559 RVA: 0x000EC092 File Offset: 0x000EA292
		public override string Value
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x170009F4 RID: 2548
		// (get) Token: 0x06002D28 RID: 11560 RVA: 0x000EC099 File Offset: 0x000EA299
		public override bool IsEmptyElement
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170009F5 RID: 2549
		// (get) Token: 0x06002D29 RID: 11561 RVA: 0x000EC09C File Offset: 0x000EA29C
		public override string XmlLang
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x170009F6 RID: 2550
		// (get) Token: 0x06002D2A RID: 11562 RVA: 0x000EC0A3 File Offset: 0x000EA2A3
		public override bool HasAttributes
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170009F7 RID: 2551
		// (get) Token: 0x06002D2B RID: 11563 RVA: 0x000EC0A6 File Offset: 0x000EA2A6
		public override bool HasChildren
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170009F8 RID: 2552
		// (get) Token: 0x06002D2C RID: 11564 RVA: 0x000EC0A9 File Offset: 0x000EA2A9
		public override XmlNameTable NameTable
		{
			get
			{
				return new NameTable();
			}
		}

		// Token: 0x06002D2D RID: 11565 RVA: 0x000EC0B0 File Offset: 0x000EA2B0
		public override bool MoveToFirstChild()
		{
			return false;
		}

		// Token: 0x06002D2E RID: 11566 RVA: 0x000EC0B3 File Offset: 0x000EA2B3
		public override void MoveToRoot()
		{
		}

		// Token: 0x06002D2F RID: 11567 RVA: 0x000EC0B5 File Offset: 0x000EA2B5
		public override bool MoveToNext()
		{
			return false;
		}

		// Token: 0x06002D30 RID: 11568 RVA: 0x000EC0B8 File Offset: 0x000EA2B8
		public override bool MoveToPrevious()
		{
			return false;
		}

		// Token: 0x06002D31 RID: 11569 RVA: 0x000EC0BB File Offset: 0x000EA2BB
		public override bool MoveToFirst()
		{
			return false;
		}

		// Token: 0x06002D32 RID: 11570 RVA: 0x000EC0BE File Offset: 0x000EA2BE
		public override bool MoveToFirstAttribute()
		{
			return false;
		}

		// Token: 0x06002D33 RID: 11571 RVA: 0x000EC0C1 File Offset: 0x000EA2C1
		public override bool MoveToNextAttribute()
		{
			return false;
		}

		// Token: 0x06002D34 RID: 11572 RVA: 0x000EC0C4 File Offset: 0x000EA2C4
		public override bool MoveToId(string id)
		{
			return false;
		}

		// Token: 0x06002D35 RID: 11573 RVA: 0x000EC0C7 File Offset: 0x000EA2C7
		public override string GetAttribute(string localName, string namespaceName)
		{
			return null;
		}

		// Token: 0x06002D36 RID: 11574 RVA: 0x000EC0CA File Offset: 0x000EA2CA
		public override bool MoveToAttribute(string localName, string namespaceName)
		{
			return false;
		}

		// Token: 0x06002D37 RID: 11575 RVA: 0x000EC0CD File Offset: 0x000EA2CD
		public override string GetNamespace(string name)
		{
			return null;
		}

		// Token: 0x06002D38 RID: 11576 RVA: 0x000EC0D0 File Offset: 0x000EA2D0
		public override bool MoveToNamespace(string prefix)
		{
			return false;
		}

		// Token: 0x06002D39 RID: 11577 RVA: 0x000EC0D3 File Offset: 0x000EA2D3
		public override bool MoveToFirstNamespace(XPathNamespaceScope scope)
		{
			return false;
		}

		// Token: 0x06002D3A RID: 11578 RVA: 0x000EC0D6 File Offset: 0x000EA2D6
		public override bool MoveToNextNamespace(XPathNamespaceScope scope)
		{
			return false;
		}

		// Token: 0x06002D3B RID: 11579 RVA: 0x000EC0D9 File Offset: 0x000EA2D9
		public override bool MoveToParent()
		{
			return false;
		}

		// Token: 0x06002D3C RID: 11580 RVA: 0x000EC0DC File Offset: 0x000EA2DC
		public override bool MoveTo(XPathNavigator other)
		{
			return this == other;
		}

		// Token: 0x06002D3D RID: 11581 RVA: 0x000EC0E2 File Offset: 0x000EA2E2
		public override XmlNodeOrder ComparePosition(XPathNavigator other)
		{
			if (this != other)
			{
				return XmlNodeOrder.Unknown;
			}
			return XmlNodeOrder.Same;
		}

		// Token: 0x06002D3E RID: 11582 RVA: 0x000EC0EB File Offset: 0x000EA2EB
		public override bool IsSamePosition(XPathNavigator other)
		{
			return this == other;
		}

		// Token: 0x06002D3F RID: 11583 RVA: 0x000EC0F1 File Offset: 0x000EA2F1
		public override XPathNavigator Clone()
		{
			return this;
		}

		// Token: 0x04001379 RID: 4985
		private static volatile XmlEmptyNavigator singleton;
	}
}
