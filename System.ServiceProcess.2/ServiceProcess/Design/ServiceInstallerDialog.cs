using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace System.ServiceProcess.Design
{
	/// <summary>Provides a dialog box, which prompts for account information of a Windows Service application.</summary>
	// Token: 0x02000024 RID: 36
	public partial class ServiceInstallerDialog : Form
	{
		/// <summary>Initializes a new instance of the service account form.</summary>
		// Token: 0x060000F9 RID: 249 RVA: 0x000061ED File Offset: 0x000043ED
		public ServiceInstallerDialog()
		{
			this.InitializeComponent();
		}

		/// <summary>Gets or sets the password for the service account form.</summary>
		/// <returns>A string representing the password in the service account form. The default is an empty string ("").</returns>
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000FA RID: 250 RVA: 0x000061FB File Offset: 0x000043FB
		// (set) Token: 0x060000FB RID: 251 RVA: 0x00006208 File Offset: 0x00004408
		public string Password
		{
			get
			{
				return this.passwordEdit.Text;
			}
			set
			{
				this.passwordEdit.Text = value;
			}
		}

		/// <summary>Gets the dialog result for the service account form.</summary>
		/// <returns>A <see cref="T:System.ServiceProcess.Design.ServiceInstallerDialogResult" /> indicating the user response to the dialog box. The default is <see langword="OK" />.</returns>
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000FC RID: 252 RVA: 0x00006216 File Offset: 0x00004416
		public ServiceInstallerDialogResult Result
		{
			get
			{
				return this.result;
			}
		}

		/// <summary>Gets or sets the user name for the service account form.</summary>
		/// <returns>A string representing the user name in the service account form. The default is an empty string ("").</returns>
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000FD RID: 253 RVA: 0x0000621E File Offset: 0x0000441E
		// (set) Token: 0x060000FE RID: 254 RVA: 0x0000622B File Offset: 0x0000442B
		public string Username
		{
			get
			{
				return this.usernameEdit.Text;
			}
			set
			{
				this.usernameEdit.Text = value;
			}
		}

		/// <summary>Begins running a standard application message loop and displays the service account form.</summary>
		// Token: 0x060000FF RID: 255 RVA: 0x00006239 File Offset: 0x00004439
		[STAThread]
		public static void Main()
		{
			Application.Run(new ServiceInstallerDialog());
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00006840 File Offset: 0x00004A40
		private void cancelButton_Click(object sender, EventArgs e)
		{
			this.result = ServiceInstallerDialogResult.Canceled;
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00006850 File Offset: 0x00004A50
		private void okButton_Click(object sender, EventArgs e)
		{
			this.result = ServiceInstallerDialogResult.OK;
			if (this.passwordEdit.Text == this.confirmPassword.Text)
			{
				base.DialogResult = DialogResult.OK;
				return;
			}
			MessageBoxOptions messageBoxOptions = (MessageBoxOptions)0;
			Control control = this;
			while (control.RightToLeft == RightToLeft.Inherit)
			{
				control = control.Parent;
			}
			if (control.RightToLeft == RightToLeft.Yes)
			{
				messageBoxOptions = MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading;
			}
			base.DialogResult = DialogResult.None;
			MessageBox.Show(Res.GetString("Label_MissmatchedPasswords"), Res.GetString("Label_SetServiceLogin"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, messageBoxOptions);
			this.passwordEdit.Text = string.Empty;
			this.confirmPassword.Text = string.Empty;
			this.passwordEdit.Focus();
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00006900 File Offset: 0x00004B00
		private void ServiceInstallerDialog_HelpButtonClicked(object sender, CancelEventArgs e)
		{
			e.Cancel = true;
		}

		// Token: 0x04000232 RID: 562
		private ServiceInstallerDialogResult result;
	}
}
