using System;

namespace Org.BouncyCastle.Math.EC.Multiplier
{
	// Token: 0x02000547 RID: 1351
	public class WTauNafPreCompInfo : PreCompInfo
	{
		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x060028AB RID: 10411 RVA: 0x000CE5A0 File Offset: 0x000CD5A0
		// (set) Token: 0x060028AC RID: 10412 RVA: 0x000CE5B4 File Offset: 0x000CD5B4
		public virtual AbstractF2mPoint[] PreComp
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

		// Token: 0x040015A0 RID: 5536
		protected AbstractF2mPoint[] m_preComp;
	}
}
