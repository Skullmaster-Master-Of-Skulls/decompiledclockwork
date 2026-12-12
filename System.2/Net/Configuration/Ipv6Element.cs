using System;
using System.Configuration;

namespace System.Net.Configuration
{
	/// <summary>Determines whether Internet Protocol version 6 is enabled on the local computer. This class cannot be inherited.</summary>
	// Token: 0x02000336 RID: 822
	public sealed class Ipv6Element : ConfigurationElement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.Ipv6Element" /> class.</summary>
		// Token: 0x06001D5E RID: 7518 RVA: 0x0008B9F4 File Offset: 0x00089BF4
		public Ipv6Element()
		{
			this.properties.Add(this.enabled);
		}

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x06001D5F RID: 7519 RVA: 0x0008BA44 File Offset: 0x00089C44
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		/// <summary>Gets or sets a Boolean value that indicates whether Internet Protocol version 6 is enabled on the local computer.</summary>
		/// <returns>
		///   <see langword="true" /> if IPv6 is enabled; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x06001D60 RID: 7520 RVA: 0x0008BA4C File Offset: 0x00089C4C
		// (set) Token: 0x06001D61 RID: 7521 RVA: 0x0008BA5F File Offset: 0x00089C5F
		[ConfigurationProperty("enabled", DefaultValue = false)]
		public bool Enabled
		{
			get
			{
				return (bool)base[this.enabled];
			}
			set
			{
				base[this.enabled] = value;
			}
		}

		// Token: 0x04001C32 RID: 7218
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001C33 RID: 7219
		private readonly ConfigurationProperty enabled = new ConfigurationProperty("enabled", typeof(bool), false, ConfigurationPropertyOptions.None);
	}
}
