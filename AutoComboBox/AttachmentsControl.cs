using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;

namespace AutoComboBox
{
	// Token: 0x02000046 RID: 70
	public partial class AttachmentsControl : UserControl
	{
		// Token: 0x06000299 RID: 665 RVA: 0x00015CF4 File Offset: 0x00014CF4
		public AttachmentsControl()
		{
			this.InitializeComponent();
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600029A RID: 666 RVA: 0x00015D10 File Offset: 0x00014D10
		// (set) Token: 0x0600029B RID: 667 RVA: 0x00015D28 File Offset: 0x00014D28
		public override string Text
		{
			get
			{
				return this.GetListViewItems();
			}
			set
			{
				this.SetListViewItems(value);
			}
		}

		// Token: 0x0600029C RID: 668 RVA: 0x00015D34 File Offset: 0x00014D34
		private string GetListViewItems()
		{
			string text = "";
			foreach (object obj in this.lv.Items)
			{
				ListViewItem listViewItem = (ListViewItem)obj;
				string text2 = (string)listViewItem.Tag;
				if (text.Length > 0)
				{
					text += "; ";
				}
				text += text2;
			}
			return text;
		}

		// Token: 0x0600029D RID: 669 RVA: 0x00015DE0 File Offset: 0x00014DE0
		public void SetListViewItems(string fileList)
		{
			if (fileList.Trim().Length < 1)
			{
				this.lv.Items.Clear();
			}
			else
			{
				char c = ((fileList.IndexOf(';') > 0) ? ';' : ',');
				string[] array = fileList.Split(new char[] { c });
				this.lv.BeginUpdate();
				this.lv.Items.Clear();
				foreach (string text in array)
				{
					string text2 = text.Replace("\"", "");
					ListViewItem listViewItem = new ListViewItem(Path.GetFileName(text2));
					listViewItem.ImageIndex = this.GetExtensionImageIndex(Path.GetExtension(text2).ToLower());
					listViewItem.Tag = text2;
					this.lv.Items.Add(listViewItem);
				}
				this.lv.EndUpdate();
			}
		}

		// Token: 0x0600029E RID: 670 RVA: 0x00015EE8 File Offset: 0x00014EE8
		private int GetExtensionImageIndex(string ext)
		{
			switch (ext)
			{
			case ".doc":
			case ".rtf":
			case ".txt":
				return 1;
			case ".pdf":
				return 4;
			case ".xls":
			case ".xlsx":
				return 0;
			case ".htm":
			case ".html":
				return 3;
			}
			return 2;
		}

		// Token: 0x0600029F RID: 671 RVA: 0x00015FC2 File Offset: 0x00014FC2
		private void openToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.OpenSelectedAttachment();
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x00015FCC File Offset: 0x00014FCC
		private void OpenSelectedAttachment()
		{
			ListViewItem listViewItem = ((this.lv.SelectedItems.Count == 1) ? this.lv.SelectedItems[0] : null);
			if (listViewItem != null)
			{
				string text = (string)listViewItem.Tag;
				try
				{
					Process.Start(text);
				}
				catch (Exception ex)
				{
					MessageBox.Show(text + ": " + ex.ToString());
				}
			}
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x00016050 File Offset: 0x00015050
		private void removeToolStripMenuItem_Click(object sender, EventArgs e)
		{
			ListViewItem listViewItem = ((this.lv.SelectedItems.Count == 1) ? this.lv.SelectedItems[0] : null);
			if (listViewItem != null)
			{
				this.RemoveItem(listViewItem);
			}
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x00016098 File Offset: 0x00015098
		private void RemoveItem(ListViewItem lvi)
		{
			this.lv.Items.Remove(lvi);
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x000160AD File Offset: 0x000150AD
		private void attachNewFileToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.Attach();
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x000160B8 File Offset: 0x000150B8
		public void Attach()
		{
			DialogResult dialogResult = this.openFileDialog1.ShowDialog(this);
			if (dialogResult == DialogResult.OK)
			{
				ListViewItem listViewItem = new ListViewItem(Path.GetFileName(this.openFileDialog1.FileName));
				listViewItem.Tag = this.openFileDialog1.FileName;
				listViewItem.ImageIndex = this.GetExtensionImageIndex(Path.GetExtension(this.openFileDialog1.FileName).ToLower());
				this.lv.Items.Add(listViewItem);
				this.UnselectAllItems(this.lv);
				listViewItem.Selected = true;
				this.lv.EnsureVisible(listViewItem.Index);
			}
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x00016168 File Offset: 0x00015168
		private void UnselectAllItems(ListView lv)
		{
			foreach (object obj in lv.Items)
			{
				ListViewItem listViewItem = (ListViewItem)obj;
				listViewItem.Selected = false;
			}
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x000161D0 File Offset: 0x000151D0
		private void contextMenuStrip1_Layout(object sender, LayoutEventArgs e)
		{
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x000161D4 File Offset: 0x000151D4
		private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
		{
			bool flag = this.lv.SelectedItems.Count == 1;
			this.openToolStripMenuItem.Enabled = flag;
			this.removeToolStripMenuItem.Enabled = flag;
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x00016210 File Offset: 0x00015210
		private void lv_DoubleClick(object sender, EventArgs e)
		{
			this.OpenSelectedAttachment();
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0001621C File Offset: 0x0001521C
		private void copyFilenameToolStripMenuItem_Click(object sender, EventArgs e)
		{
			ListViewItem listViewItem = ((this.lv.SelectedItems.Count == 1) ? this.lv.SelectedItems[0] : null);
			if (listViewItem != null)
			{
				string text = (string)listViewItem.Tag;
				Clipboard.SetText(text);
			}
		}

		// Token: 0x060002AA RID: 682 RVA: 0x00016270 File Offset: 0x00015270
		private void lv_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.OpenSelectedAttachment();
			}
		}
	}
}
