using System;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Paddings
{
	// Token: 0x02000393 RID: 915
	public class ISO7816d4Padding : IBlockCipherPadding
	{
		// Token: 0x060018D1 RID: 6353 RVA: 0x0008C148 File Offset: 0x0008B148
		public void Init(SecureRandom random)
		{
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x060018D2 RID: 6354 RVA: 0x0008C158 File Offset: 0x0008B158
		public string PaddingName
		{
			get
			{
				return "ISO7816-4";
			}
		}

		// Token: 0x060018D3 RID: 6355 RVA: 0x0008C16C File Offset: 0x0008B16C
		public int AddPadding(byte[] input, int inOff)
		{
			int num = input.Length - inOff;
			input[inOff] = 128;
			for (inOff++; inOff < input.Length; inOff++)
			{
				input[inOff] = 0;
			}
			return num;
		}

		// Token: 0x060018D4 RID: 6356 RVA: 0x0008C1A0 File Offset: 0x0008B1A0
		public int PadCount(byte[] input)
		{
			int num = input.Length - 1;
			while (num > 0 && input[num] == 0)
			{
				num--;
			}
			if (input[num] != 128)
			{
				throw new InvalidCipherTextException("pad block corrupted");
			}
			return input.Length - num;
		}
	}
}
