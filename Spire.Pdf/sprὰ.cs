using System;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;

// Token: 0x02000481 RID: 1153
internal class sprὰ : spr\u2092
{
	// Token: 0x06001EA8 RID: 7848 RVA: 0x001813FC File Offset: 0x001803FC
	public sprὰ(spr\u1A55 A_0)
	{
		this.ᜇ = A_0;
		this.ᜐ[0] = null;
		this.ᜏ[0] = null;
		if (A_0.\u1716 > 4)
		{
			A_0.ᜀ(J_MESSAGE_CODE.JERR_QUANT_COMPONENTS, new object[] { 4 });
		}
		if (A_0.ᜐ > 256)
		{
			A_0.ᜀ(J_MESSAGE_CODE.JERR_QUANT_MANY_COLORS, new object[] { 256 });
		}
		this.ᜃ();
		this.ᜂ();
		if (A_0.ᜎ == J_DITHER_MODE.JDITHER_FS)
		{
			this.ᜀ();
		}
	}

	// Token: 0x06001EA9 RID: 7849 RVA: 0x001814C0 File Offset: 0x001804C0
	public virtual void ᜀ(bool A_0)
	{
		for (;;)
		{
			for (;;)
			{
				this.ᜇ.\u171A = this.ᜈ;
				this.ᜇ.\u1719 = this.ᜉ;
				J_DITHER_MODE j_DITHER_MODE = this.ᜇ.ᜎ;
				int num = 10;
				for (;;)
				{
					int num2;
					int num3;
					switch (num)
					{
					case 0:
						if (this.ᜏ[0] == null)
						{
							num = 2;
							continue;
						}
						return;
					case 1:
						if (!this.ᜌ)
						{
							num = 20;
							continue;
						}
						goto IL_00D1;
					case 2:
						goto IL_00F4;
					case 3:
						if (this.ᜇ.\u1716 == 3)
						{
							num = 4;
							continue;
						}
						this.ᜆ = sprὰ.QuantizerType.quantize3_ord_dither_quantizer;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num = 5;
							continue;
						}
						break;
					case 4:
						this.ᜆ = sprὰ.QuantizerType.quantize3_ord_dither_quantizer;
						num = 21;
						continue;
					case 5:
						goto IL_0277;
					case 6:
						goto IL_0128;
					case 7:
						if (this.ᜇ.\u1716 == 3)
						{
							num = 18;
							continue;
						}
						goto IL_00F9;
					case 8:
						this.ᜇ.ᜀ(J_MESSAGE_CODE.JERR_NOT_COMPILED);
						num = 11;
						continue;
					case 9:
						goto IL_02A4;
					case 10:
						switch (j_DITHER_MODE)
						{
						case J_DITHER_MODE.JDITHER_NONE:
							num = 7;
							continue;
						case J_DITHER_MODE.JDITHER_ORDERED:
							num = 3;
							continue;
						case J_DITHER_MODE.JDITHER_FS:
							this.ᜆ = sprὰ.QuantizerType.quantize_fs_dither_quantizer;
							this.ᜑ = false;
							num = 12;
							continue;
						default:
							num = 19;
							continue;
						}
						break;
					case 11:
						return;
					case 12:
						if (this.ᜐ[0] == null)
						{
							num = 15;
							continue;
						}
						goto IL_02A4;
					case 13:
						goto IL_00D1;
					case 14:
						goto IL_0101;
					case 15:
						this.ᜀ();
						num = 9;
						continue;
					case 16:
						goto IL_0101;
					case 17:
						if (num2 >= this.ᜇ.\u1716)
						{
							num = 6;
							continue;
						}
						Array.Clear(this.ᜐ[num2], 0, num3);
						num2++;
						num = 14;
						continue;
					case 18:
						goto IL_0156;
					case 19:
						num = 8;
						continue;
					case 20:
						this.ᜂ();
						num = 13;
						continue;
					case 21:
						goto IL_0277;
					}
					break;
					IL_00D1:
					num = 0;
					continue;
					IL_0101:
					num = 17;
					continue;
					IL_0277:
					this.ᜎ = 0;
					num = 1;
					continue;
					IL_02A4:
					num3 = this.ᜇ.\u1714 + 2;
					num2 = 0;
					num = 16;
				}
			}
		}
		IL_00F4:
		this.ᜁ();
		return;
		IL_00F9:
		this.ᜆ = sprὰ.QuantizerType.color_quantizer;
		return;
		IL_0128:
		if (true)
		{
		}
		return;
		IL_0156:
		this.ᜆ = sprὰ.QuantizerType.color_quantizer3;
	}

	// Token: 0x06001EAA RID: 7850 RVA: 0x00181798 File Offset: 0x00180798
	public virtual void ᜅ(byte[][] A_0, int A_1, byte[][] A_2, int A_3, int A_4)
	{
		for (;;)
		{
			sprὰ.QuantizerType quantizerType = this.ᜆ;
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch (quantizerType)
					{
					case sprὰ.QuantizerType.color_quantizer3:
						goto IL_00AC;
					case sprὰ.QuantizerType.color_quantizer:
						goto IL_0083;
					case sprὰ.QuantizerType.quantize3_ord_dither_quantizer:
						goto IL_00BA;
					case sprὰ.QuantizerType.quantize_ord_dither_quantizer:
						goto IL_0075;
					case sprὰ.QuantizerType.quantize_fs_dither_quantizer:
						goto IL_009E;
					default:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0073;
						default:
							if (false)
							{
							}
							num = 1;
							continue;
						}
						break;
					}
					break;
				case 1:
					goto IL_0073;
				case 2:
					goto IL_009C;
				}
				break;
				IL_0073:
				num = 2;
			}
		}
		IL_0075:
		this.ᜂ(A_0, A_1, A_2, A_3, A_4);
		return;
		IL_0083:
		this.ᜄ(A_0, A_1, A_2, A_3, A_4);
		return;
		IL_009C:
		this.ᜇ.ᜀ(J_MESSAGE_CODE.JERR_NOTIMPL);
		return;
		IL_009E:
		this.ᜀ(A_0, A_1, A_2, A_3, A_4);
		return;
		IL_00AC:
		this.ᜃ(A_0, A_1, A_2, A_3, A_4);
		return;
		IL_00BA:
		this.ᜁ(A_0, A_1, A_2, A_3, A_4);
	}

	// Token: 0x06001EAB RID: 7851 RVA: 0x0018187C File Offset: 0x0018087C
	public virtual void ᜅ()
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
	}

	// Token: 0x06001EAC RID: 7852 RVA: 0x001818B8 File Offset: 0x001808B8
	public virtual void ᜄ()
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
		this.ᜇ.ᜀ(J_MESSAGE_CODE.JERR_MODE_CHANGE);
	}

	// Token: 0x06001EAD RID: 7853 RVA: 0x00181900 File Offset: 0x00180900
	private void ᜄ(byte[][] A_0, int A_1, byte[][] A_2, int A_3, int A_4)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int u = this.ᜇ.\u1716;
				int num = 0;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_009E;
					case 1:
						num++;
						num2 = 11;
						continue;
					case 2:
						goto IL_00B7;
					case 3:
					{
						int num3;
						if (num3 <= 0)
						{
							num2 = 1;
							continue;
						}
						int num4 = 0;
						int num5 = 0;
						num2 = 7;
						continue;
					}
					case 4:
						if (true)
						{
						}
						goto IL_0060;
					case 5:
						return;
					case 6:
					{
						int num4;
						int num6;
						int num7;
						A_2[num6][num7] = (byte)num4;
						num7++;
						int num3;
						num3--;
						num2 = 0;
						continue;
					}
					case 7:
						goto IL_013F;
					case 8:
					{
						int num5;
						if (num5 >= u)
						{
							num2 = 6;
							continue;
						}
						int num4;
						int num8;
						int num9;
						num4 += (int)this.ᜊ[num5][this.ᜋ[num5] + (int)A_0[num8][num9]];
						num9++;
						num5++;
						num2 = 10;
						continue;
					}
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009E;
						default:
						{
							if (false)
							{
							}
							if (num >= A_4)
							{
								num2 = 5;
								continue;
							}
							int num9 = 0;
							int num8 = A_1 + num;
							int num7 = 0;
							int num6 = A_3 + num;
							int num3 = this.ᜇ.\u1714;
							num2 = 4;
							continue;
						}
						}
						break;
					case 10:
						goto IL_013F;
					case 11:
						goto IL_00B7;
					}
					break;
					IL_0060:
					num2 = 3;
					continue;
					IL_009E:
					goto IL_0060;
					IL_00B7:
					num2 = 9;
					continue;
					IL_013F:
					num2 = 8;
				}
			}
			return;
		}
	}

	// Token: 0x06001EAE RID: 7854 RVA: 0x00181AB0 File Offset: 0x00180AB0
	private void ᜃ(byte[][] A_0, int A_1, byte[][] A_2, int A_3, int A_4)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int u = this.ᜇ.\u1714;
				int num = 0;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						int num3;
						if (num3 <= 0)
						{
							num2 = 7;
							continue;
						}
						int num5;
						int num6;
						int num4 = (int)this.ᜊ[0][this.ᜋ[0] + (int)A_0[num5][num6]];
						num6++;
						num4 += (int)this.ᜊ[1][this.ᜋ[1] + (int)A_0[num5][num6]];
						num6++;
						num4 += (int)this.ᜊ[2][this.ᜋ[2] + (int)A_0[num5][num6]];
						num6++;
						int num7;
						int num8;
						A_2[num7][num8] = (byte)num4;
						num8++;
						num3--;
						num2 = 1;
						continue;
					}
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0057;
						default:
							if (false)
							{
							}
							goto IL_006A;
						}
						break;
					case 2:
						goto IL_00AD;
					case 3:
						if (true)
						{
						}
						goto IL_00AD;
					case 4:
						return;
					case 5:
					{
						if (num >= A_4)
						{
							num2 = 4;
							continue;
						}
						int num6 = 0;
						int num5 = A_1 + num;
						int num8 = 0;
						int num7 = A_3 + num;
						int num3 = u;
						num2 = 6;
						continue;
					}
					case 6:
						goto IL_006A;
					case 7:
						num++;
						goto IL_0057;
					}
					break;
					IL_0057:
					num2 = 3;
					continue;
					IL_006A:
					num2 = 0;
					continue;
					IL_00AD:
					num2 = 5;
				}
			}
			return;
		}
	}

	// Token: 0x06001EAF RID: 7855 RVA: 0x00181C30 File Offset: 0x00180C30
	private void ᜂ(byte[][] A_0, int A_1, byte[][] A_2, int A_3, int A_4)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int u = this.ᜇ.\u1716;
				int u2 = this.ᜇ.\u1714;
				int num = 0;
				int num2 = 10;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_006F;
					case 1:
						goto IL_00A8;
					case 2:
						goto IL_015A;
					case 3:
						goto IL_00CE;
					case 4:
						goto IL_015A;
					case 5:
					{
						int num3;
						if (num3 <= 0)
						{
							num2 = 11;
							continue;
						}
						int num4;
						byte[] array = A_2[num4];
						int num6;
						int num5 = num6;
						int num7;
						int num8;
						int num9;
						int num10;
						array[num5] += this.ᜊ[num7][this.ᜋ[num7] + (int)A_0[A_1 + num][num8] + this.ᜏ[num7][num9][num10]];
						num8 += u;
						num6++;
						num10 = (num10 + 1) & 15;
						num3--;
						num2 = 4;
						continue;
					}
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A8;
						default:
						{
							if (false)
							{
							}
							if (num >= A_4)
							{
								num2 = 7;
								continue;
							}
							Array.Clear(A_2[A_3 + num], 0, u2);
							int num9 = this.ᜎ;
							int num7 = 0;
							num2 = 0;
							continue;
						}
						}
						break;
					case 7:
						return;
					case 8:
					{
						int num9 = (num9 + 1) & 15;
						this.ᜎ = num9;
						num++;
						num2 = 3;
						continue;
					}
					case 9:
					{
						int num7;
						if (num7 >= u)
						{
							num2 = 8;
							continue;
						}
						int num8 = num7;
						int num6 = 0;
						int num4 = A_3 + num;
						int num10 = 0;
						int num3 = u2;
						num2 = 2;
						continue;
					}
					case 10:
						goto IL_00CE;
					case 11:
					{
						if (true)
						{
						}
						int num7;
						num7++;
						num2 = 1;
						continue;
					}
					}
					break;
					IL_006F:
					num2 = 9;
					continue;
					IL_00A8:
					goto IL_006F;
					IL_00CE:
					num2 = 6;
					continue;
					IL_015A:
					num2 = 5;
				}
			}
			return;
		}
	}

	// Token: 0x06001EB0 RID: 7856 RVA: 0x00181E34 File Offset: 0x00180E34
	private void ᜁ(byte[][] A_0, int A_1, byte[][] A_2, int A_3, int A_4)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int u = this.ᜇ.\u1714;
				int num = 0;
				int num2 = 6;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						int num3 = (num3 + 1) & 15;
						this.ᜎ = num3;
						num++;
						goto IL_0065;
					}
					case 1:
						return;
					case 2:
					{
						if (num >= A_4)
						{
							num2 = 1;
							continue;
						}
						int num3 = this.ᜎ;
						int num4 = A_1 + num;
						int num5 = 0;
						int num6 = 0;
						int num7 = A_3 + num;
						int num8 = 0;
						int num9 = u;
						num2 = 4;
						continue;
					}
					case 3:
						goto IL_00C7;
					case 4:
						goto IL_0070;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0065;
						default:
							if (false)
							{
							}
							goto IL_0070;
						}
						break;
					case 6:
						goto IL_00C7;
					case 7:
					{
						int num9;
						if (num9 <= 0)
						{
							num2 = 0;
							continue;
						}
						int num3;
						int num4;
						int num5;
						int num8;
						int num10 = (int)this.ᜊ[0][this.ᜋ[0] + (int)A_0[num4][num5] + this.ᜏ[0][num3][num8]];
						num5++;
						num10 += (int)this.ᜊ[1][this.ᜋ[1] + (int)A_0[num4][num5] + this.ᜏ[1][num3][num8]];
						num5++;
						num10 += (int)this.ᜊ[2][this.ᜋ[2] + (int)A_0[num4][num5] + this.ᜏ[2][num3][num8]];
						num5++;
						int num6;
						int num7;
						A_2[num7][num6] = (byte)num10;
						num6++;
						num8 = (num8 + 1) & 15;
						num9--;
						num2 = 5;
						continue;
					}
					}
					break;
					IL_0065:
					num2 = 3;
					continue;
					IL_0070:
					num2 = 7;
					continue;
					IL_00C7:
					if (true)
					{
					}
					num2 = 2;
				}
			}
			return;
		}
	}

	// Token: 0x06001EB1 RID: 7857 RVA: 0x00182014 File Offset: 0x00181014
	private void ᜀ(byte[][] A_0, int A_1, byte[][] A_2, int A_3, int A_4)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int u = this.ᜇ.\u1716;
				int u2 = this.ᜇ.\u1714;
				byte[] u3 = this.ᜇ.\u1736;
				int u4 = this.ᜇ.\u1737;
				int num = 0;
				int num2 = 5;
				for (;;)
				{
					int num9;
					int num10;
					int num11;
					int num16;
					int num17;
					int num18;
					switch (num2)
					{
					case 0:
						return;
					case 1:
						goto IL_0210;
					case 2:
						this.ᜑ = !this.ᜑ;
						num++;
						num2 = 6;
						continue;
					case 3:
						num2 = 2;
						continue;
					case 4:
					{
						int num3;
						if (num3 >= u)
						{
							num2 = 3;
							continue;
						}
						int num4 = A_1 + num;
						int num5 = num3;
						int num6 = 0;
						int num7 = A_3 + num;
						int num8 = 0;
						num2 = 16;
						continue;
					}
					case 5:
						goto IL_0173;
					case 6:
						goto IL_0173;
					case 7:
					{
						if (num9 <= 0)
						{
							num2 = 9;
							continue;
						}
						int num3;
						int num8;
						num10 = spr\u1BA7.ᜃ(num10 + (int)this.ᜐ[num3][num8 + num11] + 8, 4);
						int num4;
						int num5;
						num10 += (int)A_0[num4][num5];
						num10 = (int)u3[u4 + num10];
						int num12 = (int)this.ᜊ[num3][this.ᜋ[num3] + num10];
						int num7;
						byte[] array = A_2[num7];
						int num6;
						int num13 = num6;
						array[num13] += (byte)num12;
						num10 -= (int)this.ᜈ[num3][num12];
						int num14 = num10;
						int num15 = num10 * 2;
						num10 += num15;
						this.ᜐ[num3][num8] = (short)(num16 + num10);
						num10 += num15;
						num16 = num17 + num10;
						num17 = num14;
						num10 += num15;
						num5 += num18;
						num6 += num11;
						num8 += num11;
						num9--;
						num2 = 12;
						continue;
					}
					case 8:
						goto IL_01EB;
					case 9:
					{
						int num3;
						int num8;
						this.ᜐ[num3][num8] = (short)num16;
						num3++;
						num2 = 8;
						continue;
					}
					case 10:
					{
						if (num >= A_4)
						{
							num2 = 0;
							continue;
						}
						Array.Clear(A_2[A_3 + num], 0, u2);
						int num3 = 0;
						num2 = 14;
						continue;
					}
					case 11:
						goto IL_0210;
					case 12:
						goto IL_0199;
					case 13:
					{
						int num5;
						num5 += (u2 - 1) * u;
						int num6;
						num6 += u2 - 1;
						num11 = -1;
						int num8 = u2 + 1;
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num2 = 11;
							continue;
						}
						break;
					}
					case 14:
						goto IL_01EB;
					case 15:
						goto IL_0199;
					case 16:
					{
						if (this.ᜑ)
						{
							num2 = 13;
							continue;
						}
						num11 = 1;
						int num8 = 0;
						num2 = 1;
						continue;
					}
					}
					break;
					IL_0173:
					num2 = 10;
					continue;
					IL_0199:
					num2 = 7;
					continue;
					IL_01EB:
					num2 = 4;
					continue;
					IL_0210:
					num18 = num11 * u;
					num10 = 0;
					num17 = 0;
					num16 = 0;
					num9 = u2;
					num2 = 15;
				}
			}
			return;
		}
	}

	// Token: 0x06001EB2 RID: 7858 RVA: 0x0018235C File Offset: 0x0018135C
	private void ᜃ()
	{
		switch (0)
		{
		default:
		{
			int num;
			byte[][] array;
			for (;;)
			{
				num = this.ᜀ(this.ᜍ);
				int num2 = 2;
				for (;;)
				{
					int num5;
					int num10;
					switch (num2)
					{
					case 0:
					{
						int num3;
						int num4;
						if (num3 >= num4)
						{
							num2 = 13;
							continue;
						}
						int num6;
						int num7;
						array[num5][num6 + num3] = (byte)num7;
						num3++;
						num2 = 12;
						continue;
					}
					case 1:
						this.ᜇ.ᜀ(1, J_MESSAGE_CODE.JTRC_QUANT_3_NCOLORS, new object[]
						{
							num,
							this.ᜍ[0],
							this.ᜍ[1],
							this.ᜍ[2]
						});
						num2 = 15;
						continue;
					case 2:
						if (this.ᜇ.\u1716 == 3)
						{
							num2 = 1;
							continue;
						}
						this.ᜇ.ᜀ(1, J_MESSAGE_CODE.JTRC_QUANT_NCOLORS, new object[] { num });
						num2 = 19;
						continue;
					case 3:
						goto IL_009F;
					case 4:
						goto IL_009F;
					case 5:
						goto IL_010E;
					case 6:
						goto IL_00C4;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02B1;
						default:
							goto IL_02E0;
						}
						break;
					case 8:
					{
						int num8;
						num8++;
						num2 = 5;
						continue;
					}
					case 9:
					{
						int num8;
						int num9;
						if (num8 >= num9)
						{
							num2 = 11;
							continue;
						}
						int num7 = sprὰ.ᜀ(num8, num9 - 1);
						int num4;
						int num6 = num8 * num4;
						if (true)
						{
						}
						num2 = 4;
						continue;
					}
					case 10:
					{
						int num6;
						if (num6 >= num)
						{
							num2 = 8;
							continue;
						}
						int num3 = 0;
						num2 = 6;
						continue;
					}
					case 11:
					{
						int num4;
						num10 = num4;
						num5++;
						num2 = 18;
						continue;
					}
					case 12:
						goto IL_00C4;
					case 13:
					{
						int num6;
						num6 += num10;
						num2 = 3;
						continue;
					}
					case 14:
						goto IL_010E;
					case 15:
						goto IL_02B1;
					case 16:
					{
						if (num5 >= this.ᜇ.\u1716)
						{
							num2 = 7;
							continue;
						}
						int num9 = this.ᜍ[num5];
						int num4 = num10 / num9;
						int num8 = 0;
						num2 = 14;
						continue;
					}
					case 17:
						goto IL_0178;
					case 18:
						goto IL_0178;
					case 19:
						goto IL_00EA;
					}
					break;
					IL_009F:
					num2 = 10;
					continue;
					IL_00C4:
					num2 = 0;
					continue;
					IL_00EA:
					array = spr\u1DA9.ᜁ(num, this.ᜇ.\u1716);
					num10 = num;
					num5 = 0;
					num2 = 17;
					continue;
					IL_02B1:
					goto IL_00EA;
					IL_010E:
					num2 = 9;
					continue;
					IL_0178:
					num2 = 16;
				}
			}
			IL_02E0:
			if (false)
			{
			}
			this.ᜈ = array;
			this.ᜉ = num;
			return;
		}
		}
	}

	// Token: 0x06001EB3 RID: 7859 RVA: 0x00182660 File Offset: 0x00181660
	private void ᜂ()
	{
		switch (0)
		{
		default:
		{
			int num = 7;
			for (;;)
			{
				int num2;
				int num3;
				int num5;
				int num6;
				int num7;
				int num8;
				int num9;
				switch (num)
				{
				case 0:
					if (num2 != 0)
					{
						num = 11;
						continue;
					}
					goto IL_02AC;
				case 1:
					goto IL_0224;
				case 2:
					if (num3 > 255)
					{
						num = 23;
						continue;
					}
					goto IL_01B6;
				case 3:
				{
					int num4 = 1;
					num = 16;
					continue;
				}
				case 4:
					return;
				case 5:
					if (num2 != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0229;
				case 6:
					goto IL_0229;
				case 8:
					goto IL_0125;
				case 9:
					num2 = 510;
					this.ᜌ = true;
					num = 10;
					continue;
				case 10:
					goto IL_01DC;
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0224;
					default:
						if (false)
						{
						}
						this.ᜋ[num5] += 255;
						num = 12;
						continue;
					}
					break;
				case 12:
					goto IL_02AC;
				case 13:
					goto IL_01B6;
				case 14:
					this.ᜊ[num5][this.ᜋ[num5] + num3] = (byte)(num6 * num7);
					num3++;
					num = 17;
					continue;
				case 15:
					goto IL_01DC;
				case 16:
					goto IL_0125;
				case 17:
					goto IL_0358;
				case 18:
					goto IL_0358;
				case 19:
					goto IL_0188;
				case 20:
					if (num5 >= this.ᜇ.\u1716)
					{
						num = 4;
						continue;
					}
					num8 = this.ᜍ[num5];
					num7 /= num8;
					num = 0;
					continue;
				case 21:
				{
					int num4;
					if (num4 > 255)
					{
						num = 6;
						continue;
					}
					this.ᜊ[num5][this.ᜋ[num5] + -num4] = this.ᜊ[num5][this.ᜋ[num5]];
					this.ᜊ[num5][this.ᜋ[num5] + 255 + num4] = this.ᜊ[num5][this.ᜋ[num5] + 255];
					num4++;
					num = 8;
					continue;
				}
				case 22:
					if (num3 <= num9)
					{
						num = 14;
						continue;
					}
					num9 = sprὰ.ᜁ(++num6, num8 - 1);
					num = 13;
					continue;
				case 23:
					num = 5;
					continue;
				}
				if (true)
				{
				}
				if (this.ᜇ.ᜎ == J_DITHER_MODE.JDITHER_ORDERED)
				{
					num = 9;
					continue;
				}
				num2 = 0;
				this.ᜌ = false;
				num = 15;
				continue;
				IL_0125:
				num = 21;
				continue;
				IL_0188:
				num = 20;
				continue;
				IL_0224:
				goto IL_0188;
				IL_01B6:
				num = 22;
				continue;
				IL_01DC:
				this.ᜊ = spr\u1DA9.ᜁ(256 + num2, this.ᜇ.\u1716);
				this.ᜋ = new int[this.ᜇ.\u1716];
				num7 = this.ᜉ;
				num5 = 0;
				num = 1;
				continue;
				IL_0229:
				num5++;
				num = 19;
				continue;
				IL_02AC:
				num6 = 0;
				num9 = sprὰ.ᜁ(0, num8 - 1);
				num3 = 0;
				num = 18;
				continue;
				IL_0358:
				num = 2;
			}
			return;
		}
		}
	}

	// Token: 0x06001EB4 RID: 7860 RVA: 0x001829F0 File Offset: 0x001819F0
	private void ᜁ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 0;
				int num2 = 4;
				for (;;)
				{
					int num4;
					switch (num2)
					{
					case 0:
						goto IL_007E;
					case 1:
						goto IL_013B;
					case 2:
					{
						int num3 = num4;
						num2 = 9;
						continue;
					}
					case 3:
						return;
					case 4:
						goto IL_013B;
					case 5:
						if (num4 >= num)
						{
							num2 = 0;
							continue;
						}
						num2 = 14;
						continue;
					case 6:
					{
						if (num >= this.ᜇ.\u1716)
						{
							num2 = 3;
							continue;
						}
						int num5 = this.ᜍ[num];
						int num3 = -1;
						num4 = 0;
						num2 = 8;
						continue;
					}
					case 7:
						goto IL_00E8;
					case 8:
						goto IL_0188;
					case 9:
						goto IL_007E;
					case 10:
						goto IL_0188;
					case 11:
						goto IL_00E8;
					case 12:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0163;
						default:
						{
							if (true)
							{
							}
							if (false)
							{
							}
							int num5;
							this.ᜏ[num] = sprὰ.ᜀ(num5);
							num2 = 7;
							continue;
						}
						}
						break;
					case 13:
					{
						int num3;
						if (num3 == -1)
						{
							num2 = 12;
							continue;
						}
						this.ᜏ[num] = this.ᜏ[num3];
						num2 = 11;
						continue;
					}
					case 14:
					{
						int num5;
						if (num5 == this.ᜍ[num4])
						{
							num2 = 2;
							continue;
						}
						goto IL_0163;
					}
					}
					break;
					IL_007E:
					num2 = 13;
					continue;
					IL_00E8:
					num++;
					num2 = 1;
					continue;
					IL_013B:
					num2 = 6;
					continue;
					IL_0163:
					num4++;
					num2 = 10;
					continue;
					IL_0188:
					num2 = 5;
				}
			}
			return;
		}
	}

	// Token: 0x06001EB5 RID: 7861 RVA: 0x00182BAC File Offset: 0x00181BAC
	private void ᜀ()
	{
		for (;;)
		{
			int num = 0;
			if (true)
			{
			}
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num >= this.ᜇ.\u1716)
					{
						num2 = 1;
						continue;
					}
					this.ᜐ[num] = new short[this.ᜇ.\u1714 + 2];
					num++;
					num2 = 3;
					continue;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009B;
					default:
						goto IL_0060;
					}
					break;
				case 2:
					goto IL_002C;
				case 3:
					goto IL_009B;
				}
				break;
				IL_002C:
				num2 = 0;
				continue;
				IL_009B:
				goto IL_002C;
			}
		}
		IL_0060:
		if (false)
		{
		}
	}

	// Token: 0x06001EB6 RID: 7862 RVA: 0x00182C58 File Offset: 0x00181C58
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
		return ((2 * A_0 + 1) * 255 + A_1) / (2 * A_1);
	}

	// Token: 0x06001EB7 RID: 7863 RVA: 0x00182CA4 File Offset: 0x00181CA4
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
		return (A_0 * 255 + A_1 / 2) / A_1;
	}

	// Token: 0x06001EB8 RID: 7864 RVA: 0x00182CEC File Offset: 0x00181CEC
	private int ᜀ(int[] A_0)
	{
		switch (0)
		{
		default:
		{
			int num6;
			for (;;)
			{
				if (true)
				{
				}
				int u = this.ᜇ.\u1716;
				int num = this.ᜇ.ᜐ;
				int num2 = 1;
				long num3 = 0L;
				int num4 = 21;
				for (;;)
				{
					int num5;
					bool flag;
					int num7;
					int num8;
					int num9;
					int num10;
					switch (num4)
					{
					case 0:
						goto IL_032E;
					case 1:
						if (num5 >= u)
						{
							num4 = 13;
							continue;
						}
						A_0[num5] = num2;
						num6 *= num2;
						num5++;
						num4 = 26;
						continue;
					case 2:
						if (!flag)
						{
							num4 = 9;
							continue;
						}
						goto IL_032E;
					case 3:
						if (num7 >= u)
						{
							num4 = 11;
							continue;
						}
						num4 = 5;
						continue;
					case 4:
						num4 = 14;
						continue;
					case 5:
						if (this.ᜇ.ᜅ != J_COLOR_SPACE.JCS_RGB)
						{
							num4 = 15;
							continue;
						}
						num4 = 18;
						continue;
					case 6:
						A_0[num8]++;
						num6 = (int)num3;
						flag = true;
						num7++;
						num4 = 19;
						continue;
					case 7:
						goto IL_0262;
					case 8:
						num2--;
						num4 = 25;
						continue;
					case 9:
						return num6;
					case 10:
						this.ᜇ.ᜀ(J_MESSAGE_CODE.JERR_QUANT_FEW_COLORS, new object[] { (int)num3 });
						goto IL_02E2;
					case 11:
						goto IL_023E;
					case 12:
						num9 = num7;
						goto IL_0207;
					case 13:
						flag = false;
						num4 = 0;
						continue;
					case 14:
						if (num3 > (long)num)
						{
							num4 = 8;
							continue;
						}
						goto IL_0279;
					case 15:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02E2;
						default:
							if (false)
							{
							}
							num4 = 12;
							continue;
						}
						break;
					case 16:
						if (num3 <= (long)num)
						{
							num4 = 6;
							continue;
						}
						goto IL_023E;
					case 17:
						if (num10 >= u)
						{
							num4 = 4;
							continue;
						}
						num3 *= (long)num2;
						num10++;
						num4 = 24;
						continue;
					case 18:
						num9 = sprὰ.ᜄ[num7];
						goto IL_0207;
					case 19:
						goto IL_019B;
					case 20:
						goto IL_029B;
					case 21:
						goto IL_0279;
					case 22:
						goto IL_01BD;
					case 23:
						goto IL_019B;
					case 24:
						goto IL_029B;
					case 25:
						if (num2 < 2)
						{
							num4 = 10;
							continue;
						}
						goto IL_0262;
					case 26:
						goto IL_01BD;
					}
					break;
					IL_019B:
					num4 = 3;
					continue;
					IL_01BD:
					num4 = 1;
					continue;
					IL_0207:
					num8 = num9;
					num3 = (long)(num6 / A_0[num8]);
					num3 *= (long)(A_0[num8] + 1);
					num4 = 16;
					continue;
					IL_023E:
					num4 = 2;
					continue;
					IL_0262:
					num6 = 1;
					num5 = 0;
					num4 = 22;
					continue;
					IL_0279:
					num2++;
					num3 = (long)num2;
					num10 = 1;
					num4 = 20;
					continue;
					IL_029B:
					num4 = 17;
					continue;
					IL_02E2:
					num4 = 7;
					continue;
					IL_032E:
					flag = false;
					num7 = 0;
					num4 = 23;
				}
			}
			return num6;
		}
		}
	}

	// Token: 0x06001EB9 RID: 7865 RVA: 0x00183040 File Offset: 0x00182040
	private static int[][] ᜀ(int A_0)
	{
		switch (0)
		{
		default:
		{
			int[][] array;
			for (;;)
			{
				array = new int[16][];
				int num = 0;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						int num3 = 512 * (A_0 - 1);
						int num4 = 0;
						num2 = 2;
						continue;
					}
					case 1:
					{
						int num3;
						int num4;
						int num5;
						int num6;
						array[num4][num5] = ((num6 < 0) ? (-(-num6 / num3)) : (num6 / num3));
						num5++;
						num2 = 10;
						continue;
					}
					case 2:
						goto IL_00CB;
					case 3:
						goto IL_00CB;
					case 4:
						goto IL_0163;
					case 5:
					{
						int num5;
						if (num5 >= 16)
						{
							num2 = 9;
							continue;
						}
						int num4;
						int num6 = (int)((byte.MaxValue - 2 * sprὰ.ᜅ[num4][num5]) * byte.MaxValue);
						goto IL_0087;
					}
					case 6:
						if (num >= 16)
						{
							num2 = 0;
							continue;
						}
						array[num] = new int[16];
						num++;
						num2 = 12;
						continue;
					case 7:
						goto IL_012B;
					case 8:
					{
						int num4;
						if (num4 >= 16)
						{
							num2 = 11;
							continue;
						}
						int num5 = 0;
						num2 = 7;
						continue;
					}
					case 9:
					{
						int num4;
						num4++;
						num2 = 3;
						continue;
					}
					case 10:
						goto IL_012B;
					case 11:
						return array;
					case 12:
						goto IL_0163;
					}
					break;
					IL_0087:
					num2 = 1;
					continue;
					IL_012B:
					num2 = 5;
					continue;
					IL_0163:
					if (true)
					{
					}
					num2 = 6;
					continue;
					IL_00CB:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0087;
					default:
						if (false)
						{
						}
						num2 = 8;
						break;
					}
				}
			}
			return array;
		}
		}
	}

	// Token: 0x06001EBA RID: 7866 RVA: 0x001831F8 File Offset: 0x001821F8
	// Note: this type is marked as 'beforefieldinit'.
	static sprὰ()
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
		sprὰ.ᜄ = new int[] { 1, 0, 2 };
		sprὰ.ᜅ = new byte[][]
		{
			new byte[]
			{
				0, 192, 48, 240, 12, 204, 60, 252, 3, 195,
				51, 243, 15, 207, 63, byte.MaxValue
			},
			new byte[]
			{
				128, 64, 176, 112, 140, 76, 188, 124, 131, 67,
				179, 115, 143, 79, 191, 127
			},
			new byte[]
			{
				32, 224, 16, 208, 44, 236, 28, 220, 35, 227,
				19, 211, 47, 239, 31, 223
			},
			new byte[]
			{
				160, 96, 144, 80, 172, 108, 156, 92, 163, 99,
				147, 83, 175, 111, 159, 95
			},
			new byte[]
			{
				8, 200, 56, 248, 4, 196, 52, 244, 11, 203,
				59, 251, 7, 199, 55, 247
			},
			new byte[]
			{
				136, 72, 184, 120, 132, 68, 180, 116, 139, 75,
				187, 123, 135, 71, 183, 119
			},
			new byte[]
			{
				40, 232, 24, 216, 36, 228, 20, 212, 43, 235,
				27, 219, 39, 231, 23, 215
			},
			new byte[]
			{
				168, 104, 152, 88, 164, 100, 148, 84, 171, 107,
				155, 91, 167, 103, 151, 87
			},
			new byte[]
			{
				2, 194, 50, 242, 14, 206, 62, 254, 1, 193,
				49, 241, 13, 205, 61, 253
			},
			new byte[]
			{
				130, 66, 178, 114, 142, 78, 190, 126, 129, 65,
				177, 113, 141, 77, 189, 125
			},
			new byte[]
			{
				34, 226, 18, 210, 46, 238, 30, 222, 33, 225,
				17, 209, 45, 237, 29, 221
			},
			new byte[]
			{
				162, 98, 146, 82, 174, 110, 158, 94, 161, 97,
				145, 81, 173, 109, 157, 93
			},
			new byte[]
			{
				10, 202, 58, 250, 6, 198, 54, 246, 9, 201,
				57, 249, 5, 197, 53, 245
			},
			new byte[]
			{
				138, 74, 186, 122, 134, 70, 182, 118, 137, 73,
				185, 121, 133, 69, 181, 117
			},
			new byte[]
			{
				42, 234, 26, 218, 38, 230, 22, 214, 41, 233,
				25, 217, 37, 229, 21, 213
			},
			new byte[]
			{
				170, 106, 154, 90, 166, 102, 150, 86, 169, 105,
				153, 89, 165, 101, 149, 85
			}
		};
	}

	// Token: 0x04001AB1 RID: 6833
	private const int ᜀ = 4;

	// Token: 0x04001AB2 RID: 6834
	private const int ᜁ = 16;

	// Token: 0x04001AB3 RID: 6835
	private const int ᜂ = 256;

	// Token: 0x04001AB4 RID: 6836
	private const int ᜃ = 15;

	// Token: 0x04001AB5 RID: 6837
	private static int[] ᜄ;

	// Token: 0x04001AB6 RID: 6838
	private static byte[][] ᜅ;

	// Token: 0x04001AB7 RID: 6839
	private sprὰ.QuantizerType ᜆ;

	// Token: 0x04001AB8 RID: 6840
	private spr\u1A55 ᜇ;

	// Token: 0x04001AB9 RID: 6841
	private byte[][] ᜈ;

	// Token: 0x04001ABA RID: 6842
	private int ᜉ;

	// Token: 0x04001ABB RID: 6843
	private byte[][] ᜊ;

	// Token: 0x04001ABC RID: 6844
	private int[] ᜋ;

	// Token: 0x04001ABD RID: 6845
	private bool ᜌ;

	// Token: 0x04001ABE RID: 6846
	private int[] ᜍ = new int[4];

	// Token: 0x04001ABF RID: 6847
	private int ᜎ;

	// Token: 0x04001AC0 RID: 6848
	private int[][][] ᜏ = new int[4][][];

	// Token: 0x04001AC1 RID: 6849
	private short[][] ᜐ = new short[4][];

	// Token: 0x04001AC2 RID: 6850
	private bool ᜑ;

	// Token: 0x02000482 RID: 1154
	private enum QuantizerType
	{
		// Token: 0x04001AC4 RID: 6852
		color_quantizer3,
		// Token: 0x04001AC5 RID: 6853
		color_quantizer,
		// Token: 0x04001AC6 RID: 6854
		quantize3_ord_dither_quantizer,
		// Token: 0x04001AC7 RID: 6855
		quantize_ord_dither_quantizer,
		// Token: 0x04001AC8 RID: 6856
		quantize_fs_dither_quantizer
	}
}
