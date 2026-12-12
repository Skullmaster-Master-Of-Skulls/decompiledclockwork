using System;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Csdl;
using Microsoft.Data.Edm.Library;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Writer class used to write all OData payloads (entries, feeds, metadata documents, service documents, etc.).
	/// </summary>
	// Token: 0x0200028D RID: 653
	public sealed class ODataMessageWriter : IDisposable
	{
		/// <summary> Creates a new <see cref="T:Microsoft.Data.OData.ODataMessageWriter" /> for the given request message. </summary>
		/// <param name="requestMessage">The request message for which to create the writer.</param>
		// Token: 0x060015BB RID: 5563 RVA: 0x0004FF04 File Offset: 0x0004E104
		public ODataMessageWriter(IODataRequestMessage requestMessage)
			: this(requestMessage, null)
		{
		}

		/// <summary> Creates a new <see cref="T:Microsoft.Data.OData.ODataMessageWriter" /> for the given request message and message writer settings. </summary>
		/// <param name="requestMessage">The request message for which to create the writer.</param>
		/// <param name="settings">The message writer settings to use for writing the message payload.</param>
		// Token: 0x060015BC RID: 5564 RVA: 0x0004FF0E File Offset: 0x0004E10E
		public ODataMessageWriter(IODataRequestMessage requestMessage, ODataMessageWriterSettings settings)
			: this(requestMessage, settings, null)
		{
		}

		/// <summary>
		/// Creates a new ODataMessageWriter for the given request message and message writer settings.
		/// </summary>
		/// <param name="requestMessage">The request message for which to create the writer.</param>
		/// <param name="settings">The message writer settings to use for writing the message payload.</param>
		/// <param name="model">The model to use.</param>
		// Token: 0x060015BD RID: 5565 RVA: 0x0004FF1C File Offset: 0x0004E11C
		public ODataMessageWriter(IODataRequestMessage requestMessage, ODataMessageWriterSettings settings, IEdmModel model)
		{
			this.writerPayloadKind = ODataPayloadKind.Unsupported;
			base..ctor();
			ExceptionUtils.CheckArgumentNotNull<IODataRequestMessage>(requestMessage, "requestMessage");
			this.settings = ((settings == null) ? new ODataMessageWriterSettings() : new ODataMessageWriterSettings(settings));
			this.writingResponse = false;
			this.urlResolver = requestMessage as IODataUrlResolver;
			this.model = model ?? EdmCoreModel.Instance;
			WriterValidationUtils.ValidateMessageWriterSettings(this.settings, this.writingResponse);
			this.message = new ODataRequestMessage(requestMessage, true, this.settings.DisableMessageStreamDisposal, -1L);
		}

		/// <summary> Creates a new <see cref="T:Microsoft.Data.OData.ODataMessageWriter" /> for the given response message. </summary>
		/// <param name="responseMessage">The response message for which to create the writer.</param>
		// Token: 0x060015BE RID: 5566 RVA: 0x0004FFA9 File Offset: 0x0004E1A9
		public ODataMessageWriter(IODataResponseMessage responseMessage)
			: this(responseMessage, null)
		{
		}

		/// <summary> Creates a new <see cref="T:Microsoft.Data.OData.ODataMessageWriter" /> for the given response message and message writer settings. </summary>
		/// <param name="responseMessage">The response message for which to create the writer.</param>
		/// <param name="settings">The message writer settings to use for writing the message payload.</param>
		// Token: 0x060015BF RID: 5567 RVA: 0x0004FFB3 File Offset: 0x0004E1B3
		public ODataMessageWriter(IODataResponseMessage responseMessage, ODataMessageWriterSettings settings)
			: this(responseMessage, settings, null)
		{
		}

		/// <summary>
		/// Creates a new ODataMessageWriter for the given response message and message writer settings.
		/// </summary>
		/// <param name="responseMessage">The response message for which to create the writer.</param>
		/// <param name="settings">The message writer settings to use for writing the message payload.</param>
		/// <param name="model">The model to use.</param>
		// Token: 0x060015C0 RID: 5568 RVA: 0x0004FFC0 File Offset: 0x0004E1C0
		public ODataMessageWriter(IODataResponseMessage responseMessage, ODataMessageWriterSettings settings, IEdmModel model)
		{
			this.writerPayloadKind = ODataPayloadKind.Unsupported;
			base..ctor();
			ExceptionUtils.CheckArgumentNotNull<IODataResponseMessage>(responseMessage, "responseMessage");
			this.settings = ((settings == null) ? new ODataMessageWriterSettings() : new ODataMessageWriterSettings(settings));
			this.writingResponse = true;
			this.urlResolver = responseMessage as IODataUrlResolver;
			this.model = model ?? EdmCoreModel.Instance;
			WriterValidationUtils.ValidateMessageWriterSettings(this.settings, this.writingResponse);
			this.message = new ODataResponseMessage(responseMessage, true, this.settings.DisableMessageStreamDisposal, -1L);
			string annotationFilter = responseMessage.PreferenceAppliedHeader().AnnotationFilter;
			if (!string.IsNullOrEmpty(annotationFilter))
			{
				this.settings.ShouldIncludeAnnotation = ODataUtils.CreateAnnotationFilter(annotationFilter);
			}
		}

		/// <summary>
		/// The message writer settings to use when writing the message payload.
		/// </summary>
		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x060015C1 RID: 5569 RVA: 0x00050072 File Offset: 0x0004E272
		internal ODataMessageWriterSettings Settings
		{
			get
			{
				return this.settings;
			}
		}

		/// <summary>
		/// The media type resolver to use when interpreting the content type.
		/// </summary>
		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x060015C2 RID: 5570 RVA: 0x0005007C File Offset: 0x0004E27C
		private MediaTypeResolver MediaTypeResolver
		{
			get
			{
				if (this.mediaTypeResolver == null)
				{
					this.mediaTypeResolver = MediaTypeResolver.GetWriterMediaTypeResolver(this.settings.Version.Value);
				}
				return this.mediaTypeResolver;
			}
		}

		/// <summary> Creates an <see cref="T:Microsoft.Data.OData.ODataWriter" /> to write a feed. </summary>
		/// <returns>The created writer.</returns>
		// Token: 0x060015C3 RID: 5571 RVA: 0x000500B5 File Offset: 0x0004E2B5
		public ODataWriter CreateODataFeedWriter()
		{
			return this.CreateODataFeedWriter(null, null);
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataWriter" /> to write a feed.
		/// </summary>
		/// <returns>The created writer.</returns>
		/// <param name="entitySet">The entity set we are going to write entities for.</param>
		// Token: 0x060015C4 RID: 5572 RVA: 0x000500BF File Offset: 0x0004E2BF
		public ODataWriter CreateODataFeedWriter(IEdmEntitySet entitySet)
		{
			return this.CreateODataFeedWriter(entitySet, null);
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataWriter" /> to write a feed.
		/// </summary>
		/// <returns>The created writer.</returns>
		/// <param name="entitySet">The entity set we are going to write entities for.</param>
		/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
		// Token: 0x060015C5 RID: 5573 RVA: 0x000500E8 File Offset: 0x0004E2E8
		public ODataWriter CreateODataFeedWriter(IEdmEntitySet entitySet, IEdmEntityType entityType)
		{
			this.VerifyCanCreateODataFeedWriter();
			return this.WriteToOutput<ODataWriter>(ODataPayloadKind.Feed, null, (ODataOutputContext context) => context.CreateODataFeedWriter(entitySet, entityType));
		}

		/// <summary> Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataWriter" /> to write a feed. </summary>
		/// <returns>A running task for the created writer.</returns>
		// Token: 0x060015C6 RID: 5574 RVA: 0x00050123 File Offset: 0x0004E323
		public Task<ODataWriter> CreateODataFeedWriterAsync()
		{
			return this.CreateODataFeedWriterAsync(null, null);
		}

		/// <summary>
		/// Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataWriter" /> to write a feed.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to write entities for.</param>
		/// <returns>A running task for the created writer.</returns>
		// Token: 0x060015C7 RID: 5575 RVA: 0x0005012D File Offset: 0x0004E32D
		public Task<ODataWriter> CreateODataFeedWriterAsync(IEdmEntitySet entitySet)
		{
			return this.CreateODataFeedWriterAsync(entitySet, null);
		}

		/// <summary>
		/// Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataWriter" /> to write a feed.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to write entities for.</param>
		/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
		/// <returns>A running task for the created writer.</returns>
		// Token: 0x060015C8 RID: 5576 RVA: 0x00050154 File Offset: 0x0004E354
		public Task<ODataWriter> CreateODataFeedWriterAsync(IEdmEntitySet entitySet, IEdmEntityType entityType)
		{
			this.VerifyCanCreateODataFeedWriter();
			return this.WriteToOutputAsync<ODataWriter>(ODataPayloadKind.Feed, null, (ODataOutputContext context) => context.CreateODataFeedWriterAsync(entitySet, entityType));
		}

		/// <summary> Creates an <see cref="T:Microsoft.Data.OData.ODataWriter" /> to write an entry. </summary>
		/// <returns>The created writer.</returns>
		// Token: 0x060015C9 RID: 5577 RVA: 0x0005018F File Offset: 0x0004E38F
		public ODataWriter CreateODataEntryWriter()
		{
			return this.CreateODataEntryWriter(null, null);
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataWriter" /> to write an entry.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to write entities for.</param>
		/// <returns>The created writer.</returns>
		// Token: 0x060015CA RID: 5578 RVA: 0x00050199 File Offset: 0x0004E399
		public ODataWriter CreateODataEntryWriter(IEdmEntitySet entitySet)
		{
			return this.CreateODataEntryWriter(entitySet, null);
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataWriter" /> to write an entry.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to write entities for.</param>
		/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
		/// <returns>The created writer.</returns>
		// Token: 0x060015CB RID: 5579 RVA: 0x000501C0 File Offset: 0x0004E3C0
		public ODataWriter CreateODataEntryWriter(IEdmEntitySet entitySet, IEdmEntityType entityType)
		{
			this.VerifyCanCreateODataEntryWriter();
			return this.WriteToOutput<ODataWriter>(ODataPayloadKind.Entry, null, (ODataOutputContext context) => context.CreateODataEntryWriter(entitySet, entityType));
		}

		/// <summary> Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataWriter" /> to write an entry. </summary>
		/// <returns>A running task for the created writer.</returns>
		// Token: 0x060015CC RID: 5580 RVA: 0x000501FB File Offset: 0x0004E3FB
		public Task<ODataWriter> CreateODataEntryWriterAsync()
		{
			return this.CreateODataEntryWriterAsync(null, null);
		}

		/// <summary>
		/// Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataWriter" /> to write an entry.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to write entities for.</param>
		/// <returns>A running task for the created writer.</returns>
		// Token: 0x060015CD RID: 5581 RVA: 0x00050205 File Offset: 0x0004E405
		public Task<ODataWriter> CreateODataEntryWriterAsync(IEdmEntitySet entitySet)
		{
			return this.CreateODataEntryWriterAsync(entitySet, null);
		}

		/// <summary>
		/// Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataWriter" /> to write an entry.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to write entities for.</param>
		/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
		/// <returns>A running task for the created writer.</returns>
		// Token: 0x060015CE RID: 5582 RVA: 0x0005022C File Offset: 0x0004E42C
		public Task<ODataWriter> CreateODataEntryWriterAsync(IEdmEntitySet entitySet, IEdmEntityType entityType)
		{
			this.VerifyCanCreateODataEntryWriter();
			return this.WriteToOutputAsync<ODataWriter>(ODataPayloadKind.Entry, null, (ODataOutputContext context) => context.CreateODataEntryWriterAsync(entitySet, entityType));
		}

		/// <summary> Creates an <see cref="T:Microsoft.Data.OData.ODataCollectionWriter" /> to write a collection of primitive or complex values (as result of a service operation invocation). </summary>
		/// <returns>The created collection writer.</returns>
		// Token: 0x060015CF RID: 5583 RVA: 0x00050267 File Offset: 0x0004E467
		public ODataCollectionWriter CreateODataCollectionWriter()
		{
			return this.CreateODataCollectionWriter(null);
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataCollectionWriter" /> to write a collection of primitive or complex values (as result of a service operation invocation).
		/// </summary>
		/// <param name="itemTypeReference">The item type of the collection being written or null if no metadata is available.</param>
		/// <returns>The created collection writer.</returns>
		// Token: 0x060015D0 RID: 5584 RVA: 0x00050288 File Offset: 0x0004E488
		public ODataCollectionWriter CreateODataCollectionWriter(IEdmTypeReference itemTypeReference)
		{
			this.VerifyCanCreateODataCollectionWriter(itemTypeReference);
			return this.WriteToOutput<ODataCollectionWriter>(ODataPayloadKind.Collection, null, (ODataOutputContext context) => context.CreateODataCollectionWriter(itemTypeReference));
		}

		/// <summary> Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataCollectionWriter" /> to write a collection of primitive or complex values (as result of a service operation invocation). </summary>
		/// <returns>A running task for the created collection writer.</returns>
		// Token: 0x060015D1 RID: 5585 RVA: 0x000502C2 File Offset: 0x0004E4C2
		public Task<ODataCollectionWriter> CreateODataCollectionWriterAsync()
		{
			return this.CreateODataCollectionWriterAsync(null);
		}

		/// <summary>
		/// Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataCollectionWriter" /> to write a collection of primitive or complex values (as result of a service operation invocation).
		/// </summary>
		/// <param name="itemTypeReference">The item type of the collection being written or null if no metadata is available.</param>
		/// <returns>A running task for the created collection writer.</returns>
		// Token: 0x060015D2 RID: 5586 RVA: 0x000502E4 File Offset: 0x0004E4E4
		public Task<ODataCollectionWriter> CreateODataCollectionWriterAsync(IEdmTypeReference itemTypeReference)
		{
			this.VerifyCanCreateODataCollectionWriter(itemTypeReference);
			return this.WriteToOutputAsync<ODataCollectionWriter>(ODataPayloadKind.Collection, null, (ODataOutputContext context) => context.CreateODataCollectionWriterAsync(itemTypeReference));
		}

		/// <summary> Creates an <see cref="T:Microsoft.Data.OData.ODataBatchWriter" /> to write a batch of requests or responses. </summary>
		/// <returns>The created batch writer.</returns>
		// Token: 0x060015D3 RID: 5587 RVA: 0x0005032C File Offset: 0x0004E52C
		public ODataBatchWriter CreateODataBatchWriter()
		{
			this.VerifyCanCreateODataBatchWriter();
			return this.WriteToOutput<ODataBatchWriter>(ODataPayloadKind.Batch, null, (ODataOutputContext context) => context.CreateODataBatchWriter(this.batchBoundary));
		}

		/// <summary> Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataBatchWriter" /> to write a batch of requests or responses. </summary>
		/// <returns>A running task for the created batch writer.</returns>
		// Token: 0x060015D4 RID: 5588 RVA: 0x00050357 File Offset: 0x0004E557
		public Task<ODataBatchWriter> CreateODataBatchWriterAsync()
		{
			this.VerifyCanCreateODataBatchWriter();
			return this.WriteToOutputAsync<ODataBatchWriter>(ODataPayloadKind.Batch, null, (ODataOutputContext context) => context.CreateODataBatchWriterAsync(this.batchBoundary));
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataParameterWriter" /> to write a parameter payload.
		/// </summary>
		/// <param name="functionImport">The function import whose parameters will be written.</param>
		/// <returns>The created parameter writer.</returns>
		// Token: 0x060015D5 RID: 5589 RVA: 0x0005038C File Offset: 0x0004E58C
		public ODataParameterWriter CreateODataParameterWriter(IEdmFunctionImport functionImport)
		{
			this.VerifyCanCreateODataParameterWriter(functionImport);
			return this.WriteToOutput<ODataParameterWriter>(ODataPayloadKind.Parameter, new Action(this.VerifyODataParameterWriterHeaders), (ODataOutputContext context) => context.CreateODataParameterWriter(functionImport));
		}

		/// <summary>
		/// Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataParameterWriter" /> to write a parameter payload.
		/// </summary>
		/// <param name="functionImport">The function import whose parameters will be written.</param>
		/// <returns>A running task for the created parameter writer.</returns>
		// Token: 0x060015D6 RID: 5590 RVA: 0x000503E8 File Offset: 0x0004E5E8
		public Task<ODataParameterWriter> CreateODataParameterWriterAsync(IEdmFunctionImport functionImport)
		{
			this.VerifyCanCreateODataParameterWriter(functionImport);
			return this.WriteToOutputAsync<ODataParameterWriter>(ODataPayloadKind.Parameter, new Action(this.VerifyODataParameterWriterHeaders), (ODataOutputContext context) => context.CreateODataParameterWriterAsync(functionImport));
		}

		/// <summary> Writes a service document with the specified <paramref name="defaultWorkspace" /> as the message payload. </summary>
		/// <param name="defaultWorkspace">The default workspace to write in the service document.</param>
		// Token: 0x060015D7 RID: 5591 RVA: 0x00050444 File Offset: 0x0004E644
		public void WriteServiceDocument(ODataWorkspace defaultWorkspace)
		{
			this.VerifyCanWriteServiceDocument(defaultWorkspace);
			this.WriteToOutput(ODataPayloadKind.ServiceDocument, null, delegate(ODataOutputContext context)
			{
				context.WriteServiceDocument(defaultWorkspace);
			});
		}

		/// <summary> Asynchronously writes a service document with the specified <paramref name="defaultWorkspace" /> as the message payload. </summary>
		/// <returns>A task representing the asynchronous operation of writing the service document.</returns>
		/// <param name="defaultWorkspace">The default workspace to write in the service document.</param>
		// Token: 0x060015D8 RID: 5592 RVA: 0x00050494 File Offset: 0x0004E694
		public Task WriteServiceDocumentAsync(ODataWorkspace defaultWorkspace)
		{
			this.VerifyCanWriteServiceDocument(defaultWorkspace);
			return this.WriteToOutputAsync(ODataPayloadKind.ServiceDocument, null, (ODataOutputContext context) => context.WriteServiceDocumentAsync(defaultWorkspace));
		}

		/// <summary> Writes an <see cref="T:Microsoft.Data.OData.ODataProperty" /> as the message payload. </summary>
		/// <param name="property">The property to write.</param>
		// Token: 0x060015D9 RID: 5593 RVA: 0x000504E4 File Offset: 0x0004E6E4
		public void WriteProperty(ODataProperty property)
		{
			this.VerifyCanWriteProperty(property);
			this.WriteToOutput(ODataPayloadKind.Property, null, delegate(ODataOutputContext context)
			{
				context.WriteProperty(property);
			});
		}

		/// <summary> Asynchronously writes an <see cref="T:Microsoft.Data.OData.ODataProperty" /> as the message payload. </summary>
		/// <returns>A task representing the asynchronous operation of writing the property.</returns>
		/// <param name="property">The property to write</param>
		// Token: 0x060015DA RID: 5594 RVA: 0x00050534 File Offset: 0x0004E734
		public Task WritePropertyAsync(ODataProperty property)
		{
			this.VerifyCanWriteProperty(property);
			return this.WriteToOutputAsync(ODataPayloadKind.Property, null, (ODataOutputContext context) => context.WritePropertyAsync(property));
		}

		/// <summary> Writes an <see cref="T:Microsoft.Data.OData.ODataError" /> as the message payload. </summary>
		/// <param name="error">The error to write.</param>
		/// <param name="includeDebugInformation"> A flag indicating whether debug information (for example, the inner error from the <paramref name="error" />) should be included in the payload. This should only be used in debug scenarios. </param>
		// Token: 0x060015DB RID: 5595 RVA: 0x0005058C File Offset: 0x0004E78C
		public void WriteError(ODataError error, bool includeDebugInformation)
		{
			if (this.outputContext == null)
			{
				this.VerifyCanWriteTopLevelError(error);
				this.WriteToOutput(ODataPayloadKind.Error, null, delegate(ODataOutputContext context)
				{
					context.WriteError(error, includeDebugInformation);
				});
				return;
			}
			this.VerifyCanWriteInStreamError(error);
			this.outputContext.WriteInStreamError(error, includeDebugInformation);
		}

		/// <summary> Asynchronously writes an <see cref="T:Microsoft.Data.OData.ODataError" /> as the message payload. </summary>
		/// <returns>A task representing the asynchronous operation of writing the error.</returns>
		/// <param name="error">The error to write.</param>
		/// <param name="includeDebugInformation"> A flag indicating whether debug information (for example, the inner error from the <paramref name="error" />) should be included in the payload. This should only be used in debug scenarios. </param>
		// Token: 0x060015DC RID: 5596 RVA: 0x00050620 File Offset: 0x0004E820
		public Task WriteErrorAsync(ODataError error, bool includeDebugInformation)
		{
			if (this.outputContext == null)
			{
				this.VerifyCanWriteTopLevelError(error);
				return this.WriteToOutputAsync(ODataPayloadKind.Error, null, (ODataOutputContext context) => context.WriteErrorAsync(error, includeDebugInformation));
			}
			this.VerifyCanWriteInStreamError(error);
			return this.outputContext.WriteInStreamErrorAsync(error, includeDebugInformation);
		}

		/// <summary> Writes the result of a $links query as the message payload. </summary>
		/// <param name="links">The entity reference links to write as message payload.</param>
		// Token: 0x060015DD RID: 5597 RVA: 0x00050695 File Offset: 0x0004E895
		public void WriteEntityReferenceLinks(ODataEntityReferenceLinks links)
		{
			this.WriteEntityReferenceLinks(links, null, null);
		}

		/// <summary>
		/// Writes the result of a $links query as the message payload.
		/// </summary>
		/// <param name="links">The entity reference links to write as message payload.</param>
		/// <param name="entitySet">The entity set of the navigation property.</param>
		/// <param name="navigationProperty">The navigation property for which the entity reference links are being written, or null if none is available.</param>
		// Token: 0x060015DE RID: 5598 RVA: 0x000506D8 File Offset: 0x0004E8D8
		public void WriteEntityReferenceLinks(ODataEntityReferenceLinks links, IEdmEntitySet entitySet, IEdmNavigationProperty navigationProperty)
		{
			this.VerifyCanWriteEntityReferenceLinks(links, navigationProperty);
			this.WriteToOutput(ODataPayloadKind.EntityReferenceLinks, delegate
			{
				this.VerifyEntityReferenceLinksHeaders(links);
			}, delegate(ODataOutputContext context)
			{
				context.WriteEntityReferenceLinks(links, entitySet, navigationProperty);
			});
		}

		/// <summary> Asynchronously writes the result of a $links query as the message payload. </summary>
		/// <returns>A task representing the asynchronous writing of the entity reference links.</returns>
		/// <param name="links">The entity reference links to write as message payload.</param>
		// Token: 0x060015DF RID: 5599 RVA: 0x00050738 File Offset: 0x0004E938
		public Task WriteEntityReferenceLinksAsync(ODataEntityReferenceLinks links)
		{
			return this.WriteEntityReferenceLinksAsync(links, null, null);
		}

		/// <summary>
		/// Asynchronously writes the result of a $links query as the message payload.
		/// </summary>
		/// <param name="links">The entity reference links to write as message payload.</param>
		/// <param name="entitySet">The entity set of the navigation property.</param>
		/// <param name="navigationProperty">The navigation property for which the entity reference links are being written, or null if none is available.</param>
		/// <returns>A task representing the asynchronous writing of the entity reference links.</returns>
		// Token: 0x060015E0 RID: 5600 RVA: 0x00050778 File Offset: 0x0004E978
		public Task WriteEntityReferenceLinksAsync(ODataEntityReferenceLinks links, IEdmEntitySet entitySet, IEdmNavigationProperty navigationProperty)
		{
			this.VerifyCanWriteEntityReferenceLinks(links, navigationProperty);
			return this.WriteToOutputAsync(ODataPayloadKind.EntityReferenceLinks, delegate
			{
				this.VerifyEntityReferenceLinksHeaders(links);
			}, (ODataOutputContext context) => context.WriteEntityReferenceLinksAsync(links, entitySet, navigationProperty));
		}

		/// <summary> Writes a singleton result of a $links query as the message payload. </summary>
		/// <param name="link">The entity reference link to write as the message payload.</param>
		// Token: 0x060015E1 RID: 5601 RVA: 0x000507D8 File Offset: 0x0004E9D8
		public void WriteEntityReferenceLink(ODataEntityReferenceLink link)
		{
			this.WriteEntityReferenceLink(link, null, null);
		}

		/// <summary>
		/// Writes a singleton result of a $links query as the message payload.
		/// </summary>
		/// <param name="link">The entity reference link to write as message payload.</param>
		/// <param name="entitySet">The entity set of the navigation property.</param>
		/// <param name="navigationProperty">The navigation property for which the entity reference link is being written, or null if none is available.</param>
		// Token: 0x060015E2 RID: 5602 RVA: 0x00050808 File Offset: 0x0004EA08
		public void WriteEntityReferenceLink(ODataEntityReferenceLink link, IEdmEntitySet entitySet, IEdmNavigationProperty navigationProperty)
		{
			this.VerifyCanWriteEntityReferenceLink(link);
			this.WriteToOutput(ODataPayloadKind.EntityReferenceLink, null, delegate(ODataOutputContext context)
			{
				context.WriteEntityReferenceLink(link, entitySet, navigationProperty);
			});
		}

		/// <summary> Asynchronously writes a singleton result of a $links query as the message payload. </summary>
		/// <returns>A running task representing the writing of the link.</returns>
		/// <param name="link">The link result to write as the message payload.</param>
		// Token: 0x060015E3 RID: 5603 RVA: 0x00050850 File Offset: 0x0004EA50
		public Task WriteEntityReferenceLinkAsync(ODataEntityReferenceLink link)
		{
			return this.WriteEntityReferenceLinkAsync(link, null, null);
		}

		/// <summary>
		/// Asynchronously writes a singleton result of a $links query as the message payload.
		/// </summary>
		/// <param name="link">The link result to write as message payload.</param>
		/// <param name="entitySet">The entity set of the navigation property.</param>
		/// <param name="navigationProperty">The navigation property information for the link being written, or null if none is available.</param>
		/// <returns>A running task representing the writing of the link.</returns>
		// Token: 0x060015E4 RID: 5604 RVA: 0x00050880 File Offset: 0x0004EA80
		public Task WriteEntityReferenceLinkAsync(ODataEntityReferenceLink link, IEdmEntitySet entitySet, IEdmNavigationProperty navigationProperty)
		{
			this.VerifyCanWriteEntityReferenceLink(link);
			return this.WriteToOutputAsync(ODataPayloadKind.EntityReferenceLink, null, (ODataOutputContext context) => context.WriteEntityReferenceLinkAsync(link, entitySet, navigationProperty));
		}

		/// <summary> Writes a single value as the message body. </summary>
		/// <param name="value">The value to write.</param>
		// Token: 0x060015E5 RID: 5605 RVA: 0x000508E0 File Offset: 0x0004EAE0
		public void WriteValue(object value)
		{
			ODataPayloadKind odataPayloadKind = this.VerifyCanWriteValue(value);
			this.WriteToOutput(odataPayloadKind, null, delegate(ODataOutputContext context)
			{
				context.WriteValue(value);
			});
		}

		/// <summary> Asynchronously writes a single value as the message body. </summary>
		/// <returns>A running task representing the writing of the value.</returns>
		/// <param name="value">The value to write.</param>
		// Token: 0x060015E6 RID: 5606 RVA: 0x00050934 File Offset: 0x0004EB34
		public Task WriteValueAsync(object value)
		{
			ODataPayloadKind odataPayloadKind = this.VerifyCanWriteValue(value);
			return this.WriteToOutputAsync(odataPayloadKind, null, (ODataOutputContext context) => context.WriteValueAsync(value));
		}

		/// <summary> Writes the metadata document as the message body. </summary>
		// Token: 0x060015E7 RID: 5607 RVA: 0x00050977 File Offset: 0x0004EB77
		public void WriteMetadataDocument()
		{
			this.VerifyCanWriteMetadataDocument();
			this.WriteToOutput(ODataPayloadKind.MetadataDocument, new Action(this.VerifyMetadataDocumentHeaders), delegate(ODataOutputContext context)
			{
				context.WriteMetadataDocument();
			});
		}

		/// <summary><see cref="M:System.IDisposable.Dispose()" /> implementation to cleanup unmanaged resources of the writer. </summary>
		// Token: 0x060015E8 RID: 5608 RVA: 0x000509B0 File Offset: 0x0004EBB0
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>
		/// Sets the content-type and data service version headers on the message used by the message writer.
		/// This method can be called if it is important to set all the message headers before calling any of the
		/// write (or writer creation) methods on the <see cref="T:Microsoft.Data.OData.ODataMessageWriter" />.
		/// If it is sufficient to set the headers when the write (or writer creation) methods on the <see cref="T:Microsoft.Data.OData.ODataMessageWriter" />
		/// are called, you don't have to call this method and setting the headers will happen automatically.
		/// </summary>
		/// <param name="payloadKind">The kind of payload to be written with this message writer.</param>
		/// <returns>The <see cref="T:Microsoft.Data.OData.ODataFormat" /> used for the specified <paramref name="payloadKind" />.</returns>
		// Token: 0x060015E9 RID: 5609 RVA: 0x000509BF File Offset: 0x0004EBBF
		internal ODataFormat SetHeaders(ODataPayloadKind payloadKind)
		{
			this.writerPayloadKind = payloadKind;
			this.EnsureODataVersion();
			this.EnsureODataFormatAndContentType();
			return this.format;
		}

		/// <summary>
		/// If no headers have been set, sets the content-type and data service version headers on the message used by the message writer.
		/// If headers have been set explicitly (via ODataUtils.SetHeaderForPayload) this method verifies that the payload kind used to 
		/// create the headers is the same as the one being passed in <paramref name="payloadKind" />.
		/// </summary>
		/// <param name="payloadKind">The kind of payload to be written with this message writer.</param>
		// Token: 0x060015EA RID: 5610 RVA: 0x000509DA File Offset: 0x0004EBDA
		private void SetOrVerifyHeaders(ODataPayloadKind payloadKind)
		{
			this.VerifyPayloadKind(payloadKind);
			if (this.writerPayloadKind == ODataPayloadKind.Unsupported)
			{
				this.SetHeaders(payloadKind);
			}
		}

		/// <summary>
		/// Ensures that the version of the OData protocol is set.
		/// </summary>
		/// <remarks>
		/// If a version is specified explicitly on the writer settings, it is used.
		/// Otherwise the method tries to read the version from the message headers.
		/// If there is a version header but the value cannot be parsed, we fail.
		/// If there is no version header, we fall back to the default version.
		/// </remarks>
		// Token: 0x060015EB RID: 5611 RVA: 0x000509F8 File Offset: 0x0004EBF8
		private void EnsureODataVersion()
		{
			if (this.settings.Version == null)
			{
				this.settings.Version = new ODataVersion?(ODataUtilsInternal.GetDataServiceVersion(this.message, ODataVersion.V3));
			}
			else
			{
				ODataUtilsInternal.SetDataServiceVersion(this.message, this.settings);
			}
			if (this.settings.Version >= ODataVersion.V3 && this.settings.WriterBehavior.FormatBehaviorKind != ODataBehaviorKind.Default)
			{
				this.settings.WriterBehavior.UseDefaultFormatBehavior();
			}
		}

		/// <summary>
		/// Ensures that the OData format is computed and set; if needed, sets the content type
		/// header of the message.
		/// </summary>
		/// <remarks>
		/// This method computes and ensures that a content type exists and computes the 
		/// OData format from it. If a content type is explicitly specified through 
		/// <see cref="M:Microsoft.Data.OData.ODataUtils.SetHeadersForPayload(Microsoft.Data.OData.ODataMessageWriter,Microsoft.Data.OData.ODataPayloadKind)" />
		/// or <see cref="M:Microsoft.Data.OData.ODataMessageWriterSettings.SetContentType(System.String,System.String)" /> it will be used. If no
		/// content type is specified in either place, the message headers are checked for
		/// a content type header.
		/// If the content type is computed from settings, the content type header is set on the message.
		/// </remarks>
		// Token: 0x060015EC RID: 5612 RVA: 0x00050A90 File Offset: 0x0004EC90
		private void EnsureODataFormatAndContentType()
		{
			string text = null;
			if (this.settings.UseFormat == null)
			{
				text = this.message.GetHeader("Content-Type");
				text = ((text == null) ? null : text.Trim());
			}
			if (!string.IsNullOrEmpty(text))
			{
				ODataPayloadKind odataPayloadKind;
				this.format = MediaTypeUtils.GetFormatFromContentType(text, new ODataPayloadKind[] { this.writerPayloadKind }, this.MediaTypeResolver, out this.mediaType, out this.encoding, out odataPayloadKind, out this.batchBoundary);
				if (this.settings.HasJsonPaddingFunction())
				{
					text = MediaTypeUtils.AlterContentTypeForJsonPadding(text);
					this.message.SetHeader("Content-Type", text);
					return;
				}
			}
			else
			{
				this.format = MediaTypeUtils.GetContentTypeFromSettings(this.settings, this.writerPayloadKind, this.MediaTypeResolver, out this.mediaType, out this.encoding);
				if (this.writerPayloadKind == ODataPayloadKind.Batch)
				{
					this.batchBoundary = ODataBatchWriterUtils.CreateBatchBoundary(this.writingResponse);
					text = ODataBatchWriterUtils.CreateMultipartMixedContentType(this.batchBoundary);
				}
				else
				{
					this.batchBoundary = null;
					text = HttpUtils.BuildContentType(this.mediaType, this.encoding);
				}
				if (this.settings.HasJsonPaddingFunction())
				{
					text = MediaTypeUtils.AlterContentTypeForJsonPadding(text);
				}
				this.message.SetHeader("Content-Type", text);
			}
		}

		/// <summary>
		/// Verifies that feed writer can be created.
		/// </summary>
		// Token: 0x060015ED RID: 5613 RVA: 0x00050BCA File Offset: 0x0004EDCA
		private void VerifyCanCreateODataFeedWriter()
		{
			this.VerifyWriterNotDisposedAndNotUsed();
		}

		/// <summary>
		/// Verifies that entry writer can be created.
		/// </summary>
		// Token: 0x060015EE RID: 5614 RVA: 0x00050BD2 File Offset: 0x0004EDD2
		private void VerifyCanCreateODataEntryWriter()
		{
			this.VerifyWriterNotDisposedAndNotUsed();
		}

		/// <summary>
		/// Verifies that collection writer can be created.
		/// </summary>
		/// <param name="itemTypeReference">The item type of the collection being written or null if no metadata is available.</param>
		// Token: 0x060015EF RID: 5615 RVA: 0x00050BDA File Offset: 0x0004EDDA
		private void VerifyCanCreateODataCollectionWriter(IEdmTypeReference itemTypeReference)
		{
			if (itemTypeReference != null && !itemTypeReference.IsPrimitive() && !itemTypeReference.IsComplex())
			{
				throw new ODataException(Strings.ODataMessageWriter_NonCollectionType(itemTypeReference.ODataFullName()));
			}
			this.VerifyWriterNotDisposedAndNotUsed();
		}

		/// <summary>
		/// Verifies that batch writer can be created.
		/// </summary>
		// Token: 0x060015F0 RID: 5616 RVA: 0x00050C06 File Offset: 0x0004EE06
		private void VerifyCanCreateODataBatchWriter()
		{
			this.VerifyWriterNotDisposedAndNotUsed();
		}

		/// <summary>
		/// Verifies that parameter writer can be created.
		/// </summary>
		/// <param name="functionImport">The function import whose parameters will be written.</param>
		// Token: 0x060015F1 RID: 5617 RVA: 0x00050C0E File Offset: 0x0004EE0E
		private void VerifyCanCreateODataParameterWriter(IEdmFunctionImport functionImport)
		{
			if (this.writingResponse)
			{
				throw new ODataException(Strings.ODataParameterWriter_CannotCreateParameterWriterOnResponseMessage);
			}
			if (functionImport != null && !this.model.IsUserModel())
			{
				throw new ODataException(Strings.ODataMessageWriter_CannotSpecifyFunctionImportWithoutModel);
			}
			this.VerifyWriterNotDisposedAndNotUsed();
		}

		/// <summary>
		/// Verifies headers for parameter payload.
		/// </summary>
		// Token: 0x060015F2 RID: 5618 RVA: 0x00050C44 File Offset: 0x0004EE44
		private void VerifyODataParameterWriterHeaders()
		{
			ODataVersionChecker.CheckParameterPayload(this.settings.Version.Value);
		}

		/// <summary>
		/// Verifies that service document can be written.
		/// </summary>
		/// <param name="defaultWorkspace">The default workspace to write.</param>
		// Token: 0x060015F3 RID: 5619 RVA: 0x00050C69 File Offset: 0x0004EE69
		private void VerifyCanWriteServiceDocument(ODataWorkspace defaultWorkspace)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataWorkspace>(defaultWorkspace, "defaultWorkspace");
			if (!this.writingResponse)
			{
				throw new ODataException(Strings.ODataMessageWriter_ServiceDocumentInRequest);
			}
			this.VerifyWriterNotDisposedAndNotUsed();
		}

		/// <summary>
		/// Verifies that property can be written.
		/// </summary>
		/// <param name="property">The property to write.</param>
		// Token: 0x060015F4 RID: 5620 RVA: 0x00050C8F File Offset: 0x0004EE8F
		private void VerifyCanWriteProperty(ODataProperty property)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataProperty>(property, "property");
			if (property.Value is ODataStreamReferenceValue)
			{
				throw new ODataException(Strings.ODataMessageWriter_CannotWriteStreamPropertyAsTopLevelProperty(property.Name));
			}
			this.VerifyWriterNotDisposedAndNotUsed();
		}

		/// <summary>
		/// Verifies that top-level error can be written.
		/// </summary>
		/// <param name="error">The error to write.</param>
		// Token: 0x060015F5 RID: 5621 RVA: 0x00050CC0 File Offset: 0x0004EEC0
		private void VerifyCanWriteTopLevelError(ODataError error)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataError>(error, "error");
			if (!this.writingResponse)
			{
				throw new ODataException(Strings.ODataMessageWriter_ErrorPayloadInRequest);
			}
			this.VerifyWriterNotDisposedAndNotUsed();
			this.writeErrorCalled = true;
		}

		/// <summary>
		/// Verifies that in-stream error can be written.
		/// </summary>
		/// <param name="error">The error to write.</param>
		// Token: 0x060015F6 RID: 5622 RVA: 0x00050CF0 File Offset: 0x0004EEF0
		private void VerifyCanWriteInStreamError(ODataError error)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataError>(error, "error");
			this.VerifyNotDisposed();
			if (!this.writingResponse)
			{
				throw new ODataException(Strings.ODataMessageWriter_ErrorPayloadInRequest);
			}
			if (this.writeErrorCalled)
			{
				throw new ODataException(Strings.ODataMessageWriter_WriteErrorAlreadyCalled);
			}
			this.writeErrorCalled = true;
			this.writeMethodCalled = true;
		}

		/// <summary>
		/// Verifies that entity reference links can be written.
		/// </summary>
		/// <param name="links">The entity reference links to write as message payload.</param>
		/// <param name="navigationProperty">The navigation property for which the entity reference links are being written, or null if none is available.</param>
		// Token: 0x060015F7 RID: 5623 RVA: 0x00050D44 File Offset: 0x0004EF44
		private void VerifyCanWriteEntityReferenceLinks(ODataEntityReferenceLinks links, IEdmNavigationProperty navigationProperty)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataEntityReferenceLinks>(links, "links");
			if (!this.writingResponse)
			{
				throw new ODataException(Strings.ODataMessageWriter_EntityReferenceLinksInRequestNotAllowed);
			}
			if (navigationProperty != null && navigationProperty.Type != null && !navigationProperty.Type.IsCollection())
			{
				throw new ODataException(Strings.ODataMessageWriter_EntityReferenceLinksWithSingletonNavPropNotAllowed(navigationProperty.Name));
			}
			this.VerifyWriterNotDisposedAndNotUsed();
		}

		/// <summary>
		/// Verifies headers for entity reference links.
		/// </summary>
		/// <param name="links">The entity reference links to write as message payload.</param>
		// Token: 0x060015F8 RID: 5624 RVA: 0x00050DA0 File Offset: 0x0004EFA0
		private void VerifyEntityReferenceLinksHeaders(ODataEntityReferenceLinks links)
		{
			if (links.Count != null)
			{
				ODataVersionChecker.CheckCount(this.settings.Version.Value);
			}
			if (links.NextPageLink != null)
			{
				ODataVersionChecker.CheckNextLink(this.settings.Version.Value);
			}
		}

		/// <summary>
		/// Verifies that entity reference link can be written.
		/// </summary>
		/// <param name="link">The link result to write as message payload.</param>
		// Token: 0x060015F9 RID: 5625 RVA: 0x00050DFB File Offset: 0x0004EFFB
		private void VerifyCanWriteEntityReferenceLink(ODataEntityReferenceLink link)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataEntityReferenceLink>(link, "link");
			this.VerifyWriterNotDisposedAndNotUsed();
		}

		/// <summary>
		/// Verifies that value can be written.
		/// </summary>
		/// <param name="value">The value to write.</param>
		/// <returns>The payload kind to use when writing this value.</returns>
		// Token: 0x060015FA RID: 5626 RVA: 0x00050E0E File Offset: 0x0004F00E
		private ODataPayloadKind VerifyCanWriteValue(object value)
		{
			if (value == null)
			{
				throw new ODataException(Strings.ODataMessageWriter_CannotWriteNullInRawFormat);
			}
			this.VerifyWriterNotDisposedAndNotUsed();
			if (!(value is byte[]))
			{
				return ODataPayloadKind.Value;
			}
			return ODataPayloadKind.BinaryValue;
		}

		/// <summary>
		/// Verifies that metadata document can be written.
		/// </summary>
		// Token: 0x060015FB RID: 5627 RVA: 0x00050E2F File Offset: 0x0004F02F
		private void VerifyCanWriteMetadataDocument()
		{
			if (!this.writingResponse)
			{
				throw new ODataException(Strings.ODataMessageWriter_MetadataDocumentInRequest);
			}
			if (!this.model.IsUserModel())
			{
				throw new ODataException(Strings.ODataMessageWriter_CannotWriteMetadataWithoutModel);
			}
			this.VerifyWriterNotDisposedAndNotUsed();
		}

		/// <summary>
		/// Verifies headers for metadata document.
		/// </summary>
		// Token: 0x060015FC RID: 5628 RVA: 0x00050E64 File Offset: 0x0004F064
		private void VerifyMetadataDocumentHeaders()
		{
			Version version = this.model.GetDataServiceVersion();
			if (version == null)
			{
				version = this.settings.Version.Value.ToDataServiceVersion();
				this.model.SetDataServiceVersion(version);
			}
		}

		/// <summary>
		/// Verifies that the ODataMessageWriter has not been disposed and has not been used before. An ODataMessageWriter
		/// can only be used to write a single message payload but can't be reused later except for writing an in-stream error.
		/// </summary>
		// Token: 0x060015FD RID: 5629 RVA: 0x00050EAB File Offset: 0x0004F0AB
		private void VerifyWriterNotDisposedAndNotUsed()
		{
			this.VerifyNotDisposed();
			if (this.writeMethodCalled)
			{
				throw new ODataException(Strings.ODataMessageWriter_WriterAlreadyUsed);
			}
			this.writeMethodCalled = true;
		}

		/// <summary>
		/// Check if the object has been disposed. Throws an ObjectDisposedException if the object has already been disposed.
		/// </summary>
		// Token: 0x060015FE RID: 5630 RVA: 0x00050ECD File Offset: 0x0004F0CD
		private void VerifyNotDisposed()
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
		}

		/// <summary>
		/// Perform the actual cleanup work.
		/// </summary>
		/// <param name="disposing">If 'true' this method is called from user code; if 'false' it is called by the runtime.</param>
		// Token: 0x060015FF RID: 5631 RVA: 0x00050EE8 File Offset: 0x0004F0E8
		private void Dispose(bool disposing)
		{
			this.isDisposed = true;
			if (disposing)
			{
				try
				{
					if (this.outputContext != null)
					{
						this.outputContext.Dispose();
					}
				}
				finally
				{
					this.outputContext = null;
				}
			}
		}

		/// <summary>
		/// Verifies that, if a payload kind has been set via SetHeaders, the payload kind that
		/// is being written is the same.
		/// </summary>
		/// <param name="payloadKindToWrite">The payload kind that is attempted to write.</param>
		// Token: 0x06001600 RID: 5632 RVA: 0x00050F2C File Offset: 0x0004F12C
		private void VerifyPayloadKind(ODataPayloadKind payloadKindToWrite)
		{
			if (this.writerPayloadKind != ODataPayloadKind.Unsupported && this.writerPayloadKind != payloadKindToWrite)
			{
				throw new ODataException(Strings.ODataMessageWriter_IncompatiblePayloadKinds(this.writerPayloadKind, payloadKindToWrite));
			}
		}

		/// <summary>
		/// Creates an output context and invokes a write operation on it.
		/// </summary>
		/// <param name="payloadKind">The payload kind to write.</param>
		/// <param name="verifyHeaders">Optional action which will be called after the headers has been verified to perform payload specific verification.</param>
		/// <param name="writeAction">The write operation to invoke on the output.</param>
		// Token: 0x06001601 RID: 5633 RVA: 0x00050F60 File Offset: 0x0004F160
		private void WriteToOutput(ODataPayloadKind payloadKind, Action verifyHeaders, Action<ODataOutputContext> writeAction)
		{
			this.SetOrVerifyHeaders(payloadKind);
			if (verifyHeaders != null)
			{
				verifyHeaders();
			}
			this.outputContext = this.format.CreateOutputContext(this.message, this.mediaType, this.encoding, this.settings, this.writingResponse, this.model, this.urlResolver);
			writeAction(this.outputContext);
		}

		/// <summary>
		/// Creates an output context and invokes a write operation on it.
		/// </summary>
		/// <typeparam name="TResult">The type of the result of the write operation.</typeparam>
		/// <param name="payloadKind">The payload kind to write.</param>
		/// <param name="verifyHeaders">Optional action which will be called after the headers has been verified to perform payload specific verification.</param>
		/// <param name="writeFunc">The write operation to invoke on the output.</param>
		/// <returns>The result of the write operation.</returns>
		// Token: 0x06001602 RID: 5634 RVA: 0x00050FC4 File Offset: 0x0004F1C4
		private TResult WriteToOutput<TResult>(ODataPayloadKind payloadKind, Action verifyHeaders, Func<ODataOutputContext, TResult> writeFunc)
		{
			this.SetOrVerifyHeaders(payloadKind);
			if (verifyHeaders != null)
			{
				verifyHeaders();
			}
			this.outputContext = this.format.CreateOutputContext(this.message, this.mediaType, this.encoding, this.settings, this.writingResponse, this.model, this.urlResolver);
			return writeFunc(this.outputContext);
		}

		/// <summary>
		/// Creates an output context and invokes a write operation on it.
		/// </summary>
		/// <param name="payloadKind">The payload kind to write.</param>
		/// <param name="verifyHeaders">Optional action which will be called after the headers has been verified to perform payload specific verification.</param>
		/// <param name="writeAsyncAction">The write operation to invoke on the output.</param>
		/// <returns>Task which represents the pending write operation.</returns>
		// Token: 0x06001603 RID: 5635 RVA: 0x0005105C File Offset: 0x0004F25C
		private Task WriteToOutputAsync(ODataPayloadKind payloadKind, Action verifyHeaders, Func<ODataOutputContext, Task> writeAsyncAction)
		{
			this.SetOrVerifyHeaders(payloadKind);
			if (verifyHeaders != null)
			{
				verifyHeaders();
			}
			return this.format.CreateOutputContextAsync(this.message, this.mediaType, this.encoding, this.settings, this.writingResponse, this.model, this.urlResolver).FollowOnSuccessWithTask<ODataOutputContext>(delegate(Task<ODataOutputContext> createOutputContextTask)
			{
				this.outputContext = createOutputContextTask.Result;
				return writeAsyncAction(this.outputContext);
			});
		}

		/// <summary>
		/// Creates an output context and invokes a write operation on it.
		/// </summary>
		/// <typeparam name="TResult">The type of the result of the write operation.</typeparam>
		/// <param name="payloadKind">The payload kind to write.</param>
		/// <param name="verifyHeaders">Optional action which will be called after the headers has been verified to perform payload specific verification.</param>
		/// <param name="writeFunc">The write operation to invoke on the output.</param>
		/// <returns>Task which represents the pending write operation.</returns>
		// Token: 0x06001604 RID: 5636 RVA: 0x00051104 File Offset: 0x0004F304
		private Task<TResult> WriteToOutputAsync<TResult>(ODataPayloadKind payloadKind, Action verifyHeaders, Func<ODataOutputContext, Task<TResult>> writeFunc)
		{
			this.SetOrVerifyHeaders(payloadKind);
			if (verifyHeaders != null)
			{
				verifyHeaders();
			}
			return this.format.CreateOutputContextAsync(this.message, this.mediaType, this.encoding, this.settings, this.writingResponse, this.model, this.urlResolver).FollowOnSuccessWithTask<ODataOutputContext, TResult>(delegate(Task<ODataOutputContext> createOutputContextTask)
			{
				this.outputContext = createOutputContextTask.Result;
				return writeFunc(this.outputContext);
			});
		}

		/// <summary>The message for which the message writer was created.</summary>
		// Token: 0x04000856 RID: 2134
		private readonly ODataMessage message;

		/// <summary>A flag indicating whether we are writing a request or a response message.</summary>
		// Token: 0x04000857 RID: 2135
		private readonly bool writingResponse;

		/// <summary>The message writer settings to use when writing the message payload.</summary>
		// Token: 0x04000858 RID: 2136
		private readonly ODataMessageWriterSettings settings;

		/// <summary>The model. Non-null if we do have metadata available.</summary>
		// Token: 0x04000859 RID: 2137
		private readonly IEdmModel model;

		/// <summary>The optional URL resolver to perform custom URL resolution for URLs written to the payload.</summary>
		// Token: 0x0400085A RID: 2138
		private readonly IODataUrlResolver urlResolver;

		/// <summary>Flag to ensure that only a single write method is called on the message writer.</summary>
		// Token: 0x0400085B RID: 2139
		private bool writeMethodCalled;

		/// <summary>True if Dispose() has been called on this message writer, False otherwise.</summary>
		// Token: 0x0400085C RID: 2140
		private bool isDisposed;

		/// <summary>The output context we're using to write the payload.</summary>
		/// <remarks>This is null until the first write operation is called.</remarks>
		// Token: 0x0400085D RID: 2141
		private ODataOutputContext outputContext;

		/// <summary>The payload kind of the payload to be written with this writer.</summary>
		/// <remarks>This is either set via the SetHeadersForPayload method or implicitly when one of the write (or writer creation) methods is called.</remarks>
		// Token: 0x0400085E RID: 2142
		private ODataPayloadKind writerPayloadKind;

		/// <summary>The <see cref="T:Microsoft.Data.OData.ODataFormat" /> of the payload to be written with this writer.</summary>
		/// <remarks>This is either set via the SetHeadersForPayload method or implicitly when one of the write (or writer creation) methods is called.</remarks>
		// Token: 0x0400085F RID: 2143
		private ODataFormat format;

		/// <summary>The <see cref="T:System.Text.Encoding" /> of the payload to be written with this writer.</summary>
		/// <remarks>This is either set via the SetHeadersForPayload method or implicitly when one of the write (or writer creation) methods is called.</remarks>
		// Token: 0x04000860 RID: 2144
		private Encoding encoding;

		/// <summary>The batch boundary string if the payload to be written is a batch request or response.</summary>
		/// <remarks>This is either set via the SetHeadersForPayload method or implicitly when the CreateBatchWriter method is called.</remarks>
		// Token: 0x04000861 RID: 2145
		private string batchBoundary;

		/// <summary>Flag to prevent writing more than one error to the payload.</summary>
		// Token: 0x04000862 RID: 2146
		private bool writeErrorCalled;

		/// <summary>The media type resolver to use when interpreting the content type.</summary>
		// Token: 0x04000863 RID: 2147
		private MediaTypeResolver mediaTypeResolver;

		/// <summary>The <see cref="T:Microsoft.Data.OData.MediaType" /> of the payload to be written with this writer.</summary>
		/// <remarks>This is either set via the SetHeadersForPayload method or implicitly when one of the write (or writer creation) methods is called.</remarks>
		// Token: 0x04000864 RID: 2148
		private MediaType mediaType;
	}
}
