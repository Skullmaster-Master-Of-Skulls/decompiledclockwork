using System;
using System.ComponentModel.Design;
using System.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000307 RID: 775
	internal class ListControlUnboundActionList : DesignerActionList
	{
		// Token: 0x06001EB0 RID: 7856 RVA: 0x000B7B75 File Offset: 0x000B5D75
		public ListControlUnboundActionList(ComponentDesigner designer)
			: base(designer.Component)
		{
			this._designer = designer;
		}

		// Token: 0x06001EB1 RID: 7857 RVA: 0x000B7B8A File Offset: 0x000B5D8A
		public void InvokeItemsDialog()
		{
			EditorServiceContext.EditValue(this._designer, base.Component, "Items");
		}

		// Token: 0x06001EB2 RID: 7858 RVA: 0x000B7BA4 File Offset: 0x000B5DA4
		public override DesignerActionItemCollection GetSortedActionItems()
		{
			return new DesignerActionItemCollection
			{
				new DesignerActionMethodItem(this, "InvokeItemsDialog", SR.GetString("ListControlUnboundActionListEditItemsDisplayName"), SR.GetString("ItemsCategoryName"), SR.GetString("ListControlUnboundActionListEditItemsDescription"), true)
			};
		}

		// Token: 0x040017D4 RID: 6100
		private ComponentDesigner _designer;
	}
}
