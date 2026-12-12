namespace System.Deployment.Application
{
	// Token: 0x020000C8 RID: 200
	internal partial class SplashPiece : global::System.Deployment.Application.FormPiece
	{
		// Token: 0x06000504 RID: 1284 RVA: 0x0001AD5F File Offset: 0x00019D5F
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			if (disposing)
			{
				this.End();
			}
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x0001AD74 File Offset: 0x00019D74
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::System.Deployment.Application.SplashPiece));
			this.pictureWait = new global::System.Windows.Forms.PictureBox();
			this.lblNote = new global::System.Windows.Forms.Label();
			this.overarchingTableLayoutPanel = new global::System.Windows.Forms.TableLayoutPanel();
			((global::System.ComponentModel.ISupportInitialize)this.pictureWait).BeginInit();
			this.overarchingTableLayoutPanel.SuspendLayout();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.pictureWait, "pictureWait");
			this.pictureWait.Name = "pictureWait";
			this.pictureWait.TabStop = false;
			componentResourceManager.ApplyResources(this.lblNote, "lblNote");
			this.lblNote.Name = "lblNote";
			componentResourceManager.ApplyResources(this.overarchingTableLayoutPanel, "overarchingTableLayoutPanel");
			this.overarchingTableLayoutPanel.Controls.Add(this.pictureWait, 0, 0);
			this.overarchingTableLayoutPanel.Controls.Add(this.lblNote, 0, 1);
			this.overarchingTableLayoutPanel.Name = "overarchingTableLayoutPanel";
			componentResourceManager.ApplyResources(this, "$this");
			base.Controls.Add(this.overarchingTableLayoutPanel);
			base.Name = "SplashPiece";
			((global::System.ComponentModel.ISupportInitialize)this.pictureWait).EndInit();
			this.overarchingTableLayoutPanel.ResumeLayout(false);
			this.overarchingTableLayoutPanel.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000461 RID: 1121
		private global::System.Windows.Forms.PictureBox pictureWait;

		// Token: 0x04000462 RID: 1122
		private global::System.Windows.Forms.Label lblNote;

		// Token: 0x04000464 RID: 1124
		private global::System.Windows.Forms.TableLayoutPanel overarchingTableLayoutPanel;
	}
}
