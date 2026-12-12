using System;
using System.Collections;

namespace System.Windows.Forms.Design
{
	// Token: 0x0200035B RID: 859
	internal class ToolStripItemDataObject : DataObject
	{
		// Token: 0x0600228C RID: 8844 RVA: 0x000D4E4D File Offset: 0x000D304D
		internal ToolStripItemDataObject(ArrayList dragComponents, ToolStripItem primarySelection, ToolStrip owner)
		{
			this.dragComponents = dragComponents;
			this.owner = owner;
			this.primarySelection = primarySelection;
		}

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x0600228D RID: 8845 RVA: 0x000D4E6A File Offset: 0x000D306A
		internal ArrayList DragComponents
		{
			get
			{
				return this.dragComponents;
			}
		}

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x0600228E RID: 8846 RVA: 0x000D4E72 File Offset: 0x000D3072
		internal ToolStrip Owner
		{
			get
			{
				return this.owner;
			}
		}

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x0600228F RID: 8847 RVA: 0x000D4E7A File Offset: 0x000D307A
		internal ToolStripItem PrimarySelection
		{
			get
			{
				return this.primarySelection;
			}
		}

		// Token: 0x040019BA RID: 6586
		private ArrayList dragComponents;

		// Token: 0x040019BB RID: 6587
		private ToolStrip owner;

		// Token: 0x040019BC RID: 6588
		private ToolStripItem primarySelection;
	}
}
