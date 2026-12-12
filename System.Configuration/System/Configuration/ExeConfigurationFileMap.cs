using System;

namespace System.Configuration
{
	/// <summary>Defines the configuration file mapping for an .exe application. This class cannot be inherited.</summary>
	// Token: 0x0200005C RID: 92
	public sealed class ExeConfigurationFileMap : ConfigurationFileMap
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ExeConfigurationFileMap" /> class.</summary>
		// Token: 0x06000390 RID: 912 RVA: 0x000137A6 File Offset: 0x000119A6
		public ExeConfigurationFileMap()
		{
			this._exeConfigFilename = string.Empty;
			this._roamingUserConfigFilename = string.Empty;
			this._localUserConfigFilename = string.Empty;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ExeConfigurationFileMap" /> class by using the specified machine configuration file name.</summary>
		/// <param name="machineConfigFileName">The name of the machine configuration file that includes the complete physical path (for example, <c>c:\Windows\Microsoft.NET\Framework\v2.0.50727\CONFIG\machine.config</c>).</param>
		// Token: 0x06000391 RID: 913 RVA: 0x000137CF File Offset: 0x000119CF
		public ExeConfigurationFileMap(string machineConfigFileName)
			: base(machineConfigFileName)
		{
			this._exeConfigFilename = string.Empty;
			this._roamingUserConfigFilename = string.Empty;
			this._localUserConfigFilename = string.Empty;
		}

		// Token: 0x06000392 RID: 914 RVA: 0x000137F9 File Offset: 0x000119F9
		private ExeConfigurationFileMap(string machineConfigFileName, string exeConfigFilename, string roamingUserConfigFilename, string localUserConfigFilename)
			: base(machineConfigFileName)
		{
			this._exeConfigFilename = exeConfigFilename;
			this._roamingUserConfigFilename = roamingUserConfigFilename;
			this._localUserConfigFilename = localUserConfigFilename;
		}

		/// <summary>Creates a copy of the existing <see cref="T:System.Configuration.ExeConfigurationFileMap" /> object.</summary>
		/// <returns>An <see cref="T:System.Configuration.ExeConfigurationFileMap" /> object.</returns>
		// Token: 0x06000393 RID: 915 RVA: 0x00013818 File Offset: 0x00011A18
		public override object Clone()
		{
			return new ExeConfigurationFileMap(base.MachineConfigFilename, this._exeConfigFilename, this._roamingUserConfigFilename, this._localUserConfigFilename);
		}

		/// <summary>Gets or sets the name of the configuration file.</summary>
		/// <returns>The configuration file name.</returns>
		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000394 RID: 916 RVA: 0x00013837 File Offset: 0x00011A37
		// (set) Token: 0x06000395 RID: 917 RVA: 0x0001383F File Offset: 0x00011A3F
		public string ExeConfigFilename
		{
			get
			{
				return this._exeConfigFilename;
			}
			set
			{
				this._exeConfigFilename = value;
			}
		}

		/// <summary>Gets or sets the name of the configuration file for the roaming user.</summary>
		/// <returns>The configuration file name.</returns>
		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000396 RID: 918 RVA: 0x00013848 File Offset: 0x00011A48
		// (set) Token: 0x06000397 RID: 919 RVA: 0x00013850 File Offset: 0x00011A50
		public string RoamingUserConfigFilename
		{
			get
			{
				return this._roamingUserConfigFilename;
			}
			set
			{
				this._roamingUserConfigFilename = value;
			}
		}

		/// <summary>Gets or sets the name of the configuration file for the local user.</summary>
		/// <returns>The configuration file name.</returns>
		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000398 RID: 920 RVA: 0x00013859 File Offset: 0x00011A59
		// (set) Token: 0x06000399 RID: 921 RVA: 0x00013861 File Offset: 0x00011A61
		public string LocalUserConfigFilename
		{
			get
			{
				return this._localUserConfigFilename;
			}
			set
			{
				this._localUserConfigFilename = value;
			}
		}

		// Token: 0x04000261 RID: 609
		private string _exeConfigFilename;

		// Token: 0x04000262 RID: 610
		private string _roamingUserConfigFilename;

		// Token: 0x04000263 RID: 611
		private string _localUserConfigFilename;
	}
}
