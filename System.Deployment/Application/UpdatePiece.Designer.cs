namespace System.Deployment.Application
{
	// Token: 0x020000CF RID: 207
	internal partial class UpdatePiece : global::System.Deployment.Application.ModalPiece
	{
		// Token: 0x0600056A RID: 1386 RVA: 0x0001CA40 File Offset: 0x0001BA40
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::System.Deployment.Application.UpdatePiece));
			this.descriptionTableLayoutPanel = new global::System.Windows.Forms.TableLayoutPanel();
			this.pictureDesktop = new global::System.Windows.Forms.PictureBox();
			this.lblSubHeader = new global::System.Windows.Forms.Label();
			this.lblHeader = new global::System.Windows.Forms.Label();
			this.lblApplication = new global::System.Windows.Forms.Label();
			this.linkAppId = new global::System.Windows.Forms.LinkLabel();
			this.lblFrom = new global::System.Windows.Forms.Label();
			this.lblFromId = new global::System.Windows.Forms.Label();
			this.groupRule = new global::System.Windows.Forms.GroupBox();
			this.groupDivider = new global::System.Windows.Forms.GroupBox();
			this.btnOk = new global::System.Windows.Forms.Button();
			this.btnSkip = new global::System.Windows.Forms.Button();
			this.contentTableLayoutPanel = new global::System.Windows.Forms.TableLayoutPanel();
			this.okSkipTableLayoutPanel = new global::System.Windows.Forms.TableLayoutPanel();
			this.overarchingTableLayoutPanel = new global::System.Windows.Forms.TableLayoutPanel();
			this.descriptionTableLayoutPanel.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.pictureDesktop).BeginInit();
			this.contentTableLayoutPanel.SuspendLayout();
			this.okSkipTableLayoutPanel.SuspendLayout();
			this.overarchingTableLayoutPanel.SuspendLayout();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.descriptionTableLayoutPanel, "descriptionTableLayoutPanel");
			this.descriptionTableLayoutPanel.BackColor = global::System.Drawing.SystemColors.Window;
			this.descriptionTableLayoutPanel.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle(global::System.Windows.Forms.SizeType.Absolute, 400f));
			this.descriptionTableLayoutPanel.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle(global::System.Windows.Forms.SizeType.Absolute, 60f));
			this.descriptionTableLayoutPanel.Controls.Add(this.pictureDesktop, 1, 0);
			this.descriptionTableLayoutPanel.Controls.Add(this.lblSubHeader, 0, 1);
			this.descriptionTableLayoutPanel.Controls.Add(this.lblHeader, 0, 0);
			this.descriptionTableLayoutPanel.Margin = new global::System.Windows.Forms.Padding(0);
			this.descriptionTableLayoutPanel.Name = "descriptionTableLayoutPanel";
			this.descriptionTableLayoutPanel.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this.descriptionTableLayoutPanel.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			componentResourceManager.ApplyResources(this.pictureDesktop, "pictureDesktop");
			this.pictureDesktop.Margin = new global::System.Windows.Forms.Padding(3, 0, 0, 0);
			this.pictureDesktop.Name = "pictureDesktop";
			this.descriptionTableLayoutPanel.SetRowSpan(this.pictureDesktop, 2);
			this.pictureDesktop.TabStop = false;
			componentResourceManager.ApplyResources(this.lblSubHeader, "lblSubHeader");
			this.lblSubHeader.Margin = new global::System.Windows.Forms.Padding(29, 3, 3, 8);
			this.lblSubHeader.Name = "lblSubHeader";
			componentResourceManager.ApplyResources(this.lblHeader, "lblHeader");
			this.lblHeader.Margin = new global::System.Windows.Forms.Padding(10, 11, 3, 0);
			this.lblHeader.Name = "lblHeader";
			componentResourceManager.ApplyResources(this.lblApplication, "lblApplication");
			this.lblApplication.Margin = new global::System.Windows.Forms.Padding(0, 0, 3, 3);
			this.lblApplication.Name = "lblApplication";
			componentResourceManager.ApplyResources(this.linkAppId, "linkAppId");
			this.linkAppId.AutoEllipsis = true;
			this.linkAppId.Margin = new global::System.Windows.Forms.Padding(3, 0, 0, 3);
			this.linkAppId.Name = "linkAppId";
			this.linkAppId.TabStop = true;
			this.linkAppId.UseMnemonic = false;
			this.linkAppId.LinkClicked += new global::System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkAppId_LinkClicked);
			componentResourceManager.ApplyResources(this.lblFrom, "lblFrom");
			this.lblFrom.Margin = new global::System.Windows.Forms.Padding(0, 3, 3, 0);
			this.lblFrom.Name = "lblFrom";
			componentResourceManager.ApplyResources(this.lblFromId, "lblFromId");
			this.lblFromId.AutoEllipsis = true;
			this.lblFromId.Margin = new global::System.Windows.Forms.Padding(3, 3, 0, 0);
			this.lblFromId.Name = "lblFromId";
			this.lblFromId.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.groupRule, "groupRule");
			this.groupRule.Margin = new global::System.Windows.Forms.Padding(0, 0, 0, 3);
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
			this.btnOk.Margin = new global::System.Windows.Forms.Padding(0, 0, 3, 0);
			this.btnOk.MinimumSize = new global::System.Drawing.Size(75, 23);
			this.btnOk.Name = "btnOk";
			this.btnOk.Padding = new global::System.Windows.Forms.Padding(10, 0, 10, 0);
			this.btnOk.Click += new global::System.EventHandler(this.btnOk_Click);
			componentResourceManager.ApplyResources(this.btnSkip, "btnSkip");
			this.btnSkip.Margin = new global::System.Windows.Forms.Padding(3, 0, 0, 0);
			this.btnSkip.MinimumSize = new global::System.Drawing.Size(75, 23);
			this.btnSkip.Name = "btnSkip";
			this.btnSkip.Padding = new global::System.Windows.Forms.Padding(10, 0, 10, 0);
			this.btnSkip.Click += new global::System.EventHandler(this.btnSkip_Click);
			componentResourceManager.ApplyResources(this.contentTableLayoutPanel, "contentTableLayoutPanel");
			this.contentTableLayoutPanel.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle());
			this.contentTableLayoutPanel.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle(global::System.Windows.Forms.SizeType.Percent, 50f));
			this.contentTableLayoutPanel.Controls.Add(this.lblApplication, 0, 0);
			this.contentTableLayoutPanel.Controls.Add(this.lblFrom, 0, 1);
			this.contentTableLayoutPanel.Controls.Add(this.linkAppId, 1, 0);
			this.contentTableLayoutPanel.Controls.Add(this.lblFromId, 1, 1);
			this.contentTableLayoutPanel.Margin = new global::System.Windows.Forms.Padding(20, 15, 12, 18);
			this.contentTableLayoutPanel.Name = "contentTableLayoutPanel";
			this.contentTableLayoutPanel.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this.contentTableLayoutPanel.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			componentResourceManager.ApplyResources(this.okSkipTableLayoutPanel, "okSkipTableLayoutPanel");
			this.okSkipTableLayoutPanel.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle(global::System.Windows.Forms.SizeType.Percent, 50f));
			this.okSkipTableLayoutPanel.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle(global::System.Windows.Forms.SizeType.Percent, 50f));
			this.okSkipTableLayoutPanel.Controls.Add(this.btnOk, 0, 0);
			this.okSkipTableLayoutPanel.Controls.Add(this.btnSkip, 1, 0);
			this.okSkipTableLayoutPanel.Margin = new global::System.Windows.Forms.Padding(0, 7, 8, 6);
			this.okSkipTableLayoutPanel.Name = "okSkipTableLayoutPanel";
			this.okSkipTableLayoutPanel.RowStyles.Add(new global::System.Windows.Forms.RowStyle(global::System.Windows.Forms.SizeType.Percent, 50f));
			componentResourceManager.ApplyResources(this.overarchingTableLayoutPanel, "overarchingTableLayoutPanel");
			this.overarchingTableLayoutPanel.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle(global::System.Windows.Forms.SizeType.Percent, 100f));
			this.overarchingTableLayoutPanel.Controls.Add(this.descriptionTableLayoutPanel, 0, 0);
			this.overarchingTableLayoutPanel.Controls.Add(this.okSkipTableLayoutPanel, 0, 4);
			this.overarchingTableLayoutPanel.Controls.Add(this.contentTableLayoutPanel, 0, 2);
			this.overarchingTableLayoutPanel.Controls.Add(this.groupRule, 0, 1);
			this.overarchingTableLayoutPanel.Controls.Add(this.groupDivider, 0, 3);
			this.overarchingTableLayoutPanel.Margin = new global::System.Windows.Forms.Padding(0);
			this.overarchingTableLayoutPanel.Name = "overarchingTableLayoutPanel";
			this.overarchingTableLayoutPanel.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this.overarchingTableLayoutPanel.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this.overarchingTableLayoutPanel.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this.overarchingTableLayoutPanel.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this.overarchingTableLayoutPanel.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			componentResourceManager.ApplyResources(this, "$this");
			base.Controls.Add(this.overarchingTableLayoutPanel);
			base.Name = "UpdatePiece";
			this.descriptionTableLayoutPanel.ResumeLayout(false);
			this.descriptionTableLayoutPanel.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.pictureDesktop).EndInit();
			this.contentTableLayoutPanel.ResumeLayout(false);
			this.contentTableLayoutPanel.PerformLayout();
			this.okSkipTableLayoutPanel.ResumeLayout(false);
			this.okSkipTableLayoutPanel.PerformLayout();
			this.overarchingTableLayoutPanel.ResumeLayout(false);
			this.overarchingTableLayoutPanel.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400047A RID: 1146
		private global::System.Windows.Forms.Label lblHeader;

		// Token: 0x0400047B RID: 1147
		private global::System.Windows.Forms.Label lblSubHeader;

		// Token: 0x0400047C RID: 1148
		private global::System.Windows.Forms.PictureBox pictureDesktop;

		// Token: 0x0400047D RID: 1149
		private global::System.Windows.Forms.Label lblApplication;

		// Token: 0x0400047E RID: 1150
		private global::System.Windows.Forms.LinkLabel linkAppId;

		// Token: 0x0400047F RID: 1151
		private global::System.Windows.Forms.Label lblFrom;

		// Token: 0x04000480 RID: 1152
		private global::System.Windows.Forms.Label lblFromId;

		// Token: 0x04000481 RID: 1153
		private global::System.Windows.Forms.GroupBox groupRule;

		// Token: 0x04000482 RID: 1154
		private global::System.Windows.Forms.GroupBox groupDivider;

		// Token: 0x04000483 RID: 1155
		private global::System.Windows.Forms.Button btnOk;

		// Token: 0x04000484 RID: 1156
		private global::System.Windows.Forms.Button btnSkip;

		// Token: 0x04000485 RID: 1157
		private global::System.Windows.Forms.TableLayoutPanel contentTableLayoutPanel;

		// Token: 0x04000486 RID: 1158
		private global::System.Windows.Forms.TableLayoutPanel descriptionTableLayoutPanel;

		// Token: 0x04000487 RID: 1159
		private global::System.Windows.Forms.TableLayoutPanel okSkipTableLayoutPanel;

		// Token: 0x04000488 RID: 1160
		private global::System.Windows.Forms.TableLayoutPanel overarchingTableLayoutPanel;
	}
}
