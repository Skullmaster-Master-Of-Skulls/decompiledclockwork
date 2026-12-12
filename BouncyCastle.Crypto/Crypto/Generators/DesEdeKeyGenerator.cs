using System;
using Org.BouncyCastle.Crypto.Parameters;

namespace Org.BouncyCastle.Crypto.Generators
{
	// Token: 0x0200033E RID: 830
	public class DesEdeKeyGenerator : DesKeyGenerator
	{
		// Token: 0x06001618 RID: 5656 RVA: 0x0007E8A0 File Offset: 0x0007D8A0
		public DesEdeKeyGenerator()
		{
		}

		// Token: 0x06001619 RID: 5657 RVA: 0x0007E8B4 File Offset: 0x0007D8B4
		internal DesEdeKeyGenerator(int defaultStrength)
			: base(defaultStrength)
		{
		}

		// Token: 0x0600161A RID: 5658 RVA: 0x0007E8C8 File Offset: 0x0007D8C8
		protected override void engineInit(KeyGenerationParameters parameters)
		{
			this.random = parameters.Random;
			this.strength = (parameters.Strength + 7) / 8;
			if (this.strength == 0 || this.strength == 21)
			{
				this.strength = 24;
				return;
			}
			if (this.strength == 14)
			{
				this.strength = 16;
				return;
			}
			if (this.strength != 24 && this.strength != 16)
			{
				throw new ArgumentException(string.Concat(new object[] { "DESede key must be ", 192, " or ", 128, " bits long." }));
			}
		}

		// Token: 0x0600161B RID: 5659 RVA: 0x0007E978 File Offset: 0x0007D978
		protected override byte[] engineGenerateKey()
		{
			byte[] array = new byte[this.strength];
			do
			{
				this.random.NextBytes(array);
				DesParameters.SetOddParity(array);
			}
			while (DesEdeParameters.IsWeakKey(array, 0, array.Length) || !DesEdeParameters.IsRealEdeKey(array, 0));
			return array;
		}
	}
}
