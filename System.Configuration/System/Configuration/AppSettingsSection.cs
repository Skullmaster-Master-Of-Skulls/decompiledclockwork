using System;
using System.Collections.Specialized;
using System.IO;
using System.Xml;

namespace System.Configuration
{
	/// <summary>Provides configuration system support for the <see langword="appSettings" /> configuration section. This class cannot be inherited.</summary>
	// Token: 0x02000011 RID: 17
	public sealed class AppSettingsSection : ConfigurationSection
	{
		// Token: 0x06000025 RID: 37 RVA: 0x00002580 File Offset: 0x00000780
		private static ConfigurationPropertyCollection EnsureStaticPropertyBag()
		{
			if (AppSettingsSection.s_properties == null)
			{
				ConfigurationProperty configurationProperty = new ConfigurationProperty(null, typeof(KeyValueConfigurationCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);
				ConfigurationProperty configurationProperty2 = new ConfigurationProperty("file", typeof(string), string.Empty, ConfigurationPropertyOptions.None);
				ConfigurationPropertyCollection configurationPropertyCollection = new ConfigurationPropertyCollection();
				configurationPropertyCollection.Add(configurationProperty);
				configurationPropertyCollection.Add(configurationProperty2);
				AppSettingsSection.s_propAppSettings = configurationProperty;
				AppSettingsSection.s_propFile = configurationProperty2;
				AppSettingsSection.s_properties = configurationPropertyCollection;
			}
			return AppSettingsSection.s_properties;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.AppSettingsSection" /> class.</summary>
		// Token: 0x06000026 RID: 38 RVA: 0x000025F7 File Offset: 0x000007F7
		public AppSettingsSection()
		{
			AppSettingsSection.EnsureStaticPropertyBag();
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00002605 File Offset: 0x00000805
		protected internal override ConfigurationPropertyCollection Properties
		{
			get
			{
				return AppSettingsSection.EnsureStaticPropertyBag();
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x0000260C File Offset: 0x0000080C
		protected internal override object GetRuntimeObject()
		{
			this.SetReadOnly();
			return this.InternalSettings;
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000029 RID: 41 RVA: 0x0000261A File Offset: 0x0000081A
		internal NameValueCollection InternalSettings
		{
			get
			{
				if (this._KeyValueCollection == null)
				{
					this._KeyValueCollection = new KeyValueInternalCollection(this);
				}
				return this._KeyValueCollection;
			}
		}

		/// <summary>Gets a collection of key/value pairs that contains application settings.</summary>
		/// <returns>A collection of key/value pairs that contains the application settings from the configuration file.</returns>
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00002636 File Offset: 0x00000836
		[ConfigurationProperty("", IsDefaultCollection = true)]
		public KeyValueConfigurationCollection Settings
		{
			get
			{
				return (KeyValueConfigurationCollection)base[AppSettingsSection.s_propAppSettings];
			}
		}

		/// <summary>Gets or sets a configuration file that provides additional settings or overrides the settings specified in the <see langword="appSettings" /> element.</summary>
		/// <returns>A configuration file that provides additional settings or overrides the settings specified in the <see langword="appSettings" /> element.</returns>
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600002B RID: 43 RVA: 0x0000264C File Offset: 0x0000084C
		// (set) Token: 0x0600002C RID: 44 RVA: 0x00002676 File Offset: 0x00000876
		[ConfigurationProperty("file", DefaultValue = "")]
		public string File
		{
			get
			{
				string text = (string)base[AppSettingsSection.s_propFile];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base[AppSettingsSection.s_propFile] = value;
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002686 File Offset: 0x00000886
		protected internal override void Reset(ConfigurationElement parentSection)
		{
			this._KeyValueCollection = null;
			base.Reset(parentSection);
			if (!string.IsNullOrEmpty((string)base[AppSettingsSection.s_propFile]))
			{
				base.SetPropertyValue(AppSettingsSection.s_propFile, null, true);
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000026BE File Offset: 0x000008BE
		protected internal override bool IsModified()
		{
			return base.IsModified();
		}

		// Token: 0x0600002F RID: 47 RVA: 0x000026C6 File Offset: 0x000008C6
		protected internal override string SerializeSection(ConfigurationElement parentElement, string name, ConfigurationSaveMode saveMode)
		{
			return base.SerializeSection(parentElement, name, saveMode);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000026D4 File Offset: 0x000008D4
		protected internal override void DeserializeElement(XmlReader reader, bool serializeCollectionKey)
		{
			string name = reader.Name;
			base.DeserializeElement(reader, serializeCollectionKey);
			if (this.File != null && this.File.Length > 0)
			{
				string source = base.ElementInformation.Source;
				string text;
				if (string.IsNullOrEmpty(source))
				{
					text = this.File;
				}
				else
				{
					string directoryName = Path.GetDirectoryName(source);
					text = Path.Combine(directoryName, this.File);
				}
				if (global::System.IO.File.Exists(text))
				{
					int num = 0;
					string text2 = null;
					using (Stream stream = new FileStream(text, FileMode.Open, FileAccess.Read, FileShare.Read))
					{
						using (XmlUtil xmlUtil = new XmlUtil(stream, text, true))
						{
							if (xmlUtil.Reader.Name != name)
							{
								throw new ConfigurationErrorsException(SR.GetString("Config_name_value_file_section_file_invalid_root", new object[] { name }), xmlUtil);
							}
							num = xmlUtil.Reader.LineNumber;
							text2 = xmlUtil.CopySection();
							while (!xmlUtil.Reader.EOF)
							{
								XmlNodeType nodeType = xmlUtil.Reader.NodeType;
								if (nodeType != XmlNodeType.Comment)
								{
									throw new ConfigurationErrorsException(SR.GetString("Config_source_file_format"), xmlUtil);
								}
								xmlUtil.Reader.Read();
							}
						}
					}
					ConfigXmlReader configXmlReader = new ConfigXmlReader(text2, text, num);
					configXmlReader.Read();
					if (configXmlReader.MoveToNextAttribute())
					{
						throw new ConfigurationErrorsException(SR.GetString("Config_base_unrecognized_attribute", new object[] { configXmlReader.Name }), configXmlReader);
					}
					configXmlReader.MoveToElement();
					base.DeserializeElement(configXmlReader, serializeCollectionKey);
				}
			}
		}

		// Token: 0x040000B9 RID: 185
		private static volatile ConfigurationPropertyCollection s_properties;

		// Token: 0x040000BA RID: 186
		private static volatile ConfigurationProperty s_propAppSettings;

		// Token: 0x040000BB RID: 187
		private static volatile ConfigurationProperty s_propFile;

		// Token: 0x040000BC RID: 188
		private KeyValueInternalCollection _KeyValueCollection;
	}
}
