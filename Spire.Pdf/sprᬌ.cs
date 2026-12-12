using System;

// Token: 0x02000581 RID: 1409
internal class sprᬌ
{
	// Token: 0x06002743 RID: 10051 RVA: 0x001E07B8 File Offset: 0x001DF7B8
	public sprᬌ()
	{
		this.ᜏ = new uint[4];
		this.ᜍ = new uint[2];
		this.ᜌ = new byte[64];
		this.ᜎ = new byte[16];
		this.ᜐ = new uint[16];
		this.ᜀ();
	}

	// Token: 0x06002744 RID: 10052 RVA: 0x001E0810 File Offset: 0x001DF810
	public byte[] ᜀ(byte[] A_0)
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return this.ᜀ(A_0, 0, A_0.Length);
	}

	// Token: 0x06002745 RID: 10053 RVA: 0x001E0858 File Offset: 0x001DF858
	public byte[] ᜀ(byte[] A_0, int A_1, int A_2)
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		this.ᜁ(A_0, A_1, A_2);
		return this.ᜁ();
	}

	// Token: 0x06002746 RID: 10054 RVA: 0x001E08A4 File Offset: 0x001DF8A4
	private void ᜀ()
	{
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		this.ᜍ[0] = 0U;
		this.ᜍ[1] = 0U;
		this.ᜏ[0] = 1732584193U;
		this.ᜏ[1] = 4023233417U;
		this.ᜏ[2] = 2562383102U;
		this.ᜏ[3] = 271733878U;
		Array.Clear(this.ᜌ, 0, 64);
		Array.Clear(this.ᜐ, 0, 16);
	}

	// Token: 0x06002747 RID: 10055 RVA: 0x001E0944 File Offset: 0x001DF944
	protected void ᜁ(byte[] A_0, int A_1, int A_2)
	{
		int num;
		int num4;
		for (;;)
		{
			num = (int)((this.ᜍ[0] >> 3) & 63U);
			this.ᜍ[0] += (uint)((uint)A_2 << 3);
			int num2 = 2;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					this.ᜍ[1] += 1U;
					num2 = 7;
					continue;
				case 1:
					goto IL_0087;
				case 2:
					if ((ulong)this.ᜍ[0] < (ulong)((long)((long)A_2 << 3)))
					{
						goto IL_007D;
					}
					goto IL_0112;
				case 3:
					goto IL_0087;
				case 4:
					goto IL_010D;
				case 5:
					Array.Copy(A_0, A_1, this.ᜌ, num, num3);
					this.ᜀ(this.ᜏ, this.ᜌ, 0);
					num4 = num3;
					num2 = 1;
					continue;
				case 6:
					if (A_2 >= num3)
					{
						num2 = 5;
						continue;
					}
					goto IL_019B;
				case 7:
					goto IL_0112;
				case 8:
					num = 0;
					num2 = 4;
					continue;
				case 9:
					if (num4 + 63 >= A_2)
					{
						num2 = 8;
						continue;
					}
					this.ᜀ(this.ᜏ, A_0, num4);
					num4 += 64;
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007D;
					default:
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				}
				break;
				IL_007D:
				num2 = 0;
				continue;
				IL_0087:
				num2 = 9;
				continue;
				IL_0112:
				this.ᜍ[1] += (uint)(A_2 >> 29);
				num3 = 64 - num;
				num4 = 0;
				num2 = 6;
			}
		}
		IL_010D:
		IL_019B:
		Array.Copy(A_0, A_1 + num4, this.ᜌ, num, A_2 - num4);
	}

	// Token: 0x06002748 RID: 10056 RVA: 0x001E0B00 File Offset: 0x001DFB00
	protected byte[] ᜁ()
	{
		byte[] array;
		uint num;
		for (;;)
		{
			array = new byte[8];
			this.ᜀ(array, this.ᜍ);
			num = (this.ᜍ[0] >> 3) & 63U;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (num >= 56U)
						{
							num2 = 1;
							continue;
						}
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				case 1:
					num2 = 2;
					continue;
				case 2:
					goto IL_009B;
				case 3:
					goto IL_008A;
				}
				break;
			}
		}
		IL_008A:
		int num3 = (int)(56U - num);
		goto IL_00A1;
		IL_009B:
		num3 = (int)(120U - num);
		IL_00A1:
		int num4 = num3;
		this.ᜁ(this.ᜀ(num4), 0, num4);
		this.ᜁ(array, 0, 8);
		this.ᜀ(this.ᜎ, this.ᜏ);
		this.ᜀ();
		return this.ᜎ;
	}

	// Token: 0x06002749 RID: 10057 RVA: 0x001E0BE8 File Offset: 0x001DFBE8
	private byte[] ᜀ(int A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			if (A_0 > 0)
			{
				byte[] array = new byte[A_0];
				array[0] = 128;
				return array;
			}
			break;
		}
		return null;
	}

	// Token: 0x0600274A RID: 10058 RVA: 0x001E0C3C File Offset: 0x001DFC3C
	private uint ᜂ(uint A_0, uint A_1, uint A_2)
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return (A_0 & A_1) | (~A_0 & A_2);
	}

	// Token: 0x0600274B RID: 10059 RVA: 0x001E0C80 File Offset: 0x001DFC80
	private uint ᜁ(uint A_0, uint A_1, uint A_2)
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return (A_0 & A_1) | (A_0 & A_2) | (A_1 & A_2);
	}

	// Token: 0x0600274C RID: 10060 RVA: 0x001E0CC8 File Offset: 0x001DFCC8
	private uint ᜀ(uint A_0, uint A_1, uint A_2)
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return A_0 ^ A_1 ^ A_2;
	}

	// Token: 0x0600274D RID: 10061 RVA: 0x001E0D08 File Offset: 0x001DFD08
	private uint ᜀ(uint A_0, byte A_1)
	{
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		return (A_0 << (int)A_1) | (A_0 >> (int)(32 - A_1));
	}

	// Token: 0x0600274E RID: 10062 RVA: 0x001E0D54 File Offset: 0x001DFD54
	private void ᜂ(ref uint A_0, uint A_1, uint A_2, uint A_3, uint A_4, byte A_5)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		A_0 += this.ᜂ(A_1, A_2, A_3) + A_4;
		A_0 = this.ᜀ(A_0, A_5);
	}

	// Token: 0x0600274F RID: 10063 RVA: 0x001E0DB0 File Offset: 0x001DFDB0
	private void ᜁ(ref uint A_0, uint A_1, uint A_2, uint A_3, uint A_4, byte A_5)
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		A_0 += this.ᜁ(A_1, A_2, A_3) + A_4 + 1518500249U;
		A_0 = this.ᜀ(A_0, A_5);
	}

	// Token: 0x06002750 RID: 10064 RVA: 0x001E0E10 File Offset: 0x001DFE10
	private void ᜀ(ref uint A_0, uint A_1, uint A_2, uint A_3, uint A_4, byte A_5)
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		A_0 += this.ᜀ(A_1, A_2, A_3) + A_4 + 1859775393U;
		A_0 = this.ᜀ(A_0, A_5);
	}

	// Token: 0x06002751 RID: 10065 RVA: 0x001E0E70 File Offset: 0x001DFE70
	private void ᜀ(byte[] A_0, uint[] A_1)
	{
		for (;;)
		{
			int num = 0;
			int num2 = 0;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				int num3 = 0;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_0054;
					case 1:
						goto IL_0054;
					case 2:
						return;
					case 3:
						if (num2 >= A_0.Length)
						{
							num3 = 2;
							continue;
						}
						A_0[num2] = (byte)A_1[num];
						A_0[num2 + 1] = (byte)(A_1[num] >> 8);
						A_0[num2 + 2] = (byte)(A_1[num] >> 16);
						A_0[num2 + 3] = (byte)(A_1[num] >> 24);
						num++;
						num2 += 4;
						num3 = 1;
						continue;
					}
					break;
					IL_0054:
					num3 = 3;
				}
				break;
			}
			}
		}
	}

	// Token: 0x06002752 RID: 10066 RVA: 0x001E0F28 File Offset: 0x001DFF28
	private void ᜁ(uint[] A_0, byte[] A_1, int A_2)
	{
		for (;;)
		{
			int num = 0;
			int num2 = A_2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			default:
			{
				if (false)
				{
				}
				if (true)
				{
				}
				int num3 = 1;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_0054;
					case 1:
						goto IL_0054;
					case 2:
						return;
					case 3:
						if (num >= A_0.Length)
						{
							num3 = 2;
							continue;
						}
						A_0[num] = (uint)((int)A_1[num2] | ((int)A_1[num2 + 1] << 8) | ((int)A_1[num2 + 2] << 16) | ((int)A_1[num2 + 3] << 24));
						num++;
						num2 += 4;
						num3 = 0;
						continue;
					}
					break;
					IL_0054:
					num3 = 3;
				}
				break;
			}
			}
		}
	}

	// Token: 0x06002753 RID: 10067 RVA: 0x001E0FD8 File Offset: 0x001DFFD8
	private void ᜀ(uint[] A_0, byte[] A_1, int A_2)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		uint num = A_0[0];
		uint num2 = A_0[1];
		uint num3 = A_0[2];
		uint num4 = A_0[3];
		this.ᜁ(this.ᜐ, A_1, A_2);
		this.ᜂ(ref num, num2, num3, num4, this.ᜐ[0], 3);
		this.ᜂ(ref num4, num, num2, num3, this.ᜐ[1], 7);
		this.ᜂ(ref num3, num4, num, num2, this.ᜐ[2], 11);
		this.ᜂ(ref num2, num3, num4, num, this.ᜐ[3], 19);
		this.ᜂ(ref num, num2, num3, num4, this.ᜐ[4], 3);
		this.ᜂ(ref num4, num, num2, num3, this.ᜐ[5], 7);
		this.ᜂ(ref num3, num4, num, num2, this.ᜐ[6], 11);
		this.ᜂ(ref num2, num3, num4, num, this.ᜐ[7], 19);
		this.ᜂ(ref num, num2, num3, num4, this.ᜐ[8], 3);
		this.ᜂ(ref num4, num, num2, num3, this.ᜐ[9], 7);
		this.ᜂ(ref num3, num4, num, num2, this.ᜐ[10], 11);
		this.ᜂ(ref num2, num3, num4, num, this.ᜐ[11], 19);
		this.ᜂ(ref num, num2, num3, num4, this.ᜐ[12], 3);
		this.ᜂ(ref num4, num, num2, num3, this.ᜐ[13], 7);
		this.ᜂ(ref num3, num4, num, num2, this.ᜐ[14], 11);
		this.ᜂ(ref num2, num3, num4, num, this.ᜐ[15], 19);
		this.ᜁ(ref num, num2, num3, num4, this.ᜐ[0], 3);
		this.ᜁ(ref num4, num, num2, num3, this.ᜐ[4], 5);
		this.ᜁ(ref num3, num4, num, num2, this.ᜐ[8], 9);
		this.ᜁ(ref num2, num3, num4, num, this.ᜐ[12], 13);
		this.ᜁ(ref num, num2, num3, num4, this.ᜐ[1], 3);
		this.ᜁ(ref num4, num, num2, num3, this.ᜐ[5], 5);
		this.ᜁ(ref num3, num4, num, num2, this.ᜐ[9], 9);
		this.ᜁ(ref num2, num3, num4, num, this.ᜐ[13], 13);
		this.ᜁ(ref num, num2, num3, num4, this.ᜐ[2], 3);
		this.ᜁ(ref num4, num, num2, num3, this.ᜐ[6], 5);
		this.ᜁ(ref num3, num4, num, num2, this.ᜐ[10], 9);
		this.ᜁ(ref num2, num3, num4, num, this.ᜐ[14], 13);
		this.ᜁ(ref num, num2, num3, num4, this.ᜐ[3], 3);
		this.ᜁ(ref num4, num, num2, num3, this.ᜐ[7], 5);
		this.ᜁ(ref num3, num4, num, num2, this.ᜐ[11], 9);
		this.ᜁ(ref num2, num3, num4, num, this.ᜐ[15], 13);
		this.ᜀ(ref num, num2, num3, num4, this.ᜐ[0], 3);
		this.ᜀ(ref num4, num, num2, num3, this.ᜐ[8], 9);
		this.ᜀ(ref num3, num4, num, num2, this.ᜐ[4], 11);
		this.ᜀ(ref num2, num3, num4, num, this.ᜐ[12], 15);
		this.ᜀ(ref num, num2, num3, num4, this.ᜐ[2], 3);
		this.ᜀ(ref num4, num, num2, num3, this.ᜐ[10], 9);
		this.ᜀ(ref num3, num4, num, num2, this.ᜐ[6], 11);
		this.ᜀ(ref num2, num3, num4, num, this.ᜐ[14], 15);
		this.ᜀ(ref num, num2, num3, num4, this.ᜐ[1], 3);
		this.ᜀ(ref num4, num, num2, num3, this.ᜐ[9], 9);
		this.ᜀ(ref num3, num4, num, num2, this.ᜐ[5], 11);
		this.ᜀ(ref num2, num3, num4, num, this.ᜐ[13], 15);
		this.ᜀ(ref num, num2, num3, num4, this.ᜐ[3], 3);
		this.ᜀ(ref num4, num, num2, num3, this.ᜐ[11], 9);
		this.ᜀ(ref num3, num4, num, num2, this.ᜐ[7], 11);
		this.ᜀ(ref num2, num3, num4, num, this.ᜐ[15], 15);
		A_0[0] += num;
		A_0[1] += num2;
		A_0[2] += num3;
		A_0[3] += num4;
	}

	// Token: 0x04001F7F RID: 8063
	private const byte ᜀ = 3;

	// Token: 0x04001F80 RID: 8064
	private const byte ᜁ = 7;

	// Token: 0x04001F81 RID: 8065
	private const byte ᜂ = 11;

	// Token: 0x04001F82 RID: 8066
	private const byte ᜃ = 19;

	// Token: 0x04001F83 RID: 8067
	private const byte ᜄ = 3;

	// Token: 0x04001F84 RID: 8068
	private const byte ᜅ = 5;

	// Token: 0x04001F85 RID: 8069
	private const byte ᜆ = 9;

	// Token: 0x04001F86 RID: 8070
	private const byte ᜇ = 13;

	// Token: 0x04001F87 RID: 8071
	private const byte ᜈ = 3;

	// Token: 0x04001F88 RID: 8072
	private const byte ᜉ = 9;

	// Token: 0x04001F89 RID: 8073
	private const byte ᜊ = 11;

	// Token: 0x04001F8A RID: 8074
	private const byte ᜋ = 15;

	// Token: 0x04001F8B RID: 8075
	private readonly byte[] ᜌ;

	// Token: 0x04001F8C RID: 8076
	private readonly uint[] ᜍ;

	// Token: 0x04001F8D RID: 8077
	private readonly byte[] ᜎ;

	// Token: 0x04001F8E RID: 8078
	private readonly uint[] ᜏ;

	// Token: 0x04001F8F RID: 8079
	private readonly uint[] ᜐ;
}
