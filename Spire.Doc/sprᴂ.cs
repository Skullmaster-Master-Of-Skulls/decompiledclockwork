using System;
using Spire.CompoundFile.Doc;

// Token: 0x020002FD RID: 765
internal class sprᴂ
{
	// Token: 0x060029B7 RID: 10679 RVA: 0x00299EA8 File Offset: 0x00298EA8
	public sprᴂ(spr\u234C A_0, int A_1, int A_2, int A_3)
	{
		this.ᜇ = A_0;
		this.ᜄ = A_2;
		this.ᜆ = A_3;
		this.ᜀ = new short[A_1];
		this.ᜃ = new int[A_3];
	}

	// Token: 0x060029B8 RID: 10680 RVA: 0x00299EEC File Offset: 0x00298EEC
	public void ᜂ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_007C:
			num = 2;
			break;
		default:
			if (false)
			{
			}
			goto IL_003E;
		}
		int num2;
		for (;;)
		{
			IL_0028:
			switch (num)
			{
			case 0:
				goto IL_006D;
			case 1:
				if (num2 >= this.ᜀ.Length)
				{
					num = 0;
					continue;
				}
				goto IL_006F;
			case 2:
				goto IL_0052;
			case 3:
				goto IL_0052;
			}
			goto IL_003E;
			IL_0052:
			num = 1;
		}
		IL_006D:
		this.ᜁ = null;
		this.ᜂ = null;
		return;
		IL_006F:
		this.ᜀ[num2] = 0;
		num2++;
		goto IL_007C;
		IL_003E:
		if (true)
		{
		}
		num2 = 0;
		num = 3;
		goto IL_0028;
	}

	// Token: 0x060029B9 RID: 10681 RVA: 0x00299F90 File Offset: 0x00298F90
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

	// Token: 0x060029BA RID: 10682 RVA: 0x00299FEC File Offset: 0x00298FEC
	public void ᜇ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0073:
			num = 3;
			break;
		default:
			if (false)
			{
			}
			goto IL_003E;
		}
		int num2;
		for (;;)
		{
			IL_0028:
			switch (num)
			{
			case 0:
				goto IL_004A;
			case 1:
				if (num2 >= this.ᜀ.Length)
				{
					num = 2;
					continue;
				}
				goto IL_0067;
			case 2:
				return;
			case 3:
				goto IL_004A;
			}
			goto IL_003E;
			IL_004A:
			num = 1;
		}
		return;
		IL_0067:
		if (true)
		{
		}
		num2++;
		goto IL_0073;
		IL_003E:
		num2 = 0;
		num = 0;
		goto IL_0028;
	}

	// Token: 0x060029BB RID: 10683 RVA: 0x0029A078 File Offset: 0x00299078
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

	// Token: 0x060029BC RID: 10684 RVA: 0x0029A0D8 File Offset: 0x002990D8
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
				int num3 = 10;
				for (;;)
				{
					int num4;
					int num5;
					switch (num3)
					{
					case 0:
						goto IL_012E;
					case 1:
						goto IL_00D6;
					case 2:
						return;
					case 3:
						goto IL_0185;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00D6;
						default:
							if (false)
							{
							}
							this.ᜁ[num4] = sprᣬ.ᜀ(array[num5 - 1]);
							array[num5 - 1] += 1 << 16 - num5;
							num3 = 3;
							continue;
						}
						break;
					case 5:
						if (num4 >= this.ᜅ)
						{
							if (true)
							{
							}
							num3 = 2;
							continue;
						}
						num5 = (int)this.ᜂ[num4];
						num3 = 1;
						continue;
					case 6:
						if (num2 >= this.ᜆ)
						{
							num3 = 8;
							continue;
						}
						array[num2] = num;
						num += this.ᜃ[num2] << 15 - num2;
						num2++;
						num3 = 9;
						continue;
					case 7:
						goto IL_012E;
					case 8:
						num4 = 0;
						num3 = 0;
						continue;
					case 9:
						goto IL_010B;
					case 10:
						goto IL_010B;
					}
					break;
					IL_00D6:
					if (num5 > 0)
					{
						num3 = 4;
						continue;
					}
					goto IL_0185;
					IL_010B:
					num3 = 6;
					continue;
					IL_012E:
					num3 = 5;
					continue;
					IL_0185:
					num4++;
					num3 = 7;
				}
			}
			return;
		}
	}

	// Token: 0x060029BD RID: 10685 RVA: 0x0029A28C File Offset: 0x0029928C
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
				int num5 = 4;
				for (;;)
				{
					int num6;
					int num7;
					int num9;
					int num10;
					int[] array;
					int num12;
					int num14;
					switch (num5)
					{
					case 0:
						goto IL_029F;
					case 1:
						goto IL_029F;
					case 2:
						if (A_0[num6 + 1] == -1)
						{
							num5 = 28;
							continue;
						}
						goto IL_027A;
					case 3:
						goto IL_00DE;
					case 4:
						goto IL_04A4;
					case 5:
						goto IL_027A;
					case 6:
						num7 = this.ᜆ;
						num3++;
						num5 = 11;
						continue;
					case 7:
					{
						int num8;
						num8--;
						num5 = 1;
						continue;
					}
					case 8:
						if (this.ᜃ[--num9] != 0)
						{
							num5 = 25;
							continue;
						}
						goto IL_00FF;
					case 9:
					{
						if (A_0[num10] != -1)
						{
							num5 = 21;
							continue;
						}
						int num11 = array[num12];
						this.ᜃ[num11 - 1]++;
						this.ᜂ[A_0[num10 - 1]] = (byte)array[num12];
						num5 = 19;
						continue;
					}
					case 10:
						return;
					case 11:
						goto IL_02F8;
					case 12:
						if (num12 < 0)
						{
							num5 = 26;
							continue;
						}
						num10 = 2 * num12 + 1;
						num5 = 9;
						continue;
					case 13:
						goto IL_027A;
					case 14:
						if (num7 > this.ᜆ)
						{
							num5 = 6;
							continue;
						}
						goto IL_02F8;
					case 15:
						if (num4 >= this.ᜆ)
						{
							num5 = 34;
							continue;
						}
						this.ᜃ[num4] = 0;
						num4++;
						num5 = 35;
						continue;
					case 16:
						num5 = 20;
						continue;
					case 17:
						if (num3 <= 0)
						{
							num5 = 22;
							continue;
						}
						goto IL_00FF;
					case 18:
					{
						int num8;
						if (num8 == 0)
						{
							num5 = 10;
							continue;
						}
						int num13 = this.ᜃ[num8 - 1];
						num5 = 5;
						continue;
					}
					case 19:
						goto IL_02C3;
					case 20:
						if (num9 >= this.ᜆ - 1)
						{
							num5 = 3;
							continue;
						}
						goto IL_0434;
					case 21:
						num7 = array[num12] + 1;
						num5 = 14;
						continue;
					case 22:
					{
						this.ᜃ[this.ᜆ - 1] += num3;
						this.ᜃ[this.ᜆ - 2] -= num3;
						num14 = 2 * num2;
						int num8 = this.ᜆ;
						num5 = 0;
						continue;
					}
					case 23:
						goto IL_00FF;
					case 24:
						goto IL_0412;
					case 25:
						goto IL_0434;
					case 26:
						num5 = 30;
						continue;
					case 27:
						if (num3 > 0)
						{
							num5 = 16;
							continue;
						}
						goto IL_00DE;
					case 28:
					{
						int num8;
						this.ᜂ[A_0[num6]] = (byte)num8;
						int num13;
						num13--;
						num5 = 13;
						continue;
					}
					case 29:
					{
						int num13;
						if (num13 <= 0)
						{
							num5 = 7;
							continue;
						}
						goto IL_0390;
					}
					case 30:
						if (num3 == 0)
						{
							num5 = 32;
							continue;
						}
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0390;
						default:
							if (false)
							{
							}
							num9 = this.ᜆ - 1;
							num5 = 23;
							continue;
						}
						break;
					case 31:
						goto IL_0412;
					case 32:
						return;
					case 33:
						goto IL_02C3;
					case 34:
						array = new int[num];
						array[num - 1] = 0;
						num12 = num - 1;
						num5 = 24;
						continue;
					case 35:
						goto IL_04A4;
					}
					break;
					IL_00DE:
					num5 = 17;
					continue;
					IL_00FF:
					num5 = 8;
					continue;
					IL_027A:
					num5 = 29;
					continue;
					IL_029F:
					num5 = 18;
					continue;
					IL_02C3:
					num12--;
					num5 = 31;
					continue;
					IL_02F8:
					array[A_0[num10 - 1]] = (array[A_0[num10]] = num7);
					num5 = 33;
					continue;
					IL_0390:
					num6 = 2 * A_0[num14++];
					num5 = 2;
					continue;
					IL_0412:
					num5 = 12;
					continue;
					IL_0434:
					this.ᜃ[num9]--;
					this.ᜃ[++num9]++;
					num3 -= 1 << this.ᜆ - 1 - num9;
					num5 = 27;
					continue;
					IL_04A4:
					num5 = 15;
				}
			}
			return;
		}
	}

	// Token: 0x060029BE RID: 10686 RVA: 0x0029A790 File Offset: 0x00299790
	public void ᜁ()
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int[] array2;
			for (;;)
			{
				int num2 = this.ᜀ.Length;
				int[] array = new int[num2];
				int num3 = 0;
				int num4 = 0;
				int num5 = 0;
				int num6 = 31;
				for (;;)
				{
					int num7;
					int num8;
					int[] array3;
					int num15;
					int num16;
					int num17;
					switch (num6)
					{
					case 0:
						goto IL_0683;
					case 1:
						if (num7 > 0)
						{
							num6 = 3;
							continue;
						}
						goto IL_0472;
					case 2:
						if (num3 <= 1)
						{
							num6 = 22;
							continue;
						}
						goto IL_040F;
					case 3:
						num6 = 34;
						continue;
					case 4:
						num8++;
						num6 = 50;
						continue;
					case 5:
						goto IL_040F;
					case 6:
						num6 = 42;
						continue;
					case 7:
					{
						if (true)
						{
						}
						int num9;
						if (num9 >= num3)
						{
							num6 = 5;
							continue;
						}
						int num10 = array[num9];
						int num11 = 2 * num9;
						array2[num11] = num10;
						array2[num11 + 1] = -1;
						array3[num9] = (int)this.ᜀ[num10] << 8;
						array[num9] = num9;
						num9++;
						num6 = 51;
						continue;
					}
					case 8:
						if (num3 >= 2)
						{
							num6 = 36;
							continue;
						}
						num6 = 24;
						continue;
					case 9:
						goto IL_0379;
					case 10:
						num6 = 21;
						continue;
					case 11:
						num6 = 23;
						continue;
					case 12:
						num8++;
						num6 = 49;
						continue;
					case 13:
						num6 = 28;
						continue;
					case 14:
						if (num8 >= num3)
						{
							num6 = 11;
							continue;
						}
						num6 = 52;
						continue;
					case 15:
					{
						if (num5 >= num2)
						{
							num6 = 10;
							continue;
						}
						int num12 = (int)this.ᜀ[num5];
						num6 = 18;
						continue;
					}
					case 16:
						goto IL_02F4;
					case 17:
						if (num8 + 1 < num3)
						{
							num6 = 40;
							continue;
						}
						goto IL_0275;
					case 18:
					{
						int num12;
						if (num12 != 0)
						{
							num6 = 37;
							continue;
						}
						goto IL_0379;
					}
					case 19:
						goto IL_05D9;
					case 20:
						num6 = 47;
						continue;
					case 21:
						goto IL_04B1;
					case 22:
						num6 = 32;
						continue;
					case 23:
						goto IL_02B8;
					case 24:
						array[num3++] = ((num4 < 2) ? (++num4) : 0);
						num6 = 55;
						continue;
					case 25:
						goto IL_0152;
					case 26:
						goto IL_0152;
					case 27:
						if (num8 >= num3)
						{
							num6 = 6;
							continue;
						}
						num6 = 17;
						continue;
					case 28:
						if (array3[array[num8]] > array3[array[num8 + 1]])
						{
							num6 = 12;
							continue;
						}
						goto IL_048C;
					case 29:
						goto IL_0590;
					case 30:
						goto IL_0590;
					case 31:
						goto IL_0357;
					case 32:
						if (array[0] != array2.Length / 2 - 1)
						{
							num6 = 0;
							continue;
						}
						goto IL_0703;
					case 33:
						goto IL_01CF;
					case 34:
					{
						int num12;
						int num13;
						if ((int)this.ᜀ[array[num13 = (num7 - 1) / 2]] <= num12)
						{
							num6 = 38;
							continue;
						}
						array[num7] = array[num13];
						num7 = num13;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0289;
						default:
							if (false)
							{
							}
							num6 = 35;
							continue;
						}
						break;
					}
					case 35:
						goto IL_0600;
					case 36:
					{
						this.ᜅ = Math.Max(num4 + 1, this.ᜄ);
						int num14 = num3;
						num15 = num14;
						array2 = new int[4 * num3 - 2];
						array3 = new int[2 * num3 - 1];
						int num9 = 0;
						num6 = 16;
						continue;
					}
					case 37:
						num7 = num3++;
						num6 = 41;
						continue;
					case 38:
						goto IL_0472;
					case 39:
						if ((num8 = num16) > 0)
						{
							num6 = 46;
							continue;
						}
						goto IL_01CF;
					case 40:
						num6 = 53;
						continue;
					case 41:
						goto IL_0600;
					case 42:
						goto IL_043B;
					case 43:
						if (array3[array[num16 = (num8 - 1) / 2]] <= num17)
						{
							num6 = 33;
							continue;
						}
						array[num8] = array[num16];
						num6 = 54;
						continue;
					case 44:
						goto IL_0357;
					case 45:
						if ((num8 = num16) > 0)
						{
							num6 = 20;
							continue;
						}
						goto IL_05D9;
					case 46:
						num6 = 43;
						continue;
					case 47:
						if (array3[array[num16 = (num8 - 1) / 2]] <= num17)
						{
							num6 = 19;
							continue;
						}
						array[num8] = array[num16];
						num6 = 48;
						continue;
					case 48:
						goto IL_02B8;
					case 49:
						goto IL_048C;
					case 50:
						goto IL_0275;
					case 51:
						goto IL_02F4;
					case 52:
						if (num8 + 1 < num3)
						{
							num6 = 13;
							continue;
						}
						goto IL_048C;
					case 53:
						if (array3[array[num8]] > array3[array[num8 + 1]])
						{
							num6 = 4;
							continue;
						}
						goto IL_0275;
					case 54:
						goto IL_043B;
					case 55:
						goto IL_04B1;
					}
					break;
					IL_0152:
					num6 = 27;
					continue;
					IL_01CF:
					int num18;
					array[num8] = num18;
					int num19 = array[0];
					num18 = num15++;
					int num20;
					array2[2 * num18] = num20;
					array2[2 * num18 + 1] = num19;
					int num21 = Math.Min(array3[num20] & 255, array3[num19] & 255);
					num17 = (array3[num18] = array3[num20] + array3[num19] - num21 + 1);
					num16 = 0;
					num8 = 1;
					num6 = 30;
					continue;
					IL_0289:
					num6 = 25;
					continue;
					IL_0275:
					array[num16] = array[num8];
					num16 = num8;
					num8 = num16 * 2 + 1;
					goto IL_0289;
					IL_02B8:
					num6 = 45;
					continue;
					IL_02F4:
					num6 = 7;
					continue;
					IL_0357:
					num6 = 15;
					continue;
					IL_0379:
					num5++;
					num6 = 44;
					continue;
					IL_040F:
					num20 = array[0];
					num18 = array[--num3];
					num17 = array3[num18];
					num16 = 0;
					num8 = 1;
					num6 = 26;
					continue;
					IL_043B:
					num6 = 39;
					continue;
					IL_0472:
					array[num7] = num5;
					num4 = num5;
					num6 = 9;
					continue;
					IL_048C:
					array[num16] = array[num8];
					num16 = num8;
					num8 = num16 * 2 + 1;
					num6 = 29;
					continue;
					IL_04B1:
					num6 = 8;
					continue;
					IL_0590:
					num6 = 14;
					continue;
					IL_05D9:
					array[num8] = num18;
					num6 = 2;
					continue;
					IL_0600:
					num6 = 1;
				}
			}
			IL_0683:
			throw new ApplicationException(ClipboardData.b("\u2e65൧୩ᱫ乭\u196fᱱɳ\u1775\u0a77፹ᵻၽ\uf47fꊁ\uf283\uef85\ue787\ue689\ued8b揄\uf58f\uf691", num));
			IL_0703:
			this.ᜀ(array2);
			return;
		}
		}
	}

	// Token: 0x060029BF RID: 10687 RVA: 0x0029AEA8 File Offset: 0x00299EA8
	public int ᜄ()
	{
		int num;
		for (;;)
		{
			num = 0;
			int num2 = 0;
			int num3 = 3;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					if (num2 >= this.ᜀ.Length)
					{
						num3 = 1;
						continue;
					}
					if (true)
					{
					}
					num += (int)(this.ᜀ[num2] * (short)this.ᜂ[num2]);
					num2++;
					num3 = 2;
					continue;
				case 1:
					return num;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						goto IL_0030;
					}
					break;
				case 3:
					goto IL_0030;
				}
				break;
				IL_0030:
				num3 = 0;
			}
		}
		return num;
	}

	// Token: 0x060029C0 RID: 10688 RVA: 0x0029AF4C File Offset: 0x00299F4C
	public void ᜁ(sprᴂ A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = -1;
				int num2 = 0;
				int num3 = 3;
				for (;;)
				{
					int num10;
					switch (num3)
					{
					case 0:
					{
						int num4;
						int num5;
						if (++num4 < num5)
						{
							num3 = 23;
							continue;
						}
						goto IL_00BE;
					}
					case 1:
						goto IL_017D;
					case 2:
						if (num != 0)
						{
							num3 = 20;
							continue;
						}
						num3 = 22;
						continue;
					case 3:
						goto IL_017D;
					case 4:
						goto IL_00BE;
					case 5:
					{
						short[] array = A_0.ᜀ;
						int num6 = 17;
						array[num6] += 1;
						if (true)
						{
						}
						num3 = 1;
						continue;
					}
					case 6:
						num3 = 17;
						continue;
					case 7:
						return;
					case 8:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							goto IL_017D;
						}
						break;
					case 9:
						goto IL_017D;
					case 10:
					{
						int num5 = 138;
						int num7 = 3;
						num3 = 19;
						continue;
					}
					case 11:
						goto IL_017D;
					case 12:
						goto IL_02E3;
					case 13:
					{
						short[] array2 = A_0.ᜀ;
						int num8 = num;
						int num4;
						array2[num8] += (short)num4;
						num3 = 9;
						continue;
					}
					case 14:
					{
						short[] array3 = A_0.ᜀ;
						int num9 = num10;
						array3[num9] += 1;
						int num4 = 0;
						num3 = 18;
						continue;
					}
					case 15:
						if (num2 < this.ᜅ)
						{
							num3 = 6;
							continue;
						}
						goto IL_00BE;
					case 16:
					{
						int num4;
						int num7;
						if (num4 < num7)
						{
							num3 = 13;
							continue;
						}
						num3 = 2;
						continue;
					}
					case 17:
						if (num != (int)this.ᜂ[num2])
						{
							num3 = 4;
							continue;
						}
						num2++;
						num3 = 0;
						continue;
					case 18:
						goto IL_02CC;
					case 19:
						goto IL_02CC;
					case 20:
					{
						short[] array4 = A_0.ᜀ;
						int num11 = 16;
						array4[num11] += 1;
						num3 = 11;
						continue;
					}
					case 21:
					{
						if (num2 >= this.ᜅ)
						{
							num3 = 7;
							continue;
						}
						int num4 = 1;
						num10 = (int)this.ᜂ[num2];
						num3 = 25;
						continue;
					}
					case 22:
					{
						int num4;
						if (num4 <= 10)
						{
							num3 = 5;
							continue;
						}
						short[] array5 = A_0.ᜀ;
						int num12 = 18;
						array5[num12] += 1;
						num3 = 8;
						continue;
					}
					case 23:
						goto IL_02E3;
					case 24:
						if (num != num10)
						{
							num3 = 14;
							continue;
						}
						goto IL_02CC;
					case 25:
					{
						if (num10 == 0)
						{
							num3 = 10;
							continue;
						}
						int num5 = 6;
						int num7 = 3;
						num3 = 24;
						continue;
					}
					}
					break;
					IL_00BE:
					num3 = 16;
					continue;
					IL_017D:
					num3 = 21;
					continue;
					IL_02CC:
					num = num10;
					num2++;
					num3 = 12;
					continue;
					IL_02E3:
					num3 = 15;
				}
			}
			return;
		}
	}

	// Token: 0x060029C1 RID: 10689 RVA: 0x0029B294 File Offset: 0x0029A294
	public void ᜀ(sprᴂ A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = -1;
				int num2 = 0;
				int num3 = 15;
				for (;;)
				{
					int num7;
					switch (num3)
					{
					case 0:
						goto IL_0185;
					case 1:
						if (true)
						{
						}
						if (num != (int)this.ᜂ[num2])
						{
							num3 = 20;
							continue;
						}
						num2++;
						num3 = 2;
						continue;
					case 2:
					{
						int num4;
						int num5;
						if (++num4 < num5)
						{
							num3 = 11;
							continue;
						}
						goto IL_0331;
					}
					case 3:
						goto IL_02FF;
					case 4:
					{
						int num4;
						if (num4-- <= 0)
						{
							num3 = 16;
							continue;
						}
						A_0.ᜀ(num);
						num3 = 21;
						continue;
					}
					case 5:
					{
						int num5 = 138;
						int num6 = 3;
						num3 = 25;
						continue;
					}
					case 6:
						goto IL_01C1;
					case 7:
						goto IL_01C1;
					case 8:
					{
						A_0.ᜀ(16);
						int num4;
						this.ᜇ.ᜁ(num4 - 3, 2);
						num3 = 14;
						continue;
					}
					case 9:
					{
						int num4;
						if (num4 <= 10)
						{
							num3 = 27;
							continue;
						}
						A_0.ᜀ(18);
						this.ᜇ.ᜁ(num4 - 11, 7);
						num3 = 29;
						continue;
					}
					case 10:
						goto IL_01EB;
					case 11:
						goto IL_01EB;
					case 12:
					{
						A_0.ᜀ(num7);
						int num4 = 0;
						num3 = 0;
						continue;
					}
					case 13:
						return;
					case 14:
						goto IL_01C1;
					case 15:
						goto IL_01C1;
					case 16:
						num3 = 6;
						continue;
					case 17:
						if (num != 0)
						{
							goto IL_00B7;
						}
						num3 = 9;
						continue;
					case 18:
						num3 = 3;
						continue;
					case 19:
					{
						int num4;
						int num6;
						if (num4 < num6)
						{
							num3 = 18;
							continue;
						}
						num3 = 17;
						continue;
					}
					case 20:
						goto IL_0331;
					case 21:
						goto IL_02FF;
					case 22:
					{
						if (num2 >= this.ᜅ)
						{
							num3 = 13;
							continue;
						}
						int num4 = 1;
						num7 = (int)this.ᜂ[num2];
						num3 = 24;
						continue;
					}
					case 23:
						num3 = 1;
						continue;
					case 24:
					{
						if (num7 == 0)
						{
							num3 = 5;
							continue;
						}
						int num5 = 6;
						int num6 = 3;
						num3 = 28;
						continue;
					}
					case 25:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00B7;
						default:
							if (false)
							{
							}
							goto IL_0185;
						}
						break;
					case 26:
						if (num2 < this.ᜅ)
						{
							num3 = 23;
							continue;
						}
						goto IL_0331;
					case 27:
					{
						A_0.ᜀ(17);
						int num4;
						this.ᜇ.ᜁ(num4 - 3, 3);
						num3 = 7;
						continue;
					}
					case 28:
						if (num != num7)
						{
							num3 = 12;
							continue;
						}
						goto IL_0185;
					case 29:
						goto IL_01C1;
					}
					break;
					IL_00B7:
					num3 = 8;
					continue;
					IL_0185:
					num = num7;
					num2++;
					num3 = 10;
					continue;
					IL_01C1:
					num3 = 22;
					continue;
					IL_01EB:
					num3 = 26;
					continue;
					IL_02FF:
					num3 = 4;
					continue;
					IL_0331:
					num3 = 19;
				}
			}
			return;
		}
	}

	// Token: 0x060029C2 RID: 10690 RVA: 0x0029B5F8 File Offset: 0x0029A5F8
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

	// Token: 0x060029C3 RID: 10691 RVA: 0x0029B63C File Offset: 0x0029A63C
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

	// Token: 0x060029C4 RID: 10692 RVA: 0x0029B680 File Offset: 0x0029A680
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

	// Token: 0x040024AF RID: 9391
	private short[] ᜀ;

	// Token: 0x040024B0 RID: 9392
	private short[] ᜁ;

	// Token: 0x040024B1 RID: 9393
	private byte[] ᜂ;

	// Token: 0x040024B2 RID: 9394
	private int[] ᜃ;

	// Token: 0x040024B3 RID: 9395
	private int ᜄ;

	// Token: 0x040024B4 RID: 9396
	private int ᜅ;

	// Token: 0x040024B5 RID: 9397
	private int ᜆ;

	// Token: 0x040024B6 RID: 9398
	private spr\u234C ᜇ;
}
