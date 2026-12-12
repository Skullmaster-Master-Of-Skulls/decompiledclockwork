using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents an ordered collection of property definitions qualified with a sort direction.
	/// </summary>
	// Token: 0x020002FE RID: 766
	public sealed class OrderByCollection : IEnumerable<KeyValuePair<PropertyDefinitionBase, SortDirection>>, IEnumerable, IJsonSerializable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.OrderByCollection" /> class.
		/// </summary>
		// Token: 0x06001B29 RID: 6953 RVA: 0x00048AB2 File Offset: 0x00047AB2
		internal OrderByCollection()
		{
			this.propDefSortOrderPairList = new List<KeyValuePair<PropertyDefinitionBase, SortDirection>>();
		}

		/// <summary>
		/// Adds the specified property definition / sort direction pair to the collection.
		/// </summary>
		/// <param name="propertyDefinition">The property definition.</param>
		/// <param name="sortDirection">The sort direction.</param>
		// Token: 0x06001B2A RID: 6954 RVA: 0x00048AC5 File Offset: 0x00047AC5
		public void Add(PropertyDefinitionBase propertyDefinition, SortDirection sortDirection)
		{
			if (this.Contains(propertyDefinition))
			{
				throw new ServiceLocalException(string.Format(Strings.PropertyAlreadyExistsInOrderByCollection, propertyDefinition.GetPrintableName()));
			}
			this.propDefSortOrderPairList.Add(new KeyValuePair<PropertyDefinitionBase, SortDirection>(propertyDefinition, sortDirection));
		}

		/// <summary>
		/// Removes all elements from the collection.
		/// </summary>
		// Token: 0x06001B2B RID: 6955 RVA: 0x00048AFD File Offset: 0x00047AFD
		public void Clear()
		{
			this.propDefSortOrderPairList.Clear();
		}

		/// <summary>
		/// Determines whether the collection contains the specified property definition.
		/// </summary>
		/// <param name="propertyDefinition">The property definition.</param>
		/// <returns>True if the collection contains the specified property definition; otherwise, false.</returns>
		// Token: 0x06001B2C RID: 6956 RVA: 0x00048B28 File Offset: 0x00047B28
		internal bool Contains(PropertyDefinitionBase propertyDefinition)
		{
			return this.propDefSortOrderPairList.Exists((KeyValuePair<PropertyDefinitionBase, SortDirection> pair) => pair.Key.Equals(propertyDefinition));
		}

		/// <summary>
		/// Gets the number of elements contained in the collection.
		/// </summary>
		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x06001B2D RID: 6957 RVA: 0x00048B59 File Offset: 0x00047B59
		public int Count
		{
			get
			{
				return this.propDefSortOrderPairList.Count;
			}
		}

		/// <summary>
		/// Removes the specified property definition from the collection.
		/// </summary>
		/// <param name="propertyDefinition">The property definition.</param>
		/// <returns>True if the property definition is successfully removed; otherwise, false</returns>
		// Token: 0x06001B2E RID: 6958 RVA: 0x00048B84 File Offset: 0x00047B84
		public bool Remove(PropertyDefinitionBase propertyDefinition)
		{
			int num = this.propDefSortOrderPairList.RemoveAll((KeyValuePair<PropertyDefinitionBase, SortDirection> pair) => pair.Key.Equals(propertyDefinition));
			return num > 0;
		}

		/// <summary>
		/// Removes the element at the specified index from the collection.
		/// </summary>
		/// <param name="index">The index.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		/// Index is less than 0 or index is equal to or greater than Count.
		/// </exception>
		// Token: 0x06001B2F RID: 6959 RVA: 0x00048BBA File Offset: 0x00047BBA
		public void RemoveAt(int index)
		{
			this.propDefSortOrderPairList.RemoveAt(index);
		}

		/// <summary>
		/// Tries to get the value for a property definition in the collection.
		/// </summary>
		/// <param name="propertyDefinition">The property definition.</param>
		/// <param name="sortDirection">The sort direction.</param>
		/// <returns>True if collection contains property definition, otherwise false.</returns>
		// Token: 0x06001B30 RID: 6960 RVA: 0x00048BC8 File Offset: 0x00047BC8
		public bool TryGetValue(PropertyDefinitionBase propertyDefinition, out SortDirection sortDirection)
		{
			foreach (KeyValuePair<PropertyDefinitionBase, SortDirection> keyValuePair in this.propDefSortOrderPairList)
			{
				if (keyValuePair.Value.Equals(propertyDefinition))
				{
					sortDirection = keyValuePair.Value;
					return true;
				}
			}
			sortDirection = SortDirection.Ascending;
			return false;
		}

		/// <summary>
		/// Writes to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		/// <param name="xmlElementName">Name of the XML element.</param>
		// Token: 0x06001B31 RID: 6961 RVA: 0x00048C3C File Offset: 0x00047C3C
		internal void WriteToXml(EwsServiceXmlWriter writer, string xmlElementName)
		{
			if (this.Count > 0)
			{
				writer.WriteStartElement(XmlNamespace.Messages, xmlElementName);
				foreach (KeyValuePair<PropertyDefinitionBase, SortDirection> keyValuePair in this)
				{
					writer.WriteStartElement(XmlNamespace.Types, "FieldOrder");
					writer.WriteAttributeValue("Order", keyValuePair.Value);
					keyValuePair.Key.WriteToXml(writer);
					writer.WriteEndElement();
				}
				writer.WriteEndElement();
			}
		}

		/// <summary>
		/// Creates a JSON representation of this object.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <returns>
		/// A Json value (either a JsonObject, an array of Json values, or a Json primitive)
		/// </returns>
		// Token: 0x06001B32 RID: 6962 RVA: 0x00048CCC File Offset: 0x00047CCC
		object IJsonSerializable.ToJson(ExchangeService service)
		{
			if (this.Count > 0)
			{
				List<object> list = new List<object>();
				foreach (KeyValuePair<PropertyDefinitionBase, SortDirection> keyValuePair in this)
				{
					list.Add(new JsonObject
					{
						{ "Order", keyValuePair.Value },
						{
							"Path",
							((IJsonSerializable)keyValuePair.Key).ToJson(service)
						}
					});
				}
				return list.ToArray();
			}
			return null;
		}

		/// <summary>
		/// Gets the element at the specified index from the collection.
		/// </summary>
		/// <param name="index">Index.</param>
		// Token: 0x1700067C RID: 1660
		public KeyValuePair<PropertyDefinitionBase, SortDirection> this[int index]
		{
			get
			{
				return this.propDefSortOrderPairList[index];
			}
		}

		/// <summary>
		/// Returns an enumerator that iterates through the collection.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.Collections.Generic.IEnumerator`1" /> that can be used to iterate through the collection.
		/// </returns>
		// Token: 0x06001B34 RID: 6964 RVA: 0x00048D6E File Offset: 0x00047D6E
		public IEnumerator<KeyValuePair<PropertyDefinitionBase, SortDirection>> GetEnumerator()
		{
			return this.propDefSortOrderPairList.GetEnumerator();
		}

		/// <summary>
		/// Returns an enumerator that iterates through a collection.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Collections.IEnumerator" /> object that can be used to iterate through the collection.
		/// </returns>
		// Token: 0x06001B35 RID: 6965 RVA: 0x00048D80 File Offset: 0x00047D80
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.propDefSortOrderPairList.GetEnumerator();
		}

		// Token: 0x04001442 RID: 5186
		private List<KeyValuePair<PropertyDefinitionBase, SortDirection>> propDefSortOrderPairList;
	}
}
