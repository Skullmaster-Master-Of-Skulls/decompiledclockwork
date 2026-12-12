using System;
using System.Collections.Generic;
using System.Configuration;
using System.Xml;
using Microsoft.Practices.Unity.Configuration.ConfigurationHelpers;
using Microsoft.Practices.Unity.Configuration.Properties;

namespace Microsoft.Practices.Unity.Configuration
{
	/// <summary>
	/// A polymorphic collection of <see cref="T:Microsoft.Practices.Unity.Configuration.InjectionMemberElement" />s.
	/// </summary>
	// Token: 0x02000027 RID: 39
	[ConfigurationCollection(typeof(InjectionMemberElement))]
	public class InjectionMemberElementCollection : DeserializableConfigurationElementCollectionBase<InjectionMemberElement>
	{
		/// <summary>
		/// Indexer that lets you access elements by their key.
		/// </summary>
		/// <param name="key">Key to retrieve element with.</param>
		/// <returns>The element.</returns>
		// Token: 0x1700002C RID: 44
		public InjectionMemberElement this[string key]
		{
			get
			{
				return (InjectionMemberElement)base.BaseGet(key);
			}
		}

		/// <summary>
		/// Causes the configuration system to throw an exception.
		/// </summary>
		/// <returns>
		/// true if the unrecognized element was deserialized successfully; otherwise, false. The default is false.
		/// </returns>
		/// <param name="elementName">The name of the unrecognized element.</param>
		/// <param name="reader">An input stream that reads XML from the configuration file. </param>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The element specified in <paramref name="elementName" /> is the &lt;clear&gt; element.
		/// </exception><exception cref="T:System.ArgumentException"><paramref name="elementName" /> starts with the reserved prefix "config" or "lock".
		/// </exception>
		// Token: 0x0600012D RID: 301 RVA: 0x00005375 File Offset: 0x00003575
		protected override bool OnDeserializeUnrecognizedElement(string elementName, XmlReader reader)
		{
			return this.DeserializeRegisteredElement(elementName, reader) || base.OnDeserializeUnrecognizedElement(elementName, reader);
		}

		/// <summary>
		/// When overridden in a derived class, creates a new <see cref="T:System.Configuration.ConfigurationElement" />.
		/// </summary>
		/// <returns>
		/// A new <see cref="T:System.Configuration.ConfigurationElement" />.
		/// </returns>
		// Token: 0x0600012E RID: 302 RVA: 0x0000538B File Offset: 0x0000358B
		protected override ConfigurationElement CreateNewElement()
		{
			throw new InvalidOperationException(Resources.CannotCreateInjectionMemberElement);
		}

		/// <summary>
		/// Gets the element key for a specified configuration element when overridden in a derived class.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Object" /> that acts as the key for the specified <see cref="T:System.Configuration.ConfigurationElement" />.
		/// </returns>
		/// <param name="element">The <see cref="T:System.Configuration.ConfigurationElement" /> to return the key for. </param>
		// Token: 0x0600012F RID: 303 RVA: 0x00005397 File Offset: 0x00003597
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((InjectionMemberElement)element).Key;
		}

		// Token: 0x06000130 RID: 304 RVA: 0x000053A4 File Offset: 0x000035A4
		private Type GetKnownElementType(string elementName)
		{
			return this.elementTypeMap.GetOrNull(elementName);
		}

		// Token: 0x06000131 RID: 305 RVA: 0x000053B2 File Offset: 0x000035B2
		private static Type GetExtensionElementType(string elementName)
		{
			return ExtensionElementMap.GetInjectionMemberElementType(elementName);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x000053BC File Offset: 0x000035BC
		private bool DeserializeRegisteredElement(string elementName, XmlReader reader)
		{
			Type type = this.GetKnownElementType(elementName) ?? InjectionMemberElementCollection.GetExtensionElementType(elementName);
			if (type == null)
			{
				return false;
			}
			this.ReadElementByType<InjectionMemberElement>(reader, type, this);
			return true;
		}

		// Token: 0x04000046 RID: 70
		private readonly Dictionary<string, Type> elementTypeMap = new Dictionary<string, Type>
		{
			{
				"constructor",
				typeof(ConstructorElement)
			},
			{
				"property",
				typeof(PropertyElement)
			},
			{
				"method",
				typeof(MethodElement)
			}
		};
	}
}
