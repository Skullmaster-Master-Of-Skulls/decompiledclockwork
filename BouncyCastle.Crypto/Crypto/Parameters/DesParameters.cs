using System;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x0200039C RID: 924
	public class DesParameters : KeyParameter
	{
		// Token: 0x060018FC RID: 6396 RVA: 0x0008C990 File Offset: 0x0008B990
		public DesParameters(byte[] key)
			: base(key)
		{
			if (DesParameters.IsWeakKey(key))
			{
				throw new ArgumentException("attempt to create weak DES key");
			}
		}

		// Token: 0x060018FD RID: 6397 RVA: 0x0008C9B8 File Offset: 0x0008B9B8
		public DesParameters(byte[] key, int keyOff, int keyLen)
			: base(key, keyOff, keyLen)
		{
			if (DesParameters.IsWeakKey(key, keyOff))
			{
				throw new ArgumentException("attempt to create weak DES key");
			}
		}

		// Token: 0x060018FE RID: 6398 RVA: 0x0008C9E4 File Offset: 0x0008B9E4
		public static bool IsWeakKey(byte[] key, int offset)
		{
			if (key.Length - offset < 8)
			{
				throw new ArgumentException("key material too short.");
			}
			for (int i = 0; i < 16; i++)
			{
				bool flag = false;
				for (int j = 0; j < 8; j++)
				{
					if (key[j + offset] != DesParameters.DES_weak_keys[i * 8 + j])
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060018FF RID: 6399 RVA: 0x0008CA3C File Offset: 0x0008BA3C
		public static bool IsWeakKey(byte[] key)
		{
			return DesParameters.IsWeakKey(key, 0);
		}

		// Token: 0x06001900 RID: 6400 RVA: 0x0008CA50 File Offset: 0x0008BA50
		public static byte SetOddParity(byte b)
		{
			uint num = (uint)(b ^ 1);
			num ^= num >> 4;
			num ^= num >> 2;
			num ^= num >> 1;
			num &= 1U;
			return (byte)((uint)b ^ num);
		}

		// Token: 0x06001901 RID: 6401 RVA: 0x0008CA7C File Offset: 0x0008BA7C
		public static void SetOddParity(byte[] bytes)
		{
			for (int i = 0; i < bytes.Length; i++)
			{
				bytes[i] = DesParameters.SetOddParity(bytes[i]);
			}
		}

		// Token: 0x06001902 RID: 6402 RVA: 0x0008CAA4 File Offset: 0x0008BAA4
		public static void SetOddParity(byte[] bytes, int off, int len)
		{
			for (int i = 0; i < len; i++)
			{
				bytes[off + i] = DesParameters.SetOddParity(bytes[off + i]);
			}
		}

		// Token: 0x04000F6A RID: 3946
		public const int DesKeyLength = 8;

		// Token: 0x04000F6B RID: 3947
		private const int N_DES_WEAK_KEYS = 16;

		// Token: 0x04000F6C RID: 3948
		private static readonly byte[] DES_weak_keys = new byte[]
		{
			1, 1, 1, 1, 1, 1, 1, 1, 31, 31,
			31, 31, 14, 14, 14, 14, 224, 224, 224, 224,
			241, 241, 241, 241, 254, 254, 254, 254, 254, 254,
			254, 254, 1, 254, 1, 254, 1, 254, 1, 254,
			31, 224, 31, 224, 14, 241, 14, 241, 1, 224,
			1, 224, 1, 241, 1, 241, 31, 254, 31, 254,
			14, 254, 14, 254, 1, 31, 1, 31, 1, 14,
			1, 14, 224, 254, 224, 254, 241, 254, 241, 254,
			254, 1, 254, 1, 254, 1, 254, 1, 224, 31,
			224, 31, 241, 14, 241, 14, 224, 1, 224, 1,
			241, 1, 241, 1, 254, 31, 254, 31, 254, 14,
			254, 14, 31, 1, 31, 1, 14, 1, 14, 1,
			254, 224, 254, 224, 254, 241, 254, 241
		};
	}
}
