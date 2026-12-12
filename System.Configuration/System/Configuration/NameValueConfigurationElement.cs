using System;

namespace System.Configuration
{
	/// <summary>A configuration element that contains a <see cref="T:System.String" /> name and <see cref="T:System.String" /> value. This class cannot be inherited.</summary>
	// Token: 0x02000072 RID: 114
	public sealed class NameValueConfigurationElement : ConfigurationElement
	{
		// Token: 0x0600047A RID: 1146 RVA: 0x00018AA8 File Offset: 0x00016CA8
		static NameValueConfigurationElement()
		{
			NameValueConfigurationElement._properties.Add(NameValueConfigurationElement._propName);
			NameValueConfigurationElement._properties.Add(NameValueConfigurationElement._propValue);
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x00018B1B File Offset: 0x00016D1B
		protected internal override ConfigurationPropertyCollection Properties
		{
			get
			{
				return NameValueConfigurationElement._properties;
			}
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x0001278B File Offset: 0x0001098B
		internal NameValueConfigurationElement()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.NameValueConfigurationElement" /> class based on supplied parameters.</summary>
		/// <param name="name">The name of the <see cref="T:System.Configuration.NameValueConfigurationElement" /> object.</param>
		/// <param name="value">The value of the <see cref="T:System.Configuration.NameValueConfigurationElement" /> object.</param>
		// Token: 0x0600047D RID: 1149 RVA: 0x00018B22 File Offset: 0x00016D22
		public NameValueConfigurationElement(string name, string value)
		{
			base[NameValueConfigurationElement._propName] = name;
			base[NameValueConfigurationElement._propValue] = value;
		}

		/// <summary>Gets the name of the <see cref="T:System.Configuration.NameValueConfigurationElement" /> object.</summary>
		/// <returns>The name of the <see cref="T:System.Configuration.NameValueConfigurationElement" /> object.</returns>
		// Token: 0x17000145 RID: 325
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x00018B42 File Offset: 0x00016D42
		[ConfigurationProperty("name", IsKey = true, DefaultValue = "")]
		public string Name
		{
			get
			{
				return (string)base[NameValueConfigurationElement._propName];
			}
		}

		/// <summary>Gets or sets the value of the <see cref="T:System.Configuration.NameValueConfigurationElement" /> object.</summary>
		/// <returns>The value of the <see cref="T:System.Configuration.NameValueConfigurationElement" /> object.</returns>
		// Token: 0x17000146 RID: 326
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x00018B54 File Offset: 0x00016D54
		// (set) Token: 0x06000480 RID: 1152 RVA: 0x00018B66 File Offset: 0x00016D66
		[ConfigurationProperty("value", DefaultValue = "")]
		public string Value
		{
			get
			{
				return (string)base[NameValueConfigurationElement._propValue];
			}
			set
			{
				base[NameValueConfigurationElement._propValue] = value;
			}
		}

		// Token: 0x040002AF RID: 687
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x040002B0 RID: 688
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), string.Empty, ConfigurationPropertyOptions.IsKey);

		// Token: 0x040002B1 RID: 689
		private static readonly ConfigurationProperty _propValue = new ConfigurationProperty("value", typeof(string), string.Empty, ConfigurationPropertyOptions.None);
	}
}
