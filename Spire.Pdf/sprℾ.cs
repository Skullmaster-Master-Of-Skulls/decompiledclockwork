using System;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;

// Token: 0x020006B9 RID: 1721
internal class sprℾ
{
	// Token: 0x060032DE RID: 13022 RVA: 0x002A0714 File Offset: 0x0029F714
	public sprℾ(spr\u1A55 A_0)
	{
		this.ᜃ = A_0;
		switch (A_0.ᜄ)
		{
		case J_COLOR_SPACE.JCS_GRAYSCALE:
			if (A_0.ᜃ != 1)
			{
				A_0.ᜀ(J_MESSAGE_CODE.JERR_BAD_J_COLORSPACE);
			}
			break;
		case J_COLOR_SPACE.JCS_RGB:
		case J_COLOR_SPACE.JCS_YCbCr:
			if (A_0.ᜃ != 3)
			{
				A_0.ᜀ(J_MESSAGE_CODE.JERR_BAD_J_COLORSPACE);
			}
			break;
		case J_COLOR_SPACE.JCS_CMYK:
		case J_COLOR_SPACE.JCS_YCCK:
			if (A_0.ᜃ != 4)
			{
				A_0.ᜀ(J_MESSAGE_CODE.JERR_BAD_J_COLORSPACE);
			}
			break;
		default:
			if (A_0.ᜃ < 1)
			{
				A_0.ᜀ(J_MESSAGE_CODE.JERR_BAD_J_COLORSPACE);
			}
			break;
		}
		switch (A_0.ᜅ)
		{
		case J_COLOR_SPACE.JCS_GRAYSCALE:
		{
			A_0.\u1716 = 1;
			if (A_0.ᜄ != J_COLOR_SPACE.JCS_GRAYSCALE)
			{
				if (A_0.ᜄ != J_COLOR_SPACE.JCS_YCbCr)
				{
					A_0.ᜀ(J_MESSAGE_CODE.JERR_CONVERSION_NOTIMPL);
					goto IL_0211;
				}
			}
			this.ᜂ = sprℾ.ColorConverter.grayscale_converter;
			for (int i = 1; i < A_0.ᜃ; i++)
			{
				A_0.\u1719()[i].ᜌ = false;
			}
			goto IL_0211;
		}
		case J_COLOR_SPACE.JCS_RGB:
			A_0.\u1716 = 3;
			if (A_0.ᜄ == J_COLOR_SPACE.JCS_YCbCr)
			{
				this.ᜂ = sprℾ.ColorConverter.ycc_rgb_converter;
				this.ᜀ();
				goto IL_0211;
			}
			if (A_0.ᜄ == J_COLOR_SPACE.JCS_GRAYSCALE)
			{
				this.ᜂ = sprℾ.ColorConverter.gray_rgb_converter;
				goto IL_0211;
			}
			if (A_0.ᜄ == J_COLOR_SPACE.JCS_RGB)
			{
				this.ᜂ = sprℾ.ColorConverter.null_converter;
				goto IL_0211;
			}
			A_0.ᜀ(J_MESSAGE_CODE.JERR_CONVERSION_NOTIMPL);
			goto IL_0211;
		case J_COLOR_SPACE.JCS_CMYK:
			A_0.\u1716 = 4;
			if (A_0.ᜄ == J_COLOR_SPACE.JCS_YCCK)
			{
				this.ᜂ = sprℾ.ColorConverter.ycck_cmyk_converter;
				this.ᜀ();
				goto IL_0211;
			}
			if (A_0.ᜄ == J_COLOR_SPACE.JCS_CMYK)
			{
				this.ᜂ = sprℾ.ColorConverter.null_converter;
				goto IL_0211;
			}
			A_0.ᜀ(J_MESSAGE_CODE.JERR_CONVERSION_NOTIMPL);
			goto IL_0211;
		}
		if (A_0.ᜅ == A_0.ᜄ)
		{
			A_0.\u1716 = A_0.ᜃ;
			this.ᜂ = sprℾ.ColorConverter.null_converter;
		}
		else
		{
			A_0.ᜀ(J_MESSAGE_CODE.JERR_CONVERSION_NOTIMPL);
		}
		IL_0211:
		if (A_0.ᜍ)
		{
			A_0.\u1717 = 1;
			return;
		}
		A_0.\u1717 = A_0.\u1716;
	}

	// Token: 0x060032DF RID: 13023 RVA: 0x002A0958 File Offset: 0x0029F958
	public void ᜀ(sprừ[] A_0, int[] A_1, int A_2, byte[][] A_3, int A_4, int A_5)
	{
		for (;;)
		{
			this.ᜄ = A_1;
			sprℾ.ColorConverter colorConverter = this.ᜂ;
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					switch (colorConverter)
					{
					case sprℾ.ColorConverter.grayscale_converter:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0074;
						}
						goto Block_2;
					case sprℾ.ColorConverter.ycc_rgb_converter:
						goto IL_0065;
					case sprℾ.ColorConverter.gray_rgb_converter:
						goto IL_00C2;
					case sprℾ.ColorConverter.null_converter:
						goto IL_0056;
					case sprℾ.ColorConverter.ycck_cmyk_converter:
						goto IL_007E;
					default:
						num = 2;
						continue;
					}
					break;
				case 1:
					goto IL_007C;
				case 2:
					goto IL_0074;
				}
				break;
				IL_0074:
				num = 1;
			}
		}
		IL_0056:
		this.ᜀ(A_0, A_2, A_3, A_4, A_5);
		return;
		IL_0065:
		this.ᜄ(A_0, A_2, A_3, A_4, A_5);
		return;
		IL_007C:
		this.ᜃ.ᜀ(J_MESSAGE_CODE.JERR_CONVERSION_NOTIMPL);
		return;
		IL_007E:
		this.ᜃ(A_0, A_2, A_3, A_4, A_5);
		return;
		Block_2:
		if (false)
		{
		}
		this.ᜁ(A_0, A_2, A_3, A_4, A_5);
		return;
		IL_00C2:
		this.ᜂ(A_0, A_2, A_3, A_4, A_5);
	}

	// Token: 0x060032E0 RID: 13024 RVA: 0x002A0A44 File Offset: 0x0029FA44
	private void ᜀ()
	{
		for (;;)
		{
			this.ᜅ = new int[256];
			this.ᜆ = new int[256];
			this.ᜇ = new int[256];
			this.ᜈ = new int[256];
			int num = 0;
			int num2 = -128;
			int num3 = 1;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					return;
				case 1:
					if (true)
					{
					}
					goto IL_0072;
				case 2:
					goto IL_0072;
				case 3:
					if (num > 255)
					{
						num3 = 0;
						continue;
					}
					this.ᜅ[num] = spr\u1BA7.ᜃ(sprℾ.ᜀ(1.402) * num2 + 32768, 16);
					this.ᜆ[num] = spr\u1BA7.ᜃ(sprℾ.ᜀ(1.772) * num2 + 32768, 16);
					this.ᜇ[num] = -sprℾ.ᜀ(0.71414) * num2;
					this.ᜈ[num] = -sprℾ.ᜀ(0.34414) * num2 + 32768;
					num++;
					num2++;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num3 = 2;
						continue;
					}
					break;
				}
				break;
				IL_0072:
				num3 = 3;
			}
		}
	}

	// Token: 0x060032E1 RID: 13025 RVA: 0x002A0BAC File Offset: 0x0029FBAC
	private void ᜄ(sprừ[] A_0, int A_1, byte[][] A_2, int A_3, int A_4)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				for (;;)
				{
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
						int num = this.ᜄ[0];
						int num2 = this.ᜄ[1];
						int num3 = this.ᜄ[2];
						byte[] u = this.ᜃ.\u1736;
						int u2 = this.ᜃ.\u1737;
						int num4 = 0;
						int num5 = 3;
						for (;;)
						{
							switch (num5)
							{
							case 0:
							{
								if (num4 >= A_4)
								{
									num5 = 2;
									continue;
								}
								int num6 = 0;
								int num7 = 0;
								num5 = 7;
								continue;
							}
							case 1:
								A_1++;
								num4++;
								num5 = 6;
								continue;
							case 2:
								goto IL_0122;
							case 3:
								goto IL_0101;
							case 4:
								goto IL_00BE;
							case 5:
							{
								int num7;
								if (num7 >= this.ᜃ.\u1714)
								{
									num5 = 1;
									continue;
								}
								int num8 = (int)A_0[0].ᜀ(A_1 + num)[num7];
								int num9 = (int)A_0[1].ᜀ(A_1 + num2)[num7];
								int num10 = (int)A_0[2].ᜀ(A_1 + num3)[num7];
								int num6;
								A_2[A_3 + num4][num6] = u[u2 + num8 + this.ᜅ[num10]];
								A_2[A_3 + num4][num6 + 1] = u[u2 + num8 + spr\u1BA7.ᜃ(this.ᜈ[num9] + this.ᜇ[num10], 16)];
								A_2[A_3 + num4][num6 + 2] = u[u2 + num8 + this.ᜆ[num9]];
								num6 += 3;
								num7++;
								num5 = 4;
								continue;
							}
							case 6:
								goto IL_0101;
							case 7:
								goto IL_00BE;
							}
							break;
							IL_00BE:
							num5 = 5;
							continue;
							IL_0101:
							num5 = 0;
						}
						break;
					}
					}
				}
			}
			IL_0122:
			if (true)
			{
			}
			return;
		}
	}

	// Token: 0x060032E2 RID: 13026 RVA: 0x002A0D9C File Offset: 0x0029FD9C
	private void ᜃ(sprừ[] A_0, int A_1, byte[][] A_2, int A_3, int A_4)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				for (;;)
				{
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
						int num = this.ᜄ[0];
						int num2 = this.ᜄ[1];
						int num3 = this.ᜄ[2];
						int num4 = this.ᜄ[3];
						byte[] u = this.ᜃ.\u1736;
						int u2 = this.ᜃ.\u1737;
						int u3 = this.ᜃ.\u1714;
						int num5 = 0;
						int num6 = 3;
						for (;;)
						{
							switch (num6)
							{
							case 0:
								goto IL_010D;
							case 1:
							{
								if (num5 >= A_4)
								{
									num6 = 7;
									continue;
								}
								int num7 = 0;
								int num8 = 0;
								num6 = 5;
								continue;
							}
							case 2:
								A_1++;
								num5++;
								num6 = 0;
								continue;
							case 3:
								goto IL_010D;
							case 4:
							{
								int num8;
								if (num8 >= u3)
								{
									num6 = 2;
									continue;
								}
								int num9 = (int)A_0[0].ᜀ(A_1 + num)[num8];
								int num10 = (int)A_0[1].ᜀ(A_1 + num2)[num8];
								int num11 = (int)A_0[2].ᜀ(A_1 + num3)[num8];
								int num12 = (int)A_0[3].ᜀ(A_1 + num4)[num8];
								double num13 = (255.0 - sprℾ.ᜁ((double)num9 + 1.402 * (double)num11 - 179.456)) / 255.0;
								double num14 = (255.0 - sprℾ.ᜁ((double)num9 - 0.34414 * (double)num10 - 0.71414 * (double)num11 + 135.45984)) / 255.0;
								double num15 = (255.0 - sprℾ.ᜁ((double)num9 + 1.772 * (double)num10 - 226.816)) / 255.0;
								double num16 = (double)(num12 / 255);
								double num17;
								double num18;
								double num19;
								spr\u1AFE.ᜀ(num13, num14, num15, num16, out num17, out num18, out num19);
								int num7;
								A_2[A_3 + num5][num7] = (byte)(num17 * 255.0);
								A_2[A_3 + num5][num7 + 1] = (byte)(num18 * 255.0);
								A_2[A_3 + num5][num7 + 2] = (byte)(num19 * 255.0);
								A_2[A_3 + num5][num7 + 3] = A_0[3].ᜀ(A_1 + num4)[num8];
								num7 += 4;
								num8++;
								num6 = 6;
								continue;
							}
							case 5:
								goto IL_00D3;
							case 6:
								goto IL_00D3;
							case 7:
								goto IL_012E;
							}
							break;
							IL_00D3:
							num6 = 4;
							continue;
							IL_010D:
							num6 = 1;
						}
						break;
					}
					}
				}
			}
			IL_012E:
			if (true)
			{
			}
			return;
		}
	}

	// Token: 0x060032E3 RID: 13027 RVA: 0x002A1074 File Offset: 0x002A0074
	private static double ᜁ(double A_0)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_004E;
		default:
			if (false)
			{
			}
			num = 5;
			break;
		}
		for (;;)
		{
			IL_0030:
			switch (num)
			{
			case 0:
				A_0 = 0.0;
				num = 2;
				continue;
			case 1:
				if (true)
				{
				}
				if (A_0 > 255.0)
				{
					num = 4;
					continue;
				}
				return A_0;
			case 2:
				goto IL_00B5;
			case 3:
				goto IL_0077;
			case 4:
				A_0 = 255.0;
				num = 3;
				continue;
			}
			goto IL_004E;
		}
		IL_0077:
		return A_0;
		IL_00B5:
		goto IL_0079;
		IL_004E:
		if (A_0 < 0.0)
		{
			num = 0;
			goto IL_0030;
		}
		IL_0079:
		num = 1;
		goto IL_0030;
	}

	// Token: 0x060032E4 RID: 13028 RVA: 0x002A113C File Offset: 0x002A013C
	private void ᜂ(sprừ[] A_0, int A_1, byte[][] A_2, int A_3, int A_4)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				for (;;)
				{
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
						int num = this.ᜄ[0];
						int num2 = this.ᜄ[1];
						int num3 = this.ᜄ[2];
						int u = this.ᜃ.\u1714;
						int num4 = 0;
						int num5 = 3;
						for (;;)
						{
							switch (num5)
							{
							case 0:
								A_1++;
								num4++;
								num5 = 6;
								continue;
							case 1:
								goto IL_00B3;
							case 2:
							{
								if (num4 >= A_4)
								{
									num5 = 5;
									continue;
								}
								int num6 = 0;
								int num7 = 0;
								num5 = 1;
								continue;
							}
							case 3:
								if (true)
								{
								}
								goto IL_00E6;
							case 4:
								goto IL_00B3;
							case 5:
								return;
							case 6:
								goto IL_00E6;
							case 7:
							{
								int num7;
								if (num7 >= u)
								{
									num5 = 0;
									continue;
								}
								int num6;
								A_2[A_3 + num4][num6] = A_0[0].ᜀ(A_1 + num)[num7];
								A_2[A_3 + num4][num6 + 1] = A_0[0].ᜀ(A_1 + num2)[num7];
								A_2[A_3 + num4][num6 + 2] = A_0[0].ᜀ(A_1 + num3)[num7];
								num6 += 3;
								num7++;
								num5 = 4;
								continue;
							}
							}
							break;
							IL_00B3:
							num5 = 7;
							continue;
							IL_00E6:
							num5 = 2;
						}
						break;
					}
					}
				}
			}
			return;
		}
	}

	// Token: 0x060032E5 RID: 13029 RVA: 0x002A12B8 File Offset: 0x002A02B8
	private void ᜁ(sprừ[] A_0, int A_1, byte[][] A_2, int A_3, int A_4)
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
		spr\u1BA7.ᜀ(A_0[0], A_1 + this.ᜄ[0], A_2, A_3, A_4, this.ᜃ.\u1714);
	}

	// Token: 0x060032E6 RID: 13030 RVA: 0x002A1318 File Offset: 0x002A0318
	private void ᜀ(sprừ[] A_0, int A_1, byte[][] A_2, int A_3, int A_4)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 0;
				int num2 = 5;
				for (;;)
				{
					IL_0010:
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						goto IL_0054;
					case 1:
					{
						int i;
						while (i > 0)
						{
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
								int num3;
								int num4;
								int num5;
								int num6;
								A_2[A_3 + num][num3 + num4] = A_0[num3].ᜀ(A_1 + num5)[num6];
								num4 += this.ᜃ.ᜃ;
								num6++;
								i--;
								num2 = 6;
								goto IL_0010;
							}
							}
						}
						num2 = 8;
						continue;
					}
					case 2:
						return;
					case 3:
						A_1++;
						num++;
						num2 = 10;
						continue;
					case 4:
						goto IL_010C;
					case 5:
						goto IL_00AE;
					case 6:
						goto IL_010C;
					case 7:
					{
						if (num >= A_4)
						{
							num2 = 2;
							continue;
						}
						int num3 = 0;
						num2 = 0;
						continue;
					}
					case 8:
					{
						int num3;
						num3++;
						num2 = 11;
						continue;
					}
					case 9:
					{
						int num3;
						if (num3 >= this.ᜃ.ᜃ)
						{
							num2 = 3;
							continue;
						}
						int num6 = 0;
						int num4 = 0;
						int num5 = this.ᜄ[num3];
						int i = this.ᜃ.\u1714;
						num2 = 4;
						continue;
					}
					case 10:
						goto IL_00AE;
					case 11:
						goto IL_0054;
					}
					break;
					IL_0054:
					num2 = 9;
					continue;
					IL_00AE:
					num2 = 7;
					continue;
					IL_010C:
					num2 = 1;
				}
			}
			return;
		}
	}

	// Token: 0x060032E7 RID: 13031 RVA: 0x002A14B0 File Offset: 0x002A04B0
	private static int ᜀ(double A_0)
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
		return (int)(A_0 * 65536.0 + 0.5);
	}

	// Token: 0x04002802 RID: 10242
	private const int ᜀ = 16;

	// Token: 0x04002803 RID: 10243
	private const int ᜁ = 32768;

	// Token: 0x04002804 RID: 10244
	private sprℾ.ColorConverter ᜂ;

	// Token: 0x04002805 RID: 10245
	private spr\u1A55 ᜃ;

	// Token: 0x04002806 RID: 10246
	private int[] ᜄ;

	// Token: 0x04002807 RID: 10247
	private int[] ᜅ;

	// Token: 0x04002808 RID: 10248
	private int[] ᜆ;

	// Token: 0x04002809 RID: 10249
	private int[] ᜇ;

	// Token: 0x0400280A RID: 10250
	private int[] ᜈ;

	// Token: 0x020006BA RID: 1722
	private enum ColorConverter
	{
		// Token: 0x0400280C RID: 10252
		grayscale_converter,
		// Token: 0x0400280D RID: 10253
		ycc_rgb_converter,
		// Token: 0x0400280E RID: 10254
		gray_rgb_converter,
		// Token: 0x0400280F RID: 10255
		null_converter,
		// Token: 0x04002810 RID: 10256
		ycck_cmyk_converter
	}
}
