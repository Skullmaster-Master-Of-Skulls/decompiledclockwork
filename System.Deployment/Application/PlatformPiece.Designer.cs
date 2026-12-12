namespace System.Deployment.Application
{
	// Token: 0x020000C3 RID: 195
	internal partial class PlatformPiece : global::System.Deployment.Application.ModalPiece
	{
		// Token: 0x060004C6 RID: 1222 RVA: 0x0001847C File Offset: 0x0001747C
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::System.Deployment.Application.PlatformPiece));
			this.lblMessage = new global::System.Windows.Forms.Label();
			this.pictureIcon = new global::System.Windows.Forms.PictureBox();
			this.btnOk = new global::System.Windows.Forms.Button();
			this.linkSupport = new global::System.Windows.Forms.LinkLabel();
			this.overarchingTableLayoutPanel = new global::System.Windows.Forms.TableLayoutPanel();
			((global::System.ComponentModel.ISupportInitialize)this.pictureIcon).BeginInit();
			this.overarchingTableLayoutPanel.SuspendLayout();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.lblMessage, "lblMessage");
			this.lblMessage.Name = "lblMessage";
			componentResourceManager.ApplyResources(this.pictureIcon, "pictureIcon");
			this.pictureIcon.Name = "pictureIcon";
			this.pictureIcon.TabStop = false;
			componentResourceManager.ApplyResources(this.btnOk, "btnOk");
			this.overarchingTableLayoutPanel.SetColumnSpan(this.btnOk, 2);
			this.btnOk.MinimumSize = new global::System.Drawing.Size(75, 23);
			this.btnOk.Name = "btnOk";
			this.btnOk.Click += new global::System.EventHandler(this.btnOk_Click);
			componentResourceManager.ApplyResources(this.linkSupport, "linkSupport");
			this.linkSupport.Name = "linkSupport";
			this.linkSupport.TabStop = true;
			this.linkSupport.LinkClicked += new global::System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkSupport_LinkClicked);
			componentResourceManager.ApplyResources(this.overarchingTableLayoutPanel, "overarchingTableLayoutPanel");
			this.overarchingTableLayoutPanel.Controls.Add(this.pictureIcon, 0, 0);
			this.overarchingTableLayoutPanel.Controls.Add(this.btnOk, 0, 2);
			this.overarchingTableLayoutPanel.Controls.Add(this.linkSupport, 1, 1);
			this.overarchingTableLayoutPanel.Controls.Add(this.lblMessage, 1, 0);
			this.overarchingTableLayoutPanel.MinimumSize = new global::System.Drawing.Size(349, 88);
			this.overarchingTableLayoutPanel.Name = "overarchingTableLayoutPanel";
			componentResourceManager.ApplyResources(this, "$this");
			base.Controls.Add(this.overarchingTableLayoutPanel);
			this.MinimumSize = new global::System.Drawing.Size(373, 112);
			base.Name = "PlatformPiece";
			((global::System.ComponentModel.ISupportInitialize)this.pictureIcon).EndInit();
			this.overarchingTableLayoutPanel.ResumeLayout(false);
			this.overarchingTableLayoutPanel.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000435 RID: 1077
		private global::System.Windows.Forms.Label lblMessage;

		// Token: 0x04000436 RID: 1078
		private global::System.Windows.Forms.PictureBox pictureIcon;

		// Token: 0x04000437 RID: 1079
		private global::System.Windows.Forms.LinkLabel linkSupport;

		// Token: 0x04000438 RID: 1080
		private global::System.Windows.Forms.Button btnOk;

		// Token: 0x04000439 RID: 1081
		private global::System.Windows.Forms.TableLayoutPanel overarchingTableLayoutPanel;
	}
}
