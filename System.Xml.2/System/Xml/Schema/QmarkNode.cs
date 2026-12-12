using System;

namespace System.Xml.Schema
{
	// Token: 0x020001F5 RID: 501
	internal sealed class QmarkNode : InteriorNode
	{
		// Token: 0x060020BD RID: 8381 RVA: 0x000B30D3 File Offset: 0x000B12D3
		public override void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos)
		{
			base.LeftChild.ConstructPos(firstpos, lastpos, followpos);
		}

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x060020BE RID: 8382 RVA: 0x000B30E3 File Offset: 0x000B12E3
		public override bool IsNullable
		{
			get
			{
				return true;
			}
		}
	}
}
