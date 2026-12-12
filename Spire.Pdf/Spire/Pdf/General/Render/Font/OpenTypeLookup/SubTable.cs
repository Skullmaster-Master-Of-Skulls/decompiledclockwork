using System;
using Spire.Pdf.General.Render.Font.OpenTypeFile;

namespace Spire.Pdf.General.Render.Font.OpenTypeLookup
{
	// Token: 0x020002B1 RID: 689
	public abstract class SubTable
	{
		// Token: 0x060011D9 RID: 4569 RVA: 0x000F1C64 File Offset: 0x000F0C64
		public SubTable(uint offset, MBOBuffer bufTable)
		{
			this.m_offsetSubTable = offset;
			this.m_bufTable = bufTable;
		}

		// Token: 0x060011DA RID: 4570
		public abstract uint GetMaxContextLength();

		// Token: 0x040011C1 RID: 4545
		private float \u2609\u0083\u00A2\u00A9;

		// Token: 0x040011C2 RID: 4546
		private byte \u25D8\u00AD\u00A9\u0089;

		// Token: 0x040011C3 RID: 4547
		private byte \u2593\u0099\u0098\u00A5;

		// Token: 0x040011C4 RID: 4548
		protected MBOBuffer m_bufTable;

		// Token: 0x040011C5 RID: 4549
		protected uint m_offsetSubTable;
	}
}
