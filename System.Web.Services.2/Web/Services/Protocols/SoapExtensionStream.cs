using System;
using System.IO;

namespace System.Web.Services.Protocols
{
	// Token: 0x02000103 RID: 259
	internal class SoapExtensionStream : Stream
	{
		// Token: 0x060008D7 RID: 2263 RVA: 0x0003F521 File Offset: 0x0003D721
		internal SoapExtensionStream()
		{
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x0003F529 File Offset: 0x0003D729
		private bool EnsureStreamReady()
		{
			if (this.streamReady)
			{
				return true;
			}
			throw new InvalidOperationException(Res.GetString("WebBadStreamState"));
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060008D9 RID: 2265 RVA: 0x0003F544 File Offset: 0x0003D744
		public override bool CanRead
		{
			get
			{
				this.EnsureStreamReady();
				return this.innerStream.CanRead;
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060008DA RID: 2266 RVA: 0x0003F558 File Offset: 0x0003D758
		public override bool CanSeek
		{
			get
			{
				this.EnsureStreamReady();
				return this.innerStream.CanSeek;
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x060008DB RID: 2267 RVA: 0x0003F56C File Offset: 0x0003D76C
		public override bool CanWrite
		{
			get
			{
				this.EnsureStreamReady();
				return this.innerStream.CanWrite;
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060008DC RID: 2268 RVA: 0x0003F580 File Offset: 0x0003D780
		internal bool HasWritten
		{
			get
			{
				return this.hasWritten;
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060008DD RID: 2269 RVA: 0x0003F588 File Offset: 0x0003D788
		public override long Length
		{
			get
			{
				this.EnsureStreamReady();
				return this.innerStream.Length;
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060008DE RID: 2270 RVA: 0x0003F59C File Offset: 0x0003D79C
		// (set) Token: 0x060008DF RID: 2271 RVA: 0x0003F5B0 File Offset: 0x0003D7B0
		public override long Position
		{
			get
			{
				this.EnsureStreamReady();
				return this.innerStream.Position;
			}
			set
			{
				this.EnsureStreamReady();
				this.hasWritten = true;
				this.innerStream.Position = value;
			}
		}

		// Token: 0x060008E0 RID: 2272 RVA: 0x0003F5CC File Offset: 0x0003D7CC
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					this.EnsureStreamReady();
					this.hasWritten = true;
					this.innerStream.Close();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x060008E1 RID: 2273 RVA: 0x0003F610 File Offset: 0x0003D810
		public override void Flush()
		{
			this.EnsureStreamReady();
			this.hasWritten = true;
			this.innerStream.Flush();
		}

		// Token: 0x060008E2 RID: 2274 RVA: 0x0003F62B File Offset: 0x0003D82B
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			this.EnsureStreamReady();
			return this.innerStream.BeginRead(buffer, offset, count, callback, state);
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x0003F646 File Offset: 0x0003D846
		public override int EndRead(IAsyncResult asyncResult)
		{
			this.EnsureStreamReady();
			return this.innerStream.EndRead(asyncResult);
		}

		// Token: 0x060008E4 RID: 2276 RVA: 0x0003F65B File Offset: 0x0003D85B
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			this.EnsureStreamReady();
			this.hasWritten = true;
			return this.innerStream.BeginWrite(buffer, offset, count, callback, state);
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x0003F67D File Offset: 0x0003D87D
		public override void EndWrite(IAsyncResult asyncResult)
		{
			this.EnsureStreamReady();
			this.hasWritten = true;
			this.innerStream.EndWrite(asyncResult);
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x0003F699 File Offset: 0x0003D899
		public override long Seek(long offset, SeekOrigin origin)
		{
			this.EnsureStreamReady();
			return this.innerStream.Seek(offset, origin);
		}

		// Token: 0x060008E7 RID: 2279 RVA: 0x0003F6AF File Offset: 0x0003D8AF
		public override void SetLength(long value)
		{
			this.EnsureStreamReady();
			this.innerStream.SetLength(value);
		}

		// Token: 0x060008E8 RID: 2280 RVA: 0x0003F6C4 File Offset: 0x0003D8C4
		public override int Read(byte[] buffer, int offset, int count)
		{
			this.EnsureStreamReady();
			return this.innerStream.Read(buffer, offset, count);
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x0003F6DB File Offset: 0x0003D8DB
		public override int ReadByte()
		{
			this.EnsureStreamReady();
			return this.innerStream.ReadByte();
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x0003F6EF File Offset: 0x0003D8EF
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.EnsureStreamReady();
			this.hasWritten = true;
			this.innerStream.Write(buffer, offset, count);
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x0003F70D File Offset: 0x0003D90D
		public override void WriteByte(byte value)
		{
			this.EnsureStreamReady();
			this.hasWritten = true;
			this.innerStream.WriteByte(value);
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x0003F729 File Offset: 0x0003D929
		internal void SetInnerStream(Stream stream)
		{
			this.innerStream = stream;
			this.hasWritten = false;
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x0003F739 File Offset: 0x0003D939
		internal void SetStreamReady()
		{
			this.streamReady = true;
		}

		// Token: 0x04000572 RID: 1394
		internal Stream innerStream;

		// Token: 0x04000573 RID: 1395
		private bool hasWritten;

		// Token: 0x04000574 RID: 1396
		private bool streamReady;
	}
}
