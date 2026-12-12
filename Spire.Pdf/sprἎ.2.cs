using System;

// Token: 0x0200099E RID: 2462
internal sealed class sprἎ
{
	// Token: 0x06004BA0 RID: 19360 RVA: 0x003C4594 File Offset: 0x003C3594
	internal static int ᜀ(int A_0)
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
			if (A_0 < 256)
			{
				return (int)sprἎ.ᜑ[A_0];
			}
			break;
		}
		return (int)sprἎ.ᜑ[256 + sprᦍ.ᜀ(A_0, 7)];
	}

	// Token: 0x06004BA1 RID: 19361 RVA: 0x003C45F4 File Offset: 0x003C35F4
	internal void ᜀ(spr\u1756 A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				short[] u = this.\u1715;
				short[] array = this.\u1717.ᜐ;
				int[] array2 = this.\u1717.ᜎ;
				int num = this.\u1717.ᜍ;
				int num2 = this.\u1717.ᜏ;
				int num3 = 0;
				int num4 = 0;
				int num5 = 17;
				for (;;)
				{
					int num6;
					int num7;
					int num8;
					short num9;
					switch (num5)
					{
					case 0:
						goto IL_0210;
					case 1:
						goto IL_0210;
					case 2:
						if (A_0.ᜥ[num4] != 0)
						{
							num5 = 35;
							continue;
						}
						num4--;
						num5 = 4;
						continue;
					case 3:
						goto IL_03C7;
					case 4:
						goto IL_0411;
					case 5:
						if (num3 == 0)
						{
							num5 = 21;
							continue;
						}
						goto IL_011E;
					case 6:
						goto IL_0280;
					case 7:
						if (num4 == 0)
						{
							num5 = 33;
							continue;
						}
						num6 = (int)A_0.ᜥ[num4];
						num5 = 0;
						continue;
					case 8:
						num5 = 20;
						continue;
					case 9:
						num7 = array2[num6 - num];
						num5 = 15;
						continue;
					case 10:
						num4 = num2;
						num5 = 23;
						continue;
					case 11:
						goto IL_04CA;
					case 12:
						if (num8 >= sprἎ.ᜌ)
						{
							num5 = 31;
							continue;
						}
						num6 = A_0.\u1736[num8];
						num4 = (int)(u[(int)(u[num6 * 2 + 1] * 2 + 1)] + 1);
						num5 = 26;
						continue;
					case 13:
						num4--;
						num5 = 38;
						continue;
					case 14:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0135;
						default:
							if (false)
							{
							}
							A_0.ᝋ += (int)num9 * ((int)array[num6 * 2 + 1] + num7);
							num5 = 24;
							continue;
						}
						break;
					case 15:
						goto IL_0324;
					case 16:
						if (num3 <= 0)
						{
							num5 = 10;
							continue;
						}
						goto IL_011E;
					case 17:
						goto IL_04CA;
					case 18:
						if (num6 >= num)
						{
							num5 = 9;
							continue;
						}
						goto IL_0324;
					case 19:
						goto IL_03C7;
					case 20:
					{
						int num10;
						if ((int)u[num10 * 2 + 1] != num4)
						{
							num5 = 30;
							continue;
						}
						goto IL_0280;
					}
					case 21:
						return;
					case 22:
					{
						if (num6 == 0)
						{
							num5 = 13;
							continue;
						}
						int num10 = A_0.\u1736[--num8];
						num5 = 37;
						continue;
					}
					case 23:
						goto IL_0297;
					case 24:
						goto IL_02BB;
					case 25:
						if (num6 <= this.\u1716)
						{
							num5 = 28;
							continue;
						}
						goto IL_02BB;
					case 26:
						if (num4 > num2)
						{
							num5 = 39;
							continue;
						}
						goto IL_0135;
					case 27:
						u[A_0.\u1736[A_0.\u1738] * 2 + 1] = 0;
						num8 = A_0.\u1738 + 1;
						num5 = 19;
						continue;
					case 28:
					{
						short[] ᜥ = A_0.ᜥ;
						int num11 = num4;
						ᜥ[num11] += 1;
						num7 = 0;
						if (true)
						{
						}
						num5 = 18;
						continue;
					}
					case 29:
						goto IL_0411;
					case 30:
					{
						int num10;
						A_0.ᝅ = (int)((long)A_0.ᝅ + ((long)num4 - (long)u[num10 * 2 + 1]) * (long)u[num10 * 2]);
						u[num10 * 2 + 1] = (short)num4;
						num5 = 6;
						continue;
					}
					case 31:
						num5 = 5;
						continue;
					case 32:
						goto IL_0135;
					case 33:
						return;
					case 34:
						if (num4 > 15)
						{
							num5 = 27;
							continue;
						}
						A_0.ᜥ[num4] = 0;
						num4++;
						num5 = 11;
						continue;
					case 35:
					{
						short[] ᜥ2 = A_0.ᜥ;
						int num12 = num4;
						ᜥ2[num12] -= 1;
						A_0.ᜥ[num4 + 1] = A_0.ᜥ[num4 + 1] + 2;
						short[] ᜥ3 = A_0.ᜥ;
						int num13 = num2;
						ᜥ3[num13] -= 1;
						num3 -= 2;
						num5 = 16;
						continue;
					}
					case 36:
						if (array != null)
						{
							num5 = 14;
							continue;
						}
						goto IL_02BB;
					case 37:
					{
						int num10;
						if (num10 <= this.\u1716)
						{
							num5 = 8;
							continue;
						}
						goto IL_0210;
					}
					case 38:
						goto IL_0297;
					case 39:
						num4 = num2;
						num3++;
						num5 = 32;
						continue;
					}
					break;
					IL_011E:
					num4 = num2 - 1;
					num5 = 29;
					continue;
					IL_0135:
					u[num6 * 2 + 1] = (short)num4;
					num5 = 25;
					continue;
					IL_0210:
					num5 = 22;
					continue;
					IL_0280:
					num6--;
					num5 = 1;
					continue;
					IL_0297:
					num5 = 7;
					continue;
					IL_02BB:
					num8++;
					num5 = 3;
					continue;
					IL_0324:
					num9 = u[num6 * 2];
					A_0.ᝅ += (int)num9 * (num4 + num7);
					num5 = 36;
					continue;
					IL_03C7:
					num5 = 12;
					continue;
					IL_0411:
					num5 = 2;
					continue;
					IL_04CA:
					num5 = 34;
				}
			}
			return;
		}
	}

	// Token: 0x06004BA2 RID: 19362 RVA: 0x003C4B84 File Offset: 0x003C3B84
	internal void ᜁ(spr\u1756 A_0)
	{
		switch (0)
		{
		default:
		{
			short[] u;
			int num2;
			for (;;)
			{
				u = this.\u1715;
				short[] array = this.\u1717.ᜐ;
				int num = this.\u1717.ᜌ;
				num2 = -1;
				A_0.\u1737 = 0;
				A_0.\u1738 = sprἎ.ᜌ;
				int num3 = 0;
				int num4 = 4;
				for (;;)
				{
					int num5;
					switch (num4)
					{
					case 0:
						if (true)
						{
						}
						A_0.ᝋ -= (int)array[num5 * 2 + 1];
						num4 = 7;
						continue;
					case 1:
						if (num3 < 1)
						{
							num4 = 19;
							continue;
						}
						A_0.ᜀ(u, num3);
						num3--;
						num4 = 20;
						continue;
					case 2:
						if (u[num3 * 2] != 0)
						{
							num4 = 11;
							continue;
						}
						u[num3 * 2 + 1] = 0;
						num4 = 15;
						continue;
					case 3:
						if (num3 >= num)
						{
							num4 = 6;
							continue;
						}
						num4 = 2;
						continue;
					case 4:
						goto IL_0139;
					case 5:
						goto IL_03C0;
					case 6:
						num4 = 8;
						continue;
					case 7:
						goto IL_0113;
					case 8:
						goto IL_0113;
					case 9:
						goto IL_01D9;
					case 10:
						if (A_0.\u1737 < 2)
						{
							num4 = 21;
							continue;
						}
						goto IL_02B5;
					case 11:
						num2 = (A_0.\u1736[++A_0.\u1737] = num3);
						A_0.ᜮ[num3] = 0;
						num4 = 9;
						continue;
					case 12:
						goto IL_02B5;
					case 13:
						goto IL_0139;
					case 14:
						if (A_0.\u1737 >= 2)
						{
							num4 = 18;
							continue;
						}
						num4 = 17;
						continue;
					case 15:
						goto IL_018E;
					case 16:
						if (array != null)
						{
							num4 = 0;
							continue;
						}
						goto IL_0113;
					case 17:
						num5 = (A_0.\u1736[++A_0.\u1737] = ((num2 < 2) ? (++num2) : 0));
						u[num5 * 2] = 1;
						A_0.ᜮ[num5] = 0;
						A_0.ᝅ--;
						num4 = 16;
						continue;
					case 18:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01D9;
						default:
							if (false)
							{
							}
							this.\u1716 = num2;
							num3 = A_0.\u1737 / 2;
							num4 = 5;
							continue;
						}
						break;
					case 19:
						num5 = num;
						num4 = 12;
						continue;
					case 20:
						goto IL_03C0;
					case 21:
						goto IL_03B2;
					}
					break;
					IL_0113:
					num4 = 14;
					continue;
					IL_0139:
					num4 = 3;
					continue;
					IL_018E:
					num3++;
					num4 = 13;
					continue;
					IL_01D9:
					goto IL_018E;
					IL_02B5:
					num3 = A_0.\u1736[1];
					A_0.\u1736[1] = A_0.\u1736[A_0.\u1737--];
					A_0.ᜀ(u, 1);
					int num6 = A_0.\u1736[1];
					A_0.\u1736[--A_0.\u1738] = num3;
					A_0.\u1736[--A_0.\u1738] = num6;
					u[num5 * 2] = u[num3 * 2] + u[num6 * 2];
					A_0.ᜮ[num5] = (sbyte)(Math.Max((byte)A_0.ᜮ[num3], (byte)A_0.ᜮ[num6]) + 1);
					u[num3 * 2 + 1] = (u[num6 * 2 + 1] = (short)num5);
					A_0.\u1736[1] = num5++;
					A_0.ᜀ(u, 1);
					num4 = 10;
					continue;
					IL_03C0:
					num4 = 1;
				}
			}
			IL_03B2:
			A_0.\u1736[--A_0.\u1738] = A_0.\u1736[1];
			this.ᜀ(A_0);
			sprἎ.ᜀ(u, num2, A_0.ᜥ);
			return;
		}
		}
	}

	// Token: 0x06004BA3 RID: 19363 RVA: 0x003C4FAC File Offset: 0x003C3FAC
	internal static void ᜀ(short[] A_0, int A_1, short[] A_2)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_0043:
				short[] array = new short[16];
				short num = 0;
				int num2 = 1;
				int num3;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00C2:
					num3 = 7;
					break;
				default:
					if (false)
					{
					}
					num3 = 5;
					break;
				}
				int num5;
				int num7;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						if (num2 > 15)
						{
							num3 = 9;
							continue;
						}
						num = (array[num2] = (short)(num + A_2[num2 - 1] << 1));
						num2++;
						num3 = 2;
						continue;
					case 1:
						goto IL_00FF;
					case 2:
						goto IL_00E0;
					case 3:
					{
						int num4 = num5 * 2;
						short[] array2 = array;
						int num6 = num7;
						short num8;
						array2[num6] = (num8 = array2[num6]) + 1;
						A_0[num4] = (short)sprἎ.ᜀ((int)num8, num7);
						num3 = 8;
						continue;
					}
					case 4:
						return;
					case 5:
						goto IL_00E0;
					case 6:
						goto IL_00FF;
					case 7:
						if (num7 != 0)
						{
							num3 = 3;
							continue;
						}
						goto IL_013E;
					case 8:
						goto IL_013E;
					case 9:
						num5 = 0;
						num3 = 1;
						continue;
					case 10:
						if (num5 > A_1)
						{
							num3 = 4;
							continue;
						}
						goto IL_00AF;
					}
					goto IL_0043;
					IL_00E0:
					num3 = 0;
					continue;
					IL_00FF:
					num3 = 10;
					continue;
					IL_013E:
					num5++;
					if (true)
					{
					}
					num3 = 6;
				}
				IL_00AF:
				num7 = (int)A_0[num5 * 2 + 1];
				goto IL_00C2;
			}
			return;
		}
	}

	// Token: 0x06004BA4 RID: 19364 RVA: 0x003C5124 File Offset: 0x003C4124
	internal static int ᜀ(int A_0, int A_1)
	{
		int num;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_007A;
			default:
			{
				if (false)
				{
				}
				num = 0;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_003C;
					case 1:
						goto IL_007A;
					case 2:
						if (--A_1 <= 0)
						{
							num2 = 1;
							continue;
						}
						goto IL_003C;
					}
					break;
					IL_003C:
					num |= A_0 & 1;
					A_0 = sprᦍ.ᜀ(A_0, 1);
					num <<= 1;
					if (true)
					{
					}
					num2 = 2;
				}
				break;
			}
			}
		}
		IL_007A:
		return sprᦍ.ᜀ(num, 1);
	}

	// Token: 0x06004BA6 RID: 19366 RVA: 0x003C51C8 File Offset: 0x003C41C8
	// Note: this type is marked as 'beforefieldinit'.
	static sprἎ()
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
		sprἎ.ᜋ = 286;
		sprἎ.ᜌ = 2 * sprἎ.ᜋ + 1;
		sprἎ.ᜍ = new int[]
		{
			0, 0, 0, 0, 0, 0, 0, 0, 1, 1,
			1, 1, 2, 2, 2, 2, 3, 3, 3, 3,
			4, 4, 4, 4, 5, 5, 5, 5, 0
		};
		sprἎ.ᜎ = new int[]
		{
			0, 0, 0, 0, 1, 1, 2, 2, 3, 3,
			4, 4, 5, 5, 6, 6, 7, 7, 8, 8,
			9, 9, 10, 10, 11, 11, 12, 12, 13, 13
		};
		sprἎ.ᜏ = new int[]
		{
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 2, 3, 7
		};
		sprἎ.ᜐ = new sbyte[]
		{
			16, 17, 18, 0, 8, 7, 9, 6, 10, 5,
			11, 4, 12, 3, 13, 2, 14, 1, 15
		};
		sprἎ.ᜑ = new sbyte[]
		{
			0, 1, 2, 3, 4, 4, 5, 5, 6, 6,
			6, 6, 7, 7, 7, 7, 8, 8, 8, 8,
			8, 8, 8, 8, 9, 9, 9, 9, 9, 9,
			9, 9, 10, 10, 10, 10, 10, 10, 10, 10,
			10, 10, 10, 10, 10, 10, 10, 10, 11, 11,
			11, 11, 11, 11, 11, 11, 11, 11, 11, 11,
			11, 11, 11, 11, 12, 12, 12, 12, 12, 12,
			12, 12, 12, 12, 12, 12, 12, 12, 12, 12,
			12, 12, 12, 12, 12, 12, 12, 12, 12, 12,
			12, 12, 12, 12, 12, 12, 13, 13, 13, 13,
			13, 13, 13, 13, 13, 13, 13, 13, 13, 13,
			13, 13, 13, 13, 13, 13, 13, 13, 13, 13,
			13, 13, 13, 13, 13, 13, 13, 13, 14, 14,
			14, 14, 14, 14, 14, 14, 14, 14, 14, 14,
			14, 14, 14, 14, 14, 14, 14, 14, 14, 14,
			14, 14, 14, 14, 14, 14, 14, 14, 14, 14,
			14, 14, 14, 14, 14, 14, 14, 14, 14, 14,
			14, 14, 14, 14, 14, 14, 14, 14, 14, 14,
			14, 14, 14, 14, 14, 14, 14, 14, 14, 14,
			14, 14, 15, 15, 15, 15, 15, 15, 15, 15,
			15, 15, 15, 15, 15, 15, 15, 15, 15, 15,
			15, 15, 15, 15, 15, 15, 15, 15, 15, 15,
			15, 15, 15, 15, 15, 15, 15, 15, 15, 15,
			15, 15, 15, 15, 15, 15, 15, 15, 15, 15,
			15, 15, 15, 15, 15, 15, 15, 15, 15, 15,
			15, 15, 15, 15, 15, 15, 0, 0, 16, 17,
			18, 18, 19, 19, 20, 20, 20, 20, 21, 21,
			21, 21, 22, 22, 22, 22, 22, 22, 22, 22,
			23, 23, 23, 23, 23, 23, 23, 23, 24, 24,
			24, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			24, 24, 24, 24, 25, 25, 25, 25, 25, 25,
			25, 25, 25, 25, 25, 25, 25, 25, 25, 25,
			26, 26, 26, 26, 26, 26, 26, 26, 26, 26,
			26, 26, 26, 26, 26, 26, 26, 26, 26, 26,
			26, 26, 26, 26, 26, 26, 26, 26, 26, 26,
			26, 26, 27, 27, 27, 27, 27, 27, 27, 27,
			27, 27, 27, 27, 27, 27, 27, 27, 27, 27,
			27, 27, 27, 27, 27, 27, 27, 27, 27, 27,
			27, 27, 27, 27, 28, 28, 28, 28, 28, 28,
			28, 28, 28, 28, 28, 28, 28, 28, 28, 28,
			28, 28, 28, 28, 28, 28, 28, 28, 28, 28,
			28, 28, 28, 28, 28, 28, 28, 28, 28, 28,
			28, 28, 28, 28, 28, 28, 28, 28, 28, 28,
			28, 28, 28, 28, 28, 28, 28, 28, 28, 28,
			28, 28, 28, 28, 28, 28, 28, 28, 29, 29,
			29, 29, 29, 29, 29, 29, 29, 29, 29, 29,
			29, 29, 29, 29, 29, 29, 29, 29, 29, 29,
			29, 29, 29, 29, 29, 29, 29, 29, 29, 29,
			29, 29, 29, 29, 29, 29, 29, 29, 29, 29,
			29, 29, 29, 29, 29, 29, 29, 29, 29, 29,
			29, 29, 29, 29, 29, 29, 29, 29, 29, 29,
			29, 29
		};
		sprἎ.\u1712 = new sbyte[]
		{
			0, 1, 2, 3, 4, 5, 6, 7, 8, 8,
			9, 9, 10, 10, 11, 11, 12, 12, 12, 12,
			13, 13, 13, 13, 14, 14, 14, 14, 15, 15,
			15, 15, 16, 16, 16, 16, 16, 16, 16, 16,
			17, 17, 17, 17, 17, 17, 17, 17, 18, 18,
			18, 18, 18, 18, 18, 18, 19, 19, 19, 19,
			19, 19, 19, 19, 20, 20, 20, 20, 20, 20,
			20, 20, 20, 20, 20, 20, 20, 20, 20, 20,
			21, 21, 21, 21, 21, 21, 21, 21, 21, 21,
			21, 21, 21, 21, 21, 21, 22, 22, 22, 22,
			22, 22, 22, 22, 22, 22, 22, 22, 22, 22,
			22, 22, 23, 23, 23, 23, 23, 23, 23, 23,
			23, 23, 23, 23, 23, 23, 23, 23, 24, 24,
			24, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			24, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			24, 24, 24, 24, 24, 24, 24, 24, 24, 24,
			25, 25, 25, 25, 25, 25, 25, 25, 25, 25,
			25, 25, 25, 25, 25, 25, 25, 25, 25, 25,
			25, 25, 25, 25, 25, 25, 25, 25, 25, 25,
			25, 25, 26, 26, 26, 26, 26, 26, 26, 26,
			26, 26, 26, 26, 26, 26, 26, 26, 26, 26,
			26, 26, 26, 26, 26, 26, 26, 26, 26, 26,
			26, 26, 26, 26, 27, 27, 27, 27, 27, 27,
			27, 27, 27, 27, 27, 27, 27, 27, 27, 27,
			27, 27, 27, 27, 27, 27, 27, 27, 27, 27,
			27, 27, 27, 27, 27, 28
		};
		sprἎ.\u1713 = new int[]
		{
			0, 1, 2, 3, 4, 5, 6, 7, 8, 10,
			12, 14, 16, 20, 24, 28, 32, 40, 48, 56,
			64, 80, 96, 112, 128, 160, 192, 224, 0
		};
		sprἎ.\u1714 = new int[]
		{
			0, 1, 2, 3, 4, 6, 8, 12, 16, 24,
			32, 48, 64, 96, 128, 192, 256, 384, 512, 768,
			1024, 1536, 2048, 3072, 4096, 6144, 8192, 12288, 16384, 24576
		};
	}

	// Token: 0x040035F9 RID: 13817
	private const int ᜀ = 15;

	// Token: 0x040035FA RID: 13818
	private const int ᜁ = 19;

	// Token: 0x040035FB RID: 13819
	private const int ᜂ = 30;

	// Token: 0x040035FC RID: 13820
	private const int ᜃ = 256;

	// Token: 0x040035FD RID: 13821
	private const int ᜄ = 29;

	// Token: 0x040035FE RID: 13822
	internal const int ᜅ = 7;

	// Token: 0x040035FF RID: 13823
	internal const int ᜆ = 256;

	// Token: 0x04003600 RID: 13824
	internal const int ᜇ = 16;

	// Token: 0x04003601 RID: 13825
	internal const int ᜈ = 17;

	// Token: 0x04003602 RID: 13826
	internal const int ᜉ = 18;

	// Token: 0x04003603 RID: 13827
	internal const int ᜊ = 16;

	// Token: 0x04003604 RID: 13828
	private static readonly int ᜋ;

	// Token: 0x04003605 RID: 13829
	private static readonly int ᜌ;

	// Token: 0x04003606 RID: 13830
	internal static readonly int[] ᜍ;

	// Token: 0x04003607 RID: 13831
	internal static readonly int[] ᜎ;

	// Token: 0x04003608 RID: 13832
	internal static readonly int[] ᜏ;

	// Token: 0x04003609 RID: 13833
	internal static readonly sbyte[] ᜐ;

	// Token: 0x0400360A RID: 13834
	private static readonly sbyte[] ᜑ;

	// Token: 0x0400360B RID: 13835
	internal static readonly sbyte[] \u1712;

	// Token: 0x0400360C RID: 13836
	internal static readonly int[] \u1713;

	// Token: 0x0400360D RID: 13837
	internal static readonly int[] \u1714;

	// Token: 0x0400360E RID: 13838
	internal short[] \u1715;

	// Token: 0x0400360F RID: 13839
	internal int \u1716;

	// Token: 0x04003610 RID: 13840
	internal spr\u1A7E \u1717;
}
