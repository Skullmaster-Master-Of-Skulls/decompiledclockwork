using System;
using System.IO;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Stream wrapper for the message stream to ignore the Stream.Dispose method so that readers/writers on top of
	/// it can be disposed without affecting it.
	/// </summary>
	// Token: 0x020001CA RID: 458
	internal sealed class NonDisposingStream : Stream
	{
		/// <summary>
		/// Constructs an instance of the stream wrapper class.
		/// </summary>
		/// <param name="innerStream">Stream that is being wrapped.</param>
		// Token: 0x06000E37 RID: 3639 RVA: 0x00032524 File Offset: 0x00030724
		internal NonDisposingStream(Stream innerStream)
		{
			this.innerStream = innerStream;
		}

		/// <summary>
		/// Determines if the stream can read.
		/// </summary>
		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000E38 RID: 3640 RVA: 0x00032533 File Offset: 0x00030733
		public override bool CanRead
		{
			get
			{
				return this.innerStream.CanRead;
			}
		}

		/// <summary>
		/// Determines if the stream can seek.
		/// </summary>
		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000E39 RID: 3641 RVA: 0x00032540 File Offset: 0x00030740
		public override bool CanSeek
		{
			get
			{
				return this.innerStream.CanSeek;
			}
		}

		/// <summary>
		/// Determines if the stream can write.
		/// </summary>
		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000E3A RID: 3642 RVA: 0x0003254D File Offset: 0x0003074D
		public override bool CanWrite
		{
			get
			{
				return this.innerStream.CanWrite;
			}
		}

		/// <summary>
		/// Returns the length of the stream.
		/// </summary>
		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000E3B RID: 3643 RVA: 0x0003255A File Offset: 0x0003075A
		public override long Length
		{
			get
			{
				return this.innerStream.Length;
			}
		}

		/// <summary>
		/// Gets or sets the position in the stream.
		/// </summary>
		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000E3C RID: 3644 RVA: 0x00032567 File Offset: 0x00030767
		// (set) Token: 0x06000E3D RID: 3645 RVA: 0x00032574 File Offset: 0x00030774
		public override long Position
		{
			get
			{
				return this.innerStream.Position;
			}
			set
			{
				this.innerStream.Position = value;
			}
		}

		/// <summary>
		/// Flush the stream to the underlying storage.
		/// </summary>
		// Token: 0x06000E3E RID: 3646 RVA: 0x00032582 File Offset: 0x00030782
		public override void Flush()
		{
			this.innerStream.Flush();
		}

		/// <summary>
		/// Reads data from the stream.
		/// </summary>
		/// <param name="buffer">The buffer to read the data to.</param>
		/// <param name="offset">The offset in the buffer to write to.</param>
		/// <param name="count">The number of bytes to read.</param>
		/// <returns>The number of bytes actually read.</returns>
		// Token: 0x06000E3F RID: 3647 RVA: 0x0003258F File Offset: 0x0003078F
		public override int Read(byte[] buffer, int offset, int count)
		{
			return this.innerStream.Read(buffer, offset, count);
		}

		/// <summary>
		/// Begins a read operation from the stream.
		/// </summary>
		/// <param name="buffer">The buffer to read the data to.</param>
		/// <param name="offset">The offset in the buffer to write to.</param>
		/// <param name="count">The number of bytes to read.</param>
		/// <param name="callback">The async callback.</param>
		/// <param name="state">The async state.</param>
		/// <returns>Async result representing the asynchornous operation.</returns>
		// Token: 0x06000E40 RID: 3648 RVA: 0x0003259F File Offset: 0x0003079F
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return this.innerStream.BeginRead(buffer, offset, count, callback, state);
		}

		/// <summary>
		/// Ends a read operation from the stream.
		/// </summary>
		/// <param name="asyncResult">The async result representing the read operation.</param>
		/// <returns>The number of bytes actually read.</returns>
		// Token: 0x06000E41 RID: 3649 RVA: 0x000325B3 File Offset: 0x000307B3
		public override int EndRead(IAsyncResult asyncResult)
		{
			return this.innerStream.EndRead(asyncResult);
		}

		/// <summary>
		/// Seeks the stream.
		/// </summary>
		/// <param name="offset">The offset to seek to.</param>
		/// <param name="origin">The origin of the seek operation.</param>
		/// <returns>The new position in the stream.</returns>
		// Token: 0x06000E42 RID: 3650 RVA: 0x000325C1 File Offset: 0x000307C1
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this.innerStream.Seek(offset, origin);
		}

		/// <summary>
		/// Sets the length of the stream.
		/// </summary>
		/// <param name="value">The length in bytes to set.</param>
		// Token: 0x06000E43 RID: 3651 RVA: 0x000325D0 File Offset: 0x000307D0
		public override void SetLength(long value)
		{
			this.innerStream.SetLength(value);
		}

		/// <summary>
		/// Writes to the stream.
		/// </summary>
		/// <param name="buffer">The buffer to get data from.</param>
		/// <param name="offset">The offset in the buffer to start from.</param>
		/// <param name="count">The number of bytes to write.</param>
		// Token: 0x06000E44 RID: 3652 RVA: 0x000325DE File Offset: 0x000307DE
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.innerStream.Write(buffer, offset, count);
		}

		/// <summary>
		/// Begins an asynchronous write operation to the stream.
		/// </summary>
		/// <param name="buffer">The buffer to get data from.</param>
		/// <param name="offset">The offset in the buffer to start from.</param>
		/// <param name="count">The number of bytes to write.</param>
		/// <param name="callback">The async callback.</param>
		/// <param name="state">The async state.</param>
		/// <returns>Async result representing the write operation.</returns>
		// Token: 0x06000E45 RID: 3653 RVA: 0x000325EE File Offset: 0x000307EE
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return this.innerStream.BeginWrite(buffer, offset, count, callback, state);
		}

		/// <summary>
		/// Ends the asynchronous write operation.
		/// </summary>
		/// <param name="asyncResult">Async result representing the write operation.</param>
		// Token: 0x06000E46 RID: 3654 RVA: 0x00032602 File Offset: 0x00030802
		public override void EndWrite(IAsyncResult asyncResult)
		{
			this.innerStream.EndWrite(asyncResult);
		}

		/// <summary>
		/// Stream that is being wrapped.
		/// </summary>
		// Token: 0x040004B1 RID: 1201
		private readonly Stream innerStream;
	}
}
