using System;
using System.Text;
using System.Threading.Tasks;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class for reading OData batch messages; also verifies the proper sequence of read calls on the reader.
	/// </summary>
	// Token: 0x0200024D RID: 589
	public sealed class ODataBatchReader : IODataBatchOperationListener
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="inputContext">The input context to read the content from.</param>
		/// <param name="batchBoundary">The boundary string for the batch structure itself.</param>
		/// <param name="batchEncoding">The encoding to use to read from the batch stream.</param>
		/// <param name="synchronous">true if the reader is created for synchronous operation; false for asynchronous.</param>
		// Token: 0x060012DF RID: 4831 RVA: 0x00046F95 File Offset: 0x00045195
		internal ODataBatchReader(ODataRawInputContext inputContext, string batchBoundary, Encoding batchEncoding, bool synchronous)
		{
			this.inputContext = inputContext;
			this.synchronous = synchronous;
			this.urlResolver = new ODataBatchUrlResolver(inputContext.UrlResolver);
			this.batchStream = new ODataBatchReaderStream(inputContext, batchBoundary, batchEncoding);
		}

		/// <summary>Gets the current state of the batch reader.</summary>
		/// <returns>The current state of the batch reader.</returns>
		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x060012E0 RID: 4832 RVA: 0x00046FCB File Offset: 0x000451CB
		// (set) Token: 0x060012E1 RID: 4833 RVA: 0x00046FDE File Offset: 0x000451DE
		public ODataBatchReaderState State
		{
			get
			{
				this.inputContext.VerifyNotDisposed();
				return this.batchReaderState;
			}
			private set
			{
				this.batchReaderState = value;
			}
		}

		/// <summary> Reads the next part from the batch message payload. </summary>
		/// <returns>True if more items were read; otherwise false.</returns>
		// Token: 0x060012E2 RID: 4834 RVA: 0x00046FE7 File Offset: 0x000451E7
		public bool Read()
		{
			this.VerifyCanRead(true);
			return this.InterceptException<bool>(new Func<bool>(this.ReadSynchronously));
		}

		/// <summary>Asynchronously reads the next part from the batch message payload.</summary>
		/// <returns>A task that when completed indicates whether more items were read.</returns>
		// Token: 0x060012E3 RID: 4835 RVA: 0x0004700B File Offset: 0x0004520B
		public Task<bool> ReadAsync()
		{
			this.VerifyCanRead(false);
			return this.ReadAsynchronously().FollowOnFaultWith<bool>(delegate(Task<bool> t)
			{
				this.State = ODataBatchReaderState.Exception;
			});
		}

		/// <summary>Returns an <see cref="T:Microsoft.Data.OData.ODataBatchOperationRequestMessage" /> for reading the content of a batch operation.</summary>
		/// <returns>A request message for reading the content of a batch operation.</returns>
		// Token: 0x060012E4 RID: 4836 RVA: 0x0004702B File Offset: 0x0004522B
		public ODataBatchOperationRequestMessage CreateOperationRequestMessage()
		{
			this.VerifyCanCreateOperationRequestMessage(true);
			return this.InterceptException<ODataBatchOperationRequestMessage>(new Func<ODataBatchOperationRequestMessage>(this.CreateOperationRequestMessageImplementation));
		}

		/// <summary>Asynchronously returns an <see cref="T:Microsoft.Data.OData.ODataBatchOperationRequestMessage" /> for reading the content of a batch operation.</summary>
		/// <returns>A task that when completed returns a request message for reading the content of a batch operation.</returns>
		// Token: 0x060012E5 RID: 4837 RVA: 0x0004704F File Offset: 0x0004524F
		public Task<ODataBatchOperationRequestMessage> CreateOperationRequestMessageAsync()
		{
			this.VerifyCanCreateOperationRequestMessage(false);
			return TaskUtils.GetTaskForSynchronousOperation<ODataBatchOperationRequestMessage>(new Func<ODataBatchOperationRequestMessage>(this.CreateOperationRequestMessageImplementation)).FollowOnFaultWith<ODataBatchOperationRequestMessage>(delegate(Task<ODataBatchOperationRequestMessage> t)
			{
				this.State = ODataBatchReaderState.Exception;
			});
		}

		/// <summary>Returns an <see cref="T:Microsoft.Data.OData.ODataBatchOperationResponseMessage" /> for reading the content of a batch operation.</summary>
		/// <returns>A response message for reading the content of a batch operation.</returns>
		// Token: 0x060012E6 RID: 4838 RVA: 0x0004707A File Offset: 0x0004527A
		public ODataBatchOperationResponseMessage CreateOperationResponseMessage()
		{
			this.VerifyCanCreateOperationResponseMessage(true);
			return this.InterceptException<ODataBatchOperationResponseMessage>(new Func<ODataBatchOperationResponseMessage>(this.CreateOperationResponseMessageImplementation));
		}

		/// <summary>Asynchronously returns an <see cref="T:Microsoft.Data.OData.ODataBatchOperationResponseMessage" /> for reading the content of a batch operation.</summary>
		/// <returns>A task that when completed returns a response message for reading the content of a batch operation.</returns>
		// Token: 0x060012E7 RID: 4839 RVA: 0x0004709E File Offset: 0x0004529E
		public Task<ODataBatchOperationResponseMessage> CreateOperationResponseMessageAsync()
		{
			this.VerifyCanCreateOperationResponseMessage(false);
			return TaskUtils.GetTaskForSynchronousOperation<ODataBatchOperationResponseMessage>(new Func<ODataBatchOperationResponseMessage>(this.CreateOperationResponseMessageImplementation)).FollowOnFaultWith<ODataBatchOperationResponseMessage>(delegate(Task<ODataBatchOperationResponseMessage> t)
			{
				this.State = ODataBatchReaderState.Exception;
			});
		}

		/// <summary>
		/// This method is called to notify that the content stream for a batch operation has been requested.
		/// </summary>
		// Token: 0x060012E8 RID: 4840 RVA: 0x000470C9 File Offset: 0x000452C9
		void IODataBatchOperationListener.BatchOperationContentStreamRequested()
		{
			this.operationState = ODataBatchReader.OperationState.StreamRequested;
		}

		/// <summary>
		/// This method is called to notify that the content stream for a batch operation has been requested.
		/// </summary>
		/// <returns>
		/// A task representing any action that is running as part of the status change of the reader; 
		/// null if no such action exists.
		/// </returns>
		// Token: 0x060012E9 RID: 4841 RVA: 0x000470D2 File Offset: 0x000452D2
		Task IODataBatchOperationListener.BatchOperationContentStreamRequestedAsync()
		{
			this.operationState = ODataBatchReader.OperationState.StreamRequested;
			return TaskUtils.CompletedTask;
		}

		/// <summary>
		/// This method is called to notify that the content stream of a batch operation has been disposed.
		/// </summary>
		// Token: 0x060012EA RID: 4842 RVA: 0x000470E0 File Offset: 0x000452E0
		void IODataBatchOperationListener.BatchOperationContentStreamDisposed()
		{
			this.operationState = ODataBatchReader.OperationState.StreamDisposed;
		}

		/// <summary>
		/// Returns the next state of the batch reader after an end boundary has been found.
		/// </summary>
		/// <returns>The next state of the batch reader.</returns>
		// Token: 0x060012EB RID: 4843 RVA: 0x000470EC File Offset: 0x000452EC
		private ODataBatchReaderState GetEndBoundaryState()
		{
			switch (this.batchReaderState)
			{
			case ODataBatchReaderState.Initial:
				return ODataBatchReaderState.Completed;
			case ODataBatchReaderState.Operation:
				if (this.batchStream.ChangeSetBoundary != null)
				{
					return ODataBatchReaderState.ChangesetEnd;
				}
				return ODataBatchReaderState.Completed;
			case ODataBatchReaderState.ChangesetStart:
				return ODataBatchReaderState.ChangesetEnd;
			case ODataBatchReaderState.ChangesetEnd:
				return ODataBatchReaderState.Completed;
			case ODataBatchReaderState.Completed:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataBatchReader_GetEndBoundary_Completed));
			case ODataBatchReaderState.Exception:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataBatchReader_GetEndBoundary_Exception));
			default:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataBatchReader_GetEndBoundary_UnknownValue));
			}
		}

		/// <summary>
		/// Reads the next part from the batch message payload.
		/// </summary>
		/// <returns>true if more information was read; otherwise false.</returns>
		// Token: 0x060012EC RID: 4844 RVA: 0x0004716C File Offset: 0x0004536C
		private bool ReadSynchronously()
		{
			return this.ReadImplementation();
		}

		/// <summary>
		/// Asynchronously reads the next part from the batch message payload.
		/// </summary>
		/// <returns>A task that when completed indicates whether more information was read.</returns>
		// Token: 0x060012ED RID: 4845 RVA: 0x00047174 File Offset: 0x00045374
		private Task<bool> ReadAsynchronously()
		{
			return TaskUtils.GetTaskForSynchronousOperation<bool>(new Func<bool>(this.ReadImplementation));
		}

		/// <summary>
		/// Continues reading from the batch message payload.
		/// </summary>
		/// <returns>true if more items were read; otherwise false.</returns>
		// Token: 0x060012EE RID: 4846 RVA: 0x00047188 File Offset: 0x00045388
		private bool ReadImplementation()
		{
			switch (this.State)
			{
			case ODataBatchReaderState.Initial:
				this.batchReaderState = this.SkipToNextPartAndReadHeaders();
				break;
			case ODataBatchReaderState.Operation:
				if (this.operationState == ODataBatchReader.OperationState.None)
				{
					throw new ODataException(Strings.ODataBatchReader_NoMessageWasCreatedForOperation);
				}
				this.operationState = ODataBatchReader.OperationState.None;
				if (this.contentIdToAddOnNextRead != null)
				{
					this.urlResolver.AddContentId(this.contentIdToAddOnNextRead);
					this.contentIdToAddOnNextRead = null;
				}
				this.batchReaderState = this.SkipToNextPartAndReadHeaders();
				break;
			case ODataBatchReaderState.ChangesetStart:
				this.batchReaderState = this.SkipToNextPartAndReadHeaders();
				break;
			case ODataBatchReaderState.ChangesetEnd:
				this.ResetChangeSetSize();
				this.batchStream.ResetChangeSetBoundary();
				this.batchReaderState = this.SkipToNextPartAndReadHeaders();
				break;
			case ODataBatchReaderState.Completed:
			case ODataBatchReaderState.Exception:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataBatchReader_ReadImplementation));
			default:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataBatchReader_ReadImplementation));
			}
			return this.batchReaderState != ODataBatchReaderState.Completed && this.batchReaderState != ODataBatchReaderState.Exception;
		}

		/// <summary>
		/// Skips all data in the stream until the next part is detected; then reads the part's request/response line and headers.
		/// </summary>
		/// <returns>The next state of the batch reader after skipping to the next part and reading the part's beginning.</returns>
		// Token: 0x060012EF RID: 4847 RVA: 0x00047280 File Offset: 0x00045480
		private ODataBatchReaderState SkipToNextPartAndReadHeaders()
		{
			bool flag;
			bool flag2;
			if (this.batchStream.SkipToBoundary(out flag, out flag2))
			{
				ODataBatchReaderState odataBatchReaderState;
				if (flag || flag2)
				{
					odataBatchReaderState = this.GetEndBoundaryState();
					if (odataBatchReaderState == ODataBatchReaderState.ChangesetEnd)
					{
						this.urlResolver.Reset();
					}
				}
				else
				{
					bool flag3 = this.batchStream.ChangeSetBoundary != null;
					bool flag4 = this.batchStream.ProcessPartHeader();
					if (flag3)
					{
						odataBatchReaderState = ODataBatchReaderState.Operation;
						this.IncreaseChangeSetSize();
					}
					else
					{
						odataBatchReaderState = (flag4 ? ODataBatchReaderState.ChangesetStart : ODataBatchReaderState.Operation);
						this.IncreaseBatchSize();
					}
				}
				return odataBatchReaderState;
			}
			if (this.batchStream.ChangeSetBoundary == null)
			{
				return ODataBatchReaderState.Completed;
			}
			return ODataBatchReaderState.ChangesetEnd;
		}

		/// <summary>
		/// Returns the cached <see cref="T:Microsoft.Data.OData.ODataBatchOperationRequestMessage" /> for reading the content of an operation 
		/// in a batch request.
		/// </summary>
		/// <returns>The message that can be used to read the content of the batch request operation from.</returns>
		// Token: 0x060012F0 RID: 4848 RVA: 0x00047310 File Offset: 0x00045510
		private ODataBatchOperationRequestMessage CreateOperationRequestMessageImplementation()
		{
			this.operationState = ODataBatchReader.OperationState.MessageCreated;
			string text = this.batchStream.ReadFirstNonEmptyLine();
			string text2;
			Uri uri;
			this.ParseRequestLine(text, out text2, out uri);
			ODataBatchOperationHeaders odataBatchOperationHeaders = this.batchStream.ReadHeaders();
			ODataBatchOperationRequestMessage odataBatchOperationRequestMessage = ODataBatchOperationRequestMessage.CreateReadMessage(this.batchStream, text2, uri, odataBatchOperationHeaders, this, this.urlResolver);
			string text3;
			if (odataBatchOperationHeaders.TryGetValue("Content-ID", out text3))
			{
				if (text3 != null && this.urlResolver.ContainsContentId(text3))
				{
					throw new ODataException(Strings.ODataBatchReader_DuplicateContentIDsNotAllowed(text3));
				}
				this.contentIdToAddOnNextRead = text3;
			}
			return odataBatchOperationRequestMessage;
		}

		/// <summary>
		/// Returns the cached <see cref="T:Microsoft.Data.OData.ODataBatchOperationRequestMessage" /> for reading the content of an operation 
		/// in a batch request.
		/// </summary>
		/// <returns>The message that can be used to read the content of the batch request operation from.</returns>
		// Token: 0x060012F1 RID: 4849 RVA: 0x00047398 File Offset: 0x00045598
		private ODataBatchOperationResponseMessage CreateOperationResponseMessageImplementation()
		{
			this.operationState = ODataBatchReader.OperationState.MessageCreated;
			string text = this.batchStream.ReadFirstNonEmptyLine();
			int num = this.ParseResponseLine(text);
			ODataBatchOperationHeaders odataBatchOperationHeaders = this.batchStream.ReadHeaders();
			return ODataBatchOperationResponseMessage.CreateReadMessage(this.batchStream, num, odataBatchOperationHeaders, this, this.urlResolver.BatchMessageUrlResolver);
		}

		/// <summary>
		/// Parses the request line of a batch operation request.
		/// </summary>
		/// <param name="requestLine">The request line as a string.</param>
		/// <param name="httpMethod">The parsed HTTP method of the request.</param>
		/// <param name="requestUri">The parsed <see cref="T:System.Uri" /> of the request.</param>
		// Token: 0x060012F2 RID: 4850 RVA: 0x000473E8 File Offset: 0x000455E8
		private void ParseRequestLine(string requestLine, out string httpMethod, out Uri requestUri)
		{
			int num = requestLine.IndexOf(' ');
			if (num <= 0 || requestLine.Length - 3 <= num)
			{
				throw new ODataException(Strings.ODataBatchReaderStream_InvalidRequestLine(requestLine));
			}
			int num2 = requestLine.LastIndexOf(' ');
			if (num2 < 0 || num2 - num - 1 <= 0 || requestLine.Length - 1 <= num2)
			{
				throw new ODataException(Strings.ODataBatchReaderStream_InvalidRequestLine(requestLine));
			}
			httpMethod = requestLine.Substring(0, num);
			string text = requestLine.Substring(num + 1, num2 - num - 1);
			string text2 = requestLine.Substring(num2 + 1);
			if (string.CompareOrdinal("HTTP/1.1", text2) != 0)
			{
				throw new ODataException(Strings.ODataBatchReaderStream_InvalidHttpVersionSpecified(text2, "HTTP/1.1"));
			}
			HttpUtils.ValidateHttpMethod(httpMethod);
			if (this.batchStream.ChangeSetBoundary == null)
			{
				if (!HttpUtils.IsQueryMethod(httpMethod))
				{
					throw new ODataException(Strings.ODataBatch_InvalidHttpMethodForQueryOperation(httpMethod));
				}
			}
			else if (HttpUtils.IsQueryMethod(httpMethod))
			{
				throw new ODataException(Strings.ODataBatch_InvalidHttpMethodForChangeSetRequest(httpMethod));
			}
			requestUri = new Uri(text, UriKind.RelativeOrAbsolute);
			requestUri = ODataBatchUtils.CreateOperationRequestUri(requestUri, this.inputContext.MessageReaderSettings.BaseUri, this.urlResolver);
		}

		/// <summary>
		/// Parses the response line of a batch operation response.
		/// </summary>
		/// <param name="responseLine">The response line as a string.</param>
		/// <returns>The parsed status code from the response line.</returns>
		// Token: 0x060012F3 RID: 4851 RVA: 0x000474F0 File Offset: 0x000456F0
		private int ParseResponseLine(string responseLine)
		{
			int num = responseLine.IndexOf(' ');
			if (num <= 0 || responseLine.Length - 3 <= num)
			{
				throw new ODataException(Strings.ODataBatchReaderStream_InvalidResponseLine(responseLine));
			}
			int num2 = responseLine.IndexOf(' ', num + 1);
			if (num2 < 0 || num2 - num - 1 <= 0 || responseLine.Length - 1 <= num2)
			{
				throw new ODataException(Strings.ODataBatchReaderStream_InvalidResponseLine(responseLine));
			}
			string text = responseLine.Substring(0, num);
			string text2 = responseLine.Substring(num + 1, num2 - num - 1);
			if (string.CompareOrdinal("HTTP/1.1", text) != 0)
			{
				throw new ODataException(Strings.ODataBatchReaderStream_InvalidHttpVersionSpecified(text, "HTTP/1.1"));
			}
			int num3;
			if (!int.TryParse(text2, out num3))
			{
				throw new ODataException(Strings.ODataBatchReaderStream_NonIntegerHttpStatusCode(text2));
			}
			return num3;
		}

		/// <summary>
		/// Verifies that calling CreateOperationRequestMessage if valid.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		// Token: 0x060012F4 RID: 4852 RVA: 0x000475A0 File Offset: 0x000457A0
		private void VerifyCanCreateOperationRequestMessage(bool synchronousCall)
		{
			this.VerifyReaderReady();
			this.VerifyCallAllowed(synchronousCall);
			if (this.inputContext.ReadingResponse)
			{
				this.ThrowODataException(Strings.ODataBatchReader_CannotCreateRequestOperationWhenReadingResponse);
			}
			if (this.State != ODataBatchReaderState.Operation)
			{
				this.ThrowODataException(Strings.ODataBatchReader_InvalidStateForCreateOperationRequestMessage(this.State));
			}
			if (this.operationState != ODataBatchReader.OperationState.None)
			{
				this.ThrowODataException(Strings.ODataBatchReader_OperationRequestMessageAlreadyCreated);
			}
		}

		/// <summary>
		/// Verifies that calling CreateOperationResponseMessage if valid.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		// Token: 0x060012F5 RID: 4853 RVA: 0x00047604 File Offset: 0x00045804
		private void VerifyCanCreateOperationResponseMessage(bool synchronousCall)
		{
			this.VerifyReaderReady();
			this.VerifyCallAllowed(synchronousCall);
			if (!this.inputContext.ReadingResponse)
			{
				this.ThrowODataException(Strings.ODataBatchReader_CannotCreateResponseOperationWhenReadingRequest);
			}
			if (this.State != ODataBatchReaderState.Operation)
			{
				this.ThrowODataException(Strings.ODataBatchReader_InvalidStateForCreateOperationResponseMessage(this.State));
			}
			if (this.operationState != ODataBatchReader.OperationState.None)
			{
				this.ThrowODataException(Strings.ODataBatchReader_OperationResponseMessageAlreadyCreated);
			}
		}

		/// <summary>
		/// Verifies that calling Read is valid.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		// Token: 0x060012F6 RID: 4854 RVA: 0x00047668 File Offset: 0x00045868
		private void VerifyCanRead(bool synchronousCall)
		{
			this.VerifyReaderReady();
			this.VerifyCallAllowed(synchronousCall);
			if (this.State == ODataBatchReaderState.Exception || this.State == ODataBatchReaderState.Completed)
			{
				throw new ODataException(Strings.ODataBatchReader_ReadOrReadAsyncCalledInInvalidState(this.State));
			}
		}

		/// <summary>
		/// Validates that the batch reader is ready to process a new read or create message request.
		/// </summary>
		// Token: 0x060012F7 RID: 4855 RVA: 0x0004769F File Offset: 0x0004589F
		private void VerifyReaderReady()
		{
			this.inputContext.VerifyNotDisposed();
			if (this.operationState == ODataBatchReader.OperationState.StreamRequested)
			{
				throw new ODataException(Strings.ODataBatchReader_CannotUseReaderWhileOperationStreamActive);
			}
		}

		/// <summary>
		/// Verifies that a call is allowed to the reader.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		// Token: 0x060012F8 RID: 4856 RVA: 0x000476C0 File Offset: 0x000458C0
		private void VerifyCallAllowed(bool synchronousCall)
		{
			if (synchronousCall)
			{
				if (!this.synchronous)
				{
					throw new ODataException(Strings.ODataBatchReader_SyncCallOnAsyncReader);
				}
			}
			else if (this.synchronous)
			{
				throw new ODataException(Strings.ODataBatchReader_AsyncCallOnSyncReader);
			}
		}

		/// <summary>
		/// Increases the size of the current batch message; throws if the allowed limit is exceeded.
		/// </summary>
		// Token: 0x060012F9 RID: 4857 RVA: 0x000476EC File Offset: 0x000458EC
		private void IncreaseBatchSize()
		{
			this.currentBatchSize += 1U;
			if ((ulong)this.currentBatchSize > (ulong)((long)this.inputContext.MessageReaderSettings.MessageQuotas.MaxPartsPerBatch))
			{
				throw new ODataException(Strings.ODataBatchReader_MaxBatchSizeExceeded(this.inputContext.MessageReaderSettings.MessageQuotas.MaxPartsPerBatch));
			}
		}

		/// <summary>
		/// Increases the size of the current change set; throws if the allowed limit is exceeded.
		/// </summary>
		// Token: 0x060012FA RID: 4858 RVA: 0x0004774C File Offset: 0x0004594C
		private void IncreaseChangeSetSize()
		{
			this.currentChangeSetSize += 1U;
			if ((ulong)this.currentChangeSetSize > (ulong)((long)this.inputContext.MessageReaderSettings.MessageQuotas.MaxOperationsPerChangeset))
			{
				throw new ODataException(Strings.ODataBatchReader_MaxChangeSetSizeExceeded(this.inputContext.MessageReaderSettings.MessageQuotas.MaxOperationsPerChangeset));
			}
		}

		/// <summary>
		/// Resets the size of the current change set to 0.
		/// </summary>
		// Token: 0x060012FB RID: 4859 RVA: 0x000477AB File Offset: 0x000459AB
		private void ResetChangeSetSize()
		{
			this.currentChangeSetSize = 0U;
		}

		/// <summary>
		/// Sets the 'Exception' state and then throws an ODataException with the specified error message.
		/// </summary>
		/// <param name="errorMessage">The error message for the exception.</param>
		// Token: 0x060012FC RID: 4860 RVA: 0x000477B4 File Offset: 0x000459B4
		private void ThrowODataException(string errorMessage)
		{
			this.State = ODataBatchReaderState.Exception;
			throw new ODataException(errorMessage);
		}

		/// <summary>
		/// Catch any exception thrown by the action passed in; in the exception case move the writer into
		/// state Exception and then rethrow the exception.
		/// </summary>
		/// <typeparam name="T">The type of the result returned from the <paramref name="action" />.</typeparam>
		/// <param name="action">The action to execute.</param>
		/// <returns>The result of the <paramref name="action" />.</returns>
		// Token: 0x060012FD RID: 4861 RVA: 0x000477C4 File Offset: 0x000459C4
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
					this.State = ODataBatchReaderState.Exception;
				}
				throw;
			}
			return t;
		}

		/// <summary>The input context to read the content from.</summary>
		// Token: 0x040006C2 RID: 1730
		private readonly ODataRawInputContext inputContext;

		/// <summary>The batch stream used by the batch reader to devide a batch payload into parts.</summary>
		// Token: 0x040006C3 RID: 1731
		private readonly ODataBatchReaderStream batchStream;

		/// <summary>True if the writer was created for synchronous operation; false for asynchronous.</summary>
		// Token: 0x040006C4 RID: 1732
		private readonly bool synchronous;

		/// <summary>The batch-specific URL resolver that stores the content IDs found in a changeset and supports resolving cross-referencing URLs.</summary>
		// Token: 0x040006C5 RID: 1733
		private readonly ODataBatchUrlResolver urlResolver;

		/// <summary>The current state of the batch reader.</summary>
		// Token: 0x040006C6 RID: 1734
		private ODataBatchReaderState batchReaderState;

		/// <summary>The current size of the batch message, i.e., how many query operations and changesets have been read.</summary>
		// Token: 0x040006C7 RID: 1735
		private uint currentBatchSize;

		/// <summary>The current size of the active changeset, i.e., how many operations have been read for the changeset.</summary>
		// Token: 0x040006C8 RID: 1736
		private uint currentChangeSetSize;

		/// <summary>An enumeration tracking the state of the current batch operation.</summary>
		// Token: 0x040006C9 RID: 1737
		private ODataBatchReader.OperationState operationState;

		/// <summary>The value of the content ID header of the current part.</summary>
		/// <remarks>
		/// The content ID header of the current part should only be visible to subsequent parts
		/// so we can only add it to the URL resolver once we are done with the current part.
		/// </remarks>
		// Token: 0x040006CA RID: 1738
		private string contentIdToAddOnNextRead;

		/// <summary>
		/// An enumeration to track the state of a batch operation.
		/// </summary>
		// Token: 0x0200024E RID: 590
		private enum OperationState
		{
			/// <summary>No action has been performed on the operation.</summary>
			// Token: 0x040006CC RID: 1740
			None,
			/// <summary>The batch message for the operation has been created and returned to the caller.</summary>
			// Token: 0x040006CD RID: 1741
			MessageCreated,
			/// <summary>The stream of the batch operation message has been requested.</summary>
			// Token: 0x040006CE RID: 1742
			StreamRequested,
			/// <summary>The stream of the batch operation message has been disposed.</summary>
			// Token: 0x040006CF RID: 1743
			StreamDisposed
		}
	}
}
