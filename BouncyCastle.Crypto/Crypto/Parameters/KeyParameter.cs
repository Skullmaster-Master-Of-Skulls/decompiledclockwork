using System;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x0200039B RID: 923
	public class KeyParameter : ICipherParameters
	{
		// Token: 0x060018F9 RID: 6393 RVA: 0x0008C8D4 File Offset: 0x0008B8D4
		public KeyParameter(byte[] key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this.key = (byte[])key.Clone();
		}

		// Token: 0x060018FA RID: 6394 RVA: 0x0008C908 File Offset: 0x0008B908
		public KeyParameter(byte[] key, int keyOff, int keyLen)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (keyOff < 0 || keyOff > key.Length)
			{
				throw new ArgumentOutOfRangeException("keyOff");
			}
			if (keyLen < 0 || keyOff + keyLen > key.Length)
			{
				throw new ArgumentOutOfRangeException("keyLen");
			}
			this.key = new byte[keyLen];
			Array.Copy(key, keyOff, this.key, 0, keyLen);
		}

		// Token: 0x060018FB RID: 6395 RVA: 0x0008C970 File Offset: 0x0008B970
		public byte[] GetKey()
		{
			return (byte[])this.key.Clone();
		}

		// Token: 0x04000F69 RID: 3945
		private readonly byte[] key;
	}
}
