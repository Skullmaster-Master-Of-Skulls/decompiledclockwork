using System;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x0200039D RID: 925
	public class DesEdeParameters : DesParameters
	{
		// Token: 0x06001904 RID: 6404 RVA: 0x0008CB78 File Offset: 0x0008BB78
		private static byte[] FixKey(byte[] key, int keyOff, int keyLen)
		{
			byte[] array = new byte[24];
			if (keyLen != 16)
			{
				if (keyLen != 24)
				{
					throw new ArgumentException("Bad length for DESede key: " + keyLen, "keyLen");
				}
				Array.Copy(key, keyOff, array, 0, 24);
			}
			else
			{
				Array.Copy(key, keyOff, array, 0, 16);
				Array.Copy(key, keyOff, array, 16, 8);
			}
			if (DesEdeParameters.IsWeakKey(array))
			{
				throw new ArgumentException("attempt to create weak DESede key");
			}
			return array;
		}

		// Token: 0x06001905 RID: 6405 RVA: 0x0008CBF0 File Offset: 0x0008BBF0
		public DesEdeParameters(byte[] key)
			: base(DesEdeParameters.FixKey(key, 0, key.Length))
		{
		}

		// Token: 0x06001906 RID: 6406 RVA: 0x0008CC10 File Offset: 0x0008BC10
		public DesEdeParameters(byte[] key, int keyOff, int keyLen)
			: base(DesEdeParameters.FixKey(key, keyOff, keyLen))
		{
		}

		// Token: 0x06001907 RID: 6407 RVA: 0x0008CC2C File Offset: 0x0008BC2C
		public static bool IsWeakKey(byte[] key, int offset, int length)
		{
			for (int i = offset; i < length; i += 8)
			{
				if (DesParameters.IsWeakKey(key, i))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001908 RID: 6408 RVA: 0x0008CC54 File Offset: 0x0008BC54
		public new static bool IsWeakKey(byte[] key, int offset)
		{
			return DesEdeParameters.IsWeakKey(key, offset, key.Length - offset);
		}

		// Token: 0x06001909 RID: 6409 RVA: 0x0008CC70 File Offset: 0x0008BC70
		public new static bool IsWeakKey(byte[] key)
		{
			return DesEdeParameters.IsWeakKey(key, 0, key.Length);
		}

		// Token: 0x0600190A RID: 6410 RVA: 0x0008CC88 File Offset: 0x0008BC88
		public static bool IsRealEdeKey(byte[] key, int offset)
		{
			if (key.Length != 16)
			{
				return DesEdeParameters.IsReal3Key(key, offset);
			}
			return DesEdeParameters.IsReal2Key(key, offset);
		}

		// Token: 0x0600190B RID: 6411 RVA: 0x0008CCAC File Offset: 0x0008BCAC
		public static bool IsReal2Key(byte[] key, int offset)
		{
			bool flag = false;
			for (int num = offset; num != offset + 8; num++)
			{
				flag |= key[num] != key[num + 8];
			}
			return flag;
		}

		// Token: 0x0600190C RID: 6412 RVA: 0x0008CCDC File Offset: 0x0008BCDC
		public static bool IsReal3Key(byte[] key, int offset)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			for (int num = offset; num != offset + 8; num++)
			{
				flag |= key[num] != key[num + 8];
				flag2 |= key[num] != key[num + 16];
				flag3 |= key[num + 8] != key[num + 16];
			}
			return flag && flag2 && flag3;
		}

		// Token: 0x04000F6D RID: 3949
		public const int DesEdeKeyLength = 24;
	}
}
