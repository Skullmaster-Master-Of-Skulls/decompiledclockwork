using System;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Paddings
{
	// Token: 0x02000392 RID: 914
	public class ISO10126d2Padding : IBlockCipherPadding
	{
		// Token: 0x060018CC RID: 6348 RVA: 0x0008C098 File Offset: 0x0008B098
		public void Init(SecureRandom random)
		{
			this.random = ((random != null) ? random : new SecureRandom());
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x060018CD RID: 6349 RVA: 0x0008C0B8 File Offset: 0x0008B0B8
		public string PaddingName
		{
			get
			{
				return "ISO10126-2";
			}
		}

		// Token: 0x060018CE RID: 6350 RVA: 0x0008C0CC File Offset: 0x0008B0CC
		public int AddPadding(byte[] input, int inOff)
		{
			byte b = (byte)(input.Length - inOff);
			while (inOff < input.Length - 1)
			{
				input[inOff] = (byte)this.random.NextInt();
				inOff++;
			}
			input[inOff] = b;
			return (int)b;
		}

		// Token: 0x060018CF RID: 6351 RVA: 0x0008C104 File Offset: 0x0008B104
		public int PadCount(byte[] input)
		{
			int num = (int)(input[input.Length - 1] & byte.MaxValue);
			if (num > input.Length)
			{
				throw new InvalidCipherTextException("pad block corrupted");
			}
			return num;
		}

		// Token: 0x04000F62 RID: 3938
		private SecureRandom random;
	}
}
