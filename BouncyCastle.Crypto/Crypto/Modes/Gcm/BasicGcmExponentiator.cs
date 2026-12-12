using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Modes.Gcm
{
	// Token: 0x0200036B RID: 875
	public class BasicGcmExponentiator : IGcmExponentiator
	{
		// Token: 0x06001783 RID: 6019 RVA: 0x0008622C File Offset: 0x0008522C
		public void Init(byte[] x)
		{
			this.x = GcmUtilities.AsUints(x);
		}

		// Token: 0x06001784 RID: 6020 RVA: 0x00086248 File Offset: 0x00085248
		public void ExponentiateX(long pow, byte[] output)
		{
			uint[] array = GcmUtilities.OneAsUints();
			if (pow > 0L)
			{
				uint[] array2 = Arrays.Clone(this.x);
				do
				{
					if ((pow & 1L) != 0L)
					{
						GcmUtilities.Multiply(array, array2);
					}
					GcmUtilities.Multiply(array2, array2);
					pow >>= 1;
				}
				while (pow > 0L);
			}
			GcmUtilities.AsBytes(array, output);
		}

		// Token: 0x04000ED2 RID: 3794
		private uint[] x;
	}
}
