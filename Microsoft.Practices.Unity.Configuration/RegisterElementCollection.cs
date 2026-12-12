using System;
using System.Configuration;
using System.Xml;
using Microsoft.Practices.Unity.Configuration.ConfigurationHelpers;

namespace Microsoft.Practices.Unity.Configuration
{
	/// <summary>
	/// A collection of <see cref="T:Microsoft.Practices.Unity.Configuration.RegisterElement" />s.
	/// </summary>
	// Token: 0x02000037 RID: 55
	[ConfigurationCollection(typeof(RegisterElement), AddItemName = "register")]
	public class RegisterElementCollection : DeserializableConfigurationElementCollection<RegisterElement>
	{
		/// <summary>
		/// Causes the configuration system to throw an exception.
		/// </summary>
		/// <returns>
		/// true if the unrecognized element was deserialized successfully; otherwise, false. The default is false.
		/// </returns>
		/// <param name="elementName">The name of the unrecognized element. </param>
		/// <param name="reader">An input stream that reads XML from the configuration file. </param>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The element specified in <paramref name="elementName" /> is the &lt;clear&gt; element.</exception>
		/// <exception cref="T:System.ArgumentException"><paramref name="elementName" /> starts with the reserved prefix "config" or "lock".</exception>
		// Token: 0x060001C4 RID: 452 RVA: 0x00006484 File Offset: 0x00004684
		protected override bool OnDeserializeUnrecognizedElement(string elementName, XmlReader reader)
		{
			return RegisterElementCollection.UnknownElementHandlerMap.ProcessElement(this, elementName, reader) || base.OnDeserializeUnrecognizedElement(elementName, reader);
		}

		/// <summary>
		/// Gets the element key for a specified configuration element when overridden in a derived class.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Object" /> that acts as the key for the specified <see cref="T:System.Configuration.ConfigurationElement" />.
		/// </returns>
		/// <param name="element">The <see cref="T:System.Configuration.ConfigurationElement" /> to return the key for. </param>
		// Token: 0x060001C5 RID: 453 RVA: 0x000064A0 File Offset: 0x000046A0
		protected override object GetElementKey(ConfigurationElement element)
		{
			RegisterElement registerElement = (RegisterElement)element;
			return registerElement.TypeName + ":" + registerElement.Name;
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x000064D8 File Offset: 0x000046D8
		// Note: this type is marked as 'beforefieldinit'.
		static RegisterElementCollection()
		{
			UnknownElementHandlerMap<RegisterElementCollection> unknownElementHandlerMap = new UnknownElementHandlerMap<RegisterElementCollection>();
			unknownElementHandlerMap.Add("type", delegate(RegisterElementCollection rec, XmlReader xr)
			{
				rec.ReadUnwrappedElement<RegisterElement>(xr, rec);
			});
			RegisterElementCollection.UnknownElementHandlerMap = unknownElementHandlerMap;
		}

		// Token: 0x04000065 RID: 101
		private static readonly UnknownElementHandlerMap<RegisterElementCollection> UnknownElementHandlerMap;
	}
}
