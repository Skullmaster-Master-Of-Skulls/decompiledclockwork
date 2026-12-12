using System;
using System.Configuration;
using Microsoft.Practices.Unity.Configuration.ConfigurationHelpers;
using Microsoft.Practices.Unity.Configuration.Properties;

namespace Microsoft.Practices.Unity.Configuration
{
	/// <summary>
	/// A collection of <see cref="T:Microsoft.Practices.Unity.Configuration.ExtensionConfigurationElement" />s.
	/// </summary>
	// Token: 0x02000024 RID: 36
	[ConfigurationCollection(typeof(ExtensionConfigurationElement))]
	public class ExtensionConfigurationElementCollection : DeserializableConfigurationElementCollectionBase<ExtensionConfigurationElement>
	{
		/// <summary>
		/// When overridden in a derived class, creates a new <see cref="T:System.Configuration.ConfigurationElement" />.
		/// </summary>
		/// <returns>
		/// A new <see cref="T:System.Configuration.ConfigurationElement" />.
		/// </returns>
		// Token: 0x06000114 RID: 276 RVA: 0x000050DF File Offset: 0x000032DF
		protected override ConfigurationElement CreateNewElement()
		{
			throw new InvalidOperationException(Resources.CannotCreateExtensionConfigurationElement);
		}

		/// <summary>
		/// Gets the element key for a specified configuration element when overridden in a derived class.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Object" /> that acts as the key for the specified <see cref="T:System.Configuration.ConfigurationElement" />.
		/// </returns>
		/// <param name="element">The <see cref="T:System.Configuration.ConfigurationElement" /> to return the key for. </param>
		// Token: 0x06000115 RID: 277 RVA: 0x000050EB File Offset: 0x000032EB
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((ExtensionConfigurationElement)element).Key;
		}
	}
}
