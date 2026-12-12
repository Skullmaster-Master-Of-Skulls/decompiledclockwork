using System;
using System.Configuration;

namespace System.Web.Services.Configuration
{
	/// <summary>Represents the <see langword="WsiProfiles" /> element in the configuration file.</summary>
	// Token: 0x02000024 RID: 36
	public sealed class WsiProfilesElement : ConfigurationElement
	{
		/// <summary>Initializes and instance of the <see cref="T:System.Web.Services.Configuration.WsiProfilesElement" /> class.</summary>
		// Token: 0x060000F1 RID: 241 RVA: 0x00004B88 File Offset: 0x00002D88
		public WsiProfilesElement()
		{
			this.properties.Add(this.name);
		}

		/// <summary>Initializes and instance of the <see cref="T:System.Web.Services.Configuration.WsiProfilesElement" /> class, using the specified <see cref="T:System.Web.Services.WsiProfiles" /> enumeration value.</summary>
		/// <param name="name">A <see cref="T:System.Web.Services.WsiProfiles" /> object that specifies whether the Web service conforms to the WSI Basic Profile version 1.1.</param>
		// Token: 0x060000F2 RID: 242 RVA: 0x00004BD8 File Offset: 0x00002DD8
		public WsiProfilesElement(WsiProfiles name)
			: this()
		{
			this.Name = name;
		}

		/// <summary>Gets or sets whether the Web service conforms to the WSI Basic Profile version 1.1.</summary>
		/// <returns>A <see cref="T:System.Web.Services.WsiProfiles" /> object that specifies whether the Web service conforms to the WSI Basic Profile version 1.1.</returns>
		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00004BE7 File Offset: 0x00002DE7
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x00004BFA File Offset: 0x00002DFA
		[ConfigurationProperty("name", IsKey = true, DefaultValue = WsiProfiles.None)]
		public WsiProfiles Name
		{
			get
			{
				return (WsiProfiles)base[this.name];
			}
			set
			{
				if (!this.IsValidWsiProfilesValue(value))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base[this.name] = value;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x00004C22 File Offset: 0x00002E22
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00004C2A File Offset: 0x00002E2A
		private bool IsValidWsiProfilesValue(WsiProfiles value)
		{
			return Enum.IsDefined(typeof(WsiProfiles), value);
		}

		// Token: 0x04000237 RID: 567
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04000238 RID: 568
		private readonly ConfigurationProperty name = new ConfigurationProperty("name", typeof(WsiProfiles), WsiProfiles.None, ConfigurationPropertyOptions.IsKey);
	}
}
