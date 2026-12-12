using System;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;

// Token: 0x02000C3B RID: 3131
internal class spr\u19F4
{
	// Token: 0x0600610B RID: 24843 RVA: 0x004D1B3C File Offset: 0x004D0B3C
	public spr\u19F4(spr\u1A55 A_0)
	{
		this.ᜫ = A_0;
		this.ᜪ = new spr\u19F4.ᜀ[A_0.ᜃ];
		for (int i = 0; i < A_0.ᜃ; i++)
		{
			this.ᜪ[i] = new spr\u19F4.ᜀ();
			this.ᜬ[i] = -1;
		}
	}

	// Token: 0x0600610C RID: 24844 RVA: 0x004D1BAC File Offset: 0x004D0BAC
	public void ᜀ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 0;
				int num2 = 31;
				for (;;)
				{
					spr\u2387 spr_u;
					spr\u19F4.InverseMethod inverseMethod;
					switch (num2)
					{
					case 0:
						goto IL_05A7;
					case 1:
						goto IL_0143;
					case 2:
						goto IL_03A9;
					case 3:
						goto IL_05A7;
					case 4:
					{
						int num3;
						if (num3 >= 64)
						{
							num2 = 32;
							continue;
						}
						int[] array;
						array[num3] = (int)spr_u.\u1713.ᜁ[num3];
						num3++;
						num2 = 18;
						continue;
					}
					case 5:
						goto IL_03A9;
					case 6:
						goto IL_022D;
					case 7:
						goto IL_03A9;
					case 8:
						goto IL_03A9;
					case 9:
						if (spr_u.ᜌ)
						{
							num2 = 40;
							continue;
						}
						goto IL_05A7;
					case 10:
						num2 = 17;
						continue;
					case 11:
					{
						int num4;
						if (num4 >= 8)
						{
							num2 = 22;
							continue;
						}
						float[] array2;
						int num5;
						int num6;
						array2[num5] = (float)((double)spr_u.\u1713.ᜁ[num5] * spr\u19F4.ᜨ[num6] * spr\u19F4.ᜨ[num4]);
						num5++;
						num4++;
						num2 = 12;
						continue;
					}
					case 12:
						goto IL_0143;
					case 13:
						goto IL_0471;
					case 14:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0134;
						default:
							if (false)
							{
							}
							num2 = 15;
							continue;
						}
						break;
					case 15:
						if (spr_u.\u1713 != null)
						{
							num2 = 24;
							continue;
						}
						goto IL_05A7;
					case 16:
					{
						int num6;
						if (num6 >= 8)
						{
							num2 = 25;
							continue;
						}
						int num4 = 0;
						num2 = 1;
						continue;
					}
					case 17:
						goto IL_0134;
					case 18:
						goto IL_0102;
					case 19:
					{
						int num7;
						switch (num7)
						{
						case 1:
						{
							inverseMethod = spr\u19F4.InverseMethod.idct_1x1_method;
							int num8 = 0;
							num2 = 38;
							continue;
						}
						case 2:
						{
							inverseMethod = spr\u19F4.InverseMethod.idct_2x2_method;
							int num8 = 0;
							num2 = 47;
							continue;
						}
						case 3:
							goto IL_0471;
						case 4:
						{
							inverseMethod = spr\u19F4.InverseMethod.idct_4x4_method;
							int num8 = 0;
							num2 = 28;
							continue;
						}
						default:
							num2 = 21;
							continue;
						}
						break;
					}
					case 20:
						goto IL_017D;
					case 21:
						num2 = 36;
						continue;
					case 22:
					{
						int num6;
						num6++;
						num2 = 46;
						continue;
					}
					case 23:
					{
						int num9;
						if (num9 >= 64)
						{
							num2 = 48;
							continue;
						}
						int[] array3;
						array3[num9] = spr\u1BA7.ᜂ((int)(spr_u.\u1713.ᜁ[num9] * spr\u19F4.ᜧ[num9]), 12);
						num9++;
						num2 = 20;
						continue;
					}
					case 24:
					{
						int num8;
						this.ᜬ[num] = num8;
						J_DCT_METHOD j_DCT_METHOD = (J_DCT_METHOD)num8;
						num2 = 41;
						continue;
					}
					case 25:
						if (true)
						{
						}
						num2 = 0;
						continue;
					case 26:
					{
						int num8;
						if (this.ᜬ[num] != num8)
						{
							num2 = 14;
							continue;
						}
						goto IL_05A7;
					}
					case 27:
						goto IL_05A7;
					case 28:
						goto IL_03A9;
					case 29:
						goto IL_0200;
					case 30:
						num2 = 44;
						continue;
					case 31:
						goto IL_022D;
					case 32:
						num2 = 27;
						continue;
					case 33:
						return;
					case 34:
					{
						if (num >= this.ᜫ.ᜃ)
						{
							num2 = 33;
							continue;
						}
						spr_u = this.ᜫ.\u1719()[num];
						inverseMethod = spr\u19F4.InverseMethod.Unknown;
						int num8 = 0;
						int num7 = spr_u.ᜉ;
						num2 = 19;
						continue;
					}
					case 35:
					{
						J_DCT_METHOD j_DCT_METHOD2;
						switch (j_DCT_METHOD2)
						{
						case J_DCT_METHOD.JDCT_ISLOW:
						{
							inverseMethod = spr\u19F4.InverseMethod.idct_islow_method;
							int num8 = 0;
							num2 = 8;
							continue;
						}
						case J_DCT_METHOD.JDCT_IFAST:
						{
							inverseMethod = spr\u19F4.InverseMethod.idct_ifast_method;
							int num8 = 1;
							num2 = 45;
							continue;
						}
						case J_DCT_METHOD.JDCT_FLOAT:
						{
							inverseMethod = spr\u19F4.InverseMethod.idct_float_method;
							int num8 = 2;
							num2 = 7;
							continue;
						}
						default:
							num2 = 10;
							continue;
						}
						break;
					}
					case 36:
					{
						int num7;
						if (num7 != 8)
						{
							num2 = 37;
							continue;
						}
						J_DCT_METHOD j_DCT_METHOD2 = this.ᜫ.ᜊ;
						num2 = 35;
						continue;
					}
					case 37:
						num2 = 13;
						continue;
					case 38:
						goto IL_03A9;
					case 39:
						goto IL_017D;
					case 40:
						num2 = 26;
						continue;
					case 41:
					{
						J_DCT_METHOD j_DCT_METHOD;
						switch (j_DCT_METHOD)
						{
						case J_DCT_METHOD.JDCT_ISLOW:
						{
							int[] array = this.ᜪ[num].ᜀ;
							int num3 = 0;
							num2 = 42;
							continue;
						}
						case J_DCT_METHOD.JDCT_IFAST:
						{
							int[] array3 = this.ᜪ[num].ᜀ;
							int num9 = 0;
							num2 = 39;
							continue;
						}
						case J_DCT_METHOD.JDCT_FLOAT:
						{
							float[] array2 = this.ᜪ[num].ᜁ;
							int num5 = 0;
							int num6 = 0;
							num2 = 29;
							continue;
						}
						default:
							num2 = 30;
							continue;
						}
						break;
					}
					case 42:
						goto IL_0102;
					case 43:
						goto IL_05A7;
					case 44:
						this.ᜫ.ᜀ(J_MESSAGE_CODE.JERR_NOT_COMPILED);
						num2 = 43;
						continue;
					case 45:
						goto IL_03A9;
					case 46:
						goto IL_0200;
					case 47:
						goto IL_03A9;
					case 48:
						num2 = 3;
						continue;
					}
					break;
					IL_0102:
					num2 = 4;
					continue;
					IL_0134:
					this.ᜫ.ᜀ(J_MESSAGE_CODE.JERR_NOT_COMPILED);
					num2 = 2;
					continue;
					IL_0143:
					num2 = 11;
					continue;
					IL_017D:
					num2 = 23;
					continue;
					IL_0200:
					num2 = 16;
					continue;
					IL_022D:
					num2 = 34;
					continue;
					IL_03A9:
					this.ᜩ[num] = inverseMethod;
					num2 = 9;
					continue;
					IL_0471:
					this.ᜫ.ᜀ(J_MESSAGE_CODE.JERR_BAD_DCTSIZE, new object[] { spr_u.ᜉ });
					num2 = 5;
					continue;
					IL_05A7:
					num++;
					num2 = 6;
				}
			}
			return;
		}
	}

	// Token: 0x0600610D RID: 24845 RVA: 0x004D21AC File Offset: 0x004D11AC
	public void ᜀ(int A_0, short[] A_1, sprừ A_2, int A_3, int A_4)
	{
		for (;;)
		{
			this.ᜭ = A_2;
			spr\u19F4.InverseMethod inverseMethod = this.ᜩ[A_0];
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 1:
					switch (inverseMethod)
					{
					case spr\u19F4.InverseMethod.Unknown:
						goto IL_00E1;
					case spr\u19F4.InverseMethod.idct_1x1_method:
						goto IL_00A0;
					case spr\u19F4.InverseMethod.idct_2x2_method:
						goto IL_00D4;
					case spr\u19F4.InverseMethod.idct_4x4_method:
						goto IL_0093;
					case spr\u19F4.InverseMethod.idct_islow_method:
						goto IL_0060;
					case spr\u19F4.InverseMethod.idct_ifast_method:
						goto IL_00C7;
					case spr\u19F4.InverseMethod.idct_float_method:
						goto IL_00AD;
					default:
						if (true)
						{
						}
						num = 0;
						continue;
					}
					break;
				case 2:
					goto IL_00C5;
				}
				break;
			}
		}
		IL_0060:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00E1:
			this.ᜫ.ᜀ(J_MESSAGE_CODE.JERR_NOT_COMPILED);
			return;
		default:
			if (false)
			{
			}
			this.ᜅ(A_0, A_1, A_3, A_4);
			return;
		}
		IL_0093:
		this.ᜂ(A_0, A_1, A_3, A_4);
		return;
		IL_00A0:
		this.ᜀ(A_0, A_1, A_3, A_4);
		return;
		IL_00AD:
		this.ᜃ(A_0, A_1, A_3, A_4);
		return;
		IL_00C5:
		goto IL_00E1;
		IL_00C7:
		this.ᜄ(A_0, A_1, A_3, A_4);
		return;
		IL_00D4:
		this.ᜁ(A_0, A_1, A_3, A_4);
	}

	// Token: 0x0600610E RID: 24846 RVA: 0x004D22A8 File Offset: 0x004D12A8
	private void ᜅ(int A_0, short[] A_1, int A_2, int A_3)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int[] array = new int[64];
				int num = 0;
				int[] array2 = this.ᜪ[A_0].ᜀ;
				int num2 = 0;
				int num3 = 0;
				int num4 = 8;
				int num5 = 11;
				for (;;)
				{
					byte[] u;
					int num6;
					int num7;
					int num9;
					switch (num5)
					{
					case 0:
						num3 = 0;
						u = this.ᜫ.\u1736;
						num6 = this.ᜫ.\u1737 + 128;
						num7 = 0;
						num5 = 19;
						continue;
					case 1:
						if (array[num3 + 5] == 0)
						{
							num5 = 24;
							continue;
						}
						goto IL_0318;
					case 2:
					{
						int num8 = spr\u19F4.ᜃ((int)A_1[num], array2[num2]) << 2;
						array[num3] = num8;
						array[num3 + 8] = num8;
						array[num3 + 16] = num8;
						array[num3 + 24] = num8;
						array[num3 + 32] = num8;
						array[num3 + 40] = num8;
						array[num3 + 48] = num8;
						array[num3 + 56] = num8;
						num++;
						num2++;
						num3++;
						num5 = 26;
						continue;
					}
					case 3:
						if (A_1[num + 16] == 0)
						{
							num5 = 31;
							continue;
						}
						goto IL_05E4;
					case 4:
						if (true)
						{
						}
						goto IL_0989;
					case 5:
						if (array[num3 + 7] == 0)
						{
							num5 = 18;
							continue;
						}
						goto IL_0318;
					case 6:
						goto IL_0286;
					case 7:
						num5 = 15;
						continue;
					case 8:
						num5 = 25;
						continue;
					case 9:
						if (num4 <= 0)
						{
							num5 = 0;
							continue;
						}
						num5 = 10;
						continue;
					case 10:
						if (A_1[num + 8] == 0)
						{
							num5 = 12;
							continue;
						}
						goto IL_05E4;
					case 11:
						goto IL_0989;
					case 12:
						num5 = 3;
						continue;
					case 13:
						num5 = 1;
						continue;
					case 14:
						return;
					case 15:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0318;
						default:
							if (false)
							{
							}
							if (A_1[num + 48] == 0)
							{
								num5 = 27;
								continue;
							}
							goto IL_05E4;
						}
						break;
					case 16:
						if (array[num3 + 6] == 0)
						{
							num5 = 38;
							continue;
						}
						goto IL_0318;
					case 17:
						if (array[num3 + 4] == 0)
						{
							num5 = 13;
							continue;
						}
						goto IL_0318;
					case 18:
					{
						byte b = u[(num6 + spr\u1BA7.ᜂ(array[num3], 5)) & 1023];
						this.ᜭ.ᜀ(num9)[A_3] = b;
						this.ᜭ.ᜀ(num9)[A_3 + 1] = b;
						this.ᜭ.ᜀ(num9)[A_3 + 2] = b;
						this.ᜭ.ᜀ(num9)[A_3 + 3] = b;
						this.ᜭ.ᜀ(num9)[A_3 + 4] = b;
						this.ᜭ.ᜀ(num9)[A_3 + 5] = b;
						this.ᜭ.ᜀ(num9)[A_3 + 6] = b;
						this.ᜭ.ᜀ(num9)[A_3 + 7] = b;
						num3 += 8;
						num5 = 39;
						continue;
					}
					case 19:
						goto IL_05BF;
					case 20:
						if (array[num3 + 1] == 0)
						{
							num5 = 8;
							continue;
						}
						goto IL_0318;
					case 21:
						if (num7 >= 8)
						{
							num5 = 14;
							continue;
						}
						num9 = A_2 + num7;
						num5 = 20;
						continue;
					case 22:
						if (A_1[num + 56] == 0)
						{
							num5 = 2;
							continue;
						}
						goto IL_05E4;
					case 23:
						goto IL_096D;
					case 24:
						num5 = 16;
						continue;
					case 25:
						if (array[num3 + 2] == 0)
						{
							num5 = 29;
							continue;
						}
						goto IL_0318;
					case 26:
						goto IL_096D;
					case 27:
						num5 = 22;
						continue;
					case 28:
						num5 = 17;
						continue;
					case 29:
						num5 = 37;
						continue;
					case 30:
						if (A_1[num + 32] == 0)
						{
							num5 = 32;
							continue;
						}
						goto IL_05E4;
					case 31:
						num5 = 33;
						continue;
					case 32:
						num5 = 35;
						continue;
					case 33:
						if (A_1[num + 24] == 0)
						{
							num5 = 34;
							continue;
						}
						goto IL_05E4;
					case 34:
						num5 = 30;
						continue;
					case 35:
						if (A_1[num + 40] == 0)
						{
							num5 = 7;
							continue;
						}
						goto IL_05E4;
					case 36:
						goto IL_05BF;
					case 37:
						if (array[num3 + 3] == 0)
						{
							num5 = 28;
							continue;
						}
						goto IL_0318;
					case 38:
						num5 = 5;
						continue;
					case 39:
						goto IL_0286;
					}
					break;
					IL_0286:
					num7++;
					num5 = 36;
					continue;
					IL_0318:
					int num10 = array[num3 + 2];
					int num11 = array[num3 + 6];
					int num12 = (num10 + num11) * 4433;
					int num13 = num12 + num11 * -15137;
					int num14 = num12 + num10 * 6270;
					int num15 = array[num3] + array[num3 + 4] << 13;
					int num16 = array[num3] - array[num3 + 4] << 13;
					int num17 = num15 + num14;
					int num18 = num15 - num14;
					int num19 = num16 + num13;
					int num20 = num16 - num13;
					num15 = array[num3 + 7];
					num16 = array[num3 + 5];
					num13 = array[num3 + 3];
					num14 = array[num3 + 1];
					num12 = num15 + num14;
					num10 = num16 + num13;
					num11 = num15 + num13;
					int num21 = num16 + num14;
					int num22 = (num11 + num21) * 9633;
					num15 *= 2446;
					num16 *= 16819;
					num13 *= 25172;
					num14 *= 12299;
					num12 *= -7373;
					num10 *= -20995;
					num11 *= -16069;
					num21 *= -3196;
					num11 += num22;
					num21 += num22;
					num15 += num12 + num11;
					num16 += num10 + num21;
					num13 += num10 + num11;
					num14 += num12 + num21;
					this.ᜭ.ᜀ(num9)[A_3] = u[(num6 + spr\u1BA7.ᜂ(num17 + num14, 18)) & 1023];
					this.ᜭ.ᜀ(num9)[A_3 + 7] = u[(num6 + spr\u1BA7.ᜂ(num17 - num14, 18)) & 1023];
					this.ᜭ.ᜀ(num9)[A_3 + 1] = u[(num6 + spr\u1BA7.ᜂ(num19 + num13, 18)) & 1023];
					this.ᜭ.ᜀ(num9)[A_3 + 6] = u[(num6 + spr\u1BA7.ᜂ(num19 - num13, 18)) & 1023];
					this.ᜭ.ᜀ(num9)[A_3 + 2] = u[(num6 + spr\u1BA7.ᜂ(num20 + num16, 18)) & 1023];
					this.ᜭ.ᜀ(num9)[A_3 + 5] = u[(num6 + spr\u1BA7.ᜂ(num20 - num16, 18)) & 1023];
					this.ᜭ.ᜀ(num9)[A_3 + 3] = u[(num6 + spr\u1BA7.ᜂ(num18 + num15, 18)) & 1023];
					this.ᜭ.ᜀ(num9)[A_3 + 4] = u[(num6 + spr\u1BA7.ᜂ(num18 - num15, 18)) & 1023];
					num3 += 8;
					num5 = 6;
					continue;
					IL_05BF:
					num5 = 21;
					continue;
					IL_05E4:
					int num23 = spr\u19F4.ᜃ((int)A_1[num + 16], array2[num2 + 16]);
					int num24 = spr\u19F4.ᜃ((int)A_1[num + 48], array2[num2 + 48]);
					int num25 = (num23 + num24) * 4433;
					int num26 = num25 + num24 * -15137;
					int num27 = num25 + num23 * 6270;
					num23 = spr\u19F4.ᜃ((int)A_1[num], array2[num2]);
					num24 = spr\u19F4.ᜃ((int)A_1[num + 32], array2[num2 + 32]);
					int num28 = num23 + num24 << 13;
					int num29 = num23 - num24 << 13;
					int num30 = num28 + num27;
					int num31 = num28 - num27;
					int num32 = num29 + num26;
					int num33 = num29 - num26;
					num28 = spr\u19F4.ᜃ((int)A_1[num + 56], array2[num2 + 56]);
					num29 = spr\u19F4.ᜃ((int)A_1[num + 40], array2[num2 + 40]);
					num26 = spr\u19F4.ᜃ((int)A_1[num + 24], array2[num2 + 24]);
					num27 = spr\u19F4.ᜃ((int)A_1[num + 8], array2[num2 + 8]);
					num25 = num28 + num27;
					num23 = num29 + num26;
					num24 = num28 + num26;
					int num34 = num29 + num27;
					int num35 = (num24 + num34) * 9633;
					num28 *= 2446;
					num29 *= 16819;
					num26 *= 25172;
					num27 *= 12299;
					num25 *= -7373;
					num23 *= -20995;
					num24 *= -16069;
					num34 *= -3196;
					num24 += num35;
					num34 += num35;
					num28 += num25 + num24;
					num29 += num23 + num34;
					num26 += num23 + num24;
					num27 += num25 + num34;
					array[num3] = spr\u1BA7.ᜂ(num30 + num27, 11);
					array[num3 + 56] = spr\u1BA7.ᜂ(num30 - num27, 11);
					array[num3 + 8] = spr\u1BA7.ᜂ(num32 + num26, 11);
					array[num3 + 48] = spr\u1BA7.ᜂ(num32 - num26, 11);
					array[num3 + 16] = spr\u1BA7.ᜂ(num33 + num29, 11);
					array[num3 + 40] = spr\u1BA7.ᜂ(num33 - num29, 11);
					array[num3 + 24] = spr\u1BA7.ᜂ(num31 + num28, 11);
					array[num3 + 32] = spr\u1BA7.ᜂ(num31 - num28, 11);
					num++;
					num2++;
					num3++;
					num5 = 23;
					continue;
					IL_096D:
					num4--;
					num5 = 4;
					continue;
					IL_0989:
					num5 = 9;
				}
			}
			return;
		}
	}

	// Token: 0x0600610F RID: 24847 RVA: 0x004D2CDC File Offset: 0x004D1CDC
	private static int ᜃ(int A_0, int A_1)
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
		return A_0 * A_1;
	}

	// Token: 0x06006110 RID: 24848 RVA: 0x004D2D1C File Offset: 0x004D1D1C
	private void ᜄ(int A_0, short[] A_1, int A_2, int A_3)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int[] array = new int[64];
				int num = 0;
				int num2 = 0;
				int[] array2 = this.ᜪ[A_0].ᜀ;
				int num3 = 0;
				int num4 = 8;
				int num5 = 17;
				for (;;)
				{
					byte[] u;
					int num6;
					int num7;
					int num9;
					switch (num5)
					{
					case 0:
						return;
					case 1:
						num5 = 25;
						continue;
					case 2:
						if (array[num2 + 4] == 0)
						{
							num5 = 26;
							continue;
						}
						goto IL_0311;
					case 3:
						if (array[num2 + 1] == 0)
						{
							num5 = 22;
							continue;
						}
						goto IL_0311;
					case 4:
						if (A_1[num + 48] == 0)
						{
							num5 = 10;
							continue;
						}
						goto IL_057E;
					case 5:
						num5 = 30;
						continue;
					case 6:
						num5 = 13;
						continue;
					case 7:
						num2 = 0;
						u = this.ᜫ.\u1736;
						num6 = this.ᜫ.\u1737 + 128;
						num7 = 0;
						num5 = 31;
						continue;
					case 8:
						if (A_1[num + 16] == 0)
						{
							num5 = 19;
							continue;
						}
						goto IL_057E;
					case 9:
						if (array[num2 + 2] == 0)
						{
							num5 = 18;
							continue;
						}
						goto IL_0311;
					case 10:
						num5 = 16;
						continue;
					case 11:
						num5 = 2;
						continue;
					case 12:
					{
						int num8 = spr\u19F4.ᜁ(A_1[num], array2[num3]);
						array[num2] = num8;
						array[num2 + 8] = num8;
						array[num2 + 16] = num8;
						array[num2 + 24] = num8;
						array[num2 + 32] = num8;
						array[num2 + 40] = num8;
						array[num2 + 48] = num8;
						array[num2 + 56] = num8;
						num++;
						num3++;
						num2++;
						if (true)
						{
						}
						num5 = 35;
						continue;
					}
					case 13:
						if (A_1[num + 32] == 0)
						{
							num5 = 1;
							continue;
						}
						goto IL_057E;
					case 14:
						if (array[num2 + 6] == 0)
						{
							num5 = 5;
							continue;
						}
						goto IL_0311;
					case 15:
					{
						byte b = u[(num6 + spr\u19F4.ᜀ(array[num2], 5)) & 1023];
						this.ᜭ.ᜀ(num9)[A_3] = b;
						this.ᜭ.ᜀ(num9)[A_3 + 1] = b;
						this.ᜭ.ᜀ(num9)[A_3 + 2] = b;
						this.ᜭ.ᜀ(num9)[A_3 + 3] = b;
						this.ᜭ.ᜀ(num9)[A_3 + 4] = b;
						this.ᜭ.ᜀ(num9)[A_3 + 5] = b;
						this.ᜭ.ᜀ(num9)[A_3 + 6] = b;
						this.ᜭ.ᜀ(num9)[A_3 + 7] = b;
						num2 += 8;
						num5 = 20;
						continue;
					}
					case 16:
						if (A_1[num + 56] == 0)
						{
							num5 = 12;
							continue;
						}
						goto IL_057E;
					case 17:
						goto IL_089B;
					case 18:
						num5 = 21;
						continue;
					case 19:
						num5 = 23;
						continue;
					case 20:
						goto IL_029C;
					case 21:
						if (array[num2 + 3] == 0)
						{
							num5 = 11;
							continue;
						}
						goto IL_0311;
					case 22:
						num5 = 9;
						continue;
					case 23:
						if (A_1[num + 24] == 0)
						{
							num5 = 6;
							continue;
						}
						goto IL_057E;
					case 24:
						if (num7 >= 8)
						{
							num5 = 0;
							continue;
						}
						num9 = A_2 + num7;
						num5 = 3;
						continue;
					case 25:
						if (A_1[num + 40] == 0)
						{
							num5 = 32;
							continue;
						}
						goto IL_057E;
					case 26:
						num5 = 38;
						continue;
					case 27:
						if (num4 <= 0)
						{
							num5 = 7;
							continue;
						}
						num5 = 34;
						continue;
					case 28:
						goto IL_0559;
					case 29:
						goto IL_0887;
					case 30:
						if (array[num2 + 7] == 0)
						{
							num5 = 15;
							continue;
						}
						goto IL_0311;
					case 31:
						goto IL_0559;
					case 32:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_08E7;
						default:
							if (false)
							{
							}
							num5 = 4;
							continue;
						}
						break;
					case 33:
						goto IL_08E7;
					case 34:
						if (A_1[num + 8] == 0)
						{
							num5 = 33;
							continue;
						}
						goto IL_057E;
					case 35:
						goto IL_0887;
					case 36:
						goto IL_089B;
					case 37:
						num5 = 14;
						continue;
					case 38:
						if (array[num2 + 5] == 0)
						{
							num5 = 37;
							continue;
						}
						goto IL_0311;
					case 39:
						goto IL_029C;
					}
					break;
					IL_029C:
					num7++;
					num5 = 28;
					continue;
					IL_0311:
					int num10 = array[num2] + array[num2 + 4];
					int num11 = array[num2] - array[num2 + 4];
					int num12 = array[num2 + 2] + array[num2 + 6];
					int num13 = spr\u19F4.ᜂ(array[num2 + 2] - array[num2 + 6], 362) - num12;
					int num14 = num10 + num12;
					int num15 = num10 - num12;
					int num16 = num11 + num13;
					int num17 = num11 - num13;
					int num18 = array[num2 + 5] + array[num2 + 3];
					int num19 = array[num2 + 5] - array[num2 + 3];
					int num20 = array[num2 + 1] + array[num2 + 7];
					int num21 = array[num2 + 1] - array[num2 + 7];
					int num22 = num20 + num18;
					num11 = spr\u19F4.ᜂ(num20 - num18, 362);
					int num23 = spr\u19F4.ᜂ(num19 + num21, 473);
					num10 = spr\u19F4.ᜂ(num21, 277) - num23;
					num13 = spr\u19F4.ᜂ(num19, -669) + num23;
					int num24 = num13 - num22;
					int num25 = num11 - num24;
					int num26 = num10 + num25;
					this.ᜭ.ᜀ(num9)[A_3] = u[(num6 + spr\u19F4.ᜀ(num14 + num22, 5)) & 1023];
					this.ᜭ.ᜀ(num9)[A_3 + 7] = u[(num6 + spr\u19F4.ᜀ(num14 - num22, 5)) & 1023];
					this.ᜭ.ᜀ(num9)[A_3 + 1] = u[(num6 + spr\u19F4.ᜀ(num16 + num24, 5)) & 1023];
					this.ᜭ.ᜀ(num9)[A_3 + 6] = u[(num6 + spr\u19F4.ᜀ(num16 - num24, 5)) & 1023];
					this.ᜭ.ᜀ(num9)[A_3 + 2] = u[(num6 + spr\u19F4.ᜀ(num17 + num25, 5)) & 1023];
					this.ᜭ.ᜀ(num9)[A_3 + 5] = u[(num6 + spr\u19F4.ᜀ(num17 - num25, 5)) & 1023];
					this.ᜭ.ᜀ(num9)[A_3 + 4] = u[(num6 + spr\u19F4.ᜀ(num15 + num26, 5)) & 1023];
					this.ᜭ.ᜀ(num9)[A_3 + 3] = u[(num6 + spr\u19F4.ᜀ(num15 - num26, 5)) & 1023];
					num2 += 8;
					num5 = 39;
					continue;
					IL_0559:
					num5 = 24;
					continue;
					IL_057E:
					int num27 = spr\u19F4.ᜁ(A_1[num], array2[num3]);
					int num28 = spr\u19F4.ᜁ(A_1[num + 16], array2[num3 + 16]);
					int num29 = spr\u19F4.ᜁ(A_1[num + 32], array2[num3 + 32]);
					int num30 = spr\u19F4.ᜁ(A_1[num + 48], array2[num3 + 48]);
					int num31 = num27 + num29;
					int num32 = num27 - num29;
					int num33 = num28 + num30;
					int num34 = spr\u19F4.ᜂ(num28 - num30, 362) - num33;
					num27 = num31 + num33;
					num30 = num31 - num33;
					num28 = num32 + num34;
					num29 = num32 - num34;
					int num35 = spr\u19F4.ᜁ(A_1[num + 8], array2[num3 + 8]);
					int num36 = spr\u19F4.ᜁ(A_1[num + 24], array2[num3 + 24]);
					int num37 = spr\u19F4.ᜁ(A_1[num + 40], array2[num3 + 40]);
					int num38 = spr\u19F4.ᜁ(A_1[num + 56], array2[num3 + 56]);
					int num39 = num37 + num36;
					int num40 = num37 - num36;
					int num41 = num35 + num38;
					int num42 = num35 - num38;
					num38 = num41 + num39;
					num32 = spr\u19F4.ᜂ(num41 - num39, 362);
					int num43 = spr\u19F4.ᜂ(num40 + num42, 473);
					num31 = spr\u19F4.ᜂ(num42, 277) - num43;
					num34 = spr\u19F4.ᜂ(num40, -669) + num43;
					num37 = num34 - num38;
					num36 = num32 - num37;
					num35 = num31 + num36;
					array[num2] = num27 + num38;
					array[num2 + 56] = num27 - num38;
					array[num2 + 8] = num28 + num37;
					array[num2 + 48] = num28 - num37;
					array[num2 + 16] = num29 + num36;
					array[num2 + 40] = num29 - num36;
					array[num2 + 32] = num30 + num35;
					array[num2 + 24] = num30 - num35;
					num++;
					num3++;
					num2++;
					num5 = 29;
					continue;
					IL_0887:
					num4--;
					num5 = 36;
					continue;
					IL_089B:
					num5 = 27;
					continue;
					IL_08E7:
					num5 = 8;
				}
			}
			return;
		}
	}

	// Token: 0x06006111 RID: 24849 RVA: 0x004D3660 File Offset: 0x004D2660
	private static int ᜂ(int A_0, int A_1)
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
		return spr\u1BA7.ᜃ(A_0 * A_1, 8);
	}

	// Token: 0x06006112 RID: 24850 RVA: 0x004D36A4 File Offset: 0x004D26A4
	private static int ᜁ(short A_0, int A_1)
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
		return (int)A_0 * A_1;
	}

	// Token: 0x06006113 RID: 24851 RVA: 0x004D36E4 File Offset: 0x004D26E4
	private static int ᜁ(int A_0, int A_1)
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
		return A_0 >> A_1;
	}

	// Token: 0x06006114 RID: 24852 RVA: 0x004D3728 File Offset: 0x004D2728
	private static int ᜀ(int A_0, int A_1)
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
		return spr\u19F4.ᜁ(A_0, A_1);
	}

	// Token: 0x06006115 RID: 24853 RVA: 0x004D376C File Offset: 0x004D276C
	private void ᜃ(int A_0, short[] A_1, int A_2, int A_3)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				float[] array = new float[64];
				int num = 0;
				int num2 = 0;
				float[] array2 = this.ᜪ[A_0].ᜁ;
				int num3 = 0;
				int num4 = 8;
				int num5 = 4;
				for (;;)
				{
					switch (num5)
					{
					case 0:
						num5 = 17;
						continue;
					case 1:
						goto IL_01D4;
					case 2:
						if (A_1[num + 48] == 0)
						{
							num5 = 12;
							continue;
						}
						goto IL_04B6;
					case 3:
						return;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_020D;
						default:
							if (false)
							{
							}
							goto IL_01D4;
						}
						break;
					case 5:
					{
						num2 = 0;
						byte[] u = this.ᜫ.\u1736;
						int num6 = this.ᜫ.\u1737 + 128;
						int num7 = 0;
						num5 = 6;
						continue;
					}
					case 6:
						goto IL_01F9;
					case 7:
						if (A_1[num + 16] == 0)
						{
							num5 = 20;
							continue;
						}
						goto IL_04B6;
					case 8:
						num5 = 19;
						continue;
					case 9:
						if (A_1[num + 8] == 0)
						{
							num5 = 13;
							continue;
						}
						goto IL_04B6;
					case 10:
						goto IL_00C4;
					case 11:
					{
						float num8 = spr\u19F4.ᜀ(A_1[num], array2[num3]);
						array[num2] = num8;
						array[num2 + 8] = num8;
						array[num2 + 16] = num8;
						array[num2 + 24] = num8;
						array[num2 + 32] = num8;
						array[num2 + 40] = num8;
						array[num2 + 48] = num8;
						array[num2 + 56] = num8;
						num++;
						num3++;
						num2++;
						num5 = 18;
						continue;
					}
					case 12:
						num5 = 22;
						continue;
					case 13:
						num5 = 7;
						continue;
					case 14:
					{
						int num7;
						if (num7 >= 8)
						{
							goto IL_020D;
						}
						float num9 = array[num2] + array[num2 + 4];
						float num10 = array[num2] - array[num2 + 4];
						float num11 = array[num2 + 2] + array[num2 + 6];
						float num12 = (array[num2 + 2] - array[num2 + 6]) * 1.4142135f - num11;
						float num13 = num9 + num11;
						float num14 = num9 - num11;
						float num15 = num10 + num12;
						float num16 = num10 - num12;
						float num17 = array[num2 + 5] + array[num2 + 3];
						float num18 = array[num2 + 5] - array[num2 + 3];
						float num19 = array[num2 + 1] + array[num2 + 7];
						float num20 = array[num2 + 1] - array[num2 + 7];
						float num21 = num19 + num17;
						num10 = (num19 - num17) * 1.4142135f;
						float num22 = (num18 + num20) * 1.847759f;
						num9 = 1.0823922f * num20 - num22;
						num12 = -2.613126f * num18 + num22;
						float num23 = num12 - num21;
						float num24 = num10 - num23;
						float num25 = num9 + num24;
						int num26 = A_2 + num7;
						byte[] u;
						int num6;
						this.ᜭ.ᜀ(num26)[A_3] = u[(num6 + spr\u1BA7.ᜂ((int)(num13 + num21), 3)) & 1023];
						this.ᜭ.ᜀ(num26)[A_3 + 7] = u[(num6 + spr\u1BA7.ᜂ((int)(num13 - num21), 3)) & 1023];
						this.ᜭ.ᜀ(num26)[A_3 + 1] = u[(num6 + spr\u1BA7.ᜂ((int)(num15 + num23), 3)) & 1023];
						this.ᜭ.ᜀ(num26)[A_3 + 6] = u[(num6 + spr\u1BA7.ᜂ((int)(num15 - num23), 3)) & 1023];
						this.ᜭ.ᜀ(num26)[A_3 + 2] = u[(num6 + spr\u1BA7.ᜂ((int)(num16 + num24), 3)) & 1023];
						this.ᜭ.ᜀ(num26)[A_3 + 5] = u[(num6 + spr\u1BA7.ᜂ((int)(num16 - num24), 3)) & 1023];
						this.ᜭ.ᜀ(num26)[A_3 + 4] = u[(num6 + spr\u1BA7.ᜂ((int)(num14 + num25), 3)) & 1023];
						this.ᜭ.ᜀ(num26)[A_3 + 3] = u[(num6 + spr\u1BA7.ᜂ((int)(num14 - num25), 3)) & 1023];
						num2 += 8;
						num7++;
						num5 = 23;
						continue;
					}
					case 15:
						num5 = 2;
						continue;
					case 16:
						if (A_1[num + 24] == 0)
						{
							num5 = 0;
							continue;
						}
						goto IL_04B6;
					case 17:
						if (A_1[num + 32] == 0)
						{
							num5 = 8;
							continue;
						}
						goto IL_04B6;
					case 18:
						goto IL_00C4;
					case 19:
						if (true)
						{
						}
						if (A_1[num + 40] == 0)
						{
							num5 = 15;
							continue;
						}
						goto IL_04B6;
					case 20:
						num5 = 16;
						continue;
					case 21:
						if (num4 <= 0)
						{
							num5 = 5;
							continue;
						}
						num5 = 9;
						continue;
					case 22:
						if (A_1[num + 56] == 0)
						{
							num5 = 11;
							continue;
						}
						goto IL_04B6;
					case 23:
						goto IL_01F9;
					}
					break;
					IL_00C4:
					num4--;
					num5 = 1;
					continue;
					IL_01D4:
					num5 = 21;
					continue;
					IL_01F9:
					num5 = 14;
					continue;
					IL_020D:
					num5 = 3;
					continue;
					IL_04B6:
					float num27 = spr\u19F4.ᜀ(A_1[num], array2[num3]);
					float num28 = spr\u19F4.ᜀ(A_1[num + 16], array2[num3 + 16]);
					float num29 = spr\u19F4.ᜀ(A_1[num + 32], array2[num3 + 32]);
					float num30 = spr\u19F4.ᜀ(A_1[num + 48], array2[num3 + 48]);
					float num31 = num27 + num29;
					float num32 = num27 - num29;
					float num33 = num28 + num30;
					float num34 = (num28 - num30) * 1.4142135f - num33;
					num27 = num31 + num33;
					num30 = num31 - num33;
					num28 = num32 + num34;
					num29 = num32 - num34;
					float num35 = spr\u19F4.ᜀ(A_1[num + 8], array2[num3 + 8]);
					float num36 = spr\u19F4.ᜀ(A_1[num + 24], array2[num3 + 24]);
					float num37 = spr\u19F4.ᜀ(A_1[num + 40], array2[num3 + 40]);
					float num38 = spr\u19F4.ᜀ(A_1[num + 56], array2[num3 + 56]);
					float num39 = num37 + num36;
					float num40 = num37 - num36;
					float num41 = num35 + num38;
					float num42 = num35 - num38;
					num38 = num41 + num39;
					num32 = (num41 - num39) * 1.4142135f;
					float num43 = (num40 + num42) * 1.847759f;
					num31 = 1.0823922f * num42 - num43;
					num34 = -2.613126f * num40 + num43;
					num37 = num34 - num38;
					num36 = num32 - num37;
					num35 = num31 + num36;
					array[num2] = num27 + num38;
					array[num2 + 56] = num27 - num38;
					array[num2 + 8] = num28 + num37;
					array[num2 + 48] = num28 - num37;
					array[num2 + 16] = num29 + num36;
					array[num2 + 40] = num29 - num36;
					array[num2 + 32] = num30 + num35;
					array[num2 + 24] = num30 - num35;
					num++;
					num3++;
					num2++;
					num5 = 10;
				}
			}
			return;
		}
	}

	// Token: 0x06006116 RID: 24854 RVA: 0x004D3E64 File Offset: 0x004D2E64
	private static float ᜀ(short A_0, float A_1)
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
		return (float)A_0 * A_1;
	}

	// Token: 0x06006117 RID: 24855 RVA: 0x004D3EA4 File Offset: 0x004D2EA4
	private void ᜂ(int A_0, short[] A_1, int A_2, int A_3)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int[] array = new int[32];
				int num = 0;
				int num2 = 0;
				int[] array2 = this.ᜪ[A_0].ᜀ;
				int num3 = 0;
				int num4 = 8;
				int num5 = 5;
				for (;;)
				{
					byte[] u;
					int num6;
					int num7;
					int num8;
					switch (num5)
					{
					case 0:
						if (A_1[num + 16] == 0)
						{
							num5 = 34;
							continue;
						}
						goto IL_0413;
					case 1:
						num5 = 37;
						continue;
					case 2:
						if (A_1[num + 24] == 0)
						{
							num5 = 31;
							continue;
						}
						goto IL_0413;
					case 3:
						num5 = 11;
						continue;
					case 4:
						num5 = 0;
						continue;
					case 5:
						goto IL_0251;
					case 6:
						if (array[num2 + 1] == 0)
						{
							num5 = 3;
							continue;
						}
						goto IL_029E;
					case 7:
						if (A_1[num + 40] == 0)
						{
							num5 = 30;
							continue;
						}
						goto IL_0413;
					case 8:
						if (array[num2 + 6] == 0)
						{
							num5 = 15;
							continue;
						}
						goto IL_029E;
					case 9:
						if (A_1[num + 48] == 0)
						{
							num5 = 1;
							continue;
						}
						goto IL_0413;
					case 10:
						if (array[num2 + 5] == 0)
						{
							num5 = 35;
							continue;
						}
						goto IL_029E;
					case 11:
						if (array[num2 + 2] == 0)
						{
							num5 = 12;
							continue;
						}
						goto IL_029E;
					case 12:
						num5 = 28;
						continue;
					case 13:
						if (array[num2 + 7] == 0)
						{
							num5 = 20;
							continue;
						}
						goto IL_029E;
					case 14:
						if (num4 <= 0)
						{
							num5 = 18;
							continue;
						}
						num5 = 21;
						continue;
					case 15:
						num5 = 13;
						continue;
					case 16:
						return;
					case 17:
						goto IL_0658;
					case 18:
						u = this.ᜫ.\u1736;
						num6 = this.ᜫ.\u1737 + 128;
						num2 = 0;
						num7 = 0;
						num5 = 32;
						continue;
					case 19:
						goto IL_0232;
					case 20:
					{
						byte b = u[(num6 + spr\u1BA7.ᜂ(array[num2], 5)) & 1023];
						this.ᜭ.ᜀ(num8)[A_3] = b;
						this.ᜭ.ᜀ(num8)[A_3 + 1] = b;
						this.ᜭ.ᜀ(num8)[A_3 + 2] = b;
						this.ᜭ.ᜀ(num8)[A_3 + 3] = b;
						num2 += 8;
						num5 = 19;
						continue;
					}
					case 21:
						if (num4 != 4)
						{
							num5 = 23;
							continue;
						}
						goto IL_0658;
					case 22:
						if (num7 >= 4)
						{
							num5 = 16;
							continue;
						}
						num8 = A_2 + num7;
						num5 = 6;
						continue;
					case 23:
						num5 = 26;
						continue;
					case 24:
						num5 = 10;
						continue;
					case 25:
						goto IL_0658;
					case 26:
						if (A_1[num + 8] != 0)
						{
							goto IL_0413;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_024C;
						default:
							if (false)
							{
							}
							num5 = 4;
							continue;
						}
						break;
					case 27:
					{
						int num9 = spr\u19F4.ᜀ(A_1[num], array2[num3]) << 2;
						array[num2] = num9;
						array[num2 + 8] = num9;
						array[num2 + 16] = num9;
						array[num2 + 24] = num9;
						num5 = 17;
						continue;
					}
					case 28:
						if (array[num2 + 3] == 0)
						{
							num5 = 24;
							continue;
						}
						goto IL_029E;
					case 29:
						goto IL_0232;
					case 30:
						num5 = 9;
						continue;
					case 31:
						num5 = 7;
						continue;
					case 32:
						goto IL_03EE;
					case 33:
						goto IL_0251;
					case 34:
						num5 = 2;
						continue;
					case 35:
						num5 = 8;
						continue;
					case 36:
						goto IL_024C;
					case 37:
						if (A_1[num + 56] == 0)
						{
							num5 = 27;
							continue;
						}
						goto IL_0413;
					}
					break;
					IL_0232:
					if (true)
					{
					}
					num7++;
					num5 = 36;
					continue;
					IL_0251:
					num5 = 14;
					continue;
					IL_029E:
					int num10 = array[num2] << 14;
					int num11 = array[num2 + 2] * 15137 + array[num2 + 6] * -6270;
					int num12 = num10 + num11;
					int num13 = num10 - num11;
					int num14 = array[num2 + 7];
					int num15 = array[num2 + 5];
					int num16 = array[num2 + 3];
					int num17 = array[num2 + 1];
					num10 = num14 * -1730 + num15 * 11893 + num16 * -17799 + num17 * 8697;
					num11 = num14 * -4176 + num15 * -4926 + num16 * 7373 + num17 * 20995;
					this.ᜭ.ᜀ(num8)[A_3] = u[(num6 + spr\u1BA7.ᜂ(num12 + num11, 19)) & 1023];
					this.ᜭ.ᜀ(num8)[A_3 + 3] = u[(num6 + spr\u1BA7.ᜂ(num12 - num11, 19)) & 1023];
					this.ᜭ.ᜀ(num8)[A_3 + 1] = u[(num6 + spr\u1BA7.ᜂ(num13 + num10, 19)) & 1023];
					this.ᜭ.ᜀ(num8)[A_3 + 2] = u[(num6 + spr\u1BA7.ᜂ(num13 - num10, 19)) & 1023];
					num2 += 8;
					num5 = 29;
					continue;
					IL_03EE:
					num5 = 22;
					continue;
					IL_024C:
					goto IL_03EE;
					IL_0413:
					int num18 = spr\u19F4.ᜀ(A_1[num], array2[num3]);
					num18 <<= 14;
					int num19 = spr\u19F4.ᜀ(A_1[num + 16], array2[num3 + 16]);
					int num20 = spr\u19F4.ᜀ(A_1[num + 48], array2[num3 + 48]);
					int num21 = num19 * 15137 + num20 * -6270;
					int num22 = num18 + num21;
					int num23 = num18 - num21;
					int num24 = spr\u19F4.ᜀ(A_1[num + 56], array2[num3 + 56]);
					num19 = spr\u19F4.ᜀ(A_1[num + 40], array2[num3 + 40]);
					num20 = spr\u19F4.ᜀ(A_1[num + 24], array2[num3 + 24]);
					int num25 = spr\u19F4.ᜀ(A_1[num + 8], array2[num3 + 8]);
					num18 = num24 * -1730 + num19 * 11893 + num20 * -17799 + num25 * 8697;
					num21 = num24 * -4176 + num19 * -4926 + num20 * 7373 + num25 * 20995;
					array[num2] = spr\u1BA7.ᜂ(num22 + num21, 12);
					array[num2 + 24] = spr\u1BA7.ᜂ(num22 - num21, 12);
					array[num2 + 8] = spr\u1BA7.ᜂ(num23 + num18, 12);
					array[num2 + 16] = spr\u1BA7.ᜂ(num23 - num18, 12);
					num5 = 25;
					continue;
					IL_0658:
					num++;
					num3++;
					num2++;
					num4--;
					num5 = 33;
				}
			}
			return;
		}
	}

	// Token: 0x06006118 RID: 24856 RVA: 0x004D45D0 File Offset: 0x004D35D0
	private void ᜁ(int A_0, short[] A_1, int A_2, int A_3)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int[] array = new int[16];
				int num = 0;
				int num2 = 0;
				int[] array2 = this.ᜪ[A_0].ᜀ;
				int num3 = 0;
				int num4 = 8;
				int num5 = 4;
				for (;;)
				{
					byte[] u;
					int num6;
					int num7;
					int num9;
					switch (num5)
					{
					case 0:
						if (A_1[num + 40] == 0)
						{
							num5 = 17;
							continue;
						}
						goto IL_03D1;
					case 1:
						goto IL_03AC;
					case 2:
						goto IL_020F;
					case 3:
						num5 = 14;
						continue;
					case 4:
						goto IL_00FA;
					case 5:
					{
						byte b = u[(num6 + spr\u1BA7.ᜂ(array[num2], 5)) & 1023];
						this.ᜭ.ᜀ(num7)[A_3] = b;
						this.ᜭ.ᜀ(num7)[A_3 + 1] = b;
						num2 += 8;
						if (true)
						{
						}
						num5 = 2;
						continue;
					}
					case 6:
						num5 = 0;
						continue;
					case 7:
						num5 = 22;
						continue;
					case 8:
						goto IL_0313;
					case 9:
						goto IL_020F;
					case 10:
						if (num4 != 6)
						{
							num5 = 1;
							continue;
						}
						goto IL_0226;
					case 11:
						if (array[num2 + 1] == 0)
						{
							num5 = 20;
							continue;
						}
						goto IL_0273;
					case 12:
						goto IL_0226;
					case 13:
						if (num4 > 0)
						{
							num5 = 10;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_03AC;
						default:
							if (false)
							{
							}
							num5 = 25;
							continue;
						}
						break;
					case 14:
						if (A_1[num + 24] == 0)
						{
							num5 = 6;
							continue;
						}
						goto IL_03D1;
					case 15:
						if (num4 != 4)
						{
							num5 = 33;
							continue;
						}
						goto IL_0226;
					case 16:
					{
						int num8 = spr\u19F4.ᜀ(A_1[num], array2[num3]) << 2;
						array[num2] = num8;
						array[num2 + 8] = num8;
						num5 = 18;
						continue;
					}
					case 17:
						num5 = 29;
						continue;
					case 18:
						goto IL_0226;
					case 19:
						num5 = 32;
						continue;
					case 20:
						num5 = 27;
						continue;
					case 21:
						if (array[num2 + 7] == 0)
						{
							num5 = 5;
							continue;
						}
						goto IL_0273;
					case 22:
						if (array[num2 + 5] == 0)
						{
							num5 = 30;
							continue;
						}
						goto IL_0273;
					case 23:
						if (num9 >= 2)
						{
							num5 = 24;
							continue;
						}
						num7 = A_2 + num9;
						num5 = 11;
						continue;
					case 24:
						return;
					case 25:
						num2 = 0;
						u = this.ᜫ.\u1736;
						num6 = this.ᜫ.\u1737 + 128;
						num9 = 0;
						num5 = 8;
						continue;
					case 26:
						goto IL_00FA;
					case 27:
						if (array[num2 + 3] == 0)
						{
							num5 = 7;
							continue;
						}
						goto IL_0273;
					case 28:
						goto IL_0313;
					case 29:
						if (A_1[num + 56] == 0)
						{
							num5 = 16;
							continue;
						}
						goto IL_03D1;
					case 30:
						num5 = 21;
						continue;
					case 31:
						if (num4 != 2)
						{
							num5 = 19;
							continue;
						}
						goto IL_0226;
					case 32:
						if (A_1[num + 8] == 0)
						{
							num5 = 3;
							continue;
						}
						goto IL_03D1;
					case 33:
						num5 = 31;
						continue;
					}
					break;
					IL_00FA:
					num5 = 13;
					continue;
					IL_020F:
					num9++;
					num5 = 28;
					continue;
					IL_0226:
					num++;
					num3++;
					num2++;
					num4--;
					num5 = 26;
					continue;
					IL_0273:
					int num10 = array[num2] << 15;
					int num11 = array[num2 + 7] * -5906 + array[num2 + 5] * 6967 + array[num2 + 3] * -10426 + array[num2 + 1] * 29692;
					this.ᜭ.ᜀ(num7)[A_3] = u[(num6 + spr\u1BA7.ᜂ(num10 + num11, 20)) & 1023];
					this.ᜭ.ᜀ(num7)[A_3 + 1] = u[(num6 + spr\u1BA7.ᜂ(num10 - num11, 20)) & 1023];
					num2 += 8;
					num5 = 9;
					continue;
					IL_0313:
					num5 = 23;
					continue;
					IL_03AC:
					num5 = 15;
					continue;
					IL_03D1:
					int num12 = spr\u19F4.ᜀ(A_1[num], array2[num3]);
					int num13 = num12 << 15;
					num12 = spr\u19F4.ᜀ(A_1[num + 56], array2[num3 + 56]);
					int num14 = num12 * -5906;
					num12 = spr\u19F4.ᜀ(A_1[num + 40], array2[num3 + 40]);
					num14 += num12 * 6967;
					num12 = spr\u19F4.ᜀ(A_1[num + 24], array2[num3 + 24]);
					num14 += num12 * -10426;
					num12 = spr\u19F4.ᜀ(A_1[num + 8], array2[num3 + 8]);
					num14 += num12 * 29692;
					array[num2] = spr\u1BA7.ᜂ(num13 + num14, 13);
					array[num2 + 8] = spr\u1BA7.ᜂ(num13 - num14, 13);
					num5 = 12;
				}
			}
			return;
		}
	}

	// Token: 0x06006119 RID: 24857 RVA: 0x004D4B28 File Offset: 0x004D3B28
	private void ᜀ(int A_0, short[] A_1, int A_2, int A_3)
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
		int[] array = this.ᜪ[A_0].ᜀ;
		int num = spr\u19F4.ᜀ(A_1[0], array[0]);
		num = spr\u1BA7.ᜂ(num, 3);
		byte[] u = this.ᜫ.\u1736;
		int num2 = this.ᜫ.\u1737 + 128;
		this.ᜭ.ᜀ(A_2)[A_3] = u[(num2 + num) & 1023];
	}

	// Token: 0x0600611A RID: 24858 RVA: 0x004D4BC0 File Offset: 0x004D3BC0
	private static int ᜀ(short A_0, int A_1)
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
		return (int)A_0 * A_1;
	}

	// Token: 0x0600611B RID: 24859 RVA: 0x004D4C00 File Offset: 0x004D3C00
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u19F4()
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
		spr\u19F4.ᜧ = new short[]
		{
			16384, 22725, 21407, 19266, 16384, 12873, 8867, 4520, 22725, 31521,
			29692, 26722, 22725, 17855, 12299, 6270, 21407, 29692, 27969, 25172,
			21407, 16819, 11585, 5906, 19266, 26722, 25172, 22654, 19266, 15137,
			10426, 5315, 16384, 22725, 21407, 19266, 16384, 12873, 8867, 4520,
			12873, 17855, 16819, 15137, 12873, 10114, 6967, 3552, 8867, 12299,
			11585, 10426, 8867, 6967, 4799, 2446, 4520, 6270, 5906, 5315,
			4520, 3552, 2446, 1247
		};
		spr\u19F4.ᜨ = new double[] { 1.0, 1.387039845, 1.306562965, 1.175875602, 1.0, 0.785694958, 0.5411961, 0.275899379 };
	}

	// Token: 0x04004398 RID: 17304
	private const int ᜀ = 2;

	// Token: 0x04004399 RID: 17305
	private const int ᜁ = 1023;

	// Token: 0x0400439A RID: 17306
	private const int ᜂ = 13;

	// Token: 0x0400439B RID: 17307
	private const int ᜃ = 2;

	// Token: 0x0400439C RID: 17308
	private const int ᜄ = 2446;

	// Token: 0x0400439D RID: 17309
	private const int ᜅ = 3196;

	// Token: 0x0400439E RID: 17310
	private const int ᜆ = 4433;

	// Token: 0x0400439F RID: 17311
	private const int ᜇ = 6270;

	// Token: 0x040043A0 RID: 17312
	private const int ᜈ = 7373;

	// Token: 0x040043A1 RID: 17313
	private const int ᜉ = 9633;

	// Token: 0x040043A2 RID: 17314
	private const int ᜊ = 12299;

	// Token: 0x040043A3 RID: 17315
	private const int ᜋ = 15137;

	// Token: 0x040043A4 RID: 17316
	private const int ᜌ = 16069;

	// Token: 0x040043A5 RID: 17317
	private const int ᜍ = 16819;

	// Token: 0x040043A6 RID: 17318
	private const int ᜎ = 20995;

	// Token: 0x040043A7 RID: 17319
	private const int ᜏ = 25172;

	// Token: 0x040043A8 RID: 17320
	private const int ᜐ = 8;

	// Token: 0x040043A9 RID: 17321
	private const int ᜑ = 2;

	// Token: 0x040043AA RID: 17322
	private const int \u1712 = 277;

	// Token: 0x040043AB RID: 17323
	private const int \u1713 = 362;

	// Token: 0x040043AC RID: 17324
	private const int \u1714 = 473;

	// Token: 0x040043AD RID: 17325
	private const int \u1715 = 669;

	// Token: 0x040043AE RID: 17326
	private const int \u1716 = 13;

	// Token: 0x040043AF RID: 17327
	private const int \u1717 = 2;

	// Token: 0x040043B0 RID: 17328
	private const int \u1718 = 1730;

	// Token: 0x040043B1 RID: 17329
	private const int \u1719 = 4176;

	// Token: 0x040043B2 RID: 17330
	private const int \u171A = 4926;

	// Token: 0x040043B3 RID: 17331
	private const int \u171B = 5906;

	// Token: 0x040043B4 RID: 17332
	private const int \u171C = 6270;

	// Token: 0x040043B5 RID: 17333
	private const int \u171D = 6967;

	// Token: 0x040043B6 RID: 17334
	private const int \u171E = 7373;

	// Token: 0x040043B7 RID: 17335
	private const int ᜟ = 8697;

	// Token: 0x040043B8 RID: 17336
	private const int ᜠ = 10426;

	// Token: 0x040043B9 RID: 17337
	private const int ᜡ = 11893;

	// Token: 0x040043BA RID: 17338
	private const int ᜢ = 15137;

	// Token: 0x040043BB RID: 17339
	private const int ᜣ = 17799;

	// Token: 0x040043BC RID: 17340
	private const int ᜤ = 20995;

	// Token: 0x040043BD RID: 17341
	private const int ᜥ = 29692;

	// Token: 0x040043BE RID: 17342
	private const int ᜦ = 14;

	// Token: 0x040043BF RID: 17343
	private static short[] ᜧ;

	// Token: 0x040043C0 RID: 17344
	private static double[] ᜨ;

	// Token: 0x040043C1 RID: 17345
	private spr\u19F4.InverseMethod[] ᜩ = new spr\u19F4.InverseMethod[10];

	// Token: 0x040043C2 RID: 17346
	private spr\u19F4.ᜀ[] ᜪ;

	// Token: 0x040043C3 RID: 17347
	private spr\u1A55 ᜫ;

	// Token: 0x040043C4 RID: 17348
	private int[] ᜬ = new int[10];

	// Token: 0x040043C5 RID: 17349
	private sprừ ᜭ;

	// Token: 0x02000C3C RID: 3132
	private enum InverseMethod
	{
		// Token: 0x040043C7 RID: 17351
		Unknown,
		// Token: 0x040043C8 RID: 17352
		idct_1x1_method,
		// Token: 0x040043C9 RID: 17353
		idct_2x2_method,
		// Token: 0x040043CA RID: 17354
		idct_4x4_method,
		// Token: 0x040043CB RID: 17355
		idct_islow_method,
		// Token: 0x040043CC RID: 17356
		idct_ifast_method,
		// Token: 0x040043CD RID: 17357
		idct_float_method
	}

	// Token: 0x02000C3D RID: 3133
	private class ᜀ
	{
		// Token: 0x040043CE RID: 17358
		public int[] ᜀ = new int[64];

		// Token: 0x040043CF RID: 17359
		public float[] ᜁ = new float[64];
	}
}
