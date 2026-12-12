using System;
using System.IO;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x0200027F RID: 639
	public class CmsTypedStream
	{
		// Token: 0x06000F9C RID: 3996 RVA: 0x0003EE78 File Offset: 0x0003DE78
		public CmsTypedStream(Stream inStream)
			: this(PkcsObjectIdentifiers.Data.Id, inStream, 32768)
		{
		}

		// Token: 0x06000F9D RID: 3997 RVA: 0x0003EE9C File Offset: 0x0003DE9C
		public CmsTypedStream(string oid, Stream inStream)
			: this(oid, inStream, 32768)
		{
		}

		// Token: 0x06000F9E RID: 3998 RVA: 0x0003EEB8 File Offset: 0x0003DEB8
		public CmsTypedStream(string oid, Stream inStream, int bufSize)
		{
			this._oid = oid;
			this._in = new CmsTypedStream.FullReaderStream(new BufferedStream(inStream, bufSize));
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000F9F RID: 3999 RVA: 0x0003EEE4 File Offset: 0x0003DEE4
		public string ContentType
		{
			get
			{
				return this._oid;
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000FA0 RID: 4000 RVA: 0x0003EEF8 File Offset: 0x0003DEF8
		public Stream ContentStream
		{
			get
			{
				return this._in;
			}
		}

		// Token: 0x06000FA1 RID: 4001 RVA: 0x0003EF0C File Offset: 0x0003DF0C
		public void Drain()
		{
			Streams.Drain(this._in);
			Platform.Dispose(this._in);
		}

		// Token: 0x040009BF RID: 2495
		private const int BufferSize = 32768;

		// Token: 0x040009C0 RID: 2496
		private readonly string _oid;

		// Token: 0x040009C1 RID: 2497
		private readonly Stream _in;

		// Token: 0x02000280 RID: 640
		private class FullReaderStream : FilterStream
		{
			// Token: 0x06000FA2 RID: 4002 RVA: 0x0003EF30 File Offset: 0x0003DF30
			internal FullReaderStream(Stream input)
				: base(input)
			{
			}

			// Token: 0x06000FA3 RID: 4003 RVA: 0x0003EF44 File Offset: 0x0003DF44
			public override int Read(byte[] buf, int off, int len)
			{
				return Streams.ReadFully(this.s, buf, off, len);
			}
		}
	}
}
