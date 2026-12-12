using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using AutoComboBox.Properties;
using DevComponents.DotNetBar.Controls;

namespace AutoComboBox.MyControls
{
	// Token: 0x02000009 RID: 9
	public partial class SearchControl : UserControl
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600001F RID: 31 RVA: 0x000030DC File Offset: 0x000020DC
		// (remove) Token: 0x06000020 RID: 32 RVA: 0x00003118 File Offset: 0x00002118
		public event SearchControl.SearchRequestHandler SearchRequested;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000021 RID: 33 RVA: 0x00003154 File Offset: 0x00002154
		// (remove) Token: 0x06000022 RID: 34 RVA: 0x00003190 File Offset: 0x00002190
		public event SearchControl.SearchGotoResultHandler SearchGotoResultRequested;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000023 RID: 35 RVA: 0x000031CC File Offset: 0x000021CC
		// (remove) Token: 0x06000024 RID: 36 RVA: 0x00003208 File Offset: 0x00002208
		public event EventHandler CloseRequested;

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00003244 File Offset: 0x00002244
		// (set) Token: 0x06000026 RID: 38 RVA: 0x0000325C File Offset: 0x0000225C
		public List<SearchMatchResult> Results
		{
			get
			{
				return this.results;
			}
			set
			{
				this.results = value;
				this.currentResultsIndex = 0;
				this.UpdateGuiWithResults();
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00003274 File Offset: 0x00002274
		public SearchControl()
		{
			this.currentResultsIndex = 0;
			this.results = new List<SearchMatchResult>();
			this.InitializeComponent();
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000032A0 File Offset: 0x000022A0
		private void UpdateGuiWithResults()
		{
			if (this.results == null || this.results.Count < 1)
			{
				this.lbl_matches.Text = ((this.textBoxX1.Text.Trim().Length > 0) ? "No match found." : "");
			}
			else
			{
				this.lbl_matches.Text = string.Format("{0} of {1}", (this.currentResultsIndex + 1).ToString(), this.results.Count.ToString());
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00003340 File Offset: 0x00002340
		private void OnSearchRequested(string searchText)
		{
			if (this.SearchRequested != null)
			{
				this.SearchRequested(this, searchText);
			}
		}

		// Token: 0x0600002A RID: 42 RVA: 0x0000336C File Offset: 0x0000236C
		private void OnSearchGotoResultRequested(SearchMatchResult result)
		{
			if (this.SearchGotoResultRequested != null)
			{
				this.SearchGotoResultRequested(this, result);
			}
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00003398 File Offset: 0x00002398
		private void OnCloseRequested()
		{
			if (this.CloseRequested != null)
			{
				this.CloseRequested(this, new EventArgs());
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000033C7 File Offset: 0x000023C7
		private void btn_close_Click(object sender, EventArgs e)
		{
			this.OnCloseRequested();
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000033D1 File Offset: 0x000023D1
		private void btn_next_Click(object sender, EventArgs e)
		{
			this.GotoNextMatch();
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000033DC File Offset: 0x000023DC
		private void GotoNextMatch()
		{
			if (this.results != null && this.results.Count > 0)
			{
				int num = this.currentResultsIndex + 1;
				if (num < this.results.Count)
				{
					this.currentResultsIndex = num;
					this.OnSearchGotoResultRequested(this.results[this.currentResultsIndex]);
					this.UpdateGuiWithResults();
				}
			}
			else if (this.textBoxX1.Text.Trim().Length > 0)
			{
				this.OnSearchRequested(this.textBoxX1.Text);
			}
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00003488 File Offset: 0x00002488
		private void GotoPreviousMatch()
		{
			if (this.results != null && this.results.Count > 0)
			{
				int num = this.currentResultsIndex - 1;
				if (num >= 0)
				{
					this.currentResultsIndex = num;
					this.OnSearchGotoResultRequested(this.results[this.currentResultsIndex]);
					this.UpdateGuiWithResults();
				}
			}
			else if (this.textBoxX1.Text.Trim().Length > 0)
			{
				this.OnSearchRequested(this.textBoxX1.Text);
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00003526 File Offset: 0x00002526
		private void btn_previous_Click(object sender, EventArgs e)
		{
			this.GotoPreviousMatch();
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00003530 File Offset: 0x00002530
		private void textBoxX1_KeyDown(object sender, KeyEventArgs e)
		{
			this.KeyDown(e);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x0000353B File Offset: 0x0000253B
		private void SearchControl_KeyDown(object sender, KeyEventArgs e)
		{
			this.KeyDown(e);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00003548 File Offset: 0x00002548
		private new void KeyDown(KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && this.textBoxX1.Text.Trim().Length > 0)
			{
				this.OnSearchRequested(this.textBoxX1.Text);
			}
			else if (e.KeyCode == Keys.Escape)
			{
				this.OnCloseRequested();
			}
			else if (e.KeyCode == Keys.Next)
			{
				this.GotoNextMatch();
			}
			else if (e.KeyCode == Keys.Prior)
			{
				this.GotoPreviousMatch();
			}
			else if (e.KeyCode == Keys.F3)
			{
				if (e.Shift)
				{
					this.GotoPreviousMatch();
				}
				else
				{
					this.GotoNextMatch();
				}
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x0000361F File Offset: 0x0000261F
		private void SearchControl_Enter(object sender, EventArgs e)
		{
			this.textBoxX1.Focus();
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00003630 File Offset: 0x00002630
		private void toolStrip1_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.OnCloseRequested();
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00003658 File Offset: 0x00002658
		private void textBoxX1_Leave(object sender, EventArgs e)
		{
			if (this.textBoxX1.Text.Trim().Length > 0)
			{
				this.OnSearchRequested(this.textBoxX1.Text);
			}
		}

		// Token: 0x04000059 RID: 89
		private List<SearchMatchResult> results;

		// Token: 0x0400005A RID: 90
		private int currentResultsIndex;

		// Token: 0x0200000A RID: 10
		public enum SearchDirection
		{
			// Token: 0x0400005F RID: 95
			Up,
			// Token: 0x04000060 RID: 96
			Down
		}

		// Token: 0x0200000B RID: 11
		// (Invoke) Token: 0x06000038 RID: 56
		public delegate void SearchRequestHandler(object sender, string searchText);

		// Token: 0x0200000C RID: 12
		// (Invoke) Token: 0x0600003C RID: 60
		public delegate void SearchGotoResultHandler(object sender, SearchMatchResult result);
	}
}
