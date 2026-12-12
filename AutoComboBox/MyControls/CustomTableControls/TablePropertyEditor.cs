using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Serialization;

namespace AutoComboBox.MyControls.CustomTableControls
{
	// Token: 0x0200001D RID: 29
	public partial class TablePropertyEditor : UserControl
	{
		// Token: 0x060000AF RID: 175 RVA: 0x000087EE File Offset: 0x000077EE
		public TablePropertyEditor()
		{
			this.__tp = new TableProperty();
			this.InitializeComponent();
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00008828 File Offset: 0x00007828
		public TablePropertyEditor(TableProperty TableProperty)
		{
			this.__tp = TableProperty;
			this.InitializeComponent();
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00008860 File Offset: 0x00007860
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x0000887D File Offset: 0x0000787D
		public string XmlDefinition
		{
			get
			{
				return this.__tp.XmlDefinition;
			}
			set
			{
			}
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00008880 File Offset: 0x00007880
		private DialogResult showEditorDialog(ColumnDefinition colDef, bool showApply)
		{
			ColumnDefinitionUIEditorForm columnDefinitionUIEditorForm = new ColumnDefinitionUIEditorForm(colDef, this.__existedColumnNames, showApply);
			return columnDefinitionUIEditorForm.ShowDialog();
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x000088A8 File Offset: 0x000078A8
		private void btn_Add_Click(object sender, EventArgs e)
		{
			ColumnDefinition columnDefinition = new ColumnDefinition();
			if (this.showEditorDialog(columnDefinition, false) == DialogResult.OK)
			{
				this.list_Columns.Items.Add(columnDefinition);
				this.__tp.Add(columnDefinition);
			}
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x000088F0 File Offset: 0x000078F0
		private void list_DoubleClicked(object sender, EventArgs e)
		{
			int selectedIndex = this.list_Columns.SelectedIndex;
			if (selectedIndex != -1)
			{
				ColumnDefinition columnDefinition = this.list_Columns.Items[selectedIndex] as ColumnDefinition;
				if (columnDefinition != null)
				{
					this.showEditorDialog(columnDefinition, true);
				}
				this.list_Columns.Items[selectedIndex] = this.list_Columns.Items[selectedIndex];
			}
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00008961 File Offset: 0x00007961
		private void btn_Remove_Click(object sender, EventArgs e)
		{
			this.DeleteSelected();
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0000896C File Offset: 0x0000796C
		private void list_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Delete)
			{
				this.DeleteSelected();
			}
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00008994 File Offset: 0x00007994
		public void DeleteSelected()
		{
			ListBox.SelectedIndexCollection selectedIndices = this.list_Columns.SelectedIndices;
			for (int i = selectedIndices.Count - 1; i >= 0; i--)
			{
				this.list_Columns.Items.RemoveAt(selectedIndices[i]);
			}
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x000089E4 File Offset: 0x000079E4
		private void list_MouseHover(object sender, EventArgs args)
		{
			Point point = this.list_Columns.PointToScreen(new Point(0, 0));
			Point position = Cursor.Position;
			Point point2 = new Point(position.X - point.X, position.Y - point.Y);
			int num = this.list_Columns.IndexFromPoint(point2);
			if (num != -1)
			{
				try
				{
					ColumnDefinition columnDefinition = this.list_Columns.Items[num] as ColumnDefinition;
					ColumnTypeDef columnType = columnDefinition.ColumnType;
					MemoryStream memoryStream = new MemoryStream();
					XmlSerializer xmlSerializer = new XmlSerializer(typeof(ColumnTypeDef));
					XmlTextWriter xmlTextWriter = new XmlTextWriter(memoryStream, Encoding.UTF8);
					xmlTextWriter.Formatting = Formatting.Indented;
					xmlSerializer.Serialize(xmlTextWriter, columnType);
					memoryStream = (MemoryStream)xmlTextWriter.BaseStream;
					string @string = new UTF8Encoding().GetString(memoryStream.ToArray());
					this.ToolTip1.Show(@string, this, point2);
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.StackTrace);
				}
			}
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00008B08 File Offset: 0x00007B08
		private void list_MouseClick(object sender, MouseEventArgs args)
		{
			this.ToolTip1.Hide(this);
		}

		// Token: 0x0400012B RID: 299
		private TableProperty __tp;

		// Token: 0x0400012C RID: 300
		private Dictionary<string, string> __existedColumnNames = new Dictionary<string, string>();

		// Token: 0x0400012D RID: 301
		private ToolTip ToolTip1 = new ToolTip();
	}
}
