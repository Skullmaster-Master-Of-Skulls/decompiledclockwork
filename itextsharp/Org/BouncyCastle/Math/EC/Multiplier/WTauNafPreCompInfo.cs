using System;

namespace Org.BouncyCastle.Math.EC.Multiplier
{
	/// Class holding precomputation data for the WTNAF (Window
	/// <code>τ</code>-adic Non-Adjacent Form) algorithm.
	// Token: 0x02000117 RID: 279
	internal class WTauNafPreCompInfo : PreCompInfo
	{
		/// Constructor for <code>WTauNafPreCompInfo</code>
		/// @param preComp Array holding the precomputed <code>F2mPoint</code>s
		/// used for the WTNAF multiplication in <code>
		/// {@link org.bouncycastle.math.ec.multiplier.WTauNafMultiplier.multiply()
		/// WTauNafMultiplier.multiply()}</code>.
		// Token: 0x06000A7A RID: 2682 RVA: 0x00037904 File Offset: 0x00036904
		internal WTauNafPreCompInfo(F2mPoint[] preComp)
		{
			this.preComp = preComp;
		}

		/// @return the array holding the precomputed <code>F2mPoint</code>s
		/// used for the WTNAF multiplication in <code>
		/// {@link org.bouncycastle.math.ec.multiplier.WTauNafMultiplier.multiply()
		/// WTauNafMultiplier.multiply()}</code>.
		// Token: 0x06000A7B RID: 2683 RVA: 0x00037913 File Offset: 0x00036913
		internal F2mPoint[] GetPreComp()
		{
			return this.preComp;
		}

		/// Array holding the precomputed <code>F2mPoint</code>s used for the
		/// WTNAF multiplication in <code>
		/// {@link org.bouncycastle.math.ec.multiplier.WTauNafMultiplier.multiply()
		/// WTauNafMultiplier.multiply()}</code>.
		// Token: 0x0400086E RID: 2158
		private readonly F2mPoint[] preComp;
	}
}
