using System;
using System.Configuration;
using Microsoft.Practices.Unity.Configuration.ConfigurationHelpers;

namespace Microsoft.Practices.Unity.Configuration
{
	/// <summary>
	/// A collection of <see cref="T:Microsoft.Practices.Unity.Configuration.ContainerExtensionElement" />s.
	/// </summary>
	// Token: 0x02000020 RID: 32
	[ConfigurationCollection(typeof(ContainerExtensionElement))]
	public class ContainerExtensionElementCollection : DeserializableConfigurationElementCollection<ContainerExtensionElement>
	{
		/// <summary>
		/// Gets the element key for a specified configuration element when overridden in a derived class.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Object" /> that acts as the key for the specified <see cref="T:System.Configuration.ConfigurationElement" />.
		/// </returns>
		/// <param name="element">The <see cref="T:System.Configuration.ConfigurationElement" /> to return the key for. </param>
		// Token: 0x06000101 RID: 257 RVA: 0x00004EDE File Offset: 0x000030DE
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((ContainerExtensionElement)element).TypeName;
		}
	}
}
