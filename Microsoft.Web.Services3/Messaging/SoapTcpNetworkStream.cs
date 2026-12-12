using System;
using System.IO;
using System.Net.Sockets;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000D0 RID: 208
	internal sealed class SoapTcpNetworkStream : Stream
	{
		// Token: 0x0600067A RID: 1658 RVA: 0x0001B7F4 File Offset: 0x0001A7F4
		internal SoapTcpNetworkStream(Socket socket)
		{
			if (socket == null)
			{
				throw new ArgumentNullException("socket");
			}
			if (!socket.Connected)
			{
				throw new ArgumentException(SR.GetString("WSE2142"));
			}
			this._socket = socket;
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x0001B82C File Offset: 0x0001A82C
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset < 0 || offset > buffer.Length)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (count < 0 || count > buffer.Length - offset)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this._socket == null || !this._socket.Connected)
			{
				throw new IOException(SR.GetString("WSE2143"));
			}
			IAsyncResult asyncResult;
			try
			{
				asyncResult = this._socket.BeginReceive(buffer, offset, count, SocketFlags.None, callback, state);
			}
			catch (Exception ex)
			{
				throw new IOException(SR.GetString("WSE2144"), ex);
			}
			return asyncResult;
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x0001B8D4 File Offset: 0x0001A8D4
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset < 0 || offset > buffer.Length)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (count < 0 || count > buffer.Length - offset)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this._socket == null || !this._socket.Connected)
			{
				throw new IOException(SR.GetString("WSE2145"));
			}
			IAsyncResult asyncResult;
			try
			{
				asyncResult = this._socket.BeginSend(buffer, offset, count, SocketFlags.None, callback, state);
			}
			catch (Exception ex)
			{
				throw new IOException(SR.GetString("WSE2146"), ex);
			}
			return asyncResult;
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x0600067D RID: 1661 RVA: 0x0001B97C File Offset: 0x0001A97C
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x0600067E RID: 1662 RVA: 0x0001B97F File Offset: 0x0001A97F
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x0001B982 File Offset: 0x0001A982
		public override bool CanWrite
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x0001B988 File Offset: 0x0001A988
		public override int EndRead(IAsyncResult asyncResult)
		{
			if (asyncResult == null)
			{
				throw new ArgumentNullException("asyncResult");
			}
			if (this._socket == null || !this._socket.Connected)
			{
				throw new IOException(SR.GetString("WSE2147"));
			}
			int num;
			try
			{
				num = this._socket.EndReceive(asyncResult);
			}
			catch (Exception ex)
			{
				throw new IOException(SR.GetString("WSE2148"), ex);
			}
			return num;
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x0001B9FC File Offset: 0x0001A9FC
		public override void EndWrite(IAsyncResult asyncResult)
		{
			if (asyncResult == null)
			{
				throw new ArgumentNullException("asyncResult");
			}
			if (this._socket == null || !this._socket.Connected)
			{
				throw new IOException(SR.GetString("WSE2149"));
			}
			try
			{
				this._socket.EndSend(asyncResult);
			}
			catch (Exception ex)
			{
				throw new IOException(SR.GetString("WSE2150"), ex);
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000682 RID: 1666 RVA: 0x0001BA70 File Offset: 0x0001AA70
		public override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x0001BA77 File Offset: 0x0001AA77
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x0001BA7E File Offset: 0x0001AA7E
		public override void Close()
		{
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x0001BA80 File Offset: 0x0001AA80
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000686 RID: 1670 RVA: 0x0001BA87 File Offset: 0x0001AA87
		// (set) Token: 0x06000687 RID: 1671 RVA: 0x0001BA8E File Offset: 0x0001AA8E
		public override long Position
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x0001BA95 File Offset: 0x0001AA95
		public override void Flush()
		{
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x0001BA98 File Offset: 0x0001AA98
		public override void Write(byte[] buffer, int offset, int count)
		{
			IAsyncResult asyncResult = this.BeginWrite(buffer, offset, count, null, null);
			if (!asyncResult.IsCompleted)
			{
				asyncResult.AsyncWaitHandle.WaitOne();
			}
			this.EndWrite(asyncResult);
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x0001BACC File Offset: 0x0001AACC
		public override int Read(byte[] buffer, int offset, int count)
		{
			IAsyncResult asyncResult = this.BeginRead(buffer, offset, count, null, null);
			if (!asyncResult.IsCompleted)
			{
				asyncResult.AsyncWaitHandle.WaitOne();
			}
			return this.EndRead(asyncResult);
		}

		// Token: 0x04000544 RID: 1348
		private Socket _socket;
	}
}
