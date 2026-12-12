using System;

namespace Org.BouncyCastle.Math.EC.Multiplier
{
	// Token: 0x0200053B RID: 1339
	public class FixedPointPreCompInfo : PreCompInfo
	{
		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x06002873 RID: 10355 RVA: 0x000CD2CC File Offset: 0x000CC2CC
		// (set) Token: 0x06002874 RID: 10356 RVA: 0x000CD2E0 File Offset: 0x000CC2E0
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

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x06002875 RID: 10357 RVA: 0x000CD2F4 File Offset: 0x000CC2F4
		// (set) Token: 0x06002876 RID: 10358 RVA: 0x000CD308 File Offset: 0x000CC308
		public virtual int Width
		{
			get
			{
				return this.m_width;
			}
			set
			{
				this.m_width = value;
			}
		}

		// Token: 0x04001590 RID: 5520
		protected ECPoint[] m_preComp = null;

		// Token: 0x04001591 RID: 5521
		protected int m_width = -1;
	}
}
