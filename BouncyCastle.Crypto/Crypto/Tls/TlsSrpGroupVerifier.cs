using System;
using Org.BouncyCastle.Crypto.Parameters;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200043E RID: 1086
	public interface TlsSrpGroupVerifier
	{
		// Token: 0x06001D14 RID: 7444
		bool Accept(Srp6GroupParameters group);
	}
}
