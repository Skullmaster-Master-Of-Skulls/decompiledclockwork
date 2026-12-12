using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace System.Deployment.Application
{
	// Token: 0x020000C5 RID: 197
	internal partial class ProgressPiece : FormPiece, IDownloadNotification
	{
		// Token: 0x060004CE RID: 1230 RVA: 0x00018908 File Offset: 0x00017908
		public ProgressPiece(UserInterfaceForm parentForm, UserInterfaceInfo info)
		{
			this._info = info;
			base.SuspendLayout();
			this.InitializeComponent();
			this.InitializeContent();
			base.ResumeLayout(false);
			parentForm.SuspendLayout();
			parentForm.SwitchUserInterfacePiece(this);
			parentForm.Text = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("UI_ProgressTitle"), new object[]
			{
				0,
				this._info.formTitle
			});
			parentForm.MinimizeBox = true;
			parentForm.MaximizeBox = false;
			parentForm.ControlBox = true;
			this.lblHeader.Font = new Font(this.lblHeader.Font, this.lblHeader.Font.Style | FontStyle.Bold);
			this.linkAppId.Font = new Font(this.linkAppId.Font, this.linkAppId.Font.Style | FontStyle.Bold);
			this.lblFromId.Font = new Font(this.lblFromId.Font, this.lblFromId.Font.Style | FontStyle.Bold);
			parentForm.ActiveControl = this.btnCancel;
			parentForm.ResumeLayout(false);
			parentForm.PerformLayout();
			parentForm.Visible = true;
			this.updateUIMethodInvoker = new MethodInvoker(this.UpdateUI);
			this.disableMethodInvoker = new MethodInvoker(this.Disable);
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x00018A64 File Offset: 0x00017A64
		public void DownloadModified(object sender, DownloadEventArgs e)
		{
			if (this._userCancelling)
			{
				FileDownloader fileDownloader = (FileDownloader)sender;
				fileDownloader.Cancel();
				return;
			}
			this._downloadData = e;
			if (this._info.iconFilePath != null && this._appIconBitmap == null && e.Cookie != null && File.Exists(this._info.iconFilePath))
			{
				using (Icon icon = Icon.ExtractAssociatedIcon(this._info.iconFilePath))
				{
					this._appIconBitmap = this.TryGet32x32Bitmap(icon);
				}
			}
			base.BeginInvoke(this.updateUIMethodInvoker);
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x00018B04 File Offset: 0x00017B04
		public void DownloadCompleted(object sender, DownloadEventArgs e)
		{
			base.BeginInvoke(this.disableMethodInvoker);
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x00018B14 File Offset: 0x00017B14
		public override bool OnClosing()
		{
			bool flag = base.OnClosing();
			if (!base.Enabled)
			{
				return false;
			}
			this._userCancelling = true;
			return flag;
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x0001921C File Offset: 0x0001821C
		private void InitializeContent()
		{
			this.pictureDesktop.Image = Resources.GetImage("setup.bmp");
			this.lblHeader.Text = this._info.formTitle;
			using (Icon icon = Resources.GetIcon("defaultappicon.ico"))
			{
				this.pictureAppIcon.Image = this.TryGet32x32Bitmap(icon);
			}
			this.linkAppId.Text = this._info.productName;
			this.linkAppId.Links.Clear();
			if (UserInterface.IsValidHttpUrl(this._info.supportUrl))
			{
				this.linkAppId.Links.Add(0, this._info.productName.Length, this._info.supportUrl);
			}
			this.lblFromId.Text = this._info.sourceSite;
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x00019308 File Offset: 0x00018308
		private void linkAppId_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			this.linkAppId.LinkVisited = true;
			UserInterface.LaunchUrlInBrowser(e.Link.LinkData.ToString());
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x0001932B File Offset: 0x0001832B
		private void btnCancel_Click(object sender, EventArgs e)
		{
			this._userCancelling = true;
			this.Disable();
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x0001933A File Offset: 0x0001833A
		private void Disable()
		{
			this.lblProgressText.Text = Resources.GetString("UI_ProgressDone");
			base.Enabled = false;
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x00019358 File Offset: 0x00018358
		private Bitmap TryGet32x32Bitmap(Icon icon)
		{
			Bitmap bitmap2;
			using (Icon icon2 = new Icon(icon, 32, 32))
			{
				Bitmap bitmap = icon2.ToBitmap();
				bitmap.MakeTransparent();
				bitmap2 = bitmap;
			}
			return bitmap2;
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x0001939C File Offset: 0x0001839C
		private void UpdateUI()
		{
			if (base.IsDisposed)
			{
				return;
			}
			base.SuspendLayout();
			this.lblProgressText.Text = ProgressPiece.FormatProgressText(this._downloadData.BytesCompleted, this._downloadData.BytesTotal);
			this.progress.Minimum = 0;
			long bytesTotal = this._downloadData.BytesTotal;
			int num2;
			int num3;
			if (bytesTotal > 2147483647L)
			{
				float num = (float)bytesTotal / 2.1474836E+09f;
				num2 = (int)((float)this._downloadData.BytesCompleted / num);
				num3 = int.MaxValue;
			}
			else
			{
				num2 = (int)this._downloadData.BytesCompleted;
				num3 = (int)bytesTotal;
			}
			this.progress.Maximum = num3;
			this.progress.Value = num2;
			Form form = base.FindForm();
			form.Text = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("UI_ProgressTitle"), new object[]
			{
				this._downloadData.Progress,
				this._info.formTitle
			});
			if (!this._appIconShown && this._appIconBitmap != null)
			{
				this.pictureAppIcon.Image = this._appIconBitmap;
				this._appIconShown = true;
			}
			base.ResumeLayout(false);
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x000194D4 File Offset: 0x000184D4
		private static string FormatProgressText(long completed, long total)
		{
			return string.Format(CultureInfo.CurrentUICulture, Resources.GetString("UI_ProgressText"), new object[]
			{
				ProgressPiece.FormatBytes(completed),
				ProgressPiece.FormatBytes(total)
			});
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x00019510 File Offset: 0x00018510
		private static string FormatBytes(long bytes)
		{
			int num = Array.BinarySearch<long>(ProgressPiece._bytesFormatRanges, bytes);
			num = ((num >= 0) ? (num + 1) : (~num));
			return string.Format(CultureInfo.CurrentUICulture, Resources.GetString(ProgressPiece._bytesFormatStrings[num]), new object[] { (num == 0) ? ((float)bytes) : ((float)bytes / (float)ProgressPiece._bytesFormatRanges[(num - 1) / 3 * 3]) });
		}

		// Token: 0x0400044C RID: 1100
		private UserInterfaceInfo _info;

		// Token: 0x0400044D RID: 1101
		private bool _userCancelling;

		// Token: 0x0400044E RID: 1102
		private DownloadEventArgs _downloadData;

		// Token: 0x0400044F RID: 1103
		private Bitmap _appIconBitmap;

		// Token: 0x04000450 RID: 1104
		private bool _appIconShown;

		// Token: 0x04000451 RID: 1105
		private MethodInvoker disableMethodInvoker;

		// Token: 0x04000452 RID: 1106
		private MethodInvoker updateUIMethodInvoker;

		// Token: 0x04000453 RID: 1107
		private static long[] _bytesFormatRanges = new long[] { 1024L, 10240L, 102400L, 1048576L, 10485760L, 104857600L, 1073741824L, 10737418240L, 107374182400L };

		// Token: 0x04000454 RID: 1108
		private static string[] _bytesFormatStrings = new string[] { "UI_ProgressBytesInBytes", "UI_ProgressBytesIn1KB", "UI_ProgressBytesIn10KB", "UI_ProgressBytesIn100KB", "UI_ProgressBytesIn1MB", "UI_ProgressBytesIn10MB", "UI_ProgressBytesIn100MB", "UI_ProgressBytesIn1GB", "UI_ProgressBytesIn10GB", "UI_ProgressBytesIn100GB" };
	}
}
