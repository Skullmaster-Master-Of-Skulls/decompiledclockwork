using System;

namespace Org.BouncyCastle.Math.EC
{
	// Token: 0x02000553 RID: 1363
	public class ScaleXPointMap : ECPointMap
	{
		// Token: 0x0600298D RID: 10637 RVA: 0x000D5F94 File Offset: 0x000D4F94
		public ScaleXPointMap(ECFieldElement scale)
		{
			this.scale = scale;
		}

		// Token: 0x0600298E RID: 10638 RVA: 0x000D5FB0 File Offset: 0x000D4FB0
		public virtual ECPoint Map(ECPoint p)
		{
			return p.ScaleX(this.scale);
		}

		// Token: 0x040015BD RID: 5565
		protected readonly ECFieldElement scale;
	}
}
