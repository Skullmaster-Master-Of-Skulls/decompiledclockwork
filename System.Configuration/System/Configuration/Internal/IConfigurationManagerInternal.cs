using System;
using System.Runtime.InteropServices;

namespace System.Configuration.Internal
{
	/// <summary>Defines an interface used by the .NET Framework to initialize configuration properties.</summary>
	// Token: 0x020000B0 RID: 176
	[ComVisible(false)]
	public interface IConfigurationManagerInternal
	{
		/// <summary>Gets a value that specifies whether user configuration settings are supported.</summary>
		/// <returns>
		///   <see langword="true" /> if the configuration system supports user configuration settings; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000218 RID: 536
		// (get) Token: 0x060006EF RID: 1775
		bool SupportsUserConfig { get; }

		/// <summary>Gets a value representing the configuration system's status.</summary>
		/// <returns>
		///   <see langword="true" /> if the configuration system is in the process of being initialized; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000219 RID: 537
		// (get) Token: 0x060006F0 RID: 1776
		bool SetConfigurationSystemInProgress { get; }

		/// <summary>Gets the configuration path for the Machine.config file.</summary>
		/// <returns>A string value representing the path of the Machine.config file.</returns>
		// Token: 0x1700021A RID: 538
		// (get) Token: 0x060006F1 RID: 1777
		string MachineConfigPath { get; }

		/// <summary>Gets the configuration file name related to the application path.</summary>
		/// <returns>A string value representing a configuration file name.</returns>
		// Token: 0x1700021B RID: 539
		// (get) Token: 0x060006F2 RID: 1778
		string ApplicationConfigUri { get; }

		/// <summary>Gets the product name of the application based on the entry assembly.</summary>
		/// <returns>A string value representing the product name of the application.</returns>
		// Token: 0x1700021C RID: 540
		// (get) Token: 0x060006F3 RID: 1779
		string ExeProductName { get; }

		/// <summary>Gets the product version of the application based on the entry assembly.</summary>
		/// <returns>A string value representing the product version of the application.</returns>
		// Token: 0x1700021D RID: 541
		// (get) Token: 0x060006F4 RID: 1780
		string ExeProductVersion { get; }

		/// <summary>Gets the roaming configuration directory of the application based on the entry assembly.</summary>
		/// <returns>A string value representing the roaming configuration directory of the application.</returns>
		// Token: 0x1700021E RID: 542
		// (get) Token: 0x060006F5 RID: 1781
		string ExeRoamingConfigDirectory { get; }

		/// <summary>Gets the roaming user's configuration path based on the application's entry assembly.</summary>
		/// <returns>A string value representing the roaming user's configuration path.</returns>
		// Token: 0x1700021F RID: 543
		// (get) Token: 0x060006F6 RID: 1782
		string ExeRoamingConfigPath { get; }

		/// <summary>Gets the local configuration directory of the application based on the entry assembly.</summary>
		/// <returns>A string representing the local configuration directory.</returns>
		// Token: 0x17000220 RID: 544
		// (get) Token: 0x060006F7 RID: 1783
		string ExeLocalConfigDirectory { get; }

		/// <summary>Gets the local configuration path of the application based on the entry assembly.</summary>
		/// <returns>A string value representing the local configuration path of the application.</returns>
		// Token: 0x17000221 RID: 545
		// (get) Token: 0x060006F8 RID: 1784
		string ExeLocalConfigPath { get; }

		/// <summary>Gets the name of the file used to store user configuration settings.</summary>
		/// <returns>A string specifying the name of the file used to store user configuration.</returns>
		// Token: 0x17000222 RID: 546
		// (get) Token: 0x060006F9 RID: 1785
		string UserConfigFilename { get; }
	}
}
