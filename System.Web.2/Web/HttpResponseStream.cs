using System;
using System.IO;

namespace System.Web
{
	// Token: 0x0200009D RID: 157
	internal class HttpResponseStream : Stream
	{
		// Token: 0x060007FA RID: 2042 RVA: 0x00023696 File Offset: 0x00022696
		internal HttpResponseStream(HttpWriter writer)
		{
			this._writer = writer;
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x060007FB RID: 2043 RVA: 0x000236A5 File Offset: 0x000226A5
		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x060007FC RID: 2044 RVA: 0x000236A8 File Offset: 0x000226A8
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x060007FD RID: 2045 RVA: 0x000236AB File Offset: 0x000226AB
		public override bool CanWrite
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x060007FE RID: 2046 RVA: 0x000236AE File Offset: 0x000226AE
		public override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x060007FF RID: 2047 RVA: 0x000236B5 File Offset: 0x000226B5
		// (set) Token: 0x06000800 RID: 2048 RVA: 0x000236BC File Offset: 0x000226BC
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

		// Token: 0x06000801 RID: 2049 RVA: 0x000236C4 File Offset: 0x000226C4
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					this._writer.Close();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x000236FC File Offset: 0x000226FC
		public override void Flush()
		{
			this._writer.Flush();
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x00023709 File Offset: 0x00022709
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x00023710 File Offset: 0x00022710
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x00023717 File Offset: 0x00022717
		public override int Read(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x00023720 File Offset: 0x00022720
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this._writer.IgnoringFurtherWrites)
			{
				return;
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			int num = buffer.Length - offset;
			if (offset < 0 || num <= 0)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (num < count)
			{
				count = num;
			}
			this._writer.WriteFromStream(buffer, offset, count);
		}

		// Token: 0x04001182 RID: 4482
		private HttpWriter _writer;
	}
}
