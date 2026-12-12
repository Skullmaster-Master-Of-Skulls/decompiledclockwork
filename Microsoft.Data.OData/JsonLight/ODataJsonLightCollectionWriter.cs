using System;
using System.Threading.Tasks;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// ODataCollectionWriter for the JsonLight format.
	/// </summary>
	// Token: 0x0200018A RID: 394
	internal sealed class ODataJsonLightCollectionWriter : ODataCollectionWriterCore
	{
		/// <summary>
		/// Constructor for creating a collection writer to use when writing operation result payloads.
		/// </summary>
		/// <param name="jsonLightOutputContext">The output context to write to.</param>
		/// <param name="itemTypeReference">The item type of the collection being written or null if no metadata is available.</param>
		// Token: 0x06000B26 RID: 2854 RVA: 0x000251BE File Offset: 0x000233BE
		internal ODataJsonLightCollectionWriter(ODataJsonLightOutputContext jsonLightOutputContext, IEdmTypeReference itemTypeReference)
			: base(jsonLightOutputContext, itemTypeReference)
		{
			this.jsonLightOutputContext = jsonLightOutputContext;
			this.jsonLightCollectionSerializer = new ODataJsonLightCollectionSerializer(this.jsonLightOutputContext, true);
		}

		/// <summary>
		/// Constructor for creating a collection writer to use when writing parameter payloads.
		/// </summary>
		/// <param name="jsonLightOutputContext">The output context to write to.</param>
		/// <param name="expectedItemType">The type reference of the expected item type or null if no expected item type exists.</param>
		/// <param name="listener">If not null, the writer will notify the implementer of the interface of relevant state changes in the writer.</param>
		// Token: 0x06000B27 RID: 2855 RVA: 0x000251E1 File Offset: 0x000233E1
		internal ODataJsonLightCollectionWriter(ODataJsonLightOutputContext jsonLightOutputContext, IEdmTypeReference expectedItemType, IODataReaderWriterListener listener)
			: base(jsonLightOutputContext, expectedItemType, listener)
		{
			this.jsonLightOutputContext = jsonLightOutputContext;
			this.jsonLightCollectionSerializer = new ODataJsonLightCollectionSerializer(this.jsonLightOutputContext, false);
		}

		/// <summary>
		/// Check if the object has been disposed; called from all public API methods. Throws an ObjectDisposedException if the object
		/// has already been disposed.
		/// </summary>
		// Token: 0x06000B28 RID: 2856 RVA: 0x00025205 File Offset: 0x00023405
		protected override void VerifyNotDisposed()
		{
			this.jsonLightOutputContext.VerifyNotDisposed();
		}

		/// <summary>
		/// Flush the output.
		/// </summary>
		// Token: 0x06000B29 RID: 2857 RVA: 0x00025212 File Offset: 0x00023412
		protected override void FlushSynchronously()
		{
			this.jsonLightOutputContext.Flush();
		}

		/// <summary>
		/// Flush the output.
		/// </summary>
		/// <returns>Task representing the pending flush operation.</returns>
		// Token: 0x06000B2A RID: 2858 RVA: 0x0002521F File Offset: 0x0002341F
		protected override Task FlushAsynchronously()
		{
			return this.jsonLightOutputContext.FlushAsync();
		}

		/// <summary>
		/// Start writing an OData payload.
		/// </summary>
		// Token: 0x06000B2B RID: 2859 RVA: 0x0002522C File Offset: 0x0002342C
		protected override void StartPayload()
		{
			this.jsonLightCollectionSerializer.WritePayloadStart();
		}

		/// <summary>
		/// Finish writing an OData payload.
		/// </summary>
		// Token: 0x06000B2C RID: 2860 RVA: 0x00025239 File Offset: 0x00023439
		protected override void EndPayload()
		{
			this.jsonLightCollectionSerializer.WritePayloadEnd();
		}

		/// <summary>
		/// Start writing a collection.
		/// </summary>
		/// <param name="collectionStart">The <see cref="T:Microsoft.Data.OData.ODataCollectionStart" /> representing the collection.</param>
		// Token: 0x06000B2D RID: 2861 RVA: 0x00025246 File Offset: 0x00023446
		protected override void StartCollection(ODataCollectionStart collectionStart)
		{
			this.jsonLightCollectionSerializer.WriteCollectionStart(collectionStart, base.ItemTypeReference);
		}

		/// <summary>
		/// Finish writing a collection.
		/// </summary>
		// Token: 0x06000B2E RID: 2862 RVA: 0x0002525A File Offset: 0x0002345A
		protected override void EndCollection()
		{
			this.jsonLightCollectionSerializer.WriteCollectionEnd();
		}

		/// <summary>
		/// Writes a collection item (either primitive or complex)
		/// </summary>
		/// <param name="item">The collection item to write.</param>
		/// <param name="expectedItemType">The expected type of the collection item or null if no expected item type exists.</param>
		// Token: 0x06000B2F RID: 2863 RVA: 0x00025268 File Offset: 0x00023468
		protected override void WriteCollectionItem(object item, IEdmTypeReference expectedItemType)
		{
			if (item == null)
			{
				ValidationUtils.ValidateNullCollectionItem(expectedItemType, this.jsonLightOutputContext.MessageWriterSettings.WriterBehavior);
				this.jsonLightOutputContext.JsonWriter.WriteValue(null);
				return;
			}
			ODataComplexValue odataComplexValue = item as ODataComplexValue;
			if (odataComplexValue != null)
			{
				this.jsonLightCollectionSerializer.WriteComplexValue(odataComplexValue, expectedItemType, false, false, base.DuplicatePropertyNamesChecker);
				base.DuplicatePropertyNamesChecker.Clear();
				return;
			}
			this.jsonLightCollectionSerializer.WritePrimitiveValue(item, expectedItemType);
		}

		/// <summary>
		/// The output context to write to.
		/// </summary>
		// Token: 0x04000414 RID: 1044
		private readonly ODataJsonLightOutputContext jsonLightOutputContext;

		/// <summary>
		/// The JsonLight collection serializer to use.
		/// </summary>
		// Token: 0x04000415 RID: 1045
		private readonly ODataJsonLightCollectionSerializer jsonLightCollectionSerializer;
	}
}
