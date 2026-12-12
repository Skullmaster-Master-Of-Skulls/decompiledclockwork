using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms.Design.Behavior;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002CA RID: 714
	internal class DateTimePickerDesigner : ControlDesigner
	{
		// Token: 0x06001C40 RID: 7232 RVA: 0x00093E2B File Offset: 0x0009202B
		public DateTimePickerDesigner()
		{
			base.AutoResizeHandles = true;
		}

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x06001C41 RID: 7233 RVA: 0x000AA3B0 File Offset: 0x000A85B0
		public override SelectionRules SelectionRules
		{
			get
			{
				SelectionRules selectionRules = base.SelectionRules;
				return selectionRules & ~(SelectionRules.TopSizeable | SelectionRules.BottomSizeable);
			}
		}

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x06001C42 RID: 7234 RVA: 0x000AA3CC File Offset: 0x000A85CC
		public override IList SnapLines
		{
			get
			{
				ArrayList arrayList = base.SnapLines as ArrayList;
				int num = DesignerUtils.GetTextBaseline(this.Control, ContentAlignment.MiddleLeft);
				num += 2;
				arrayList.Add(new SnapLine(SnapLineType.Baseline, num, SnapLinePriority.Medium));
				return arrayList;
			}
		}
	}
}
