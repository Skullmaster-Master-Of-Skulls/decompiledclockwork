using System;
using System.Xml;

namespace System.Configuration
{
	/// <summary>Represents a basic configuration-section handler that exposes the configuration section's XML for both read and write access.</summary>
	// Token: 0x02000052 RID: 82
	public sealed class DefaultSection : ConfigurationSection
	{
		// Token: 0x0600034B RID: 843 RVA: 0x000129F8 File Offset: 0x00010BF8
		private static ConfigurationPropertyCollection EnsureStaticPropertyBag()
		{
			if (DefaultSection.s_properties == null)
			{
				ConfigurationPropertyCollection configurationPropertyCollection = new ConfigurationPropertyCollection();
				DefaultSection.s_properties = configurationPropertyCollection;
			}
			return DefaultSection.s_properties;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.DefaultSection" /> class.</summary>
		// Token: 0x0600034C RID: 844 RVA: 0x00012A23 File Offset: 0x00010C23
		public DefaultSection()
		{
			DefaultSection.EnsureStaticPropertyBag();
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x0600034D RID: 845 RVA: 0x00012A3C File Offset: 0x00010C3C
		protected internal override ConfigurationPropertyCollection Properties
		{
			get
			{
				return DefaultSection.EnsureStaticPropertyBag();
			}
		}

		// Token: 0x0600034E RID: 846 RVA: 0x00012A43 File Offset: 0x00010C43
		protected internal override bool IsModified()
		{
			return this._isModified;
		}

		// Token: 0x0600034F RID: 847 RVA: 0x00012A4B File Offset: 0x00010C4B
		protected internal override void ResetModified()
		{
			this._isModified = false;
		}

		// Token: 0x06000350 RID: 848 RVA: 0x00012A54 File Offset: 0x00010C54
		protected internal override void Reset(ConfigurationElement parentSection)
		{
			this._rawXml = string.Empty;
			this._isModified = false;
		}

		// Token: 0x06000351 RID: 849 RVA: 0x00012A68 File Offset: 0x00010C68
		protected internal override void DeserializeSection(XmlReader xmlReader)
		{
			if (!xmlReader.Read() || xmlReader.NodeType != XmlNodeType.Element)
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_base_expected_to_find_element"), xmlReader);
			}
			this._rawXml = xmlReader.ReadOuterXml();
			this._isModified = true;
		}

		// Token: 0x06000352 RID: 850 RVA: 0x00012A9F File Offset: 0x00010C9F
		protected internal override string SerializeSection(ConfigurationElement parentSection, string name, ConfigurationSaveMode saveMode)
		{
			return this._rawXml;
		}

		// Token: 0x0400024E RID: 590
		private static volatile ConfigurationPropertyCollection s_properties;

		// Token: 0x0400024F RID: 591
		private string _rawXml = string.Empty;

		// Token: 0x04000250 RID: 592
		private bool _isModified;
	}
}
