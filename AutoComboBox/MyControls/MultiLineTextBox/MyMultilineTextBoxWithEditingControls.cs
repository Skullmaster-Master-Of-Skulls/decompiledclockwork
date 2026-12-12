using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using AutoComboBox.Properties;

namespace AutoComboBox.MyControls.MultiLineTextBox
{
	// Token: 0x02000042 RID: 66
	public partial class MyMultilineTextBoxWithEditingControls : UserControl
	{
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x0600025E RID: 606 RVA: 0x000140C4 File Offset: 0x000130C4
		// (set) Token: 0x0600025F RID: 607 RVA: 0x000140DC File Offset: 0x000130DC
		public int WhoAmIPid
		{
			get
			{
				return this.whoAmIPid;
			}
			set
			{
				this.whoAmIPid = value;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000260 RID: 608 RVA: 0x000140E8 File Offset: 0x000130E8
		// (set) Token: 0x06000261 RID: 609 RVA: 0x00014100 File Offset: 0x00013100
		public string WhoAmIName
		{
			get
			{
				return this.whoAmIName;
			}
			set
			{
				this.whoAmIName = value;
			}
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0001410A File Offset: 0x0001310A
		public MyMultilineTextBoxWithEditingControls()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0001412C File Offset: 0x0001312C
		private void btn_addNote_Click(object sender, EventArgs e)
		{
			MultiLineItem multiLineItem = new MultiLineItem("", this.whoAmIName, DateTime.Now);
			int num = this.txt.AddItem(multiLineItem);
			if (num >= 0)
			{
				this.txt.SelectedIndex = num;
			}
		}

		// Token: 0x06000264 RID: 612 RVA: 0x00014174 File Offset: 0x00013174
		public void SetReadOnly()
		{
			this.toolStrip1.Enabled = false;
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000265 RID: 613 RVA: 0x00014184 File Offset: 0x00013184
		public MyMultilineTextBox TextBox
		{
			get
			{
				return this.txt;
			}
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0001419C File Offset: 0x0001319C
		public void SetItems(string xml)
		{
			this.txt.SetItems(xml);
		}

		// Token: 0x06000267 RID: 615 RVA: 0x000141AC File Offset: 0x000131AC
		public string GetItemsAsXml()
		{
			return this.txt.GetItemsAsXml();
		}

		// Token: 0x06000268 RID: 616 RVA: 0x000141C9 File Offset: 0x000131C9
		public void Clear()
		{
			this.txt.Items.Clear();
			this.txt.Text = "";
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000269 RID: 617 RVA: 0x000141F0 File Offset: 0x000131F0
		// (set) Token: 0x0600026A RID: 618 RVA: 0x0001420D File Offset: 0x0001320D
		public string Caption
		{
			get
			{
				return this.lbl_caption.Text;
			}
			set
			{
				this.lbl_caption.Text = value;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600026B RID: 619 RVA: 0x00014220 File Offset: 0x00013220
		// (set) Token: 0x0600026C RID: 620 RVA: 0x0001423D File Offset: 0x0001323D
		public bool ReadOnly
		{
			get
			{
				return this.txt.Enabled;
			}
			set
			{
				this.txt.Enabled = !value;
			}
		}

		// Token: 0x0600026D RID: 621 RVA: 0x00014250 File Offset: 0x00013250
		public void SetHeight(int numLines)
		{
			Graphics graphics = this.txt.CreateGraphics();
			int num = Convert.ToInt32(graphics.MeasureString("aWqpIM", this.txt.Font).Height);
			int num2 = this.lbl_caption.Height + this.toolStrip1.Height + SystemInformation.Border3DSize.Height * 2;
			int num3 = num * numLines + num2;
			if (num3 > 0)
			{
				base.Height = num3;
			}
		}

		// Token: 0x0600026E RID: 622 RVA: 0x000142D8 File Offset: 0x000132D8
		private void btn_removeNote_Click(object sender, EventArgs e)
		{
			if (this.txt.SelectedIndex >= 0)
			{
				this.txt.RemoveItemAt(this.txt.SelectedIndex);
				this.txt.RefreshList();
			}
		}

		// Token: 0x0600026F RID: 623 RVA: 0x00014320 File Offset: 0x00013320
		private void btn_sort_Click(object sender, EventArgs e)
		{
			if (this.lastSortedAscending)
			{
				this.txt.SortDescending();
				this.lastSortedAscending = false;
			}
			else
			{
				this.txt.SortAscending();
				this.lastSortedAscending = true;
			}
		}

		// Token: 0x040001F2 RID: 498
		private int whoAmIPid;

		// Token: 0x040001F3 RID: 499
		private string whoAmIName;

		// Token: 0x040001F4 RID: 500
		private bool lastSortedAscending = true;
	}
}
