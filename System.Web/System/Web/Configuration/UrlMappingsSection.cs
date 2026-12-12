using System;
using System.Configuration;
using System.Web.Util;

namespace System.Web.Configuration
{
	/// <summary>Provides programmatic access to the <see langword="urlMappings" /> configuration section. This class cannot be inherited.</summary>
	// Token: 0x0200076A RID: 1898
	public sealed class UrlMappingsSection : ConfigurationSection
	{
		// Token: 0x06005B7D RID: 23421 RVA: 0x0013CFAC File Offset: 0x0013B1AC
		static UrlMappingsSection()
		{
			UrlMappingsSection._properties.Add(UrlMappingsSection._propMappings);
			UrlMappingsSection._properties.Add(UrlMappingsSection._propEnabled);
		}

		// Token: 0x17001AD6 RID: 6870
		// (get) Token: 0x06005B7E RID: 23422 RVA: 0x0013D018 File Offset: 0x0013B218
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return UrlMappingsSection._properties;
			}
		}

		/// <summary>Gets a collection of <see cref="T:System.Web.Configuration.UrlMapping" /> objects.</summary>
		/// <returns>A <see cref="T:System.Web.Configuration.UrlMappingCollection" /> that contains <see cref="T:System.Web.Configuration.UrlMapping" /> objects.</returns>
		// Token: 0x17001AD7 RID: 6871
		// (get) Token: 0x06005B7F RID: 23423 RVA: 0x0013D01F File Offset: 0x0013B21F
		[ConfigurationProperty("", IsDefaultCollection = true)]
		public UrlMappingCollection UrlMappings
		{
			get
			{
				return (UrlMappingCollection)base[UrlMappingsSection._propMappings];
			}
		}

		/// <summary>Gets or sets a value indicating whether the mapping is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if the mapping is enabled; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x17001AD8 RID: 6872
		// (get) Token: 0x06005B80 RID: 23424 RVA: 0x0013D031 File Offset: 0x0013B231
		// (set) Token: 0x06005B81 RID: 23425 RVA: 0x0013D043 File Offset: 0x0013B243
		[ConfigurationProperty("enabled", DefaultValue = true)]
		public bool IsEnabled
		{
			get
			{
				return (bool)base[UrlMappingsSection._propEnabled];
			}
			set
			{
				base[UrlMappingsSection._propEnabled] = value;
			}
		}

		// Token: 0x06005B82 RID: 23426 RVA: 0x0013D058 File Offset: 0x0013B258
		internal string HttpResolveMapping(string path)
		{
			string text = null;
			string text2 = UrlPath.MakeVirtualPathAppRelative(path);
			UrlMapping urlMapping = this.UrlMappings[text2];
			if (urlMapping != null)
			{
				text = urlMapping.MappedUrl;
			}
			return text;
		}

		// Token: 0x04003038 RID: 12344
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04003039 RID: 12345
		private static readonly ConfigurationProperty _propEnabled = new ConfigurationProperty("enabled", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x0400303A RID: 12346
		private static readonly ConfigurationProperty _propMappings = new ConfigurationProperty(null, typeof(UrlMappingCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);
	}
}
