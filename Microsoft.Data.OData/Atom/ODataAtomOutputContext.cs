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
	/// ATOM format output context.
	/// </summary>
	// Token: 0x020000FB RID: 251
	internal sealed class ODataAtomOutputContext : ODataOutputContext
	{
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
		// Token: 0x06000693 RID: 1683 RVA: 0x00017750 File Offset: 0x00015950
		internal ODataAtomOutputContext(ODataFormat format, Stream messageStream, Encoding encoding, ODataMessageWriterSettings messageWriterSettings, bool writingResponse, bool synchronous, IEdmModel model, IODataUrlResolver urlResolver)
			: base(format, messageWriterSettings, writingResponse, synchronous, model, urlResolver)
		{
			try
			{
				this.messageOutputStream = messageStream;
				Stream stream;
				if (synchronous)
				{
					stream = messageStream;
				}
				else
				{
					this.asynchronousOutputStream = new AsyncBufferedStream(messageStream);
					stream = this.asynchronousOutputStream;
				}
				this.xmlRootWriter = ODataAtomWriterUtils.CreateXmlWriter(stream, messageWriterSettings, encoding);
				this.xmlWriter = this.xmlRootWriter;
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
		/// Returns the <see cref="P:Microsoft.Data.OData.Atom.ODataAtomOutputContext.XmlWriter" /> which is to be used to write the content of the message.
		/// </summary>
		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000694 RID: 1684 RVA: 0x000177DC File Offset: 0x000159DC
		internal XmlWriter XmlWriter
		{
			get
			{
				return this.xmlWriter;
			}
		}

		/// <summary>
		/// Returns the oracle to use when determining the type name to write for entries and values.
		/// </summary>
		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000695 RID: 1685 RVA: 0x000177E4 File Offset: 0x000159E4
		internal AtomAndVerboseJsonTypeNameOracle TypeNameOracle
		{
			get
			{
				return this.typeNameOracle;
			}
		}

		/// <summary>
		/// Check if the object has been disposed; called from all public API methods. Throws an ObjectDisposedException if the object
		/// has already been disposed.
		/// </summary>
		// Token: 0x06000696 RID: 1686 RVA: 0x000177EC File Offset: 0x000159EC
		internal void VerifyNotDisposed()
		{
			if (this.messageOutputStream == null)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
		}

		/// <summary>
		/// Synchronously flush the writer.
		/// </summary>
		// Token: 0x06000697 RID: 1687 RVA: 0x00017807 File Offset: 0x00015A07
		internal void Flush()
		{
			this.xmlWriter.Flush();
		}

		/// <summary>
		/// Asynchronously flush the writer.
		/// </summary>
		/// <returns>Task which represents the pending flush operation.</returns>
		/// <remarks>The method should not throw directly if the flush operation itself fails, it should instead return a faulted task.</remarks>
		// Token: 0x06000698 RID: 1688 RVA: 0x00017839 File Offset: 0x00015A39
		internal Task FlushAsync()
		{
			return TaskUtils.GetTaskForSynchronousOperationReturningTask(delegate
			{
				this.xmlWriter.Flush();
				return this.asynchronousOutputStream.FlushAsync();
			}).FollowOnSuccessWithTask((Task asyncBufferedStreamFlushTask) => this.messageOutputStream.FlushAsync());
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
		// Token: 0x06000699 RID: 1689 RVA: 0x0001785D File Offset: 0x00015A5D
		internal override void WriteInStreamError(ODataError error, bool includeDebugInformation)
		{
			this.WriteInStreamErrorImplementation(error, includeDebugInformation);
			this.Flush();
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
		// Token: 0x0600069A RID: 1690 RVA: 0x0001789C File Offset: 0x00015A9C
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
		// Token: 0x0600069B RID: 1691 RVA: 0x000178D5 File Offset: 0x00015AD5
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
		// Token: 0x0600069C RID: 1692 RVA: 0x00017900 File Offset: 0x00015B00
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
		// Token: 0x0600069D RID: 1693 RVA: 0x00017939 File Offset: 0x00015B39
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
		// Token: 0x0600069E RID: 1694 RVA: 0x00017964 File Offset: 0x00015B64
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
		// Token: 0x0600069F RID: 1695 RVA: 0x0001799D File Offset: 0x00015B9D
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
		// Token: 0x060006A0 RID: 1696 RVA: 0x000179C4 File Offset: 0x00015BC4
		internal override Task<ODataCollectionWriter> CreateODataCollectionWriterAsync(IEdmTypeReference itemTypeReference)
		{
			return TaskUtils.GetTaskForSynchronousOperation<ODataCollectionWriter>(() => this.CreateODataCollectionWriterImplementation(itemTypeReference));
		}

		/// <summary>
		/// Writes a service document with the specified <paramref name="defaultWorkspace" /> 
		/// as message payload.
		/// </summary>
		/// <param name="defaultWorkspace">The default workspace to write in the service document.</param>
		/// <remarks>It is the responsibility of this method to flush the output before the method returns.</remarks>
		// Token: 0x060006A1 RID: 1697 RVA: 0x000179F6 File Offset: 0x00015BF6
		internal override void WriteServiceDocument(ODataWorkspace defaultWorkspace)
		{
			this.WriteServiceDocumentImplementation(defaultWorkspace);
			this.Flush();
		}

		/// <summary>
		/// Asynchronously writes a service document with the specified <paramref name="defaultWorkspace" /> 
		/// as message payload.
		/// </summary>
		/// <param name="defaultWorkspace">The default workspace to write in the service document.</param>
		/// <returns>A task representing the asynchronous operation of writing the service document.</returns>
		/// <remarks>It is the responsibility of this method to flush the output before the task finishes.</remarks>
		// Token: 0x060006A2 RID: 1698 RVA: 0x00017A2C File Offset: 0x00015C2C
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
		// Token: 0x060006A3 RID: 1699 RVA: 0x00017A5E File Offset: 0x00015C5E
		internal override void WriteProperty(ODataProperty property)
		{
			this.WritePropertyImplementation(property);
			this.Flush();
		}

		/// <summary>
		/// Asynchronously writes an <see cref="T:Microsoft.Data.OData.ODataProperty" /> as message payload.
		/// </summary>
		/// <param name="property">The property to write</param>
		/// <returns>A task representing the asynchronous operation of writing the property.</returns>
		/// <remarks>It is the responsibility of this method to flush the output before the task finishes.</remarks>
		// Token: 0x060006A4 RID: 1700 RVA: 0x00017A94 File Offset: 0x00015C94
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
		// Token: 0x060006A5 RID: 1701 RVA: 0x00017AC6 File Offset: 0x00015CC6
		internal override void WriteError(ODataError error, bool includeDebugInformation)
		{
			this.WriteErrorImplementation(error, includeDebugInformation);
			this.Flush();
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
		// Token: 0x060006A6 RID: 1702 RVA: 0x00017B04 File Offset: 0x00015D04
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
		/// <param name="entitySet">The entity set of the navigation property</param>
		/// <param name="navigationProperty">The navigation property for which the entity reference links are being written, or null if none is available.</param>
		/// <remarks>It is the responsibility of this method to flush the output before the method returns.</remarks>
		// Token: 0x060006A7 RID: 1703 RVA: 0x00017B3D File Offset: 0x00015D3D
		internal override void WriteEntityReferenceLinks(ODataEntityReferenceLinks links, IEdmEntitySet entitySet, IEdmNavigationProperty navigationProperty)
		{
			this.WriteEntityReferenceLinksImplementation(links);
			this.Flush();
		}

		/// <summary>
		/// Asynchronously writes the result of a $links query as the message payload.
		/// </summary>
		/// <param name="links">The entity reference links to write as message payload.</param>
		/// <param name="entitySet">The entity set of the navigation property</param>
		/// <param name="navigationProperty">The navigation property for which the entity reference links are being written, or null if none is available.</param>
		/// <returns>A task representing the asynchronous writing of the entity reference links.</returns>
		/// <remarks>It is the responsibility of this method to flush the output before the task finishes.</remarks>
		// Token: 0x060006A8 RID: 1704 RVA: 0x00017B74 File Offset: 0x00015D74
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
		/// <param name="entitySet">The entity set of the navigation property</param>
		/// <param name="navigationProperty">The navigation property for which the entity reference link is being written, or null if none is available.</param>
		/// <remarks>It is the responsibility of this method to flush the output before the method returns.</remarks>
		// Token: 0x060006A9 RID: 1705 RVA: 0x00017BA6 File Offset: 0x00015DA6
		internal override void WriteEntityReferenceLink(ODataEntityReferenceLink link, IEdmEntitySet entitySet, IEdmNavigationProperty navigationProperty)
		{
			this.WriteEntityReferenceLinkImplementation(link);
			this.Flush();
		}

		/// <summary>
		/// Asynchronously writes a singleton result of a $links query as the message payload.
		/// </summary>
		/// <param name="link">The link result to write as message payload.</param>
		/// <param name="entitySet">The entity set of the navigation property</param>
		/// <param name="navigationProperty">The navigation property for which the entity reference link is being written, or null if none is available.</param>
		/// <returns>A running task representing the writing of the link.</returns>
		/// <remarks>It is the responsibility of this method to flush the output before the task finishes.</remarks>
		// Token: 0x060006AA RID: 1706 RVA: 0x00017BDC File Offset: 0x00015DDC
		internal override Task WriteEntityReferenceLinkAsync(ODataEntityReferenceLink link, IEdmEntitySet entitySet, IEdmNavigationProperty navigationProperty)
		{
			return TaskUtils.GetTaskForSynchronousOperationReturningTask(delegate
			{
				this.WriteEntityReferenceLinkImplementation(link);
				return this.FlushAsync();
			});
		}

		/// <summary>
		/// Initializes the ability to use customization writers.
		/// </summary>
		/// <remarks>
		/// This needs to be called before any of the writer customization functionality is used.
		/// </remarks>
		// Token: 0x060006AB RID: 1707 RVA: 0x00017C0E File Offset: 0x00015E0E
		internal void InitializeWriterCustomization()
		{
			this.xmlCustomizationWriters = new Stack<XmlWriter>();
			this.xmlCustomizationWriters.Push(this.xmlRootWriter);
		}

		/// <summary>
		/// Pushes a writer on the top of the customization stack.
		/// </summary>
		/// <param name="customXmlWriter">The writer to push.</param>
		// Token: 0x060006AC RID: 1708 RVA: 0x00017C2C File Offset: 0x00015E2C
		internal void PushCustomWriter(XmlWriter customXmlWriter)
		{
			this.xmlCustomizationWriters.Push(customXmlWriter);
			this.xmlWriter = customXmlWriter;
		}

		/// <summary>
		/// Pops a writer from the top of the customization stack.
		/// </summary>
		/// <returns>The popped writer, the one which was on the top of the stack before the operation.</returns>
		// Token: 0x060006AD RID: 1709 RVA: 0x00017C44 File Offset: 0x00015E44
		internal XmlWriter PopCustomWriter()
		{
			XmlWriter xmlWriter = this.xmlCustomizationWriters.Pop();
			this.xmlWriter = this.xmlCustomizationWriters.Peek();
			return xmlWriter;
		}

		/// <summary>
		/// Perform the actual cleanup work.
		/// </summary>
		/// <param name="disposing">If 'true' this method is called from user code; if 'false' it is called by the runtime.</param>
		// Token: 0x060006AE RID: 1710 RVA: 0x00017C70 File Offset: 0x00015E70
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			try
			{
				if (this.messageOutputStream != null)
				{
					this.xmlRootWriter.Flush();
					if (this.asynchronousOutputStream != null)
					{
						this.asynchronousOutputStream.FlushSync();
						this.asynchronousOutputStream.Dispose();
					}
					this.messageOutputStream.Dispose();
				}
			}
			finally
			{
				this.messageOutputStream = null;
				this.asynchronousOutputStream = null;
				this.xmlWriter = null;
			}
		}

		/// <summary>
		/// Writes an in-stream error.
		/// </summary>
		/// <param name="error">The error to write.</param>
		/// <param name="includeDebugInformation">
		/// A flag indicating whether debug information (e.g., the inner error from the <paramref name="error" />) should 
		/// be included in the payload. This should only be used in debug scenarios.
		/// </param>
		// Token: 0x060006AF RID: 1711 RVA: 0x00017CE8 File Offset: 0x00015EE8
		private void WriteInStreamErrorImplementation(ODataError error, bool includeDebugInformation)
		{
			if (this.outputInStreamErrorListener != null)
			{
				this.outputInStreamErrorListener.OnInStreamError();
			}
			ODataAtomWriterUtils.WriteError(this.xmlWriter, error, includeDebugInformation, base.MessageWriterSettings.MessageQuotas.MaxNestingDepth);
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataWriter" /> to write a feed.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to write entities for.</param>
		/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
		/// <returns>The created writer.</returns>
		// Token: 0x060006B0 RID: 1712 RVA: 0x00017D1C File Offset: 0x00015F1C
		private ODataWriter CreateODataFeedWriterImplementation(IEdmEntitySet entitySet, IEdmEntityType entityType)
		{
			ODataAtomWriter odataAtomWriter = new ODataAtomWriter(this, entitySet, entityType, true);
			this.outputInStreamErrorListener = odataAtomWriter;
			return odataAtomWriter;
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataWriter" /> to write an entry.
		/// </summary>
		/// <param name="entitySet">The entity set we are going to write entities for.</param>
		/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
		/// <returns>The created writer.</returns>
		// Token: 0x060006B1 RID: 1713 RVA: 0x00017D3C File Offset: 0x00015F3C
		private ODataWriter CreateODataEntryWriterImplementation(IEdmEntitySet entitySet, IEdmEntityType entityType)
		{
			ODataAtomWriter odataAtomWriter = new ODataAtomWriter(this, entitySet, entityType, false);
			this.outputInStreamErrorListener = odataAtomWriter;
			return odataAtomWriter;
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataCollectionWriter" /> to write a collection of primitive or complex values (as result of a service operation invocation).
		/// </summary>
		/// <param name="itemTypeReference">The item type of the collection being written or null if no metadata is available.</param>
		/// <returns>The created collection writer.</returns>
		// Token: 0x060006B2 RID: 1714 RVA: 0x00017D5C File Offset: 0x00015F5C
		private ODataCollectionWriter CreateODataCollectionWriterImplementation(IEdmTypeReference itemTypeReference)
		{
			ODataAtomCollectionWriter odataAtomCollectionWriter = new ODataAtomCollectionWriter(this, itemTypeReference);
			this.outputInStreamErrorListener = odataAtomCollectionWriter;
			return odataAtomCollectionWriter;
		}

		/// <summary>
		/// Writes an <see cref="T:Microsoft.Data.OData.ODataProperty" /> as message payload.
		/// </summary>
		/// <param name="property">The property to write.</param>
		// Token: 0x060006B3 RID: 1715 RVA: 0x00017D7C File Offset: 0x00015F7C
		private void WritePropertyImplementation(ODataProperty property)
		{
			ODataAtomPropertyAndValueSerializer odataAtomPropertyAndValueSerializer = new ODataAtomPropertyAndValueSerializer(this);
			odataAtomPropertyAndValueSerializer.WriteTopLevelProperty(property);
		}

		/// <summary>
		/// Writes a service document with the specified <paramref name="defaultWorkspace" /> 
		/// as message payload.
		/// </summary>
		/// <param name="defaultWorkspace">The default workspace to write in the service document.</param>
		// Token: 0x060006B4 RID: 1716 RVA: 0x00017D98 File Offset: 0x00015F98
		private void WriteServiceDocumentImplementation(ODataWorkspace defaultWorkspace)
		{
			ODataAtomServiceDocumentSerializer odataAtomServiceDocumentSerializer = new ODataAtomServiceDocumentSerializer(this);
			odataAtomServiceDocumentSerializer.WriteServiceDocument(defaultWorkspace);
		}

		/// <summary>
		/// Writes an <see cref="T:Microsoft.Data.OData.ODataError" /> as the message payload.
		/// </summary>
		/// <param name="error">The error to write.</param>
		/// <param name="includeDebugInformation">
		/// A flag indicating whether debug information (e.g., the inner error from the <paramref name="error" />) should 
		/// be included in the payload. This should only be used in debug scenarios.
		/// </param>
		// Token: 0x060006B5 RID: 1717 RVA: 0x00017DB4 File Offset: 0x00015FB4
		private void WriteErrorImplementation(ODataError error, bool includeDebugInformation)
		{
			ODataAtomSerializer odataAtomSerializer = new ODataAtomSerializer(this);
			odataAtomSerializer.WriteTopLevelError(error, includeDebugInformation);
		}

		/// <summary>
		/// Writes the result of a $links query as the message payload.
		/// </summary>
		/// <param name="links">The entity reference links to write as message payload.</param>
		// Token: 0x060006B6 RID: 1718 RVA: 0x00017DD0 File Offset: 0x00015FD0
		private void WriteEntityReferenceLinksImplementation(ODataEntityReferenceLinks links)
		{
			ODataAtomEntityReferenceLinkSerializer odataAtomEntityReferenceLinkSerializer = new ODataAtomEntityReferenceLinkSerializer(this);
			odataAtomEntityReferenceLinkSerializer.WriteEntityReferenceLinks(links);
		}

		/// <summary>
		/// Writes a singleton result of a $links query as the message payload.
		/// </summary>
		/// <param name="link">The entity reference link to write as message payload.</param>
		// Token: 0x060006B7 RID: 1719 RVA: 0x00017DEC File Offset: 0x00015FEC
		private void WriteEntityReferenceLinkImplementation(ODataEntityReferenceLink link)
		{
			ODataAtomEntityReferenceLinkSerializer odataAtomEntityReferenceLinkSerializer = new ODataAtomEntityReferenceLinkSerializer(this);
			odataAtomEntityReferenceLinkSerializer.WriteEntityReferenceLink(link);
		}

		/// <summary>
		/// The oracle to use to determine the type name to write for entries and values.
		/// </summary>
		// Token: 0x04000290 RID: 656
		private readonly AtomAndVerboseJsonTypeNameOracle typeNameOracle = new AtomAndVerboseJsonTypeNameOracle();

		/// <summary>The message output stream.</summary>
		// Token: 0x04000291 RID: 657
		private Stream messageOutputStream;

		/// <summary>The asynchronous output stream if we're writing asynchronously.</summary>
		// Token: 0x04000292 RID: 658
		private AsyncBufferedStream asynchronousOutputStream;

		/// <summary>The XML writer created for the root of the payload.</summary>
		/// <remarks>
		/// This field is also used to determine if the output context has been disposed already.
		/// In case of customized writers are used, this is always the root writer, never changed.
		/// </remarks>
		// Token: 0x04000293 RID: 659
		private XmlWriter xmlRootWriter;

		/// <summary>The XML writer to write to.</summary>
		/// <remarks>In case of customized writers are used, this is the current writer to write to.</remarks>
		// Token: 0x04000294 RID: 660
		private XmlWriter xmlWriter;

		/// <summary>A stack used to track XML customization writers.</summary>
		/// <remarks>
		/// At the beginning the root writer is pushed to the stack.
		/// Each non-null entry has an item on this stack.
		/// If the XML customization was used for a given entry the writer returned by the customization will be pushed to the stack for it.
		/// This is only used from ODataAtomWriter, other writers don't use this.
		/// </remarks>
		// Token: 0x04000295 RID: 661
		private Stack<XmlWriter> xmlCustomizationWriters;

		/// <summary>An in-stream error listener to notify when in-stream error is to be written. Or null if we don't need to notify anybody.</summary>
		// Token: 0x04000296 RID: 662
		private IODataOutputInStreamErrorListener outputInStreamErrorListener;
	}
}
