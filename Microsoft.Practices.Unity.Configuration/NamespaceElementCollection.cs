using System;
using System.Configuration;
using Microsoft.Practices.Unity.Configuration.ConfigurationHelpers;

namespace Microsoft.Practices.Unity.Configuration
{
	/// <summary>
	/// A collection of <see cref="T:Microsoft.Practices.Unity.Configuration.NamespaceElement" />s in configuration.
	/// </summary>
	// Token: 0x0200002E RID: 46
	[ConfigurationCollection(typeof(NamespaceElement))]
	public class NamespaceElementCollection : DeserializableConfigurationElementCollection<NamespaceElement>
	{
		/// <summary>
		/// Gets the element key for a specified configuration element when overridden in a derived class.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Object" /> that acts as the key for the specified <see cref="T:System.Configuration.ConfigurationElement" />.
		/// </returns>
		/// <param name="element">The <see cref="T:System.Configuration.ConfigurationElement" /> to return the key for</param>
		// Token: 0x06000162 RID: 354 RVA: 0x00005A54 File Offset: 0x00003C54
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((NamespaceElement)element).Name;
		}
	}
}
