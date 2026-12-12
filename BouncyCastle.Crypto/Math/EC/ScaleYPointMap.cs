using System;

namespace Org.BouncyCastle.Math.EC
{
	// Token: 0x02000554 RID: 1364
	public class ScaleYPointMap : ECPointMap
	{
		// Token: 0x0600298F RID: 10639 RVA: 0x000D5FCC File Offset: 0x000D4FCC
		public ScaleYPointMap(ECFieldElement scale)
		{
			this.scale = scale;
		}

		// Token: 0x06002990 RID: 10640 RVA: 0x000D5FE8 File Offset: 0x000D4FE8
		public virtual ECPoint Map(ECPoint p)
		{
			return p.ScaleY(this.scale);
		}

		// Token: 0x040015BE RID: 5566
		protected readonly ECFieldElement scale;
	}
}
