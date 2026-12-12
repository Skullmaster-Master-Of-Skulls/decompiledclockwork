using System;
using System.IO;

namespace System.Runtime.Remoting.Channels.Ipc
{
	// Token: 0x0200005B RID: 91
	internal sealed class PipeStream : Stream
	{
		// Token: 0x060002E5 RID: 741 RVA: 0x0000E341 File Offset: 0x0000D341
		public PipeStream(IpcPort port)
		{
			if (port == null)
			{
				throw new ArgumentNullException("port");
			}
			this._port = port;
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060002E6 RID: 742 RVA: 0x0000E35E File Offset: 0x0000D35E
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x0000E361 File Offset: 0x0000D361
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060002E8 RID: 744 RVA: 0x0000E364 File Offset: 0x0000D364
		public override bool CanWrite
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x0000E367 File Offset: 0x0000D367
		public override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060002EA RID: 746 RVA: 0x0000E36E File Offset: 0x0000D36E
		// (set) Token: 0x060002EB RID: 747 RVA: 0x0000E375 File Offset: 0x0000D375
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

		// Token: 0x060002EC RID: 748 RVA: 0x0000E37C File Offset: 0x0000D37C
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0000E384 File Offset: 0x0000D384
		public override int Read(byte[] buffer, int offset, int size)
		{
			if (this._timeout <= 0)
			{
				return this._port.Read(buffer, offset, size);
			}
			IAsyncResult asyncResult = this._port.BeginRead(buffer, offset, size, null, null);
			if (this._timeout > 0 && !asyncResult.IsCompleted)
			{
				asyncResult.AsyncWaitHandle.WaitOne(this._timeout, false);
				if (!asyncResult.IsCompleted)
				{
					throw new RemotingTimeoutException();
				}
			}
			return this._port.EndRead(asyncResult);
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0000E3F8 File Offset: 0x0000D3F8
		public override void Write(byte[] buffer, int offset, int count)
		{
			this._port.Write(buffer, offset, count);
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0000E408 File Offset: 0x0000D408
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					this._port.Dispose();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0000E440 File Offset: 0x0000D440
		public override void Flush()
		{
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x0000E444 File Offset: 0x0000D444
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int size, AsyncCallback callback, object state)
		{
			return this._port.BeginRead(buffer, offset, size, callback, state);
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0000E465 File Offset: 0x0000D465
		public override int EndRead(IAsyncResult asyncResult)
		{
			return this._port.EndRead(asyncResult);
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0000E473 File Offset: 0x0000D473
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int size, AsyncCallback callback, object state)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0000E47A File Offset: 0x0000D47A
		public override void EndWrite(IAsyncResult asyncResult)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x0000E481 File Offset: 0x0000D481
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0400020D RID: 525
		private IpcPort _port;

		// Token: 0x0400020E RID: 526
		private int _timeout;
	}
}
