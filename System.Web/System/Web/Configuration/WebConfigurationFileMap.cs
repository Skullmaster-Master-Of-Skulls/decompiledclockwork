using System;
using System.Configuration;
using System.Web.Util;

namespace System.Web.Configuration
{
	/// <summary>Defines the configuration file mappings for a Web application. This class cannot be inherited.</summary>
	// Token: 0x02000772 RID: 1906
	public sealed class WebConfigurationFileMap : ConfigurationFileMap
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Web.Configuration.WebConfigurationFileMap" /> class.</summary>
		// Token: 0x06005BB9 RID: 23481 RVA: 0x0013D89A File Offset: 0x0013BA9A
		public WebConfigurationFileMap()
		{
			this._site = string.Empty;
			this._virtualDirectoryMapping = new VirtualDirectoryMappingCollection();
		}

		// Token: 0x06005BBA RID: 23482 RVA: 0x0013D8B8 File Offset: 0x0013BAB8
		private WebConfigurationFileMap(string machineConfigFileName, string site, VirtualDirectoryMappingCollection VirtualDirectoryMapping)
			: base(machineConfigFileName)
		{
			this._site = site;
			this._virtualDirectoryMapping = VirtualDirectoryMapping;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.WebConfigurationFileMap" /> class by using the specified machine configuration file name.</summary>
		/// <param name="machineConfigFileName">The machine configuration file name with the complete physical path (for example, c:\Windows\Microsoft.NET\Framework\v2.0.50727\CONFIG\machine.config).</param>
		// Token: 0x06005BBB RID: 23483 RVA: 0x0013D8CF File Offset: 0x0013BACF
		public WebConfigurationFileMap(string machineConfigFileName)
			: base(machineConfigFileName)
		{
			this._site = string.Empty;
			this._virtualDirectoryMapping = new VirtualDirectoryMappingCollection();
		}

		/// <summary>Creates a new instance of a <see cref="T:System.Web.Configuration.WebConfigurationFileMap" /> class with the same value as the existing instance.</summary>
		/// <returns>A new instance of a <see cref="T:System.Web.Configuration.WebConfigurationFileMap" /> class.</returns>
		// Token: 0x06005BBC RID: 23484 RVA: 0x0013D8F0 File Offset: 0x0013BAF0
		public override object Clone()
		{
			VirtualDirectoryMappingCollection virtualDirectoryMappingCollection = this._virtualDirectoryMapping.Clone();
			return new WebConfigurationFileMap(base.MachineConfigFilename, this._site, virtualDirectoryMappingCollection);
		}

		// Token: 0x17001AE1 RID: 6881
		// (get) Token: 0x06005BBD RID: 23485 RVA: 0x0013D91B File Offset: 0x0013BB1B
		// (set) Token: 0x06005BBE RID: 23486 RVA: 0x0013D923 File Offset: 0x0013BB23
		internal string Site
		{
			get
			{
				return this._site;
			}
			set
			{
				if (!WebConfigurationHost.IsValidSiteArgument(value))
				{
					throw ExceptionUtil.PropertyInvalid("Site");
				}
				this._site = value;
			}
		}

		/// <summary>Gets the listed collection of virtual directories for a Web application.</summary>
		/// <returns>A collection of <see cref="T:System.Web.Configuration.VirtualDirectoryMapping" /> objects.</returns>
		// Token: 0x17001AE2 RID: 6882
		// (get) Token: 0x06005BBF RID: 23487 RVA: 0x0013D93F File Offset: 0x0013BB3F
		public VirtualDirectoryMappingCollection VirtualDirectories
		{
			get
			{
				return this._virtualDirectoryMapping;
			}
		}

		// Token: 0x0400304B RID: 12363
		private string _site;

		// Token: 0x0400304C RID: 12364
		private VirtualDirectoryMappingCollection _virtualDirectoryMapping;
	}
}
