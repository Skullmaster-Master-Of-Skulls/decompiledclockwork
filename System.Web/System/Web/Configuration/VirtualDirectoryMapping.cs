using System;
using System.IO;
using System.Web.Util;

namespace System.Web.Configuration
{
	/// <summary>Specifies a custom virtual-directory hierarchy for a Web application. This class cannot be inherited.</summary>
	// Token: 0x0200076E RID: 1902
	public sealed class VirtualDirectoryMapping
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Web.Configuration.VirtualDirectoryMapping" /> class based on supplied parameters.</summary>
		/// <param name="physicalDirectory">A string value that specifies the absolute path to a physical directory.</param>
		/// <param name="isAppRoot">A Boolean value that indicates whether the virtual directory is the application root of the Web application.</param>
		// Token: 0x06005B99 RID: 23449 RVA: 0x0013D4F7 File Offset: 0x0013B6F7
		public VirtualDirectoryMapping(string physicalDirectory, bool isAppRoot)
			: this(null, physicalDirectory, isAppRoot, "web.config")
		{
		}

		/// <summary>Creates a new instance of the <see cref="T:System.Web.Configuration.VirtualDirectoryMapping" /> class based on supplied parameters.</summary>
		/// <param name="physicalDirectory">A string value that specifies the absolute path to a physical directory.</param>
		/// <param name="isAppRoot">A Boolean value that indicates whether the virtual directory is the application root of the Web application.</param>
		/// <param name="configFileBaseName">The name of the configuration file.</param>
		// Token: 0x06005B9A RID: 23450 RVA: 0x0013D507 File Offset: 0x0013B707
		public VirtualDirectoryMapping(string physicalDirectory, bool isAppRoot, string configFileBaseName)
			: this(null, physicalDirectory, isAppRoot, configFileBaseName)
		{
		}

		// Token: 0x06005B9B RID: 23451 RVA: 0x0013D513 File Offset: 0x0013B713
		private VirtualDirectoryMapping(VirtualPath virtualDirectory, string physicalDirectory, bool isAppRoot, string configFileBaseName)
		{
			this._virtualDirectory = virtualDirectory;
			this._isAppRoot = isAppRoot;
			this.PhysicalDirectory = physicalDirectory;
			this.ConfigFileBaseName = configFileBaseName;
		}

		// Token: 0x06005B9C RID: 23452 RVA: 0x0013D538 File Offset: 0x0013B738
		internal VirtualDirectoryMapping Clone()
		{
			return new VirtualDirectoryMapping(this._virtualDirectory, this._physicalDirectory, this._isAppRoot, this._configFileBaseName);
		}

		/// <summary>Gets a value that specifies the virtual directory relative to the root of the Web server.</summary>
		/// <returns>A value that indicates the relative Web-application directory.</returns>
		// Token: 0x17001AD9 RID: 6873
		// (get) Token: 0x06005B9D RID: 23453 RVA: 0x0013D557 File Offset: 0x0013B757
		public string VirtualDirectory
		{
			get
			{
				if (!(this._virtualDirectory != null))
				{
					return string.Empty;
				}
				return this._virtualDirectory.VirtualPathString;
			}
		}

		// Token: 0x17001ADA RID: 6874
		// (get) Token: 0x06005B9E RID: 23454 RVA: 0x0013D578 File Offset: 0x0013B778
		internal VirtualPath VirtualDirectoryObject
		{
			get
			{
				return this._virtualDirectory;
			}
		}

		// Token: 0x06005B9F RID: 23455 RVA: 0x0013D580 File Offset: 0x0013B780
		internal void SetVirtualDirectory(VirtualPath virtualDirectory)
		{
			this._virtualDirectory = virtualDirectory;
		}

		/// <summary>Gets or sets a value that specifies the full server path of a Web application.</summary>
		/// <returns>A value that indicates the full server path of a Web application.</returns>
		/// <exception cref="T:System.ArgumentException">The selected value is invalid or fails internal security validation.</exception>
		// Token: 0x17001ADB RID: 6875
		// (get) Token: 0x06005BA0 RID: 23456 RVA: 0x0013D589 File Offset: 0x0013B789
		// (set) Token: 0x06005BA1 RID: 23457 RVA: 0x0013D594 File Offset: 0x0013B794
		public string PhysicalDirectory
		{
			get
			{
				return this._physicalDirectory;
			}
			set
			{
				string text = value;
				if (string.IsNullOrEmpty(text))
				{
					text = null;
				}
				else
				{
					if (UrlPath.PathEndsWithExtraSlash(text))
					{
						text = text.Substring(0, text.Length - 1);
					}
					if (FileUtil.IsSuspiciousPhysicalPath(text))
					{
						throw ExceptionUtil.ParameterInvalid("PhysicalDirectory");
					}
				}
				this._physicalDirectory = text;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the virtual directory should be treated as the application root.</summary>
		/// <returns>A value that indicates whether the virtual directory should be treated as the application root.</returns>
		// Token: 0x17001ADC RID: 6876
		// (get) Token: 0x06005BA2 RID: 23458 RVA: 0x0013D5E1 File Offset: 0x0013B7E1
		// (set) Token: 0x06005BA3 RID: 23459 RVA: 0x0013D5E9 File Offset: 0x0013B7E9
		public bool IsAppRoot
		{
			get
			{
				return this._isAppRoot;
			}
			set
			{
				this._isAppRoot = value;
			}
		}

		/// <summary>Gets or sets the name of the configuration file.</summary>
		/// <returns>A value that indicates the name of the configuration file.</returns>
		/// <exception cref="T:System.ArgumentException">The selected value is null or an empty string ("").</exception>
		// Token: 0x17001ADD RID: 6877
		// (get) Token: 0x06005BA4 RID: 23460 RVA: 0x0013D5F2 File Offset: 0x0013B7F2
		// (set) Token: 0x06005BA5 RID: 23461 RVA: 0x0013D5FA File Offset: 0x0013B7FA
		public string ConfigFileBaseName
		{
			get
			{
				return this._configFileBaseName;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					throw ExceptionUtil.PropertyInvalid("ConfigFileBaseName");
				}
				this._configFileBaseName = value;
			}
		}

		// Token: 0x06005BA6 RID: 23462 RVA: 0x0013D618 File Offset: 0x0013B818
		internal void Validate()
		{
			if (this._physicalDirectory != null)
			{
				string text = Path.Combine(this._physicalDirectory, this._configFileBaseName);
				string fullPath = Path.GetFullPath(text);
				if (Path.GetDirectoryName(fullPath) != this._physicalDirectory || Path.GetFileName(fullPath) != this._configFileBaseName || FileUtil.IsSuspiciousPhysicalPath(text))
				{
					throw ExceptionUtil.ParameterInvalid("configFileBaseName");
				}
			}
		}

		// Token: 0x04003042 RID: 12354
		private VirtualPath _virtualDirectory;

		// Token: 0x04003043 RID: 12355
		private string _physicalDirectory;

		// Token: 0x04003044 RID: 12356
		private string _configFileBaseName;

		// Token: 0x04003045 RID: 12357
		private bool _isAppRoot;

		// Token: 0x04003046 RID: 12358
		private const string DEFAULT_BASE_NAME = "web.config";
	}
}
