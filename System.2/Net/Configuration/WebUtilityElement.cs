using System;
using System.ComponentModel;
using System.Configuration;
using System.Globalization;

namespace System.Net.Configuration
{
	/// <summary>Represents the WebUtility element in the configuration file.</summary>
	// Token: 0x0200034E RID: 846
	public sealed class WebUtilityElement : ConfigurationElement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.WebUtilityElement" /> class.</summary>
		// Token: 0x06001E42 RID: 7746 RVA: 0x0008DB9C File Offset: 0x0008BD9C
		public WebUtilityElement()
		{
			this.properties.Add(this.unicodeDecodingConformance);
			this.properties.Add(this.unicodeEncodingConformance);
		}

		/// <summary>Gets the default Unicode decoding conformance behavior used for an <see cref="T:System.Net.WebUtility" /> object.</summary>
		/// <returns>Returns <see cref="T:System.Net.Configuration.UnicodeDecodingConformance" />.  
		///  The default Unicode decoding behavior.</returns>
		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x06001E43 RID: 7747 RVA: 0x0008DC2A File Offset: 0x0008BE2A
		// (set) Token: 0x06001E44 RID: 7748 RVA: 0x0008DC3D File Offset: 0x0008BE3D
		[ConfigurationProperty("unicodeDecodingConformance", DefaultValue = UnicodeDecodingConformance.Auto)]
		public UnicodeDecodingConformance UnicodeDecodingConformance
		{
			get
			{
				return (UnicodeDecodingConformance)base[this.unicodeDecodingConformance];
			}
			set
			{
				base[this.unicodeDecodingConformance] = value;
			}
		}

		/// <summary>Gets the default Unicode encoding conformance behavior used for an <see cref="T:System.Net.WebUtility" /> object.</summary>
		/// <returns>Returns <see cref="T:System.Net.Configuration.UnicodeEncodingConformance" />.  
		///  The default Unicode encoding behavior.</returns>
		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x06001E45 RID: 7749 RVA: 0x0008DC51 File Offset: 0x0008BE51
		// (set) Token: 0x06001E46 RID: 7750 RVA: 0x0008DC64 File Offset: 0x0008BE64
		[ConfigurationProperty("unicodeEncodingConformance", DefaultValue = UnicodeEncodingConformance.Auto)]
		public UnicodeEncodingConformance UnicodeEncodingConformance
		{
			get
			{
				return (UnicodeEncodingConformance)base[this.unicodeEncodingConformance];
			}
			set
			{
				base[this.unicodeEncodingConformance] = value;
			}
		}

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x06001E47 RID: 7751 RVA: 0x0008DC78 File Offset: 0x0008BE78
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x04001CA7 RID: 7335
		private readonly ConfigurationProperty unicodeDecodingConformance = new ConfigurationProperty("unicodeDecodingConformance", typeof(UnicodeDecodingConformance), UnicodeDecodingConformance.Auto, new WebUtilityElement.EnumTypeConverter<UnicodeDecodingConformance>(), null, ConfigurationPropertyOptions.None);

		// Token: 0x04001CA8 RID: 7336
		private readonly ConfigurationProperty unicodeEncodingConformance = new ConfigurationProperty("unicodeEncodingConformance", typeof(UnicodeEncodingConformance), UnicodeEncodingConformance.Auto, new WebUtilityElement.EnumTypeConverter<UnicodeEncodingConformance>(), null, ConfigurationPropertyOptions.None);

		// Token: 0x04001CA9 RID: 7337
		private readonly ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x020007C8 RID: 1992
		private class EnumTypeConverter<TEnum> : TypeConverter where TEnum : struct
		{
			// Token: 0x06004370 RID: 17264 RVA: 0x0011C2BD File Offset: 0x0011A4BD
			public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
			{
				return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
			}

			// Token: 0x06004371 RID: 17265 RVA: 0x0011C2DC File Offset: 0x0011A4DC
			public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
			{
				string text = value as string;
				TEnum tenum;
				if (text != null && Enum.TryParse<TEnum>(text, true, out tenum))
				{
					return tenum;
				}
				return base.ConvertFrom(context, culture, value);
			}
		}
	}
}
