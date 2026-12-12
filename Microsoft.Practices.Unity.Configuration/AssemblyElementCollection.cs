using System;
using System.Configuration;
using Microsoft.Practices.Unity.Configuration.ConfigurationHelpers;

namespace Microsoft.Practices.Unity.Configuration
{
	/// <summary>
	/// A collection of <see cref="T:Microsoft.Practices.Unity.Configuration.AssemblyElement" />s in configuration.
	/// </summary>
	// Token: 0x0200000B RID: 11
	[ConfigurationCollection(typeof(AssemblyElement))]
	public class AssemblyElementCollection : DeserializableConfigurationElementCollection<AssemblyElement>
	{
		/// <summary>
		/// Gets the element key for a specified configuration element when overridden in a derived class.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Object" /> that acts as the key for the specified <see cref="T:System.Configuration.ConfigurationElement" />.
		/// </returns>
		/// <param name="element">The <see cref="T:System.Configuration.ConfigurationElement" /> to return the key for. </param>
		// Token: 0x06000030 RID: 48 RVA: 0x00002692 File Offset: 0x00000892
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((AssemblyElement)element).Name;
		}
	}
}
