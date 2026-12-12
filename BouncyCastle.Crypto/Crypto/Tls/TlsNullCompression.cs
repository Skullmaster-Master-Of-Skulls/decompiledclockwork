using System;
using System.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200049B RID: 1179
	public class TlsNullCompression : TlsCompression
	{
		// Token: 0x06001FA4 RID: 8100 RVA: 0x000A5A28 File Offset: 0x000A4A28
		public virtual Stream Compress(Stream output)
		{
			return output;
		}

		// Token: 0x06001FA5 RID: 8101 RVA: 0x000A5A38 File Offset: 0x000A4A38
		public virtual Stream Decompress(Stream output)
		{
			return output;
		}
	}
}
