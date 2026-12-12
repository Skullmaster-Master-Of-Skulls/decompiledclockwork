using System;
using Spire.Pdf.Actions;

// Token: 0x020006AD RID: 1709
internal class sprᨔ
{
	// Token: 0x060031F8 RID: 12792 RVA: 0x002923A0 File Offset: 0x002913A0
	public sprᨔ(spr\u21F6 A_0, int A_1, int A_2, int A_3)
	{
		this.ᜇ = A_0;
		this.ᜄ = A_2;
		this.ᜆ = A_3;
		this.ᜀ = new short[A_1];
		this.ᜃ = new int[A_3];
	}

	// Token: 0x060031F9 RID: 12793 RVA: 0x002923E4 File Offset: 0x002913E4
	public void ᜂ()
	{
		for (;;)
		{
			IL_0018:
			int num = 0;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0051;
				case 1:
					goto IL_0036;
				case 2:
					if (true)
					{
					}
					goto IL_0036;
				case 3:
					if (num >= this.ᜀ.Length)
					{
						num2 = 0;
						continue;
					}
					this.ᜀ[num] = 0;
					num++;
					num2 = 1;
					continue;
				}
				goto IL_0018;
				IL_0036:
				num2 = 3;
			}
			IL_0051:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0067;
			}
		}
		IL_0067:
		if (false)
		{
		}
		this.ᜁ = null;
		this.ᜂ = null;
	}

	// Token: 0x060031FA RID: 12794 RVA: 0x00292488 File Offset: 0x00291488
	public void ᜀ(int A_0)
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
		this.ᜇ.ᜁ((int)this.ᜁ[A_0] & 65535, (int)this.ᜂ[A_0]);
	}

	// Token: 0x060031FB RID: 12795 RVA: 0x002924E4 File Offset: 0x002914E4
	public void ᜇ()
	{
		for (;;)
		{
			IL_0018:
			int num = 0;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0049;
				case 1:
					goto IL_002E;
				case 2:
					goto IL_002E;
				case 3:
					if (num >= this.ᜀ.Length)
					{
						num2 = 0;
						continue;
					}
					if (true)
					{
					}
					num++;
					num2 = 1;
					continue;
				}
				goto IL_0018;
				IL_002E:
				num2 = 3;
			}
			IL_0049:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_005F;
			}
		}
		IL_005F:
		if (false)
		{
		}
	}

	// Token: 0x060031FC RID: 12796 RVA: 0x00292570 File Offset: 0x00291570
	public void ᜀ(short[] A_0, byte[] A_1)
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
		this.ᜁ = (short[])A_0.Clone();
		this.ᜂ = (byte[])A_1.Clone();
	}

	// Token: 0x060031FD RID: 12797 RVA: 0x002925D0 File Offset: 0x002915D0
	public void ᜅ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int[] array = new int[this.ᜆ];
				this.ᜁ = new short[this.ᜅ];
				int num = 0;
				int num2 = 0;
				int num3 = 8;
				for (;;)
				{
					int num5;
					switch (num3)
					{
					case 0:
					{
						int num4;
						if (num4 > 0)
						{
							num3 = 10;
							continue;
						}
						goto IL_0156;
					}
					case 1:
					{
						if (num5 >= this.ᜅ)
						{
							num3 = 6;
							continue;
						}
						int num4 = (int)this.ᜂ[num5];
						num3 = 0;
						continue;
					}
					case 2:
						goto IL_00DF;
					case 3:
						goto IL_0156;
					case 4:
						num5 = 0;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00EB;
						default:
							if (false)
							{
							}
							num3 = 5;
							continue;
						}
						break;
					case 5:
						goto IL_0102;
					case 6:
						return;
					case 7:
						goto IL_00EB;
					case 8:
						goto IL_00DF;
					case 9:
						goto IL_0102;
					case 10:
					{
						int num4;
						this.ᜁ[num5] = sprᥓ.ᜀ(array[num4 - 1]);
						array[num4 - 1] += 1 << 16 - num4;
						num3 = 3;
						continue;
					}
					}
					break;
					IL_00DF:
					num3 = 7;
					continue;
					IL_00EB:
					if (num2 >= this.ᜆ)
					{
						num3 = 4;
						continue;
					}
					array[num2] = num;
					num += this.ᜃ[num2] << 15 - num2;
					num2++;
					if (true)
					{
					}
					num3 = 2;
					continue;
					IL_0102:
					num3 = 1;
					continue;
					IL_0156:
					num5++;
					num3 = 9;
				}
			}
			return;
		}
	}

	// Token: 0x060031FE RID: 12798 RVA: 0x00292780 File Offset: 0x00291780
	private void ᜀ(int[] A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜂ = new byte[this.ᜀ.Length];
				int num = A_0.Length / 2;
				int num2 = (num + 1) / 2;
				int num3 = 0;
				int num4 = 0;
				int num5 = 11;
				for (;;)
				{
					int num6;
					int[] array;
					int num7;
					int num9;
					int num13;
					switch (num5)
					{
					case 0:
						if (num6 > this.ᜆ)
						{
							num5 = 22;
							continue;
						}
						goto IL_02D0;
					case 1:
						num6 = array[num7] + 1;
						num5 = 0;
						continue;
					case 2:
						goto IL_02D0;
					case 3:
						goto IL_0416;
					case 4:
					{
						int num8;
						if (A_0[num8 + 1] == -1)
						{
							num5 = 29;
							continue;
						}
						goto IL_0255;
					}
					case 5:
						goto IL_03F4;
					case 6:
						if (num3 > 0)
						{
							num5 = 30;
							continue;
						}
						goto IL_00DE;
					case 7:
						if (this.ᜃ[--num9] != 0)
						{
							num5 = 3;
							continue;
						}
						goto IL_00FF;
					case 8:
						goto IL_0486;
					case 9:
						num5 = 20;
						continue;
					case 10:
						array = new int[num];
						array[num - 1] = 0;
						num7 = num - 1;
						num5 = 21;
						continue;
					case 11:
						goto IL_0486;
					case 12:
					{
						int num10;
						if (num10 <= 0)
						{
							num5 = 35;
							continue;
						}
						int num11;
						int num8 = 2 * A_0[num11++];
						num5 = 4;
						continue;
					}
					case 13:
					{
						this.ᜃ[this.ᜆ - 1] += num3;
						this.ᜃ[this.ᜆ - 2] -= num3;
						int num11 = 2 * num2;
						int num12 = this.ᜆ;
						num5 = 16;
						continue;
					}
					case 14:
						if (num4 >= this.ᜆ)
						{
							num5 = 10;
							continue;
						}
						this.ᜃ[num4] = 0;
						num4++;
						num5 = 8;
						continue;
					case 15:
						goto IL_00DE;
					case 16:
						goto IL_0277;
					case 17:
					{
						if (A_0[num13] != -1)
						{
							num5 = 1;
							continue;
						}
						int num14 = array[num7];
						this.ᜃ[num14 - 1]++;
						this.ᜂ[A_0[num13 - 1]] = (byte)array[num7];
						num5 = 19;
						continue;
					}
					case 18:
						goto IL_0277;
					case 19:
						goto IL_029B;
					case 20:
						if (num3 == 0)
						{
							num5 = 32;
							continue;
						}
						if (true)
						{
						}
						num9 = this.ᜆ - 1;
						num5 = 24;
						continue;
					case 21:
						goto IL_03F4;
					case 22:
						num6 = this.ᜆ;
						num3++;
						num5 = 2;
						continue;
					case 23:
						if (num9 >= this.ᜆ - 1)
						{
							num5 = 15;
							continue;
						}
						goto IL_0416;
					case 24:
						goto IL_00FF;
					case 25:
						if (num7 < 0)
						{
							num5 = 9;
							continue;
						}
						num13 = 2 * num7 + 1;
						num5 = 17;
						continue;
					case 26:
					{
						int num12;
						if (num12 == 0)
						{
							num5 = 27;
							continue;
						}
						int num10 = this.ᜃ[num12 - 1];
						num5 = 33;
						continue;
					}
					case 27:
						return;
					case 28:
						if (num3 <= 0)
						{
							num5 = 13;
							continue;
						}
						goto IL_00FF;
					case 29:
					{
						int num8;
						int num12;
						this.ᜂ[A_0[num8]] = (byte)num12;
						int num10;
						num10--;
						num5 = 34;
						continue;
					}
					case 30:
						num5 = 23;
						continue;
					case 31:
						IL_02F3:
						goto IL_029B;
					case 32:
						return;
					case 33:
						goto IL_0255;
					case 34:
						goto IL_0255;
					case 35:
					{
						int num12;
						num12--;
						num5 = 18;
						continue;
					}
					}
					break;
					IL_00DE:
					num5 = 28;
					continue;
					IL_00FF:
					num5 = 7;
					continue;
					IL_0255:
					num5 = 12;
					continue;
					IL_0277:
					num5 = 26;
					continue;
					IL_029B:
					num7--;
					num5 = 5;
					continue;
					IL_0486:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02F3;
					default:
						if (false)
						{
						}
						num5 = 14;
						continue;
					}
					IL_02D0:
					array[A_0[num13 - 1]] = (array[A_0[num13]] = num6);
					num5 = 31;
					continue;
					IL_03F4:
					num5 = 25;
					continue;
					IL_0416:
					this.ᜃ[num9]--;
					this.ᜃ[++num9]++;
					num3 -= 1 << this.ᜆ - 1 - num9;
					num5 = 6;
				}
			}
			return;
		}
	}

	// Token: 0x060031FF RID: 12799 RVA: 0x00292C78 File Offset: 0x00291C78
	public void ᜁ()
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			int[] array3;
			for (;;)
			{
				int num2 = this.ᜀ.Length;
				int[] array = new int[num2];
				int num3 = 0;
				int num4 = 0;
				int num5 = 0;
				int num6 = 27;
				for (;;)
				{
					int num7;
					int[] array2;
					int num9;
					int num12;
					int num14;
					int num17;
					switch (num6)
					{
					case 0:
						goto IL_0152;
					case 1:
						goto IL_04A7;
					case 2:
						goto IL_034D;
					case 3:
						goto IL_01CF;
					case 4:
						if (num7 >= num3)
						{
							num6 = 54;
							continue;
						}
						num6 = 32;
						continue;
					case 5:
						num6 = 8;
						continue;
					case 6:
						if (array2[array[num7]] > array2[array[num7 + 1]])
						{
							num6 = 33;
							continue;
						}
						goto IL_0482;
					case 7:
					{
						this.ᜅ = Math.Max(num4 + 1, this.ᜄ);
						int num8 = num3;
						num9 = num8;
						array3 = new int[4 * num3 - 2];
						array2 = new int[2 * num3 - 1];
						int num10 = 0;
						num6 = 43;
						continue;
					}
					case 8:
					{
						int num11;
						int num13;
						if ((int)this.ᜀ[array[num11 = (num12 - 1) / 2]] <= num13)
						{
							num6 = 20;
							continue;
						}
						array[num12] = array[num11];
						num12 = num11;
						num6 = 40;
						continue;
					}
					case 9:
						goto IL_0431;
					case 10:
						if ((num7 = num14) > 0)
						{
							num6 = 18;
							continue;
						}
						goto IL_05F5;
					case 11:
						num6 = 1;
						continue;
					case 12:
						goto IL_05AC;
					case 13:
						if (array[0] != array3.Length / 2 - 1)
						{
							num6 = 36;
							continue;
						}
						goto IL_0703;
					case 14:
						if (num7 + 1 < num3)
						{
							num6 = 48;
							continue;
						}
						goto IL_0482;
					case 15:
						num6 = 35;
						continue;
					case 16:
					{
						if (num5 >= num2)
						{
							num6 = 11;
							continue;
						}
						int num13 = (int)this.ᜀ[num5];
						num6 = 46;
						continue;
					}
					case 17:
						if (array2[array[num7]] > array2[array[num7 + 1]])
						{
							num6 = 49;
							continue;
						}
						goto IL_0275;
					case 18:
						num6 = 45;
						continue;
					case 19:
						goto IL_036F;
					case 20:
						goto IL_0468;
					case 21:
						num6 = 13;
						continue;
					case 22:
						goto IL_05F5;
					case 23:
						goto IL_0482;
					case 24:
					{
						if (true)
						{
						}
						int num10;
						if (num10 >= num3)
						{
							num6 = 41;
							continue;
						}
						int num15 = array[num10];
						int num16 = 2 * num10;
						array3[num16] = num15;
						array3[num16 + 1] = -1;
						array2[num10] = (int)this.ᜀ[num15] << 8;
						array[num10] = num10;
						num10++;
						num6 = 38;
						continue;
					}
					case 25:
						num6 = 17;
						continue;
					case 26:
						if (num12 > 0)
						{
							num6 = 5;
							continue;
						}
						goto IL_0468;
					case 27:
						goto IL_034D;
					case 28:
						num12 = num3++;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0561;
						default:
							if (false)
							{
							}
							num6 = 50;
							continue;
						}
						break;
					case 29:
						if (num7 >= num3)
						{
							num6 = 42;
							continue;
						}
						num6 = 14;
						continue;
					case 30:
						goto IL_04A7;
					case 31:
						goto IL_0431;
					case 32:
						if (num7 + 1 < num3)
						{
							num6 = 25;
							continue;
						}
						goto IL_0275;
					case 33:
						num7++;
						num6 = 23;
						continue;
					case 34:
						if (num3 <= 1)
						{
							num6 = 21;
							continue;
						}
						goto IL_0405;
					case 35:
						if (array2[array[num14 = (num7 - 1) / 2]] <= num17)
						{
							num6 = 3;
							continue;
						}
						goto IL_0561;
					case 36:
						goto IL_0683;
					case 37:
						goto IL_05AC;
					case 38:
						goto IL_02F4;
					case 39:
						if ((num7 = num14) > 0)
						{
							num6 = 15;
							continue;
						}
						goto IL_01CF;
					case 40:
						goto IL_061C;
					case 41:
						goto IL_0405;
					case 42:
						num6 = 51;
						continue;
					case 43:
						goto IL_02F4;
					case 44:
						goto IL_0275;
					case 45:
						if (array2[array[num14 = (num7 - 1) / 2]] <= num17)
						{
							num6 = 22;
							continue;
						}
						array[num7] = array[num14];
						num6 = 55;
						continue;
					case 46:
					{
						int num13;
						if (num13 != 0)
						{
							num6 = 28;
							continue;
						}
						goto IL_036F;
					}
					case 47:
						goto IL_0152;
					case 48:
						num6 = 6;
						continue;
					case 49:
						num7++;
						num6 = 44;
						continue;
					case 50:
						goto IL_061C;
					case 51:
						goto IL_02B8;
					case 52:
						if (num3 >= 2)
						{
							num6 = 7;
							continue;
						}
						num6 = 53;
						continue;
					case 53:
						array[num3++] = ((num4 < 2) ? (++num4) : 0);
						num6 = 30;
						continue;
					case 54:
						num6 = 9;
						continue;
					case 55:
						goto IL_02B8;
					}
					break;
					IL_0152:
					num6 = 4;
					continue;
					IL_01CF:
					int num18;
					array[num7] = num18;
					int num19 = array[0];
					num18 = num9++;
					int num20;
					array3[2 * num18] = num20;
					array3[2 * num18 + 1] = num19;
					int num21 = Math.Min(array2[num20] & 255, array2[num19] & 255);
					num17 = (array2[num18] = array2[num20] + array2[num19] - num21 + 1);
					num14 = 0;
					num7 = 1;
					num6 = 37;
					continue;
					IL_0275:
					array[num14] = array[num7];
					num14 = num7;
					num7 = num14 * 2 + 1;
					num6 = 0;
					continue;
					IL_02B8:
					num6 = 10;
					continue;
					IL_02F4:
					num6 = 24;
					continue;
					IL_034D:
					num6 = 16;
					continue;
					IL_036F:
					num5++;
					num6 = 2;
					continue;
					IL_0405:
					num20 = array[0];
					num18 = array[--num3];
					num17 = array2[num18];
					num14 = 0;
					num7 = 1;
					num6 = 47;
					continue;
					IL_0431:
					num6 = 39;
					continue;
					IL_0468:
					array[num12] = num5;
					num4 = num5;
					num6 = 19;
					continue;
					IL_0482:
					array[num14] = array[num7];
					num14 = num7;
					num7 = num14 * 2 + 1;
					num6 = 12;
					continue;
					IL_04A7:
					num6 = 52;
					continue;
					IL_0561:
					array[num7] = array[num14];
					num6 = 31;
					continue;
					IL_05AC:
					num6 = 29;
					continue;
					IL_05F5:
					array[num7] = num18;
					num6 = 34;
					continue;
					IL_061C:
					num6 = 26;
				}
			}
			IL_0683:
			throw new ApplicationException(PdfNamedAction.b("쎊\ue88c\uee8e\ue190뎒ﲔ練\uef98漢\uef9c\uf69e삠춢톤螦\udfa8슪슬쎮킰잲킴펶", num));
			IL_0703:
			this.ᜀ(array3);
			return;
		}
		}
	}

	// Token: 0x06003200 RID: 12800 RVA: 0x00293390 File Offset: 0x00292390
	public int ᜄ()
	{
		int num;
		for (;;)
		{
			IL_0034:
			num = 0;
			int num2 = 0;
			int num3 = 1;
			for (;;)
			{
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
						return num;
					case 1:
						goto IL_0042;
					case 2:
						if (true)
						{
						}
						if (num2 >= this.ᜀ.Length)
						{
							num3 = 0;
							continue;
						}
						num += (int)(this.ᜀ[num2] * (short)this.ᜂ[num2]);
						num2++;
						goto IL_0089;
					case 3:
						goto IL_0042;
					}
					goto IL_0034;
					IL_0042:
					num3 = 2;
					continue;
				}
				IL_0089:
				num3 = 3;
			}
		}
		return num;
	}

	// Token: 0x06003201 RID: 12801 RVA: 0x00293434 File Offset: 0x00292434
	public void ᜁ(sprᨔ A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = -1;
				int num2 = 0;
				int num3 = 21;
				for (;;)
				{
					int num7;
					switch (num3)
					{
					case 0:
					{
						short[] array = A_0.ᜀ;
						int num4 = 17;
						array[num4] += 1;
						if (true)
						{
						}
						num3 = 10;
						continue;
					}
					case 1:
					{
						short[] array2 = A_0.ᜀ;
						int num5 = num;
						int num6;
						array2[num5] += (short)num6;
						num3 = 23;
						continue;
					}
					case 2:
						return;
					case 3:
						goto IL_02E3;
					case 4:
					{
						if (num2 >= this.ᜅ)
						{
							num3 = 2;
							continue;
						}
						int num6 = 1;
						num7 = (int)this.ᜂ[num2];
						num3 = 20;
						continue;
					}
					case 5:
						goto IL_00BE;
					case 6:
						if (num2 < this.ᜅ)
						{
							num3 = 17;
							continue;
						}
						goto IL_00BE;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0180;
						default:
							if (false)
							{
							}
							goto IL_02CC;
						}
						break;
					case 8:
						if (num != num7)
						{
							num3 = 12;
							continue;
						}
						goto IL_02CC;
					case 9:
					{
						int num6;
						int num8;
						if (++num6 < num8)
						{
							num3 = 24;
							continue;
						}
						goto IL_00BE;
					}
					case 10:
						goto IL_01A3;
					case 11:
					{
						int num6;
						if (num6 <= 10)
						{
							num3 = 0;
							continue;
						}
						short[] array3 = A_0.ᜀ;
						int num9 = 18;
						array3[num9] += 1;
						num3 = 18;
						continue;
					}
					case 12:
					{
						short[] array4 = A_0.ᜀ;
						int num10 = num7;
						array4[num10] += 1;
						int num6 = 0;
						num3 = 25;
						continue;
					}
					case 13:
					{
						int num8 = 138;
						int num11 = 3;
						num3 = 7;
						continue;
					}
					case 14:
						if (num != (int)this.ᜂ[num2])
						{
							num3 = 5;
							continue;
						}
						num2++;
						num3 = 9;
						continue;
					case 15:
					{
						int num6;
						int num11;
						if (num6 < num11)
						{
							num3 = 1;
							continue;
						}
						goto IL_0180;
					}
					case 16:
						if (num != 0)
						{
							num3 = 22;
							continue;
						}
						num3 = 11;
						continue;
					case 17:
						num3 = 14;
						continue;
					case 18:
						goto IL_01A3;
					case 19:
						goto IL_01A3;
					case 20:
					{
						if (num7 == 0)
						{
							num3 = 13;
							continue;
						}
						int num8 = 6;
						int num11 = 3;
						num3 = 8;
						continue;
					}
					case 21:
						goto IL_01A3;
					case 22:
					{
						short[] array5 = A_0.ᜀ;
						int num12 = 16;
						array5[num12] += 1;
						num3 = 19;
						continue;
					}
					case 23:
						goto IL_01A3;
					case 24:
						goto IL_02E3;
					case 25:
						goto IL_02CC;
					}
					break;
					IL_00BE:
					num3 = 15;
					continue;
					IL_0180:
					num3 = 16;
					continue;
					IL_01A3:
					num3 = 4;
					continue;
					IL_02CC:
					num = num7;
					num2++;
					num3 = 3;
					continue;
					IL_02E3:
					num3 = 6;
				}
			}
			return;
		}
	}

	// Token: 0x06003202 RID: 12802 RVA: 0x0029377C File Offset: 0x0029277C
	public void ᜀ(sprᨔ A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = -1;
				int num2 = 0;
				int num3 = 23;
				for (;;)
				{
					int num6;
					switch (num3)
					{
					case 0:
					{
						if (true)
						{
						}
						A_0.ᜀ(16);
						int num4;
						this.ᜇ.ᜁ(num4 - 3, 2);
						num3 = 18;
						continue;
					}
					case 1:
						goto IL_0185;
					case 2:
					{
						int num4;
						int num5;
						if (num4 < num5)
						{
							num3 = 17;
							continue;
						}
						num3 = 10;
						continue;
					}
					case 3:
					{
						int num4;
						if (num4 <= 10)
						{
							num3 = 27;
							continue;
						}
						A_0.ᜀ(18);
						this.ᜇ.ᜁ(num4 - 11, 7);
						num3 = 12;
						continue;
					}
					case 4:
					{
						int num4;
						if (num4-- <= 0)
						{
							num3 = 15;
							continue;
						}
						A_0.ᜀ(num);
						num3 = 22;
						continue;
					}
					case 5:
						goto IL_01EB;
					case 6:
						return;
					case 7:
						if (num2 < this.ᜅ)
						{
							num3 = 24;
							continue;
						}
						goto IL_030C;
					case 8:
						goto IL_030C;
					case 9:
					{
						A_0.ᜀ(num6);
						int num4 = 0;
						num3 = 1;
						continue;
					}
					case 10:
						if (num != 0)
						{
							num3 = 0;
							continue;
						}
						num3 = 3;
						continue;
					case 11:
						if (num != (int)this.ᜂ[num2])
						{
							num3 = 8;
							continue;
						}
						num2++;
						num3 = 26;
						continue;
					case 12:
						goto IL_01C1;
					case 13:
						goto IL_01C1;
					case 14:
						goto IL_01C1;
					case 15:
						num3 = 13;
						continue;
					case 16:
						goto IL_02DA;
					case 17:
						num3 = 16;
						continue;
					case 18:
						goto IL_01C1;
					case 19:
						if (num != num6)
						{
							num3 = 9;
							continue;
						}
						goto IL_0185;
					case 20:
					{
						if (num6 == 0)
						{
							num3 = 28;
							continue;
						}
						int num7 = 6;
						int num5 = 3;
						num3 = 19;
						continue;
					}
					case 21:
						goto IL_01EB;
					case 22:
						goto IL_02DA;
					case 23:
						goto IL_01C1;
					case 24:
						num3 = 11;
						continue;
					case 25:
						goto IL_0185;
					case 26:
					{
						int num4;
						int num7;
						if (++num4 < num7)
						{
							num3 = 21;
							continue;
						}
						goto IL_030C;
					}
					case 27:
					{
						IL_0118:
						A_0.ᜀ(17);
						int num4;
						this.ᜇ.ᜁ(num4 - 3, 3);
						num3 = 14;
						continue;
					}
					case 28:
					{
						int num7 = 138;
						int num5 = 3;
						num3 = 25;
						continue;
					}
					case 29:
					{
						if (num2 >= this.ᜅ)
						{
							num3 = 6;
							continue;
						}
						int num4 = 1;
						num6 = (int)this.ᜂ[num2];
						num3 = 20;
						continue;
					}
					}
					break;
					IL_030C:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0118;
					default:
						if (false)
						{
						}
						num3 = 2;
						continue;
					}
					IL_0185:
					num = num6;
					num2++;
					num3 = 5;
					continue;
					IL_01C1:
					num3 = 29;
					continue;
					IL_01EB:
					num3 = 7;
					continue;
					IL_02DA:
					num3 = 4;
				}
			}
			return;
		}
	}

	// Token: 0x06003203 RID: 12803 RVA: 0x00293AD8 File Offset: 0x00292AD8
	public int ᜆ()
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
		return this.ᜅ;
	}

	// Token: 0x06003204 RID: 12804 RVA: 0x00293B1C File Offset: 0x00292B1C
	public byte[] ᜃ()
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
		return this.ᜂ;
	}

	// Token: 0x06003205 RID: 12805 RVA: 0x00293B60 File Offset: 0x00292B60
	public short[] ᜀ()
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
		return this.ᜀ;
	}

	// Token: 0x04002785 RID: 10117
	private short[] ᜀ;

	// Token: 0x04002786 RID: 10118
	private short[] ᜁ;

	// Token: 0x04002787 RID: 10119
	private byte[] ᜂ;

	// Token: 0x04002788 RID: 10120
	private int[] ᜃ;

	// Token: 0x04002789 RID: 10121
	private int ᜄ;

	// Token: 0x0400278A RID: 10122
	private int ᜅ;

	// Token: 0x0400278B RID: 10123
	private int ᜆ;

	// Token: 0x0400278C RID: 10124
	private spr\u21F6 ᜇ;
}
