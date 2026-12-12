using System;
using System.Configuration;

namespace System.Xml.Serialization.Configuration
{
	/// <summary>Handles the XML elements used to configure the operation of the <see cref="T:System.Xml.Serialization.XmlSchemaImporter" />. This class cannot be inherited.</summary>
	// Token: 0x020001CF RID: 463
	[ConfigurationCollection(typeof(SchemaImporterExtensionElement))]
	public sealed class SchemaImporterExtensionElementCollection : ConfigurationElementCollection
	{
		/// <summary>Gets or sets the object that represents the XML element at the specified index.</summary>
		/// <param name="index">The zero-based index of the XML element to get or set.</param>
		/// <returns>The <see cref="T:System.Xml.Serialization.Configuration.SchemaImporterExtensionElement" /> at the specified index.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index" /> is less than zero.-or- 
		///         <paramref name="index" /> is equal to or greater than <see langword="Count" />.</exception>
		// Token: 0x17000676 RID: 1654
		public SchemaImporterExtensionElement this[int index]
		{
			get
			{
				return (SchemaImporterExtensionElement)base.BaseGet(index);
			}
			set
			{
				if (base.BaseGet(index) != null)
				{
					base.BaseRemoveAt(index);
				}
				this.BaseAdd(index, value);
			}
		}

		/// <summary>Gets or sets the item with the specified name.</summary>
		/// <param name="name">The name of the item to get or set.</param>
		/// <returns>The <see cref="T:System.Xml.Serialization.Configuration.SchemaImporterExtensionElement" /> with the specified name.</returns>
		// Token: 0x17000677 RID: 1655
		public SchemaImporterExtensionElement this[string name]
		{
			get
			{
				return (SchemaImporterExtensionElement)base.BaseGet(name);
			}
			set
			{
				if (base.BaseGet(name) != null)
				{
					base.BaseRemove(name);
				}
				this.BaseAdd(value);
			}
		}

		/// <summary>Adds an item to the end of the collection.</summary>
		/// <param name="element">The <see cref="T:System.Xml.Serialization.Configuration.SchemaImporterExtensionElement" /> to add to the collection.</param>
		// Token: 0x06001F5F RID: 8031 RVA: 0x000AA466 File Offset: 0x000A8666
		public void Add(SchemaImporterExtensionElement element)
		{
			this.BaseAdd(element);
		}

		/// <summary>Removes all items from the collection.</summary>
		// Token: 0x06001F60 RID: 8032 RVA: 0x000AA46F File Offset: 0x000A866F
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06001F61 RID: 8033 RVA: 0x000AA477 File Offset: 0x000A8677
		protected override ConfigurationElement CreateNewElement()
		{
			return new SchemaImporterExtensionElement();
		}

		// Token: 0x06001F62 RID: 8034 RVA: 0x000AA47E File Offset: 0x000A867E
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((SchemaImporterExtensionElement)element).Key;
		}

		/// <summary>Returns the zero-based index of the first element in the collection with the specified value.</summary>
		/// <param name="element">The <see cref="T:System.Xml.Serialization.Configuration.SchemaImporterExtensionElement" /> to find.</param>
		/// <returns>The index of the found element.</returns>
		// Token: 0x06001F63 RID: 8035 RVA: 0x000AA48B File Offset: 0x000A868B
		public int IndexOf(SchemaImporterExtensionElement element)
		{
			return base.BaseIndexOf(element);
		}

		/// <summary>Removes the first occurrence of a specific item from the collection.</summary>
		/// <param name="element">The <see cref="T:System.Xml.Serialization.Configuration.SchemaImporterExtensionElement" /> to remove.</param>
		// Token: 0x06001F64 RID: 8036 RVA: 0x000AA494 File Offset: 0x000A8694
		public void Remove(SchemaImporterExtensionElement element)
		{
			base.BaseRemove(element.Key);
		}

		/// <summary>Removes the item with the specified name from the collection.</summary>
		/// <param name="name">The name of the item to remove.</param>
		// Token: 0x06001F65 RID: 8037 RVA: 0x000AA4A2 File Offset: 0x000A86A2
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		/// <summary>Removes the item at the specified index from the collection.</summary>
		/// <param name="index">The index of the object to remove.</param>
		// Token: 0x06001F66 RID: 8038 RVA: 0x000AA4AB File Offset: 0x000A86AB
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}
	}
}
