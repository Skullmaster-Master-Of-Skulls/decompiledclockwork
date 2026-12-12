using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Base class for all input contexts, defines the interface 
	/// to be implemented by the specific formats.
	/// </summary>
	// Token: 0x02000193 RID: 403
	internal abstract class ODataInputContext : IDisposable
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="format">The format for this input context.</param>
		/// <param name="messageReaderSettings">Configuration settings of the OData reader.</param>
		/// <param name="version">The OData protocol version to be used for reading the payload.</param>
		/// <param name="readingResponse">true if reading a response message; otherwise false.</param>
		/// <param name="synchronous">true if the input should be read synchronously; false if it should be read asynchronously.</param>
		/// <param name="model">The model to use.</param>
		/// <param name="urlResolver">The optional URL resolver to perform custom URL resolution for URLs read from the payload.</param>
		// Token: 0x06000BA2 RID: 2978 RVA: 0x000293C4 File Offset: 0x000275C4
		protected ODataInputContext(ODataFormat format, ODataMessageReaderSettings messageReaderSettings, ODataVersion version, bool readingResponse, bool synchronous, IEdmModel model, IODataUrlResolver urlResolver)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataFormat>(format, "format");
			ExceptionUtils.CheckArgumentNotNull<ODataMessageReaderSettings>(messageReaderSettings, "messageReaderSettings");
			this.format = format;
			this.messageReaderSettings = messageReaderSettings;
			this.version = version;
			this.readingResponse = readingResponse;
			this.synchronous = synchronous;
			this.model = model;
			this.urlResolver = urlResolver;
			this.edmTypeResolver = new EdmTypeReaderResolver(this.Model, this.MessageReaderSettings.ReaderBehavior, this.Version);
		}

		/// <summary>
		/// The message reader settings to be used for reading.
		/// </summary>
		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000BA3 RID: 2979 RVA: 0x00029444 File Offset: 0x00027644
		internal ODataMessageReaderSettings MessageReaderSettings
		{
			get
			{
				return this.messageReaderSettings;
			}
		}

		/// <summary>
		/// The version of the OData protocol to use.
		/// </summary>
		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000BA4 RID: 2980 RVA: 0x0002944C File Offset: 0x0002764C
		internal ODataVersion Version
		{
			get
			{
				return this.version;
			}
		}

		/// <summary>
		/// Set to true if a response is being read.
		/// </summary>
		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000BA5 RID: 2981 RVA: 0x00029454 File Offset: 0x00027654
		internal bool ReadingResponse
		{
			get
			{
				return this.readingResponse;
			}
		}

		/// <summary>
		/// true if the input should be read synchronously; false if it should be read asynchronously.
		/// </summary>
		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000BA6 RID: 2982 RVA: 0x0002945C File Offset: 0x0002765C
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
		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000BA7 RID: 2983 RVA: 0x00029464 File Offset: 0x00027664
		internal IEdmModel Model
		{
			get
			{
				return this.model;
			}
		}

		/// <summary>
		/// The type resolver to use.
		/// </summary>
		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000BA8 RID: 2984 RVA: 0x0002946C File Offset: 0x0002766C
		internal EdmTypeResolver EdmTypeResolver
		{
			get
			{
				return this.edmTypeResolver;
			}
		}

		/// <summary>
		/// The optional URL resolver to perform custom URL resolution for URLs read from the payload.
		/// </summary>
		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000BA9 RID: 2985 RVA: 0x00029474 File Offset: 0x00027674
		internal IODataUrlResolver UrlResolver
		{
			get
			{
				return this.urlResolver;
			}
		}

		/// <summary>
		/// true if the WCF DS client compatibility format behavior should be used; otherwise false.
		/// </summary>
		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000BAA RID: 2986 RVA: 0x0002947C File Offset: 0x0002767C
		protected internal bool UseClientFormatBehavior
		{
			get
			{
				return this.messageReaderSettings.ReaderBehavior.FormatBehaviorKind == ODataBehaviorKind.WcfDataServicesClient;
			}
		}

		/// <summary>
		/// true if the WCF DS server compatibility format behavior should be used; otherwise false.
		/// </summary>
		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000BAB RID: 2987 RVA: 0x00029491 File Offset: 0x00027691
		protected internal bool UseServerFormatBehavior
		{
			get
			{
				return this.messageReaderSettings.ReaderBehavior.FormatBehaviorKind == ODataBehaviorKind.WcfDataServicesServer;
			}
		}

		/// <summary>
		/// true if the default format behavior should be used; otherwise false.
		/// </summary>
		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000BAC RID: 2988 RVA: 0x000294A6 File Offset: 0x000276A6
		protected internal bool UseDefaultFormatBehavior
		{
			get
			{
				return this.messageReaderSettings.ReaderBehavior.FormatBehaviorKind == ODataBehaviorKind.Default;
			}
		}

		/// <summary>
		/// true if the WCF DS client compatibility API behavior should be used; otherwise false.
		/// </summary>
		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000BAD RID: 2989 RVA: 0x000294BB File Offset: 0x000276BB
		protected internal bool UseClientApiBehavior
		{
			get
			{
				return this.messageReaderSettings.ReaderBehavior.ApiBehaviorKind == ODataBehaviorKind.WcfDataServicesClient;
			}
		}

		/// <summary>
		/// true if the WCF DS server compatibility API behavior should be used; otherwise false.
		/// </summary>
		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000BAE RID: 2990 RVA: 0x000294D0 File Offset: 0x000276D0
		protected internal bool UseServerApiBehavior
		{
			get
			{
				return this.messageReaderSettings.ReaderBehavior.ApiBehaviorKind == ODataBehaviorKind.WcfDataServicesServer;
			}
		}

		/// <summary>
		/// true if the default API behavior should be used; otherwise false.
		/// </summary>
		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000BAF RID: 2991 RVA: 0x000294E5 File Offset: 0x000276E5
		protected internal bool UseDefaultApiBehavior
		{
			get
			{
				return this.messageReaderSettings.ReaderBehavior.ApiBehaviorKind == ODataBehaviorKind.Default;
			}
		}

		/// <summary>
		/// IDisposable.Dispose() implementation to cleanup unmanaged resources of the context.
		/// </summary>
		// Token: 0x06000BB0 RID: 2992 RVA: 0x000294FA File Offset: 0x000276FA
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataReader" /> to read a feed.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to read entities for.</param>
		/// <param name="expectedBaseEntityType">The expected base entity type for the entries in the feed.</param>
		/// <returns>The newly created <see cref="T:Microsoft.Data.OData.ODataReader" />.</returns>
		// Token: 0x06000BB1 RID: 2993 RVA: 0x00029509 File Offset: 0x00027709
		internal virtual ODataReader CreateFeedReader(IEdmEntitySet entitySet, IEdmEntityType expectedBaseEntityType)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Feed);
		}

		/// <summary>
		/// Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataReader" /> to read a feed.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to read entities for.</param>
		/// <param name="expectedBaseEntityType">The expected base entity type for the entries in the feed.</param>
		/// <returns>Task which when completed returns the newly created <see cref="T:Microsoft.Data.OData.ODataReader" />.</returns>
		// Token: 0x06000BB2 RID: 2994 RVA: 0x00029512 File Offset: 0x00027712
		internal virtual Task<ODataReader> CreateFeedReaderAsync(IEdmEntitySet entitySet, IEdmEntityType expectedBaseEntityType)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Feed);
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataReader" /> to read an entry.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to read entities for.</param>
		/// <param name="expectedEntityType">The expected entity type for the entry to be read.</param>
		/// <returns>The newly created <see cref="T:Microsoft.Data.OData.ODataReader" />.</returns>
		// Token: 0x06000BB3 RID: 2995 RVA: 0x0002951B File Offset: 0x0002771B
		internal virtual ODataReader CreateEntryReader(IEdmEntitySet entitySet, IEdmEntityType expectedEntityType)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Entry);
		}

		/// <summary>
		/// Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataReader" /> to read an entry.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to read entities for.</param>
		/// <param name="expectedEntityType">The expected entity type for the entry to be read.</param>
		/// <returns>Task which when completed returns the newly created <see cref="T:Microsoft.Data.OData.ODataReader" />.</returns>
		// Token: 0x06000BB4 RID: 2996 RVA: 0x00029524 File Offset: 0x00027724
		internal virtual Task<ODataReader> CreateEntryReaderAsync(IEdmEntitySet entitySet, IEdmEntityType expectedEntityType)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Entry);
		}

		/// <summary>
		/// Create a <see cref="T:Microsoft.Data.OData.ODataCollectionReader" />.
		/// </summary>
		/// <param name="expectedItemTypeReference">The expected type reference for the items in the collection.</param>
		/// <returns>The newly created <see cref="T:Microsoft.Data.OData.ODataCollectionReader" />.</returns>
		// Token: 0x06000BB5 RID: 2997 RVA: 0x0002952D File Offset: 0x0002772D
		internal virtual ODataCollectionReader CreateCollectionReader(IEdmTypeReference expectedItemTypeReference)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Collection);
		}

		/// <summary>
		/// Asynchronously create a <see cref="T:Microsoft.Data.OData.ODataCollectionReader" />.
		/// </summary>
		/// <param name="expectedItemTypeReference">The expected type reference for the items in the collection.</param>
		/// <returns>Task which when completed returns the newly created <see cref="T:Microsoft.Data.OData.ODataCollectionReader" />.</returns>
		// Token: 0x06000BB6 RID: 2998 RVA: 0x00029536 File Offset: 0x00027736
		internal virtual Task<ODataCollectionReader> CreateCollectionReaderAsync(IEdmTypeReference expectedItemTypeReference)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Collection);
		}

		/// <summary>
		/// Create a <see cref="T:Microsoft.Data.OData.ODataBatchReader" />.
		/// </summary>
		/// <param name="batchBoundary">The batch boundary to use.</param>
		/// <returns>The newly created <see cref="T:Microsoft.Data.OData.ODataBatchReader" />.</returns>
		/// <remarks>
		/// Since we don't want to support batch format extensibility (at least not yet) this method should remain internal.
		/// </remarks>
		// Token: 0x06000BB7 RID: 2999 RVA: 0x0002953F File Offset: 0x0002773F
		internal virtual ODataBatchReader CreateBatchReader(string batchBoundary)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Batch);
		}

		/// <summary>
		/// Asynchronously create a <see cref="T:Microsoft.Data.OData.ODataBatchReader" />.
		/// </summary>
		/// <param name="batchBoundary">The batch boundary to use.</param>
		/// <returns>Task which when completed returns the newly created <see cref="T:Microsoft.Data.OData.ODataBatchReader" />.</returns>
		/// <remarks>
		/// Since we don't want to support batch format extensibility (at least not yet) this method should remain internal.
		/// </remarks>
		// Token: 0x06000BB8 RID: 3000 RVA: 0x00029549 File Offset: 0x00027749
		internal virtual Task<ODataBatchReader> CreateBatchReaderAsync(string batchBoundary)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Batch);
		}

		/// <summary>
		/// Create a <see cref="T:Microsoft.Data.OData.ODataParameterReader" />.
		/// </summary>
		/// <param name="functionImport">The function import whose parameters are being read.</param>
		/// <returns>The newly created <see cref="T:Microsoft.Data.OData.ODataParameterReader" />.</returns>
		// Token: 0x06000BB9 RID: 3001 RVA: 0x00029553 File Offset: 0x00027753
		internal virtual ODataParameterReader CreateParameterReader(IEdmFunctionImport functionImport)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Parameter);
		}

		/// <summary>
		/// Asynchronously create a <see cref="T:Microsoft.Data.OData.ODataParameterReader" />.
		/// </summary>
		/// <param name="functionImport">The function import whose parameters are being read.</param>
		/// <returns>Task which when completed returns the newly created <see cref="T:Microsoft.Data.OData.ODataParameterReader" />.</returns>
		// Token: 0x06000BBA RID: 3002 RVA: 0x0002955D File Offset: 0x0002775D
		internal virtual Task<ODataParameterReader> CreateParameterReaderAsync(IEdmFunctionImport functionImport)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Parameter);
		}

		/// <summary>
		/// Read a service document. 
		/// This method reads the service document from the input and returns 
		/// an <see cref="T:Microsoft.Data.OData.ODataWorkspace" /> that represents the read service document.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataWorkspace" /> representing the read service document.</returns>
		// Token: 0x06000BBB RID: 3003 RVA: 0x00029567 File Offset: 0x00027767
		internal virtual ODataWorkspace ReadServiceDocument()
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.ServiceDocument);
		}

		/// <summary>
		/// Asynchronously read a service document. 
		/// This method reads the service document from the input and returns 
		/// an <see cref="T:Microsoft.Data.OData.ODataWorkspace" /> that represents the read service document.
		/// </summary>
		/// <returns>Task which when completed returns an <see cref="T:Microsoft.Data.OData.ODataWorkspace" /> representing the read service document.</returns>
		// Token: 0x06000BBC RID: 3004 RVA: 0x00029570 File Offset: 0x00027770
		internal virtual Task<ODataWorkspace> ReadServiceDocumentAsync()
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.ServiceDocument);
		}

		/// <summary>
		/// Read a metadata document. 
		/// This method reads the metadata document from the input and returns 
		/// an <see cref="T:Microsoft.Data.Edm.IEdmModel" /> that represents the read metadata document.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Data.Edm.IEdmModel" /> representing the read metadata document.</returns>
		// Token: 0x06000BBD RID: 3005 RVA: 0x00029579 File Offset: 0x00027779
		internal virtual IEdmModel ReadMetadataDocument()
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.MetadataDocument);
		}

		/// <summary>
		/// Read the property from the input and 
		/// return an <see cref="T:Microsoft.Data.OData.ODataProperty" /> representing the read property.
		/// </summary>
		/// <param name="property">The <see cref="T:Microsoft.Data.Edm.IEdmProperty" /> producing the property to be read.</param>
		/// <param name="expectedPropertyTypeReference">The expected type reference of the property to read.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataProperty" /> representing the read property.</returns>
		// Token: 0x06000BBE RID: 3006 RVA: 0x00029583 File Offset: 0x00027783
		internal virtual ODataProperty ReadProperty(IEdmStructuralProperty property, IEdmTypeReference expectedPropertyTypeReference)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Property);
		}

		/// <summary>
		/// Asynchronously read the property from the input and 
		/// return an <see cref="T:Microsoft.Data.OData.ODataProperty" /> representing the read property.
		/// </summary>
		/// <param name="property">The <see cref="T:Microsoft.Data.Edm.IEdmProperty" /> producing the property to be read.</param>
		/// <param name="expectedPropertyTypeReference">The expected type reference of the property to read.</param>
		/// <returns>Task which when completed returns an <see cref="T:Microsoft.Data.OData.ODataProperty" /> representing the read property.</returns>
		// Token: 0x06000BBF RID: 3007 RVA: 0x0002958C File Offset: 0x0002778C
		internal virtual Task<ODataProperty> ReadPropertyAsync(IEdmStructuralProperty property, IEdmTypeReference expectedPropertyTypeReference)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Property);
		}

		/// <summary>
		/// Read a top-level error.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataError" /> representing the read error.</returns>
		// Token: 0x06000BC0 RID: 3008 RVA: 0x00029595 File Offset: 0x00027795
		internal virtual ODataError ReadError()
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Error);
		}

		/// <summary>
		/// Asynchronously read a top-level error.
		/// </summary>
		/// <returns>Task which when completed returns an <see cref="T:Microsoft.Data.OData.ODataError" /> representing the read error.</returns>
		// Token: 0x06000BC1 RID: 3009 RVA: 0x0002959F File Offset: 0x0002779F
		internal virtual Task<ODataError> ReadErrorAsync()
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Error);
		}

		/// <summary>
		/// Read a set of top-level entity reference links.
		/// </summary>
		/// <param name="navigationProperty">The navigation property for which to read the entity reference links.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLinks" /> representing the read links.</returns>
		// Token: 0x06000BC2 RID: 3010 RVA: 0x000295A9 File Offset: 0x000277A9
		internal virtual ODataEntityReferenceLinks ReadEntityReferenceLinks(IEdmNavigationProperty navigationProperty)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.EntityReferenceLinks);
		}

		/// <summary>
		/// Asynchronously read a set of top-level entity reference links.
		/// </summary>
		/// <param name="navigationProperty">The navigation property for which to read the entity reference links.</param>
		/// <returns>Task which when completed returns an <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLinks" /> representing the read links.</returns>
		// Token: 0x06000BC3 RID: 3011 RVA: 0x000295B2 File Offset: 0x000277B2
		internal virtual Task<ODataEntityReferenceLinks> ReadEntityReferenceLinksAsync(IEdmNavigationProperty navigationProperty)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.EntityReferenceLinks);
		}

		/// <summary>
		/// Read a top-level entity reference link.
		/// </summary>
		/// <param name="navigationProperty">The navigation property for which to read the entity reference link.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLink" /> representing the read entity reference link.</returns>
		// Token: 0x06000BC4 RID: 3012 RVA: 0x000295BB File Offset: 0x000277BB
		internal virtual ODataEntityReferenceLink ReadEntityReferenceLink(IEdmNavigationProperty navigationProperty)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.EntityReferenceLink);
		}

		/// <summary>
		/// Asynchronously read a top-level entity reference link.
		/// </summary>
		/// <param name="navigationProperty">The navigation property for which to read the entity reference link.</param>
		/// <returns>Task which when completed returns an <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLink" /> representing the read entity reference link.</returns>
		// Token: 0x06000BC5 RID: 3013 RVA: 0x000295C4 File Offset: 0x000277C4
		internal virtual Task<ODataEntityReferenceLink> ReadEntityReferenceLinkAsync(IEdmNavigationProperty navigationProperty)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.EntityReferenceLink);
		}

		/// <summary>
		/// Read a top-level value.
		/// </summary>
		/// <param name="expectedPrimitiveTypeReference">The expected type reference for the value to be read; null if no expected type is available.</param>
		/// <returns>An <see cref="T:System.Object" /> representing the read value.</returns>
		// Token: 0x06000BC6 RID: 3014 RVA: 0x000295CD File Offset: 0x000277CD
		internal virtual object ReadValue(IEdmPrimitiveTypeReference expectedPrimitiveTypeReference)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Value);
		}

		/// <summary>
		/// Asynchronously read a top-level value.
		/// </summary>
		/// <param name="expectedPrimitiveTypeReference">The expected type reference for the value to be read; null if no expected type is available.</param>
		/// <returns>Task which when completed returns an <see cref="T:System.Object" /> representing the read value.</returns>
		// Token: 0x06000BC7 RID: 3015 RVA: 0x000295D6 File Offset: 0x000277D6
		internal virtual Task<object> ReadValueAsync(IEdmPrimitiveTypeReference expectedPrimitiveTypeReference)
		{
			throw this.CreatePayloadKindNotSupportedException(ODataPayloadKind.Value);
		}

		/// <summary>
		/// Check if the object has been disposed.
		/// </summary>
		/// <exception cref="T:System.ObjectDisposedException">If the object has already been disposed.</exception>
		// Token: 0x06000BC8 RID: 3016 RVA: 0x000295DF File Offset: 0x000277DF
		internal void VerifyNotDisposed()
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
		}

		/// <summary>
		/// Asserts that the input context was created for synchronous operation.
		/// </summary>
		// Token: 0x06000BC9 RID: 3017 RVA: 0x000295FA File Offset: 0x000277FA
		[Conditional("DEBUG")]
		internal void AssertSynchronous()
		{
		}

		/// <summary>
		/// Asserts that the input context was created for asynchronous operation.
		/// </summary>
		// Token: 0x06000BCA RID: 3018 RVA: 0x000295FC File Offset: 0x000277FC
		[Conditional("DEBUG")]
		internal void AssertAsynchronous()
		{
		}

		/// <summary>
		/// Creates a new instance of a duplicate property names checker.
		/// </summary>
		/// <returns>The newly created instance of duplicate property names checker.</returns>
		// Token: 0x06000BCB RID: 3019 RVA: 0x000295FE File Offset: 0x000277FE
		internal DuplicatePropertyNamesChecker CreateDuplicatePropertyNamesChecker()
		{
			return new DuplicatePropertyNamesChecker(this.MessageReaderSettings.ReaderBehavior.AllowDuplicatePropertyNames, this.ReadingResponse);
		}

		/// <summary>
		/// Method to use the custom URL resolver to resolve a base URI and a payload URI.
		/// This method returns null if not custom resolution is desired.
		/// If the method returns a non-null URL that value will be used without further validation.
		/// </summary>
		/// <param name="baseUri">The (optional) base URI to use for the resolution.</param>
		/// <param name="payloadUri">The URI read from the payload.</param>
		/// <returns>
		/// A <see cref="T:System.Uri" /> instance that reflects the custom resolution of the method arguments
		/// into a URL or null if no custom resolution is desired; in that case the default resolution is used.
		/// </returns>
		// Token: 0x06000BCC RID: 3020 RVA: 0x0002961B File Offset: 0x0002781B
		internal Uri ResolveUri(Uri baseUri, Uri payloadUri)
		{
			if (this.UrlResolver != null)
			{
				return this.UrlResolver.ResolveUrl(baseUri, payloadUri);
			}
			return null;
		}

		/// <summary>
		/// Disposes the input context.
		/// </summary>
		// Token: 0x06000BCD RID: 3021
		protected abstract void DisposeImplementation();

		/// <summary>
		/// Perform the actual cleanup work.
		/// </summary>
		/// <param name="disposing">If 'true' this method is called from user code; if 'false' it is called by the runtime.</param>
		// Token: 0x06000BCE RID: 3022 RVA: 0x00029634 File Offset: 0x00027834
		private void Dispose(bool disposing)
		{
			this.disposed = true;
			if (disposing)
			{
				this.DisposeImplementation();
			}
		}

		/// <summary>
		/// Creates an exception which reports that the specified payload kind if not support by this format.
		/// </summary>
		/// <param name="payloadKind">The payload kind which is not supported.</param>
		/// <returns>An exception to throw.</returns>
		// Token: 0x06000BCF RID: 3023 RVA: 0x00029646 File Offset: 0x00027846
		private ODataException CreatePayloadKindNotSupportedException(ODataPayloadKind payloadKind)
		{
			return new ODataException(Strings.ODataInputContext_UnsupportedPayloadKindForFormat(this.format.ToString(), payloadKind.ToString()));
		}

		/// <summary>The format for this input context.</summary>
		// Token: 0x04000420 RID: 1056
		private readonly ODataFormat format;

		/// <summary>The message reader settings to be used for reading.</summary>
		// Token: 0x04000421 RID: 1057
		private readonly ODataMessageReaderSettings messageReaderSettings;

		/// <summary>The protocol version to use when reading the payload.</summary>
		// Token: 0x04000422 RID: 1058
		private readonly ODataVersion version;

		/// <summary>Set to true if this context is reading a response payload.</summary>
		// Token: 0x04000423 RID: 1059
		private readonly bool readingResponse;

		/// <summary>true if the input should be read synchronously; false if it should be read asynchronously.</summary>
		// Token: 0x04000424 RID: 1060
		private readonly bool synchronous;

		/// <summary>The optional URL resolver to perform custom URL resolution for URLs read from the payload.</summary>
		// Token: 0x04000425 RID: 1061
		private readonly IODataUrlResolver urlResolver;

		/// <summary>The model to use.</summary>
		// Token: 0x04000426 RID: 1062
		private readonly IEdmModel model;

		/// <summary>The type resolver to use.</summary>
		// Token: 0x04000427 RID: 1063
		private readonly EdmTypeResolver edmTypeResolver;

		/// <summary>Set to true if the input was disposed.</summary>
		// Token: 0x04000428 RID: 1064
		private bool disposed;
	}
}
