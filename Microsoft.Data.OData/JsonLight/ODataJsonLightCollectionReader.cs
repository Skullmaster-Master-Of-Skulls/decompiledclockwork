using System;
using System.Threading.Tasks;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Json;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// OData collection reader for the JsonLight format.
	/// </summary>
	// Token: 0x02000183 RID: 387
	internal sealed class ODataJsonLightCollectionReader : ODataCollectionReaderCoreAsync
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="jsonLightInputContext">The input to read the payload from.</param>
		/// <param name="expectedItemTypeReference">The expected type for the items in the collection.</param>
		/// <param name="listener">If not null, the reader will notify the implementer of the interface of relevant state changes in the reader.</param>
		// Token: 0x06000ADF RID: 2783 RVA: 0x000246B3 File Offset: 0x000228B3
		internal ODataJsonLightCollectionReader(ODataJsonLightInputContext jsonLightInputContext, IEdmTypeReference expectedItemTypeReference, IODataReaderWriterListener listener)
			: base(jsonLightInputContext, expectedItemTypeReference, listener)
		{
			this.jsonLightInputContext = jsonLightInputContext;
			this.jsonLightCollectionDeserializer = new ODataJsonLightCollectionDeserializer(jsonLightInputContext);
		}

		/// <summary>
		/// Implementation of the collection reader logic when in state 'Start'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.None:      assumes that the JSON reader has not been used yet when not reading a nested payload.
		/// Post-Condition: The reader is positioned on the first node of the first item or the EndArray node of an empty item array
		/// </remarks>
		// Token: 0x06000AE0 RID: 2784 RVA: 0x000246D4 File Offset: 0x000228D4
		protected override bool ReadAtStartImplementation()
		{
			DuplicatePropertyNamesChecker duplicatePropertyNamesChecker = this.jsonLightInputContext.CreateDuplicatePropertyNamesChecker();
			this.jsonLightCollectionDeserializer.ReadPayloadStart(ODataPayloadKind.Collection, duplicatePropertyNamesChecker, base.IsReadingNestedPayload, false);
			return this.ReadAtStartImplementationSynchronously(duplicatePropertyNamesChecker);
		}

		/// <summary>
		/// Implementation of the collection reader logic when in state 'Start'.
		/// </summary>
		/// <returns>Task which returns true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.None:      assumes that the JSON reader has not been used yet when not reading a nested payload.
		/// Post-Condition: The reader is positioned on the first node of the first item or the EndArray node of an empty item array
		/// </remarks>
		// Token: 0x06000AE1 RID: 2785 RVA: 0x00024724 File Offset: 0x00022924
		protected override Task<bool> ReadAtStartImplementationAsync()
		{
			DuplicatePropertyNamesChecker duplicatePropertyNamesChecker = this.jsonLightInputContext.CreateDuplicatePropertyNamesChecker();
			return this.jsonLightCollectionDeserializer.ReadPayloadStartAsync(ODataPayloadKind.Collection, duplicatePropertyNamesChecker, base.IsReadingNestedPayload, false).FollowOnSuccessWith<bool>((Task t) => this.ReadAtStartImplementationSynchronously(duplicatePropertyNamesChecker));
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
		// Token: 0x06000AE2 RID: 2786 RVA: 0x00024779 File Offset: 0x00022979
		protected override bool ReadAtCollectionStartImplementation()
		{
			return this.ReadAtCollectionStartImplementationSynchronously();
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'CollectionStart'.
		/// </summary>
		/// <returns>Task which returns true if more nodes can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  The first node of the first item in the collection or the EndArray node of the (empty) item array
		///                 NOTE: this method will throw if the node is not
		///                 JsonNodeType.EndArray:       for an empty item array of the collection
		///                 JsonNodeType.StartObject:    for a complex value as first item
		///                 JsonNodeType.PrimitiveValue: for a primitive value as first item
		/// Post-Condition: The reader is positioned on the first node of the second item or an EndArray node if there are no items in the collection
		/// </remarks>
		// Token: 0x06000AE3 RID: 2787 RVA: 0x00024781 File Offset: 0x00022981
		protected override Task<bool> ReadAtCollectionStartImplementationAsync()
		{
			return TaskUtils.GetTaskForSynchronousOperation<bool>(new Func<bool>(this.ReadAtCollectionStartImplementationSynchronously));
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
		// Token: 0x06000AE4 RID: 2788 RVA: 0x00024794 File Offset: 0x00022994
		protected override bool ReadAtValueImplementation()
		{
			return this.ReadAtValueImplementationSynchronously();
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'Value'.
		/// </summary>
		/// <returns>Task which returns true if more nodes can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  The first node of the next item in the collection or the EndArray node of the item array
		///                 NOTE: this method will throw if the node is not
		///                 JsonNodeType.EndArray:       for the end of the item array of the collection
		///                 JsonNodeType.StartObject:    for a complex item
		///                 JsonNodeType.PrimitiveValue: for a primitive item
		/// Post-Condition: The reader is positioned on the first node of the next item or an EndArray node if there are no items in the collection
		/// </remarks>
		// Token: 0x06000AE5 RID: 2789 RVA: 0x0002479C File Offset: 0x0002299C
		protected override Task<bool> ReadAtValueImplementationAsync()
		{
			return TaskUtils.GetTaskForSynchronousOperation<bool>(new Func<bool>(this.ReadAtValueImplementationSynchronously));
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'CollectionEnd'.
		/// </summary>
		/// <returns>false since no more nodes can be read from the reader after the collection ended.</returns>
		/// <remarks>
		/// Pre-Condition: JsonNodeType.EndArray        the end of the item array of the collection
		/// Post-Condition: JsonNodeType.EndOfInput     nothing else to read when not reading a nested payload
		/// </remarks>
		// Token: 0x06000AE6 RID: 2790 RVA: 0x000247AF File Offset: 0x000229AF
		protected override bool ReadAtCollectionEndImplementation()
		{
			return this.ReadAtCollectionEndImplementationSynchronously();
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'CollectionEnd'.
		/// </summary>
		/// <returns>Task which should return false since no more nodes can be read from the reader after the collection ends.</returns>
		/// <remarks>
		/// Pre-Condition: JsonNodeType.EndArray        the end of the item array of the collection
		/// Post-Condition: JsonNodeType.EndOfInput     nothing else to read when not reading a nested payload
		/// </remarks>
		// Token: 0x06000AE7 RID: 2791 RVA: 0x000247B7 File Offset: 0x000229B7
		protected override Task<bool> ReadAtCollectionEndImplementationAsync()
		{
			return TaskUtils.GetTaskForSynchronousOperation<bool>(new Func<bool>(this.ReadAtCollectionEndImplementationSynchronously));
		}

		/// <summary>
		/// Implementation of the collection reader logic when in state 'Start'.
		/// </summary>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker for the top-level scope.</param>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.None:      assumes that the JSON reader has not been used yet when not reading a nested payload.
		/// Post-Condition: The reader is positioned on the first node of the first item or the EndArray node of an empty item array
		/// </remarks>
		// Token: 0x06000AE8 RID: 2792 RVA: 0x000247CC File Offset: 0x000229CC
		private bool ReadAtStartImplementationSynchronously(DuplicatePropertyNamesChecker duplicatePropertyNamesChecker)
		{
			base.ExpectedItemTypeReference = ReaderValidationUtils.ValidateCollectionMetadataUriAndGetPayloadItemTypeReference(this.jsonLightCollectionDeserializer.MetadataUriParseResult, base.ExpectedItemTypeReference);
			IEdmTypeReference edmTypeReference;
			ODataCollectionStart odataCollectionStart = this.jsonLightCollectionDeserializer.ReadCollectionStart(duplicatePropertyNamesChecker, base.IsReadingNestedPayload, base.ExpectedItemTypeReference, out edmTypeReference);
			if (edmTypeReference != null)
			{
				base.ExpectedItemTypeReference = edmTypeReference;
			}
			this.jsonLightCollectionDeserializer.JsonReader.ReadStartArray();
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
		// Token: 0x06000AE9 RID: 2793 RVA: 0x00024834 File Offset: 0x00022A34
		private bool ReadAtCollectionStartImplementationSynchronously()
		{
			if (this.jsonLightCollectionDeserializer.JsonReader.NodeType == JsonNodeType.EndArray)
			{
				base.ReplaceScope(ODataCollectionReaderState.CollectionEnd, this.Item);
			}
			else
			{
				object obj = this.jsonLightCollectionDeserializer.ReadCollectionItem(base.ExpectedItemTypeReference, base.CollectionValidator);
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
		// Token: 0x06000AEA RID: 2794 RVA: 0x00024884 File Offset: 0x00022A84
		private bool ReadAtValueImplementationSynchronously()
		{
			if (this.jsonLightCollectionDeserializer.JsonReader.NodeType == JsonNodeType.EndArray)
			{
				base.PopScope(ODataCollectionReaderState.Value);
				base.ReplaceScope(ODataCollectionReaderState.CollectionEnd, this.Item);
			}
			else
			{
				object obj = this.jsonLightCollectionDeserializer.ReadCollectionItem(base.ExpectedItemTypeReference, base.CollectionValidator);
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
		// Token: 0x06000AEB RID: 2795 RVA: 0x000248DB File Offset: 0x00022ADB
		private bool ReadAtCollectionEndImplementationSynchronously()
		{
			base.PopScope(ODataCollectionReaderState.CollectionEnd);
			this.jsonLightCollectionDeserializer.ReadCollectionEnd(base.IsReadingNestedPayload);
			this.jsonLightCollectionDeserializer.ReadPayloadEnd(base.IsReadingNestedPayload);
			base.ReplaceScope(ODataCollectionReaderState.Completed, null);
			return false;
		}

		/// <summary>The input to read the payload from.</summary>
		// Token: 0x04000402 RID: 1026
		private readonly ODataJsonLightInputContext jsonLightInputContext;

		/// <summary>The collection deserializer to use to read from the input.</summary>
		// Token: 0x04000403 RID: 1027
		private readonly ODataJsonLightCollectionDeserializer jsonLightCollectionDeserializer;
	}
}
