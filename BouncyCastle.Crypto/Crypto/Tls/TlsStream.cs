using System;
using System.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x020004AB RID: 1195
	internal class TlsStream : Stream
	{
		// Token: 0x06002011 RID: 8209 RVA: 0x000A7EB4 File Offset: 0x000A6EB4
		internal TlsStream(TlsProtocol handler)
		{
			this.handler = handler;
		}

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06002012 RID: 8210 RVA: 0x000A7ED0 File Offset: 0x000A6ED0
		public override bool CanRead
		{
			get
			{
				return !this.handler.IsClosed;
			}
		}

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06002013 RID: 8211 RVA: 0x000A7EEC File Offset: 0x000A6EEC
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06002014 RID: 8212 RVA: 0x000A7EFC File Offset: 0x000A6EFC
		public override bool CanWrite
		{
			get
			{
				return !this.handler.IsClosed;
			}
		}

		// Token: 0x06002015 RID: 8213 RVA: 0x000A7F18 File Offset: 0x000A6F18
		public override void Close()
		{
			this.handler.Close();
			base.Close();
		}

		// Token: 0x06002016 RID: 8214 RVA: 0x000A7F38 File Offset: 0x000A6F38
		public override void Flush()
		{
			this.handler.Flush();
		}

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06002017 RID: 8215 RVA: 0x000A7F50 File Offset: 0x000A6F50
		public override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06002018 RID: 8216 RVA: 0x000A7F64 File Offset: 0x000A6F64
		// (set) Token: 0x06002019 RID: 8217 RVA: 0x000A7F78 File Offset: 0x000A6F78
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

		// Token: 0x0600201A RID: 8218 RVA: 0x000A7F8C File Offset: 0x000A6F8C
		public override int Read(byte[] buf, int off, int len)
		{
			return this.handler.ReadApplicationData(buf, off, len);
		}

		// Token: 0x0600201B RID: 8219 RVA: 0x000A7FA8 File Offset: 0x000A6FA8
		public override int ReadByte()
		{
			byte[] array = new byte[1];
			if (this.Read(array, 0, 1) <= 0)
			{
				return -1;
			}
			return (int)array[0];
		}

		// Token: 0x0600201C RID: 8220 RVA: 0x000A7FD0 File Offset: 0x000A6FD0
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600201D RID: 8221 RVA: 0x000A7FE4 File Offset: 0x000A6FE4
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600201E RID: 8222 RVA: 0x000A7FF8 File Offset: 0x000A6FF8
		public override void Write(byte[] buf, int off, int len)
		{
			this.handler.WriteData(buf, off, len);
		}

		// Token: 0x0600201F RID: 8223 RVA: 0x000A8014 File Offset: 0x000A7014
		public override void WriteByte(byte b)
		{
			this.handler.WriteData(new byte[] { b }, 0, 1);
		}

		// Token: 0x0400147B RID: 5243
		private readonly TlsProtocol handler;
	}
}
