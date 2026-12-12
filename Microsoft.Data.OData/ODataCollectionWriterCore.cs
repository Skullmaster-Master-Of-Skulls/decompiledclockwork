using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Base class for OData collection writers that verifies a proper sequence of write calls on the writer.
	/// </summary>
	// Token: 0x02000187 RID: 391
	internal abstract class ODataCollectionWriterCore : ODataCollectionWriter, IODataOutputInStreamErrorListener
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="outputContext">The output context to write to.</param>
		/// <param name="itemTypeReference">The item type of the collection being written or null if no metadata is available.</param>
		// Token: 0x06000AF9 RID: 2809 RVA: 0x000249A7 File Offset: 0x00022BA7
		protected ODataCollectionWriterCore(ODataOutputContext outputContext, IEdmTypeReference itemTypeReference)
			: this(outputContext, itemTypeReference, null)
		{
		}

		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="outputContext">The output context to write to.</param>
		/// <param name="expectedItemType">The type reference of the expected item type or null if no expected item type exists.</param>
		/// <param name="listener">If not null, the writer will notify the implementer of the interface of relevant state changes in the writer.</param>
		// Token: 0x06000AFA RID: 2810 RVA: 0x000249B2 File Offset: 0x00022BB2
		protected ODataCollectionWriterCore(ODataOutputContext outputContext, IEdmTypeReference expectedItemType, IODataReaderWriterListener listener)
		{
			this.outputContext = outputContext;
			this.expectedItemType = expectedItemType;
			this.listener = listener;
			this.scopes.Push(new ODataCollectionWriterCore.Scope(ODataCollectionWriterCore.CollectionWriterState.Start, null));
		}

		/// <summary>
		/// The current state of the writer.
		/// </summary>
		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000AFB RID: 2811 RVA: 0x000249EC File Offset: 0x00022BEC
		protected ODataCollectionWriterCore.CollectionWriterState State
		{
			get
			{
				return this.scopes.Peek().State;
			}
		}

		/// <summary>Checker to detect duplicate property names on complex collection items.</summary>
		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000AFC RID: 2812 RVA: 0x000249FE File Offset: 0x00022BFE
		protected DuplicatePropertyNamesChecker DuplicatePropertyNamesChecker
		{
			get
			{
				if (this.duplicatePropertyNamesChecker == null)
				{
					this.duplicatePropertyNamesChecker = new DuplicatePropertyNamesChecker(this.outputContext.MessageWriterSettings.WriterBehavior.AllowDuplicatePropertyNames, this.outputContext.WritingResponse);
				}
				return this.duplicatePropertyNamesChecker;
			}
		}

		/// <summary>
		/// The collection validator instance.
		/// </summary>
		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000AFD RID: 2813 RVA: 0x00024A39 File Offset: 0x00022C39
		protected CollectionWithoutExpectedTypeValidator CollectionValidator
		{
			get
			{
				return this.collectionValidator;
			}
		}

		/// <summary>
		/// The item type of the collection being written or null if no metadata is available.
		/// </summary>
		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000AFE RID: 2814 RVA: 0x00024A41 File Offset: 0x00022C41
		protected IEdmTypeReference ItemTypeReference
		{
			get
			{
				return this.expectedItemType;
			}
		}

		/// <summary>
		/// Flushes the write buffer to the underlying stream.
		/// </summary>
		// Token: 0x06000AFF RID: 2815 RVA: 0x00024A4C File Offset: 0x00022C4C
		public sealed override void Flush()
		{
			this.VerifyCanFlush(true);
			try
			{
				this.FlushSynchronously();
			}
			catch
			{
				this.ReplaceScope(ODataCollectionWriterCore.CollectionWriterState.Error, null);
				throw;
			}
		}

		/// <summary>
		/// Asynchronously flushes the write buffer to the underlying stream.
		/// </summary>
		/// <returns>A task instance that represents the asynchronous operation.</returns>
		// Token: 0x06000B00 RID: 2816 RVA: 0x00024A8E File Offset: 0x00022C8E
		public sealed override Task FlushAsync()
		{
			this.VerifyCanFlush(false);
			return this.FlushAsynchronously().FollowOnFaultWith(delegate(Task t)
			{
				this.ReplaceScope(ODataCollectionWriterCore.CollectionWriterState.Error, null);
			});
		}

		/// <summary>
		/// Start writing a collection.
		/// </summary>
		/// <param name="collectionStart">The <see cref="T:Microsoft.Data.OData.ODataCollectionStart" /> representing the collection.</param>
		// Token: 0x06000B01 RID: 2817 RVA: 0x00024AAE File Offset: 0x00022CAE
		public sealed override void WriteStart(ODataCollectionStart collectionStart)
		{
			this.VerifyCanWriteStart(true, collectionStart);
			this.WriteStartImplementation(collectionStart);
		}

		/// <summary>
		/// Asynchronously start writing a collection.
		/// </summary>
		/// <param name="collection">The <see cref="T:Microsoft.Data.OData.ODataCollectionStart" /> representing the collection.</param>
		/// <returns>A task instance that represents the asynchronous write operation.</returns>
		// Token: 0x06000B02 RID: 2818 RVA: 0x00024ADC File Offset: 0x00022CDC
		public sealed override Task WriteStartAsync(ODataCollectionStart collection)
		{
			this.VerifyCanWriteStart(false, collection);
			return TaskUtils.GetTaskForSynchronousOperation(delegate
			{
				this.WriteStartImplementation(collection);
			});
		}

		/// <summary>
		/// Write a collection item.
		/// </summary>
		/// <param name="item">The collection item to write.</param>
		// Token: 0x06000B03 RID: 2819 RVA: 0x00024B1B File Offset: 0x00022D1B
		public sealed override void WriteItem(object item)
		{
			this.VerifyCanWriteItem(true);
			this.WriteItemImplementation(item);
		}

		/// <summary>
		/// Asynchronously start writing a collection item.
		/// </summary>
		/// <param name="item">The collection item to write.</param>
		/// <returns>A task instance that represents the asynchronous write operation.</returns>
		// Token: 0x06000B04 RID: 2820 RVA: 0x00024B48 File Offset: 0x00022D48
		public sealed override Task WriteItemAsync(object item)
		{
			this.VerifyCanWriteItem(false);
			return TaskUtils.GetTaskForSynchronousOperation(delegate
			{
				this.WriteItemImplementation(item);
			});
		}

		/// <summary>
		/// Finish writing a collection.
		/// </summary>
		// Token: 0x06000B05 RID: 2821 RVA: 0x00024B81 File Offset: 0x00022D81
		public sealed override void WriteEnd()
		{
			this.VerifyCanWriteEnd(true);
			this.WriteEndImplementation();
			if (this.scopes.Peek().State == ODataCollectionWriterCore.CollectionWriterState.Completed)
			{
				this.Flush();
			}
		}

		/// <summary>
		/// Asynchronously finish writing a collection.
		/// </summary>
		/// <returns>A task instance that represents the asynchronous write operation.</returns>
		// Token: 0x06000B06 RID: 2822 RVA: 0x00024BCA File Offset: 0x00022DCA
		public sealed override Task WriteEndAsync()
		{
			this.VerifyCanWriteEnd(false);
			return TaskUtils.GetTaskForSynchronousOperation(new Action(this.WriteEndImplementation)).FollowOnSuccessWithTask(delegate(Task task)
			{
				if (this.scopes.Peek().State == ODataCollectionWriterCore.CollectionWriterState.Completed)
				{
					return this.FlushAsync();
				}
				return TaskUtils.CompletedTask;
			});
		}

		/// <summary>
		/// This method notifies the listener, that an in-stream error is to be written.
		/// </summary>
		/// <remarks>
		/// This listener can choose to fail, if the currently written payload doesn't support in-stream error at this position.
		/// If the listener returns, the writer should not allow any more writing, since the in-stream error is the last thing in the payload.
		/// </remarks>
		// Token: 0x06000B07 RID: 2823 RVA: 0x00024BF8 File Offset: 0x00022DF8
		void IODataOutputInStreamErrorListener.OnInStreamError()
		{
			this.VerifyNotDisposed();
			if (this.State == ODataCollectionWriterCore.CollectionWriterState.Completed)
			{
				throw new ODataException(Strings.ODataWriterCore_InvalidTransitionFromCompleted(this.State.ToString(), ODataCollectionWriterCore.CollectionWriterState.Error.ToString()));
			}
			this.StartPayloadInStartState();
			this.EnterScope(ODataCollectionWriterCore.CollectionWriterState.Error, this.scopes.Peek().Item);
		}

		/// <summary>
		/// Determines whether a given writer state is considered an error state.
		/// </summary>
		/// <param name="state">The writer state to check.</param>
		/// <returns>True if the writer state is an error state; otherwise false.</returns>
		// Token: 0x06000B08 RID: 2824 RVA: 0x00024C57 File Offset: 0x00022E57
		protected static bool IsErrorState(ODataCollectionWriterCore.CollectionWriterState state)
		{
			return state == ODataCollectionWriterCore.CollectionWriterState.Error;
		}

		/// <summary>
		/// Check if the object has been disposed; called from all public API methods. Throws an ObjectDisposedException if the object
		/// has already been disposed.
		/// </summary>
		// Token: 0x06000B09 RID: 2825
		protected abstract void VerifyNotDisposed();

		/// <summary>
		/// Flush the output.
		/// </summary>
		// Token: 0x06000B0A RID: 2826
		protected abstract void FlushSynchronously();

		/// <summary>
		/// Flush the output.
		/// </summary>
		/// <returns>Task representing the pending flush operation.</returns>
		// Token: 0x06000B0B RID: 2827
		protected abstract Task FlushAsynchronously();

		/// <summary>
		/// Start writing an OData payload.
		/// </summary>
		// Token: 0x06000B0C RID: 2828
		protected abstract void StartPayload();

		/// <summary>
		/// Finish writing an OData payload.
		/// </summary>
		// Token: 0x06000B0D RID: 2829
		protected abstract void EndPayload();

		/// <summary>
		/// Start writing a collection.
		/// </summary>
		/// <param name="collectionStart">The <see cref="T:Microsoft.Data.OData.ODataCollectionStart" /> representing the collection.</param>
		// Token: 0x06000B0E RID: 2830
		protected abstract void StartCollection(ODataCollectionStart collectionStart);

		/// <summary>
		/// Finish writing a collection.
		/// </summary>
		// Token: 0x06000B0F RID: 2831
		protected abstract void EndCollection();

		/// <summary>
		/// Writes a collection item (either primitive or complex)
		/// </summary>
		/// <param name="item">The collection item to write.</param>
		/// <param name="expectedItemTypeReference">The expected type of the collection item or null if no expected item type exists.</param>
		// Token: 0x06000B10 RID: 2832
		protected abstract void WriteCollectionItem(object item, IEdmTypeReference expectedItemTypeReference);

		/// <summary>
		/// Verifies that calling WriteStart is valid.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		/// <param name="collectionStart">The <see cref="T:Microsoft.Data.OData.ODataCollectionStart" /> representing the collection.</param>
		// Token: 0x06000B11 RID: 2833 RVA: 0x00024C60 File Offset: 0x00022E60
		private void VerifyCanWriteStart(bool synchronousCall, ODataCollectionStart collectionStart)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataCollectionStart>(collectionStart, "collection");
			string name = collectionStart.Name;
			if (name != null && name.Length == 0)
			{
				throw new ODataException(Strings.ODataCollectionWriterCore_CollectionsMustNotHaveEmptyName);
			}
			this.VerifyNotDisposed();
			this.VerifyCallAllowed(synchronousCall);
		}

		/// <summary>
		/// Start writing a collection - implementation of the actual functionality.
		/// </summary>
		/// <param name="collectionStart">The <see cref="T:Microsoft.Data.OData.ODataCollectionStart" /> representing the collection.</param>
		// Token: 0x06000B12 RID: 2834 RVA: 0x00024CDC File Offset: 0x00022EDC
		private void WriteStartImplementation(ODataCollectionStart collectionStart)
		{
			this.StartPayloadInStartState();
			this.EnterScope(ODataCollectionWriterCore.CollectionWriterState.Collection, collectionStart);
			this.InterceptException(delegate
			{
				if (this.expectedItemType == null)
				{
					this.collectionValidator = new CollectionWithoutExpectedTypeValidator(null);
				}
				this.StartCollection(collectionStart);
			});
		}

		/// <summary>
		/// Verify that calling WriteItem is valid.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		// Token: 0x06000B13 RID: 2835 RVA: 0x00024D22 File Offset: 0x00022F22
		private void VerifyCanWriteItem(bool synchronousCall)
		{
			this.VerifyNotDisposed();
			this.VerifyCallAllowed(synchronousCall);
		}

		/// <summary>
		/// Write a collection item - implementation of the actual functionality.
		/// </summary>
		/// <param name="item">The collection item to write.</param>
		// Token: 0x06000B14 RID: 2836 RVA: 0x00024D64 File Offset: 0x00022F64
		private void WriteItemImplementation(object item)
		{
			if (this.scopes.Peek().State != ODataCollectionWriterCore.CollectionWriterState.Item)
			{
				this.EnterScope(ODataCollectionWriterCore.CollectionWriterState.Item, item);
			}
			this.InterceptException(delegate
			{
				ValidationUtils.ValidateCollectionItem(item, true);
				this.WriteCollectionItem(item, this.expectedItemType);
			});
		}

		/// <summary>
		/// Verifies that calling WriteEnd is valid.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		// Token: 0x06000B15 RID: 2837 RVA: 0x00024DB7 File Offset: 0x00022FB7
		private void VerifyCanWriteEnd(bool synchronousCall)
		{
			this.VerifyNotDisposed();
			this.VerifyCallAllowed(synchronousCall);
		}

		/// <summary>
		/// Finish writing a collection - implementation of the actual functionality.
		/// </summary>
		// Token: 0x06000B16 RID: 2838 RVA: 0x00024E4D File Offset: 0x0002304D
		private void WriteEndImplementation()
		{
			this.InterceptException(delegate
			{
				ODataCollectionWriterCore.Scope scope = this.scopes.Peek();
				switch (scope.State)
				{
				case ODataCollectionWriterCore.CollectionWriterState.Start:
				case ODataCollectionWriterCore.CollectionWriterState.Completed:
				case ODataCollectionWriterCore.CollectionWriterState.Error:
					throw new ODataException(Strings.ODataCollectionWriterCore_WriteEndCalledInInvalidState(scope.State.ToString()));
				case ODataCollectionWriterCore.CollectionWriterState.Collection:
					this.EndCollection();
					break;
				case ODataCollectionWriterCore.CollectionWriterState.Item:
					this.LeaveScope();
					this.EndCollection();
					break;
				default:
					throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataCollectionWriterCore_WriteEnd_UnreachableCodePath));
				}
				this.LeaveScope();
			});
		}

		/// <summary>
		/// Verifies that calling Flush is valid.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		// Token: 0x06000B17 RID: 2839 RVA: 0x00024E61 File Offset: 0x00023061
		private void VerifyCanFlush(bool synchronousCall)
		{
			this.VerifyNotDisposed();
			this.VerifyCallAllowed(synchronousCall);
		}

		/// <summary>
		/// Verifies that a call is allowed to the writer.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		// Token: 0x06000B18 RID: 2840 RVA: 0x00024E70 File Offset: 0x00023070
		private void VerifyCallAllowed(bool synchronousCall)
		{
			if (synchronousCall)
			{
				if (!this.outputContext.Synchronous)
				{
					throw new ODataException(Strings.ODataCollectionWriterCore_SyncCallOnAsyncWriter);
				}
			}
			else if (this.outputContext.Synchronous)
			{
				throw new ODataException(Strings.ODataCollectionWriterCore_AsyncCallOnSyncWriter);
			}
		}

		/// <summary>
		/// Checks whether we are currently writing the first top-level element; if so call StartPayload
		/// </summary>
		// Token: 0x06000B19 RID: 2841 RVA: 0x00024EA8 File Offset: 0x000230A8
		private void StartPayloadInStartState()
		{
			ODataCollectionWriterCore.Scope scope = this.scopes.Peek();
			if (scope.State == ODataCollectionWriterCore.CollectionWriterState.Start)
			{
				this.InterceptException(new Action(this.StartPayload));
			}
		}

		/// <summary>
		/// Catch any exception thrown by the action passed in; in the exception case move the writer into
		/// state ExceptionThrown and then rethrow the exception.
		/// </summary>
		/// <param name="action">The action to execute.</param>
		// Token: 0x06000B1A RID: 2842 RVA: 0x00024EDC File Offset: 0x000230DC
		private void InterceptException(Action action)
		{
			try
			{
				action();
			}
			catch
			{
				if (!ODataCollectionWriterCore.IsErrorState(this.State))
				{
					this.EnterScope(ODataCollectionWriterCore.CollectionWriterState.Error, this.scopes.Peek().Item);
				}
				throw;
			}
		}

		/// <summary>
		/// Notifies the implementer of the <see cref="T:Microsoft.Data.OData.IODataReaderWriterListener" /> interface of relevant state changes in the writer.
		/// </summary>
		/// <param name="newState">The new writer state.</param>
		// Token: 0x06000B1B RID: 2843 RVA: 0x00024F28 File Offset: 0x00023128
		private void NotifyListener(ODataCollectionWriterCore.CollectionWriterState newState)
		{
			if (this.listener != null)
			{
				if (ODataCollectionWriterCore.IsErrorState(newState))
				{
					this.listener.OnException();
					return;
				}
				if (newState == ODataCollectionWriterCore.CollectionWriterState.Completed)
				{
					this.listener.OnCompleted();
				}
			}
		}

		/// <summary>
		/// Enter a new writer scope; verifies that the transition from the current state into new state is valid
		/// and attaches the item to the new scope.
		/// </summary>
		/// <param name="newState">The writer state to transition into.</param>
		/// <param name="item">The item to associate with the new scope.</param>
		// Token: 0x06000B1C RID: 2844 RVA: 0x00024F70 File Offset: 0x00023170
		private void EnterScope(ODataCollectionWriterCore.CollectionWriterState newState, object item)
		{
			this.InterceptException(delegate
			{
				this.ValidateTransition(newState);
			});
			this.scopes.Push(new ODataCollectionWriterCore.Scope(newState, item));
			this.NotifyListener(newState);
		}

		/// <summary>
		/// Leave the current writer scope and return to the previous scope. 
		/// When reaching the top-level replace the 'Started' scope with a 'Completed' scope.
		/// </summary>
		/// <remarks>Note that this method is never called once an error has been written or a fatal exception has been thrown.</remarks>
		// Token: 0x06000B1D RID: 2845 RVA: 0x00024FC8 File Offset: 0x000231C8
		private void LeaveScope()
		{
			this.scopes.Pop();
			if (this.scopes.Count == 1)
			{
				this.scopes.Pop();
				this.scopes.Push(new ODataCollectionWriterCore.Scope(ODataCollectionWriterCore.CollectionWriterState.Completed, null));
				this.InterceptException(new Action(this.EndPayload));
				this.NotifyListener(ODataCollectionWriterCore.CollectionWriterState.Completed);
			}
		}

		/// <summary>
		/// Replaces the current scope with a new scope; checks that the transition is valid.
		/// </summary>
		/// <param name="newState">The new state to transition into.</param>
		/// <param name="item">The item associated with the new state.</param>
		// Token: 0x06000B1E RID: 2846 RVA: 0x00025027 File Offset: 0x00023227
		private void ReplaceScope(ODataCollectionWriterCore.CollectionWriterState newState, ODataItem item)
		{
			this.ValidateTransition(newState);
			this.scopes.Pop();
			this.scopes.Push(new ODataCollectionWriterCore.Scope(newState, item));
			this.NotifyListener(newState);
		}

		/// <summary>
		/// Verify that the transition from the current state into new state is valid .
		/// </summary>
		/// <param name="newState">The new writer state to transition into.</param>
		// Token: 0x06000B1F RID: 2847 RVA: 0x00025058 File Offset: 0x00023258
		private void ValidateTransition(ODataCollectionWriterCore.CollectionWriterState newState)
		{
			if (!ODataCollectionWriterCore.IsErrorState(this.State) && ODataCollectionWriterCore.IsErrorState(newState))
			{
				return;
			}
			switch (this.State)
			{
			case ODataCollectionWriterCore.CollectionWriterState.Start:
				if (newState != ODataCollectionWriterCore.CollectionWriterState.Collection && newState != ODataCollectionWriterCore.CollectionWriterState.Completed)
				{
					throw new ODataException(Strings.ODataCollectionWriterCore_InvalidTransitionFromStart(this.State.ToString(), newState.ToString()));
				}
				break;
			case ODataCollectionWriterCore.CollectionWriterState.Collection:
				if (newState != ODataCollectionWriterCore.CollectionWriterState.Item && newState != ODataCollectionWriterCore.CollectionWriterState.Completed)
				{
					throw new ODataException(Strings.ODataCollectionWriterCore_InvalidTransitionFromCollection(this.State.ToString(), newState.ToString()));
				}
				break;
			case ODataCollectionWriterCore.CollectionWriterState.Item:
				if (newState != ODataCollectionWriterCore.CollectionWriterState.Completed)
				{
					throw new ODataException(Strings.ODataCollectionWriterCore_InvalidTransitionFromItem(this.State.ToString(), newState.ToString()));
				}
				break;
			case ODataCollectionWriterCore.CollectionWriterState.Completed:
				throw new ODataException(Strings.ODataWriterCore_InvalidTransitionFromCompleted(this.State.ToString(), newState.ToString()));
			case ODataCollectionWriterCore.CollectionWriterState.Error:
				if (newState != ODataCollectionWriterCore.CollectionWriterState.Error)
				{
					throw new ODataException(Strings.ODataWriterCore_InvalidTransitionFromError(this.State.ToString(), newState.ToString()));
				}
				break;
			default:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataCollectionWriterCore_ValidateTransition_UnreachableCodePath));
			}
		}

		/// <summary>The output context to write to.</summary>
		// Token: 0x04000406 RID: 1030
		private readonly ODataOutputContext outputContext;

		/// <summary>If not null, the writer will notify the implementer of the interface of relevant state changes in the writer.</summary>
		// Token: 0x04000407 RID: 1031
		private readonly IODataReaderWriterListener listener;

		/// <summary>Stack of writer scopes to keep track of the current context of the writer.</summary>
		// Token: 0x04000408 RID: 1032
		private readonly Stack<ODataCollectionWriterCore.Scope> scopes = new Stack<ODataCollectionWriterCore.Scope>();

		/// <summary>The expected type of the items in the collection or null if no expected item type exists.</summary>
		// Token: 0x04000409 RID: 1033
		private readonly IEdmTypeReference expectedItemType;

		/// <summary>Checker to detect duplicate property names on complex collection items.</summary>
		// Token: 0x0400040A RID: 1034
		private DuplicatePropertyNamesChecker duplicatePropertyNamesChecker;

		/// <summary>The collection validator instance if no expected item type has been specified; otherwise null.</summary>
		// Token: 0x0400040B RID: 1035
		private CollectionWithoutExpectedTypeValidator collectionValidator;

		/// <summary>
		/// An enumeration representing the current state of the writer.
		/// </summary>
		// Token: 0x02000188 RID: 392
		internal enum CollectionWriterState
		{
			/// <summary>The writer is at the start; nothing has been written yet.</summary>
			// Token: 0x0400040D RID: 1037
			Start,
			/// <summary>
			/// The writer has started writing and is writing the wrapper elements for the 
			/// collection items (if any). No or all items have been written.
			/// </summary>
			// Token: 0x0400040E RID: 1038
			Collection,
			/// <summary>The writer is in a state where collection items can be written.</summary>
			// Token: 0x0400040F RID: 1039
			Item,
			/// <summary>The writer has completed; nothing can be written anymore.</summary>
			// Token: 0x04000410 RID: 1040
			Completed,
			/// <summary>Writer has written an error; nothing can be written anymore.</summary>
			// Token: 0x04000411 RID: 1041
			Error
		}

		/// <summary>
		/// A writer scope; keeping track of the current writer state and an item associated with this state.
		/// </summary>
		// Token: 0x02000189 RID: 393
		private sealed class Scope
		{
			/// <summary>
			/// Constructor creating a new writer scope.
			/// </summary>
			/// <param name="state">The writer state of this scope.</param>
			/// <param name="item">The item attached to this scope.</param>
			// Token: 0x06000B23 RID: 2851 RVA: 0x00025198 File Offset: 0x00023398
			public Scope(ODataCollectionWriterCore.CollectionWriterState state, object item)
			{
				this.state = state;
				this.item = item;
			}

			/// <summary>
			/// The writer state of this scope.
			/// </summary>
			// Token: 0x1700029A RID: 666
			// (get) Token: 0x06000B24 RID: 2852 RVA: 0x000251AE File Offset: 0x000233AE
			public ODataCollectionWriterCore.CollectionWriterState State
			{
				get
				{
					return this.state;
				}
			}

			/// <summary>
			/// The item attached to this scope.
			/// </summary>
			// Token: 0x1700029B RID: 667
			// (get) Token: 0x06000B25 RID: 2853 RVA: 0x000251B6 File Offset: 0x000233B6
			public object Item
			{
				get
				{
					return this.item;
				}
			}

			/// <summary>The writer state of this scope.</summary>
			// Token: 0x04000412 RID: 1042
			private readonly ODataCollectionWriterCore.CollectionWriterState state;

			/// <summary>The item attached to this scope.</summary>
			// Token: 0x04000413 RID: 1043
			private readonly object item;
		}
	}
}
