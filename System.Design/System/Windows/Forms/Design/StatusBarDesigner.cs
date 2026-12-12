using System;
using System.Collections;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000337 RID: 823
	internal class StatusBarDesigner : ControlDesigner
	{
		// Token: 0x06002075 RID: 8309 RVA: 0x00093E2B File Offset: 0x0009202B
		public StatusBarDesigner()
		{
			base.AutoResizeHandles = true;
		}

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x06002076 RID: 8310 RVA: 0x000C5760 File Offset: 0x000C3960
		public override ICollection AssociatedComponents
		{
			get
			{
				StatusBar statusBar = this.Control as StatusBar;
				if (statusBar != null)
				{
					return statusBar.Panels;
				}
				return base.AssociatedComponents;
			}
		}
	}
}
