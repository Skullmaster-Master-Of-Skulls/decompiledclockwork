using System;
using System.Threading.Tasks;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// ODataCollectionWriter for the ATOM format.
	/// </summary>
	// Token: 0x02000275 RID: 629
	internal sealed class ODataAtomCollectionWriter : ODataCollectionWriterCore
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="atomOutputContext">The output context to write to.</param>
		/// <param name="itemTypeReference">The item type of the collection being written or null if no metadata is available.</param>
		// Token: 0x060014E2 RID: 5346 RVA: 0x0004E063 File Offset: 0x0004C263
		internal ODataAtomCollectionWriter(ODataAtomOutputContext atomOutputContext, IEdmTypeReference itemTypeReference)
			: base(atomOutputContext, itemTypeReference)
		{
			this.atomOutputContext = atomOutputContext;
			this.atomCollectionSerializer = new ODataAtomCollectionSerializer(atomOutputContext);
		}

		/// <summary>
		/// Check if the object has been disposed; called from all public API methods. Throws an ObjectDisposedException if the object
		/// has already been disposed.
		/// </summary>
		// Token: 0x060014E3 RID: 5347 RVA: 0x0004E080 File Offset: 0x0004C280
		protected override void VerifyNotDisposed()
		{
			this.atomOutputContext.VerifyNotDisposed();
		}

		/// <summary>
		/// Flush the output.
		/// </summary>
		// Token: 0x060014E4 RID: 5348 RVA: 0x0004E08D File Offset: 0x0004C28D
		protected override void FlushSynchronously()
		{
			this.atomOutputContext.Flush();
		}

		/// <summary>
		/// Flush the output.
		/// </summary>
		/// <returns>Task representing the pending flush operation.</returns>
		// Token: 0x060014E5 RID: 5349 RVA: 0x0004E09A File Offset: 0x0004C29A
		protected override Task FlushAsynchronously()
		{
			return this.atomOutputContext.FlushAsync();
		}

		/// <summary>
		/// Start writing an OData payload.
		/// </summary>
		// Token: 0x060014E6 RID: 5350 RVA: 0x0004E0A7 File Offset: 0x0004C2A7
		protected override void StartPayload()
		{
			this.atomCollectionSerializer.WritePayloadStart();
		}

		/// <summary>
		/// Finish writing an OData payload.
		/// </summary>
		// Token: 0x060014E7 RID: 5351 RVA: 0x0004E0B4 File Offset: 0x0004C2B4
		protected override void EndPayload()
		{
			this.atomCollectionSerializer.WritePayloadEnd();
		}

		/// <summary>
		/// Start writing a collection.
		/// </summary>
		/// <param name="collectionStart">The <see cref="T:Microsoft.Data.OData.ODataCollectionStart" /> representing the collection.</param>
		// Token: 0x060014E8 RID: 5352 RVA: 0x0004E0C4 File Offset: 0x0004C2C4
		protected override void StartCollection(ODataCollectionStart collectionStart)
		{
			string name = collectionStart.Name;
			if (name == null)
			{
				throw new ODataException(Strings.ODataAtomCollectionWriter_CollectionNameMustNotBeNull);
			}
			this.atomOutputContext.XmlWriter.WriteStartElement(name, this.atomCollectionSerializer.MessageWriterSettings.WriterBehavior.ODataNamespace);
			this.atomOutputContext.XmlWriter.WriteAttributeString("xmlns", "http://www.w3.org/2000/xmlns/", this.atomCollectionSerializer.MessageWriterSettings.WriterBehavior.ODataNamespace);
			this.atomCollectionSerializer.WriteDefaultNamespaceAttributes(ODataAtomSerializer.DefaultNamespaceFlags.ODataMetadata | ODataAtomSerializer.DefaultNamespaceFlags.GeoRss | ODataAtomSerializer.DefaultNamespaceFlags.Gml);
		}

		/// <summary>
		/// Finish writing a collection.
		/// </summary>
		// Token: 0x060014E9 RID: 5353 RVA: 0x0004E148 File Offset: 0x0004C348
		protected override void EndCollection()
		{
			this.atomOutputContext.XmlWriter.WriteEndElement();
		}

		/// <summary>
		/// Writes a collection item (either primitive or complex)
		/// </summary>
		/// <param name="item">The collection item to write.</param>
		/// <param name="expectedItemType">The expected type of the collection item or null if no expected item type exists.</param>
		// Token: 0x060014EA RID: 5354 RVA: 0x0004E15C File Offset: 0x0004C35C
		protected override void WriteCollectionItem(object item, IEdmTypeReference expectedItemType)
		{
			this.atomOutputContext.XmlWriter.WriteStartElement("element", this.atomCollectionSerializer.MessageWriterSettings.WriterBehavior.ODataNamespace);
			if (item == null)
			{
				ValidationUtils.ValidateNullCollectionItem(expectedItemType, this.atomOutputContext.MessageWriterSettings.WriterBehavior);
				this.atomOutputContext.XmlWriter.WriteAttributeString("null", "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata", "true");
			}
			else
			{
				ODataComplexValue odataComplexValue = item as ODataComplexValue;
				if (odataComplexValue != null)
				{
					this.atomCollectionSerializer.WriteComplexValue(odataComplexValue, expectedItemType, false, true, null, null, base.DuplicatePropertyNamesChecker, base.CollectionValidator, null, null, null);
					base.DuplicatePropertyNamesChecker.Clear();
				}
				else
				{
					this.atomCollectionSerializer.WritePrimitiveValue(item, base.CollectionValidator, expectedItemType, null);
				}
			}
			this.atomOutputContext.XmlWriter.WriteEndElement();
		}

		/// <summary>The output context to write to.</summary>
		// Token: 0x0400075D RID: 1885
		private readonly ODataAtomOutputContext atomOutputContext;

		/// <summary>The collection serializer to use for writing.</summary>
		// Token: 0x0400075E RID: 1886
		private readonly ODataAtomCollectionSerializer atomCollectionSerializer;
	}
}
