using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Represents the <see langword="protocols" /> section of the Web configuration file.</summary>
	// Token: 0x0200073B RID: 1851
	public sealed class ProtocolsSection : ConfigurationSection
	{
		// Token: 0x06005936 RID: 22838 RVA: 0x0013723C File Offset: 0x0013543C
		static ProtocolsSection()
		{
			ProtocolsSection._properties.Add(ProtocolsSection._propProtocols);
		}

		// Token: 0x170019D8 RID: 6616
		// (get) Token: 0x06005938 RID: 22840 RVA: 0x0013726E File Offset: 0x0013546E
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ProtocolsSection._properties;
			}
		}

		/// <summary>Gets the <see langword="protocols" /> collection of the protocols section.</summary>
		/// <returns>The protocols collection of the <see langword="protocols" /> section.</returns>
		// Token: 0x170019D9 RID: 6617
		// (get) Token: 0x06005939 RID: 22841 RVA: 0x00137275 File Offset: 0x00135475
		[ConfigurationProperty("protocols", IsRequired = true, IsDefaultCollection = true)]
		public ProtocolCollection Protocols
		{
			get
			{
				return (ProtocolCollection)base[ProtocolsSection._propProtocols];
			}
		}

		// Token: 0x04002F55 RID: 12117
		private static readonly ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002F56 RID: 12118
		private static readonly ConfigurationProperty _propProtocols = new ConfigurationProperty(null, typeof(ProtocolCollection), null, ConfigurationPropertyOptions.IsDefaultCollection | ConfigurationPropertyOptions.IsRequired);
	}
}
