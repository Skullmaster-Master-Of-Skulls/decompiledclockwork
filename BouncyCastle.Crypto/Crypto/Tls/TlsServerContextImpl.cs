using System;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x020004A3 RID: 1187
	internal class TlsServerContextImpl : AbstractTlsContext, TlsServerContext, TlsContext
	{
		// Token: 0x06001FCE RID: 8142 RVA: 0x000A661C File Offset: 0x000A561C
		internal TlsServerContextImpl(SecureRandom secureRandom, SecurityParameters securityParameters)
			: base(secureRandom, securityParameters)
		{
		}

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06001FCF RID: 8143 RVA: 0x000A6634 File Offset: 0x000A5634
		public override bool IsServer
		{
			get
			{
				return true;
			}
		}
	}
}
