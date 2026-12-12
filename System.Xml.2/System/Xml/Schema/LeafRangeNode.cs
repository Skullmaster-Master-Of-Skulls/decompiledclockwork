using System;

namespace System.Xml.Schema
{
	// Token: 0x020001F7 RID: 503
	internal sealed class LeafRangeNode : LeafNode
	{
		// Token: 0x060020C3 RID: 8387 RVA: 0x000B3135 File Offset: 0x000B1335
		public LeafRangeNode(decimal min, decimal max)
			: this(-1, min, max)
		{
		}

		// Token: 0x060020C4 RID: 8388 RVA: 0x000B3140 File Offset: 0x000B1340
		public LeafRangeNode(int pos, decimal min, decimal max)
			: base(pos)
		{
			this.min = min;
			this.max = max;
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x060020C5 RID: 8389 RVA: 0x000B3157 File Offset: 0x000B1357
		public decimal Max
		{
			get
			{
				return this.max;
			}
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x060020C6 RID: 8390 RVA: 0x000B315F File Offset: 0x000B135F
		public decimal Min
		{
			get
			{
				return this.min;
			}
		}

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x060020C7 RID: 8391 RVA: 0x000B3167 File Offset: 0x000B1367
		// (set) Token: 0x060020C8 RID: 8392 RVA: 0x000B316F File Offset: 0x000B136F
		public BitSet NextIteration
		{
			get
			{
				return this.nextIteration;
			}
			set
			{
				this.nextIteration = value;
			}
		}

		// Token: 0x060020C9 RID: 8393 RVA: 0x000B3178 File Offset: 0x000B1378
		public override SyntaxTreeNode Clone(Positions positions)
		{
			return new LeafRangeNode(base.Pos, this.min, this.max);
		}

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x060020CA RID: 8394 RVA: 0x000B3191 File Offset: 0x000B1391
		public override bool IsRangeNode
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060020CB RID: 8395 RVA: 0x000B3194 File Offset: 0x000B1394
		public override void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions)
		{
			if (parent.LeftChild.IsNullable)
			{
				this.min = 0m;
			}
		}

		// Token: 0x04000DBF RID: 3519
		private decimal min;

		// Token: 0x04000DC0 RID: 3520
		private decimal max;

		// Token: 0x04000DC1 RID: 3521
		private BitSet nextIteration;
	}
}
