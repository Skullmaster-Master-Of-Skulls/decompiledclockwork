using System;

namespace Org.BouncyCastle.Math.EC.Multiplier
{
	// Token: 0x02000544 RID: 1348
	public class WNafPreCompInfo : PreCompInfo
	{
		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x0600288E RID: 10382 RVA: 0x000CD9FC File Offset: 0x000CC9FC
		// (set) Token: 0x0600288F RID: 10383 RVA: 0x000CDA10 File Offset: 0x000CCA10
		public virtual ECPoint[] PreComp
		{
			get
			{
				return this.m_preComp;
			}
			set
			{
				this.m_preComp = value;
			}
		}

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x06002890 RID: 10384 RVA: 0x000CDA24 File Offset: 0x000CCA24
		// (set) Token: 0x06002891 RID: 10385 RVA: 0x000CDA38 File Offset: 0x000CCA38
		public virtual ECPoint[] PreCompNeg
		{
			get
			{
				return this.m_preCompNeg;
			}
			set
			{
				this.m_preCompNeg = value;
			}
		}

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x06002892 RID: 10386 RVA: 0x000CDA4C File Offset: 0x000CCA4C
		// (set) Token: 0x06002893 RID: 10387 RVA: 0x000CDA60 File Offset: 0x000CCA60
		public virtual ECPoint Twice
		{
			get
			{
				return this.m_twice;
			}
			set
			{
				this.m_twice = value;
			}
		}

		// Token: 0x04001597 RID: 5527
		protected ECPoint[] m_preComp = null;

		// Token: 0x04001598 RID: 5528
		protected ECPoint[] m_preCompNeg = null;

		// Token: 0x04001599 RID: 5529
		protected ECPoint m_twice = null;
	}
}
