using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Json;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// Implementation of the OData input for JsonLight OData format.
	/// </summary>
	// Token: 0x02000194 RID: 404
	internal sealed class ODataJsonLightInputContext : ODataInputContext
	{
		/// <summary>Constructor.</summary>
		/// <param name="format">The format for this input context.</param>
		/// <param name="messageStream">The stream to read data from.</param>
		/// <param name="contentType">The content type of the message to read.</param>
		/// <param name="encoding">The encoding to use to read the input.</param>
		/// <param name="messageReaderSettings">Configuration settings of the OData reader.</param>
		/// <param name="version">The OData protocol version to be used for reading the payload.</param>
		/// <param name="readingResponse">true if reading a response message; otherwise false.</param>
		/// <param name="synchronous">true if the input should be read synchronously; false if it should be read asynchronously.</param>
		/// <param name="model">The model to use.</param>
		/// <param name="urlResolver">The optional URL resolver to perform custom URL resolution for URLs read from the payload.</param>
		/// <param name="payloadKindDetectionState">JSON Ligth specific state stored during payload kind detection (or null if no payload kind detection happened).</param>
		// Token: 0x06000BD0 RID: 3024 RVA: 0x00029668 File Offset: 0x00027868
		internal ODataJsonLightInputContext(ODataFormat format, Stream messageStream, MediaType contentType, Encoding encoding, ODataMessageReaderSettings messageReaderSettings, ODataVersion version, bool readingResponse, bool synchronous, IEdmModel model, IODataUrlResolver urlResolver, ODataJsonLightPayloadKindDetectionState payloadKindDetectionState)
			: this(format, ODataJsonLightInputContext.CreateTextReaderForMessageStreamConstructor(messageStream, encoding), contentType, messageReaderSettings, version, readingResponse, synchronous, model, urlResolver, payloadKindDetectionState)
		{
		}

		/// <summary>Constructor.</summary>
		/// <param name="format">The format for this input context.</param>
		/// <param name="reader">The reader to use.</param>
		/// <param name="contentType">The content type of the message to read.</param>
		/// <param name="messageReaderSettings">Configuration settings of the OData reader.</param>
		/// <param name="version">The OData protocol version to be used for reading the payload.</param>
		/// <param name="readingResponse">true if reading a response message; otherwise false.</param>
		/// <param name="synchronous">true if the input should be read synchronously; false if it should be read asynchronously.</param>
		/// <param name="model">The model to use.</param>
		/// <param name="urlResolver">The optional URL resolver to perform custom URL resolution for URLs read from the payload.</param>
		/// <param name="payloadKindDetectionState">JSON Ligth specific state stored during payload kind detection (or null if no payload kind detection happened).</param>
		// Token: 0x06000BD1 RID: 3025 RVA: 0x00029694 File Offset: 0x00027894
		internal ODataJsonLightInputContext(ODataFormat format, TextReader reader, MediaType contentType, ODataMessageReaderSettings messageReaderSettings, ODataVersion version, bool readingResponse, bool synchronous, IEdmModel model, IODataUrlResolver urlResolver, ODataJsonLightPayloadKindDetectionState payloadKindDetectionState)
			: base(format, messageReaderSettings, version, readingResponse, synchronous, model, urlResolver)
		{
			try
			{
				ExceptionUtils.CheckArgumentNotNull<ODataFormat>(format, "format");
				ExceptionUtils.CheckArgumentNotNull<ODataMessageReaderSettings>(messageReaderSettings, "messageReaderSettings");
			}
			catch (ArgumentNullException)
			{
				reader.Dispose();
				throw;
			}
			try
			{
				this.textReader = reader;
				if (contentType.HasStreamingSetToTrue())
				{
					this.jsonReader = new BufferingJsonReader(this.textReader, "odata.error", messageReaderSettings.MessageQuotas.MaxNestingDepth, ODataFormat.Json);
				}
				else
				{
					this.jsonReader = new ReorderingJsonReader(this.textReader, messageReaderSettings.MessageQuotas.MaxNestingDepth);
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
			this.payloadKindDetectionState = payloadKindDetectionState;
		}

		/// <summary>
		/// Returns the <see cref="T:Microsoft.Data.OData.Json.BufferingJsonReader" /> which is to be used to read the content of the message.
		/// </summary>
		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000BD2 RID: 3026 RVA: 0x00029768 File Offset: 0x00027968
		internal BufferingJsonReader JsonReader
		{
			get
			{
				return this.jsonReader;
			}
		}

		/// <summary>
		/// JSON Light specific state stored during payload kind detection.
		/// </summary>
		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000BD3 RID: 3027 RVA: 0x00029770 File Offset: 0x00027970
		internal ODataJsonLightPayloadKindDetectionState PayloadKindDetectionState
		{
			get
			{
				return this.payloadKindDetectionState;
			}
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataReader" /> to read a feed.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to read entities for.</param>
		/// <param name="expectedBaseEntityType">The expected base entity type for the entries in the feed.</param>
		/// <returns>The newly created <see cref="T:Microsoft.Data.OData.ODataReader" />.</returns>
		// Token: 0x06000BD4 RID: 3028 RVA: 0x00029778 File Offset: 0x00027978
		internal override ODataReader CreateFeedReader(IEdmEntitySet entitySet, IEdmEntityType expectedBaseEntityType)
		{
			this.VerifyCanCreateODataReader(entitySet, expectedBaseEntityType);
			return this.CreateFeedReaderImplementation(entitySet, expectedBaseEntityType);
		}

		/// <summary>
		/// Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataReader" /> to read a feed.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to read entities for.</param>
		/// <param name="expectedBaseEntityType">The expected base entity type for the entries in the feed.</param>
		/// <returns>Task which when completed returns the newly created <see cref="T:Microsoft.Data.OData.ODataReader" />.</returns>
		// Token: 0x06000BD5 RID: 3029 RVA: 0x000297AC File Offset: 0x000279AC
		internal override Task<ODataReader> CreateFeedReaderAsync(IEdmEntitySet entitySet, IEdmEntityType expectedBaseEntityType)
		{
			this.VerifyCanCreateODataReader(entitySet, expectedBaseEntityType);
			return TaskUtils.GetTaskForSynchronousOperation<ODataReader>(() => this.CreateFeedReaderImplementation(entitySet, expectedBaseEntityType));
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataReader" /> to read an entry.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to read entities for.</param>
		/// <param name="expectedEntityType">The expected entity type for the entry to be read.</param>
		/// <returns>The newly created <see cref="T:Microsoft.Data.OData.ODataReader" />.</returns>
		// Token: 0x06000BD6 RID: 3030 RVA: 0x000297F7 File Offset: 0x000279F7
		internal override ODataReader CreateEntryReader(IEdmEntitySet entitySet, IEdmEntityType expectedEntityType)
		{
			this.VerifyCanCreateODataReader(entitySet, expectedEntityType);
			return this.CreateEntryReaderImplementation(entitySet, expectedEntityType);
		}

		/// <summary>
		/// Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataReader" /> to read an entry.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to read entities for.</param>
		/// <param name="expectedEntityType">The expected entity type for the entry to be read.</param>
		/// <returns>Task which when completed returns the newly created <see cref="T:Microsoft.Data.OData.ODataReader" />.</returns>
		// Token: 0x06000BD7 RID: 3031 RVA: 0x0002982C File Offset: 0x00027A2C
		internal override Task<ODataReader> CreateEntryReaderAsync(IEdmEntitySet entitySet, IEdmEntityType expectedEntityType)
		{
			this.VerifyCanCreateODataReader(entitySet, expectedEntityType);
			return TaskUtils.GetTaskForSynchronousOperation<ODataReader>(() => this.CreateEntryReaderImplementation(entitySet, expectedEntityType));
		}

		/// <summary>
		/// Create a <see cref="T:Microsoft.Data.OData.ODataCollectionReader" />.
		/// </summary>
		/// <param name="expectedItemTypeReference">The expected type reference for the items in the collection.</param>
		/// <returns>Newly create <see cref="T:Microsoft.Data.OData.ODataCollectionReader" />.</returns>
		// Token: 0x06000BD8 RID: 3032 RVA: 0x00029877 File Offset: 0x00027A77
		internal override ODataCollectionReader CreateCollectionReader(IEdmTypeReference expectedItemTypeReference)
		{
			this.VerifyCanCreateCollectionReader(expectedItemTypeReference);
			return this.CreateCollectionReaderImplementation(expectedItemTypeReference);
		}

		/// <summary>
		/// Asynchronously create a <see cref="T:Microsoft.Data.OData.ODataCollectionReader" />.
		/// </summary>
		/// <param name="expectedItemTypeReference">The expected type reference for the items in the collection.</param>
		/// <returns>Task which when completed returns the newly create <see cref="T:Microsoft.Data.OData.ODataCollectionReader" />.</returns>
		// Token: 0x06000BD9 RID: 3033 RVA: 0x000298A4 File Offset: 0x00027AA4
		internal override Task<ODataCollectionReader> CreateCollectionReaderAsync(IEdmTypeReference expectedItemTypeReference)
		{
			this.VerifyCanCreateCollectionReader(expectedItemTypeReference);
			return TaskUtils.GetTaskForSynchronousOperation<ODataCollectionReader>(() => this.CreateCollectionReaderImplementation(expectedItemTypeReference));
		}

		/// <summary>
		/// Create a <see cref="T:Microsoft.Data.OData.ODataParameterReader" />.
		/// </summary>
		/// <param name="functionImport">The function import whose parameters are being read.</param>
		/// <returns>The newly created <see cref="T:Microsoft.Data.OData.ODataParameterReader" />.</returns>
		// Token: 0x06000BDA RID: 3034 RVA: 0x000298E2 File Offset: 0x00027AE2
		internal override ODataParameterReader CreateParameterReader(IEdmFunctionImport functionImport)
		{
			this.VerifyCanCreateParameterReader(functionImport);
			return this.CreateParameterReaderImplementation(functionImport);
		}

		/// <summary>
		/// Asynchronously create a <see cref="T:Microsoft.Data.OData.ODataParameterReader" />.
		/// </summary>
		/// <param name="functionImport">The function import whose parameters are being read.</param>
		/// <returns>Task which when completed returns the newly created <see cref="T:Microsoft.Data.OData.ODataParameterReader" />.</returns>
		// Token: 0x06000BDB RID: 3035 RVA: 0x00029910 File Offset: 0x00027B10
		internal override Task<ODataParameterReader> CreateParameterReaderAsync(IEdmFunctionImport functionImport)
		{
			this.VerifyCanCreateParameterReader(functionImport);
			return TaskUtils.GetTaskForSynchronousOperation<ODataParameterReader>(() => this.CreateParameterReaderImplementation(functionImport));
		}

		/// <summary>
		/// Read a service document. 
		/// This method reads the service document from the input and returns 
		/// an <see cref="T:Microsoft.Data.OData.ODataWorkspace" /> that represents the read service document.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataWorkspace" /> representing the read service document.</returns>
		// Token: 0x06000BDC RID: 3036 RVA: 0x00029950 File Offset: 0x00027B50
		internal override ODataWorkspace ReadServiceDocument()
		{
			ODataJsonLightServiceDocumentDeserializer odataJsonLightServiceDocumentDeserializer = new ODataJsonLightServiceDocumentDeserializer(this);
			return odataJsonLightServiceDocumentDeserializer.ReadServiceDocument();
		}

		/// <summary>
		/// Asynchronously read a service document. 
		/// This method reads the service document from the input and returns 
		/// an <see cref="T:Microsoft.Data.OData.ODataWorkspace" /> that represents the read service document.
		/// </summary>
		/// <returns>Task which when completed returns an <see cref="T:Microsoft.Data.OData.ODataWorkspace" /> representing the read service document.</returns>
		// Token: 0x06000BDD RID: 3037 RVA: 0x0002996C File Offset: 0x00027B6C
		internal override Task<ODataWorkspace> ReadServiceDocumentAsync()
		{
			ODataJsonLightServiceDocumentDeserializer odataJsonLightServiceDocumentDeserializer = new ODataJsonLightServiceDocumentDeserializer(this);
			return odataJsonLightServiceDocumentDeserializer.ReadServiceDocumentAsync();
		}

		/// <summary>
		/// This method creates an reads the property from the input and 
		/// returns an <see cref="T:Microsoft.Data.OData.ODataProperty" /> representing the read property.
		/// </summary>
		/// <param name="property">The <see cref="T:Microsoft.Data.Edm.IEdmProperty" /> producing the property to be read.</param>
		/// <param name="expectedPropertyTypeReference">The expected type reference of the property to read.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataProperty" /> representing the read property.</returns>
		// Token: 0x06000BDE RID: 3038 RVA: 0x00029988 File Offset: 0x00027B88
		internal override ODataProperty ReadProperty(IEdmStructuralProperty property, IEdmTypeReference expectedPropertyTypeReference)
		{
			this.VerifyCanReadProperty();
			ODataJsonLightPropertyAndValueDeserializer odataJsonLightPropertyAndValueDeserializer = new ODataJsonLightPropertyAndValueDeserializer(this);
			return odataJsonLightPropertyAndValueDeserializer.ReadTopLevelProperty(expectedPropertyTypeReference);
		}

		/// <summary>
		/// Asynchronously read the property from the input and 
		/// return an <see cref="T:Microsoft.Data.OData.ODataProperty" /> representing the read property.
		/// </summary>
		/// <param name="property">The <see cref="T:Microsoft.Data.Edm.IEdmProperty" /> producing the property to be read.</param>
		/// <param name="expectedPropertyTypeReference">The expected type reference of the property to read.</param>
		/// <returns>Task which when completed returns an <see cref="T:Microsoft.Data.OData.ODataProperty" /> representing the read property.</returns>
		// Token: 0x06000BDF RID: 3039 RVA: 0x000299AC File Offset: 0x00027BAC
		internal override Task<ODataProperty> ReadPropertyAsync(IEdmStructuralProperty property, IEdmTypeReference expectedPropertyTypeReference)
		{
			this.VerifyCanReadProperty();
			ODataJsonLightPropertyAndValueDeserializer odataJsonLightPropertyAndValueDeserializer = new ODataJsonLightPropertyAndValueDeserializer(this);
			return odataJsonLightPropertyAndValueDeserializer.ReadTopLevelPropertyAsync(expectedPropertyTypeReference);
		}

		/// <summary>
		/// Read a top-level error.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataError" /> representing the read error.</returns>
		// Token: 0x06000BE0 RID: 3040 RVA: 0x000299D0 File Offset: 0x00027BD0
		internal override ODataError ReadError()
		{
			ODataJsonLightErrorDeserializer odataJsonLightErrorDeserializer = new ODataJsonLightErrorDeserializer(this);
			return odataJsonLightErrorDeserializer.ReadTopLevelError();
		}

		/// <summary>
		/// Asynchronously read a top-level error.
		/// </summary>
		/// <returns>Task which when completed returns an <see cref="T:Microsoft.Data.OData.ODataError" /> representing the read error.</returns>
		// Token: 0x06000BE1 RID: 3041 RVA: 0x000299EC File Offset: 0x00027BEC
		internal override Task<ODataError> ReadErrorAsync()
		{
			ODataJsonLightErrorDeserializer odataJsonLightErrorDeserializer = new ODataJsonLightErrorDeserializer(this);
			return odataJsonLightErrorDeserializer.ReadTopLevelErrorAsync();
		}

		/// <summary>
		/// Read a set of top-level entity reference links.
		/// </summary>
		/// <param name="navigationProperty">The navigation property for which to read the entity reference links.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLinks" /> representing the read links.</returns>
		// Token: 0x06000BE2 RID: 3042 RVA: 0x00029A08 File Offset: 0x00027C08
		internal override ODataEntityReferenceLinks ReadEntityReferenceLinks(IEdmNavigationProperty navigationProperty)
		{
			ODataJsonLightEntityReferenceLinkDeserializer odataJsonLightEntityReferenceLinkDeserializer = new ODataJsonLightEntityReferenceLinkDeserializer(this);
			return odataJsonLightEntityReferenceLinkDeserializer.ReadEntityReferenceLinks(navigationProperty);
		}

		/// <summary>
		/// Asynchronously read a set of top-level entity reference links.
		/// </summary>
		/// <param name="navigationProperty">The navigation property for which to read the entity reference links.</param>
		/// <returns>Task which when completed returns an <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLinks" /> representing the read links.</returns>
		// Token: 0x06000BE3 RID: 3043 RVA: 0x00029A24 File Offset: 0x00027C24
		internal override Task<ODataEntityReferenceLinks> ReadEntityReferenceLinksAsync(IEdmNavigationProperty navigationProperty)
		{
			ODataJsonLightEntityReferenceLinkDeserializer odataJsonLightEntityReferenceLinkDeserializer = new ODataJsonLightEntityReferenceLinkDeserializer(this);
			return odataJsonLightEntityReferenceLinkDeserializer.ReadEntityReferenceLinksAsync(navigationProperty);
		}

		/// <summary>
		/// Reads a top-level entity reference link.
		/// </summary>
		/// <param name="navigationProperty">The navigation property for which to read the entity reference link.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLink" /> representing the read entity reference link.</returns>
		// Token: 0x06000BE4 RID: 3044 RVA: 0x00029A40 File Offset: 0x00027C40
		internal override ODataEntityReferenceLink ReadEntityReferenceLink(IEdmNavigationProperty navigationProperty)
		{
			this.VerifyCanReadEntityReferenceLink(navigationProperty);
			ODataJsonLightEntityReferenceLinkDeserializer odataJsonLightEntityReferenceLinkDeserializer = new ODataJsonLightEntityReferenceLinkDeserializer(this);
			return odataJsonLightEntityReferenceLinkDeserializer.ReadEntityReferenceLink(navigationProperty);
		}

		/// <summary>
		/// Asynchronously read a top-level entity reference link.
		/// </summary>
		/// <param name="navigationProperty">The navigation property for which to read the entity reference link.</param>
		/// <returns>Task which when completed returns an <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLink" /> representing the read entity reference link.</returns>
		// Token: 0x06000BE5 RID: 3045 RVA: 0x00029A64 File Offset: 0x00027C64
		internal override Task<ODataEntityReferenceLink> ReadEntityReferenceLinkAsync(IEdmNavigationProperty navigationProperty)
		{
			this.VerifyCanReadEntityReferenceLink(navigationProperty);
			ODataJsonLightEntityReferenceLinkDeserializer odataJsonLightEntityReferenceLinkDeserializer = new ODataJsonLightEntityReferenceLinkDeserializer(this);
			return odataJsonLightEntityReferenceLinkDeserializer.ReadEntityReferenceLinkAsync(navigationProperty);
		}

		/// <summary>
		/// Detects the payload kind(s) from the message stream.
		/// </summary>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>An enumerable of zero, one or more payload kinds that were detected from looking at the payload in the message stream.</returns>
		// Token: 0x06000BE6 RID: 3046 RVA: 0x00029A88 File Offset: 0x00027C88
		internal IEnumerable<ODataPayloadKind> DetectPayloadKind(ODataPayloadKindDetectionInfo detectionInfo)
		{
			this.VerifyCanDetectPayloadKind();
			ODataJsonLightPayloadKindDetectionDeserializer odataJsonLightPayloadKindDetectionDeserializer = new ODataJsonLightPayloadKindDetectionDeserializer(this);
			return odataJsonLightPayloadKindDetectionDeserializer.DetectPayloadKind(detectionInfo);
		}

		/// <summary>
		/// Detects the payload kind(s) from the message stream.
		/// </summary>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>A task which returns an enumerable of zero, one or more payload kinds that were detected from looking at the payload in the message stream.</returns>
		// Token: 0x06000BE7 RID: 3047 RVA: 0x00029AAC File Offset: 0x00027CAC
		internal Task<IEnumerable<ODataPayloadKind>> DetectPayloadKindAsync(ODataPayloadKindDetectionInfo detectionInfo)
		{
			this.VerifyCanDetectPayloadKind();
			ODataJsonLightPayloadKindDetectionDeserializer odataJsonLightPayloadKindDetectionDeserializer = new ODataJsonLightPayloadKindDetectionDeserializer(this);
			return odataJsonLightPayloadKindDetectionDeserializer.DetectPayloadKindAsync(detectionInfo);
		}

		/// <summary>
		/// Disposes the input context.
		/// </summary>
		// Token: 0x06000BE8 RID: 3048 RVA: 0x00029AD0 File Offset: 0x00027CD0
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
		// Token: 0x06000BE9 RID: 3049 RVA: 0x00029B14 File Offset: 0x00027D14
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
		// Token: 0x06000BEA RID: 3050 RVA: 0x00029B50 File Offset: 0x00027D50
		private void VerifyCanCreateParameterReader(IEdmFunctionImport functionImport)
		{
			this.VerifyUserModel();
			if (functionImport == null)
			{
				throw new ArgumentNullException("functionImport", Strings.ODataJsonLightInputContext_FunctionImportCannotBeNullForCreateParameterReader("functionImport"));
			}
		}

		/// <summary>
		/// Verifies that CreateEntryReader or CreateFeedReader can be called.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to read entities for.</param>
		/// <param name="entityType">The expected entity type for the entry/entries to be read.</param>
		// Token: 0x06000BEB RID: 3051 RVA: 0x00029B70 File Offset: 0x00027D70
		private void VerifyCanCreateODataReader(IEdmEntitySet entitySet, IEdmEntityType entityType)
		{
			if (!base.ReadingResponse)
			{
				this.VerifyUserModel();
				if (entitySet == null)
				{
					throw new ODataException(Strings.ODataJsonLightInputContext_NoEntitySetForRequest);
				}
			}
			IEdmEntityType elementType = base.EdmTypeResolver.GetElementType(entitySet);
			if (entitySet != null && entityType != null && !entityType.IsOrInheritsFrom(elementType))
			{
				throw new ODataException(Strings.ODataJsonLightInputContext_EntityTypeMustBeCompatibleWithEntitySetBaseType(entityType.FullName(), elementType.FullName(), entitySet.FullName()));
			}
		}

		/// <summary>
		/// Verifies that CreateCollectionReader can be called.
		/// </summary>
		/// <param name="expectedItemTypeReference">The expected type reference for the items in the collection.</param>
		// Token: 0x06000BEC RID: 3052 RVA: 0x00029BD2 File Offset: 0x00027DD2
		private void VerifyCanCreateCollectionReader(IEdmTypeReference expectedItemTypeReference)
		{
			if (!base.ReadingResponse)
			{
				this.VerifyUserModel();
				if (expectedItemTypeReference == null)
				{
					throw new ODataException(Strings.ODataJsonLightInputContext_ItemTypeRequiredForCollectionReaderInRequests);
				}
			}
		}

		/// <summary>
		/// Verifies that ReadEntityReferenceLink can be called.
		/// </summary>
		/// <param name="navigationProperty">The navigation property for which to read the entity reference link.</param>
		// Token: 0x06000BED RID: 3053 RVA: 0x00029BF0 File Offset: 0x00027DF0
		private void VerifyCanReadEntityReferenceLink(IEdmNavigationProperty navigationProperty)
		{
			if (!base.ReadingResponse)
			{
				this.VerifyUserModel();
				if (navigationProperty == null)
				{
					throw new ODataException(Strings.ODataJsonLightInputContext_NavigationPropertyRequiredForReadEntityReferenceLinkInRequests);
				}
			}
		}

		/// <summary>
		/// Verifies that ReadProperty can be called.
		/// </summary>
		// Token: 0x06000BEE RID: 3054 RVA: 0x00029C0E File Offset: 0x00027E0E
		private void VerifyCanReadProperty()
		{
			if (!base.ReadingResponse)
			{
				this.VerifyUserModel();
			}
		}

		/// <summary>
		/// Verifies that DetectPayloadKind can be called.
		/// </summary>
		// Token: 0x06000BEF RID: 3055 RVA: 0x00029C1E File Offset: 0x00027E1E
		private void VerifyCanDetectPayloadKind()
		{
			if (!base.ReadingResponse)
			{
				throw new ODataException(Strings.ODataJsonLightInputContext_PayloadKindDetectionForRequest);
			}
		}

		/// <summary>
		/// Verifies that a user model is available for reading.
		/// </summary>
		// Token: 0x06000BF0 RID: 3056 RVA: 0x00029C33 File Offset: 0x00027E33
		private void VerifyUserModel()
		{
			if (!base.Model.IsUserModel())
			{
				throw new ODataException(Strings.ODataJsonLightInputContext_ModelRequiredForReading);
			}
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataReader" /> to read a feed.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to read entities for.</param>
		/// <param name="expectedBaseEntityType">The expected base entity type for the entries in the feed.</param>
		/// <returns>The newly created <see cref="T:Microsoft.Data.OData.ODataReader" />.</returns>
		// Token: 0x06000BF1 RID: 3057 RVA: 0x00029C4D File Offset: 0x00027E4D
		private ODataReader CreateFeedReaderImplementation(IEdmEntitySet entitySet, IEdmEntityType expectedBaseEntityType)
		{
			return new ODataJsonLightReader(this, entitySet, expectedBaseEntityType, true, null);
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataReader" /> to read an entry.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to read entities for.</param>
		/// <param name="expectedEntityType">The expected entity type for the entry to be read.</param>
		/// <returns>The newly created <see cref="T:Microsoft.Data.OData.ODataReader" />.</returns>
		// Token: 0x06000BF2 RID: 3058 RVA: 0x00029C59 File Offset: 0x00027E59
		private ODataReader CreateEntryReaderImplementation(IEdmEntitySet entitySet, IEdmEntityType expectedEntityType)
		{
			return new ODataJsonLightReader(this, entitySet, expectedEntityType, false, null);
		}

		/// <summary>
		/// Create a <see cref="T:Microsoft.Data.OData.ODataCollectionReader" />.
		/// </summary>
		/// <param name="expectedItemTypeReference">The expected type reference for the items in the collection.</param>
		/// <returns>Newly create <see cref="T:Microsoft.Data.OData.ODataCollectionReader" />.</returns>
		// Token: 0x06000BF3 RID: 3059 RVA: 0x00029C65 File Offset: 0x00027E65
		private ODataCollectionReader CreateCollectionReaderImplementation(IEdmTypeReference expectedItemTypeReference)
		{
			return new ODataJsonLightCollectionReader(this, expectedItemTypeReference, null);
		}

		/// <summary>
		/// Create a <see cref="T:Microsoft.Data.OData.ODataParameterReader" />.
		/// </summary>
		/// <param name="functionImport">The function import whose parameters are being read.</param>
		/// <returns>The newly created <see cref="T:Microsoft.Data.OData.ODataParameterReader" />.</returns>
		// Token: 0x06000BF4 RID: 3060 RVA: 0x00029C6F File Offset: 0x00027E6F
		private ODataParameterReader CreateParameterReaderImplementation(IEdmFunctionImport functionImport)
		{
			return new ODataJsonLightParameterReader(this, functionImport);
		}

		/// <summary>JSON Light specific state stored during payload kind detection.</summary>
		// Token: 0x04000429 RID: 1065
		private readonly ODataJsonLightPayloadKindDetectionState payloadKindDetectionState;

		/// <summary>The text reader created for the input stream.</summary>
		/// <remarks>
		/// The ODataJsonLightInputContext instance owns the textReader instance and thus disposes it. 
		/// We further set this field to null when the input is disposed and use it for checks whether the instance has already been disposed.
		/// </remarks>
		// Token: 0x0400042A RID: 1066
		private TextReader textReader;

		/// <summary>The JSON reader to read from.</summary>
		// Token: 0x0400042B RID: 1067
		private BufferingJsonReader jsonReader;
	}
}
