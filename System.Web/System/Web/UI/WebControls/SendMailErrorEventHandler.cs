using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents the method that handles the <see langword="SendMailError" /> event of controls such as the <see cref="T:System.Web.UI.WebControls.ChangePassword" /> control, the <see cref="T:System.Web.UI.WebControls.CreateUserWizard" /> control, and the <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">A <see cref="T:System.Web.UI.WebControls.SendMailErrorEventArgs" /> object that contains the event data.</param>
	// Token: 0x020004C2 RID: 1218
	// (Invoke) Token: 0x06003CA7 RID: 15527
	public delegate void SendMailErrorEventHandler(object sender, SendMailErrorEventArgs e);
}
