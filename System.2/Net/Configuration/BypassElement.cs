using System;
using System.Configuration;

namespace System.Net.Configuration
{
	/// <summary>Represents the address information for resources that are not retrieved using a proxy server. This class cannot be inherited.</summary>
	// Token: 0x02000328 RID: 808
	public sealed class BypassElement : ConfigurationElement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.BypassElement" /> class.</summary>
		// Token: 0x06001CE7 RID: 7399 RVA: 0x0008A704 File Offset: 0x00088904
		public BypassElement()
		{
			this.properties.Add(this.address);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.BypassElement" /> class with the specified type information.</summary>
		/// <param name="address">A string that identifies the address of a resource.</param>
		// Token: 0x06001CE8 RID: 7400 RVA: 0x0008A744 File Offset: 0x00088944
		public BypassElement(string address)
			: this()
		{
			this.Address = address;
		}

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x06001CE9 RID: 7401 RVA: 0x0008A753 File Offset: 0x00088953
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		/// <summary>Gets or sets the addresses of resources that bypass the proxy server.</summary>
		/// <returns>A string that identifies a resource.</returns>
		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x06001CEA RID: 7402 RVA: 0x0008A75B File Offset: 0x0008895B
		// (set) Token: 0x06001CEB RID: 7403 RVA: 0x0008A76E File Offset: 0x0008896E
		[ConfigurationProperty("address", IsRequired = true, IsKey = true)]
		public string Address
		{
			get
			{
				return (string)base[this.address];
			}
			set
			{
				base[this.address] = value;
			}
		}

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x06001CEC RID: 7404 RVA: 0x0008A77D File Offset: 0x0008897D
		internal string Key
		{
			get
			{
				return this.Address;
			}
		}

		// Token: 0x04001BAF RID: 7087
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001BB0 RID: 7088
		private readonly ConfigurationProperty address = new ConfigurationProperty("address", typeof(string), null, ConfigurationPropertyOptions.IsKey);
	}
}
