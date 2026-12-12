using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003D3 RID: 979
	public sealed class Srp6GroupParameters
	{
		// Token: 0x06001A36 RID: 6710 RVA: 0x0008F9F8 File Offset: 0x0008E9F8
		public Srp6GroupParameters(BigInteger N, BigInteger g)
		{
			this.n = N;
			this.g = g;
		}

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06001A37 RID: 6711 RVA: 0x0008FA1C File Offset: 0x0008EA1C
		public BigInteger G
		{
			get
			{
				return this.g;
			}
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06001A38 RID: 6712 RVA: 0x0008FA30 File Offset: 0x0008EA30
		public BigInteger N
		{
			get
			{
				return this.n;
			}
		}

		// Token: 0x04000FE8 RID: 4072
		private readonly BigInteger n;

		// Token: 0x04000FE9 RID: 4073
		private readonly BigInteger g;
	}
}
