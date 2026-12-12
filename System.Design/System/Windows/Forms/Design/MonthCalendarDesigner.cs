using System;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000319 RID: 793
	internal class MonthCalendarDesigner : ControlDesigner
	{
		// Token: 0x06001F3D RID: 7997 RVA: 0x00093E2B File Offset: 0x0009202B
		public MonthCalendarDesigner()
		{
			base.AutoResizeHandles = true;
		}

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x06001F3E RID: 7998 RVA: 0x000BBB94 File Offset: 0x000B9D94
		public override SelectionRules SelectionRules
		{
			get
			{
				SelectionRules selectionRules = base.SelectionRules;
				if (this.Control.Parent == null || (this.Control.Parent != null && !this.Control.Parent.IsMirrored))
				{
					selectionRules &= ~(SelectionRules.TopSizeable | SelectionRules.LeftSizeable);
				}
				else
				{
					selectionRules &= ~(SelectionRules.TopSizeable | SelectionRules.RightSizeable);
				}
				return selectionRules;
			}
		}
	}
}
