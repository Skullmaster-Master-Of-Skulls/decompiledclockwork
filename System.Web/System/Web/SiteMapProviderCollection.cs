using System;
using System.Configuration.Provider;

namespace System.Web
{
	/// <summary>Used by the <see cref="T:System.Web.SiteMap" /> class to track the set of <see cref="T:System.Web.SiteMapProvider" /> objects that are available to the <see cref="T:System.Web.SiteMap" /> during site map initialization. This class cannot be inherited. </summary>
	// Token: 0x020000F3 RID: 243
	public sealed class SiteMapProviderCollection : ProviderCollection
	{
		/// <summary>Adds a <see cref="T:System.Web.SiteMapProvider" /> to the provider collection using the <see cref="P:System.Configuration.Provider.ProviderBase.Name" /> property as the key.</summary>
		/// <param name="provider">The <see cref="T:System.Web.SiteMapProvider" /> to add. </param>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="P:System.Configuration.Provider.ProviderBase.Name" /> of the <see cref="T:System.Web.SiteMapProvider" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="provider" /> is not an instance of the <see cref="T:System.Web.SiteMapProvider" /> class.- or -A <see cref="T:System.Web.SiteMapProvider" /> with the same name already exists in the <see cref="T:System.Web.SiteMapProviderCollection" />. </exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Web.SiteMapProviderCollection" /> is read-only.</exception>
		// Token: 0x06000E87 RID: 3719 RVA: 0x0002982C File Offset: 0x00027A2C
		public override void Add(ProviderBase provider)
		{
			if (provider == null)
			{
				throw new ArgumentNullException("provider");
			}
			if (!(provider is SiteMapProvider))
			{
				throw new ArgumentException(SR.GetString("Provider_must_implement_the_interface", new object[]
				{
					provider.GetType().Name,
					typeof(SiteMapProvider).Name
				}), "provider");
			}
			this.Add((SiteMapProvider)provider);
		}

		/// <summary>Adds a <see cref="T:System.Web.SiteMapProvider" /> object to the provider collection using the <see cref="P:System.Configuration.Provider.ProviderBase.Name" /> property as the key.</summary>
		/// <param name="provider">The <see cref="T:System.Web.SiteMapProvider" /> to add.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="provider" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Web.SiteMapProviderCollection" /> is read-only.</exception>
		/// <exception cref="T:System.ArgumentException">A <see cref="T:System.Web.SiteMapProvider" /> with the same name already exists in the <see cref="T:System.Web.SiteMapProviderCollection" />.</exception>
		// Token: 0x06000E88 RID: 3720 RVA: 0x00029896 File Offset: 0x00027A96
		public void Add(SiteMapProvider provider)
		{
			if (provider == null)
			{
				throw new ArgumentNullException("provider");
			}
			base.Add(provider);
		}

		/// <summary>Adds an array of <see cref="T:System.Web.SiteMapProvider" /> objects into the provider collection using the <see cref="P:System.Configuration.Provider.ProviderBase.Name" /> properties as keys.</summary>
		/// <param name="providerArray">The array of <see cref="T:System.Web.SiteMapProvider" /> objects to add.</param>
		/// <exception cref="T:System.ArgumentException">A <see cref="T:System.Web.SiteMapProvider" /> with the same name already exists in the <see cref="T:System.Web.SiteMapProviderCollection" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="providerArray" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Web.SiteMapProviderCollection" /> is read-only.</exception>
		// Token: 0x06000E89 RID: 3721 RVA: 0x000298B0 File Offset: 0x00027AB0
		public void AddArray(SiteMapProvider[] providerArray)
		{
			if (providerArray == null)
			{
				throw new ArgumentNullException("providerArray");
			}
			foreach (SiteMapProvider siteMapProvider in providerArray)
			{
				if (this[siteMapProvider.Name] != null)
				{
					throw new ArgumentException(SR.GetString("SiteMapProvider_Multiple_Providers_With_Identical_Name", new object[] { siteMapProvider.Name }));
				}
				this.Add(siteMapProvider);
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.SiteMapProvider" /> object with a specific name from the provider collection.</summary>
		/// <param name="name">The name of the <see cref="T:System.Web.SiteMapProvider" /> to find. </param>
		/// <returns>A <see cref="T:System.Web.SiteMapProvider" /> that represents a <see cref="T:System.Web.SiteMapProviderCollection" /> element.</returns>
		// Token: 0x17000506 RID: 1286
		public SiteMapProvider this[string name]
		{
			get
			{
				return (SiteMapProvider)base[name];
			}
		}
	}
}
