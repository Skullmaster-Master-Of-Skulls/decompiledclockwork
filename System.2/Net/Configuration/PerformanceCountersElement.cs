using System;
using System.Configuration;

namespace System.Net.Configuration
{
	/// <summary>Represents the performance counter element in the <see langword="System.Net" /> configuration file that determines whether networking performance counters are enabled. This class cannot be inherited.</summary>
	// Token: 0x0200033B RID: 827
	public sealed class PerformanceCountersElement : ConfigurationElement
	{
		/// <summary>Instantiates a <see cref="T:System.Net.Configuration.PerformanceCountersElement" /> object.</summary>
		// Token: 0x06001D74 RID: 7540 RVA: 0x0008BBE8 File Offset: 0x00089DE8
		public PerformanceCountersElement()
		{
			this.properties.Add(this.enabled);
		}

		/// <summary>Gets or sets whether performance counters are enabled.</summary>
		/// <returns>
		///   <see langword="true" /> if performance counters are enabled; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x06001D75 RID: 7541 RVA: 0x0008BC38 File Offset: 0x00089E38
		// (set) Token: 0x06001D76 RID: 7542 RVA: 0x0008BC4B File Offset: 0x00089E4B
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

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x06001D77 RID: 7543 RVA: 0x0008BC5F File Offset: 0x00089E5F
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x04001C37 RID: 7223
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001C38 RID: 7224
		private readonly ConfigurationProperty enabled = new ConfigurationProperty("enabled", typeof(bool), false, ConfigurationPropertyOptions.None);
	}
}
