using System;
using System.IO;
using System.Runtime.CompilerServices;
using Spire.Pdf.General.Paper.Drawing.Images;

// Token: 0x02000900 RID: 2304
internal class spr\u2613
{
	// Token: 0x06004701 RID: 18177 RVA: 0x00387210 File Offset: 0x00386210
	public spr\u2613()
	{
		this.ᜍ = 1;
	}

	// Token: 0x06004702 RID: 18178 RVA: 0x0038722C File Offset: 0x0038622C
	[CompilerGenerated]
	public bool ᜑ()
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
		return this.ᜢ;
	}

	// Token: 0x06004703 RID: 18179 RVA: 0x00387270 File Offset: 0x00386270
	[CompilerGenerated]
	public void ᜀ(bool A_0)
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
		this.ᜢ = A_0;
	}

	// Token: 0x06004704 RID: 18180 RVA: 0x003872B4 File Offset: 0x003862B4
	[CompilerGenerated]
	public bool \u1713()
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
		return this.ᜣ;
	}

	// Token: 0x06004705 RID: 18181 RVA: 0x003872F8 File Offset: 0x003862F8
	[CompilerGenerated]
	public void ᜁ(bool A_0)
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
		this.ᜣ = A_0;
	}

	// Token: 0x06004706 RID: 18182 RVA: 0x0038733C File Offset: 0x0038633C
	[CompilerGenerated]
	public CcittAlignment \u1712()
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
		return this.ᜤ;
	}

	// Token: 0x06004707 RID: 18183 RVA: 0x00387380 File Offset: 0x00386380
	[CompilerGenerated]
	public void ᜀ(CcittAlignment A_0)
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
		this.ᜤ = A_0;
	}

	// Token: 0x06004708 RID: 18184 RVA: 0x003873C4 File Offset: 0x003863C4
	private bool ᜐ()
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
		return (this.\u1713 & CcittGroup3Opt.Encoding2D) != (CcittGroup3Opt)0;
	}

	// Token: 0x06004709 RID: 18185 RVA: 0x00387410 File Offset: 0x00386410
	public void ᜀ(byte[] A_0, CcittCompression A_1, float A_2, int A_3, Stream A_4)
	{
		for (;;)
		{
			this.\u1718 = A_4;
			this.ᜡ = A_2;
			this.\u1714 = A_3;
			this.ᜀ(A_1);
			this.ᜋ();
			this.ᜏ();
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.\u1712)
					{
						num = 3;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00AD;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						this.ᜁ(A_0, 0, A_0.Length);
						num = 1;
						continue;
					}
					break;
				case 1:
					goto IL_00A0;
				case 2:
					goto IL_00B8;
				case 3:
					this.ᜀ(A_0, 0, A_0.Length);
					goto IL_00AD;
				}
				break;
				IL_00AD:
				num = 2;
			}
		}
		IL_00A0:
		IL_00B8:
		this.ᜎ();
		this.ᜍ();
	}

	// Token: 0x0600470A RID: 18186 RVA: 0x003874E4 File Offset: 0x003864E4
	private void ᜀ(CcittCompression A_0)
	{
		for (;;)
		{
			this.ᜠ = A_0;
			CcittCompression ccittCompression = this.ᜠ;
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						goto IL_0090;
					}
					break;
				case 2:
					if (ccittCompression != CcittCompression.CcittRleW)
					{
						num = 1;
						continue;
					}
					goto IL_0054;
				case 3:
					if (true)
					{
					}
					switch (ccittCompression)
					{
					case CcittCompression.CcittRle:
						goto IL_005B;
					case CcittCompression.CcittFax3:
						goto IL_00A2;
					case CcittCompression.CcittFax4:
						goto IL_00AA;
					default:
						num = 0;
						continue;
					}
					break;
				}
				break;
			}
		}
		IL_0054:
		this.ᜂ();
		return;
		IL_005B:
		this.ᜃ();
		return;
		IL_0090:
		if (false)
		{
		}
		return;
		IL_00A2:
		this.ᜇ();
		return;
		IL_00AA:
		this.ᜁ();
	}

	// Token: 0x0600470B RID: 18187 RVA: 0x003875A4 File Offset: 0x003865A4
	private void ᜏ()
	{
		for (;;)
		{
			this.ᜎ = 8;
			this.ᜐ = 0;
			this.ᜑ = spr\u2613.Fax3Encoder.UseFax1DEncoder;
			int num = 7;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00D4;
				case 1:
					num = 5;
					continue;
				case 2:
					if (true)
					{
					}
					goto IL_0075;
				case 3:
					Array.Clear(this.\u171D, 0, this.\u171D.Length);
					num = 2;
					continue;
				case 4:
					goto IL_0126;
				case 5:
					this.\u1716 = ((this.ᜡ > 150f) ? 4 : 2);
					this.\u1715 = this.\u1716 - 1;
					num = 4;
					continue;
				case 6:
					if (this.ᜐ())
					{
						num = 1;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D4;
					default:
						if (false)
						{
						}
						this.\u1716 = 0;
						this.\u1715 = 0;
						num = 0;
						continue;
					}
					break;
				case 7:
					if (this.\u171D != null)
					{
						num = 3;
						continue;
					}
					goto IL_0075;
				}
				break;
				IL_0075:
				num = 6;
			}
		}
		IL_00D4:
		IL_0126:
		this.ᜀ(null, -1);
	}

	// Token: 0x0600470C RID: 18188 RVA: 0x003876E4 File Offset: 0x003866E4
	private void ᜎ()
	{
		for (;;)
		{
			if (true)
			{
			}
			if (this.\u1712)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0039;
			}
		}
		this.ᜀ();
		return;
		IL_0039:
		if (false)
		{
		}
		this.ᜈ();
	}

	// Token: 0x0600470D RID: 18189 RVA: 0x00387738 File Offset: 0x00386738
	private void ᜍ()
	{
		switch (0)
		{
		default:
		{
			int num = 4;
			for (;;)
			{
				int num2;
				int num3;
				int num4;
				int num5;
				switch (num)
				{
				case 0:
					num2 = 1;
					num3 = 12;
					num = 5;
					continue;
				case 1:
					goto IL_016A;
				case 2:
				{
					bool flag;
					if (!flag)
					{
						num = 12;
						continue;
					}
					num = 11;
					continue;
				}
				case 3:
				{
					bool flag = (num2 << 1 != 0) | (this.ᜑ == spr\u2613.Fax3Encoder.UseFax1DEncoder);
					num = 2;
					continue;
				}
				case 5:
					if (this.ᜐ())
					{
						num = 3;
						continue;
					}
					goto IL_007A;
				case 6:
					if (num4 >= 6)
					{
						num = 10;
						continue;
					}
					this.ᜀ(num2, num3);
					num4++;
					num = 1;
					continue;
				case 7:
					num5 = 0;
					goto IL_00D7;
				case 8:
					if (this.\u171B >= 0)
					{
						num = 9;
						continue;
					}
					return;
				case 9:
					this.ᜆ();
					num = 14;
					continue;
				case 10:
					goto IL_0188;
				case 11:
					num5 = 1;
					goto IL_00D7;
				case 12:
					if (true)
					{
					}
					num = 7;
					continue;
				case 13:
					goto IL_016A;
				case 14:
					return;
				case 15:
					goto IL_012A;
				case 16:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0188;
					default:
						if (false)
						{
						}
						goto IL_007A;
					}
					break;
				}
				if (!this.ᜑ())
				{
					num = 0;
					continue;
				}
				goto IL_012A;
				IL_007A:
				num4 = 0;
				num = 13;
				continue;
				IL_00D7:
				num2 = num5;
				num3++;
				num = 16;
				continue;
				IL_012A:
				num = 8;
				continue;
				IL_016A:
				num = 6;
				continue;
				IL_0188:
				this.ᜅ();
				num = 15;
			}
			return;
		}
		}
	}

	// Token: 0x0600470E RID: 18190 RVA: 0x00387918 File Offset: 0x00386918
	private static bool ᜂ(int A_0)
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
		return A_0 % 4 == 0;
	}

	// Token: 0x0600470F RID: 18191 RVA: 0x0038795C File Offset: 0x0038695C
	private static bool ᜁ(int A_0)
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
		return A_0 % 2 == 0;
	}

	// Token: 0x06004710 RID: 18192 RVA: 0x003879A0 File Offset: 0x003869A0
	private static int ᜁ(byte[] A_0, int A_1, int A_2, int A_3)
	{
		switch (0)
		{
		default:
		{
			int num;
			int num4;
			for (;;)
			{
				num = A_1 + (A_2 >> 3);
				int num2 = A_3 - A_2;
				int num3 = A_2 & 7;
				num4 = 0;
				int num5 = 30;
				for (;;)
				{
					switch (num5)
					{
					case 0:
						if (spr\u2613.ᜂ(num))
						{
							num5 = 40;
							continue;
						}
						num5 = 21;
						continue;
					case 1:
						goto IL_01FE;
					case 2:
						num5 = 42;
						continue;
					case 3:
						goto IL_0364;
					case 4:
						if (num2 < 8)
						{
							num5 = 35;
							continue;
						}
						num5 = 37;
						continue;
					case 5:
						goto IL_03DB;
					case 6:
						if (num3 != 0)
						{
							num5 = 33;
							continue;
						}
						goto IL_01A8;
					case 7:
						goto IL_0364;
					case 8:
					{
						int num6;
						if (A_0[num + num6] != 0)
						{
							num5 = 24;
							continue;
						}
						num6++;
						num5 = 5;
						continue;
					}
					case 9:
						goto IL_0142;
					case 10:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02EB;
						default:
							if (false)
							{
							}
							num5 = 6;
							continue;
						}
						break;
					case 11:
						goto IL_023F;
					case 12:
						if (num4 > 8 - num3)
						{
							num5 = 14;
							continue;
						}
						goto IL_0428;
					case 13:
						goto IL_01FE;
					case 14:
						num4 = 8 - num3;
						num5 = 34;
						continue;
					case 15:
						if (num2 >= 64)
						{
							num5 = 19;
							continue;
						}
						goto IL_0244;
					case 16:
						return num4;
					case 17:
						if (num2 > 0)
						{
							num5 = 38;
							continue;
						}
						return num4;
					case 18:
						goto IL_0420;
					case 19:
						num5 = 7;
						continue;
					case 20:
						num4 += ((num3 > num2) ? num2 : num3);
						num5 = 41;
						continue;
					case 21:
						if (A_0[num] != 0)
						{
							num5 = 11;
							continue;
						}
						num4 += 8;
						num2 -= 8;
						num++;
						num5 = 3;
						continue;
					case 22:
						if (num4 > num2)
						{
							num5 = 31;
							continue;
						}
						goto IL_0142;
					case 23:
						goto IL_03DB;
					case 24:
					{
						bool flag = false;
						goto IL_02EB;
					}
					case 25:
						if (num3 + num4 < 8)
						{
							num5 = 16;
							continue;
						}
						num2 -= num4;
						num++;
						num5 = 27;
						continue;
					case 26:
						goto IL_030F;
					case 27:
						goto IL_01A8;
					case 28:
					{
						if (num2 < 32)
						{
							num5 = 2;
							continue;
						}
						bool flag = true;
						int num6 = 0;
						num5 = 23;
						continue;
					}
					case 29:
					{
						bool flag;
						if (flag)
						{
							num5 = 43;
							continue;
						}
						goto IL_0244;
					}
					case 30:
						if (num2 > 0)
						{
							num5 = 10;
							continue;
						}
						goto IL_01A8;
					case 31:
						num4 = num2;
						num5 = 9;
						continue;
					case 32:
					{
						int num6;
						if (num6 >= 4)
						{
							num5 = 1;
							continue;
						}
						num5 = 8;
						continue;
					}
					case 33:
						num4 = (int)spr\u2613.ᜌ[((int)A_0[num] << num3) & 255];
						num5 = 12;
						continue;
					case 34:
						goto IL_0428;
					case 35:
						num5 = 17;
						continue;
					case 36:
						goto IL_0244;
					case 37:
						if (A_0[num] != 0)
						{
							num5 = 18;
							continue;
						}
						if (true)
						{
						}
						num4 += 8;
						num2 -= 8;
						num++;
						num5 = 36;
						continue;
					case 38:
						num3 = (int)spr\u2613.ᜌ[(int)A_0[num]];
						num5 = 20;
						continue;
					case 39:
						goto IL_030F;
					case 40:
						num5 = 39;
						continue;
					case 41:
						goto IL_03CA;
					case 42:
						goto IL_0244;
					case 43:
						num4 += 32;
						num2 -= 32;
						num += 4;
						num5 = 26;
						continue;
					}
					break;
					IL_0142:
					num5 = 25;
					continue;
					IL_01A8:
					num5 = 15;
					continue;
					IL_01FE:
					num5 = 29;
					continue;
					IL_0244:
					num5 = 4;
					continue;
					IL_02EB:
					num5 = 13;
					continue;
					IL_030F:
					num5 = 28;
					continue;
					IL_0364:
					num5 = 0;
					continue;
					IL_03DB:
					num5 = 32;
					continue;
					IL_0428:
					num5 = 22;
				}
			}
			return num4;
			IL_023F:
			return num4 + (int)spr\u2613.ᜌ[(int)A_0[num]];
			IL_03CA:
			return num4;
			IL_0420:
			return num4 + (int)spr\u2613.ᜌ[(int)A_0[num]];
		}
		}
	}

	// Token: 0x06004711 RID: 18193 RVA: 0x00387E34 File Offset: 0x00386E34
	private static int ᜀ(byte[] A_0, int A_1, int A_2, int A_3)
	{
		switch (0)
		{
		default:
		{
			int num;
			int num3;
			for (;;)
			{
				num = A_1 + (A_2 >> 3);
				int num2 = A_2 & 7;
				num3 = 0;
				int num4 = A_3 - A_2;
				int num5 = 30;
				for (;;)
				{
					switch (num5)
					{
					case 0:
						num3 += 32;
						num4 -= 32;
						num += 4;
						num5 = 19;
						continue;
					case 1:
						if (num4 >= 64)
						{
							num5 = 5;
							continue;
						}
						goto IL_0251;
					case 2:
						num3 = (int)spr\u2613.ᜉ[((int)A_0[num] << num2) & 255];
						num5 = 17;
						continue;
					case 3:
						num3 = 8 - num2;
						num5 = 32;
						continue;
					case 4:
						num3 += ((num2 > num4) ? num4 : num2);
						num5 = 20;
						continue;
					case 5:
						num5 = 16;
						continue;
					case 6:
						goto IL_0206;
					case 7:
						if (num3 > num4)
						{
							num5 = 25;
							continue;
						}
						goto IL_014A;
					case 8:
						goto IL_0251;
					case 9:
					{
						int num6;
						if (A_0[num + num6] != 255)
						{
							num5 = 10;
							continue;
						}
						num6++;
						num5 = 31;
						continue;
					}
					case 10:
					{
						bool flag = false;
						goto IL_02F3;
					}
					case 11:
						goto IL_01B0;
					case 12:
					{
						bool flag;
						if (flag)
						{
							num5 = 0;
							continue;
						}
						goto IL_0251;
					}
					case 13:
						num5 = 41;
						continue;
					case 14:
						if (num4 < 8)
						{
							num5 = 13;
							continue;
						}
						num5 = 27;
						continue;
					case 15:
						if (num2 != 0)
						{
							num5 = 2;
							continue;
						}
						goto IL_01B0;
					case 16:
						goto IL_0371;
					case 17:
						if (num3 > 8 - num2)
						{
							num5 = 3;
							continue;
						}
						goto IL_043A;
					case 18:
					{
						int num6;
						if (num6 >= 4)
						{
							num5 = 21;
							continue;
						}
						num5 = 9;
						continue;
					}
					case 19:
						goto IL_0317;
					case 20:
						goto IL_03D7;
					case 21:
						goto IL_0206;
					case 22:
						return num3;
					case 23:
						if (num2 + num3 < 8)
						{
							num5 = 22;
							continue;
						}
						num4 -= num3;
						num++;
						num5 = 11;
						continue;
					case 24:
						goto IL_0317;
					case 25:
						num3 = num4;
						num5 = 39;
						continue;
					case 26:
						goto IL_024C;
					case 27:
						if (A_0[num] != 255)
						{
							num5 = 29;
							continue;
						}
						num3 += 8;
						num4 -= 8;
						num++;
						num5 = 8;
						continue;
					case 28:
						num5 = 24;
						continue;
					case 29:
						goto IL_0432;
					case 30:
						if (true)
						{
						}
						if (num4 > 0)
						{
							num5 = 38;
							continue;
						}
						goto IL_01B0;
					case 31:
						goto IL_03E8;
					case 32:
						goto IL_043A;
					case 33:
						goto IL_0371;
					case 34:
						if (spr\u2613.ᜂ(num))
						{
							num5 = 28;
							continue;
						}
						num5 = 43;
						continue;
					case 35:
						goto IL_03E8;
					case 36:
					{
						if (num4 < 32)
						{
							num5 = 37;
							continue;
						}
						bool flag = true;
						int num6 = 0;
						num5 = 35;
						continue;
					}
					case 37:
						num5 = 40;
						continue;
					case 38:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02F3;
						default:
							if (false)
							{
							}
							num5 = 15;
							continue;
						}
						break;
					case 39:
						goto IL_014A;
					case 40:
						goto IL_0251;
					case 41:
						if (num4 > 0)
						{
							num5 = 42;
							continue;
						}
						return num3;
					case 42:
						num2 = (int)spr\u2613.ᜉ[(int)A_0[num]];
						num5 = 4;
						continue;
					case 43:
						if (A_0[num] != 255)
						{
							num5 = 26;
							continue;
						}
						num3 += 8;
						num4 -= 8;
						num++;
						num5 = 33;
						continue;
					}
					break;
					IL_014A:
					num5 = 23;
					continue;
					IL_01B0:
					num5 = 1;
					continue;
					IL_0206:
					num5 = 12;
					continue;
					IL_0251:
					num5 = 14;
					continue;
					IL_02F3:
					num5 = 6;
					continue;
					IL_0317:
					num5 = 36;
					continue;
					IL_0371:
					num5 = 34;
					continue;
					IL_03E8:
					num5 = 18;
					continue;
					IL_043A:
					num5 = 7;
				}
			}
			return num3;
			IL_024C:
			return num3 + (int)spr\u2613.ᜉ[(int)A_0[num]];
			IL_03D7:
			return num3;
			IL_0432:
			return num3 + (int)spr\u2613.ᜉ[(int)A_0[num]];
		}
		}
	}

	// Token: 0x06004712 RID: 18194 RVA: 0x003882D8 File Offset: 0x003872D8
	private static int ᜁ(byte[] A_0, int A_1, int A_2, int A_3, int A_4)
	{
		while (A_4 == 0)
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
				return A_2 + spr\u2613.ᜁ(A_0, A_1, A_2, A_3);
			}
		}
		return A_2 + spr\u2613.ᜀ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x06004713 RID: 18195 RVA: 0x00388330 File Offset: 0x00387330
	private static int ᜀ(byte[] A_0, int A_1, int A_2, int A_3, int A_4)
	{
		if (A_2 >= A_3)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				return A_3;
			}
		}
		if (true)
		{
		}
		return spr\u2613.ᜁ(A_0, A_1, A_2, A_3, A_4);
	}

	// Token: 0x06004714 RID: 18196 RVA: 0x00388380 File Offset: 0x00387380
	private static int ᜃ(int A_0, int A_1)
	{
		long num = ((long)A_0 + ((long)A_1 - 1L)) / (long)A_1;
		if (num <= 2147483647L)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				return (int)num;
			}
		}
		return 0;
	}

	// Token: 0x06004715 RID: 18197 RVA: 0x003883D8 File Offset: 0x003873D8
	private static int ᜂ(int A_0, int A_1)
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
		return spr\u2613.ᜃ(A_0, A_1) * A_1;
	}

	// Token: 0x06004716 RID: 18198 RVA: 0x0038841C File Offset: 0x0038741C
	private int ᜌ()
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
		return spr\u2613.ᜀ(spr\u2613.ᜁ(this.\u1714, this.ᜍ));
	}

	// Token: 0x06004717 RID: 18199 RVA: 0x00388470 File Offset: 0x00387470
	private static int ᜀ(int A_0)
	{
		if ((A_0 & 7) != 0)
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
				return (A_0 >> 3) + 1;
			}
		}
		return A_0 >> 3;
	}

	// Token: 0x06004718 RID: 18200 RVA: 0x003884BC File Offset: 0x003874BC
	private static int ᜁ(int A_0, int A_1)
	{
		int num;
		for (;;)
		{
			num = A_0 * A_1;
			int num2 = 2;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					num2 = 3;
					continue;
				case 1:
					return num;
				case 2:
					if (A_1 != 0)
					{
						goto IL_003D;
					}
					return num;
				case 3:
					if (num / A_1 != A_0)
					{
						num2 = 4;
						continue;
					}
					return num;
				case 4:
					num = 0;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_003D;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				}
				break;
				IL_003D:
				num2 = 0;
			}
		}
		return num;
	}

	// Token: 0x06004719 RID: 18201 RVA: 0x00388554 File Offset: 0x00387554
	private void ᜋ()
	{
		switch (0)
		{
		default:
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0171:
				num = 12;
				break;
			default:
				if (false)
				{
				}
				goto IL_007B;
			}
			int num2;
			long num3;
			int u;
			for (;;)
			{
				IL_002C:
				bool flag;
				bool flag2;
				switch (num)
				{
				case 0:
					if (this.ᜠ == CcittCompression.CcittFax3)
					{
						num = 1;
						continue;
					}
					goto IL_01D2;
				case 1:
					this.ᜐ();
					num = 15;
					continue;
				case 2:
					if ((this.\u1713 & CcittGroup3Opt.Encoding2D) == (CcittGroup3Opt)0)
					{
						num = 14;
						continue;
					}
					num = 4;
					continue;
				case 3:
					if (flag)
					{
						num = 13;
						continue;
					}
					goto IL_0216;
				case 4:
					flag2 = true;
					goto IL_019D;
				case 5:
					if (num2 != 0)
					{
						num = 16;
						continue;
					}
					return;
				case 6:
					if (num3 > 2147483647L)
					{
						num = 11;
						continue;
					}
					goto IL_016D;
				case 7:
					goto IL_0111;
				case 8:
					if (flag)
					{
						if (true)
						{
						}
						num = 17;
						continue;
					}
					goto IL_012D;
				case 9:
					if ((long)num2 * 2L > 2147483647L)
					{
						num = 7;
						continue;
					}
					num = 0;
					continue;
				case 10:
					flag2 = this.ᜠ == CcittCompression.CcittFax4;
					goto IL_019D;
				case 11:
					return;
				case 12:
					goto IL_012D;
				case 13:
					goto IL_01ED;
				case 14:
					num = 10;
					continue;
				case 15:
					goto IL_01D2;
				case 16:
					num = 9;
					continue;
				case 17:
					num3 = (long)num2 * 2L;
					num = 6;
					continue;
				}
				goto IL_007B;
				IL_012D:
				num = 5;
				continue;
				IL_019D:
				flag = flag2;
				num2 = spr\u2613.ᜂ(u, 32);
				num = 8;
				continue;
				IL_01D2:
				num = 3;
			}
			return;
			IL_0111:
			return;
			IL_016D:
			num2 = (int)num3;
			goto IL_0171;
			IL_01ED:
			int num4;
			this.\u171D = new byte[num4 + 1];
			return;
			IL_0216:
			this.\u171D = null;
			return;
			IL_007B:
			num4 = this.ᜌ();
			u = this.\u1714;
			this.\u171E = num4;
			this.ᜟ = u;
			num = 2;
			goto IL_002C;
		}
		}
	}

	// Token: 0x0600471A RID: 18202 RVA: 0x00388780 File Offset: 0x00387780
	private void ᜀ(byte[] A_0, int A_1)
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_005A;
			case 1:
				A_1 = 8192;
				num = 0;
				continue;
			case 2:
				if (A_1 < 8192)
				{
					num = 1;
					continue;
				}
				goto IL_005A;
			case 3:
				goto IL_0042;
			case 5:
				A_0 = new byte[A_1];
				num = 8;
				continue;
			case 6:
				if (A_0 == null)
				{
					num = 5;
					continue;
				}
				goto IL_00D6;
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num = 2;
					continue;
				}
				break;
			case 8:
				goto IL_00C0;
			}
			if (A_1 == -1)
			{
				num = 7;
				continue;
			}
			IL_0042:
			num = 6;
			continue;
			IL_005A:
			A_0 = null;
			num = 3;
		}
		IL_00C0:
		IL_00D6:
		if (true)
		{
		}
		this.\u1719 = A_0;
		this.\u171A = A_1;
		this.\u171B = 0;
		this.\u171C = 0;
	}

	// Token: 0x0600471B RID: 18203 RVA: 0x00388888 File Offset: 0x00387888
	private void ᜊ()
	{
		for (;;)
		{
			int num = 0;
			int num2 = 12;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					num2 = 6;
					continue;
				case 1:
					if (num >= this.ᜟ)
					{
						goto IL_00DC;
					}
					goto IL_010C;
				case 2:
					this.ᜅ();
					num2 = 9;
					continue;
				case 3:
					if (this.\u1712() == CcittAlignment.Word)
					{
						num2 = 10;
						continue;
					}
					return;
				case 4:
					if (true)
					{
					}
					this.ᜅ();
					num2 = 7;
					continue;
				case 5:
					if (this.\u1712() != CcittAlignment.No)
					{
						num2 = 0;
						continue;
					}
					return;
				case 6:
					if (this.ᜎ != 8)
					{
						num2 = 4;
						continue;
					}
					goto IL_0053;
				case 7:
					goto IL_0053;
				case 8:
					if (!spr\u2613.ᜁ(this.\u171C))
					{
						num2 = 2;
						continue;
					}
					return;
				case 9:
					return;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00DC;
					default:
						if (false)
						{
						}
						num2 = 8;
						continue;
					}
					break;
				case 11:
					num3 = spr\u2613.ᜀ(this.ᜏ, this.\u1717, num, this.ᜟ);
					this.ᜀ(num3, true);
					num += num3;
					num2 = 1;
					continue;
				case 12:
					goto IL_010C;
				case 13:
					goto IL_01AC;
				case 14:
					if (num < this.ᜟ)
					{
						num2 = 11;
						continue;
					}
					goto IL_01AC;
				}
				break;
				IL_0053:
				num2 = 3;
				continue;
				IL_00DC:
				num2 = 13;
				continue;
				IL_010C:
				num3 = spr\u2613.ᜁ(this.ᜏ, this.\u1717, num, this.ᜟ);
				this.ᜀ(num3, false);
				num += num3;
				num2 = 14;
				continue;
				IL_01AC:
				num2 = 5;
			}
		}
	}

	// Token: 0x0600471C RID: 18204 RVA: 0x00388A64 File Offset: 0x00387A64
	private void ᜉ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 0;
				int num2 = 16;
				for (;;)
				{
					int num4;
					int num5;
					int num6;
					int num7;
					int num8;
					int num9;
					switch (num2)
					{
					case 0:
						goto IL_00CC;
					case 1:
					{
						int num3;
						if (-3 <= num3)
						{
							if (true)
							{
							}
							num2 = 25;
							continue;
						}
						goto IL_0217;
					}
					case 2:
						num2 = 5;
						continue;
					case 3:
						if (num + num4 != 0)
						{
							num2 = 2;
							continue;
						}
						goto IL_01F1;
					case 4:
						return;
					case 5:
						goto IL_02D9;
					case 6:
						num5 = 0;
						goto IL_0315;
					case 7:
						if (num >= this.ᜟ)
						{
							num2 = 4;
							continue;
						}
						num4 = spr\u2613.ᜁ(this.ᜏ, this.\u1717, num, this.ᜟ, spr\u2613.ᜂ(this.ᜏ, this.\u1717, num));
						num6 = spr\u2613.ᜂ(this.ᜏ, this.\u1717, num);
						num2 = 9;
						continue;
					case 8:
						goto IL_01F1;
					case 9:
						if (num6 == 0)
						{
							num2 = 26;
							continue;
						}
						num6 = 0;
						num2 = 17;
						continue;
					case 10:
					{
						int num3 = num7 - num4;
						num2 = 1;
						continue;
					}
					case 11:
					{
						int num3;
						if (num3 > 3)
						{
							num2 = 22;
							continue;
						}
						this.ᜀ(spr\u2613.ᜋ[num3 + 3]);
						num = num4;
						num2 = 27;
						continue;
					}
					case 12:
						goto IL_00CC;
					case 13:
						num8 = spr\u2613.ᜁ(this.\u171D, 0, 0, this.ᜟ, 0);
						goto IL_016D;
					case 14:
						goto IL_040B;
					case 15:
						goto IL_0368;
					case 16:
						if (spr\u2613.ᜂ(this.ᜏ, this.\u1717, 0) == 0)
						{
							num2 = 20;
							continue;
						}
						num2 = 6;
						continue;
					case 17:
						goto IL_040B;
					case 18:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02D9;
						default:
							if (false)
							{
							}
							if (num9 >= num4)
							{
								num2 = 10;
								continue;
							}
							this.ᜀ(spr\u2613.ᜊ);
							num = num9;
							num2 = 28;
							continue;
						}
						break;
					case 19:
						num2 = 13;
						continue;
					case 20:
						num2 = 21;
						continue;
					case 21:
						num5 = spr\u2613.ᜁ(this.ᜏ, this.\u1717, 0, this.ᜟ, 0);
						goto IL_0315;
					case 22:
						goto IL_0217;
					case 23:
						goto IL_0368;
					case 24:
						if (spr\u2613.ᜂ(this.\u171D, 0, 0) == 0)
						{
							num2 = 19;
							continue;
						}
						num2 = 29;
						continue;
					case 25:
						num2 = 11;
						continue;
					case 26:
						num6 = 1;
						num2 = 14;
						continue;
					case 27:
						goto IL_039E;
					case 28:
						goto IL_039E;
					case 29:
						num8 = 0;
						goto IL_016D;
					case 30:
						goto IL_039E;
					}
					break;
					IL_00CC:
					num9 = spr\u2613.ᜀ(this.\u171D, 0, num7, this.ᜟ, spr\u2613.ᜂ(this.\u171D, 0, num7));
					num2 = 18;
					continue;
					IL_016D:
					num7 = num8;
					num2 = 12;
					continue;
					IL_02D9:
					if (spr\u2613.ᜂ(this.ᜏ, this.\u1717, num) == 0)
					{
						num2 = 8;
						continue;
					}
					this.ᜀ(num4 - num, true);
					int num10;
					this.ᜀ(num10 - num4, false);
					num2 = 23;
					continue;
					IL_01F1:
					this.ᜀ(num4 - num, false);
					this.ᜀ(num10 - num4, true);
					num2 = 15;
					continue;
					IL_0217:
					num10 = spr\u2613.ᜀ(this.ᜏ, this.\u1717, num4, this.ᜟ, spr\u2613.ᜂ(this.ᜏ, this.\u1717, num4));
					this.ᜀ(spr\u2613.ᜇ);
					num2 = 3;
					continue;
					IL_0315:
					num4 = num5;
					num2 = 24;
					continue;
					IL_0368:
					num = num10;
					num2 = 30;
					continue;
					IL_039E:
					num2 = 7;
					continue;
					IL_040B:
					num7 = spr\u2613.ᜁ(this.\u171D, 0, num, this.ᜟ, num6);
					num7 = spr\u2613.ᜁ(this.\u171D, 0, num7, this.ᜟ, spr\u2613.ᜂ(this.ᜏ, this.\u1717, num));
					num2 = 0;
				}
			}
			return;
		}
	}

	// Token: 0x0600471D RID: 18205 RVA: 0x00388ED4 File Offset: 0x00387ED4
	private static int ᜂ(byte[] A_0, int A_1, int A_2)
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
		return (A_0[Math.Min(A_1 + (A_2 >> 3), A_0.Length - 1)] >> 7 - (A_2 & 7)) & 1;
	}

	// Token: 0x0600471E RID: 18206 RVA: 0x00388F2C File Offset: 0x00387F2C
	private void ᜁ(byte[] A_0, int A_1, int A_2)
	{
		for (;;)
		{
			IL_006C:
			this.ᜏ = A_0;
			this.\u1717 = A_1;
			int num = 8;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					switch (num)
					{
					case 0:
						goto IL_00F8;
					case 1:
						this.ᜊ();
						this.ᜑ = spr\u2613.Fax3Encoder.UseFax2DEncoder;
						num = 2;
						continue;
					case 2:
						goto IL_00B2;
					case 3:
						this.ᜄ();
						num = 14;
						continue;
					case 4:
						if (A_2 <= 0)
						{
							num = 5;
							continue;
						}
						num = 16;
						continue;
					case 5:
						return;
					case 6:
						goto IL_00B2;
					case 7:
						if (this.\u1715 == 0)
						{
							num = 15;
							continue;
						}
						Buffer.BlockCopy(this.ᜏ, this.\u1717, this.\u171D, 0, this.\u171E);
						num = 11;
						continue;
					case 8:
						goto IL_0161;
					case 9:
						if (true)
						{
						}
						goto IL_00F8;
					case 10:
						if (this.ᜐ())
						{
							num = 13;
							continue;
						}
						this.ᜊ();
						num = 9;
						continue;
					case 11:
						goto IL_00F8;
					case 12:
						if (this.ᜑ == spr\u2613.Fax3Encoder.UseFax1DEncoder)
						{
							num = 1;
							continue;
						}
						this.ᜉ();
						this.\u1715--;
						num = 6;
						continue;
					case 13:
						num = 12;
						continue;
					case 14:
						goto IL_00D2;
					case 15:
						this.ᜑ = spr\u2613.Fax3Encoder.UseFax1DEncoder;
						this.\u1715 = this.\u1716 - 1;
						num = 0;
						continue;
					case 16:
						if (!this.\u1713())
						{
							num = 3;
							continue;
						}
						goto IL_00D2;
					case 17:
						goto IL_0161;
					}
					goto IL_006C;
					IL_00B2:
					num = 7;
					break;
					IL_00D2:
					num = 10;
					break;
					IL_00F8:
					this.\u1717 += this.\u171E;
					A_2 -= this.\u171E;
					num = 17;
					break;
					IL_0161:
					num = 4;
					break;
				}
			}
		}
	}

	// Token: 0x0600471F RID: 18207 RVA: 0x00389164 File Offset: 0x00388164
	private void ᜈ()
	{
		int num = 1;
		for (;;)
		{
			if (true)
			{
			}
			switch (num)
			{
			case 0:
				IL_003F:
				this.ᜅ();
				num = 2;
				continue;
			case 2:
				goto IL_0051;
			}
			if (this.ᜎ != 8)
			{
				num = 0;
				continue;
			}
			IL_0051:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_003F;
			default:
				goto IL_0067;
			}
		}
		IL_0067:
		if (false)
		{
		}
	}

	// Token: 0x06004720 RID: 18208 RVA: 0x003891E0 File Offset: 0x003881E0
	private void ᜇ()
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
		this.\u1713 = (CcittGroup3Opt)0;
		this.\u171D = null;
		this.\u1712 = false;
	}

	// Token: 0x06004721 RID: 18209 RVA: 0x00389230 File Offset: 0x00388230
	private void ᜆ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				if (true)
				{
				}
				goto IL_0071;
			case 2:
				IL_0037:
				this.\u1718.Write(this.\u1719, 0, this.\u171B);
				this.\u171B = 0;
				this.\u171C = 0;
				num = 1;
				continue;
			}
			if (this.\u171B > 0)
			{
				num = 2;
				continue;
			}
			IL_0071:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0037;
			default:
				goto IL_0087;
			}
		}
		IL_0087:
		if (false)
		{
		}
	}

	// Token: 0x06004722 RID: 18210 RVA: 0x003892CC File Offset: 0x003882CC
	private void ᜅ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				IL_0044:
				this.ᜆ();
				num = 1;
				continue;
			case 1:
				goto IL_0056;
			}
			if (true)
			{
			}
			if (this.\u171B >= this.\u171A)
			{
				num = 0;
				continue;
			}
			IL_0056:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0044;
			default:
				goto IL_006C;
			}
		}
		IL_006C:
		if (false)
		{
		}
		this.\u1719[this.\u171C] = (byte)this.ᜐ;
		this.\u171C++;
		this.\u171B++;
		this.ᜐ = 0;
		this.ᜎ = 8;
	}

	// Token: 0x06004723 RID: 18211 RVA: 0x0038938C File Offset: 0x0038838C
	private void ᜀ(int A_0, int A_1)
	{
		for (;;)
		{
			IL_0000:
			int num = 6;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						if (this.ᜎ == 0)
						{
							num = 3;
							continue;
						}
						return;
					}
					break;
				case 1:
					this.ᜐ |= (A_0 & spr\u2613.ᜈ[A_1]) << this.ᜎ - A_1;
					this.ᜎ -= A_1;
					num = 0;
					continue;
				case 2:
					if (A_1 <= this.ᜎ)
					{
						num = 1;
						continue;
					}
					this.ᜐ |= A_0 >> A_1 - this.ᜎ;
					A_1 -= this.ᜎ;
					this.ᜅ();
					num = 4;
					continue;
				case 3:
					if (true)
					{
					}
					this.ᜅ();
					num = 5;
					continue;
				case 5:
					return;
				}
				IL_00AC:
				num = 2;
				continue;
				goto IL_00AC;
			}
		}
	}

	// Token: 0x06004724 RID: 18212 RVA: 0x003894B4 File Offset: 0x003884B4
	private void ᜀ(spr\u221D A_0)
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
		this.ᜀ((int)A_0.ᜀ, (int)A_0.ᜁ);
	}

	// Token: 0x06004725 RID: 18213 RVA: 0x00389504 File Offset: 0x00388504
	private void ᜀ(int A_0, bool A_1)
	{
		int num = 5;
		short[] array;
		spr\u221D spr_u221D;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (true)
				{
				}
				array = spr\u2613.ᜅ;
				num = 1;
				continue;
			case 1:
				goto IL_0135;
			case 2:
				goto IL_0054;
			case 3:
				if (A_0 < 2624)
				{
					num = 9;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0158;
				default:
					if (false)
					{
					}
					this.ᜀ((int)spr_u221D.ᜀ, (int)spr_u221D.ᜁ);
					A_0 -= (int)spr_u221D.ᜂ;
					num = 2;
					continue;
				}
				break;
			case 4:
				goto IL_0135;
			case 6:
				goto IL_0054;
			case 7:
				spr_u221D = spr\u221D.ᜀ(array, 63 + (A_0 >> 6));
				this.ᜀ((int)spr_u221D.ᜀ, (int)spr_u221D.ᜁ);
				A_0 -= (int)spr_u221D.ᜂ;
				num = 8;
				continue;
			case 8:
				goto IL_0103;
			case 9:
				num = 10;
				continue;
			case 10:
				if (A_0 >= 64)
				{
					num = 7;
					continue;
				}
				goto IL_0158;
			}
			if (A_1)
			{
				num = 0;
				continue;
			}
			array = spr\u2613.ᜆ;
			num = 4;
			continue;
			IL_0054:
			num = 3;
			continue;
			IL_0135:
			spr_u221D = spr\u221D.ᜀ(array, 103);
			num = 6;
		}
		IL_0103:
		IL_0158:
		spr_u221D = spr\u221D.ᜀ(array, A_0);
		this.ᜀ((int)spr_u221D.ᜀ, (int)spr_u221D.ᜁ);
	}

	// Token: 0x06004726 RID: 18214 RVA: 0x00389688 File Offset: 0x00388688
	private void ᜄ()
	{
		int num = 1;
		int num2;
		int num4;
		for (;;)
		{
			int num3;
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0097;
				default:
					if (false)
					{
					}
					goto IL_0084;
				}
				break;
			case 2:
				goto IL_0084;
			case 3:
				num2 <<= 1;
				num = 9;
				continue;
			case 4:
				goto IL_0124;
			case 5:
				if (true)
				{
				}
				num3 = 4;
				num = 13;
				continue;
			case 6:
				if (num3 > this.ᜎ)
				{
					num = 8;
					continue;
				}
				num3 = this.ᜎ - num3;
				num = 0;
				continue;
			case 7:
				goto IL_0097;
			case 8:
				num3 = this.ᜎ + (8 - num3);
				num = 2;
				continue;
			case 9:
				if (this.ᜑ == spr\u2613.Fax3Encoder.UseFax1DEncoder)
				{
					num = 14;
					continue;
				}
				goto IL_0124;
			case 10:
				num = 6;
				continue;
			case 11:
				if (this.ᜐ())
				{
					num = 3;
					continue;
				}
				goto IL_0185;
			case 12:
				goto IL_0133;
			case 13:
				if (num3 != this.ᜎ)
				{
					num = 10;
					continue;
				}
				goto IL_00FC;
			case 14:
				num2++;
				num = 4;
				continue;
			}
			if ((this.\u1713 & CcittGroup3Opt.Fillbits) != (CcittGroup3Opt)0)
			{
				num = 5;
				continue;
			}
			goto IL_00FC;
			IL_0084:
			this.ᜀ(0, num3);
			num = 7;
			continue;
			IL_00FC:
			num2 = 1;
			num4 = 12;
			num = 11;
			continue;
			IL_0097:
			goto IL_00FC;
			IL_0124:
			num4++;
			num = 12;
		}
		IL_0133:
		IL_0185:
		this.ᜀ(num2, num4);
	}

	// Token: 0x06004727 RID: 18215 RVA: 0x0038982C File Offset: 0x0038882C
	private void ᜃ()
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
		this.ᜇ();
		this.ᜀ(CcittAlignment.Byte);
		this.ᜁ(true);
		this.ᜀ(true);
	}

	// Token: 0x06004728 RID: 18216 RVA: 0x00389884 File Offset: 0x00388884
	private void ᜂ()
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
		this.ᜇ();
		this.ᜀ(CcittAlignment.Word);
		this.ᜁ(true);
		this.ᜀ(true);
	}

	// Token: 0x06004729 RID: 18217 RVA: 0x003898DC File Offset: 0x003888DC
	private void ᜁ()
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
		this.ᜇ();
		this.\u1712 = true;
	}

	// Token: 0x0600472A RID: 18218 RVA: 0x00389924 File Offset: 0x00388924
	private void ᜀ(byte[] A_0, int A_1, int A_2)
	{
		for (;;)
		{
			IL_0018:
			if (true)
			{
			}
			this.ᜏ = A_0;
			this.\u1717 = A_1;
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_005C:
				goto IL_005E;
			default:
				if (false)
				{
				}
				num = 1;
				break;
			}
			for (;;)
			{
				IL_0002:
				switch (num)
				{
				case 0:
					goto IL_00C0;
				case 1:
					goto IL_005C;
				case 2:
					return;
				case 3:
					if (A_2 <= 0)
					{
						num = 2;
						continue;
					}
					this.ᜉ();
					Buffer.BlockCopy(this.ᜏ, this.\u1717, this.\u171D, 0, this.\u171E);
					this.\u1717 += this.\u171E;
					A_2 -= this.\u171E;
					num = 0;
					continue;
				}
				goto IL_0018;
			}
			IL_00C0:
			IL_005E:
			num = 3;
			goto IL_0002;
		}
	}

	// Token: 0x0600472B RID: 18219 RVA: 0x003899F4 File Offset: 0x003889F4
	private void ᜀ()
	{
		for (;;)
		{
			IL_0014:
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_006F:
				this.ᜅ();
				num = 0;
				break;
			default:
				if (false)
				{
				}
				this.ᜀ(1, 12);
				this.ᜀ(1, 12);
				num = 1;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					if (true)
					{
					}
					if (this.ᜎ != 8)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					goto IL_006D;
				}
				goto IL_0014;
			}
			IL_006D:
			goto IL_006F;
		}
	}

	// Token: 0x0600472C RID: 18220 RVA: 0x00389A80 File Offset: 0x00388A80
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u2613()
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
		spr\u2613.ᜅ = new short[]
		{
			10, 55, 0, 3, 2, 1, 2, 3, 2, 2,
			2, 3, 3, 3, 4, 4, 3, 5, 4, 2,
			6, 5, 3, 7, 6, 5, 8, 6, 4, 9,
			7, 4, 10, 7, 5, 11, 7, 7, 12, 8,
			4, 13, 8, 7, 14, 9, 24, 15, 10, 23,
			16, 10, 24, 17, 10, 8, 18, 11, 103, 19,
			11, 104, 20, 11, 108, 21, 11, 55, 22, 11,
			40, 23, 11, 23, 24, 11, 24, 25, 12, 202,
			26, 12, 203, 27, 12, 204, 28, 12, 205, 29,
			12, 104, 30, 12, 105, 31, 12, 106, 32, 12,
			107, 33, 12, 210, 34, 12, 211, 35, 12, 212,
			36, 12, 213, 37, 12, 214, 38, 12, 215, 39,
			12, 108, 40, 12, 109, 41, 12, 218, 42, 12,
			219, 43, 12, 84, 44, 12, 85, 45, 12, 86,
			46, 12, 87, 47, 12, 100, 48, 12, 101, 49,
			12, 82, 50, 12, 83, 51, 12, 36, 52, 12,
			55, 53, 12, 56, 54, 12, 39, 55, 12, 40,
			56, 12, 88, 57, 12, 89, 58, 12, 43, 59,
			12, 44, 60, 12, 90, 61, 12, 102, 62, 12,
			103, 63, 10, 15, 64, 12, 200, 128, 12, 201,
			192, 12, 91, 256, 12, 51, 320, 12, 52, 384,
			12, 53, 448, 13, 108, 512, 13, 109, 576, 13,
			74, 640, 13, 75, 704, 13, 76, 768, 13, 77,
			832, 13, 114, 896, 13, 115, 960, 13, 116, 1024,
			13, 117, 1088, 13, 118, 1152, 13, 119, 1216, 13,
			82, 1280, 13, 83, 1344, 13, 84, 1408, 13, 85,
			1472, 13, 90, 1536, 13, 91, 1600, 13, 100, 1664,
			13, 101, 1728, 11, 8, 1792, 11, 12, 1856, 11,
			13, 1920, 12, 18, 1984, 12, 19, 2048, 12, 20,
			2112, 12, 21, 2176, 12, 22, 2240, 12, 23, 2304,
			12, 28, 2368, 12, 29, 2432, 12, 30, 2496, 12,
			31, 2560, 12, 1, -1, 9, 1, -2, 10, 1,
			-2, 11, 1, -2, 12, 0, -2
		};
		spr\u2613.ᜆ = new short[]
		{
			8, 53, 0, 6, 7, 1, 4, 7, 2, 4,
			8, 3, 4, 11, 4, 4, 12, 5, 4, 14,
			6, 4, 15, 7, 5, 19, 8, 5, 20, 9,
			5, 7, 10, 5, 8, 11, 6, 8, 12, 6,
			3, 13, 6, 52, 14, 6, 53, 15, 6, 42,
			16, 6, 43, 17, 7, 39, 18, 7, 12, 19,
			7, 8, 20, 7, 23, 21, 7, 3, 22, 7,
			4, 23, 7, 40, 24, 7, 43, 25, 7, 19,
			26, 7, 36, 27, 7, 24, 28, 8, 2, 29,
			8, 3, 30, 8, 26, 31, 8, 27, 32, 8,
			18, 33, 8, 19, 34, 8, 20, 35, 8, 21,
			36, 8, 22, 37, 8, 23, 38, 8, 40, 39,
			8, 41, 40, 8, 42, 41, 8, 43, 42, 8,
			44, 43, 8, 45, 44, 8, 4, 45, 8, 5,
			46, 8, 10, 47, 8, 11, 48, 8, 82, 49,
			8, 83, 50, 8, 84, 51, 8, 85, 52, 8,
			36, 53, 8, 37, 54, 8, 88, 55, 8, 89,
			56, 8, 90, 57, 8, 91, 58, 8, 74, 59,
			8, 75, 60, 8, 50, 61, 8, 51, 62, 8,
			52, 63, 5, 27, 64, 5, 18, 128, 6, 23,
			192, 7, 55, 256, 8, 54, 320, 8, 55, 384,
			8, 100, 448, 8, 101, 512, 8, 104, 576, 8,
			103, 640, 9, 204, 704, 9, 205, 768, 9, 210,
			832, 9, 211, 896, 9, 212, 960, 9, 213, 1024,
			9, 214, 1088, 9, 215, 1152, 9, 216, 1216, 9,
			217, 1280, 9, 218, 1344, 9, 219, 1408, 9, 152,
			1472, 9, 153, 1536, 9, 154, 1600, 6, 24, 1664,
			9, 155, 1728, 11, 8, 1792, 11, 12, 1856, 11,
			13, 1920, 12, 18, 1984, 12, 19, 2048, 12, 20,
			2112, 12, 21, 2176, 12, 22, 2240, 12, 23, 2304,
			12, 28, 2368, 12, 29, 2432, 12, 30, 2496, 12,
			31, 2560, 12, 1, -1, 9, 1, -2, 10, 1,
			-2, 11, 1, -2, 12, 0, -2
		};
		spr\u2613.ᜇ = new spr\u221D(3, 1, 0);
		spr\u2613.ᜈ = new int[] { 0, 1, 3, 7, 15, 31, 63, 127, 255 };
		spr\u2613.ᜉ = new byte[]
		{
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 1, 1,
			1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
			1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
			1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
			1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
			1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
			1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
			1, 1, 2, 2, 2, 2, 2, 2, 2, 2,
			2, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			2, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			2, 2, 2, 2, 3, 3, 3, 3, 3, 3,
			3, 3, 3, 3, 3, 3, 3, 3, 3, 3,
			4, 4, 4, 4, 4, 4, 4, 4, 5, 5,
			5, 5, 6, 6, 7, 8
		};
		spr\u2613.ᜊ = new spr\u221D(4, 1, 0);
		spr\u2613.ᜋ = new spr\u221D[]
		{
			new spr\u221D(7, 3, 0),
			new spr\u221D(6, 3, 0),
			new spr\u221D(3, 3, 0),
			new spr\u221D(1, 1, 0),
			new spr\u221D(3, 2, 0),
			new spr\u221D(6, 2, 0),
			new spr\u221D(7, 2, 0)
		};
		spr\u2613.ᜌ = new byte[]
		{
			8, 7, 6, 6, 5, 5, 5, 5, 4, 4,
			4, 4, 4, 4, 4, 4, 3, 3, 3, 3,
			3, 3, 3, 3, 3, 3, 3, 3, 3, 3,
			3, 3, 2, 2, 2, 2, 2, 2, 2, 2,
			2, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			2, 2, 2, 2, 2, 2, 2, 2, 2, 2,
			2, 2, 2, 2, 1, 1, 1, 1, 1, 1,
			1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
			1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
			1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
			1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
			1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
			1, 1, 1, 1, 1, 1, 1, 1, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0
		};
	}

	// Token: 0x040032CD RID: 13005
	private const int ᜀ = 1;

	// Token: 0x040032CE RID: 13006
	private const short ᜁ = -1;

	// Token: 0x040032CF RID: 13007
	private const short ᜂ = -2;

	// Token: 0x040032D0 RID: 13008
	private const int ᜃ = 4;

	// Token: 0x040032D1 RID: 13009
	private const int ᜄ = 2;

	// Token: 0x040032D2 RID: 13010
	private static readonly short[] ᜅ;

	// Token: 0x040032D3 RID: 13011
	private static readonly short[] ᜆ;

	// Token: 0x040032D4 RID: 13012
	private static readonly spr\u221D ᜇ;

	// Token: 0x040032D5 RID: 13013
	private static readonly int[] ᜈ;

	// Token: 0x040032D6 RID: 13014
	private static readonly byte[] ᜉ;

	// Token: 0x040032D7 RID: 13015
	private static readonly spr\u221D ᜊ;

	// Token: 0x040032D8 RID: 13016
	private static readonly spr\u221D[] ᜋ;

	// Token: 0x040032D9 RID: 13017
	private static readonly byte[] ᜌ;

	// Token: 0x040032DA RID: 13018
	private readonly int ᜍ;

	// Token: 0x040032DB RID: 13019
	private int ᜎ;

	// Token: 0x040032DC RID: 13020
	private byte[] ᜏ;

	// Token: 0x040032DD RID: 13021
	private int ᜐ;

	// Token: 0x040032DE RID: 13022
	private spr\u2613.Fax3Encoder ᜑ;

	// Token: 0x040032DF RID: 13023
	private bool \u1712;

	// Token: 0x040032E0 RID: 13024
	private CcittGroup3Opt \u1713;

	// Token: 0x040032E1 RID: 13025
	private int \u1714;

	// Token: 0x040032E2 RID: 13026
	private int \u1715;

	// Token: 0x040032E3 RID: 13027
	private int \u1716;

	// Token: 0x040032E4 RID: 13028
	private int \u1717;

	// Token: 0x040032E5 RID: 13029
	private Stream \u1718;

	// Token: 0x040032E6 RID: 13030
	private byte[] \u1719;

	// Token: 0x040032E7 RID: 13031
	private int \u171A;

	// Token: 0x040032E8 RID: 13032
	private int \u171B;

	// Token: 0x040032E9 RID: 13033
	private int \u171C;

	// Token: 0x040032EA RID: 13034
	private byte[] \u171D;

	// Token: 0x040032EB RID: 13035
	private int \u171E;

	// Token: 0x040032EC RID: 13036
	private int ᜟ;

	// Token: 0x040032ED RID: 13037
	private CcittCompression ᜠ;

	// Token: 0x040032EE RID: 13038
	private float ᜡ;

	// Token: 0x040032EF RID: 13039
	[CompilerGenerated]
	private bool ᜢ;

	// Token: 0x040032F0 RID: 13040
	[CompilerGenerated]
	private bool ᜣ;

	// Token: 0x040032F1 RID: 13041
	[CompilerGenerated]
	private CcittAlignment ᜤ;

	// Token: 0x02000901 RID: 2305
	private enum Fax3Encoder
	{
		// Token: 0x040032F3 RID: 13043
		UseFax1DEncoder,
		// Token: 0x040032F4 RID: 13044
		UseFax2DEncoder
	}
}
