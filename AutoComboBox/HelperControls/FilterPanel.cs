using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AutoComboBox.HelperControls
{
	// Token: 0x020000ED RID: 237
	public partial class FilterPanel : UserControl
	{
		// Token: 0x0600096B RID: 2411 RVA: 0x00049DBD File Offset: 0x00048DBD
		public FilterPanel()
		{
			this.InitializeComponent();
		}

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x0600096C RID: 2412 RVA: 0x00049DE0 File Offset: 0x00048DE0
		// (remove) Token: 0x0600096D RID: 2413 RVA: 0x00049E1C File Offset: 0x00048E1C
		public event FilterPanel.FilterEventHandler OnFilter;

		// Token: 0x0600096E RID: 2414 RVA: 0x00049E58 File Offset: 0x00048E58
		public void Init(DataView dv, string[] colsToFilterBy)
		{
			this.dv = dv;
			int num = 3;
			DataTable table = dv.Table;
			int num2 = 0;
			foreach (string text in colsToFilterBy)
			{
				string text2;
				if (text.Length > 0 && text[text.Length - 1] == '_')
				{
					text2 = text.Substring(0, text.Length - 1);
				}
				else
				{
					text2 = text;
				}
				if (table.Columns.Contains(text2))
				{
					AutoComboBox autoComboBox = new AutoComboBox();
					DataTable dataTable = dv.ToTable(true, new string[] { text2 });
					DataRow dataRow = dataTable.NewRow();
					dataTable.Rows.InsertAt(dataRow, 0);
					autoComboBox.DataSource = dataTable;
					autoComboBox.DisplayMember = text2;
					autoComboBox.Tag = text;
					Label label = new Label();
					label.Text = text2;
					this.p_filters.Controls.Add(autoComboBox);
					autoComboBox.Left = num;
					autoComboBox.Top = 3;
					this.p_filters.Controls.Add(label);
					label.Left = num;
					label.Top = autoComboBox.Top + autoComboBox.Height + 1;
					label.Font = this.lbl.Font;
					num += autoComboBox.Width + 5;
					if (num2 == 0)
					{
						num2 = label.Top + label.Height + 2 + SystemInformation.HorizontalScrollBarHeight;
					}
					autoComboBox.TextChanged += this.cmb_TextChanged;
					autoComboBox.UserSelectedSomething += this.cmb_UserSelectedSomething;
				}
			}
			if (num2 > 0 && num2 != base.Height)
			{
				base.Height = num2;
			}
			if (this.p_filters.Controls.Count < 2)
			{
				base.Visible = false;
			}
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x0004A078 File Offset: 0x00049078
		private void cmb_UserSelectedSomething(object sender)
		{
			this.Filter();
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x0004A082 File Offset: 0x00049082
		private void cmb_TextChanged(object sender, EventArgs e)
		{
			this.Filter();
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x0004A08C File Offset: 0x0004908C
		private void Filter()
		{
			if (!this.ignoreFilter)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (object obj in this.p_filters.Controls)
				{
					Control control = (Control)obj;
					if (control is AutoComboBox)
					{
						AutoComboBox autoComboBox = (AutoComboBox)control;
						string text = (string)autoComboBox.Tag;
						this.AddFilter(ref stringBuilder, autoComboBox, text);
					}
				}
				this.Filter(stringBuilder.ToString());
			}
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x0004A154 File Offset: 0x00049154
		private void AddFilter(ref StringBuilder sb, AutoComboBox cmb, string colname0)
		{
			string text = cmb.Text;
			if (text.Length > 0)
			{
				bool flag;
				string text2;
				if (colname0[colname0.Length - 1] == '_')
				{
					flag = true;
					text2 = colname0.Substring(0, colname0.Length - 1);
				}
				else
				{
					flag = false;
					text2 = colname0;
				}
				DataColumn dataColumn = this.dv.Table.Columns[text2];
				if (dataColumn != null)
				{
					if (sb.Length > 0)
					{
						sb.Append(" AND ");
					}
					sb.Append(text2);
					if (dataColumn.DataType == typeof(string))
					{
						if (flag)
						{
							sb.Append(" LIKE '%" + text + "%'");
						}
						else
						{
							sb.Append(" LIKE '" + text + "%'");
						}
					}
					else
					{
						sb.Append("='" + text + "'");
					}
				}
			}
		}

		// Token: 0x06000973 RID: 2419 RVA: 0x0004A27C File Offset: 0x0004927C
		private void button1_Click(object sender, EventArgs e)
		{
			this.ignoreFilter = true;
			foreach (object obj in this.p_filters.Controls)
			{
				Control control = (Control)obj;
				if (control is AutoComboBox)
				{
					AutoComboBox autoComboBox = (AutoComboBox)control;
					autoComboBox.Text = "";
				}
			}
			this.Filter("");
			this.ignoreFilter = false;
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x0004A324 File Offset: 0x00049324
		private void Filter(string filter)
		{
			if (this.OnFilter != null)
			{
				this.OnFilter(this, new EventArgs(), filter);
			}
		}

		// Token: 0x040006D5 RID: 1749
		private DataView dv;

		// Token: 0x040006D7 RID: 1751
		private bool ignoreFilter = false;

		// Token: 0x020000EE RID: 238
		// (Invoke) Token: 0x06000978 RID: 2424
		public delegate void FilterEventHandler(object sender, EventArgs e, string filter);
	}
}
