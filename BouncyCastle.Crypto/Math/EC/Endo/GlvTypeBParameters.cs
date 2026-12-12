using System;

namespace Org.BouncyCastle.Math.EC.Endo
{
	// Token: 0x02000535 RID: 1333
	public class GlvTypeBParameters
	{
		// Token: 0x06002862 RID: 10338 RVA: 0x000CD030 File Offset: 0x000CC030
		public GlvTypeBParameters(BigInteger beta, BigInteger lambda, BigInteger[] v1, BigInteger[] v2, BigInteger g1, BigInteger g2, int bits)
		{
			this.m_beta = beta;
			this.m_lambda = lambda;
			this.m_v1 = v1;
			this.m_v2 = v2;
			this.m_g1 = g1;
			this.m_g2 = g2;
			this.m_bits = bits;
		}

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x06002863 RID: 10339 RVA: 0x000CD078 File Offset: 0x000CC078
		public virtual BigInteger Beta
		{
			get
			{
				return this.m_beta;
			}
		}

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x06002864 RID: 10340 RVA: 0x000CD08C File Offset: 0x000CC08C
		public virtual BigInteger Lambda
		{
			get
			{
				return this.m_lambda;
			}
		}

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x06002865 RID: 10341 RVA: 0x000CD0A0 File Offset: 0x000CC0A0
		public virtual BigInteger[] V1
		{
			get
			{
				return this.m_v1;
			}
		}

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x06002866 RID: 10342 RVA: 0x000CD0B4 File Offset: 0x000CC0B4
		public virtual BigInteger[] V2
		{
			get
			{
				return this.m_v2;
			}
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x06002867 RID: 10343 RVA: 0x000CD0C8 File Offset: 0x000CC0C8
		public virtual BigInteger G1
		{
			get
			{
				return this.m_g1;
			}
		}

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x06002868 RID: 10344 RVA: 0x000CD0DC File Offset: 0x000CC0DC
		public virtual BigInteger G2
		{
			get
			{
				return this.m_g2;
			}
		}

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x06002869 RID: 10345 RVA: 0x000CD0F0 File Offset: 0x000CC0F0
		public virtual int Bits
		{
			get
			{
				return this.m_bits;
			}
		}

		// Token: 0x04001589 RID: 5513
		protected readonly BigInteger m_beta;

		// Token: 0x0400158A RID: 5514
		protected readonly BigInteger m_lambda;

		// Token: 0x0400158B RID: 5515
		protected readonly BigInteger[] m_v1;

		// Token: 0x0400158C RID: 5516
		protected readonly BigInteger[] m_v2;

		// Token: 0x0400158D RID: 5517
		protected readonly BigInteger m_g1;

		// Token: 0x0400158E RID: 5518
		protected readonly BigInteger m_g2;

		// Token: 0x0400158F RID: 5519
		protected readonly int m_bits;
	}
}
