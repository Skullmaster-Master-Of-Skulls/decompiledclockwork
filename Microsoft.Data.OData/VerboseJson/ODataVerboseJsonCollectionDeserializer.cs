using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Json;

namespace Microsoft.Data.OData.VerboseJson
{
	/// <summary>
	/// OData JSON deserializer for collections.
	/// </summary>
	// Token: 0x02000233 RID: 563
	internal sealed class ODataVerboseJsonCollectionDeserializer : ODataVerboseJsonPropertyAndValueDeserializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="jsonInputContext">The JSON input context to read from.</param>
		// Token: 0x060011ED RID: 4589 RVA: 0x00042C1B File Offset: 0x00040E1B
		internal ODataVerboseJsonCollectionDeserializer(ODataVerboseJsonInputContext jsonInputContext)
			: base(jsonInputContext)
		{
			this.duplicatePropertyNamesChecker = base.CreateDuplicatePropertyNamesChecker();
		}

		/// <summary>
		/// Reads the start of a collection; this includes collection-level properties (e.g., the 'results' property) if the version permits it.
		/// </summary>
		/// <param name="isResultsWrapperExpected">true if the results wrapper should be in the payload being read; false otherwise.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataCollectionStart" /> representing the collection-level information. Currently this is only the name of the collection in ATOM.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.StartArray:    for a V1 collection
		///                 JsonNodeType.StartObject:   for a &gt;=V2 collection
		/// Post-Condition: JsonNodeType.StartArray:    the start of the array of the collection items
		/// </remarks>
		// Token: 0x060011EE RID: 4590 RVA: 0x00042C30 File Offset: 0x00040E30
		internal ODataCollectionStart ReadCollectionStart(bool isResultsWrapperExpected)
		{
			if (isResultsWrapperExpected)
			{
				base.JsonReader.ReadStartObject();
				bool flag = false;
				while (base.JsonReader.NodeType == JsonNodeType.Property)
				{
					string text = base.JsonReader.ReadPropertyName();
					if (string.CompareOrdinal("results", text) == 0)
					{
						flag = true;
						break;
					}
					base.JsonReader.SkipValue();
				}
				if (!flag)
				{
					throw new ODataException(Strings.ODataJsonCollectionDeserializer_MissingResultsPropertyForCollection);
				}
			}
			if (base.JsonReader.NodeType != JsonNodeType.StartArray)
			{
				throw new ODataException(Strings.ODataJsonCollectionDeserializer_CannotReadCollectionContentStart(base.JsonReader.NodeType));
			}
			return new ODataCollectionStart
			{
				Name = null
			};
		}

		/// <summary>
		/// Reads an item in the collection.
		/// </summary>
		/// <param name="expectedItemTypeReference">The expected type of the item to read.</param>
		/// <param name="collectionValidator">The collection validator instance if no expected item type has been specified; otherwise null.</param>
		/// <returns>The value of the collection item that was read; this can be an ODataComplexValue, a primitive value or 'null'.</returns>
		/// <remarks>
		/// Pre-Condition:  The first node of the item in the collection
		///                 NOTE: this method will throw if the node is not
		///                 JsonNodeType.StartObject:    for a complex item
		///                 JsonNodeType.PrimitiveValue: for a primitive item
		/// Post-Condition: The reader is positioned on the first node of the next item or an EndArray node if there are no more items in the collection
		/// </remarks>
		// Token: 0x060011EF RID: 4591 RVA: 0x00042CCC File Offset: 0x00040ECC
		internal object ReadCollectionItem(IEdmTypeReference expectedItemTypeReference, CollectionWithoutExpectedTypeValidator collectionValidator)
		{
			return base.ReadNonEntityValue(expectedItemTypeReference, this.duplicatePropertyNamesChecker, collectionValidator, true, null);
		}

		/// <summary>
		/// Reads the end of a collection; this includes collection-level properties if the version permits it.
		/// </summary>
		/// <param name="isResultsWrapperExpected">true if the results wrapper should be in the payload being read; false otherwise.</param>
		/// <remarks>
		/// Pre-Condition:  EndArray node:      End of the collection content array
		/// Post-Condition: EndOfInput:         V1 collection
		///                 EndObject           V1 collection in response
		///                 EndObject           wrapped collection with no extra properties after the 'results' property
		///                 Property            wrapped collection with extra properties after the 'results' property
		/// </remarks>
		// Token: 0x060011F0 RID: 4592 RVA: 0x00042CEC File Offset: 0x00040EEC
		internal void ReadCollectionEnd(bool isResultsWrapperExpected)
		{
			base.JsonReader.ReadEndArray();
			if (!isResultsWrapperExpected)
			{
				return;
			}
			while (base.JsonReader.NodeType == JsonNodeType.Property)
			{
				string text = base.JsonReader.ReadPropertyName();
				if (string.CompareOrdinal("results", text) == 0)
				{
					throw new ODataException(Strings.ODataJsonCollectionDeserializer_MultipleResultsPropertiesForCollection);
				}
				base.JsonReader.SkipValue();
			}
			base.JsonReader.ReadEndObject();
		}

		/// <summary>Cached duplicate property names checker to use if the items are complex values.</summary>
		// Token: 0x0400068F RID: 1679
		private readonly DuplicatePropertyNamesChecker duplicatePropertyNamesChecker;
	}
}
