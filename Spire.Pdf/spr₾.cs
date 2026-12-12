using System;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;

// Token: 0x02000934 RID: 2356
internal class spr\u20BE : spr\u2434
{
	// Token: 0x0600483E RID: 18494 RVA: 0x003A0234 File Offset: 0x0039F234
	public spr\u20BE(spr\u1A55 A_0)
	{
		this.ᜄ = A_0;
		for (int i = 0; i < 4; i++)
		{
			this.ᜃ[i] = (this.ᜄ[i] = null);
		}
	}

	// Token: 0x0600483F RID: 18495 RVA: 0x003A02CC File Offset: 0x0039F2CC
	public override void ᜀ()
	{
		switch (0)
		{
		default:
		{
			int num = 11;
			for (;;)
			{
				int num2;
				spr\u2387 spr_u;
				int num3;
				switch (num)
				{
				case 0:
					this.ᜇ[num2] = true;
					this.ᜈ[num2] = spr_u.ᜉ > 1;
					num = 19;
					continue;
				case 1:
					goto IL_0210;
				case 2:
					if (this.ᜄ.\u173F == 63)
					{
						num = 4;
						continue;
					}
					goto IL_02B2;
				case 3:
					goto IL_013F;
				case 4:
					num = 20;
					continue;
				case 5:
					goto IL_00C0;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_021C;
					default:
						if (false)
						{
						}
						goto IL_02B2;
					}
					break;
				case 7:
					goto IL_0336;
				case 8:
					goto IL_021C;
				case 9:
					num = 2;
					continue;
				case 10:
					if (this.ᜄ.ᝁ != 0)
					{
						if (true)
						{
						}
						num = 6;
						continue;
					}
					goto IL_0336;
				case 12:
					goto IL_0210;
				case 13:
					if (spr_u.ᜌ)
					{
						num = 0;
						continue;
					}
					this.ᜇ[num2] = (this.ᜈ[num2] = false);
					num = 3;
					continue;
				case 14:
				{
					if (num3 >= this.ᜄ.\u1738)
					{
						num = 17;
						continue;
					}
					spr\u2387 spr_u2 = this.ᜄ.\u1719()[this.ᜄ.\u1739[num3]];
					int num4 = spr_u2.ᜆ();
					int num5 = spr_u2.ᜈ();
					base.ᜀ(true, num4, ref this.ᜃ[num4]);
					base.ᜀ(false, num5, ref this.ᜄ[num5]);
					this.ᜁ.ᜀ[num3] = 0;
					num3++;
					num = 16;
					continue;
				}
				case 15:
					num = 10;
					continue;
				case 16:
					goto IL_00C0;
				case 17:
					num2 = 0;
					num = 1;
					continue;
				case 18:
					goto IL_023A;
				case 19:
					goto IL_013F;
				case 20:
					if (this.ᜄ.ᝀ == 0)
					{
						num = 15;
						continue;
					}
					goto IL_02B2;
				}
				if (this.ᜄ.\u173E == 0)
				{
					num = 9;
					continue;
				}
				goto IL_02B2;
				IL_00C0:
				num = 14;
				continue;
				IL_013F:
				num2++;
				num = 12;
				continue;
				IL_021C:
				if (num2 >= this.ᜄ.\u173C)
				{
					num = 18;
					continue;
				}
				int num6 = this.ᜄ.\u173D[num2];
				spr_u = this.ᜄ.\u1719()[this.ᜄ.\u1739[num6]];
				this.ᜅ[num2] = this.ᜃ[spr_u.ᜆ()];
				this.ᜆ[num2] = this.ᜄ[spr_u.ᜈ()];
				num = 13;
				continue;
				IL_0210:
				num = 8;
				continue;
				IL_02B2:
				this.ᜄ.ᜁ(J_MESSAGE_CODE.JWRN_NOT_SEQUENTIAL);
				num = 7;
				continue;
				IL_0336:
				num3 = 0;
				num = 5;
			}
			IL_023A:
			this.ᜀ.ᜁ = 0;
			this.ᜀ.ᜀ = 0;
			this.ᜅ = false;
			this.ᜂ = this.ᜄ.ᜧ;
			return;
		}
		}
	}

	// Token: 0x06004840 RID: 18496 RVA: 0x003A0654 File Offset: 0x0039F654
	public override bool ᜀ(spr\u1939[] A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 39;
			for (;;)
			{
				int num2;
				int num3;
				int num8;
				switch (num)
				{
				case 0:
					if (!this.ᜁ())
					{
						num = 27;
						continue;
					}
					goto IL_059B;
				case 1:
					goto IL_04CF;
				case 2:
					num2 = 1;
					num = 22;
					continue;
				case 3:
					return false;
				case 4:
					goto IL_0587;
				case 5:
					goto IL_050B;
				case 6:
					if (this.ᜇ[num3])
					{
						num = 45;
						continue;
					}
					goto IL_046B;
				case 7:
				{
					spr\u21AD spr_u21AD;
					int num4;
					int num5;
					int num6;
					if (!spr\u2434.ᜀ(ref spr_u21AD, num4, ref num5, ref num6))
					{
						num = 9;
						continue;
					}
					int num7 = spr\u2434.ᜀ(num4, num5, ref num6);
					num4 = spr\u2434.ᜀ(num7, num4);
					num = 28;
					continue;
				}
				case 8:
					goto IL_0203;
				case 9:
					return false;
				case 10:
					goto IL_046B;
				case 11:
					if (num3 >= this.ᜄ.\u173C)
					{
						num = 29;
						continue;
					}
					num = 38;
					continue;
				case 12:
				{
					int num9;
					num8 += num9;
					num = 42;
					continue;
				}
				case 13:
					return false;
				case 14:
					if (num8 >= 64)
					{
						num = 4;
						continue;
					}
					num = 19;
					continue;
				case 15:
					goto IL_0203;
				case 16:
					goto IL_024E;
				case 17:
					return false;
				case 18:
				{
					spr\u21AD spr_u21AD = default(spr\u21AD);
					int num5;
					int num6;
					base.ᜀ(this.ᜀ, out num5, out num6, ref spr_u21AD);
					spr\u20BE.ᜀ ᜀ = new spr\u20BE.ᜀ();
					ᜀ.ᜀ(this.ᜁ);
					num3 = 0;
					num = 44;
					continue;
				}
				case 19:
				{
					spr\u21AD spr_u21AD;
					int num4;
					int num5;
					int num6;
					if (!spr\u2434.ᜀ(out num4, ref spr_u21AD, this.ᜆ[num3], ref num5, ref num6))
					{
						num = 21;
						continue;
					}
					int num9 = num4 >> 4;
					num4 &= 15;
					goto IL_0651;
				}
				case 20:
				{
					int num4;
					if (num4 != 0)
					{
						num = 43;
						continue;
					}
					goto IL_02FD;
				}
				case 21:
					return false;
				case 22:
					goto IL_050B;
				case 23:
					if (!this.ᜅ)
					{
						num = 18;
						continue;
					}
					goto IL_0675;
				case 24:
					if (num2 >= 64)
					{
						num = 34;
						continue;
					}
					num = 53;
					continue;
				case 25:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0651;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						if (this.ᜂ == 0)
						{
							num = 36;
							continue;
						}
						goto IL_059B;
					}
					break;
				case 26:
				{
					int num4;
					if (num4 != 0)
					{
						num = 12;
						continue;
					}
					num = 47;
					continue;
				}
				case 27:
					return false;
				case 28:
					goto IL_02FD;
				case 29:
				{
					int num5;
					int num6;
					spr\u2434.ᜀ(ref this.ᜀ, num5, num6);
					spr\u20BE.ᜀ ᜀ;
					this.ᜁ.ᜀ(ᜀ);
					num = 52;
					continue;
				}
				case 30:
					num8 += 15;
					num = 16;
					continue;
				case 31:
				{
					spr\u21AD spr_u21AD;
					int num4;
					int num5;
					int num6;
					if (!spr\u2434.ᜀ(ref spr_u21AD, num4, ref num5, ref num6))
					{
						num = 3;
						continue;
					}
					int num10 = spr\u2434.ᜀ(num4, num5, ref num6);
					num4 = spr\u2434.ᜀ(num10, num4);
					A_0[num3].ᜀ(spr\u1BA7.ᜀ[num2], (short)num4);
					num = 1;
					continue;
				}
				case 32:
				{
					int num10;
					num2 += num10;
					num = 31;
					continue;
				}
				case 33:
					if (this.ᜈ[num3])
					{
						num = 2;
						continue;
					}
					num8 = 1;
					num = 8;
					continue;
				case 34:
					num = 40;
					continue;
				case 35:
					num2 += 15;
					num = 48;
					continue;
				case 36:
					num = 0;
					continue;
				case 37:
				{
					int num10;
					if (num10 == 15)
					{
						num = 35;
						continue;
					}
					goto IL_0587;
				}
				case 38:
				{
					spr\u21AD spr_u21AD;
					int num4;
					int num5;
					int num6;
					if (!spr\u2434.ᜀ(out num4, ref spr_u21AD, this.ᜅ[num3], ref num5, ref num6))
					{
						num = 17;
						continue;
					}
					num = 20;
					continue;
				}
				case 40:
					goto IL_0587;
				case 41:
					return false;
				case 42:
				{
					spr\u21AD spr_u21AD;
					int num4;
					int num5;
					int num6;
					if (!spr\u2434.ᜀ(ref spr_u21AD, num4, ref num5, ref num6))
					{
						num = 41;
						continue;
					}
					spr\u2434.ᜀ(num4, ref num6);
					num = 46;
					continue;
				}
				case 43:
					num = 7;
					continue;
				case 44:
					goto IL_05C5;
				case 45:
				{
					int num11 = this.ᜄ.\u173D[num3];
					int num4;
					spr\u20BE.ᜀ ᜀ;
					num4 += ᜀ.ᜀ[num11];
					ᜀ.ᜀ[num11] = num4;
					A_0[num3].ᜀ(0, (short)num4);
					num = 10;
					continue;
				}
				case 46:
					goto IL_024E;
				case 47:
				{
					int num9;
					if (num9 == 15)
					{
						num = 30;
						continue;
					}
					goto IL_0587;
				}
				case 48:
					goto IL_04CF;
				case 49:
					num = 25;
					continue;
				case 50:
					goto IL_05C5;
				case 51:
				{
					int num4;
					if (num4 != 0)
					{
						num = 32;
						continue;
					}
					num = 37;
					continue;
				}
				case 52:
					goto IL_0287;
				case 53:
				{
					spr\u21AD spr_u21AD;
					int num4;
					int num5;
					int num6;
					if (!spr\u2434.ᜀ(out num4, ref spr_u21AD, this.ᜆ[num3], ref num5, ref num6))
					{
						num = 13;
						continue;
					}
					int num10 = num4 >> 4;
					num4 &= 15;
					num = 51;
					continue;
				}
				}
				if (this.ᜄ.ᜧ != 0)
				{
					num = 49;
					continue;
				}
				goto IL_059B;
				IL_0203:
				num = 14;
				continue;
				IL_024E:
				num8++;
				num = 15;
				continue;
				IL_02FD:
				num = 6;
				continue;
				IL_046B:
				num = 33;
				continue;
				IL_04CF:
				num2++;
				num = 5;
				continue;
				IL_050B:
				num = 24;
				continue;
				IL_0587:
				num3++;
				num = 50;
				continue;
				IL_059B:
				num = 23;
				continue;
				IL_05C5:
				num = 11;
				continue;
				IL_0651:
				num = 26;
			}
			return false;
			IL_0287:
			IL_0675:
			this.ᜂ--;
			return true;
		}
		}
	}

	// Token: 0x06004841 RID: 18497 RVA: 0x003A0CE8 File Offset: 0x0039FCE8
	private new bool ᜁ()
	{
		for (;;)
		{
			this.ᜄ.ᝈ.ᜀ(this.ᜀ.ᜁ / 8);
			this.ᜀ.ᜁ = 0;
			int num = 7;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜅ = false;
					num = 4;
					continue;
				case 1:
					if (this.ᜄ.ᝂ != 0)
					{
						return true;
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
						num = 0;
						continue;
					}
					break;
				case 2:
					this.ᜂ = this.ᜄ.ᜧ;
					num = 1;
					continue;
				case 3:
				{
					int num2;
					if (num2 >= this.ᜄ.\u1738)
					{
						num = 2;
						continue;
					}
					this.ᜁ.ᜀ[num2] = 0;
					num2++;
					num = 5;
					continue;
				}
				case 4:
					return true;
				case 5:
					goto IL_0127;
				case 6:
					return false;
				case 7:
				{
					if (!this.ᜄ.ᝈ.ᜈ())
					{
						num = 6;
						continue;
					}
					int num2 = 0;
					num = 8;
					continue;
				}
				case 8:
					if (true)
					{
					}
					goto IL_0127;
				}
				break;
				IL_0127:
				num = 3;
			}
		}
		return false;
	}

	// Token: 0x04003498 RID: 13464
	private new sprᥢ ᜀ;

	// Token: 0x04003499 RID: 13465
	private new spr\u20BE.ᜀ ᜁ = new spr\u20BE.ᜀ();

	// Token: 0x0400349A RID: 13466
	private int ᜂ;

	// Token: 0x0400349B RID: 13467
	private spr\u1942[] ᜃ = new spr\u1942[4];

	// Token: 0x0400349C RID: 13468
	private new spr\u1942[] ᜄ = new spr\u1942[4];

	// Token: 0x0400349D RID: 13469
	private new spr\u1942[] ᜅ = new spr\u1942[10];

	// Token: 0x0400349E RID: 13470
	private spr\u1942[] ᜆ = new spr\u1942[10];

	// Token: 0x0400349F RID: 13471
	private bool[] ᜇ = new bool[10];

	// Token: 0x040034A0 RID: 13472
	private bool[] ᜈ = new bool[10];

	// Token: 0x02000935 RID: 2357
	private new class ᜀ
	{
		// Token: 0x06004842 RID: 18498 RVA: 0x003A0E48 File Offset: 0x0039FE48
		public void ᜀ(spr\u20BE.ᜀ A_0)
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
			Buffer.BlockCopy(A_0.ᜀ, 0, this.ᜀ, 0, this.ᜀ.Length * 4);
		}

		// Token: 0x040034A1 RID: 13473
		public int[] ᜀ = new int[4];
	}
}
