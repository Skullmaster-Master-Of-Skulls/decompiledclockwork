using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x0200022A RID: 554
	public class ECDsaPublicBcpgKey : ECPublicBcpgKey
	{
		// Token: 0x06000DB8 RID: 3512 RVA: 0x00035F80 File Offset: 0x00034F80
		protected internal ECDsaPublicBcpgKey(BcpgInputStream bcpgIn)
			: base(bcpgIn)
		{
		}

		// Token: 0x06000DB9 RID: 3513 RVA: 0x00035F94 File Offset: 0x00034F94
		public ECDsaPublicBcpgKey(DerObjectIdentifier oid, ECPoint point)
			: base(oid, point)
		{
		}

		// Token: 0x06000DBA RID: 3514 RVA: 0x00035FAC File Offset: 0x00034FAC
		public ECDsaPublicBcpgKey(DerObjectIdentifier oid, BigInteger encodedPoint)
			: base(oid, encodedPoint)
		{
		}
	}
}
