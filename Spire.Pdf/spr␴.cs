using System;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;

// Token: 0x0200074F RID: 1871
internal abstract class spr\u2434
{
	// Token: 0x06003885 RID: 14469
	public abstract void ᜀ();

	// Token: 0x06003886 RID: 14470
	public abstract bool ᜀ(spr\u1939[] A_0);

	// Token: 0x06003887 RID: 14471 RVA: 0x002DCE6C File Offset: 0x002DBE6C
	protected static int ᜀ(int A_0, int A_1)
	{
		if (A_0 >= spr\u2434.ᜂ[A_1])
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
				break;
			}
			return A_0;
		}
		return A_0 + spr\u2434.ᜃ[A_1];
	}

	// Token: 0x06003888 RID: 14472 RVA: 0x002DCEC0 File Offset: 0x002DBEC0
	protected void ᜀ(sprᥢ A_0, out int A_1, out int A_2, ref spr\u21AD A_3)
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
		A_3.ᜂ = this.ᜄ;
		A_1 = A_0.ᜀ;
		A_2 = A_0.ᜁ;
	}

	// Token: 0x06003889 RID: 14473 RVA: 0x002DCF1C File Offset: 0x002DBF1C
	protected static void ᜀ(ref sprᥢ A_0, int A_1, int A_2)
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
		A_0.ᜀ = A_1;
		A_0.ᜁ = A_2;
	}

	// Token: 0x0600388A RID: 14474 RVA: 0x002DCF68 File Offset: 0x002DBF68
	protected void ᜀ(bool A_0, int A_1, ref spr\u1942 A_2)
	{
		switch (0)
		{
		default:
		{
			int num = 28;
			for (;;)
			{
				int num2;
				int num4;
				char[] array;
				int num6;
				int num7;
				int num9;
				spr\u1DAF spr_u1DAF;
				spr\u1DAF spr_u1DAF2;
				int num12;
				switch (num)
				{
				case 0:
					goto IL_03FA;
				case 1:
					goto IL_026C;
				case 2:
					this.ᜄ.ᜀ(J_MESSAGE_CODE.JERR_BAD_HUFF_TABLE);
					num = 64;
					continue;
				case 3:
					return;
				case 4:
					if (A_1 >= 4)
					{
						num = 33;
						continue;
					}
					goto IL_0458;
				case 5:
					if (!A_0)
					{
						num = 25;
						continue;
					}
					num = 17;
					continue;
				case 6:
					goto IL_014B;
				case 7:
					num2 = 0;
					num = 63;
					continue;
				case 8:
				{
					int num3;
					num3++;
					num4++;
					num = 0;
					continue;
				}
				case 9:
					goto IL_058D;
				case 10:
					goto IL_014B;
				case 11:
				{
					int num5;
					if (num5 > 8)
					{
						num = 24;
						continue;
					}
					int num3 = 1;
					num = 44;
					continue;
				}
				case 12:
				{
					if ((int)array[num4] != num6)
					{
						num = 45;
						continue;
					}
					int[] array2;
					array2[num4++] = num7;
					num7++;
					num = 23;
					continue;
				}
				case 13:
					goto IL_06EA;
				case 14:
					goto IL_0798;
				case 15:
					goto IL_0393;
				case 16:
				{
					int num8;
					if (num8-- == 0)
					{
						num = 59;
						continue;
					}
					array[num4++] = (char)num9;
					num = 48;
					continue;
				}
				case 17:
					spr_u1DAF = this.ᜄ.ᜢ[A_1];
					goto IL_07B5;
				case 18:
					goto IL_04B7;
				case 19:
					if (num7 >= 1 << num6)
					{
						num = 2;
						continue;
					}
					goto IL_0643;
				case 20:
				{
					int num10;
					if (num10 <= 0)
					{
						num = 8;
						continue;
					}
					int num5;
					int num11;
					A_2.ᜃ[num11] = num5;
					A_2.ᜄ[num11] = spr_u1DAF2.ᜂ()[num4];
					num11++;
					num10--;
					num = 43;
					continue;
				}
				case 21:
				{
					int num3;
					int num5;
					if (num3 > (int)spr_u1DAF2.ᜁ()[num5])
					{
						num = 34;
						continue;
					}
					int[] array2;
					int num11 = array2[num4] << 8 - num5;
					int num10 = 1 << 8 - num5;
					num = 1;
					continue;
				}
				case 22:
					if (A_0)
					{
						num = 7;
						continue;
					}
					return;
				case 23:
					goto IL_04DF;
				case 24:
					num = 22;
					continue;
				case 25:
					num = 40;
					continue;
				case 26:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_06EA;
					default:
					{
						if (false)
						{
						}
						if (num9 > 16)
						{
							num = 42;
							continue;
						}
						int num8 = (int)spr_u1DAF2.ᜁ()[num9];
						num = 37;
						continue;
					}
					}
					break;
				case 27:
					if (spr_u1DAF2.ᜁ()[num12] != 0)
					{
						num = 50;
						continue;
					}
					A_2.ᜀ[num12] = -1;
					num = 53;
					continue;
				case 29:
					goto IL_03D4;
				case 30:
					goto IL_0190;
				case 31:
					num = 4;
					continue;
				case 32:
				{
					int num13;
					if (num2 >= num13)
					{
						num = 3;
						continue;
					}
					int num14 = (int)spr_u1DAF2.ᜂ()[num2];
					num = 35;
					continue;
				}
				case 33:
					goto IL_05B8;
				case 34:
				{
					int num5;
					num5++;
					num = 10;
					continue;
				}
				case 35:
				{
					int num14;
					if (num14 >= 0)
					{
						num = 41;
						continue;
					}
					goto IL_0798;
				}
				case 36:
					if (spr_u1DAF2 == null)
					{
						num = 54;
						continue;
					}
					goto IL_0190;
				case 37:
				{
					int num8;
					if (num8 >= 0)
					{
						num = 51;
						continue;
					}
					goto IL_0570;
				}
				case 38:
					if (array[num4] == '\0')
					{
						num = 65;
						continue;
					}
					goto IL_04DF;
				case 39:
					goto IL_0458;
				case 40:
					spr_u1DAF = this.ᜄ.ᜣ[A_1];
					goto IL_07B5;
				case 41:
					num = 58;
					continue;
				case 42:
				{
					array[num4] = '\0';
					int num13 = num4;
					num7 = 0;
					num6 = (int)array[0];
					int[] array2 = new int[257];
					num4 = 0;
					num = 47;
					continue;
				}
				case 43:
					goto IL_026C;
				case 44:
					goto IL_03FA;
				case 45:
					num = 19;
					continue;
				case 46:
					if (num12 > 16)
					{
						num = 66;
						continue;
					}
					num = 27;
					continue;
				case 47:
					goto IL_031D;
				case 48:
					goto IL_01FB;
				case 49:
					goto IL_0570;
				case 50:
				{
					int[] array2;
					A_2.ᜁ[num12] = num4 - array2[num4];
					num4 += (int)spr_u1DAF2.ᜁ()[num12];
					A_2.ᜀ[num12] = array2[num4 - 1];
					num = 9;
					continue;
				}
				case 51:
					num = 67;
					continue;
				case 52:
					goto IL_031D;
				case 53:
					goto IL_058D;
				case 54:
					this.ᜄ.ᜀ(J_MESSAGE_CODE.JERR_NO_HUFF_TABLE, new object[] { A_1 });
					num = 30;
					continue;
				case 55:
					goto IL_0393;
				case 56:
					goto IL_01FB;
				case 57:
					A_2 = new spr\u1942();
					num = 18;
					continue;
				case 58:
				{
					int num14;
					if (num14 > 15)
					{
						num = 14;
						continue;
					}
					goto IL_06EA;
				}
				case 59:
					num9++;
					num = 55;
					continue;
				case 60:
					if (A_2 == null)
					{
						num = 57;
						continue;
					}
					goto IL_04B7;
				case 61:
					goto IL_03D4;
				case 62:
					goto IL_0775;
				case 63:
					goto IL_0775;
				case 64:
					goto IL_0643;
				case 65:
					num4 = 0;
					num12 = 1;
					num = 29;
					continue;
				case 66:
				{
					A_2.ᜀ[17] = 1048575;
					Array.Clear(A_2.ᜃ, 0, A_2.ᜃ.Length);
					num4 = 0;
					int num5 = 1;
					num = 6;
					continue;
				}
				case 67:
				{
					int num8;
					if (num4 + num8 > 256)
					{
						num = 49;
						continue;
					}
					goto IL_01FB;
				}
				}
				if (A_1 >= 0)
				{
					num = 31;
					continue;
				}
				goto IL_05B8;
				IL_014B:
				num = 11;
				continue;
				IL_0190:
				num = 60;
				continue;
				IL_01FB:
				num = 16;
				continue;
				IL_026C:
				num = 20;
				continue;
				IL_031D:
				num = 38;
				continue;
				IL_0393:
				num = 26;
				continue;
				IL_03D4:
				num = 46;
				continue;
				IL_03FA:
				num = 21;
				continue;
				IL_0458:
				num = 5;
				continue;
				IL_04B7:
				A_2.ᜂ = spr_u1DAF2;
				num4 = 0;
				array = new char[257];
				num9 = 1;
				num = 15;
				continue;
				IL_04DF:
				num = 12;
				continue;
				IL_0570:
				this.ᜄ.ᜀ(J_MESSAGE_CODE.JERR_BAD_HUFF_TABLE);
				num = 56;
				continue;
				IL_058D:
				num12++;
				num = 61;
				continue;
				IL_05B8:
				this.ᜄ.ᜀ(J_MESSAGE_CODE.JERR_NO_HUFF_TABLE, new object[] { A_1 });
				num = 39;
				continue;
				IL_0643:
				num7 <<= 1;
				num6++;
				num = 52;
				continue;
				IL_06EA:
				num2++;
				if (true)
				{
				}
				num = 62;
				continue;
				IL_0775:
				num = 32;
				continue;
				IL_0798:
				this.ᜄ.ᜀ(J_MESSAGE_CODE.JERR_BAD_HUFF_TABLE);
				num = 13;
				continue;
				IL_07B5:
				spr_u1DAF2 = spr_u1DAF;
				num = 36;
			}
			return;
		}
		}
	}

	// Token: 0x0600388B RID: 14475 RVA: 0x002DD750 File Offset: 0x002DC750
	protected static bool ᜀ(ref spr\u21AD A_0, int A_1, ref int A_2, ref int A_3)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return false;
			case 1:
				goto IL_0055;
			case 3:
				if (spr\u2434.ᜀ(ref A_0, A_2, A_3, A_1))
				{
					A_2 = A_0.ᜀ;
					A_3 = A_0.ᜁ;
					num = 1;
					continue;
				}
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num = 0;
					continue;
				}
				break;
			case 4:
				num = 3;
				continue;
			}
			if (A_3 >= A_1)
			{
				break;
			}
			num = 4;
		}
		IL_0055:
		return true;
	}

	// Token: 0x0600388C RID: 14476 RVA: 0x002DD800 File Offset: 0x002DC800
	protected static int ᜀ(int A_0, int A_1, ref int A_2)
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
		return (A_1 >> (A_2 -= A_0)) & ((1 << A_0) - 1);
	}

	// Token: 0x0600388D RID: 14477 RVA: 0x002DD854 File Offset: 0x002DC854
	protected static int ᜀ(int A_0, int A_1, int A_2)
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
		return (A_1 >> A_2 - A_0) & ((1 << A_0) - 1);
	}

	// Token: 0x0600388E RID: 14478 RVA: 0x002DD8A0 File Offset: 0x002DC8A0
	protected static void ᜀ(int A_0, ref int A_1)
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
		A_1 -= A_0;
	}

	// Token: 0x0600388F RID: 14479 RVA: 0x002DD8E4 File Offset: 0x002DC8E4
	protected static bool ᜀ(ref spr\u21AD A_0, int A_1, int A_2, int A_3)
	{
		for (;;)
		{
			bool flag = false;
			int num = 21;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
					A_0.ᜂ.ᜁ(J_MESSAGE_CODE.JWRN_HIT_MARKER);
					A_0.ᜂ.ᝉ.ᜅ = true;
					num = 18;
					continue;
				case 1:
					goto IL_0092;
				case 2:
					num = 3;
					continue;
				case 3:
					if (A_3 > A_2)
					{
						num = 8;
						continue;
					}
					goto IL_02A0;
				case 4:
					goto IL_0092;
				case 5:
					num = 10;
					continue;
				case 6:
					goto IL_00DC;
				case 7:
					if (num2 != 255)
					{
						num = 17;
						continue;
					}
					goto IL_00DC;
				case 8:
					num = 20;
					continue;
				case 9:
					goto IL_025D;
				case 10:
					goto IL_0092;
				case 11:
					if (num2 == 255)
					{
						num = 6;
						continue;
					}
					goto IL_01B8;
				case 12:
					num = 9;
					continue;
				case 13:
					goto IL_027D;
				case 14:
					if (A_2 >= 25)
					{
						num = 5;
						continue;
					}
					A_0.ᜂ.ᜀ.ᜀ(out num2);
					num = 11;
					continue;
				case 15:
					num2 = 255;
					num = 16;
					continue;
				case 16:
					goto IL_01B8;
				case 17:
					num = 23;
					continue;
				case 18:
					goto IL_0199;
				case 19:
					if (!flag)
					{
						goto IL_02A0;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_025D;
					default:
						if (false)
						{
						}
						num = 2;
						continue;
					}
					break;
				case 20:
					if (!A_0.ᜂ.ᝉ.ᜅ)
					{
						num = 0;
						continue;
					}
					goto IL_0199;
				case 21:
					if (A_0.ᜂ.ᝂ == 0)
					{
						num = 12;
						continue;
					}
					flag = true;
					num = 4;
					continue;
				case 22:
					goto IL_01B3;
				case 23:
					if (num2 == 0)
					{
						num = 15;
						continue;
					}
					A_0.ᜂ.ᝂ = num2;
					flag = true;
					num = 1;
					continue;
				}
				break;
				IL_0092:
				num = 19;
				continue;
				IL_00DC:
				if (true)
				{
				}
				A_0.ᜂ.ᜀ.ᜀ(out num2);
				num = 7;
				continue;
				IL_0199:
				A_1 <<= 25 - A_2;
				A_2 = 25;
				num = 22;
				continue;
				IL_01B8:
				A_1 = (A_1 << 8) | num2;
				A_2 += 8;
				num = 13;
				continue;
				IL_027D:
				num = 14;
				continue;
				IL_025D:
				goto IL_027D;
			}
		}
		IL_01B3:
		IL_02A0:
		A_0.ᜀ = A_1;
		A_0.ᜁ = A_2;
		return true;
	}

	// Token: 0x06003890 RID: 14480 RVA: 0x002DDBA0 File Offset: 0x002DCBA0
	protected static bool ᜀ(out int A_0, ref spr\u21AD A_1, spr\u1942 A_2, ref int A_3, ref int A_4)
	{
		int num;
		int num3;
		for (;;)
		{
			num = 0;
			bool flag = false;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_4 < 8)
					{
						num2 = 4;
						continue;
					}
					goto IL_0173;
				case 1:
					if (A_4 < 8)
					{
						num2 = 6;
						continue;
					}
					goto IL_0173;
				case 2:
					goto IL_00B9;
				case 3:
					if (!spr\u2434.ᜀ(ref A_1, A_3, A_4, 0))
					{
						num2 = 8;
						continue;
					}
					A_3 = A_1.ᜀ;
					A_4 = A_1.ᜁ;
					if (true)
					{
					}
					num2 = 1;
					continue;
				case 4:
					num2 = 3;
					continue;
				case 5:
					num3 = spr\u2434.ᜀ(8, A_3, A_4);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00DA;
					default:
						if (false)
						{
						}
						num2 = 12;
						continue;
					}
					break;
				case 6:
					num = 1;
					flag = true;
					num2 = 13;
					continue;
				case 7:
					goto IL_00C0;
				case 8:
					goto IL_0113;
				case 9:
					if (!flag)
					{
						num2 = 5;
						continue;
					}
					goto IL_00C0;
				case 10:
					goto IL_00DA;
				case 11:
					return false;
				case 12:
					if ((num = A_2.ᜃ[num3]) != 0)
					{
						num2 = 2;
						continue;
					}
					num = 9;
					num2 = 7;
					continue;
				case 13:
					goto IL_0173;
				}
				break;
				IL_00C0:
				A_0 = spr\u2434.ᜀ(ref A_1, A_3, A_4, A_2, num);
				num2 = 10;
				continue;
				IL_00DA:
				if (A_0 < 0)
				{
					num2 = 11;
					continue;
				}
				goto IL_019E;
				IL_0173:
				num2 = 9;
			}
		}
		IL_00B9:
		spr\u2434.ᜀ(num, ref A_4);
		A_0 = (int)A_2.ᜄ[num3];
		return true;
		IL_0113:
		A_0 = -1;
		return false;
		IL_019E:
		A_3 = A_1.ᜀ;
		A_4 = A_1.ᜁ;
		return true;
	}

	// Token: 0x06003891 RID: 14481 RVA: 0x002DDD60 File Offset: 0x002DCD60
	protected static int ᜀ(ref spr\u21AD A_0, int A_1, int A_2, spr\u1942 A_3, int A_4)
	{
		int num;
		int num3;
		for (;;)
		{
			if (true)
			{
			}
			num = A_4;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return -1;
				case 1:
					goto IL_0104;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0104;
					default:
						if (false)
						{
						}
						if (num3 <= A_3.ᜀ[num])
						{
							num2 = 7;
							continue;
						}
						num3 <<= 1;
						num2 = 8;
						continue;
					}
					break;
				case 3:
					if (!spr\u2434.ᜀ(ref A_0, num, ref A_1, ref A_2))
					{
						num2 = 9;
						continue;
					}
					num3 = spr\u2434.ᜀ(num, A_1, ref A_2);
					num2 = 6;
					continue;
				case 4:
					goto IL_005D;
				case 5:
					goto IL_0114;
				case 6:
					goto IL_005D;
				case 7:
					A_0.ᜀ = A_1;
					A_0.ᜁ = A_2;
					num2 = 1;
					continue;
				case 8:
					if (!spr\u2434.ᜀ(ref A_0, 1, ref A_1, ref A_2))
					{
						num2 = 0;
						continue;
					}
					num3 |= spr\u2434.ᜀ(1, A_1, ref A_2);
					num++;
					num2 = 4;
					continue;
				case 9:
					return -1;
				}
				break;
				IL_005D:
				num2 = 2;
				continue;
				IL_0104:
				if (num <= 16)
				{
					goto IL_0144;
				}
				num2 = 5;
			}
		}
		return -1;
		IL_0114:
		A_0.ᜂ.ᜁ(J_MESSAGE_CODE.JWRN_HUFF_BAD_CODE);
		return 0;
		IL_0144:
		return (int)A_3.ᜂ.ᜂ()[num3 + A_3.ᜁ[num]];
	}

	// Token: 0x06003893 RID: 14483 RVA: 0x002DDEDC File Offset: 0x002DCEDC
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u2434()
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
		spr\u2434.ᜂ = new int[]
		{
			0, 1, 2, 4, 8, 16, 32, 64, 128, 256,
			512, 1024, 2048, 4096, 8192, 16384
		};
		spr\u2434.ᜃ = new int[]
		{
			0, -1, -3, -7, -15, -31, -63, -127, -255, -511,
			-1023, -2047, -4095, -8191, -16383, -32767
		};
	}

	// Token: 0x04002A66 RID: 10854
	protected const int ᜀ = 32;

	// Token: 0x04002A67 RID: 10855
	protected const int ᜁ = 25;

	// Token: 0x04002A68 RID: 10856
	private static int[] ᜂ;

	// Token: 0x04002A69 RID: 10857
	private static int[] ᜃ;

	// Token: 0x04002A6A RID: 10858
	protected spr\u1A55 ᜄ;

	// Token: 0x04002A6B RID: 10859
	protected bool ᜅ;
}
