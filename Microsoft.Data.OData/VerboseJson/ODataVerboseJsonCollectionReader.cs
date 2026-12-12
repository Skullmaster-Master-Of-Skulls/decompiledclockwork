using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Json;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.VerboseJson
{
	/// <summary>
	/// OData collection reader for the Verbose JSON format.
	/// </summary>
	// Token: 0x0200023C RID: 572
	internal sealed class ODataVerboseJsonCollectionReader : ODataCollectionReaderCore
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="verboseJsonInputContext">The input to read the payload from.</param>
		/// <param name="expectedItemTypeReference">The expected type for the items in the collection.</param>
		/// <param name="listener">If not null, the reader will notify the implementer of the interface of relevant state changes in the reader.</param>
		// Token: 0x06001253 RID: 4691 RVA: 0x00044F9C File Offset: 0x0004319C
		internal ODataVerboseJsonCollectionReader(ODataVerboseJsonInputContext verboseJsonInputContext, IEdmTypeReference expectedItemTypeReference, IODataReaderWriterListener listener)
			: base(verboseJsonInputContext, expectedItemTypeReference, listener)
		{
			this.verboseJsonInputContext = verboseJsonInputContext;
			this.verboseJsonCollectionDeserializer = new ODataVerboseJsonCollectionDeserializer(verboseJsonInputContext);
			if (!verboseJsonInputContext.Model.IsUserModel())
			{
				throw new ODataException(Strings.ODataJsonCollectionReader_ParsingWithoutMetadata);
			}
		}

		/// <summary>
		/// Set to true if collections are expected to have the 'results' wrapper.
		/// Collections are only expected to have a results wrapper if
		/// (a) the protocol version is &gt;= 2 AND
		/// (b) we are reading a response
		/// NOTE: OIPI does not specify a format for &gt;= v2 collections in requests; we thus use the v1 format and consequently do not expect a result wrapper.
		/// </summary>
		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06001254 RID: 4692 RVA: 0x00044FD2 File Offset: 0x000431D2
		private bool IsResultsWrapperExpected
		{
			get
			{
				return this.verboseJsonInputContext.Version >= ODataVersion.V2 && this.verboseJsonInputContext.ReadingResponse;
			}
		}

		/// <summary>
		/// Implementation of the collection reader logic when in state 'Start'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.None:      assumes that the JSON reader has not been used yet when not reading a nested payload.
		/// Post-Condition: The reader is positioned on the first node of the first item or the EndArray node of an empty item array
		/// </remarks>
		// Token: 0x06001255 RID: 4693 RVA: 0x00044FF0 File Offset: 0x000431F0
		protected override bool ReadAtStartImplementation()
		{
			this.verboseJsonCollectionDeserializer.ReadPayloadStart(base.IsReadingNestedPayload);
			if (this.IsResultsWrapperExpected && this.verboseJsonCollectionDeserializer.JsonReader.NodeType != JsonNodeType.StartObject)
			{
				throw new ODataException(Strings.ODataJsonCollectionReader_CannotReadWrappedCollectionStart(this.verboseJsonCollectionDeserializer.JsonReader.NodeType));
			}
			if (!this.IsResultsWrapperExpected && this.verboseJsonCollectionDeserializer.JsonReader.NodeType != JsonNodeType.StartArray)
			{
				throw new ODataException(Strings.ODataJsonCollectionReader_CannotReadCollectionStart(this.verboseJsonCollectionDeserializer.JsonReader.NodeType));
			}
			ODataCollectionStart odataCollectionStart = this.verboseJsonCollectionDeserializer.ReadCollectionStart(this.IsResultsWrapperExpected);
			this.verboseJsonCollectionDeserializer.JsonReader.ReadStartArray();
			base.EnterScope(ODataCollectionReaderState.CollectionStart, odataCollectionStart);
			return true;
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'CollectionStart'.
		/// </summary>
		/// <returns>true if more nodes can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  The first node of the first item in the collection or the EndArray node of the (empty) item array
		///                 NOTE: this method will throw if the node is not
		///                 JsonNodeType.EndArray:       for an empty item array of the collection
		///                 JsonNodeType.StartObject:    for a complex value as first item
		///                 JsonNodeType.PrimitiveValue: for a primitive value as first item
		/// Post-Condition: The reader is positioned on the first node of the second item or an EndArray node if there are no items in the collection
		/// </remarks>
		// Token: 0x06001256 RID: 4694 RVA: 0x000450B0 File Offset: 0x000432B0
		protected override bool ReadAtCollectionStartImplementation()
		{
			if (this.verboseJsonCollectionDeserializer.JsonReader.NodeType == JsonNodeType.EndArray)
			{
				base.ReplaceScope(ODataCollectionReaderState.CollectionEnd, this.Item);
			}
			else
			{
				object obj = this.verboseJsonCollectionDeserializer.ReadCollectionItem(base.ExpectedItemTypeReference, base.CollectionValidator);
				base.EnterScope(ODataCollectionReaderState.Value, obj);
			}
			return true;
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'Value'.
		/// </summary>
		/// <returns>true if more nodes can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  The first node of the next item in the collection or the EndArray node of the item array
		///                 NOTE: this method will throw if the node is not
		///                 JsonNodeType.EndArray:       for the end of the item array of the collection
		///                 JsonNodeType.StartObject:    for a complex item
		///                 JsonNodeType.PrimitiveValue: for a primitive item
		/// Post-Condition: The reader is positioned on the first node of the next item or an EndArray node if there are no items in the collection
		/// </remarks>
		// Token: 0x06001257 RID: 4695 RVA: 0x00045100 File Offset: 0x00043300
		protected override bool ReadAtValueImplementation()
		{
			if (this.verboseJsonCollectionDeserializer.JsonReader.NodeType == JsonNodeType.EndArray)
			{
				base.PopScope(ODataCollectionReaderState.Value);
				base.ReplaceScope(ODataCollectionReaderState.CollectionEnd, this.Item);
			}
			else
			{
				object obj = this.verboseJsonCollectionDeserializer.ReadCollectionItem(base.ExpectedItemTypeReference, base.CollectionValidator);
				base.ReplaceScope(ODataCollectionReaderState.Value, obj);
			}
			return true;
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'CollectionEnd'.
		/// </summary>
		/// <returns>false since no more nodes can be read from the reader after the collection ended.</returns>
		/// <remarks>
		/// Pre-Condition: JsonNodeType.EndArray        the end of the item array of the collection
		/// Post-Condition: JsonNodeType.EndOfInput     nothing else to read when not reading a nested payload
		/// </remarks>
		// Token: 0x06001258 RID: 4696 RVA: 0x00045157 File Offset: 0x00043357
		protected override bool ReadAtCollectionEndImplementation()
		{
			base.PopScope(ODataCollectionReaderState.CollectionEnd);
			this.verboseJsonCollectionDeserializer.ReadCollectionEnd(this.IsResultsWrapperExpected);
			this.verboseJsonCollectionDeserializer.ReadPayloadEnd(base.IsReadingNestedPayload);
			base.ReplaceScope(ODataCollectionReaderState.Completed, null);
			return false;
		}

		/// <summary>The input to read the payload from.</summary>
		// Token: 0x0400069A RID: 1690
		private readonly ODataVerboseJsonInputContext verboseJsonInputContext;

		/// <summary>The collection deserializer to use to read from the input.</summary>
		// Token: 0x0400069B RID: 1691
		private readonly ODataVerboseJsonCollectionDeserializer verboseJsonCollectionDeserializer;
	}
}
