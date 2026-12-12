using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace System.Deployment.Application
{
	// Token: 0x02000074 RID: 116
	internal partial class MaintenancePiece : ModalPiece
	{
		// Token: 0x0600038B RID: 907 RVA: 0x000140D8 File Offset: 0x000130D8
		public MaintenancePiece(UserInterfaceForm parentForm, UserInterfaceInfo info, MaintenanceInfo maintenanceInfo, ManualResetEvent modalEvent)
		{
			this._modalResult = UserInterfaceModalResult.Cancel;
			this._info = info;
			this._maintenanceInfo = maintenanceInfo;
			this._modalEvent = modalEvent;
			base.SuspendLayout();
			this.InitializeComponent();
			this.InitializeContent();
			base.ResumeLayout(false);
			parentForm.SuspendLayout();
			parentForm.SwitchUserInterfacePiece(this);
			parentForm.Text = this._info.formTitle;
			parentForm.MinimizeBox = false;
			parentForm.MaximizeBox = false;
			parentForm.ControlBox = true;
			this.lblHeader.Font = new Font(this.lblHeader.Font, this.lblHeader.Font.Style | FontStyle.Bold);
			parentForm.ActiveControl = this.btnCancel;
			parentForm.ResumeLayout(false);
			parentForm.PerformLayout();
			parentForm.Visible = true;
		}

		// Token: 0x0600038D RID: 909 RVA: 0x00014B70 File Offset: 0x00013B70
		private void InitializeContent()
		{
			this.pictureDesktop.Image = Resources.GetImage("setup.bmp");
			this.pictureRestore.Enabled = (this._maintenanceInfo.maintenanceFlags & MaintenanceFlags.RestorationPossible) != MaintenanceFlags.ClearFlag;
			Bitmap bitmap = (Bitmap)Resources.GetImage("restore.bmp");
			bitmap.MakeTransparent();
			this.pictureRestore.Image = bitmap;
			Bitmap bitmap2 = (Bitmap)Resources.GetImage("remove.bmp");
			bitmap2.MakeTransparent();
			this.pictureRemove.Image = bitmap2;
			this.lblHeader.Text = this._info.productName;
			this.radioRestore.Checked = (this._maintenanceInfo.maintenanceFlags & MaintenanceFlags.RestorationPossible) != MaintenanceFlags.ClearFlag;
			this.radioRestore.Enabled = (this._maintenanceInfo.maintenanceFlags & MaintenanceFlags.RestorationPossible) != MaintenanceFlags.ClearFlag;
			this.radioRemove.Checked = (this._maintenanceInfo.maintenanceFlags & MaintenanceFlags.RestorationPossible) == MaintenanceFlags.ClearFlag;
			this.btnHelp.Enabled = UserInterface.IsValidHttpUrl(this._info.supportUrl);
		}

		// Token: 0x0600038E RID: 910 RVA: 0x00014C7C File Offset: 0x00013C7C
		private void btnOk_Click(object sender, EventArgs e)
		{
			this._modalResult = UserInterfaceModalResult.Ok;
			this._modalEvent.Set();
			base.Enabled = false;
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00014C98 File Offset: 0x00013C98
		private void btnCancel_Click(object sender, EventArgs e)
		{
			this._modalResult = UserInterfaceModalResult.Cancel;
			this._modalEvent.Set();
			base.Enabled = false;
		}

		// Token: 0x06000390 RID: 912 RVA: 0x00014CB4 File Offset: 0x00013CB4
		private void btnHelp_Click(object sender, EventArgs e)
		{
			if (UserInterface.IsValidHttpUrl(this._info.supportUrl))
			{
				UserInterface.LaunchUrlInBrowser(this._info.supportUrl);
			}
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00014CD8 File Offset: 0x00013CD8
		private void radioRestore_CheckedChanged(object sender, EventArgs e)
		{
			if (this.radioRestore.Checked)
			{
				this._maintenanceInfo.maintenanceFlags |= MaintenanceFlags.RestoreSelected;
				return;
			}
			this._maintenanceInfo.maintenanceFlags &= ~MaintenanceFlags.RestoreSelected;
		}

		// Token: 0x06000392 RID: 914 RVA: 0x00014D0F File Offset: 0x00013D0F
		private void radioRemove_CheckedChanged(object sender, EventArgs e)
		{
			if (this.radioRemove.Checked)
			{
				this._maintenanceInfo.maintenanceFlags |= MaintenanceFlags.RemoveSelected;
				return;
			}
			this._maintenanceInfo.maintenanceFlags &= ~MaintenanceFlags.RemoveSelected;
		}

		// Token: 0x04000297 RID: 663
		private UserInterfaceInfo _info;

		// Token: 0x04000298 RID: 664
		private MaintenanceInfo _maintenanceInfo;
	}
}
