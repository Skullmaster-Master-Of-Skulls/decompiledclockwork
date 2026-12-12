using System;
using System.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200048A RID: 1162
	public interface TlsCompression
	{
		// Token: 0x06001EDF RID: 7903
		Stream Compress(Stream output);

		// Token: 0x06001EE0 RID: 7904
		Stream Decompress(Stream output);
	}
}
