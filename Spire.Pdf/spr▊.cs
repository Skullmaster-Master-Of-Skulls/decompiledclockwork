using System;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic.Internal;

// Token: 0x020005A6 RID: 1446
internal class spr\u258A : sprᴟ
{
	// Token: 0x060029E3 RID: 10723 RVA: 0x0020D4F4 File Offset: 0x0020C4F4
	public spr\u258A(spr\u207A A_0, bool A_1)
	{
		this.ᜁ = A_0;
		if (A_1)
		{
			for (int i = 0; i < A_0.ᜐ; i++)
			{
				this.ᜇ[i] = spr\u1DA9.ᜂ(spr\u1BA7.ᜀ(A_0.ᜉ()[i].ᜀ(), A_0.ᜉ()[i].ᜇ()), spr\u1BA7.ᜀ(A_0.ᜉ()[i].ᜈ, A_0.ᜉ()[i].ᜅ()));
				this.ᜇ[i].ᜀ(A_0);
			}
			return;
		}
		spr\u1939[] array = new spr\u1939[10];
		for (int j = 0; j < 10; j++)
		{
			array[j] = new spr\u1939();
		}
		for (int k = 0; k < 10; k++)
		{
			this.ᜆ[k] = new spr\u1939[10 - k];
			for (int l = k; l < 10; l++)
			{
				this.ᜆ[k][l - k] = array[l];
			}
		}
		this.ᜇ[0] = null;
	}

	// Token: 0x060029E4 RID: 10724 RVA: 0x0020D630 File Offset: 0x0020C630
	public virtual void ᜀ(J_BUF_MODE A_0)
	{
		for (;;)
		{
			this.ᜂ = 0;
			this.ᜀ();
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜇ[0] == null)
					{
						num = 12;
						continue;
					}
					goto IL_0187;
				case 1:
					num = 6;
					continue;
				case 2:
					this.ᜁ.ᜀ(J_MESSAGE_CODE.JERR_BAD_BUFFER_MODE);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0123;
					default:
						if (false)
						{
						}
						num = 5;
						continue;
					}
					break;
				case 3:
					switch (A_0)
					{
					case J_BUF_MODE.JBUF_PASS_THRU:
						num = 8;
						continue;
					case J_BUF_MODE.JBUF_SAVE_SOURCE:
						goto IL_00E1;
					case J_BUF_MODE.JBUF_CRANK_DEST:
						num = 0;
						continue;
					case J_BUF_MODE.JBUF_SAVE_AND_PASS:
						goto IL_0123;
					default:
						num = 1;
						continue;
					}
					break;
				case 4:
					this.ᜁ.ᜀ(J_MESSAGE_CODE.JERR_BAD_BUFFER_MODE);
					num = 11;
					continue;
				case 5:
					goto IL_0185;
				case 6:
					goto IL_00E1;
				case 7:
					goto IL_0121;
				case 8:
					if (this.ᜇ[0] != null)
					{
						num = 2;
						continue;
					}
					goto IL_0187;
				case 9:
					goto IL_00F8;
				case 10:
					if (this.ᜇ[0] == null)
					{
						num = 4;
						continue;
					}
					goto IL_0187;
				case 11:
					goto IL_00B7;
				case 12:
					if (true)
					{
					}
					this.ᜁ.ᜀ(J_MESSAGE_CODE.JERR_BAD_BUFFER_MODE);
					num = 7;
					continue;
				}
				break;
				IL_00E1:
				this.ᜁ.ᜀ(J_MESSAGE_CODE.JERR_BAD_BUFFER_MODE);
				num = 9;
				continue;
				IL_0123:
				num = 10;
			}
		}
		IL_00B7:
		IL_00F8:
		IL_0121:
		IL_0185:
		IL_0187:
		this.ᜀ = A_0;
	}

	// Token: 0x060029E5 RID: 10725 RVA: 0x0020D7CC File Offset: 0x0020C7CC
	public virtual bool ᜂ(byte[][][] A_0)
	{
		for (;;)
		{
			J_BUF_MODE j_BUF_MODE = this.ᜀ;
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					switch (j_BUF_MODE)
					{
					case J_BUF_MODE.JBUF_PASS_THRU:
						goto IL_005D;
					case J_BUF_MODE.JBUF_SAVE_SOURCE:
						goto IL_0076;
					case J_BUF_MODE.JBUF_CRANK_DEST:
						goto IL_006F;
					case J_BUF_MODE.JBUF_SAVE_AND_PASS:
						goto IL_0055;
					default:
						num = 2;
						continue;
					}
					break;
				case 1:
					goto IL_006D;
				case 2:
					num = 1;
					continue;
				}
				break;
			}
		}
		IL_0055:
		return this.ᜀ(A_0);
		IL_005D:
		return this.ᜁ(A_0);
		IL_006D:
		goto IL_0076;
		IL_006F:
		return this.ᜁ();
		IL_0076:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0055;
		default:
			if (false)
			{
			}
			return false;
		}
	}

	// Token: 0x060029E6 RID: 10726 RVA: 0x0020D86C File Offset: 0x0020C86C
	private bool ᜁ(byte[][][] A_0)
	{
		switch (0)
		{
		default:
		{
			int num3;
			int num8;
			for (;;)
			{
				int num = this.ᜁ.ᜭ - 1;
				int num2 = this.ᜁ.ᜪ - 1;
				num3 = this.ᜄ;
				spr\u2387 spr_u;
				int num5;
				int num6;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					IL_05D6:
					int num4;
					if (num4 >= spr_u.ᜍ)
					{
						num5 = 44;
					}
					else
					{
						Array.Clear(this.ᜆ[num6][num4].ᜀ, 0, this.ᜆ[num6][num4].ᜀ.Length);
						num4++;
						num5 = 3;
					}
					break;
				}
				default:
					if (false)
					{
					}
					num5 = 5;
					break;
				}
				for (;;)
				{
					int num7;
					int num9;
					int num11;
					switch (num5)
					{
					case 0:
						goto IL_022C;
					case 1:
						goto IL_05CA;
					case 2:
						goto IL_02A3;
					case 3:
						goto IL_05CA;
					case 4:
						goto IL_059F;
					case 5:
						goto IL_02A3;
					case 6:
						num5 = 16;
						continue;
					case 7:
						goto IL_03B7;
					case 8:
						num7 = spr_u.ᜑ;
						goto IL_02F9;
					case 9:
						if (num8 >= num)
						{
							num5 = 41;
							continue;
						}
						num5 = 17;
						continue;
					case 10:
						if (num9 < spr_u.ᜍ)
						{
							num5 = 13;
							continue;
						}
						goto IL_011E;
					case 11:
						goto IL_011E;
					case 12:
						goto IL_02C7;
					case 13:
					{
						int num10 = 0;
						num5 = 30;
						continue;
					}
					case 14:
						if (num11 >= spr_u.ᜎ)
						{
							num5 = 24;
							continue;
						}
						num5 = 25;
						continue;
					case 15:
						num5 = 38;
						continue;
					case 16:
					{
						if (num3 + num11 < spr_u.\u1712)
						{
							num5 = 22;
							continue;
						}
						int num4 = 0;
						num5 = 1;
						continue;
					}
					case 17:
						num7 = spr_u.ᜍ;
						goto IL_02F9;
					case 18:
						goto IL_0494;
					case 19:
						goto IL_022C;
					case 20:
						goto IL_01E4;
					case 21:
					{
						int num12;
						if (num12 >= this.ᜁ.ᜫ)
						{
							num5 = 15;
							continue;
						}
						spr_u = this.ᜁ.ᜉ()[this.ᜁ.ᜬ[num12]];
						num5 = 9;
						continue;
					}
					case 22:
						goto IL_043A;
					case 23:
					{
						if (num8 > num)
						{
							num5 = 43;
							continue;
						}
						num6 = 0;
						int num12 = 0;
						num5 = 18;
						continue;
					}
					case 24:
					{
						int num12;
						num12++;
						num5 = 27;
						continue;
					}
					case 25:
						if (this.ᜂ >= num2)
						{
							num5 = 6;
							continue;
						}
						goto IL_043A;
					case 26:
						goto IL_0201;
					case 27:
						goto IL_0494;
					case 28:
						goto IL_03B7;
					case 29:
						goto IL_04C3;
					case 30:
						goto IL_04C3;
					case 31:
						goto IL_011E;
					case 32:
					{
						int num10;
						if (num10 >= spr_u.ᜍ - num9)
						{
							num5 = 33;
							continue;
						}
						Array.Clear(this.ᜆ[num6 + num9][num10].ᜀ, 0, this.ᜆ[num6 + num9][num10].ᜀ.Length);
						num10++;
						num5 = 29;
						continue;
					}
					case 33:
					{
						int num13 = num9;
						num5 = 7;
						continue;
					}
					case 34:
						if (num3 >= this.ᜅ)
						{
							num5 = 12;
							continue;
						}
						num8 = this.ᜃ;
						num5 = 0;
						continue;
					case 35:
						goto IL_059F;
					case 36:
						goto IL_05D6;
					case 37:
						goto IL_0201;
					case 38:
						if (!this.ᜁ.\u173D.ᜀ(this.ᜆ))
						{
							num5 = 20;
							continue;
						}
						num8++;
						num5 = 19;
						continue;
					case 39:
						num5 = 31;
						continue;
					case 40:
					{
						int num13;
						if (num13 >= spr_u.ᜍ)
						{
							num5 = 39;
							continue;
						}
						this.ᜆ[num6 + num13][0].ᜀ(0, this.ᜆ[num6 + num13 - 1][0].ᜀ(0));
						num13++;
						num5 = 28;
						continue;
					}
					case 41:
						if (true)
						{
						}
						num5 = 8;
						continue;
					case 42:
					{
						int num14;
						if (num14 >= spr_u.ᜍ)
						{
							num5 = 11;
							continue;
						}
						this.ᜆ[num6 + num14][0].ᜀ(0, this.ᜆ[num6 - 1][0].ᜀ(0));
						num14++;
						num5 = 26;
						continue;
					}
					case 43:
						this.ᜃ = 0;
						num3++;
						num5 = 2;
						continue;
					case 44:
					{
						int num14 = 0;
						num5 = 37;
						continue;
					}
					}
					break;
					IL_011E:
					num6 += spr_u.ᜍ;
					int num15;
					num15 += 8;
					num11++;
					num5 = 35;
					continue;
					IL_0201:
					num5 = 42;
					continue;
					IL_022C:
					num5 = 23;
					continue;
					IL_02A3:
					num5 = 34;
					continue;
					IL_02F9:
					num9 = num7;
					int num16 = num8 * spr_u.ᜐ;
					num15 = num3 * 8;
					num11 = 0;
					num5 = 4;
					continue;
					IL_03B7:
					num5 = 40;
					continue;
					IL_043A:
					this.ᜁ.\u173C.ᜂ(spr_u.ᜃ(), A_0[spr_u.ᜂ()], this.ᜆ[num6], num15, num16, num9);
					num5 = 10;
					continue;
					IL_0494:
					num5 = 21;
					continue;
					IL_04C3:
					num5 = 32;
					continue;
					IL_059F:
					num5 = 14;
					continue;
					IL_05CA:
					num5 = 36;
				}
			}
			IL_01E4:
			this.ᜄ = num3;
			this.ᜃ = num8;
			return false;
			IL_02C7:
			this.ᜂ++;
			this.ᜀ();
			return true;
		}
		}
	}

	// Token: 0x060029E7 RID: 10727 RVA: 0x0020DEA0 File Offset: 0x0020CEA0
	private bool ᜀ(byte[][][] A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = this.ᜁ.ᜪ - 1;
				int num2 = 0;
				int num3 = 12;
				for (;;)
				{
					int num5;
					spr\u1939[][] array;
					int num9;
					int num10;
					int num13;
					spr\u2387 spr_u;
					switch (num3)
					{
					case 0:
					{
						int num4;
						if (num4 >= num5)
						{
							num3 = 28;
							continue;
						}
						int num6;
						int num7;
						short num8;
						array[num6][num7 + num4].ᜀ(0, num8);
						num4++;
						num3 = 7;
						continue;
					}
					case 1:
						goto IL_0539;
					case 2:
						goto IL_01D5;
					case 3:
					{
						Array.Clear(array[num9][num10].ᜀ, 0, array[num9][num10].ᜀ.Length);
						short num11 = array[num9][num10 - 1].ᜀ(0);
						int num12 = 0;
						num3 = 15;
						continue;
					}
					case 4:
						goto IL_02C8;
					case 5:
						goto IL_024A;
					case 6:
					{
						num10 += num13;
						int num14 = num10 / num5;
						int num15;
						int num6 = num15;
						num3 = 10;
						continue;
					}
					case 7:
						goto IL_0539;
					case 8:
						goto IL_0421;
					case 9:
						goto IL_0245;
					case 10:
						goto IL_0188;
					case 11:
					{
						int num7 = 0;
						int num16 = 0;
						int num17 = 0;
						num3 = 20;
						continue;
					}
					case 12:
						goto IL_021C;
					case 13:
					{
						if (this.ᜂ < num)
						{
							num3 = 29;
							continue;
						}
						int num15 = spr_u.ᜈ % spr_u.ᜅ();
						num3 = 16;
						continue;
					}
					case 14:
					{
						int num15;
						if (num9 >= num15)
						{
							num3 = 31;
							continue;
						}
						this.ᜁ.\u173C.ᜂ(spr_u.ᜃ(), A_0[num2], array[num9], num9 * 8, 0, num10);
						num3 = 37;
						continue;
					}
					case 15:
						goto IL_024A;
					case 16:
					{
						int num15;
						if (num15 == 0)
						{
							num3 = 34;
							continue;
						}
						goto IL_02C8;
					}
					case 17:
					{
						int num6;
						if (num6 >= spr_u.ᜅ())
						{
							num3 = 24;
							continue;
						}
						int num18 = 0;
						num3 = 8;
						continue;
					}
					case 18:
						goto IL_03F1;
					case 19:
						goto IL_03DD;
					case 20:
						goto IL_0135;
					case 21:
						goto IL_0188;
					case 22:
						goto IL_02C8;
					case 23:
						if (num2 >= this.ᜁ.ᜐ)
						{
							num3 = 9;
							continue;
						}
						goto IL_0270;
					case 24:
						goto IL_04A3;
					case 25:
					{
						int num6;
						num6++;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0270;
						default:
							if (false)
							{
							}
							num3 = 21;
							continue;
						}
						break;
					}
					case 26:
						num13 = num5 - num13;
						num3 = 2;
						continue;
					case 27:
						goto IL_03F1;
					case 28:
					{
						int num7;
						num7 += num5;
						int num16;
						num16 += num5;
						int num17;
						num17++;
						num3 = 38;
						continue;
					}
					case 29:
					{
						int num15 = spr_u.ᜅ();
						num3 = 4;
						continue;
					}
					case 30:
						if (this.ᜂ == num)
						{
							num3 = 6;
							continue;
						}
						goto IL_04A3;
					case 31:
						num3 = 30;
						continue;
					case 32:
						if (num13 > 0)
						{
							num3 = 26;
							continue;
						}
						goto IL_01D5;
					case 33:
						goto IL_0421;
					case 34:
					{
						int num15 = spr_u.ᜅ();
						num3 = 22;
						continue;
					}
					case 35:
					{
						int num18;
						if (num18 >= num10)
						{
							num3 = 11;
							continue;
						}
						int num6;
						Array.Clear(array[num6][num18].ᜀ, 0, array[num6][num18].ᜀ.Length);
						num18++;
						num3 = 33;
						continue;
					}
					case 36:
						goto IL_021C;
					case 37:
						if (num13 > 0)
						{
							num3 = 3;
							continue;
						}
						goto IL_03DD;
					case 38:
						goto IL_0135;
					case 39:
					{
						int num12;
						if (num12 >= num13)
						{
							num3 = 19;
							continue;
						}
						short num11;
						array[num9][num10 + num12].ᜀ(0, num11);
						num12++;
						num3 = 5;
						continue;
					}
					case 40:
					{
						int num14;
						int num17;
						if (num17 >= num14)
						{
							num3 = 25;
							continue;
						}
						int num6;
						int num16;
						short num8 = array[num6 - 1][num16 + num5 - 1].ᜀ(0);
						int num4 = 0;
						num3 = 1;
						continue;
					}
					}
					break;
					IL_0135:
					num3 = 40;
					continue;
					IL_0188:
					num3 = 17;
					continue;
					IL_01D5:
					num9 = 0;
					num3 = 18;
					continue;
					IL_021C:
					num3 = 23;
					continue;
					IL_024A:
					num3 = 39;
					continue;
					IL_0270:
					spr_u = this.ᜁ.ᜉ()[num2];
					array = this.ᜇ[num2].ᜀ(this.ᜂ * spr_u.ᜅ(), spr_u.ᜅ());
					num3 = 13;
					continue;
					IL_02C8:
					num10 = spr_u.ᜀ();
					num5 = spr_u.ᜇ();
					num13 = num10 % num5;
					num3 = 32;
					continue;
					IL_03DD:
					num9++;
					num3 = 27;
					continue;
					IL_03F1:
					num3 = 14;
					continue;
					IL_0421:
					num3 = 35;
					continue;
					IL_04A3:
					if (true)
					{
					}
					num2++;
					num3 = 36;
					continue;
					IL_0539:
					num3 = 0;
				}
			}
			IL_0245:
			return this.ᜁ();
		}
	}

	// Token: 0x060029E8 RID: 10728 RVA: 0x0020E414 File Offset: 0x0020D414
	private bool ᜁ()
	{
		switch (0)
		{
		default:
		{
			int num3;
			int num10;
			for (;;)
			{
				spr\u1939[][][] array = new spr\u1939[4][][];
				int num = 0;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_03FB;
					case 1:
						goto IL_0221;
					case 2:
						goto IL_00AC;
					case 3:
						goto IL_0363;
					case 4:
						if (!this.ᜁ.\u173D.ᜀ(this.ᜆ))
						{
							num2 = 29;
							continue;
						}
						num3++;
						num2 = 5;
						continue;
					case 5:
						goto IL_01CE;
					case 6:
					{
						int num4;
						int num5;
						if (num4 >= num5)
						{
							num2 = 17;
							continue;
						}
						int num6;
						int num7;
						int num8;
						int num9;
						this.ᜆ[num6][num4 - num7] = array[num8][num9 + num10][num4];
						num4++;
						num2 = 3;
						continue;
					}
					case 7:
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
							int num9;
							spr\u2387 spr_u;
							if (num9 >= spr_u.ᜎ)
							{
								num2 = 11;
								continue;
							}
							int num11 = 0;
							break;
						}
						}
						num2 = 13;
						continue;
					case 8:
						if (num10 >= this.ᜅ)
						{
							num2 = 1;
							continue;
						}
						num3 = this.ᜃ;
						num2 = 14;
						continue;
					case 9:
						this.ᜃ = 0;
						num10++;
						num2 = 27;
						continue;
					case 10:
					{
						if (num3 >= this.ᜁ.ᜭ)
						{
							num2 = 9;
							continue;
						}
						int num6 = 0;
						int num8 = 0;
						num2 = 15;
						continue;
					}
					case 11:
					{
						int num8;
						num8++;
						num2 = 2;
						continue;
					}
					case 12:
						if (true)
						{
						}
						goto IL_0363;
					case 13:
						goto IL_0389;
					case 14:
						goto IL_01CE;
					case 15:
						goto IL_00AC;
					case 16:
						num10 = this.ᜄ;
						num2 = 19;
						continue;
					case 17:
					{
						int num6;
						num6++;
						int num11;
						num11++;
						num2 = 18;
						continue;
					}
					case 18:
						goto IL_0389;
					case 19:
						goto IL_01FD;
					case 20:
					{
						spr\u2387 spr_u;
						int num11;
						if (num11 >= spr_u.ᜍ)
						{
							num2 = 26;
							continue;
						}
						int num8;
						int num9;
						int num5 = array[num8][num9 + num10].Length;
						int num12;
						int num7 = num12 + num11;
						int num6;
						this.ᜆ[num6] = new spr\u1939[num5 - num7];
						int num4 = num7;
						num2 = 12;
						continue;
					}
					case 21:
						num2 = 4;
						continue;
					case 22:
					{
						int num8;
						if (num8 >= this.ᜁ.ᜫ)
						{
							num2 = 21;
							continue;
						}
						spr\u2387 spr_u = this.ᜁ.ᜉ()[this.ᜁ.ᜬ[num8]];
						int num12 = num3 * spr_u.ᜍ;
						int num9 = 0;
						num2 = 23;
						continue;
					}
					case 23:
						goto IL_03B4;
					case 24:
					{
						if (num >= this.ᜁ.ᜫ)
						{
							num2 = 16;
							continue;
						}
						spr\u2387 spr_u2 = this.ᜁ.ᜉ()[this.ᜁ.ᜬ[num]];
						array[num] = this.ᜇ[spr_u2.ᜂ()].ᜀ(this.ᜂ * spr_u2.ᜅ(), spr_u2.ᜅ());
						num++;
						num2 = 25;
						continue;
					}
					case 25:
						goto IL_03FB;
					case 26:
					{
						int num9;
						num9++;
						num2 = 28;
						continue;
					}
					case 27:
						goto IL_01FD;
					case 28:
						goto IL_03B4;
					case 29:
						goto IL_0361;
					}
					break;
					IL_00AC:
					num2 = 22;
					continue;
					IL_01CE:
					num2 = 10;
					continue;
					IL_01FD:
					num2 = 8;
					continue;
					IL_0363:
					num2 = 6;
					continue;
					IL_0389:
					num2 = 20;
					continue;
					IL_03B4:
					num2 = 7;
					continue;
					IL_03FB:
					num2 = 24;
				}
			}
			IL_0221:
			this.ᜂ++;
			this.ᜀ();
			return true;
			IL_0361:
			this.ᜄ = num10;
			this.ᜃ = num3;
			return false;
		}
		}
	}

	// Token: 0x060029E9 RID: 10729 RVA: 0x0020E860 File Offset: 0x0020D860
	private void ᜀ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜅ = 1;
				num = 1;
				continue;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_00DC;
				}
				break;
			case 3:
				goto IL_0113;
			case 4:
				goto IL_0078;
			case 5:
				if (true)
				{
				}
				this.ᜅ = this.ᜁ.ᜉ()[this.ᜁ.ᜬ[0]].ᜅ();
				num = 4;
				continue;
			case 6:
				if (this.ᜂ < this.ᜁ.ᜪ - 1)
				{
					num = 5;
					continue;
				}
				this.ᜅ = this.ᜁ.ᜉ()[this.ᜁ.ᜬ[0]].\u1712;
				num = 3;
				continue;
			}
			if (this.ᜁ.ᜫ > 1)
			{
				num = 0;
			}
			else
			{
				num = 6;
			}
		}
		IL_0078:
		goto IL_0115;
		IL_00DC:
		if (false)
		{
		}
		IL_0113:
		IL_0115:
		this.ᜃ = 0;
		this.ᜄ = 0;
	}

	// Token: 0x0400213F RID: 8511
	private J_BUF_MODE ᜀ;

	// Token: 0x04002140 RID: 8512
	private spr\u207A ᜁ;

	// Token: 0x04002141 RID: 8513
	private int ᜂ;

	// Token: 0x04002142 RID: 8514
	private int ᜃ;

	// Token: 0x04002143 RID: 8515
	private int ᜄ;

	// Token: 0x04002144 RID: 8516
	private int ᜅ;

	// Token: 0x04002145 RID: 8517
	private spr\u1939[][] ᜆ = new spr\u1939[10][];

	// Token: 0x04002146 RID: 8518
	private spr\u2544<spr\u1939>[] ᜇ = new spr\u2544<spr\u1939>[10];
}
