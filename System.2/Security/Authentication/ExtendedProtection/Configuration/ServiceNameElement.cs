using System;
using System.Configuration;

namespace System.Security.Authentication.ExtendedProtection.Configuration
{
	/// <summary>The <see cref="T:System.Security.Authentication.ExtendedProtection.Configuration.ServiceNameElement" /> class represents a configuration element for a service name used in a <see cref="T:System.Security.Authentication.ExtendedProtection.Configuration.ServiceNameElementCollection" />.</summary>
	// Token: 0x0200044B RID: 1099
	public sealed class ServiceNameElement : ConfigurationElement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Authentication.ExtendedProtection.Configuration.ServiceNameElement" /> class.</summary>
		// Token: 0x060028A4 RID: 10404 RVA: 0x000BA6A0 File Offset: 0x000B88A0
		public ServiceNameElement()
		{
			this.properties.Add(this.name);
		}

		/// <summary>Gets or sets the Service Provider Name (SPN) for this <see cref="T:System.Security.Authentication.ExtendedProtection.Configuration.ServiceNameElement" /> instance.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains the representation of SPN for this <see cref="T:System.Security.Authentication.ExtendedProtection.Configuration.ServiceNameElement" /> instance.</returns>
		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x060028A5 RID: 10405 RVA: 0x000BA6E0 File Offset: 0x000B88E0
		// (set) Token: 0x060028A6 RID: 10406 RVA: 0x000BA6F3 File Offset: 0x000B88F3
		[ConfigurationProperty("name")]
		public string Name
		{
			get
			{
				return (string)base[this.name];
			}
			set
			{
				base[this.name] = value;
			}
		}

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x060028A7 RID: 10407 RVA: 0x000BA702 File Offset: 0x000B8902
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x170009FC RID: 2556
		// (get) Token: 0x060028A8 RID: 10408 RVA: 0x000BA70A File Offset: 0x000B890A
		internal string Key
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x04002262 RID: 8802
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04002263 RID: 8803
		private readonly ConfigurationProperty name = new ConfigurationProperty("name", typeof(string), null, ConfigurationPropertyOptions.IsRequired);
	}
}
