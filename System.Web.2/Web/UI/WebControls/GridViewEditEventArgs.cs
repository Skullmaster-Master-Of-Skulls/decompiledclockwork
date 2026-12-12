using System;
using System.ComponentModel;
using System.Security.Permissions;

namespace System.Web.UI.WebControls
{
	// Token: 0x020005A2 RID: 1442
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class GridViewEditEventArgs : CancelEventArgs
	{
		// Token: 0x06004709 RID: 18185 RVA: 0x00123B45 File Offset: 0x00122B45
		public GridViewEditEventArgs(int newEditIndex)
		{
			this._newEditIndex = newEditIndex;
		}

		// Token: 0x1700117C RID: 4476
		// (get) Token: 0x0600470A RID: 18186 RVA: 0x00123B54 File Offset: 0x00122B54
		// (set) Token: 0x0600470B RID: 18187 RVA: 0x00123B5C File Offset: 0x00122B5C
		public int NewEditIndex
		{
			get
			{
				return this._newEditIndex;
			}
			set
			{
				this._newEditIndex = value;
			}
		}

		// Token: 0x04002A7F RID: 10879
		private int _newEditIndex;
	}
}
