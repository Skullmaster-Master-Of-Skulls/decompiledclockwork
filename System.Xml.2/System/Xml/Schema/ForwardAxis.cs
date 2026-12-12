using System;

namespace System.Xml.Schema
{
	// Token: 0x020001DB RID: 475
	internal class ForwardAxis
	{
		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x06001FAD RID: 8109 RVA: 0x000AB582 File Offset: 0x000A9782
		internal DoubleLinkAxis RootNode
		{
			get
			{
				return this.rootNode;
			}
		}

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x06001FAE RID: 8110 RVA: 0x000AB58A File Offset: 0x000A978A
		internal DoubleLinkAxis TopNode
		{
			get
			{
				return this.topNode;
			}
		}

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x06001FAF RID: 8111 RVA: 0x000AB592 File Offset: 0x000A9792
		internal bool IsAttribute
		{
			get
			{
				return this.isAttribute;
			}
		}

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x06001FB0 RID: 8112 RVA: 0x000AB59A File Offset: 0x000A979A
		internal bool IsDss
		{
			get
			{
				return this.isDss;
			}
		}

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06001FB1 RID: 8113 RVA: 0x000AB5A2 File Offset: 0x000A97A2
		internal bool IsSelfAxis
		{
			get
			{
				return this.isSelfAxis;
			}
		}

		// Token: 0x06001FB2 RID: 8114 RVA: 0x000AB5AC File Offset: 0x000A97AC
		public ForwardAxis(DoubleLinkAxis axis, bool isdesorself)
		{
			this.isDss = isdesorself;
			this.isAttribute = Asttree.IsAttribute(axis);
			this.topNode = axis;
			this.rootNode = axis;
			while (this.rootNode.Input != null)
			{
				this.rootNode = (DoubleLinkAxis)this.rootNode.Input;
			}
			this.isSelfAxis = Asttree.IsSelf(this.topNode);
		}

		// Token: 0x04000D5B RID: 3419
		private DoubleLinkAxis topNode;

		// Token: 0x04000D5C RID: 3420
		private DoubleLinkAxis rootNode;

		// Token: 0x04000D5D RID: 3421
		private bool isAttribute;

		// Token: 0x04000D5E RID: 3422
		private bool isDss;

		// Token: 0x04000D5F RID: 3423
		private bool isSelfAxis;
	}
}
