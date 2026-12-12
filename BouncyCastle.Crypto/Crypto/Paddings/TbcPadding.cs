using System;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Paddings
{
	// Token: 0x02000396 RID: 918
	public class TbcPadding : IBlockCipherPadding
	{
		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x060018E3 RID: 6371 RVA: 0x0008C628 File Offset: 0x0008B628
		public string PaddingName
		{
			get
			{
				return "TBC";
			}
		}

		// Token: 0x060018E4 RID: 6372 RVA: 0x0008C63C File Offset: 0x0008B63C
		public virtual void Init(SecureRandom random)
		{
		}

		// Token: 0x060018E5 RID: 6373 RVA: 0x0008C64C File Offset: 0x0008B64C
		public virtual int AddPadding(byte[] input, int inOff)
		{
			int num = input.Length - inOff;
			byte b;
			if (inOff > 0)
			{
				b = (((input[inOff - 1] & 1) == 0) ? byte.MaxValue : 0);
			}
			else
			{
				b = (((input[input.Length - 1] & 1) == 0) ? byte.MaxValue : 0);
			}
			while (inOff < input.Length)
			{
				input[inOff] = b;
				inOff++;
			}
			return num;
		}

		// Token: 0x060018E6 RID: 6374 RVA: 0x0008C6A0 File Offset: 0x0008B6A0
		public virtual int PadCount(byte[] input)
		{
			byte b = input[input.Length - 1];
			int num = input.Length - 1;
			while (num > 0 && input[num - 1] == b)
			{
				num--;
			}
			return input.Length - num;
		}
	}
}
