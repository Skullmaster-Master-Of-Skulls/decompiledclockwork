using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Security.Permissions;
using System.Web.Hosting;

namespace System.Web.Configuration
{
	/// <summary>Provides access to configuration files as they apply to Web applications.</summary>
	// Token: 0x02000775 RID: 1909
	public static class WebConfigurationManager
	{
		/// <summary>Gets the Web site's application settings.</summary>
		/// <returns>A <see cref="T:System.Collections.Specialized.NameValueCollection" /> object that contains the <see cref="T:System.Configuration.AppSettingsSection" /> object for the current Web application's default configuration. </returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A valid <see cref="T:System.Collections.Specialized.NameValueCollection" /> object could not be retrieved with the application settings data.</exception>
		// Token: 0x17001AEA RID: 6890
		// (get) Token: 0x06005BF4 RID: 23540 RVA: 0x0013E849 File Offset: 0x0013CA49
		public static NameValueCollection AppSettings
		{
			get
			{
				return ConfigurationManager.AppSettings;
			}
		}

		/// <summary>Gets the Web site's connection strings.</summary>
		/// <returns>A <see cref="T:System.Configuration.ConnectionStringSettingsCollection" /> object that contains the contents of the <see cref="T:System.Configuration.ConnectionStringsSection" /> object for the current Web application's default configuration. </returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A valid <see cref="T:System.Configuration.ConnectionStringSettingsCollection" /> object could not be retrieved.</exception>
		// Token: 0x17001AEB RID: 6891
		// (get) Token: 0x06005BF5 RID: 23541 RVA: 0x0013E850 File Offset: 0x0013CA50
		public static ConnectionStringSettingsCollection ConnectionStrings
		{
			get
			{
				return ConfigurationManager.ConnectionStrings;
			}
		}

		/// <summary>Retrieves the specified configuration section from the current Web application's configuration file.</summary>
		/// <param name="sectionName">The configuration section name.</param>
		/// <returns>The specified configuration section object, or <see langword="null" /> if the section does not exist. Remember that security restrictions exist on the use of <see cref="M:System.Web.Configuration.WebConfigurationManager.GetSection(System.String)" /> as a runtime operation. You might not be able to access a section at run time for modifications, for example.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A valid configuration file could not be loaded.</exception>
		// Token: 0x06005BF6 RID: 23542 RVA: 0x0013E857 File Offset: 0x0013CA57
		public static object GetSection(string sectionName)
		{
			if (HttpConfigurationSystem.UseHttpConfigurationSystem)
			{
				return HttpConfigurationSystem.GetSection(sectionName);
			}
			return ConfigurationManager.GetSection(sectionName);
		}

		/// <summary>Retrieves the specified configuration section from the Web application's configuration file at the specified location.</summary>
		/// <param name="sectionName">The configuration section name.</param>
		/// <param name="path">The virtual configuration file path.</param>
		/// <returns>The specified configuration section object, or <see langword="null" /> if the section does not exist. Remember that security restrictions exist on the use of <see cref="M:System.Web.Configuration.WebConfigurationManager.GetSection(System.String,System.String)" /> as a run-time operation. You might not be able to access a section at run time for modifications, for instance.</returns>
		/// <exception cref="T:System.InvalidOperationException">The method is called from outside a Web application.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A valid configuration file could not be loaded.</exception>
		// Token: 0x06005BF7 RID: 23543 RVA: 0x0013E86D File Offset: 0x0013CA6D
		public static object GetSection(string sectionName, string path)
		{
			if (HttpConfigurationSystem.UseHttpConfigurationSystem)
			{
				return HttpConfigurationSystem.GetSection(sectionName, path);
			}
			throw new InvalidOperationException(SR.GetString("Config_GetSectionWithPathArgInvalid"));
		}

		/// <summary>Retrieves the specified configuration section from the current Web application's configuration file.</summary>
		/// <param name="sectionName">The configuration section name.</param>
		/// <returns>The specified configuration section object, or <see langword="null" /> if the section does not exist, or an internal object if the section is not accessible at run time.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A valid configuration file could not be loaded.</exception>
		// Token: 0x06005BF8 RID: 23544 RVA: 0x0013E88D File Offset: 0x0013CA8D
		public static object GetWebApplicationSection(string sectionName)
		{
			if (HttpConfigurationSystem.UseHttpConfigurationSystem)
			{
				return HttpConfigurationSystem.GetApplicationSection(sectionName);
			}
			return ConfigurationManager.GetSection(sectionName);
		}

		// Token: 0x06005BF9 RID: 23545 RVA: 0x0013E8A4 File Offset: 0x0013CAA4
		private static Configuration OpenWebConfigurationImpl(WebLevel webLevel, ConfigurationFileMap fileMap, string path, string site, string locationSubPath, string server, string userName, string password, IntPtr userToken)
		{
			VirtualPath virtualPath;
			if (HostingEnvironment.IsHosted)
			{
				virtualPath = VirtualPath.CreateNonRelativeAllowNull(path);
			}
			else
			{
				virtualPath = VirtualPath.CreateAbsoluteAllowNull(path);
			}
			return WebConfigurationHost.OpenConfiguration(webLevel, fileMap, virtualPath, site, locationSubPath, server, userName, password, userToken);
		}

		/// <summary>Opens the machine-configuration file on the current computer as a <see cref="T:System.Configuration.Configuration" /> object to allow read or write operations.</summary>
		/// <returns>A <see cref="T:System.Configuration.Configuration" /> object.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A valid configuration file could not be loaded.</exception>
		// Token: 0x06005BFA RID: 23546 RVA: 0x0013E8DC File Offset: 0x0013CADC
		public static Configuration OpenMachineConfiguration()
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Machine, null, null, null, null, null, null, null, IntPtr.Zero);
		}

		/// <summary>Opens the machine-configuration file on the current computer as a <see cref="T:System.Configuration.Configuration" /> object to allow read or write operations.</summary>
		/// <param name="locationSubPath">The application path to which the machine configuration applies.</param>
		/// <returns>A <see cref="T:System.Configuration.Configuration" /> object.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A valid configuration file could not be loaded.</exception>
		// Token: 0x06005BFB RID: 23547 RVA: 0x0013E8FC File Offset: 0x0013CAFC
		public static Configuration OpenMachineConfiguration(string locationSubPath)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Machine, null, null, null, locationSubPath, null, null, null, IntPtr.Zero);
		}

		/// <summary>Opens the specified machine-configuration file on the specified server as a <see cref="T:System.Configuration.Configuration" /> object to allow read or write operations.</summary>
		/// <param name="locationSubPath">The application path to which the configuration applies.</param>
		/// <param name="server">The fully qualified name of the server to return the configuration for.</param>
		/// <returns>A <see cref="T:System.Configuration.Configuration" /> object.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A valid configuration file could not be loaded.</exception>
		// Token: 0x06005BFC RID: 23548 RVA: 0x0013E91C File Offset: 0x0013CB1C
		public static Configuration OpenMachineConfiguration(string locationSubPath, string server)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Machine, null, null, null, locationSubPath, server, null, null, IntPtr.Zero);
		}

		/// <summary>Opens the specified machine-configuration file on the specified server as a <see cref="T:System.Configuration.Configuration" /> object, using the specified security context to allow read or write operations.</summary>
		/// <param name="locationSubPath">The application path to which the configuration applies. </param>
		/// <param name="server">The fully qualified name of the server to return the configuration for.</param>
		/// <param name="userName">The full user name (Domain\User) to use when opening the file.</param>
		/// <param name="password">The password for the user name.</param>
		/// <returns>A <see cref="T:System.Configuration.Configuration" /> object.</returns>
		/// <exception cref="T:System.ArgumentException">The <paramref name="server" /> or <paramref name="userName" /> and <paramref name="password" /> parameters were invalid.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A valid configuration file could not be loaded.</exception>
		// Token: 0x06005BFD RID: 23549 RVA: 0x0013E93C File Offset: 0x0013CB3C
		public static Configuration OpenMachineConfiguration(string locationSubPath, string server, string userName, string password)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Machine, null, null, null, locationSubPath, server, userName, password, IntPtr.Zero);
		}

		/// <summary>Opens the specified machine-configuration file on the specified server as a <see cref="T:System.Configuration.Configuration" /> object, using the specified security context to allow read or write operations.</summary>
		/// <param name="locationSubPath">The application path to which the configuration applies.</param>
		/// <param name="server">The fully qualified name of the server to return the configuration for.</param>
		/// <param name="userToken">An account token to use.</param>
		/// <returns>A <see cref="T:System.Configuration.Configuration" /> object.</returns>
		/// <exception cref="T:System.ArgumentException">Valid values were not supplied for the <paramref name="server" /> or <paramref name="userToken" /> parameters.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A valid configuration file could not be loaded.</exception>
		// Token: 0x06005BFE RID: 23550 RVA: 0x0013E95C File Offset: 0x0013CB5C
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public static Configuration OpenMachineConfiguration(string locationSubPath, string server, IntPtr userToken)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Machine, null, null, null, locationSubPath, server, null, null, userToken);
		}

		/// <summary>Opens the machine-configuration file as a <see cref="T:System.Configuration.Configuration" /> object, using the specified file mapping to allow read or write operations. </summary>
		/// <param name="fileMap">The <see cref="T:System.Configuration.ConfigurationFileMap" /> object to use in place of the default machine-configuration file.</param>
		/// <returns>A <see cref="T:System.Configuration.Configuration" /> object.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A valid configuration file could not be loaded.</exception>
		// Token: 0x06005BFF RID: 23551 RVA: 0x0013E978 File Offset: 0x0013CB78
		public static Configuration OpenMappedMachineConfiguration(ConfigurationFileMap fileMap)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Machine, fileMap, null, null, null, null, null, null, IntPtr.Zero);
		}

		/// <summary>Opens the machine-configuration file as a <see cref="T:System.Configuration.Configuration" /> object using the specified file mapping and location to allow read or write operations.</summary>
		/// <param name="fileMap">The <see cref="T:System.Configuration.ConfigurationFileMap" /> object to use in place of a default machine-configuration file.</param>
		/// <param name="locationSubPath">The specific resource to which the configuration applies.</param>
		/// <returns>A <see cref="T:System.Configuration.Configuration" /> object.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A valid configuration file could not be loaded.</exception>
		// Token: 0x06005C00 RID: 23552 RVA: 0x0013E998 File Offset: 0x0013CB98
		public static Configuration OpenMappedMachineConfiguration(ConfigurationFileMap fileMap, string locationSubPath)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Machine, fileMap, null, null, locationSubPath, null, null, null, IntPtr.Zero);
		}

		/// <summary>Opens the Web-application configuration file as a <see cref="T:System.Configuration.Configuration" /> object using the specified virtual path to allow read or write operations.</summary>
		/// <param name="path">The virtual path to the configuration file. If <see langword="null" />, the root Web.config file is opened.</param>
		/// <returns>A <see cref="T:System.Configuration.Configuration" /> object.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A valid configuration file could not be loaded.</exception>
		// Token: 0x06005C01 RID: 23553 RVA: 0x0013E9B8 File Offset: 0x0013CBB8
		public static Configuration OpenWebConfiguration(string path)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Path, null, path, null, null, null, null, null, IntPtr.Zero);
		}

		/// <summary>Opens the Web-application configuration file as a <see cref="T:System.Configuration.Configuration" /> object using the specified virtual path and site name to allow read or write operations.</summary>
		/// <param name="path">The virtual path to the configuration file. </param>
		/// <param name="site">The name of the application Web site, as displayed in Internet Information Services (IIS) configuration.</param>
		/// <returns>A <see cref="T:System.Configuration.Configuration" /> object.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A valid configuration file could not be loaded.</exception>
		// Token: 0x06005C02 RID: 23554 RVA: 0x0013E9D8 File Offset: 0x0013CBD8
		public static Configuration OpenWebConfiguration(string path, string site)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Path, null, path, site, null, null, null, null, IntPtr.Zero);
		}

		/// <summary>Opens the Web-application configuration file as a <see cref="T:System.Configuration.Configuration" /> object using the specified virtual path, site name, and location to allow read or write operations.</summary>
		/// <param name="path">The virtual path to the configuration file. </param>
		/// <param name="site">The name of the application Web site, as displayed in Internet Information Services (IIS) configuration.</param>
		/// <param name="locationSubPath">The specific resource to which the configuration applies.</param>
		/// <returns>A <see cref="T:System.Configuration.Configuration" /> object.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A valid configuration file could not be loaded.</exception>
		// Token: 0x06005C03 RID: 23555 RVA: 0x0013E9F8 File Offset: 0x0013CBF8
		public static Configuration OpenWebConfiguration(string path, string site, string locationSubPath)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Path, null, path, site, locationSubPath, null, null, null, IntPtr.Zero);
		}

		/// <summary>Opens the Web-application configuration file as a <see cref="T:System.Configuration.Configuration" /> object using the specified virtual path, site name, location, and server to allow read or write operations.</summary>
		/// <param name="path">The virtual path to the configuration file. </param>
		/// <param name="site">The name of the application Web site, as displayed in Internet Information Services (IIS) configuration.</param>
		/// <param name="locationSubPath">The specific resource to which the configuration applies. </param>
		/// <param name="server">The network name of the server the Web application resides on.</param>
		/// <returns>A <see cref="T:System.Configuration.Configuration" /> object.</returns>
		/// <exception cref="T:System.ArgumentException">The server parameter was invalid.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A valid configuration file could not be loaded.</exception>
		// Token: 0x06005C04 RID: 23556 RVA: 0x0013EA18 File Offset: 0x0013CC18
		public static Configuration OpenWebConfiguration(string path, string site, string locationSubPath, string server)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Path, null, path, site, locationSubPath, server, null, null, IntPtr.Zero);
		}

		/// <summary>Opens the Web-application configuration file as a <see cref="T:System.Configuration.Configuration" /> object using the specified virtual path, site name, location, server, and security context to allow read or write operations.</summary>
		/// <param name="path">The virtual path to the configuration file. </param>
		/// <param name="site">The name of the application Web site, as displayed in Internet Information Services (IIS) configuration.</param>
		/// <param name="locationSubPath">The specific resource to which the configuration applies. </param>
		/// <param name="server">The network name of the server the Web application resides on.</param>
		/// <param name="userName">The full user name (Domain\User) to use when opening the file.</param>
		/// <param name="password">The password for the user name.</param>
		/// <returns>A <see cref="T:System.Configuration.Configuration" /> object.</returns>
		/// <exception cref="T:System.ArgumentException">The <paramref name="server" /> or <paramref name="userName" /> and <paramref name="password" /> parameters were invalid.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">Could not load a valid configuration file.</exception>
		// Token: 0x06005C05 RID: 23557 RVA: 0x0013EA38 File Offset: 0x0013CC38
		public static Configuration OpenWebConfiguration(string path, string site, string locationSubPath, string server, string userName, string password)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Path, null, path, site, locationSubPath, server, userName, password, IntPtr.Zero);
		}

		/// <summary>Opens the Web-application configuration file as a <see cref="T:System.Configuration.Configuration" /> object using the specified virtual path, site name, location, server, and security context to allow read or write operations.</summary>
		/// <param name="path">The virtual path to the configuration file. </param>
		/// <param name="site">The name of the application Web site, as displayed in Internet Information Services (IIS) configuration.</param>
		/// <param name="locationSubPath">The specific resource to which the configuration applies.</param>
		/// <param name="server">The network name of the server the Web application resides on.</param>
		/// <param name="userToken">An account token to use.</param>
		/// <returns>A <see cref="T:System.Configuration.Configuration" /> object.</returns>
		/// <exception cref="T:System.ArgumentException">The <paramref name="server" /> or <paramref name="userToken" /> parameters were invalid.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A valid configuration file could not be loaded.</exception>
		// Token: 0x06005C06 RID: 23558 RVA: 0x0013EA5C File Offset: 0x0013CC5C
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public static Configuration OpenWebConfiguration(string path, string site, string locationSubPath, string server, IntPtr userToken)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Path, null, path, site, locationSubPath, server, null, null, userToken);
		}

		/// <summary>Opens the specified Web-application configuration file as a <see cref="T:System.Configuration.Configuration" /> object using the specified file mapping and virtual path to allow read or write operations.</summary>
		/// <param name="fileMap">The <see cref="T:System.Web.Configuration.WebConfigurationFileMap" /> object to use in place of a default Web-application configuration file.</param>
		/// <param name="path">The virtual path to the configuration file. </param>
		/// <returns>A <see cref="T:System.Configuration.Configuration" /> object.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A valid configuration file could not be loaded.</exception>
		// Token: 0x06005C07 RID: 23559 RVA: 0x0013EA78 File Offset: 0x0013CC78
		public static Configuration OpenMappedWebConfiguration(WebConfigurationFileMap fileMap, string path)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Path, fileMap, path, null, null, null, null, null, IntPtr.Zero);
		}

		/// <summary>Opens the specified Web application configuration file as a <see cref="T:System.Configuration.Configuration" /> object using the specified file mapping, virtual path, and site name to allow read or write operations.</summary>
		/// <param name="fileMap">The <see cref="T:System.Web.Configuration.WebConfigurationFileMap" /> object to use in place of a default Web-application configuration-file mapping.</param>
		/// <param name="path">The virtual path to the configuration file.</param>
		/// <param name="site">The name of the application Web site, as displayed in Internet Information Services (IIS) configuration.</param>
		/// <returns>A <see cref="T:System.Configuration.Configuration" /> object.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A valid configuration file could not be loaded.</exception>
		// Token: 0x06005C08 RID: 23560 RVA: 0x0013EA98 File Offset: 0x0013CC98
		public static Configuration OpenMappedWebConfiguration(WebConfigurationFileMap fileMap, string path, string site)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Path, fileMap, path, site, null, null, null, null, IntPtr.Zero);
		}

		/// <summary>Opens the specified Web-application configuration file as a <see cref="T:System.Configuration.Configuration" /> object using the specified file mapping, virtual path, site name, and location to allow read or write operations.</summary>
		/// <param name="fileMap">The <see cref="T:System.Web.Configuration.WebConfigurationFileMap" /> object to use in place of a default Web-application configuration-file mapping.</param>
		/// <param name="path">The virtual path to the configuration file. </param>
		/// <param name="site">The name of the application Web site, as displayed in Internet Information Services (IIS) configuration.</param>
		/// <param name="locationSubPath">The specific resource to which the configuration applies.</param>
		/// <returns>A <see cref="T:System.Configuration.Configuration" /> object.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A valid configuration file could not be loaded.</exception>
		// Token: 0x06005C09 RID: 23561 RVA: 0x0013EAB8 File Offset: 0x0013CCB8
		public static Configuration OpenMappedWebConfiguration(WebConfigurationFileMap fileMap, string path, string site, string locationSubPath)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Path, fileMap, path, site, locationSubPath, null, null, null, IntPtr.Zero);
		}
	}
}
