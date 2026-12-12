using System;

namespace System.Xml.Schema
{
	// Token: 0x020001E5 RID: 485
	internal class LocatedActiveAxis : ActiveAxis
	{
		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x06002060 RID: 8288 RVA: 0x000B1E22 File Offset: 0x000B0022
		internal int Column
		{
			get
			{
				return this.column;
			}
		}

		// Token: 0x06002061 RID: 8289 RVA: 0x000B1E2A File Offset: 0x000B002A
		internal LocatedActiveAxis(Asttree astfield, KeySequence ks, int column)
			: base(astfield)
		{
			this.Ks = ks;
			this.column = column;
			this.isMatched = false;
		}

		// Token: 0x06002062 RID: 8290 RVA: 0x000B1E48 File Offset: 0x000B0048
		internal void Reactivate(KeySequence ks)
		{
			base.Reactivate();
			this.Ks = ks;
		}

		// Token: 0x04000D9B RID: 3483
		private int column;

		// Token: 0x04000D9C RID: 3484
		internal bool isMatched;

		// Token: 0x04000D9D RID: 3485
		internal KeySequence Ks;
	}
}
