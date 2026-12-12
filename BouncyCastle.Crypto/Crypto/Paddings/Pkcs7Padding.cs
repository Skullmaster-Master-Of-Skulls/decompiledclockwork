using System;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Paddings
{
	// Token: 0x02000395 RID: 917
	public class Pkcs7Padding : IBlockCipherPadding
	{
		// Token: 0x060018DE RID: 6366 RVA: 0x0008C578 File Offset: 0x0008B578
		public void Init(SecureRandom random)
		{
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x060018DF RID: 6367 RVA: 0x0008C588 File Offset: 0x0008B588
		public string PaddingName
		{
			get
			{
				return "PKCS7";
			}
		}

		// Token: 0x060018E0 RID: 6368 RVA: 0x0008C59C File Offset: 0x0008B59C
		public int AddPadding(byte[] input, int inOff)
		{
			byte b = (byte)(input.Length - inOff);
			while (inOff < input.Length)
			{
				input[inOff] = b;
				inOff++;
			}
			return (int)b;
		}

		// Token: 0x060018E1 RID: 6369 RVA: 0x0008C5C4 File Offset: 0x0008B5C4
		public int PadCount(byte[] input)
		{
			byte b = input[input.Length - 1];
			int num = (int)b;
			if (num < 1 || num > input.Length)
			{
				throw new InvalidCipherTextException("pad block corrupted");
			}
			for (int i = 2; i <= num; i++)
			{
				if (input[input.Length - i] != b)
				{
					throw new InvalidCipherTextException("pad block corrupted");
				}
			}
			return num;
		}
	}
}
