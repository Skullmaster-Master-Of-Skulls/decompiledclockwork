using System;
using System.IO;
using System.Web;

namespace Microsoft.Owin.Host.SystemWeb.CallStreams
{
	// Token: 0x0200000B RID: 11
	internal class InputStream : DelegatingStream
	{
		// Token: 0x0600006D RID: 109 RVA: 0x00003AFC File Offset: 0x00001CFC
		internal InputStream(HttpRequestBase request)
		{
			this._request = request;
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00003B12 File Offset: 0x00001D12
		// (set) Token: 0x0600006F RID: 111 RVA: 0x00003B20 File Offset: 0x00001D20
		protected override Stream Stream
		{
			get
			{
				this.ResolveStream();
				return this._stream;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000070 RID: 112 RVA: 0x00003B28 File Offset: 0x00001D28
		public override bool CanSeek
		{
			get
			{
				switch (this._request.ReadEntityBodyMode)
				{
				case ReadEntityBodyMode.None:
				case ReadEntityBodyMode.Buffered:
					return this._preferBuffered;
				case ReadEntityBodyMode.Classic:
					return true;
				case ReadEntityBodyMode.Bufferless:
					return false;
				default:
					throw new NotImplementedException(this._request.ReadEntityBodyMode.ToString());
				}
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00003B7E File Offset: 0x00001D7E
		// (set) Token: 0x06000072 RID: 114 RVA: 0x00003B91 File Offset: 0x00001D91
		public override long Position
		{
			get
			{
				if (this._stream == null)
				{
					return 0L;
				}
				return base.Position;
			}
			set
			{
				this.Seek(value, SeekOrigin.Begin);
			}
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00003B9C File Offset: 0x00001D9C
		public override long Seek(long offset, SeekOrigin origin)
		{
			this.ResolveStream();
			if (this._bufferOnSeek)
			{
				if (origin == SeekOrigin.Begin && offset == this._stream.Position)
				{
					return this._stream.Position;
				}
				long position = this._stream.Position;
				byte[] array = new byte[1024];
				while (this._stream.Read(array, 0, array.Length) > 0)
				{
				}
				this._stream = this._request.InputStream;
				this._stream.Position = position;
				this._bufferOnSeek = false;
			}
			return base.Seek(offset, origin);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00003C2C File Offset: 0x00001E2C
		private void ResolveStream()
		{
			if (this._stream != null)
			{
				return;
			}
			switch (this._request.ReadEntityBodyMode)
			{
			case ReadEntityBodyMode.None:
				this._stream = (this._preferBuffered ? this._request.GetBufferedInputStream() : this._request.GetBufferlessInputStream());
				this._bufferOnSeek = this._preferBuffered;
				return;
			case ReadEntityBodyMode.Classic:
				break;
			case ReadEntityBodyMode.Bufferless:
				this._stream = this._request.GetBufferlessInputStream();
				return;
			case ReadEntityBodyMode.Buffered:
				this._stream = this._request.GetBufferedInputStream();
				try
				{
					this._stream = this._request.InputStream;
					return;
				}
				catch (InvalidOperationException)
				{
					this._bufferOnSeek = this._preferBuffered;
					return;
				}
				break;
			default:
				throw new NotImplementedException(this._request.ReadEntityBodyMode.ToString());
			}
			this._stream = this._request.InputStream;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00003D20 File Offset: 0x00001F20
		internal void DisableBuffering()
		{
			switch (this._request.ReadEntityBodyMode)
			{
			case ReadEntityBodyMode.None:
			case ReadEntityBodyMode.Classic:
			case ReadEntityBodyMode.Buffered:
				this._preferBuffered = false;
				this._bufferOnSeek = false;
				return;
			case ReadEntityBodyMode.Bufferless:
				return;
			default:
				throw new NotImplementedException(this._request.ReadEntityBodyMode.ToString());
			}
		}

		// Token: 0x04000017 RID: 23
		private readonly HttpRequestBase _request;

		// Token: 0x04000018 RID: 24
		private Stream _stream;

		// Token: 0x04000019 RID: 25
		private bool _preferBuffered = true;

		// Token: 0x0400001A RID: 26
		private bool _bufferOnSeek;
	}
}
