using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Base class for OData parameter readers that verifies a proper sequence of read calls on the reader.
	/// </summary>
	// Token: 0x02000154 RID: 340
	internal abstract class ODataParameterReaderCore : ODataParameterReader, IODataReaderWriterListener
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="inputContext">The input to read from.</param>
		/// <param name="functionImport">The function import whose parameters are being read.</param>
		// Token: 0x06000923 RID: 2339 RVA: 0x0001CD2D File Offset: 0x0001AF2D
		protected ODataParameterReaderCore(ODataInputContext inputContext, IEdmFunctionImport functionImport)
		{
			this.inputContext = inputContext;
			this.functionImport = functionImport;
			this.EnterScope(ODataParameterReaderState.Start, null, null);
		}

		/// <summary>
		/// The current state of the reader.
		/// </summary>
		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000924 RID: 2340 RVA: 0x0001CD67 File Offset: 0x0001AF67
		public sealed override ODataParameterReaderState State
		{
			get
			{
				this.inputContext.VerifyNotDisposed();
				return this.scopes.Peek().State;
			}
		}

		/// <summary>
		/// The name of the current parameter that is being read.
		/// </summary>
		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000925 RID: 2341 RVA: 0x0001CD84 File Offset: 0x0001AF84
		public override string Name
		{
			get
			{
				this.inputContext.VerifyNotDisposed();
				return this.scopes.Peek().Name;
			}
		}

		/// <summary>
		/// The value of the current parameter that is being read.
		/// </summary>
		/// <remarks>
		/// This property returns a primitive value, an ODataComplexValue or null when State is ODataParameterReaderState.Value.
		/// This property returns null when State is ODataParameterReaderState.Entry, ODataParameterReaderState.Feed or ODataParameterReaderState.Collection.
		/// </remarks>
		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000926 RID: 2342 RVA: 0x0001CDA1 File Offset: 0x0001AFA1
		public override object Value
		{
			get
			{
				this.inputContext.VerifyNotDisposed();
				return this.scopes.Peek().Value;
			}
		}

		/// <summary>
		/// The function import whose parameters are being read.
		/// </summary>
		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000927 RID: 2343 RVA: 0x0001CDBE File Offset: 0x0001AFBE
		protected IEdmFunctionImport FunctionImport
		{
			get
			{
				return this.functionImport;
			}
		}

		/// <summary>
		/// This method creates an <see cref="T:Microsoft.Data.OData.ODataCollectionReader" /> to read the collection value when the state is ODataParameterReaderState.Collection.
		/// </summary>
		/// <remarks>
		/// When the state is ODataParameterReaderState.Collection, the Name property of the <see cref="T:Microsoft.Data.OData.ODataParameterReader" /> returns the name of the parameter
		/// and the Value property of the <see cref="T:Microsoft.Data.OData.ODataParameterReader" /> returns null. Calling this method in any other state will cause an ODataException to be thrown.
		/// </remarks>
		/// <returns>Returns an <see cref="T:Microsoft.Data.OData.ODataCollectionReader" /> to read the collection value when the state is ODataParameterReaderState.Collection.</returns>
		// Token: 0x06000928 RID: 2344 RVA: 0x0001CDC8 File Offset: 0x0001AFC8
		public override ODataCollectionReader CreateCollectionReader()
		{
			this.VerifyCanCreateSubReader(ODataParameterReaderState.Collection);
			this.subReaderState = ODataParameterReaderCore.SubReaderState.Active;
			IEdmTypeReference elementType = ((IEdmCollectionType)this.GetParameterTypeReference(this.Name).Definition).ElementType;
			return this.CreateCollectionReader(elementType);
		}

		/// <summary>
		/// Reads the next item from the message payload.
		/// </summary>
		/// <returns>true if more items were read; otherwise false.</returns>
		// Token: 0x06000929 RID: 2345 RVA: 0x0001CE06 File Offset: 0x0001B006
		public sealed override bool Read()
		{
			this.VerifyCanRead(true);
			return this.InterceptException<bool>(new Func<bool>(this.ReadSynchronously));
		}

		/// <summary>
		/// Asynchronously reads the next item from the message payload.
		/// </summary>
		/// <returns>A task that when completed indicates whether more items were read.</returns>
		// Token: 0x0600092A RID: 2346 RVA: 0x0001CE2C File Offset: 0x0001B02C
		public sealed override Task<bool> ReadAsync()
		{
			this.VerifyCanRead(false);
			return this.ReadAsynchronously().FollowOnFaultWith<bool>(delegate(Task<bool> t)
			{
				this.EnterScope(ODataParameterReaderState.Exception, null, null);
			});
		}

		/// <summary>
		/// This method notifies the implementer of this interface that the created reader is in Exception state.
		/// </summary>
		// Token: 0x0600092B RID: 2347 RVA: 0x0001CE4C File Offset: 0x0001B04C
		void IODataReaderWriterListener.OnException()
		{
			this.EnterScope(ODataParameterReaderState.Exception, null, null);
		}

		/// <summary>
		/// This method notifies the implementer of this interface that the created reader is in Completed state.
		/// </summary>
		// Token: 0x0600092C RID: 2348 RVA: 0x0001CE57 File Offset: 0x0001B057
		void IODataReaderWriterListener.OnCompleted()
		{
			this.subReaderState = ODataParameterReaderCore.SubReaderState.Completed;
		}

		/// <summary>
		/// Returns the type reference of the parameter in question.
		/// </summary>
		/// <param name="parameterName">Name of the parameter in question.</param>
		/// <returns>Returns the type reference of the parameter in question.</returns>
		// Token: 0x0600092D RID: 2349 RVA: 0x0001CE60 File Offset: 0x0001B060
		protected internal IEdmTypeReference GetParameterTypeReference(string parameterName)
		{
			IEdmFunctionParameter edmFunctionParameter = this.FunctionImport.FindParameter(parameterName);
			if (edmFunctionParameter == null)
			{
				throw new ODataException(Strings.ODataParameterReaderCore_ParameterNameNotInMetadata(parameterName, this.FunctionImport.Name));
			}
			return this.inputContext.EdmTypeResolver.GetParameterType(edmFunctionParameter);
		}

		/// <summary>
		/// Creates a new <see cref="T:Microsoft.Data.OData.ODataParameterReaderCore.Scope" /> for the specified <paramref name="state" /> with the provided
		/// <paramref name="name" /> and <paramref name="value" /> and pushes it on the stack of scopes.
		/// </summary>
		/// <param name="state">The <see cref="T:Microsoft.Data.OData.ODataParameterReaderState" /> to use for the new scope.</param>
		/// <param name="name">The paramter name to attach with the state in the new scope.</param>
		/// <param name="value">The paramter value to attach with the state in the new scope.</param>
		// Token: 0x0600092E RID: 2350 RVA: 0x0001CEA8 File Offset: 0x0001B0A8
		protected internal void EnterScope(ODataParameterReaderState state, string name, object value)
		{
			if (state == ODataParameterReaderState.Value && value != null && !(value is ODataComplexValue) && !EdmLibraryExtensions.IsPrimitiveType(value.GetType()))
			{
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataParameterReaderCore_ValueMustBePrimitiveOrComplexOrNull));
			}
			if (this.scopes.Count == 0 || this.State != ODataParameterReaderState.Exception)
			{
				if (state == ODataParameterReaderState.Completed)
				{
					List<string> list = new List<string>();
					foreach (IEdmFunctionParameter edmFunctionParameter in this.FunctionImport.Parameters.Skip<IEdmFunctionParameter>(this.FunctionImport.IsBindable ? 1 : 0))
					{
						if (!this.parametersRead.Contains(edmFunctionParameter.Name) && !this.inputContext.EdmTypeResolver.GetParameterType(edmFunctionParameter).IsNullable)
						{
							list.Add(edmFunctionParameter.Name);
						}
					}
					if (list.Count > 0)
					{
						this.scopes.Push(new ODataParameterReaderCore.Scope(ODataParameterReaderState.Exception, null, null));
						throw new ODataException(Strings.ODataParameterReaderCore_ParametersMissingInPayload(this.FunctionImport.Name, string.Join(",", list.ToArray())));
					}
				}
				else if (name != null)
				{
					if (this.parametersRead.Contains(name))
					{
						throw new ODataException(Strings.ODataParameterReaderCore_DuplicateParametersInPayload(name));
					}
					this.parametersRead.Add(name);
				}
				this.scopes.Push(new ODataParameterReaderCore.Scope(state, name, value));
			}
		}

		/// <summary>
		/// Removes the current scope from the stack of all scopes.
		/// </summary>
		/// <param name="state">The expected state of the current scope (to be popped).</param>
		// Token: 0x0600092F RID: 2351 RVA: 0x0001D014 File Offset: 0x0001B214
		protected internal void PopScope(ODataParameterReaderState state)
		{
			this.scopes.Pop();
		}

		/// <summary>
		/// Called when the a parameter was completed.
		/// </summary>
		// Token: 0x06000930 RID: 2352 RVA: 0x0001D022 File Offset: 0x0001B222
		protected void OnParameterCompleted()
		{
			this.subReaderState = ODataParameterReaderCore.SubReaderState.None;
		}

		/// <summary>
		/// Reads the next <see cref="T:Microsoft.Data.OData.ODataItem" /> from the message payload.
		/// </summary>
		/// <returns>true if more items were read; otherwise false.</returns>
		// Token: 0x06000931 RID: 2353 RVA: 0x0001D02C File Offset: 0x0001B22C
		protected bool ReadImplementation()
		{
			bool flag;
			switch (this.State)
			{
			case ODataParameterReaderState.Start:
				flag = this.ReadAtStartImplementation();
				break;
			case ODataParameterReaderState.Value:
			case ODataParameterReaderState.Collection:
				this.OnParameterCompleted();
				flag = this.ReadNextParameterImplementation();
				break;
			case ODataParameterReaderState.Exception:
			case ODataParameterReaderState.Completed:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataParameterReaderCore_ReadImplementation));
			default:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataParameterReaderCore_ReadImplementation));
			}
			return flag;
		}

		/// <summary>
		/// Implementation of the parameter reader logic when in state 'Start'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		// Token: 0x06000932 RID: 2354
		protected abstract bool ReadAtStartImplementation();

		/// <summary>
		/// Implementation of the reader logic when in state Value, Entry, Feed or Collection state.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		// Token: 0x06000933 RID: 2355
		protected abstract bool ReadNextParameterImplementation();

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataCollectionReader" /> to read the collection with type <paramref name="expectedItemTypeReference" />.
		/// </summary>
		/// <param name="expectedItemTypeReference">Expected item type reference of the collection to read.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataCollectionReader" /> to read the collection with type <paramref name="expectedItemTypeReference" />.</returns>
		// Token: 0x06000934 RID: 2356
		protected abstract ODataCollectionReader CreateCollectionReader(IEdmTypeReference expectedItemTypeReference);

		/// <summary>
		/// Reads the next <see cref="T:Microsoft.Data.OData.ODataItem" /> from the message payload.
		/// </summary>
		/// <returns>true if more items were read; otherwise false.</returns>
		// Token: 0x06000935 RID: 2357 RVA: 0x0001D09B File Offset: 0x0001B29B
		protected bool ReadSynchronously()
		{
			return this.ReadImplementation();
		}

		/// <summary>
		/// Asynchronously reads the next <see cref="T:Microsoft.Data.OData.ODataItem" /> from the message payload.
		/// </summary>
		/// <returns>A task that when completed indicates whether more items were read.</returns>
		// Token: 0x06000936 RID: 2358 RVA: 0x0001D0A3 File Offset: 0x0001B2A3
		protected virtual Task<bool> ReadAsynchronously()
		{
			return TaskUtils.GetTaskForSynchronousOperation<bool>(new Func<bool>(this.ReadImplementation));
		}

		/// <summary>
		/// Gets the corresponding create reader method name for the given state.
		/// </summary>
		/// <param name="state">State in question.</param>
		/// <returns>Returns the name of the method to create the correct reader for the given state.</returns>
		// Token: 0x06000937 RID: 2359 RVA: 0x0001D0B6 File Offset: 0x0001B2B6
		private static string GetCreateReaderMethodName(ODataParameterReaderState state)
		{
			return "Create" + state.ToString() + "Reader";
		}

		/// <summary>
		/// Verifies that one of CreateEntryReader(), CreateFeedReader() or CreateCollectionReader() can be called.
		/// </summary>
		/// <param name="expectedState">The expected state of the reader.</param>
		// Token: 0x06000938 RID: 2360 RVA: 0x0001D0D4 File Offset: 0x0001B2D4
		private void VerifyCanCreateSubReader(ODataParameterReaderState expectedState)
		{
			this.inputContext.VerifyNotDisposed();
			if (this.State != expectedState)
			{
				throw new ODataException(Strings.ODataParameterReaderCore_InvalidCreateReaderMethodCalledForState(ODataParameterReaderCore.GetCreateReaderMethodName(expectedState), this.State));
			}
			if (this.subReaderState != ODataParameterReaderCore.SubReaderState.None)
			{
				throw new ODataException(Strings.ODataParameterReaderCore_CreateReaderAlreadyCalled(ODataParameterReaderCore.GetCreateReaderMethodName(expectedState), this.Name));
			}
		}

		/// <summary>
		/// Catch any exception thrown by the action passed in; in the exception case move the reader into
		/// state ExceptionThrown and then rethrow the exception.
		/// </summary>
		/// <typeparam name="T">The type returned from the <paramref name="action" /> to execute.</typeparam>
		/// <param name="action">The action to execute.</param>
		/// <returns>The result of executing the <paramref name="action" />.</returns>
		// Token: 0x06000939 RID: 2361 RVA: 0x0001D130 File Offset: 0x0001B330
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
					this.EnterScope(ODataParameterReaderState.Exception, null, null);
				}
				throw;
			}
			return t;
		}

		/// <summary>
		/// Verifies that calling Read is valid.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		// Token: 0x0600093A RID: 2362 RVA: 0x0001D16C File Offset: 0x0001B36C
		private void VerifyCanRead(bool synchronousCall)
		{
			this.inputContext.VerifyNotDisposed();
			this.VerifyCallAllowed(synchronousCall);
			if (this.State == ODataParameterReaderState.Exception || this.State == ODataParameterReaderState.Completed)
			{
				throw new ODataException(Strings.ODataParameterReaderCore_ReadOrReadAsyncCalledInInvalidState(this.State));
			}
			if (this.State == ODataParameterReaderState.Collection)
			{
				if (this.subReaderState == ODataParameterReaderCore.SubReaderState.None)
				{
					throw new ODataException(Strings.ODataParameterReaderCore_SubReaderMustBeCreatedAndReadToCompletionBeforeTheNextReadOrReadAsyncCall(this.State, ODataParameterReaderCore.GetCreateReaderMethodName(this.State)));
				}
				if (this.subReaderState == ODataParameterReaderCore.SubReaderState.Active)
				{
					throw new ODataException(Strings.ODataParameterReaderCore_SubReaderMustBeInCompletedStateBeforeTheNextReadOrReadAsyncCall(this.State, ODataParameterReaderCore.GetCreateReaderMethodName(this.State)));
				}
			}
		}

		/// <summary>
		/// Verifies that a call is allowed to the reader.
		/// </summary>
		/// <param name="synchronousCall">true if the call is to be synchronous; false otherwise.</param>
		// Token: 0x0600093B RID: 2363 RVA: 0x0001D20F File Offset: 0x0001B40F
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
		// Token: 0x0600093C RID: 2364 RVA: 0x0001D221 File Offset: 0x0001B421
		private void VerifySynchronousCallAllowed()
		{
			if (!this.inputContext.Synchronous)
			{
				throw new ODataException(Strings.ODataParameterReaderCore_SyncCallOnAsyncReader);
			}
		}

		/// <summary>
		/// Verifies that an asynchronous operation is allowed on this reader.
		/// </summary>
		// Token: 0x0600093D RID: 2365 RVA: 0x0001D23B File Offset: 0x0001B43B
		private void VerifyAsynchronousCallAllowed()
		{
			if (this.inputContext.Synchronous)
			{
				throw new ODataException(Strings.ODataParameterReaderCore_AsyncCallOnSyncReader);
			}
		}

		/// <summary>The input context to read from.</summary>
		// Token: 0x04000366 RID: 870
		private readonly ODataInputContext inputContext;

		/// <summary>The function import whose parameters are being read.</summary>
		// Token: 0x04000367 RID: 871
		private readonly IEdmFunctionImport functionImport;

		/// <summary>Stack of reader scopes to keep track of the current context of the reader.</summary>
		// Token: 0x04000368 RID: 872
		private readonly Stack<ODataParameterReaderCore.Scope> scopes = new Stack<ODataParameterReaderCore.Scope>();

		/// <summary>Hash set to keep track of all the parameters read from the payload.</summary>
		// Token: 0x04000369 RID: 873
		private readonly HashSet<string> parametersRead = new HashSet<string>(StringComparer.Ordinal);

		/// <summary>Tracks the state of the sub-reader.</summary>
		// Token: 0x0400036A RID: 874
		private ODataParameterReaderCore.SubReaderState subReaderState;

		/// <summary>Enum to track the state of the sub-reader.</summary>
		// Token: 0x02000155 RID: 341
		private enum SubReaderState
		{
			/// <summary>No sub-reader has been created for the current parameter.</summary>
			// Token: 0x0400036C RID: 876
			None,
			/// <summary>CreateEntryReader(), CreateFeedReader() or CreateCollectionReader() has been called for the current parameter
			/// and the newly created reader is not in Completed state.</summary>
			/// <remarks>If the sub-reader is in Error state, the ODataParameterReader will enter ODataParameterReaderState.Error.</remarks>
			// Token: 0x0400036D RID: 877
			Active,
			/// <summary>The created sub-reader is in Completed state.</summary>
			// Token: 0x0400036E RID: 878
			Completed
		}

		/// <summary>
		/// A parameter reader scope; keeping track of the current reader state and an item associated with this state.
		/// </summary>
		// Token: 0x02000156 RID: 342
		protected sealed class Scope
		{
			/// <summary>
			/// Constructor creating a new reader scope.
			/// </summary>
			/// <param name="state">The reader state of this scope.</param>
			/// <param name="name">The parameter name attached to this scope.</param>
			/// <param name="value">The parameter value attached to this scope.</param>
			// Token: 0x0600093F RID: 2367 RVA: 0x0001D255 File Offset: 0x0001B455
			public Scope(ODataParameterReaderState state, string name, object value)
			{
				this.state = state;
				this.name = name;
				this.value = value;
			}

			/// <summary>
			/// The reader state of this scope.
			/// </summary>
			// Token: 0x17000234 RID: 564
			// (get) Token: 0x06000940 RID: 2368 RVA: 0x0001D272 File Offset: 0x0001B472
			public ODataParameterReaderState State
			{
				get
				{
					return this.state;
				}
			}

			/// <summary>
			/// The parameter name attached to this scope.
			/// </summary>
			// Token: 0x17000235 RID: 565
			// (get) Token: 0x06000941 RID: 2369 RVA: 0x0001D27A File Offset: 0x0001B47A
			public string Name
			{
				get
				{
					return this.name;
				}
			}

			/// <summary>
			/// The parameter value attached to this scope.
			/// </summary>
			// Token: 0x17000236 RID: 566
			// (get) Token: 0x06000942 RID: 2370 RVA: 0x0001D282 File Offset: 0x0001B482
			public object Value
			{
				get
				{
					return this.value;
				}
			}

			/// <summary>The reader state of this scope.</summary>
			// Token: 0x0400036F RID: 879
			private readonly ODataParameterReaderState state;

			/// <summary>The parameter name attached to this scope.</summary>
			// Token: 0x04000370 RID: 880
			private readonly string name;

			/// <summary>The parameter value attached to this scope.</summary>
			// Token: 0x04000371 RID: 881
			private readonly object value;
		}
	}
}
