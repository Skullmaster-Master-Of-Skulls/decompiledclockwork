using System;

namespace System.Xml.Schema
{
	// Token: 0x020001EF RID: 495
	internal class LeafNode : SyntaxTreeNode
	{
		// Token: 0x0600209C RID: 8348 RVA: 0x000B2B43 File Offset: 0x000B0D43
		public LeafNode(int pos)
		{
			this.pos = pos;
		}

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x0600209D RID: 8349 RVA: 0x000B2B52 File Offset: 0x000B0D52
		// (set) Token: 0x0600209E RID: 8350 RVA: 0x000B2B5A File Offset: 0x000B0D5A
		public int Pos
		{
			get
			{
				return this.pos;
			}
			set
			{
				this.pos = value;
			}
		}

		// Token: 0x0600209F RID: 8351 RVA: 0x000B2B63 File Offset: 0x000B0D63
		public override void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions)
		{
		}

		// Token: 0x060020A0 RID: 8352 RVA: 0x000B2B65 File Offset: 0x000B0D65
		public override SyntaxTreeNode Clone(Positions positions)
		{
			return new LeafNode(positions.Add(positions[this.pos].symbol, positions[this.pos].particle));
		}

		// Token: 0x060020A1 RID: 8353 RVA: 0x000B2B94 File Offset: 0x000B0D94
		public override void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos)
		{
			firstpos.Set(this.pos);
			lastpos.Set(this.pos);
		}

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x060020A2 RID: 8354 RVA: 0x000B2BAE File Offset: 0x000B0DAE
		public override bool IsNullable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000DBA RID: 3514
		private int pos;
	}
}
