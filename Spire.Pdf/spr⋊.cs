using System;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;

// Token: 0x020003ED RID: 1005
internal abstract class spr\u22CA
{
	// Token: 0x06001947 RID: 6471
	public abstract void ᜀ(bool A_0);

	// Token: 0x06001948 RID: 6472
	public abstract bool ᜀ(spr\u1939[][] A_0);

	// Token: 0x06001949 RID: 6473
	public abstract void ᜀ();

	// Token: 0x0600194A RID: 6474 RVA: 0x00143810 File Offset: 0x00142810
	protected void ᜀ(bool A_0, int A_1, ref spr\u22CA.ᜀ A_2)
	{
		switch (0)
		{
		default:
		{
			int num = 29;
			for (;;)
			{
				char[] array;
				int num3;
				int num4;
				int num5;
				int num6;
				spr\u1DAF spr_u1DAF;
				spr\u1DAF spr_u1DAF2;
				int num8;
				int num9;
				int[] array2;
				int num10;
				switch (num)
				{
				case 0:
				{
					int num2;
					if (num2-- == 0)
					{
						num = 46;
						continue;
					}
					array[num3++] = (char)num4;
					num = 6;
					continue;
				}
				case 1:
					if (array[num3] == '\0')
					{
						num = 24;
						continue;
					}
					goto IL_0211;
				case 2:
					if (!A_0)
					{
						num = 11;
						continue;
					}
					num = 20;
					continue;
				case 3:
					goto IL_01CD;
				case 4:
					goto IL_03B0;
				case 5:
					num5 = 255;
					goto IL_0453;
				case 6:
					goto IL_03B0;
				case 7:
					goto IL_0468;
				case 8:
					goto IL_010B;
				case 9:
					goto IL_02FD;
				case 10:
					if (num6 >= 0)
					{
						num = 36;
						continue;
					}
					goto IL_01F4;
				case 11:
					num = 5;
					continue;
				case 12:
					return;
				case 13:
					goto IL_05B1;
				case 14:
					goto IL_029A;
				case 15:
					if (A_2 == null)
					{
						num = 38;
						continue;
					}
					goto IL_0468;
				case 16:
					num = 27;
					continue;
				case 17:
					goto IL_04EB;
				case 18:
					if (!A_0)
					{
						num = 28;
						continue;
					}
					num = 19;
					continue;
				case 19:
					spr_u1DAF = this.ᜂ.\u1714[A_1];
					goto IL_0321;
				case 20:
					num5 = 15;
					goto IL_0453;
				case 21:
					this.ᜂ.ᜀ(J_MESSAGE_CODE.JERR_NO_HUFF_TABLE, new object[] { A_1 });
					num = 9;
					continue;
				case 22:
					goto IL_029A;
				case 23:
					this.ᜂ.ᜀ(J_MESSAGE_CODE.JERR_BAD_HUFF_TABLE);
					num = 3;
					continue;
				case 24:
					Array.Clear(A_2.ᜁ, 0, A_2.ᜁ.Length);
					num = 2;
					continue;
				case 25:
					if (A_2.ᜁ[num6] != '\0')
					{
						num = 33;
						continue;
					}
					goto IL_0581;
				case 26:
					num = 48;
					continue;
				case 27:
					if (A_1 >= 4)
					{
						num = 17;
						continue;
					}
					goto IL_049D;
				case 28:
					num = 51;
					continue;
				case 30:
					goto IL_03D9;
				case 31:
					goto IL_010B;
				case 32:
					num = 42;
					continue;
				case 33:
					goto IL_01F4;
				case 34:
					goto IL_05B1;
				case 35:
				{
					if (num4 > 16)
					{
						num = 37;
						continue;
					}
					int num2 = (int)spr_u1DAF2.ᜁ()[num4];
					num = 43;
					continue;
				}
				case 36:
					if (true)
					{
					}
					num = 40;
					continue;
				case 37:
				{
					array[num3] = '\0';
					int num7 = num3;
					num8 = 0;
					num9 = (int)array[0];
					num3 = 0;
					array2 = new int[257];
					num = 8;
					continue;
				}
				case 38:
					A_2 = new spr\u22CA.ᜀ();
					num = 7;
					continue;
				case 39:
					if ((int)array[num3] != num9)
					{
						num = 26;
						continue;
					}
					array2[num3++] = num8;
					num8++;
					num = 41;
					continue;
				case 40:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_03D4;
					default:
						if (false)
						{
						}
						if (num6 <= num10)
						{
							num = 49;
							continue;
						}
						goto IL_01F4;
					}
					break;
				case 41:
					goto IL_0211;
				case 42:
				{
					int num2;
					if (num3 + num2 > 256)
					{
						num = 30;
						continue;
					}
					goto IL_03B0;
				}
				case 43:
				{
					int num2;
					if (num2 >= 0)
					{
						num = 32;
						continue;
					}
					goto IL_03D9;
				}
				case 44:
				{
					int num7;
					if (num3 >= num7)
					{
						num = 12;
						continue;
					}
					num6 = (int)spr_u1DAF2.ᜂ()[num3];
					num = 10;
					continue;
				}
				case 45:
					if (spr_u1DAF2 == null)
					{
						num = 21;
						continue;
					}
					goto IL_02FD;
				case 46:
					goto IL_03D4;
				case 47:
					goto IL_0581;
				case 48:
					if (num8 >= 1 << num9)
					{
						num = 23;
						continue;
					}
					goto IL_01CD;
				case 49:
					num = 25;
					continue;
				case 50:
					goto IL_049D;
				case 51:
					spr_u1DAF = this.ᜂ.\u1715[A_1];
					goto IL_0321;
				}
				if (A_1 >= 0)
				{
					num = 16;
					continue;
				}
				goto IL_04EB;
				IL_010B:
				num = 1;
				continue;
				IL_01CD:
				num8 <<= 1;
				num9++;
				num = 31;
				continue;
				IL_01F4:
				this.ᜂ.ᜀ(J_MESSAGE_CODE.JERR_BAD_HUFF_TABLE);
				num = 47;
				continue;
				IL_0211:
				num = 39;
				continue;
				IL_029A:
				num = 44;
				continue;
				IL_02FD:
				num = 15;
				continue;
				IL_0321:
				spr_u1DAF2 = spr_u1DAF;
				num = 45;
				continue;
				IL_03B0:
				num = 0;
				continue;
				IL_03D4:
				num4++;
				num = 34;
				continue;
				IL_03D9:
				this.ᜂ.ᜀ(J_MESSAGE_CODE.JERR_BAD_HUFF_TABLE);
				num = 4;
				continue;
				IL_0453:
				num10 = num5;
				num3 = 0;
				num = 14;
				continue;
				IL_0468:
				num3 = 0;
				array = new char[257];
				num4 = 1;
				num = 13;
				continue;
				IL_049D:
				num = 18;
				continue;
				IL_04EB:
				this.ᜂ.ᜀ(J_MESSAGE_CODE.JERR_NO_HUFF_TABLE, new object[] { A_1 });
				num = 50;
				continue;
				IL_0581:
				A_2.ᜀ[num6] = array2[num3];
				A_2.ᜁ[num6] = array[num3];
				num3++;
				num = 22;
				continue;
				IL_05B1:
				num = 35;
			}
			return;
		}
		}
	}

	// Token: 0x0600194B RID: 6475 RVA: 0x00143E04 File Offset: 0x00142E04
	protected void ᜀ(spr\u1DAF A_0, long[] A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				byte[] array = new byte[spr\u22CA.ᜁ + 1];
				int[] array2 = new int[257];
				int[] array3 = new int[257];
				int num = 0;
				int num2 = 5;
				for (;;)
				{
					int num3;
					long num5;
					int num6;
					switch (num2)
					{
					case 0:
						if (num >= 257)
						{
							num2 = 65;
							continue;
						}
						array3[num] = -1;
						num++;
						num2 = 25;
						continue;
					case 1:
						if (array[num] <= 0)
						{
							num2 = 14;
							continue;
						}
						num3 = num - 2;
						num2 = 67;
						continue;
					case 2:
					{
						int num4;
						if (num4 >= 0)
						{
							num2 = 15;
							continue;
						}
						num = 0;
						num2 = 69;
						continue;
					}
					case 3:
						if (A_1[num] <= num5)
						{
							num2 = 12;
							continue;
						}
						goto IL_037D;
					case 4:
						goto IL_07B4;
					case 5:
						goto IL_0561;
					case 6:
						if (array3[num6] < 0)
						{
							num2 = 48;
							continue;
						}
						num6 = array3[num6];
						array2[num6]++;
						num2 = 23;
						continue;
					case 7:
						if (num3 > 255)
						{
							num2 = 26;
							continue;
						}
						num2 = 32;
						continue;
					case 8:
						goto IL_0790;
					case 9:
						goto IL_07B4;
					case 10:
						goto IL_0836;
					case 11:
						num2 = 2;
						continue;
					case 12:
						num5 = A_1[num];
						num6 = num;
						num2 = 54;
						continue;
					case 13:
						if (A_1[num] <= num5)
						{
							num2 = 27;
							continue;
						}
						goto IL_04F9;
					case 14:
						num--;
						num2 = 39;
						continue;
					case 15:
					{
						int num4;
						A_1[num6] += A_1[num4];
						A_1[num4] = 0L;
						array2[num6]++;
						num2 = 55;
						continue;
					}
					case 16:
						goto IL_03DF;
					case 17:
						if (num > 256)
						{
							num2 = 11;
							continue;
						}
						num2 = 66;
						continue;
					case 18:
						goto IL_0713;
					case 19:
						goto IL_05F3;
					case 20:
						goto IL_0646;
					case 21:
						goto IL_05AD;
					case 22:
						goto IL_06E1;
					case 23:
						goto IL_0405;
					case 24:
						goto IL_050D;
					case 25:
						goto IL_0561;
					case 26:
						num++;
						num2 = 9;
						continue;
					case 27:
						num2 = 41;
						continue;
					case 28:
						num2 = 29;
						continue;
					case 29:
						goto IL_06E1;
					case 30:
						goto IL_04D0;
					case 31:
						goto IL_050D;
					case 32:
						if (array2[num3] == num)
						{
							num2 = 61;
							continue;
						}
						goto IL_05F3;
					case 33:
						goto IL_022F;
					case 34:
						if (array[num] != 0)
						{
							num2 = 57;
							continue;
						}
						num--;
						num2 = 33;
						continue;
					case 35:
						if (true)
						{
						}
						goto IL_04F9;
					case 36:
						num2 = 13;
						continue;
					case 37:
						goto IL_05AD;
					case 38:
						goto IL_0646;
					case 39:
						goto IL_03DF;
					case 40:
						goto IL_04D0;
					case 41:
						if (num != num6)
						{
							num2 = 59;
							continue;
						}
						goto IL_04F9;
					case 42:
					{
						int num4 = -1;
						num5 = 1000000000L;
						num = 0;
						num2 = 40;
						continue;
					}
					case 43:
						num2 = 68;
						continue;
					case 44:
						if (num > spr\u22CA.ᜁ)
						{
							num2 = 52;
							continue;
						}
						num3 = 0;
						num2 = 38;
						continue;
					case 45:
						if (array[num3] != 0)
						{
							num2 = 56;
							continue;
						}
						num3--;
						num2 = 18;
						continue;
					case 46:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0635;
						default:
							if (false)
							{
							}
							if (num > 256)
							{
								num2 = 51;
								continue;
							}
							num2 = 71;
							continue;
						}
						break;
					case 47:
						num2 = 60;
						continue;
					case 48:
					{
						int num4;
						array3[num6] = num4;
						array2[num4]++;
						num2 = 21;
						continue;
					}
					case 49:
						num2 = 3;
						continue;
					case 50:
						goto IL_01DE;
					case 51:
						num = spr\u22CA.ᜁ;
						num2 = 16;
						continue;
					case 52:
						goto IL_07D8;
					case 53:
						if (num <= 16)
						{
							num2 = 47;
							continue;
						}
						goto IL_0790;
					case 54:
						goto IL_037D;
					case 55:
						goto IL_0405;
					case 56:
					{
						byte[] array4 = array;
						int num7 = num;
						array4[num7] -= 2;
						byte[] array5 = array;
						int num8 = num - 1;
						array5[num8] += 1;
						byte[] array6 = array;
						int num9 = num3 + 1;
						array6[num9] += 2;
						byte[] array7 = array;
						int num10 = num3;
						array7[num10] -= 1;
						num2 = 8;
						continue;
					}
					case 57:
					{
						byte[] array8 = array;
						int num11 = num;
						array8[num11] -= 1;
						Buffer.BlockCopy(array, 0, A_0.ᜁ(), 0, A_0.ᜁ().Length);
						int num12 = 0;
						num = 1;
						num2 = 4;
						continue;
					}
					case 58:
						if (A_1[num] != 0L)
						{
							num2 = 49;
							continue;
						}
						goto IL_037D;
					case 59:
					{
						num5 = A_1[num];
						int num4 = num;
						num2 = 35;
						continue;
					}
					case 60:
						goto IL_022F;
					case 61:
					{
						int num12;
						A_0.ᜂ()[num12] = (byte)num3;
						num12++;
						num2 = 19;
						continue;
					}
					case 62:
						this.ᜂ.ᜀ(J_MESSAGE_CODE.JERR_HUFF_CLEN_OVERFLOW);
						num2 = 50;
						continue;
					case 63:
						if (num > 256)
						{
							num2 = 42;
							continue;
						}
						num2 = 58;
						continue;
					case 64:
					{
						int num4;
						if (array3[num4] < 0)
						{
							num2 = 28;
							continue;
						}
						num4 = array3[num4];
						array2[num4]++;
						num2 = 37;
						continue;
					}
					case 65:
						A_1[256] = 1L;
						goto IL_0635;
					case 66:
						if (A_1[num] != 0L)
						{
							num2 = 36;
							continue;
						}
						goto IL_04F9;
					case 67:
						goto IL_0713;
					case 68:
						if (array2[num] > spr\u22CA.ᜁ)
						{
							num2 = 62;
							continue;
						}
						goto IL_01DE;
					case 69:
						goto IL_0836;
					case 70:
						goto IL_0739;
					case 71:
						if (array2[num] != 0)
						{
							num2 = 43;
							continue;
						}
						goto IL_0739;
					}
					break;
					IL_01DE:
					byte[] array9 = array;
					int num13 = array2[num];
					array9[num13] += 1;
					num2 = 70;
					continue;
					IL_022F:
					num2 = 34;
					continue;
					IL_037D:
					num++;
					num2 = 24;
					continue;
					IL_03DF:
					num2 = 53;
					continue;
					IL_0405:
					num2 = 6;
					continue;
					IL_04D0:
					num2 = 17;
					continue;
					IL_04F9:
					num++;
					num2 = 30;
					continue;
					IL_050D:
					num2 = 63;
					continue;
					IL_0561:
					num2 = 0;
					continue;
					IL_05AD:
					num2 = 64;
					continue;
					IL_05F3:
					num3++;
					num2 = 20;
					continue;
					IL_0635:
					num2 = 22;
					continue;
					IL_0646:
					num2 = 7;
					continue;
					IL_06E1:
					num6 = -1;
					num5 = 1000000000L;
					num = 0;
					num2 = 31;
					continue;
					IL_0713:
					num2 = 45;
					continue;
					IL_0739:
					num++;
					num2 = 10;
					continue;
					IL_0790:
					num2 = 1;
					continue;
					IL_07B4:
					num2 = 44;
					continue;
					IL_0836:
					num2 = 46;
				}
			}
			IL_07D8:
			A_0.ᜀ(false);
			return;
		}
	}

	// Token: 0x0600194D RID: 6477 RVA: 0x001446A8 File Offset: 0x001436A8
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u22CA()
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
		spr\u22CA.ᜀ = 10;
		spr\u22CA.ᜁ = 32;
	}

	// Token: 0x0400186A RID: 6250
	protected static int ᜀ;

	// Token: 0x0400186B RID: 6251
	private static int ᜁ;

	// Token: 0x0400186C RID: 6252
	protected spr\u207A ᜂ;

	// Token: 0x020003EE RID: 1006
	protected class ᜀ
	{
		// Token: 0x0400186D RID: 6253
		public int[] ᜀ = new int[256];

		// Token: 0x0400186E RID: 6254
		public char[] ᜁ = new char[256];
	}
}
