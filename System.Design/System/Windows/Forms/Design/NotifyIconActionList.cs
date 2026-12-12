using System;
using System.ComponentModel.Design;
using System.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000365 RID: 869
	internal class NotifyIconActionList : DesignerActionList
	{
		// Token: 0x060023C5 RID: 9157 RVA: 0x000DFDA4 File Offset: 0x000DDFA4
		public NotifyIconActionList(NotifyIconDesigner designer)
			: base(designer.Component)
		{
			this._designer = designer;
		}

		// Token: 0x060023C6 RID: 9158 RVA: 0x000DFDB9 File Offset: 0x000DDFB9
		public void ChooseIcon()
		{
			EditorServiceContext.EditValue(this._designer, base.Component, "Icon");
		}

		// Token: 0x060023C7 RID: 9159 RVA: 0x000DFDD4 File Offset: 0x000DDFD4
		public override DesignerActionItemCollection GetSortedActionItems()
		{
			return new DesignerActionItemCollection
			{
				new DesignerActionMethodItem(this, "ChooseIcon", SR.GetString("ChooseIconDisplayName"), true)
			};
		}

		// Token: 0x04001A3A RID: 6714
		private NotifyIconDesigner _designer;
	}
}
