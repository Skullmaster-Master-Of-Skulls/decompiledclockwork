using System;
using System.Configuration;

namespace System.Xml.Serialization.Configuration
{
	/// <summary>Handles the XML elements used to configure XML serialization. </summary>
	// Token: 0x020001D2 RID: 466
	public sealed class XmlSerializerSection : ConfigurationSection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.Configuration.XmlSerializerSection" /> class. </summary>
		// Token: 0x06001F71 RID: 8049 RVA: 0x000AA8B4 File Offset: 0x000A8AB4
		public XmlSerializerSection()
		{
			this.properties.Add(this.checkDeserializeAdvances);
			this.properties.Add(this.tempFilesLocation);
			this.properties.Add(this.useLegacySerializerGeneration);
		}

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x06001F72 RID: 8050 RVA: 0x000AA969 File Offset: 0x000A8B69
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		/// <summary>Gets or sets a value that determines whether an additional check of progress of the <see cref="T:System.Xml.Serialization.XmlSerializer" /> is done.</summary>
		/// <returns>
		///     <see langword="true" /> if the check is made; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x06001F73 RID: 8051 RVA: 0x000AA971 File Offset: 0x000A8B71
		// (set) Token: 0x06001F74 RID: 8052 RVA: 0x000AA984 File Offset: 0x000A8B84
		[ConfigurationProperty("checkDeserializeAdvances", DefaultValue = false)]
		public bool CheckDeserializeAdvances
		{
			get
			{
				return (bool)base[this.checkDeserializeAdvances];
			}
			set
			{
				base[this.checkDeserializeAdvances] = value;
			}
		}

		/// <summary>Returns the location that was specified for the creation of the temporary file.</summary>
		/// <returns>The location that was specified for the creation of the temporary file.</returns>
		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x06001F75 RID: 8053 RVA: 0x000AA998 File Offset: 0x000A8B98
		// (set) Token: 0x06001F76 RID: 8054 RVA: 0x000AA9AB File Offset: 0x000A8BAB
		[ConfigurationProperty("tempFilesLocation", DefaultValue = null)]
		public string TempFilesLocation
		{
			get
			{
				return (string)base[this.tempFilesLocation];
			}
			set
			{
				base[this.tempFilesLocation] = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the specified object uses legacy serializer generation.</summary>
		/// <returns>
		///     <see langword="true" /> if the object uses legacy serializer generation; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x06001F77 RID: 8055 RVA: 0x000AA9BA File Offset: 0x000A8BBA
		// (set) Token: 0x06001F78 RID: 8056 RVA: 0x000AA9CD File Offset: 0x000A8BCD
		[ConfigurationProperty("useLegacySerializerGeneration", DefaultValue = false)]
		public bool UseLegacySerializerGeneration
		{
			get
			{
				return (bool)base[this.useLegacySerializerGeneration];
			}
			set
			{
				base[this.useLegacySerializerGeneration] = value;
			}
		}

		// Token: 0x04000D41 RID: 3393
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04000D42 RID: 3394
		private readonly ConfigurationProperty checkDeserializeAdvances = new ConfigurationProperty("checkDeserializeAdvances", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04000D43 RID: 3395
		private readonly ConfigurationProperty tempFilesLocation = new ConfigurationProperty("tempFilesLocation", typeof(string), null, null, new RootedPathValidator(), ConfigurationPropertyOptions.None);

		// Token: 0x04000D44 RID: 3396
		private readonly ConfigurationProperty useLegacySerializerGeneration = new ConfigurationProperty("useLegacySerializerGeneration", typeof(bool), false, ConfigurationPropertyOptions.None);
	}
}
