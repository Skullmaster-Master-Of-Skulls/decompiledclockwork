using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AutoComboBox.MyControls.CustomTableControls
{
	// Token: 0x02000028 RID: 40
	public partial class DroplistEditor : ColumnTypeEditorPanel
	{
		// Token: 0x06000119 RID: 281 RVA: 0x0000C035 File Offset: 0x0000B035
		public DroplistEditor(DroplistDef target)
			: this()
		{
			this.__target = target;
		}

		// Token: 0x0600011A RID: 282 RVA: 0x0000C047 File Offset: 0x0000B047
		private DroplistEditor()
		{
			this.InitializeComponent();
		}

		// Token: 0x0600011B RID: 283 RVA: 0x0000C060 File Offset: 0x0000B060
		private void DroplistEditor_Load(object sender, EventArgs e)
		{
			foreach (string text in this.__target.Selections)
			{
				this.list_Selections.Items.Add(text);
			}
		}

		// Token: 0x0600011C RID: 284 RVA: 0x0000C0A8 File Offset: 0x0000B0A8
		public override void save()
		{
			this.__target.Clear();
			foreach (object obj in this.list_Selections.Items)
			{
				string text = (string)obj;
				this.__target.Add(text);
			}
		}

		// Token: 0x0600011D RID: 285 RVA: 0x0000C128 File Offset: 0x0000B128
		private void tb_Add_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.addItem();
			}
		}

		// Token: 0x0600011E RID: 286 RVA: 0x0000C150 File Offset: 0x0000B150
		private void btn_Add_Click(object sender, EventArgs e)
		{
			this.addItem();
		}

		// Token: 0x0600011F RID: 287 RVA: 0x0000C15C File Offset: 0x0000B15C
		private void addItem()
		{
			string text = this.tb_Add.Text;
			if (string.IsNullOrEmpty(text))
			{
				this.tb_Add.Text = "";
			}
			else
			{
				ListBox.ObjectCollection items = this.list_Selections.Items;
				if (!items.Contains(text))
				{
					items.Add(text);
				}
				this.tb_Add.Text = "";
				this.tb_Add.Focus();
			}
		}

		// Token: 0x06000120 RID: 288 RVA: 0x0000C1D8 File Offset: 0x0000B1D8
		private void list_Selections_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Delete)
			{
				this.deleteItems();
			}
		}

		// Token: 0x06000121 RID: 289 RVA: 0x0000C200 File Offset: 0x0000B200
		private void btn_Remove_Click(object sender, EventArgs e)
		{
			this.deleteItems();
		}

		// Token: 0x06000122 RID: 290 RVA: 0x0000C20C File Offset: 0x0000B20C
		private void deleteItems()
		{
			ListBox.SelectedIndexCollection selectedIndices = this.list_Selections.SelectedIndices;
			ListBox.ObjectCollection items = this.list_Selections.Items;
			for (int i = selectedIndices.Count - 1; i >= 0; i--)
			{
				items.RemoveAt(selectedIndices[i]);
			}
		}

		// Token: 0x0400015D RID: 349
		private DroplistDef __target;
	}
}
