using System;

namespace System.Web.Security.Cryptography
{
	// Token: 0x02000609 RID: 1545
	internal sealed class CryptographicKey
	{
		// Token: 0x06004DAB RID: 19883 RVA: 0x0010D8C0 File Offset: 0x0010BAC0
		public CryptographicKey(byte[] keyMaterial)
		{
			this._keyMaterial = keyMaterial;
		}

		// Token: 0x170016C4 RID: 5828
		// (get) Token: 0x06004DAC RID: 19884 RVA: 0x0010D8CF File Offset: 0x0010BACF
		public int KeyLength
		{
			get
			{
				return checked(this._keyMaterial.Length * 8);
			}
		}

		// Token: 0x06004DAD RID: 19885 RVA: 0x0010D8DC File Offset: 0x0010BADC
		public CryptographicKey ExtractBits(int offset, int count)
		{
			int num = offset / 8;
			int num2 = count / 8;
			byte[] array = new byte[num2];
			Buffer.BlockCopy(this._keyMaterial, num, array, 0, num2);
			return new CryptographicKey(array);
		}

		// Token: 0x06004DAE RID: 19886 RVA: 0x0010D90D File Offset: 0x0010BB0D
		public byte[] GetKeyMaterial()
		{
			return this._keyMaterial;
		}

		// Token: 0x0400296A RID: 10602
		private readonly byte[] _keyMaterial;
	}
}
