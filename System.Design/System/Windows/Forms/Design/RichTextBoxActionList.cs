using System;
using System.ComponentModel.Design;
using System.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000326 RID: 806
	internal class RichTextBoxActionList : DesignerActionList
	{
		// Token: 0x06001FDD RID: 8157 RVA: 0x000C11EB File Offset: 0x000BF3EB
		public RichTextBoxActionList(RichTextBoxDesigner designer)
			: base(designer.Component)
		{
			this._designer = designer;
		}

		// Token: 0x06001FDE RID: 8158 RVA: 0x000C1200 File Offset: 0x000BF400
		public void EditLines()
		{
			EditorServiceContext.EditValue(this._designer, base.Component, "Lines");
		}

		// Token: 0x06001FDF RID: 8159 RVA: 0x000C121C File Offset: 0x000BF41C
		public override DesignerActionItemCollection GetSortedActionItems()
		{
			return new DesignerActionItemCollection
			{
				new DesignerActionMethodItem(this, "EditLines", SR.GetString("EditLinesDisplayName"), SR.GetString("LinksCategoryName"), SR.GetString("EditLinesDescription"), true)
			};
		}

		// Token: 0x04001898 RID: 6296
		private RichTextBoxDesigner _designer;
	}
}
