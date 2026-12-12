using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Base class for OData readers that verifies a proper sequence of read calls on the reader.
	/// </summary>
	// Token: 0x0200015A RID: 346
	internal abstract class ODataReaderCore : ODataReader
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="inputContext">The input to read the payload from.</param>
		/// <param name="readingFeed">true if the reader is created for reading a feed; false when it is created for reading an entry.</param>
		/// <param name="listener">If not null, the reader will notify the implementer of the interface of relevant state changes in the reader.</param>
		// Token: 0x06000950 RID: 2384 RVA: 0x0001D350 File Offset: 0x0001B550
		protected ODataReaderCore(ODataInputContext inputContext, bool readingFeed, IODataReaderWriterListener listener)
		{
			this.inputContext = inputContext;
			this.readingFeed = readingFeed;
			this.listener = listener;
			this.currentEntryDepth = 0;
			if (this.readingFeed && this.inputContext.Model.IsUserModel())
			{
				this.feedValidator = new FeedWithoutExpectedTypeValidator();
			}
		}

		/// <summary>
		/// The current state of the reader.
		/// </summary>
		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000951 RID: 2385 RVA: 0x0001D3AF File Offset: 0x0001B5AF
		public sealed override ODataReaderState State
		{
			get
			{
				this.inputContext.VerifyNotDisposed();
				return this.scopes.Peek().State;
			}
		}

		/// <summary>
		/// The most recent <see cref="T:Microsoft.Data.OData.ODataItem" /> that has been read.
		/// </summary>
		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000952 RID: 2386 RVA: 0x0001D3CC File Offset: 0x0001B5CC
		public sealed override ODataItem Item
		{
			get
			{
				this.inputContext.VerifyNotDisposed();
				return this.scopes.Peek().Item;
			}
		}

		/// <summary>
		/// Returns the current item as <see cref="T:Microsoft.Data.OData.ODataEntry" />. Must only be called if the item actually is an entry.
		/// </summary>
		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000953 RID: 2387 RVA: 0x0001D3E9 File Offset: 0x0001B5E9
		protected ODataEntry CurrentEntry
		{
			get
			{
				return (ODataEntry)this.Item;
			}
		}

		/// <summary>
		/// Returns the current item as <see cref="T:Microsoft.Data.OData.ODataFeed" />. Must only be called if the item actually is a feed.
		/// </summary>
		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000954 RID: 2388 RVA: 0x0001D3F6 File Offset: 0x0001B5F6
		protected ODataFeed CurrentFeed
		{
			get
			{
				return (ODataFeed)this.Item;
			}
		}

		/// <summary>
		/// Returns the current item as <see cref="T:Microsoft.Data.OData.ODataNavigationLink" />. Must only be called if the item actually is a navigation link.
		/// </summary>
		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000955 RID: 2389 RVA: 0x0001D403 File Offset: 0x0001B603
		protected ODataNavigationLink CurrentNavigationLink
		{
			get
			{
				return (ODataNavigationLink)this.Item;
			}
		}

		/// <summary>
		/// Returns the current item as <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLink" />. Must only be called if the item actually is an entity reference link.
		/// </summary>
		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000956 RID: 2390 RVA: 0x0001D410 File Offset: 0x0001B610
		protected ODataEntityReferenceLink CurrentEntityReferenceLink
		{
			get
			{
				return (ODataEntityReferenceLink)this.Item;
			}
		}

		/// <summary>
		/// Returns the expected entity type for the current scope.
		/// </summary>
		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000957 RID: 2391 RVA: 0x0001D420 File Offset: 0x0001B620
		// (set) Token: 0x06000958 RID: 2392 RVA: 0x0001D43F File Offset: 0x0001B63F
		protected IEdmEntityType CurrentEntityType
		{
			get
			{
				return this.scopes.Peek().EntityType;
			}
			set
			{
				this.scopes.Peek().EntityType = value;
			}
		}

		/// <summary>
		/// Returns the entity set for the current scope.
		/// </summary>
		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000959 RID: 2393 RVA: 0x0001D454 File Offset: 0x0001B654
		protected IEdmEntitySet CurrentEntitySet
		{
			get
			{
				return this.scopes.Peek().EntitySet;
			}
		}

		/// <summary>
		/// Returns the current scope.
		/// </summary>
		// Token: 0x17000242 RID: 578
		// (get) Token: 0x0600095A RID: 2394 RVA: 0x0001D473 File Offset: 0x0001B673
		protected ODataReaderCore.Scope CurrentScope
		{
			get
			{
				return this.scopes.Peek();
			}
		}

		/// <summary>
		/// Returns the scope of the entity owning the current link.
		/// </summary>
		// Token: 0x17000243 RID: 579
		// (get) Token: 0x0600095B RID: 2395 RVA: 0x0001D480 File Offset: 0x0001B680
		protected ODataReaderCore.Scope LinkParentEntityScope
		{
			get
			{
				return this.scopes.Skip<ODataReaderCore.Scope>(1).First<ODataReaderCore.Scope>();
			}
		}

		/// <summary>
		/// A flag indicating whether the reader is at the top level.
		/// </summary>
		// Token: 0x17000244 RID: 580
		// (get) Token: 0x0600095C RID: 2396 RVA: 0x0001D493 File Offset: 0x0001B693
		protected bool IsTopLevel
		{
			get
			{
				return this.scopes.Count <= 2;
			}
		}

		/// <summary>
		/// If the current scope is a content of an expanded link, this returns the parent navigation link scope, otherwise null.
		/// </summary>
		// Token: 0x17000245 RID: 581
		// (get) Token: 0x0600095D RID: 2397 RVA: 0x0001D4A8 File Offset: 0x0001B6A8
		protected ODataReaderCore.Scope ExpandedLinkContentParentScope
		{
			get
			{
				ODataReaderCore.Scope scope = this.scopes.Skip<ODataReaderCore.Scope>(1).First<ODataReaderCore.Scope>();
				if (scope.State == ODataReaderState.NavigationLinkStart)
				{
					return scope;
				}
				return null;
			}
		}

		/// <summary>
		/// True if we are reading an entry or feed that is the direct content of an expanded link. Otherwise false.
		/// </summary>
		// Token: 0x17000246 RID: 582
		// (get) Token: 0x0600095E RID: 2398 RVA: 0x0001D4D3 File Offset: 0x0001B6D3
		protected bool IsExpandedLinkContent
		{
			get
			{
				return this.ExpandedLinkContentParentScope != null;
			}
		}

		/// <summary>
		/// Set to true if a feed is being read.
		/// </summary>
		// Token: 0x17000247 RID: 583
		// (get) Token: 0x0600095F RID: 2399 RVA: 0x0001D4E1 File Offset: 0x0001B6E1
		protected bool ReadingFeed
		{
			get
			{
				return this.readingFeed;
			}
		}

		/// <summary>
		/// Returns true if we are reading a nested payload, e.g. an entry or a feed within a parameters payload.
		/// </summary>
		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000960 RID: 2400 RVA: 0x0001D4E9 File Offset: 0x0001B6E9
		protected bool IsReadingNestedPayload
		{
			get
			{
				return this.listener != null;
			}
		}

		/// <summary>
		/// Validator to validate consistency of entries in top-level feeds.
		/// </summary>
		/// <remarks>We only use this for top-level feeds since we support collection validation for 
		/// feeds only when metadata is available and in these cases we already validate the 
		/// types of the entries in nested feeds.</remarks>
		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000961 RID: 2401 RVA: 0x0001D4F7 File Offset: 0x0001B6F7
		protected FeedWithoutExpectedTypeValidator CurrentFeedValidator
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
		/// Reads the next <see cref="T:Microsoft.Data.OData.ODataItem" /> from the message payload.
		/// </summary>
		/// <returns>true if more items were read; otherwise false.</returns>
		// Token: 0x06000962 RID: 2402 RVA: 0x0001D50F File Offset: 0x0001B70F
		public sealed override bool Read()
		{
			this.VerifyCanRead(true);
			return this.InterceptException<bool>(new Func<bool>(this.ReadSynchronously));
		}

		/// <summary>
		/// Asynchronously reads the next <see cref="T:Microsoft.Data.OData.ODataItem" /> from the message payload.
		/// </summary>
		/// <returns>A task that when completed indicates whether more items were read.</returns>
		// Token: 0x06000963 RID: 2403 RVA: 0x0001D53B File Offset: 0x0001B73B
		public sealed override Task<bool> ReadAsync()
		{
			this.VerifyCanRead(false);
			return this.ReadAsynchronously().FollowOnFaultWith<bool>(delegate(Task<bool> t)
			{
				this.EnterScope(new ODataReaderCore.Scope(ODataReaderState.Exception, null, null, null));
			});
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'Start'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		// Token: 0x06000964 RID: 2404
		protected abstract bool ReadAtStartImplementation();

		/// <summary>
		/// Implementation of the reader logic when in state 'FeedStart'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		// Token: 0x06000965 RID: 2405
		protected abstract bool ReadAtFeedStartImplementation();

		/// <summary>
		/// Implementation of the reader logic when in state 'FeedEnd'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		// Token: 0x06000966 RID: 2406
		protected abstract bool ReadAtFeedEndImplementation();

		/// <summary>
		/// Implementation of the reader logic when in state 'EntryStart'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		// Token: 0x06000967 RID: 2407
		protected abstract bool ReadAtEntryStartImplementation();

		/// <summary>
		/// Implementation of the reader logic when in state 'EntryEnd'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		// Token: 0x06000968 RID: 2408
		protected abstract bool ReadAtEntryEndImplementation();

		/// <summary>
		/// Implementation of the reader logic when in state 'NavigationLinkStart'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		// Token: 0x06000969 RID: 2409
		protected abstract bool ReadAtNavigationLinkStartImplementation();

		/// <summary>
		/// Implementation of the reader logic when in state 'NavigationLinkEnd'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		// Token: 0x0600096A RID: 2410
		protected abstract bool ReadAtNavigationLinkEndImplementation();

		/// <summary>
		/// Implementation of the reader logic when in state 'EntityReferenceLink'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		// Token: 0x0600096B RID: 2411
		protected abstract bool ReadAtEntityReferenceLink();

		/// <summary>
		/// Pushes the <paramref name="scope" /> on the stack of scopes.
		/// </summary>
		/// <param name="scope">The scope to enter.</param>
		// Token: 0x0600096C RID: 2412 RVA: 0x0001D55B File Offset: 0x0001B75B
		protected void EnterScope(ODataReaderCore.Scope scope)
		{
			this.scopes.Push(scope);
			if (this.listener != null)
			{
				if (scope.State == ODataReaderState.Exception)
				{
					this.listener.OnException();
					return;
				}
				if (scope.State == ODataReaderState.Completed)
				{
					this.listener.OnCompleted();
				}
			}
		}

		/// <summary>
		/// Replaces the current scope with the specified <paramref name="scope" />.
		/// </summary>
		/// <param name="scope">The scope to replace the current scope with.</param>
		// Token: 0x0600096D RID: 2413 RVA: 0x0001D59B File Offset: 0x0001B79B
		protected void ReplaceScope(ODataReaderCore.Scope scope)
		{
			this.scopes.Pop();
			this.EnterScope(scope);
		}

		/// <summary>
		/// Removes the current scope from the stack of all scopes.
		/// </summary>
		/// <param name="state">The expected state of the current scope (to be popped).</param>
		// Token: 0x0600096E RID: 2414 RVA: 0x0001D5B0 File Offset: 0x0001B7B0
		protected void PopScope(ODataReaderState state)
		{
			this.scopes.Pop();
		}

		/// <summary>
		/// Called to transition into the EntryEnd state.
		/// </summary>
		/// <param name="scope">The scope for the EntryEnd state.</param>
		// Token: 0x0600096F RID: 2415 RVA: 0x0001D5BE File Offset: 0x0001B7BE
		protected void EndEntry(ODataReaderCore.Scope scope)
		{
			this.scopes.Pop();
			this.EnterScope(scope);
		}

		/// <summary>
		/// If an entity type name is found in the payload this method is called to apply it to the current scope.
		/// This method should be called even if the type name was not found in which case a null should be passed in.
		/// The method validates that some type will be available as the current entity type after it returns (if we are parsing using metadata).
		/// </summary>
		/// <param name="entityTypeNameFromPayload">The entity type name found in the payload or null if no type was specified in the payload.</param>
		// Token: 0x06000970 RID: 2416 RVA: 0x0001D5D8 File Offset: 0x0001B7D8
		protected void ApplyEntityTypeNameFromPayload(string entityTypeNameFromPayload)
		{
			EdmTypeKind edmTypeKind;
			SerializationTypeNameAnnotation serializationTypeNameAnnotation;
			IEdmEntityTypeReference edmEntityTypeReference = (IEdmEntityTypeReference)ReaderValidationUtils.ResolvePayloadTypeNameAndComputeTargetType(EdmTypeKind.Entity, null, this.CurrentEntityType.ToTypeReference(), entityTypeNameFromPayload, this.inputContext.Model, this.inputContext.MessageReaderSettings, this.inputContext.Version, () => EdmTypeKind.Entity, out edmTypeKind, out serializationTypeNameAnnotation);
			IEdmEntityType edmEntityType = null;
			ODataEntry currentEntry = this.CurrentEntry;
			if (edmEntityTypeReference != null)
			{
				edmEntityType = edmEntityTypeReference.EntityDefinition();
				currentEntry.TypeName = edmEntityType.ODataFullName();
				if (serializationTypeNameAnnotation != null)
				{
					currentEntry.SetAnnotation<SerializationTypeNameAnnotation>(serializationTypeNameAnnotation);
				}
			}
			else if (entityTypeNameFromPayload != null)
			{
				currentEntry.TypeName = entityTypeNameFromPayload;
			}
			this.CurrentEntityType = edmEntityType;
		}

		/// <summary>
		/// Reads the next <see cref="T:Microsoft.Data.OData.ODataItem" /> from the message payload.
		/// </summary>
		/// <returns>true if more items were read; otherwise false.</returns>
		// Token: 0x06000971 RID: 2417 RVA: 0x0001D680 File Offset: 0x0001B880
		protected bool ReadSynchronously()
		{
			return this.ReadImplementation();
		}

		/// <summary>
		/// Asynchronously reads the next <see cref="T:Microsoft.Data.OData.ODataItem" /> from the message payload.
		/// </summary>
		/// <returns>A task that when completed indicates whether more items were read.</returns>
		// Token: 0x06000972 RID: 2418 RVA: 0x0001D688 File Offset: 0x0001B888
		protected virtual Task<bool> ReadAsynchronously()
		{
			return TaskUtils.GetTaskForSynchronousOperation<bool>(new Func<bool>(this.ReadImplementation));
		}

		/// <summary>
		/// Increments the nested entry count by one and fails if the new value exceeds the maxiumum nested entry depth limit.
		/// </summary>
		// Token: 0x06000973 RID: 2419 RVA: 0x0001D69C File Offset: 0x0001B89C
		protected void IncreaseEntryDepth()
		{
			this.currentEntryDepth++;
			if (this.currentEntryDepth > this.inputContext.MessageReaderSettings.MessageQuotas.MaxNestingDepth)
			{
				throw new ODataException(Strings.ValidationUtils_MaxDepthOfNestedEntriesExceeded(this.inputContext.MessageReaderSettings.MessageQuotas.MaxNestingDepth));
			}
		}

		/// <summary>
		/// Decrements the nested entry count by one.
		/// </summary>
		// Token: 0x06000974 RID: 2420 RVA: 0x0001D6F9 File Offset: 0x0001B8F9
		protected void DecreaseEntryDepth()
		{
			this.currentEntryDepth--;
		}

		/// <summary>
		/// Reads the next <see cref="T:Microsoft.Data.OData.ODataItem" /> from the message payload.
		/// </summary>
		/// <returns>true if more items were read; otherwise false.</returns>
		// Token: 0x06000975 RID: 2421 RVA: 0x0001D70C File Offset: 0x0001B90C
		private bool ReadImplementation()
		{
			bool flag;
			switch (this.State)
			{
			case ODataReaderState.Start:
				flag = this.ReadAtStartImplementation();
				break;
			case ODataReaderState.FeedStart:
				flag = this.ReadAtFeedStartImplementation();
				break;
			case ODataReaderState.FeedEnd:
				flag = this.ReadAtFeedEndImplementation();
				break;
			case ODataReaderState.EntryStart:
				this.IncreaseEntryDepth();
				flag = this.ReadAtEntryStartImplementation();
				break;
			case ODataReaderState.EntryEnd:
				this.DecreaseEntryDepth();
				flag = this.ReadAtEntryEndImplementation();
				break;
			case ODataReaderState.NavigationLinkStart:
				flag = this.ReadAtNavigationLinkStartImplementation();
				break;
			case ODataReaderState.NavigationLinkEnd:
				flag = this.ReadAtNavigationLinkEndImplementation();
				break;
			case ODataReaderState.EntityReferenceLink:
				flag = this.ReadAtEntityReferenceLink();
				break;
			case ODataReaderState.Exception:
			case ODataReaderState.Completed:
				throw new ODataException(Strings.ODataReaderCore_NoReadCallsAllowed(this.State));
			default:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataReaderCore_ReadImplementation));
			}
			if ((this.State == ODataReaderState.EntryStart || this.State == ODataReaderState.EntryEnd) && this.Item != null)
			{
				ReaderValidationUtils.ValidateEntry(this.CurrentEntry);
			}
			return flag;
		}

		/// <summary>
		/// Catch any exception thrown by the action passed in; in the exception case move the reader into
		/// state ExceptionThrown and then rethrow the exception.
		/// </summary>
		/// <typeparam name="T">The type returned from the <paramref name="action" /> to execute.</typeparam>
		/// <param name="action">The action to execute.</param>
		/// <returns>The result of executing the <paramref name="action" />.</returns>
		// Token: 0x06000976 RID: 2422 RVA: 0x0001D7F4 File Offset: 0x0001B9F4
		private T InterceptException<T>(Func<T> action)
		{
			T t;
			try
			{
				t = action();
			}
			catch (Exception ex)
			{
				if (ExceptionUtils.IsCatchableExceptionType(ex))
				{
					this.EnterScope(new ODataReaderCore.Scope(ODataReaderState.Exception, null, null, null));
				}
				throw;
			}
			return t;
		}

		/// <summary>
		/// Verifies that calling Read is valid.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		// Token: 0x06000977 RID: 2423 RVA: 0x0001D838 File Offset: 0x0001BA38
		private void VerifyCanRead(bool synchronousCall)
		{
			this.inputContext.VerifyNotDisposed();
			this.VerifyCallAllowed(synchronousCall);
			if (this.State == ODataReaderState.Exception || this.State == ODataReaderState.Completed)
			{
				throw new ODataException(Strings.ODataReaderCore_ReadOrReadAsyncCalledInInvalidState(this.State));
			}
		}

		/// <summary>
		/// Verifies that a call is allowed to the reader.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		// Token: 0x06000978 RID: 2424 RVA: 0x0001D875 File Offset: 0x0001BA75
		private void VerifyCallAllowed(bool synchronousCall)
		{
			if (synchronousCall)
			{
				if (!this.inputContext.Synchronous)
				{
					throw new ODataException(Strings.ODataReaderCore_SyncCallOnAsyncReader);
				}
			}
			else if (this.inputContext.Synchronous)
			{
				throw new ODataException(Strings.ODataReaderCore_AsyncCallOnSyncReader);
			}
		}

		/// <summary>The input to read the payload from.</summary>
		// Token: 0x04000373 RID: 883
		private readonly ODataInputContext inputContext;

		/// <summary>true if the reader was created for reading a feed; false when it was created for reading an entry.</summary>
		// Token: 0x04000374 RID: 884
		private readonly bool readingFeed;

		/// <summary>Stack of reader scopes to keep track of the current context of the reader.</summary>
		// Token: 0x04000375 RID: 885
		private readonly Stack<ODataReaderCore.Scope> scopes = new Stack<ODataReaderCore.Scope>();

		/// <summary>If not null, the reader will notify the implementer of the interface of relevant state changes in the reader.</summary>
		// Token: 0x04000376 RID: 886
		private readonly IODataReaderWriterListener listener;

		/// <summary>
		/// The <see cref="T:Microsoft.Data.OData.FeedWithoutExpectedTypeValidator" /> to use for entries in this feed.
		/// Only applies when reading a top-level feed; otherwise null.
		/// </summary>
		// Token: 0x04000377 RID: 887
		private readonly FeedWithoutExpectedTypeValidator feedValidator;

		/// <summary>The number of entries which have been started but not yet ended.</summary>
		// Token: 0x04000378 RID: 888
		private int currentEntryDepth;

		/// <summary>
		/// A reader scope; keeping track of the current reader state and an item associated with this state.
		/// </summary>
		// Token: 0x0200015B RID: 347
		protected internal class Scope
		{
			/// <summary>
			/// Constructor creating a new reader scope.
			/// </summary>
			/// <param name="state">The reader state of this scope.</param>
			/// <param name="item">The item attached to this scope.</param>
			/// <param name="entitySet">The entity set we are going to read entities for.</param>
			/// <param name="expectedEntityType">The expected entity type for the scope.</param>
			/// <remarks>The <paramref name="expectedEntityType" /> has the following meanings for given state:
			/// Start -               it's the expected base type of the top-level entry or entries in the top-level feed.
			/// FeedStart -           it's the expected base type of the entries in the feed.
			///                       note that it might be a more derived type than the base type of the entity set for the feed.
			/// EntryStart -          it's the expected base type of the entry. If the entry has no type name specified
			///                       this type will be assumed. Otherwise the specified type name must be
			///                       the expected type or a more derived type.
			/// NavigationLinkStart - it's the expected base type the entries in the expanded link (either the single entry
			///                       or entries in the expanded feed).
			/// EntityReferenceLink - it's null, no need for types on entity reference links.
			/// In all cases the specified type must be an entity type.</remarks>
			// Token: 0x0600097B RID: 2427 RVA: 0x0001D8AA File Offset: 0x0001BAAA
			internal Scope(ODataReaderState state, ODataItem item, IEdmEntitySet entitySet, IEdmEntityType expectedEntityType)
			{
				this.state = state;
				this.item = item;
				this.EntityType = expectedEntityType;
				this.EntitySet = entitySet;
			}

			/// <summary>
			/// The reader state of this scope.
			/// </summary>
			// Token: 0x1700024A RID: 586
			// (get) Token: 0x0600097C RID: 2428 RVA: 0x0001D8CF File Offset: 0x0001BACF
			internal ODataReaderState State
			{
				get
				{
					return this.state;
				}
			}

			/// <summary>
			/// The item attached to this scope.
			/// </summary>
			// Token: 0x1700024B RID: 587
			// (get) Token: 0x0600097D RID: 2429 RVA: 0x0001D8D7 File Offset: 0x0001BAD7
			internal ODataItem Item
			{
				get
				{
					return this.item;
				}
			}

			/// <summary>
			/// The entity set we are reading entries from (possibly null).
			/// </summary>
			// Token: 0x1700024C RID: 588
			// (get) Token: 0x0600097E RID: 2430 RVA: 0x0001D8DF File Offset: 0x0001BADF
			// (set) Token: 0x0600097F RID: 2431 RVA: 0x0001D8E7 File Offset: 0x0001BAE7
			internal IEdmEntitySet EntitySet { get; set; }

			/// <summary>
			/// The entity type for this scope. Can be either the expected one if the real one
			/// was not found yet, or the one specified in the payload itself (the real one).
			/// </summary>
			// Token: 0x1700024D RID: 589
			// (get) Token: 0x06000980 RID: 2432 RVA: 0x0001D8F0 File Offset: 0x0001BAF0
			// (set) Token: 0x06000981 RID: 2433 RVA: 0x0001D8F8 File Offset: 0x0001BAF8
			internal IEdmEntityType EntityType { get; set; }

			/// <summary>The reader state of this scope.</summary>
			// Token: 0x0400037A RID: 890
			private readonly ODataReaderState state;

			/// <summary>The item attached to this scope.</summary>
			// Token: 0x0400037B RID: 891
			private readonly ODataItem item;
		}
	}
}
