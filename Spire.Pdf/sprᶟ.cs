using System;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic.Internal;

// Token: 0x02000641 RID: 1601
internal class spr\u1D9F
{
	// Token: 0x06002E17 RID: 11799 RVA: 0x002461A8 File Offset: 0x002451A8
	public spr\u1D9F(spr\u207A A_0)
	{
		this.ᜀ = A_0;
		if (A_0.\u173B.ᜀ())
		{
			this.ᜀ();
			return;
		}
		for (int i = 0; i < A_0.ᜐ; i++)
		{
			this.ᜂ = 0;
			this.ᜁ[i] = spr\u1DA9.ᜁ(A_0.ᜉ()[i].ᜀ() * 8 * A_0.ᜨ / A_0.ᜉ()[i].ᜇ(), A_0.ᜩ);
		}
	}

	// Token: 0x06002E18 RID: 11800 RVA: 0x00246238 File Offset: 0x00245238
	public void ᜀ(J_BUF_MODE A_0)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0057:
			this.ᜀ.ᜀ(J_MESSAGE_CODE.JERR_BAD_BUFFER_MODE);
			num = 1;
			break;
		default:
			if (false)
			{
			}
			num = 2;
			break;
		}
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0055;
			case 1:
				goto IL_006B;
			case 2:
				if (true)
				{
				}
				break;
			}
			if (A_0 == J_BUF_MODE.JBUF_PASS_THRU)
			{
				goto IL_006D;
			}
			num = 0;
		}
		IL_0055:
		goto IL_0057;
		IL_006B:
		IL_006D:
		this.ᜃ = this.ᜀ.ᜌ;
		this.ᜄ = 0;
		this.ᜅ = 0;
		this.ᜆ = 2 * this.ᜀ.ᜩ;
	}

	// Token: 0x06002E19 RID: 11801 RVA: 0x002462E4 File Offset: 0x002452E4
	public void ᜂ(byte[][] A_0, ref int A_1, int A_2, byte[][][] A_3, ref int A_4, int A_5)
	{
		while (this.ᜀ.\u173B.ᜀ())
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
				this.ᜀ(A_0, ref A_1, A_2, A_3, ref A_4, A_5);
				return;
			}
		}
		this.ᜁ(A_0, ref A_1, A_2, A_3, ref A_4, A_5);
	}

	// Token: 0x06002E1A RID: 11802 RVA: 0x00246354 File Offset: 0x00245354
	private void ᜀ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int ᜩ = this.ᜀ.ᜩ;
				int num = 0;
				int num2 = 14;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						int num3 = 0;
						num2 = 8;
						continue;
					}
					case 1:
						goto IL_00AE;
					case 2:
						goto IL_00A9;
					case 3:
						return;
					case 4:
					{
						int num4;
						if (num4 >= 3 * ᜩ)
						{
							num2 = 0;
							continue;
						}
						byte[][] array;
						byte[][] array2;
						array[ᜩ + num4] = array2[num4];
						num4++;
						num2 = 10;
						continue;
					}
					case 5:
					{
						byte[][] array;
						this.ᜁ[num] = array;
						this.ᜂ = ᜩ;
						num++;
						num2 = 11;
						continue;
					}
					case 6:
						goto IL_01FA;
					case 7:
					{
						int num5;
						if (num5 >= 4 * ᜩ)
						{
							if (true)
							{
							}
							num2 = 15;
							continue;
						}
						byte[][] array;
						int num6;
						array[num5] = new byte[num6];
						num5++;
						num2 = 13;
						continue;
					}
					case 8:
						goto IL_0169;
					case 9:
					{
						int num3;
						if (num3 >= ᜩ)
						{
							num2 = 5;
							continue;
						}
						byte[][] array;
						byte[][] array2;
						array[num3] = array2[2 * ᜩ + num3];
						array[4 * ᜩ + num3] = array2[num3];
						num3++;
						num2 = 2;
						continue;
					}
					case 10:
						goto IL_00AE;
					case 11:
						goto IL_018E;
					case 12:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A9;
						default:
						{
							if (false)
							{
							}
							if (num >= this.ᜀ.ᜐ)
							{
								num2 = 3;
								continue;
							}
							int num6 = this.ᜀ.ᜉ()[num].ᜀ() * 8 * this.ᜀ.ᜨ / this.ᜀ.ᜉ()[num].ᜇ();
							byte[][] array = new byte[5 * ᜩ][];
							int num5 = 1;
							num2 = 6;
							continue;
						}
						}
						break;
					case 13:
						goto IL_01FA;
					case 14:
						goto IL_018E;
					case 15:
					{
						int num6;
						byte[][] array2 = spr\u1DA9.ᜁ(num6, 3 * ᜩ);
						int num4 = 0;
						num2 = 1;
						continue;
					}
					}
					break;
					IL_00AE:
					num2 = 4;
					continue;
					IL_0169:
					num2 = 9;
					continue;
					IL_00A9:
					goto IL_0169;
					IL_018E:
					num2 = 12;
					continue;
					IL_01FA:
					num2 = 7;
				}
			}
			return;
		}
	}

	// Token: 0x06002E1B RID: 11803 RVA: 0x002465BC File Offset: 0x002455BC
	private void ᜁ(byte[][] A_0, ref int A_1, int A_2, byte[][][] A_3, ref int A_4, int A_5)
	{
		switch (0)
		{
		default:
		{
			int num = 13;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0245;
				case 1:
					goto IL_026E;
				case 2:
				{
					if (A_4 >= A_5)
					{
						num = 16;
						continue;
					}
					int num2 = A_2 - A_1;
					int num3 = this.ᜀ.ᜩ - this.ᜄ;
					num3 = Math.Min(num3, num2);
					this.ᜀ.\u173A.ᜅ(A_0, A_1, this.ᜁ, this.ᜂ + this.ᜄ, num3);
					A_1 += num3;
					this.ᜄ += num3;
					this.ᜃ -= num3;
					num = 15;
					continue;
				}
				case 3:
				{
					int num4 = 0;
					num = 12;
					continue;
				}
				case 4:
					if (this.ᜄ == this.ᜀ.ᜩ)
					{
						num = 8;
						continue;
					}
					goto IL_00D5;
				case 5:
					goto IL_0323;
				case 6:
					goto IL_00D5;
				case 7:
					if (this.ᜄ < this.ᜀ.ᜩ)
					{
						num = 23;
						continue;
					}
					goto IL_0359;
				case 8:
					this.ᜀ.\u173B.ᜀ(this.ᜁ, this.ᜂ, A_3, A_4);
					this.ᜄ = 0;
					A_4++;
					num = 6;
					continue;
				case 9:
				{
					int num5;
					if (num5 >= this.ᜀ.ᜐ)
					{
						if (true)
						{
						}
						num = 19;
						continue;
					}
					spr\u1D9F.ᜀ(this.ᜁ[num5], this.ᜂ, this.ᜀ.ᜋ, this.ᜄ, this.ᜀ.ᜩ);
					num5++;
					num = 18;
					continue;
				}
				case 10:
					if (this.ᜃ == 0)
					{
						num = 21;
						continue;
					}
					break;
				case 11:
					if (A_1 >= A_2)
					{
						return;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0284;
					default:
						if (false)
						{
						}
						num = 17;
						continue;
					}
					break;
				case 12:
					goto IL_0245;
				case 14:
					goto IL_0359;
				case 15:
					if (this.ᜃ == 0)
					{
						num = 24;
						continue;
					}
					goto IL_0359;
				case 16:
					goto IL_01AC;
				case 17:
					num = 2;
					continue;
				case 18:
					goto IL_0323;
				case 19:
					this.ᜄ = this.ᜀ.ᜩ;
					goto IL_0284;
				case 20:
				{
					int num4;
					if (num4 >= this.ᜀ.ᜐ)
					{
						num = 1;
						continue;
					}
					spr\u2387 spr_u = this.ᜀ.ᜉ()[num4];
					spr\u1D9F.ᜀ(A_3[num4], 0, spr_u.ᜀ() * 8, A_4 * spr_u.ᜅ(), A_5 * spr_u.ᜅ());
					num4++;
					num = 0;
					continue;
				}
				case 21:
					num = 22;
					continue;
				case 22:
					if (A_4 < A_5)
					{
						num = 3;
						continue;
					}
					break;
				case 23:
				{
					int num5 = 0;
					num = 5;
					continue;
				}
				case 24:
					num = 7;
					continue;
				}
				goto IL_0084;
				IL_00D5:
				num = 10;
				continue;
				IL_0204:
				num = 11;
				continue;
				IL_0084:
				goto IL_0204;
				IL_0245:
				num = 20;
				continue;
				IL_0284:
				num = 14;
				continue;
				IL_0323:
				num = 9;
				continue;
				IL_0359:
				num = 4;
			}
			IL_01AC:
			return;
			IL_026E:
			A_4 = A_5;
			return;
		}
		}
	}

	// Token: 0x06002E1C RID: 11804 RVA: 0x00246988 File Offset: 0x00245988
	private void ᜀ(byte[][] A_0, ref int A_1, int A_2, byte[][][] A_3, ref int A_4, int A_5)
	{
		switch (0)
		{
		default:
		{
			int num = 5;
			for (;;)
			{
				int num5;
				switch (num)
				{
				case 0:
					goto IL_01EE;
				case 1:
					goto IL_0323;
				case 2:
					this.ᜄ = this.ᜆ;
					num = 14;
					continue;
				case 3:
					goto IL_018D;
				case 4:
				{
					int num2 = 0;
					num = 22;
					continue;
				}
				case 6:
					if (A_4 >= A_5)
					{
						num = 17;
						continue;
					}
					num = 33;
					continue;
				case 7:
				{
					int num2;
					num2++;
					num = 32;
					continue;
				}
				case 8:
				{
					int num2;
					if (num2 >= this.ᜀ.ᜐ)
					{
						num = 26;
						continue;
					}
					int num3 = 1;
					num = 12;
					continue;
				}
				case 9:
					if (this.ᜄ == this.ᜆ)
					{
						num = 24;
						continue;
					}
					break;
				case 10:
					goto IL_0323;
				case 11:
					return;
				case 12:
					goto IL_01EE;
				case 13:
					if (this.ᜃ != 0)
					{
						num = 11;
						continue;
					}
					num = 29;
					continue;
				case 14:
					goto IL_00B0;
				case 15:
					goto IL_0136;
				case 16:
				{
					int num3;
					if (num3 > this.ᜀ.ᜩ)
					{
						num = 7;
						continue;
					}
					int num2;
					spr\u1BA7.ᜀ(this.ᜁ[num2], this.ᜂ, this.ᜁ[num2], this.ᜂ - num3, 1, this.ᜀ.ᜋ);
					num3++;
					num = 0;
					continue;
				}
				case 17:
					return;
				case 18:
				{
					int num4 = A_2 - A_1;
					num5 = this.ᜆ - this.ᜄ;
					num5 = Math.Min(num5, num4);
					this.ᜀ.\u173A.ᜅ(A_0, A_1, this.ᜁ, this.ᜂ + this.ᜄ, num5);
					num = 30;
					continue;
				}
				case 19:
					this.ᜄ = 0;
					num = 3;
					continue;
				case 20:
				{
					int num6;
					if (this.ᜄ >= num6)
					{
						num = 19;
						continue;
					}
					goto IL_018D;
				}
				case 21:
				{
					int num7;
					if (num7 >= this.ᜀ.ᜐ)
					{
						num = 2;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01EE;
					default:
						if (false)
						{
						}
						spr\u1D9F.ᜀ(this.ᜁ[num7], this.ᜂ, this.ᜀ.ᜋ, this.ᜄ, this.ᜆ);
						num7++;
						num = 1;
						continue;
					}
					break;
				}
				case 22:
					goto IL_02D8;
				case 23:
					this.ᜅ = 0;
					if (true)
					{
					}
					num = 15;
					continue;
				case 24:
				{
					this.ᜀ.\u173B.ᜀ(this.ᜁ, this.ᜂ + this.ᜅ, A_3, A_4);
					A_4++;
					this.ᜅ += this.ᜀ.ᜩ;
					int num6 = this.ᜀ.ᜩ * 3;
					num = 31;
					continue;
				}
				case 26:
					goto IL_025B;
				case 27:
				{
					int num7 = 0;
					num = 10;
					continue;
				}
				case 28:
					goto IL_00B0;
				case 29:
					if (this.ᜄ < this.ᜆ)
					{
						num = 27;
						continue;
					}
					goto IL_00B0;
				case 30:
					if (this.ᜃ == this.ᜀ.ᜌ)
					{
						num = 4;
						continue;
					}
					goto IL_025B;
				case 31:
				{
					int num6;
					if (this.ᜅ >= num6)
					{
						num = 23;
						continue;
					}
					goto IL_0136;
				}
				case 32:
					goto IL_02D8;
				case 33:
					if (A_1 < A_2)
					{
						num = 18;
						continue;
					}
					num = 13;
					continue;
				}
				goto IL_00AB;
				IL_00B0:
				num = 9;
				continue;
				IL_0136:
				num = 20;
				continue;
				IL_018D:
				this.ᜆ = this.ᜄ + this.ᜀ.ᜩ;
				num = 25;
				continue;
				IL_01EE:
				num = 16;
				continue;
				IL_0234:
				num = 6;
				continue;
				IL_00AB:
				goto IL_0234;
				IL_025B:
				A_1 += num5;
				this.ᜄ += num5;
				this.ᜃ -= num5;
				num = 28;
				continue;
				IL_02D8:
				num = 8;
				continue;
				IL_0323:
				num = 21;
			}
			return;
		}
		}
	}

	// Token: 0x06002E1D RID: 11805 RVA: 0x00246E60 File Offset: 0x00245E60
	private static void ᜀ(byte[][] A_0, int A_1, int A_2, int A_3, int A_4)
	{
		for (;;)
		{
			int num = A_3;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0048;
					default:
						if (false)
						{
						}
						goto IL_0048;
					}
					break;
				case 1:
					return;
				case 2:
					if (num >= A_4)
					{
						num2 = 1;
						continue;
					}
					spr\u1BA7.ᜀ(A_0, A_1 + A_3 - 1, A_0, num, 1, A_2);
					num++;
					num2 = 3;
					continue;
				case 3:
					goto IL_0048;
				}
				break;
				IL_0048:
				num2 = 2;
			}
		}
	}

	// Token: 0x0400248C RID: 9356
	private spr\u207A ᜀ;

	// Token: 0x0400248D RID: 9357
	private byte[][][] ᜁ = new byte[10][][];

	// Token: 0x0400248E RID: 9358
	private int ᜂ;

	// Token: 0x0400248F RID: 9359
	private int ᜃ;

	// Token: 0x04002490 RID: 9360
	private int ᜄ;

	// Token: 0x04002491 RID: 9361
	private int ᜅ;

	// Token: 0x04002492 RID: 9362
	private int ᜆ;
}
