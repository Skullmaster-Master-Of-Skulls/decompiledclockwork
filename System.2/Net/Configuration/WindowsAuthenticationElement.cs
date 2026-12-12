using System;
using System.Configuration;

namespace System.Net.Configuration
{
	/// <summary>Represents the Windows authentication element in a configuration file. This class cannot be inherited.</summary>
	// Token: 0x0200034F RID: 847
	public sealed class WindowsAuthenticationElement : ConfigurationElement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.WindowsAuthenticationElement" /> class.</summary>
		// Token: 0x06001E48 RID: 7752 RVA: 0x0008DC80 File Offset: 0x0008BE80
		public WindowsAuthenticationElement()
		{
			this.defaultCredentialsHandleCacheSize = new ConfigurationProperty("defaultCredentialsHandleCacheSize", typeof(int), 0, null, new WindowsAuthenticationElement.CacheSizeValidator(), ConfigurationPropertyOptions.None);
			this.properties = new ConfigurationPropertyCollection();
			this.properties.Add(this.defaultCredentialsHandleCacheSize);
		}

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x06001E49 RID: 7753 RVA: 0x0008DCD6 File Offset: 0x0008BED6
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		/// <summary>Defines the default size of the Windows credential handle cache.</summary>
		/// <returns>The default size of the Windows credential handle cache.</returns>
		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x06001E4A RID: 7754 RVA: 0x0008DCDE File Offset: 0x0008BEDE
		// (set) Token: 0x06001E4B RID: 7755 RVA: 0x0008DCF1 File Offset: 0x0008BEF1
		[ConfigurationProperty("defaultCredentialsHandleCacheSize", DefaultValue = 0)]
		public int DefaultCredentialsHandleCacheSize
		{
			get
			{
				return (int)base[this.defaultCredentialsHandleCacheSize];
			}
			set
			{
				base[this.defaultCredentialsHandleCacheSize] = value;
			}
		}

		// Token: 0x04001CAA RID: 7338
		private ConfigurationPropertyCollection properties;

		// Token: 0x04001CAB RID: 7339
		private readonly ConfigurationProperty defaultCredentialsHandleCacheSize;

		// Token: 0x020007C9 RID: 1993
		private class CacheSizeValidator : ConfigurationValidatorBase
		{
			// Token: 0x06004373 RID: 17267 RVA: 0x0011C316 File Offset: 0x0011A516
			public override bool CanValidate(Type type)
			{
				return type == typeof(int);
			}

			// Token: 0x06004374 RID: 17268 RVA: 0x0011C328 File Offset: 0x0011A528
			public override void Validate(object value)
			{
				int num = (int)value;
				if (num < 0)
				{
					throw new ArgumentOutOfRangeException("value", num, SR.GetString("ArgumentOutOfRange_Bounds_Lower_Upper", new object[] { 0, int.MaxValue }));
				}
			}
		}
	}
}
