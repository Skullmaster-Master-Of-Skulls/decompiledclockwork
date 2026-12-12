using System;
using System.Threading.Tasks;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Base class for OData readers that verifies a proper sequence of read calls on the reader with true async operations.
	/// </summary>
	// Token: 0x0200015C RID: 348
	internal abstract class ODataReaderCoreAsync : ODataReaderCore
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="inputContext">The input to read the payload from.</param>
		/// <param name="readingFeed">true if the reader is created for reading a feed; false when it is created for reading an entry.</param>
		/// <param name="listener">If not null, the reader will notify the implementer of the interface of relevant state changes in the reader.</param>
		// Token: 0x06000982 RID: 2434 RVA: 0x0001D901 File Offset: 0x0001BB01
		protected ODataReaderCoreAsync(ODataInputContext inputContext, bool readingFeed, IODataReaderWriterListener listener)
			: base(inputContext, readingFeed, listener)
		{
		}

		/// <summary>
		/// Implementation of the reader logic when in state 'Start'.
		/// </summary>
		/// <returns>A task which returns true if more items can be read from the reader; otherwise false.</returns>
		// Token: 0x06000983 RID: 2435
		protected abstract Task<bool> ReadAtStartImplementationAsync();

		/// <summary>
		/// Implementation of the reader logic when in state 'FeedStart'.
		/// </summary>
		/// <returns>A task which returns true if more items can be read from the reader; otherwise false.</returns>
		// Token: 0x06000984 RID: 2436
		protected abstract Task<bool> ReadAtFeedStartImplementationAsync();

		/// <summary>
		/// Implementation of the reader logic when in state 'FeedEnd'.
		/// </summary>
		/// <returns>A task which returns true if more items can be read from the reader; otherwise false.</returns>
		// Token: 0x06000985 RID: 2437
		protected abstract Task<bool> ReadAtFeedEndImplementationAsync();

		/// <summary>
		/// Implementation of the reader logic when in state 'EntryStart'.
		/// </summary>
		/// <returns>A task which returns true if more items can be read from the reader; otherwise false.</returns>
		// Token: 0x06000986 RID: 2438
		protected abstract Task<bool> ReadAtEntryStartImplementationAsync();

		/// <summary>
		/// Implementation of the reader logic when in state 'EntryEnd'.
		/// </summary>
		/// <returns>A task which returns true if more items can be read from the reader; otherwise false.</returns>
		// Token: 0x06000987 RID: 2439
		protected abstract Task<bool> ReadAtEntryEndImplementationAsync();

		/// <summary>
		/// Implementation of the reader logic when in state 'NavigationLinkStart'.
		/// </summary>
		/// <returns>A task which returns true if more items can be read from the reader; otherwise false.</returns>
		// Token: 0x06000988 RID: 2440
		protected abstract Task<bool> ReadAtNavigationLinkStartImplementationAsync();

		/// <summary>
		/// Implementation of the reader logic when in state 'NavigationLinkEnd'.
		/// </summary>
		/// <returns>A task which returns true if more items can be read from the reader; otherwise false.</returns>
		// Token: 0x06000989 RID: 2441
		protected abstract Task<bool> ReadAtNavigationLinkEndImplementationAsync();

		/// <summary>
		/// Implementation of the reader logic when in state 'EntityReferenceLink'.
		/// </summary>
		/// <returns>A task which returns true if more items can be read from the reader; otherwise false.</returns>
		// Token: 0x0600098A RID: 2442
		protected abstract Task<bool> ReadAtEntityReferenceLinkAsync();

		/// <summary>
		/// Asynchronously reads the next <see cref="T:Microsoft.Data.OData.ODataItem" /> from the message payload.
		/// </summary>
		/// <returns>A task that when completed indicates whether more items were read.</returns>
		/// <remarks>The base class already implements this but only for fully synchronous readers, the implementation here
		/// allows fully asynchronous readers.</remarks>
		// Token: 0x0600098B RID: 2443 RVA: 0x0001D95C File Offset: 0x0001BB5C
		protected override Task<bool> ReadAsynchronously()
		{
			Task<bool> task;
			switch (this.State)
			{
			case ODataReaderState.Start:
				task = this.ReadAtStartImplementationAsync();
				break;
			case ODataReaderState.FeedStart:
				task = this.ReadAtFeedStartImplementationAsync();
				break;
			case ODataReaderState.FeedEnd:
				task = this.ReadAtFeedEndImplementationAsync();
				break;
			case ODataReaderState.EntryStart:
				task = TaskUtils.GetTaskForSynchronousOperation(delegate
				{
					base.IncreaseEntryDepth();
				}).FollowOnSuccessWithTask<bool>((Task t) => this.ReadAtEntryStartImplementationAsync());
				break;
			case ODataReaderState.EntryEnd:
				task = TaskUtils.GetTaskForSynchronousOperation(delegate
				{
					base.DecreaseEntryDepth();
				}).FollowOnSuccessWithTask<bool>((Task t) => this.ReadAtEntryEndImplementationAsync());
				break;
			case ODataReaderState.NavigationLinkStart:
				task = this.ReadAtNavigationLinkStartImplementationAsync();
				break;
			case ODataReaderState.NavigationLinkEnd:
				task = this.ReadAtNavigationLinkEndImplementationAsync();
				break;
			case ODataReaderState.EntityReferenceLink:
				task = this.ReadAtEntityReferenceLinkAsync();
				break;
			case ODataReaderState.Exception:
			case ODataReaderState.Completed:
				task = TaskUtils.GetFaultedTask<bool>(new ODataException(Strings.ODataReaderCore_NoReadCallsAllowed(this.State)));
				break;
			default:
				task = TaskUtils.GetFaultedTask<bool>(new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataReaderCoreAsync_ReadAsynchronously)));
				break;
			}
			return task.FollowOnSuccessWith<bool, bool>(delegate(Task<bool> t)
			{
				if ((this.State == ODataReaderState.EntryStart || this.State == ODataReaderState.EntryEnd) && this.Item != null)
				{
					ReaderValidationUtils.ValidateEntry(base.CurrentEntry);
				}
				return t.Result;
			});
		}
	}
}
