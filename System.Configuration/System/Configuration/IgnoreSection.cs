using System;
using System.Xml;

namespace System.Configuration
{
	/// <summary>Provides a wrapper type definition for configuration sections that are not handled by the <see cref="N:System.Configuration" /> types.</summary>
	// Token: 0x02000062 RID: 98
	public sealed class IgnoreSection : ConfigurationSection
	{
		// Token: 0x060003D1 RID: 977 RVA: 0x00013EA0 File Offset: 0x000120A0
		private static ConfigurationPropertyCollection EnsureStaticPropertyBag()
		{
			if (IgnoreSection.s_properties == null)
			{
				ConfigurationPropertyCollection configurationPropertyCollection = new ConfigurationPropertyCollection();
				IgnoreSection.s_properties = configurationPropertyCollection;
			}
			return IgnoreSection.s_properties;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.IgnoreSection" /> class.</summary>
		// Token: 0x060003D2 RID: 978 RVA: 0x00013ECB File Offset: 0x000120CB
		public IgnoreSection()
		{
			IgnoreSection.EnsureStaticPropertyBag();
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x00013EE4 File Offset: 0x000120E4
		protected internal override ConfigurationPropertyCollection Properties
		{
			get
			{
				return IgnoreSection.EnsureStaticPropertyBag();
			}
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x00013EEB File Offset: 0x000120EB
		protected internal override bool IsModified()
		{
			return this._isModified;
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x00013EF3 File Offset: 0x000120F3
		protected internal override void ResetModified()
		{
			this._isModified = false;
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x00013EFC File Offset: 0x000120FC
		protected internal override void Reset(ConfigurationElement parentSection)
		{
			this._rawXml = string.Empty;
			this._isModified = false;
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x00013F10 File Offset: 0x00012110
		protected internal override void DeserializeSection(XmlReader xmlReader)
		{
			if (!xmlReader.Read() || xmlReader.NodeType != XmlNodeType.Element)
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_base_expected_to_find_element"), xmlReader);
			}
			this._rawXml = xmlReader.ReadOuterXml();
			this._isModified = true;
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x00013F47 File Offset: 0x00012147
		protected internal override string SerializeSection(ConfigurationElement parentSection, string name, ConfigurationSaveMode saveMode)
		{
			return this._rawXml;
		}

		// Token: 0x0400027F RID: 639
		private static volatile ConfigurationPropertyCollection s_properties;

		// Token: 0x04000280 RID: 640
		private string _rawXml = string.Empty;

		// Token: 0x04000281 RID: 641
		private bool _isModified;
	}
}
