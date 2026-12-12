using System;

// Token: 0x02000747 RID: 1863
internal sealed class sprᜧ
{
	// Token: 0x0600382B RID: 14379 RVA: 0x002D7A04 File Offset: 0x002D6A04
	internal static int ᜀ(int A_0)
	{
		if (A_0 < 256)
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
				return (int)sprᜧ.\u1712[A_0];
			}
		}
		if (true)
		{
		}
		return (int)sprᜧ.\u1712[256 + spr\u22E9.ᜀ(A_0, 7)];
	}

	// Token: 0x0600382C RID: 14380 RVA: 0x002D7A64 File Offset: 0x002D6A64
	internal void ᜀ(spr\u2312 A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				short[] u = this.\u1716;
				short[] array = this.\u1718.ᜌ;
				int[] array2 = this.\u1718.ᜍ;
				int num = this.\u1718.ᜎ;
				int num2 = this.\u1718.ᜐ;
				int num3 = 0;
				int num4 = 0;
				int num5 = 15;
				for (;;)
				{
					int num6;
					int num8;
					short num9;
					int num10;
					switch (num5)
					{
					case 0:
						num5 = 16;
						continue;
					case 1:
					{
						if (num6 == 0)
						{
							num5 = 18;
							continue;
						}
						int num7 = A_0.ᝣ[--num8];
						num5 = 23;
						continue;
					}
					case 2:
						if (num3 == 0)
						{
							num5 = 17;
							continue;
						}
						goto IL_011E;
					case 3:
						if (A_0.ᝢ[num4] != 0)
						{
							num5 = 36;
							continue;
						}
						num4--;
						num5 = 4;
						continue;
					case 4:
						goto IL_0407;
					case 5:
						u[A_0.ᝣ[A_0.ᝥ] * 2 + 1] = 0;
						num8 = A_0.ᝥ + 1;
						num5 = 7;
						continue;
					case 6:
						return;
					case 7:
						goto IL_03BD;
					case 8:
						num4 = num2;
						num3++;
						num5 = 38;
						continue;
					case 9:
						goto IL_0206;
					case 10:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01F8;
						default:
							if (false)
							{
							}
							goto IL_028D;
						}
						break;
					case 11:
						goto IL_0276;
					case 12:
						A_0.ᝬ += (int)num9 * ((int)array[num6 * 2 + 1] + num10);
						num5 = 21;
						continue;
					case 13:
						num10 = array2[num6 - num];
						num5 = 22;
						continue;
					case 14:
						goto IL_0407;
					case 15:
						goto IL_04CA;
					case 16:
					{
						int num7;
						if ((int)u[num7 * 2 + 1] != num4)
						{
							num5 = 33;
							continue;
						}
						goto IL_0276;
					}
					case 17:
						return;
					case 18:
						num4--;
						num5 = 10;
						continue;
					case 19:
					{
						short[] ᝢ = A_0.ᝢ;
						int num11 = num4;
						ᝢ[num11] += 1;
						num10 = 0;
						if (true)
						{
						}
						num5 = 20;
						continue;
					}
					case 20:
						if (num6 >= num)
						{
							num5 = 13;
							continue;
						}
						goto IL_031A;
					case 21:
						goto IL_02B1;
					case 22:
						goto IL_031A;
					case 23:
					{
						int num7;
						if (num7 <= this.\u1717)
						{
							num5 = 0;
							continue;
						}
						goto IL_0206;
					}
					case 24:
						if (num3 <= 0)
						{
							num5 = 35;
							continue;
						}
						goto IL_011E;
					case 25:
						goto IL_04CA;
					case 26:
						if (num4 > num2)
						{
							num5 = 8;
							continue;
						}
						goto IL_0135;
					case 27:
						num5 = 2;
						continue;
					case 28:
						if (num4 == 0)
						{
							num5 = 6;
							continue;
						}
						num6 = (int)A_0.ᝢ[num4];
						goto IL_01F8;
					case 29:
						goto IL_028D;
					case 30:
						goto IL_03BD;
					case 31:
						if (num6 <= this.\u1717)
						{
							num5 = 19;
							continue;
						}
						goto IL_02B1;
					case 32:
						goto IL_0206;
					case 33:
					{
						int num7;
						A_0.ᝫ = (int)((long)A_0.ᝫ + ((long)num4 - (long)u[num7 * 2 + 1]) * (long)u[num7 * 2]);
						u[num7 * 2 + 1] = (short)num4;
						num5 = 11;
						continue;
					}
					case 34:
						if (num4 > 15)
						{
							num5 = 5;
							continue;
						}
						A_0.ᝢ[num4] = 0;
						num4++;
						num5 = 25;
						continue;
					case 35:
						num4 = num2;
						num5 = 29;
						continue;
					case 36:
					{
						short[] ᝢ2 = A_0.ᝢ;
						int num12 = num4;
						ᝢ2[num12] -= 1;
						A_0.ᝢ[num4 + 1] = A_0.ᝢ[num4 + 1] + 2;
						short[] ᝢ3 = A_0.ᝢ;
						int num13 = num2;
						ᝢ3[num13] -= 1;
						num3 -= 2;
						num5 = 24;
						continue;
					}
					case 37:
						if (array != null)
						{
							num5 = 12;
							continue;
						}
						goto IL_02B1;
					case 38:
						goto IL_0135;
					case 39:
						if (num8 >= 573)
						{
							num5 = 27;
							continue;
						}
						num6 = A_0.ᝣ[num8];
						num4 = (int)(u[(int)(u[num6 * 2 + 1] * 2 + 1)] + 1);
						num5 = 26;
						continue;
					}
					break;
					IL_011E:
					num4 = num2 - 1;
					num5 = 14;
					continue;
					IL_0135:
					u[num6 * 2 + 1] = (short)num4;
					num5 = 31;
					continue;
					IL_01F8:
					num5 = 9;
					continue;
					IL_0206:
					num5 = 1;
					continue;
					IL_0276:
					num6--;
					num5 = 32;
					continue;
					IL_028D:
					num5 = 28;
					continue;
					IL_02B1:
					num8++;
					num5 = 30;
					continue;
					IL_031A:
					num9 = u[num6 * 2];
					A_0.ᝫ += (int)num9 * (num4 + num10);
					num5 = 37;
					continue;
					IL_03BD:
					num5 = 39;
					continue;
					IL_0407:
					num5 = 3;
					continue;
					IL_04CA:
					num5 = 34;
				}
			}
			return;
		}
	}

	// Token: 0x0600382D RID: 14381 RVA: 0x002D7FF4 File Offset: 0x002D6FF4
	internal void ᜁ(spr\u2312 A_0)
	{
		switch (0)
		{
		default:
		{
			short[] u;
			int num2;
			for (;;)
			{
				u = this.\u1716;
				short[] array = this.\u1718.ᜌ;
				int num = this.\u1718.ᜏ;
				num2 = -1;
				A_0.ᝤ = 0;
				A_0.ᝥ = 573;
				int num3 = 0;
				int num4 = 1;
				for (;;)
				{
					int num5;
					switch (num4)
					{
					case 0:
						goto IL_0155;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_012D;
						default:
							if (false)
							{
							}
							goto IL_0155;
						}
						break;
					case 2:
						if (A_0.ᝤ >= 2)
						{
							num4 = 17;
							continue;
						}
						num4 = 18;
						continue;
					case 3:
						if (array != null)
						{
							num4 = 5;
							continue;
						}
						goto IL_012F;
					case 4:
						goto IL_012D;
					case 5:
						if (true)
						{
						}
						A_0.ᝬ -= (int)array[num5 * 2 + 1];
						num4 = 13;
						continue;
					case 6:
						goto IL_03BE;
					case 7:
						goto IL_03BE;
					case 8:
						if (A_0.ᝤ < 2)
						{
							num4 = 9;
							continue;
						}
						goto IL_02B5;
					case 9:
						goto IL_03B0;
					case 10:
						num4 = 4;
						continue;
					case 11:
						if (num3 >= num)
						{
							num4 = 10;
							continue;
						}
						num4 = 14;
						continue;
					case 12:
						goto IL_01A0;
					case 13:
						goto IL_012F;
					case 14:
						if (u[num3 * 2] != 0)
						{
							num4 = 16;
							continue;
						}
						u[num3 * 2 + 1] = 0;
						num4 = 19;
						continue;
					case 15:
						num5 = num;
						num4 = 20;
						continue;
					case 16:
						num2 = (A_0.ᝣ[++A_0.ᝤ] = num3);
						A_0.ᝦ[num3] = 0;
						num4 = 12;
						continue;
					case 17:
						this.\u1717 = num2;
						num3 = A_0.ᝤ / 2;
						num4 = 7;
						continue;
					case 18:
						num5 = (A_0.ᝣ[++A_0.ᝤ] = ((num2 < 2) ? (++num2) : 0));
						u[num5 * 2] = 1;
						A_0.ᝦ[num5] = 0;
						A_0.ᝫ--;
						num4 = 3;
						continue;
					case 19:
						goto IL_01A0;
					case 20:
						goto IL_02B5;
					case 21:
						if (num3 < 1)
						{
							num4 = 15;
							continue;
						}
						A_0.ᜀ(u, num3);
						num3--;
						num4 = 6;
						continue;
					}
					break;
					IL_012F:
					num4 = 2;
					continue;
					IL_012D:
					goto IL_012F;
					IL_0155:
					num4 = 11;
					continue;
					IL_01A0:
					num3++;
					num4 = 0;
					continue;
					IL_02B5:
					num3 = A_0.ᝣ[1];
					A_0.ᝣ[1] = A_0.ᝣ[A_0.ᝤ--];
					A_0.ᜀ(u, 1);
					int num6 = A_0.ᝣ[1];
					A_0.ᝣ[--A_0.ᝥ] = num3;
					A_0.ᝣ[--A_0.ᝥ] = num6;
					u[num5 * 2] = u[num3 * 2] + u[num6 * 2];
					A_0.ᝦ[num5] = Math.Max(A_0.ᝦ[num3], A_0.ᝦ[num6]) + 1;
					u[num3 * 2 + 1] = (u[num6 * 2 + 1] = (short)num5);
					A_0.ᝣ[1] = num5++;
					A_0.ᜀ(u, 1);
					num4 = 8;
					continue;
					IL_03BE:
					num4 = 21;
				}
			}
			IL_03B0:
			A_0.ᝣ[--A_0.ᝥ] = A_0.ᝣ[1];
			this.ᜀ(A_0);
			sprᜧ.ᜀ(u, num2, A_0.ᝢ);
			return;
		}
		}
	}

	// Token: 0x0600382E RID: 14382 RVA: 0x002D841C File Offset: 0x002D741C
	internal static void ᜀ(short[] A_0, int A_1, short[] A_2)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0163:
			goto IL_00FC;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				goto IL_005F;
			}
			break;
		}
		int num;
		short[] array2;
		int num7;
		short num8;
		for (;;)
		{
			IL_002C:
			int num2;
			switch (num)
			{
			case 0:
			{
				if (num2 > A_1)
				{
					num = 2;
					continue;
				}
				int num3 = (int)A_0[num2 * 2 + 1];
				num = 4;
				continue;
			}
			case 1:
				goto IL_0153;
			case 2:
				return;
			case 3:
				goto IL_013B;
			case 4:
			{
				int num3;
				if (num3 != 0)
				{
					num = 6;
					continue;
				}
				goto IL_013B;
			}
			case 5:
				goto IL_0163;
			case 6:
			{
				int num4 = num2 * 2;
				short[] array = array2;
				int num3;
				int num5 = num3;
				short num6;
				array[num5] = (num6 = array[num5]) + 1;
				A_0[num4] = (short)sprᜧ.ᜀ((int)num6, num3);
				num = 3;
				continue;
			}
			case 7:
				if (num7 > 15)
				{
					num = 9;
					continue;
				}
				num8 = (array2[num7] = (short)(num8 + A_2[num7 - 1] << 1));
				num7++;
				num = 8;
				continue;
			case 8:
				goto IL_00D3;
			case 9:
				num2 = 0;
				num = 5;
				continue;
			case 10:
				goto IL_00D3;
			}
			goto IL_005F;
			IL_00D3:
			num = 7;
			continue;
			IL_013B:
			num2++;
			if (true)
			{
			}
			num = 1;
		}
		return;
		IL_0153:
		goto IL_00FC;
		IL_005F:
		array2 = new short[16];
		num8 = 0;
		num7 = 1;
		num = 10;
		goto IL_002C;
		IL_00FC:
		num = 0;
		goto IL_002C;
	}

	// Token: 0x0600382F RID: 14383 RVA: 0x002D8590 File Offset: 0x002D7590
	internal static int ᜀ(int A_0, int A_1)
	{
		int num;
		for (;;)
		{
			num = 0;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_007A;
				case 1:
					goto IL_0020;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007A;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						if (--A_1 <= 0)
						{
							num2 = 0;
							continue;
						}
						goto IL_0020;
					}
					break;
				}
				break;
				IL_0020:
				num |= A_0 & 1;
				A_0 = spr\u22E9.ᜀ(A_0, 1);
				num <<= 1;
				num2 = 2;
			}
		}
		IL_007A:
		return spr\u22E9.ᜀ(num, 1);
	}

	// Token: 0x06003831 RID: 14385 RVA: 0x002D8634 File Offset: 0x002D7634
	// Note: this type is marked as 'beforefieldinit'.
	static sprᜧ()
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
		sprᜧ.ᜎ = new int[]
		{
			0, 0, 0, 0, 0, 0, 0, 0, 1, 1,
			1, 1, 2, 2, 2, 2, 3, 3, 3, 3,
			4, 4, 4, 4, 5, 5, 5, 5, 0
		};
		sprᜧ.ᜏ = new int[]
		{
			0, 0, 0, 0, 1, 1, 2, 2, 3, 3,
			4, 4, 5, 5, 6, 6, 7, 7, 8, 8,
			9, 9, 10, 10, 11, 11, 12, 12, 13, 13
		};
		sprᜧ.ᜐ = new int[]
		{
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 2, 3, 7
		};
		sprᜧ.ᜑ = new byte[]
		{
			16, 17, 18, 0, 8, 7, 9, 6, 10, 5,
			11, 4, 12, 3, 13, 2, 14, 1, 15
		};
		sprᜧ.\u1712 = new byte[]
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
		sprᜧ.\u1713 = new byte[]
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
		sprᜧ.\u1714 = new int[]
		{
			0, 1, 2, 3, 4, 5, 6, 7, 8, 10,
			12, 14, 16, 20, 24, 28, 32, 40, 48, 56,
			64, 80, 96, 112, 128, 160, 192, 224, 0
		};
		sprᜧ.\u1715 = new int[]
		{
			0, 1, 2, 3, 4, 6, 8, 12, 16, 24,
			32, 48, 64, 96, 128, 192, 256, 384, 512, 768,
			1024, 1536, 2048, 3072, 4096, 6144, 8192, 12288, 16384, 24576
		};
	}

	// Token: 0x04002A0E RID: 10766
	private const int ᜀ = 15;

	// Token: 0x04002A0F RID: 10767
	private const int ᜁ = 19;

	// Token: 0x04002A10 RID: 10768
	private const int ᜂ = 30;

	// Token: 0x04002A11 RID: 10769
	private const int ᜃ = 256;

	// Token: 0x04002A12 RID: 10770
	private const int ᜄ = 29;

	// Token: 0x04002A13 RID: 10771
	private const int ᜅ = 286;

	// Token: 0x04002A14 RID: 10772
	private const int ᜆ = 573;

	// Token: 0x04002A15 RID: 10773
	internal const int ᜇ = 7;

	// Token: 0x04002A16 RID: 10774
	internal const int ᜈ = 256;

	// Token: 0x04002A17 RID: 10775
	internal const int ᜉ = 16;

	// Token: 0x04002A18 RID: 10776
	internal const int ᜊ = 17;

	// Token: 0x04002A19 RID: 10777
	internal const int ᜋ = 18;

	// Token: 0x04002A1A RID: 10778
	internal const int ᜌ = 16;

	// Token: 0x04002A1B RID: 10779
	internal const int ᜍ = 512;

	// Token: 0x04002A1C RID: 10780
	internal static readonly int[] ᜎ;

	// Token: 0x04002A1D RID: 10781
	internal static readonly int[] ᜏ;

	// Token: 0x04002A1E RID: 10782
	internal static readonly int[] ᜐ;

	// Token: 0x04002A1F RID: 10783
	internal static readonly byte[] ᜑ;

	// Token: 0x04002A20 RID: 10784
	internal static readonly byte[] \u1712;

	// Token: 0x04002A21 RID: 10785
	internal static readonly byte[] \u1713;

	// Token: 0x04002A22 RID: 10786
	internal static readonly int[] \u1714;

	// Token: 0x04002A23 RID: 10787
	internal static readonly int[] \u1715;

	// Token: 0x04002A24 RID: 10788
	internal short[] \u1716;

	// Token: 0x04002A25 RID: 10789
	internal int \u1717;

	// Token: 0x04002A26 RID: 10790
	internal spr\u247F \u1718;
}
