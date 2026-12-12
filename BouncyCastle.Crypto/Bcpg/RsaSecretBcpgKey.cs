using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x0200023C RID: 572
	public class RsaSecretBcpgKey : BcpgObject, IBcpgKey
	{
		// Token: 0x06000E07 RID: 3591 RVA: 0x00036E34 File Offset: 0x00035E34
		public RsaSecretBcpgKey(BcpgInputStream bcpgIn)
		{
			this.d = new MPInteger(bcpgIn);
			this.p = new MPInteger(bcpgIn);
			this.q = new MPInteger(bcpgIn);
			this.u = new MPInteger(bcpgIn);
			this.expP = this.d.Value.Remainder(this.p.Value.Subtract(BigInteger.One));
			this.expQ = this.d.Value.Remainder(this.q.Value.Subtract(BigInteger.One));
			this.crt = this.q.Value.ModInverse(this.p.Value);
		}

		// Token: 0x06000E08 RID: 3592 RVA: 0x00036EF0 File Offset: 0x00035EF0
		public RsaSecretBcpgKey(BigInteger d, BigInteger p, BigInteger q)
		{
			int num = p.CompareTo(q);
			if (num >= 0)
			{
				if (num == 0)
				{
					throw new ArgumentException("p and q cannot be equal");
				}
				BigInteger bigInteger = p;
				p = q;
				q = bigInteger;
			}
			this.d = new MPInteger(d);
			this.p = new MPInteger(p);
			this.q = new MPInteger(q);
			this.u = new MPInteger(p.ModInverse(q));
			this.expP = d.Remainder(p.Subtract(BigInteger.One));
			this.expQ = d.Remainder(q.Subtract(BigInteger.One));
			this.crt = q.ModInverse(p);
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000E09 RID: 3593 RVA: 0x00036F98 File Offset: 0x00035F98
		public BigInteger Modulus
		{
			get
			{
				return this.p.Value.Multiply(this.q.Value);
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000E0A RID: 3594 RVA: 0x00036FC0 File Offset: 0x00035FC0
		public BigInteger PrivateExponent
		{
			get
			{
				return this.d.Value;
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000E0B RID: 3595 RVA: 0x00036FD8 File Offset: 0x00035FD8
		public BigInteger PrimeP
		{
			get
			{
				return this.p.Value;
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000E0C RID: 3596 RVA: 0x00036FF0 File Offset: 0x00035FF0
		public BigInteger PrimeQ
		{
			get
			{
				return this.q.Value;
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000E0D RID: 3597 RVA: 0x00037008 File Offset: 0x00036008
		public BigInteger PrimeExponentP
		{
			get
			{
				return this.expP;
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000E0E RID: 3598 RVA: 0x0003701C File Offset: 0x0003601C
		public BigInteger PrimeExponentQ
		{
			get
			{
				return this.expQ;
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000E0F RID: 3599 RVA: 0x00037030 File Offset: 0x00036030
		public BigInteger CrtCoefficient
		{
			get
			{
				return this.crt;
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000E10 RID: 3600 RVA: 0x00037044 File Offset: 0x00036044
		public string Format
		{
			get
			{
				return "PGP";
			}
		}

		// Token: 0x06000E11 RID: 3601 RVA: 0x00037058 File Offset: 0x00036058
		public override byte[] GetEncoded()
		{
			byte[] array;
			try
			{
				array = base.GetEncoded();
			}
			catch (Exception)
			{
				array = null;
			}
			return array;
		}

		// Token: 0x06000E12 RID: 3602 RVA: 0x00037090 File Offset: 0x00036090
		public override void Encode(BcpgOutputStream bcpgOut)
		{
			bcpgOut.WriteObjects(new BcpgObject[] { this.d, this.p, this.q, this.u });
		}

		// Token: 0x0400089A RID: 2202
		private readonly MPInteger d;

		// Token: 0x0400089B RID: 2203
		private readonly MPInteger p;

		// Token: 0x0400089C RID: 2204
		private readonly MPInteger q;

		// Token: 0x0400089D RID: 2205
		private readonly MPInteger u;

		// Token: 0x0400089E RID: 2206
		private readonly BigInteger expP;

		// Token: 0x0400089F RID: 2207
		private readonly BigInteger expQ;

		// Token: 0x040008A0 RID: 2208
		private readonly BigInteger crt;
	}
}
