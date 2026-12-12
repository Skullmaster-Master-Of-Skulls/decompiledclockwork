using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000407 RID: 1031
	public abstract class AbstractTlsCredentials : TlsCredentials
	{
		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06001B8A RID: 7050
		public abstract Certificate Certificate { get; }
	}
}
