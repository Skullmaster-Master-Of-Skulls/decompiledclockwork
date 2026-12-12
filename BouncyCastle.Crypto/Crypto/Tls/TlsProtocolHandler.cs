using System;
using System.IO;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200049C RID: 1180
	[Obsolete("Use 'TlsClientProtocol' instead")]
	public class TlsProtocolHandler : TlsClientProtocol
	{
		// Token: 0x06001FA7 RID: 8103 RVA: 0x000A5A5C File Offset: 0x000A4A5C
		public TlsProtocolHandler(Stream stream, SecureRandom secureRandom)
			: base(stream, stream, secureRandom)
		{
		}

		// Token: 0x06001FA8 RID: 8104 RVA: 0x000A5A74 File Offset: 0x000A4A74
		public TlsProtocolHandler(Stream input, Stream output, SecureRandom secureRandom)
			: base(input, output, secureRandom)
		{
		}
	}
}
