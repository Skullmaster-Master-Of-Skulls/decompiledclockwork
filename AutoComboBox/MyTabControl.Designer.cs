namespace AutoComboBox
{
	// Token: 0x02000021 RID: 33
	public partial class MyTabControl : global::System.Windows.Forms.UserControl
	{
		// Token: 0x060000F8 RID: 248 RVA: 0x0000B450 File Offset: 0x0000A450
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.components != null)
				{
					foreach (object obj in this.p_tabStrip.Controls)
					{
						global::System.Windows.Forms.Button button = (global::System.Windows.Forms.Button)obj;
						if (button != null)
						{
							global::AutoComboBox.MyTabPage myTabPage = (global::AutoComboBox.MyTabPage)button.Tag;
							base.Controls.Remove(myTabPage);
							myTabPage.Dispose();
							button.Tag = null;
							button.Click -= new global::System.EventHandler(this.btn_Click);
							button.Dispose();
						}
					}
					this.p_tabStrip.Controls.Clear();
					this.components.Dispose();
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x0000B548 File Offset: 0x0000A548
		private void InitializeComponent()
		{
			this.p_tabStrip = new global::System.Windows.Forms.FlowLayoutPanel();
			base.SuspendLayout();
			this.p_tabStrip.AutoSize = true;
			this.p_tabStrip.AutoSizeMode = global::System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.p_tabStrip.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.p_tabStrip.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.p_tabStrip.Location = new global::System.Drawing.Point(0, 0);
			this.p_tabStrip.Name = "p_tabStrip";
			this.p_tabStrip.Size = new global::System.Drawing.Size(720, 2);
			this.p_tabStrip.TabIndex = 1;
			base.Controls.Add(this.p_tabStrip);
			base.Name = "MyTabControl";
			base.Size = new global::System.Drawing.Size(720, 488);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000155 RID: 341
		private global::System.Windows.Forms.FlowLayoutPanel p_tabStrip;

		// Token: 0x04000156 RID: 342
		private global::System.ComponentModel.Container components = null;
	}
}
