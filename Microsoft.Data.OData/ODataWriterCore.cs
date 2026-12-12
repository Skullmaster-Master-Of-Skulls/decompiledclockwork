using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Base class for OData writers that verifies a proper sequence of write calls on the writer.
	/// </summary>
	// Token: 0x020001A5 RID: 421
	internal abstract class ODataWriterCore : ODataWriter, IODataOutputInStreamErrorListener
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="outputContext">The output context to write to.</param>
		/// <param name="entitySet">The entity set we are going to write entities for.</param>
		/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
		/// <param name="writingFeed">True if the writer is created for writing a feed; false when it is created for writing an entry.</param>
		// Token: 0x06000CD1 RID: 3281 RVA: 0x0002C874 File Offset: 0x0002AA74
		protected ODataWriterCore(ODataOutputContext outputContext, IEdmEntitySet entitySet, IEdmEntityType entityType, bool writingFeed)
		{
			this.outputContext = outputContext;
			this.writingFeed = writingFeed;
			if (this.writingFeed && this.outputContext.Model.IsUserModel())
			{
				this.feedValidator = new FeedWithoutExpectedTypeValidator();
			}
			if (entitySet != null && entityType == null)
			{
				entityType = this.outputContext.EdmTypeResolver.GetElementType(entitySet);
			}
			this.scopes.Push(new ODataWriterCore.Scope(ODataWriterCore.WriterState.Start, null, entitySet, entityType, false, outputContext.MessageWriterSettings.MetadataDocumentUri.SelectedProperties()));
		}

		/// <summary>
		/// The current scope for the writer.
		/// </summary>
		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000CD2 RID: 3282 RVA: 0x0002C904 File Offset: 0x0002AB04
		protected ODataWriterCore.Scope CurrentScope
		{
			get
			{
				return this.scopes.Peek();
			}
		}

		/// <summary>
		/// The current state of the writer.
		/// </summary>
		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000CD3 RID: 3283 RVA: 0x0002C911 File Offset: 0x0002AB11
		protected ODataWriterCore.WriterState State
		{
			get
			{
				return this.CurrentScope.State;
			}
		}

		/// <summary>
		/// true if the writer should not write any input specified and should just skip it.
		/// </summary>
		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000CD4 RID: 3284 RVA: 0x0002C91E File Offset: 0x0002AB1E
		protected bool SkipWriting
		{
			get
			{
				return this.CurrentScope.SkipWriting;
			}
		}

		/// <summary>
		/// A flag indicating whether the writer is at the top level.
		/// </summary>
		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000CD5 RID: 3285 RVA: 0x0002C92B File Offset: 0x0002AB2B
		protected bool IsTopLevel
		{
			get
			{
				return this.scopes.Count == 2;
			}
		}

		/// <summary>
		/// Returns the immediate parent link which is being expanded, or null if no such link exists
		/// </summary>
		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000CD6 RID: 3286 RVA: 0x0002C93C File Offset: 0x0002AB3C
		protected ODataNavigationLink ParentNavigationLink
		{
			get
			{
				ODataWriterCore.Scope parentOrNull = this.scopes.ParentOrNull;
				if (parentOrNull != null)
				{
					return parentOrNull.Item as ODataNavigationLink;
				}
				return null;
			}
		}

		/// <summary>
		/// Returns the entity type of the immediate parent entry for which a navigation link is being written.
		/// </summary>
		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000CD7 RID: 3287 RVA: 0x0002C968 File Offset: 0x0002AB68
		protected IEdmEntityType ParentEntryEntityType
		{
			get
			{
				ODataWriterCore.Scope parent = this.scopes.Parent;
				return parent.EntityType;
			}
		}

		/// <summary>
		/// Returns the entity type of the immediate parent entry for which a navigation link is being written.
		/// </summary>
		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000CD8 RID: 3288 RVA: 0x0002C988 File Offset: 0x0002AB88
		protected IEdmEntitySet ParentEntryEntitySet
		{
			get
			{
				ODataWriterCore.Scope parent = this.scopes.Parent;
				return parent.EntitySet;
			}
		}

		/// <summary>
		/// Returns the number of entries seen so far on the current feed scope.
		/// </summary>
		/// <remarks>Can only be accessed on a feed scope.</remarks>
		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000CD9 RID: 3289 RVA: 0x0002C9A7 File Offset: 0x0002ABA7
		protected int FeedScopeEntryCount
		{
			get
			{
				return ((ODataWriterCore.FeedScope)this.CurrentScope).EntryCount;
			}
		}

		/// <summary>
		/// Checker to detect duplicate property names.
		/// </summary>
		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000CDA RID: 3290 RVA: 0x0002C9BC File Offset: 0x0002ABBC
		protected DuplicatePropertyNamesChecker DuplicatePropertyNamesChecker
		{
			get
			{
				ODataWriterCore.EntryScope entryScope;
				switch (this.State)
				{
				case ODataWriterCore.WriterState.Entry:
					entryScope = (ODataWriterCore.EntryScope)this.CurrentScope;
					goto IL_0053;
				case ODataWriterCore.WriterState.NavigationLink:
				case ODataWriterCore.WriterState.NavigationLinkWithContent:
					entryScope = (ODataWriterCore.EntryScope)this.scopes.Parent;
					goto IL_0053;
				}
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataWriterCore_DuplicatePropertyNamesChecker));
				IL_0053:
				return entryScope.DuplicatePropertyNamesChecker;
			}
		}

		/// <summary>
		/// The entity type of the current entry.
		/// </summary>
		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000CDB RID: 3291 RVA: 0x0002CA22 File Offset: 0x0002AC22
		protected IEdmEntityType EntryEntityType
		{
			get
			{
				return this.CurrentScope.EntityType;
			}
		}

		/// <summary>
		/// Returns the parent navigation link scope of an entry in an expanded link (if it exists).
		/// The entry can either be the content of the expanded link directly or nested inside a feed.
		/// </summary>
		/// <returns>The parent navigation scope of an entry in an expanded link (if it exists).</returns>
		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000CDC RID: 3292 RVA: 0x0002CA30 File Offset: 0x0002AC30
		protected ODataWriterCore.NavigationLinkScope ParentNavigationLinkScope
		{
			get
			{
				ODataWriterCore.Scope scope = this.scopes.Parent;
				if (scope.State == ODataWriterCore.WriterState.Start)
				{
					return null;
				}
				if (scope.State == ODataWriterCore.WriterState.Feed)
				{
					scope = this.scopes.ParentOfParent;
					if (scope.State == ODataWriterCore.WriterState.Start)
					{
						return null;
					}
				}
				if (scope.State == ODataWriterCore.WriterState.NavigationLinkWithContent)
				{
					return (ODataWriterCore.NavigationLinkScope)scope;
				}
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataWriterCore_ParentNavigationLinkScope));
			}
		}

		/// <summary>
		/// Validator to validate consistency of collection items (or null if no such validator applies to the current scope).
		/// </summary>
		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000CDD RID: 3293 RVA: 0x0002CA92 File Offset: 0x0002AC92
		private FeedWithoutExpectedTypeValidator CurrentFeedValidator
		{
			get
			{
				if (this.scopes.Count != 3)
				{
					return null;
				}
				return this.feedValidator;
			}
		}

		/// <summary>
		/// Flushes the write buffer to the underlying stream.
		/// </summary>
		// Token: 0x06000CDE RID: 3294 RVA: 0x0002CAAC File Offset: 0x0002ACAC
		public sealed override void Flush()
		{
			this.VerifyCanFlush(true);
			try
			{
				this.FlushSynchronously();
			}
			catch
			{
				this.EnterScope(ODataWriterCore.WriterState.Error, null);
				throw;
			}
		}

		/// <summary>
		/// Asynchronously flushes the write buffer to the underlying stream.
		/// </summary>
		/// <returns>A task instance that represents the asynchronous operation.</returns>
		// Token: 0x06000CDF RID: 3295 RVA: 0x0002CAEE File Offset: 0x0002ACEE
		public sealed override Task FlushAsync()
		{
			this.VerifyCanFlush(false);
			return this.FlushAsynchronously().FollowOnFaultWith(delegate(Task t)
			{
				this.EnterScope(ODataWriterCore.WriterState.Error, null);
			});
		}

		/// <summary>
		/// Start writing a feed.
		/// </summary>
		/// <param name="feed">Feed/collection to write.</param>
		// Token: 0x06000CE0 RID: 3296 RVA: 0x0002CB0E File Offset: 0x0002AD0E
		public sealed override void WriteStart(ODataFeed feed)
		{
			this.VerifyCanWriteStartFeed(true, feed);
			this.WriteStartFeedImplementation(feed);
		}

		/// <summary>
		/// Asynchronously start writing a feed.
		/// </summary>
		/// <param name="feed">Feed/collection to write.</param>
		/// <returns>A task instance that represents the asynchronous write operation.</returns>
		// Token: 0x06000CE1 RID: 3297 RVA: 0x0002CB3C File Offset: 0x0002AD3C
		public sealed override Task WriteStartAsync(ODataFeed feed)
		{
			this.VerifyCanWriteStartFeed(false, feed);
			return TaskUtils.GetTaskForSynchronousOperation(delegate
			{
				this.WriteStartFeedImplementation(feed);
			});
		}

		/// <summary>
		/// Start writing an entry.
		/// </summary>
		/// <param name="entry">Entry/item to write.</param>
		// Token: 0x06000CE2 RID: 3298 RVA: 0x0002CB7B File Offset: 0x0002AD7B
		public sealed override void WriteStart(ODataEntry entry)
		{
			this.VerifyCanWriteStartEntry(true, entry);
			this.WriteStartEntryImplementation(entry);
		}

		/// <summary>
		/// Asynchronously start writing an entry.
		/// </summary>
		/// <param name="entry">Entry/item to write.</param>
		/// <returns>A task instance that represents the asynchronous write operation.</returns>
		// Token: 0x06000CE3 RID: 3299 RVA: 0x0002CBA8 File Offset: 0x0002ADA8
		public sealed override Task WriteStartAsync(ODataEntry entry)
		{
			this.VerifyCanWriteStartEntry(false, entry);
			return TaskUtils.GetTaskForSynchronousOperation(delegate
			{
				this.WriteStartEntryImplementation(entry);
			});
		}

		/// <summary>
		/// Start writing a navigation link.
		/// </summary>
		/// <param name="navigationLink">Navigation link to write.</param>
		// Token: 0x06000CE4 RID: 3300 RVA: 0x0002CBE7 File Offset: 0x0002ADE7
		public sealed override void WriteStart(ODataNavigationLink navigationLink)
		{
			this.VerifyCanWriteStartNavigationLink(true, navigationLink);
			this.WriteStartNavigationLinkImplementation(navigationLink);
		}

		/// <summary>
		/// Asynchronously start writing a navigation link.
		/// </summary>
		/// <param name="navigationLink">Navigation link to writer.</param>
		/// <returns>A task instance that represents the asynchronous write operation.</returns>
		// Token: 0x06000CE5 RID: 3301 RVA: 0x0002CC14 File Offset: 0x0002AE14
		public sealed override Task WriteStartAsync(ODataNavigationLink navigationLink)
		{
			this.VerifyCanWriteStartNavigationLink(false, navigationLink);
			return TaskUtils.GetTaskForSynchronousOperation(delegate
			{
				this.WriteStartNavigationLinkImplementation(navigationLink);
			});
		}

		/// <summary>
		/// Finish writing a feed/entry/navigation link.
		/// </summary>
		// Token: 0x06000CE6 RID: 3302 RVA: 0x0002CC53 File Offset: 0x0002AE53
		public sealed override void WriteEnd()
		{
			this.VerifyCanWriteEnd(true);
			this.WriteEndImplementation();
			if (this.CurrentScope.State == ODataWriterCore.WriterState.Completed)
			{
				this.Flush();
			}
		}

		/// <summary>
		/// Asynchronously finish writing a feed/entry/navigation link.
		/// </summary>
		/// <returns>A task instance that represents the asynchronous write operation.</returns>
		// Token: 0x06000CE7 RID: 3303 RVA: 0x0002CC92 File Offset: 0x0002AE92
		public sealed override Task WriteEndAsync()
		{
			this.VerifyCanWriteEnd(false);
			return TaskUtils.GetTaskForSynchronousOperation(new Action(this.WriteEndImplementation)).FollowOnSuccessWithTask(delegate(Task task)
			{
				if (this.CurrentScope.State == ODataWriterCore.WriterState.Completed)
				{
					return this.FlushAsync();
				}
				return TaskUtils.CompletedTask;
			});
		}

		/// <summary>
		/// Writes an entity reference link, which is used to represent binding to an existing resource in a request payload.
		/// </summary>
		/// <param name="entityReferenceLink">The entity reference link to write.</param>
		/// <remarks>
		/// This method can only be called for writing request messages. The entity reference link must be surrounded
		/// by a navigation link written through WriteStart/WriteEnd.
		/// The <see cref="P:Microsoft.Data.OData.ODataNavigationLink.Url" /> will be ignored in that case and the Uri from the <see cref="P:Microsoft.Data.OData.ODataEntityReferenceLink.Url" /> will be used
		/// as the binding URL to be written.
		/// </remarks>
		// Token: 0x06000CE8 RID: 3304 RVA: 0x0002CCBD File Offset: 0x0002AEBD
		public sealed override void WriteEntityReferenceLink(ODataEntityReferenceLink entityReferenceLink)
		{
			this.VerifyCanWriteEntityReferenceLink(entityReferenceLink, true);
			this.WriteEntityReferenceLinkImplementation(entityReferenceLink);
		}

		/// <summary>
		/// Asynchronously writes an entity reference link, which is used to represent binding to an existing resource in a request payload.
		/// </summary>
		/// <param name="entityReferenceLink">The entity reference link to write.</param>
		/// <returns>A task instance that represents the asynchronous write operation.</returns>
		/// <remarks>
		/// This method can only be called for writing request messages. The entity reference link must be surrounded
		/// by a navigation link written through WriteStart/WriteEnd.
		/// The <see cref="P:Microsoft.Data.OData.ODataNavigationLink.Url" /> will be ignored in that case and the Uri from the <see cref="P:Microsoft.Data.OData.ODataEntityReferenceLink.Url" /> will be used
		/// as the binding URL to be written.
		/// </remarks>
		// Token: 0x06000CE9 RID: 3305 RVA: 0x0002CCEC File Offset: 0x0002AEEC
		public sealed override Task WriteEntityReferenceLinkAsync(ODataEntityReferenceLink entityReferenceLink)
		{
			this.VerifyCanWriteEntityReferenceLink(entityReferenceLink, false);
			return TaskUtils.GetTaskForSynchronousOperation(delegate
			{
				this.WriteEntityReferenceLinkImplementation(entityReferenceLink);
			});
		}

		/// <summary>
		/// This method notifies the listener, that an in-stream error is to be written.
		/// </summary>
		/// <remarks>
		/// This listener can choose to fail, if the currently written payload doesn't support in-stream error at this position.
		/// If the listener returns, the writer should not allow any more writing, since the in-stream error is the last thing in the payload.
		/// </remarks>
		// Token: 0x06000CEA RID: 3306 RVA: 0x0002CD2C File Offset: 0x0002AF2C
		void IODataOutputInStreamErrorListener.OnInStreamError()
		{
			this.VerifyNotDisposed();
			if (this.State == ODataWriterCore.WriterState.Completed)
			{
				throw new ODataException(Strings.ODataWriterCore_InvalidTransitionFromCompleted(this.State.ToString(), ODataWriterCore.WriterState.Error.ToString()));
			}
			this.StartPayloadInStartState();
			this.EnterScope(ODataWriterCore.WriterState.Error, this.CurrentScope.Item);
		}

		/// <summary>
		/// Determines whether a given writer state is considered an error state.
		/// </summary>
		/// <param name="state">The writer state to check.</param>
		/// <returns>True if the writer state is an error state; otherwise false.</returns>
		// Token: 0x06000CEB RID: 3307 RVA: 0x0002CD86 File Offset: 0x0002AF86
		protected static bool IsErrorState(ODataWriterCore.WriterState state)
		{
			return state == ODataWriterCore.WriterState.Error;
		}

		/// <summary>
		/// Gets the projected properties annotation for the specified scope.
		/// </summary>
		/// <param name="currentScope">The scope to get the projected properties annotation for.</param>
		/// <returns>The projected properties annotation for <paramref name="currentScope" />.</returns>
		// Token: 0x06000CEC RID: 3308 RVA: 0x0002CD8C File Offset: 0x0002AF8C
		protected static ProjectedPropertiesAnnotation GetProjectedPropertiesAnnotation(ODataWriterCore.Scope currentScope)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataWriterCore.Scope>(currentScope, "currentScope");
			ODataItem item = currentScope.Item;
			if (item != null)
			{
				return item.GetAnnotation<ProjectedPropertiesAnnotation>();
			}
			return null;
		}

		/// <summary>
		/// Check if the object has been disposed; called from all public API methods. Throws an ObjectDisposedException if the object
		/// has already been disposed.
		/// </summary>
		// Token: 0x06000CED RID: 3309
		protected abstract void VerifyNotDisposed();

		/// <summary>
		/// Flush the output.
		/// </summary>
		// Token: 0x06000CEE RID: 3310
		protected abstract void FlushSynchronously();

		/// <summary>
		/// Flush the output.
		/// </summary>
		/// <returns>Task representing the pending flush operation.</returns>
		// Token: 0x06000CEF RID: 3311
		protected abstract Task FlushAsynchronously();

		/// <summary>
		/// Start writing an OData payload.
		/// </summary>
		// Token: 0x06000CF0 RID: 3312
		protected abstract void StartPayload();

		/// <summary>
		/// Start writing an entry.
		/// </summary>
		/// <param name="entry">The entry to write.</param>
		// Token: 0x06000CF1 RID: 3313
		protected abstract void StartEntry(ODataEntry entry);

		/// <summary>
		/// Finish writing an entry.
		/// </summary>
		/// <param name="entry">The entry to write.</param>
		// Token: 0x06000CF2 RID: 3314
		protected abstract void EndEntry(ODataEntry entry);

		/// <summary>
		/// Start writing a feed.
		/// </summary>
		/// <param name="feed">The feed to write.</param>
		// Token: 0x06000CF3 RID: 3315
		protected abstract void StartFeed(ODataFeed feed);

		/// <summary>
		/// Finish writing an OData payload.
		/// </summary>
		// Token: 0x06000CF4 RID: 3316
		protected abstract void EndPayload();

		/// <summary>
		/// Finish writing a feed.
		/// </summary>
		/// <param name="feed">The feed to write.</param>
		// Token: 0x06000CF5 RID: 3317
		protected abstract void EndFeed(ODataFeed feed);

		/// <summary>
		/// Write a deferred (non-expanded) navigation link.
		/// </summary>
		/// <param name="navigationLink">The navigation link to write.</param>
		// Token: 0x06000CF6 RID: 3318
		protected abstract void WriteDeferredNavigationLink(ODataNavigationLink navigationLink);

		/// <summary>
		/// Start writing a navigation link with content.
		/// </summary>
		/// <param name="navigationLink">The navigation link to write.</param>
		// Token: 0x06000CF7 RID: 3319
		protected abstract void StartNavigationLinkWithContent(ODataNavigationLink navigationLink);

		/// <summary>
		/// Finish writing a navigation link with content.
		/// </summary>
		/// <param name="navigationLink">The navigation link to write.</param>
		// Token: 0x06000CF8 RID: 3320
		protected abstract void EndNavigationLinkWithContent(ODataNavigationLink navigationLink);

		/// <summary>
		/// Write an entity reference link into a navigation link content.
		/// </summary>
		/// <param name="parentNavigationLink">The parent navigation link which is being written around the entity reference link.</param>
		/// <param name="entityReferenceLink">The entity reference link to write.</param>
		// Token: 0x06000CF9 RID: 3321
		protected abstract void WriteEntityReferenceInNavigationLinkContent(ODataNavigationLink parentNavigationLink, ODataEntityReferenceLink entityReferenceLink);

		/// <summary>
		/// Create a new feed scope.
		/// </summary>
		/// <param name="feed">The feed for the new scope.</param>
		/// <param name="entitySet">The entity set we are going to write entities for.</param>
		/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
		/// <param name="skipWriting">true if the content of the scope to create should not be written.</param>
		/// <param name="selectedProperties">The selected properties of this scope.</param>
		/// <returns>The newly create scope.</returns>
		// Token: 0x06000CFA RID: 3322
		protected abstract ODataWriterCore.FeedScope CreateFeedScope(ODataFeed feed, IEdmEntitySet entitySet, IEdmEntityType entityType, bool skipWriting, SelectedPropertiesNode selectedProperties);

		/// <summary>
		/// Create a new entry scope.
		/// </summary>
		/// <param name="entry">The entry for the new scope.</param>
		/// <param name="entitySet">The entity set we are going to write entities for.</param>
		/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
		/// <param name="skipWriting">true if the content of the scope to create should not be written.</param>
		/// <param name="selectedProperties">The selected properties of this scope.</param>
		/// <returns>The newly create scope.</returns>
		// Token: 0x06000CFB RID: 3323
		protected abstract ODataWriterCore.EntryScope CreateEntryScope(ODataEntry entry, IEdmEntitySet entitySet, IEdmEntityType entityType, bool skipWriting, SelectedPropertiesNode selectedProperties);

		/// <summary>
		/// Gets the serialization info for the given entry.
		/// </summary>
		/// <param name="entry">The entry to get the serialization info for.</param>
		/// <returns>The serialization info for the given entry.</returns>
		// Token: 0x06000CFC RID: 3324 RVA: 0x0002CDB8 File Offset: 0x0002AFB8
		protected ODataFeedAndEntrySerializationInfo GetEntrySerializationInfo(ODataEntry entry)
		{
			ODataFeedAndEntrySerializationInfo odataFeedAndEntrySerializationInfo = ((entry == null) ? null : entry.SerializationInfo);
			if (odataFeedAndEntrySerializationInfo != null)
			{
				return odataFeedAndEntrySerializationInfo;
			}
			ODataWriterCore.FeedScope feedScope = this.CurrentScope as ODataWriterCore.FeedScope;
			if (feedScope != null)
			{
				ODataFeed odataFeed = (ODataFeed)feedScope.Item;
				return odataFeed.SerializationInfo;
			}
			return null;
		}

		/// <summary>
		/// Creates a new navigation link scope.
		/// </summary>
		/// <param name="writerState">The writer state for the new scope.</param>
		/// <param name="navLink">The navigation link for the new scope.</param>
		/// <param name="entitySet">The entity set we are going to write entities for.</param>
		/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
		/// <param name="skipWriting">true if the content of the scope to create should not be written.</param>
		/// <param name="selectedProperties">The selected properties of this scope.</param>
		/// <returns>The newly created navigation link scope.</returns>
		// Token: 0x06000CFD RID: 3325 RVA: 0x0002CDFA File Offset: 0x0002AFFA
		protected virtual ODataWriterCore.NavigationLinkScope CreateNavigationLinkScope(ODataWriterCore.WriterState writerState, ODataNavigationLink navLink, IEdmEntitySet entitySet, IEdmEntityType entityType, bool skipWriting, SelectedPropertiesNode selectedProperties)
		{
			return new ODataWriterCore.NavigationLinkScope(writerState, navLink, entitySet, entityType, skipWriting, selectedProperties);
		}

		/// <summary>
		/// Place where derived writers can perform custom steps before the entry is writen, at the begining of WriteStartEntryImplementation.
		/// </summary>
		/// <param name="entry">Entry to write.</param>
		/// <param name="typeContext">The context object to answer basic questions regarding the type of the entry or feed.</param>
		/// <param name="selectedProperties">The selected properties of this scope.</param>
		// Token: 0x06000CFE RID: 3326 RVA: 0x0002CE0A File Offset: 0x0002B00A
		protected virtual void PrepareEntryForWriteStart(ODataEntry entry, ODataFeedAndEntryTypeContext typeContext, SelectedPropertiesNode selectedProperties)
		{
		}

		/// <summary>
		/// Validates the media resource on the entry.
		/// </summary>
		/// <param name="entry">The entry to validate.</param>
		/// <param name="entityType">The entity type of the entry.</param>
		// Token: 0x06000CFF RID: 3327 RVA: 0x0002CE0C File Offset: 0x0002B00C
		protected virtual void ValidateEntryMediaResource(ODataEntry entry, IEdmEntityType entityType)
		{
			bool flag = this.outputContext.UseDefaultFormatBehavior || this.outputContext.UseServerFormatBehavior;
			ValidationUtils.ValidateEntryMetadataResource(entry, entityType, this.outputContext.Model, flag);
		}

		/// <summary>
		/// Gets the type of the entry and validates it against the model.
		/// </summary>
		/// <param name="entry">The entry to get the type for.</param>
		/// <returns>The validated entity type.</returns>
		// Token: 0x06000D00 RID: 3328 RVA: 0x0002CE48 File Offset: 0x0002B048
		protected IEdmEntityType ValidateEntryType(ODataEntry entry)
		{
			if (entry.TypeName == null && this.CurrentScope.EntityType != null)
			{
				return this.CurrentScope.EntityType;
			}
			return (IEdmEntityType)TypeNameOracle.ResolveAndValidateTypeName(this.outputContext.Model, entry.TypeName, EdmTypeKind.Entity);
		}

		/// <summary>
		/// Validates that the ODataFeed.DeltaLink is null for the given expanded feed.
		/// </summary>
		/// <param name="feed">The expanded feed in question.</param>
		// Token: 0x06000D01 RID: 3329 RVA: 0x0002CE87 File Offset: 0x0002B087
		protected void ValidateNoDeltaLinkForExpandedFeed(ODataFeed feed)
		{
			if (feed.DeltaLink != null)
			{
				throw new ODataException(Strings.ODataWriterCore_DeltaLinkNotSupportedOnExpandedFeed);
			}
		}

		/// <summary>
		/// Verifies that calling WriteStart feed is valid.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		/// <param name="feed">Feed/collection to write.</param>
		// Token: 0x06000D02 RID: 3330 RVA: 0x0002CEA2 File Offset: 0x0002B0A2
		private void VerifyCanWriteStartFeed(bool synchronousCall, ODataFeed feed)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataFeed>(feed, "feed");
			this.VerifyNotDisposed();
			this.VerifyCallAllowed(synchronousCall);
			this.StartPayloadInStartState();
		}

		/// <summary>
		/// Start writing a feed - implementation of the actual functionality.
		/// </summary>
		/// <param name="feed">The feed to write.</param>
		// Token: 0x06000D03 RID: 3331 RVA: 0x0002CF54 File Offset: 0x0002B154
		private void WriteStartFeedImplementation(ODataFeed feed)
		{
			this.CheckForNavigationLinkWithContent(ODataPayloadKind.Feed);
			this.EnterScope(ODataWriterCore.WriterState.Feed, feed);
			if (!this.SkipWriting)
			{
				this.InterceptException(delegate
				{
					if (feed.Count != null)
					{
						if (!this.IsTopLevel)
						{
							throw new ODataException(Strings.ODataWriterCore_OnlyTopLevelFeedsSupportInlineCount);
						}
						if (!this.outputContext.WritingResponse)
						{
							this.ThrowODataException(Strings.ODataWriterCore_InlineCountInRequest, feed);
						}
						ODataVersionChecker.CheckCount(this.outputContext.Version);
					}
					this.StartFeed(feed);
				});
			}
		}

		/// <summary>
		/// Verifies that calling WriteStart entry is valid.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		/// <param name="entry">Entry/item to write.</param>
		// Token: 0x06000D04 RID: 3332 RVA: 0x0002CFAA File Offset: 0x0002B1AA
		private void VerifyCanWriteStartEntry(bool synchronousCall, ODataEntry entry)
		{
			this.VerifyNotDisposed();
			this.VerifyCallAllowed(synchronousCall);
			if (this.State != ODataWriterCore.WriterState.NavigationLink)
			{
				ExceptionUtils.CheckArgumentNotNull<ODataEntry>(entry, "entry");
			}
		}

		/// <summary>
		/// Start writing an entry - implementation of the actual functionality.
		/// </summary>
		/// <param name="entry">Entry/item to write.</param>
		// Token: 0x06000D05 RID: 3333 RVA: 0x0002D0D8 File Offset: 0x0002B2D8
		private void WriteStartEntryImplementation(ODataEntry entry)
		{
			this.StartPayloadInStartState();
			this.CheckForNavigationLinkWithContent(ODataPayloadKind.Entry);
			this.EnterScope(ODataWriterCore.WriterState.Entry, entry);
			if (!this.SkipWriting)
			{
				this.IncreaseEntryDepth();
				this.InterceptException(delegate
				{
					if (entry != null)
					{
						ODataWriterCore.EntryScope entryScope = (ODataWriterCore.EntryScope)this.CurrentScope;
						IEdmEntityType edmEntityType = this.ValidateEntryType(entry);
						entryScope.EntityTypeFromMetadata = entryScope.EntityType;
						ODataWriterCore.NavigationLinkScope parentNavigationLinkScope = this.ParentNavigationLinkScope;
						if (parentNavigationLinkScope != null)
						{
							WriterValidationUtils.ValidateEntryInExpandedLink(edmEntityType, parentNavigationLinkScope.EntityType);
							entryScope.EntityTypeFromMetadata = parentNavigationLinkScope.EntityType;
						}
						else if (this.CurrentFeedValidator != null)
						{
							this.CurrentFeedValidator.ValidateEntry(edmEntityType);
						}
						entryScope.EntityType = edmEntityType;
						this.PrepareEntryForWriteStart(entry, entryScope.GetOrCreateTypeContext(this.outputContext.Model, this.outputContext.WritingResponse), entryScope.SelectedProperties);
						this.ValidateEntryMediaResource(entry, edmEntityType);
						WriterValidationUtils.ValidateEntryAtStart(entry);
					}
					this.StartEntry(entry);
				});
			}
		}

		/// <summary>
		/// Verifies that calling WriteStart navigation link is valid.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		/// <param name="navigationLink">Navigation link to write.</param>
		// Token: 0x06000D06 RID: 3334 RVA: 0x0002D13A File Offset: 0x0002B33A
		private void VerifyCanWriteStartNavigationLink(bool synchronousCall, ODataNavigationLink navigationLink)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataNavigationLink>(navigationLink, "navigationLink");
			this.VerifyNotDisposed();
			this.VerifyCallAllowed(synchronousCall);
		}

		/// <summary>
		/// Start writing a navigation link - implementation of the actual functionality.
		/// </summary>
		/// <param name="navigationLink">Navigation link to write.</param>
		// Token: 0x06000D07 RID: 3335 RVA: 0x0002D154 File Offset: 0x0002B354
		private void WriteStartNavigationLinkImplementation(ODataNavigationLink navigationLink)
		{
			this.EnterScope(ODataWriterCore.WriterState.NavigationLink, navigationLink);
			ODataEntry odataEntry = (ODataEntry)this.scopes.Parent.Item;
			if (odataEntry.MetadataBuilder != null)
			{
				navigationLink.SetMetadataBuilder(odataEntry.MetadataBuilder);
			}
		}

		/// <summary>
		/// Verify that calling WriteEnd is valid.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		// Token: 0x06000D08 RID: 3336 RVA: 0x0002D193 File Offset: 0x0002B393
		private void VerifyCanWriteEnd(bool synchronousCall)
		{
			this.VerifyNotDisposed();
			this.VerifyCallAllowed(synchronousCall);
		}

		/// <summary>
		/// Finish writing a feed/entry/navigation link.
		/// </summary>
		// Token: 0x06000D09 RID: 3337 RVA: 0x0002D308 File Offset: 0x0002B508
		private void WriteEndImplementation()
		{
			this.InterceptException(delegate
			{
				ODataWriterCore.Scope currentScope = this.CurrentScope;
				switch (currentScope.State)
				{
				case ODataWriterCore.WriterState.Start:
				case ODataWriterCore.WriterState.Completed:
				case ODataWriterCore.WriterState.Error:
					throw new ODataException(Strings.ODataWriterCore_WriteEndCalledInInvalidState(currentScope.State.ToString()));
				case ODataWriterCore.WriterState.Entry:
					if (!this.SkipWriting)
					{
						ODataEntry odataEntry = (ODataEntry)currentScope.Item;
						if (odataEntry != null)
						{
							WriterValidationUtils.ValidateEntryAtEnd(odataEntry);
						}
						this.EndEntry(odataEntry);
						this.DecreaseEntryDepth();
					}
					break;
				case ODataWriterCore.WriterState.Feed:
					if (!this.SkipWriting)
					{
						ODataFeed odataFeed = (ODataFeed)currentScope.Item;
						WriterValidationUtils.ValidateFeedAtEnd(odataFeed, !this.outputContext.WritingResponse, this.outputContext.Version);
						this.EndFeed(odataFeed);
					}
					break;
				case ODataWriterCore.WriterState.NavigationLink:
					if (!this.outputContext.WritingResponse)
					{
						throw new ODataException(Strings.ODataWriterCore_DeferredLinkInRequest);
					}
					if (!this.SkipWriting)
					{
						ODataNavigationLink odataNavigationLink = (ODataNavigationLink)currentScope.Item;
						this.DuplicatePropertyNamesChecker.CheckForDuplicatePropertyNames(odataNavigationLink, false, odataNavigationLink.IsCollection);
						this.WriteDeferredNavigationLink(odataNavigationLink);
						this.MarkNavigationLinkAsProcessed(odataNavigationLink);
					}
					break;
				case ODataWriterCore.WriterState.NavigationLinkWithContent:
					if (!this.SkipWriting)
					{
						ODataNavigationLink odataNavigationLink2 = (ODataNavigationLink)currentScope.Item;
						this.EndNavigationLinkWithContent(odataNavigationLink2);
						this.MarkNavigationLinkAsProcessed(odataNavigationLink2);
					}
					break;
				default:
					throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataWriterCore_WriteEnd_UnreachableCodePath));
				}
				this.LeaveScope();
			});
		}

		/// <summary>
		/// Marks the navigation currently being written as processed in the parent entity's metadata builder.
		/// This is needed so that at the end of writing the entry we can query for all the unwritten navigation properties
		/// defined on the entity type and write out their metadata in fullmetadata mode.
		/// </summary>
		/// <param name="link">The navigation link being written.</param>
		// Token: 0x06000D0A RID: 3338 RVA: 0x0002D31C File Offset: 0x0002B51C
		private void MarkNavigationLinkAsProcessed(ODataNavigationLink link)
		{
			ODataEntry odataEntry = (ODataEntry)this.scopes.Parent.Item;
			odataEntry.MetadataBuilder.MarkNavigationLinkProcessed(link.Name);
		}

		/// <summary>
		/// Verifies that calling WriteEntityReferenceLink is valid.
		/// </summary>
		/// <param name="entityReferenceLink">The entity reference link to write.</param>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		// Token: 0x06000D0B RID: 3339 RVA: 0x0002D350 File Offset: 0x0002B550
		private void VerifyCanWriteEntityReferenceLink(ODataEntityReferenceLink entityReferenceLink, bool synchronousCall)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataEntityReferenceLink>(entityReferenceLink, "entityReferenceLink");
			this.VerifyNotDisposed();
			this.VerifyCallAllowed(synchronousCall);
		}

		/// <summary>
		/// Write an entity reference link.
		/// </summary>
		/// <param name="entityReferenceLink">The entity reference link to write.</param>
		// Token: 0x06000D0C RID: 3340 RVA: 0x0002D3A8 File Offset: 0x0002B5A8
		private void WriteEntityReferenceLinkImplementation(ODataEntityReferenceLink entityReferenceLink)
		{
			if (this.outputContext.WritingResponse)
			{
				this.ThrowODataException(Strings.ODataWriterCore_EntityReferenceLinkInResponse, null);
			}
			this.CheckForNavigationLinkWithContent(ODataPayloadKind.EntityReferenceLink);
			if (!this.SkipWriting)
			{
				this.InterceptException(delegate
				{
					WriterValidationUtils.ValidateEntityReferenceLink(entityReferenceLink);
					this.WriteEntityReferenceInNavigationLinkContent((ODataNavigationLink)this.CurrentScope.Item, entityReferenceLink);
				});
			}
		}

		/// <summary>
		/// Verifies that calling Flush is valid.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		// Token: 0x06000D0D RID: 3341 RVA: 0x0002D40A File Offset: 0x0002B60A
		private void VerifyCanFlush(bool synchronousCall)
		{
			this.VerifyNotDisposed();
			this.VerifyCallAllowed(synchronousCall);
		}

		/// <summary>
		/// Verifies that a call is allowed to the writer.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		// Token: 0x06000D0E RID: 3342 RVA: 0x0002D419 File Offset: 0x0002B619
		private void VerifyCallAllowed(bool synchronousCall)
		{
			if (synchronousCall)
			{
				if (!this.outputContext.Synchronous)
				{
					throw new ODataException(Strings.ODataWriterCore_SyncCallOnAsyncWriter);
				}
			}
			else if (this.outputContext.Synchronous)
			{
				throw new ODataException(Strings.ODataWriterCore_AsyncCallOnSyncWriter);
			}
		}

		/// <summary>
		/// Enters the 'ExceptionThrown' state and then throws an ODataException with the specified error message.
		/// </summary>
		/// <param name="errorMessage">The error message for the exception.</param>
		/// <param name="item">The OData item to associate with the 'ExceptionThrown' state.</param>
		// Token: 0x06000D0F RID: 3343 RVA: 0x0002D44E File Offset: 0x0002B64E
		private void ThrowODataException(string errorMessage, ODataItem item)
		{
			this.EnterScope(ODataWriterCore.WriterState.Error, item);
			throw new ODataException(errorMessage);
		}

		/// <summary>
		/// Checks whether we are currently writing the first top-level element; if so call StartPayload
		/// </summary>
		// Token: 0x06000D10 RID: 3344 RVA: 0x0002D45E File Offset: 0x0002B65E
		private void StartPayloadInStartState()
		{
			if (this.State == ODataWriterCore.WriterState.Start)
			{
				this.InterceptException(new Action(this.StartPayload));
			}
		}

		/// <summary>
		/// Checks whether we are currently writing a navigation link and switches to NavigationLinkWithContent state if we do.
		/// </summary>
		/// <param name="contentPayloadKind">
		/// What kind of payload kind is being written as the content of a navigation link.
		/// Only Feed, Entry or EntityRefernceLink are allowed.
		/// </param>
		// Token: 0x06000D11 RID: 3345 RVA: 0x0002D594 File Offset: 0x0002B794
		private void CheckForNavigationLinkWithContent(ODataPayloadKind contentPayloadKind)
		{
			ODataWriterCore.Scope currentScope = this.CurrentScope;
			if (currentScope.State == ODataWriterCore.WriterState.NavigationLink || currentScope.State == ODataWriterCore.WriterState.NavigationLinkWithContent)
			{
				ODataNavigationLink currentNavigationLink = (ODataNavigationLink)currentScope.Item;
				this.InterceptException(delegate
				{
					IEdmNavigationProperty edmNavigationProperty = WriterValidationUtils.ValidateNavigationLink(currentNavigationLink, this.ParentEntryEntityType, new ODataPayloadKind?(contentPayloadKind), this.outputContext.MessageWriterSettings.UndeclaredPropertyBehaviorKinds);
					if (edmNavigationProperty != null)
					{
						this.CurrentScope.EntityType = edmNavigationProperty.ToEntityType();
						IEdmEntitySet parentEntryEntitySet = this.ParentEntryEntitySet;
						this.CurrentScope.EntitySet = ((parentEntryEntitySet == null) ? null : parentEntryEntitySet.FindNavigationTarget(edmNavigationProperty));
					}
				});
				if (currentScope.State == ODataWriterCore.WriterState.NavigationLinkWithContent)
				{
					if (this.outputContext.WritingResponse || currentNavigationLink.IsCollection != true)
					{
						this.ThrowODataException(Strings.ODataWriterCore_MultipleItemsInNavigationLinkContent, currentNavigationLink);
						return;
					}
				}
				else
				{
					this.PromoteNavigationLinkScope();
					if (!this.SkipWriting)
					{
						this.InterceptException(delegate
						{
							this.DuplicatePropertyNamesChecker.CheckForDuplicatePropertyNames(currentNavigationLink, contentPayloadKind != ODataPayloadKind.EntityReferenceLink, new bool?(contentPayloadKind == ODataPayloadKind.Feed));
							this.StartNavigationLinkWithContent(currentNavigationLink);
						});
						return;
					}
				}
			}
			else if (contentPayloadKind == ODataPayloadKind.EntityReferenceLink)
			{
				this.ThrowODataException(Strings.ODataWriterCore_EntityReferenceLinkWithoutNavigationLink, null);
			}
		}

		/// <summary>
		/// Catch any exception thrown by the action passed in; in the exception case move the writer into
		/// state ExceptionThrown and then rethrow the exception.
		/// </summary>
		/// <param name="action">The action to execute.</param>
		// Token: 0x06000D12 RID: 3346 RVA: 0x0002D68C File Offset: 0x0002B88C
		private void InterceptException(Action action)
		{
			try
			{
				action();
			}
			catch
			{
				if (!ODataWriterCore.IsErrorState(this.State))
				{
					this.EnterScope(ODataWriterCore.WriterState.Error, this.CurrentScope.Item);
				}
				throw;
			}
		}

		/// <summary>
		/// Increments the nested entry count by one and fails if the new value exceeds the maxiumum nested entry depth limit.
		/// </summary>
		// Token: 0x06000D13 RID: 3347 RVA: 0x0002D6D4 File Offset: 0x0002B8D4
		private void IncreaseEntryDepth()
		{
			this.currentEntryDepth++;
			if (this.currentEntryDepth > this.outputContext.MessageWriterSettings.MessageQuotas.MaxNestingDepth)
			{
				this.ThrowODataException(Strings.ValidationUtils_MaxDepthOfNestedEntriesExceeded(this.outputContext.MessageWriterSettings.MessageQuotas.MaxNestingDepth), null);
			}
		}

		/// <summary>
		/// Decrements the nested entry count by one.
		/// </summary>
		// Token: 0x06000D14 RID: 3348 RVA: 0x0002D732 File Offset: 0x0002B932
		private void DecreaseEntryDepth()
		{
			this.currentEntryDepth--;
		}

		/// <summary>
		/// Enter a new writer scope; verifies that the transition from the current state into new state is valid
		/// and attaches the item to the new scope.
		/// </summary>
		/// <param name="newState">The writer state to transition into.</param>
		/// <param name="item">The item to associate with the new scope.</param>
		// Token: 0x06000D15 RID: 3349 RVA: 0x0002D760 File Offset: 0x0002B960
		private void EnterScope(ODataWriterCore.WriterState newState, ODataItem item)
		{
			this.InterceptException(delegate
			{
				this.ValidateTransition(newState);
			});
			bool flag = this.SkipWriting;
			ODataWriterCore.Scope currentScope = this.CurrentScope;
			IEdmEntitySet edmEntitySet = null;
			IEdmEntityType edmEntityType = null;
			SelectedPropertiesNode selectedPropertiesNode = currentScope.SelectedProperties;
			if (newState == ODataWriterCore.WriterState.Entry || newState == ODataWriterCore.WriterState.Feed)
			{
				edmEntitySet = currentScope.EntitySet;
				edmEntityType = currentScope.EntityType;
			}
			ODataWriterCore.WriterState state = currentScope.State;
			if (state == ODataWriterCore.WriterState.Entry && newState == ODataWriterCore.WriterState.NavigationLink)
			{
				ODataNavigationLink odataNavigationLink = (ODataNavigationLink)item;
				if (!flag)
				{
					ProjectedPropertiesAnnotation projectedPropertiesAnnotation = ODataWriterCore.GetProjectedPropertiesAnnotation(currentScope);
					flag = projectedPropertiesAnnotation.ShouldSkipProperty(odataNavigationLink.Name);
					selectedPropertiesNode = currentScope.SelectedProperties.GetSelectedPropertiesForNavigationProperty(currentScope.EntityType, odataNavigationLink.Name);
					if (this.outputContext.WritingResponse)
					{
						IEdmEntityType entityType = currentScope.EntityType;
						IEdmNavigationProperty edmNavigationProperty = WriterValidationUtils.ValidateNavigationLink(odataNavigationLink, entityType, null, this.outputContext.MessageWriterSettings.UndeclaredPropertyBehaviorKinds);
						if (edmNavigationProperty != null)
						{
							edmEntityType = edmNavigationProperty.ToEntityType();
							IEdmEntitySet entitySet = currentScope.EntitySet;
							edmEntitySet = ((entitySet == null) ? null : entitySet.FindNavigationTarget(edmNavigationProperty));
						}
					}
				}
			}
			else if (newState == ODataWriterCore.WriterState.Entry && state == ODataWriterCore.WriterState.Feed)
			{
				((ODataWriterCore.FeedScope)currentScope).EntryCount++;
			}
			this.PushScope(newState, item, edmEntitySet, edmEntityType, flag, selectedPropertiesNode);
		}

		/// <summary>
		/// Leave the current writer scope and return to the previous scope. 
		/// When reaching the top-level replace the 'Started' scope with a 'Completed' scope.
		/// </summary>
		/// <remarks>Note that this method is never called once an error has been written or a fatal exception has been thrown.</remarks>
		// Token: 0x06000D16 RID: 3350 RVA: 0x0002D8C8 File Offset: 0x0002BAC8
		private void LeaveScope()
		{
			this.scopes.Pop();
			if (this.scopes.Count == 1)
			{
				ODataWriterCore.Scope scope = this.scopes.Pop();
				this.PushScope(ODataWriterCore.WriterState.Completed, null, scope.EntitySet, scope.EntityType, false, scope.SelectedProperties);
				this.InterceptException(new Action(this.EndPayload));
			}
		}

		/// <summary>
		/// Promotes the current navigation link scope to a navigation link scope with content.
		/// </summary>
		// Token: 0x06000D17 RID: 3351 RVA: 0x0002D92C File Offset: 0x0002BB2C
		private void PromoteNavigationLinkScope()
		{
			this.ValidateTransition(ODataWriterCore.WriterState.NavigationLinkWithContent);
			ODataWriterCore.NavigationLinkScope navigationLinkScope = (ODataWriterCore.NavigationLinkScope)this.scopes.Pop();
			ODataWriterCore.NavigationLinkScope navigationLinkScope2 = navigationLinkScope.Clone(ODataWriterCore.WriterState.NavigationLinkWithContent);
			this.scopes.Push(navigationLinkScope2);
		}

		/// <summary>
		/// Verify that the transition from the current state into new state is valid .
		/// </summary>
		/// <param name="newState">The new writer state to transition into.</param>
		// Token: 0x06000D18 RID: 3352 RVA: 0x0002D968 File Offset: 0x0002BB68
		private void ValidateTransition(ODataWriterCore.WriterState newState)
		{
			if (!ODataWriterCore.IsErrorState(this.State) && ODataWriterCore.IsErrorState(newState))
			{
				return;
			}
			switch (this.State)
			{
			case ODataWriterCore.WriterState.Start:
				if (newState != ODataWriterCore.WriterState.Feed && newState != ODataWriterCore.WriterState.Entry)
				{
					throw new ODataException(Strings.ODataWriterCore_InvalidTransitionFromStart(this.State.ToString(), newState.ToString()));
				}
				if (newState == ODataWriterCore.WriterState.Feed && !this.writingFeed)
				{
					throw new ODataException(Strings.ODataWriterCore_CannotWriteTopLevelFeedWithEntryWriter);
				}
				if (newState == ODataWriterCore.WriterState.Entry && this.writingFeed)
				{
					throw new ODataException(Strings.ODataWriterCore_CannotWriteTopLevelEntryWithFeedWriter);
				}
				break;
			case ODataWriterCore.WriterState.Entry:
				if (this.CurrentScope.Item == null)
				{
					throw new ODataException(Strings.ODataWriterCore_InvalidTransitionFromNullEntry(this.State.ToString(), newState.ToString()));
				}
				if (newState != ODataWriterCore.WriterState.NavigationLink)
				{
					throw new ODataException(Strings.ODataWriterCore_InvalidTransitionFromEntry(this.State.ToString(), newState.ToString()));
				}
				break;
			case ODataWriterCore.WriterState.Feed:
				if (newState != ODataWriterCore.WriterState.Entry)
				{
					throw new ODataException(Strings.ODataWriterCore_InvalidTransitionFromFeed(this.State.ToString(), newState.ToString()));
				}
				break;
			case ODataWriterCore.WriterState.NavigationLink:
				if (newState != ODataWriterCore.WriterState.NavigationLinkWithContent)
				{
					throw new ODataException(Strings.ODataWriterCore_InvalidStateTransition(this.State.ToString(), newState.ToString()));
				}
				break;
			case ODataWriterCore.WriterState.NavigationLinkWithContent:
				if (newState != ODataWriterCore.WriterState.Feed && newState != ODataWriterCore.WriterState.Entry)
				{
					throw new ODataException(Strings.ODataWriterCore_InvalidTransitionFromExpandedLink(this.State.ToString(), newState.ToString()));
				}
				break;
			case ODataWriterCore.WriterState.Completed:
				throw new ODataException(Strings.ODataWriterCore_InvalidTransitionFromCompleted(this.State.ToString(), newState.ToString()));
			case ODataWriterCore.WriterState.Error:
				if (newState != ODataWriterCore.WriterState.Error)
				{
					throw new ODataException(Strings.ODataWriterCore_InvalidTransitionFromError(this.State.ToString(), newState.ToString()));
				}
				break;
			default:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataWriterCore_ValidateTransition_UnreachableCodePath));
			}
		}

		/// <summary>
		/// Create a new writer scope.
		/// </summary>
		/// <param name="state">The writer state of the scope to create.</param>
		/// <param name="item">The item attached to the scope to create.</param>
		/// <param name="entitySet">The entity set we are going to write entities for.</param>
		/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
		/// <param name="skipWriting">true if the content of the scope to create should not be written.</param>
		/// <param name="selectedProperties">The selected properties of this scope.</param>
		// Token: 0x06000D19 RID: 3353 RVA: 0x0002DB6C File Offset: 0x0002BD6C
		private void PushScope(ODataWriterCore.WriterState state, ODataItem item, IEdmEntitySet entitySet, IEdmEntityType entityType, bool skipWriting, SelectedPropertiesNode selectedProperties)
		{
			ODataWriterCore.Scope scope;
			switch (state)
			{
			case ODataWriterCore.WriterState.Start:
			case ODataWriterCore.WriterState.Completed:
			case ODataWriterCore.WriterState.Error:
				scope = new ODataWriterCore.Scope(state, item, entitySet, entityType, skipWriting, selectedProperties);
				break;
			case ODataWriterCore.WriterState.Entry:
				scope = this.CreateEntryScope((ODataEntry)item, entitySet, entityType, skipWriting, selectedProperties);
				break;
			case ODataWriterCore.WriterState.Feed:
				scope = this.CreateFeedScope((ODataFeed)item, entitySet, entityType, skipWriting, selectedProperties);
				break;
			case ODataWriterCore.WriterState.NavigationLink:
			case ODataWriterCore.WriterState.NavigationLinkWithContent:
				scope = this.CreateNavigationLinkScope(state, (ODataNavigationLink)item, entitySet, entityType, skipWriting, selectedProperties);
				break;
			default:
			{
				string text = Strings.General_InternalError(InternalErrorCodes.ODataWriterCore_Scope_Create_UnreachableCodePath);
				throw new ODataException(text);
			}
			}
			this.scopes.Push(scope);
		}

		/// <summary>The output context to write to.</summary>
		// Token: 0x04000451 RID: 1105
		private readonly ODataOutputContext outputContext;

		/// <summary>True if the writer was created for writing a feed; false when it was created for writing an entry.</summary>
		// Token: 0x04000452 RID: 1106
		private readonly bool writingFeed;

		/// <summary>Stack of writer scopes to keep track of the current context of the writer.</summary>
		// Token: 0x04000453 RID: 1107
		private readonly ODataWriterCore.ScopeStack scopes = new ODataWriterCore.ScopeStack();

		/// <summary>
		/// The <see cref="T:Microsoft.Data.OData.FeedWithoutExpectedTypeValidator" /> to use for entries in this feed.
		/// Only applies when writing a top-level feed; otherwise null.
		/// </summary>
		// Token: 0x04000454 RID: 1108
		private readonly FeedWithoutExpectedTypeValidator feedValidator;

		/// <summary>The number of entries which have been started but not yet ended.</summary>
		// Token: 0x04000455 RID: 1109
		private int currentEntryDepth;

		/// <summary>
		/// An enumeration representing the current state of the writer.
		/// </summary>
		// Token: 0x020001A6 RID: 422
		internal enum WriterState
		{
			/// <summary>The writer is at the start; nothing has been written yet.</summary>
			// Token: 0x04000457 RID: 1111
			Start,
			/// <summary>The writer is currently writing an entry.</summary>
			// Token: 0x04000458 RID: 1112
			Entry,
			/// <summary>The writer is currently writing a feed.</summary>
			// Token: 0x04000459 RID: 1113
			Feed,
			/// <summary>The writer is currently writing a navigation link (possibly an expanded link but we don't know yet).</summary>
			/// <remarks>
			/// This state is used when a navigation link was started but we didn't see any children for it yet.
			/// </remarks>
			// Token: 0x0400045A RID: 1114
			NavigationLink,
			/// <summary>The writer is currently writing a navigation link with content.</summary>
			/// <remarks>
			/// This state is used when a navigation link with either an entity reference link or expanded feed/entry was written.
			/// </remarks>
			// Token: 0x0400045B RID: 1115
			NavigationLinkWithContent,
			/// <summary>The writer has completed; nothing can be written anymore.</summary>
			// Token: 0x0400045C RID: 1116
			Completed,
			/// <summary>The writer is in error state; nothing can be written anymore.</summary>
			// Token: 0x0400045D RID: 1117
			Error
		}

		/// <summary>
		/// Lightweight wrapper for the stack of scopes which exposes a few helper properties for getting parent scopes.
		/// </summary>
		// Token: 0x020001A7 RID: 423
		internal sealed class ScopeStack
		{
			/// <summary>
			/// Initializes a new instance of the <see cref="T:Microsoft.Data.OData.ODataWriterCore.ScopeStack" /> class.
			/// </summary>
			// Token: 0x06000D1D RID: 3357 RVA: 0x0002DC12 File Offset: 0x0002BE12
			internal ScopeStack()
			{
			}

			/// <summary>
			/// Gets the count of items in the stack.
			/// </summary>
			// Token: 0x170002CD RID: 717
			// (get) Token: 0x06000D1E RID: 3358 RVA: 0x0002DC25 File Offset: 0x0002BE25
			internal int Count
			{
				get
				{
					return this.scopes.Count;
				}
			}

			/// <summary>
			/// Gets the scope below the current scope on top of the stack.
			/// </summary>
			// Token: 0x170002CE RID: 718
			// (get) Token: 0x06000D1F RID: 3359 RVA: 0x0002DC34 File Offset: 0x0002BE34
			internal ODataWriterCore.Scope Parent
			{
				get
				{
					ODataWriterCore.Scope scope = this.scopes.Pop();
					ODataWriterCore.Scope scope2 = this.scopes.Peek();
					this.scopes.Push(scope);
					return scope2;
				}
			}

			/// <summary>
			/// Gets the scope below the parent of the current scope on top of the stack.
			/// </summary>
			// Token: 0x170002CF RID: 719
			// (get) Token: 0x06000D20 RID: 3360 RVA: 0x0002DC68 File Offset: 0x0002BE68
			internal ODataWriterCore.Scope ParentOfParent
			{
				get
				{
					ODataWriterCore.Scope scope = this.scopes.Pop();
					ODataWriterCore.Scope scope2 = this.scopes.Pop();
					ODataWriterCore.Scope scope3 = this.scopes.Peek();
					this.scopes.Push(scope2);
					this.scopes.Push(scope);
					return scope3;
				}
			}

			/// <summary>
			/// Gets the scope below the current scope on top of the stack or null if there is only one item on the stack or the stack is empty.
			/// </summary>
			// Token: 0x170002D0 RID: 720
			// (get) Token: 0x06000D21 RID: 3361 RVA: 0x0002DCB2 File Offset: 0x0002BEB2
			internal ODataWriterCore.Scope ParentOrNull
			{
				get
				{
					if (this.Count != 0)
					{
						return this.Parent;
					}
					return null;
				}
			}

			/// <summary>
			/// Pushes the specified scope onto the stack.
			/// </summary>
			/// <param name="scope">The scope.</param>
			// Token: 0x06000D22 RID: 3362 RVA: 0x0002DCC4 File Offset: 0x0002BEC4
			internal void Push(ODataWriterCore.Scope scope)
			{
				this.scopes.Push(scope);
			}

			/// <summary>
			/// Pops the current scope off the stack.
			/// </summary>
			/// <returns>The popped scope.</returns>
			// Token: 0x06000D23 RID: 3363 RVA: 0x0002DCD2 File Offset: 0x0002BED2
			internal ODataWriterCore.Scope Pop()
			{
				return this.scopes.Pop();
			}

			/// <summary>
			/// Peeks at the current scope on the top of the stack.
			/// </summary>
			/// <returns>The current scope at the top of the stack.</returns>
			// Token: 0x06000D24 RID: 3364 RVA: 0x0002DCDF File Offset: 0x0002BEDF
			internal ODataWriterCore.Scope Peek()
			{
				return this.scopes.Peek();
			}

			/// <summary>
			/// Use a list to store the scopes instead of a true stack so that parent/grandparent lookups will be fast.
			/// </summary>
			// Token: 0x0400045E RID: 1118
			private readonly Stack<ODataWriterCore.Scope> scopes = new Stack<ODataWriterCore.Scope>();
		}

		/// <summary>
		/// A writer scope; keeping track of the current writer state and an item associated with this state.
		/// </summary>
		// Token: 0x020001A8 RID: 424
		internal class Scope
		{
			/// <summary>
			/// Constructor creating a new writer scope.
			/// </summary>
			/// <param name="state">The writer state of this scope.</param>
			/// <param name="item">The item attached to this scope.</param>
			/// <param name="entitySet">The entity set we are going to write entities for.</param>
			/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
			/// <param name="skipWriting">true if the content of this scope should not be written.</param>
			/// <param name="selectedProperties">The selected properties of this scope.</param>
			// Token: 0x06000D25 RID: 3365 RVA: 0x0002DCEC File Offset: 0x0002BEEC
			internal Scope(ODataWriterCore.WriterState state, ODataItem item, IEdmEntitySet entitySet, IEdmEntityType entityType, bool skipWriting, SelectedPropertiesNode selectedProperties)
			{
				this.state = state;
				this.item = item;
				this.entityType = entityType;
				this.entitySet = entitySet;
				this.skipWriting = skipWriting;
				this.selectedProperties = selectedProperties;
			}

			/// <summary>
			/// The entity type for the entries in the feed to be written (or null if the entity set base type should be used).
			/// </summary>
			// Token: 0x170002D1 RID: 721
			// (get) Token: 0x06000D26 RID: 3366 RVA: 0x0002DD21 File Offset: 0x0002BF21
			// (set) Token: 0x06000D27 RID: 3367 RVA: 0x0002DD29 File Offset: 0x0002BF29
			public IEdmEntityType EntityType
			{
				get
				{
					return this.entityType;
				}
				set
				{
					this.entityType = value;
				}
			}

			/// <summary>
			/// The writer state of this scope.
			/// </summary>
			// Token: 0x170002D2 RID: 722
			// (get) Token: 0x06000D28 RID: 3368 RVA: 0x0002DD32 File Offset: 0x0002BF32
			internal ODataWriterCore.WriterState State
			{
				get
				{
					return this.state;
				}
			}

			/// <summary>
			/// The item attached to this scope.
			/// </summary>
			// Token: 0x170002D3 RID: 723
			// (get) Token: 0x06000D29 RID: 3369 RVA: 0x0002DD3A File Offset: 0x0002BF3A
			internal ODataItem Item
			{
				get
				{
					return this.item;
				}
			}

			/// <summary>The entity set we are going to write entities for.</summary>
			// Token: 0x170002D4 RID: 724
			// (get) Token: 0x06000D2A RID: 3370 RVA: 0x0002DD42 File Offset: 0x0002BF42
			// (set) Token: 0x06000D2B RID: 3371 RVA: 0x0002DD4A File Offset: 0x0002BF4A
			internal IEdmEntitySet EntitySet
			{
				get
				{
					return this.entitySet;
				}
				set
				{
					this.entitySet = value;
				}
			}

			/// <summary>The selected properties for the current scope.</summary>
			// Token: 0x170002D5 RID: 725
			// (get) Token: 0x06000D2C RID: 3372 RVA: 0x0002DD53 File Offset: 0x0002BF53
			internal SelectedPropertiesNode SelectedProperties
			{
				get
				{
					return this.selectedProperties;
				}
			}

			/// <summary>
			/// Set to true if the content of this scope should not be written.
			/// </summary>
			// Token: 0x170002D6 RID: 726
			// (get) Token: 0x06000D2D RID: 3373 RVA: 0x0002DD5B File Offset: 0x0002BF5B
			internal bool SkipWriting
			{
				get
				{
					return this.skipWriting;
				}
			}

			/// <summary>The writer state of this scope.</summary>
			// Token: 0x0400045F RID: 1119
			private readonly ODataWriterCore.WriterState state;

			/// <summary>The item attached to this scope.</summary>
			// Token: 0x04000460 RID: 1120
			private readonly ODataItem item;

			/// <summary>Set to true if the content of the scope should not be written.</summary>
			/// <remarks>This is used when writing navigation links which were not projected on the owning entry.</remarks>
			// Token: 0x04000461 RID: 1121
			private readonly bool skipWriting;

			/// <summary>The selected properties for the current scope.</summary>
			// Token: 0x04000462 RID: 1122
			private readonly SelectedPropertiesNode selectedProperties;

			/// <summary>The entity set we are going to write entities for.</summary>
			// Token: 0x04000463 RID: 1123
			private IEdmEntitySet entitySet;

			/// <summary>The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</summary>
			// Token: 0x04000464 RID: 1124
			private IEdmEntityType entityType;
		}

		/// <summary>
		/// A scope for an feed.
		/// </summary>
		// Token: 0x020001A9 RID: 425
		internal abstract class FeedScope : ODataWriterCore.Scope
		{
			/// <summary>
			/// Constructor to create a new feed scope.
			/// </summary>
			/// <param name="feed">The feed for the new scope.</param>
			/// <param name="entitySet">The entity set we are going to write entities for.</param>
			/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
			/// <param name="skipWriting">true if the content of the scope to create should not be written.</param>
			/// <param name="selectedProperties">The selected properties of this scope.</param>
			// Token: 0x06000D2E RID: 3374 RVA: 0x0002DD63 File Offset: 0x0002BF63
			internal FeedScope(ODataFeed feed, IEdmEntitySet entitySet, IEdmEntityType entityType, bool skipWriting, SelectedPropertiesNode selectedProperties)
				: base(ODataWriterCore.WriterState.Feed, feed, entitySet, entityType, skipWriting, selectedProperties)
			{
				this.serializationInfo = feed.SerializationInfo;
			}

			/// <summary>
			/// The number of entries in this feed seen so far.
			/// </summary>
			// Token: 0x170002D7 RID: 727
			// (get) Token: 0x06000D2F RID: 3375 RVA: 0x0002DD7F File Offset: 0x0002BF7F
			// (set) Token: 0x06000D30 RID: 3376 RVA: 0x0002DD87 File Offset: 0x0002BF87
			internal int EntryCount
			{
				get
				{
					return this.entryCount;
				}
				set
				{
					this.entryCount = value;
				}
			}

			/// <summary>
			/// Tracks the write status of the annotations.
			/// </summary>
			// Token: 0x170002D8 RID: 728
			// (get) Token: 0x06000D31 RID: 3377 RVA: 0x0002DD90 File Offset: 0x0002BF90
			internal InstanceAnnotationWriteTracker InstanceAnnotationWriteTracker
			{
				get
				{
					if (this.instanceAnnotationWriteTracker == null)
					{
						this.instanceAnnotationWriteTracker = new InstanceAnnotationWriteTracker();
					}
					return this.instanceAnnotationWriteTracker;
				}
			}

			/// <summary>
			/// Gets or creates the type context to answer basic questions regarding the type info of the entry.
			/// </summary>
			/// <param name="model">The Edm model to use.</param>
			/// <param name="writingResponse">True if writing a response payload, false otherwise.</param>
			/// <returns>The type context to answer basic questions regarding the type info of the entry.</returns>
			// Token: 0x06000D32 RID: 3378 RVA: 0x0002DDAB File Offset: 0x0002BFAB
			internal ODataFeedAndEntryTypeContext GetOrCreateTypeContext(IEdmModel model, bool writingResponse)
			{
				if (this.typeContext == null)
				{
					this.typeContext = ODataFeedAndEntryTypeContext.Create(this.serializationInfo, base.EntitySet, EdmTypeWriterResolver.Instance.GetElementType(base.EntitySet), base.EntityType, model, writingResponse);
				}
				return this.typeContext;
			}

			/// <summary>The serialization info for the current feed.</summary>
			// Token: 0x04000465 RID: 1125
			private readonly ODataFeedAndEntrySerializationInfo serializationInfo;

			/// <summary>The number of entries in this feed seen so far.</summary>
			// Token: 0x04000466 RID: 1126
			private int entryCount;

			/// <summary>Maintains the write status for each annotation using its key.</summary>
			// Token: 0x04000467 RID: 1127
			private InstanceAnnotationWriteTracker instanceAnnotationWriteTracker;

			/// <summary>The type context to answer basic questions regarding the type info of the entry.</summary>
			// Token: 0x04000468 RID: 1128
			private ODataFeedAndEntryTypeContext typeContext;
		}

		/// <summary>
		/// A scope for an entry.
		/// </summary>
		// Token: 0x020001AA RID: 426
		internal class EntryScope : ODataWriterCore.Scope
		{
			/// <summary>
			/// Constructor to create a new entry scope.
			/// </summary>
			/// <param name="entry">The entry for the new scope.</param>
			/// <param name="serializationInfo">The serialization info for the current entry.</param>
			/// <param name="entitySet">The entity set we are going to write entities for.</param>
			/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
			/// <param name="skipWriting">true if the content of the scope to create should not be written.</param>
			/// <param name="writingResponse">true if we are writing a response, false if it's a request.</param>
			/// <param name="writerBehavior">The <see cref="T:Microsoft.Data.OData.ODataWriterBehavior" /> instance controlling the behavior of the writer.</param>
			/// <param name="selectedProperties">The selected properties of this scope.</param>
			// Token: 0x06000D33 RID: 3379 RVA: 0x0002DDEA File Offset: 0x0002BFEA
			internal EntryScope(ODataEntry entry, ODataFeedAndEntrySerializationInfo serializationInfo, IEdmEntitySet entitySet, IEdmEntityType entityType, bool skipWriting, bool writingResponse, ODataWriterBehavior writerBehavior, SelectedPropertiesNode selectedProperties)
				: base(ODataWriterCore.WriterState.Entry, entry, entitySet, entityType, skipWriting, selectedProperties)
			{
				if (entry != null)
				{
					this.duplicatePropertyNamesChecker = new DuplicatePropertyNamesChecker(writerBehavior.AllowDuplicatePropertyNames, writingResponse);
					this.odataEntryTypeName = entry.TypeName;
				}
				this.serializationInfo = serializationInfo;
			}

			/// <summary>
			/// The entity type which was derived from the model, i.e. the expected entity type, which may be either the same as entity type or its base type.
			/// For example, if we are writing a feed of Customers and the current entry is of DerivedCustomer, this.EntityTypeFromMetadata would be Customer and this.EntityType would be DerivedCustomer.
			/// </summary>
			// Token: 0x170002D9 RID: 729
			// (get) Token: 0x06000D34 RID: 3380 RVA: 0x0002DE25 File Offset: 0x0002C025
			// (set) Token: 0x06000D35 RID: 3381 RVA: 0x0002DE2D File Offset: 0x0002C02D
			public IEdmEntityType EntityTypeFromMetadata
			{
				get
				{
					return this.entityTypeFromMetadata;
				}
				internal set
				{
					this.entityTypeFromMetadata = value;
				}
			}

			/// <summary>
			/// The serialization info for the current entry.
			/// </summary>
			// Token: 0x170002DA RID: 730
			// (get) Token: 0x06000D36 RID: 3382 RVA: 0x0002DE36 File Offset: 0x0002C036
			public ODataFeedAndEntrySerializationInfo SerializationInfo
			{
				get
				{
					return this.serializationInfo;
				}
			}

			/// <summary>
			/// Checker to detect duplicate property names.
			/// </summary>
			// Token: 0x170002DB RID: 731
			// (get) Token: 0x06000D37 RID: 3383 RVA: 0x0002DE3E File Offset: 0x0002C03E
			internal DuplicatePropertyNamesChecker DuplicatePropertyNamesChecker
			{
				get
				{
					return this.duplicatePropertyNamesChecker;
				}
			}

			/// <summary>
			/// Tracks the write status of the annotations.
			/// </summary>
			// Token: 0x170002DC RID: 732
			// (get) Token: 0x06000D38 RID: 3384 RVA: 0x0002DE46 File Offset: 0x0002C046
			internal InstanceAnnotationWriteTracker InstanceAnnotationWriteTracker
			{
				get
				{
					if (this.instanceAnnotationWriteTracker == null)
					{
						this.instanceAnnotationWriteTracker = new InstanceAnnotationWriteTracker();
					}
					return this.instanceAnnotationWriteTracker;
				}
			}

			/// <summary>
			/// Gets or creates the type context to answer basic questions regarding the type info of the entry.
			/// </summary>
			/// <param name="model">The Edm model to use.</param>
			/// <param name="writingResponse">True if writing a response payload, false otherwise.</param>
			/// <returns>The type context to answer basic questions regarding the type info of the entry.</returns>
			// Token: 0x06000D39 RID: 3385 RVA: 0x0002DE61 File Offset: 0x0002C061
			public ODataFeedAndEntryTypeContext GetOrCreateTypeContext(IEdmModel model, bool writingResponse)
			{
				if (this.typeContext == null)
				{
					this.typeContext = ODataFeedAndEntryTypeContext.Create(this.serializationInfo, base.EntitySet, EdmTypeWriterResolver.Instance.GetElementType(base.EntitySet), this.EntityTypeFromMetadata, model, writingResponse);
				}
				return this.typeContext;
			}

			/// <summary>Checker to detect duplicate property names.</summary>
			// Token: 0x04000469 RID: 1129
			private readonly DuplicatePropertyNamesChecker duplicatePropertyNamesChecker;

			/// <summary>The serialization info for the current entry.</summary>
			// Token: 0x0400046A RID: 1130
			private readonly ODataFeedAndEntrySerializationInfo serializationInfo;

			/// <summary>The value from ODataEntry.TypeName.</summary>
			// Token: 0x0400046B RID: 1131
			private readonly string odataEntryTypeName;

			/// <summary>The entity type which was derived from the model (may be either the same as entity type or its base type.</summary>
			// Token: 0x0400046C RID: 1132
			private IEdmEntityType entityTypeFromMetadata;

			/// <summary>The type context to answer basic questions regarding the type info of the entry.</summary>
			// Token: 0x0400046D RID: 1133
			private ODataFeedAndEntryTypeContext typeContext;

			/// <summary>Maintains the write status for each annotation using its key.</summary>
			// Token: 0x0400046E RID: 1134
			private InstanceAnnotationWriteTracker instanceAnnotationWriteTracker;
		}

		/// <summary>
		/// A scope for a navigation link.
		/// </summary>
		// Token: 0x020001AB RID: 427
		internal class NavigationLinkScope : ODataWriterCore.Scope
		{
			/// <summary>
			/// Constructor to create a new navigation link scope.
			/// </summary>
			/// <param name="writerState">The writer state for the new scope.</param>
			/// <param name="navLink">The navigation link for the new scope.</param>
			/// <param name="entitySet">The entity set we are going to write entities for.</param>
			/// <param name="entityType">The entity type for the entries in the feed to be written (or null if the entity set base type should be used).</param>
			/// <param name="skipWriting">true if the content of the scope to create should not be written.</param>
			/// <param name="selectedProperties">The selected properties of this scope.</param>
			// Token: 0x06000D3A RID: 3386 RVA: 0x0002DEA0 File Offset: 0x0002C0A0
			internal NavigationLinkScope(ODataWriterCore.WriterState writerState, ODataNavigationLink navLink, IEdmEntitySet entitySet, IEdmEntityType entityType, bool skipWriting, SelectedPropertiesNode selectedProperties)
				: base(writerState, navLink, entitySet, entityType, skipWriting, selectedProperties)
			{
			}

			/// <summary>
			/// Clones this navigation link scope and sets a new writer state.
			/// </summary>
			/// <param name="newWriterState">The <see cref="T:Microsoft.Data.OData.ODataWriterCore.WriterState" /> to set.</param>
			/// <returns>The cloned navigation link scope with the specified writer state.</returns>
			// Token: 0x06000D3B RID: 3387 RVA: 0x0002DEB1 File Offset: 0x0002C0B1
			internal virtual ODataWriterCore.NavigationLinkScope Clone(ODataWriterCore.WriterState newWriterState)
			{
				return new ODataWriterCore.NavigationLinkScope(newWriterState, (ODataNavigationLink)base.Item, base.EntitySet, base.EntityType, base.SkipWriting, base.SelectedProperties);
			}
		}
	}
}
