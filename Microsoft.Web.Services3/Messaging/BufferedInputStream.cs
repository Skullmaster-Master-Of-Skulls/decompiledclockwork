using System;
using System.IO;
using Microsoft.Web.Services3.Mime;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x02000095 RID: 149
	internal class BufferedInputStream : DelegatedStream
	{
		// Token: 0x060004C4 RID: 1220 RVA: 0x000139CC File Offset: 0x000129CC
		public BufferedInputStream(Stream stream, byte[] preReadBuffer)
			: base(stream)
		{
			this.preReadBuffer = preReadBuffer;
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x000139DC File Offset: 0x000129DC
		private bool ReadFromBuffer(byte[] buffer, int offset, int count, out int bytesRead)
		{
			if (this.preReadBuffer == null)
			{
				bytesRead = -1;
				return false;
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset >= buffer.Length)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (count == 0)
			{
				bytesRead = 0;
			}
			else
			{
				buffer[offset] = this.preReadBuffer[0];
				this.preReadBuffer = null;
				bytesRead = 1;
			}
			return true;
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x00013A48 File Offset: 0x00012A48
		public override int ReadByte()
		{
			if (this.preReadBuffer != null)
			{
				int num = (int)this.preReadBuffer[0];
				this.preReadBuffer = null;
				return num;
			}
			return base.ReadByte();
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x00013A78 File Offset: 0x00012A78
		public override int Read(byte[] buffer, int offset, int count)
		{
			int num;
			if (this.ReadFromBuffer(buffer, offset, count, out num))
			{
				return num;
			}
			return base.Read(buffer, offset, count);
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x00013AA0 File Offset: 0x00012AA0
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			int num;
			if (this.ReadFromBuffer(buffer, offset, count, out num))
			{
				return new TypedCompletedAsyncResult<int>(num, callback, state);
			}
			return base.BeginRead(buffer, offset, count, callback, state);
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x00013AD2 File Offset: 0x00012AD2
		public override int EndRead(IAsyncResult result)
		{
			if (result is TypedCompletedAsyncResult<int>)
			{
				return TypedCompletedAsyncResult<int>.End(result);
			}
			return base.EndRead(result);
		}

		// Token: 0x0400049C RID: 1180
		private byte[] preReadBuffer;
	}
}
