using System;

namespace Org.BouncyCastle.Crypto.Modes.Gcm
{
	// Token: 0x0200036D RID: 877
	public class BasicGcmMultiplier : IGcmMultiplier
	{
		// Token: 0x06001788 RID: 6024 RVA: 0x000862A8 File Offset: 0x000852A8
		public void Init(byte[] H)
		{
			this.H = GcmUtilities.AsUints(H);
		}

		// Token: 0x06001789 RID: 6025 RVA: 0x000862C4 File Offset: 0x000852C4
		public void MultiplyH(byte[] x)
		{
			uint[] array = GcmUtilities.AsUints(x);
			GcmUtilities.Multiply(array, this.H);
			GcmUtilities.AsBytes(array, x);
		}

		// Token: 0x04000ED3 RID: 3795
		private uint[] H;
	}
}
