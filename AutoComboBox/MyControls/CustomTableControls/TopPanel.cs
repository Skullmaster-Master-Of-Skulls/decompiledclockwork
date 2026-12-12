using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AutoComboBox.MyControls.CustomTableControls
{
	// Token: 0x0200001C RID: 28
	public partial class TopPanel : UserControl
	{
		// Token: 0x060000A8 RID: 168 RVA: 0x00008482 File Offset: 0x00007482
		public TopPanel()
		{
			this.InitializeComponent();
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x0000849C File Offset: 0x0000749C
		public TextBox ColumnNameTextBox
		{
			get
			{
				return this.tb_ColumnName;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000AA RID: 170 RVA: 0x000084B4 File Offset: 0x000074B4
		public string ColumnName
		{
			get
			{
				return this.tb_ColumnName.Text;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000AB RID: 171 RVA: 0x000084D4 File Offset: 0x000074D4
		public ComboBox ColumnTypeComboBox
		{
			get
			{
				return this.cb_ColumnType;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000AC RID: 172 RVA: 0x000084EC File Offset: 0x000074EC
		public int SelectedColumnType
		{
			get
			{
				return this.cb_ColumnType.SelectedIndex;
			}
		}
	}
}
