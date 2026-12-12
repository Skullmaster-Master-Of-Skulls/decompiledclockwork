using System;
using System.IO;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// A stream handed to clients from ODataBatchOperationMessage.GetStream or ODataBatchOperationMessage.GetStreamAsync. 
	/// This stream communicates status changes to the owning batch writer (via IODataBatchOperationListener) 
	/// to properly flush buffered data and move the batch writer's state machine forward.
	/// </summary>
	// Token: 0x020001D4 RID: 468
	internal sealed class ODataBatchOperationWriteStream : ODataBatchOperationStream
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="batchStream">The underlying stream to write the message to.</param>
		/// <param name="listener">Listener interface to be notified of operation changes.</param>
		// Token: 0x06000E87 RID: 3719 RVA: 0x0003352A File Offset: 0x0003172A
		internal ODataBatchOperationWriteStream(Stream batchStream, IODataBatchOperationListener listener)
			: base(listener)
		{
			this.batchStream = batchStream;
		}

		/// <summary>
		/// Determines if the stream can read - this one can't
		/// </summary>
		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000E88 RID: 3720 RVA: 0x0003353A File Offset: 0x0003173A
		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Determines if the stream can seek - this one can't
		/// </summary>
		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000E89 RID: 3721 RVA: 0x0003353D File Offset: 0x0003173D
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Determines if the stream can write - this one can
		/// </summary>
		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000E8A RID: 3722 RVA: 0x00033540 File Offset: 0x00031740
		public override bool CanWrite
		{
			get
			{
				return true;
			}
		}

		/// <summary>
		/// Returns the length of the stream.
		/// </summary>
		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000E8B RID: 3723 RVA: 0x00033543 File Offset: 0x00031743
		public override long Length
		{
			get
			{
				base.ValidateNotDisposed();
				return this.batchStream.Length;
			}
		}

		/// <summary>
		/// Gets or sets the position in the stream. Setting of the position is not supported since the stream doesn't support seeking.
		/// </summary>
		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000E8C RID: 3724 RVA: 0x00033556 File Offset: 0x00031756
		// (set) Token: 0x06000E8D RID: 3725 RVA: 0x00033569 File Offset: 0x00031769
		public override long Position
		{
			get
			{
				base.ValidateNotDisposed();
				return this.batchStream.Position;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		/// <summary>
		/// Sets the length of the stream.
		/// </summary>
		/// <param name="value">The length in bytes to set.</param>
		// Token: 0x06000E8E RID: 3726 RVA: 0x00033570 File Offset: 0x00031770
		public override void SetLength(long value)
		{
			base.ValidateNotDisposed();
			this.batchStream.SetLength(value);
		}

		/// <summary>
		/// Writes to the stream.
		/// </summary>
		/// <param name="buffer">The buffer to get data from.</param>
		/// <param name="offset">The offset in the buffer to start from.</param>
		/// <param name="count">The number of bytes to write.</param>
		// Token: 0x06000E8F RID: 3727 RVA: 0x00033584 File Offset: 0x00031784
		public override void Write(byte[] buffer, int offset, int count)
		{
			base.ValidateNotDisposed();
			this.batchStream.Write(buffer, offset, count);
		}

		/// <summary>
		/// Writes to the stream.
		/// </summary>
		/// <param name="buffer">The buffer to get data from.</param>
		/// <param name="offset">The offset in the buffer to start from.</param>
		/// <param name="count">The number of bytes to write.</param>
		/// <param name="callback">The callback to be called when the asynchronous operation completes.</param>
		/// <param name="state">A custom state object to be associated with the asynchronous operation.</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> for the asynchronous writing of the buffer to the stream.</returns>
		// Token: 0x06000E90 RID: 3728 RVA: 0x0003359A File Offset: 0x0003179A
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			base.ValidateNotDisposed();
			return this.batchStream.BeginWrite(buffer, offset, count, callback, state);
		}

		/// <summary>
		/// Finish the asynchronous write operation.
		/// </summary>
		/// <param name="asyncResult">The <see cref="T:System.IAsyncResult" /> returned from BaginWrite.</param>
		// Token: 0x06000E91 RID: 3729 RVA: 0x000335B4 File Offset: 0x000317B4
		public override void EndWrite(IAsyncResult asyncResult)
		{
			base.ValidateNotDisposed();
			this.batchStream.EndWrite(asyncResult);
		}

		/// <summary>
		/// Reads data from the stream. This operation is not supported by this stream.
		/// </summary>
		/// <param name="buffer">The buffer to read the data to.</param>
		/// <param name="offset">The offset in the buffer to write to.</param>
		/// <param name="count">The number of bytes to read.</param>
		/// <returns>The number of bytes actually read.</returns>
		// Token: 0x06000E92 RID: 3730 RVA: 0x000335C8 File Offset: 0x000317C8
		public override int Read(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// Flush the stream to the underlying batch stream.
		/// </summary>
		// Token: 0x06000E93 RID: 3731 RVA: 0x000335CF File Offset: 0x000317CF
		public override void Flush()
		{
			base.ValidateNotDisposed();
			this.batchStream.Flush();
		}

		/// <summary>
		/// Dispose the operation stream.
		/// </summary>
		/// <param name="disposing">If 'true' this method is called from user code; if 'false' it is called by the runtime.</param>
		// Token: 0x06000E94 RID: 3732 RVA: 0x000335E2 File Offset: 0x000317E2
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.batchStream = null;
			}
			base.Dispose(disposing);
		}

		/// <summary>The batch stream underlying this operation stream.</summary>
		// Token: 0x04000500 RID: 1280
		private Stream batchStream;
	}
}
