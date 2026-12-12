using System;
using System.Configuration;

namespace System.Net.Configuration
{
	/// <summary>Represents the type information for a custom <see cref="T:System.Net.IWebProxy" /> module. This class cannot be inherited.</summary>
	// Token: 0x02000339 RID: 825
	public sealed class ModuleElement : ConfigurationElement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.ModuleElement" /> class.</summary>
		// Token: 0x06001D67 RID: 7527 RVA: 0x0008BAB4 File Offset: 0x00089CB4
		public ModuleElement()
		{
			this.properties.Add(this.type);
		}

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x06001D68 RID: 7528 RVA: 0x0008BAF4 File Offset: 0x00089CF4
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		/// <summary>Gets or sets the type and assembly information for the current instance.</summary>
		/// <returns>A string that identifies a type that implements the <see cref="T:System.Net.IWebProxy" /> interface or <see langword="null" /> if no value has been specified.</returns>
		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x06001D69 RID: 7529 RVA: 0x0008BAFC File Offset: 0x00089CFC
		// (set) Token: 0x06001D6A RID: 7530 RVA: 0x0008BB0F File Offset: 0x00089D0F
		[ConfigurationProperty("type")]
		public string Type
		{
			get
			{
				return (string)base[this.type];
			}
			set
			{
				base[this.type] = value;
			}
		}

		// Token: 0x04001C35 RID: 7221
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001C36 RID: 7222
		private readonly ConfigurationProperty type = new ConfigurationProperty("type", typeof(string), null, ConfigurationPropertyOptions.None);
	}
}
