using System;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;

// Token: 0x020003EA RID: 1002
internal class spr\u257D : spr\u2092
{
	// Token: 0x06001934 RID: 6452 RVA: 0x001402A4 File Offset: 0x0013F2A4
	public spr\u257D(spr\u1A55 A_0)
	{
		this.\u1718 = A_0;
		if (A_0.\u1716 != 3)
		{
			A_0.ᜀ(J_MESSAGE_CODE.JERR_NOTIMPL);
		}
		this.\u171B = new ushort[32][];
		for (int i = 0; i < 32; i++)
		{
			this.\u171B[i] = new ushort[2048];
		}
		this.\u171C = true;
		if (A_0.\u1713)
		{
			int num = A_0.ᜐ;
			if (num < 8)
			{
				A_0.ᜀ(J_MESSAGE_CODE.JERR_QUANT_FEW_COLORS, new object[] { 8 });
			}
			if (num > 256)
			{
				A_0.ᜀ(J_MESSAGE_CODE.JERR_QUANT_MANY_COLORS, new object[] { 256 });
			}
			this.\u1719 = spr\u1DA9.ᜁ(num, 3);
			this.\u171A = num;
		}
		if (A_0.ᜎ != J_DITHER_MODE.JDITHER_NONE)
		{
			A_0.ᜎ = J_DITHER_MODE.JDITHER_FS;
		}
		if (A_0.ᜎ == J_DITHER_MODE.JDITHER_FS)
		{
			this.\u171D = new short[(A_0.\u1714 + 2) * 3];
			this.ᜀ();
		}
	}

	// Token: 0x06001935 RID: 6453 RVA: 0x001403D4 File Offset: 0x0013F3D4
	public virtual void ᜀ(bool A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 18;
			for (;;)
			{
				int u;
				switch (num)
				{
				case 0:
					this.\u1718.ᜎ = J_DITHER_MODE.JDITHER_FS;
					num = 7;
					continue;
				case 1:
					if (true)
					{
					}
					goto IL_032D;
				case 2:
				{
					int num2 = 0;
					num = 12;
					continue;
				}
				case 3:
					goto IL_024D;
				case 4:
					this.ᜀ();
					num = 25;
					continue;
				case 5:
					this.\u171C = false;
					num = 29;
					continue;
				case 6:
					this.\u1716 = spr\u257D.QuantizerType.prescan_quantizer;
					this.\u1717 = true;
					this.\u171C = true;
					num = 1;
					continue;
				case 7:
					goto IL_03EA;
				case 8:
					if (this.\u1718.ᜎ == J_DITHER_MODE.JDITHER_FS)
					{
						num = 21;
						continue;
					}
					goto IL_032D;
				case 9:
				{
					int num2;
					if (num2 >= 32)
					{
						num = 5;
						continue;
					}
					Array.Clear(this.\u171B[num2], 0, this.\u171B[num2].Length);
					num2++;
					num = 27;
					continue;
				}
				case 10:
					this.\u1718.ᜀ(J_MESSAGE_CODE.JERR_QUANT_FEW_COLORS, new object[] { 1 });
					goto IL_031C;
				case 11:
					if (this.\u1718.ᜎ == J_DITHER_MODE.JDITHER_FS)
					{
						num = 13;
						continue;
					}
					this.\u1716 = spr\u257D.QuantizerType.pass2_no_dither_quantizer;
					num = 32;
					continue;
				case 12:
					goto IL_01A3;
				case 13:
					this.\u1716 = spr\u257D.QuantizerType.pass2_fs_dither_quantizer;
					num = 15;
					continue;
				case 14:
					if (this.\u171C)
					{
						num = 2;
						continue;
					}
					return;
				case 15:
					goto IL_02CA;
				case 16:
					goto IL_017B;
				case 17:
					if (u > 256)
					{
						num = 22;
						continue;
					}
					goto IL_01C2;
				case 19:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_031C;
					default:
						if (false)
						{
						}
						goto IL_017B;
					}
					break;
				case 20:
					goto IL_032D;
				case 21:
					num = 30;
					continue;
				case 22:
					this.\u1718.ᜀ(J_MESSAGE_CODE.JERR_QUANT_MANY_COLORS, new object[] { 256 });
					num = 31;
					continue;
				case 23:
				{
					int num3 = (this.\u1718.\u1714 + 2) * 3;
					this.\u171D = new short[num3];
					num = 19;
					continue;
				}
				case 24:
					if (A_0)
					{
						num = 6;
						continue;
					}
					num = 11;
					continue;
				case 25:
					goto IL_0355;
				case 26:
					if (this.ᜟ == null)
					{
						num = 4;
						continue;
					}
					goto IL_0355;
				case 27:
					goto IL_01A3;
				case 28:
					if (u < 1)
					{
						num = 10;
						continue;
					}
					goto IL_024D;
				case 29:
					return;
				case 30:
					if (this.\u171D == null)
					{
						num = 23;
						continue;
					}
					Array.Clear(this.\u171D, 0, this.\u171D.Length);
					num = 16;
					continue;
				case 31:
					goto IL_01C2;
				case 32:
					goto IL_02CA;
				}
				if (this.\u1718.ᜎ != J_DITHER_MODE.JDITHER_NONE)
				{
					num = 0;
					continue;
				}
				goto IL_03EA;
				IL_017B:
				num = 26;
				continue;
				IL_01A3:
				num = 9;
				continue;
				IL_01C2:
				num = 8;
				continue;
				IL_024D:
				num = 17;
				continue;
				IL_02CA:
				this.\u1717 = false;
				u = this.\u1718.\u1719;
				num = 28;
				continue;
				IL_031C:
				num = 3;
				continue;
				IL_032D:
				num = 14;
				continue;
				IL_0355:
				this.\u171E = false;
				num = 20;
				continue;
				IL_03EA:
				num = 24;
			}
			return;
		}
		}
	}

	// Token: 0x06001936 RID: 6454 RVA: 0x001407F0 File Offset: 0x0013F7F0
	public virtual void ᜂ(byte[][] A_0, int A_1, byte[][] A_2, int A_3, int A_4)
	{
		for (;;)
		{
			spr\u257D.QuantizerType u = this.\u1716;
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 1:
					if (true)
					{
					}
					switch (u)
					{
					case spr\u257D.QuantizerType.prescan_quantizer:
						goto IL_007B;
					case spr\u257D.QuantizerType.pass2_fs_dither_quantizer:
						goto IL_006D;
					case spr\u257D.QuantizerType.pass2_no_dither_quantizer:
						goto IL_0093;
					default:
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
					}
					break;
				case 2:
					goto IL_0091;
				}
				break;
			}
		}
		IL_006D:
		this.ᜁ(A_0, A_1, A_2, A_3, A_4);
		return;
		IL_007B:
		this.ᜀ(A_0, A_1, A_4);
		return;
		IL_0091:
		this.\u1718.ᜀ(J_MESSAGE_CODE.JERR_NOTIMPL);
		return;
		IL_0093:
		this.ᜀ(A_0, A_1, A_2, A_3, A_4);
	}

	// Token: 0x06001937 RID: 6455 RVA: 0x001408AC File Offset: 0x0013F8AC
	public virtual void ᜃ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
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
					this.ᜁ();
					if (true)
					{
					}
					num = 2;
					continue;
				}
				break;
			case 2:
				return;
			}
			IL_0026:
			if (this.\u1717)
			{
				num = 0;
				continue;
			}
			break;
			goto IL_0026;
		}
	}

	// Token: 0x06001938 RID: 6456 RVA: 0x00140928 File Offset: 0x0013F928
	public virtual void ᜂ()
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
		this.\u171C = true;
	}

	// Token: 0x06001939 RID: 6457 RVA: 0x0014096C File Offset: 0x0013F96C
	private void ᜀ(byte[][] A_0, int A_1, int A_2)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 0;
				int num2 = 6;
				for (;;)
				{
					int num6;
					int num7;
					switch (num2)
					{
					case 0:
						goto IL_006E;
					case 1:
						goto IL_00EC;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00FF;
						default:
							if (false)
							{
							}
							goto IL_0053;
						}
						break;
					case 3:
					{
						int num3;
						int num4;
						if (this.\u171B[num3][num4] <= 0)
						{
							num2 = 5;
							continue;
						}
						goto IL_006E;
					}
					case 4:
						num++;
						num2 = 1;
						continue;
					case 5:
					{
						int num3;
						ushort[] array = this.\u171B[num3];
						int num4;
						int num5 = num4;
						array[num5] -= 1;
						num2 = 0;
						continue;
					}
					case 6:
						goto IL_00EC;
					case 7:
						if (num >= A_2)
						{
							goto IL_00FF;
						}
						num6 = 0;
						num7 = this.\u1718.\u1714;
						if (true)
						{
						}
						num2 = 2;
						continue;
					case 8:
						return;
					case 9:
						goto IL_0053;
					case 10:
					{
						if (num7 <= 0)
						{
							num2 = 4;
							continue;
						}
						int num3 = A_0[A_1 + num][num6] >> 3;
						int num4 = (A_0[A_1 + num][num6 + 1] >> 2) * 32 + (A_0[A_1 + num][num6 + 2] >> 3);
						ushort[] array2 = this.\u171B[num3];
						int num8 = num4;
						array2[num8] += 1;
						num2 = 3;
						continue;
					}
					}
					break;
					IL_0053:
					num2 = 10;
					continue;
					IL_006E:
					num6 += 3;
					num7--;
					num2 = 9;
					continue;
					IL_00EC:
					num2 = 7;
					continue;
					IL_00FF:
					num2 = 8;
				}
			}
			return;
		}
	}

	// Token: 0x0600193A RID: 6458 RVA: 0x00140B18 File Offset: 0x0013FB18
	private void ᜁ(byte[][] A_0, int A_1, byte[][] A_2, int A_3, int A_4)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_02D9:
			num = 12;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				goto IL_006F;
			}
			break;
		}
		int num6;
		byte[] u;
		int u2;
		for (;;)
		{
			IL_002C:
			int num2;
			int num3;
			int num4;
			int num5;
			int num7;
			int num8;
			int num9;
			int num10;
			int num11;
			int num12;
			int num13;
			int num14;
			int num15;
			int num16;
			switch (num)
			{
			case 0:
				goto IL_0092;
			case 1:
				goto IL_01A5;
			case 2:
				this.\u171D[num2] = (short)num3;
				this.\u171D[num2 + 1] = (short)num4;
				this.\u171D[num2 + 2] = (short)num5;
				num6++;
				num = 3;
				continue;
			case 3:
				goto IL_0170;
			case 4:
				return;
			case 5:
				if (this.\u171E)
				{
					num = 8;
					continue;
				}
				num7 = 1;
				num8 = 3;
				num2 = 0;
				this.\u171E = true;
				num = 7;
				continue;
			case 6:
				goto IL_0097;
			case 7:
				goto IL_02FE;
			case 8:
				num9 += (this.\u1718.\u1714 - 1) * 3;
				num10 += this.\u1718.\u1714 - 1;
				num7 = -1;
				num8 = -3;
				num2 = (this.\u1718.\u1714 + 1) * 3;
				this.\u171E = false;
				num = 10;
				continue;
			case 9:
				if (num11 <= 0)
				{
					num = 2;
					continue;
				}
				num12 = spr\u1BA7.ᜃ(num12 + (int)this.\u171D[num2 + num8] + 8, 4);
				num13 = spr\u1BA7.ᜃ(num13 + (int)this.\u171D[num2 + num8 + 1] + 8, 4);
				num14 = spr\u1BA7.ᜃ(num14 + (int)this.\u171D[num2 + num8 + 2] + 8, 4);
				num12 = this.ᜟ[255 + num12];
				num13 = this.ᜟ[255 + num13];
				num14 = this.ᜟ[255 + num14];
				num12 += (int)A_0[A_1 + num6][num9];
				num13 += (int)A_0[A_1 + num6][num9 + 1];
				num14 += (int)A_0[A_1 + num6][num9 + 2];
				num12 = (int)u[u2 + num12];
				num13 = (int)u[u2 + num13];
				num14 = (int)u[u2 + num14];
				num15 = num12 >> 3;
				num16 = (num13 >> 2) * 32 + (num14 >> 3);
				num = 13;
				continue;
			case 10:
				goto IL_02FE;
			case 11:
				this.ᜀ(num12 >> 3, num13 >> 2, num14 >> 3);
				if (true)
				{
				}
				num = 1;
				continue;
			case 12:
				if (num6 >= A_4)
				{
					num = 4;
					continue;
				}
				num9 = 0;
				num10 = 0;
				num2 = 0;
				num = 5;
				continue;
			case 13:
				if (this.\u171B[num15][num16] == 0)
				{
					num = 11;
					continue;
				}
				goto IL_01A5;
			case 14:
				goto IL_0097;
			}
			goto IL_006F;
			IL_0097:
			num = 9;
			continue;
			IL_01A5:
			int num17 = (int)(this.\u171B[num15][num16] - 1);
			A_2[A_3 + num6][num10] = (byte)num17;
			num12 -= (int)this.\u1718.\u171A[0][num17];
			num13 -= (int)this.\u1718.\u171A[1][num17];
			num14 -= (int)this.\u1718.\u171A[2][num17];
			int num18 = num12;
			int num19 = num12 * 2;
			num12 += num19;
			this.\u171D[num2] = (short)(num3 + num12);
			num12 += num19;
			int num20;
			num3 = num20 + num12;
			num20 = num18;
			num12 += num19;
			num18 = num13;
			num19 = num13 * 2;
			num13 += num19;
			this.\u171D[num2 + 1] = (short)(num4 + num13);
			num13 += num19;
			int num21;
			num4 = num21 + num13;
			num21 = num18;
			num13 += num19;
			num18 = num14;
			num19 = num14 * 2;
			num14 += num19;
			this.\u171D[num2 + 2] = (short)(num5 + num14);
			num14 += num19;
			int num22;
			num5 = num22 + num14;
			num22 = num18;
			num14 += num19;
			num9 += num8;
			num10 += num7;
			num2 += num8;
			num11--;
			num = 14;
			continue;
			IL_02FE:
			num12 = 0;
			num13 = 0;
			num14 = 0;
			num20 = 0;
			num21 = 0;
			num22 = 0;
			num3 = 0;
			num4 = 0;
			num5 = 0;
			num11 = this.\u1718.\u1714;
			num = 6;
		}
		IL_0092:
		IL_0170:
		goto IL_02D9;
		IL_006F:
		u = this.\u1718.\u1736;
		u2 = this.\u1718.\u1737;
		num6 = 0;
		num = 0;
		goto IL_002C;
	}

	// Token: 0x0600193B RID: 6459 RVA: 0x00140F88 File Offset: 0x0013FF88
	private void ᜀ(byte[][] A_0, int A_1, byte[][] A_2, int A_3, int A_4)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 0;
				int num2 = 6;
				for (;;)
				{
					int num6;
					int num7;
					int num8;
					int num11;
					int num12;
					switch (num2)
					{
					case 0:
					{
						int num3;
						int num4;
						int num5;
						this.ᜀ(num3, num4, num5);
						num2 = 10;
						continue;
					}
					case 1:
						if (this.\u171B[num6][num7] == 0)
						{
							num2 = 0;
							continue;
						}
						goto IL_0077;
					case 2:
					{
						if (num8 <= 0)
						{
							num2 = 7;
							continue;
						}
						int num9;
						int num10;
						int num3 = A_0[num9][num10] >> 3;
						num10++;
						int num4 = A_0[num9][num10] >> 2;
						num10++;
						int num5 = A_0[num9][num10] >> 3;
						num10++;
						num6 = num3;
						num7 = num4 * 32 + num5;
						num2 = 1;
						continue;
					}
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0118;
						default:
							if (false)
							{
							}
							goto IL_0053;
						}
						break;
					case 4:
						goto IL_0104;
					case 5:
						return;
					case 6:
						goto IL_0104;
					case 7:
						if (true)
						{
						}
						num++;
						num2 = 4;
						continue;
					case 8:
						goto IL_0053;
					case 9:
					{
						if (num >= A_4)
						{
							goto IL_0118;
						}
						int num9 = num + A_1;
						int num10 = 0;
						num11 = 0;
						num12 = A_3 + num;
						num8 = this.\u1718.\u1714;
						num2 = 3;
						continue;
					}
					case 10:
						goto IL_0077;
					}
					break;
					IL_0053:
					num2 = 2;
					continue;
					IL_0077:
					A_2[num12][num11] = (byte)(this.\u171B[num6][num7] - 1);
					num11++;
					num8--;
					num2 = 8;
					continue;
					IL_0104:
					num2 = 9;
					continue;
					IL_0118:
					num2 = 5;
				}
			}
			return;
		}
	}

	// Token: 0x0600193C RID: 6460 RVA: 0x00141140 File Offset: 0x00140140
	private void ᜁ()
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
		this.\u1718.\u171A = this.\u1719;
		this.ᜀ(this.\u171A);
		this.\u171C = true;
	}

	// Token: 0x0600193D RID: 6461 RVA: 0x001411A0 File Offset: 0x001401A0
	private void ᜁ(spr\u257D.ᜀ[] A_0, int A_1, int A_2)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_012B:
			num = 4;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				goto IL_006F;
			}
			break;
		}
		long num2;
		long num4;
		int num5;
		long num6;
		long num8;
		spr\u257D.ᜀ ᜀ;
		for (;;)
		{
			IL_002C:
			int num9;
			switch (num)
			{
			case 0:
			{
				long num3;
				num2 += num3;
				num4 += (long)((num5 << 3) + 4) * num3;
				int num7;
				num6 += (long)((num7 << 2) + 2) * num3;
				num8 += (long)((num9 << 3) + 4) * num3;
				num = 7;
				continue;
			}
			case 1:
				goto IL_00A0;
			case 2:
				goto IL_00A0;
			case 3:
			{
				if (num9 > ᜀ.ᜅ)
				{
					num = 8;
					continue;
				}
				int num10;
				long num3 = (long)((ulong)this.\u171B[num5][num10]);
				num10++;
				num = 5;
				continue;
			}
			case 4:
				goto IL_016A;
			case 5:
			{
				long num3;
				if (num3 != 0L)
				{
					num = 0;
					continue;
				}
				goto IL_0204;
			}
			case 6:
				goto IL_00CD;
			case 7:
				goto IL_0204;
			case 8:
			{
				int num7;
				num7++;
				num = 2;
				continue;
			}
			case 9:
			{
				if (num5 > ᜀ.ᜁ)
				{
					num = 10;
					continue;
				}
				int num7 = ᜀ.ᜂ;
				num = 1;
				continue;
			}
			case 10:
				goto IL_0190;
			case 11:
				goto IL_00CD;
			case 12:
			{
				int num7;
				if (num7 > ᜀ.ᜃ)
				{
					if (true)
					{
					}
					num = 13;
					continue;
				}
				int num10 = num7 * 32 + ᜀ.ᜄ;
				num9 = ᜀ.ᜄ;
				num = 6;
				continue;
			}
			case 13:
				goto IL_00CB;
			case 14:
				goto IL_016A;
			}
			goto IL_006F;
			IL_00A0:
			num = 12;
			continue;
			IL_00CD:
			num = 3;
			continue;
			IL_016A:
			num = 9;
			continue;
			IL_0204:
			num9++;
			num = 11;
		}
		IL_00CB:
		num5++;
		goto IL_012B;
		IL_0190:
		this.\u1718.\u171A[0][A_2] = (byte)((num4 + (num2 >> 1)) / num2);
		this.\u1718.\u171A[1][A_2] = (byte)((num6 + (num2 >> 1)) / num2);
		this.\u1718.\u171A[2][A_2] = (byte)((num8 + (num2 >> 1)) / num2);
		return;
		IL_006F:
		num2 = 0L;
		num4 = 0L;
		num6 = 0L;
		num8 = 0L;
		ᜀ = A_0[A_1];
		num5 = ᜀ.ᜀ;
		num = 14;
		goto IL_002C;
	}

	// Token: 0x0600193E RID: 6462 RVA: 0x00141410 File Offset: 0x00140410
	private void ᜀ(int A_0)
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
				IL_00C9:
				num = 1;
				break;
			default:
				if (false)
				{
				}
				goto IL_004D;
			}
			int num2;
			int num3;
			spr\u257D.ᜀ[] array;
			for (;;)
			{
				IL_002C:
				switch (num)
				{
				case 0:
					goto IL_00E5;
				case 1:
					if (num2 >= num3)
					{
						num = 0;
						continue;
					}
					if (true)
					{
					}
					this.ᜁ(array, num2, num2);
					num2++;
					num = 3;
					continue;
				case 2:
					goto IL_00C7;
				case 3:
					goto IL_0108;
				}
				goto IL_004D;
			}
			IL_00C7:
			goto IL_00C9;
			IL_00E5:
			this.\u1718.\u1719 = num3;
			this.\u1718.ᜀ(1, J_MESSAGE_CODE.JTRC_QUANT_SELECTED, new object[] { num3 });
			return;
			IL_0108:
			goto IL_00C9;
			IL_004D:
			array = new spr\u257D.ᜀ[A_0];
			num3 = 1;
			array[0].ᜀ = 0;
			array[0].ᜁ = 31;
			array[0].ᜂ = 0;
			array[0].ᜃ = 63;
			array[0].ᜄ = 0;
			array[0].ᜅ = 31;
			this.ᜀ(array, 0);
			num3 = this.ᜀ(array, num3, A_0);
			num2 = 0;
			num = 2;
			goto IL_002C;
		}
		}
	}

	// Token: 0x0600193F RID: 6463 RVA: 0x00141554 File Offset: 0x00140554
	private int ᜀ(spr\u257D.ᜀ[] A_0, int A_1, int A_2)
	{
		switch (0)
		{
		default:
		{
			int num = 21;
			for (;;)
			{
				int num2;
				int num5;
				int num8;
				switch (num)
				{
				case 0:
					goto IL_021E;
				case 1:
					num2 = spr\u257D.ᜂ(A_0, A_1);
					num = 16;
					continue;
				case 2:
					goto IL_01D8;
				case 3:
					if (A_1 * 2 <= A_2)
					{
						num = 1;
						continue;
					}
					num2 = spr\u257D.ᜁ(A_0, A_1);
					num = 18;
					continue;
				case 4:
				{
					int num4;
					int num3 = num4;
					num5 = 0;
					num = 2;
					continue;
				}
				case 5:
				{
					int num4;
					int num3;
					if (num4 > num3)
					{
						num = 4;
						continue;
					}
					goto IL_01D8;
				}
				case 6:
					goto IL_01C0;
				case 7:
					if (num2 != -1)
					{
						num = 11;
						continue;
					}
					return A_1;
				case 8:
					num = 0;
					continue;
				case 9:
					goto IL_021E;
				case 10:
					goto IL_01B4;
				case 11:
				{
					A_0[A_1].ᜁ = A_0[num2].ᜁ;
					A_0[A_1].ᜃ = A_0[num2].ᜃ;
					A_0[A_1].ᜅ = A_0[num2].ᜅ;
					A_0[A_1].ᜀ = A_0[num2].ᜀ;
					A_0[A_1].ᜂ = A_0[num2].ᜂ;
					A_0[A_1].ᜄ = A_0[num2].ᜄ;
					int num4 = (A_0[num2].ᜁ - A_0[num2].ᜀ << 3) * 2;
					int num6 = (A_0[num2].ᜃ - A_0[num2].ᜂ << 2) * 3;
					int num7 = A_0[num2].ᜅ - A_0[num2].ᜄ << 3;
					int num3 = num6;
					num5 = 1;
					num = 5;
					continue;
				}
				case 12:
					goto IL_021E;
				case 13:
				{
					int num3;
					int num7;
					if (num7 > num3)
					{
						num = 17;
						continue;
					}
					goto IL_00D1;
				}
				case 14:
					return A_1;
				case 15:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01C0;
					default:
						if (false)
						{
						}
						switch (num8)
						{
						case 0:
						{
							int num9 = (A_0[num2].ᜁ + A_0[num2].ᜀ) / 2;
							A_0[num2].ᜁ = num9;
							A_0[A_1].ᜀ = num9 + 1;
							num = 19;
							continue;
						}
						case 1:
						{
							int num9 = (A_0[num2].ᜃ + A_0[num2].ᜂ) / 2;
							A_0[num2].ᜃ = num9;
							A_0[A_1].ᜂ = num9 + 1;
							num = 9;
							continue;
						}
						case 2:
						{
							int num9 = (A_0[num2].ᜅ + A_0[num2].ᜄ) / 2;
							A_0[num2].ᜅ = num9;
							A_0[A_1].ᜄ = num9 + 1;
							num = 12;
							continue;
						}
						default:
							num = 8;
							continue;
						}
						break;
					}
					break;
				case 16:
					goto IL_01FD;
				case 17:
					num5 = 2;
					num = 20;
					continue;
				case 18:
					goto IL_01FD;
				case 19:
					goto IL_021E;
				case 20:
					goto IL_00D1;
				}
				goto IL_0078;
				IL_00D1:
				num8 = num5;
				num = 15;
				continue;
				IL_01B4:
				num = 6;
				continue;
				IL_0078:
				if (true)
				{
				}
				goto IL_01B4;
				IL_01C0:
				if (A_1 >= A_2)
				{
					num = 14;
					continue;
				}
				num = 3;
				continue;
				IL_01D8:
				num = 13;
				continue;
				IL_01FD:
				num = 7;
				continue;
				IL_021E:
				this.ᜀ(A_0, num2);
				this.ᜀ(A_0, A_1);
				A_1++;
				num = 10;
			}
			return A_1;
		}
		}
	}

	// Token: 0x06001940 RID: 6464 RVA: 0x00141950 File Offset: 0x00140950
	private static int ᜂ(spr\u257D.ᜀ[] A_0, int A_1)
	{
		int num3;
		for (;;)
		{
			IL_002C:
			int num;
			long num2;
			int num4;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0065:
				num = 1;
				break;
			default:
				if (false)
				{
				}
				num2 = 0L;
				num3 = -1;
				num4 = 0;
				num = 4;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_0[num4].ᜇ > num2)
					{
						num = 5;
						continue;
					}
					goto IL_0059;
				case 1:
					goto IL_00BC;
				case 2:
					if (num4 >= A_1)
					{
						num = 8;
						continue;
					}
					num = 0;
					continue;
				case 3:
					goto IL_0089;
				case 4:
					goto IL_00BC;
				case 5:
					num = 7;
					continue;
				case 6:
					num3 = num4;
					num2 = A_0[num4].ᜇ;
					num = 3;
					continue;
				case 7:
					if (A_0[num4].ᜆ > 0)
					{
						num = 6;
						continue;
					}
					goto IL_0059;
				case 8:
					return num3;
				}
				goto IL_002C;
				IL_00BC:
				num = 2;
			}
			IL_0059:
			if (true)
			{
			}
			num4++;
			goto IL_0065;
			IL_0089:
			goto IL_0059;
		}
		return num3;
	}

	// Token: 0x06001941 RID: 6465 RVA: 0x00141A64 File Offset: 0x00140A64
	private static int ᜁ(spr\u257D.ᜀ[] A_0, int A_1)
	{
		int num2;
		for (;;)
		{
			int num;
			int num3;
			int num4;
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
				num = 0;
				num2 = -1;
				num3 = 0;
				num4 = 5;
				break;
			}
			for (;;)
			{
				switch (num4)
				{
				case 0:
					goto IL_00B3;
				case 1:
					num2 = num3;
					num = A_0[num3].ᜆ;
					num4 = 3;
					continue;
				case 2:
					if (A_0[num3].ᜆ > num)
					{
						num4 = 1;
						continue;
					}
					goto IL_0062;
				case 3:
					goto IL_0062;
				case 4:
					if (num3 >= A_1)
					{
						num4 = 6;
						continue;
					}
					num4 = 2;
					continue;
				case 5:
					goto IL_00B3;
				case 6:
					return num2;
				}
				break;
				IL_0062:
				num3++;
				num4 = 0;
				continue;
				IL_00B3:
				num4 = 4;
			}
		}
		return num2;
	}

	// Token: 0x06001942 RID: 6466 RVA: 0x00141B44 File Offset: 0x00140B44
	private void ᜀ(spr\u257D.ᜀ[] A_0, int A_1)
	{
		switch (0)
		{
		default:
		{
			spr\u257D.ᜀ ᜀ;
			long num27;
			for (;;)
			{
				int num;
				int num2;
				bool flag;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_02E4:
					num++;
					num2 = 70;
					break;
				default:
					if (false)
					{
					}
					ᜀ = A_0[A_1];
					flag = false;
					num2 = 2;
					break;
				}
				for (;;)
				{
					bool flag2;
					bool flag3;
					int num8;
					bool flag4;
					bool flag5;
					int num21;
					bool flag6;
					int num26;
					switch (num2)
					{
					case 0:
						goto IL_0596;
					case 1:
					{
						int num3;
						num3++;
						num2 = 13;
						continue;
					}
					case 2:
						if (ᜀ.ᜁ > ᜀ.ᜀ)
						{
							num2 = 113;
							continue;
						}
						goto IL_0744;
					case 3:
						if (!flag2)
						{
							num2 = 106;
							continue;
						}
						goto IL_0390;
					case 4:
						goto IL_0709;
					case 5:
						goto IL_064D;
					case 6:
					{
						int num4 = ᜀ.ᜅ;
						num2 = 135;
						continue;
					}
					case 7:
					{
						int num5;
						if (num5 > ᜀ.ᜃ)
						{
							num2 = 20;
							continue;
						}
						int num6 = ᜀ.ᜀ;
						num2 = 38;
						continue;
					}
					case 8:
						goto IL_0A6B;
					case 9:
						goto IL_0BEF;
					case 10:
					{
						int num5;
						ᜀ.ᜂ = num5;
						flag3 = true;
						num2 = 4;
						continue;
					}
					case 11:
					{
						int num7;
						if (num7 > ᜀ.ᜅ)
						{
							num2 = 33;
							continue;
						}
						num2 = 40;
						continue;
					}
					case 12:
						goto IL_0C5A;
					case 13:
						goto IL_0C1A;
					case 14:
					{
						if (num8 > ᜀ.ᜁ)
						{
							num2 = 134;
							continue;
						}
						int num9 = ᜀ.ᜂ;
						num2 = 73;
						continue;
					}
					case 15:
						goto IL_0405;
					case 16:
					{
						int num10;
						num10++;
						num2 = 64;
						continue;
					}
					case 17:
						if (!flag4)
						{
							num2 = 88;
							continue;
						}
						goto IL_0D4D;
					case 18:
						goto IL_0C1A;
					case 19:
					{
						int num11;
						if (num11 > ᜀ.ᜅ)
						{
							num2 = 61;
							continue;
						}
						num2 = 89;
						continue;
					}
					case 20:
						goto IL_0AAD;
					case 21:
					{
						int num12 = ᜀ.ᜁ;
						num2 = 84;
						continue;
					}
					case 22:
						if (ᜀ.ᜅ > ᜀ.ᜄ)
						{
							num2 = 29;
							continue;
						}
						goto IL_08E4;
					case 23:
						goto IL_08B9;
					case 24:
						goto IL_0A40;
					case 25:
					{
						int num12;
						num12--;
						num2 = 51;
						continue;
					}
					case 26:
						if (!flag3)
						{
							num2 = 46;
							continue;
						}
						goto IL_09D5;
					case 27:
						goto IL_092B;
					case 28:
						goto IL_0EBC;
					case 29:
					{
						int num13 = ᜀ.ᜄ;
						num2 = 107;
						continue;
					}
					case 30:
					{
						int num6;
						if (num6 > ᜀ.ᜁ)
						{
							num2 = 98;
							continue;
						}
						int num5;
						int num14 = num5 * 32 + ᜀ.ᜄ;
						int num15 = ᜀ.ᜄ;
						num2 = 91;
						continue;
					}
					case 31:
						goto IL_08E4;
					case 32:
					{
						int num12;
						ᜀ.ᜁ = num12;
						flag5 = true;
						num2 = 12;
						continue;
					}
					case 33:
						if (true)
						{
						}
						goto IL_0DCE;
					case 34:
						if (!flag2)
						{
							num2 = 90;
							continue;
						}
						goto IL_09F9;
					case 35:
						goto IL_0C5A;
					case 36:
					{
						int num5;
						num5++;
						num2 = 58;
						continue;
					}
					case 37:
						if (!flag)
						{
							num2 = 1;
							continue;
						}
						goto IL_0A1D;
					case 38:
						goto IL_0523;
					case 39:
						if (!flag)
						{
							num2 = 92;
							continue;
						}
						goto IL_0744;
					case 40:
					{
						int num16;
						int num17;
						if (this.\u171B[num16][num17++] != 0)
						{
							num2 = 123;
							continue;
						}
						int num7;
						num7++;
						num2 = 5;
						continue;
					}
					case 41:
						goto IL_0E23;
					case 42:
					{
						int num10;
						int num18;
						if (this.\u171B[num10][num18] != 0)
						{
							num2 = 57;
							continue;
						}
						int num19;
						num19++;
						num18 += 32;
						num2 = 41;
						continue;
					}
					case 43:
					{
						int num3;
						if (num3 > ᜀ.ᜃ)
						{
							num2 = 132;
							continue;
						}
						int num20 = num3 * 32 + ᜀ.ᜄ;
						int num11 = ᜀ.ᜄ;
						num2 = 9;
						continue;
					}
					case 44:
						goto IL_0744;
					case 45:
						goto IL_0390;
					case 46:
					{
						int num6;
						num6++;
						num2 = 128;
						continue;
					}
					case 47:
						if (this.\u171B[num8][num21] != 0)
						{
							num2 = 67;
							continue;
						}
						goto IL_0B31;
					case 48:
					{
						int num22;
						int num23;
						if (this.\u171B[num22][num23] != 0)
						{
							num2 = 140;
							continue;
						}
						int num24;
						num24++;
						num23 += 32;
						num2 = 137;
						continue;
					}
					case 49:
						goto IL_0B09;
					case 50:
						goto IL_02A9;
					case 51:
						goto IL_07C1;
					case 52:
						goto IL_04C1;
					case 53:
					{
						int num22;
						if (num22 > ᜀ.ᜁ)
						{
							num2 = 59;
							continue;
						}
						int num4;
						int num23 = ᜀ.ᜂ * 32 + num4;
						int num24 = ᜀ.ᜂ;
						num2 = 102;
						continue;
					}
					case 54:
						if (ᜀ.ᜅ > ᜀ.ᜄ)
						{
							num2 = 6;
							continue;
						}
						goto IL_092B;
					case 55:
						goto IL_082A;
					case 56:
						goto IL_05E5;
					case 57:
					{
						int num13;
						ᜀ.ᜄ = num13;
						flag6 = true;
						num2 = 124;
						continue;
					}
					case 58:
						goto IL_0430;
					case 59:
						goto IL_0D4D;
					case 60:
					{
						int num25;
						if (num25 < ᜀ.ᜂ)
						{
							num2 = 45;
							continue;
						}
						int num16 = ᜀ.ᜀ;
						num2 = 131;
						continue;
					}
					case 61:
						goto IL_082A;
					case 62:
					{
						int num9;
						if (num9 > ᜀ.ᜃ)
						{
							num2 = 66;
							continue;
						}
						num21 = num9 * 32 + ᜀ.ᜄ;
						num26 = ᜀ.ᜄ;
						num2 = 100;
						continue;
					}
					case 63:
						goto IL_064D;
					case 64:
						goto IL_0DA3;
					case 65:
						if (ᜀ.ᜁ > ᜀ.ᜀ)
						{
							num2 = 21;
							continue;
						}
						goto IL_05E5;
					case 66:
						num8++;
						num2 = 69;
						continue;
					case 67:
						num27 += 1L;
						num2 = 99;
						continue;
					case 68:
					{
						int num15;
						if (num15 > ᜀ.ᜅ)
						{
							num2 = 86;
							continue;
						}
						num2 = 96;
						continue;
					}
					case 69:
						goto IL_0F73;
					case 70:
						goto IL_0596;
					case 71:
						goto IL_0A6B;
					case 72:
					{
						int num16;
						if (num16 > ᜀ.ᜁ)
						{
							num2 = 74;
							continue;
						}
						int num25;
						int num17 = num25 * 32 + ᜀ.ᜄ;
						int num7 = ᜀ.ᜄ;
						num2 = 63;
						continue;
					}
					case 73:
						goto IL_0405;
					case 74:
						goto IL_09F9;
					case 75:
					{
						int num10;
						if (num10 > ᜀ.ᜁ)
						{
							num2 = 50;
							continue;
						}
						int num13;
						int num18 = ᜀ.ᜂ * 32 + num13;
						int num19 = ᜀ.ᜂ;
						num2 = 133;
						continue;
					}
					case 76:
						goto IL_0CF4;
					case 77:
					{
						int num12;
						int num28;
						if (this.\u171B[num12][num28++] != 0)
						{
							num2 = 32;
							continue;
						}
						goto IL_02E4;
					}
					case 78:
						if (ᜀ.ᜃ > ᜀ.ᜂ)
						{
							num2 = 104;
							continue;
						}
						goto IL_0390;
					case 79:
						goto IL_05C1;
					case 80:
					{
						int num4;
						num4--;
						num2 = 130;
						continue;
					}
					case 81:
						if (num > ᜀ.ᜅ)
						{
							num2 = 35;
							continue;
						}
						num2 = 77;
						continue;
					case 82:
						if (!flag3)
						{
							num2 = 36;
							continue;
						}
						goto IL_0AAD;
					case 83:
						if (ᜀ.ᜃ > ᜀ.ᜂ)
						{
							num2 = 117;
							continue;
						}
						goto IL_0AAD;
					case 84:
						goto IL_07C1;
					case 85:
					{
						int num19;
						if (num19 > ᜀ.ᜃ)
						{
							num2 = 122;
							continue;
						}
						num2 = 42;
						continue;
					}
					case 86:
						goto IL_0709;
					case 87:
						goto IL_0DCE;
					case 88:
					{
						int num22;
						num22++;
						num2 = 23;
						continue;
					}
					case 89:
					{
						int num20;
						int num29;
						if (this.\u171B[num29][num20++] != 0)
						{
							num2 = 105;
							continue;
						}
						int num11;
						num11++;
						num2 = 111;
						continue;
					}
					case 90:
					{
						int num16;
						num16++;
						num2 = 49;
						continue;
					}
					case 91:
						goto IL_0CF4;
					case 92:
					{
						int num29;
						num29++;
						num2 = 118;
						continue;
					}
					case 93:
					{
						int num13;
						num13++;
						num2 = 24;
						continue;
					}
					case 94:
						goto IL_0F73;
					case 95:
						goto IL_0DA3;
					case 96:
					{
						int num6;
						int num14;
						if (this.\u171B[num6][num14++] != 0)
						{
							num2 = 10;
							continue;
						}
						int num15;
						num15++;
						num2 = 76;
						continue;
					}
					case 97:
						goto IL_05C1;
					case 98:
						goto IL_09D5;
					case 99:
						goto IL_0B31;
					case 100:
						goto IL_0EBC;
					case 101:
					{
						int num30;
						num30++;
						num2 = 103;
						continue;
					}
					case 102:
						goto IL_02FB;
					case 103:
						goto IL_04C1;
					case 104:
					{
						int num25 = ᜀ.ᜃ;
						num2 = 8;
						continue;
					}
					case 105:
					{
						int num29;
						ᜀ.ᜀ = num29;
						flag = true;
						num2 = 55;
						continue;
					}
					case 106:
					{
						int num25;
						num25--;
						num2 = 71;
						continue;
					}
					case 107:
						goto IL_0A40;
					case 108:
						if (!flag6)
						{
							num2 = 93;
							continue;
						}
						goto IL_08E4;
					case 109:
						goto IL_062F;
					case 110:
					{
						int num4;
						if (num4 < ᜀ.ᜄ)
						{
							num2 = 27;
							continue;
						}
						int num22 = ᜀ.ᜀ;
						num2 = 114;
						continue;
					}
					case 111:
						goto IL_0BEF;
					case 112:
					{
						int num9;
						num9++;
						num2 = 15;
						continue;
					}
					case 113:
					{
						int num29 = ᜀ.ᜀ;
						num2 = 138;
						continue;
					}
					case 114:
						goto IL_08B9;
					case 115:
						goto IL_0430;
					case 116:
						if (num26 > ᜀ.ᜅ)
						{
							num2 = 112;
							continue;
						}
						num2 = 47;
						continue;
					case 117:
					{
						int num5 = ᜀ.ᜂ;
						num2 = 115;
						continue;
					}
					case 118:
						goto IL_0326;
					case 119:
						if (!flag5)
						{
							num2 = 101;
							continue;
						}
						goto IL_062F;
					case 120:
					{
						int num24;
						if (num24 > ᜀ.ᜃ)
						{
							num2 = 97;
							continue;
						}
						num2 = 48;
						continue;
					}
					case 121:
						if (!flag4)
						{
							num2 = 80;
							continue;
						}
						goto IL_092B;
					case 122:
						goto IL_0CD0;
					case 123:
					{
						int num25;
						ᜀ.ᜃ = num25;
						flag2 = true;
						num2 = 87;
						continue;
					}
					case 124:
						goto IL_0CD0;
					case 125:
						if (!flag5)
						{
							num2 = 25;
							continue;
						}
						goto IL_05E5;
					case 126:
						if (!flag6)
						{
							num2 = 16;
							continue;
						}
						goto IL_02A9;
					case 127:
					{
						int num12;
						if (num12 < ᜀ.ᜀ)
						{
							num2 = 56;
							continue;
						}
						int num30 = ᜀ.ᜂ;
						num2 = 52;
						continue;
					}
					case 128:
						goto IL_0523;
					case 129:
					{
						int num30;
						if (num30 > ᜀ.ᜃ)
						{
							num2 = 109;
							continue;
						}
						int num28 = num30 * 32 + ᜀ.ᜄ;
						num = ᜀ.ᜄ;
						num2 = 0;
						continue;
					}
					case 130:
						goto IL_03DA;
					case 131:
						goto IL_0B09;
					case 132:
						goto IL_0A1D;
					case 133:
						goto IL_0E23;
					case 134:
						goto IL_0F99;
					case 135:
						goto IL_03DA;
					case 136:
					{
						int num13;
						if (num13 > ᜀ.ᜅ)
						{
							num2 = 31;
							continue;
						}
						int num10 = ᜀ.ᜀ;
						num2 = 95;
						continue;
					}
					case 137:
						goto IL_02FB;
					case 138:
						goto IL_0326;
					case 139:
					{
						int num29;
						if (num29 > ᜀ.ᜁ)
						{
							num2 = 44;
							continue;
						}
						int num3 = ᜀ.ᜂ;
						num2 = 18;
						continue;
					}
					case 140:
					{
						int num4;
						ᜀ.ᜅ = num4;
						flag4 = true;
						num2 = 79;
						continue;
					}
					}
					break;
					IL_02A9:
					num2 = 108;
					continue;
					IL_02FB:
					num2 = 120;
					continue;
					IL_0326:
					num2 = 139;
					continue;
					IL_0390:
					flag6 = false;
					num2 = 22;
					continue;
					IL_03DA:
					num2 = 110;
					continue;
					IL_0405:
					num2 = 62;
					continue;
					IL_0430:
					num2 = 7;
					continue;
					IL_04C1:
					num2 = 129;
					continue;
					IL_0523:
					num2 = 30;
					continue;
					IL_0596:
					num2 = 81;
					continue;
					IL_05C1:
					num2 = 17;
					continue;
					IL_05E5:
					flag3 = false;
					num2 = 83;
					continue;
					IL_062F:
					num2 = 125;
					continue;
					IL_064D:
					num2 = 11;
					continue;
					IL_0709:
					num2 = 26;
					continue;
					IL_0744:
					flag5 = false;
					num2 = 65;
					continue;
					IL_07C1:
					num2 = 127;
					continue;
					IL_082A:
					num2 = 37;
					continue;
					IL_08B9:
					num2 = 53;
					continue;
					IL_08E4:
					flag4 = false;
					num2 = 54;
					continue;
					IL_092B:
					int num31 = (ᜀ.ᜁ - ᜀ.ᜀ << 3) * 2;
					int num32 = (ᜀ.ᜃ - ᜀ.ᜂ << 2) * 3;
					int num33 = ᜀ.ᜅ - ᜀ.ᜄ << 3;
					ᜀ.ᜆ = num31 * num31 + num32 * num32 + num33 * num33;
					num27 = 0L;
					num8 = ᜀ.ᜀ;
					num2 = 94;
					continue;
					IL_09D5:
					num2 = 82;
					continue;
					IL_09F9:
					num2 = 3;
					continue;
					IL_0A1D:
					num2 = 39;
					continue;
					IL_0A40:
					num2 = 136;
					continue;
					IL_0A6B:
					num2 = 60;
					continue;
					IL_0AAD:
					flag2 = false;
					num2 = 78;
					continue;
					IL_0B09:
					num2 = 72;
					continue;
					IL_0B31:
					num26++;
					num21++;
					num2 = 28;
					continue;
					IL_0BEF:
					num2 = 19;
					continue;
					IL_0C1A:
					num2 = 43;
					continue;
					IL_0C5A:
					num2 = 119;
					continue;
					IL_0CD0:
					num2 = 126;
					continue;
					IL_0CF4:
					num2 = 68;
					continue;
					IL_0D4D:
					num2 = 121;
					continue;
					IL_0DA3:
					num2 = 75;
					continue;
					IL_0DCE:
					num2 = 34;
					continue;
					IL_0E23:
					num2 = 85;
					continue;
					IL_0EBC:
					num2 = 116;
					continue;
					IL_0F73:
					num2 = 14;
				}
			}
			IL_0F99:
			ᜀ.ᜇ = num27;
			A_0[A_1] = ᜀ;
			return;
		}
		}
	}

	// Token: 0x06001943 RID: 6467 RVA: 0x00142B18 File Offset: 0x00141B18
	private void ᜀ()
	{
		for (;;)
		{
			IL_003C:
			this.ᜟ = new int[511];
			int num = 255;
			int num2 = 0;
			int num3 = 0;
			for (;;)
			{
				IL_0056:
				int num4 = 4;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						num2 += (((num3 & 1) != 0) ? 1 : 0);
						num3++;
						num4 = 3;
						continue;
					case 1:
						goto IL_00CB;
					case 2:
						if (num3 >= 48)
						{
							num4 = 8;
							continue;
						}
						this.ᜟ[num + num3] = num2;
						this.ᜟ[num - num3] = -num2;
						num4 = 0;
						continue;
					case 3:
						goto IL_00F3;
					case 4:
						goto IL_00CB;
					case 5:
						if (num3 > 255)
						{
							num4 = 7;
							continue;
						}
						this.ᜟ[num + num3] = num2;
						this.ᜟ[num - num3] = -num2;
						num3++;
						num4 = 12;
						continue;
					case 6:
						goto IL_00F3;
					case 7:
						return;
					case 8:
						num4 = 11;
						continue;
					case 9:
						if (true)
						{
						}
						num4 = 6;
						continue;
					case 10:
						if (num3 >= 16)
						{
							num4 = 9;
							continue;
						}
						this.ᜟ[num + num3] = num2;
						this.ᜟ[num - num3] = -num2;
						num3++;
						num2++;
						num4 = 1;
						continue;
					case 11:
						goto IL_015F;
					case 12:
						goto IL_015F;
					}
					goto IL_003C;
					IL_00CB:
					num4 = 10;
					continue;
					IL_00F3:
					num4 = 2;
					continue;
					IL_015F:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0056;
					default:
						if (false)
						{
						}
						num4 = 5;
						break;
					}
				}
			}
		}
	}

	// Token: 0x06001944 RID: 6468 RVA: 0x00142CD0 File Offset: 0x00141CD0
	private int ᜀ(int A_0, int A_1, int A_2, byte[] A_3)
	{
		switch (0)
		{
		default:
		{
			int num19;
			for (;;)
			{
				int num = A_0 + 24;
				int num2 = A_0 + num >> 1;
				int num3 = A_1 + 28;
				int num4 = A_1 + num3 >> 1;
				int num5 = A_2 + 24;
				int num6 = A_2 + num5 >> 1;
				int num7 = int.MaxValue;
				int[] array = new int[256];
				int num8 = 0;
				int num9 = 31;
				for (;;)
				{
					int num10;
					int num12;
					int num14;
					switch (num9)
					{
					case 0:
						goto IL_025C;
					case 1:
						if (num8 >= this.\u1718.\u1719)
						{
							num9 = 40;
							continue;
						}
						num10 = (int)this.\u1718.\u171A[0][num8];
						num9 = 5;
						continue;
					case 2:
					{
						int num11 = (num10 - A_0) * 2;
						num12 = num11 * num11;
						num11 = (num10 - num) * 2;
						int num13 = num11 * num11;
						num9 = 33;
						continue;
					}
					case 3:
						if (array[num14] <= num7)
						{
							num9 = 23;
							continue;
						}
						goto IL_05C6;
					case 4:
						goto IL_04F0;
					case 5:
						if (num10 < A_0)
						{
							num9 = 2;
							continue;
						}
						num9 = 25;
						continue;
					case 6:
						if (num10 > num5)
						{
							num9 = 12;
							continue;
						}
						num9 = 38;
						continue;
					case 7:
						if (num14 >= this.\u1718.\u1719)
						{
							num9 = 16;
							continue;
						}
						num9 = 3;
						continue;
					case 8:
					{
						int num15 = (num10 - num3) * 3;
						int num13;
						num13 += num15 * num15;
						num9 = 19;
						continue;
					}
					case 9:
						goto IL_05C6;
					case 10:
					{
						int num13;
						if (num13 < num7)
						{
							num9 = 39;
							continue;
						}
						goto IL_04A7;
					}
					case 11:
						if (num10 < A_2)
						{
							num9 = 18;
							continue;
						}
						num9 = 6;
						continue;
					case 12:
					{
						int num16 = num10 - num5;
						num12 += num16 * num16;
						num16 = num10 - A_2;
						int num13;
						num13 += num16 * num16;
						num9 = 30;
						continue;
					}
					case 13:
					{
						int num17 = (num10 - num3) * 3;
						num12 += num17 * num17;
						num17 = (num10 - A_1) * 3;
						int num13;
						num13 += num17 * num17;
						num9 = 37;
						continue;
					}
					case 14:
					{
						if (num10 <= num4)
						{
							num9 = 8;
							continue;
						}
						int num18 = (num10 - A_1) * 3;
						int num13;
						num13 += num18 * num18;
						num9 = 20;
						continue;
					}
					case 15:
						if (num10 > num3)
						{
							num9 = 13;
							continue;
						}
						num9 = 14;
						continue;
					case 16:
						return num19;
					case 17:
					{
						int num20 = num10 - num5;
						int num13;
						num13 += num20 * num20;
						num9 = 41;
						continue;
					}
					case 18:
					{
						int num21 = num10 - A_2;
						num12 += num21 * num21;
						num21 = num10 - num5;
						int num13;
						num13 += num21 * num21;
						num9 = 36;
						continue;
					}
					case 19:
						goto IL_04F0;
					case 20:
						goto IL_04F0;
					case 21:
					{
						if (num10 <= num2)
						{
							num9 = 32;
							continue;
						}
						int num22 = (num10 - A_0) * 2;
						int num13 = num22 * num22;
						num9 = 42;
						continue;
					}
					case 22:
						goto IL_0190;
					case 23:
						A_3[num19++] = (byte)num14;
						num9 = 9;
						continue;
					case 24:
						goto IL_04A7;
					case 25:
						if (num10 > num)
						{
							num9 = 34;
							continue;
						}
						num12 = 0;
						num9 = 21;
						continue;
					case 26:
						if (num10 < A_1)
						{
							num9 = 43;
							continue;
						}
						num9 = 15;
						continue;
					case 27:
						goto IL_0115;
					case 28:
						goto IL_02BC;
					case 29:
						goto IL_02BC;
					case 30:
						goto IL_0115;
					case 31:
						goto IL_0190;
					case 32:
					{
						int num23 = (num10 - num) * 2;
						int num13 = num23 * num23;
						num9 = 35;
						continue;
					}
					case 33:
						goto IL_025C;
					case 34:
					{
						int num24 = (num10 - num) * 2;
						num12 = num24 * num24;
						num24 = (num10 - A_0) * 2;
						int num13 = num24 * num24;
						num9 = 0;
						continue;
					}
					case 35:
						goto IL_025C;
					case 36:
						goto IL_0115;
					case 37:
						goto IL_04F0;
					case 38:
					{
						if (num10 <= num6)
						{
							num9 = 17;
							continue;
						}
						int num25 = num10 - A_2;
						int num13;
						num13 += num25 * num25;
						num9 = 27;
						continue;
					}
					case 39:
					{
						int num13;
						num7 = num13;
						num9 = 24;
						continue;
					}
					case 40:
						num19 = 0;
						num14 = 0;
						num9 = 29;
						continue;
					case 41:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0190;
						default:
							if (false)
							{
							}
							goto IL_0115;
						}
						break;
					case 42:
						goto IL_025C;
					case 43:
					{
						int num26 = (num10 - A_1) * 3;
						num12 += num26 * num26;
						num26 = (num10 - num3) * 3;
						int num13;
						num13 += num26 * num26;
						num9 = 4;
						continue;
					}
					}
					break;
					IL_0115:
					if (true)
					{
					}
					array[num8] = num12;
					num9 = 10;
					continue;
					IL_0190:
					num9 = 1;
					continue;
					IL_025C:
					num10 = (int)this.\u1718.\u171A[1][num8];
					num9 = 26;
					continue;
					IL_02BC:
					num9 = 7;
					continue;
					IL_04A7:
					num8++;
					num9 = 22;
					continue;
					IL_04F0:
					num10 = (int)this.\u1718.\u171A[2][num8];
					num9 = 11;
					continue;
					IL_05C6:
					num14++;
					num9 = 28;
				}
			}
			return num19;
		}
		}
	}

	// Token: 0x06001945 RID: 6469 RVA: 0x001432BC File Offset: 0x001422BC
	private void ᜀ(int A_0, int A_1, int A_2, int A_3, byte[] A_4, byte[] A_5)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int[] array = new int[128];
				int num = 0;
				int num2 = 127;
				int num3 = 19;
				for (;;)
				{
					int num10;
					int num11;
					int num13;
					int num15;
					switch (num3)
					{
					case 0:
						goto IL_0333;
					case 1:
						goto IL_01CB;
					case 2:
					{
						int num4;
						if (num4 < 0)
						{
							num3 = 12;
							continue;
						}
						if (true)
						{
						}
						int num6;
						int num5 = num6;
						int num8;
						int num7 = num8;
						int num9 = 7;
						num3 = 7;
						continue;
					}
					case 3:
						return;
					case 4:
					{
						array[num] = num10;
						int num12;
						A_5[num11] = (byte)num12;
						num3 = 15;
						continue;
					}
					case 5:
						goto IL_027A;
					case 6:
						if (num13 < 0)
						{
							num3 = 14;
							continue;
						}
						num3 = 18;
						continue;
					case 7:
						goto IL_0091;
					case 8:
					{
						int num14 = 0;
						num3 = 22;
						continue;
					}
					case 9:
						goto IL_0091;
					case 10:
					{
						int num9;
						if (num9 < 0)
						{
							num3 = 11;
							continue;
						}
						int num5;
						num10 = num5;
						int num16;
						num15 = num16;
						num13 = 3;
						num3 = 17;
						continue;
					}
					case 11:
					{
						int num6;
						int num17;
						num6 += num17;
						num17 += 512;
						int num4;
						num4--;
						num3 = 16;
						continue;
					}
					case 12:
					{
						int num14;
						num14++;
						num3 = 5;
						continue;
					}
					case 13:
						if (num2 < 0)
						{
							num3 = 8;
							continue;
						}
						array[num] = int.MaxValue;
						num++;
						num2--;
						num3 = 1;
						continue;
					case 14:
					{
						int num5;
						int num7;
						num5 += num7;
						num7 += 288;
						int num9;
						num9--;
						num3 = 9;
						continue;
					}
					case 15:
						goto IL_00B6;
					case 16:
						goto IL_01A6;
					case 17:
						goto IL_0333;
					case 18:
						if (num10 < array[num])
						{
							num3 = 4;
							continue;
						}
						goto IL_00B6;
					case 19:
						goto IL_01CB;
					case 20:
					{
						int num14;
						if (num14 >= A_3)
						{
							num3 = 3;
							continue;
						}
						int num12 = (int)A_4[num14];
						int num18 = (A_0 - (int)this.\u1718.\u171A[0][num12]) * 2;
						int num6 = num18 * num18;
						int num8 = (A_1 - (int)this.\u1718.\u171A[1][num12]) * 3;
						num6 += num8 * num8;
						int num16 = A_2 - (int)this.\u1718.\u171A[2][num12];
						num6 += num16 * num16;
						num18 = num18 * 32 + 256;
						num8 = num8 * 24 + 144;
						num16 = num16 * 16 + 64;
						num = 0;
						num11 = 0;
						int num17 = num18;
						int num4 = 3;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_027A;
						default:
							if (false)
							{
							}
							num3 = 21;
							continue;
						}
						break;
					}
					case 21:
						goto IL_01A6;
					case 22:
						goto IL_0214;
					}
					break;
					IL_0091:
					num3 = 10;
					continue;
					IL_00B6:
					num10 += num15;
					num15 += 128;
					num++;
					num11++;
					num13--;
					num3 = 0;
					continue;
					IL_01A6:
					num3 = 2;
					continue;
					IL_01CB:
					num3 = 13;
					continue;
					IL_0214:
					num3 = 20;
					continue;
					IL_027A:
					goto IL_0214;
					IL_0333:
					num3 = 6;
				}
			}
			return;
		}
	}

	// Token: 0x06001946 RID: 6470 RVA: 0x00143620 File Offset: 0x00142620
	private void ᜀ(int A_0, int A_1, int A_2)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				A_0 >>= 2;
				A_1 >>= 3;
				A_2 >>= 2;
				int num = (A_0 << 5) + 4;
				int num2 = (A_1 << 5) + 2;
				int num3 = (A_2 << 5) + 4;
				byte[] array = new byte[256];
				int num4 = this.ᜀ(num, num2, num3, array);
				byte[] array2 = new byte[128];
				this.ᜀ(num, num2, num3, num4, array, array2);
				A_0 <<= 2;
				A_1 <<= 3;
				A_2 <<= 2;
				int num5 = 0;
				int num6 = 0;
				int num7 = 0;
				for (;;)
				{
					int num10;
					switch (num7)
					{
					case 0:
						goto IL_013F;
					case 1:
						goto IL_00BF;
					case 2:
					{
						if (num6 >= 4)
						{
							num7 = 6;
							continue;
						}
						int num8 = 0;
						num7 = 1;
						continue;
					}
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0195;
						default:
							if (false)
							{
							}
							goto IL_0189;
						}
						break;
					case 4:
					{
						int num8;
						if (num8 >= 8)
						{
							num7 = 10;
							continue;
						}
						int num9 = (A_1 + num8) * 32 + A_2;
						num10 = 0;
						num7 = 3;
						continue;
					}
					case 5:
						if (true)
						{
						}
						goto IL_00BF;
					case 6:
						return;
					case 7:
						goto IL_0189;
					case 8:
						goto IL_013F;
					case 9:
						goto IL_0195;
					case 10:
						num6++;
						num7 = 8;
						continue;
					case 11:
					{
						int num8;
						num8++;
						num7 = 5;
						continue;
					}
					}
					break;
					IL_00BF:
					num7 = 4;
					continue;
					IL_013F:
					num7 = 2;
					continue;
					IL_0189:
					num7 = 9;
					continue;
					IL_0195:
					if (num10 >= 4)
					{
						num7 = 11;
					}
					else
					{
						int num9;
						this.\u171B[A_0 + num6][num9] = (ushort)(array2[num5] + 1);
						num9++;
						num5++;
						num10++;
						num7 = 7;
					}
				}
			}
			return;
		}
	}

	// Token: 0x0400183E RID: 6206
	private const int ᜀ = 256;

	// Token: 0x0400183F RID: 6207
	private const int ᜁ = 5;

	// Token: 0x04001840 RID: 6208
	private const int ᜂ = 6;

	// Token: 0x04001841 RID: 6209
	private const int ᜃ = 5;

	// Token: 0x04001842 RID: 6210
	private const int ᜄ = 32;

	// Token: 0x04001843 RID: 6211
	private const int ᜅ = 64;

	// Token: 0x04001844 RID: 6212
	private const int ᜆ = 32;

	// Token: 0x04001845 RID: 6213
	private const int ᜇ = 3;

	// Token: 0x04001846 RID: 6214
	private const int ᜈ = 2;

	// Token: 0x04001847 RID: 6215
	private const int ᜉ = 3;

	// Token: 0x04001848 RID: 6216
	private const int ᜊ = 2;

	// Token: 0x04001849 RID: 6217
	private const int ᜋ = 3;

	// Token: 0x0400184A RID: 6218
	private const int ᜌ = 1;

	// Token: 0x0400184B RID: 6219
	private const int ᜍ = 2;

	// Token: 0x0400184C RID: 6220
	private const int ᜎ = 3;

	// Token: 0x0400184D RID: 6221
	private const int ᜏ = 2;

	// Token: 0x0400184E RID: 6222
	private const int ᜐ = 4;

	// Token: 0x0400184F RID: 6223
	private const int ᜑ = 8;

	// Token: 0x04001850 RID: 6224
	private const int \u1712 = 4;

	// Token: 0x04001851 RID: 6225
	private const int \u1713 = 5;

	// Token: 0x04001852 RID: 6226
	private const int \u1714 = 5;

	// Token: 0x04001853 RID: 6227
	private const int \u1715 = 5;

	// Token: 0x04001854 RID: 6228
	private spr\u257D.QuantizerType \u1716;

	// Token: 0x04001855 RID: 6229
	private bool \u1717;

	// Token: 0x04001856 RID: 6230
	private spr\u1A55 \u1718;

	// Token: 0x04001857 RID: 6231
	private byte[][] \u1719;

	// Token: 0x04001858 RID: 6232
	private int \u171A;

	// Token: 0x04001859 RID: 6233
	private ushort[][] \u171B;

	// Token: 0x0400185A RID: 6234
	private bool \u171C;

	// Token: 0x0400185B RID: 6235
	private short[] \u171D;

	// Token: 0x0400185C RID: 6236
	private bool \u171E;

	// Token: 0x0400185D RID: 6237
	private int[] ᜟ;

	// Token: 0x020003EB RID: 1003
	private struct ᜀ
	{
		// Token: 0x0400185E RID: 6238
		public int ᜀ;

		// Token: 0x0400185F RID: 6239
		public int ᜁ;

		// Token: 0x04001860 RID: 6240
		public int ᜂ;

		// Token: 0x04001861 RID: 6241
		public int ᜃ;

		// Token: 0x04001862 RID: 6242
		public int ᜄ;

		// Token: 0x04001863 RID: 6243
		public int ᜅ;

		// Token: 0x04001864 RID: 6244
		public int ᜆ;

		// Token: 0x04001865 RID: 6245
		public long ᜇ;
	}

	// Token: 0x020003EC RID: 1004
	private enum QuantizerType
	{
		// Token: 0x04001867 RID: 6247
		prescan_quantizer,
		// Token: 0x04001868 RID: 6248
		pass2_fs_dither_quantizer,
		// Token: 0x04001869 RID: 6249
		pass2_no_dither_quantizer
	}
}
