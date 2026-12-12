using System;
using System.Collections;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003C6 RID: 966
	public class NaccacheSternPrivateKeyParameters : NaccacheSternKeyParameters
	{
		// Token: 0x060019F0 RID: 6640 RVA: 0x0008EE64 File Offset: 0x0008DE64
		[Obsolete]
		public NaccacheSternPrivateKeyParameters(BigInteger g, BigInteger n, int lowerSigmaBound, ArrayList smallPrimes, BigInteger phiN)
			: base(true, g, n, lowerSigmaBound)
		{
			this.smallPrimes = smallPrimes;
			this.phiN = phiN;
		}

		// Token: 0x060019F1 RID: 6641 RVA: 0x0008EE8C File Offset: 0x0008DE8C
		public NaccacheSternPrivateKeyParameters(BigInteger g, BigInteger n, int lowerSigmaBound, IList smallPrimes, BigInteger phiN)
			: base(true, g, n, lowerSigmaBound)
		{
			this.smallPrimes = smallPrimes;
			this.phiN = phiN;
		}

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x060019F2 RID: 6642 RVA: 0x0008EEB4 File Offset: 0x0008DEB4
		public BigInteger PhiN
		{
			get
			{
				return this.phiN;
			}
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x060019F3 RID: 6643 RVA: 0x0008EEC8 File Offset: 0x0008DEC8
		[Obsolete("Use 'SmallPrimesList' instead")]
		public ArrayList SmallPrimes
		{
			get
			{
				return new ArrayList(this.smallPrimes);
			}
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x060019F4 RID: 6644 RVA: 0x0008EEE0 File Offset: 0x0008DEE0
		public IList SmallPrimesList
		{
			get
			{
				return this.smallPrimes;
			}
		}

		// Token: 0x04000FC6 RID: 4038
		private readonly BigInteger phiN;

		// Token: 0x04000FC7 RID: 4039
		private readonly IList smallPrimes;
	}
}
