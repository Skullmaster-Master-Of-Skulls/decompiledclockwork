using System;
using System.Security.Permissions;

namespace System.Configuration
{
	/// <summary>Provides access to the protected-configuration providers for the current application's configuration file.</summary>
	// Token: 0x0200007B RID: 123
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public static class ProtectedConfiguration
	{
		/// <summary>Gets a collection of the installed protected-configuration providers.</summary>
		/// <returns>A <see cref="T:System.Configuration.ProtectedConfigurationProviderCollection" /> collection of installed <see cref="T:System.Configuration.ProtectedConfigurationProvider" /> objects.</returns>
		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060004B5 RID: 1205 RVA: 0x00019468 File Offset: 0x00017668
		public static ProtectedConfigurationProviderCollection Providers
		{
			get
			{
				ProtectedConfigurationSection protectedConfigurationSection = PrivilegedConfigurationManager.GetSection("configProtectedData") as ProtectedConfigurationSection;
				if (protectedConfigurationSection == null)
				{
					return new ProtectedConfigurationProviderCollection();
				}
				return protectedConfigurationSection.GetAllProviders();
			}
		}

		/// <summary>Gets the name of the default protected-configuration provider.</summary>
		/// <returns>The name of the default protected-configuration provider.</returns>
		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060004B6 RID: 1206 RVA: 0x00019494 File Offset: 0x00017694
		public static string DefaultProvider
		{
			get
			{
				ProtectedConfigurationSection protectedConfigurationSection = PrivilegedConfigurationManager.GetSection("configProtectedData") as ProtectedConfigurationSection;
				if (protectedConfigurationSection != null)
				{
					return protectedConfigurationSection.DefaultProvider;
				}
				return "";
			}
		}

		/// <summary>The name of the RSA provider.</summary>
		// Token: 0x040002CB RID: 715
		public const string RsaProviderName = "RsaProtectedConfigurationProvider";

		/// <summary>The name of the data protection provider.</summary>
		// Token: 0x040002CC RID: 716
		public const string DataProtectionProviderName = "DataProtectionConfigurationProvider";

		/// <summary>The name of the protected data section.</summary>
		// Token: 0x040002CD RID: 717
		public const string ProtectedDataSectionName = "configProtectedData";
	}
}
