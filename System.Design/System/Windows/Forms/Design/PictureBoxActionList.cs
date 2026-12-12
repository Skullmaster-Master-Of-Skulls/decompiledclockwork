using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000320 RID: 800
	internal class PictureBoxActionList : DesignerActionList
	{
		// Token: 0x06001FC4 RID: 8132 RVA: 0x000C0C88 File Offset: 0x000BEE88
		public PictureBoxActionList(PictureBoxDesigner designer)
			: base(designer.Component)
		{
			this._designer = designer;
		}

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x06001FC5 RID: 8133 RVA: 0x000C0C9D File Offset: 0x000BEE9D
		// (set) Token: 0x06001FC6 RID: 8134 RVA: 0x000C0CAF File Offset: 0x000BEEAF
		public PictureBoxSizeMode SizeMode
		{
			get
			{
				return ((PictureBox)base.Component).SizeMode;
			}
			set
			{
				TypeDescriptor.GetProperties(base.Component)["SizeMode"].SetValue(base.Component, value);
			}
		}

		// Token: 0x06001FC7 RID: 8135 RVA: 0x000C0CD7 File Offset: 0x000BEED7
		public void ChooseImage()
		{
			EditorServiceContext.EditValue(this._designer, base.Component, "Image");
		}

		// Token: 0x06001FC8 RID: 8136 RVA: 0x000C0CF0 File Offset: 0x000BEEF0
		public override DesignerActionItemCollection GetSortedActionItems()
		{
			return new DesignerActionItemCollection
			{
				new DesignerActionMethodItem(this, "ChooseImage", SR.GetString("ChooseImageDisplayName"), SR.GetString("PropertiesCategoryName"), SR.GetString("ChooseImageDescription"), true),
				new DesignerActionPropertyItem("SizeMode", SR.GetString("SizeModeDisplayName"), SR.GetString("PropertiesCategoryName"), SR.GetString("SizeModeDescription"))
			};
		}

		// Token: 0x0400188F RID: 6287
		private PictureBoxDesigner _designer;
	}
}
