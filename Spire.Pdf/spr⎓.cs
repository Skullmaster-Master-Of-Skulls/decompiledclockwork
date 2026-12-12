using System;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;

// Token: 0x02000483 RID: 1155
internal class spr\u2393
{
	// Token: 0x06001EBB RID: 7867 RVA: 0x001833B0 File Offset: 0x001823B0
	public spr\u2393(spr\u207A A_0)
	{
		this.\u1716 = A_0;
		switch (A_0.\u171C)
		{
		case J_DCT_METHOD.JDCT_ISLOW:
			this.\u1718 = false;
			this.\u1717 = true;
			break;
		case J_DCT_METHOD.JDCT_IFAST:
			this.\u1718 = false;
			this.\u1717 = false;
			break;
		case J_DCT_METHOD.JDCT_FLOAT:
			this.\u1718 = true;
			break;
		default:
			A_0.ᜀ(J_MESSAGE_CODE.JERR_NOT_COMPILED);
			break;
		}
		for (int i = 0; i < 4; i++)
		{
			this.\u1719[i] = null;
			this.\u171A[i] = null;
		}
	}

	// Token: 0x06001EBC RID: 7868 RVA: 0x00183454 File Offset: 0x00182454
	public virtual void ᜀ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_00E2:
				int num = 0;
				int num2 = 17;
				for (;;)
				{
					int num3;
					int num4;
					spr\u2581 spr_u;
					J_DCT_METHOD u171C;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
					{
						if (false)
						{
						}
						float[] array;
						int num6;
						switch (num2)
						{
						case 0:
							goto IL_0109;
						case 1:
							if (this.\u1719[num3] == null)
							{
								num2 = 10;
								continue;
							}
							goto IL_04C0;
						case 2:
							num2 = 20;
							continue;
						case 3:
							goto IL_0352;
						case 4:
							goto IL_0476;
						case 5:
							this.\u1719[num3] = new int[64];
							num2 = 22;
							continue;
						case 6:
							goto IL_0352;
						case 7:
							num2 = 26;
							continue;
						case 8:
							if (this.\u1719[num3] == null)
							{
								num2 = 5;
								continue;
							}
							goto IL_0437;
						case 9:
							return;
						case 10:
							this.\u1719[num3] = new int[64];
							num2 = 19;
							continue;
						case 11:
							if (num4 >= 64)
							{
								num2 = 2;
								continue;
							}
							this.\u1719[num3][num4] = (int)spr_u.ᜁ[num4] << 3;
							num4++;
							num2 = 29;
							continue;
						case 12:
							if (this.\u171A[num3] == null)
							{
								num2 = 16;
								continue;
							}
							goto IL_01A1;
						case 13:
							num2 = 34;
							continue;
						case 14:
							this.\u1716.ᜀ(J_MESSAGE_CODE.JERR_NOT_COMPILED);
							num2 = 23;
							continue;
						case 15:
							goto IL_0476;
						case 16:
							this.\u171A[num3] = new float[64];
							num2 = 39;
							continue;
						case 17:
							goto IL_0258;
						case 18:
							switch (u171C)
							{
							case J_DCT_METHOD.JDCT_ISLOW:
								num2 = 8;
								continue;
							case J_DCT_METHOD.JDCT_IFAST:
								num2 = 1;
								continue;
							case J_DCT_METHOD.JDCT_FLOAT:
								num2 = 12;
								continue;
							default:
								num2 = 37;
								continue;
							}
							break;
						case 19:
							goto IL_04C0;
						case 20:
							goto IL_0528;
						case 21:
							if (num4 >= 64)
							{
								num2 = 7;
								continue;
							}
							this.\u1719[num3][num4] = spr\u1BA7.ᜂ((int)(spr_u.ᜁ[num4] * spr\u2393.\u1714[num4]), 11);
							num4++;
							num2 = 0;
							continue;
						case 22:
							goto IL_0437;
						case 23:
							if (true)
							{
							}
							goto IL_0528;
						case 24:
							if (num3 < 4)
							{
								num2 = 13;
								continue;
							}
							goto IL_016F;
						case 25:
							goto IL_016F;
						case 26:
							goto IL_0528;
						case 27:
							goto IL_0258;
						case 28:
							num2 = 30;
							continue;
						case 29:
							goto IL_049B;
						case 30:
							goto IL_0528;
						case 31:
							goto IL_049B;
						case 32:
						{
							int num5;
							if (num5 >= 8)
							{
								num2 = 41;
								continue;
							}
							array[num4] = (float)(1.0 / ((double)spr_u.ᜁ[num4] * spr\u2393.\u1715[num6] * spr\u2393.\u1715[num5] * 8.0));
							num4++;
							num5++;
							num2 = 15;
							continue;
						}
						case 33:
							if (num3 >= 0)
							{
								num2 = 36;
								continue;
							}
							goto IL_016F;
						case 34:
							if (this.\u1716.\u1713[num3] == null)
							{
								num2 = 25;
								continue;
							}
							goto IL_02DF;
						case 35:
							goto IL_0109;
						case 36:
							num2 = 24;
							continue;
						case 37:
							num2 = 14;
							continue;
						case 38:
							goto IL_02DF;
						case 39:
							goto IL_01A1;
						case 40:
						{
							if (num6 >= 8)
							{
								num2 = 28;
								continue;
							}
							int num5 = 0;
							num2 = 4;
							continue;
						}
						case 41:
							num6++;
							num2 = 3;
							continue;
						case 42:
							if (num >= this.\u1716.ᜐ)
							{
								num2 = 9;
								continue;
							}
							num3 = this.\u1716.ᜉ()[num].ᜃ();
							num2 = 33;
							continue;
						}
						goto IL_00E2;
						IL_0109:
						num2 = 21;
						continue;
						IL_016F:
						this.\u1716.ᜀ(J_MESSAGE_CODE.JERR_NO_QUANT_TABLE, new object[] { num3 });
						num2 = 38;
						continue;
						IL_01A1:
						array = this.\u171A[num3];
						num4 = 0;
						num6 = 0;
						num2 = 6;
						continue;
						IL_0258:
						num2 = 42;
						continue;
						IL_0352:
						num2 = 40;
						continue;
						IL_0437:
						num4 = 0;
						num2 = 31;
						continue;
						IL_0476:
						num2 = 32;
						continue;
						IL_049B:
						num2 = 11;
						continue;
						IL_04C0:
						num4 = 0;
						num2 = 35;
						continue;
						IL_0528:
						num++;
						num2 = 27;
						continue;
					}
					}
					IL_02DF:
					spr_u = this.\u1716.\u1713[num3];
					num4 = 0;
					u171C = this.\u1716.\u171C;
					num2 = 18;
				}
			}
			return;
		}
	}

	// Token: 0x06001EBD RID: 7869 RVA: 0x001839A0 File Offset: 0x001829A0
	public virtual void ᜂ(int A_0, byte[][] A_1, spr\u1939[] A_2, int A_3, int A_4, int A_5)
	{
		if (this.\u1718)
		{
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
				this.ᜀ(A_0, A_1, A_2, A_3, A_4, A_5);
				return;
			}
		}
		this.ᜁ(A_0, A_1, A_2, A_3, A_4, A_5);
	}

	// Token: 0x06001EBE RID: 7870 RVA: 0x00183A04 File Offset: 0x00182A04
	private void ᜁ(int A_0, byte[][] A_1, spr\u1939[] A_2, int A_3, int A_4, int A_5)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int[] array = new int[64];
				int num = 0;
				int num2 = 22;
				for (;;)
				{
					int num4;
					int num7;
					switch (num2)
					{
					case 0:
						num2 = 23;
						continue;
					case 1:
						goto IL_015E;
					case 2:
						goto IL_0285;
					case 3:
						goto IL_0314;
					case 4:
					{
						int num3;
						num3++;
						num2 = 6;
						continue;
					}
					case 5:
					{
						num4 = -num4;
						int num5;
						num4 += num5 >> 1;
						num2 = 25;
						continue;
					}
					case 6:
						goto IL_01E3;
					case 7:
						goto IL_0211;
					case 8:
					{
						int num3;
						if (num3 >= 8)
						{
							num2 = 0;
							continue;
						}
						int num6 = 0;
						num2 = 10;
						continue;
					}
					case 9:
						goto IL_010A;
					case 10:
						goto IL_0285;
					case 11:
						goto IL_0314;
					case 12:
					{
						int num5;
						num4 /= num5;
						num2 = 30;
						continue;
					}
					case 13:
					{
						int num5;
						num4 /= num5;
						num2 = 1;
						continue;
					}
					case 14:
					{
						if (num7 >= 64)
						{
							num2 = 18;
							continue;
						}
						int num5 = this.\u1719[A_0][num7];
						num4 = array[num7];
						goto IL_01BE;
					}
					case 15:
						goto IL_015E;
					case 16:
						goto IL_010A;
					case 17:
						spr\u2393.ᜀ(array);
						num2 = 3;
						continue;
					case 18:
						num++;
						A_4 += 8;
						num2 = 27;
						continue;
					case 19:
						return;
					case 20:
					{
						if (num4 < 0)
						{
							num2 = 5;
							continue;
						}
						int num5;
						num4 += num5 >> 1;
						num2 = 26;
						continue;
					}
					case 21:
					{
						if (num >= A_5)
						{
							num2 = 19;
							continue;
						}
						int num8 = 0;
						int num3 = 0;
						num2 = 29;
						continue;
					}
					case 22:
						goto IL_0234;
					case 23:
						if (this.\u1717)
						{
							num2 = 17;
							continue;
						}
						spr\u2393.ᜁ(array);
						num2 = 11;
						continue;
					case 24:
						goto IL_0211;
					case 25:
					{
						int num5;
						if (num4 >= num5)
						{
							num2 = 13;
							continue;
						}
						num4 = 0;
						num2 = 15;
						continue;
					}
					case 26:
					{
						int num5;
						if (num4 >= num5)
						{
							num2 = 12;
							continue;
						}
						num4 = 0;
						num2 = 9;
						continue;
					}
					case 27:
						goto IL_0234;
					case 28:
					{
						int num6;
						if (num6 >= 8)
						{
							num2 = 4;
							continue;
						}
						int num3;
						int num8;
						array[num8] = (int)(A_1[A_3 + num3][A_4 + num6] - 128);
						num8++;
						num6++;
						num2 = 2;
						continue;
					}
					case 29:
						goto IL_01E3;
					case 30:
						if (true)
						{
						}
						goto IL_010A;
					}
					break;
					IL_010A:
					A_2[num].ᜀ(num7, (short)num4);
					num7++;
					num2 = 7;
					continue;
					IL_015E:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_01BE:
						num2 = 20;
						continue;
					default:
						if (false)
						{
						}
						num4 = -num4;
						num2 = 16;
						continue;
					}
					IL_01E3:
					num2 = 8;
					continue;
					IL_0211:
					num2 = 14;
					continue;
					IL_0234:
					num2 = 21;
					continue;
					IL_0285:
					num2 = 28;
					continue;
					IL_0314:
					num7 = 0;
					num2 = 24;
				}
			}
			return;
		}
	}

	// Token: 0x06001EBF RID: 7871 RVA: 0x00183D94 File Offset: 0x00182D94
	private void ᜀ(int A_0, byte[][] A_1, spr\u1939[] A_2, int A_3, int A_4, int A_5)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num2;
				float[] array;
				int num4;
				int num5;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					IL_01ED:
					int num;
					if (num >= 8)
					{
						num2 = 7;
					}
					else
					{
						int num3;
						array[num3] = (float)(A_1[A_3 + num4][A_4 + num] - 128);
						num3++;
						num++;
						num2 = 5;
					}
					break;
				}
				default:
					if (false)
					{
					}
					array = new float[64];
					num5 = 0;
					num2 = 14;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						int num6;
						if (num6 >= 64)
						{
							num2 = 2;
							continue;
						}
						float num7 = array[num6] * this.\u171A[A_0][num6];
						A_2[num5].ᜀ(num6, (short)((int)(num7 + 16384.5f) - 16384));
						num6++;
						num2 = 3;
						continue;
					}
					case 1:
						goto IL_0134;
					case 2:
						num5++;
						A_4 += 8;
						num2 = 10;
						continue;
					case 3:
						goto IL_0134;
					case 4:
					{
						if (true)
						{
						}
						spr\u2393.ᜀ(array);
						int num6 = 0;
						num2 = 1;
						continue;
					}
					case 5:
						goto IL_01E1;
					case 6:
						return;
					case 7:
						num4++;
						num2 = 12;
						continue;
					case 8:
					{
						if (num4 >= 8)
						{
							num2 = 4;
							continue;
						}
						int num = 0;
						num2 = 11;
						continue;
					}
					case 9:
					{
						if (num5 >= A_5)
						{
							num2 = 6;
							continue;
						}
						int num3 = 0;
						num4 = 0;
						num2 = 13;
						continue;
					}
					case 10:
						goto IL_0157;
					case 11:
						goto IL_01E1;
					case 12:
						goto IL_00D5;
					case 13:
						goto IL_00D5;
					case 14:
						goto IL_0157;
					case 15:
						goto IL_01ED;
					}
					break;
					IL_00D5:
					num2 = 8;
					continue;
					IL_0134:
					num2 = 0;
					continue;
					IL_0157:
					num2 = 9;
					continue;
					IL_01E1:
					num2 = 15;
				}
			}
			return;
		}
	}

	// Token: 0x06001EC0 RID: 7872 RVA: 0x00183FA4 File Offset: 0x00182FA4
	private static void ᜀ(float[] A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				for (;;)
				{
					int num = 0;
					int num2 = 7;
					int num3 = 7;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_031F;
						case 1:
						{
							int num4;
							if (num4 < 0)
							{
								num3 = 5;
								continue;
							}
							float num5 = A_0[num] + A_0[num + 56];
							float num6 = A_0[num] - A_0[num + 56];
							float num7 = A_0[num + 8] + A_0[num + 48];
							float num8 = A_0[num + 8] - A_0[num + 48];
							float num9 = A_0[num + 16] + A_0[num + 40];
							float num10 = A_0[num + 16] - A_0[num + 40];
							float num11 = A_0[num + 24] + A_0[num + 32];
							float num12 = A_0[num + 24] - A_0[num + 32];
							float num13 = num5 + num11;
							float num14 = num5 - num11;
							float num15 = num7 + num9;
							float num16 = num7 - num9;
							A_0[num] = num13 + num15;
							A_0[num + 32] = num13 - num15;
							float num17 = (num16 + num14) * 0.70710677f;
							A_0[num + 16] = num14 + num17;
							A_0[num + 48] = num14 - num17;
							num13 = num12 + num10;
							num15 = num10 + num8;
							num16 = num8 + num6;
							float num18 = (num13 - num16) * 0.38268343f;
							float num19 = 0.5411961f * num13 + num18;
							float num20 = 1.306563f * num16 + num18;
							float num21 = num15 * 0.70710677f;
							float num22 = num6 + num21;
							float num23 = num6 - num21;
							A_0[num + 40] = num23 + num19;
							A_0[num + 24] = num23 - num19;
							A_0[num + 8] = num22 + num20;
							A_0[num + 56] = num22 - num20;
							num++;
							num4--;
							num3 = 4;
							continue;
						}
						case 2:
						{
							if (num2 < 0)
							{
								num3 = 6;
								continue;
							}
							float num24 = A_0[num] + A_0[num + 7];
							float num25 = A_0[num] - A_0[num + 7];
							float num26 = A_0[num + 1] + A_0[num + 6];
							float num27 = A_0[num + 1] - A_0[num + 6];
							float num28 = A_0[num + 2] + A_0[num + 5];
							float num29 = A_0[num + 2] - A_0[num + 5];
							float num30 = A_0[num + 3] + A_0[num + 4];
							float num31 = A_0[num + 3] - A_0[num + 4];
							float num32 = num24 + num30;
							float num33 = num24 - num30;
							float num34 = num26 + num28;
							float num35 = num26 - num28;
							A_0[num] = num32 + num34;
							A_0[num + 4] = num32 - num34;
							float num36 = (num35 + num33) * 0.70710677f;
							A_0[num + 2] = num33 + num36;
							A_0[num + 6] = num33 - num36;
							num32 = num31 + num29;
							num34 = num29 + num27;
							num35 = num27 + num25;
							float num37 = (num32 - num35) * 0.38268343f;
							float num38 = 0.5411961f * num32 + num37;
							float num39 = 1.306563f * num35 + num37;
							float num40 = num34 * 0.70710677f;
							float num41 = num25 + num40;
							float num42 = num25 - num40;
							A_0[num + 5] = num42 + num38;
							A_0[num + 3] = num42 - num38;
							A_0[num + 1] = num41 + num39;
							A_0[num + 7] = num41 - num39;
							num += 8;
							num2--;
							num3 = 3;
							continue;
						}
						case 3:
							goto IL_0349;
						case 4:
							goto IL_031F;
						case 5:
							return;
						case 6:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
							{
								if (false)
								{
								}
								num = 0;
								int num4 = 7;
								num3 = 0;
								continue;
							}
							}
							break;
						case 7:
							goto IL_0349;
						}
						break;
						IL_031F:
						if (true)
						{
						}
						num3 = 1;
						continue;
						IL_0349:
						num3 = 2;
					}
				}
			}
			return;
		}
	}

	// Token: 0x06001EC1 RID: 7873 RVA: 0x00184320 File Offset: 0x00183320
	private static void ᜁ(int[] A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				for (;;)
				{
					int num = 0;
					int num2 = 7;
					int num3 = 0;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_036B;
						case 1:
						{
							if (num2 < 0)
							{
								num3 = 2;
								continue;
							}
							int num4 = A_0[num] + A_0[num + 7];
							int num5 = A_0[num] - A_0[num + 7];
							int num6 = A_0[num + 1] + A_0[num + 6];
							int num7 = A_0[num + 1] - A_0[num + 6];
							int num8 = A_0[num + 2] + A_0[num + 5];
							int num9 = A_0[num + 2] - A_0[num + 5];
							int num10 = A_0[num + 3] + A_0[num + 4];
							int num11 = A_0[num + 3] - A_0[num + 4];
							int num12 = num4 + num10;
							int num13 = num4 - num10;
							int num14 = num6 + num8;
							int num15 = num6 - num8;
							A_0[num] = num12 + num14;
							A_0[num + 4] = num12 - num14;
							int num16 = spr\u2393.ᜀ(num15 + num13, 181);
							A_0[num + 2] = num13 + num16;
							A_0[num + 6] = num13 - num16;
							num12 = num11 + num9;
							num14 = num9 + num7;
							num15 = num7 + num5;
							int num17 = spr\u2393.ᜀ(num12 - num15, 98);
							int num18 = spr\u2393.ᜀ(num12, 139) + num17;
							int num19 = spr\u2393.ᜀ(num15, 334) + num17;
							int num20 = spr\u2393.ᜀ(num14, 181);
							int num21 = num5 + num20;
							int num22 = num5 - num20;
							A_0[num + 5] = num22 + num18;
							A_0[num + 3] = num22 - num18;
							A_0[num + 1] = num21 + num19;
							A_0[num + 7] = num21 - num19;
							num += 8;
							num2--;
							num3 = 6;
							continue;
						}
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
							{
								if (false)
								{
								}
								num = 0;
								int num23 = 7;
								num3 = 4;
								continue;
							}
							}
							break;
						case 3:
							return;
						case 4:
							goto IL_0349;
						case 5:
							if (true)
							{
							}
							goto IL_0349;
						case 6:
							goto IL_036B;
						case 7:
						{
							int num23;
							if (num23 < 0)
							{
								num3 = 3;
								continue;
							}
							int num24 = A_0[num] + A_0[num + 56];
							int num25 = A_0[num] - A_0[num + 56];
							int num26 = A_0[num + 8] + A_0[num + 48];
							int num27 = A_0[num + 8] - A_0[num + 48];
							int num28 = A_0[num + 16] + A_0[num + 40];
							int num29 = A_0[num + 16] - A_0[num + 40];
							int num30 = A_0[num + 24] + A_0[num + 32];
							int num31 = A_0[num + 24] - A_0[num + 32];
							int num32 = num24 + num30;
							int num33 = num24 - num30;
							int num34 = num26 + num28;
							int num35 = num26 - num28;
							A_0[num] = num32 + num34;
							A_0[num + 32] = num32 - num34;
							int num36 = spr\u2393.ᜀ(num35 + num33, 181);
							A_0[num + 16] = num33 + num36;
							A_0[num + 48] = num33 - num36;
							num32 = num31 + num29;
							num34 = num29 + num27;
							num35 = num27 + num25;
							int num37 = spr\u2393.ᜀ(num32 - num35, 98);
							int num38 = spr\u2393.ᜀ(num32, 139) + num37;
							int num39 = spr\u2393.ᜀ(num35, 334) + num37;
							int num40 = spr\u2393.ᜀ(num34, 181);
							int num41 = num25 + num40;
							int num42 = num25 - num40;
							A_0[num + 40] = num42 + num38;
							A_0[num + 24] = num42 - num38;
							A_0[num + 8] = num41 + num39;
							A_0[num + 56] = num41 - num39;
							num++;
							num23--;
							num3 = 5;
							continue;
						}
						}
						break;
						IL_0349:
						num3 = 7;
						continue;
						IL_036B:
						num3 = 1;
					}
				}
			}
			return;
		}
	}

	// Token: 0x06001EC2 RID: 7874 RVA: 0x001846BC File Offset: 0x001836BC
	private static void ᜀ(int[] A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_005D:
				int num = 0;
				int num2 = 7;
				if (true)
				{
				}
				int num3 = 4;
				for (;;)
				{
					int num21;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						switch (num3)
						{
						case 0:
							goto IL_041F;
						case 1:
							goto IL_041F;
						case 2:
							goto IL_0460;
						case 3:
						{
							if (num2 < 0)
							{
								num3 = 2;
								continue;
							}
							int num4 = A_0[num] + A_0[num + 7];
							int num5 = A_0[num] - A_0[num + 7];
							int num6 = A_0[num + 1] + A_0[num + 6];
							int num7 = A_0[num + 1] - A_0[num + 6];
							int num8 = A_0[num + 2] + A_0[num + 5];
							int num9 = A_0[num + 2] - A_0[num + 5];
							int num10 = A_0[num + 3] + A_0[num + 4];
							int num11 = A_0[num + 3] - A_0[num + 4];
							int num12 = num4 + num10;
							int num13 = num4 - num10;
							int num14 = num6 + num8;
							int num15 = num6 - num8;
							A_0[num] = num12 + num14 << 2;
							A_0[num + 4] = num12 - num14 << 2;
							int num16 = (num15 + num13) * 4433;
							A_0[num + 2] = spr\u1BA7.ᜂ(num16 + num13 * 6270, 11);
							A_0[num + 6] = spr\u1BA7.ᜂ(num16 + num15 * -15137, 11);
							num16 = num11 + num5;
							int num17 = num9 + num7;
							int num18 = num11 + num7;
							int num19 = num9 + num5;
							int num20 = (num18 + num19) * 9633;
							num11 *= 2446;
							num9 *= 16819;
							num7 *= 25172;
							num5 *= 12299;
							num16 *= -7373;
							num17 *= -20995;
							num18 *= -16069;
							num19 *= -3196;
							num18 += num20;
							num19 += num20;
							A_0[num + 7] = spr\u1BA7.ᜂ(num11 + num16 + num18, 11);
							A_0[num + 5] = spr\u1BA7.ᜂ(num9 + num17 + num19, 11);
							A_0[num + 3] = spr\u1BA7.ᜂ(num7 + num17 + num18, 11);
							A_0[num + 1] = spr\u1BA7.ᜂ(num5 + num16 + num19, 11);
							num += 8;
							num2--;
							num3 = 6;
							continue;
						}
						case 4:
							goto IL_0441;
						case 5:
							return;
						case 6:
							goto IL_0441;
						case 7:
						{
							if (num21 < 0)
							{
								num3 = 5;
								continue;
							}
							int num22 = A_0[num] + A_0[num + 56];
							int num23 = A_0[num] - A_0[num + 56];
							int num24 = A_0[num + 8] + A_0[num + 48];
							int num25 = A_0[num + 8] - A_0[num + 48];
							int num26 = A_0[num + 16] + A_0[num + 40];
							int num27 = A_0[num + 16] - A_0[num + 40];
							int num28 = A_0[num + 24] + A_0[num + 32];
							int num29 = A_0[num + 24] - A_0[num + 32];
							int num30 = num22 + num28;
							int num31 = num22 - num28;
							int num32 = num24 + num26;
							int num33 = num24 - num26;
							A_0[num] = spr\u1BA7.ᜂ(num30 + num32, 2);
							A_0[num + 32] = spr\u1BA7.ᜂ(num30 - num32, 2);
							int num34 = (num33 + num31) * 4433;
							A_0[num + 16] = spr\u1BA7.ᜂ(num34 + num31 * 6270, 15);
							A_0[num + 48] = spr\u1BA7.ᜂ(num34 + num33 * -15137, 15);
							num34 = num29 + num23;
							int num35 = num27 + num25;
							int num36 = num29 + num25;
							int num37 = num27 + num23;
							int num38 = (num36 + num37) * 9633;
							num29 *= 2446;
							num27 *= 16819;
							num25 *= 25172;
							num23 *= 12299;
							num34 *= -7373;
							num35 *= -20995;
							num36 *= -16069;
							num37 *= -3196;
							num36 += num38;
							num37 += num38;
							A_0[num + 56] = spr\u1BA7.ᜂ(num29 + num34 + num36, 15);
							A_0[num + 40] = spr\u1BA7.ᜂ(num27 + num35 + num37, 15);
							A_0[num + 24] = spr\u1BA7.ᜂ(num25 + num35 + num36, 15);
							A_0[num + 8] = spr\u1BA7.ᜂ(num23 + num34 + num37, 15);
							num++;
							num21--;
							num3 = 1;
							continue;
						}
						}
						goto IL_005D;
						IL_041F:
						num3 = 7;
						continue;
						IL_0441:
						num3 = 3;
						continue;
					}
					IL_0460:
					num = 0;
					num21 = 7;
					num3 = 0;
				}
			}
			return;
		}
	}

	// Token: 0x06001EC3 RID: 7875 RVA: 0x00184B30 File Offset: 0x00183B30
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
		return spr\u1BA7.ᜃ(A_0 * A_1, 8);
	}

	// Token: 0x06001EC4 RID: 7876 RVA: 0x00184B74 File Offset: 0x00183B74
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u2393()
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
		spr\u2393.\u1714 = new short[]
		{
			16384, 22725, 21407, 19266, 16384, 12873, 8867, 4520, 22725, 31521,
			29692, 26722, 22725, 17855, 12299, 6270, 21407, 29692, 27969, 25172,
			21407, 16819, 11585, 5906, 19266, 26722, 25172, 22654, 19266, 15137,
			10426, 5315, 16384, 22725, 21407, 19266, 16384, 12873, 8867, 4520,
			12873, 17855, 16819, 15137, 12873, 10114, 6967, 3552, 8867, 12299,
			11585, 10426, 8867, 6967, 4799, 2446, 4520, 6270, 5906, 5315,
			4520, 3552, 2446, 1247
		};
		spr\u2393.\u1715 = new double[] { 1.0, 1.387039845, 1.306562965, 1.175875602, 1.0, 0.785694958, 0.5411961, 0.275899379 };
	}

	// Token: 0x04001AC9 RID: 6857
	private const int ᜀ = 8;

	// Token: 0x04001ACA RID: 6858
	private const int ᜁ = 98;

	// Token: 0x04001ACB RID: 6859
	private const int ᜂ = 139;

	// Token: 0x04001ACC RID: 6860
	private const int ᜃ = 181;

	// Token: 0x04001ACD RID: 6861
	private const int ᜄ = 334;

	// Token: 0x04001ACE RID: 6862
	private const int ᜅ = 13;

	// Token: 0x04001ACF RID: 6863
	private const int ᜆ = 2;

	// Token: 0x04001AD0 RID: 6864
	private const int ᜇ = 2446;

	// Token: 0x04001AD1 RID: 6865
	private const int ᜈ = 3196;

	// Token: 0x04001AD2 RID: 6866
	private const int ᜉ = 4433;

	// Token: 0x04001AD3 RID: 6867
	private const int ᜊ = 6270;

	// Token: 0x04001AD4 RID: 6868
	private const int ᜋ = 7373;

	// Token: 0x04001AD5 RID: 6869
	private const int ᜌ = 9633;

	// Token: 0x04001AD6 RID: 6870
	private const int ᜍ = 12299;

	// Token: 0x04001AD7 RID: 6871
	private const int ᜎ = 15137;

	// Token: 0x04001AD8 RID: 6872
	private const int ᜏ = 16069;

	// Token: 0x04001AD9 RID: 6873
	private const int ᜐ = 16819;

	// Token: 0x04001ADA RID: 6874
	private const int ᜑ = 20995;

	// Token: 0x04001ADB RID: 6875
	private const int \u1712 = 25172;

	// Token: 0x04001ADC RID: 6876
	private const int \u1713 = 14;

	// Token: 0x04001ADD RID: 6877
	private static short[] \u1714;

	// Token: 0x04001ADE RID: 6878
	private static double[] \u1715;

	// Token: 0x04001ADF RID: 6879
	private spr\u207A \u1716;

	// Token: 0x04001AE0 RID: 6880
	private bool \u1717;

	// Token: 0x04001AE1 RID: 6881
	private bool \u1718;

	// Token: 0x04001AE2 RID: 6882
	private int[][] \u1719 = new int[4][];

	// Token: 0x04001AE3 RID: 6883
	private float[][] \u171A = new float[4][];
}
