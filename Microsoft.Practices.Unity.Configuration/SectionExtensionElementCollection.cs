using System;
using System.Configuration;
using Microsoft.Practices.Unity.Configuration.ConfigurationHelpers;

namespace Microsoft.Practices.Unity.Configuration
{
	/// <summary>
	/// A collection of <see cref="T:Microsoft.Practices.Unity.Configuration.SectionExtensionElement" />s.
	/// </summary>
	// Token: 0x0200003B RID: 59
	[ConfigurationCollection(typeof(SectionExtensionElement))]
	public class SectionExtensionElementCollection : DeserializableConfigurationElementCollection<SectionExtensionElement>
	{
		/// <summary>
		/// Gets the element key for a specified configuration element when overridden in a derived class.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Object" /> that acts as the key for the specified <see cref="T:System.Configuration.ConfigurationElement" />.
		/// </returns>
		/// <param name="element">The <see cref="T:System.Configuration.ConfigurationElement" /> to return the key for. </param>
		// Token: 0x060001DA RID: 474 RVA: 0x000066B4 File Offset: 0x000048B4
		protected override object GetElementKey(ConfigurationElement element)
		{
			SectionExtensionElement sectionExtensionElement = (SectionExtensionElement)element;
			string text = sectionExtensionElement.Prefix;
			if (!string.IsNullOrEmpty(text))
			{
				text += ".";
			}
			return text + sectionExtensionElement.TypeName;
		}
	}
}
