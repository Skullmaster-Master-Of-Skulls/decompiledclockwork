using System;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Utilities;

namespace Org.BouncyCastle.Crypto.Generators
{
	// Token: 0x02000358 RID: 856
	public class SCrypt
	{
		// Token: 0x060016AB RID: 5803 RVA: 0x000820D0 File Offset: 0x000810D0
		public static byte[] Generate(byte[] P, byte[] S, int N, int r, int p, int dkLen)
		{
			return SCrypt.MFcrypt(P, S, N, r, p, dkLen);
		}

		// Token: 0x060016AC RID: 5804 RVA: 0x000820EC File Offset: 0x000810EC
		private static byte[] MFcrypt(byte[] P, byte[] S, int N, int r, int p, int dkLen)
		{
			int num = r * 128;
			byte[] array = SCrypt.SingleIterationPBKDF2(P, S, p * num);
			uint[] array2 = null;
			byte[] array3;
			try
			{
				int num2 = array.Length >> 2;
				array2 = new uint[num2];
				Pack.LE_To_UInt32(array, 0, array2);
				int num3 = num >> 2;
				for (int i = 0; i < num2; i += num3)
				{
					SCrypt.SMix(array2, i, N, r);
				}
				Pack.UInt32_To_LE(array2, array, 0);
				array3 = SCrypt.SingleIterationPBKDF2(P, array, dkLen);
			}
			finally
			{
				SCrypt.ClearAll(new Array[] { array, array2 });
			}
			return array3;
		}

		// Token: 0x060016AD RID: 5805 RVA: 0x00082194 File Offset: 0x00081194
		private static byte[] SingleIterationPBKDF2(byte[] P, byte[] S, int dkLen)
		{
			PbeParametersGenerator pbeParametersGenerator = new Pkcs5S2ParametersGenerator(new Sha256Digest());
			pbeParametersGenerator.Init(P, S, 1);
			KeyParameter keyParameter = (KeyParameter)pbeParametersGenerator.GenerateDerivedMacParameters(dkLen * 8);
			return keyParameter.GetKey();
		}

		// Token: 0x060016AE RID: 5806 RVA: 0x000821CC File Offset: 0x000811CC
		private static void SMix(uint[] B, int BOff, int N, int r)
		{
			int num = r * 32;
			uint[] array = new uint[16];
			uint[] array2 = new uint[16];
			uint[] array3 = new uint[num];
			uint[] array4 = new uint[num];
			uint[][] array5 = new uint[N][];
			try
			{
				Array.Copy(B, BOff, array4, 0, num);
				for (int i = 0; i < N; i++)
				{
					array5[i] = (uint[])array4.Clone();
					SCrypt.BlockMix(array4, array, array2, array3, r);
				}
				uint num2 = (uint)(N - 1);
				for (int j = 0; j < N; j++)
				{
					uint num3 = array4[num - 16] & num2;
					SCrypt.Xor(array4, array5[(int)((UIntPtr)num3)], 0, array4);
					SCrypt.BlockMix(array4, array, array2, array3, r);
				}
				Array.Copy(array4, 0, B, BOff, num);
			}
			finally
			{
				SCrypt.ClearAll(array5);
				SCrypt.ClearAll(new Array[] { array4, array, array2, array3 });
			}
		}

		// Token: 0x060016AF RID: 5807 RVA: 0x000822D0 File Offset: 0x000812D0
		private static void BlockMix(uint[] B, uint[] X1, uint[] X2, uint[] Y, int r)
		{
			Array.Copy(B, B.Length - 16, X1, 0, 16);
			int num = 0;
			int num2 = 0;
			int num3 = B.Length >> 1;
			for (int i = 2 * r; i > 0; i--)
			{
				SCrypt.Xor(X1, B, num, X2);
				Salsa20Engine.SalsaCore(8, X2, X1);
				Array.Copy(X1, 0, Y, num2, 16);
				num2 = num3 + num - num2;
				num += 16;
			}
			Array.Copy(Y, 0, B, 0, Y.Length);
		}

		// Token: 0x060016B0 RID: 5808 RVA: 0x0008233C File Offset: 0x0008133C
		private static void Xor(uint[] a, uint[] b, int bOff, uint[] output)
		{
			for (int i = output.Length - 1; i >= 0; i--)
			{
				output[i] = a[i] ^ b[bOff + i];
			}
		}

		// Token: 0x060016B1 RID: 5809 RVA: 0x00082368 File Offset: 0x00081368
		private static void Clear(Array array)
		{
			if (array != null)
			{
				Array.Clear(array, 0, array.Length);
			}
		}

		// Token: 0x060016B2 RID: 5810 RVA: 0x00082388 File Offset: 0x00081388
		private static void ClearAll(params Array[] arrays)
		{
			foreach (Array array in arrays)
			{
				SCrypt.Clear(array);
			}
		}
	}
}
