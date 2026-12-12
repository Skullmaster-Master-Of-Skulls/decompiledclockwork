using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Base class for OData collection readers that verifies a proper sequence of read calls on the reader.
	/// </summary>
	// Token: 0x0200014C RID: 332
	internal abstract class ODataCollectionReaderCore : ODataCollectionReader
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="inputContext">The input to read from.</param>
		/// <param name="expectedItemTypeReference">The expected type reference for the items in the collection.</param>
		/// <param name="listener">If not null, the reader will notify the implementer of the interface of relevant state changes in the reader.</param>
		// Token: 0x060008EA RID: 2282 RVA: 0x0001C810 File Offset: 0x0001AA10
		protected ODataCollectionReaderCore(ODataInputContext inputContext, IEdmTypeReference expectedItemTypeReference, IODataReaderWriterListener listener)
		{
			this.inputContext = inputContext;
			this.expectedItemTypeReference = expectedItemTypeReference;
			if (this.expectedItemTypeReference == null)
			{
				this.collectionValidator = new CollectionWithoutExpectedTypeValidator(null);
			}
			this.listener = listener;
			this.EnterScope(ODataCollectionReaderState.Start, null);
		}

		/// <summary>
		/// The current state of the reader.
		/// </summary>
		// Token: 0x17000220 RID: 544
		// (get) Token: 0x060008EB RID: 2283 RVA: 0x0001C85F File Offset: 0x0001AA5F
		public sealed override ODataCollectionReaderState State
		{
			get
			{
				this.inputContext.VerifyNotDisposed();
				return this.scopes.Peek().State;
			}
		}

		/// <summary>
		/// The most recent item that has been read.
		/// </summary>
		// Token: 0x17000221 RID: 545
		// (get) Token: 0x060008EC RID: 2284 RVA: 0x0001C87C File Offset: 0x0001AA7C
		public sealed override object Item
		{
			get
			{
				this.inputContext.VerifyNotDisposed();
				return this.scopes.Peek().Item;
			}
		}

		/// <summary>
		/// The state of the collection element - empty or non-empty.
		/// </summary>
		/// <remarks>
		/// Only used by ATOM.
		/// </remarks>
		// Token: 0x17000222 RID: 546
		// (get) Token: 0x060008ED RID: 2285 RVA: 0x0001C899 File Offset: 0x0001AA99
		protected bool IsCollectionElementEmpty
		{
			get
			{
				return this.scopes.Peek().IsCollectionElementEmpty;
			}
		}

		/// <summary>
		/// The expected item type for the items in the collection.
		/// </summary>
		// Token: 0x17000223 RID: 547
		// (get) Token: 0x060008EE RID: 2286 RVA: 0x0001C8AB File Offset: 0x0001AAAB
		// (set) Token: 0x060008EF RID: 2287 RVA: 0x0001C8B4 File Offset: 0x0001AAB4
		protected IEdmTypeReference ExpectedItemTypeReference
		{
			get
			{
				return this.expectedItemTypeReference;
			}
			set
			{
				ExceptionUtils.CheckArgumentNotNull<IEdmTypeReference>(value, "value");
				if (this.State != ODataCollectionReaderState.Start)
				{
					throw new ODataException(Strings.ODataCollectionReaderCore_ExpectedItemTypeSetInInvalidState(this.State.ToString(), ODataCollectionReaderState.Start.ToString()));
				}
				if (this.expectedItemTypeReference != value)
				{
					this.expectedItemTypeReference = value;
					this.collectionValidator = null;
				}
			}
		}

		/// <summary>
		/// The collection validator instance if no expected item type has been specified; otherwise null.
		/// </summary>
		// Token: 0x17000224 RID: 548
		// (get) Token: 0x060008F0 RID: 2288 RVA: 0x0001C911 File Offset: 0x0001AB11
		protected CollectionWithoutExpectedTypeValidator CollectionValidator
		{
			get
			{
				return this.collectionValidator;
			}
		}

		/// <summary>
		/// Returns true if we are reading a nested payload, e.g. an entry, a feed or a collection within a parameters payload.
		/// </summary>
		// Token: 0x17000225 RID: 549
		// (get) Token: 0x060008F1 RID: 2289 RVA: 0x0001C919 File Offset: 0x0001AB19
		protected bool IsReadingNestedPayload
		{
			get
			{
				return this.listener != null;
			}
		}

		/// <summary>
		/// Reads the next item from the message payload.
		/// </summary>
		/// <returns>true if more items were read; otherwise false.</returns>
		// Token: 0x060008F2 RID: 2290 RVA: 0x0001C927 File Offset: 0x0001AB27
		public sealed override bool Read()
		{
			this.VerifyCanRead(true);
			return this.InterceptException<bool>(new Func<bool>(this.ReadSynchronously));
		}

		/// <summary>
		/// Asynchronously reads the next item from the message payload.
		/// </summary>
		/// <returns>A task that when completed indicates whether more items were read.</returns>
		// Token: 0x060008F3 RID: 2291 RVA: 0x0001C94C File Offset: 0x0001AB4C
		public sealed override Task<bool> ReadAsync()
		{
			this.VerifyCanRead(false);
			return this.ReadAsynchronously().FollowOnFaultWith<bool>(delegate(Task<bool> t)
			{
				this.EnterScope(ODataCollectionReaderState.Exception, null);
			});
		}

		/// <summary>
		/// Reads the next <see cref="T:Microsoft.Data.OData.ODataItem" /> from the message payload.
		/// </summary>
		/// <returns>true if more items were read; otherwise false.</returns>
		// Token: 0x060008F4 RID: 2292 RVA: 0x0001C96C File Offset: 0x0001AB6C
		protected bool ReadImplementation()
		{
			bool flag;
			switch (this.State)
			{
			case ODataCollectionReaderState.Start:
				flag = this.ReadAtStartImplementation();
				break;
			case ODataCollectionReaderState.CollectionStart:
				flag = this.ReadAtCollectionStartImplementation();
				break;
			case ODataCollectionReaderState.Value:
				flag = this.ReadAtValueImplementation();
				break;
			case ODataCollectionReaderState.CollectionEnd:
				flag = this.ReadAtCollectionEndImplementation();
				break;
			case ODataCollectionReaderState.Exception:
			case ODataCollectionReaderState.Completed:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataCollectionReaderCore_ReadImplementation));
			default:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataCollectionReaderCore_ReadImplementation));
			}
			return flag;
		}

		/// <summary>
		/// Implementation of the collection reader logic when in state 'Start'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		// Token: 0x060008F5 RID: 2293
		protected abstract bool ReadAtStartImplementation();

		/// <summary>
		/// Implementation of the reader logic when in state 'CollectionStart'.
		/// </summary>
		/// <returns>true if more nodes can be read from the reader; otherwise false.</returns>
		// Token: 0x060008F6 RID: 2294
		protected abstract bool ReadAtCollectionStartImplementation();

		/// <summary>
		/// Implementation of the reader logic when in state 'Value'.
		/// </summary>
		/// <returns>true if more nodes can be read from the reader; otherwise false.</returns>
		// Token: 0x060008F7 RID: 2295
		protected abstract bool ReadAtValueImplementation();

		/// <summary>
		/// Implementation of the reader logic when in state 'CollectionEnd'.
		/// </summary>
		/// <returns>Should be false since no more nodes can be read from the reader after the collection ends.</returns>
		// Token: 0x060008F8 RID: 2296
		protected abstract bool ReadAtCollectionEndImplementation();

		/// <summary>
		/// Reads the next <see cref="T:Microsoft.Data.OData.ODataItem" /> from the message payload.
		/// </summary>
		/// <returns>true if more items were read; otherwise false.</returns>
		// Token: 0x060008F9 RID: 2297 RVA: 0x0001C9E9 File Offset: 0x0001ABE9
		protected bool ReadSynchronously()
		{
			return this.ReadImplementation();
		}

		/// <summary>
		/// Asynchronously reads the next <see cref="T:Microsoft.Data.OData.ODataItem" /> from the message payload.
		/// </summary>
		/// <returns>A task that when completed indicates whether more items were read.</returns>
		// Token: 0x060008FA RID: 2298 RVA: 0x0001C9F1 File Offset: 0x0001ABF1
		protected virtual Task<bool> ReadAsynchronously()
		{
			return TaskUtils.GetTaskForSynchronousOperation<bool>(new Func<bool>(this.ReadImplementation));
		}

		/// <summary>
		/// Creates a new <see cref="T:Microsoft.Data.OData.ODataCollectionReaderCore.Scope" /> for the specified <paramref name="state" /> and
		/// with the provided <paramref name="item" /> and pushes it on the stack of scopes.
		/// </summary>
		/// <param name="state">The <see cref="T:Microsoft.Data.OData.ODataCollectionReaderState" /> to use for the new scope.</param>
		/// <param name="item">The item to attach with the state in the new scope.</param>
		// Token: 0x060008FB RID: 2299 RVA: 0x0001CA04 File Offset: 0x0001AC04
		protected void EnterScope(ODataCollectionReaderState state, object item)
		{
			this.EnterScope(state, item, false);
		}

		/// <summary>
		/// Creates a new <see cref="T:Microsoft.Data.OData.ODataCollectionReaderCore.Scope" /> for the specified <paramref name="state" /> and
		/// with the provided <paramref name="item" /> and pushes it on the stack of scopes.
		/// </summary>
		/// <param name="state">The <see cref="T:Microsoft.Data.OData.ODataCollectionReaderState" /> to use for the new scope.</param>
		/// <param name="item">The item to attach with the state in the new scope.</param>
		/// <param name="isCollectionElementEmpty">The state of the collection element - empty or not-empty.</param>
		// Token: 0x060008FC RID: 2300 RVA: 0x0001CA10 File Offset: 0x0001AC10
		protected void EnterScope(ODataCollectionReaderState state, object item, bool isCollectionElementEmpty)
		{
			if (state == ODataCollectionReaderState.Value)
			{
				ValidationUtils.ValidateCollectionItem(item, true);
			}
			this.scopes.Push(new ODataCollectionReaderCore.Scope(state, item, isCollectionElementEmpty));
			if (this.listener != null)
			{
				if (state == ODataCollectionReaderState.Exception)
				{
					this.listener.OnException();
					return;
				}
				if (state == ODataCollectionReaderState.Completed)
				{
					this.listener.OnCompleted();
				}
			}
		}

		/// <summary>
		/// Replaces the current scope with a new <see cref="T:Microsoft.Data.OData.ODataCollectionReaderCore.Scope" /> with the specified <paramref name="state" /> and
		/// the item of the current scope.
		/// </summary>
		/// <param name="state">The <see cref="T:Microsoft.Data.OData.ODataCollectionReaderState" /> to use for the new scope.</param>
		/// <param name="item">The item associated with the replacement state.</param>
		// Token: 0x060008FD RID: 2301 RVA: 0x0001CA62 File Offset: 0x0001AC62
		protected void ReplaceScope(ODataCollectionReaderState state, object item)
		{
			if (state == ODataCollectionReaderState.Value)
			{
				ValidationUtils.ValidateCollectionItem(item, true);
			}
			this.scopes.Pop();
			this.EnterScope(state, item);
		}

		/// <summary>
		/// Removes the current scope from the stack of all scopes.
		/// </summary>
		/// <param name="state">The expected state of the current scope (to be popped).</param>
		// Token: 0x060008FE RID: 2302 RVA: 0x0001CA83 File Offset: 0x0001AC83
		protected void PopScope(ODataCollectionReaderState state)
		{
			this.scopes.Pop();
		}

		/// <summary>
		/// Catch any exception thrown by the action passed in; in the exception case move the reader into
		/// state ExceptionThrown and then rethrow the exception.
		/// </summary>
		/// <typeparam name="T">The type returned from the <paramref name="action" /> to execute.</typeparam>
		/// <param name="action">The action to execute.</param>
		/// <returns>The result of executing the <paramref name="action" />.</returns>
		// Token: 0x060008FF RID: 2303 RVA: 0x0001CA94 File Offset: 0x0001AC94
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
					this.EnterScope(ODataCollectionReaderState.Exception, null);
				}
				throw;
			}
			return t;
		}

		/// <summary>
		/// Verifies that calling Read is valid.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		// Token: 0x06000900 RID: 2304 RVA: 0x0001CAD0 File Offset: 0x0001ACD0
		private void VerifyCanRead(bool synchronousCall)
		{
			this.inputContext.VerifyNotDisposed();
			this.VerifyCallAllowed(synchronousCall);
			if (this.State == ODataCollectionReaderState.Exception || this.State == ODataCollectionReaderState.Completed)
			{
				throw new ODataException(Strings.ODataCollectionReaderCore_ReadOrReadAsyncCalledInInvalidState(this.State));
			}
		}

		/// <summary>
		/// Verifies that a call is allowed to the reader.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		// Token: 0x06000901 RID: 2305 RVA: 0x0001CB0C File Offset: 0x0001AD0C
		private void VerifyCallAllowed(bool synchronousCall)
		{
			if (synchronousCall)
			{
				this.VerifySynchronousCallAllowed();
				return;
			}
			this.VerifyAsynchronousCallAllowed();
		}

		/// <summary>
		/// Verifies that a synchronous operation is allowed on this reader.
		/// </summary>
		// Token: 0x06000902 RID: 2306 RVA: 0x0001CB1E File Offset: 0x0001AD1E
		private void VerifySynchronousCallAllowed()
		{
			if (!this.inputContext.Synchronous)
			{
				throw new ODataException(Strings.ODataCollectionReaderCore_SyncCallOnAsyncReader);
			}
		}

		/// <summary>
		/// Verifies that an asynchronous operation is allowed on this reader.
		/// </summary>
		// Token: 0x06000903 RID: 2307 RVA: 0x0001CB38 File Offset: 0x0001AD38
		private void VerifyAsynchronousCallAllowed()
		{
			if (this.inputContext.Synchronous)
			{
				throw new ODataException(Strings.ODataCollectionReaderCore_AsyncCallOnSyncReader);
			}
		}

		/// <summary>The input context to read from.</summary>
		// Token: 0x04000358 RID: 856
		private readonly ODataInputContext inputContext;

		/// <summary>Stack of reader scopes to keep track of the current context of the reader.</summary>
		// Token: 0x04000359 RID: 857
		private readonly Stack<ODataCollectionReaderCore.Scope> scopes = new Stack<ODataCollectionReaderCore.Scope>();

		/// <summary>If not null, the reader will notify the implementer of the interface of relevant state changes in the reader.</summary>
		// Token: 0x0400035A RID: 858
		private readonly IODataReaderWriterListener listener;

		/// <summary>The collection validator instance if no expected item type has been specified; otherwise null.</summary>
		// Token: 0x0400035B RID: 859
		private CollectionWithoutExpectedTypeValidator collectionValidator;

		/// <summary>The expected item type reference for the items in the collection.</summary>
		/// <remarks>If an expected type is specified the collection has to be homogeneous.</remarks>
		// Token: 0x0400035C RID: 860
		private IEdmTypeReference expectedItemTypeReference;

		/// <summary>
		/// A collection reader scope; keeping track of the current reader state and an item associated with this state.
		/// </summary>
		// Token: 0x0200014D RID: 333
		protected sealed class Scope
		{
			/// <summary>
			/// Constructor creating a new reader scope.
			/// </summary>
			/// <param name="state">The reader state of this scope.</param>
			/// <param name="item">The item attached to this scope.</param>
			// Token: 0x06000905 RID: 2309 RVA: 0x0001CB52 File Offset: 0x0001AD52
			public Scope(ODataCollectionReaderState state, object item)
				: this(state, item, false)
			{
			}

			/// <summary>
			/// Constructor creating a new reader scope.
			/// </summary>
			/// <param name="state">The reader state of this scope.</param>
			/// <param name="item">The item attached to this scope.</param>
			/// <param name="isCollectionElementEmpty">The state of the collection element - empty or not-empty</param>
			// Token: 0x06000906 RID: 2310 RVA: 0x0001CB5D File Offset: 0x0001AD5D
			public Scope(ODataCollectionReaderState state, object item, bool isCollectionElementEmpty)
			{
				this.state = state;
				this.item = item;
				this.isCollectionElementEmpty = isCollectionElementEmpty;
				bool flag = this.isCollectionElementEmpty;
			}

			/// <summary>
			/// The reader state of this scope.
			/// </summary>
			// Token: 0x17000226 RID: 550
			// (get) Token: 0x06000907 RID: 2311 RVA: 0x0001CB81 File Offset: 0x0001AD81
			public ODataCollectionReaderState State
			{
				get
				{
					return this.state;
				}
			}

			/// <summary>
			/// The item attached to this scope.
			/// </summary>
			// Token: 0x17000227 RID: 551
			// (get) Token: 0x06000908 RID: 2312 RVA: 0x0001CB89 File Offset: 0x0001AD89
			public object Item
			{
				get
				{
					return this.item;
				}
			}

			/// <summary>
			/// The state of the Collection Element - empty or non-empty.
			/// </summary>
			// Token: 0x17000228 RID: 552
			// (get) Token: 0x06000909 RID: 2313 RVA: 0x0001CB91 File Offset: 0x0001AD91
			public bool IsCollectionElementEmpty
			{
				get
				{
					return this.isCollectionElementEmpty;
				}
			}

			/// <summary>The reader state of this scope.</summary>
			// Token: 0x0400035D RID: 861
			private readonly ODataCollectionReaderState state;

			/// <summary>The item attached to this scope.</summary>
			// Token: 0x0400035E RID: 862
			private readonly object item;

			/// <summary>True, if the collection element attached to this scope is empty. False otherwise.</summary>
			// Token: 0x0400035F RID: 863
			private readonly bool isCollectionElementEmpty;
		}
	}
}
