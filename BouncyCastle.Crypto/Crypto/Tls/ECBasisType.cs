using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000454 RID: 1108
	public abstract class ECBasisType
	{
		// Token: 0x06001DAA RID: 7594 RVA: 0x0009D660 File Offset: 0x0009C660
		public static bool IsValid(byte ecBasisType)
		{
			return ecBasisType >= 1 && ecBasisType <= 2;
		}

		// Token: 0x040012C7 RID: 4807
		public const byte ec_basis_trinomial = 1;

		// Token: 0x040012C8 RID: 4808
		public const byte ec_basis_pentanomial = 2;
	}
}
