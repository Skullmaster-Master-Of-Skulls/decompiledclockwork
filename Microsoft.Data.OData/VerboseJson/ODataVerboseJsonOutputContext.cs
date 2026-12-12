using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Json;

namespace Microsoft.Data.OData.VerboseJson
{
	/// <summary>
	/// Verbose JSON format output context.
	/// </summary>
	// Token: 0x020001C8 RID: 456
	internal sealed class ODataVerboseJsonOutputContext : ODataJsonOutputContextBase
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="format">The format for this output context.</param>
		/// <param name="textWriter">The text writer to write to.</param>
		/// <param name="messageWriterSettings">Configuration settings of the OData writer.</param>
		/// <param name="model">The model to use.</param>
		// Token: 0x06000E14 RID: 3604 RVA: 0x00031E81 File Offset: 0x00030081
		internal ODataVerboseJsonOutputContext(ODataFormat format, TextWriter textWriter, ODataMessageWriterSettings messageWriterSettings, IEdmModel model)
			: base(format, textWriter, messageWriterSettings, model)
		{
		}

		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="format">The format for this output context.</param>
		/// <param name="messageStream">The message stream to write the payload to.</param>
		/// <param name="encoding">The encoding to use for the payload.</param>
		/// <param name="messageWriterSettings">Configuration settings of the OData writer.</param>
		/// <param name="writingResponse">true if writing a response message; otherwise false.</param>
		/// <param name="synchronous">true if the output should be written synchronously; false if it should be written asynchronously.</param>
		/// <param name="model">The model to use.</param>
		/// <param name="urlResolver">The optional URL resolver to perform custom URL resolution for URLs written to the payload.</param>
		// Token: 0x06000E15 RID: 3605 RVA: 0x00031E9C File Offset: 0x0003009C
		internal ODataVerboseJsonOutputContext(ODataFormat format, Stream messageStream, Encoding encoding, ODataMessageWriterSettings messageWriterSettings, bool writingResponse, bool synchronous, IEdmModel model, IODataUrlResolver urlResolver)
			: base(format, messageStream, encoding, messageWriterSettings, writingResponse, synchronous, model, urlResolver)
		{
		}

		/// <summary>
		/// Returns the oracle to use when determining the type name to write for entries and values.
		/// </summary>
		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000E16 RID: 3606 RVA: 0x00031EC7 File Offset: 0x000300C7
		internal AtomAndVerboseJsonTypeNameOracle TypeNameOracle
		{
			get
			{
				return this.typeNameOracle;
			}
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
		// Token: 0x06000E17 RID: 3607 RVA: 0x00031ECF File Offset: 0x000300CF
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
		// Token: 0x06000E18 RID: 3608 RVA: 0x00031F0C File Offset: 0x0003010C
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
		/// <param name="entitySet">The entity set we are going to write entities for.</param>
		/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
		/// <returns>The created writer.</returns>
		/// <remarks>The write must flush the output when it's finished (inside the last Write call).</remarks>
		// Token: 0x06000E19 RID: 3609 RVA: 0x00031F45 File Offset: 0x00030145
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
		// Token: 0x06000E1A RID: 3610 RVA: 0x00031F70 File Offset: 0x00030170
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
		// Token: 0x06000E1B RID: 3611 RVA: 0x00031FA9 File Offset: 0x000301A9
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
		// Token: 0x06000E1C RID: 3612 RVA: 0x00031FD4 File Offset: 0x000301D4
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
		// Token: 0x06000E1D RID: 3613 RVA: 0x0003200D File Offset: 0x0003020D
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
		// Token: 0x06000E1E RID: 3614 RVA: 0x00032034 File Offset: 0x00030234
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
		// Token: 0x06000E1F RID: 3615 RVA: 0x00032066 File Offset: 0x00030266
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
		// Token: 0x06000E20 RID: 3616 RVA: 0x0003208C File Offset: 0x0003028C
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
		// Token: 0x06000E21 RID: 3617 RVA: 0x000320BE File Offset: 0x000302BE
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
		// Token: 0x06000E22 RID: 3618 RVA: 0x000320F4 File Offset: 0x000302F4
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
		// Token: 0x06000E23 RID: 3619 RVA: 0x00032126 File Offset: 0x00030326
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
		// Token: 0x06000E24 RID: 3620 RVA: 0x0003215C File Offset: 0x0003035C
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
		// Token: 0x06000E25 RID: 3621 RVA: 0x0003218E File Offset: 0x0003038E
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
		// Token: 0x06000E26 RID: 3622 RVA: 0x000321CC File Offset: 0x000303CC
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
		// Token: 0x06000E27 RID: 3623 RVA: 0x00032205 File Offset: 0x00030405
		internal override void WriteEntityReferenceLinks(ODataEntityReferenceLinks links, IEdmEntitySet entitySet, IEdmNavigationProperty navigationProperty)
		{
			this.WriteEntityReferenceLinksImplementation(links);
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
		// Token: 0x06000E28 RID: 3624 RVA: 0x0003223C File Offset: 0x0003043C
		internal override Task WriteEntityReferenceLinksAsync(ODataEntityReferenceLinks links, IEdmEntitySet entitySet, IEdmNavigationProperty navigationProperty)
		{
			return TaskUtils.GetTaskForSynchronousOperationReturningTask(delegate
			{
				this.WriteEntityReferenceLinksImplementation(links);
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
		// Token: 0x06000E29 RID: 3625 RVA: 0x0003226E File Offset: 0x0003046E
		internal override void WriteEntityReferenceLink(ODataEntityReferenceLink link, IEdmEntitySet entitySet, IEdmNavigationProperty navigationProperty)
		{
			this.WriteEntityReferenceLinkImplementation(link);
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
		// Token: 0x06000E2A RID: 3626 RVA: 0x000322A4 File Offset: 0x000304A4
		internal override Task WriteEntityReferenceLinkAsync(ODataEntityReferenceLink link, IEdmEntitySet entitySet, IEdmNavigationProperty navigationProperty)
		{
			return TaskUtils.GetTaskForSynchronousOperationReturningTask(delegate
			{
				this.WriteEntityReferenceLinkImplementation(link);
				return this.FlushAsync();
			});
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataWriter" /> to write a feed.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to write entities for.</param>
		/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
		/// <returns>The created writer.</returns>
		// Token: 0x06000E2B RID: 3627 RVA: 0x000322D8 File Offset: 0x000304D8
		private ODataWriter CreateODataFeedWriterImplementation(IEdmEntitySet entitySet, IEdmEntityType entityType)
		{
			ODataVerboseJsonWriter odataVerboseJsonWriter = new ODataVerboseJsonWriter(this, entitySet, entityType, true);
			this.outputInStreamErrorListener = odataVerboseJsonWriter;
			return odataVerboseJsonWriter;
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataWriter" /> to write an entry.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to write entities for.</param>
		/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
		/// <returns>The created writer.</returns>
		// Token: 0x06000E2C RID: 3628 RVA: 0x000322F8 File Offset: 0x000304F8
		private ODataWriter CreateODataEntryWriterImplementation(IEdmEntitySet entitySet, IEdmEntityType entityType)
		{
			ODataVerboseJsonWriter odataVerboseJsonWriter = new ODataVerboseJsonWriter(this, entitySet, entityType, false);
			this.outputInStreamErrorListener = odataVerboseJsonWriter;
			return odataVerboseJsonWriter;
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataCollectionWriter" /> to write a collection of primitive or complex values (as result of a service operation invocation).
		/// </summary>
		/// <param name="itemTypeReference">The item type of the collection being written or null if no metadata is available.</param>
		/// <returns>The created collection writer.</returns>
		// Token: 0x06000E2D RID: 3629 RVA: 0x00032318 File Offset: 0x00030518
		private ODataCollectionWriter CreateODataCollectionWriterImplementation(IEdmTypeReference itemTypeReference)
		{
			ODataVerboseJsonCollectionWriter odataVerboseJsonCollectionWriter = new ODataVerboseJsonCollectionWriter(this, itemTypeReference);
			this.outputInStreamErrorListener = odataVerboseJsonCollectionWriter;
			return odataVerboseJsonCollectionWriter;
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataParameterWriter" /> to write a parameter payload.
		/// </summary>
		/// <param name="functionImport">The function import whose parameters will be written.</param>
		/// <returns>The created parameter writer.</returns>
		// Token: 0x06000E2E RID: 3630 RVA: 0x00032338 File Offset: 0x00030538
		private ODataParameterWriter CreateODataParameterWriterImplementation(IEdmFunctionImport functionImport)
		{
			ODataVerboseJsonParameterWriter odataVerboseJsonParameterWriter = new ODataVerboseJsonParameterWriter(this, functionImport);
			this.outputInStreamErrorListener = odataVerboseJsonParameterWriter;
			return odataVerboseJsonParameterWriter;
		}

		/// <summary>
		/// Writes an in-stream error.
		/// </summary>
		/// <param name="error">The error to write.</param>
		/// <param name="includeDebugInformation">
		/// A flag indicating whether debug information (e.g., the inner error from the <paramref name="error" />) should 
		/// be included in the payload. This should only be used in debug scenarios.
		/// </param>
		// Token: 0x06000E2F RID: 3631 RVA: 0x00032355 File Offset: 0x00030555
		private void WriteInStreamErrorImplementation(ODataError error, bool includeDebugInformation)
		{
			if (this.outputInStreamErrorListener != null)
			{
				this.outputInStreamErrorListener.OnInStreamError();
			}
			ODataJsonWriterUtils.WriteError(base.JsonWriter, null, error, includeDebugInformation, base.MessageWriterSettings.MessageQuotas.MaxNestingDepth, false);
		}

		/// <summary>
		/// Writes an <see cref="T:Microsoft.Data.OData.ODataProperty" /> as message payload.
		/// </summary>
		/// <param name="property">The property to write.</param>
		// Token: 0x06000E30 RID: 3632 RVA: 0x0003238C File Offset: 0x0003058C
		private void WritePropertyImplementation(ODataProperty property)
		{
			ODataVerboseJsonPropertyAndValueSerializer odataVerboseJsonPropertyAndValueSerializer = new ODataVerboseJsonPropertyAndValueSerializer(this);
			odataVerboseJsonPropertyAndValueSerializer.WriteTopLevelProperty(property);
		}

		/// <summary>
		/// Writes a service document with the specified <paramref name="defaultWorkspace" /> 
		/// as message payload.
		/// </summary>
		/// <param name="defaultWorkspace">The default workspace to write in the service document.</param>
		// Token: 0x06000E31 RID: 3633 RVA: 0x000323A8 File Offset: 0x000305A8
		private void WriteServiceDocumentImplementation(ODataWorkspace defaultWorkspace)
		{
			ODataVerboseJsonServiceDocumentSerializer odataVerboseJsonServiceDocumentSerializer = new ODataVerboseJsonServiceDocumentSerializer(this);
			odataVerboseJsonServiceDocumentSerializer.WriteServiceDocument(defaultWorkspace);
		}

		/// <summary>
		/// Writes an <see cref="T:Microsoft.Data.OData.ODataError" /> as the message payload.
		/// </summary>
		/// <param name="error">The error to write.</param>
		/// <param name="includeDebugInformation">
		/// A flag indicating whether debug information (e.g., the inner error from the <paramref name="error" />) should 
		/// be included in the payload. This should only be used in debug scenarios.
		/// </param>
		// Token: 0x06000E32 RID: 3634 RVA: 0x000323C4 File Offset: 0x000305C4
		private void WriteErrorImplementation(ODataError error, bool includeDebugInformation)
		{
			ODataVerboseJsonSerializer odataVerboseJsonSerializer = new ODataVerboseJsonSerializer(this);
			odataVerboseJsonSerializer.WriteTopLevelError(error, includeDebugInformation);
		}

		/// <summary>
		/// Writes the result of a $links query as the message payload.
		/// </summary>
		/// <param name="links">The entity reference links to write as message payload.</param>
		// Token: 0x06000E33 RID: 3635 RVA: 0x000323E0 File Offset: 0x000305E0
		private void WriteEntityReferenceLinksImplementation(ODataEntityReferenceLinks links)
		{
			ODataVerboseJsonEntityReferenceLinkSerializer odataVerboseJsonEntityReferenceLinkSerializer = new ODataVerboseJsonEntityReferenceLinkSerializer(this);
			odataVerboseJsonEntityReferenceLinkSerializer.WriteEntityReferenceLinks(links);
		}

		/// <summary>
		/// Writes a singleton result of a $links query as the message payload.
		/// </summary>
		/// <param name="link">The entity reference link to write as message payload.</param>
		// Token: 0x06000E34 RID: 3636 RVA: 0x000323FC File Offset: 0x000305FC
		private void WriteEntityReferenceLinkImplementation(ODataEntityReferenceLink link)
		{
			ODataVerboseJsonEntityReferenceLinkSerializer odataVerboseJsonEntityReferenceLinkSerializer = new ODataVerboseJsonEntityReferenceLinkSerializer(this);
			odataVerboseJsonEntityReferenceLinkSerializer.WriteEntityReferenceLink(link);
		}

		/// <summary>
		/// The oracle to use to determine the type name to write for entries and values.
		/// </summary>
		// Token: 0x040004B0 RID: 1200
		private readonly AtomAndVerboseJsonTypeNameOracle typeNameOracle = new AtomAndVerboseJsonTypeNameOracle();
	}
}
