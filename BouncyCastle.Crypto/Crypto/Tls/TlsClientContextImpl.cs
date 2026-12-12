using System;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000486 RID: 1158
	internal class TlsClientContextImpl : AbstractTlsContext, TlsClientContext, TlsContext
	{
		// Token: 0x06001E8F RID: 7823 RVA: 0x000A0640 File Offset: 0x0009F640
		internal TlsClientContextImpl(SecureRandom secureRandom, SecurityParameters securityParameters)
			: base(secureRandom, securityParameters)
		{
		}

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x06001E90 RID: 7824 RVA: 0x000A0658 File Offset: 0x0009F658
		public override bool IsServer
		{
			get
			{
				return false;
			}
		}
	}
}
