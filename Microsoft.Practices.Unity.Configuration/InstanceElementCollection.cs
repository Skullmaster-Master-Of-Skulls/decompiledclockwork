using System;
using System.Configuration;
using Microsoft.Practices.Unity.Configuration.ConfigurationHelpers;

namespace Microsoft.Practices.Unity.Configuration
{
	/// <summary>
	/// A collection of <see cref="T:Microsoft.Practices.Unity.Configuration.InstanceElement" />s.
	/// </summary>
	// Token: 0x02000029 RID: 41
	[ConfigurationCollection(typeof(InstanceElement))]
	public class InstanceElementCollection : DeserializableConfigurationElementCollection<InstanceElement>
	{
		/// <summary>
		/// Gets the element key for a specified configuration element when overridden in a derived class.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Object" /> that acts as the key for the specified <see cref="T:System.Configuration.ConfigurationElement" />.
		/// </returns>
		/// <param name="element">The <see cref="T:System.Configuration.ConfigurationElement" /> to return the key for. </param>
		// Token: 0x06000143 RID: 323 RVA: 0x00005605 File Offset: 0x00003805
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((InstanceElement)element).Key;
		}
	}
}
