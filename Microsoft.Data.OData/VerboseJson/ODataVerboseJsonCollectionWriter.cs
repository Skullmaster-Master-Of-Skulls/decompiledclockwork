using System;
using System.Threading.Tasks;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.VerboseJson
{
	/// <summary>
	/// ODataCollectionWriter for the Verbose JSON format.
	/// </summary>
	// Token: 0x02000274 RID: 628
	internal sealed class ODataVerboseJsonCollectionWriter : ODataCollectionWriterCore
	{
		/// <summary>
		/// Constructor for creating a collection writer to use when writing operation result payloads.
		/// </summary>
		/// <param name="verboseJsonOutputContext">The output context to write to.</param>
		/// <param name="itemTypeReference">The item type of the collection being written or null if no metadata is available.</param>
		// Token: 0x060014D8 RID: 5336 RVA: 0x0004DF48 File Offset: 0x0004C148
		internal ODataVerboseJsonCollectionWriter(ODataVerboseJsonOutputContext verboseJsonOutputContext, IEdmTypeReference itemTypeReference)
			: base(verboseJsonOutputContext, itemTypeReference)
		{
			this.verboseJsonOutputContext = verboseJsonOutputContext;
			this.verboseJsonCollectionSerializer = new ODataVerboseJsonCollectionSerializer(this.verboseJsonOutputContext);
		}

		/// <summary>
		/// Constructor for creating a collection writer to use when writing parameter payloads.
		/// </summary>
		/// <param name="verboseJsonOutputContext">The output context to write to.</param>
		/// <param name="expectedItemType">The type reference of the expected item type or null if no expected item type exists.</param>
		/// <param name="listener">If not null, the writer will notify the implementer of the interface of relevant state changes in the writer.</param>
		// Token: 0x060014D9 RID: 5337 RVA: 0x0004DF6A File Offset: 0x0004C16A
		internal ODataVerboseJsonCollectionWriter(ODataVerboseJsonOutputContext verboseJsonOutputContext, IEdmTypeReference expectedItemType, IODataReaderWriterListener listener)
			: base(verboseJsonOutputContext, expectedItemType, listener)
		{
			this.verboseJsonOutputContext = verboseJsonOutputContext;
			this.verboseJsonCollectionSerializer = new ODataVerboseJsonCollectionSerializer(this.verboseJsonOutputContext);
		}

		/// <summary>
		/// Check if the object has been disposed; called from all public API methods. Throws an ObjectDisposedException if the object
		/// has already been disposed.
		/// </summary>
		// Token: 0x060014DA RID: 5338 RVA: 0x0004DF8D File Offset: 0x0004C18D
		protected override void VerifyNotDisposed()
		{
			this.verboseJsonOutputContext.VerifyNotDisposed();
		}

		/// <summary>
		/// Flush the output.
		/// </summary>
		// Token: 0x060014DB RID: 5339 RVA: 0x0004DF9A File Offset: 0x0004C19A
		protected override void FlushSynchronously()
		{
			this.verboseJsonOutputContext.Flush();
		}

		/// <summary>
		/// Flush the output.
		/// </summary>
		/// <returns>Task representing the pending flush operation.</returns>
		// Token: 0x060014DC RID: 5340 RVA: 0x0004DFA7 File Offset: 0x0004C1A7
		protected override Task FlushAsynchronously()
		{
			return this.verboseJsonOutputContext.FlushAsync();
		}

		/// <summary>
		/// Start writing an OData payload.
		/// </summary>
		// Token: 0x060014DD RID: 5341 RVA: 0x0004DFB4 File Offset: 0x0004C1B4
		protected override void StartPayload()
		{
			this.verboseJsonCollectionSerializer.WritePayloadStart();
		}

		/// <summary>
		/// Finish writing an OData payload.
		/// </summary>
		// Token: 0x060014DE RID: 5342 RVA: 0x0004DFC1 File Offset: 0x0004C1C1
		protected override void EndPayload()
		{
			this.verboseJsonCollectionSerializer.WritePayloadEnd();
		}

		/// <summary>
		/// Start writing a collection.
		/// </summary>
		/// <param name="collectionStart">The <see cref="T:Microsoft.Data.OData.ODataCollectionStart" /> representing the collection.</param>
		// Token: 0x060014DF RID: 5343 RVA: 0x0004DFCE File Offset: 0x0004C1CE
		protected override void StartCollection(ODataCollectionStart collectionStart)
		{
			this.verboseJsonCollectionSerializer.WriteCollectionStart();
		}

		/// <summary>
		/// Finish writing a collection.
		/// </summary>
		// Token: 0x060014E0 RID: 5344 RVA: 0x0004DFDB File Offset: 0x0004C1DB
		protected override void EndCollection()
		{
			this.verboseJsonCollectionSerializer.WriteCollectionEnd();
		}

		/// <summary>
		/// Writes a collection item (either primitive or complex)
		/// </summary>
		/// <param name="item">The collection item to write.</param>
		/// <param name="expectedItemType">The expected type of the collection item or null if no expected item type exists.</param>
		// Token: 0x060014E1 RID: 5345 RVA: 0x0004DFE8 File Offset: 0x0004C1E8
		protected override void WriteCollectionItem(object item, IEdmTypeReference expectedItemType)
		{
			if (item == null)
			{
				ValidationUtils.ValidateNullCollectionItem(expectedItemType, this.verboseJsonOutputContext.MessageWriterSettings.WriterBehavior);
				this.verboseJsonOutputContext.JsonWriter.WriteValue(null);
				return;
			}
			ODataComplexValue odataComplexValue = item as ODataComplexValue;
			if (odataComplexValue != null)
			{
				this.verboseJsonCollectionSerializer.WriteComplexValue(odataComplexValue, expectedItemType, false, base.DuplicatePropertyNamesChecker, base.CollectionValidator);
				base.DuplicatePropertyNamesChecker.Clear();
				return;
			}
			this.verboseJsonCollectionSerializer.WritePrimitiveValue(item, base.CollectionValidator, expectedItemType);
		}

		/// <summary>
		/// The output context to write to.
		/// </summary>
		// Token: 0x0400075B RID: 1883
		private readonly ODataVerboseJsonOutputContext verboseJsonOutputContext;

		/// <summary>
		/// The Verbose JSON collection serializer to use.
		/// </summary>
		// Token: 0x0400075C RID: 1884
		private readonly ODataVerboseJsonCollectionSerializer verboseJsonCollectionSerializer;
	}
}
