namespace System.Deployment.Application
{
	// Token: 0x020000C5 RID: 197
	internal partial class ProgressPiece : global::System.Deployment.Application.FormPiece, global::System.Deployment.Application.IDownloadNotification
	{
		// Token: 0x060004D2 RID: 1234 RVA: 0x00018B3C File Offset: 0x00017B3C
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::System.Deployment.Application.ProgressPiece));
			this.topTextTableLayoutPanel = new global::System.Windows.Forms.TableLayoutPanel();
			this.pictureDesktop = new global::System.Windows.Forms.PictureBox();
			this.lblSubHeader = new global::System.Windows.Forms.Label();
			this.lblHeader = new global::System.Windows.Forms.Label();
			this.pictureAppIcon = new global::System.Windows.Forms.PictureBox();
			this.lblApplication = new global::System.Windows.Forms.Label();
			this.linkAppId = new global::System.Windows.Forms.LinkLabel();
			this.lblFrom = new global::System.Windows.Forms.Label();
			this.lblFromId = new global::System.Windows.Forms.Label();
			this.progress = new global::System.Windows.Forms.ProgressBar();
			this.lblProgressText = new global::System.Windows.Forms.Label();
			this.groupRule = new global::System.Windows.Forms.GroupBox();
			this.groupDivider = new global::System.Windows.Forms.GroupBox();
			this.btnCancel = new global::System.Windows.Forms.Button();
			this.overarchingTableLayoutPanel = new global::System.Windows.Forms.TableLayoutPanel();
			this.contentTableLayoutPanel = new global::System.Windows.Forms.TableLayoutPanel();
			this.topTextTableLayoutPanel.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.pictureDesktop).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.pictureAppIcon).BeginInit();
			this.overarchingTableLayoutPanel.SuspendLayout();
			this.contentTableLayoutPanel.SuspendLayout();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.topTextTableLayoutPanel, "topTextTableLayoutPanel");
			this.topTextTableLayoutPanel.BackColor = global::System.Drawing.SystemColors.Window;
			this.topTextTableLayoutPanel.Controls.Add(this.pictureDesktop, 1, 0);
			this.topTextTableLayoutPanel.Controls.Add(this.lblSubHeader, 0, 1);
			this.topTextTableLayoutPanel.Controls.Add(this.lblHeader, 0, 0);
			this.topTextTableLayoutPanel.MinimumSize = new global::System.Drawing.Size(498, 61);
			this.topTextTableLayoutPanel.Name = "topTextTableLayoutPanel";
			componentResourceManager.ApplyResources(this.pictureDesktop, "pictureDesktop");
			this.pictureDesktop.MinimumSize = new global::System.Drawing.Size(61, 61);
			this.pictureDesktop.Name = "pictureDesktop";
			this.topTextTableLayoutPanel.SetRowSpan(this.pictureDesktop, 2);
			this.pictureDesktop.TabStop = false;
			componentResourceManager.ApplyResources(this.lblSubHeader, "lblSubHeader");
			this.lblSubHeader.Name = "lblSubHeader";
			componentResourceManager.ApplyResources(this.lblHeader, "lblHeader");
			this.lblHeader.AutoEllipsis = true;
			this.lblHeader.Name = "lblHeader";
			this.lblHeader.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.pictureAppIcon, "pictureAppIcon");
			this.pictureAppIcon.Name = "pictureAppIcon";
			this.pictureAppIcon.TabStop = false;
			componentResourceManager.ApplyResources(this.lblApplication, "lblApplication");
			this.lblApplication.Name = "lblApplication";
			componentResourceManager.ApplyResources(this.linkAppId, "linkAppId");
			this.linkAppId.AutoEllipsis = true;
			this.linkAppId.Name = "linkAppId";
			this.linkAppId.UseMnemonic = false;
			this.linkAppId.LinkClicked += new global::System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkAppId_LinkClicked);
			componentResourceManager.ApplyResources(this.lblFrom, "lblFrom");
			this.lblFrom.Name = "lblFrom";
			componentResourceManager.ApplyResources(this.lblFromId, "lblFromId");
			this.lblFromId.AutoEllipsis = true;
			this.lblFromId.MinimumSize = new global::System.Drawing.Size(384, 32);
			this.lblFromId.Name = "lblFromId";
			this.lblFromId.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.progress, "progress");
			this.contentTableLayoutPanel.SetColumnSpan(this.progress, 2);
			this.progress.Name = "progress";
			this.progress.TabStop = false;
			componentResourceManager.ApplyResources(this.lblProgressText, "lblProgressText");
			this.contentTableLayoutPanel.SetColumnSpan(this.lblProgressText, 2);
			this.lblProgressText.Name = "lblProgressText";
			componentResourceManager.ApplyResources(this.groupRule, "groupRule");
			this.groupRule.BackColor = global::System.Drawing.SystemColors.ControlDark;
			this.groupRule.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.groupRule.Name = "groupRule";
			this.groupRule.TabStop = false;
			componentResourceManager.ApplyResources(this.groupDivider, "groupDivider");
			this.groupDivider.BackColor = global::System.Drawing.SystemColors.ControlDark;
			this.groupDivider.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.groupDivider.Name = "groupDivider";
			this.groupDivider.TabStop = false;
			componentResourceManager.ApplyResources(this.btnCancel, "btnCancel");
			this.btnCancel.MinimumSize = new global::System.Drawing.Size(75, 23);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.Click += new global::System.EventHandler(this.btnCancel_Click);
			componentResourceManager.ApplyResources(this.overarchingTableLayoutPanel, "overarchingTableLayoutPanel");
			this.overarchingTableLayoutPanel.Controls.Add(this.contentTableLayoutPanel, 0, 2);
			this.overarchingTableLayoutPanel.Controls.Add(this.topTextTableLayoutPanel, 0, 0);
			this.overarchingTableLayoutPanel.Controls.Add(this.groupRule, 0, 1);
			this.overarchingTableLayoutPanel.Controls.Add(this.btnCancel, 0, 4);
			this.overarchingTableLayoutPanel.Controls.Add(this.groupDivider, 0, 3);
			this.overarchingTableLayoutPanel.MinimumSize = new global::System.Drawing.Size(498, 240);
			this.overarchingTableLayoutPanel.Name = "overarchingTableLayoutPanel";
			componentResourceManager.ApplyResources(this.contentTableLayoutPanel, "contentTableLayoutPanel");
			this.contentTableLayoutPanel.Controls.Add(this.pictureAppIcon, 0, 0);
			this.contentTableLayoutPanel.Controls.Add(this.lblApplication, 1, 0);
			this.contentTableLayoutPanel.Controls.Add(this.lblFrom, 1, 1);
			this.contentTableLayoutPanel.Controls.Add(this.lblProgressText, 1, 3);
			this.contentTableLayoutPanel.Controls.Add(this.linkAppId, 2, 0);
			this.contentTableLayoutPanel.Controls.Add(this.progress, 1, 2);
			this.contentTableLayoutPanel.Controls.Add(this.lblFromId, 2, 1);
			this.contentTableLayoutPanel.MinimumSize = new global::System.Drawing.Size(466, 123);
			this.contentTableLayoutPanel.Name = "contentTableLayoutPanel";
			componentResourceManager.ApplyResources(this, "$this");
			base.Controls.Add(this.overarchingTableLayoutPanel);
			this.MinimumSize = new global::System.Drawing.Size(498, 240);
			base.Name = "ProgressPiece";
			this.topTextTableLayoutPanel.ResumeLayout(false);
			this.topTextTableLayoutPanel.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.pictureDesktop).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.pictureAppIcon).EndInit();
			this.overarchingTableLayoutPanel.ResumeLayout(false);
			this.overarchingTableLayoutPanel.PerformLayout();
			this.contentTableLayoutPanel.ResumeLayout(false);
			this.contentTableLayoutPanel.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400043C RID: 1084
		private global::System.Windows.Forms.Label lblHeader;

		// Token: 0x0400043D RID: 1085
		private global::System.Windows.Forms.Label lblSubHeader;

		// Token: 0x0400043E RID: 1086
		private global::System.Windows.Forms.PictureBox pictureDesktop;

		// Token: 0x0400043F RID: 1087
		private global::System.Windows.Forms.PictureBox pictureAppIcon;

		// Token: 0x04000440 RID: 1088
		private global::System.Windows.Forms.Label lblApplication;

		// Token: 0x04000441 RID: 1089
		private global::System.Windows.Forms.LinkLabel linkAppId;

		// Token: 0x04000442 RID: 1090
		private global::System.Windows.Forms.Label lblFrom;

		// Token: 0x04000443 RID: 1091
		private global::System.Windows.Forms.Label lblFromId;

		// Token: 0x04000444 RID: 1092
		private global::System.Windows.Forms.ProgressBar progress;

		// Token: 0x04000445 RID: 1093
		private global::System.Windows.Forms.Label lblProgressText;

		// Token: 0x04000446 RID: 1094
		private global::System.Windows.Forms.GroupBox groupRule;

		// Token: 0x04000447 RID: 1095
		private global::System.Windows.Forms.GroupBox groupDivider;

		// Token: 0x04000448 RID: 1096
		private global::System.Windows.Forms.Button btnCancel;

		// Token: 0x04000449 RID: 1097
		private global::System.Windows.Forms.TableLayoutPanel topTextTableLayoutPanel;

		// Token: 0x0400044A RID: 1098
		private global::System.Windows.Forms.TableLayoutPanel overarchingTableLayoutPanel;

		// Token: 0x0400044B RID: 1099
		private global::System.Windows.Forms.TableLayoutPanel contentTableLayoutPanel;
	}
}
