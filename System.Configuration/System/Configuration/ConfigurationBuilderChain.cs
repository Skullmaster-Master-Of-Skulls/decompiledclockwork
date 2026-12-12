using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Xml;

namespace System.Configuration
{
	// Token: 0x0200001E RID: 30
	internal class ConfigurationBuilderChain : ConfigurationBuilder
	{
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600012D RID: 301 RVA: 0x00009335 File Offset: 0x00007535
		public List<ConfigurationBuilder> Builders
		{
			get
			{
				return this._builders;
			}
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0000933D File Offset: 0x0000753D
		public override void Initialize(string name, NameValueCollection config)
		{
			this._builders = new List<ConfigurationBuilder>();
			base.Initialize(name, config);
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00009354 File Offset: 0x00007554
		public override XmlNode ProcessRawXml(XmlNode rawXml)
		{
			XmlNode xmlNode = rawXml;
			string text = null;
			XmlNode xmlNode2;
			try
			{
				foreach (ConfigurationBuilder configurationBuilder in this._builders)
				{
					text = configurationBuilder.Name;
					xmlNode = configurationBuilder.ProcessRawXml(xmlNode);
				}
				xmlNode2 = xmlNode;
			}
			catch (Exception ex)
			{
				throw ExceptionUtil.WrapAsConfigException(SR.GetString("ConfigBuilder_processXml_error_short", new object[] { text }), ex, null);
			}
			return xmlNode2;
		}

		// Token: 0x06000130 RID: 304 RVA: 0x000093E8 File Offset: 0x000075E8
		public override ConfigurationSection ProcessConfigurationSection(ConfigurationSection configSection)
		{
			ConfigurationSection configurationSection = configSection;
			string text = null;
			ConfigurationSection configurationSection2;
			try
			{
				foreach (ConfigurationBuilder configurationBuilder in this._builders)
				{
					text = configurationBuilder.Name;
					configurationSection = configurationBuilder.ProcessConfigurationSection(configurationSection);
				}
				configurationSection2 = configurationSection;
			}
			catch (Exception ex)
			{
				throw ExceptionUtil.WrapAsConfigException(SR.GetString("ConfigBuilder_processSection_error", new object[]
				{
					text,
					configSection.SectionInformation.Name
				}), ex, null);
			}
			return configurationSection2;
		}

		// Token: 0x04000183 RID: 387
		private List<ConfigurationBuilder> _builders;
	}
}
