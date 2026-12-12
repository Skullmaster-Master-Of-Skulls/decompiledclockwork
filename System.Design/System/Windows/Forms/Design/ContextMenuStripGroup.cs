using System;
using System.Collections.Generic;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002AC RID: 684
	internal class ContextMenuStripGroup
	{
		// Token: 0x06001ABF RID: 6847 RVA: 0x0009C3F2 File Offset: 0x0009A5F2
		public ContextMenuStripGroup(string name)
		{
			this.name = name;
		}

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x06001AC0 RID: 6848 RVA: 0x0009C401 File Offset: 0x0009A601
		public List<ToolStripItem> Items
		{
			get
			{
				if (this.items == null)
				{
					this.items = new List<ToolStripItem>();
				}
				return this.items;
			}
		}

		// Token: 0x0400160C RID: 5644
		private List<ToolStripItem> items;

		// Token: 0x0400160D RID: 5645
		private string name;
	}
}
