using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Base class for all output contexts, defines the interface 
	/// to be implemented by the specific formats.
	/// </summary>
	// Token: 0x020000FA RID: 250
	internal abstract class ODataOutputContext : IDisposable
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="format">The format for this output context.</param>
		/// <param name="messageWriterSettings">Configuration settings of the OData writer.</param>
		/// <param name="writingResponse">true if writing a response message; otherwise false.</param>
		/// <param name="synchronous">true if the output should be written synchronously; false if it should be written asynchronously.</param>
		/// <param name="model">The model to use.</param>
		/// <param name="urlResolver">The optional URL resolver to perform custom URL resolution for URLs written to the payload.</param>
		// Token: 0x06000669 RID: 1641 RVA: 0x0001751C File Offset: 0x0001571C
		protected ODataOutputContext(ODataFormat format, ODataMessageWriterSettings messageWriterSettings, bool writingResponse, bool synchronous, IEdmModel model, IODataUrlResolver urlResolver)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataFormat>(format, "format");
			ExceptionUtils.CheckArgumentNotNull<ODataMessageWriterSettings>(messageWriterSettings, "messageWriterSettings");
			this.format = format;
			this.messageWriterSettings = messageWriterSettings;
			this.writingResponse = writingResponse;
			this.synchronous = synchronous;
			this.model = model ?? EdmCoreModel.Instance;
			this.urlResolver = urlResolver;
			this.edmTypeResolver = EdmTypeWriterResolver.Instance;
		}

		/// <summary>
		/// The message writer settings to be used for writing.
		/// </summary>
		// Token: 0x17000191 RID: 401
		// (get) Token: 0x0600066A RID: 1642 RVA: 0x00017586 File Offset: 0x00015786
		internal ODataMessageWriterSettings MessageWriterSettings
		{
			get
			{
				return this.messageWriterSettings;
			}
		}

		/// <summary>
		/// The version of the OData protocol to use.
		/// </summary>
		// Token: 0x17000192 RID: 402
		// (get) Token: 0x0600066B RID: 1643 RVA: 0x00017590 File Offset: 0x00015790
		internal ODataVersion Version
		{
			get
			{
				return this.messageWriterSettings.Version.Value;
			}
		}

		/// <summary>
		/// Set to true if a response is being written.
		/// </summary>
		// Token: 0x17000193 RID: 403
		// (get) Token: 0x0600066C RID: 1644 RVA: 0x000175B0 File Offset: 0x000157B0
		internal bool WritingResponse
		{
			get
			{
				return this.writingResponse;
			}
		}

		/// <summary>
		/// true if the output should be written synchronously; false if it should be written asynchronously.
		/// </summary>
		// Token: 0x17000194 RID: 404
		// (get) Token: 0x0600066D RID: 1645 RVA: 0x000175B8 File Offset: 0x000157B8
		internal bool Synchronous
		{
			get
			{
				return this.synchronous;
			}
		}

		/// <summary>
		/// The model to use or null if no metadata is available.
		/// </summary>
		// Token: 0x17000195 RID: 405
		// (get) Token: 0x0600066E RID: 1646 RVA: 0x000175C0 File Offset: 0x000157C0
		internal IEdmModel Model
		{
			get
			{
				return this.model;
			}
		}

		/// <summary>
		/// The optional URL resolver to perform custom URL resolution for URLs written to the payload.
		/// </summary>
		// Token: 0x17000196 RID: 406
		// (get) Token: 0x0600066F RID: 1647 RVA: 0x000175C8 File Offset: 0x000157C8
		internal IODataUrlResolver UrlResolver
		{
			get
			{
				return this.urlResolver;
			}
		}

		/// <summary>
		/// The type resolver to use.
		/// </summary>
		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000670 RID: 1648 RVA: 0x000175D0 File Offset: 0x000157D0
		internal EdmTypeResolver EdmTypeResolver
		{
			get
			{
				return this.edmTypeResolver;
			}
		}

		/// <summary>
		/// true if the WCF DS client compatibility format behavior should be used; otherwise false.
		/// </summary>
		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000671 RID: 1649 RVA: 0x000175D8 File Offset: 0x000157D8
		protected internal bool UseClientFormatBehavior
		{
			get
			{
				return this.messageWriterSettings.WriterBehavior.FormatBehaviorKind == ODataBehaviorKind.WcfDataServicesClient;
			}
		}

		/// <summary>
		/// true if the WCF DS server compatibility format behavior should be used; otherwise false.
		/// </summary>
		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000672 RID: 1650 RVA: 0x000175ED File Offset: 0x000157ED
		protected internal bool UseServerFormatBehavior
		{
			get
			{
				return this.messageWriterSettings.WriterBehavior.FormatBehaviorKind == ODataBehaviorKind.WcfDataServicesServer;
			}
		}

		/// <summary>
		/// true if the default format behavior should be used; otherwise false.
		/// </summary>
		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000673 RID: 1651 RVA: 0x00017602 File Offset: 0x00015802
		protected internal bool UseDefaultFormatBehavior
		{
			get
			{
				return this.messageWriterSettings.WriterBehavior.FormatBehaviorKind == ODataBehaviorKind.Default;
			}
		}

		/// <summary>
		/// true if the WCF DS server compatibility API behavior should be used; otherwise false.
		/// </summary>
		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000674 RID: 1652 RVA: 0x00017617 File Offset: 0x00015817
		protected internal bool UseServerApiBehavior
		{
			get
			{
				return this.messageWriterSettings.WriterBehavior.ApiBehaviorKind == ODataBehaviorKind.WcfDataServicesServer;
			}
		}

		/// <summary>
		/// IDisposable.Dispose() implementation to cleanup unmanaged resources of the context.
		/// </summary>
		// Token: 0x06000675 RID: 1653 RVA: 0x0001762C File Offset: 0x0001582C
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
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
		// Token: 0x06000676 RID: 1654 RVA: 0x0001763B File Offset: 0x0001583B
		internal virtual void WriteInStreamError(ODataError error, bool includeDebugInformation)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Error);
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
		// Token: 0x06000677 RID: 1655 RVA: 0x00017645 File Offset: 0x00015845
		internal virtual Task WriteInStreamErrorAsync(ODataError error, bool includeDebugInformation)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Error);
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataWriter" /> to write a feed.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to write entities for.</param>
		/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
		/// <returns>The created writer.</returns>
		/// <remarks>The write must flush the output when it's finished (inside the last Write call).</remarks>
		// Token: 0x06000678 RID: 1656 RVA: 0x0001764F File Offset: 0x0001584F
		internal virtual ODataWriter CreateODataFeedWriter(IEdmEntitySet entitySet, IEdmEntityType entityType)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Feed);
		}

		/// <summary>
		/// Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataWriter" /> to write a feed.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to write entities for.</param>
		/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
		/// <returns>A running task for the created writer.</returns>
		/// <remarks>The write must flush the output when it's finished (inside the last Write call).</remarks>
		// Token: 0x06000679 RID: 1657 RVA: 0x00017658 File Offset: 0x00015858
		internal virtual Task<ODataWriter> CreateODataFeedWriterAsync(IEdmEntitySet entitySet, IEdmEntityType entityType)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Feed);
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataWriter" /> to write an entry.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to write entities for.</param>
		/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
		/// <returns>The created writer.</returns>
		/// <remarks>The write must flush the output when it's finished (inside the last Write call).</remarks>
		// Token: 0x0600067A RID: 1658 RVA: 0x00017661 File Offset: 0x00015861
		internal virtual ODataWriter CreateODataEntryWriter(IEdmEntitySet entitySet, IEdmEntityType entityType)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Entry);
		}

		/// <summary>
		/// Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataWriter" /> to write an entry.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to write entities for.</param>
		/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
		/// <returns>A running task for the created writer.</returns>
		/// <remarks>The write must flush the output when it's finished (inside the last Write call).</remarks>
		// Token: 0x0600067B RID: 1659 RVA: 0x0001766A File Offset: 0x0001586A
		internal virtual Task<ODataWriter> CreateODataEntryWriterAsync(IEdmEntitySet entitySet, IEdmEntityType entityType)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Entry);
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataCollectionWriter" /> to write a collection of primitive or complex values (as result of a service operation invocation).
		/// </summary>
		/// <param name="itemTypeReference">The item type of the collection being written or null if no metadata is available.</param>
		/// <returns>The created collection writer.</returns>
		/// <remarks>The write must flush the output when it's finished (inside the last Write call).</remarks>
		// Token: 0x0600067C RID: 1660 RVA: 0x00017673 File Offset: 0x00015873
		internal virtual ODataCollectionWriter CreateODataCollectionWriter(IEdmTypeReference itemTypeReference)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Collection);
		}

		/// <summary>
		/// Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataCollectionWriter" /> to write a collection of primitive or complex values (as result of a service operation invocation).
		/// </summary>
		/// <param name="itemTypeReference">The item type of the collection being written or null if no metadata is available.</param>
		/// <returns>A running task for the created collection writer.</returns>
		/// <remarks>The write must flush the output when it's finished (inside the last Write call).</remarks>
		// Token: 0x0600067D RID: 1661 RVA: 0x0001767C File Offset: 0x0001587C
		internal virtual Task<ODataCollectionWriter> CreateODataCollectionWriterAsync(IEdmTypeReference itemTypeReference)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Collection);
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataBatchWriter" /> to write a batch of requests or responses.
		/// </summary>
		/// <param name="batchBoundary">The boundary string for the batch structure itself.</param>
		/// <returns>The created batch writer.</returns>
		/// <remarks>We don't plan to make this public!</remarks>
		/// <remarks>
		/// The write must flush the output when it's finished (inside the last Write call).
		/// Since we don't want to support batch format extensibility (at least not yet) this method should remain internal.
		/// </remarks>
		// Token: 0x0600067E RID: 1662 RVA: 0x00017685 File Offset: 0x00015885
		internal virtual ODataBatchWriter CreateODataBatchWriter(string batchBoundary)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Batch);
		}

		/// <summary>
		/// Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataBatchWriter" /> to write a batch of requests or responses.
		/// </summary>
		/// <param name="batchBoundary">The boundary string for the batch structure itself.</param>
		/// <returns>A running task for the created batch writer.</returns>
		/// <remarks>We don't plan to make this public!</remarks>
		/// <remarks>
		/// The write must flush the output when it's finished (inside the last Write call).
		/// Since we don't want to support batch format extensibility (at least not yet) this method should remain internal.
		/// </remarks>
		// Token: 0x0600067F RID: 1663 RVA: 0x0001768F File Offset: 0x0001588F
		internal virtual Task<ODataBatchWriter> CreateODataBatchWriterAsync(string batchBoundary)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Batch);
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataParameterWriter" /> to write a parameter payload.
		/// </summary>
		/// <param name="functionImport">The function import whose parameters will be written.</param>
		/// <returns>The created parameter writer.</returns>
		/// <remarks>The write must flush the output when it's finished (inside the last Write call).</remarks>
		// Token: 0x06000680 RID: 1664 RVA: 0x00017699 File Offset: 0x00015899
		internal virtual ODataParameterWriter CreateODataParameterWriter(IEdmFunctionImport functionImport)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Error);
		}

		/// <summary>
		/// Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataParameterWriter" /> to write a parameter payload.
		/// </summary>
		/// <param name="functionImport">The function import whose parameters will be written.</param>
		/// <returns>A running task for the created parameter writer.</returns>
		/// <remarks>The write must flush the output when it's finished (inside the last Write call).</remarks>
		// Token: 0x06000681 RID: 1665 RVA: 0x000176A3 File Offset: 0x000158A3
		internal virtual Task<ODataParameterWriter> CreateODataParameterWriterAsync(IEdmFunctionImport functionImport)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Error);
		}

		/// <summary>
		/// Writes a service document with the specified <paramref name="defaultWorkspace" /> 
		/// as message payload.
		/// </summary>
		/// <param name="defaultWorkspace">The default workspace to write in the service document.</param>
		/// <remarks>It is the responsibility of this method to flush the output before the method returns.</remarks>
		// Token: 0x06000682 RID: 1666 RVA: 0x000176AD File Offset: 0x000158AD
		internal virtual void WriteServiceDocument(ODataWorkspace defaultWorkspace)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.ServiceDocument);
		}

		/// <summary>
		/// Asynchronously writes a service document with the specified <paramref name="defaultWorkspace" /> 
		/// as message payload.
		/// </summary>
		/// <param name="defaultWorkspace">The default workspace to write in the service document.</param>
		/// <returns>A task representing the asynchronous operation of writing the service document.</returns>
		/// <remarks>It is the responsibility of this method to flush the output before the task finishes.</remarks>
		// Token: 0x06000683 RID: 1667 RVA: 0x000176B6 File Offset: 0x000158B6
		internal virtual Task WriteServiceDocumentAsync(ODataWorkspace defaultWorkspace)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.ServiceDocument);
		}

		/// <summary>
		/// Writes an <see cref="T:Microsoft.Data.OData.ODataProperty" /> as message payload.
		/// </summary>
		/// <param name="property">The property to write.</param>
		/// <remarks>It is the responsibility of this method to flush the output before the method returns.</remarks>
		// Token: 0x06000684 RID: 1668 RVA: 0x000176BF File Offset: 0x000158BF
		internal virtual void WriteProperty(ODataProperty property)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Property);
		}

		/// <summary>
		/// Asynchronously writes an <see cref="T:Microsoft.Data.OData.ODataProperty" /> as message payload.
		/// </summary>
		/// <param name="property">The property to write</param>
		/// <returns>A task representing the asynchronous operation of writing the property.</returns>
		/// <remarks>It is the responsibility of this method to flush the output before the task finishes.</remarks>
		// Token: 0x06000685 RID: 1669 RVA: 0x000176C8 File Offset: 0x000158C8
		internal virtual Task WritePropertyAsync(ODataProperty property)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Property);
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
		// Token: 0x06000686 RID: 1670 RVA: 0x000176D1 File Offset: 0x000158D1
		internal virtual void WriteError(ODataError error, bool includeDebugInformation)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Error);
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
		// Token: 0x06000687 RID: 1671 RVA: 0x000176DB File Offset: 0x000158DB
		internal virtual Task WriteErrorAsync(ODataError error, bool includeDebugInformation)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Error);
		}

		/// <summary>
		/// Writes the result of a $links query as the message payload.
		/// </summary>
		/// <param name="links">The entity reference links to write as message payload.</param>
		/// <param name="entitySet">The entity set of the navigation property.</param>
		/// <param name="navigationProperty">The navigation property for which the entity reference links are being written, or null if none is available.</param>
		/// <remarks>It is the responsibility of this method to flush the output before the method returns.</remarks>
		// Token: 0x06000688 RID: 1672 RVA: 0x000176E5 File Offset: 0x000158E5
		internal virtual void WriteEntityReferenceLinks(ODataEntityReferenceLinks links, IEdmEntitySet entitySet, IEdmNavigationProperty navigationProperty)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.EntityReferenceLinks);
		}

		/// <summary>
		/// Asynchronously writes the result of a $links query as the message payload.
		/// </summary>
		/// <param name="links">The entity reference links to write as message payload.</param>
		/// <param name="entitySet">The entity set of the navigation property.</param>
		/// <param name="navigationProperty">The navigation property for which the entity reference links are being written, or null if none is available.</param>
		/// <returns>A task representing the asynchronous writing of the entity reference links.</returns>
		/// <remarks>It is the responsibility of this method to flush the output before the task finishes.</remarks>
		// Token: 0x06000689 RID: 1673 RVA: 0x000176EE File Offset: 0x000158EE
		internal virtual Task WriteEntityReferenceLinksAsync(ODataEntityReferenceLinks links, IEdmEntitySet entitySet, IEdmNavigationProperty navigationProperty)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.EntityReferenceLinks);
		}

		/// <summary>
		/// Writes a singleton result of a $links query as the message payload.
		/// </summary>
		/// <param name="link">The entity reference link to write as message payload.</param>
		/// <param name="entitySet">The entity set of the navigation property.</param>
		/// <param name="navigationProperty">The navigation property for which the entity reference link is being written, or null if none is available.</param>
		/// <remarks>It is the responsibility of this method to flush the output before the method returns.</remarks>
		// Token: 0x0600068A RID: 1674 RVA: 0x000176F7 File Offset: 0x000158F7
		internal virtual void WriteEntityReferenceLink(ODataEntityReferenceLink link, IEdmEntitySet entitySet, IEdmNavigationProperty navigationProperty)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.EntityReferenceLink);
		}

		/// <summary>
		/// Asynchronously writes a singleton result of a $links query as the message payload.
		/// </summary>
		/// <param name="link">The link result to write as message payload.</param>
		/// <param name="entitySet">The entity set of the navigation property.</param>
		/// <param name="navigationProperty">The navigation property for which the entity reference link is being written, or null if none is available.</param>
		/// <returns>A running task representing the writing of the link.</returns>
		/// <remarks>It is the responsibility of this method to flush the output before the task finishes.</remarks>
		// Token: 0x0600068B RID: 1675 RVA: 0x00017700 File Offset: 0x00015900
		internal virtual Task WriteEntityReferenceLinkAsync(ODataEntityReferenceLink link, IEdmEntitySet entitySet, IEdmNavigationProperty navigationProperty)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.EntityReferenceLink);
		}

		/// <summary>
		/// Writes a single value as the message body.
		/// </summary>
		/// <param name="value">The value to write.</param>
		/// <remarks>It is the responsibility of this method to flush the output before the method returns.</remarks>
		// Token: 0x0600068C RID: 1676 RVA: 0x00017709 File Offset: 0x00015909
		internal virtual void WriteValue(object value)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Value);
		}

		/// <summary>
		/// Asynchronously writes a single value as the message body.
		/// </summary>
		/// <param name="value">The value to write.</param>
		/// <returns>A running task representing the writing of the value.</returns>
		/// <remarks>It is the responsibility of this method to flush the output before the task finishes.</remarks>
		// Token: 0x0600068D RID: 1677 RVA: 0x00017712 File Offset: 0x00015912
		internal virtual Task WriteValueAsync(object value)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Value);
		}

		/// <summary>
		/// Writes the metadata document as the message body.
		/// </summary>
		/// <remarks>It is the responsibility of this method to flush the output before the method returns.</remarks>
		// Token: 0x0600068E RID: 1678 RVA: 0x0001771B File Offset: 0x0001591B
		internal virtual void WriteMetadataDocument()
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.MetadataDocument);
		}

		/// <summary>
		/// Asserts that the input context was created for synchronous operation.
		/// </summary>
		// Token: 0x0600068F RID: 1679 RVA: 0x00017725 File Offset: 0x00015925
		[Conditional("DEBUG")]
		internal void AssertSynchronous()
		{
		}

		/// <summary>
		/// Asserts that the input context was created for asynchronous operation.
		/// </summary>
		// Token: 0x06000690 RID: 1680 RVA: 0x00017727 File Offset: 0x00015927
		[Conditional("DEBUG")]
		internal void AssertAsynchronous()
		{
		}

		/// <summary>
		/// Perform the actual cleanup work.
		/// </summary>
		/// <param name="disposing">If 'true' this method is called from user code; if 'false' it is called by the runtime.</param>
		// Token: 0x06000691 RID: 1681 RVA: 0x00017729 File Offset: 0x00015929
		protected virtual void Dispose(bool disposing)
		{
		}

		/// <summary>
		/// Creates an exception which reports that the specified payload kind if not support by this format.
		/// </summary>
		/// <param name="payloadKind">The payload kind which is not supported.</param>
		/// <returns>An exception to throw.</returns>
		// Token: 0x06000692 RID: 1682 RVA: 0x0001772B File Offset: 0x0001592B
		private ODataException CreatePayloadKindNotSupportedException(ODataPayloadKind payloadKind)
		{
			return new ODataException(Strings.ODataOutputContext_UnsupportedPayloadKindForFormat(this.format.ToString(), payloadKind.ToString()));
		}

		/// <summary>The format for this output context.</summary>
		// Token: 0x04000289 RID: 649
		private readonly ODataFormat format;

		/// <summary>The message writer settings to be used for writing.</summary>
		// Token: 0x0400028A RID: 650
		private readonly ODataMessageWriterSettings messageWriterSettings;

		/// <summary>Set to true if this context is writing a response payload.</summary>
		// Token: 0x0400028B RID: 651
		private readonly bool writingResponse;

		/// <summary>true if the input should be written synchronously; false if it should be written asynchronously.</summary>
		// Token: 0x0400028C RID: 652
		private readonly bool synchronous;

		/// <summary>The model to use.</summary>
		// Token: 0x0400028D RID: 653
		private readonly IEdmModel model;

		/// <summary>The optional URL resolver to perform custom URL resolution for URLs written to the payload.</summary>
		// Token: 0x0400028E RID: 654
		private readonly IODataUrlResolver urlResolver;

		/// <summary>The type resolver to use.</summary>
		// Token: 0x0400028F RID: 655
		private readonly EdmTypeResolver edmTypeResolver;
	}
}
