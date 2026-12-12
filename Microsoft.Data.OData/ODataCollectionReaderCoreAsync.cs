using System;
using System.Threading.Tasks;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Base class for OData collection readers that verifies a proper sequence of read calls on the reader and which support true async operations.
	/// </summary>
	// Token: 0x0200014E RID: 334
	internal abstract class ODataCollectionReaderCoreAsync : ODataCollectionReaderCore
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="inputContext">The input to read from.</param>
		/// <param name="expectedItemTypeReference">The expected type reference for the items in the collection.</param>
		/// <param name="listener">If not null, the reader will notify the implementer of the interface of relevant state changes in the reader.</param>
		// Token: 0x0600090A RID: 2314 RVA: 0x0001CB99 File Offset: 0x0001AD99
		protected ODataCollectionReaderCoreAsync(ODataInputContext inputContext, IEdmTypeReference expectedItemTypeReference, IODataReaderWriterListener listener)
			: base(inputContext, expectedItemTypeReference, listener)
		{
		}

		/// <summary>
		/// Implementation of the collection reader logic when in state 'Start'.
		/// </summary>
		/// <returns>Task which returns true if more items can be read from the reader; otherwise false.</returns>
		// Token: 0x0600090B RID: 2315
		protected abstract Task<bool> ReadAtStartImplementationAsync();

		/// <summary>
		/// Implementation of the reader logic when in state 'CollectionStart'.
		/// </summary>
		/// <returns>Task which returns true if more nodes can be read from the reader; otherwise false.</returns>
		// Token: 0x0600090C RID: 2316
		protected abstract Task<bool> ReadAtCollectionStartImplementationAsync();

		/// <summary>
		/// Implementation of the reader logic when in state 'Value'.
		/// </summary>
		/// <returns>Task which returns true if more nodes can be read from the reader; otherwise false.</returns>
		// Token: 0x0600090D RID: 2317
		protected abstract Task<bool> ReadAtValueImplementationAsync();

		/// <summary>
		/// Implementation of the reader logic when in state 'CollectionEnd'.
		/// </summary>
		/// <returns>Task which should return false since no more nodes can be read from the reader after the collection ends.</returns>
		// Token: 0x0600090E RID: 2318
		protected abstract Task<bool> ReadAtCollectionEndImplementationAsync();

		/// <summary>
		/// Asynchronously reads the next <see cref="T:Microsoft.Data.OData.ODataItem" /> from the message payload.
		/// </summary>
		/// <returns>A task that when completed indicates whether more items were read.</returns>
		/// <remarks>The base class already implements this but only for fully synchronous readers, the implementation here
		/// allows fully asynchronous readers.</remarks>
		// Token: 0x0600090F RID: 2319 RVA: 0x0001CBA4 File Offset: 0x0001ADA4
		protected override Task<bool> ReadAsynchronously()
		{
			switch (this.State)
			{
			case ODataCollectionReaderState.Start:
				return this.ReadAtStartImplementationAsync();
			case ODataCollectionReaderState.CollectionStart:
				return this.ReadAtCollectionStartImplementationAsync();
			case ODataCollectionReaderState.Value:
				return this.ReadAtValueImplementationAsync();
			case ODataCollectionReaderState.CollectionEnd:
				return this.ReadAtCollectionEndImplementationAsync();
			case ODataCollectionReaderState.Exception:
			case ODataCollectionReaderState.Completed:
				return TaskUtils.GetFaultedTask<bool>(new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataCollectionReaderCoreAsync_ReadAsynchronously)));
			default:
				return TaskUtils.GetFaultedTask<bool>(new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataCollectionReaderCoreAsync_ReadAsynchronously)));
			}
		}
	}
}
