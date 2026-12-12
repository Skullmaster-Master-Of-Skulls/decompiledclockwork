using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Json;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// JsonLight format output context.
	/// </summary>
	// Token: 0x02000195 RID: 405
	internal sealed class ODataJsonLightOutputContext : ODataJsonOutputContextBase
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="format">The format for this output context.</param>
		/// <param name="textWriter">The text writer to write to.</param>
		/// <param name="messageWriterSettings">Configuration settings of the OData writer.</param>
		/// <param name="model">The model to use.</param>
		// Token: 0x06000BF5 RID: 3061 RVA: 0x00029C78 File Offset: 0x00027E78
		internal ODataJsonLightOutputContext(ODataFormat format, TextWriter textWriter, ODataMessageWriterSettings messageWriterSettings, IEdmModel model)
			: base(format, textWriter, messageWriterSettings, model)
		{
			this.metadataLevel = new JsonMinimalMetadataLevel();
		}

		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="format">The format for this output context.</param>
		/// <param name="messageStream">The message stream to write the payload to.</param>
		/// <param name="mediaType">The specific media type being written.</param>
		/// <param name="encoding">The encoding to use for the payload.</param>
		/// <param name="messageWriterSettings">Configuration settings of the OData writer.</param>
		/// <param name="writingResponse">true if writing a response message; otherwise false.</param>
		/// <param name="synchronous">true if the output should be written synchronously; false if it should be written asynchronously.</param>
		/// <param name="model">The model to use.</param>
		/// <param name="urlResolver">The optional URL resolver to perform custom URL resolution for URLs written to the payload.</param>
		// Token: 0x06000BF6 RID: 3062 RVA: 0x00029C90 File Offset: 0x00027E90
		internal ODataJsonLightOutputContext(ODataFormat format, Stream messageStream, MediaType mediaType, Encoding encoding, ODataMessageWriterSettings messageWriterSettings, bool writingResponse, bool synchronous, IEdmModel model, IODataUrlResolver urlResolver)
			: base(format, messageStream, encoding, messageWriterSettings, writingResponse, synchronous, model, urlResolver)
		{
			Uri uri = ((messageWriterSettings.MetadataDocumentUri == null) ? null : messageWriterSettings.MetadataDocumentUri.BaseUri);
			this.metadataLevel = JsonLightMetadataLevel.Create(mediaType, uri, model, writingResponse);
		}

		/// <summary>
		/// Returns the oracle to use when determining the type name to write for entries and values.
		/// </summary>
		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000BF7 RID: 3063 RVA: 0x00029CDB File Offset: 0x00027EDB
		internal JsonLightTypeNameOracle TypeNameOracle
		{
			get
			{
				if (this.typeNameOracle == null)
				{
					this.typeNameOracle = this.MetadataLevel.GetTypeNameOracle(base.MessageWriterSettings.AutoComputePayloadMetadataInJson);
				}
				return this.typeNameOracle;
			}
		}

		/// <summary>
		/// The json metadata level (i.e., fullmetadata, nometadata, minimalmetadata) being written.
		/// </summary>
		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000BF8 RID: 3064 RVA: 0x00029D07 File Offset: 0x00027F07
		internal JsonLightMetadataLevel MetadataLevel
		{
			get
			{
				return this.metadataLevel;
			}
		}

		/// <summary>
		/// Creates a metadata uri builder for the current output context.
		/// </summary>
		/// <returns>The metadata uri builder to use when writing.</returns>
		// Token: 0x06000BF9 RID: 3065 RVA: 0x00029D0F File Offset: 0x00027F0F
		internal ODataJsonLightMetadataUriBuilder CreateMetadataUriBuilder()
		{
			return ODataJsonLightMetadataUriBuilder.CreateFromSettings(this.MetadataLevel, base.WritingResponse, base.MessageWriterSettings, base.Model);
		}

		/// <summary>
		/// Writes an <see cref="T:Microsoft.Data.OData.ODataError" /> into the message payload.
		/// </summary>
		/// <param name="error">The error to write.</param>
		/// <param name="includeDebugInformation">
		/// A flag indicating whether debug information (e.g., the inner error from the <paramref name="error" />) should 
		/// be included in the payload. This should only be used in debug scenarios.
		/// </param>
		/// <remarks>
		/// This method is called if the ODataMessageWriter.WriteError is called once some other
		/// write operation has already started.
		/// The method should write the in-stream error representation for the specific format into the current payload.
		/// Before the method is called no flush is performed on the output context or any active writer.
		/// It is the responsibility of this method to flush the output before the method returns.
		/// </remarks>
		// Token: 0x06000BFA RID: 3066 RVA: 0x00029D2E File Offset: 0x00027F2E
		internal override void WriteInStreamError(ODataError error, bool includeDebugInformation)
		{
			this.WriteInStreamErrorImplementation(error, includeDebugInformation);
			base.Flush();
		}

		/// <summary>
		/// Writes an <see cref="T:Microsoft.Data.OData.ODataError" /> into the message payload.
		/// </summary>
		/// <param name="error">The error to write.</param>
		/// <param name="includeDebugInformation">
		/// A flag indicating whether debug information (e.g., the inner error from the <paramref name="error" />) should 
		/// be included in the payload. This should only be used in debug scenarios.
		/// </param>
		/// <returns>Task which represents the pending write operation.</returns>
		/// <remarks>
		/// This method is called if the ODataMessageWriter.WriteError is called once some other
		/// write operation has already started.
		/// The method should write the in-stream error representation for the specific format into the current payload.
		/// Before the method is called no flush is performed on the output context or any active writer.
		/// It is the responsibility of this method to make sure that all the data up to this point are written before
		/// the in-stream error is written.
		/// It is the responsibility of this method to flush the output before the task finishes.
		/// </remarks>
		// Token: 0x06000BFB RID: 3067 RVA: 0x00029D6C File Offset: 0x00027F6C
		internal override Task WriteInStreamErrorAsync(ODataError error, bool includeDebugInformation)
		{
			return TaskUtils.GetTaskForSynchronousOperationReturningTask(delegate
			{
				this.WriteInStreamErrorImplementation(error, includeDebugInformation);
				return this.FlushAsync();
			});
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataWriter" /> to write a feed.
		/// </summary>
		/// <returns>The created writer.</returns>
		/// <param name="entitySet">The entity set we are going to write entities for.</param>
		/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
		/// <remarks>The write must flush the output when it's finished (inside the last Write call).</remarks>
		// Token: 0x06000BFC RID: 3068 RVA: 0x00029DA5 File Offset: 0x00027FA5
		internal override ODataWriter CreateODataFeedWriter(IEdmEntitySet entitySet, IEdmEntityType entityType)
		{
			return this.CreateODataFeedWriterImplementation(entitySet, entityType);
		}

		/// <summary>
		/// Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataWriter" /> to write a feed.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to write entities for.</param>
		/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
		/// <returns>A running task for the created writer.</returns>
		/// <remarks>The write must flush the output when it's finished (inside the last Write call).</remarks>
		// Token: 0x06000BFD RID: 3069 RVA: 0x00029DD0 File Offset: 0x00027FD0
		internal override Task<ODataWriter> CreateODataFeedWriterAsync(IEdmEntitySet entitySet, IEdmEntityType entityType)
		{
			return TaskUtils.GetTaskForSynchronousOperation<ODataWriter>(() => this.CreateODataFeedWriterImplementation(entitySet, entityType));
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataWriter" /> to write an entry.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to write entities for.</param>
		/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
		/// <returns>The created writer.</returns>
		/// <remarks>The write must flush the output when it's finished (inside the last Write call).</remarks>
		// Token: 0x06000BFE RID: 3070 RVA: 0x00029E09 File Offset: 0x00028009
		internal override ODataWriter CreateODataEntryWriter(IEdmEntitySet entitySet, IEdmEntityType entityType)
		{
			return this.CreateODataEntryWriterImplementation(entitySet, entityType);
		}

		/// <summary>
		/// Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataWriter" /> to write an entry.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to write entities for.</param>
		/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
		/// <returns>A running task for the created writer.</returns>
		/// <remarks>The write must flush the output when it's finished (inside the last Write call).</remarks>
		// Token: 0x06000BFF RID: 3071 RVA: 0x00029E34 File Offset: 0x00028034
		internal override Task<ODataWriter> CreateODataEntryWriterAsync(IEdmEntitySet entitySet, IEdmEntityType entityType)
		{
			return TaskUtils.GetTaskForSynchronousOperation<ODataWriter>(() => this.CreateODataEntryWriterImplementation(entitySet, entityType));
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataCollectionWriter" /> to write a collection of primitive or complex values (as result of a service operation invocation).
		/// </summary>
		/// <param name="itemTypeReference">The item type of the collection being written or null if no metadata is available.</param>
		/// <returns>The created collection writer.</returns>
		/// <remarks>The write must flush the output when it's finished (inside the last Write call).</remarks>
		// Token: 0x06000C00 RID: 3072 RVA: 0x00029E6D File Offset: 0x0002806D
		internal override ODataCollectionWriter CreateODataCollectionWriter(IEdmTypeReference itemTypeReference)
		{
			return this.CreateODataCollectionWriterImplementation(itemTypeReference);
		}

		/// <summary>
		/// Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataCollectionWriter" /> to write a collection of primitive or complex values (as result of a service operation invocation).
		/// </summary>
		/// <param name="itemTypeReference">The item type of the collection being written or null if no metadata is available.</param>
		/// <returns>A running task for the created collection writer.</returns>
		/// <remarks>The write must flush the output when it's finished (inside the last Write call).</remarks>
		// Token: 0x06000C01 RID: 3073 RVA: 0x00029E94 File Offset: 0x00028094
		internal override Task<ODataCollectionWriter> CreateODataCollectionWriterAsync(IEdmTypeReference itemTypeReference)
		{
			return TaskUtils.GetTaskForSynchronousOperation<ODataCollectionWriter>(() => this.CreateODataCollectionWriterImplementation(itemTypeReference));
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataParameterWriter" /> to write a parameter payload.
		/// </summary>
		/// <param name="functionImport">The function import whose parameters will be written.</param>
		/// <returns>The created parameter writer.</returns>
		/// <remarks>The write must flush the output when it's finished (inside the last Write call).</remarks>
		// Token: 0x06000C02 RID: 3074 RVA: 0x00029EC6 File Offset: 0x000280C6
		internal override ODataParameterWriter CreateODataParameterWriter(IEdmFunctionImport functionImport)
		{
			return this.CreateODataParameterWriterImplementation(functionImport);
		}

		/// <summary>
		/// Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataParameterWriter" /> to write a parameter payload.
		/// </summary>
		/// <param name="functionImport">The function import whose parameters will be written.</param>
		/// <returns>A running task for the created parameter writer.</returns>
		/// <remarks>The write must flush the output when it's finished (inside the last Write call).</remarks>
		// Token: 0x06000C03 RID: 3075 RVA: 0x00029EEC File Offset: 0x000280EC
		internal override Task<ODataParameterWriter> CreateODataParameterWriterAsync(IEdmFunctionImport functionImport)
		{
			return TaskUtils.GetTaskForSynchronousOperation<ODataParameterWriter>(() => this.CreateODataParameterWriterImplementation(functionImport));
		}

		/// <summary>
		/// Writes a service document with the specified <paramref name="defaultWorkspace" /> 
		/// as message payload.
		/// </summary>
		/// <param name="defaultWorkspace">The default workspace to write in the service document.</param>
		/// <remarks>It is the responsibility of this method to flush the output before the method returns.</remarks>
		// Token: 0x06000C04 RID: 3076 RVA: 0x00029F1E File Offset: 0x0002811E
		internal override void WriteServiceDocument(ODataWorkspace defaultWorkspace)
		{
			this.WriteServiceDocumentImplementation(defaultWorkspace);
			base.Flush();
		}

		/// <summary>
		/// Asynchronously writes a service document with the specified <paramref name="defaultWorkspace" /> 
		/// as message payload.
		/// </summary>
		/// <param name="defaultWorkspace">The default workspace to write in the service document.</param>
		/// <returns>A task representing the asynchronous operation of writing the service document.</returns>
		/// <remarks>It is the responsibility of this method to flush the output before the task finishes.</remarks>
		// Token: 0x06000C05 RID: 3077 RVA: 0x00029F54 File Offset: 0x00028154
		internal override Task WriteServiceDocumentAsync(ODataWorkspace defaultWorkspace)
		{
			return TaskUtils.GetTaskForSynchronousOperationReturningTask(delegate
			{
				this.WriteServiceDocumentImplementation(defaultWorkspace);
				return this.FlushAsync();
			});
		}

		/// <summary>
		/// Writes an <see cref="T:Microsoft.Data.OData.ODataProperty" /> as message payload.
		/// </summary>
		/// <param name="property">The property to write.</param>
		/// <remarks>It is the responsibility of this method to flush the output before the method returns.</remarks>
		// Token: 0x06000C06 RID: 3078 RVA: 0x00029F86 File Offset: 0x00028186
		internal override void WriteProperty(ODataProperty property)
		{
			this.WritePropertyImplementation(property);
			base.Flush();
		}

		/// <summary>
		/// Asynchronously writes an <see cref="T:Microsoft.Data.OData.ODataProperty" /> as message payload.
		/// </summary>
		/// <param name="property">The property to write</param>
		/// <returns>A task representing the asynchronous operation of writing the property.</returns>
		/// <remarks>It is the responsibility of this method to flush the output before the task finishes.</remarks>
		// Token: 0x06000C07 RID: 3079 RVA: 0x00029FBC File Offset: 0x000281BC
		internal override Task WritePropertyAsync(ODataProperty property)
		{
			return TaskUtils.GetTaskForSynchronousOperationReturningTask(delegate
			{
				this.WritePropertyImplementation(property);
				return this.FlushAsync();
			});
		}

		/// <summary>
		/// Writes an <see cref="T:Microsoft.Data.OData.ODataError" /> as the message payload.
		/// </summary>
		/// <param name="error">The error to write.</param>
		/// <param name="includeDebugInformation">
		/// A flag indicating whether debug information (e.g., the inner error from the <paramref name="error" />) should 
		/// be included in the payload. This should only be used in debug scenarios.
		/// </param>
		/// <remarks>It is the responsibility of this method to flush the output before the method returns.</remarks>
		// Token: 0x06000C08 RID: 3080 RVA: 0x00029FEE File Offset: 0x000281EE
		internal override void WriteError(ODataError error, bool includeDebugInformation)
		{
			this.WriteErrorImplementation(error, includeDebugInformation);
			base.Flush();
		}

		/// <summary>
		/// Asynchronously writes an <see cref="T:Microsoft.Data.OData.ODataError" /> as the message payload.
		/// </summary>
		/// <param name="error">The error to write.</param>
		/// <param name="includeDebugInformation">
		/// A flag indicating whether debug information (e.g., the inner error from the <paramref name="error" />) should 
		/// be included in the payload. This should only be used in debug scenarios.
		/// </param>
		/// <returns>A task representing the asynchronous operation of writing the error.</returns>
		/// <remarks>It is the responsibility of this method to flush the output before the task finishes.</remarks>
		// Token: 0x06000C09 RID: 3081 RVA: 0x0002A02C File Offset: 0x0002822C
		internal override Task WriteErrorAsync(ODataError error, bool includeDebugInformation)
		{
			return TaskUtils.GetTaskForSynchronousOperationReturningTask(delegate
			{
				this.WriteErrorImplementation(error, includeDebugInformation);
				return this.FlushAsync();
			});
		}

		/// <summary>
		/// Writes the result of a $links query as the message payload.
		/// </summary>
		/// <param name="links">The entity reference links to write as message payload.</param>
		/// <param name="entitySet">The entity set of the navigation property.</param>
		/// <param name="navigationProperty">The navigation property for which the entity reference links are being written, or null if none is available.</param>
		/// <remarks>It is the responsibility of this method to flush the output before the method returns.</remarks>
		// Token: 0x06000C0A RID: 3082 RVA: 0x0002A065 File Offset: 0x00028265
		internal override void WriteEntityReferenceLinks(ODataEntityReferenceLinks links, IEdmEntitySet entitySet, IEdmNavigationProperty navigationProperty)
		{
			this.WriteEntityReferenceLinksImplementation(links, entitySet, navigationProperty);
			base.Flush();
		}

		/// <summary>
		/// Asynchronously writes the result of a $links query as the message payload.
		/// </summary>
		/// <param name="links">The entity reference links to write as message payload.</param>
		/// <param name="entitySet">The entity set of the navigation property.</param>
		/// <param name="navigationProperty">The navigation property for which the entity reference links are being written, or null if none is available.</param>
		/// <returns>A task representing the asynchronous writing of the entity reference links.</returns>
		/// <remarks>It is the responsibility of this method to flush the output before the task finishes.</remarks>
		// Token: 0x06000C0B RID: 3083 RVA: 0x0002A0A8 File Offset: 0x000282A8
		internal override Task WriteEntityReferenceLinksAsync(ODataEntityReferenceLinks links, IEdmEntitySet entitySet, IEdmNavigationProperty navigationProperty)
		{
			return TaskUtils.GetTaskForSynchronousOperationReturningTask(delegate
			{
				this.WriteEntityReferenceLinksImplementation(links, entitySet, navigationProperty);
				return this.FlushAsync();
			});
		}

		/// <summary>
		/// Writes a singleton result of a $links query as the message payload.
		/// </summary>
		/// <param name="link">The entity reference link to write as message payload.</param>
		/// <param name="entitySet">The entity set of the navigation property.</param>
		/// <param name="navigationProperty">The navigation property for which the entity reference link is being written, or null if none is available.</param>
		/// <remarks>It is the responsibility of this method to flush the output before the method returns.</remarks>
		// Token: 0x06000C0C RID: 3084 RVA: 0x0002A0E8 File Offset: 0x000282E8
		internal override void WriteEntityReferenceLink(ODataEntityReferenceLink link, IEdmEntitySet entitySet, IEdmNavigationProperty navigationProperty)
		{
			this.WriteEntityReferenceLinkImplementation(link, entitySet, navigationProperty);
			base.Flush();
		}

		/// <summary>
		/// Asynchronously writes a singleton result of a $links query as the message payload.
		/// </summary>
		/// <param name="link">The link result to write as message payload.</param>
		/// <param name="entitySet">The entity set of the navigation property.</param>
		/// <param name="navigationProperty">The navigation property for which the entity reference link is being written, or null if none is available.</param>
		/// <returns>A running task representing the writing of the link.</returns>
		/// <remarks>It is the responsibility of this method to flush the output before the task finishes.</remarks>
		// Token: 0x06000C0D RID: 3085 RVA: 0x0002A12C File Offset: 0x0002832C
		internal override Task WriteEntityReferenceLinkAsync(ODataEntityReferenceLink link, IEdmEntitySet entitySet, IEdmNavigationProperty navigationProperty)
		{
			return TaskUtils.GetTaskForSynchronousOperationReturningTask(delegate
			{
				this.WriteEntityReferenceLinkImplementation(link, entitySet, navigationProperty);
				return this.FlushAsync();
			});
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataWriter" /> to write a feed.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to write entities for.</param>
		/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
		/// <returns>The created writer.</returns>
		// Token: 0x06000C0E RID: 3086 RVA: 0x0002A16C File Offset: 0x0002836C
		private ODataWriter CreateODataFeedWriterImplementation(IEdmEntitySet entitySet, IEdmEntityType entityType)
		{
			ODataJsonLightWriter odataJsonLightWriter = new ODataJsonLightWriter(this, entitySet, entityType, true);
			this.outputInStreamErrorListener = odataJsonLightWriter;
			return odataJsonLightWriter;
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataWriter" /> to write an entry.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to write entities for.</param>
		/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
		/// <returns>The created writer.</returns>
		// Token: 0x06000C0F RID: 3087 RVA: 0x0002A18C File Offset: 0x0002838C
		private ODataWriter CreateODataEntryWriterImplementation(IEdmEntitySet entitySet, IEdmEntityType entityType)
		{
			ODataJsonLightWriter odataJsonLightWriter = new ODataJsonLightWriter(this, entitySet, entityType, false);
			this.outputInStreamErrorListener = odataJsonLightWriter;
			return odataJsonLightWriter;
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataCollectionWriter" /> to write a collection of primitive or complex values (as result of a service operation invocation).
		/// </summary>
		/// <param name="itemTypeReference">The item type of the collection being written or null if no metadata is available.</param>
		/// <returns>The created collection writer.</returns>
		// Token: 0x06000C10 RID: 3088 RVA: 0x0002A1AC File Offset: 0x000283AC
		private ODataCollectionWriter CreateODataCollectionWriterImplementation(IEdmTypeReference itemTypeReference)
		{
			ODataJsonLightCollectionWriter odataJsonLightCollectionWriter = new ODataJsonLightCollectionWriter(this, itemTypeReference);
			this.outputInStreamErrorListener = odataJsonLightCollectionWriter;
			return odataJsonLightCollectionWriter;
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataParameterWriter" /> to write a parameter payload.
		/// </summary>
		/// <param name="functionImport">The function import whose parameters will be written.</param>
		/// <returns>The created parameter writer.</returns>
		// Token: 0x06000C11 RID: 3089 RVA: 0x0002A1CC File Offset: 0x000283CC
		private ODataParameterWriter CreateODataParameterWriterImplementation(IEdmFunctionImport functionImport)
		{
			ODataJsonLightParameterWriter odataJsonLightParameterWriter = new ODataJsonLightParameterWriter(this, functionImport);
			this.outputInStreamErrorListener = odataJsonLightParameterWriter;
			return odataJsonLightParameterWriter;
		}

		/// <summary>
		/// Writes an in-stream error.
		/// </summary>
		/// <param name="error">The error to write.</param>
		/// <param name="includeDebugInformation">
		/// A flag indicating whether debug information (e.g., the inner error from the <paramref name="error" />) should 
		/// be included in the payload. This should only be used in debug scenarios.
		/// </param>
		// Token: 0x06000C12 RID: 3090 RVA: 0x0002A1EC File Offset: 0x000283EC
		private void WriteInStreamErrorImplementation(ODataError error, bool includeDebugInformation)
		{
			if (this.outputInStreamErrorListener != null)
			{
				this.outputInStreamErrorListener.OnInStreamError();
			}
			JsonLightInstanceAnnotationWriter jsonLightInstanceAnnotationWriter = new JsonLightInstanceAnnotationWriter(new ODataJsonLightValueSerializer(this), this.TypeNameOracle);
			ODataJsonWriterUtils.WriteError(base.JsonWriter, new Action<IEnumerable<ODataInstanceAnnotation>>(jsonLightInstanceAnnotationWriter.WriteInstanceAnnotations), error, includeDebugInformation, base.MessageWriterSettings.MessageQuotas.MaxNestingDepth, true);
		}

		/// <summary>
		/// Writes an <see cref="T:Microsoft.Data.OData.ODataProperty" /> as message payload.
		/// </summary>
		/// <param name="property">The property to write.</param>
		// Token: 0x06000C13 RID: 3091 RVA: 0x0002A248 File Offset: 0x00028448
		private void WritePropertyImplementation(ODataProperty property)
		{
			ODataJsonLightPropertySerializer odataJsonLightPropertySerializer = new ODataJsonLightPropertySerializer(this);
			odataJsonLightPropertySerializer.WriteTopLevelProperty(property);
		}

		/// <summary>
		/// Writes a service document with the specified <paramref name="defaultWorkspace" /> 
		/// as message payload.
		/// </summary>
		/// <param name="defaultWorkspace">The default workspace to write in the service document.</param>
		// Token: 0x06000C14 RID: 3092 RVA: 0x0002A264 File Offset: 0x00028464
		private void WriteServiceDocumentImplementation(ODataWorkspace defaultWorkspace)
		{
			ODataJsonLightServiceDocumentSerializer odataJsonLightServiceDocumentSerializer = new ODataJsonLightServiceDocumentSerializer(this);
			odataJsonLightServiceDocumentSerializer.WriteServiceDocument(defaultWorkspace);
		}

		/// <summary>
		/// Writes an <see cref="T:Microsoft.Data.OData.ODataError" /> as the message payload.
		/// </summary>
		/// <param name="error">The error to write.</param>
		/// <param name="includeDebugInformation">
		/// A flag indicating whether debug information (e.g., the inner error from the <paramref name="error" />) should 
		/// be included in the payload. This should only be used in debug scenarios.
		/// </param>
		// Token: 0x06000C15 RID: 3093 RVA: 0x0002A280 File Offset: 0x00028480
		private void WriteErrorImplementation(ODataError error, bool includeDebugInformation)
		{
			ODataJsonLightSerializer odataJsonLightSerializer = new ODataJsonLightSerializer(this);
			odataJsonLightSerializer.WriteTopLevelError(error, includeDebugInformation);
		}

		/// <summary>
		/// Writes the result of a $links query as the message payload.
		/// </summary>
		/// <param name="links">The entity reference links to write as message payload.</param>
		/// <param name="entitySet">The entity set of the navigation property.</param>
		/// <param name="navigationProperty">The navigation property for which the entity reference links are being written, or null if none is available.</param>
		// Token: 0x06000C16 RID: 3094 RVA: 0x0002A29C File Offset: 0x0002849C
		private void WriteEntityReferenceLinksImplementation(ODataEntityReferenceLinks links, IEdmEntitySet entitySet, IEdmNavigationProperty navigationProperty)
		{
			ODataJsonLightEntityReferenceLinkSerializer odataJsonLightEntityReferenceLinkSerializer = new ODataJsonLightEntityReferenceLinkSerializer(this);
			odataJsonLightEntityReferenceLinkSerializer.WriteEntityReferenceLinks(links, entitySet, navigationProperty);
		}

		/// <summary>
		/// Writes a singleton result of a $links query as the message payload.
		/// </summary>
		/// <param name="link">The entity reference link to write as message payload.</param>
		/// <param name="entitySet">The entity set of the navigation property.</param>
		/// <param name="navigationProperty">The navigation property for which the entity reference link is being written, or null if none is available.</param>
		// Token: 0x06000C17 RID: 3095 RVA: 0x0002A2BC File Offset: 0x000284BC
		private void WriteEntityReferenceLinkImplementation(ODataEntityReferenceLink link, IEdmEntitySet entitySet, IEdmNavigationProperty navigationProperty)
		{
			ODataJsonLightEntityReferenceLinkSerializer odataJsonLightEntityReferenceLinkSerializer = new ODataJsonLightEntityReferenceLinkSerializer(this);
			odataJsonLightEntityReferenceLinkSerializer.WriteEntityReferenceLink(link, entitySet, navigationProperty);
		}

		/// <summary>
		/// The json metadata level (i.e., fullmetadata, nometadata, minimalmetadata) being written.
		/// </summary>
		// Token: 0x0400042C RID: 1068
		private readonly JsonLightMetadataLevel metadataLevel;

		/// <summary>
		/// The oracle to use to determine the type name to write for entries and values.
		/// </summary>
		// Token: 0x0400042D RID: 1069
		private JsonLightTypeNameOracle typeNameOracle;
	}
}
