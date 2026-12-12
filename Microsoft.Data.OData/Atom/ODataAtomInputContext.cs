using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Implementation of the OData input for ATOM OData format.
	/// </summary>
	// Token: 0x02000228 RID: 552
	internal sealed class ODataAtomInputContext : ODataInputContext
	{
		/// <summary>Constructor.</summary>
		/// <param name="format">The format for this input context.</param>
		/// <param name="messageStream">The stream to read data from.</param>
		/// <param name="encoding">The encoding to use to read the input.</param>
		/// <param name="messageReaderSettings">Configuration settings of the OData reader.</param>
		/// <param name="version">The OData protocol version to be used for reading the payload.</param>
		/// <param name="readingResponse">true if reading a response message; otherwise false.</param>
		/// <param name="synchronous">true if the input should be read synchronously; false if it should be read asynchronously.</param>
		/// <param name="model">The model to use.</param>
		/// <param name="urlResolver">The optional URL resolver to perform custom URL resolution for URLs read from the payload.</param>
		// Token: 0x06001148 RID: 4424 RVA: 0x00040DB8 File Offset: 0x0003EFB8
		internal ODataAtomInputContext(ODataFormat format, Stream messageStream, Encoding encoding, ODataMessageReaderSettings messageReaderSettings, ODataVersion version, bool readingResponse, bool synchronous, IEdmModel model, IODataUrlResolver urlResolver)
			: base(format, messageReaderSettings, version, readingResponse, synchronous, model, urlResolver)
		{
			try
			{
				ExceptionUtils.CheckArgumentNotNull<ODataFormat>(format, "format");
				ExceptionUtils.CheckArgumentNotNull<ODataMessageReaderSettings>(messageReaderSettings, "messageReaderSettings");
				this.baseXmlReader = ODataAtomReaderUtils.CreateXmlReader(messageStream, encoding, messageReaderSettings);
				this.xmlReader = new BufferingXmlReader(this.baseXmlReader, null, messageReaderSettings.BaseUri, base.UseServerFormatBehavior && base.Version < ODataVersion.V3, messageReaderSettings.MessageQuotas.MaxNestingDepth, messageReaderSettings.ReaderBehavior.ODataNamespace);
			}
			catch (Exception ex)
			{
				if (ExceptionUtils.IsCatchableExceptionType(ex) && messageStream != null)
				{
					messageStream.Dispose();
				}
				throw;
			}
		}

		/// <summary>
		/// Returns the <see cref="T:Microsoft.Data.OData.Atom.BufferingXmlReader" /> which is to be used to read the content of the message.
		/// </summary>
		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06001149 RID: 4425 RVA: 0x00040E6C File Offset: 0x0003F06C
		internal BufferingXmlReader XmlReader
		{
			get
			{
				return this.xmlReader;
			}
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataReader" /> to read a feed.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to read entities for.</param>
		/// <param name="expectedBaseEntityType">The expected base type for the entries in the feed.</param>
		/// <returns>The newly created <see cref="T:Microsoft.Data.OData.ODataReader" />.</returns>
		// Token: 0x0600114A RID: 4426 RVA: 0x00040E74 File Offset: 0x0003F074
		internal override ODataReader CreateFeedReader(IEdmEntitySet entitySet, IEdmEntityType expectedBaseEntityType)
		{
			return this.CreateFeedReaderImplementation(entitySet, expectedBaseEntityType);
		}

		/// <summary>
		/// Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataReader" /> to read a feed.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to read entities for.</param>
		/// <param name="expectedBaseEntityType">The expected base type for the entries in the feed.</param>
		/// <returns>Task which when completed returns the newly created <see cref="T:Microsoft.Data.OData.ODataReader" />.</returns>
		// Token: 0x0600114B RID: 4427 RVA: 0x00040EA0 File Offset: 0x0003F0A0
		internal override Task<ODataReader> CreateFeedReaderAsync(IEdmEntitySet entitySet, IEdmEntityType expectedBaseEntityType)
		{
			return TaskUtils.GetTaskForSynchronousOperation<ODataReader>(() => this.CreateFeedReaderImplementation(entitySet, expectedBaseEntityType));
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataReader" /> to read an entry.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to read entities for.</param>
		/// <param name="expectedEntityType">The expected entity type for the entry to be read.</param>
		/// <returns>The newly created <see cref="T:Microsoft.Data.OData.ODataReader" />.</returns>
		// Token: 0x0600114C RID: 4428 RVA: 0x00040ED9 File Offset: 0x0003F0D9
		internal override ODataReader CreateEntryReader(IEdmEntitySet entitySet, IEdmEntityType expectedEntityType)
		{
			return this.CreateEntryReaderImplementation(entitySet, expectedEntityType);
		}

		/// <summary>
		/// Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataReader" /> to read an entry.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to read entities for.</param>
		/// <param name="expectedEntityType">The expected entity type for the entry to be read.</param>
		/// <returns>Task which when completed returns the newly created <see cref="T:Microsoft.Data.OData.ODataReader" />.</returns>
		// Token: 0x0600114D RID: 4429 RVA: 0x00040F04 File Offset: 0x0003F104
		internal override Task<ODataReader> CreateEntryReaderAsync(IEdmEntitySet entitySet, IEdmEntityType expectedEntityType)
		{
			return TaskUtils.GetTaskForSynchronousOperation<ODataReader>(() => this.CreateEntryReaderImplementation(entitySet, expectedEntityType));
		}

		/// <summary>
		/// Create a <see cref="T:Microsoft.Data.OData.ODataCollectionReader" />.
		/// </summary>
		/// <param name="expectedItemTypeReference">The expected type reference for the items in the collection.</param>
		/// <returns>Newly create <see cref="T:Microsoft.Data.OData.ODataCollectionReader" />.</returns>
		// Token: 0x0600114E RID: 4430 RVA: 0x00040F3D File Offset: 0x0003F13D
		internal override ODataCollectionReader CreateCollectionReader(IEdmTypeReference expectedItemTypeReference)
		{
			return this.CreateCollectionReaderImplementation(expectedItemTypeReference);
		}

		/// <summary>
		/// Asynchronously create a <see cref="T:Microsoft.Data.OData.ODataCollectionReader" />.
		/// </summary>
		/// <param name="expectedItemTypeReference">The expected type reference for the items in the collection.</param>
		/// <returns>Task which when completed returns the newly create <see cref="T:Microsoft.Data.OData.ODataCollectionReader" />.</returns>
		// Token: 0x0600114F RID: 4431 RVA: 0x00040F64 File Offset: 0x0003F164
		internal override Task<ODataCollectionReader> CreateCollectionReaderAsync(IEdmTypeReference expectedItemTypeReference)
		{
			return TaskUtils.GetTaskForSynchronousOperation<ODataCollectionReader>(() => this.CreateCollectionReaderImplementation(expectedItemTypeReference));
		}

		/// <summary>
		/// Read a service document. 
		/// This method reads the service document from the input and returns 
		/// an <see cref="T:Microsoft.Data.OData.ODataWorkspace" /> that represents the read service document.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataWorkspace" /> representing the read service document.</returns>
		// Token: 0x06001150 RID: 4432 RVA: 0x00040F96 File Offset: 0x0003F196
		internal override ODataWorkspace ReadServiceDocument()
		{
			return this.ReadServiceDocumentImplementation();
		}

		/// <summary>
		/// Asynchronously read a service document. 
		/// This method reads the service document from the input and returns 
		/// an <see cref="T:Microsoft.Data.OData.ODataWorkspace" /> that represents the read service document.
		/// </summary>
		/// <returns>Task which when completed returns an <see cref="T:Microsoft.Data.OData.ODataWorkspace" /> representing the read service document.</returns>
		// Token: 0x06001151 RID: 4433 RVA: 0x00040FA6 File Offset: 0x0003F1A6
		internal override Task<ODataWorkspace> ReadServiceDocumentAsync()
		{
			return TaskUtils.GetTaskForSynchronousOperation<ODataWorkspace>(() => this.ReadServiceDocumentImplementation());
		}

		/// <summary>
		/// This method creates an reads the property from the input and 
		/// returns an <see cref="T:Microsoft.Data.OData.ODataProperty" /> representing the read property.
		/// </summary>
		/// <param name="property">The <see cref="T:Microsoft.Data.Edm.IEdmProperty" /> producing the property to be read.</param>
		/// <param name="expectedPropertyTypeReference">The expected type reference of the property to read.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataProperty" /> representing the read property.</returns>
		// Token: 0x06001152 RID: 4434 RVA: 0x00040FB9 File Offset: 0x0003F1B9
		internal override ODataProperty ReadProperty(IEdmStructuralProperty property, IEdmTypeReference expectedPropertyTypeReference)
		{
			return this.ReadPropertyImplementation(property, expectedPropertyTypeReference);
		}

		/// <summary>
		/// Asynchronously read the property from the input and 
		/// return an <see cref="T:Microsoft.Data.OData.ODataProperty" /> representing the read property.
		/// </summary>
		/// <param name="property">The <see cref="T:Microsoft.Data.Edm.IEdmProperty" /> or <see cref="T:Microsoft.Data.Edm.IEdmFunctionImport" /> producing the property to be read.</param>
		/// <param name="expectedPropertyTypeReference">The expected type reference of the property to read.</param>
		/// <returns>Task which when completed returns an <see cref="T:Microsoft.Data.OData.ODataProperty" /> representing the read property.</returns>
		// Token: 0x06001153 RID: 4435 RVA: 0x00040FE4 File Offset: 0x0003F1E4
		internal override Task<ODataProperty> ReadPropertyAsync(IEdmStructuralProperty property, IEdmTypeReference expectedPropertyTypeReference)
		{
			return TaskUtils.GetTaskForSynchronousOperation<ODataProperty>(() => this.ReadPropertyImplementation(property, expectedPropertyTypeReference));
		}

		/// <summary>
		/// Read a top-level error.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataError" /> representing the read error.</returns>
		// Token: 0x06001154 RID: 4436 RVA: 0x0004101D File Offset: 0x0003F21D
		internal override ODataError ReadError()
		{
			return this.ReadErrorImplementation();
		}

		/// <summary>
		/// Asynchronously read a top-level error.
		/// </summary>
		/// <returns>Task which when completed returns an <see cref="T:Microsoft.Data.OData.ODataError" /> representing the read error.</returns>
		// Token: 0x06001155 RID: 4437 RVA: 0x0004102D File Offset: 0x0003F22D
		internal override Task<ODataError> ReadErrorAsync()
		{
			return TaskUtils.GetTaskForSynchronousOperation<ODataError>(() => this.ReadErrorImplementation());
		}

		/// <summary>
		/// Read a set of top-level entity reference links.
		/// </summary>
		/// <param name="navigationProperty">The navigation property for which to read the entity reference links.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLinks" /> representing the read links.</returns>
		// Token: 0x06001156 RID: 4438 RVA: 0x00041040 File Offset: 0x0003F240
		internal override ODataEntityReferenceLinks ReadEntityReferenceLinks(IEdmNavigationProperty navigationProperty)
		{
			return this.ReadEntityReferenceLinksImplementation();
		}

		/// <summary>
		/// Asynchronously read a set of top-level entity reference links.
		/// </summary>
		/// <param name="navigationProperty">The navigation property for which to read the entity reference links.</param>
		/// <returns>Task which when completed returns an <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLinks" /> representing the read links.</returns>
		// Token: 0x06001157 RID: 4439 RVA: 0x00041048 File Offset: 0x0003F248
		internal override Task<ODataEntityReferenceLinks> ReadEntityReferenceLinksAsync(IEdmNavigationProperty navigationProperty)
		{
			return TaskUtils.GetCompletedTask<ODataEntityReferenceLinks>(this.ReadEntityReferenceLinksImplementation());
		}

		/// <summary>
		/// Reads a top-level entity reference link.
		/// </summary>
		/// <param name="navigationProperty">The navigation property for which to read the entity reference link.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLink" /> representing the read entity reference link.</returns>
		// Token: 0x06001158 RID: 4440 RVA: 0x00041055 File Offset: 0x0003F255
		internal override ODataEntityReferenceLink ReadEntityReferenceLink(IEdmNavigationProperty navigationProperty)
		{
			return this.ReadEntityReferenceLinkImplementation();
		}

		/// <summary>
		/// Asynchronously read a top-level entity reference link.
		/// </summary>
		/// <param name="navigationProperty">The navigation property for which to read the entity reference link.</param>
		/// <returns>Task which when completed returns an <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLink" /> representing the read entity reference link.</returns>
		// Token: 0x06001159 RID: 4441 RVA: 0x0004105D File Offset: 0x0003F25D
		internal override Task<ODataEntityReferenceLink> ReadEntityReferenceLinkAsync(IEdmNavigationProperty navigationProperty)
		{
			return TaskUtils.GetCompletedTask<ODataEntityReferenceLink>(this.ReadEntityReferenceLinkImplementation());
		}

		/// <summary>
		/// Detects the payload kind(s) of the payload.
		/// </summary>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>An enumerable of zero or more payload kinds depending on what payload kinds were detected.</returns>
		// Token: 0x0600115A RID: 4442 RVA: 0x0004106C File Offset: 0x0003F26C
		internal IEnumerable<ODataPayloadKind> DetectPayloadKind(ODataPayloadKindDetectionInfo detectionInfo)
		{
			ODataAtomPayloadKindDetectionDeserializer odataAtomPayloadKindDetectionDeserializer = new ODataAtomPayloadKindDetectionDeserializer(this);
			return odataAtomPayloadKindDetectionDeserializer.DetectPayloadKind(detectionInfo);
		}

		/// <summary>
		/// Initializes the ability to use customization readers.
		/// </summary>
		/// <remarks>
		/// This needs to be called before any of the reader customization functionality is used.
		/// </remarks>
		// Token: 0x0600115B RID: 4443 RVA: 0x00041087 File Offset: 0x0003F287
		internal void InitializeReaderCustomization()
		{
			this.xmlCustomizationReaders = new Stack<BufferingXmlReader>();
			this.xmlCustomizationReaders.Push(this.xmlReader);
		}

		/// <summary>
		/// Pushes a reader on the top of the customization stack.
		/// </summary>
		/// <param name="customXmlReader">The reader to push.</param>
		/// <param name="xmlBaseUri">The xml:base URI to use as the base uri for all of the payload read from that reader.</param>
		// Token: 0x0600115C RID: 4444 RVA: 0x000410A8 File Offset: 0x0003F2A8
		internal void PushCustomReader(XmlReader customXmlReader, Uri xmlBaseUri)
		{
			if (!object.ReferenceEquals(this.xmlReader, customXmlReader))
			{
				BufferingXmlReader bufferingXmlReader = new BufferingXmlReader(customXmlReader, xmlBaseUri, base.MessageReaderSettings.BaseUri, false, base.MessageReaderSettings.MessageQuotas.MaxNestingDepth, base.MessageReaderSettings.ReaderBehavior.ODataNamespace);
				this.xmlCustomizationReaders.Push(bufferingXmlReader);
				this.xmlReader = bufferingXmlReader;
				return;
			}
			this.xmlCustomizationReaders.Push(this.xmlReader);
		}

		/// <summary>
		/// Pops a reader from the top of the customization stack.
		/// </summary>
		/// <returns>The popped reader, the one which was on the top of the stack before the operation.</returns>
		// Token: 0x0600115D RID: 4445 RVA: 0x0004111C File Offset: 0x0003F31C
		internal BufferingXmlReader PopCustomReader()
		{
			BufferingXmlReader bufferingXmlReader = this.xmlCustomizationReaders.Pop();
			this.xmlReader = this.xmlCustomizationReaders.Peek();
			return bufferingXmlReader;
		}

		/// <summary>
		/// Disposes the input context.
		/// </summary>
		// Token: 0x0600115E RID: 4446 RVA: 0x00041148 File Offset: 0x0003F348
		protected override void DisposeImplementation()
		{
			try
			{
				if (this.baseXmlReader != null)
				{
					((IDisposable)this.baseXmlReader).Dispose();
				}
			}
			finally
			{
				this.baseXmlReader = null;
				this.xmlReader = null;
			}
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataReader" /> to read a feed.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to read entities for.</param>
		/// <param name="expectedBaseEntityType">The expected base type for the entries in the feed.</param>
		/// <returns>The newly created <see cref="T:Microsoft.Data.OData.ODataReader" />.</returns>
		// Token: 0x0600115F RID: 4447 RVA: 0x0004118C File Offset: 0x0003F38C
		private ODataReader CreateFeedReaderImplementation(IEdmEntitySet entitySet, IEdmEntityType expectedBaseEntityType)
		{
			return new ODataAtomReader(this, entitySet, expectedBaseEntityType, true);
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataReader" /> to read an entry.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to read entities for.</param>
		/// <param name="expectedEntityType">The expected entity type for the entry to be read.</param>
		/// <returns>The newly created <see cref="T:Microsoft.Data.OData.ODataReader" />.</returns>
		// Token: 0x06001160 RID: 4448 RVA: 0x00041197 File Offset: 0x0003F397
		private ODataReader CreateEntryReaderImplementation(IEdmEntitySet entitySet, IEdmEntityType expectedEntityType)
		{
			return new ODataAtomReader(this, entitySet, expectedEntityType, false);
		}

		/// <summary>
		/// Create a <see cref="T:Microsoft.Data.OData.ODataCollectionReader" />.
		/// </summary>
		/// <param name="expectedItemTypeReference">The expected type reference for the items in the collection.</param>
		/// <returns>Newly create <see cref="T:Microsoft.Data.OData.ODataCollectionReader" />.</returns>
		// Token: 0x06001161 RID: 4449 RVA: 0x000411A2 File Offset: 0x0003F3A2
		private ODataCollectionReader CreateCollectionReaderImplementation(IEdmTypeReference expectedItemTypeReference)
		{
			return new ODataAtomCollectionReader(this, expectedItemTypeReference);
		}

		/// <summary>
		/// This method creates and reads the property from the input and 
		/// returns an <see cref="T:Microsoft.Data.OData.ODataProperty" /> representing the read property.
		/// </summary>
		/// <param name="property">The <see cref="T:Microsoft.Data.Edm.IEdmProperty" /> producing the property to be read.</param>
		/// <param name="expectedPropertyTypeReference">The expected type reference of the property to read.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataProperty" /> representing the read property.</returns>
		// Token: 0x06001162 RID: 4450 RVA: 0x000411AC File Offset: 0x0003F3AC
		private ODataProperty ReadPropertyImplementation(IEdmStructuralProperty property, IEdmTypeReference expectedPropertyTypeReference)
		{
			ODataAtomPropertyAndValueDeserializer odataAtomPropertyAndValueDeserializer = new ODataAtomPropertyAndValueDeserializer(this);
			return odataAtomPropertyAndValueDeserializer.ReadTopLevelProperty(property, expectedPropertyTypeReference);
		}

		/// <summary>
		/// This methods creates and reads a service document from the input and returns 
		/// an <see cref="T:Microsoft.Data.OData.ODataWorkspace" /> representing the service document.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataWorkspace" /> representing the service document.</returns>
		// Token: 0x06001163 RID: 4451 RVA: 0x000411C8 File Offset: 0x0003F3C8
		private ODataWorkspace ReadServiceDocumentImplementation()
		{
			ODataAtomServiceDocumentDeserializer odataAtomServiceDocumentDeserializer = new ODataAtomServiceDocumentDeserializer(this);
			return odataAtomServiceDocumentDeserializer.ReadServiceDocument();
		}

		/// <summary>
		/// Read a top-level error.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataError" /> representing the read error.</returns>
		// Token: 0x06001164 RID: 4452 RVA: 0x000411E4 File Offset: 0x0003F3E4
		private ODataError ReadErrorImplementation()
		{
			ODataAtomErrorDeserializer odataAtomErrorDeserializer = new ODataAtomErrorDeserializer(this);
			return odataAtomErrorDeserializer.ReadTopLevelError();
		}

		/// <summary>
		/// Reads top-level entity reference links.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLink" /> representing the read entity reference link.</returns>
		// Token: 0x06001165 RID: 4453 RVA: 0x00041200 File Offset: 0x0003F400
		private ODataEntityReferenceLinks ReadEntityReferenceLinksImplementation()
		{
			ODataAtomEntityReferenceLinkDeserializer odataAtomEntityReferenceLinkDeserializer = new ODataAtomEntityReferenceLinkDeserializer(this);
			return odataAtomEntityReferenceLinkDeserializer.ReadEntityReferenceLinks();
		}

		/// <summary>
		/// Reads a top-level entity reference link.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLink" /> representing the read entity reference link.</returns>
		// Token: 0x06001166 RID: 4454 RVA: 0x0004121C File Offset: 0x0003F41C
		private ODataEntityReferenceLink ReadEntityReferenceLinkImplementation()
		{
			ODataAtomEntityReferenceLinkDeserializer odataAtomEntityReferenceLinkDeserializer = new ODataAtomEntityReferenceLinkDeserializer(this);
			return odataAtomEntityReferenceLinkDeserializer.ReadEntityReferenceLink();
		}

		/// <summary>The XML reader used to parse the input.</summary>
		/// <remarks>Do not use this to actually read the input, instead use the xmlReader.</remarks>
		// Token: 0x0400065E RID: 1630
		private XmlReader baseXmlReader;

		/// <summary>The XML reader to read from.</summary>
		/// <remarks>If entry XML customization is used this is the reader for the current entry.</remarks>
		// Token: 0x0400065F RID: 1631
		private BufferingXmlReader xmlReader;

		/// <summary>A stack used to track XML customization readers.</summary>
		/// <remarks>
		/// At the beginning the base reader is pushed to the stack.
		/// Each non-null entry has an item on this stack.
		/// If the XML customization was used for a given entry the reader returned by the customization will be pushed to the stack for it.
		/// This is only used from ODataAtomReader, other readers don't use this.
		/// </remarks>
		// Token: 0x04000660 RID: 1632
		private Stack<BufferingXmlReader> xmlCustomizationReaders;
	}
}
