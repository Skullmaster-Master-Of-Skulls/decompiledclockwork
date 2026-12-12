using System;
using System.Threading.Tasks;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Base class for OData parameter readers that verifies a proper sequence of read calls on the reader with truly async operations.
	/// </summary>
	// Token: 0x02000157 RID: 343
	internal abstract class ODataParameterReaderCoreAsync : ODataParameterReaderCore
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="inputContext">The input to read from.</param>
		/// <param name="functionImport">The function import whose parameters are being read.</param>
		// Token: 0x06000943 RID: 2371 RVA: 0x0001D28A File Offset: 0x0001B48A
		protected ODataParameterReaderCoreAsync(ODataInputContext inputContext, IEdmFunctionImport functionImport)
			: base(inputContext, functionImport)
		{
		}

		/// <summary>
		/// Implementation of the parameter reader logic when in state 'Start'.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		// Token: 0x06000944 RID: 2372
		protected abstract Task<bool> ReadAtStartImplementationAsync();

		/// <summary>
		/// Implementation of the reader logic when in state Value, Entry, Feed or Collection state.
		/// </summary>
		/// <returns>true if more items can be read from the reader; otherwise false.</returns>
		// Token: 0x06000945 RID: 2373
		protected abstract Task<bool> ReadNextParameterImplementationAsync();

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataCollectionReader" /> to read the collection with type <paramref name="expectedItemTypeReference" />.
		/// </summary>
		/// <param name="expectedItemTypeReference">Expected item type reference of the collection to read.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataCollectionReader" /> to read the collection with type <paramref name="expectedItemTypeReference" />.</returns>
		// Token: 0x06000946 RID: 2374
		protected abstract Task<ODataCollectionReader> CreateCollectionReaderAsync(IEdmTypeReference expectedItemTypeReference);

		/// <summary>
		/// Asynchronously reads the next <see cref="T:Microsoft.Data.OData.ODataItem" /> from the message payload.
		/// </summary>
		/// <returns>A task that when completed indicates whether more items were read.</returns>
		/// <remarks>The base class already implements this but only for fully synchronous readers, the implementation here
		/// allows fully asynchronous readers.</remarks>
		// Token: 0x06000947 RID: 2375 RVA: 0x0001D294 File Offset: 0x0001B494
		protected override Task<bool> ReadAsynchronously()
		{
			switch (this.State)
			{
			case ODataParameterReaderState.Start:
				return this.ReadAtStartImplementationAsync();
			case ODataParameterReaderState.Value:
			case ODataParameterReaderState.Collection:
				base.OnParameterCompleted();
				return this.ReadNextParameterImplementationAsync();
			case ODataParameterReaderState.Exception:
			case ODataParameterReaderState.Completed:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataParameterReaderCoreAsync_ReadAsynchronously));
			default:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataParameterReaderCoreAsync_ReadAsynchronously));
			}
		}
	}
}
