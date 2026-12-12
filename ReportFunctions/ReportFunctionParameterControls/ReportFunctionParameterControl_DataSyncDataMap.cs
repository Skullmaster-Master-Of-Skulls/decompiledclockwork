using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using AutoComboBox;
using DevComponents.DotNetBar;
using ReportFunctions.Properties;
using TechnoPro.ClockWork.ClockWorkMigration;
using TechnoPro.ClockWork.ClockWorkMigration.ctrls;
using UnivOleDb;

namespace ReportFunctions.ReportFunctionParameterControls
{
	// Token: 0x02000045 RID: 69
	public partial class ReportFunctionParameterControl_DataSyncDataMap : UserControl, iReportFunctionParameter
	{
		// Token: 0x0600042D RID: 1069 RVA: 0x0004A460 File Offset: 0x00049460
		public ReportFunctionParameterControl_DataSyncDataMap()
		{
			this.InitializeComponent();
			Control[] array = new Control[3];
			array[1] = this.clockWorkFieldChooser1;
			this.ctrls = array;
			this.listViewColumnSortings = new bool[this.listViewEx1.Columns.Count];
			for (int i = 0; i < this.listViewEx1.Columns.Count; i++)
			{
				this.listViewColumnSortings[i] = false;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (set) Token: 0x0600042E RID: 1070 RVA: 0x0004A4E7 File Offset: 0x000494E7
		public UnivDataAdapter Da
		{
			set
			{
				this.da = value;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600042F RID: 1071 RVA: 0x0004A4F4 File Offset: 0x000494F4
		public List<DynamicControl> AllClockWorkControls
		{
			get
			{
				if (this.allClockWorkControls == null && this.da != null)
				{
					this.allClockWorkControls = DynamicControl.LoadFromDatabase(this.da);
				}
				return this.allClockWorkControls;
			}
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x0004A537 File Offset: 0x00049537
		public void Initialize(UnivDataAdapter da)
		{
			this.da = da;
			this.allClockWorkControls = DynamicControl.LoadFromDatabase(da);
			this.clockWorkFieldChooser1.SetDataSource(this.allClockWorkControls);
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x0004A560 File Offset: 0x00049560
		// (set) Token: 0x06000432 RID: 1074 RVA: 0x0004A660 File Offset: 0x00049660
		public string Parameter
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (object obj in this.listViewEx1.Items)
				{
					ListViewItem listViewItem = (ListViewItem)obj;
					DataMap dataMap = (DataMap)listViewItem.Tag;
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(Environment.NewLine);
					}
					stringBuilder.Append(dataMap.ClockWorkControlId.ToString());
					stringBuilder.Append("=");
					stringBuilder.Append(dataMap.ExternalColName);
				}
				return stringBuilder.ToString();
			}
			set
			{
				List<DataMap> list = new List<DataMap>();
				string[] array = ReportFunction.SplitStringIntoNEWLINE_delimitered_parts(value, true);
				this.listViewEx1.Items.Clear();
				foreach (string text in array)
				{
					int num = text.IndexOf('=');
					if (num >= 0)
					{
						string text2 = text.Substring(0, num);
						int cid;
						if (!int.TryParse(text2, out cid))
						{
							cid = 0;
						}
						DynamicControl dynamicControl = this.AllClockWorkControls.Find((DynamicControl e) => e.ControlId == cid);
						string text3;
						if (dynamicControl != null)
						{
							text3 = dynamicControl.ControlCaption;
						}
						else
						{
							text3 = "";
						}
						ListViewItem listViewItem = new ListViewItem(text.Substring(num + 1));
						listViewItem.SubItems.Add(text3);
						listViewItem.SubItems.Add(cid.ToString());
						DataMap dataMap = new DataMap(listViewItem.Text, text3, cid, 0);
						listViewItem.Tag = dataMap;
						this.listViewEx1.Items.Add(listViewItem);
					}
				}
			}
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x0004A7A4 File Offset: 0x000497A4
		private void listViewEx1_SubItemClicked(object sender, SubItemClickEventArgs e)
		{
			Control control = this.ctrls[e.SubItem];
			if (control != null)
			{
				DataMap dataMap = (DataMap)e.Item.Tag;
				this.clockWorkFieldChooser1.SetCurrentDataMap(dataMap);
				this.listViewEx1.StartEditing(control, e.Item, e.SubItem, false);
			}
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x0004A804 File Offset: 0x00049804
		private void listViewEx1_SubItemEndEditing(object sender, SubItemClickEventArgs e)
		{
			int subItem = e.SubItem;
			if (subItem == 1)
			{
				if (this.clockWorkFieldChooser1.UserCancelled)
				{
					return;
				}
				DataMap currentDataMapFilledIn = this.clockWorkFieldChooser1.GetCurrentDataMapFilledIn();
				e.Item.Tag = currentDataMapFilledIn;
				e.Item.SubItems[1].Text = string.Format("{0} [cid={1},sn={2}]", currentDataMapFilledIn.ControlCaption, currentDataMapFilledIn.ClockWorkControlId.ToString(), currentDataMapFilledIn.ClockWorkScreenNum.ToString());
			}
			this.listViewEx1_SelectedIndexChanged(this.listViewEx1, new EventArgs());
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x0004A8A4 File Offset: 0x000498A4
		private void listViewEx1_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.listViewEx1.SelectedItems.Count > 0)
			{
				DataMap dataMap = (DataMap)this.listViewEx1.SelectedItems[0].Tag;
			}
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x0004A8EC File Offset: 0x000498EC
		public void SetColumnsToChooseFrom(string sqlCode)
		{
			string text = sqlCode.ToLower();
			int num = text.IndexOf("select");
			if (num >= 0)
			{
				string text2 = text.Substring(num + 6);
				int num2 = text2.IndexOf("from", num + 1);
				if (num2 > 0)
				{
					text2 = text2.Substring(0, num2);
					string[] array = text2.Split(new char[] { ',' });
					this.lv.Items.Clear();
					foreach (string text3 in array)
					{
						string text4 = text3.Trim();
						if (text4.Length > 0)
						{
							int num3 = text4.IndexOf('.');
							if (num3 > 0)
							{
								text4 = text4.Substring(num3 + 1);
							}
							int num4 = text4.IndexOf(" as ");
							if (num4 > 0)
							{
								text4 = text4.Substring(num4 + 4);
							}
							if (text4.IndexOf('@') < 0)
							{
								this.lv.Items.Add(text4);
							}
						}
					}
				}
			}
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x0004AA40 File Offset: 0x00049A40
		private void lv_DoubleClick(object sender, EventArgs e)
		{
			if (this.lv.SelectedItems.Count > 0)
			{
				string text = this.lv.SelectedItems[0].Text;
				this.AddExternalCol(text);
			}
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x0004AA8C File Offset: 0x00049A8C
		private void AddExternalCol(string selectedColName)
		{
			ListViewItem listViewItem = new ListViewItem(selectedColName);
			listViewItem.SubItems.Add("");
			listViewItem.SubItems.Add("");
			DataMap dataMap = new DataMap(selectedColName, "", 0, 0);
			listViewItem.Tag = dataMap;
			this.listViewEx1.Items.Add(listViewItem);
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x0004AAEC File Offset: 0x00049AEC
		private void toolStripButton1_Click(object sender, EventArgs e)
		{
			string userInput = InputBox.GetUserInput(this, "Add new report column", "Enter a new report column name", "");
			if (!string.IsNullOrEmpty(userInput))
			{
				string[] array = userInput.Split(new char[] { ',' });
				foreach (string text in array)
				{
					if (!string.IsNullOrEmpty(text))
					{
						this.AddExternalCol(text);
					}
				}
			}
		}

		// Token: 0x04000238 RID: 568
		private Control[] ctrls;

		// Token: 0x04000239 RID: 569
		private bool[] listViewColumnSortings;

		// Token: 0x0400023A RID: 570
		private List<DynamicControl> allClockWorkControls = null;

		// Token: 0x0400023B RID: 571
		private UnivDataAdapter da;
	}
}
