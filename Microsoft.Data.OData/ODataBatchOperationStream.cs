using System;
using System.IO;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// A stream handed to clients from ODataBatchOperationMessage.GetStream or ODataBatchOperationMessage.GetStreamAsync. 
	/// This stream communicates status changes to an IODataBatchOperationListener instance.
	/// </summary>
	// Token: 0x020001D3 RID: 467
	internal abstract class ODataBatchOperationStream : Stream
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="listener">Listener interface to be notified of operation changes.</param>
		// Token: 0x06000E83 RID: 3715 RVA: 0x000334D8 File Offset: 0x000316D8
		internal ODataBatchOperationStream(IODataBatchOperationListener listener)
		{
			this.listener = listener;
		}

		/// <summary>
		/// Seeks the stream. This operation is not supported by this stream.
		/// </summary>
		/// <param name="offset">The offset to seek to.</param>
		/// <param name="origin">The origin of the seek operation.</param>
		/// <returns>The new position in the stream.</returns>
		// Token: 0x06000E84 RID: 3716 RVA: 0x000334E7 File Offset: 0x000316E7
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// Disposes the object.
		/// </summary>
		/// <param name="disposing">True if called from Dispose; false if called form the finalizer.</param>
		// Token: 0x06000E85 RID: 3717 RVA: 0x000334EE File Offset: 0x000316EE
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.listener != null)
			{
				this.listener.BatchOperationContentStreamDisposed();
				this.listener = null;
			}
			base.Dispose(disposing);
		}

		/// <summary>
		/// Validates that the stream was not already disposed.
		/// </summary>
		// Token: 0x06000E86 RID: 3718 RVA: 0x00033514 File Offset: 0x00031714
		protected void ValidateNotDisposed()
		{
			if (this.listener == null)
			{
				throw new ObjectDisposedException(null, Strings.ODataBatchOperationStream_Disposed);
			}
		}

		/// <summary>Listener interface to be notified of operation changes.</summary>
		// Token: 0x040004FF RID: 1279
		private IODataBatchOperationListener listener;
	}
}
