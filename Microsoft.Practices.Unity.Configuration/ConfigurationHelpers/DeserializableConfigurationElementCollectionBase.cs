using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics.CodeAnalysis;
using System.Xml;

namespace Microsoft.Practices.Unity.Configuration.ConfigurationHelpers
{
	/// <summary>
	/// A base helper class for implementing configuration collections.
	/// </summary>
	/// <typeparam name="TElement">Type of configuration element contained in 
	/// the collection.</typeparam>
	// Token: 0x02000004 RID: 4
	[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "This is a base class, name is reasonable")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Deserializable", Justification = "It is spelled correctly")]
	public abstract class DeserializableConfigurationElementCollectionBase<TElement> : ConfigurationElementCollection, IEnumerable<TElement>, IEnumerable where TElement : DeserializableConfigurationElement
	{
		/// <summary>
		/// Indexer to retrieve items in the collection by index.
		/// </summary>
		/// <param name="index">Index of the item to get or set.</param>
		/// <returns>The item at the given index.</returns>
		// Token: 0x17000003 RID: 3
		public TElement this[int index]
		{
			get
			{
				return this.GetElement(index);
			}
			set
			{
				if (this.GetElement(index) != null)
				{
					base.BaseRemoveAt(index);
				}
				this.BaseAdd(index, value);
			}
		}

		/// <summary>
		/// Plug point to get objects out of the collection.
		/// </summary>
		/// <param name="index">Index in the collection to retrieve the item from.</param>
		/// <returns>Item at that index or null if not present.</returns>
		// Token: 0x0600000D RID: 13 RVA: 0x000021AE File Offset: 0x000003AE
		protected virtual TElement GetElement(int index)
		{
			return (TElement)((object)base.BaseGet(index));
		}

		/// <summary>
		/// Plug point to get objects out of the collection.
		/// </summary>
		/// <param name="key">Key to look up the object by.</param>
		/// <returns>Item with that key or null if not present.</returns>
		// Token: 0x0600000E RID: 14 RVA: 0x000021BC File Offset: 0x000003BC
		protected virtual TElement GetElement(object key)
		{
			return (TElement)((object)base.BaseGet(key));
		}

		/// <summary>
		/// Load this element from the given <see cref="T:System.Xml.XmlReader" />.
		/// </summary>
		/// <param name="reader">Contains the XML to initialize from.</param>
		// Token: 0x0600000F RID: 15 RVA: 0x000021CA File Offset: 0x000003CA
		public virtual void Deserialize(XmlReader reader)
		{
			this.DeserializeElement(reader, false);
		}

		/// <summary>
		/// Returns an enumerator that iterates through the collection.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.Collections.Generic.IEnumerator`1" /> that can be used to iterate through the collection.
		/// </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000010 RID: 16 RVA: 0x00002280 File Offset: 0x00000480
		public new IEnumerator<TElement> GetEnumerator()
		{
			for (int index = 0; index < base.Count; index++)
			{
				yield return this[index];
			}
			yield break;
		}

		/// <summary>
		/// Add a new element to the collection.
		/// </summary>
		/// <param name="element">Element to add.</param>
		// Token: 0x06000011 RID: 17 RVA: 0x0000229C File Offset: 0x0000049C
		public void Add(TElement element)
		{
			this.BaseAdd(element);
		}

		/// <summary>
		/// Remove an element from the collection at the given index.
		/// </summary>
		/// <param name="index">The index of the item to remove.</param>
		// Token: 0x06000012 RID: 18 RVA: 0x000022AA File Offset: 0x000004AA
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		/// <summary>
		/// Remove all the items in the collection.
		/// </summary>
		// Token: 0x06000013 RID: 19 RVA: 0x000022B3 File Offset: 0x000004B3
		public void Clear()
		{
			base.BaseClear();
		}

		/// <summary>
		/// Write out the contents of this collection to the given
		/// <paramref name="writer" /> without a containing element
		/// corresponding directly to this container element. Each
		/// child element will have a tag name given by
		/// <paramref name="elementName" />.
		/// </summary>
		/// <param name="writer"><see cref="T:System.Xml.XmlWriter" /> to output XML to.</param>
		/// <param name="elementName">Name of tag to generate.</param>
		// Token: 0x06000014 RID: 20 RVA: 0x000022BC File Offset: 0x000004BC
		public void SerializeElementContents(XmlWriter writer, string elementName)
		{
			foreach (TElement telement in this)
			{
				writer.WriteElement(elementName, new Action<XmlWriter>(telement.SerializeContent));
			}
		}
	}
}
