using System;
using System.IO;
using System.Security.Permissions;

namespace System.Configuration
{
	/// <summary>Defines the configuration file mapping for the machine configuration file.</summary>
	// Token: 0x02000029 RID: 41
	public class ConfigurationFileMap : ICloneable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationFileMap" /> class.</summary>
		// Token: 0x06000205 RID: 517 RVA: 0x0000F8D8 File Offset: 0x0000DAD8
		public ConfigurationFileMap()
		{
			this._getFilenameThunk = new Func<string>(ConfigurationFileMap.GetFilenameFromMachineConfigFilePath);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationFileMap" /> class based on the supplied parameter.</summary>
		/// <param name="machineConfigFilename">The name of the machine configuration file.</param>
		// Token: 0x06000206 RID: 518 RVA: 0x0000F8F4 File Offset: 0x0000DAF4
		public ConfigurationFileMap(string machineConfigFilename)
		{
			if (string.IsNullOrEmpty(machineConfigFilename))
			{
				throw new ArgumentNullException("machineConfigFilename");
			}
			if (!File.Exists(machineConfigFilename))
			{
				throw new ArgumentException(SR.GetString("Machine_config_file_not_found", new object[] { machineConfigFilename }), "machineConfigFilename");
			}
			this.MachineConfigFilename = machineConfigFilename;
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0000F948 File Offset: 0x0000DB48
		private ConfigurationFileMap(ConfigurationFileMap other)
		{
			this._getFilenameThunk = other._getFilenameThunk;
		}

		/// <summary>Creates a copy of the existing <see cref="T:System.Configuration.ConfigurationFileMap" /> object.</summary>
		/// <returns>A <see cref="T:System.Configuration.ConfigurationFileMap" /> object.</returns>
		// Token: 0x06000208 RID: 520 RVA: 0x0000F95C File Offset: 0x0000DB5C
		public virtual object Clone()
		{
			return new ConfigurationFileMap(this);
		}

		// Token: 0x06000209 RID: 521 RVA: 0x0000F964 File Offset: 0x0000DB64
		private static string GetFilenameFromMachineConfigFilePath()
		{
			string machineConfigFilePath = ClientConfigurationHost.MachineConfigFilePath;
			new FileIOPermission(FileIOPermissionAccess.PathDiscovery, machineConfigFilePath).Demand();
			return machineConfigFilePath;
		}

		/// <summary>Gets or sets the name of the machine configuration file name.</summary>
		/// <returns>The machine configuration file name.</returns>
		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600020A RID: 522 RVA: 0x0000F984 File Offset: 0x0000DB84
		// (set) Token: 0x0600020B RID: 523 RVA: 0x0000F994 File Offset: 0x0000DB94
		public string MachineConfigFilename
		{
			get
			{
				return this._getFilenameThunk();
			}
			set
			{
				this._getFilenameThunk = () => value;
			}
		}

		// Token: 0x040001C9 RID: 457
		private Func<string> _getFilenameThunk;
	}
}
