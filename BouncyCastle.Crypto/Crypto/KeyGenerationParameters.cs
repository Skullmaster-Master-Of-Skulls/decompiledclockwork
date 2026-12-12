using System;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x0200039E RID: 926
	public class KeyGenerationParameters
	{
		// Token: 0x0600190D RID: 6413 RVA: 0x0008CD3C File Offset: 0x0008BD3C
		public KeyGenerationParameters(SecureRandom random, int strength)
		{
			if (random == null)
			{
				throw new ArgumentNullException("random");
			}
			if (strength < 1)
			{
				throw new ArgumentException("strength must be a positive value", "strength");
			}
			this.random = random;
			this.strength = strength;
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x0600190E RID: 6414 RVA: 0x0008CD80 File Offset: 0x0008BD80
		public SecureRandom Random
		{
			get
			{
				return this.random;
			}
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x0600190F RID: 6415 RVA: 0x0008CD94 File Offset: 0x0008BD94
		public int Strength
		{
			get
			{
				return this.strength;
			}
		}

		// Token: 0x04000F6E RID: 3950
		private SecureRandom random;

		// Token: 0x04000F6F RID: 3951
		private int strength;
	}
}
