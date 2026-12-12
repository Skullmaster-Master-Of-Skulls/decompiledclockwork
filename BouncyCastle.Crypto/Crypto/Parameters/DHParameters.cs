using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003A2 RID: 930
	public class DHParameters : ICipherParameters
	{
		// Token: 0x0600191F RID: 6431 RVA: 0x0008CF78 File Offset: 0x0008BF78
		private static int GetDefaultMParam(int lParam)
		{
			if (lParam == 0)
			{
				return 160;
			}
			return Math.Min(lParam, 160);
		}

		// Token: 0x06001920 RID: 6432 RVA: 0x0008CF9C File Offset: 0x0008BF9C
		public DHParameters(BigInteger p, BigInteger g)
			: this(p, g, null, 0)
		{
		}

		// Token: 0x06001921 RID: 6433 RVA: 0x0008CFB4 File Offset: 0x0008BFB4
		public DHParameters(BigInteger p, BigInteger g, BigInteger q)
			: this(p, g, q, 0)
		{
		}

		// Token: 0x06001922 RID: 6434 RVA: 0x0008CFCC File Offset: 0x0008BFCC
		public DHParameters(BigInteger p, BigInteger g, BigInteger q, int l)
			: this(p, g, q, DHParameters.GetDefaultMParam(l), l, null, null)
		{
		}

		// Token: 0x06001923 RID: 6435 RVA: 0x0008CFF0 File Offset: 0x0008BFF0
		public DHParameters(BigInteger p, BigInteger g, BigInteger q, int m, int l)
			: this(p, g, q, m, l, null, null)
		{
		}

		// Token: 0x06001924 RID: 6436 RVA: 0x0008D00C File Offset: 0x0008C00C
		public DHParameters(BigInteger p, BigInteger g, BigInteger q, BigInteger j, DHValidationParameters validation)
			: this(p, g, q, 160, 0, j, validation)
		{
		}

		// Token: 0x06001925 RID: 6437 RVA: 0x0008D02C File Offset: 0x0008C02C
		public DHParameters(BigInteger p, BigInteger g, BigInteger q, int m, int l, BigInteger j, DHValidationParameters validation)
		{
			if (p == null)
			{
				throw new ArgumentNullException("p");
			}
			if (g == null)
			{
				throw new ArgumentNullException("g");
			}
			if (!p.TestBit(0))
			{
				throw new ArgumentException("field must be an odd prime", "p");
			}
			if (g.CompareTo(BigInteger.Two) < 0 || g.CompareTo(p.Subtract(BigInteger.Two)) > 0)
			{
				throw new ArgumentException("generator must in the range [2, p - 2]", "g");
			}
			if (q != null && q.BitLength >= p.BitLength)
			{
				throw new ArgumentException("q too big to be a factor of (p-1)", "q");
			}
			if (m >= p.BitLength)
			{
				throw new ArgumentException("m value must be < bitlength of p", "m");
			}
			if (l != 0)
			{
				if (l >= p.BitLength)
				{
					throw new ArgumentException("when l value specified, it must be less than bitlength(p)", "l");
				}
				if (l < m)
				{
					throw new ArgumentException("when l value specified, it may not be less than m value", "l");
				}
			}
			if (j != null && j.CompareTo(BigInteger.Two) < 0)
			{
				throw new ArgumentException("subgroup factor must be >= 2", "j");
			}
			this.p = p;
			this.g = g;
			this.q = q;
			this.m = m;
			this.l = l;
			this.j = j;
			this.validation = validation;
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06001926 RID: 6438 RVA: 0x0008D170 File Offset: 0x0008C170
		public BigInteger P
		{
			get
			{
				return this.p;
			}
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06001927 RID: 6439 RVA: 0x0008D184 File Offset: 0x0008C184
		public BigInteger G
		{
			get
			{
				return this.g;
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06001928 RID: 6440 RVA: 0x0008D198 File Offset: 0x0008C198
		public BigInteger Q
		{
			get
			{
				return this.q;
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06001929 RID: 6441 RVA: 0x0008D1AC File Offset: 0x0008C1AC
		public BigInteger J
		{
			get
			{
				return this.j;
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x0600192A RID: 6442 RVA: 0x0008D1C0 File Offset: 0x0008C1C0
		public int M
		{
			get
			{
				return this.m;
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x0600192B RID: 6443 RVA: 0x0008D1D4 File Offset: 0x0008C1D4
		public int L
		{
			get
			{
				return this.l;
			}
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x0600192C RID: 6444 RVA: 0x0008D1E8 File Offset: 0x0008C1E8
		public DHValidationParameters ValidationParameters
		{
			get
			{
				return this.validation;
			}
		}

		// Token: 0x0600192D RID: 6445 RVA: 0x0008D1FC File Offset: 0x0008C1FC
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DHParameters dhparameters = obj as DHParameters;
			return dhparameters != null && this.Equals(dhparameters);
		}

		// Token: 0x0600192E RID: 6446 RVA: 0x0008D224 File Offset: 0x0008C224
		protected bool Equals(DHParameters other)
		{
			return this.p.Equals(other.p) && this.g.Equals(other.g) && object.Equals(this.q, other.q);
		}

		// Token: 0x0600192F RID: 6447 RVA: 0x0008D26C File Offset: 0x0008C26C
		public override int GetHashCode()
		{
			int num = this.p.GetHashCode() ^ this.g.GetHashCode();
			if (this.q != null)
			{
				num ^= this.q.GetHashCode();
			}
			return num;
		}

		// Token: 0x04000F74 RID: 3956
		private const int DefaultMinimumLength = 160;

		// Token: 0x04000F75 RID: 3957
		private readonly BigInteger p;

		// Token: 0x04000F76 RID: 3958
		private readonly BigInteger g;

		// Token: 0x04000F77 RID: 3959
		private readonly BigInteger q;

		// Token: 0x04000F78 RID: 3960
		private readonly BigInteger j;

		// Token: 0x04000F79 RID: 3961
		private readonly int m;

		// Token: 0x04000F7A RID: 3962
		private readonly int l;

		// Token: 0x04000F7B RID: 3963
		private readonly DHValidationParameters validation;
	}
}
