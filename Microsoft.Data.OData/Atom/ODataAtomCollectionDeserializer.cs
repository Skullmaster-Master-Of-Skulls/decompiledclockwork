using System;
using System.Xml;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// OData ATOM deserializer for collections.
	/// </summary>
	// Token: 0x0200021A RID: 538
	internal sealed class ODataAtomCollectionDeserializer : ODataAtomPropertyAndValueDeserializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="atomInputContext">The ATOM input context to read from.</param>
		// Token: 0x060010AF RID: 4271 RVA: 0x0003CF1B File Offset: 0x0003B11B
		internal ODataAtomCollectionDeserializer(ODataAtomInputContext atomInputContext)
			: base(atomInputContext)
		{
			this.duplicatePropertyNamesChecker = base.CreateDuplicatePropertyNamesChecker();
		}

		/// <summary>
		/// Reads the start element of a collection.
		/// </summary>
		/// <param name="isCollectionElementEmpty">true, if the collection element is empty; false otherwise.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataCollectionStart" /> representing the collection-level information. Currently this only contains 
		/// the name of the collection.</returns>
		/// <remarks>
		/// Pre-Condition:   XmlNodeType.Element - The start element of the collection.
		/// Post-Condition:  Any                 - The next node after the start element node of the collection or the 
		///                                        empty collection element node.
		/// </remarks>
		// Token: 0x060010B0 RID: 4272 RVA: 0x0003CF30 File Offset: 0x0003B130
		internal ODataCollectionStart ReadCollectionStart(out bool isCollectionElementEmpty)
		{
			if (!base.XmlReader.NamespaceEquals(base.XmlReader.ODataNamespace))
			{
				throw new ODataException(Strings.ODataAtomCollectionDeserializer_TopLevelCollectionElementWrongNamespace(base.XmlReader.NamespaceURI, base.XmlReader.ODataNamespace));
			}
			while (base.XmlReader.MoveToNextAttribute())
			{
				if (base.XmlReader.NamespaceEquals(base.XmlReader.ODataMetadataNamespace) && (base.XmlReader.LocalNameEquals(this.AtomTypeAttributeName) || base.XmlReader.LocalNameEquals(this.ODataNullAttributeName)))
				{
					throw new ODataException(Strings.ODataAtomCollectionDeserializer_TypeOrNullAttributeNotAllowed);
				}
			}
			base.XmlReader.MoveToElement();
			ODataCollectionStart odataCollectionStart = new ODataCollectionStart();
			odataCollectionStart.Name = base.XmlReader.LocalName;
			isCollectionElementEmpty = base.XmlReader.IsEmptyElement;
			if (!isCollectionElementEmpty)
			{
				base.XmlReader.Read();
			}
			return odataCollectionStart;
		}

		/// <summary>
		/// Reads the end of a collection.
		/// </summary>
		/// <remarks>
		/// Pre-condition:  XmlNodeType.EndElement - The end element of the collection.
		///                 XmlNodeType.Element    - The start element of the collection, if the element is empty.
		/// Post-condition: Any                    - Next node after the end element of the collection.
		/// </remarks>
		// Token: 0x060010B1 RID: 4273 RVA: 0x0003D00D File Offset: 0x0003B20D
		internal void ReadCollectionEnd()
		{
			base.XmlReader.Read();
		}

		/// <summary>
		/// Reads an item in the collection. 
		/// </summary>
		/// <param name="expectedItemType">The expected type of the item to read.</param>
		/// <param name="collectionValidator">The collection validator instance if no expected item type has been specified; otherwise null.</param>
		/// <returns>The value of the collection item that was read; this can be an ODataComplexValue, a primitive value or 'null'.</returns>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element    - The start element node of the item in the collection.
		/// Post-Condition: Any                    - The next node after the end tag of the item.
		/// </remarks>
		// Token: 0x060010B2 RID: 4274 RVA: 0x0003D01C File Offset: 0x0003B21C
		internal object ReadCollectionItem(IEdmTypeReference expectedItemType, CollectionWithoutExpectedTypeValidator collectionValidator)
		{
			if (!base.XmlReader.LocalNameEquals(this.ODataCollectionItemElementName))
			{
				throw new ODataException(Strings.ODataAtomCollectionDeserializer_WrongCollectionItemElementName(base.XmlReader.LocalName, base.XmlReader.ODataNamespace));
			}
			object obj = base.ReadNonEntityValue(expectedItemType, this.duplicatePropertyNamesChecker, collectionValidator, true, false);
			base.XmlReader.Read();
			return obj;
		}

		/// <summary>
		/// Reads from the Xml reader skipping all nodes until an Element or an EndElement in the OData namespace  
		/// is found or the reader.EOF is reached.
		/// </summary>
		// Token: 0x060010B3 RID: 4275 RVA: 0x0003D07C File Offset: 0x0003B27C
		internal void SkipToElementInODataNamespace()
		{
			for (;;)
			{
				XmlNodeType nodeType = base.XmlReader.NodeType;
				if (nodeType != XmlNodeType.Element)
				{
					if (nodeType == XmlNodeType.EndElement)
					{
						return;
					}
					base.XmlReader.Skip();
				}
				else
				{
					if (base.XmlReader.NamespaceEquals(base.XmlReader.ODataNamespace))
					{
						break;
					}
					base.XmlReader.Skip();
				}
				if (base.XmlReader.EOF)
				{
					return;
				}
			}
		}

		/// <summary>Cached duplicate property names checker to use if the items are complex values.</summary>
		// Token: 0x04000608 RID: 1544
		private readonly DuplicatePropertyNamesChecker duplicatePropertyNamesChecker;
	}
}
