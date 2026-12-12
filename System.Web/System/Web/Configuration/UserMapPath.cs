using System;
using System.Configuration;
using System.IO;
using System.Web.Util;

namespace System.Web.Configuration
{
	/// <summary>Maps configuration file virtual paths to physical paths.</summary>
	// Token: 0x0200076B RID: 1899
	public class UserMapPath : IConfigMapPath
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.UserMapPath" /> class.</summary>
		/// <param name="fileMap">The configuration file mapping for the machine configuration file.</param>
		// Token: 0x06005B84 RID: 23428 RVA: 0x0013D086 File Offset: 0x0013B286
		public UserMapPath(ConfigurationFileMap fileMap)
			: this(fileMap, true)
		{
		}

		// Token: 0x06005B85 RID: 23429 RVA: 0x0013D090 File Offset: 0x0013B290
		internal UserMapPath(ConfigurationFileMap fileMap, bool pathsAreLocal)
		{
			this._pathsAreLocal = pathsAreLocal;
			if (!string.IsNullOrEmpty(fileMap.MachineConfigFilename))
			{
				if (this._pathsAreLocal)
				{
					this._machineConfigFilename = Path.GetFullPath(fileMap.MachineConfigFilename);
				}
				else
				{
					this._machineConfigFilename = fileMap.MachineConfigFilename;
				}
			}
			if (string.IsNullOrEmpty(this._machineConfigFilename))
			{
				this._machineConfigFilename = HttpConfigurationSystem.MachineConfigurationFilePath;
				this._rootWebConfigFilename = HttpConfigurationSystem.RootWebConfigurationFilePath;
			}
			else
			{
				this._rootWebConfigFilename = Path.Combine(Path.GetDirectoryName(this._machineConfigFilename), "web.config");
			}
			this._webFileMap = fileMap as WebConfigurationFileMap;
			if (this._webFileMap != null)
			{
				if (!string.IsNullOrEmpty(this._webFileMap.Site))
				{
					this._siteName = this._webFileMap.Site;
					this._siteID = this._webFileMap.Site;
				}
				else
				{
					this._siteName = WebConfigurationHost.DefaultSiteName;
					this._siteID = "1";
				}
				if (this._pathsAreLocal)
				{
					foreach (object obj in this._webFileMap.VirtualDirectories)
					{
						string text = (string)obj;
						VirtualDirectoryMapping virtualDirectoryMapping = this._webFileMap.VirtualDirectories[text];
						virtualDirectoryMapping.Validate();
					}
				}
				VirtualDirectoryMapping virtualDirectoryMapping2 = this._webFileMap.VirtualDirectories[null];
				if (virtualDirectoryMapping2 != null)
				{
					this._rootWebConfigFilename = Path.Combine(virtualDirectoryMapping2.PhysicalDirectory, virtualDirectoryMapping2.ConfigFileBaseName);
					this._webFileMap.VirtualDirectories.Remove(null);
				}
			}
		}

		// Token: 0x06005B86 RID: 23430 RVA: 0x0013D22C File Offset: 0x0013B42C
		private bool IsSiteMatch(string site)
		{
			return string.IsNullOrEmpty(site) || StringUtil.EqualsIgnoreCase(site, this._siteName) || StringUtil.EqualsIgnoreCase(site, this._siteID);
		}

		// Token: 0x06005B87 RID: 23431 RVA: 0x0013D254 File Offset: 0x0013B454
		private VirtualDirectoryMapping GetPathMapping(VirtualPath path, bool onlyApps)
		{
			if (this._webFileMap == null)
			{
				return null;
			}
			string text = path.VirtualPathStringNoTrailingSlash;
			VirtualDirectoryMapping virtualDirectoryMapping;
			for (;;)
			{
				virtualDirectoryMapping = this._webFileMap.VirtualDirectories[text];
				if (virtualDirectoryMapping != null && (!onlyApps || virtualDirectoryMapping.IsAppRoot))
				{
					break;
				}
				if (text == "/")
				{
					goto Block_4;
				}
				int num = text.LastIndexOf('/');
				if (num == 0)
				{
					text = "/";
				}
				else
				{
					text = text.Substring(0, num);
				}
			}
			return virtualDirectoryMapping;
			Block_4:
			return null;
		}

		// Token: 0x06005B88 RID: 23432 RVA: 0x0013D2C4 File Offset: 0x0013B4C4
		private string GetPhysicalPathForPath(string path, VirtualDirectoryMapping mapping)
		{
			int length = mapping.VirtualDirectory.Length;
			string text;
			if (path.Length == length)
			{
				text = mapping.PhysicalDirectory;
			}
			else
			{
				string text2;
				if (path[length] == '/')
				{
					text2 = path.Substring(length + 1);
				}
				else
				{
					text2 = path.Substring(length);
				}
				text2 = text2.Replace('/', '\\');
				text = Path.Combine(mapping.PhysicalDirectory, text2);
			}
			if (this._pathsAreLocal && FileUtil.IsSuspiciousPhysicalPath(text))
			{
				throw new HttpException(SR.GetString("Cannot_map_path", new object[] { path }));
			}
			return text;
		}

		/// <summary>Returns the machine-configuration file name.</summary>
		/// <returns>The machine-configuration file name.</returns>
		// Token: 0x06005B89 RID: 23433 RVA: 0x0013D351 File Offset: 0x0013B551
		public string GetMachineConfigFilename()
		{
			return this._machineConfigFilename;
		}

		/// <summary>Returns the physical path of the configuration file that is at the Web application root.</summary>
		/// <returns>The physical path of the Web.config file at the Web application root.</returns>
		// Token: 0x06005B8A RID: 23434 RVA: 0x0013D359 File Offset: 0x0013B559
		public string GetRootWebConfigFilename()
		{
			return this._rootWebConfigFilename;
		}

		/// <summary>Populates the directory and name of the configuration file based on the site ID and site path.</summary>
		/// <param name="siteID">A unique identifier for the site.</param>
		/// <param name="path">The URL that is associated with the site.</param>
		/// <param name="directory">The physical path of the configuration file.</param>
		/// <param name="baseName">The name of the configuration file.</param>
		// Token: 0x06005B8B RID: 23435 RVA: 0x0013D361 File Offset: 0x0013B561
		public void GetPathConfigFilename(string siteID, string path, out string directory, out string baseName)
		{
			this.GetPathConfigFilename(siteID, VirtualPath.Create(path), out directory, out baseName);
		}

		// Token: 0x06005B8C RID: 23436 RVA: 0x0013D374 File Offset: 0x0013B574
		private void GetPathConfigFilename(string siteID, VirtualPath path, out string directory, out string baseName)
		{
			directory = null;
			baseName = null;
			if (!this.IsSiteMatch(siteID))
			{
				return;
			}
			VirtualDirectoryMapping pathMapping = this.GetPathMapping(path, false);
			if (pathMapping == null)
			{
				return;
			}
			directory = this.GetPhysicalPathForPath(path.VirtualPathString, pathMapping);
			if (directory == null)
			{
				return;
			}
			baseName = pathMapping.ConfigFileBaseName;
		}

		/// <summary>Populates the default site name and the site ID.</summary>
		/// <param name="siteName">The name of the default site.</param>
		/// <param name="siteID">A unique identifier for the site.</param>
		// Token: 0x06005B8D RID: 23437 RVA: 0x0013D3BC File Offset: 0x0013B5BC
		public void GetDefaultSiteNameAndID(out string siteName, out string siteID)
		{
			siteName = this._siteName;
			siteID = this._siteID;
		}

		/// <summary>Populates the site name and site ID based on a site argument value.</summary>
		/// <param name="siteArgument">The site name or site identifier.</param>
		/// <param name="siteName">The default site name.</param>
		/// <param name="siteID">A unique identifier for the site.</param>
		// Token: 0x06005B8E RID: 23438 RVA: 0x0013D3CE File Offset: 0x0013B5CE
		public void ResolveSiteArgument(string siteArgument, out string siteName, out string siteID)
		{
			if (this.IsSiteMatch(siteArgument))
			{
				siteName = this._siteName;
				siteID = this._siteID;
				return;
			}
			siteName = siteArgument;
			siteID = null;
		}

		/// <summary>Returns the physical path based on the site ID and on the URL that is associated with the site.</summary>
		/// <param name="siteID">A unique identifier for the site.</param>
		/// <param name="path">The URL that is associated with the site.</param>
		/// <returns>The physical path of the site.</returns>
		// Token: 0x06005B8F RID: 23439 RVA: 0x0013D3F0 File Offset: 0x0013B5F0
		public string MapPath(string siteID, string path)
		{
			return this.MapPath(siteID, VirtualPath.Create(path));
		}

		// Token: 0x06005B90 RID: 23440 RVA: 0x0013D400 File Offset: 0x0013B600
		private string MapPath(string siteID, VirtualPath path)
		{
			string text;
			string text2;
			this.GetPathConfigFilename(siteID, path, out text, out text2);
			return text;
		}

		/// <summary>Returns the virtual directory name that is associated with a specific site.</summary>
		/// <param name="siteID">A unique identifier for the site.</param>
		/// <param name="path">The URL that is associated with the site.</param>
		/// <returns>The <paramref name="siteID" /> value must be unique. The <paramref name="siteID" /> value distinguishes sites that have the same name.</returns>
		// Token: 0x06005B91 RID: 23441 RVA: 0x0013D41C File Offset: 0x0013B61C
		public string GetAppPathForPath(string siteID, string path)
		{
			VirtualPath appPathForPath = this.GetAppPathForPath(siteID, VirtualPath.Create(path));
			if (appPathForPath == null)
			{
				return null;
			}
			return appPathForPath.VirtualPathString;
		}

		// Token: 0x06005B92 RID: 23442 RVA: 0x0013D448 File Offset: 0x0013B648
		private VirtualPath GetAppPathForPath(string siteID, VirtualPath path)
		{
			if (!this.IsSiteMatch(siteID))
			{
				return null;
			}
			VirtualDirectoryMapping pathMapping = this.GetPathMapping(path, true);
			if (pathMapping == null)
			{
				return null;
			}
			return pathMapping.VirtualDirectoryObject;
		}

		// Token: 0x0400303B RID: 12347
		private string _machineConfigFilename;

		// Token: 0x0400303C RID: 12348
		private string _rootWebConfigFilename;

		// Token: 0x0400303D RID: 12349
		private string _siteName;

		// Token: 0x0400303E RID: 12350
		private string _siteID;

		// Token: 0x0400303F RID: 12351
		private WebConfigurationFileMap _webFileMap;

		// Token: 0x04003040 RID: 12352
		private bool _pathsAreLocal;
	}
}
