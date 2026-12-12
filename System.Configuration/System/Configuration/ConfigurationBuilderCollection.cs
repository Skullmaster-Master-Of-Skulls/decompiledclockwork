using System;
using System.Configuration.Provider;

namespace System.Configuration
{
	/// <summary>Maintains a collection of <see cref="T:System.Configuration.ConfigurationBuilder" /> objects by name.</summary>
	// Token: 0x0200001F RID: 31
	public class ConfigurationBuilderCollection : ProviderCollection
	{
		/// <summary>Adds a <see cref="T:System.Configuration.ConfigurationBuilder" /> object to the <see cref="T:System.Configuration.ConfigurationBuilderCollection" /> object.</summary>
		/// <param name="builder">The <see cref="T:System.Configuration.ConfigurationBuilder" /> object to add to the collection.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="builder" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The configuration provider in <paramref name="builder" /> must implement the class <see cref="T:System.Configuration.ConfigurationBuilder" />.</exception>
		// Token: 0x06000132 RID: 306 RVA: 0x00009490 File Offset: 0x00007690
		public override void Add(ProviderBase builder)
		{
			if (builder == null)
			{
				throw new ArgumentNullException("builder");
			}
			if (!(builder is ConfigurationBuilder))
			{
				throw new ArgumentException(SR.GetString("Config_provider_must_implement_type", new object[] { typeof(ConfigurationBuilder).ToString() }), "builder");
			}
			base.Add(builder);
		}

		/// <summary>Gets the <see cref="T:System.Configuration.ConfigurationBuilder" /> object from the <see cref="T:System.Configuration.ConfigurationBuilderCollection" /> that is configured with the provided name.</summary>
		/// <param name="name">A configuration builder name.</param>
		/// <returns>The <see cref="T:System.Configuration.ConfigurationBuilder" /> object that is configured with the provided <paramref name="name" />.</returns>
		// Token: 0x17000053 RID: 83
		public ConfigurationBuilder this[string name]
		{
			get
			{
				return (ConfigurationBuilder)base[name];
			}
		}
	}
}
