using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class for writing OData batch messages; also verifies the proper sequence of write calls on the writer.
	/// </summary>
	// Token: 0x02000271 RID: 625
	public sealed class ODataBatchWriter : IODataBatchOperationListener, IODataOutputInStreamErrorListener
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="rawOutputContext">The output context to write to.</param>
		/// <param name="batchBoundary">The boundary string for the batch structure itself.</param>
		// Token: 0x06001491 RID: 5265 RVA: 0x0004CFEF File Offset: 0x0004B1EF
		internal ODataBatchWriter(ODataRawOutputContext rawOutputContext, string batchBoundary)
		{
			ExceptionUtils.CheckArgumentNotNull<string>(batchBoundary, "batchBoundary");
			this.rawOutputContext = rawOutputContext;
			this.batchBoundary = batchBoundary;
			this.urlResolver = new ODataBatchUrlResolver(rawOutputContext.UrlResolver);
			this.rawOutputContext.InitializeRawValueWriter();
		}

		/// <summary>The request message for the operation that is currently written if it's a request; or null if no operation is written right now or it's a response operation.</summary>
		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06001492 RID: 5266 RVA: 0x0004D02C File Offset: 0x0004B22C
		// (set) Token: 0x06001493 RID: 5267 RVA: 0x0004D034 File Offset: 0x0004B234
		private ODataBatchOperationRequestMessage CurrentOperationRequestMessage
		{
			get
			{
				return this.currentOperationRequestMessage;
			}
			set
			{
				this.currentOperationRequestMessage = value;
			}
		}

		/// <summary>The response message for the operation that is currently written if it's a response; 
		/// or null if no operation is written right now or it's a request operation.</summary>
		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06001494 RID: 5268 RVA: 0x0004D03D File Offset: 0x0004B23D
		// (set) Token: 0x06001495 RID: 5269 RVA: 0x0004D045 File Offset: 0x0004B245
		private ODataBatchOperationResponseMessage CurrentOperationResponseMessage
		{
			get
			{
				return this.currentOperationResponseMessage;
			}
			set
			{
				this.currentOperationResponseMessage = value;
			}
		}

		/// <summary>The message for the operation that is currently written; or null if no operation is written right now.</summary>
		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06001496 RID: 5270 RVA: 0x0004D04E File Offset: 0x0004B24E
		private ODataBatchOperationMessage CurrentOperationMessage
		{
			get
			{
				if (this.currentOperationRequestMessage != null)
				{
					return this.currentOperationRequestMessage.OperationMessage;
				}
				if (this.currentOperationResponseMessage != null)
				{
					return this.currentOperationResponseMessage.OperationMessage;
				}
				return null;
			}
		}

		/// <summary>Starts a new batch; can be only called once and as first call.</summary>
		// Token: 0x06001497 RID: 5271 RVA: 0x0004D079 File Offset: 0x0004B279
		public void WriteStartBatch()
		{
			this.VerifyCanWriteStartBatch(true);
			this.WriteStartBatchImplementation();
		}

		/// <summary>Asynchronously starts a new batch; can be only called once and as first call.</summary>
		/// <returns>A task instance that represents the asynchronous write operation.</returns>
		// Token: 0x06001498 RID: 5272 RVA: 0x0004D088 File Offset: 0x0004B288
		public Task WriteStartBatchAsync()
		{
			this.VerifyCanWriteStartBatch(false);
			return TaskUtils.GetTaskForSynchronousOperation(new Action(this.WriteStartBatchImplementation));
		}

		/// <summary>Ends a batch; can only be called after WriteStartBatch has been called and if no other active changeset or operation exist.</summary>
		// Token: 0x06001499 RID: 5273 RVA: 0x0004D0A2 File Offset: 0x0004B2A2
		public void WriteEndBatch()
		{
			this.VerifyCanWriteEndBatch(true);
			this.WriteEndBatchImplementation();
			this.Flush();
		}

		/// <summary>Asynchronously ends a batch; can only be called after WriteStartBatch has been called and if no other active change set or operation exist.</summary>
		/// <returns>A task instance that represents the asynchronous write operation.</returns>
		// Token: 0x0600149A RID: 5274 RVA: 0x0004D0BF File Offset: 0x0004B2BF
		public Task WriteEndBatchAsync()
		{
			this.VerifyCanWriteEndBatch(false);
			return TaskUtils.GetTaskForSynchronousOperation(new Action(this.WriteEndBatchImplementation)).FollowOnSuccessWithTask((Task task) => this.FlushAsync());
		}

		/// <summary>Starts a new changeset; can only be called after WriteStartBatch and if no other active operation or changeset exists.</summary>
		// Token: 0x0600149B RID: 5275 RVA: 0x0004D0EA File Offset: 0x0004B2EA
		public void WriteStartChangeset()
		{
			this.VerifyCanWriteStartChangeset(true);
			this.WriteStartChangesetImplementation();
		}

		/// <summary>Asynchronously starts a new change set; can only be called after WriteStartBatch and if no other active operation or change set exists.</summary>
		/// <returns>A task instance that represents the asynchronous write operation.</returns>
		// Token: 0x0600149C RID: 5276 RVA: 0x0004D0F9 File Offset: 0x0004B2F9
		public Task WriteStartChangesetAsync()
		{
			this.VerifyCanWriteStartChangeset(false);
			return TaskUtils.GetTaskForSynchronousOperation(new Action(this.WriteStartChangesetImplementation));
		}

		/// <summary>Ends an active changeset; this can only be called after WriteStartChangeset and only once for each changeset.</summary>
		// Token: 0x0600149D RID: 5277 RVA: 0x0004D113 File Offset: 0x0004B313
		public void WriteEndChangeset()
		{
			this.VerifyCanWriteEndChangeset(true);
			this.WriteEndChangesetImplementation();
		}

		/// <summary>Asynchronously ends an active change set; this can only be called after WriteStartChangeset and only once for each change set.</summary>
		/// <returns>A task instance that represents the asynchronous write operation.</returns>
		// Token: 0x0600149E RID: 5278 RVA: 0x0004D122 File Offset: 0x0004B322
		public Task WriteEndChangesetAsync()
		{
			this.VerifyCanWriteEndChangeset(false);
			return TaskUtils.GetTaskForSynchronousOperation(new Action(this.WriteEndChangesetImplementation));
		}

		/// <summary>Creates an <see cref="T:Microsoft.Data.OData.ODataBatchOperationRequestMessage" /> for writing an operation of a batch request.</summary>
		/// <returns>The message that can be used to write the request operation.</returns>
		/// <param name="method">The Http method to be used for this request operation.</param>
		/// <param name="uri">The Uri to be used for this request operation.</param>
		// Token: 0x0600149F RID: 5279 RVA: 0x0004D13C File Offset: 0x0004B33C
		public ODataBatchOperationRequestMessage CreateOperationRequestMessage(string method, Uri uri)
		{
			this.VerifyCanCreateOperationRequestMessage(true, method, uri);
			return this.CreateOperationRequestMessageImplementation(method, uri);
		}

		/// <summary>Creates a message for asynchronously writing an operation of a batch request.</summary>
		/// <returns>The message that can be used to asynchronously write the request operation.</returns>
		/// <param name="method">The HTTP method to be used for this request operation.</param>
		/// <param name="uri">The URI to be used for this request operation.</param>
		// Token: 0x060014A0 RID: 5280 RVA: 0x0004D170 File Offset: 0x0004B370
		public Task<ODataBatchOperationRequestMessage> CreateOperationRequestMessageAsync(string method, Uri uri)
		{
			this.VerifyCanCreateOperationRequestMessage(false, method, uri);
			return TaskUtils.GetTaskForSynchronousOperation<ODataBatchOperationRequestMessage>(() => this.CreateOperationRequestMessageImplementation(method, uri));
		}

		/// <summary>Creates a message for writing an operation of a batch response.</summary>
		/// <returns>The message that can be used to write the response operation.</returns>
		// Token: 0x060014A1 RID: 5281 RVA: 0x0004D1BC File Offset: 0x0004B3BC
		public ODataBatchOperationResponseMessage CreateOperationResponseMessage()
		{
			this.VerifyCanCreateOperationResponseMessage(true);
			return this.CreateOperationResponseMessageImplementation();
		}

		/// <summary>Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataBatchOperationResponseMessage" /> for writing an operation of a batch response.</summary>
		/// <returns>A task that when completed returns the newly created operation response message.</returns>
		// Token: 0x060014A2 RID: 5282 RVA: 0x0004D1CB File Offset: 0x0004B3CB
		public Task<ODataBatchOperationResponseMessage> CreateOperationResponseMessageAsync()
		{
			this.VerifyCanCreateOperationResponseMessage(false);
			return TaskUtils.GetTaskForSynchronousOperation<ODataBatchOperationResponseMessage>(new Func<ODataBatchOperationResponseMessage>(this.CreateOperationResponseMessageImplementation));
		}

		/// <summary>Flushes the write buffer to the underlying stream.</summary>
		// Token: 0x060014A3 RID: 5283 RVA: 0x0004D1E8 File Offset: 0x0004B3E8
		public void Flush()
		{
			this.VerifyCanFlush(true);
			try
			{
				this.rawOutputContext.Flush();
			}
			catch
			{
				this.SetState(ODataBatchWriter.BatchWriterState.Error);
				throw;
			}
		}

		/// <summary>Flushes the write buffer to the underlying stream asynchronously.</summary>
		/// <returns>A task instance that represents the asynchronous operation.</returns>
		// Token: 0x060014A4 RID: 5284 RVA: 0x0004D22D File Offset: 0x0004B42D
		public Task FlushAsync()
		{
			this.VerifyCanFlush(false);
			return this.rawOutputContext.FlushAsync().FollowOnFaultWith(delegate(Task t)
			{
				this.SetState(ODataBatchWriter.BatchWriterState.Error);
			});
		}

		/// <summary>
		/// This method is called to notify that the content stream for a batch operation has been requested.
		/// </summary>
		// Token: 0x060014A5 RID: 5285 RVA: 0x0004D252 File Offset: 0x0004B452
		void IODataBatchOperationListener.BatchOperationContentStreamRequested()
		{
			this.StartBatchOperationContent();
			this.rawOutputContext.FlushBuffers();
			this.DisposeBatchWriterAndSetContentStreamRequestedState();
		}

		/// <summary>
		/// This method is called to notify that the content stream for a batch operation has been requested.
		/// </summary>
		/// <returns>
		/// A task representing any action that is running as part of the status change of the operation; 
		/// null if no such action exists.
		/// </returns>
		// Token: 0x060014A6 RID: 5286 RVA: 0x0004D273 File Offset: 0x0004B473
		Task IODataBatchOperationListener.BatchOperationContentStreamRequestedAsync()
		{
			this.StartBatchOperationContent();
			return this.rawOutputContext.FlushBuffersAsync().FollowOnSuccessWith(delegate(Task task)
			{
				this.DisposeBatchWriterAndSetContentStreamRequestedState();
			});
		}

		/// <summary>
		/// This method is called to notify that the content stream of a batch operation has been disposed.
		/// </summary>
		// Token: 0x060014A7 RID: 5287 RVA: 0x0004D297 File Offset: 0x0004B497
		void IODataBatchOperationListener.BatchOperationContentStreamDisposed()
		{
			this.SetState(ODataBatchWriter.BatchWriterState.OperationStreamDisposed);
			this.CurrentOperationRequestMessage = null;
			this.CurrentOperationResponseMessage = null;
			this.rawOutputContext.InitializeRawValueWriter();
		}

		/// <summary>
		/// This method notifies the listener, that an in-stream error is to be written.
		/// </summary>
		/// <remarks>
		/// This listener can choose to fail, if the currently written payload doesn't support in-stream error at this position.
		/// If the listener returns, the writer should not allow any more writing, since the in-stream error is the last thing in the payload.
		/// </remarks>
		// Token: 0x060014A8 RID: 5288 RVA: 0x0004D2B9 File Offset: 0x0004B4B9
		void IODataOutputInStreamErrorListener.OnInStreamError()
		{
			this.rawOutputContext.VerifyNotDisposed();
			this.SetState(ODataBatchWriter.BatchWriterState.Error);
			this.rawOutputContext.TextWriter.Flush();
			throw new ODataException(Strings.ODataBatchWriter_CannotWriteInStreamErrorForBatch);
		}

		/// <summary>
		/// Determines whether a given writer state is considered an error state.
		/// </summary>
		/// <param name="state">The writer state to check.</param>
		/// <returns>True if the writer state is an error state; otherwise false.</returns>
		// Token: 0x060014A9 RID: 5289 RVA: 0x0004D2E7 File Offset: 0x0004B4E7
		private static bool IsErrorState(ODataBatchWriter.BatchWriterState state)
		{
			return state == ODataBatchWriter.BatchWriterState.Error;
		}

		/// <summary>
		/// Verifies that calling WriteStartBatch is valid.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		// Token: 0x060014AA RID: 5290 RVA: 0x0004D2ED File Offset: 0x0004B4ED
		private void VerifyCanWriteStartBatch(bool synchronousCall)
		{
			this.ValidateWriterReady();
			this.VerifyCallAllowed(synchronousCall);
		}

		/// <summary>
		/// Starts a new batch - implementation of the actual functionality.
		/// </summary>
		// Token: 0x060014AB RID: 5291 RVA: 0x0004D2FC File Offset: 0x0004B4FC
		private void WriteStartBatchImplementation()
		{
			this.SetState(ODataBatchWriter.BatchWriterState.BatchStarted);
		}

		/// <summary>
		/// Verifies that calling WriteEndBatch is valid.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		// Token: 0x060014AC RID: 5292 RVA: 0x0004D305 File Offset: 0x0004B505
		private void VerifyCanWriteEndBatch(bool synchronousCall)
		{
			this.ValidateWriterReady();
			this.VerifyCallAllowed(synchronousCall);
		}

		/// <summary>
		/// Ends a batch - implementation of the actual functionality.
		/// </summary>
		// Token: 0x060014AD RID: 5293 RVA: 0x0004D314 File Offset: 0x0004B514
		private void WriteEndBatchImplementation()
		{
			this.WritePendingMessageData(true);
			this.SetState(ODataBatchWriter.BatchWriterState.BatchCompleted);
			ODataBatchWriterUtils.WriteEndBoundary(this.rawOutputContext.TextWriter, this.batchBoundary, !this.batchStartBoundaryWritten);
			this.rawOutputContext.TextWriter.WriteLine();
		}

		/// <summary>
		/// Verifies that calling WriteStartChangeset is valid.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		// Token: 0x060014AE RID: 5294 RVA: 0x0004D353 File Offset: 0x0004B553
		private void VerifyCanWriteStartChangeset(bool synchronousCall)
		{
			this.ValidateWriterReady();
			this.VerifyCallAllowed(synchronousCall);
		}

		/// <summary>
		/// Starts a new changeset - implementation of the actual functionality.
		/// </summary>
		// Token: 0x060014AF RID: 5295 RVA: 0x0004D364 File Offset: 0x0004B564
		private void WriteStartChangesetImplementation()
		{
			this.WritePendingMessageData(true);
			this.SetState(ODataBatchWriter.BatchWriterState.ChangeSetStarted);
			this.ResetChangeSetSize();
			this.InterceptException(new Action(this.IncreaseBatchSize));
			ODataBatchWriterUtils.WriteStartBoundary(this.rawOutputContext.TextWriter, this.batchBoundary, !this.batchStartBoundaryWritten);
			this.batchStartBoundaryWritten = true;
			ODataBatchWriterUtils.WriteChangeSetPreamble(this.rawOutputContext.TextWriter, this.changeSetBoundary);
			this.changesetStartBoundaryWritten = false;
		}

		/// <summary>
		/// Verifies that calling WriteEndChangeset is valid.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		// Token: 0x060014B0 RID: 5296 RVA: 0x0004D3DA File Offset: 0x0004B5DA
		private void VerifyCanWriteEndChangeset(bool synchronousCall)
		{
			this.ValidateWriterReady();
			this.VerifyCallAllowed(synchronousCall);
		}

		/// <summary>
		/// Ends an active changeset - implementation of the actual functionality.
		/// </summary>
		// Token: 0x060014B1 RID: 5297 RVA: 0x0004D3EC File Offset: 0x0004B5EC
		private void WriteEndChangesetImplementation()
		{
			this.WritePendingMessageData(true);
			string text = this.changeSetBoundary;
			this.SetState(ODataBatchWriter.BatchWriterState.ChangeSetCompleted);
			ODataBatchWriterUtils.WriteEndBoundary(this.rawOutputContext.TextWriter, text, !this.changesetStartBoundaryWritten);
			this.urlResolver.Reset();
			this.currentOperationContentId = null;
		}

		/// <summary>
		/// Verifies that calling CreateOperationRequestMessage if valid.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		/// <param name="method">The Http method to be used for this request operation.</param>
		/// <param name="uri">The Uri to be used for this request operation.</param>
		// Token: 0x060014B2 RID: 5298 RVA: 0x0004D43C File Offset: 0x0004B63C
		private void VerifyCanCreateOperationRequestMessage(bool synchronousCall, string method, Uri uri)
		{
			this.ValidateWriterReady();
			this.VerifyCallAllowed(synchronousCall);
			if (this.rawOutputContext.WritingResponse)
			{
				this.ThrowODataException(Strings.ODataBatchWriter_CannotCreateRequestOperationWhenWritingResponse);
			}
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(method, "method");
			if (this.changeSetBoundary == null)
			{
				if (!HttpUtils.IsQueryMethod(method))
				{
					this.ThrowODataException(Strings.ODataBatch_InvalidHttpMethodForQueryOperation(method));
				}
			}
			else if (HttpUtils.IsQueryMethod(method))
			{
				this.ThrowODataException(Strings.ODataBatch_InvalidHttpMethodForChangeSetRequest(method));
			}
			ExceptionUtils.CheckArgumentNotNull<Uri>(uri, "uri");
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataBatchOperationRequestMessage" /> for writing an operation of a batch request - implementation of the actual functionality.
		/// </summary>
		/// <param name="method">The Http method to be used for this request operation.</param>
		/// <param name="uri">The Uri to be used for this request operation.</param>
		/// <returns>The message that can be used to write the request operation.</returns>
		// Token: 0x060014B3 RID: 5299 RVA: 0x0004D4F4 File Offset: 0x0004B6F4
		private ODataBatchOperationRequestMessage CreateOperationRequestMessageImplementation(string method, Uri uri)
		{
			if (this.changeSetBoundary == null)
			{
				this.InterceptException(new Action(this.IncreaseBatchSize));
			}
			else
			{
				this.InterceptException(new Action(this.IncreaseChangeSetSize));
			}
			this.WritePendingMessageData(true);
			if (this.currentOperationContentId != null)
			{
				this.urlResolver.AddContentId(this.currentOperationContentId);
			}
			this.InterceptException(delegate
			{
				uri = ODataBatchUtils.CreateOperationRequestUri(uri, this.rawOutputContext.MessageWriterSettings.BaseUri, this.urlResolver);
			});
			this.CurrentOperationRequestMessage = ODataBatchOperationRequestMessage.CreateWriteMessage(this.rawOutputContext.OutputStream, method, uri, this, this.urlResolver);
			this.SetState(ODataBatchWriter.BatchWriterState.OperationCreated);
			this.WriteStartBoundaryForOperation();
			ODataBatchWriterUtils.WriteRequestPreamble(this.rawOutputContext.TextWriter, method, uri);
			return this.CurrentOperationRequestMessage;
		}

		/// <summary>
		/// Verifies that calling CreateOperationResponseMessage is valid.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		// Token: 0x060014B4 RID: 5300 RVA: 0x0004D5C3 File Offset: 0x0004B7C3
		private void VerifyCanCreateOperationResponseMessage(bool synchronousCall)
		{
			this.ValidateWriterReady();
			this.VerifyCallAllowed(synchronousCall);
			if (!this.rawOutputContext.WritingResponse)
			{
				this.ThrowODataException(Strings.ODataBatchWriter_CannotCreateResponseOperationWhenWritingRequest);
			}
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataBatchOperationResponseMessage" /> for writing an operation of a batch response - implementation of the actual functionality.
		/// </summary>
		/// <returns>The message that can be used to write the response operation.</returns>
		// Token: 0x060014B5 RID: 5301 RVA: 0x0004D5EC File Offset: 0x0004B7EC
		private ODataBatchOperationResponseMessage CreateOperationResponseMessageImplementation()
		{
			this.WritePendingMessageData(true);
			this.CurrentOperationResponseMessage = ODataBatchOperationResponseMessage.CreateWriteMessage(this.rawOutputContext.OutputStream, this, this.urlResolver.BatchMessageUrlResolver);
			this.SetState(ODataBatchWriter.BatchWriterState.OperationCreated);
			this.WriteStartBoundaryForOperation();
			ODataBatchWriterUtils.WriteResponsePreamble(this.rawOutputContext.TextWriter);
			return this.CurrentOperationResponseMessage;
		}

		/// <summary>
		/// Writes all the pending headers and prepares the writer to write a content of the operation.
		/// </summary>
		// Token: 0x060014B6 RID: 5302 RVA: 0x0004D645 File Offset: 0x0004B845
		private void StartBatchOperationContent()
		{
			this.WritePendingMessageData(false);
			this.rawOutputContext.TextWriter.Flush();
		}

		/// <summary>
		/// Disposes the batch writer and set the 'OperationStreamRequested' batch writer state;
		/// called after the flush operation(s) have completed.
		/// </summary>
		// Token: 0x060014B7 RID: 5303 RVA: 0x0004D65E File Offset: 0x0004B85E
		private void DisposeBatchWriterAndSetContentStreamRequestedState()
		{
			this.rawOutputContext.CloseWriter();
			this.SetState(ODataBatchWriter.BatchWriterState.OperationStreamRequested);
		}

		/// <summary>
		/// Remember a non-null Content-ID header for change set request operations.
		/// If a non-null content ID header is specified for a change set request operation, record it in the URL resolver.
		/// </summary>
		/// <param name="contentId">The Content-ID header value read from the message.</param>
		/// <remarks>
		/// Note that the content ID of this operation will only
		/// become visible once this operation has been written
		/// and OperationCompleted has been called on the URL resolver.
		/// </remarks>
		// Token: 0x060014B8 RID: 5304 RVA: 0x0004D672 File Offset: 0x0004B872
		private void RememberContentIdHeader(string contentId)
		{
			this.currentOperationContentId = contentId;
			if (contentId != null && this.urlResolver.ContainsContentId(contentId))
			{
				throw new ODataException(Strings.ODataBatchWriter_DuplicateContentIDsNotAllowed(contentId));
			}
		}

		/// <summary>
		/// Verifies that the writer is in correct state for the Flush operation.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		// Token: 0x060014B9 RID: 5305 RVA: 0x0004D698 File Offset: 0x0004B898
		private void VerifyCanFlush(bool synchronousCall)
		{
			this.rawOutputContext.VerifyNotDisposed();
			this.VerifyCallAllowed(synchronousCall);
			if (this.state == ODataBatchWriter.BatchWriterState.OperationStreamRequested)
			{
				this.ThrowODataException(Strings.ODataBatchWriter_FlushOrFlushAsyncCalledInStreamRequestedState);
			}
		}

		/// <summary>
		/// Verifies that a call is allowed to the writer.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		// Token: 0x060014BA RID: 5306 RVA: 0x0004D6C0 File Offset: 0x0004B8C0
		private void VerifyCallAllowed(bool synchronousCall)
		{
			if (synchronousCall)
			{
				if (!this.rawOutputContext.Synchronous)
				{
					throw new ODataException(Strings.ODataBatchWriter_SyncCallOnAsyncWriter);
				}
			}
			else if (this.rawOutputContext.Synchronous)
			{
				throw new ODataException(Strings.ODataBatchWriter_AsyncCallOnSyncWriter);
			}
		}

		/// <summary>
		/// Catch any exception thrown by the action passed in; in the exception case move the writer into
		/// state ExceptionThrown and then rethrow the exception.
		/// </summary>
		/// <param name="action">The action to execute.</param>
		// Token: 0x060014BB RID: 5307 RVA: 0x0004D6F8 File Offset: 0x0004B8F8
		private void InterceptException(Action action)
		{
			try
			{
				action();
			}
			catch
			{
				if (!ODataBatchWriter.IsErrorState(this.state))
				{
					this.SetState(ODataBatchWriter.BatchWriterState.Error);
				}
				throw;
			}
		}

		/// <summary>
		/// Sets a new writer state; verifies that the transition from the current state into new state is valid.
		/// </summary>
		/// <param name="newState">The writer state to transition into.</param>
		// Token: 0x060014BC RID: 5308 RVA: 0x0004D750 File Offset: 0x0004B950
		private void SetState(ODataBatchWriter.BatchWriterState newState)
		{
			this.InterceptException(delegate
			{
				this.ValidateTransition(newState);
			});
			ODataBatchWriter.BatchWriterState newState2 = newState;
			switch (newState2)
			{
			case ODataBatchWriter.BatchWriterState.BatchStarted:
				break;
			case ODataBatchWriter.BatchWriterState.ChangeSetStarted:
				this.changeSetBoundary = ODataBatchWriterUtils.CreateChangeSetBoundary(this.rawOutputContext.WritingResponse);
				break;
			default:
				if (newState2 == ODataBatchWriter.BatchWriterState.ChangeSetCompleted)
				{
					this.changeSetBoundary = null;
				}
				break;
			}
			this.state = newState;
		}

		/// <summary>
		/// Verify that the transition from the current state into new state is valid .
		/// </summary>
		/// <param name="newState">The new writer state to transition into.</param>
		// Token: 0x060014BD RID: 5309 RVA: 0x0004D7CC File Offset: 0x0004B9CC
		private void ValidateTransition(ODataBatchWriter.BatchWriterState newState)
		{
			if (!ODataBatchWriter.IsErrorState(this.state) && ODataBatchWriter.IsErrorState(newState))
			{
				return;
			}
			if (newState == ODataBatchWriter.BatchWriterState.ChangeSetStarted && this.changeSetBoundary != null)
			{
				throw new ODataException(Strings.ODataBatchWriter_CannotStartChangeSetWithActiveChangeSet);
			}
			if (newState == ODataBatchWriter.BatchWriterState.ChangeSetCompleted && this.changeSetBoundary == null)
			{
				throw new ODataException(Strings.ODataBatchWriter_CannotCompleteChangeSetWithoutActiveChangeSet);
			}
			if (newState == ODataBatchWriter.BatchWriterState.BatchCompleted && this.changeSetBoundary != null)
			{
				throw new ODataException(Strings.ODataBatchWriter_CannotCompleteBatchWithActiveChangeSet);
			}
			switch (this.state)
			{
			case ODataBatchWriter.BatchWriterState.Start:
				if (newState != ODataBatchWriter.BatchWriterState.BatchStarted)
				{
					throw new ODataException(Strings.ODataBatchWriter_InvalidTransitionFromStart);
				}
				break;
			case ODataBatchWriter.BatchWriterState.BatchStarted:
				if (newState != ODataBatchWriter.BatchWriterState.ChangeSetStarted && newState != ODataBatchWriter.BatchWriterState.OperationCreated && newState != ODataBatchWriter.BatchWriterState.BatchCompleted)
				{
					throw new ODataException(Strings.ODataBatchWriter_InvalidTransitionFromBatchStarted);
				}
				break;
			case ODataBatchWriter.BatchWriterState.ChangeSetStarted:
				if (newState != ODataBatchWriter.BatchWriterState.OperationCreated && newState != ODataBatchWriter.BatchWriterState.ChangeSetCompleted)
				{
					throw new ODataException(Strings.ODataBatchWriter_InvalidTransitionFromChangeSetStarted);
				}
				break;
			case ODataBatchWriter.BatchWriterState.OperationCreated:
				if (newState != ODataBatchWriter.BatchWriterState.OperationCreated && newState != ODataBatchWriter.BatchWriterState.OperationStreamRequested && newState != ODataBatchWriter.BatchWriterState.ChangeSetStarted && newState != ODataBatchWriter.BatchWriterState.ChangeSetCompleted && newState != ODataBatchWriter.BatchWriterState.BatchCompleted)
				{
					throw new ODataException(Strings.ODataBatchWriter_InvalidTransitionFromOperationCreated);
				}
				break;
			case ODataBatchWriter.BatchWriterState.OperationStreamRequested:
				if (newState != ODataBatchWriter.BatchWriterState.OperationStreamDisposed)
				{
					throw new ODataException(Strings.ODataBatchWriter_InvalidTransitionFromOperationContentStreamRequested);
				}
				break;
			case ODataBatchWriter.BatchWriterState.OperationStreamDisposed:
				if (newState != ODataBatchWriter.BatchWriterState.OperationCreated && newState != ODataBatchWriter.BatchWriterState.ChangeSetStarted && newState != ODataBatchWriter.BatchWriterState.ChangeSetCompleted && newState != ODataBatchWriter.BatchWriterState.BatchCompleted)
				{
					throw new ODataException(Strings.ODataBatchWriter_InvalidTransitionFromOperationContentStreamDisposed);
				}
				break;
			case ODataBatchWriter.BatchWriterState.ChangeSetCompleted:
				if (newState != ODataBatchWriter.BatchWriterState.BatchCompleted && newState != ODataBatchWriter.BatchWriterState.ChangeSetStarted && newState != ODataBatchWriter.BatchWriterState.OperationCreated)
				{
					throw new ODataException(Strings.ODataBatchWriter_InvalidTransitionFromChangeSetCompleted);
				}
				break;
			case ODataBatchWriter.BatchWriterState.BatchCompleted:
				throw new ODataException(Strings.ODataBatchWriter_InvalidTransitionFromBatchCompleted);
			case ODataBatchWriter.BatchWriterState.Error:
				if (newState != ODataBatchWriter.BatchWriterState.Error)
				{
					throw new ODataException(Strings.ODataWriterCore_InvalidTransitionFromError(this.state.ToString(), newState.ToString()));
				}
				break;
			default:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataBatchWriter_ValidateTransition_UnreachableCodePath));
			}
		}

		/// <summary>
		/// Validates that the batch writer is ready to process a new write request.
		/// </summary>
		// Token: 0x060014BE RID: 5310 RVA: 0x0004D96E File Offset: 0x0004BB6E
		private void ValidateWriterReady()
		{
			this.rawOutputContext.VerifyNotDisposed();
			if (this.state == ODataBatchWriter.BatchWriterState.OperationStreamRequested)
			{
				throw new ODataException(Strings.ODataBatchWriter_InvalidTransitionFromOperationContentStreamRequested);
			}
		}

		/// <summary>
		/// Write any pending headers for the current operation message (if any).
		/// </summary>
		/// <param name="reportMessageCompleted">
		/// A flag to control whether after writing the pending data we report writing the message to be completed or not.
		/// </param>
		// Token: 0x060014BF RID: 5311 RVA: 0x0004D990 File Offset: 0x0004BB90
		private void WritePendingMessageData(bool reportMessageCompleted)
		{
			if (this.CurrentOperationMessage != null)
			{
				if (this.CurrentOperationResponseMessage != null)
				{
					int statusCode = this.CurrentOperationResponseMessage.StatusCode;
					string statusMessage = HttpUtils.GetStatusMessage(statusCode);
					this.rawOutputContext.TextWriter.WriteLine("{0} {1} {2}", "HTTP/1.1", statusCode, statusMessage);
				}
				bool flag = this.CurrentOperationRequestMessage != null && this.changeSetBoundary != null;
				string text = null;
				IEnumerable<KeyValuePair<string, string>> headers = this.CurrentOperationMessage.Headers;
				if (headers != null)
				{
					foreach (KeyValuePair<string, string> keyValuePair in headers)
					{
						string key = keyValuePair.Key;
						string value = keyValuePair.Value;
						this.rawOutputContext.TextWriter.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0}: {1}", new object[] { key, value }));
						if (flag && string.CompareOrdinal("Content-ID", key) == 0)
						{
							text = value;
						}
					}
				}
				if (flag)
				{
					this.RememberContentIdHeader(text);
				}
				this.rawOutputContext.TextWriter.WriteLine();
				if (reportMessageCompleted)
				{
					this.CurrentOperationMessage.PartHeaderProcessingCompleted();
					this.CurrentOperationRequestMessage = null;
					this.CurrentOperationResponseMessage = null;
				}
			}
		}

		/// <summary>
		/// Writes the start boundary for an operation. This is either the batch or the changeset boundary.
		/// </summary>
		// Token: 0x060014C0 RID: 5312 RVA: 0x0004DAE0 File Offset: 0x0004BCE0
		private void WriteStartBoundaryForOperation()
		{
			if (this.changeSetBoundary == null)
			{
				ODataBatchWriterUtils.WriteStartBoundary(this.rawOutputContext.TextWriter, this.batchBoundary, !this.batchStartBoundaryWritten);
				this.batchStartBoundaryWritten = true;
				return;
			}
			ODataBatchWriterUtils.WriteStartBoundary(this.rawOutputContext.TextWriter, this.changeSetBoundary, !this.changesetStartBoundaryWritten);
			this.changesetStartBoundaryWritten = true;
		}

		/// <summary>
		/// Sets the 'Error' state and then throws an ODataException with the specified error message.
		/// </summary>
		/// <param name="errorMessage">The error message for the exception.</param>
		// Token: 0x060014C1 RID: 5313 RVA: 0x0004DB42 File Offset: 0x0004BD42
		private void ThrowODataException(string errorMessage)
		{
			this.SetState(ODataBatchWriter.BatchWriterState.Error);
			throw new ODataException(errorMessage);
		}

		/// <summary>
		/// Increases the size of the current batch message; throws if the allowed limit is exceeded.
		/// </summary>
		// Token: 0x060014C2 RID: 5314 RVA: 0x0004DB54 File Offset: 0x0004BD54
		private void IncreaseBatchSize()
		{
			this.currentBatchSize += 1U;
			if ((ulong)this.currentBatchSize > (ulong)((long)this.rawOutputContext.MessageWriterSettings.MessageQuotas.MaxPartsPerBatch))
			{
				throw new ODataException(Strings.ODataBatchWriter_MaxBatchSizeExceeded(this.rawOutputContext.MessageWriterSettings.MessageQuotas.MaxPartsPerBatch));
			}
		}

		/// <summary>
		/// Increases the size of the current change set; throws if the allowed limit is exceeded.
		/// </summary>
		// Token: 0x060014C3 RID: 5315 RVA: 0x0004DBB4 File Offset: 0x0004BDB4
		private void IncreaseChangeSetSize()
		{
			this.currentChangeSetSize += 1U;
			if ((ulong)this.currentChangeSetSize > (ulong)((long)this.rawOutputContext.MessageWriterSettings.MessageQuotas.MaxOperationsPerChangeset))
			{
				throw new ODataException(Strings.ODataBatchWriter_MaxChangeSetSizeExceeded(this.rawOutputContext.MessageWriterSettings.MessageQuotas.MaxOperationsPerChangeset));
			}
		}

		/// <summary>
		/// Resets the size of the current change set to 0.
		/// </summary>
		// Token: 0x060014C4 RID: 5316 RVA: 0x0004DC13 File Offset: 0x0004BE13
		private void ResetChangeSetSize()
		{
			this.currentChangeSetSize = 0U;
		}

		/// <summary>The output context to write to.</summary>
		// Token: 0x0400073F RID: 1855
		private readonly ODataRawOutputContext rawOutputContext;

		/// <summary>The boundary string for the batch structure itself.</summary>
		// Token: 0x04000740 RID: 1856
		private readonly string batchBoundary;

		/// <summary>The batch-specific URL resolver that stores the content IDs found in a changeset and supports resolving cross-referencing URLs.</summary>
		// Token: 0x04000741 RID: 1857
		private readonly ODataBatchUrlResolver urlResolver;

		/// <summary>The state the writer currently is in.</summary>
		// Token: 0x04000742 RID: 1858
		private ODataBatchWriter.BatchWriterState state;

		/// <summary>
		/// The boundary string for the current changeset (only set when writing a changeset, 
		/// e.g., after WriteStartChangeSet has been called and before WriteEndChangeSet is called).
		/// </summary>
		/// <remarks>When not writing a changeset this field is null.</remarks>
		// Token: 0x04000743 RID: 1859
		private string changeSetBoundary;

		/// <summary>
		/// A flag to indicate whether the batch start boundary has been written or not; important to support writing of empty batches.
		/// </summary>
		// Token: 0x04000744 RID: 1860
		private bool batchStartBoundaryWritten;

		/// <summary>
		/// A flags to indicate whether the current changeset start boundary has been written or not.
		/// This is false if a changeset has been started by no changeset boundary was written, and true once the first changeset
		/// boundary for the current changeset has been written.
		/// </summary>
		// Token: 0x04000745 RID: 1861
		private bool changesetStartBoundaryWritten;

		/// <summary>The request message for the operation that is currently written if it's a request; 
		/// or null if no part is written right now or it's a response part.</summary>
		// Token: 0x04000746 RID: 1862
		private ODataBatchOperationRequestMessage currentOperationRequestMessage;

		/// <summary>The response message for the operation that is currently written if it's a response; 
		/// or null if no part is written right now or it's a request part.</summary>
		// Token: 0x04000747 RID: 1863
		private ODataBatchOperationResponseMessage currentOperationResponseMessage;

		/// <summary>
		/// The value of the Content-ID header of the current operation (or null if no Content-ID header exists).
		/// </summary>
		/// <remarks>
		/// Note that the current Content-ID header is not included immediately in the content ID cache
		/// since the current content ID will only be visible to subsequent operations.
		/// </remarks>
		// Token: 0x04000748 RID: 1864
		private string currentOperationContentId;

		/// <summary>The current size of the batch message, i.e., how many query operations and changesets have been written.</summary>
		// Token: 0x04000749 RID: 1865
		private uint currentBatchSize;

		/// <summary>The current size of the active changeset, i.e., how many request have been written for the changeset.</summary>
		// Token: 0x0400074A RID: 1866
		private uint currentChangeSetSize;

		/// <summary>
		/// An enumeration representing the current state of the writer.
		/// </summary>
		// Token: 0x02000272 RID: 626
		private enum BatchWriterState
		{
			/// <summary>The writer is in initial state; nothing has been written yet.</summary>
			// Token: 0x0400074C RID: 1868
			Start,
			/// <summary>WriteStartBatch has been called.</summary>
			// Token: 0x0400074D RID: 1869
			BatchStarted,
			/// <summary>WriteStartChangeSet has been called.</summary>
			// Token: 0x0400074E RID: 1870
			ChangeSetStarted,
			/// <summary>CreateOperationRequestMessage/CreateOperationResponseMessage has been called.</summary>
			// Token: 0x0400074F RID: 1871
			OperationCreated,
			/// <summary>
			/// ODataMessage.GetStreamAsync() has been called on an operation which caused a <see cref="T:Microsoft.Data.OData.ODataBatchOperationStream" /> to be created; 
			/// the batch writer is unusable while an operation is being written.
			/// </summary>
			// Token: 0x04000750 RID: 1872
			OperationStreamRequested,
			/// <summary>The stream for writing the content of an operation has been disposed. The batch writer can now be used again.</summary>
			// Token: 0x04000751 RID: 1873
			OperationStreamDisposed,
			/// <summary>WriteEndChangeSet has been called.</summary>
			// Token: 0x04000752 RID: 1874
			ChangeSetCompleted,
			/// <summary>WriteEndBatch has been called.</summary>
			// Token: 0x04000753 RID: 1875
			BatchCompleted,
			/// <summary>The writer is in error state; nothing can be written anymore except the error payload.</summary>
			// Token: 0x04000754 RID: 1876
			Error
		}
	}
}
