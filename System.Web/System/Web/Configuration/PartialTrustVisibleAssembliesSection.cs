using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Configures a set of partial-trust assemblies. This class cannot be inherited.</summary>
	// Token: 0x02000724 RID: 1828
	public sealed class PartialTrustVisibleAssembliesSection : ConfigurationSection
	{
		// Token: 0x0600582A RID: 22570 RVA: 0x00134949 File Offset: 0x00132B49
		static PartialTrustVisibleAssembliesSection()
		{
			PartialTrustVisibleAssembliesSection._properties.Add(PartialTrustVisibleAssembliesSection._propPartialTrustVisibleAssemblies);
		}

		// Token: 0x17001981 RID: 6529
		// (get) Token: 0x0600582C RID: 22572 RVA: 0x0013497B File Offset: 0x00132B7B
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return PartialTrustVisibleAssembliesSection._properties;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.PartialTrustVisibleAssembliesSection" /> collection of APTCA-marked assemblies to use in partial-trust ASP.NET applications.</summary>
		/// <returns>A collection of the APTCA-marked assemblies to use in partial-trust ASP.NET applications.</returns>
		// Token: 0x17001982 RID: 6530
		// (get) Token: 0x0600582D RID: 22573 RVA: 0x00134982 File Offset: 0x00132B82
		[ConfigurationProperty("", IsDefaultCollection = true)]
		public PartialTrustVisibleAssemblyCollection PartialTrustVisibleAssemblies
		{
			get
			{
				return this.GetPartialTrustVisibleAssembliesCollection();
			}
		}

		// Token: 0x0600582E RID: 22574 RVA: 0x0013498A File Offset: 0x00132B8A
		private PartialTrustVisibleAssemblyCollection GetPartialTrustVisibleAssembliesCollection()
		{
			return (PartialTrustVisibleAssemblyCollection)base[PartialTrustVisibleAssembliesSection._propPartialTrustVisibleAssemblies];
		}

		// Token: 0x04002EE0 RID: 12000
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002EE1 RID: 12001
		private static readonly ConfigurationProperty _propPartialTrustVisibleAssemblies = new ConfigurationProperty(null, typeof(PartialTrustVisibleAssemblyCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);
	}
}
