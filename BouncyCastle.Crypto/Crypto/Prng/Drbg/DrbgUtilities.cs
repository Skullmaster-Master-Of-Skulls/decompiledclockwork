using System;
using System.Collections;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Prng.Drbg
{
	// Token: 0x020003D7 RID: 983
	internal class DrbgUtilities
	{
		// Token: 0x06001A51 RID: 6737 RVA: 0x00090338 File Offset: 0x0008F338
		static DrbgUtilities()
		{
			DrbgUtilities.maxSecurityStrengths.Add("SHA-1", 128);
			DrbgUtilities.maxSecurityStrengths.Add("SHA-224", 192);
			DrbgUtilities.maxSecurityStrengths.Add("SHA-256", 256);
			DrbgUtilities.maxSecurityStrengths.Add("SHA-384", 256);
			DrbgUtilities.maxSecurityStrengths.Add("SHA-512", 256);
			DrbgUtilities.maxSecurityStrengths.Add("SHA-512/224", 192);
			DrbgUtilities.maxSecurityStrengths.Add("SHA-512/256", 256);
		}

		// Token: 0x06001A52 RID: 6738 RVA: 0x00090400 File Offset: 0x0008F400
		internal static int GetMaxSecurityStrength(IDigest d)
		{
			return (int)DrbgUtilities.maxSecurityStrengths[d.AlgorithmName];
		}

		// Token: 0x06001A53 RID: 6739 RVA: 0x00090424 File Offset: 0x0008F424
		internal static int GetMaxSecurityStrength(IMac m)
		{
			string algorithmName = m.AlgorithmName;
			return (int)DrbgUtilities.maxSecurityStrengths[algorithmName.Substring(0, algorithmName.IndexOf("/"))];
		}

		// Token: 0x06001A54 RID: 6740 RVA: 0x0009045C File Offset: 0x0008F45C
		internal static byte[] HashDF(IDigest digest, byte[] seedMaterial, int seedLength)
		{
			byte[] array = new byte[(seedLength + 7) / 8];
			int num = array.Length / digest.GetDigestSize();
			int num2 = 1;
			byte[] array2 = new byte[digest.GetDigestSize()];
			for (int i = 0; i <= num; i++)
			{
				digest.Update((byte)num2);
				digest.Update((byte)(seedLength >> 24));
				digest.Update((byte)(seedLength >> 16));
				digest.Update((byte)(seedLength >> 8));
				digest.Update((byte)seedLength);
				digest.BlockUpdate(seedMaterial, 0, seedMaterial.Length);
				digest.DoFinal(array2, 0);
				int num3 = ((array.Length - i * array2.Length > array2.Length) ? array2.Length : (array.Length - i * array2.Length));
				Array.Copy(array2, 0, array, i * array2.Length, num3);
				num2++;
			}
			if (seedLength % 8 != 0)
			{
				int num4 = 8 - seedLength % 8;
				uint num5 = 0U;
				for (int num6 = 0; num6 != array.Length; num6++)
				{
					uint num7 = (uint)array[num6];
					array[num6] = (byte)((num7 >> num4) | (num5 << 8 - num4));
					num5 = num7;
				}
			}
			return array;
		}

		// Token: 0x06001A55 RID: 6741 RVA: 0x0009055C File Offset: 0x0008F55C
		internal static bool IsTooLarge(byte[] bytes, int maxBytes)
		{
			return bytes != null && bytes.Length > maxBytes;
		}

		// Token: 0x04000FFA RID: 4090
		private static readonly IDictionary maxSecurityStrengths = Platform.CreateHashtable();
	}
}
