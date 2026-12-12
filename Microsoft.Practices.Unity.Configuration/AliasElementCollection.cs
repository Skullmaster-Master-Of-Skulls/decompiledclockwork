using System;
using System.Configuration;
using System.Xml;
using Microsoft.Practices.Unity.Configuration.ConfigurationHelpers;

namespace Microsoft.Practices.Unity.Configuration
{
	/// <summary>
	/// A collection of <see cref="T:Microsoft.Practices.Unity.Configuration.AliasElement" />s.
	/// </summary>
	// Token: 0x02000006 RID: 6
	[ConfigurationCollection(typeof(AliasElement))]
	public class AliasElementCollection : DeserializableConfigurationElementCollection<AliasElement>
	{
		/// <summary>
		/// Indexer that allows you to get or set an alias by the alias name.
		/// </summary>
		/// <param name="alias">Alias of element to get or set.</param>
		/// <returns>The type name at that alias.</returns>
		// Token: 0x17000004 RID: 4
		public string this[string alias]
		{
			get
			{
				AliasElement aliasElement = (AliasElement)base.BaseGet(alias);
				if (aliasElement != null)
				{
					return aliasElement.TypeName;
				}
				return null;
			}
			set
			{
				if (base.BaseGet(alias) != null)
				{
					base.BaseRemove(alias);
				}
				base.BaseAdd(new AliasElement
				{
					Alias = alias,
					TypeName = value
				}, true);
			}
		}

		/// <summary>
		/// Causes the configuration system to throw an exception.
		/// </summary>
		/// <returns>
		/// true if the unrecognized element was deserialized successfully; otherwise, false. The default is false.
		/// </returns>
		/// <param name="elementName">The name of the unrecognized element.</param>
		/// <param name="reader">An input stream that reads XML from the configuration file.</param>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The element specified in <paramref name="elementName" /> is the &lt;clear&gt; element.</exception>
		/// <exception cref="T:System.ArgumentException"><paramref name="elementName" /> starts with the reserved prefix "config" or "lock".</exception>
		// Token: 0x0600001A RID: 26 RVA: 0x00002395 File Offset: 0x00000595
		protected override bool OnDeserializeUnrecognizedElement(string elementName, XmlReader reader)
		{
			return AliasElementCollection.UnknownElementHandlerMap.ProcessElement(this, elementName, reader) || base.OnDeserializeUnrecognizedElement(elementName, reader);
		}

		/// <summary>
		/// Gets the element key for a specified configuration element when overridden in a derived class.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Object" /> that acts as the key for the specified <see cref="T:System.Configuration.ConfigurationElement" />.
		/// </returns>
		/// <param name="element">The <see cref="T:System.Configuration.ConfigurationElement" /> to return the key for. </param>
		// Token: 0x0600001B RID: 27 RVA: 0x000023B0 File Offset: 0x000005B0
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((AliasElement)element).Alias;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000023C8 File Offset: 0x000005C8
		// Note: this type is marked as 'beforefieldinit'.
		static AliasElementCollection()
		{
			UnknownElementHandlerMap<AliasElementCollection> unknownElementHandlerMap = new UnknownElementHandlerMap<AliasElementCollection>();
			unknownElementHandlerMap.Add("typeAlias", delegate(AliasElementCollection aec, XmlReader xr)
			{
				aec.ReadUnwrappedElement<AliasElement>(xr, aec);
			});
			AliasElementCollection.UnknownElementHandlerMap = unknownElementHandlerMap;
		}

		// Token: 0x04000003 RID: 3
		private static readonly UnknownElementHandlerMap<AliasElementCollection> UnknownElementHandlerMap;
	}
}
