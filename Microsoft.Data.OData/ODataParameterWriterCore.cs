using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Base class for OData parameter writers that verifies a proper sequence of write calls on the writer.
	/// </summary>
	// Token: 0x02000198 RID: 408
	internal abstract class ODataParameterWriterCore : ODataParameterWriter, IODataReaderWriterListener, IODataOutputInStreamErrorListener
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="outputContext">The output context to write to.</param>
		/// <param name="functionImport">The function import whose parameters will be written.</param>
		// Token: 0x06000C2E RID: 3118 RVA: 0x0002A448 File Offset: 0x00028648
		protected ODataParameterWriterCore(ODataOutputContext outputContext, IEdmFunctionImport functionImport)
		{
			this.outputContext = outputContext;
			this.functionImport = functionImport;
			this.scopes.Push(ODataParameterWriterCore.ParameterWriterState.Start);
		}

		/// <summary>Checker to detect duplicate property names on complex parameter values.</summary>
		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000C2F RID: 3119 RVA: 0x0002A488 File Offset: 0x00028688
		protected DuplicatePropertyNamesChecker DuplicatePropertyNamesChecker
		{
			get
			{
				DuplicatePropertyNamesChecker duplicatePropertyNamesChecker;
				if ((duplicatePropertyNamesChecker = this.duplicatePropertyNamesChecker) == null)
				{
					duplicatePropertyNamesChecker = (this.duplicatePropertyNamesChecker = new DuplicatePropertyNamesChecker(false, false));
				}
				return duplicatePropertyNamesChecker;
			}
		}

		/// <summary>
		/// The current state of the writer.
		/// </summary>
		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000C30 RID: 3120 RVA: 0x0002A4AF File Offset: 0x000286AF
		private ODataParameterWriterCore.ParameterWriterState State
		{
			get
			{
				return this.scopes.Peek();
			}
		}

		/// <summary>
		/// Flushes the write buffer to the underlying stream.
		/// </summary>
		// Token: 0x06000C31 RID: 3121 RVA: 0x0002A4BC File Offset: 0x000286BC
		public sealed override void Flush()
		{
			this.VerifyCanFlush(true);
			this.InterceptException(new Action(this.FlushSynchronously));
		}

		/// <summary>
		/// Asynchronously flushes the write buffer to the underlying stream.
		/// </summary>
		/// <returns>A task instance that represents the asynchronous operation.</returns>
		// Token: 0x06000C32 RID: 3122 RVA: 0x0002A4E0 File Offset: 0x000286E0
		public sealed override Task FlushAsync()
		{
			this.VerifyCanFlush(false);
			return this.FlushAsynchronously().FollowOnFaultWith(delegate(Task t)
			{
				this.EnterErrorScope();
			});
		}

		/// <summary>
		/// Start writing a parameter payload.
		/// </summary>
		// Token: 0x06000C33 RID: 3123 RVA: 0x0002A508 File Offset: 0x00028708
		public sealed override void WriteStart()
		{
			this.VerifyCanWriteStart(true);
			this.InterceptException(delegate
			{
				this.WriteStartImplementation();
			});
		}

		/// <summary>
		/// Asynchronously start writing a parameter payload.
		/// </summary>
		/// <returns>A task instance that represents the asynchronous write operation.</returns>
		// Token: 0x06000C34 RID: 3124 RVA: 0x0002A53F File Offset: 0x0002873F
		public sealed override Task WriteStartAsync()
		{
			this.VerifyCanWriteStart(false);
			return TaskUtils.GetTaskForSynchronousOperation(delegate
			{
				this.InterceptException(delegate
				{
					this.WriteStartImplementation();
				});
			});
		}

		/// <summary>
		/// Start writing a value parameter.
		/// </summary>
		/// <param name="parameterName">The name of the parameter to write.</param>
		/// <param name="parameterValue">The value of the parameter to write.</param>
		// Token: 0x06000C35 RID: 3125 RVA: 0x0002A580 File Offset: 0x00028780
		public sealed override void WriteValue(string parameterName, object parameterValue)
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(parameterName, "parameterName");
			IEdmTypeReference expectedTypeReference = this.VerifyCanWriteValueParameter(true, parameterName, parameterValue);
			this.InterceptException(delegate
			{
				this.WriteValueImplementation(parameterName, parameterValue, expectedTypeReference);
			});
		}

		/// <summary>
		/// Asynchronously start writing a value parameter.
		/// </summary>
		/// <param name="parameterName">The name of the parameter to write.</param>
		/// <param name="parameterValue">The value of the parameter to write.</param>
		/// <returns>A task instance that represents the asynchronous write operation.</returns>
		// Token: 0x06000C36 RID: 3126 RVA: 0x0002A624 File Offset: 0x00028824
		public sealed override Task WriteValueAsync(string parameterName, object parameterValue)
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(parameterName, "parameterName");
			IEdmTypeReference expectedTypeReference = this.VerifyCanWriteValueParameter(false, parameterName, parameterValue);
			return TaskUtils.GetTaskForSynchronousOperation(delegate
			{
				this.InterceptException(delegate
				{
					this.WriteValueImplementation(parameterName, parameterValue, expectedTypeReference);
				});
			});
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataCollectionWriter" /> to write the value of a collection parameter.
		/// </summary>
		/// <param name="parameterName">The name of the collection parameter to write.</param>
		/// <returns>The newly created <see cref="T:Microsoft.Data.OData.ODataCollectionWriter" />.</returns>
		// Token: 0x06000C37 RID: 3127 RVA: 0x0002A6A8 File Offset: 0x000288A8
		public sealed override ODataCollectionWriter CreateCollectionWriter(string parameterName)
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(parameterName, "parameterName");
			IEdmTypeReference itemTypeReference = this.VerifyCanCreateCollectionWriter(true, parameterName);
			return this.InterceptException<ODataCollectionWriter>(() => this.CreateCollectionWriterImplementation(parameterName, itemTypeReference));
		}

		/// <summary>
		/// Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataCollectionWriter" /> to write the value of a collection parameter.
		/// </summary>
		/// <param name="parameterName">The name of the collection parameter to write.</param>
		/// <returns>A running task for the created writer.</returns>
		// Token: 0x06000C38 RID: 3128 RVA: 0x0002A738 File Offset: 0x00028938
		public sealed override Task<ODataCollectionWriter> CreateCollectionWriterAsync(string parameterName)
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(parameterName, "parameterName");
			IEdmTypeReference itemTypeReference = this.VerifyCanCreateCollectionWriter(false, parameterName);
			return TaskUtils.GetTaskForSynchronousOperation<ODataCollectionWriter>(() => this.InterceptException<ODataCollectionWriter>(() => this.CreateCollectionWriterImplementation(parameterName, itemTypeReference)));
		}

		/// <summary>
		/// Finish writing a parameter payload.
		/// </summary>
		// Token: 0x06000C39 RID: 3129 RVA: 0x0002A795 File Offset: 0x00028995
		public sealed override void WriteEnd()
		{
			this.VerifyCanWriteEnd(true);
			this.InterceptException(delegate
			{
				this.WriteEndImplementation();
			});
			if (this.State == ODataParameterWriterCore.ParameterWriterState.Completed)
			{
				this.Flush();
			}
		}

		/// <summary>
		/// Asynchronously finish writing a parameter payload.
		/// </summary>
		/// <returns>A task instance that represents the asynchronous write operation.</returns>
		// Token: 0x06000C3A RID: 3130 RVA: 0x0002A7F2 File Offset: 0x000289F2
		public sealed override Task WriteEndAsync()
		{
			this.VerifyCanWriteEnd(false);
			return TaskUtils.GetTaskForSynchronousOperation(delegate
			{
				this.InterceptException(delegate
				{
					this.WriteEndImplementation();
				});
			}).FollowOnSuccessWithTask(delegate(Task task)
			{
				if (this.State == ODataParameterWriterCore.ParameterWriterState.Completed)
				{
					return this.FlushAsync();
				}
				return TaskUtils.CompletedTask;
			});
		}

		/// <summary>
		/// This method notifies the implementer of this interface that the created reader is in Exception state.
		/// </summary>
		// Token: 0x06000C3B RID: 3131 RVA: 0x0002A81D File Offset: 0x00028A1D
		void IODataReaderWriterListener.OnException()
		{
			this.ReplaceScope(ODataParameterWriterCore.ParameterWriterState.Error);
		}

		/// <summary>
		/// This method notifies the implementer of this interface that the created reader is in Completed state.
		/// </summary>
		// Token: 0x06000C3C RID: 3132 RVA: 0x0002A826 File Offset: 0x00028A26
		void IODataReaderWriterListener.OnCompleted()
		{
			this.ReplaceScope(ODataParameterWriterCore.ParameterWriterState.CanWriteParameter);
		}

		/// <summary>
		/// This method notifies the listener, that an in-stream error is to be written.
		/// </summary>
		/// <remarks>
		/// This listener can choose to fail, if the currently written payload doesn't support in-stream error at this position.
		/// If the listener returns, the writer should not allow any more writing, since the in-stream error is the last thing in the payload.
		/// </remarks>
		// Token: 0x06000C3D RID: 3133 RVA: 0x0002A82F File Offset: 0x00028A2F
		void IODataOutputInStreamErrorListener.OnInStreamError()
		{
			throw new ODataException(Strings.ODataParameterWriter_InStreamErrorNotSupported);
		}

		/// <summary>
		/// Check if the object has been disposed; called from all public API methods. Throws an ObjectDisposedException if the object
		/// has already been disposed.
		/// </summary>
		// Token: 0x06000C3E RID: 3134
		protected abstract void VerifyNotDisposed();

		/// <summary>
		/// Flush the output.
		/// </summary>
		// Token: 0x06000C3F RID: 3135
		protected abstract void FlushSynchronously();

		/// <summary>
		/// Flush the output.
		/// </summary>
		/// <returns>Task representing the pending flush operation.</returns>
		// Token: 0x06000C40 RID: 3136
		protected abstract Task FlushAsynchronously();

		/// <summary>
		/// Start writing an OData payload.
		/// </summary>
		// Token: 0x06000C41 RID: 3137
		protected abstract void StartPayload();

		/// <summary>
		/// Writes a value parameter (either primitive or complex).
		/// </summary>
		/// <param name="parameterName">The name of the parameter to write.</param>
		/// <param name="parameterValue">The value of the parameter to write.</param>
		/// <param name="expectedTypeReference">The expected type reference of the parameter value.</param>
		// Token: 0x06000C42 RID: 3138
		protected abstract void WriteValueParameter(string parameterName, object parameterValue, IEdmTypeReference expectedTypeReference);

		/// <summary>
		/// Creates a format specific <see cref="T:Microsoft.Data.OData.ODataCollectionWriter" /> to write the value of a collection parameter.
		/// </summary>
		/// <param name="parameterName">The name of the collection parameter to write.</param>
		/// <param name="expectedItemType">The type reference of the expected item type or null if no expected item type exists.</param>
		/// <returns>The newly created <see cref="T:Microsoft.Data.OData.ODataCollectionWriter" />.</returns>
		// Token: 0x06000C43 RID: 3139
		protected abstract ODataCollectionWriter CreateFormatCollectionWriter(string parameterName, IEdmTypeReference expectedItemType);

		/// <summary>
		/// Finish writing an OData payload.
		/// </summary>
		// Token: 0x06000C44 RID: 3140
		protected abstract void EndPayload();

		/// <summary>
		/// Verifies that calling WriteStart is valid.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		// Token: 0x06000C45 RID: 3141 RVA: 0x0002A83B File Offset: 0x00028A3B
		private void VerifyCanWriteStart(bool synchronousCall)
		{
			this.VerifyNotDisposed();
			this.VerifyCallAllowed(synchronousCall);
			if (this.State != ODataParameterWriterCore.ParameterWriterState.Start)
			{
				throw new ODataException(Strings.ODataParameterWriterCore_CannotWriteStart);
			}
		}

		/// <summary>
		/// Start writing a parameter payload - implementation of the actual functionality.
		/// </summary>
		// Token: 0x06000C46 RID: 3142 RVA: 0x0002A85D File Offset: 0x00028A5D
		private void WriteStartImplementation()
		{
			this.InterceptException(new Action(this.StartPayload));
			this.EnterScope(ODataParameterWriterCore.ParameterWriterState.CanWriteParameter);
		}

		/// <summary>
		/// Verifies that the parameter with name <paramref name="parameterName" /> can be written and returns the
		/// type reference of the parameter.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		/// <param name="parameterName">The name of the parameter to be written.</param>
		/// <returns>The type reference of the parameter; null if no function import was specified to the writer.</returns>
		// Token: 0x06000C47 RID: 3143 RVA: 0x0002A87C File Offset: 0x00028A7C
		private IEdmTypeReference VerifyCanWriteParameterAndGetTypeReference(bool synchronousCall, string parameterName)
		{
			this.VerifyNotDisposed();
			this.VerifyCallAllowed(synchronousCall);
			this.VerifyNotInErrorOrCompletedState();
			if (this.State != ODataParameterWriterCore.ParameterWriterState.CanWriteParameter)
			{
				throw new ODataException(Strings.ODataParameterWriterCore_CannotWriteParameter);
			}
			if (this.parameterNamesWritten.Contains(parameterName))
			{
				throw new ODataException(Strings.ODataParameterWriterCore_DuplicatedParameterNameNotAllowed(parameterName));
			}
			this.parameterNamesWritten.Add(parameterName);
			return this.GetParameterTypeReference(parameterName);
		}

		/// <summary>
		/// Verify that calling WriteValue is valid.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		/// <param name="parameterName">The name of the parameter to be written.</param>
		/// <param name="parameterValue">The value of the parameter to write.</param>
		/// <returns>The type reference of the parameter; null if no function import was specified to the writer.</returns>
		// Token: 0x06000C48 RID: 3144 RVA: 0x0002A8E0 File Offset: 0x00028AE0
		private IEdmTypeReference VerifyCanWriteValueParameter(bool synchronousCall, string parameterName, object parameterValue)
		{
			IEdmTypeReference edmTypeReference = this.VerifyCanWriteParameterAndGetTypeReference(synchronousCall, parameterName);
			if (edmTypeReference != null && !edmTypeReference.IsODataPrimitiveTypeKind() && !edmTypeReference.IsODataComplexTypeKind())
			{
				throw new ODataException(Strings.ODataParameterWriterCore_CannotWriteValueOnNonValueTypeKind(parameterName, edmTypeReference.TypeKind()));
			}
			if (parameterValue != null && (!EdmLibraryExtensions.IsPrimitiveType(parameterValue.GetType()) || parameterValue is Stream) && !(parameterValue is ODataComplexValue))
			{
				throw new ODataException(Strings.ODataParameterWriterCore_CannotWriteValueOnNonSupportedValueType(parameterName, parameterValue.GetType()));
			}
			return edmTypeReference;
		}

		/// <summary>
		/// Verify that calling CreateCollectionWriter is valid.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		/// <param name="parameterName">The name of the parameter to be written.</param>
		/// <returns>The expected item type of the items in the collection or null if no item type is available.</returns>
		// Token: 0x06000C49 RID: 3145 RVA: 0x0002A954 File Offset: 0x00028B54
		private IEdmTypeReference VerifyCanCreateCollectionWriter(bool synchronousCall, string parameterName)
		{
			IEdmTypeReference edmTypeReference = this.VerifyCanWriteParameterAndGetTypeReference(synchronousCall, parameterName);
			if (edmTypeReference != null && !edmTypeReference.IsNonEntityCollectionType())
			{
				throw new ODataException(Strings.ODataParameterWriterCore_CannotCreateCollectionWriterOnNonCollectionTypeKind(parameterName, edmTypeReference.TypeKind()));
			}
			if (edmTypeReference != null)
			{
				return edmTypeReference.GetCollectionItemType();
			}
			return null;
		}

		/// <summary>
		/// Gets the type reference of the parameter in question. Returns null if no function import was specified to the writer.
		/// </summary>
		/// <param name="parameterName">The name of the parameter in question.</param>
		/// <returns>The type reference of the parameter; null if no function import was specified to the writer.</returns>
		// Token: 0x06000C4A RID: 3146 RVA: 0x0002A998 File Offset: 0x00028B98
		private IEdmTypeReference GetParameterTypeReference(string parameterName)
		{
			if (this.functionImport == null)
			{
				return null;
			}
			IEdmFunctionParameter edmFunctionParameter = this.functionImport.FindParameter(parameterName);
			if (edmFunctionParameter == null)
			{
				throw new ODataException(Strings.ODataParameterWriterCore_ParameterNameNotFoundInFunctionImport(parameterName, this.functionImport.Name));
			}
			return this.outputContext.EdmTypeResolver.GetParameterType(edmFunctionParameter);
		}

		/// <summary>
		/// Write a value parameter - implementation of the actual functionality.
		/// </summary>
		/// <param name="parameterName">The name of the parameter to write.</param>
		/// <param name="parameterValue">The value of the parameter to write.</param>
		/// <param name="expectedTypeReference">The expected type reference of the parameter value.</param>
		// Token: 0x06000C4B RID: 3147 RVA: 0x0002AA10 File Offset: 0x00028C10
		private void WriteValueImplementation(string parameterName, object parameterValue, IEdmTypeReference expectedTypeReference)
		{
			this.InterceptException(delegate
			{
				this.WriteValueParameter(parameterName, parameterValue, expectedTypeReference);
			});
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataCollectionWriter" /> to write the value of a collection parameter.
		/// </summary>
		/// <param name="parameterName">The name of the collection parameter to write.</param>
		/// <param name="expectedItemType">The type reference of the expected item type or null if no expected item type exists.</param>
		/// <returns>The newly created <see cref="T:Microsoft.Data.OData.ODataCollectionWriter" />.</returns>
		// Token: 0x06000C4C RID: 3148 RVA: 0x0002AA54 File Offset: 0x00028C54
		private ODataCollectionWriter CreateCollectionWriterImplementation(string parameterName, IEdmTypeReference expectedItemType)
		{
			ODataCollectionWriter odataCollectionWriter = this.CreateFormatCollectionWriter(parameterName, expectedItemType);
			this.ReplaceScope(ODataParameterWriterCore.ParameterWriterState.ActiveSubWriter);
			return odataCollectionWriter;
		}

		/// <summary>
		/// Verifies that calling WriteEnd is valid.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		// Token: 0x06000C4D RID: 3149 RVA: 0x0002AA72 File Offset: 0x00028C72
		private void VerifyCanWriteEnd(bool synchronousCall)
		{
			this.VerifyNotDisposed();
			this.VerifyCallAllowed(synchronousCall);
			this.VerifyNotInErrorOrCompletedState();
			if (this.State != ODataParameterWriterCore.ParameterWriterState.CanWriteParameter)
			{
				throw new ODataException(Strings.ODataParameterWriterCore_CannotWriteEnd);
			}
			this.VerifyAllParametersWritten();
		}

		/// <summary>
		/// If an <see cref="T:Microsoft.Data.Edm.IEdmFunctionImport" /> is specified, then this method ensures that all parameters present in the 
		/// function import are written to the payload.
		/// </summary>
		/// <remarks>The binding parameter is optional in the payload. Hence this method will not check for missing binding parameter.</remarks>
		// Token: 0x06000C4E RID: 3150 RVA: 0x0002AB04 File Offset: 0x00028D04
		private void VerifyAllParametersWritten()
		{
			if (this.functionImport != null && this.functionImport.Parameters != null)
			{
				IEnumerable<IEdmFunctionParameter> enumerable;
				if (this.functionImport.IsBindable)
				{
					enumerable = this.functionImport.Parameters.Skip<IEdmFunctionParameter>(1);
				}
				else
				{
					enumerable = this.functionImport.Parameters;
				}
				IEnumerable<string> enumerable2 = from p in enumerable
					where !this.parameterNamesWritten.Contains(p.Name) && !this.outputContext.EdmTypeResolver.GetParameterType(p).IsNullable
					select p.Name;
				if (enumerable2.Any<string>())
				{
					enumerable2 = enumerable2.Select<string, string>((string name) => string.Format(CultureInfo.InvariantCulture, "'{0}'", new object[] { name }));
					throw new ODataException(Strings.ODataParameterWriterCore_MissingParameterInParameterPayload(string.Join(", ", enumerable2.ToArray<string>()), this.functionImport.Name));
				}
			}
		}

		/// <summary>
		/// Finish writing a parameter payload - implementation of the actual functionality.
		/// </summary>
		// Token: 0x06000C4F RID: 3151 RVA: 0x0002ABF1 File Offset: 0x00028DF1
		private void WriteEndImplementation()
		{
			this.InterceptException(delegate
			{
				this.EndPayload();
			});
			this.LeaveScope();
		}

		/// <summary>
		/// Verifies that the current state is not Error or Completed.
		/// </summary>
		// Token: 0x06000C50 RID: 3152 RVA: 0x0002AC0B File Offset: 0x00028E0B
		private void VerifyNotInErrorOrCompletedState()
		{
			if (this.State == ODataParameterWriterCore.ParameterWriterState.Error || this.State == ODataParameterWriterCore.ParameterWriterState.Completed)
			{
				throw new ODataException(Strings.ODataParameterWriterCore_CannotWriteInErrorOrCompletedState);
			}
		}

		/// <summary>
		/// Verifies that calling Flush is valid.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		// Token: 0x06000C51 RID: 3153 RVA: 0x0002AC2A File Offset: 0x00028E2A
		private void VerifyCanFlush(bool synchronousCall)
		{
			this.VerifyNotDisposed();
			this.VerifyCallAllowed(synchronousCall);
		}

		/// <summary>
		/// Verifies that a call is allowed to the writer.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		// Token: 0x06000C52 RID: 3154 RVA: 0x0002AC39 File Offset: 0x00028E39
		private void VerifyCallAllowed(bool synchronousCall)
		{
			if (synchronousCall)
			{
				if (!this.outputContext.Synchronous)
				{
					throw new ODataException(Strings.ODataParameterWriterCore_SyncCallOnAsyncWriter);
				}
			}
			else if (this.outputContext.Synchronous)
			{
				throw new ODataException(Strings.ODataParameterWriterCore_AsyncCallOnSyncWriter);
			}
		}

		/// <summary>
		/// Catch any exception thrown by the action passed in; in the exception case move the writer into
		/// state ExceptionThrown and then rethrow the exception.
		/// </summary>
		/// <param name="action">The action to execute.</param>
		// Token: 0x06000C53 RID: 3155 RVA: 0x0002AC70 File Offset: 0x00028E70
		private void InterceptException(Action action)
		{
			try
			{
				action();
			}
			catch
			{
				this.EnterErrorScope();
				throw;
			}
		}

		/// <summary>
		/// Catch any exception thrown by the function passed in; in the exception case move the writer into
		/// state ExceptionThrown and then rethrow the exception.
		/// </summary>
		/// <typeparam name="T">The return type of <paramref name="function" />.</typeparam>
		/// <param name="function">The function to execute.</param>
		/// <returns>Returns the return value from executing <paramref name="function" />.</returns>
		// Token: 0x06000C54 RID: 3156 RVA: 0x0002ACA0 File Offset: 0x00028EA0
		private T InterceptException<T>(Func<T> function)
		{
			T t;
			try
			{
				t = function();
			}
			catch
			{
				this.EnterErrorScope();
				throw;
			}
			return t;
		}

		/// <summary>
		/// Enters the Error scope if we are not already in Error state.
		/// </summary>
		// Token: 0x06000C55 RID: 3157 RVA: 0x0002ACD0 File Offset: 0x00028ED0
		private void EnterErrorScope()
		{
			if (this.State != ODataParameterWriterCore.ParameterWriterState.Error)
			{
				this.EnterScope(ODataParameterWriterCore.ParameterWriterState.Error);
			}
		}

		/// <summary>
		/// Verifies that the transition from the current state into new state is valid and enter a new writer scope.
		/// </summary>
		/// <param name="newState">The writer state to transition into.</param>
		// Token: 0x06000C56 RID: 3158 RVA: 0x0002ACE2 File Offset: 0x00028EE2
		private void EnterScope(ODataParameterWriterCore.ParameterWriterState newState)
		{
			this.ValidateTransition(newState);
			this.scopes.Push(newState);
		}

		/// <summary>
		/// Leave the current writer scope and return to the previous scope. 
		/// When reaching the top-level replace the 'Start' scope with a 'Completed' scope.
		/// </summary>
		/// <remarks>Note that this method is never called once the writer is in 'Error' state.</remarks>
		// Token: 0x06000C57 RID: 3159 RVA: 0x0002ACF7 File Offset: 0x00028EF7
		private void LeaveScope()
		{
			this.ValidateTransition(ODataParameterWriterCore.ParameterWriterState.Completed);
			if (this.State == ODataParameterWriterCore.ParameterWriterState.CanWriteParameter)
			{
				this.scopes.Pop();
			}
			this.ReplaceScope(ODataParameterWriterCore.ParameterWriterState.Completed);
		}

		/// <summary>
		/// Replaces the current scope with a new scope; checks that the transition is valid.
		/// </summary>
		/// <param name="newState">The new state to transition into.</param>
		// Token: 0x06000C58 RID: 3160 RVA: 0x0002AD1C File Offset: 0x00028F1C
		private void ReplaceScope(ODataParameterWriterCore.ParameterWriterState newState)
		{
			this.ValidateTransition(newState);
			this.scopes.Pop();
			this.scopes.Push(newState);
		}

		/// <summary>
		/// Verify that the transition from the current state into new state is valid.
		/// </summary>
		/// <param name="newState">The new writer state to transition into.</param>
		// Token: 0x06000C59 RID: 3161 RVA: 0x0002AD40 File Offset: 0x00028F40
		private void ValidateTransition(ODataParameterWriterCore.ParameterWriterState newState)
		{
			if (this.State != ODataParameterWriterCore.ParameterWriterState.Error && newState == ODataParameterWriterCore.ParameterWriterState.Error)
			{
				return;
			}
			switch (this.State)
			{
			case ODataParameterWriterCore.ParameterWriterState.Start:
				if (newState != ODataParameterWriterCore.ParameterWriterState.CanWriteParameter && newState != ODataParameterWriterCore.ParameterWriterState.Completed)
				{
					throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataParameterWriterCore_ValidateTransition_InvalidTransitionFromStart));
				}
				break;
			case ODataParameterWriterCore.ParameterWriterState.CanWriteParameter:
				if (newState != ODataParameterWriterCore.ParameterWriterState.CanWriteParameter && newState != ODataParameterWriterCore.ParameterWriterState.ActiveSubWriter && newState != ODataParameterWriterCore.ParameterWriterState.Completed)
				{
					throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataParameterWriterCore_ValidateTransition_InvalidTransitionFromCanWriteParameter));
				}
				break;
			case ODataParameterWriterCore.ParameterWriterState.ActiveSubWriter:
				if (newState != ODataParameterWriterCore.ParameterWriterState.CanWriteParameter)
				{
					throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataParameterWriterCore_ValidateTransition_InvalidTransitionFromActiveSubWriter));
				}
				break;
			case ODataParameterWriterCore.ParameterWriterState.Completed:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataParameterWriterCore_ValidateTransition_InvalidTransitionFromCompleted));
			case ODataParameterWriterCore.ParameterWriterState.Error:
				if (newState != ODataParameterWriterCore.ParameterWriterState.Error)
				{
					throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataParameterWriterCore_ValidateTransition_InvalidTransitionFromError));
				}
				break;
			default:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataParameterWriterCore_ValidateTransition_UnreachableCodePath));
			}
		}

		/// <summary>The output context to write to.</summary>
		// Token: 0x04000431 RID: 1073
		private readonly ODataOutputContext outputContext;

		/// <summary>The function import whose parameters will be written.</summary>
		// Token: 0x04000432 RID: 1074
		private readonly IEdmFunctionImport functionImport;

		/// <summary>Stack of writer scopes to keep track of the current context of the writer.</summary>
		// Token: 0x04000433 RID: 1075
		private Stack<ODataParameterWriterCore.ParameterWriterState> scopes = new Stack<ODataParameterWriterCore.ParameterWriterState>();

		/// <summary>Parameter names that have already been written, used to detect duplicate writes on a parameter.</summary>
		// Token: 0x04000434 RID: 1076
		private HashSet<string> parameterNamesWritten = new HashSet<string>(StringComparer.Ordinal);

		/// <summary>Checker to detect duplicate property names on complex parameter values.</summary>
		// Token: 0x04000435 RID: 1077
		private DuplicatePropertyNamesChecker duplicatePropertyNamesChecker;

		/// <summary>
		/// An enumeration representing the current state of the writer.
		/// </summary>
		// Token: 0x02000199 RID: 409
		private enum ParameterWriterState
		{
			/// <summary>The writer is at the start; nothing has been written yet.</summary>
			// Token: 0x04000439 RID: 1081
			Start,
			/// <summary>
			/// The writer is in a state where the next parameter can be written.
			/// The writer enters this state after WriteStart() or after the previous parameter is written.
			/// </summary>
			// Token: 0x0400043A RID: 1082
			CanWriteParameter,
			/// <summary>One of the create writer method has been called and the created sub writer is not in Completed state.</summary>
			// Token: 0x0400043B RID: 1083
			ActiveSubWriter,
			/// <summary>The writer has completed; nothing can be written anymore.</summary>
			// Token: 0x0400043C RID: 1084
			Completed,
			/// <summary>An error had occured while writing the payload; nothing can be written anymore.</summary>
			// Token: 0x0400043D RID: 1085
			Error
		}
	}
}
