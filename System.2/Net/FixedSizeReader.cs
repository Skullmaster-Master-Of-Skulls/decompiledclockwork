using System;
using System.IO;

namespace System.Net
{
	// Token: 0x0200021F RID: 543
	internal class FixedSizeReader
	{
		// Token: 0x060013F6 RID: 5110 RVA: 0x0006A37D File Offset: 0x0006857D
		public FixedSizeReader(Stream transport)
		{
			this._Transport = transport;
		}

		// Token: 0x060013F7 RID: 5111 RVA: 0x0006A38C File Offset: 0x0006858C
		public int ReadPacket(byte[] buffer, int offset, int count)
		{
			int num = count;
			for (;;)
			{
				int num2 = this._Transport.Read(buffer, offset, num);
				if (num2 == 0)
				{
					break;
				}
				num -= num2;
				offset += num2;
				if (num == 0)
				{
					return count;
				}
			}
			if (num != count)
			{
				throw new IOException(SR.GetString("net_io_eof"));
			}
			return 0;
		}

		// Token: 0x060013F8 RID: 5112 RVA: 0x0006A3D0 File Offset: 0x000685D0
		public void AsyncReadPacket(AsyncProtocolRequest request)
		{
			this._Request = request;
			this._TotalRead = 0;
			this.StartReading();
		}

		// Token: 0x060013F9 RID: 5113 RVA: 0x0006A3E8 File Offset: 0x000685E8
		private void StartReading()
		{
			int num;
			do
			{
				IAsyncResult asyncResult = this._Transport.BeginRead(this._Request.Buffer, this._Request.Offset + this._TotalRead, this._Request.Count - this._TotalRead, FixedSizeReader._ReadCallback, this);
				if (!asyncResult.CompletedSynchronously)
				{
					break;
				}
				num = this._Transport.EndRead(asyncResult);
			}
			while (!this.CheckCompletionBeforeNextRead(num));
		}

		// Token: 0x060013FA RID: 5114 RVA: 0x0006A454 File Offset: 0x00068654
		private bool CheckCompletionBeforeNextRead(int bytes)
		{
			if (bytes == 0)
			{
				if (this._TotalRead == 0)
				{
					this._Request.CompleteRequest(0);
					return true;
				}
				throw new IOException(SR.GetString("net_io_eof"));
			}
			else
			{
				if ((this._TotalRead += bytes) == this._Request.Count)
				{
					this._Request.CompleteRequest(this._Request.Count);
					return true;
				}
				return false;
			}
		}

		// Token: 0x060013FB RID: 5115 RVA: 0x0006A4C4 File Offset: 0x000686C4
		private static void ReadCallback(IAsyncResult transportResult)
		{
			if (transportResult.CompletedSynchronously)
			{
				return;
			}
			FixedSizeReader fixedSizeReader = (FixedSizeReader)transportResult.AsyncState;
			AsyncProtocolRequest request = fixedSizeReader._Request;
			try
			{
				int num = fixedSizeReader._Transport.EndRead(transportResult);
				if (!fixedSizeReader.CheckCompletionBeforeNextRead(num))
				{
					fixedSizeReader.StartReading();
				}
			}
			catch (Exception ex)
			{
				if (request.IsUserCompleted)
				{
					throw;
				}
				request.CompleteWithError(ex);
			}
		}

		// Token: 0x040015EF RID: 5615
		private static readonly AsyncCallback _ReadCallback = new AsyncCallback(FixedSizeReader.ReadCallback);

		// Token: 0x040015F0 RID: 5616
		private readonly Stream _Transport;

		// Token: 0x040015F1 RID: 5617
		private AsyncProtocolRequest _Request;

		// Token: 0x040015F2 RID: 5618
		private int _TotalRead;
	}
}
