using System;

namespace System.Xml.Schema
{
	// Token: 0x020001EE RID: 494
	internal abstract class SyntaxTreeNode
	{
		// Token: 0x06002096 RID: 8342
		public abstract void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions);

		// Token: 0x06002097 RID: 8343
		public abstract SyntaxTreeNode Clone(Positions positions);

		// Token: 0x06002098 RID: 8344
		public abstract void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos);

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x06002099 RID: 8345
		public abstract bool IsNullable { get; }

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x0600209A RID: 8346 RVA: 0x000B2B38 File Offset: 0x000B0D38
		public virtual bool IsRangeNode
		{
			get
			{
				return false;
			}
		}
	}
}
