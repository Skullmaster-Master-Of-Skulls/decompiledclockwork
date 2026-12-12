using System;
using System.IO;

namespace System.Web.Services.Protocols
{
	// Token: 0x020000C4 RID: 196
	internal class BufferedResponseStream : Stream
	{
		// Token: 0x060006C4 RID: 1732 RVA: 0x0003653B File Offset: 0x0003473B
		internal BufferedResponseStream(Stream outputStream, int buffersize)
		{
			this.buffer = new byte[buffersize];
			this.outputStream = outputStream;
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x060006C5 RID: 1733 RVA: 0x00007222 File Offset: 0x00005422
		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x00007222 File Offset: 0x00005422
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x060006C7 RID: 1735 RVA: 0x0002DE54 File Offset: 0x0002C054
		public override bool CanWrite
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x0003655D File Offset: 0x0003475D
		public override long Length
		{
			get
			{
				throw new NotSupportedException(Res.GetString("StreamDoesNotSeek"));
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x060006C9 RID: 1737 RVA: 0x0003655D File Offset: 0x0003475D
		// (set) Token: 0x060006CA RID: 1738 RVA: 0x0003655D File Offset: 0x0003475D
		public override long Position
		{
			get
			{
				throw new NotSupportedException(Res.GetString("StreamDoesNotSeek"));
			}
			set
			{
				throw new NotSupportedException(Res.GetString("StreamDoesNotSeek"));
			}
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x00036570 File Offset: 0x00034770
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					this.outputStream.Close();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x170001CB RID: 459
		// (set) Token: 0x060006CC RID: 1740 RVA: 0x000365A8 File Offset: 0x000347A8
		internal bool FlushEnabled
		{
			set
			{
				this.flushEnabled = value;
			}
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x000365B1 File Offset: 0x000347B1
		public override void Flush()
		{
			if (!this.flushEnabled)
			{
				return;
			}
			this.FlushWrite();
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x000365C2 File Offset: 0x000347C2
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			throw new NotSupportedException(Res.GetString("StreamDoesNotRead"));
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x000365C2 File Offset: 0x000347C2
		public override int EndRead(IAsyncResult asyncResult)
		{
			throw new NotSupportedException(Res.GetString("StreamDoesNotRead"));
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x0003655D File Offset: 0x0003475D
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException(Res.GetString("StreamDoesNotSeek"));
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x0003655D File Offset: 0x0003475D
		public override void SetLength(long value)
		{
			throw new NotSupportedException(Res.GetString("StreamDoesNotSeek"));
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x000365C2 File Offset: 0x000347C2
		public override int Read(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException(Res.GetString("StreamDoesNotRead"));
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x000365C2 File Offset: 0x000347C2
		public override int ReadByte()
		{
			throw new NotSupportedException(Res.GetString("StreamDoesNotRead"));
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x000365D4 File Offset: 0x000347D4
		public override void Write(byte[] array, int offset, int count)
		{
			if (this.position > 0)
			{
				int num = this.buffer.Length - this.position;
				if (num > 0)
				{
					if (num > count)
					{
						num = count;
					}
					Array.Copy(array, offset, this.buffer, this.position, num);
					this.position += num;
					if (count == num)
					{
						return;
					}
					offset += num;
					count -= num;
				}
				this.FlushWrite();
			}
			if (count >= this.buffer.Length)
			{
				this.outputStream.Write(array, offset, count);
				return;
			}
			Array.Copy(array, offset, this.buffer, this.position, count);
			this.position = count;
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x00036670 File Offset: 0x00034870
		private void FlushWrite()
		{
			if (this.position > 0)
			{
				this.outputStream.Write(this.buffer, 0, this.position);
				this.position = 0;
			}
			this.outputStream.Flush();
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x000366A8 File Offset: 0x000348A8
		public override void WriteByte(byte value)
		{
			if (this.position == this.buffer.Length)
			{
				this.FlushWrite();
			}
			byte[] array = this.buffer;
			int num = this.position;
			this.position = num + 1;
			array[num] = value;
		}

		// Token: 0x040004AB RID: 1195
		private Stream outputStream;

		// Token: 0x040004AC RID: 1196
		private byte[] buffer;

		// Token: 0x040004AD RID: 1197
		private int position;

		// Token: 0x040004AE RID: 1198
		private bool flushEnabled = true;
	}
}
