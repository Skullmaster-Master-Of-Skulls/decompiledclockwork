using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Generators
{
	// Token: 0x02000349 RID: 841
	public class ElGamalParametersGenerator
	{
		// Token: 0x0600164E RID: 5710 RVA: 0x0007FA54 File Offset: 0x0007EA54
		public void Init(int size, int certainty, SecureRandom random)
		{
			this.size = size;
			this.certainty = certainty;
			this.random = random;
		}

		// Token: 0x0600164F RID: 5711 RVA: 0x0007FA78 File Offset: 0x0007EA78
		public ElGamalParameters GenerateParameters()
		{
			BigInteger[] array = DHParametersHelper.GenerateSafePrimes(this.size, this.certainty, this.random);
			BigInteger bigInteger = array[0];
			BigInteger bigInteger2 = array[1];
			BigInteger bigInteger3 = DHParametersHelper.SelectGenerator(bigInteger, bigInteger2, this.random);
			return new ElGamalParameters(bigInteger, bigInteger3);
		}

		// Token: 0x04000E38 RID: 3640
		private int size;

		// Token: 0x04000E39 RID: 3641
		private int certainty;

		// Token: 0x04000E3A RID: 3642
		private SecureRandom random;
	}
}
