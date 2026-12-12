using System;
using Org.BouncyCastle.Crypto.Parameters;

namespace Org.BouncyCastle.Crypto.Generators
{
	// Token: 0x0200033D RID: 829
	public class DesKeyGenerator : CipherKeyGenerator
	{
		// Token: 0x06001614 RID: 5652 RVA: 0x0007E7F4 File Offset: 0x0007D7F4
		public DesKeyGenerator()
		{
		}

		// Token: 0x06001615 RID: 5653 RVA: 0x0007E808 File Offset: 0x0007D808
		internal DesKeyGenerator(int defaultStrength)
			: base(defaultStrength)
		{
		}

		// Token: 0x06001616 RID: 5654 RVA: 0x0007E81C File Offset: 0x0007D81C
		protected override void engineInit(KeyGenerationParameters parameters)
		{
			base.engineInit(parameters);
			if (this.strength == 0 || this.strength == 7)
			{
				this.strength = 8;
				return;
			}
			if (this.strength != 8)
			{
				throw new ArgumentException("DES key must be " + 64 + " bits long.");
			}
		}

		// Token: 0x06001617 RID: 5655 RVA: 0x0007E870 File Offset: 0x0007D870
		protected override byte[] engineGenerateKey()
		{
			byte[] array = new byte[8];
			do
			{
				this.random.NextBytes(array);
				DesParameters.SetOddParity(array);
			}
			while (DesParameters.IsWeakKey(array, 0));
			return array;
		}
	}
}
