using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace System.Deployment.Application
{
	// Token: 0x020000CF RID: 207
	internal partial class UpdatePiece : ModalPiece
	{
		// Token: 0x06000569 RID: 1385 RVA: 0x0001C924 File Offset: 0x0001B924
		public UpdatePiece(UserInterfaceForm parentForm, UserInterfaceInfo info, ManualResetEvent modalEvent)
		{
			this._info = info;
			this._modalEvent = modalEvent;
			this._modalResult = UserInterfaceModalResult.Cancel;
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
			this.linkAppId.Font = new Font(this.linkAppId.Font, this.linkAppId.Font.Style | FontStyle.Bold);
			this.lblFromId.Font = new Font(this.lblFromId.Font, this.lblFromId.Font.Style | FontStyle.Bold);
			parentForm.ActiveControl = this.btnOk;
			parentForm.ResumeLayout(false);
			parentForm.PerformLayout();
			parentForm.Visible = true;
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x0001D33C File Offset: 0x0001C33C
		private void InitializeContent()
		{
			this.pictureDesktop.Image = Resources.GetImage("setup.bmp");
			this.lblSubHeader.Text = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("UI_UpdateSubHeader"), new object[] { UserInterface.LimitDisplayTextLength(this._info.productName) });
			this.linkAppId.Text = this._info.productName;
			this.linkAppId.Links.Clear();
			if (UserInterface.IsValidHttpUrl(this._info.supportUrl))
			{
				this.linkAppId.Links.Add(0, this._info.productName.Length, this._info.supportUrl);
			}
			this.lblFromId.Text = this._info.sourceSite;
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x0001D413 File Offset: 0x0001C413
		private void linkAppId_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			this.linkAppId.LinkVisited = true;
			UserInterface.LaunchUrlInBrowser(e.Link.LinkData.ToString());
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x0001D436 File Offset: 0x0001C436
		private void btnOk_Click(object sender, EventArgs e)
		{
			this._modalResult = UserInterfaceModalResult.Ok;
			this._modalEvent.Set();
			base.Enabled = false;
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x0001D452 File Offset: 0x0001C452
		private void btnSkip_Click(object sender, EventArgs e)
		{
			this._modalResult = UserInterfaceModalResult.Skip;
			this._modalEvent.Set();
			base.Enabled = false;
		}

		// Token: 0x04000489 RID: 1161
		private UserInterfaceInfo _info;
	}
}
