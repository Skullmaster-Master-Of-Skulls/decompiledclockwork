using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;

namespace AutoComboBox.InputDialogControls.TableFilters
{
	// Token: 0x020000AE RID: 174
	public partial class TableFilterControl : UserControl
	{
		// Token: 0x0600067C RID: 1660 RVA: 0x0003437D File Offset: 0x0003337D
		public TableFilterControl()
		{
			this.InitializeComponent();
			this.dataSource = null;
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x0003439D File Offset: 0x0003339D
		public TableFilterControl(object dataSource)
		{
			this.InitializeComponent();
			this.DataSource = dataSource;
		}

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x0600067E RID: 1662 RVA: 0x000343C0 File Offset: 0x000333C0
		// (remove) Token: 0x0600067F RID: 1663 RVA: 0x000343FC File Offset: 0x000333FC
		public event EventHandler RemoveItem;

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06000680 RID: 1664 RVA: 0x00034438 File Offset: 0x00033438
		// (remove) Token: 0x06000681 RID: 1665 RVA: 0x00034474 File Offset: 0x00033474
		public event EventHandler AddItem;

		// Token: 0x06000682 RID: 1666 RVA: 0x000344B0 File Offset: 0x000334B0
		private void TableFilterControl_Load(object sender, EventArgs e)
		{
			string[] names = Enum.GetNames(typeof(TableFilterComparerType));
			this.cmb_comparerType.BeginUpdate();
			foreach (string text in names)
			{
				string text2 = text.Replace('_', ' ');
				this.cmb_comparerType.Items.Add(text2);
			}
			this.cmb_comparerType.EndUpdate();
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000683 RID: 1667 RVA: 0x00034528 File Offset: 0x00033528
		// (set) Token: 0x06000684 RID: 1668 RVA: 0x00034540 File Offset: 0x00033540
		public object DataSource
		{
			get
			{
				return this.dataSource;
			}
			set
			{
				this.dataSource = value;
				this.cmb_cols.BeginUpdate();
				this.cmb_cols.Items.Clear();
				DataView dataView;
				if (this.dataSource is DataTable)
				{
					dataView = ((DataTable)this.dataSource).DefaultView;
				}
				else if (this.dataSource is DataView)
				{
					dataView = (DataView)this.dataSource;
				}
				else
				{
					dataView = null;
				}
				if (dataView != null)
				{
					foreach (object obj in dataView.Table.Columns)
					{
						DataColumn dataColumn = (DataColumn)obj;
						this.cmb_cols.Items.Add(dataColumn.ColumnName);
					}
				}
				this.cmb_cols.EndUpdate();
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000685 RID: 1669 RVA: 0x00034648 File Offset: 0x00033648
		// (set) Token: 0x06000686 RID: 1670 RVA: 0x00034768 File Offset: 0x00033768
		public TableFilter TableFilter
		{
			get
			{
				string text;
				if (this.cmb_cols.SelectedItem != null)
				{
					text = (string)this.cmb_cols.SelectedItem;
				}
				else
				{
					text = "";
				}
				TableFilterComparerType tableFilterComparerType;
				if (this.cmb_comparerType.SelectedItem != null)
				{
					string text2 = (string)this.cmb_comparerType.SelectedItem;
					string text3 = text2.Replace(' ', '_');
					tableFilterComparerType = TableFilterComparerType.Equals;
					foreach (object obj in Enum.GetValues(typeof(TableFilterComparerType)))
					{
						TableFilterComparerType tableFilterComparerType2 = (TableFilterComparerType)obj;
						string text4 = tableFilterComparerType2.ToString();
						if (text3.CompareTo(text4) == 0)
						{
							tableFilterComparerType = tableFilterComparerType2;
							break;
						}
					}
				}
				else
				{
					tableFilterComparerType = TableFilterComparerType.Equals;
				}
				string text5 = this.txt_val.Text;
				return new TableFilter(text, tableFilterComparerType, text5);
			}
			set
			{
				this.SelectComboItem(this.cmb_cols, value.ColName);
				string text = value.ComparerType.ToString().Replace('_', ' ');
				this.SelectComboItem(this.cmb_comparerType, text);
				this.txt_val.Text = value.Val;
			}
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x000347C4 File Offset: 0x000337C4
		private void SelectComboItem(ComboBoxEx cmb, string val)
		{
			foreach (object obj in cmb.Items)
			{
				string text = (string)obj;
				if (text.CompareTo(val) == 0)
				{
					cmb.SelectedItem = text;
					break;
				}
			}
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x00034840 File Offset: 0x00033840
		private void btn_add_Click(object sender, EventArgs e)
		{
			if (this.AddItem != null)
			{
				this.AddItem(this, new EventArgs());
			}
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x00034870 File Offset: 0x00033870
		private void btn_remove_Click(object sender, EventArgs e)
		{
			if (this.RemoveItem != null)
			{
				this.RemoveItem(this, new EventArgs());
			}
		}

		// Token: 0x04000520 RID: 1312
		private object dataSource;
	}
}
