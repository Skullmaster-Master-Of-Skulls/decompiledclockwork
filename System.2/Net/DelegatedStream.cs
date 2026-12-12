using System;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net
{
	// Token: 0x02000227 RID: 551
	internal class DelegatedStream : Stream
	{
		// Token: 0x06001434 RID: 5172 RVA: 0x0006B4C0 File Offset: 0x000696C0
		protected DelegatedStream()
		{
		}

		// Token: 0x06001435 RID: 5173 RVA: 0x0006B4C8 File Offset: 0x000696C8
		protected DelegatedStream(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			this.stream = stream;
			this.netStream = stream as NetworkStream;
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06001436 RID: 5174 RVA: 0x0006B4F1 File Offset: 0x000696F1
		protected Stream BaseStream
		{
			get
			{
				return this.stream;
			}
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06001437 RID: 5175 RVA: 0x0006B4F9 File Offset: 0x000696F9
		public override bool CanRead
		{
			get
			{
				return this.stream.CanRead;
			}
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06001438 RID: 5176 RVA: 0x0006B506 File Offset: 0x00069706
		public override bool CanSeek
		{
			get
			{
				return this.stream.CanSeek;
			}
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06001439 RID: 5177 RVA: 0x0006B513 File Offset: 0x00069713
		public override bool CanWrite
		{
			get
			{
				return this.stream.CanWrite;
			}
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x0600143A RID: 5178 RVA: 0x0006B520 File Offset: 0x00069720
		public override long Length
		{
			get
			{
				if (!this.CanSeek)
				{
					throw new NotSupportedException(SR.GetString("SeekNotSupported"));
				}
				return this.stream.Length;
			}
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x0600143B RID: 5179 RVA: 0x0006B545 File Offset: 0x00069745
		// (set) Token: 0x0600143C RID: 5180 RVA: 0x0006B56A File Offset: 0x0006976A
		public override long Position
		{
			get
			{
				if (!this.CanSeek)
				{
					throw new NotSupportedException(SR.GetString("SeekNotSupported"));
				}
				return this.stream.Position;
			}
			set
			{
				if (!this.CanSeek)
				{
					throw new NotSupportedException(SR.GetString("SeekNotSupported"));
				}
				this.stream.Position = value;
			}
		}

		// Token: 0x0600143D RID: 5181 RVA: 0x0006B590 File Offset: 0x00069790
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			if (!this.CanRead)
			{
				throw new NotSupportedException(SR.GetString("ReadNotSupported"));
			}
			IAsyncResult asyncResult;
			if (this.netStream != null)
			{
				asyncResult = this.netStream.UnsafeBeginRead(buffer, offset, count, callback, state);
			}
			else
			{
				asyncResult = this.stream.BeginRead(buffer, offset, count, callback, state);
			}
			return asyncResult;
		}

		// Token: 0x0600143E RID: 5182 RVA: 0x0006B5E8 File Offset: 0x000697E8
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			if (!this.CanWrite)
			{
				throw new NotSupportedException(SR.GetString("WriteNotSupported"));
			}
			IAsyncResult asyncResult;
			if (this.netStream != null)
			{
				asyncResult = this.netStream.UnsafeBeginWrite(buffer, offset, count, callback, state);
			}
			else
			{
				asyncResult = this.stream.BeginWrite(buffer, offset, count, callback, state);
			}
			return asyncResult;
		}

		// Token: 0x0600143F RID: 5183 RVA: 0x0006B640 File Offset: 0x00069840
		public override void Close()
		{
			this.stream.Close();
		}

		// Token: 0x06001440 RID: 5184 RVA: 0x0006B650 File Offset: 0x00069850
		public override int EndRead(IAsyncResult asyncResult)
		{
			if (!this.CanRead)
			{
				throw new NotSupportedException(SR.GetString("ReadNotSupported"));
			}
			return this.stream.EndRead(asyncResult);
		}

		// Token: 0x06001441 RID: 5185 RVA: 0x0006B683 File Offset: 0x00069883
		public override void EndWrite(IAsyncResult asyncResult)
		{
			if (!this.CanWrite)
			{
				throw new NotSupportedException(SR.GetString("WriteNotSupported"));
			}
			this.stream.EndWrite(asyncResult);
		}

		// Token: 0x06001442 RID: 5186 RVA: 0x0006B6A9 File Offset: 0x000698A9
		public override void Flush()
		{
			this.stream.Flush();
		}

		// Token: 0x06001443 RID: 5187 RVA: 0x0006B6B6 File Offset: 0x000698B6
		public override Task FlushAsync(CancellationToken cancellationToken)
		{
			return this.stream.FlushAsync(cancellationToken);
		}

		// Token: 0x06001444 RID: 5188 RVA: 0x0006B6C4 File Offset: 0x000698C4
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (!this.CanRead)
			{
				throw new NotSupportedException(SR.GetString("ReadNotSupported"));
			}
			return this.stream.Read(buffer, offset, count);
		}

		// Token: 0x06001445 RID: 5189 RVA: 0x0006B6F9 File Offset: 0x000698F9
		public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			if (!this.CanRead)
			{
				throw new NotSupportedException(SR.GetString("ReadNotSupported"));
			}
			return this.stream.ReadAsync(buffer, offset, count, cancellationToken);
		}

		// Token: 0x06001446 RID: 5190 RVA: 0x0006B724 File Offset: 0x00069924
		public override long Seek(long offset, SeekOrigin origin)
		{
			if (!this.CanSeek)
			{
				throw new NotSupportedException(SR.GetString("SeekNotSupported"));
			}
			return this.stream.Seek(offset, origin);
		}

		// Token: 0x06001447 RID: 5191 RVA: 0x0006B758 File Offset: 0x00069958
		public override void SetLength(long value)
		{
			if (!this.CanSeek)
			{
				throw new NotSupportedException(SR.GetString("SeekNotSupported"));
			}
			this.stream.SetLength(value);
		}

		// Token: 0x06001448 RID: 5192 RVA: 0x0006B77E File Offset: 0x0006997E
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (!this.CanWrite)
			{
				throw new NotSupportedException(SR.GetString("WriteNotSupported"));
			}
			this.stream.Write(buffer, offset, count);
		}

		// Token: 0x06001449 RID: 5193 RVA: 0x0006B7A6 File Offset: 0x000699A6
		public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			if (!this.CanWrite)
			{
				throw new NotSupportedException(SR.GetString("WriteNotSupported"));
			}
			return this.stream.WriteAsync(buffer, offset, count, cancellationToken);
		}

		// Token: 0x04001611 RID: 5649
		private Stream stream;

		// Token: 0x04001612 RID: 5650
		private NetworkStream netStream;
	}
}
