using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Reader class used to read all OData payloads (entries, feeds, metadata documents, service documents, etc.).
	/// </summary>
	// Token: 0x02000250 RID: 592
	public sealed class ODataMessageReader : IDisposable
	{
		/// <summary>Creates a new <see cref="T:Microsoft.Data.OData.ODataMessageReader" /> for the given request message.</summary>
		/// <param name="requestMessage">The request message for which to create the reader.</param>
		// Token: 0x06001317 RID: 4887 RVA: 0x000479EB File Offset: 0x00045BEB
		public ODataMessageReader(IODataRequestMessage requestMessage)
			: this(requestMessage, new ODataMessageReaderSettings())
		{
		}

		/// <summary>Creates a new <see cref="T:Microsoft.Data.OData.ODataMessageReader" /> for the given request message and message reader settings.</summary>
		/// <param name="requestMessage">The request message for which to create the reader.</param>
		/// <param name="settings">The message reader settings to use for reading the message payload.</param>
		// Token: 0x06001318 RID: 4888 RVA: 0x000479F9 File Offset: 0x00045BF9
		public ODataMessageReader(IODataRequestMessage requestMessage, ODataMessageReaderSettings settings)
			: this(requestMessage, settings, null)
		{
		}

		/// <summary>
		/// Creates a new ODataMessageReader for the given request message and message reader settings.
		/// </summary>
		/// <param name="requestMessage">The request message for which to create the reader.</param>
		/// <param name="settings">The message reader settings to use for reading the message payload.</param>
		/// <param name="model">The model to use.</param>
		// Token: 0x06001319 RID: 4889 RVA: 0x00047A04 File Offset: 0x00045C04
		public ODataMessageReader(IODataRequestMessage requestMessage, ODataMessageReaderSettings settings, IEdmModel model)
		{
			this.readerPayloadKind = ODataPayloadKind.Unsupported;
			base..ctor();
			ExceptionUtils.CheckArgumentNotNull<IODataRequestMessage>(requestMessage, "requestMessage");
			this.settings = ((settings == null) ? new ODataMessageReaderSettings() : new ODataMessageReaderSettings(settings));
			ReaderValidationUtils.ValidateMessageReaderSettings(this.settings, false);
			this.readingResponse = false;
			this.message = new ODataRequestMessage(requestMessage, false, this.settings.DisableMessageStreamDisposal, this.settings.MessageQuotas.MaxReceivedMessageSize);
			this.urlResolver = requestMessage as IODataUrlResolver;
			this.version = ODataUtilsInternal.GetDataServiceVersion(this.message, this.settings.MaxProtocolVersion);
			this.model = model ?? EdmCoreModel.Instance;
			this.edmTypeResolver = new EdmTypeReaderResolver(this.model, this.settings.ReaderBehavior, this.version);
			ODataVersionChecker.CheckVersionSupported(this.version, this.settings);
		}

		/// <summary>Creates a new <see cref="T:System.Data.OData.ODataMessageReader" /> for the given response message.</summary>
		/// <param name="responseMessage">The response message for which to create the reader.</param>
		// Token: 0x0600131A RID: 4890 RVA: 0x00047AE9 File Offset: 0x00045CE9
		public ODataMessageReader(IODataResponseMessage responseMessage)
			: this(responseMessage, new ODataMessageReaderSettings())
		{
		}

		/// <summary>Creates a new <see cref="T:Microsoft.Data.OData.ODataMessageReader" /> for the given response message and message reader settings.</summary>
		/// <param name="responseMessage">The response message for which to create the reader.</param>
		/// <param name="settings">The message reader settings to use for reading the message payload.</param>
		// Token: 0x0600131B RID: 4891 RVA: 0x00047AF7 File Offset: 0x00045CF7
		public ODataMessageReader(IODataResponseMessage responseMessage, ODataMessageReaderSettings settings)
			: this(responseMessage, settings, null)
		{
		}

		/// <summary>
		/// Creates a new ODataMessageReader for the given response message and message reader settings.
		/// </summary>
		/// <param name="responseMessage">The response message for which to create the reader.</param>
		/// <param name="settings">The message reader settings to use for reading the message payload.</param>
		/// <param name="model">The model to use.</param>
		// Token: 0x0600131C RID: 4892 RVA: 0x00047B04 File Offset: 0x00045D04
		public ODataMessageReader(IODataResponseMessage responseMessage, ODataMessageReaderSettings settings, IEdmModel model)
		{
			this.readerPayloadKind = ODataPayloadKind.Unsupported;
			base..ctor();
			ExceptionUtils.CheckArgumentNotNull<IODataResponseMessage>(responseMessage, "responseMessage");
			this.settings = ((settings == null) ? new ODataMessageReaderSettings() : new ODataMessageReaderSettings(settings));
			ReaderValidationUtils.ValidateMessageReaderSettings(this.settings, true);
			this.readingResponse = true;
			this.message = new ODataResponseMessage(responseMessage, false, this.settings.DisableMessageStreamDisposal, this.settings.MessageQuotas.MaxReceivedMessageSize);
			this.urlResolver = responseMessage as IODataUrlResolver;
			this.version = ODataUtilsInternal.GetDataServiceVersion(this.message, this.settings.MaxProtocolVersion);
			this.model = model ?? EdmCoreModel.Instance;
			this.edmTypeResolver = new EdmTypeReaderResolver(this.model, this.settings.ReaderBehavior, this.version);
			string annotationFilter = responseMessage.PreferenceAppliedHeader().AnnotationFilter;
			if (this.settings.ShouldIncludeAnnotation == null && !string.IsNullOrEmpty(annotationFilter))
			{
				this.settings.ShouldIncludeAnnotation = ODataUtils.CreateAnnotationFilter(annotationFilter);
			}
			ODataVersionChecker.CheckVersionSupported(this.version, this.settings);
		}

		/// <summary>
		/// The message reader settings to use when reading the message payload.
		/// </summary>
		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x0600131D RID: 4893 RVA: 0x00047C1B File Offset: 0x00045E1B
		internal ODataMessageReaderSettings Settings
		{
			get
			{
				return this.settings;
			}
		}

		/// <summary>
		/// The media type resolver to use when interpreting the incoming content type.
		/// </summary>
		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x0600131E RID: 4894 RVA: 0x00047C23 File Offset: 0x00045E23
		private MediaTypeResolver MediaTypeResolver
		{
			get
			{
				if (this.mediaTypeResolver == null)
				{
					this.mediaTypeResolver = MediaTypeResolver.CreateReaderMediaTypeResolver(this.version, this.settings.ReaderBehavior.FormatBehaviorKind);
				}
				return this.mediaTypeResolver;
			}
		}

		/// <summary>Determines the potential payload kinds and formats of the payload being read and returns it.</summary>
		/// <returns>The set of potential payload kinds and formats for the payload being read by this reader.</returns>
		/// <remarks>When this method is called it first analyzes the content type and determines whether there
		/// are multiple matching payload kinds registered for the message's content type. If there are, it then
		/// runs the payload kind detection on all formats that have a matching payload kind registered.
		/// Note that this method can return multiple results if a payload is valid for multiple payload kinds but
		/// will always at most return a single result per payload kind.
		/// </remarks>
		// Token: 0x0600131F RID: 4895 RVA: 0x00047C7C File Offset: 0x00045E7C
		public IEnumerable<ODataPayloadKindDetectionResult> DetectPayloadKind()
		{
			if (this.settings.ReaderBehavior.ApiBehaviorKind == ODataBehaviorKind.WcfDataServicesServer)
			{
				throw new ODataException(Strings.ODataMessageReader_PayloadKindDetectionInServerMode);
			}
			IEnumerable<ODataPayloadKindDetectionResult> enumerable;
			if (this.TryGetSinglePayloadKindResultFromContentType(out enumerable))
			{
				return enumerable;
			}
			this.payloadKindDetectionFormatStates = new Dictionary<ODataFormat, object>(ReferenceEqualityComparer<ODataFormat>.Instance);
			List<ODataPayloadKindDetectionResult> list = new List<ODataPayloadKindDetectionResult>();
			try
			{
				IEnumerable<IGrouping<ODataFormat, ODataPayloadKindDetectionResult>> enumerable2 = from kvp in enumerable
					group kvp by kvp.Format;
				foreach (IGrouping<ODataFormat, ODataPayloadKindDetectionResult> grouping in enumerable2)
				{
					ODataPayloadKindDetectionInfo odataPayloadKindDetectionInfo = new ODataPayloadKindDetectionInfo(this.contentType, this.encoding, this.settings, this.model, grouping.Select<ODataPayloadKindDetectionResult, ODataPayloadKind>((ODataPayloadKindDetectionResult pkg) => pkg.PayloadKind));
					IEnumerable<ODataPayloadKind> enumerable3 = (this.readingResponse ? grouping.Key.DetectPayloadKind((IODataResponseMessage)this.message, odataPayloadKindDetectionInfo) : grouping.Key.DetectPayloadKind((IODataRequestMessage)this.message, odataPayloadKindDetectionInfo));
					if (enumerable3 != null)
					{
						using (IEnumerator<ODataPayloadKind> enumerator2 = enumerable3.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								ODataPayloadKind kind = enumerator2.Current;
								if (enumerable.Any<ODataPayloadKindDetectionResult>((ODataPayloadKindDetectionResult pk) => pk.PayloadKind == kind))
								{
									list.Add(new ODataPayloadKindDetectionResult(kind, grouping.Key));
								}
							}
						}
					}
					this.payloadKindDetectionFormatStates.Add(grouping.Key, odataPayloadKindDetectionInfo.PayloadKindDetectionFormatState);
				}
			}
			finally
			{
				this.message.UseBufferingReadStream = new bool?(false);
				this.message.BufferingReadStream.StopBuffering();
			}
			list.Sort(new Comparison<ODataPayloadKindDetectionResult>(this.ComparePayloadKindDetectionResult));
			return list;
		}

		/// <summary>Determines the potential payload kinds and formats of the payload being read and returns it.</summary>
		/// <returns>The set of potential payload kinds and formats for the payload being read by this reader.</returns>
		/// <remarks>When this method is called it first analyzes the content type and determines whether there
		/// are multiple matching payload kinds registered for the message's content type. If there are, it then
		/// runs the payload kind detection on all formats that have a matching payload kind registered.
		/// Note that this method can return multiple results if a payload is valid for multiple payload kinds but
		/// will always at most return a single result per payload kind.
		/// </remarks>
		// Token: 0x06001320 RID: 4896 RVA: 0x00047EF8 File Offset: 0x000460F8
		public Task<IEnumerable<ODataPayloadKindDetectionResult>> DetectPayloadKindAsync()
		{
			if (this.settings.ReaderBehavior.ApiBehaviorKind == ODataBehaviorKind.WcfDataServicesServer)
			{
				throw new ODataException(Strings.ODataMessageReader_PayloadKindDetectionInServerMode);
			}
			IEnumerable<ODataPayloadKindDetectionResult> enumerable;
			if (this.TryGetSinglePayloadKindResultFromContentType(out enumerable))
			{
				return TaskUtils.GetCompletedTask<IEnumerable<ODataPayloadKindDetectionResult>>(enumerable);
			}
			this.payloadKindDetectionFormatStates = new Dictionary<ODataFormat, object>(ReferenceEqualityComparer<ODataFormat>.Instance);
			List<ODataPayloadKindDetectionResult> detectedPayloadKinds = new List<ODataPayloadKindDetectionResult>();
			return Task.Factory.Iterate(this.GetPayloadKindDetectionTasks(enumerable, detectedPayloadKinds)).FollowAlwaysWith(delegate(Task t)
			{
				this.message.UseBufferingReadStream = new bool?(false);
				this.message.BufferingReadStream.StopBuffering();
			}).FollowOnSuccessWith<IEnumerable<ODataPayloadKindDetectionResult>>(delegate(Task t)
			{
				detectedPayloadKinds.Sort(new Comparison<ODataPayloadKindDetectionResult>(this.ComparePayloadKindDetectionResult));
				return detectedPayloadKinds;
			});
		}

		/// <summary>Creates an <see cref="T:Microsoft.Data.OData.ODataReader" /> to read a feed.</summary>
		/// <returns>The created reader.</returns>
		// Token: 0x06001321 RID: 4897 RVA: 0x00047F95 File Offset: 0x00046195
		public ODataReader CreateODataFeedReader()
		{
			return this.CreateODataFeedReader(null, null);
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataReader" /> to read a feed.
		/// </summary>
		/// <param name="expectedBaseEntityType">The expected base type for the entities in the feed.</param>
		/// <returns>The created reader.</returns>
		// Token: 0x06001322 RID: 4898 RVA: 0x00047F9F File Offset: 0x0004619F
		public ODataReader CreateODataFeedReader(IEdmEntityType expectedBaseEntityType)
		{
			return this.CreateODataFeedReader(null, expectedBaseEntityType);
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataReader" /> to read a feed.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to read entities for.</param>
		/// <param name="expectedBaseEntityType">The expected base type for the entities in the feed.</param>
		/// <returns>The created reader.</returns>
		// Token: 0x06001323 RID: 4899 RVA: 0x00047FC8 File Offset: 0x000461C8
		public ODataReader CreateODataFeedReader(IEdmEntitySet entitySet, IEdmEntityType expectedBaseEntityType)
		{
			this.VerifyCanCreateODataFeedReader(entitySet, expectedBaseEntityType);
			expectedBaseEntityType = expectedBaseEntityType ?? this.edmTypeResolver.GetElementType(entitySet);
			Func<ODataInputContext, ODataReader> func = (ODataInputContext context) => context.CreateFeedReader(entitySet, expectedBaseEntityType);
			ODataPayloadKind[] array = new ODataPayloadKind[1];
			return this.ReadFromInput<ODataReader>(func, array);
		}

		/// <summary>Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataReader" /> to read a feed.</summary>
		/// <returns>A running task for the created reader.</returns>
		// Token: 0x06001324 RID: 4900 RVA: 0x00048036 File Offset: 0x00046236
		public Task<ODataReader> CreateODataFeedReaderAsync()
		{
			return this.CreateODataFeedReaderAsync(null, null);
		}

		/// <summary>
		/// Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataReader" /> to read a feed.
		/// </summary>
		/// <param name="expectedBaseEntityType">The expected base type for the entities in the feed.</param>
		/// <returns>A running task for the created reader.</returns>
		// Token: 0x06001325 RID: 4901 RVA: 0x00048040 File Offset: 0x00046240
		public Task<ODataReader> CreateODataFeedReaderAsync(IEdmEntityType expectedBaseEntityType)
		{
			return this.CreateODataFeedReaderAsync(null, expectedBaseEntityType);
		}

		/// <summary>
		/// Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataReader" /> to read a feed.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to read entities for.</param>
		/// <param name="expectedBaseEntityType">The expected base type for the entities in the feed.</param>
		/// <returns>A running task for the created reader.</returns>
		// Token: 0x06001326 RID: 4902 RVA: 0x00048068 File Offset: 0x00046268
		public Task<ODataReader> CreateODataFeedReaderAsync(IEdmEntitySet entitySet, IEdmEntityType expectedBaseEntityType)
		{
			this.VerifyCanCreateODataFeedReader(entitySet, expectedBaseEntityType);
			expectedBaseEntityType = expectedBaseEntityType ?? this.edmTypeResolver.GetElementType(entitySet);
			Func<ODataInputContext, Task<ODataReader>> func = (ODataInputContext context) => context.CreateFeedReaderAsync(entitySet, expectedBaseEntityType);
			ODataPayloadKind[] array = new ODataPayloadKind[1];
			return this.ReadFromInputAsync<ODataReader>(func, array);
		}

		/// <summary>Creates an <see cref="T:Microsoft.Data.OData.ODataReader" /> to read an entry.</summary>
		/// <returns>The created reader.</returns>
		// Token: 0x06001327 RID: 4903 RVA: 0x000480D6 File Offset: 0x000462D6
		public ODataReader CreateODataEntryReader()
		{
			return this.CreateODataEntryReader(null, null);
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataReader" /> to read an entry.
		/// </summary>
		/// <param name="entityType">The expected entity type for the entry to be read.</param>
		/// <returns>The created reader.</returns>
		// Token: 0x06001328 RID: 4904 RVA: 0x000480E0 File Offset: 0x000462E0
		public ODataReader CreateODataEntryReader(IEdmEntityType entityType)
		{
			return this.CreateODataEntryReader(null, entityType);
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataReader" /> to read an entry.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to read entities for.</param>
		/// <param name="entityType">The expected entity type for the entry to be read.</param>
		/// <returns>The created reader.</returns>
		// Token: 0x06001329 RID: 4905 RVA: 0x00048108 File Offset: 0x00046308
		public ODataReader CreateODataEntryReader(IEdmEntitySet entitySet, IEdmEntityType entityType)
		{
			this.VerifyCanCreateODataEntryReader(entitySet, entityType);
			entityType = entityType ?? this.edmTypeResolver.GetElementType(entitySet);
			return this.ReadFromInput<ODataReader>((ODataInputContext context) => context.CreateEntryReader(entitySet, entityType), new ODataPayloadKind[] { ODataPayloadKind.Entry });
		}

		/// <summary>Asynchronously creates an <see cref="T:System.Data.OData.ODataReader" /> to read an entry.</summary>
		/// <returns>A running task for the created reader.</returns>
		// Token: 0x0600132A RID: 4906 RVA: 0x0004817A File Offset: 0x0004637A
		public Task<ODataReader> CreateODataEntryReaderAsync()
		{
			return this.CreateODataEntryReaderAsync(null, null);
		}

		/// <summary>
		/// Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataReader" /> to read an entry.
		/// </summary>
		/// <param name="entityType">The expected entity type for the entry to be read.</param>
		/// <returns>A running task for the created reader.</returns>
		// Token: 0x0600132B RID: 4907 RVA: 0x00048184 File Offset: 0x00046384
		public Task<ODataReader> CreateODataEntryReaderAsync(IEdmEntityType entityType)
		{
			return this.CreateODataEntryReaderAsync(null, entityType);
		}

		/// <summary>
		/// Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataReader" /> to read an entry.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to read entities for.</param>
		/// <param name="entityType">The expected entity type for the entry to be read.</param>
		/// <returns>A running task for the created reader.</returns>
		// Token: 0x0600132C RID: 4908 RVA: 0x000481AC File Offset: 0x000463AC
		public Task<ODataReader> CreateODataEntryReaderAsync(IEdmEntitySet entitySet, IEdmEntityType entityType)
		{
			this.VerifyCanCreateODataEntryReader(entitySet, entityType);
			entityType = entityType ?? this.edmTypeResolver.GetElementType(entitySet);
			return this.ReadFromInputAsync<ODataReader>((ODataInputContext context) => context.CreateEntryReaderAsync(entitySet, entityType), new ODataPayloadKind[] { ODataPayloadKind.Entry });
		}

		/// <summary>Creates an <see cref="T:Microsoft.Data.OData.ODataCollectionReader" /> to read a collection of primitive or complex values (as result of a service operation invocation).</summary>
		/// <returns>The created collection reader.</returns>
		// Token: 0x0600132D RID: 4909 RVA: 0x0004821E File Offset: 0x0004641E
		public ODataCollectionReader CreateODataCollectionReader()
		{
			return this.CreateODataCollectionReader(null);
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataCollectionReader" /> to read a collection of primitive or complex values (as result of a service operation invocation).
		/// </summary>
		/// <param name="expectedItemTypeReference">The expected type reference for the items in the collection.</param>
		/// <returns>The created collection reader.</returns>
		// Token: 0x0600132E RID: 4910 RVA: 0x00048240 File Offset: 0x00046440
		public ODataCollectionReader CreateODataCollectionReader(IEdmTypeReference expectedItemTypeReference)
		{
			this.VerifyCanCreateODataCollectionReader(expectedItemTypeReference);
			return this.ReadFromInput<ODataCollectionReader>((ODataInputContext context) => context.CreateCollectionReader(expectedItemTypeReference), new ODataPayloadKind[] { ODataPayloadKind.Collection });
		}

		/// <summary>Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataCollectionReader" /> to read a collection of primitive or complex values (as result of a service operation invocation).</summary>
		/// <returns>A running task for the created collection reader.</returns>
		// Token: 0x0600132F RID: 4911 RVA: 0x00048284 File Offset: 0x00046484
		public Task<ODataCollectionReader> CreateODataCollectionReaderAsync()
		{
			return this.CreateODataCollectionReaderAsync(null);
		}

		/// <summary>
		/// Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataCollectionReader" /> to read a collection of primitive or complex values (as result of a service operation invocation).
		/// </summary>
		/// <param name="expectedItemTypeReference">The expected type reference for the items in the collection.</param>
		/// <returns>A running task for the created collection reader.</returns>
		// Token: 0x06001330 RID: 4912 RVA: 0x000482A4 File Offset: 0x000464A4
		public Task<ODataCollectionReader> CreateODataCollectionReaderAsync(IEdmTypeReference expectedItemTypeReference)
		{
			this.VerifyCanCreateODataCollectionReader(expectedItemTypeReference);
			return this.ReadFromInputAsync<ODataCollectionReader>((ODataInputContext context) => context.CreateCollectionReaderAsync(expectedItemTypeReference), new ODataPayloadKind[] { ODataPayloadKind.Collection });
		}

		/// <summary>Creates an <see cref="T:Microsoft.Data.OData.ODataBatchReader" /> to read a batch of requests or responses.</summary>
		/// <returns>The created batch reader.</returns>
		// Token: 0x06001331 RID: 4913 RVA: 0x000482F8 File Offset: 0x000464F8
		public ODataBatchReader CreateODataBatchReader()
		{
			this.VerifyCanCreateODataBatchReader();
			return this.ReadFromInput<ODataBatchReader>((ODataInputContext context) => context.CreateBatchReader(this.batchBoundary), new ODataPayloadKind[] { ODataPayloadKind.Batch });
		}

		/// <summary>Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataBatchReader" /> to read a batch of requests or responses.</summary>
		/// <returns>A running task for the created batch reader.</returns>
		// Token: 0x06001332 RID: 4914 RVA: 0x00048338 File Offset: 0x00046538
		public Task<ODataBatchReader> CreateODataBatchReaderAsync()
		{
			this.VerifyCanCreateODataBatchReader();
			return this.ReadFromInputAsync<ODataBatchReader>((ODataInputContext context) => context.CreateBatchReaderAsync(this.batchBoundary), new ODataPayloadKind[] { ODataPayloadKind.Batch });
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataParameterReader" /> to read the parameters for <paramref name="functionImport" />.
		/// </summary>
		/// <param name="functionImport">The function import whose parameters are being read.</param>
		/// <returns>The created parameter reader.</returns>
		// Token: 0x06001333 RID: 4915 RVA: 0x00048380 File Offset: 0x00046580
		public ODataParameterReader CreateODataParameterReader(IEdmFunctionImport functionImport)
		{
			this.VerifyCanCreateODataParameterReader(functionImport);
			return this.ReadFromInput<ODataParameterReader>((ODataInputContext context) => context.CreateParameterReader(functionImport), new ODataPayloadKind[] { ODataPayloadKind.Parameter });
		}

		/// <summary>
		/// Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataParameterReader" /> to read the parameters for <paramref name="functionImport" />.
		/// </summary>
		/// <param name="functionImport">The function import whose parameters are being read.</param>
		/// <returns>A running task for the created parameter reader.</returns>
		// Token: 0x06001334 RID: 4916 RVA: 0x000483DC File Offset: 0x000465DC
		public Task<ODataParameterReader> CreateODataParameterReaderAsync(IEdmFunctionImport functionImport)
		{
			this.VerifyCanCreateODataParameterReader(functionImport);
			return this.ReadFromInputAsync<ODataParameterReader>((ODataInputContext context) => context.CreateParameterReaderAsync(functionImport), new ODataPayloadKind[] { ODataPayloadKind.Parameter });
		}

		/// <summary>Reads a service document payload.</summary>
		/// <returns>The service document read.</returns>
		// Token: 0x06001335 RID: 4917 RVA: 0x0004842C File Offset: 0x0004662C
		public ODataWorkspace ReadServiceDocument()
		{
			this.VerifyCanReadServiceDocument();
			return this.ReadFromInput<ODataWorkspace>((ODataInputContext context) => context.ReadServiceDocument(), new ODataPayloadKind[] { ODataPayloadKind.ServiceDocument });
		}

		/// <summary>Asynchronously reads a service document payload.</summary>
		/// <returns>A task representing the asynchronous operation of reading the service document.</returns>
		// Token: 0x06001336 RID: 4918 RVA: 0x00048478 File Offset: 0x00046678
		public Task<ODataWorkspace> ReadServiceDocumentAsync()
		{
			this.VerifyCanReadServiceDocument();
			return this.ReadFromInputAsync<ODataWorkspace>((ODataInputContext context) => context.ReadServiceDocumentAsync(), new ODataPayloadKind[] { ODataPayloadKind.ServiceDocument });
		}

		/// <summary>Reads an <see cref="T:Microsoft.Data.OData.ODataProperty" /> as message payload.</summary>
		/// <returns>The property read from the payload.</returns>
		// Token: 0x06001337 RID: 4919 RVA: 0x000484BA File Offset: 0x000466BA
		public ODataProperty ReadProperty()
		{
			return this.ReadProperty(null);
		}

		/// <summary>
		/// Reads an <see cref="T:Microsoft.Data.OData.ODataProperty" /> as message payload.
		/// </summary>
		/// <param name="expectedPropertyTypeReference">The expected type reference of the property to read.</param>
		/// <returns>The property read from the payload.</returns>
		// Token: 0x06001338 RID: 4920 RVA: 0x000484DC File Offset: 0x000466DC
		public ODataProperty ReadProperty(IEdmTypeReference expectedPropertyTypeReference)
		{
			this.VerifyCanReadProperty(expectedPropertyTypeReference);
			return this.ReadFromInput<ODataProperty>((ODataInputContext context) => context.ReadProperty(null, expectedPropertyTypeReference), new ODataPayloadKind[] { ODataPayloadKind.Property });
		}

		/// <summary>
		/// Reads an <see cref="T:Microsoft.Data.OData.ODataProperty" /> as message payload.
		/// </summary>
		/// <param name="property">The metadata of the property to read.</param>
		/// <returns>The property read from the payload.</returns>
		// Token: 0x06001339 RID: 4921 RVA: 0x00048544 File Offset: 0x00046744
		public ODataProperty ReadProperty(IEdmStructuralProperty property)
		{
			this.VerifyCanReadProperty(property);
			return this.ReadFromInput<ODataProperty>((ODataInputContext context) => context.ReadProperty(property, property.Type), new ODataPayloadKind[] { ODataPayloadKind.Property });
		}

		/// <summary>Asynchronously reads an <see cref="T:Microsoft.Data.OData.ODataProperty" /> as message payload.</summary>
		/// <returns>A task representing the asynchronous operation of reading the property.</returns>
		// Token: 0x0600133A RID: 4922 RVA: 0x00048588 File Offset: 0x00046788
		public Task<ODataProperty> ReadPropertyAsync()
		{
			return this.ReadPropertyAsync(null);
		}

		/// <summary>
		/// Asynchronously reads an <see cref="T:Microsoft.Data.OData.ODataProperty" /> as message payload.
		/// </summary>
		/// <param name="expectedPropertyTypeReference">The expected type reference of the property to read.</param>
		/// <returns>A task representing the asynchronous operation of reading the property.</returns>
		// Token: 0x0600133B RID: 4923 RVA: 0x000485A8 File Offset: 0x000467A8
		public Task<ODataProperty> ReadPropertyAsync(IEdmTypeReference expectedPropertyTypeReference)
		{
			this.VerifyCanReadProperty(expectedPropertyTypeReference);
			return this.ReadFromInputAsync<ODataProperty>((ODataInputContext context) => context.ReadPropertyAsync(null, expectedPropertyTypeReference), new ODataPayloadKind[] { ODataPayloadKind.Property });
		}

		/// <summary>
		/// Asynchronously reads an <see cref="T:Microsoft.Data.OData.ODataProperty" /> as message payload.
		/// </summary>
		/// <param name="property">The metadata of the property to read.</param>
		/// <returns>A task representing the asynchronous operation of reading the property.</returns>
		// Token: 0x0600133C RID: 4924 RVA: 0x00048610 File Offset: 0x00046810
		public Task<ODataProperty> ReadPropertyAsync(IEdmStructuralProperty property)
		{
			this.VerifyCanReadProperty(property);
			return this.ReadFromInputAsync<ODataProperty>((ODataInputContext context) => context.ReadPropertyAsync(property, property.Type), new ODataPayloadKind[] { ODataPayloadKind.Property });
		}

		/// <summary>Reads an <see cref="T:Microsoft.Data.OData.ODataError" /> as the message payload.</summary>
		/// <returns>The <see cref="T:Microsoft.Data.OData.ODataError" /> read from the message payload.</returns>
		// Token: 0x0600133D RID: 4925 RVA: 0x0004865C File Offset: 0x0004685C
		public ODataError ReadError()
		{
			this.VerifyCanReadError();
			return this.ReadFromInput<ODataError>((ODataInputContext context) => context.ReadError(), new ODataPayloadKind[] { ODataPayloadKind.Error });
		}

		/// <summary>Asynchronously reads an <see cref="T:Microsoft.Data.OData.ODataError" /> as the message payload.</summary>
		/// <returns>A task representing the asynchronous operation of reading the error.</returns>
		// Token: 0x0600133E RID: 4926 RVA: 0x000486A8 File Offset: 0x000468A8
		public Task<ODataError> ReadErrorAsync()
		{
			this.VerifyCanReadError();
			return this.ReadFromInputAsync<ODataError>((ODataInputContext context) => context.ReadErrorAsync(), new ODataPayloadKind[] { ODataPayloadKind.Error });
		}

		/// <summary>Reads the result of a $links query (entity reference links) as the message payload.</summary>
		/// <returns>The entity reference links read as message payload.</returns>
		// Token: 0x0600133F RID: 4927 RVA: 0x000486EB File Offset: 0x000468EB
		public ODataEntityReferenceLinks ReadEntityReferenceLinks()
		{
			return this.ReadEntityReferenceLinks(null);
		}

		/// <summary>
		/// Reads the result of a $links query (entity reference links) as the message payload.
		/// </summary>
		/// <param name="navigationProperty">The navigation property for which to read the entity reference links.</param>
		/// <returns>The entity reference links read as message payload.</returns>
		// Token: 0x06001340 RID: 4928 RVA: 0x0004870C File Offset: 0x0004690C
		public ODataEntityReferenceLinks ReadEntityReferenceLinks(IEdmNavigationProperty navigationProperty)
		{
			this.VerifyCanReadEntityReferenceLinks(navigationProperty);
			return this.ReadFromInput<ODataEntityReferenceLinks>((ODataInputContext context) => context.ReadEntityReferenceLinks(navigationProperty), new ODataPayloadKind[] { ODataPayloadKind.EntityReferenceLinks });
		}

		/// <summary>Asynchronously reads the result of a $links query as the message payload.</summary>
		/// <returns>A task representing the asynchronous reading of the entity reference links.</returns>
		// Token: 0x06001341 RID: 4929 RVA: 0x00048750 File Offset: 0x00046950
		public Task<ODataEntityReferenceLinks> ReadEntityReferenceLinksAsync()
		{
			return this.ReadEntityReferenceLinksAsync(null);
		}

		/// <summary>
		/// Asynchronously reads the result of a $links query as the message payload.
		/// </summary>
		/// <param name="navigationProperty">The navigation property for which to read the entity reference links.</param>
		/// <returns>A task representing the asynchronous reading of the entity reference links.</returns>
		// Token: 0x06001342 RID: 4930 RVA: 0x00048770 File Offset: 0x00046970
		public Task<ODataEntityReferenceLinks> ReadEntityReferenceLinksAsync(IEdmNavigationProperty navigationProperty)
		{
			this.VerifyCanReadEntityReferenceLinks(navigationProperty);
			return this.ReadFromInputAsync<ODataEntityReferenceLinks>((ODataInputContext context) => context.ReadEntityReferenceLinksAsync(navigationProperty), new ODataPayloadKind[] { ODataPayloadKind.EntityReferenceLinks });
		}

		/// <summary>Reads a singleton result of a $links query (entity reference link) as the message payload.</summary>
		/// <returns>The entity reference link read from the message payload.</returns>
		// Token: 0x06001343 RID: 4931 RVA: 0x000487B4 File Offset: 0x000469B4
		public ODataEntityReferenceLink ReadEntityReferenceLink()
		{
			return this.ReadEntityReferenceLink(null);
		}

		/// <summary>
		/// Reads a singleton result of a $links query (entity reference link) as the message payload.
		/// </summary>
		/// <param name="navigationProperty">The navigation property for which to read the entity reference link.</param>
		/// <returns>The entity reference link read from the message payload.</returns>
		// Token: 0x06001344 RID: 4932 RVA: 0x000487D4 File Offset: 0x000469D4
		public ODataEntityReferenceLink ReadEntityReferenceLink(IEdmNavigationProperty navigationProperty)
		{
			this.VerifyCanReadEntityReferenceLink();
			return this.ReadFromInput<ODataEntityReferenceLink>((ODataInputContext context) => context.ReadEntityReferenceLink(navigationProperty), new ODataPayloadKind[] { ODataPayloadKind.EntityReferenceLink });
		}

		/// <summary>Asynchronously reads a singleton result of a $links query (entity reference link) as the message payload.</summary>
		/// <returns>A running task representing the reading of the entity reference link.</returns>
		// Token: 0x06001345 RID: 4933 RVA: 0x00048812 File Offset: 0x00046A12
		public Task<ODataEntityReferenceLink> ReadEntityReferenceLinkAsync()
		{
			return this.ReadEntityReferenceLinkAsync(null);
		}

		/// <summary>
		/// Asynchronously reads a singleton result of a $links query (entity reference link) as the message payload.
		/// </summary>
		/// <param name="navigationProperty">The navigation property for which to read the entity reference link.</param>
		/// <returns>A running task representing the reading of the entity reference link.</returns>
		// Token: 0x06001346 RID: 4934 RVA: 0x00048834 File Offset: 0x00046A34
		public Task<ODataEntityReferenceLink> ReadEntityReferenceLinkAsync(IEdmNavigationProperty navigationProperty)
		{
			this.VerifyCanReadEntityReferenceLink();
			return this.ReadFromInputAsync<ODataEntityReferenceLink>((ODataInputContext context) => context.ReadEntityReferenceLinkAsync(navigationProperty), new ODataPayloadKind[] { ODataPayloadKind.EntityReferenceLink });
		}

		/// <summary>
		/// Reads a single value as the message body.
		/// </summary>
		/// <param name="expectedTypeReference">The expected type reference for the value to be read; null if no expected type is available.</param>
		/// <returns>The read value.</returns>
		// Token: 0x06001347 RID: 4935 RVA: 0x00048890 File Offset: 0x00046A90
		public object ReadValue(IEdmTypeReference expectedTypeReference)
		{
			ODataPayloadKind[] array = this.VerifyCanReadValue(expectedTypeReference);
			return this.ReadFromInput<object>((ODataInputContext context) => context.ReadValue((IEdmPrimitiveTypeReference)expectedTypeReference), array);
		}

		/// <summary>
		/// Asynchronously reads a single value as the message body.
		/// </summary>
		/// <param name="expectedTypeReference">The expected type reference for the value to be read; null if no expected type is available.</param>
		/// <returns>A running task representing the reading of the value.</returns>
		// Token: 0x06001348 RID: 4936 RVA: 0x000488E8 File Offset: 0x00046AE8
		public Task<object> ReadValueAsync(IEdmTypeReference expectedTypeReference)
		{
			ODataPayloadKind[] array = this.VerifyCanReadValue(expectedTypeReference);
			return this.ReadFromInputAsync<object>((ODataInputContext context) => context.ReadValueAsync((IEdmPrimitiveTypeReference)expectedTypeReference), array);
		}

		/// <summary>Reads the message body as metadata document.</summary>
		/// <returns>Returns <see cref="T:Microsoft.Data.Edm.IEdmModel" />.</returns>
		// Token: 0x06001349 RID: 4937 RVA: 0x0004892C File Offset: 0x00046B2C
		public IEdmModel ReadMetadataDocument()
		{
			this.VerifyCanReadMetadataDocument();
			return this.ReadFromInput<IEdmModel>((ODataInputContext context) => context.ReadMetadataDocument(), new ODataPayloadKind[] { ODataPayloadKind.MetadataDocument });
		}

		/// <summary><see cref="M:System.IDisposable.Dispose()" /> implementation to cleanup unmanaged resources of the reader. </summary>
		// Token: 0x0600134A RID: 4938 RVA: 0x0004896F File Offset: 0x00046B6F
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>
		/// Determines the format of the payload being read and returns it.
		/// </summary>
		/// <returns>The format of the payload being read by this reader.</returns>
		/// <remarks>
		/// The format of the payload is determined when starting to read the message; 
		/// if this method is called before reading has started it will throw.
		/// </remarks>
		// Token: 0x0600134B RID: 4939 RVA: 0x0004897E File Offset: 0x00046B7E
		internal ODataFormat GetFormat()
		{
			if (this.format == null)
			{
				throw new ODataException(Strings.ODataMessageReader_GetFormatCalledBeforeReadingStarted);
			}
			return this.format;
		}

		/// <summary>
		/// Processes the content type header of the message to determine the format of the payload, the encoding, and the payload kind.
		/// </summary>
		/// <param name="payloadKinds">All possible kinds of payload to be read with this message reader; must not include ODataPayloadKind.Unsupported.</param>
		// Token: 0x0600134C RID: 4940 RVA: 0x0004899C File Offset: 0x00046B9C
		private void ProcessContentType(params ODataPayloadKind[] payloadKinds)
		{
			string contentTypeHeader = this.GetContentTypeHeader();
			this.format = MediaTypeUtils.GetFormatFromContentType(contentTypeHeader, payloadKinds, this.MediaTypeResolver, out this.contentType, out this.encoding, out this.readerPayloadKind, out this.batchBoundary);
		}

		/// <summary>
		/// Gets the content type header of the message and validates that it is present and not empty.
		/// </summary>
		/// <returns>The content type header of the message.</returns>
		// Token: 0x0600134D RID: 4941 RVA: 0x000489DC File Offset: 0x00046BDC
		private string GetContentTypeHeader()
		{
			string text = this.message.GetHeader("Content-Type");
			text = ((text == null) ? null : text.Trim());
			if (string.IsNullOrEmpty(text))
			{
				throw new ODataContentTypeException(Strings.ODataMessageReader_NoneOrEmptyContentTypeHeader);
			}
			return text;
		}

		/// <summary>
		/// Verify arguments for creation of an <see cref="T:Microsoft.Data.OData.ODataReader" /> to read a feed.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to read entities for.</param>
		/// <param name="expectedBaseEntityType">The expected base entity type for the entities in the feed.</param>
		// Token: 0x0600134E RID: 4942 RVA: 0x00048A1C File Offset: 0x00046C1C
		private void VerifyCanCreateODataFeedReader(IEdmEntitySet entitySet, IEdmEntityType expectedBaseEntityType)
		{
			this.VerifyReaderNotDisposedAndNotUsed();
			if (!this.model.IsUserModel())
			{
				if (entitySet != null)
				{
					throw new ArgumentException(Strings.ODataMessageReader_EntitySetSpecifiedWithoutMetadata("entitySet"), "entitySet");
				}
				if (expectedBaseEntityType != null)
				{
					throw new ArgumentException(Strings.ODataMessageReader_ExpectedTypeSpecifiedWithoutMetadata("expectedBaseEntityType"), "expectedBaseEntityType");
				}
			}
		}

		/// <summary>
		/// Verify arguments for creation of an <see cref="T:Microsoft.Data.OData.ODataReader" /> to read an entry.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to read entities for.</param>
		/// <param name="entityType">The expected entity type for the entry to be read.</param>
		// Token: 0x0600134F RID: 4943 RVA: 0x00048A6C File Offset: 0x00046C6C
		private void VerifyCanCreateODataEntryReader(IEdmEntitySet entitySet, IEdmEntityType entityType)
		{
			this.VerifyReaderNotDisposedAndNotUsed();
			if (!this.model.IsUserModel())
			{
				if (entitySet != null)
				{
					throw new ArgumentException(Strings.ODataMessageReader_EntitySetSpecifiedWithoutMetadata("entitySet"), "entitySet");
				}
				if (entityType != null)
				{
					throw new ArgumentException(Strings.ODataMessageReader_ExpectedTypeSpecifiedWithoutMetadata("entityType"), "entityType");
				}
			}
		}

		/// <summary>
		/// Verify arguments for creation of an <see cref="T:Microsoft.Data.OData.ODataCollectionReader" /> to read a collection of primitive or complex values 
		/// (as result of a service operation invocation).
		/// </summary>
		/// <param name="expectedItemTypeReference">The expected type for the items in the collection.</param>
		// Token: 0x06001350 RID: 4944 RVA: 0x00048ABC File Offset: 0x00046CBC
		private void VerifyCanCreateODataCollectionReader(IEdmTypeReference expectedItemTypeReference)
		{
			this.VerifyReaderNotDisposedAndNotUsed();
			if (expectedItemTypeReference != null)
			{
				if (!this.model.IsUserModel())
				{
					throw new ArgumentException(Strings.ODataMessageReader_ExpectedTypeSpecifiedWithoutMetadata("expectedItemTypeReference"), "expectedItemTypeReference");
				}
				if (!expectedItemTypeReference.IsODataPrimitiveTypeKind() && expectedItemTypeReference.TypeKind() != EdmTypeKind.Complex)
				{
					throw new ArgumentException(Strings.ODataMessageReader_ExpectedCollectionTypeWrongKind(expectedItemTypeReference.TypeKind().ToString()), "expectedItemTypeReference");
				}
			}
		}

		/// <summary>
		/// Verify arguments for creation of a batch as the message body.
		/// </summary>
		// Token: 0x06001351 RID: 4945 RVA: 0x00048B25 File Offset: 0x00046D25
		private void VerifyCanCreateODataBatchReader()
		{
			this.VerifyReaderNotDisposedAndNotUsed();
		}

		/// <summary>
		/// Verify arguments for creation of an <see cref="T:Microsoft.Data.OData.ODataParameterReader" /> to read the parameters for <paramref name="functionImport" />.
		/// </summary>
		/// <param name="functionImport">The function import whose parameters are being read.</param>
		// Token: 0x06001352 RID: 4946 RVA: 0x00048B30 File Offset: 0x00046D30
		private void VerifyCanCreateODataParameterReader(IEdmFunctionImport functionImport)
		{
			this.VerifyReaderNotDisposedAndNotUsed();
			if (this.readingResponse)
			{
				throw new ODataException(Strings.ODataMessageReader_ParameterPayloadInResponse);
			}
			ODataVersionChecker.CheckParameterPayload(this.version);
			if (functionImport != null && !this.model.IsUserModel())
			{
				throw new ArgumentException(Strings.ODataMessageReader_FunctionImportSpecifiedWithoutMetadata("functionImport"), "functionImport");
			}
		}

		/// <summary>
		/// Verify arguments for reading of a service document payload.
		/// </summary>
		// Token: 0x06001353 RID: 4947 RVA: 0x00048B86 File Offset: 0x00046D86
		private void VerifyCanReadServiceDocument()
		{
			this.VerifyReaderNotDisposedAndNotUsed();
			if (!this.readingResponse)
			{
				throw new ODataException(Strings.ODataMessageReader_ServiceDocumentInRequest);
			}
		}

		/// <summary>
		/// Verify arguments for reading of a metadata document payload.
		/// </summary>
		// Token: 0x06001354 RID: 4948 RVA: 0x00048BA1 File Offset: 0x00046DA1
		private void VerifyCanReadMetadataDocument()
		{
			this.VerifyReaderNotDisposedAndNotUsed();
			if (!this.readingResponse)
			{
				throw new ODataException(Strings.ODataMessageReader_MetadataDocumentInRequest);
			}
		}

		/// <summary>
		/// Verify arguments for reading of an <see cref="T:Microsoft.Data.OData.ODataProperty" /> as message payload.
		/// </summary>
		/// <param name="property">The metadata of the property to read.</param>
		// Token: 0x06001355 RID: 4949 RVA: 0x00048BBC File Offset: 0x00046DBC
		private void VerifyCanReadProperty(IEdmStructuralProperty property)
		{
			if (property == null)
			{
				return;
			}
			this.VerifyCanReadProperty(property.Type);
		}

		/// <summary>
		/// Verify arguments for reading of an <see cref="T:Microsoft.Data.OData.ODataProperty" /> as message payload.
		/// </summary>
		/// <param name="expectedPropertyTypeReference">The expected type reference of the property to read.</param>
		// Token: 0x06001356 RID: 4950 RVA: 0x00048BD0 File Offset: 0x00046DD0
		private void VerifyCanReadProperty(IEdmTypeReference expectedPropertyTypeReference)
		{
			this.VerifyReaderNotDisposedAndNotUsed();
			if (expectedPropertyTypeReference != null)
			{
				if (!this.model.IsUserModel())
				{
					throw new ArgumentException(Strings.ODataMessageReader_ExpectedTypeSpecifiedWithoutMetadata("expectedPropertyTypeReference"), "expectedPropertyTypeReference");
				}
				IEdmCollectionType edmCollectionType = expectedPropertyTypeReference.Definition as IEdmCollectionType;
				if (edmCollectionType != null && edmCollectionType.ElementType.IsODataEntityTypeKind())
				{
					throw new ArgumentException(Strings.ODataMessageReader_ExpectedPropertyTypeEntityCollectionKind, "expectedPropertyTypeReference");
				}
				if (expectedPropertyTypeReference.IsODataEntityTypeKind())
				{
					throw new ArgumentException(Strings.ODataMessageReader_ExpectedPropertyTypeEntityKind, "expectedPropertyTypeReference");
				}
				if (expectedPropertyTypeReference.IsStream())
				{
					throw new ArgumentException(Strings.ODataMessageReader_ExpectedPropertyTypeStream, "expectedPropertyTypeReference");
				}
			}
		}

		/// <summary>
		/// Verify arguments for reading of an <see cref="T:Microsoft.Data.OData.ODataError" /> as the message payload.
		/// </summary>
		// Token: 0x06001357 RID: 4951 RVA: 0x00048C64 File Offset: 0x00046E64
		private void VerifyCanReadError()
		{
			this.VerifyReaderNotDisposedAndNotUsed();
			if (!this.readingResponse)
			{
				throw new ODataException(Strings.ODataMessageReader_ErrorPayloadInRequest);
			}
		}

		/// <summary>
		/// Verify arguments for reading of the result of a $links query (entity reference links) as the message payload.
		/// </summary>
		/// <param name="navigationProperty">The navigation property for which to read the entity reference links.</param>
		// Token: 0x06001358 RID: 4952 RVA: 0x00048C80 File Offset: 0x00046E80
		private void VerifyCanReadEntityReferenceLinks(IEdmNavigationProperty navigationProperty)
		{
			this.VerifyReaderNotDisposedAndNotUsed();
			if (!this.readingResponse)
			{
				throw new ODataException(Strings.ODataMessageReader_EntityReferenceLinksInRequestNotAllowed);
			}
			if (navigationProperty != null && !navigationProperty.Type.IsCollection())
			{
				throw new ODataException(Strings.ODataMessageReader_SingletonNavigationPropertyForEntityReferenceLinks(navigationProperty.Name, navigationProperty.DeclaringEntityType().FullName()));
			}
		}

		/// <summary>
		/// Verify arguments for reading of a singleton result of a $links query (entity reference link) as the message payload.
		/// </summary>
		// Token: 0x06001359 RID: 4953 RVA: 0x00048CD2 File Offset: 0x00046ED2
		private void VerifyCanReadEntityReferenceLink()
		{
			this.VerifyReaderNotDisposedAndNotUsed();
		}

		/// <summary>
		/// Verify arguments for reading of a single value as the message body.
		/// </summary>
		/// <param name="expectedTypeReference">The expected type reference for the value to be read; null if no expected type is available.</param>
		/// <returns>The payload kinds allowed for the given expected type.</returns>
		// Token: 0x0600135A RID: 4954 RVA: 0x00048CDC File Offset: 0x00046EDC
		private ODataPayloadKind[] VerifyCanReadValue(IEdmTypeReference expectedTypeReference)
		{
			this.VerifyReaderNotDisposedAndNotUsed();
			if (expectedTypeReference == null)
			{
				return new ODataPayloadKind[]
				{
					ODataPayloadKind.Value,
					ODataPayloadKind.BinaryValue
				};
			}
			if (!expectedTypeReference.IsODataPrimitiveTypeKind())
			{
				throw new ArgumentException(Strings.ODataMessageReader_ExpectedValueTypeWrongKind(expectedTypeReference.TypeKind().ToString()), "expectedTypeReference");
			}
			if (expectedTypeReference.IsBinary())
			{
				return new ODataPayloadKind[] { ODataPayloadKind.BinaryValue };
			}
			return new ODataPayloadKind[] { ODataPayloadKind.Value };
		}

		/// <summary>
		/// Verifies that the ODataMessageReader has not been used before; an ODataMessageReader can only be used to
		/// read a single message payload but cannot be reused later.
		/// </summary>
		// Token: 0x0600135B RID: 4955 RVA: 0x00048D4C File Offset: 0x00046F4C
		private void VerifyReaderNotDisposedAndNotUsed()
		{
			this.VerifyNotDisposed();
			if (this.readMethodCalled)
			{
				throw new ODataException(Strings.ODataMessageReader_ReaderAlreadyUsed);
			}
			if (this.message.BufferingReadStream != null && this.message.BufferingReadStream.IsBuffering)
			{
				throw new ODataException(Strings.ODataMessageReader_PayloadKindDetectionRunning);
			}
			this.readMethodCalled = true;
		}

		/// <summary>
		/// Check if the object has been disposed. Throws an ObjectDisposedException if the object has already been disposed.
		/// </summary>
		// Token: 0x0600135C RID: 4956 RVA: 0x00048DA3 File Offset: 0x00046FA3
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
		// Token: 0x0600135D RID: 4957 RVA: 0x00048DC0 File Offset: 0x00046FC0
		private void Dispose(bool disposing)
		{
			this.isDisposed = true;
			if (disposing)
			{
				try
				{
					if (this.inputContext != null)
					{
						this.inputContext.Dispose();
					}
				}
				finally
				{
					this.inputContext = null;
				}
				if (!this.settings.DisableMessageStreamDisposal && this.message.BufferingReadStream != null)
				{
					this.message.BufferingReadStream.Dispose();
				}
			}
		}

		/// <summary>
		/// Method which creates an input context around the input message and calls a func to read the input.
		/// </summary>
		/// <typeparam name="T">The type returned by the read method.</typeparam>
		/// <param name="readFunc">The read function which will be called over the created input context.</param>
		/// <param name="payloadKinds">All possible kinds of payload to read.</param>
		/// <returns>The read value from the input.</returns>
		// Token: 0x0600135E RID: 4958 RVA: 0x00048E30 File Offset: 0x00047030
		private T ReadFromInput<T>(Func<ODataInputContext, T> readFunc, params ODataPayloadKind[] payloadKinds) where T : class
		{
			this.ProcessContentType(payloadKinds);
			object obj = null;
			if (this.payloadKindDetectionFormatStates != null)
			{
				this.payloadKindDetectionFormatStates.TryGetValue(this.format, out obj);
			}
			this.inputContext = this.format.CreateInputContext(this.readerPayloadKind, this.message, this.contentType, this.encoding, this.settings, this.version, this.readingResponse, this.model, this.urlResolver, obj);
			return readFunc(this.inputContext);
		}

		/// <summary>
		/// Gets all the supported payload kinds for a given content type across all formats and returns them.
		/// </summary>
		/// <param name="payloadKindResults">The set of supported payload kinds for the content type of the message.</param>
		/// <returns>true if no or a single payload kind was found for the content type; false if more than one payload kind was found.</returns>
		// Token: 0x0600135F RID: 4959 RVA: 0x00048ECC File Offset: 0x000470CC
		private bool TryGetSinglePayloadKindResultFromContentType(out IEnumerable<ODataPayloadKindDetectionResult> payloadKindResults)
		{
			if (this.message.UseBufferingReadStream == true)
			{
				throw new ODataException(Strings.ODataMessageReader_DetectPayloadKindMultipleTimes);
			}
			string contentTypeHeader = this.GetContentTypeHeader();
			IList<ODataPayloadKindDetectionResult> payloadKindsForContentType = MediaTypeUtils.GetPayloadKindsForContentType(contentTypeHeader, this.MediaTypeResolver, out this.contentType, out this.encoding);
			payloadKindResults = payloadKindsForContentType.Where<ODataPayloadKindDetectionResult>((ODataPayloadKindDetectionResult r) => ODataUtilsInternal.IsPayloadKindSupported(r.PayloadKind, !this.readingResponse));
			if (payloadKindResults.Count<ODataPayloadKindDetectionResult>() > 1)
			{
				this.message.UseBufferingReadStream = new bool?(true);
				return false;
			}
			return true;
		}

		/// <summary>
		/// Compares two payload kind detection results.
		/// </summary>
		/// <param name="first">The first <see cref="T:Microsoft.Data.OData.ODataPayloadKindDetectionResult" />.</param>
		/// <param name="second">The second <see cref="T:Microsoft.Data.OData.ODataPayloadKindDetectionResult" />.</param>
		/// <returns>-1 if <paramref name="first" /> is considered less than <paramref name="second" />,
		/// 0 if the kinds are considered equal, 1 if <paramref name="first" /> is considered greater than <paramref name="second" />.</returns>
		// Token: 0x06001360 RID: 4960 RVA: 0x00048F58 File Offset: 0x00047158
		private int ComparePayloadKindDetectionResult(ODataPayloadKindDetectionResult first, ODataPayloadKindDetectionResult second)
		{
			ODataPayloadKind payloadKind = first.PayloadKind;
			ODataPayloadKind payloadKind2 = second.PayloadKind;
			if (payloadKind == payloadKind2)
			{
				return 0;
			}
			if (first.PayloadKind >= second.PayloadKind)
			{
				return 1;
			}
			return -1;
		}

		/// <summary>
		/// Get an enumerable of tasks to get the supported payload kinds for all formats.
		/// </summary>
		/// <param name="payloadKindsFromContentType">All payload kinds for which we found matches in some format based on the content type.</param>
		/// <param name="detectionResults">The list of combined detection results after sniffing.</param>
		/// <returns>A lazy enumerable of tasks to get the supported payload kinds for all formats.</returns>
		// Token: 0x06001361 RID: 4961 RVA: 0x00049428 File Offset: 0x00047628
		private IEnumerable<Task> GetPayloadKindDetectionTasks(IEnumerable<ODataPayloadKindDetectionResult> payloadKindsFromContentType, List<ODataPayloadKindDetectionResult> detectionResults)
		{
			IEnumerable<IGrouping<ODataFormat, ODataPayloadKindDetectionResult>> payloadKindFromContentTypeGroups = from kvp in payloadKindsFromContentType
				group kvp by kvp.Format;
			using (IEnumerator<IGrouping<ODataFormat, ODataPayloadKindDetectionResult>> enumerator = payloadKindFromContentTypeGroups.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ODataMessageReader.<>c__DisplayClass57 CS$<>8__locals2 = new ODataMessageReader.<>c__DisplayClass57();
					CS$<>8__locals2.payloadKindGroup = enumerator.Current;
					ODataPayloadKindDetectionInfo detectionInfo = new ODataPayloadKindDetectionInfo(this.contentType, this.encoding, this.settings, this.model, CS$<>8__locals2.payloadKindGroup.Select<ODataPayloadKindDetectionResult, ODataPayloadKind>((ODataPayloadKindDetectionResult pkg) => pkg.PayloadKind));
					Task<IEnumerable<ODataPayloadKind>> detectionResult = (this.readingResponse ? CS$<>8__locals2.payloadKindGroup.Key.DetectPayloadKindAsync((IODataResponseMessageAsync)this.message, detectionInfo) : CS$<>8__locals2.payloadKindGroup.Key.DetectPayloadKindAsync((IODataRequestMessageAsync)this.message, detectionInfo));
					yield return detectionResult.FollowOnSuccessWith<IEnumerable<ODataPayloadKind>>(delegate(Task<IEnumerable<ODataPayloadKind>> t)
					{
						IEnumerable<ODataPayloadKind> result = t.Result;
						if (result != null)
						{
							using (IEnumerator<ODataPayloadKind> enumerator2 = result.GetEnumerator())
							{
								while (enumerator2.MoveNext())
								{
									ODataPayloadKind kind = enumerator2.Current;
									if (payloadKindsFromContentType.Any<ODataPayloadKindDetectionResult>((ODataPayloadKindDetectionResult pk) => pk.PayloadKind == kind))
									{
										detectionResults.Add(new ODataPayloadKindDetectionResult(kind, CS$<>8__locals2.payloadKindGroup.Key));
									}
								}
							}
						}
						this.payloadKindDetectionFormatStates.Add(CS$<>8__locals2.payloadKindGroup.Key, detectionInfo.PayloadKindDetectionFormatState);
					});
				}
			}
			yield break;
		}

		/// <summary>
		/// Method which asynchronously creates an input context around the input message and calls a func to read the input.
		/// </summary>
		/// <typeparam name="T">The type returned by the read method.</typeparam>
		/// <param name="readFunc">The read function which will be called over the created input context.</param>
		/// <param name="payloadKinds">All possible kinds of payload to read.</param>
		/// <returns>A task which when completed return the read value from the input.</returns>
		// Token: 0x06001362 RID: 4962 RVA: 0x00049484 File Offset: 0x00047684
		private Task<T> ReadFromInputAsync<T>(Func<ODataInputContext, Task<T>> readFunc, params ODataPayloadKind[] payloadKinds) where T : class
		{
			this.ProcessContentType(payloadKinds);
			object obj = null;
			if (this.payloadKindDetectionFormatStates != null)
			{
				this.payloadKindDetectionFormatStates.TryGetValue(this.format, out obj);
			}
			return this.format.CreateInputContextAsync(this.readerPayloadKind, this.message, this.contentType, this.encoding, this.settings, this.version, this.readingResponse, this.model, this.urlResolver, obj).FollowOnSuccessWithTask<ODataInputContext, T>(delegate(Task<ODataInputContext> createInputContextTask)
			{
				this.inputContext = createInputContextTask.Result;
				return readFunc(this.inputContext);
			});
		}

		/// <summary>The message for which the message reader was created.</summary>
		// Token: 0x040006D7 RID: 1751
		private readonly ODataMessage message;

		/// <summary>A flag indicating whether we are reading a request or a response message.</summary>
		// Token: 0x040006D8 RID: 1752
		private readonly bool readingResponse;

		/// <summary>The message reader settings to use when reading the message payload.</summary>
		// Token: 0x040006D9 RID: 1753
		private readonly ODataMessageReaderSettings settings;

		/// <summary>The model. Non-null if we do have metadata available.</summary>
		// Token: 0x040006DA RID: 1754
		private readonly IEdmModel model;

		/// <summary>The <see cref="T:Microsoft.Data.OData.ODataVersion" /> to be used for reading the payload.</summary>
		// Token: 0x040006DB RID: 1755
		private readonly ODataVersion version;

		/// <summary>The optional URL resolver to perform custom URL resolution for URLs read from the payload.</summary>
		// Token: 0x040006DC RID: 1756
		private readonly IODataUrlResolver urlResolver;

		/// <summary>The resolver to use when determining an entity set's element type.</summary>
		// Token: 0x040006DD RID: 1757
		private readonly EdmTypeResolver edmTypeResolver;

		/// <summary>Flag to ensure that only a single read method is called on the message reader.</summary>
		// Token: 0x040006DE RID: 1758
		private bool readMethodCalled;

		/// <summary>true if Dispose() has been called on this message reader, false otherwise.</summary>
		// Token: 0x040006DF RID: 1759
		private bool isDisposed;

		/// <summary>The input context used to read the message content.</summary>
		// Token: 0x040006E0 RID: 1760
		private ODataInputContext inputContext;

		/// <summary>The payload kind of the payload to be read with this reader.</summary>
		/// <remarks>This field is set implicitly when one of the read (or reader creation) methods is called.</remarks>
		// Token: 0x040006E1 RID: 1761
		private ODataPayloadKind readerPayloadKind;

		/// <summary>The <see cref="T:Microsoft.Data.OData.ODataFormat" /> of the payload to be read with this reader.</summary>
		/// <remarks>This field is set implicitly when one of the read (or reader creation) methods is called.</remarks>
		// Token: 0x040006E2 RID: 1762
		private ODataFormat format;

		/// <summary>The <see cref="T:Microsoft.Data.OData.MediaType" /> parsed from the content type header.</summary>
		/// <remarks>This field is set implicitly when one of the read (or reader creation) methods is called.</remarks>
		// Token: 0x040006E3 RID: 1763
		private MediaType contentType;

		/// <summary>The <see cref="T:System.Text.Encoding" /> of the payload to be read with this reader.</summary>
		/// <remarks>This field is set implicitly when one of the read (or reader creation) methods is called.</remarks>
		// Token: 0x040006E4 RID: 1764
		private Encoding encoding;

		/// <summary>The batch boundary string if the payload to be read is a batch request or response.</summary>
		/// <remarks>This is set implicitly when the CreateBatchReader method is called.</remarks>
		// Token: 0x040006E5 RID: 1765
		private string batchBoundary;

		/// <summary>The media type resolver to use when interpreting the incoming content type.</summary>
		// Token: 0x040006E6 RID: 1766
		private MediaTypeResolver mediaTypeResolver;

		/// <summary>Storage for format specific states from payload kind detection.</summary>
		// Token: 0x040006E7 RID: 1767
		private Dictionary<ODataFormat, object> payloadKindDetectionFormatStates;
	}
}
