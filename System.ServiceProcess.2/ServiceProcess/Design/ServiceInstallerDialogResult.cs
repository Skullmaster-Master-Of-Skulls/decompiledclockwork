using System;

namespace System.ServiceProcess.Design
{
	/// <summary>Specifies the return value of a <see cref="T:System.ServiceProcess.Design.ServiceInstallerDialog" /> form.</summary>
	// Token: 0x02000023 RID: 35
	public enum ServiceInstallerDialogResult
	{
		/// <summary>The dialog return value is <see langword="OK" />. This value typically indicates that the user confirmed the account properties and pressed the <see langword="OK" /> button to close the dialog.</summary>
		// Token: 0x04000225 RID: 549
		OK,
		/// <summary>Install the service with a system account rather than a user account. This value typically indicates that the dialog was not displayed to the user. For example, the <see cref="P:System.ServiceProcess.ServiceProcessInstaller.Account" /> property is set to something other than <see langword="User" />.</summary>
		// Token: 0x04000226 RID: 550
		UseSystem,
		/// <summary>The dialog return value is <see langword="Canceled" />. This value typically indicates that the user canceled out of the dialog without setting the account fields.</summary>
		// Token: 0x04000227 RID: 551
		Canceled
	}
}
