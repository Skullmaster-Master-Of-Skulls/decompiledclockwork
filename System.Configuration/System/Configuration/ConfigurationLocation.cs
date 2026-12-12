using System;

namespace System.Configuration
{
	/// <summary>Represents a <see langword="location" /> element within a configuration file.</summary>
	// Token: 0x0200002A RID: 42
	public class ConfigurationLocation
	{
		// Token: 0x0600020C RID: 524 RVA: 0x0000F9C0 File Offset: 0x0000DBC0
		internal ConfigurationLocation(Configuration config, string locationSubPath)
		{
			this._config = config;
			this._locationSubPath = locationSubPath;
		}

		/// <summary>Gets the relative path to the resource whose configuration settings are represented by this <see cref="T:System.Configuration.ConfigurationLocation" /> object.</summary>
		/// <returns>The relative path to the resource whose configuration settings are represented by this <see cref="T:System.Configuration.ConfigurationLocation" />.</returns>
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600020D RID: 525 RVA: 0x0000F9D6 File Offset: 0x0000DBD6
		public string Path
		{
			get
			{
				return this._locationSubPath;
			}
		}

		/// <summary>Creates an instance of a Configuration object.</summary>
		/// <returns>A Configuration object.</returns>
		// Token: 0x0600020E RID: 526 RVA: 0x0000F9DE File Offset: 0x0000DBDE
		public Configuration OpenConfiguration()
		{
			return this._config.OpenLocationConfiguration(this._locationSubPath);
		}

		// Token: 0x040001CA RID: 458
		private Configuration _config;

		// Token: 0x040001CB RID: 459
		private string _locationSubPath;
	}
}
