namespace AutoComboBox.MyControls
{
	// Token: 0x020000D6 RID: 214
	public partial class MyWebBrowser : global::System.Windows.Forms.UserControl, global::AutoComboBox.MyControls.MyDynamicControl
	{
		// Token: 0x06000865 RID: 2149 RVA: 0x00041538 File Offset: 0x00040538
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				if (this.myPanel != null)
				{
					this.myPanel.OnDataRenderCompleted -= new global::AutoComboBox.DataChangedEventHandler(this.myPanel_OnDataRenderCompleted);
					this.myPanel.Dispose();
					this.myPanel = null;
				}
				if (this.webBrowser1 != null)
				{
					this.webBrowser1.GotFocus -= new global::System.EventHandler(this.webBrowser1_GotFocus);
				}
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x000415D0 File Offset: 0x000405D0
		private void InitializeComponent()
		{
			this.webBrowser1 = new global::System.Windows.Forms.WebBrowser();
			this.lbl_formSummary = new global::System.Windows.Forms.Label();
			this.toolStrip1 = new global::System.Windows.Forms.ToolStrip();
			this.btn_fontSizeUp = new global::System.Windows.Forms.ToolStripButton();
			this.btn_fontSizeDown = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.toolStripDropDownButton1 = new global::System.Windows.Forms.ToolStripDropDownButton();
			this.printToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.printPreviewToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.pageSetupToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator2 = new global::System.Windows.Forms.ToolStripSeparator();
			this.btn_refresh2 = new global::System.Windows.Forms.ToolStripButton();
			this.toolStrip1.SuspendLayout();
			base.SuspendLayout();
			this.webBrowser1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.webBrowser1.Location = new global::System.Drawing.Point(0, 41);
			this.webBrowser1.MinimumSize = new global::System.Drawing.Size(20, 20);
			this.webBrowser1.Name = "webBrowser1";
			this.webBrowser1.Size = new global::System.Drawing.Size(390, 245);
			this.webBrowser1.TabIndex = 0;
			this.webBrowser1.Validating += new global::System.ComponentModel.CancelEventHandler(this.webBrowser1_Validating);
			this.webBrowser1.Navigating += new global::System.Windows.Forms.WebBrowserNavigatingEventHandler(this.webBrowser1_Navigating);
			this.webBrowser1.PreviewKeyDown += new global::System.Windows.Forms.PreviewKeyDownEventHandler(this.webBrowser1_PreviewKeyDown);
			this.webBrowser1.DocumentCompleted += new global::System.Windows.Forms.WebBrowserDocumentCompletedEventHandler(this.webBrowser1_DocumentCompleted);
			this.lbl_formSummary.AutoSize = true;
			this.lbl_formSummary.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.lbl_formSummary.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lbl_formSummary.Location = new global::System.Drawing.Point(0, 0);
			this.lbl_formSummary.Name = "lbl_formSummary";
			this.lbl_formSummary.Size = new global::System.Drawing.Size(103, 16);
			this.lbl_formSummary.TabIndex = 2;
			this.lbl_formSummary.Text = "Form summary";
			this.toolStrip1.GripStyle = global::System.Windows.Forms.ToolStripGripStyle.Hidden;
			this.toolStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.btn_fontSizeUp, this.btn_fontSizeDown, this.toolStripSeparator1, this.toolStripDropDownButton1, this.toolStripSeparator2, this.btn_refresh2 });
			this.toolStrip1.Location = new global::System.Drawing.Point(0, 16);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new global::System.Drawing.Size(390, 25);
			this.toolStrip1.TabIndex = 3;
			this.btn_fontSizeUp.AccessibleDescription = "Increase font size";
			this.btn_fontSizeUp.AccessibleName = "Increase font size";
			this.btn_fontSizeUp.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btn_fontSizeUp.Image = global::AutoComboBox.Properties.Resources.nav_up_blue;
			this.btn_fontSizeUp.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.btn_fontSizeUp.Name = "btn_fontSizeUp";
			this.btn_fontSizeUp.Size = new global::System.Drawing.Size(23, 22);
			this.btn_fontSizeUp.Text = "Increase font size";
			this.btn_fontSizeUp.Click += new global::System.EventHandler(this.btn_fontSizeUp_Click);
			this.btn_fontSizeDown.AccessibleDescription = "Decrease font size";
			this.btn_fontSizeDown.AccessibleName = "Decrease font size";
			this.btn_fontSizeDown.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btn_fontSizeDown.Image = global::AutoComboBox.Properties.Resources.nav_down_blue;
			this.btn_fontSizeDown.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.btn_fontSizeDown.Name = "btn_fontSizeDown";
			this.btn_fontSizeDown.Size = new global::System.Drawing.Size(23, 22);
			this.btn_fontSizeDown.Text = "Decrease font size";
			this.btn_fontSizeDown.Click += new global::System.EventHandler(this.btn_fontSizeDown_Click);
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new global::System.Drawing.Size(6, 25);
			this.toolStripDropDownButton1.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.printToolStripMenuItem, this.toolStripMenuItem1, this.printPreviewToolStripMenuItem, this.pageSetupToolStripMenuItem });
			this.toolStripDropDownButton1.Image = global::AutoComboBox.Properties.Resources.printer;
			this.toolStripDropDownButton1.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.toolStripDropDownButton1.Name = "toolStripDropDownButton1";
			this.toolStripDropDownButton1.Size = new global::System.Drawing.Size(61, 22);
			this.toolStripDropDownButton1.Text = "&Print";
			this.printToolStripMenuItem.Image = global::AutoComboBox.Properties.Resources.printer;
			this.printToolStripMenuItem.Name = "printToolStripMenuItem";
			this.printToolStripMenuItem.Size = new global::System.Drawing.Size(143, 22);
			this.printToolStripMenuItem.Text = "&Print (ctrl+p)";
			this.printToolStripMenuItem.Click += new global::System.EventHandler(this.printToolStripMenuItem_Click);
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			this.toolStripMenuItem1.Size = new global::System.Drawing.Size(140, 6);
			this.printPreviewToolStripMenuItem.Name = "printPreviewToolStripMenuItem";
			this.printPreviewToolStripMenuItem.Size = new global::System.Drawing.Size(143, 22);
			this.printPreviewToolStripMenuItem.Text = "Print pre&view";
			this.printPreviewToolStripMenuItem.Click += new global::System.EventHandler(this.printPreviewToolStripMenuItem_Click);
			this.pageSetupToolStripMenuItem.Image = global::AutoComboBox.Properties.Resources.printer_view;
			this.pageSetupToolStripMenuItem.Name = "pageSetupToolStripMenuItem";
			this.pageSetupToolStripMenuItem.Size = new global::System.Drawing.Size(143, 22);
			this.pageSetupToolStripMenuItem.Text = "Page setu&p";
			this.pageSetupToolStripMenuItem.Click += new global::System.EventHandler(this.pageSetupToolStripMenuItem_Click);
			this.toolStripSeparator2.Name = "toolStripSeparator2";
			this.toolStripSeparator2.Size = new global::System.Drawing.Size(6, 25);
			this.btn_refresh2.Image = global::AutoComboBox.Properties.Resources.refresh;
			this.btn_refresh2.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.btn_refresh2.Name = "btn_refresh2";
			this.btn_refresh2.Size = new global::System.Drawing.Size(89, 22);
			this.btn_refresh2.Text = "Refresh (F5)";
			this.btn_refresh2.Click += new global::System.EventHandler(this.btn_refresh_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.webBrowser1);
			base.Controls.Add(this.toolStrip1);
			base.Controls.Add(this.lbl_formSummary);
			base.Name = "MyWebBrowser";
			base.Size = new global::System.Drawing.Size(390, 286);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.MyWebBrowser_KeyDown);
			this.toolStrip1.ResumeLayout(false);
			this.toolStrip1.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400061E RID: 1566
		private global::AutoComboBox.MyPanel myPanel;

		// Token: 0x04000624 RID: 1572
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000625 RID: 1573
		private global::System.Windows.Forms.WebBrowser webBrowser1;

		// Token: 0x04000626 RID: 1574
		private global::System.Windows.Forms.Label lbl_formSummary;

		// Token: 0x04000627 RID: 1575
		private global::System.Windows.Forms.ToolStrip toolStrip1;

		// Token: 0x04000628 RID: 1576
		private global::System.Windows.Forms.ToolStripButton btn_fontSizeUp;

		// Token: 0x04000629 RID: 1577
		private global::System.Windows.Forms.ToolStripButton btn_fontSizeDown;

		// Token: 0x0400062A RID: 1578
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator1;

		// Token: 0x0400062B RID: 1579
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator2;

		// Token: 0x0400062C RID: 1580
		private global::System.Windows.Forms.ToolStripButton btn_refresh2;

		// Token: 0x0400062D RID: 1581
		private global::System.Windows.Forms.ToolStripDropDownButton toolStripDropDownButton1;

		// Token: 0x0400062E RID: 1582
		private global::System.Windows.Forms.ToolStripMenuItem printToolStripMenuItem;

		// Token: 0x0400062F RID: 1583
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;

		// Token: 0x04000630 RID: 1584
		private global::System.Windows.Forms.ToolStripMenuItem printPreviewToolStripMenuItem;

		// Token: 0x04000631 RID: 1585
		private global::System.Windows.Forms.ToolStripMenuItem pageSetupToolStripMenuItem;
	}
}
