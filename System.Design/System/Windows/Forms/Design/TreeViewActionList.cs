using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000369 RID: 873
	internal class TreeViewActionList : DesignerActionList
	{
		// Token: 0x060023D8 RID: 9176 RVA: 0x000E000C File Offset: 0x000DE20C
		public TreeViewActionList(TreeViewDesigner designer)
			: base(designer.Component)
		{
			this._designer = designer;
		}

		// Token: 0x060023D9 RID: 9177 RVA: 0x000E0021 File Offset: 0x000DE221
		public void InvokeNodesDialog()
		{
			EditorServiceContext.EditValue(this._designer, base.Component, "Nodes");
		}

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x060023DA RID: 9178 RVA: 0x000E003A File Offset: 0x000DE23A
		// (set) Token: 0x060023DB RID: 9179 RVA: 0x000E004C File Offset: 0x000DE24C
		public ImageList ImageList
		{
			get
			{
				return ((TreeView)base.Component).ImageList;
			}
			set
			{
				TypeDescriptor.GetProperties(base.Component)["ImageList"].SetValue(base.Component, value);
			}
		}

		// Token: 0x060023DC RID: 9180 RVA: 0x000E0070 File Offset: 0x000DE270
		public override DesignerActionItemCollection GetSortedActionItems()
		{
			return new DesignerActionItemCollection
			{
				new DesignerActionMethodItem(this, "InvokeNodesDialog", SR.GetString("InvokeNodesDialogDisplayName"), SR.GetString("PropertiesCategoryName"), SR.GetString("InvokeNodesDialogDescription"), true),
				new DesignerActionPropertyItem("ImageList", SR.GetString("ImageListDisplayName"), SR.GetString("PropertiesCategoryName"), SR.GetString("ImageListDescription"))
			};
		}

		// Token: 0x04001A41 RID: 6721
		private TreeViewDesigner _designer;
	}
}
