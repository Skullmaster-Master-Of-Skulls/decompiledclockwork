namespace System.Deployment.Application
{
	// Token: 0x0200004D RID: 77
	internal partial class ErrorPiece : global::System.Deployment.Application.ModalPiece
	{
		// Token: 0x06000265 RID: 613 RVA: 0x0000F384 File Offset: 0x0000E384
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::System.Deployment.Application.ErrorPiece));
			this.lblMessage = new global::System.Windows.Forms.Label();
			this.pictureIcon = new global::System.Windows.Forms.PictureBox();
			this.btnOk = new global::System.Windows.Forms.Button();
			this.btnSupport = new global::System.Windows.Forms.Button();
			this.okDetailsTableLayoutPanel = new global::System.Windows.Forms.TableLayoutPanel();
			this.overarchingTableLayoutPanel = new global::System.Windows.Forms.TableLayoutPanel();
			this.errorLink = new global::System.Windows.Forms.LinkLabel();
			((global::System.ComponentModel.ISupportInitialize)this.pictureIcon).BeginInit();
			this.okDetailsTableLayoutPanel.SuspendLayout();
			this.overarchingTableLayoutPanel.SuspendLayout();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.lblMessage, "lblMessage");
			this.lblMessage.Name = "lblMessage";
			componentResourceManager.ApplyResources(this.pictureIcon, "pictureIcon");
			this.pictureIcon.Name = "pictureIcon";
			this.pictureIcon.TabStop = false;
			componentResourceManager.ApplyResources(this.btnOk, "btnOk");
			this.btnOk.MinimumSize = new global::System.Drawing.Size(75, 23);
			this.btnOk.Name = "btnOk";
			this.btnOk.Click += new global::System.EventHandler(this.btnOk_Click);
			componentResourceManager.ApplyResources(this.btnSupport, "btnSupport");
			this.btnSupport.MinimumSize = new global::System.Drawing.Size(75, 23);
			this.btnSupport.Name = "btnSupport";
			this.btnSupport.Click += new global::System.EventHandler(this.btnSupport_Click);
			componentResourceManager.ApplyResources(this.okDetailsTableLayoutPanel, "okDetailsTableLayoutPanel");
			this.overarchingTableLayoutPanel.SetColumnSpan(this.okDetailsTableLayoutPanel, 2);
			this.okDetailsTableLayoutPanel.Controls.Add(this.btnOk, 0, 0);
			this.okDetailsTableLayoutPanel.Controls.Add(this.btnSupport, 1, 0);
			this.okDetailsTableLayoutPanel.Name = "okDetailsTableLayoutPanel";
			componentResourceManager.ApplyResources(this.overarchingTableLayoutPanel, "overarchingTableLayoutPanel");
			this.overarchingTableLayoutPanel.Controls.Add(this.pictureIcon, 0, 0);
			this.overarchingTableLayoutPanel.Controls.Add(this.okDetailsTableLayoutPanel, 0, 2);
			this.overarchingTableLayoutPanel.Controls.Add(this.lblMessage, 1, 0);
			this.overarchingTableLayoutPanel.Controls.Add(this.errorLink, 1, 1);
			this.overarchingTableLayoutPanel.MinimumSize = new global::System.Drawing.Size(348, 99);
			this.overarchingTableLayoutPanel.Name = "overarchingTableLayoutPanel";
			componentResourceManager.ApplyResources(this.errorLink, "errorLink");
			this.errorLink.MinimumSize = new global::System.Drawing.Size(300, 32);
			this.errorLink.Name = "errorLink";
			this.errorLink.LinkClicked += new global::System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.errorLink_LinkClicked);
			componentResourceManager.ApplyResources(this, "$this");
			base.Controls.Add(this.overarchingTableLayoutPanel);
			this.MinimumSize = new global::System.Drawing.Size(373, 124);
			base.Name = "ErrorPiece";
			((global::System.ComponentModel.ISupportInitialize)this.pictureIcon).EndInit();
			this.okDetailsTableLayoutPanel.ResumeLayout(false);
			this.okDetailsTableLayoutPanel.PerformLayout();
			this.overarchingTableLayoutPanel.ResumeLayout(false);
			this.overarchingTableLayoutPanel.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040001D8 RID: 472
		private global::System.Windows.Forms.Label lblMessage;

		// Token: 0x040001D9 RID: 473
		private global::System.Windows.Forms.PictureBox pictureIcon;

		// Token: 0x040001DA RID: 474
		private global::System.Windows.Forms.Button btnOk;

		// Token: 0x040001DB RID: 475
		private global::System.Windows.Forms.Button btnSupport;

		// Token: 0x040001DC RID: 476
		private global::System.Windows.Forms.TableLayoutPanel okDetailsTableLayoutPanel;

		// Token: 0x040001DD RID: 477
		private global::System.Windows.Forms.TableLayoutPanel overarchingTableLayoutPanel;

		// Token: 0x040001DE RID: 478
		private global::System.Windows.Forms.LinkLabel errorLink;
	}
}
