using System;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x0200033C RID: 828
	public class CipherKeyGenerator
	{
		// Token: 0x0600160D RID: 5645 RVA: 0x0007E6C8 File Offset: 0x0007D6C8
		public CipherKeyGenerator()
		{
		}

		// Token: 0x0600160E RID: 5646 RVA: 0x0007E6E4 File Offset: 0x0007D6E4
		internal CipherKeyGenerator(int defaultStrength)
		{
			if (defaultStrength < 1)
			{
				throw new ArgumentException("strength must be a positive value", "defaultStrength");
			}
			this.defaultStrength = defaultStrength;
		}

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x0600160F RID: 5647 RVA: 0x0007E71C File Offset: 0x0007D71C
		public int DefaultStrength
		{
			get
			{
				return this.defaultStrength;
			}
		}

		// Token: 0x06001610 RID: 5648 RVA: 0x0007E730 File Offset: 0x0007D730
		public void Init(KeyGenerationParameters parameters)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			this.uninitialised = false;
			this.engineInit(parameters);
		}

		// Token: 0x06001611 RID: 5649 RVA: 0x0007E75C File Offset: 0x0007D75C
		protected virtual void engineInit(KeyGenerationParameters parameters)
		{
			this.random = parameters.Random;
			this.strength = (parameters.Strength + 7) / 8;
		}

		// Token: 0x06001612 RID: 5650 RVA: 0x0007E788 File Offset: 0x0007D788
		public byte[] GenerateKey()
		{
			if (this.uninitialised)
			{
				if (this.defaultStrength < 1)
				{
					throw new InvalidOperationException("Generator has not been initialised");
				}
				this.uninitialised = false;
				this.engineInit(new KeyGenerationParameters(new SecureRandom(), this.defaultStrength));
			}
			return this.engineGenerateKey();
		}

		// Token: 0x06001613 RID: 5651 RVA: 0x0007E7D4 File Offset: 0x0007D7D4
		protected virtual byte[] engineGenerateKey()
		{
			return SecureRandom.GetNextBytes(this.random, this.strength);
		}

		// Token: 0x04000E1C RID: 3612
		protected internal SecureRandom random;

		// Token: 0x04000E1D RID: 3613
		protected internal int strength;

		// Token: 0x04000E1E RID: 3614
		private bool uninitialised = true;

		// Token: 0x04000E1F RID: 3615
		private int defaultStrength;
	}
}
