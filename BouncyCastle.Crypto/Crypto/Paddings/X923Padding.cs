using System;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Paddings
{
	// Token: 0x02000397 RID: 919
	public class X923Padding : IBlockCipherPadding
	{
		// Token: 0x060018E8 RID: 6376 RVA: 0x0008C6E8 File Offset: 0x0008B6E8
		public void Init(SecureRandom random)
		{
			this.random = random;
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x060018E9 RID: 6377 RVA: 0x0008C6FC File Offset: 0x0008B6FC
		public string PaddingName
		{
			get
			{
				return "X9.23";
			}
		}

		// Token: 0x060018EA RID: 6378 RVA: 0x0008C710 File Offset: 0x0008B710
		public int AddPadding(byte[] input, int inOff)
		{
			byte b = (byte)(input.Length - inOff);
			while (inOff < input.Length - 1)
			{
				if (this.random == null)
				{
					input[inOff] = 0;
				}
				else
				{
					input[inOff] = (byte)this.random.NextInt();
				}
				inOff++;
			}
			input[inOff] = b;
			return (int)b;
		}

		// Token: 0x060018EB RID: 6379 RVA: 0x0008C758 File Offset: 0x0008B758
		public int PadCount(byte[] input)
		{
			int num = (int)(input[input.Length - 1] & byte.MaxValue);
			if (num > input.Length)
			{
				throw new InvalidCipherTextException("pad block corrupted");
			}
			return num;
		}

		// Token: 0x04000F64 RID: 3940
		private SecureRandom random;
	}
}
