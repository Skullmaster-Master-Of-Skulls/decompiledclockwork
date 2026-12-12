using System;

// Token: 0x020005A0 RID: 1440
internal class sprḽ
{
	// Token: 0x060029BE RID: 10686 RVA: 0x00209A70 File Offset: 0x00208A70
	public sprḽ(sprᨅ A_0, int A_1, int A_2, int A_3, int A_4)
	{
		this.ᜂ = A_0;
		this.ᜃ = A_1;
		this.ᜄ = A_2;
		this.ᜅ = A_3;
		this.ᜆ = A_4;
		this.ᜇ = this.ᜄ * this.ᜅ;
		this.ᜈ = this.ᜅ * this.ᜆ + 7 >> 3;
		this.ᜉ = (this.ᜇ * this.ᜆ + 7 >> 3) + this.ᜈ;
		this.ᜊ = new byte[this.ᜉ];
		for (int i = 0; i < this.ᜉ; i++)
		{
			this.ᜊ[i] = 0;
		}
		this.ᜋ = this.ᜉ;
	}

	// Token: 0x060029BF RID: 10687 RVA: 0x00209B2C File Offset: 0x00208B2C
	public int ᜁ()
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (!this.ᜀ())
				{
					num = 2;
					continue;
				}
				goto IL_0082;
			case 1:
				goto IL_0068;
			case 2:
				return -1;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0068;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					break;
				}
				break;
			}
			if (this.ᜋ >= this.ᜉ)
			{
				num = 1;
				continue;
			}
			goto IL_0082;
			IL_0068:
			num = 0;
		}
		return -1;
		IL_0082:
		return (int)this.ᜊ[this.ᜋ];
	}

	// Token: 0x060029C0 RID: 10688 RVA: 0x00209BC8 File Offset: 0x00208BC8
	public int ᜂ()
	{
		int num = 3;
		for (;;)
		{
			if (true)
			{
			}
			switch (num)
			{
			case 0:
				if (!this.ᜀ())
				{
					num = 2;
					continue;
				}
				goto IL_0082;
			case 1:
				goto IL_0068;
			case 2:
				return -1;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0068;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			}
			if (this.ᜋ >= this.ᜉ)
			{
				num = 1;
				continue;
			}
			goto IL_0082;
			IL_0068:
			num = 0;
		}
		return -1;
		IL_0082:
		return (int)this.ᜊ[this.ᜋ++];
	}

	// Token: 0x060029C1 RID: 10689 RVA: 0x00209C70 File Offset: 0x00208C70
	private bool ᜀ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				byte[] array = new byte[65];
				int num = 66;
				for (;;)
				{
					ulong num2;
					ulong num4;
					ulong num3;
					int num6;
					int num5;
					int num9;
					int num10;
					int num15;
					switch (num)
					{
					case 0:
					{
						num2 = (ulong)((long)((1 << this.ᜆ) - 1));
						num3 = (num4 = 0UL);
						num5 = (num6 = 0);
						int num8;
						int num7 = (num8 = this.ᜈ);
						num9 = 0;
						num = 41;
						continue;
					}
					case 1:
						if (num9 >= this.ᜄ)
						{
							num = 6;
							continue;
						}
						num10 = 0;
						num = 78;
						continue;
					case 2:
						goto IL_0896;
					case 3:
					{
						int num12;
						int num13;
						int num11;
						if ((num11 = num12 - num13) < 0)
						{
							num = 60;
							continue;
						}
						goto IL_07C7;
					}
					case 4:
						goto IL_0787;
					case 5:
						if (this.ᜆ == 8)
						{
							num = 16;
							continue;
						}
						num9 = 0;
						num = 20;
						continue;
					case 6:
						num = 57;
						continue;
					case 7:
						array[0] = this.ᜊ[num9];
						num = 10;
						continue;
					case 8:
					{
						int num11;
						int num14;
						if (num11 <= num14)
						{
							num = 23;
							continue;
						}
						goto IL_09EC;
					}
					case 9:
						goto IL_0287;
					case 10:
					{
						if ((num15 = this.ᜂ.ᜄ()) == -1)
						{
							num = 55;
							continue;
						}
						int num17;
						int num16 = num17;
						num = 12;
						continue;
					}
					case 11:
					{
						int num14;
						int num18;
						if (num18 <= num14)
						{
							num = 28;
							continue;
						}
						int num19;
						this.ᜊ[num9] = (byte)(num19 + num15);
						num = 51;
						continue;
					}
					case 12:
					{
						int num16;
						switch (num16)
						{
						case 10:
							goto IL_064F;
						case 11:
							this.ᜊ[num9] = (byte)((int)this.ᜊ[num9 - this.ᜈ] + num15);
							num = 56;
							continue;
						case 12:
							this.ᜊ[num9] = (byte)((int)this.ᜊ[num9] + num15);
							num = 48;
							continue;
						case 13:
							this.ᜊ[num9] = (byte)((this.ᜊ[num9 - this.ᜈ] + this.ᜊ[num9] >> 1) + num15);
							num = 63;
							continue;
						case 14:
						{
							int num13 = (int)this.ᜊ[num9 - this.ᜈ];
							int num20 = (int)this.ᜊ[num9];
							int num19 = (int)array[this.ᜈ];
							int num12 = num13 + num20 - num19;
							num = 3;
							continue;
						}
						default:
							num = 52;
							continue;
						}
						break;
					}
					case 13:
						goto IL_0501;
					case 14:
						if (num5 >= 8)
						{
							num = 72;
							continue;
						}
						goto IL_0287;
					case 15:
						num4 = (ulong)this.ᜊ[this.ᜈ - 1];
						num9 = this.ᜈ;
						num = 26;
						continue;
					case 16:
						num9 = this.ᜈ;
						num = 22;
						continue;
					case 17:
						num9 = this.ᜈ;
						num = 75;
						continue;
					case 18:
						if (num6 < this.ᜆ)
						{
							num = 46;
							continue;
						}
						goto IL_0305;
					case 19:
						goto IL_01DD;
					case 20:
						goto IL_0787;
					case 21:
						num = 30;
						continue;
					case 22:
						goto IL_0979;
					case 23:
					{
						int num13;
						this.ᜊ[num9] = (byte)(num13 + num15);
						num = 45;
						continue;
					}
					case 24:
					{
						if (num9 >= this.ᜉ)
						{
							num = 39;
							continue;
						}
						byte[] array2 = this.ᜊ;
						int num21 = num9;
						array2[num21] += this.ᜊ[num9 - this.ᜅ];
						num9++;
						num = 49;
						continue;
					}
					case 25:
					{
						if (num9 >= this.ᜉ)
						{
							num = 59;
							continue;
						}
						int num8 = this.ᜈ;
						num = 31;
						continue;
					}
					case 26:
						goto IL_0501;
					case 27:
						return false;
					case 28:
					{
						int num20;
						this.ᜊ[num9] = (byte)(num20 + num15);
						num = 70;
						continue;
					}
					case 29:
					{
						int num14 = -num14;
						num = 76;
						continue;
					}
					case 30:
						goto IL_07FD;
					case 31:
						goto IL_08C0;
					case 32:
						goto IL_0A12;
					case 33:
					{
						int num18 = -num18;
						num = 81;
						continue;
					}
					case 34:
					{
						int num8;
						if (num8 <= 0)
						{
							if (true)
							{
							}
							num = 7;
							continue;
						}
						array[num8] = array[num8 - 1];
						num8--;
						num = 77;
						continue;
					}
					case 35:
					{
						int num12;
						int num14;
						int num19;
						if ((num14 = num12 - num19) < 0)
						{
							num = 29;
							continue;
						}
						goto IL_0396;
					}
					case 36:
						if (num9 >= this.ᜉ)
						{
							num = 21;
							continue;
						}
						num4 = (num4 << 8) | (ulong)this.ᜊ[num9];
						this.ᜊ[num9] = (byte)((ulong)this.ᜊ[num9] ^ (num4 >> this.ᜅ));
						num9 += 8;
						num = 13;
						continue;
					case 37:
						num = 8;
						continue;
					case 38:
						if (num9 >= this.ᜅ + 1)
						{
							num = 0;
							continue;
						}
						array[num9] = 0;
						num9++;
						num = 4;
						continue;
					case 39:
						num = 64;
						continue;
					case 40:
						goto IL_07B3;
					case 41:
						goto IL_0896;
					case 42:
						goto IL_07C7;
					case 43:
						goto IL_0A77;
					case 44:
						goto IL_07B3;
					case 45:
						goto IL_0A12;
					case 46:
					{
						int num8;
						num4 = (num4 << 8) | (ulong)((long)(this.ᜊ[num8++] & byte.MaxValue));
						num6 += 8;
						num = 54;
						continue;
					}
					case 47:
						num = 69;
						continue;
					case 48:
						goto IL_0A12;
					case 49:
						goto IL_0979;
					case 50:
						if (num9 <= this.ᜈ)
						{
							num = 27;
							continue;
						}
						goto IL_029E;
					case 51:
						goto IL_0A12;
					case 52:
						num = 83;
						continue;
					case 53:
						num9++;
						num = 2;
						continue;
					case 54:
						goto IL_0305;
					case 55:
						num = 50;
						continue;
					case 56:
						goto IL_0A12;
					case 57:
						if (num5 > 0)
						{
							num = 82;
							continue;
						}
						goto IL_0A91;
					case 58:
					{
						int num17;
						if ((num17 = this.ᜂ.ᜄ()) == -1)
						{
							num = 67;
							continue;
						}
						num17 += 10;
						num = 40;
						continue;
					}
					case 59:
						goto IL_029E;
					case 60:
					{
						int num11 = -num11;
						num = 42;
						continue;
					}
					case 61:
						if (this.ᜃ == 2)
						{
							num = 47;
							continue;
						}
						goto IL_0A91;
					case 62:
						if (num9 >= this.ᜈ + 1)
						{
							num = 17;
							continue;
						}
						array[num9] = 0;
						num9++;
						num = 71;
						continue;
					case 63:
						goto IL_0A12;
					case 64:
						goto IL_086A;
					case 65:
						goto IL_06DE;
					case 66:
					{
						if (this.ᜃ >= 10)
						{
							num = 73;
							continue;
						}
						int num17 = this.ᜃ;
						num = 44;
						continue;
					}
					case 67:
						return false;
					case 68:
					{
						int num11;
						int num18;
						if (num11 <= num18)
						{
							num = 37;
							continue;
						}
						goto IL_09EC;
					}
					case 69:
						if (this.ᜆ == 1)
						{
							num = 15;
							continue;
						}
						num = 5;
						continue;
					case 70:
						goto IL_0A12;
					case 71:
						goto IL_0705;
					case 72:
					{
						int num7;
						this.ᜊ[num7++] = (byte)(num3 >> num5 - 8);
						num5 -= 8;
						num = 9;
						continue;
					}
					case 73:
						num = 58;
						continue;
					case 74:
					{
						int num12;
						int num18;
						int num20;
						if ((num18 = num12 - num20) < 0)
						{
							num = 33;
							continue;
						}
						goto IL_04C3;
					}
					case 75:
						goto IL_01DD;
					case 76:
						goto IL_04FC;
					case 77:
						goto IL_08C0;
					case 78:
						goto IL_06DE;
					case 79:
						if (num10 >= this.ᜅ)
						{
							num = 53;
							continue;
						}
						num = 18;
						continue;
					case 80:
						goto IL_0705;
					case 81:
						goto IL_04C3;
					case 82:
					{
						int num7;
						this.ᜊ[num7++] = (byte)((num3 << 8 - num5) + (num4 & (ulong)((long)((1 << 8 - num5) - 1))));
						num = 43;
						continue;
					}
					case 83:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_04FC;
						default:
							if (false)
							{
							}
							goto IL_064F;
						}
						break;
					}
					break;
					IL_01DD:
					num = 25;
					continue;
					IL_0287:
					num10++;
					num = 65;
					continue;
					IL_029E:
					num = 61;
					continue;
					IL_0305:
					array[num10] = (byte)(((ulong)array[num10] + (num4 >> num6 - this.ᜆ)) & num2);
					num6 -= this.ᜆ;
					num3 = (num3 << this.ᜆ) | (ulong)array[num10];
					num5 += this.ᜆ;
					num = 14;
					continue;
					IL_0396:
					num = 68;
					continue;
					IL_04FC:
					goto IL_0396;
					IL_04C3:
					num = 35;
					continue;
					IL_0501:
					num = 36;
					continue;
					IL_064F:
					this.ᜊ[num9] = (byte)num15;
					num = 32;
					continue;
					IL_06DE:
					num = 79;
					continue;
					IL_0705:
					num = 62;
					continue;
					IL_0787:
					num = 38;
					continue;
					IL_07B3:
					num9 = 0;
					num = 80;
					continue;
					IL_07C7:
					num = 74;
					continue;
					IL_0896:
					num = 1;
					continue;
					IL_08C0:
					num = 34;
					continue;
					IL_0979:
					num = 24;
					continue;
					IL_09EC:
					num = 11;
					continue;
					IL_0A12:
					num9++;
					num = 19;
				}
			}
			return false;
			IL_07FD:
			IL_086A:
			IL_0A77:
			IL_0A91:
			this.ᜋ = this.ᜈ;
			return true;
		}
	}

	// Token: 0x0400211C RID: 8476
	public const int ᜀ = -1;

	// Token: 0x0400211D RID: 8477
	public const int ᜁ = 32;

	// Token: 0x0400211E RID: 8478
	private sprᨅ ᜂ;

	// Token: 0x0400211F RID: 8479
	private int ᜃ;

	// Token: 0x04002120 RID: 8480
	private int ᜄ;

	// Token: 0x04002121 RID: 8481
	private int ᜅ;

	// Token: 0x04002122 RID: 8482
	private int ᜆ;

	// Token: 0x04002123 RID: 8483
	private int ᜇ;

	// Token: 0x04002124 RID: 8484
	private int ᜈ;

	// Token: 0x04002125 RID: 8485
	private int ᜉ;

	// Token: 0x04002126 RID: 8486
	private byte[] ᜊ;

	// Token: 0x04002127 RID: 8487
	private int ᜋ;
}
