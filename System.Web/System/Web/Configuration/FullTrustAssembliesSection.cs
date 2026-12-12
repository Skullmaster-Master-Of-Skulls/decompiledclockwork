using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Configures a set of full-trust assemblies. This class cannot be inherited.</summary>
	// Token: 0x020006E2 RID: 1762
	public sealed class FullTrustAssembliesSection : ConfigurationSection
	{
		// Token: 0x060054BD RID: 21693 RVA: 0x0012845E File Offset: 0x0012665E
		static FullTrustAssembliesSection()
		{
			FullTrustAssembliesSection._properties.Add(FullTrustAssembliesSection._propFullTrustAssemblies);
		}

		// Token: 0x1700182E RID: 6190
		// (get) Token: 0x060054BF RID: 21695 RVA: 0x00128490 File Offset: 0x00126690
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return FullTrustAssembliesSection._properties;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.FullTrustAssemblyCollection" /> collection of the fully trusted assemblies.</summary>
		/// <returns>A collection of fully trusted assemblies.</returns>
		// Token: 0x1700182F RID: 6191
		// (get) Token: 0x060054C0 RID: 21696 RVA: 0x00128497 File Offset: 0x00126697
		[ConfigurationProperty("", IsDefaultCollection = true)]
		public FullTrustAssemblyCollection FullTrustAssemblies
		{
			get
			{
				return this.GetFullTrustAssembliesCollection();
			}
		}

		// Token: 0x060054C1 RID: 21697 RVA: 0x0012849F File Offset: 0x0012669F
		private FullTrustAssemblyCollection GetFullTrustAssembliesCollection()
		{
			return (FullTrustAssemblyCollection)base[FullTrustAssembliesSection._propFullTrustAssemblies];
		}

		// Token: 0x04002C78 RID: 11384
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002C79 RID: 11385
		private static readonly ConfigurationProperty _propFullTrustAssemblies = new ConfigurationProperty(null, typeof(FullTrustAssemblyCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);
	}
}
