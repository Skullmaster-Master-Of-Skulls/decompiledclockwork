using System;
using System.Collections;
using System.ComponentModel.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000364 RID: 868
	internal class NotifyIconDesigner : ComponentDesigner
	{
		// Token: 0x060023C2 RID: 9154 RVA: 0x000DFD50 File Offset: 0x000DDF50
		public override void InitializeNewComponent(IDictionary defaultValues)
		{
			base.InitializeNewComponent(defaultValues);
			NotifyIcon notifyIcon = (NotifyIcon)base.Component;
			notifyIcon.Visible = true;
		}

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x060023C3 RID: 9155 RVA: 0x000DFD77 File Offset: 0x000DDF77
		public override DesignerActionListCollection ActionLists
		{
			get
			{
				if (this._actionLists == null)
				{
					this._actionLists = new DesignerActionListCollection();
					this._actionLists.Add(new NotifyIconActionList(this));
				}
				return this._actionLists;
			}
		}

		// Token: 0x04001A39 RID: 6713
		private DesignerActionListCollection _actionLists;
	}
}
