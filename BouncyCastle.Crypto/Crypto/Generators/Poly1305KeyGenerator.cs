using System;

namespace Org.BouncyCastle.Crypto.Generators
{
	// Token: 0x02000355 RID: 853
	public class Poly1305KeyGenerator : CipherKeyGenerator
	{
		// Token: 0x0600169D RID: 5789 RVA: 0x00081BB4 File Offset: 0x00080BB4
		protected override void engineInit(KeyGenerationParameters param)
		{
			this.random = param.Random;
			this.strength = 32;
		}

		// Token: 0x0600169E RID: 5790 RVA: 0x00081BD8 File Offset: 0x00080BD8
		protected override byte[] engineGenerateKey()
		{
			byte[] array = base.engineGenerateKey();
			Poly1305KeyGenerator.Clamp(array);
			return array;
		}

		// Token: 0x0600169F RID: 5791 RVA: 0x00081BF4 File Offset: 0x00080BF4
		public static void Clamp(byte[] key)
		{
			if (key.Length != 32)
			{
				throw new ArgumentException("Poly1305 key must be 256 bits.");
			}
			key[19] = key[19] & 15;
			key[23] = key[23] & 15;
			key[27] = key[27] & 15;
			key[31] = key[31] & 15;
			key[20] = key[20] & 252;
			key[24] = key[24] & 252;
			key[28] = key[28] & 252;
		}

		// Token: 0x060016A0 RID: 5792 RVA: 0x00081C80 File Offset: 0x00080C80
		public static void CheckKey(byte[] key)
		{
			if (key.Length != 32)
			{
				throw new ArgumentException("Poly1305 key must be 256 bits.");
			}
			Poly1305KeyGenerator.checkMask(key[19], 15);
			Poly1305KeyGenerator.checkMask(key[23], 15);
			Poly1305KeyGenerator.checkMask(key[27], 15);
			Poly1305KeyGenerator.checkMask(key[31], 15);
			Poly1305KeyGenerator.checkMask(key[20], 252);
			Poly1305KeyGenerator.checkMask(key[24], 252);
			Poly1305KeyGenerator.checkMask(key[28], 252);
		}

		// Token: 0x060016A1 RID: 5793 RVA: 0x00081CF8 File Offset: 0x00080CF8
		private static void checkMask(byte b, byte mask)
		{
			if ((b & ~(mask != 0)) != 0)
			{
				throw new ArgumentException("Invalid format for r portion of Poly1305 key.");
			}
		}

		// Token: 0x04000E51 RID: 3665
		private const byte R_MASK_LOW_2 = 252;

		// Token: 0x04000E52 RID: 3666
		private const byte R_MASK_HIGH_4 = 15;
	}
}
