using System;

namespace NLog.Config
{
	/// <summary>
	/// Implemented by objects which support installation and uninstallation.
	/// </summary>
	// Token: 0x0200004B RID: 75
	public interface IInstallable
	{
		/// <summary>
		/// Performs installation which requires administrative permissions.
		/// </summary>
		/// <param name="installationContext">The installation context.</param>
		// Token: 0x06000160 RID: 352
		void Install(InstallationContext installationContext);

		/// <summary>
		/// Performs uninstallation which requires administrative permissions.
		/// </summary>
		/// <param name="installationContext">The installation context.</param>
		// Token: 0x06000161 RID: 353
		void Uninstall(InstallationContext installationContext);

		/// <summary>
		/// Determines whether the item is installed.
		/// </summary>
		/// <param name="installationContext">The installation context.</param>
		/// <returns>
		/// Value indicating whether the item is installed or null if it is not possible to determine.
		/// </returns>
		// Token: 0x06000162 RID: 354
		bool? IsInstalled(InstallationContext installationContext);
	}
}
