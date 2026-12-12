namespace System.Deployment.Application
{
	// Token: 0x02000074 RID: 116
	internal partial class MaintenancePiece : global::System.Deployment.Application.ModalPiece
	{
		// Token: 0x0600038C RID: 908 RVA: 0x000141A4 File Offset: 0x000131A4
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::System.Deployment.Application.MaintenancePiece));
			this.lblHeader = new global::System.Windows.Forms.Label();
			this.lblSubHeader = new global::System.Windows.Forms.Label();
			this.pictureRestore = new global::System.Windows.Forms.PictureBox();
			this.pictureRemove = new global::System.Windows.Forms.PictureBox();
			this.radioRestore = new global::System.Windows.Forms.RadioButton();
			this.radioRemove = new global::System.Windows.Forms.RadioButton();
			this.groupRule = new global::System.Windows.Forms.GroupBox();
			this.groupDivider = new global::System.Windows.Forms.GroupBox();
			this.btnOk = new global::System.Windows.Forms.Button();
			this.btnCancel = new global::System.Windows.Forms.Button();
			this.btnHelp = new global::System.Windows.Forms.Button();
			this.topTableLayoutPanel = new global::System.Windows.Forms.TableLayoutPanel();
			this.pictureDesktop = new global::System.Windows.Forms.PictureBox();
			this.okCancelHelpTableLayoutPanel = new global::System.Windows.Forms.TableLayoutPanel();
			this.contentTableLayoutPanel = new global::System.Windows.Forms.TableLayoutPanel();
			this.overarchingTableLayoutPanel = new global::System.Windows.Forms.TableLayoutPanel();
			((global::System.ComponentModel.ISupportInitialize)this.pictureRestore).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.pictureRemove).BeginInit();
			this.topTableLayoutPanel.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.pictureDesktop).BeginInit();
			this.okCancelHelpTableLayoutPanel.SuspendLayout();
			this.contentTableLayoutPanel.SuspendLayout();
			this.overarchingTableLayoutPanel.SuspendLayout();
			base.SuspendLayout();
			this.lblHeader.AutoEllipsis = true;
			componentResourceManager.ApplyResources(this.lblHeader, "lblHeader");
			this.lblHeader.Margin = new global::System.Windows.Forms.Padding(10, 11, 3, 0);
			this.lblHeader.Name = "lblHeader";
			this.lblHeader.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.lblSubHeader, "lblSubHeader");
			this.lblSubHeader.Margin = new global::System.Windows.Forms.Padding(29, 3, 3, 8);
			this.lblSubHeader.Name = "lblSubHeader";
			componentResourceManager.ApplyResources(this.pictureRestore, "pictureRestore");
			this.pictureRestore.Margin = new global::System.Windows.Forms.Padding(0, 0, 3, 0);
			this.pictureRestore.Name = "pictureRestore";
			this.pictureRestore.TabStop = false;
			componentResourceManager.ApplyResources(this.pictureRemove, "pictureRemove");
			this.pictureRemove.Margin = new global::System.Windows.Forms.Padding(0, 0, 3, 0);
			this.pictureRemove.Name = "pictureRemove";
			this.pictureRemove.TabStop = false;
			componentResourceManager.ApplyResources(this.radioRestore, "radioRestore");
			this.radioRestore.Margin = new global::System.Windows.Forms.Padding(3, 0, 0, 0);
			this.radioRestore.Name = "radioRestore";
			this.radioRestore.CheckedChanged += new global::System.EventHandler(this.radioRestore_CheckedChanged);
			componentResourceManager.ApplyResources(this.radioRemove, "radioRemove");
			this.radioRemove.Margin = new global::System.Windows.Forms.Padding(3, 0, 0, 0);
			this.radioRemove.Name = "radioRemove";
			this.radioRemove.CheckedChanged += new global::System.EventHandler(this.radioRemove_CheckedChanged);
			componentResourceManager.ApplyResources(this.groupRule, "groupRule");
			this.groupRule.Margin = new global::System.Windows.Forms.Padding(0);
			this.groupRule.BackColor = global::System.Drawing.SystemColors.ControlDark;
			this.groupRule.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.groupRule.Name = "groupRule";
			this.groupRule.TabStop = false;
			componentResourceManager.ApplyResources(this.groupDivider, "groupDivider");
			this.groupDivider.Margin = new global::System.Windows.Forms.Padding(0, 3, 0, 3);
			this.groupDivider.BackColor = global::System.Drawing.SystemColors.ControlDark;
			this.groupDivider.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.groupDivider.Name = "groupDivider";
			this.groupDivider.TabStop = false;
			componentResourceManager.ApplyResources(this.btnOk, "btnOk");
			this.btnOk.Margin = new global::System.Windows.Forms.Padding(0, 0, 4, 0);
			this.btnOk.MinimumSize = new global::System.Drawing.Size(75, 23);
			this.btnOk.Name = "btnOk";
			this.btnOk.Padding = new global::System.Windows.Forms.Padding(10, 0, 10, 0);
			this.btnOk.Click += new global::System.EventHandler(this.btnOk_Click);
			componentResourceManager.ApplyResources(this.btnCancel, "btnCancel");
			this.btnCancel.Margin = new global::System.Windows.Forms.Padding(2, 0, 2, 0);
			this.btnCancel.MinimumSize = new global::System.Drawing.Size(75, 23);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.Padding = new global::System.Windows.Forms.Padding(10, 0, 10, 0);
			this.btnCancel.Click += new global::System.EventHandler(this.btnCancel_Click);
			componentResourceManager.ApplyResources(this.btnHelp, "btnHelp");
			this.btnHelp.Margin = new global::System.Windows.Forms.Padding(4, 0, 0, 0);
			this.btnHelp.MinimumSize = new global::System.Drawing.Size(75, 23);
			this.btnHelp.Name = "btnHelp";
			this.btnHelp.Padding = new global::System.Windows.Forms.Padding(10, 0, 10, 0);
			this.btnHelp.Click += new global::System.EventHandler(this.btnHelp_Click);
			componentResourceManager.ApplyResources(this.topTableLayoutPanel, "topTableLayoutPanel");
			this.topTableLayoutPanel.BackColor = global::System.Drawing.SystemColors.Window;
			this.topTableLayoutPanel.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle(global::System.Windows.Forms.SizeType.Percent, 87.2f));
			this.topTableLayoutPanel.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle(global::System.Windows.Forms.SizeType.Percent, 12.8f));
			this.topTableLayoutPanel.Controls.Add(this.pictureDesktop, 1, 0);
			this.topTableLayoutPanel.Controls.Add(this.lblHeader, 0, 0);
			this.topTableLayoutPanel.Controls.Add(this.lblSubHeader, 0, 1);
			this.topTableLayoutPanel.Margin = new global::System.Windows.Forms.Padding(0);
			this.topTableLayoutPanel.Name = "topTableLayoutPanel";
			this.topTableLayoutPanel.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this.topTableLayoutPanel.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			componentResourceManager.ApplyResources(this.pictureDesktop, "pictureDesktop");
			this.pictureDesktop.Margin = new global::System.Windows.Forms.Padding(3, 0, 0, 0);
			this.pictureDesktop.Name = "pictureDesktop";
			this.topTableLayoutPanel.SetRowSpan(this.pictureDesktop, 2);
			this.pictureDesktop.TabStop = false;
			componentResourceManager.ApplyResources(this.okCancelHelpTableLayoutPanel, "okCancelHelpTableLayoutPanel");
			this.okCancelHelpTableLayoutPanel.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle());
			this.okCancelHelpTableLayoutPanel.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle());
			this.okCancelHelpTableLayoutPanel.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle());
			this.okCancelHelpTableLayoutPanel.Controls.Add(this.btnOk, 0, 0);
			this.okCancelHelpTableLayoutPanel.Controls.Add(this.btnCancel, 1, 0);
			this.okCancelHelpTableLayoutPanel.Controls.Add(this.btnHelp, 2, 0);
			this.okCancelHelpTableLayoutPanel.Margin = new global::System.Windows.Forms.Padding(0, 9, 8, 8);
			this.okCancelHelpTableLayoutPanel.Name = "okCancelHelpTableLayoutPanel";
			this.okCancelHelpTableLayoutPanel.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			componentResourceManager.ApplyResources(this.contentTableLayoutPanel, "contentTableLayoutPanel");
			this.contentTableLayoutPanel.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle());
			this.contentTableLayoutPanel.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle(global::System.Windows.Forms.SizeType.Percent, 100f));
			this.contentTableLayoutPanel.Controls.Add(this.pictureRestore, 0, 0);
			this.contentTableLayoutPanel.Controls.Add(this.pictureRemove, 0, 1);
			this.contentTableLayoutPanel.Controls.Add(this.radioRemove, 1, 1);
			this.contentTableLayoutPanel.Controls.Add(this.radioRestore, 1, 0);
			this.contentTableLayoutPanel.Margin = new global::System.Windows.Forms.Padding(20, 22, 12, 22);
			this.contentTableLayoutPanel.Name = "contentTableLayoutPanel";
			this.contentTableLayoutPanel.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this.contentTableLayoutPanel.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			componentResourceManager.ApplyResources(this.overarchingTableLayoutPanel, "overarchingTableLayoutPanel");
			this.overarchingTableLayoutPanel.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle(global::System.Windows.Forms.SizeType.Percent, 100f));
			this.overarchingTableLayoutPanel.Controls.Add(this.topTableLayoutPanel, 0, 0);
			this.overarchingTableLayoutPanel.Controls.Add(this.okCancelHelpTableLayoutPanel, 0, 4);
			this.overarchingTableLayoutPanel.Controls.Add(this.contentTableLayoutPanel, 0, 2);
			this.overarchingTableLayoutPanel.Controls.Add(this.groupDivider, 0, 3);
			this.overarchingTableLayoutPanel.Controls.Add(this.groupRule, 0, 1);
			this.overarchingTableLayoutPanel.Margin = new global::System.Windows.Forms.Padding(0);
			this.overarchingTableLayoutPanel.Name = "overarchingTableLayoutPanel";
			this.overarchingTableLayoutPanel.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this.overarchingTableLayoutPanel.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this.overarchingTableLayoutPanel.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this.overarchingTableLayoutPanel.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this.overarchingTableLayoutPanel.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			componentResourceManager.ApplyResources(this, "$this");
			base.Controls.Add(this.overarchingTableLayoutPanel);
			base.Name = "MaintenancePiece";
			((global::System.ComponentModel.ISupportInitialize)this.pictureRestore).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.pictureRemove).EndInit();
			this.topTableLayoutPanel.ResumeLayout(false);
			this.topTableLayoutPanel.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.pictureDesktop).EndInit();
			this.okCancelHelpTableLayoutPanel.ResumeLayout(false);
			this.okCancelHelpTableLayoutPanel.PerformLayout();
			this.contentTableLayoutPanel.ResumeLayout(false);
			this.contentTableLayoutPanel.PerformLayout();
			this.overarchingTableLayoutPanel.ResumeLayout(false);
			this.overarchingTableLayoutPanel.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000287 RID: 647
		private global::System.Windows.Forms.Label lblHeader;

		// Token: 0x04000288 RID: 648
		private global::System.Windows.Forms.Label lblSubHeader;

		// Token: 0x04000289 RID: 649
		private global::System.Windows.Forms.PictureBox pictureDesktop;

		// Token: 0x0400028A RID: 650
		private global::System.Windows.Forms.PictureBox pictureRestore;

		// Token: 0x0400028B RID: 651
		private global::System.Windows.Forms.PictureBox pictureRemove;

		// Token: 0x0400028C RID: 652
		private global::System.Windows.Forms.RadioButton radioRestore;

		// Token: 0x0400028D RID: 653
		private global::System.Windows.Forms.RadioButton radioRemove;

		// Token: 0x0400028E RID: 654
		private global::System.Windows.Forms.GroupBox groupRule;

		// Token: 0x0400028F RID: 655
		private global::System.Windows.Forms.GroupBox groupDivider;

		// Token: 0x04000290 RID: 656
		private global::System.Windows.Forms.Button btnOk;

		// Token: 0x04000291 RID: 657
		private global::System.Windows.Forms.Button btnCancel;

		// Token: 0x04000292 RID: 658
		private global::System.Windows.Forms.Button btnHelp;

		// Token: 0x04000293 RID: 659
		private global::System.Windows.Forms.TableLayoutPanel okCancelHelpTableLayoutPanel;

		// Token: 0x04000294 RID: 660
		private global::System.Windows.Forms.TableLayoutPanel contentTableLayoutPanel;

		// Token: 0x04000295 RID: 661
		private global::System.Windows.Forms.TableLayoutPanel topTableLayoutPanel;

		// Token: 0x04000296 RID: 662
		private global::System.Windows.Forms.TableLayoutPanel overarchingTableLayoutPanel;
	}
}
