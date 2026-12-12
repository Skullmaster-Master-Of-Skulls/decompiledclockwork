using System;
using System.IO;
using Org.BouncyCastle.Utilities.Zlib;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200048B RID: 1163
	public class TlsDeflateCompression : TlsCompression
	{
		// Token: 0x06001EE1 RID: 7905 RVA: 0x000A2AEC File Offset: 0x000A1AEC
		public TlsDeflateCompression()
			: this(-1)
		{
		}

		// Token: 0x06001EE2 RID: 7906 RVA: 0x000A2B00 File Offset: 0x000A1B00
		public TlsDeflateCompression(int level)
		{
			this.zIn = new ZStream();
			this.zIn.inflateInit();
			this.zOut = new ZStream();
			this.zOut.deflateInit(level);
		}

		// Token: 0x06001EE3 RID: 7907 RVA: 0x000A2B44 File Offset: 0x000A1B44
		public virtual Stream Compress(Stream output)
		{
			return new TlsDeflateCompression.DeflateOutputStream(output, this.zOut, true);
		}

		// Token: 0x06001EE4 RID: 7908 RVA: 0x000A2B60 File Offset: 0x000A1B60
		public virtual Stream Decompress(Stream output)
		{
			return new TlsDeflateCompression.DeflateOutputStream(output, this.zIn, false);
		}

		// Token: 0x0400141B RID: 5147
		public const int LEVEL_NONE = 0;

		// Token: 0x0400141C RID: 5148
		public const int LEVEL_FASTEST = 1;

		// Token: 0x0400141D RID: 5149
		public const int LEVEL_SMALLEST = 9;

		// Token: 0x0400141E RID: 5150
		public const int LEVEL_DEFAULT = -1;

		// Token: 0x0400141F RID: 5151
		protected readonly ZStream zIn;

		// Token: 0x04001420 RID: 5152
		protected readonly ZStream zOut;

		// Token: 0x0200048D RID: 1165
		protected class DeflateOutputStream : ZOutputStream
		{
			// Token: 0x06001EFD RID: 7933 RVA: 0x000A3084 File Offset: 0x000A2084
			public DeflateOutputStream(Stream output, ZStream z, bool compress)
				: base(output, z)
			{
				this.compress = compress;
				this.FlushMode = 2;
			}

			// Token: 0x06001EFE RID: 7934 RVA: 0x000A30A8 File Offset: 0x000A20A8
			public override void Flush()
			{
			}
		}
	}
}
