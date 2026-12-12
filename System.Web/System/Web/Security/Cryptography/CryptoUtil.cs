using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Web.Util;

namespace System.Web.Security.Cryptography
{
	// Token: 0x0200060A RID: 1546
	internal static class CryptoUtil
	{
		// Token: 0x06004DAF RID: 19887 RVA: 0x0010D918 File Offset: 0x0010BB18
		public static string BinaryToHex(byte[] data)
		{
			if (data == null)
			{
				return null;
			}
			char[] array = new char[checked(data.Length * 2)];
			for (int i = 0; i < data.Length; i++)
			{
				byte b = data[i];
				array[2 * i] = CryptoUtil.NibbleToHex((byte)(b >> 4));
				array[2 * i + 1] = CryptoUtil.NibbleToHex(b & 15);
			}
			return new string(array);
		}

		// Token: 0x06004DB0 RID: 19888 RVA: 0x0010D96C File Offset: 0x0010BB6C
		[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
		public static bool BuffersAreEqual(byte[] buffer1, int buffer1Offset, int buffer1Count, byte[] buffer2, int buffer2Offset, int buffer2Count)
		{
			if (buffer1Count != buffer2Count)
			{
				return false;
			}
			int num = 0;
			for (int i = 0; i < buffer1Count; i++)
			{
				num |= (int)(buffer1[buffer1Offset + i] - buffer2[buffer2Offset + i]);
			}
			return num == 0;
		}

		// Token: 0x06004DB1 RID: 19889 RVA: 0x0010D9A1 File Offset: 0x0010BBA1
		public static byte[] ComputeSHA256Hash(byte[] input)
		{
			return CryptoUtil.ComputeSHA256Hash(input, 0, input.Length);
		}

		// Token: 0x06004DB2 RID: 19890 RVA: 0x0010D9B0 File Offset: 0x0010BBB0
		public static byte[] ComputeSHA256Hash(byte[] buffer, int offset, int count)
		{
			byte[] array;
			using (SHA256 sha = CryptoAlgorithms.CreateSHA256())
			{
				array = sha.ComputeHash(buffer, offset, count);
			}
			return array;
		}

		// Token: 0x06004DB3 RID: 19891 RVA: 0x0010D9EC File Offset: 0x0010BBEC
		public static byte[] CreatePredictableIV(byte[] buffer, int ivBitLength)
		{
			byte[] array = new byte[ivBitLength / 8];
			int num = 0;
			int i = array.Length;
			using (SHA256 sha = CryptoAlgorithms.CreateSHA256())
			{
				while (i > 0)
				{
					byte[] array2 = sha.ComputeHash(buffer);
					int num2 = Math.Min(i, array2.Length);
					Buffer.BlockCopy(array2, 0, array, num, num2);
					num += num2;
					i -= num2;
					buffer = array2;
				}
			}
			return array;
		}

		// Token: 0x06004DB4 RID: 19892 RVA: 0x0010DA60 File Offset: 0x0010BC60
		public static byte[] HexToBinary(string data)
		{
			if (data == null || data.Length % 2 != 0)
			{
				return null;
			}
			byte[] array = new byte[data.Length / 2];
			for (int i = 0; i < array.Length; i++)
			{
				int num = HttpEncoderUtility.HexToInt(data[2 * i]);
				int num2 = HttpEncoderUtility.HexToInt(data[2 * i + 1]);
				if (num == -1 || num2 == -1)
				{
					return null;
				}
				array[i] = (byte)((num << 4) | num2);
			}
			return array;
		}

		// Token: 0x06004DB5 RID: 19893 RVA: 0x0010DACC File Offset: 0x0010BCCC
		private static char NibbleToHex(byte nibble)
		{
			return (char)((nibble < 10) ? (nibble + 48) : (nibble - 10 + 65));
		}

		// Token: 0x0400296B RID: 10603
		public static readonly UTF8Encoding SecureUTF8Encoding = new UTF8Encoding(false, true);
	}
}
