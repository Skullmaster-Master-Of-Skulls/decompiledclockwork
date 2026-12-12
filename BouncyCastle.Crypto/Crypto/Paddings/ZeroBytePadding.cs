using System;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Paddings
{
	// Token: 0x02000398 RID: 920
	public class ZeroBytePadding : IBlockCipherPadding
	{
		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x060018ED RID: 6381 RVA: 0x0008C79C File Offset: 0x0008B79C
		public string PaddingName
		{
			get
			{
				return "ZeroBytePadding";
			}
		}

		// Token: 0x060018EE RID: 6382 RVA: 0x0008C7B0 File Offset: 0x0008B7B0
		public void Init(SecureRandom random)
		{
		}

		// Token: 0x060018EF RID: 6383 RVA: 0x0008C7C0 File Offset: 0x0008B7C0
		public int AddPadding(byte[] input, int inOff)
		{
			int num = input.Length - inOff;
			while (inOff < input.Length)
			{
				input[inOff] = 0;
				inOff++;
			}
			return num;
		}

		// Token: 0x060018F0 RID: 6384 RVA: 0x0008C7E8 File Offset: 0x0008B7E8
		public int PadCount(byte[] input)
		{
			int num = input.Length;
			while (num > 0 && input[num - 1] == 0)
			{
				num--;
			}
			return input.Length - num;
		}
	}
}
