using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Json;

namespace Microsoft.Data.OData.VerboseJson
{
	/// <summary>
	/// Implementation of the OData input for Verbose JSON OData format.
	/// </summary>
	// Token: 0x02000238 RID: 568
	internal sealed class ODataVerboseJsonInputContext : ODataInputContext
	{
		/// <summary>Constructor.</summary>
		/// <param name="format">The format for this input context.</param>
		/// <param name="reader">The reader to read data from.</param>
		/// <param name="messageReaderSettings">Configuration settings of the OData reader.</param>
		/// <param name="version">The OData protocol version to be used for reading the payload.</param>
		/// <param name="readingResponse">true if reading a response message; otherwise false.</param>
		/// <param name="synchronous">true if the input should be read synchronously; false if it should be read asynchronously.</param>
		/// <param name="model">The model to use.</param>
		/// <param name="urlResolver">The optional URL resolver to perform custom URL resolution for URLs read from the payload.</param>
		// Token: 0x0600121E RID: 4638 RVA: 0x000448FC File Offset: 0x00042AFC
		internal ODataVerboseJsonInputContext(ODataFormat format, TextReader reader, ODataMessageReaderSettings messageReaderSettings, ODataVersion version, bool readingResponse, bool synchronous, IEdmModel model, IODataUrlResolver urlResolver)
			: base(format, messageReaderSettings, version, readingResponse, synchronous, model, urlResolver)
		{
			try
			{
				ExceptionUtils.CheckArgumentNotNull<ODataFormat>(format, "format");
				ExceptionUtils.CheckArgumentNotNull<ODataMessageReaderSettings>(messageReaderSettings, "messageReaderSettings");
				this.textReader = reader;
				if (base.UseServerFormatBehavior)
				{
					this.jsonReader = new PropertyDeduplicatingJsonReader(this.textReader, messageReaderSettings.MessageQuotas.MaxNestingDepth);
				}
				else
				{
					this.jsonReader = new BufferingJsonReader(this.textReader, "error", messageReaderSettings.MessageQuotas.MaxNestingDepth, ODataFormat.VerboseJson);
				}
			}
			catch (Exception ex)
			{
				if (ExceptionUtils.IsCatchableExceptionType(ex) && reader != null)
				{
					reader.Dispose();
				}
				throw;
			}
		}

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
		// Token: 0x0600121F RID: 4639 RVA: 0x000449AC File Offset: 0x00042BAC
		internal ODataVerboseJsonInputContext(ODataFormat format, Stream messageStream, Encoding encoding, ODataMessageReaderSettings messageReaderSettings, ODataVersion version, bool readingResponse, bool synchronous, IEdmModel model, IODataUrlResolver urlResolver)
			: this(format, ODataVerboseJsonInputContext.CreateTextReaderForMessageStreamConstructor(messageStream, encoding), messageReaderSettings, version, readingResponse, synchronous, model, urlResolver)
		{
		}

		/// <summary>
		/// Returns the <see cref="T:Microsoft.Data.OData.Json.BufferingJsonReader" /> which is to be used to read the content of the message.
		/// </summary>
		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06001220 RID: 4640 RVA: 0x000449D3 File Offset: 0x00042BD3
		internal BufferingJsonReader JsonReader
		{
			get
			{
				return this.jsonReader;
			}
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataReader" /> to read a feed.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to read entities for.</param>
		/// <param name="expectedBaseEntityType">The expected base entity type for the entries in the feed.</param>
		/// <returns>The newly created <see cref="T:Microsoft.Data.OData.ODataReader" />.</returns>
		// Token: 0x06001221 RID: 4641 RVA: 0x000449DB File Offset: 0x00042BDB
		internal override ODataReader CreateFeedReader(IEdmEntitySet entitySet, IEdmEntityType expectedBaseEntityType)
		{
			return this.CreateFeedReaderImplementation(entitySet, expectedBaseEntityType);
		}

		/// <summary>
		/// Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataReader" /> to read a feed.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to read entities for.</param>
		/// <param name="expectedBaseEntityType">The expected base entity type for the entries in the feed.</param>
		/// <returns>Task which when completed returns the newly created <see cref="T:Microsoft.Data.OData.ODataReader" />.</returns>
		// Token: 0x06001222 RID: 4642 RVA: 0x00044A08 File Offset: 0x00042C08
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
		// Token: 0x06001223 RID: 4643 RVA: 0x00044A41 File Offset: 0x00042C41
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
		// Token: 0x06001224 RID: 4644 RVA: 0x00044A6C File Offset: 0x00042C6C
		internal override Task<ODataReader> CreateEntryReaderAsync(IEdmEntitySet entitySet, IEdmEntityType expectedEntityType)
		{
			return TaskUtils.GetTaskForSynchronousOperation<ODataReader>(() => this.CreateEntryReaderImplementation(entitySet, expectedEntityType));
		}

		/// <summary>
		/// Create a <see cref="T:Microsoft.Data.OData.ODataCollectionReader" />.
		/// </summary>
		/// <param name="expectedItemTypeReference">The expected type reference for the items in the collection.</param>
		/// <returns>Newly create <see cref="T:Microsoft.Data.OData.ODataCollectionReader" />.</returns>
		// Token: 0x06001225 RID: 4645 RVA: 0x00044AA5 File Offset: 0x00042CA5
		internal override ODataCollectionReader CreateCollectionReader(IEdmTypeReference expectedItemTypeReference)
		{
			return this.CreateCollectionReaderImplementation(expectedItemTypeReference);
		}

		/// <summary>
		/// Asynchronously create a <see cref="T:Microsoft.Data.OData.ODataCollectionReader" />.
		/// </summary>
		/// <param name="expectedItemTypeReference">The expected type reference for the items in the collection.</param>
		/// <returns>Task which when completed returns the newly create <see cref="T:Microsoft.Data.OData.ODataCollectionReader" />.</returns>
		// Token: 0x06001226 RID: 4646 RVA: 0x00044ACC File Offset: 0x00042CCC
		internal override Task<ODataCollectionReader> CreateCollectionReaderAsync(IEdmTypeReference expectedItemTypeReference)
		{
			return TaskUtils.GetTaskForSynchronousOperation<ODataCollectionReader>(() => this.CreateCollectionReaderImplementation(expectedItemTypeReference));
		}

		/// <summary>
		/// Create a <see cref="T:Microsoft.Data.OData.ODataParameterReader" />.
		/// </summary>
		/// <param name="functionImport">The function import whose parameters are being read.</param>
		/// <returns>The newly created <see cref="T:Microsoft.Data.OData.ODataParameterReader" />.</returns>
		// Token: 0x06001227 RID: 4647 RVA: 0x00044AFE File Offset: 0x00042CFE
		internal override ODataParameterReader CreateParameterReader(IEdmFunctionImport functionImport)
		{
			ODataVerboseJsonInputContext.VerifyCanCreateParameterReader(functionImport);
			return this.CreateParameterReaderImplementation(functionImport);
		}

		/// <summary>
		/// Asynchronously create a <see cref="T:Microsoft.Data.OData.ODataParameterReader" />.
		/// </summary>
		/// <param name="functionImport">The function import whose parameters are being read.</param>
		/// <returns>Task which when completed returns the newly created <see cref="T:Microsoft.Data.OData.ODataParameterReader" />.</returns>
		// Token: 0x06001228 RID: 4648 RVA: 0x00044B28 File Offset: 0x00042D28
		internal override Task<ODataParameterReader> CreateParameterReaderAsync(IEdmFunctionImport functionImport)
		{
			ODataVerboseJsonInputContext.VerifyCanCreateParameterReader(functionImport);
			return TaskUtils.GetTaskForSynchronousOperation<ODataParameterReader>(() => this.CreateParameterReaderImplementation(functionImport));
		}

		/// <summary>
		/// Read a service document. 
		/// This method reads the service document from the input and returns 
		/// an <see cref="T:Microsoft.Data.OData.ODataWorkspace" /> that represents the read service document.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataWorkspace" /> representing the read service document.</returns>
		// Token: 0x06001229 RID: 4649 RVA: 0x00044B65 File Offset: 0x00042D65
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
		// Token: 0x0600122A RID: 4650 RVA: 0x00044B6D File Offset: 0x00042D6D
		internal override Task<ODataWorkspace> ReadServiceDocumentAsync()
		{
			return TaskUtils.GetTaskForSynchronousOperation<ODataWorkspace>(new Func<ODataWorkspace>(this.ReadServiceDocumentImplementation));
		}

		/// <summary>
		/// This method creates an reads the property from the input and 
		/// returns an <see cref="T:Microsoft.Data.OData.ODataProperty" /> representing the read property.
		/// </summary>
		/// <param name="property">The <see cref="T:Microsoft.Data.Edm.IEdmProperty" /> producing the property to be read.</param>
		/// <param name="expectedPropertyTypeReference">The expected type reference of the property to read.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataProperty" /> representing the read property.</returns>
		// Token: 0x0600122B RID: 4651 RVA: 0x00044B80 File Offset: 0x00042D80
		internal override ODataProperty ReadProperty(IEdmStructuralProperty property, IEdmTypeReference expectedPropertyTypeReference)
		{
			return this.ReadPropertyImplementation(property, expectedPropertyTypeReference);
		}

		/// <summary>
		/// Asynchronously read the property from the input and 
		/// return an <see cref="T:Microsoft.Data.OData.ODataProperty" /> representing the read property.
		/// </summary>
		/// <param name="property">The <see cref="T:Microsoft.Data.Edm.IEdmProperty" /> producing the property to be read.</param>
		/// <param name="expectedPropertyTypeReference">The expected type reference of the property to read.</param>
		/// <returns>Task which when completed returns an <see cref="T:Microsoft.Data.OData.ODataProperty" /> representing the read property.</returns>
		// Token: 0x0600122C RID: 4652 RVA: 0x00044BAC File Offset: 0x00042DAC
		internal override Task<ODataProperty> ReadPropertyAsync(IEdmStructuralProperty property, IEdmTypeReference expectedPropertyTypeReference)
		{
			return TaskUtils.GetTaskForSynchronousOperation<ODataProperty>(() => this.ReadPropertyImplementation(property, expectedPropertyTypeReference));
		}

		/// <summary>
		/// Read a top-level error.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataError" /> representing the read error.</returns>
		// Token: 0x0600122D RID: 4653 RVA: 0x00044BE5 File Offset: 0x00042DE5
		internal override ODataError ReadError()
		{
			return this.ReadErrorImplementation();
		}

		/// <summary>
		/// Asynchronously read a top-level error.
		/// </summary>
		/// <returns>Task which when completed returns an <see cref="T:Microsoft.Data.OData.ODataError" /> representing the read error.</returns>
		// Token: 0x0600122E RID: 4654 RVA: 0x00044BF5 File Offset: 0x00042DF5
		internal override Task<ODataError> ReadErrorAsync()
		{
			return TaskUtils.GetTaskForSynchronousOperation<ODataError>(() => this.ReadErrorImplementation());
		}

		/// <summary>
		/// Read a set of top-level entity reference links.
		/// </summary>
		/// <param name="navigationProperty">The navigation property for which to read the entity reference links.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLinks" /> representing the read links.</returns>
		// Token: 0x0600122F RID: 4655 RVA: 0x00044C08 File Offset: 0x00042E08
		internal override ODataEntityReferenceLinks ReadEntityReferenceLinks(IEdmNavigationProperty navigationProperty)
		{
			return this.ReadEntityReferenceLinksImplementation();
		}

		/// <summary>
		/// Asynchronously read a set of top-level entity reference links.
		/// </summary>
		/// <param name="navigationProperty">The navigation property for which to read the entity reference links.</param>
		/// <returns>Task which when completed returns an <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLinks" /> representing the read links.</returns>
		// Token: 0x06001230 RID: 4656 RVA: 0x00044C18 File Offset: 0x00042E18
		internal override Task<ODataEntityReferenceLinks> ReadEntityReferenceLinksAsync(IEdmNavigationProperty navigationProperty)
		{
			return TaskUtils.GetTaskForSynchronousOperation<ODataEntityReferenceLinks>(() => this.ReadEntityReferenceLinksImplementation());
		}

		/// <summary>
		/// Reads a top-level entity reference link.
		/// </summary>
		/// <param name="navigationProperty">The navigation property for which to read the entity reference link.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLink" /> representing the read entity reference link.</returns>
		// Token: 0x06001231 RID: 4657 RVA: 0x00044C2B File Offset: 0x00042E2B
		internal override ODataEntityReferenceLink ReadEntityReferenceLink(IEdmNavigationProperty navigationProperty)
		{
			return this.ReadEntityReferenceLinkImplementation();
		}

		/// <summary>
		/// Asynchronously read a top-level entity reference link.
		/// </summary>
		/// <param name="navigationProperty">The navigation property for which to read the entity reference link.</param>
		/// <returns>Task which when completed returns an <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLink" /> representing the read entity reference link.</returns>
		// Token: 0x06001232 RID: 4658 RVA: 0x00044C33 File Offset: 0x00042E33
		internal override Task<ODataEntityReferenceLink> ReadEntityReferenceLinkAsync(IEdmNavigationProperty navigationProperty)
		{
			return TaskUtils.GetCompletedTask<ODataEntityReferenceLink>(this.ReadEntityReferenceLinkImplementation());
		}

		/// <summary>
		/// Detects the payload kind(s) from the message stream.
		/// </summary>
		/// <returns>An enumerable of zero, one or more payload kinds that were detected from looking at the payload in the message stream.</returns>
		// Token: 0x06001233 RID: 4659 RVA: 0x00044C40 File Offset: 0x00042E40
		internal IEnumerable<ODataPayloadKind> DetectPayloadKind()
		{
			ODataVerboseJsonPayloadKindDetectionDeserializer odataVerboseJsonPayloadKindDetectionDeserializer = new ODataVerboseJsonPayloadKindDetectionDeserializer(this);
			return odataVerboseJsonPayloadKindDetectionDeserializer.DetectPayloadKind();
		}

		/// <summary>
		/// Disposes the input context.
		/// </summary>
		// Token: 0x06001234 RID: 4660 RVA: 0x00044C5C File Offset: 0x00042E5C
		protected override void DisposeImplementation()
		{
			try
			{
				if (this.textReader != null)
				{
					this.textReader.Dispose();
				}
			}
			finally
			{
				this.textReader = null;
				this.jsonReader = null;
			}
		}

		/// <summary>
		/// Helper method to create a TextReader over the message stream. This is needed by the constructor to dispose the message stream if the creation fails
		/// since this is called from the constructor in place where exception handling is not possible.
		/// </summary>
		/// <param name="messageStream">The stream to read data from.</param>
		/// <param name="encoding">The encoding to use to read the input.</param>
		/// <returns>The newly created text reader.</returns>
		// Token: 0x06001235 RID: 4661 RVA: 0x00044CA0 File Offset: 0x00042EA0
		private static TextReader CreateTextReaderForMessageStreamConstructor(Stream messageStream, Encoding encoding)
		{
			TextReader textReader;
			try
			{
				textReader = new StreamReader(messageStream, encoding);
			}
			catch (Exception ex)
			{
				if (ExceptionUtils.IsCatchableExceptionType(ex) && messageStream != null)
				{
					messageStream.Dispose();
				}
				throw;
			}
			return textReader;
		}

		/// <summary>
		/// Verifies that CreateParameterReader can be called.
		/// </summary>
		/// <param name="functionImport">The function import whose parameters are being read.</param>
		// Token: 0x06001236 RID: 4662 RVA: 0x00044CDC File Offset: 0x00042EDC
		private static void VerifyCanCreateParameterReader(IEdmFunctionImport functionImport)
		{
			if (functionImport == null)
			{
				throw new ArgumentNullException("functionImport", Strings.ODataJsonInputContext_FunctionImportCannotBeNullForCreateParameterReader("functionImport"));
			}
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataReader" /> to read a feed.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to read entities for.</param>
		/// <param name="expectedBaseEntityType">The expected base entity type for the entries in the feed.</param>
		/// <returns>The newly created <see cref="T:Microsoft.Data.OData.ODataReader" />.</returns>
		// Token: 0x06001237 RID: 4663 RVA: 0x00044CF6 File Offset: 0x00042EF6
		private ODataReader CreateFeedReaderImplementation(IEdmEntitySet entitySet, IEdmEntityType expectedBaseEntityType)
		{
			return new ODataVerboseJsonReader(this, entitySet, expectedBaseEntityType, true, null);
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataReader" /> to read an entry.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to read entities for.</param>
		/// <param name="expectedEntityType">The expected entity type for the entry to be read.</param>
		/// <returns>The newly created <see cref="T:Microsoft.Data.OData.ODataReader" />.</returns>
		// Token: 0x06001238 RID: 4664 RVA: 0x00044D02 File Offset: 0x00042F02
		private ODataReader CreateEntryReaderImplementation(IEdmEntitySet entitySet, IEdmEntityType expectedEntityType)
		{
			return new ODataVerboseJsonReader(this, entitySet, expectedEntityType, false, null);
		}

		/// <summary>
		/// Create a <see cref="T:Microsoft.Data.OData.ODataCollectionReader" />.
		/// </summary>
		/// <param name="expectedItemTypeReference">The expected type reference for the items in the collection.</param>
		/// <returns>Newly create <see cref="T:Microsoft.Data.OData.ODataCollectionReader" />.</returns>
		// Token: 0x06001239 RID: 4665 RVA: 0x00044D0E File Offset: 0x00042F0E
		private ODataCollectionReader CreateCollectionReaderImplementation(IEdmTypeReference expectedItemTypeReference)
		{
			return new ODataVerboseJsonCollectionReader(this, expectedItemTypeReference, null);
		}

		/// <summary>
		/// Create a <see cref="T:Microsoft.Data.OData.ODataParameterReader" />.
		/// </summary>
		/// <param name="functionImport">The function import whose parameters are being read.</param>
		/// <returns>The newly created <see cref="T:Microsoft.Data.OData.ODataParameterReader" />.</returns>
		// Token: 0x0600123A RID: 4666 RVA: 0x00044D18 File Offset: 0x00042F18
		private ODataParameterReader CreateParameterReaderImplementation(IEdmFunctionImport functionImport)
		{
			return new ODataVerboseJsonParameterReader(this, functionImport);
		}

		/// <summary>
		/// This method creates and reads the property from the input and 
		/// returns an <see cref="T:Microsoft.Data.OData.ODataProperty" /> representing the read property.
		/// </summary>
		/// <param name="Property">The <see cref="T:Microsoft.Data.Edm.IEdmProperty" /> producing the property to be read.</param>
		/// <param name="expectedPropertyTypeReference">The expected type reference of the property to read.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataProperty" /> representing the read property.</returns>
		// Token: 0x0600123B RID: 4667 RVA: 0x00044D24 File Offset: 0x00042F24
		private ODataProperty ReadPropertyImplementation(IEdmStructuralProperty Property, IEdmTypeReference expectedPropertyTypeReference)
		{
			ODataVerboseJsonPropertyAndValueDeserializer odataVerboseJsonPropertyAndValueDeserializer = new ODataVerboseJsonPropertyAndValueDeserializer(this);
			return odataVerboseJsonPropertyAndValueDeserializer.ReadTopLevelProperty(Property, expectedPropertyTypeReference);
		}

		/// <summary>
		/// Read a service document. 
		/// This method reads the service document from the input and returns 
		/// an <see cref="T:Microsoft.Data.OData.ODataWorkspace" /> that represents the read service document.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataWorkspace" /> representing the read service document.</returns>
		// Token: 0x0600123C RID: 4668 RVA: 0x00044D40 File Offset: 0x00042F40
		private ODataWorkspace ReadServiceDocumentImplementation()
		{
			ODataVerboseJsonServiceDocumentDeserializer odataVerboseJsonServiceDocumentDeserializer = new ODataVerboseJsonServiceDocumentDeserializer(this);
			return odataVerboseJsonServiceDocumentDeserializer.ReadServiceDocument();
		}

		/// <summary>
		/// Read a top-level error.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataError" /> representing the read error.</returns>
		// Token: 0x0600123D RID: 4669 RVA: 0x00044D5C File Offset: 0x00042F5C
		private ODataError ReadErrorImplementation()
		{
			ODataVerboseJsonErrorDeserializer odataVerboseJsonErrorDeserializer = new ODataVerboseJsonErrorDeserializer(this);
			return odataVerboseJsonErrorDeserializer.ReadTopLevelError();
		}

		/// <summary>
		/// Read a set of top-level entity reference links.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLinks" /> representing the read links.</returns>
		// Token: 0x0600123E RID: 4670 RVA: 0x00044D78 File Offset: 0x00042F78
		private ODataEntityReferenceLinks ReadEntityReferenceLinksImplementation()
		{
			ODataVerboseJsonEntityReferenceLinkDeserializer odataVerboseJsonEntityReferenceLinkDeserializer = new ODataVerboseJsonEntityReferenceLinkDeserializer(this);
			return odataVerboseJsonEntityReferenceLinkDeserializer.ReadEntityReferenceLinks();
		}

		/// <summary>
		/// Reads a top-level entity reference link - implementation of the actual functionality.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLink" /> representing the read entity reference link.</returns>
		// Token: 0x0600123F RID: 4671 RVA: 0x00044D94 File Offset: 0x00042F94
		private ODataEntityReferenceLink ReadEntityReferenceLinkImplementation()
		{
			ODataVerboseJsonEntityReferenceLinkDeserializer odataVerboseJsonEntityReferenceLinkDeserializer = new ODataVerboseJsonEntityReferenceLinkDeserializer(this);
			return odataVerboseJsonEntityReferenceLinkDeserializer.ReadEntityReferenceLink();
		}

		/// <summary>The text reader created for the input stream.</summary>
		/// <remarks>
		/// The ODataJsonInputContext instance owns the textReader instance and thus disposes it. 
		/// We further set this field to null when the input is disposed and use it for checks whether the instance has already been disposed.
		/// </remarks>
		// Token: 0x04000692 RID: 1682
		private TextReader textReader;

		/// <summary>The JSON reader to read from.</summary>
		// Token: 0x04000693 RID: 1683
		private BufferingJsonReader jsonReader;
	}
}
