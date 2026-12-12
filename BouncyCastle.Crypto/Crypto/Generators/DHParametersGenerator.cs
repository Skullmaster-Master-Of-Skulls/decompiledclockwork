using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Generators
{
	// Token: 0x02000343 RID: 835
	public class DHParametersGenerator
	{
		// Token: 0x06001628 RID: 5672 RVA: 0x0007EBA4 File Offset: 0x0007DBA4
		public virtual void Init(int size, int certainty, SecureRandom random)
		{
			this.size = size;
			this.certainty = certainty;
			this.random = random;
		}

		// Token: 0x06001629 RID: 5673 RVA: 0x0007EBC8 File Offset: 0x0007DBC8
		public virtual DHParameters GenerateParameters()
		{
			BigInteger[] array = DHParametersHelper.GenerateSafePrimes(this.size, this.certainty, this.random);
			BigInteger bigInteger = array[0];
			BigInteger bigInteger2 = array[1];
			BigInteger bigInteger3 = DHParametersHelper.SelectGenerator(bigInteger, bigInteger2, this.random);
			return new DHParameters(bigInteger, bigInteger3, bigInteger2, BigInteger.Two, null);
		}

		// Token: 0x04000E23 RID: 3619
		private int size;

		// Token: 0x04000E24 RID: 3620
		private int certainty;

		// Token: 0x04000E25 RID: 3621
		private SecureRandom random;
	}
}
