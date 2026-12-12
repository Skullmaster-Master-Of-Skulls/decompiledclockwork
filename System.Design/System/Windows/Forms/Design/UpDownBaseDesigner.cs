using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms.Design.Behavior;

namespace System.Windows.Forms.Design
{
	// Token: 0x0200036A RID: 874
	internal class UpDownBaseDesigner : ControlDesigner
	{
		// Token: 0x060023DD RID: 9181 RVA: 0x00093E2B File Offset: 0x0009202B
		public UpDownBaseDesigner()
		{
			base.AutoResizeHandles = true;
		}

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x060023DE RID: 9182 RVA: 0x000E00E4 File Offset: 0x000DE2E4
		public override SelectionRules SelectionRules
		{
			get
			{
				SelectionRules selectionRules = base.SelectionRules;
				return selectionRules & ~(SelectionRules.TopSizeable | SelectionRules.BottomSizeable);
			}
		}

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x060023DF RID: 9183 RVA: 0x000E0100 File Offset: 0x000DE300
		public override IList SnapLines
		{
			get
			{
				ArrayList arrayList = base.SnapLines as ArrayList;
				int num = DesignerUtils.GetTextBaseline(this.Control, ContentAlignment.TopLeft);
				BorderStyle borderStyle = BorderStyle.Fixed3D;
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(base.Component)["BorderStyle"];
				if (propertyDescriptor != null)
				{
					borderStyle = (BorderStyle)propertyDescriptor.GetValue(base.Component);
				}
				if (borderStyle == BorderStyle.None)
				{
					num--;
				}
				else
				{
					num += 2;
				}
				arrayList.Add(new SnapLine(SnapLineType.Baseline, num, SnapLinePriority.Medium));
				return arrayList;
			}
		}
	}
}
