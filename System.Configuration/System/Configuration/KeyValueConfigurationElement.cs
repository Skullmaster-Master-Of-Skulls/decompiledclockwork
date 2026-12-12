using System;

namespace System.Configuration
{
	/// <summary>Represents a configuration element that contains a key/value pair.</summary>
	// Token: 0x02000069 RID: 105
	public class KeyValueConfigurationElement : ConfigurationElement
	{
		// Token: 0x060003FC RID: 1020 RVA: 0x000142C0 File Offset: 0x000124C0
		static KeyValueConfigurationElement()
		{
			KeyValueConfigurationElement._properties.Add(KeyValueConfigurationElement._propKey);
			KeyValueConfigurationElement._properties.Add(KeyValueConfigurationElement._propValue);
		}

		/// <summary>Gets the collection of properties.</summary>
		/// <returns>The <see cref="T:System.Configuration.ConfigurationPropertyCollection" /> of properties for the element.</returns>
		// Token: 0x17000123 RID: 291
		// (get) Token: 0x060003FD RID: 1021 RVA: 0x00014333 File Offset: 0x00012533
		protected internal override ConfigurationPropertyCollection Properties
		{
			get
			{
				return KeyValueConfigurationElement._properties;
			}
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x0001278B File Offset: 0x0001098B
		internal KeyValueConfigurationElement()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.KeyValueConfigurationElement" /> class based on the supplied parameters.</summary>
		/// <param name="key">The key of the <see cref="T:System.Configuration.KeyValueConfigurationElement" />.</param>
		/// <param name="value">The value of the <see cref="T:System.Configuration.KeyValueConfigurationElement" />.</param>
		// Token: 0x060003FF RID: 1023 RVA: 0x0001433A File Offset: 0x0001253A
		public KeyValueConfigurationElement(string key, string value)
		{
			this._needsInit = true;
			this._initKey = key;
			this._initValue = value;
		}

		/// <summary>Sets the <see cref="T:System.Configuration.KeyValueConfigurationElement" /> object to its initial state.</summary>
		// Token: 0x06000400 RID: 1024 RVA: 0x00014357 File Offset: 0x00012557
		protected internal override void Init()
		{
			base.Init();
			if (this._needsInit)
			{
				this._needsInit = false;
				base[KeyValueConfigurationElement._propKey] = this._initKey;
				this.Value = this._initValue;
			}
		}

		/// <summary>Gets the key of the <see cref="T:System.Configuration.KeyValueConfigurationElement" /> object.</summary>
		/// <returns>The key of the <see cref="T:System.Configuration.KeyValueConfigurationElement" />.</returns>
		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000401 RID: 1025 RVA: 0x0001438B File Offset: 0x0001258B
		[ConfigurationProperty("key", Options = ConfigurationPropertyOptions.IsKey, DefaultValue = "")]
		public string Key
		{
			get
			{
				return (string)base[KeyValueConfigurationElement._propKey];
			}
		}

		/// <summary>Gets or sets the value of the <see cref="T:System.Configuration.KeyValueConfigurationElement" /> object.</summary>
		/// <returns>The value of the <see cref="T:System.Configuration.KeyValueConfigurationElement" />.</returns>
		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x0001439D File Offset: 0x0001259D
		// (set) Token: 0x06000403 RID: 1027 RVA: 0x000143AF File Offset: 0x000125AF
		[ConfigurationProperty("value", DefaultValue = "")]
		public string Value
		{
			get
			{
				return (string)base[KeyValueConfigurationElement._propValue];
			}
			set
			{
				base[KeyValueConfigurationElement._propValue] = value;
			}
		}

		// Token: 0x0400028D RID: 653
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x0400028E RID: 654
		private static readonly ConfigurationProperty _propKey = new ConfigurationProperty("key", typeof(string), string.Empty, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x0400028F RID: 655
		private static readonly ConfigurationProperty _propValue = new ConfigurationProperty("value", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x04000290 RID: 656
		private bool _needsInit;

		// Token: 0x04000291 RID: 657
		private string _initKey;

		// Token: 0x04000292 RID: 658
		private string _initValue;
	}
}
