using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using AutoComboBox.MyControls;
using DevComponents.DotNetBar;
using EncryptionClassLibrary;
using UnivOleDb;

namespace DynamicScreens.CustomControls
{
	// Token: 0x02000019 RID: 25
	public partial class DynamicControlChooser : UserControl, MyDynamicControl
	{
		// Token: 0x060001A0 RID: 416 RVA: 0x000168AE File Offset: 0x000158AE
		public DynamicControlChooser()
		{
			this.InitializeComponent();
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x000168D0 File Offset: 0x000158D0
		public object ReportObject
		{
			get
			{
				return this.ToString();
			}
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x000168E8 File Offset: 0x000158E8
		public void Initialize(UnivDataAdapter da, TripleDESEncryptionClass tripleDES, bool showDisabledForms, string defaultSelectedCids, params int[] formTypesToShow)
		{
			this.Initialize(da, tripleDES, showDisabledForms, defaultSelectedCids, false, formTypesToShow);
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x000168FC File Offset: 0x000158FC
		public void Initialize(UnivDataAdapter da, TripleDESEncryptionClass tripleDES, bool showDisabledForms, string defaultSelectedCids, bool showAccommodations, params int[] formTypesToShow)
		{
			showAccommodations = formTypesToShow.Length == 1 && formTypesToShow[0] == -1;
			this.da = da;
			this.tripleDES = tripleDES;
			string[] array = defaultSelectedCids.Split(new char[] { ',' });
			this.defaultCids = new List<int>();
			foreach (string text in array)
			{
				string text2 = text.Trim();
				if (text2.Length > 0)
				{
					int num;
					try
					{
						num = int.Parse(text2);
					}
					catch
					{
						num = 0;
					}
					if (num > 0)
					{
						this.defaultCids.Add(num);
					}
				}
			}
			string text3 = "";
			foreach (int num2 in formTypesToShow)
			{
				if (text3.Length > 0)
				{
					text3 += ",";
				}
				text3 += num2.ToString();
			}
			da.SelectCommand.CommandText = "SELECT s.screennum,s.description,dsc.controlid,dc.controlcaption,dc.controlcode,dc.setting4string FROM screens s LEFT JOIN dynamicscreencontrols dsc ON dsc.screennum=s.screennum LEFT JOIN dynamiccontrols dc ON dc.controlid=dsc.controlid WHERE ((s.screennum=4 AND @showaccommodationsform=1) OR (NOT s.screennum=4 AND s.typecode IN (SELECT orderid AS typecode FROM splitorderids(@stypes,',')))) AND (@includedisabled=1 OR s.isactive=1) AND NOT dc.controlcode IN (SELECT controlcode FROM dynamicscreennondatacontrols) ORDER BY s.description,dsc.ordernum,dc.controlcaption";
			da.SelectCommand.Parameters.Clear();
			da.SelectCommand.Parameters.Add("@includedisabled", showDisabledForms);
			da.SelectCommand.Parameters.Add("@stypes", text3);
			da.SelectCommand.Parameters.Add("@showaccommodationsform", showAccommodations);
			this.controlsTable = new DataTable();
			string text4;
			da.Fill(this.controlsTable, out text4);
			if (text4 != null && text4.Length > 0)
			{
				MessageBox.Show(text4);
			}
			this.ToScreen();
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00016AE4 File Offset: 0x00015AE4
		private void ToScreen()
		{
			this.tv.BeginUpdate();
			this.tv.Nodes.Clear();
			int num = -1;
			TreeNode treeNode = null;
			foreach (object obj in this.controlsTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				int num2 = (int)dataRow["screennum"];
				if (num2 != num)
				{
					treeNode = new TreeNode(dataRow["description"].ToString());
					treeNode.Tag = num2;
					this.tv.Nodes.Add(treeNode);
					num = num2;
				}
				int num3 = ((dataRow["controlid"] != DBNull.Value) ? ((int)dataRow["controlid"]) : 0);
				if (num3 > 0)
				{
					TreeNode treeNode2 = new TreeNode(dataRow["controlcaption"].ToString());
					treeNode2.Tag = num3;
					if (this.defaultCids.Contains(num3))
					{
						treeNode2.Checked = true;
					}
					treeNode.Nodes.Add(treeNode2);
				}
			}
			this.tv.EndUpdate();
			if (this.tv.Nodes.Count == 1)
			{
				this.tv.Nodes[0].ExpandAll();
			}
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00016CA8 File Offset: 0x00015CA8
		public void SetSelectedControlIdsStringCommaSeparated(string controlIds)
		{
			this.ignoreCheckedChanged = true;
			List<int> list = new List<int>();
			string[] array = controlIds.Split(new char[] { ',' });
			foreach (string text in array)
			{
				try
				{
					if (text.Trim().Length > 0)
					{
						list.Add(int.Parse(text));
					}
				}
				catch
				{
				}
			}
			List<TreeNode> list2 = new List<TreeNode>();
			foreach (object obj in this.tv.Nodes)
			{
				TreeNode treeNode = (TreeNode)obj;
				foreach (object obj2 in treeNode.Nodes)
				{
					TreeNode treeNode2 = (TreeNode)obj2;
					int num = (int)treeNode2.Tag;
					treeNode2.Checked = list.Contains(num);
					if (!list2.Contains(treeNode))
					{
						list2.Add(treeNode);
					}
				}
			}
			foreach (TreeNode treeNode in list2)
			{
				TreeNode treeNode;
				treeNode.Expand();
			}
			list2.Clear();
			this.ignoreCheckedChanged = false;
			this.RefreshSelectedSummary();
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x00016E94 File Offset: 0x00015E94
		public bool FilledIn
		{
			get
			{
				string text = this.ToString();
				return text.Length > 0;
			}
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00016EB8 File Offset: 0x00015EB8
		public new string ToString()
		{
			return this.GetSelectedControlIdsStringCommaSeparated();
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00016ED0 File Offset: 0x00015ED0
		public void FromString(string s)
		{
			this.SetSelectedControlIdsStringCommaSeparated(s);
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00016EDC File Offset: 0x00015EDC
		public List<string> GetSelectedCidCommaDescriptions()
		{
			List<string> list = new List<string>();
			foreach (object obj in this.tv.Nodes)
			{
				TreeNode treeNode = (TreeNode)obj;
				foreach (object obj2 in treeNode.Nodes)
				{
					TreeNode treeNode2 = (TreeNode)obj2;
					if (treeNode2.Checked)
					{
						int num = (int)treeNode2.Tag;
						string text = treeNode2.Text;
						list.Add(num.ToString() + "," + text);
					}
				}
			}
			return list;
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00016FF8 File Offset: 0x00015FF8
		private void RefreshSelectedSummary()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in this.tv.Nodes)
			{
				TreeNode treeNode = (TreeNode)obj;
				foreach (object obj2 in treeNode.Nodes)
				{
					TreeNode treeNode2 = (TreeNode)obj2;
					if (treeNode2.Checked)
					{
						string text = treeNode2.Text;
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append(Environment.NewLine);
						}
						stringBuilder.AppendFormat("• {0}", text);
					}
				}
			}
			this.txt_selected.Text = stringBuilder.ToString();
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00017120 File Offset: 0x00016120
		public List<int> GetSelectedControlIds()
		{
			List<int> list = new List<int>();
			foreach (object obj in this.tv.Nodes)
			{
				TreeNode treeNode = (TreeNode)obj;
				foreach (object obj2 in treeNode.Nodes)
				{
					TreeNode treeNode2 = (TreeNode)obj2;
					if (treeNode2.Checked)
					{
						int num = (int)treeNode2.Tag;
						list.Add(num);
					}
				}
			}
			return list;
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00017220 File Offset: 0x00016220
		public string GetSelectedControlIdsStringCommaSeparated()
		{
			List<int> selectedControlIds = this.GetSelectedControlIds();
			StringBuilder stringBuilder = new StringBuilder();
			foreach (int num in selectedControlIds)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append(num.ToString());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060001AD RID: 429 RVA: 0x000172B8 File Offset: 0x000162B8
		private void tv_AfterCheck(object sender, TreeViewEventArgs e)
		{
			bool @checked = e.Node.Checked;
			foreach (object obj in e.Node.Nodes)
			{
				TreeNode treeNode = (TreeNode)obj;
				treeNode.Checked = @checked;
			}
			e.Node.Expand();
			if (!this.ignoreCheckedChanged)
			{
				this.RefreshSelectedSummary();
			}
		}

		// Token: 0x04000132 RID: 306
		private TripleDESEncryptionClass tripleDES;

		// Token: 0x04000133 RID: 307
		private UnivDataAdapter da;

		// Token: 0x04000134 RID: 308
		private DataTable controlsTable;

		// Token: 0x04000135 RID: 309
		private List<int> defaultCids;

		// Token: 0x04000136 RID: 310
		private bool ignoreCheckedChanged = false;
	}
}
