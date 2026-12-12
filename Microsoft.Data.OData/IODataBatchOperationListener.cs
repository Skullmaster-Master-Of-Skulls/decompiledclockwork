using System;
using System.Threading.Tasks;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// An interface that allows creators of a <see cref="T:Microsoft.Data.OData.ODataBatchOperationStream" /> to listen for status changes
	/// of the operation stream.
	/// </summary>
	// Token: 0x0200024C RID: 588
	internal interface IODataBatchOperationListener
	{
		/// <summary>
		/// This method notifies the implementer of this interface that the content stream for a batch operation has been requested.
		/// </summary>
		// Token: 0x060012DC RID: 4828
		void BatchOperationContentStreamRequested();

		/// <summary>
		/// This method notifies the implementer of this interface that the content stream for a batch operation has been requested.
		/// </summary>
		/// <returns>
		/// A task representing any async operation that is running in reaction to the 
		/// status change (or null if no such action is required).
		/// </returns>
		// Token: 0x060012DD RID: 4829
		Task BatchOperationContentStreamRequestedAsync();

		/// <summary>
		/// This method notifies the implementer of this interface that the content stream of a batch operation has been disposed.
		/// </summary>
		// Token: 0x060012DE RID: 4830
		void BatchOperationContentStreamDisposed();
	}
}
