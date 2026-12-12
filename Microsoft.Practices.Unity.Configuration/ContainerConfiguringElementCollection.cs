using System;
using System.Configuration;
using Microsoft.Practices.Unity.Configuration.ConfigurationHelpers;
using Microsoft.Practices.Unity.Configuration.Properties;

namespace Microsoft.Practices.Unity.Configuration
{
	/// <summary>
	/// A collection of <see cref="T:Microsoft.Practices.Unity.Configuration.ContainerConfiguringElement" />s as
	/// loaded from configuration.
	/// </summary>
	// Token: 0x0200001D RID: 29
	[ConfigurationCollection(typeof(ContainerConfiguringElement))]
	public class ContainerConfiguringElementCollection : DeserializableConfigurationElementCollectionBase<ContainerConfiguringElement>
	{
		/// <summary>
		/// When overridden in a derived class, creates a new <see cref="T:System.Configuration.ConfigurationElement" />.
		/// </summary>
		/// <returns>
		/// A new <see cref="T:System.Configuration.ConfigurationElement" />.
		/// </returns>
		// Token: 0x060000E5 RID: 229 RVA: 0x00004B48 File Offset: 0x00002D48
		protected override ConfigurationElement CreateNewElement()
		{
			throw new InvalidOperationException(Resources.CannotCreateContainerConfiguringElement);
		}

		/// <summary>
		/// Gets the element key for a specified configuration element when overridden in a derived class.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Object" /> that acts as the key for the specified <see cref="T:System.Configuration.ConfigurationElement" />.
		/// </returns>
		/// <param name="element">The <see cref="T:System.Configuration.ConfigurationElement" /> to return the key for. </param>
		// Token: 0x060000E6 RID: 230 RVA: 0x00004B54 File Offset: 0x00002D54
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((ContainerConfiguringElement)element).Key;
		}
	}
}
