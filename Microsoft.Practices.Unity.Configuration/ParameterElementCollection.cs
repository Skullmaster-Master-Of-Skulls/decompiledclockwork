using System;
using System.Configuration;
using Microsoft.Practices.Unity.Configuration.ConfigurationHelpers;

namespace Microsoft.Practices.Unity.Configuration
{
	/// <summary>
	/// A collection of <see cref="T:Microsoft.Practices.Unity.Configuration.ParameterElement" /> objects.
	/// </summary>
	// Token: 0x02000031 RID: 49
	[ConfigurationCollection(typeof(ParameterElement), AddItemName = "param")]
	public class ParameterElementCollection : DeserializableConfigurationElementCollection<ParameterElement>
	{
		/// <summary>
		/// Gets the element key for a specified configuration element when overridden in a derived class.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Object" /> that acts as the key for the specified <see cref="T:System.Configuration.ConfigurationElement" />.
		/// </returns>
		/// <param name="element">The <see cref="T:System.Configuration.ConfigurationElement" /> to return the key for. </param>
		// Token: 0x0600017B RID: 379 RVA: 0x00005D38 File Offset: 0x00003F38
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((ParameterElement)element).Name;
		}
	}
}
