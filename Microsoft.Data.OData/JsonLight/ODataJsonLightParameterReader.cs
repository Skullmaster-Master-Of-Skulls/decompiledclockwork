using System;
using System.Threading.Tasks;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Json;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// OData parameter reader for the Json Light format.
	/// </summary>
	// Token: 0x02000196 RID: 406
	internal sealed class ODataJsonLightParameterReader : ODataParameterReaderCoreAsync
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="jsonLightInputContext">The input to read the payload from.</param>
		/// <param name="functionImport">The function import whose parameters are being read.</param>
		// Token: 0x06000C18 RID: 3096 RVA: 0x0002A2D9 File Offset: 0x000284D9
		internal ODataJsonLightParameterReader(ODataJsonLightInputContext jsonLightInputContext, IEdmFunctionImport functionImport)
			: base(jsonLightInputContext, functionImport)
		{
			this.jsonLightInputContext = jsonLightInputContext;
			this.jsonLightParameterDeserializer = new ODataJsonLightParameterDeserializer(this, jsonLightInputContext);
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'Start'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.None:      assumes that the JSON reader has not been used yet.
		/// Post-Condition: When the new state is Value, the reader is positioned at the closing '}' or at the name of the next parameter.
		///                 When the new state is Entry, the reader is positioned at the starting '{' of the entry payload.
		///                 When the new state is Feed or Collection, the reader is positioned at the starting '[' of the feed or collection payload.
		/// </remarks>
		// Token: 0x06000C19 RID: 3097 RVA: 0x0002A2F7 File Offset: 0x000284F7
		protected override bool ReadAtStartImplementation()
		{
			this.duplicatePropertyNamesChecker = this.jsonLightInputContext.CreateDuplicatePropertyNamesChecker();
			this.jsonLightParameterDeserializer.ReadPayloadStart(ODataPayloadKind.Parameter, this.duplicatePropertyNamesChecker, false, true);
			return this.ReadAtStartImplementationSynchronously();
		}

		/// <summary>
		/// Implementation of the parameter reader logic when in state 'Start'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.None:      assumes that the JSON reader has not been used yet.
		/// Post-Condition: When the new state is Value, the reader is positioned at the closing '}' or at the name of the next parameter.
		///                 When the new state is Entry, the reader is positioned at the starting '{' of the entry payload.
		///                 When the new state is Feed or Collection, the reader is positioned at the starting '[' of the feed or collection payload.
		/// </remarks>
		// Token: 0x06000C1A RID: 3098 RVA: 0x0002A32D File Offset: 0x0002852D
		protected override Task<bool> ReadAtStartImplementationAsync()
		{
			this.duplicatePropertyNamesChecker = this.jsonLightInputContext.CreateDuplicatePropertyNamesChecker();
			return this.jsonLightParameterDeserializer.ReadPayloadStartAsync(ODataPayloadKind.Parameter, this.duplicatePropertyNamesChecker, false, true).FollowOnSuccessWith<bool>((Task t) => this.ReadAtStartImplementationSynchronously());
		}

		/// <summary>
		/// Implementation of the reader logic on the subsequent reads after the first parameter is read.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.Property or JsonNodeType.EndObject:     assumes the last read puts the reader at the begining of the next parameter or at the end of the payload.
		/// Post-Condition: When the new state is Value, the reader is positioned at the closing '}' or at the name of the next parameter.
		///                 When the new state is Entry, the reader is positioned at the starting '{' of the entry payload.
		///                 When the new state is Feed or Collection, the reader is positioned at the starting '[' of the feed or collection payload.
		/// </remarks>
		// Token: 0x06000C1B RID: 3099 RVA: 0x0002A366 File Offset: 0x00028566
		protected override bool ReadNextParameterImplementation()
		{
			return this.ReadNextParameterImplementationSynchronously();
		}

		/// <summary>
		/// Implementation of the reader logic when in state Value, Entry, Feed or Collection state.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.Property or JsonNodeType.EndObject:     assumes the last read puts the reader at the begining of the next parameter or at the end of the payload.
		/// Post-Condition: When the new state is Value, the reader is positioned at the closing '}' or at the name of the next parameter.
		///                 When the new state is Entry, the reader is positioned at the starting '{' of the entry payload.
		///                 When the new state is Feed or Collection, the reader is positioned at the starting '[' of the feed or collection payload.
		/// </remarks>
		// Token: 0x06000C1C RID: 3100 RVA: 0x0002A36E File Offset: 0x0002856E
		protected override Task<bool> ReadNextParameterImplementationAsync()
		{
			return TaskUtils.GetTaskForSynchronousOperation<bool>(new Func<bool>(this.ReadNextParameterImplementationSynchronously));
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataCollectionReader" /> to read the collection with type <paramref name="expectedItemTypeReference" />.
		/// </summary>
		/// <param name="expectedItemTypeReference">Expected item type reference of the collection to read.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataCollectionReader" /> to read the collection with type <paramref name="expectedItemTypeReference" />.</returns>
		/// <remarks>
		/// Pre-Condition:  Any:    the reader should be on the start array node of the collection value; if it is not we let the collection reader fail.
		/// Post-Condition: Any:    the reader should be on the start array node of the collection value; if it is not we let the collection reader fail.
		/// NOTE: this method does not move the reader.
		/// </remarks>
		// Token: 0x06000C1D RID: 3101 RVA: 0x0002A381 File Offset: 0x00028581
		protected override ODataCollectionReader CreateCollectionReader(IEdmTypeReference expectedItemTypeReference)
		{
			return this.CreateCollectionReaderSynchronously(expectedItemTypeReference);
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataCollectionReader" /> to read the collection with type <paramref name="expectedItemTypeReference" />.
		/// </summary>
		/// <param name="expectedItemTypeReference">Expected item type reference of the collection to read.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataCollectionReader" /> to read the collection with type <paramref name="expectedItemTypeReference" />.</returns>
		/// <remarks>
		/// Pre-Condition:  Any:    the reader should be on the start array node of the collection value; if it is not we let the collection reader fail.
		/// Post-Condition: Any:    the reader should be on the start array node of the collection value; if it is not we let the collection reader fail.
		/// NOTE: this method does not move the reader.
		/// </remarks>
		// Token: 0x06000C1E RID: 3102 RVA: 0x0002A3A8 File Offset: 0x000285A8
		protected override Task<ODataCollectionReader> CreateCollectionReaderAsync(IEdmTypeReference expectedItemTypeReference)
		{
			return TaskUtils.GetTaskForSynchronousOperation<ODataCollectionReader>(() => this.CreateCollectionReaderSynchronously(expectedItemTypeReference));
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'Start'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.None:      assumes that the JSON reader has not been used yet.
		/// Post-Condition: When the new state is Value, the reader is positioned at the closing '}' or at the name of the next parameter.
		///                 When the new state is Entry, the reader is positioned at the starting '{' of the entry payload.
		///                 When the new state is Feed or Collection, the reader is positioned at the starting '[' of the feed or collection payload.
		/// </remarks>
		// Token: 0x06000C1F RID: 3103 RVA: 0x0002A3DA File Offset: 0x000285DA
		private bool ReadAtStartImplementationSynchronously()
		{
			if (this.jsonLightInputContext.JsonReader.NodeType == JsonNodeType.EndOfInput)
			{
				base.PopScope(ODataParameterReaderState.Start);
				base.EnterScope(ODataParameterReaderState.Completed, null, null);
				return false;
			}
			return this.jsonLightParameterDeserializer.ReadNextParameter(this.duplicatePropertyNamesChecker);
		}

		/// <summary>
		/// Implementation of the reader logic on the subsequent reads after the first parameter is read.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.Property or JsonNodeType.EndObject:     assumes the last read puts the reader at the begining of the next parameter or at the end of the payload.
		/// Post-Condition: When the new state is Value, the reader is positioned at the closing '}' or at the name of the next parameter.
		///                 When the new state is Entry, the reader is positioned at the starting '{' of the entry payload.
		///                 When the new state is Feed or Collection, the reader is positioned at the starting '[' of the feed or collection payload.
		/// </remarks>
		// Token: 0x06000C20 RID: 3104 RVA: 0x0002A412 File Offset: 0x00028612
		private bool ReadNextParameterImplementationSynchronously()
		{
			base.PopScope(this.State);
			return this.jsonLightParameterDeserializer.ReadNextParameter(this.duplicatePropertyNamesChecker);
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataCollectionReader" /> to read the collection with type <paramref name="expectedItemTypeReference" />.
		/// </summary>
		/// <param name="expectedItemTypeReference">Expected item type reference of the collection to read.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataCollectionReader" /> to read the collection with type <paramref name="expectedItemTypeReference" />.</returns>
		/// <remarks>
		/// Pre-Condition:  Any:    the reader should be on the start array node of the collection value; if it is not we let the collection reader fail.
		/// Post-Condition: Any:    the reader should be on the start array node of the collection value; if it is not we let the collection reader fail.
		/// NOTE: this method does not move the reader.
		/// </remarks>
		// Token: 0x06000C21 RID: 3105 RVA: 0x0002A431 File Offset: 0x00028631
		private ODataCollectionReader CreateCollectionReaderSynchronously(IEdmTypeReference expectedItemTypeReference)
		{
			return new ODataJsonLightCollectionReader(this.jsonLightInputContext, expectedItemTypeReference, this);
		}

		/// <summary>The input to read the payload from.</summary>
		// Token: 0x0400042E RID: 1070
		private readonly ODataJsonLightInputContext jsonLightInputContext;

		/// <summary>The parameter deserializer to read the parameter input with.</summary>
		// Token: 0x0400042F RID: 1071
		private readonly ODataJsonLightParameterDeserializer jsonLightParameterDeserializer;

		/// <summary>The duplicate property names checker to use for the parameter payload.</summary>
		// Token: 0x04000430 RID: 1072
		private DuplicatePropertyNamesChecker duplicatePropertyNamesChecker;
	}
}
