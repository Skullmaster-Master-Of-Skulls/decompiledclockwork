using System;
using Org.BouncyCastle.Asn1.X509;

namespace Org.BouncyCastle.Asn1.Pkcs
{
	// Token: 0x020000E8 RID: 232
	public class KeyDerivationFunc : AlgorithmIdentifier
	{
		// Token: 0x06000606 RID: 1542 RVA: 0x00017DD0 File Offset: 0x00016DD0
		internal KeyDerivationFunc(Asn1Sequence seq)
			: base(seq)
		{
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x00017DE4 File Offset: 0x00016DE4
		public KeyDerivationFunc(DerObjectIdentifier id, Asn1Encodable parameters)
			: base(id, parameters)
		{
		}
	}
}
