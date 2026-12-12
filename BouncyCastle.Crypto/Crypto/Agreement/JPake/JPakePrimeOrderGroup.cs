using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Agreement.JPake
{
	// Token: 0x020002A2 RID: 674
	public class JPakePrimeOrderGroup
	{
		// Token: 0x06001085 RID: 4229 RVA: 0x00043218 File Offset: 0x00042218
		public JPakePrimeOrderGroup(BigInteger p, BigInteger q, BigInteger g)
			: this(p, q, g, false)
		{
		}

		// Token: 0x06001086 RID: 4230 RVA: 0x00043230 File Offset: 0x00042230
		public JPakePrimeOrderGroup(BigInteger p, BigInteger q, BigInteger g, bool skipChecks)
		{
			JPakeUtilities.ValidateNotNull(p, "p");
			JPakeUtilities.ValidateNotNull(q, "q");
			JPakeUtilities.ValidateNotNull(g, "g");
			if (!skipChecks)
			{
				if (!p.Subtract(JPakeUtilities.One).Mod(q).Equals(JPakeUtilities.Zero))
				{
					throw new ArgumentException("p-1 must be evenly divisible by q");
				}
				if (g.CompareTo(BigInteger.Two) == -1 || g.CompareTo(p.Subtract(JPakeUtilities.One)) == 1)
				{
					throw new ArgumentException("g must be in [2, p-1]");
				}
				if (!g.ModPow(q, p).Equals(JPakeUtilities.One))
				{
					throw new ArgumentException("g^q mod p must equal 1");
				}
				if (!p.IsProbablePrime(20))
				{
					throw new ArgumentException("p must be prime");
				}
				if (!q.IsProbablePrime(20))
				{
					throw new ArgumentException("q must be prime");
				}
			}
			this.p = p;
			this.q = q;
			this.g = g;
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06001087 RID: 4231 RVA: 0x00043320 File Offset: 0x00042320
		public virtual BigInteger P
		{
			get
			{
				return this.p;
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06001088 RID: 4232 RVA: 0x00043334 File Offset: 0x00042334
		public virtual BigInteger Q
		{
			get
			{
				return this.q;
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06001089 RID: 4233 RVA: 0x00043348 File Offset: 0x00042348
		public virtual BigInteger G
		{
			get
			{
				return this.g;
			}
		}

		// Token: 0x04000A2C RID: 2604
		private readonly BigInteger p;

		// Token: 0x04000A2D RID: 2605
		private readonly BigInteger q;

		// Token: 0x04000A2E RID: 2606
		private readonly BigInteger g;
	}
}
