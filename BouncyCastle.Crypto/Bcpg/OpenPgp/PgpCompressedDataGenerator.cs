using System;
using System.IO;
using Org.BouncyCastle.Apache.Bzip2;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Zlib;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x02000587 RID: 1415
	public class PgpCompressedDataGenerator : IStreamGenerator
	{
		// Token: 0x06002C26 RID: 11302 RVA: 0x000E7DD0 File Offset: 0x000E6DD0
		public PgpCompressedDataGenerator(CompressionAlgorithmTag algorithm)
			: this(algorithm, -1)
		{
		}

		// Token: 0x06002C27 RID: 11303 RVA: 0x000E7DE8 File Offset: 0x000E6DE8
		public PgpCompressedDataGenerator(CompressionAlgorithmTag algorithm, int compression)
		{
			switch (algorithm)
			{
			case CompressionAlgorithmTag.Uncompressed:
			case CompressionAlgorithmTag.Zip:
			case CompressionAlgorithmTag.ZLib:
			case CompressionAlgorithmTag.BZip2:
				if (compression != -1 && (compression < 0 || compression > 9))
				{
					throw new ArgumentException("unknown compression level: " + compression);
				}
				this.algorithm = algorithm;
				this.compression = compression;
				return;
			default:
				throw new ArgumentException("unknown compression algorithm", "algorithm");
			}
		}

		// Token: 0x06002C28 RID: 11304 RVA: 0x000E7E54 File Offset: 0x000E6E54
		public Stream Open(Stream outStr)
		{
			if (this.dOut != null)
			{
				throw new InvalidOperationException("generator already in open state");
			}
			if (outStr == null)
			{
				throw new ArgumentNullException("outStr");
			}
			this.pkOut = new BcpgOutputStream(outStr, PacketTag.CompressedData);
			this.doOpen();
			return new WrappedGeneratorStream(this, this.dOut);
		}

		// Token: 0x06002C29 RID: 11305 RVA: 0x000E7EA4 File Offset: 0x000E6EA4
		public Stream Open(Stream outStr, byte[] buffer)
		{
			if (this.dOut != null)
			{
				throw new InvalidOperationException("generator already in open state");
			}
			if (outStr == null)
			{
				throw new ArgumentNullException("outStr");
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			this.pkOut = new BcpgOutputStream(outStr, PacketTag.CompressedData, buffer);
			this.doOpen();
			return new WrappedGeneratorStream(this, this.dOut);
		}

		// Token: 0x06002C2A RID: 11306 RVA: 0x000E7F00 File Offset: 0x000E6F00
		private void doOpen()
		{
			this.pkOut.WriteByte((byte)this.algorithm);
			switch (this.algorithm)
			{
			case CompressionAlgorithmTag.Uncompressed:
				this.dOut = this.pkOut;
				return;
			case CompressionAlgorithmTag.Zip:
				this.dOut = new PgpCompressedDataGenerator.SafeZOutputStream(this.pkOut, this.compression, true);
				return;
			case CompressionAlgorithmTag.ZLib:
				this.dOut = new PgpCompressedDataGenerator.SafeZOutputStream(this.pkOut, this.compression, false);
				return;
			case CompressionAlgorithmTag.BZip2:
				this.dOut = new PgpCompressedDataGenerator.SafeCBZip2OutputStream(this.pkOut);
				return;
			default:
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06002C2B RID: 11307 RVA: 0x000E7F94 File Offset: 0x000E6F94
		public void Close()
		{
			if (this.dOut != null)
			{
				if (this.dOut != this.pkOut)
				{
					Platform.Dispose(this.dOut);
				}
				this.dOut = null;
				this.pkOut.Finish();
				this.pkOut.Flush();
				this.pkOut = null;
			}
		}

		// Token: 0x04001623 RID: 5667
		private readonly CompressionAlgorithmTag algorithm;

		// Token: 0x04001624 RID: 5668
		private readonly int compression;

		// Token: 0x04001625 RID: 5669
		private Stream dOut;

		// Token: 0x04001626 RID: 5670
		private BcpgOutputStream pkOut;

		// Token: 0x0200058A RID: 1418
		private class SafeCBZip2OutputStream : CBZip2OutputStream
		{
			// Token: 0x06002C58 RID: 11352 RVA: 0x000EA384 File Offset: 0x000E9384
			public SafeCBZip2OutputStream(Stream output)
				: base(output)
			{
			}

			// Token: 0x06002C59 RID: 11353 RVA: 0x000EA398 File Offset: 0x000E9398
			public override void Close()
			{
				base.Finish();
			}
		}

		// Token: 0x0200058B RID: 1419
		private class SafeZOutputStream : ZOutputStream
		{
			// Token: 0x06002C5A RID: 11354 RVA: 0x000EA3AC File Offset: 0x000E93AC
			public SafeZOutputStream(Stream output, int level, bool nowrap)
				: base(output, level, nowrap)
			{
			}

			// Token: 0x06002C5B RID: 11355 RVA: 0x000EA3C4 File Offset: 0x000E93C4
			public override void Close()
			{
				this.Finish();
				this.End();
			}
		}
	}
}
