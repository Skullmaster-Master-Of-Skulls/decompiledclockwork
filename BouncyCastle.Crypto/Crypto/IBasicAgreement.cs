using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x020002B3 RID: 691
	public interface IBasicAgreement
	{
		// Token: 0x060010F5 RID: 4341
		void Init(ICipherParameters parameters);

		// Token: 0x060010F6 RID: 4342
		int GetFieldSize();

		// Token: 0x060010F7 RID: 4343
		BigInteger CalculateAgreement(ICipherParameters pubKey);
	}
}
