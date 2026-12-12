using System;
using System.Configuration;

namespace System.Net.Configuration
{
	/// <summary>Represents an SMTP pickup directory configuration element.</summary>
	// Token: 0x02000346 RID: 838
	public sealed class SmtpSpecifiedPickupDirectoryElement : ConfigurationElement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.SmtpSpecifiedPickupDirectoryElement" /> class.</summary>
		// Token: 0x06001E0D RID: 7693 RVA: 0x0008D39D File Offset: 0x0008B59D
		public SmtpSpecifiedPickupDirectoryElement()
		{
			this.properties.Add(this.pickupDirectoryLocation);
		}

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x06001E0E RID: 7694 RVA: 0x0008D3DD File Offset: 0x0008B5DD
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		/// <summary>Gets or sets the folder where applications save mail messages to be processed by the SMTP server.</summary>
		/// <returns>A string that specifies the pickup directory for email messages.</returns>
		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x06001E0F RID: 7695 RVA: 0x0008D3E5 File Offset: 0x0008B5E5
		// (set) Token: 0x06001E10 RID: 7696 RVA: 0x0008D3F8 File Offset: 0x0008B5F8
		[ConfigurationProperty("pickupDirectoryLocation")]
		public string PickupDirectoryLocation
		{
			get
			{
				return (string)base[this.pickupDirectoryLocation];
			}
			set
			{
				base[this.pickupDirectoryLocation] = value;
			}
		}

		// Token: 0x04001C96 RID: 7318
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001C97 RID: 7319
		private readonly ConfigurationProperty pickupDirectoryLocation = new ConfigurationProperty("pickupDirectoryLocation", typeof(string), null, ConfigurationPropertyOptions.None);
	}
}
