using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003C5 RID: 965
	public class NaccacheSternKeyParameters : AsymmetricKeyParameter
	{
		// Token: 0x060019EC RID: 6636 RVA: 0x0008EDFC File Offset: 0x0008DDFC
		public NaccacheSternKeyParameters(bool privateKey, BigInteger g, BigInteger n, int lowerSigmaBound)
			: base(privateKey)
		{
			this.g = g;
			this.n = n;
			this.lowerSigmaBound = lowerSigmaBound;
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x060019ED RID: 6637 RVA: 0x0008EE28 File Offset: 0x0008DE28
		public BigInteger G
		{
			get
			{
				return this.g;
			}
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x060019EE RID: 6638 RVA: 0x0008EE3C File Offset: 0x0008DE3C
		public int LowerSigmaBound
		{
			get
			{
				return this.lowerSigmaBound;
			}
		}

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x060019EF RID: 6639 RVA: 0x0008EE50 File Offset: 0x0008DE50
		public BigInteger Modulus
		{
			get
			{
				return this.n;
			}
		}

		// Token: 0x04000FC3 RID: 4035
		private readonly BigInteger g;

		// Token: 0x04000FC4 RID: 4036
		private readonly BigInteger n;

		// Token: 0x04000FC5 RID: 4037
		private readonly int lowerSigmaBound;
	}
}
