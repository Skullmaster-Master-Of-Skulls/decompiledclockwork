using System;
using System.Collections;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000322 RID: 802
	internal class PropertyGridDesigner : ControlDesigner
	{
		// Token: 0x06001FCB RID: 8139 RVA: 0x00093E2B File Offset: 0x0009202B
		public PropertyGridDesigner()
		{
			base.AutoResizeHandles = true;
		}

		// Token: 0x06001FCC RID: 8140 RVA: 0x000C0D87 File Offset: 0x000BEF87
		protected override void PreFilterProperties(IDictionary properties)
		{
			properties.Remove("AutoScroll");
			properties.Remove("AutoScrollMargin");
			properties.Remove("DockPadding");
			properties.Remove("AutoScrollMinSize");
			base.PreFilterProperties(properties);
		}
	}
}
