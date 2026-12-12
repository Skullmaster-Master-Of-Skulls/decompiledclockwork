using System;

namespace System.Xml.Schema
{
	// Token: 0x020001F6 RID: 502
	internal sealed class StarNode : InteriorNode
	{
		// Token: 0x060020C0 RID: 8384 RVA: 0x000B30F0 File Offset: 0x000B12F0
		public override void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos)
		{
			base.LeftChild.ConstructPos(firstpos, lastpos, followpos);
			for (int num = lastpos.NextSet(-1); num != -1; num = lastpos.NextSet(num))
			{
				followpos[num].Or(firstpos);
			}
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x060020C1 RID: 8385 RVA: 0x000B312A File Offset: 0x000B132A
		public override bool IsNullable
		{
			get
			{
				return true;
			}
		}
	}
}
