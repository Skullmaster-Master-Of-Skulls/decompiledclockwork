using System;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic.Internal;

// Token: 0x02000B0A RID: 2826
internal class sprṹ : sprᴟ
{
	// Token: 0x0600586B RID: 22635 RVA: 0x0046BE08 File Offset: 0x0046AE08
	public sprṹ(spr\u207A A_0, spr\u2544<spr\u1939>[] A_1)
	{
		this.ᜀ = A_0;
		this.ᜅ = A_1;
		spr\u1939[] array = new spr\u1939[10];
		for (int i = 0; i < 10; i++)
		{
			array[i] = new spr\u1939();
		}
		for (int j = 0; j < 10; j++)
		{
			this.ᜆ[j] = new spr\u1939[10 - j];
			for (int k = j; k < 10; k++)
			{
				this.ᜆ[j][k - j] = array[k];
			}
		}
	}

	// Token: 0x0600586C RID: 22636 RVA: 0x0046BE9C File Offset: 0x0046AE9C
	public virtual void ᜀ(J_BUF_MODE A_0)
	{
		int num = 1;
		for (;;)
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
				switch (num)
				{
				case 0:
					goto IL_006C;
				case 2:
					goto IL_0058;
				}
				if (A_0 != J_BUF_MODE.JBUF_CRANK_DEST)
				{
					num = 2;
					continue;
				}
				goto IL_006E;
			}
			IL_0058:
			this.ᜀ.ᜀ(J_MESSAGE_CODE.JERR_BAD_BUFFER_MODE);
			num = 0;
		}
		IL_006C:
		IL_006E:
		this.ᜁ = 0;
		this.ᜀ();
	}

	// Token: 0x0600586D RID: 22637 RVA: 0x0046BF24 File Offset: 0x0046AF24
	public virtual bool ᜀ(byte[][][] A_0)
	{
		switch (0)
		{
		default:
		{
			int num3;
			int num13;
			for (;;)
			{
				spr\u1939[][][] array = new spr\u1939[4][][];
				int num = 0;
				int num2 = 35;
				for (;;)
				{
					int num7;
					int num8;
					int num9;
					int num16;
					switch (num2)
					{
					case 0:
						num2 = 40;
						continue;
					case 1:
						goto IL_016A;
					case 2:
					{
						int num4;
						if (num3 >= num4)
						{
							num2 = 34;
							continue;
						}
						num2 = 22;
						continue;
					}
					case 3:
					{
						if (num >= this.ᜀ.ᜫ)
						{
							num2 = 24;
							continue;
						}
						spr\u2387 spr_u = this.ᜀ.ᜉ()[this.ᜀ.ᜬ[num]];
						array[num] = this.ᜅ[spr_u.ᜂ()].ᜀ(this.ᜁ * spr_u.ᜅ(), spr_u.ᜅ());
						num++;
						num2 = 12;
						continue;
					}
					case 4:
					{
						if (num3 >= this.ᜀ.ᜭ)
						{
							num2 = 28;
							continue;
						}
						int num5 = 0;
						int num6 = 0;
						num2 = 11;
						continue;
					}
					case 5:
					{
						int num5;
						num5++;
						num7++;
						num2 = 42;
						continue;
					}
					case 6:
						goto IL_021E;
					case 7:
					{
						spr\u2387 spr_u2;
						if (num8 >= spr_u2.ᜎ)
						{
							num2 = 36;
							continue;
						}
						num7 = 0;
						num2 = 20;
						continue;
					}
					case 8:
						goto IL_0490;
					case 9:
						goto IL_0531;
					case 10:
						goto IL_0195;
					case 11:
						goto IL_0490;
					case 12:
						goto IL_055C;
					case 13:
						goto IL_04F1;
					case 14:
					{
						spr\u2387 spr_u2;
						num9 = spr_u2.ᜑ;
						goto IL_04DB;
					}
					case 15:
						num8++;
						num2 = 9;
						continue;
					case 16:
						goto IL_014C;
					case 17:
						num2 = 37;
						continue;
					case 18:
					{
						int num10;
						int num11;
						if (num10 >= num11)
						{
							num2 = 5;
							continue;
						}
						int num5;
						int num6;
						spr\u1939[][] array2;
						int num12;
						array2[num5][num10 - num12] = array[num6][num8 + num13][num10];
						num10++;
						num2 = 27;
						continue;
					}
					case 19:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_058D;
						default:
						{
							if (false)
							{
							}
							int num6;
							if (num6 >= this.ᜀ.ᜫ)
							{
								num2 = 39;
								continue;
							}
							spr\u2387 spr_u2 = this.ᜀ.ᜉ()[this.ᜀ.ᜬ[num6]];
							int num14 = num3 * spr_u2.ᜍ;
							num2 = 2;
							continue;
						}
						}
						break;
					case 20:
					{
						int num15;
						if (this.ᜁ >= num15)
						{
							num2 = 0;
							continue;
						}
						goto IL_03BE;
					}
					case 21:
					{
						if (num7 >= num16)
						{
							num2 = 17;
							continue;
						}
						int num6;
						int num11 = array[num6][num8 + num13].Length;
						int num14;
						int num12 = num14 + num7;
						int num5;
						spr\u1939[][] array2;
						array2[num5] = new spr\u1939[num11 - num12];
						int num10 = num12;
						num2 = 13;
						continue;
					}
					case 22:
					{
						spr\u2387 spr_u2;
						num9 = spr_u2.ᜍ;
						goto IL_04DB;
					}
					case 23:
					{
						spr\u2387 spr_u2;
						if (num7 >= spr_u2.ᜍ)
						{
							num2 = 15;
							continue;
						}
						int num5;
						spr\u1939[][] array2;
						array2[num5] = this.ᜆ[num5];
						array2[num5][0].ᜀ(0, array2[num5 - 1][0].ᜀ(0));
						num5++;
						num7++;
						num2 = 30;
						continue;
					}
					case 24:
					{
						int num4 = this.ᜀ.ᜭ - 1;
						int num15 = this.ᜀ.ᜪ - 1;
						spr\u1939[][] array2 = new spr\u1939[10][];
						num13 = this.ᜃ;
						num2 = 6;
						continue;
					}
					case 25:
						goto IL_03BE;
					case 26:
						goto IL_0243;
					case 27:
						goto IL_04F1;
					case 28:
						this.ᜂ = 0;
						num13++;
						num2 = 41;
						continue;
					case 29:
					{
						spr\u1939[][] array2;
						if (!this.ᜀ.\u173D.ᜀ(array2))
						{
							num2 = 16;
							continue;
						}
						num3++;
						if (true)
						{
						}
						num2 = 38;
						continue;
					}
					case 30:
						goto IL_016A;
					case 31:
						goto IL_0531;
					case 32:
						if (num13 >= this.ᜄ)
						{
							num2 = 26;
							continue;
						}
						num3 = this.ᜂ;
						num2 = 10;
						continue;
					case 33:
						goto IL_01C4;
					case 34:
						num2 = 14;
						continue;
					case 35:
						goto IL_055C;
					case 36:
					{
						int num6;
						num6++;
						num2 = 8;
						continue;
					}
					case 37:
						goto IL_016A;
					case 38:
						goto IL_0195;
					case 39:
						num2 = 29;
						continue;
					case 40:
					{
						spr\u2387 spr_u2;
						if (num8 + num13 < spr_u2.\u1712)
						{
							num2 = 25;
							continue;
						}
						num7 = 0;
						goto IL_058D;
					}
					case 41:
						goto IL_021E;
					case 42:
						goto IL_01C4;
					}
					break;
					IL_016A:
					num2 = 23;
					continue;
					IL_0195:
					num2 = 4;
					continue;
					IL_01C4:
					num2 = 21;
					continue;
					IL_021E:
					num2 = 32;
					continue;
					IL_03BE:
					num7 = 0;
					num2 = 33;
					continue;
					IL_0490:
					num2 = 19;
					continue;
					IL_04DB:
					num16 = num9;
					num8 = 0;
					num2 = 31;
					continue;
					IL_04F1:
					num2 = 18;
					continue;
					IL_0531:
					num2 = 7;
					continue;
					IL_055C:
					num2 = 3;
					continue;
					IL_058D:
					num2 = 1;
				}
			}
			IL_014C:
			this.ᜃ = num13;
			this.ᜂ = num3;
			return false;
			IL_0243:
			this.ᜁ++;
			this.ᜀ();
			return true;
		}
		}
	}

	// Token: 0x0600586E RID: 22638 RVA: 0x0046C504 File Offset: 0x0046B504
	private void ᜀ()
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_00BB;
			case 1:
				goto IL_007A;
			case 2:
				this.ᜄ = this.ᜀ.ᜉ()[this.ᜀ.ᜬ[0]].ᜅ();
				num = 1;
				continue;
			case 3:
				if (this.ᜁ < this.ᜀ.ᜪ - 1)
				{
					num = 2;
					continue;
				}
				this.ᜄ = this.ᜀ.ᜉ()[this.ᜀ.ᜬ[0]].\u1712;
				num = 5;
				continue;
			case 5:
				goto IL_0110;
			case 6:
				this.ᜄ = 1;
				num = 0;
				continue;
			}
			if (this.ᜀ.ᜫ > 1)
			{
				num = 6;
			}
			else
			{
				num = 3;
			}
		}
		IL_007A:
		goto IL_0112;
		IL_00BB:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0110:
			break;
		default:
			if (false)
			{
			}
			if (true)
			{
			}
			break;
		}
		IL_0112:
		this.ᜂ = 0;
		this.ᜃ = 0;
	}

	// Token: 0x04003E3F RID: 15935
	private spr\u207A ᜀ;

	// Token: 0x04003E40 RID: 15936
	private int ᜁ;

	// Token: 0x04003E41 RID: 15937
	private int ᜂ;

	// Token: 0x04003E42 RID: 15938
	private int ᜃ;

	// Token: 0x04003E43 RID: 15939
	private int ᜄ;

	// Token: 0x04003E44 RID: 15940
	private spr\u2544<spr\u1939>[] ᜅ;

	// Token: 0x04003E45 RID: 15941
	private spr\u1939[][] ᜆ = new spr\u1939[10][];
}
