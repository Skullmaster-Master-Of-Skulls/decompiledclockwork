using System;
using System.ComponentModel.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000342 RID: 834
	internal class TabPageCollectionEditor : CollectionEditor
	{
		// Token: 0x06002125 RID: 8485 RVA: 0x000CAD94 File Offset: 0x000C8F94
		public TabPageCollectionEditor()
			: base(typeof(TabControl.TabPageCollection))
		{
		}

		// Token: 0x06002126 RID: 8486 RVA: 0x000CADA8 File Offset: 0x000C8FA8
		protected override object SetItems(object editValue, object[] value)
		{
			TabControl tabControl = base.Context.Instance as TabControl;
			if (tabControl != null)
			{
				tabControl.SuspendLayout();
			}
			object obj = base.SetItems(editValue, value);
			if (tabControl != null)
			{
				tabControl.ResumeLayout();
			}
			return obj;
		}

		// Token: 0x06002127 RID: 8487 RVA: 0x000CADE4 File Offset: 0x000C8FE4
		protected override object CreateInstance(Type itemType)
		{
			object obj = base.CreateInstance(itemType);
			TabPage tabPage = obj as TabPage;
			tabPage.UseVisualStyleBackColor = true;
			return tabPage;
		}
	}
}
