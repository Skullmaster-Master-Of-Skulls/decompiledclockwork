using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Generators
{
	// Token: 0x02000431 RID: 1073
	public class DHParametersGenerator
	{
		// Token: 0x06002489 RID: 9353 RVA: 0x000DE8E6 File Offset: 0x000DD8E6
		public virtual void Init(int size, int certainty, SecureRandom random)
		{
			this.size = size;
			this.certainty = certainty;
			this.random = random;
		}

		/// which Generates the p and g values from the given parameters,
		/// returning the DHParameters object.
		/// <p>
		/// Note: can take a while...</p>
		// Token: 0x0600248A RID: 9354 RVA: 0x000DE900 File Offset: 0x000DD900
		public virtual DHParameters GenerateParameters()
		{
			BigInteger[] array = DHParametersHelper.GenerateSafePrimes(this.size, this.certainty, this.random);
			BigInteger bigInteger = array[0];
			BigInteger bigInteger2 = array[1];
			BigInteger bigInteger3 = DHParametersHelper.SelectGenerator(bigInteger, bigInteger2, this.random);
			return new DHParameters(bigInteger, bigInteger3, bigInteger2, BigInteger.Two, null);
		}

		// Token: 0x04001986 RID: 6534
		private int size;

		// Token: 0x04001987 RID: 6535
		private int certainty;

		// Token: 0x04001988 RID: 6536
		private SecureRandom random;
	}
}
