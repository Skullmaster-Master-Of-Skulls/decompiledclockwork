using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Configures the <see langword="clientTarget" /> section. This class cannot be inherited.</summary>
	// Token: 0x020006BA RID: 1722
	public sealed class ClientTargetSection : ConfigurationSection
	{
		// Token: 0x0600533C RID: 21308 RVA: 0x00124703 File Offset: 0x00122903
		static ClientTargetSection()
		{
			ClientTargetSection._properties.Add(ClientTargetSection._propClientTargets);
		}

		// Token: 0x170017B1 RID: 6065
		// (get) Token: 0x0600533D RID: 21309 RVA: 0x00124735 File Offset: 0x00122935
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ClientTargetSection._properties;
			}
		}

		/// <summary>Gets the collection of <see cref="T:System.Web.Configuration.ClientTarget" /> objects.</summary>
		/// <returns>A <see cref="T:System.Web.Configuration.ClientTargetCollection" /> that contains the <see cref="T:System.Web.Configuration.ClientTarget" /> objects.</returns>
		// Token: 0x170017B2 RID: 6066
		// (get) Token: 0x0600533E RID: 21310 RVA: 0x0012473C File Offset: 0x0012293C
		[ConfigurationProperty("", IsRequired = true, IsDefaultCollection = true)]
		public ClientTargetCollection ClientTargets
		{
			get
			{
				return (ClientTargetCollection)base[ClientTargetSection._propClientTargets];
			}
		}

		// Token: 0x04002BA6 RID: 11174
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002BA7 RID: 11175
		private static readonly ConfigurationProperty _propClientTargets = new ConfigurationProperty(null, typeof(ClientTargetCollection), null, ConfigurationPropertyOptions.IsDefaultCollection | ConfigurationPropertyOptions.IsRequired);
	}
}
