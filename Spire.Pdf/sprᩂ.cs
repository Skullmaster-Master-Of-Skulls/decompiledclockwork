using System;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;

// Token: 0x020003EF RID: 1007
internal class sprᩂ : spr\u22CA
{
	// Token: 0x0600194F RID: 6479 RVA: 0x00144728 File Offset: 0x00143728
	public sprᩂ(spr\u207A A_0)
	{
		this.ᜂ = A_0;
		for (int i = 0; i < 4; i++)
		{
			this.ᜄ[i] = (this.ᜅ[i] = null);
			this.ᜆ[i] = (this.ᜇ[i] = null);
		}
	}

	// Token: 0x06001950 RID: 6480 RVA: 0x001447B8 File Offset: 0x001437B8
	public override void ᜀ(bool A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜀ = A_0;
				int num = 0;
				int num2 = 10;
				for (;;)
				{
					int num3;
					int num4;
					switch (num2)
					{
					case 0:
						goto IL_01D7;
					case 1:
						goto IL_0209;
					case 2:
						goto IL_027E;
					case 3:
						if (num3 >= 0)
						{
							num2 = 18;
							continue;
						}
						goto IL_01D7;
					case 4:
						if (num3 >= 4)
						{
							num2 = 0;
							continue;
						}
						goto IL_0342;
					case 5:
						goto IL_01A9;
					case 6:
						if (num >= this.ᜂ.ᜫ)
						{
							num2 = 19;
							continue;
						}
						num4 = this.ᜂ.ᜉ()[this.ᜂ.ᜬ[num]].ᜆ();
						num3 = this.ᜂ.ᜉ()[this.ᜂ.ᜬ[num]].ᜈ();
						num2 = 14;
						continue;
					case 7:
						goto IL_008E;
					case 8:
						num2 = 17;
						continue;
					case 9:
						if (this.ᜇ[num3] == null)
						{
							num2 = 7;
							continue;
						}
						goto IL_0258;
					case 10:
						goto IL_01A9;
					case 11:
						if (this.ᜆ[num4] == null)
						{
							num2 = 21;
							continue;
						}
						goto IL_0167;
					case 12:
						goto IL_0235;
					case 13:
						if (true)
						{
						}
						goto IL_0235;
					case 14:
						if (this.ᜀ)
						{
							num2 = 8;
							continue;
						}
						base.ᜀ(true, num4, ref this.ᜄ[num4]);
						base.ᜀ(false, num3, ref this.ᜅ[num3]);
						num2 = 13;
						continue;
					case 15:
						goto IL_0167;
					case 16:
						goto IL_0258;
					case 17:
						if (num4 >= 0)
						{
							num2 = 22;
							continue;
						}
						goto IL_0209;
					case 18:
						num2 = 4;
						continue;
					case 19:
						goto IL_01D2;
					case 20:
						goto IL_0342;
					case 21:
						this.ᜆ[num4] = new long[257];
						num2 = 15;
						continue;
					case 22:
						num2 = 23;
						continue;
					case 23:
						if (num4 >= 4)
						{
							num2 = 1;
							continue;
						}
						goto IL_027E;
					}
					break;
					IL_008E:
					this.ᜇ[num3] = new long[257];
					num2 = 16;
					continue;
					IL_0167:
					Array.Clear(this.ᜆ[num4], 0, this.ᜆ[num4].Length);
					num2 = 9;
					continue;
					IL_01A9:
					num2 = 6;
					continue;
					IL_01D7:
					this.ᜂ.ᜀ(J_MESSAGE_CODE.JERR_NO_HUFF_TABLE, new object[] { num3 });
					num2 = 20;
					continue;
					IL_0209:
					this.ᜂ.ᜀ(J_MESSAGE_CODE.JERR_NO_HUFF_TABLE, new object[] { num4 });
					num2 = 2;
					continue;
					IL_0235:
					this.ᜁ.ᜂ[num] = 0;
					num++;
					num2 = 5;
					continue;
					IL_0258:
					Array.Clear(this.ᜇ[num3], 0, this.ᜇ[num3].Length);
					num2 = 12;
					continue;
					IL_0342:
					num2 = 11;
					continue;
					IL_027E:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008E;
					default:
						if (false)
						{
						}
						num2 = 3;
						break;
					}
				}
			}
			IL_01D2:
			this.ᜁ.ᜀ = 0;
			this.ᜁ.ᜁ = 0;
			this.ᜂ = this.ᜂ.\u171D;
			this.ᜃ = 0;
			return;
		}
	}

	// Token: 0x06001951 RID: 6481 RVA: 0x00144B64 File Offset: 0x00143B64
	public override bool ᜀ(spr\u1939[][] A_0)
	{
		if (this.ᜀ)
		{
			for (;;)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				break;
			}
			if (false)
			{
			}
			return this.ᜁ(A_0);
		}
		return this.ᜂ(A_0);
	}

	// Token: 0x06001952 RID: 6482 RVA: 0x00144BB8 File Offset: 0x00143BB8
	public override void ᜀ()
	{
		if (this.ᜀ)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0020;
				}
			}
			IL_0020:
			if (false)
			{
			}
			if (true)
			{
			}
			this.ᜁ();
			return;
		}
		this.ᜂ();
	}

	// Token: 0x06001953 RID: 6483 RVA: 0x00144C0C File Offset: 0x00143C0C
	private new bool ᜂ(spr\u1939[][] A_0)
	{
		for (;;)
		{
			sprᩂ.ᜀ ᜀ = this.ᜁ;
			int num = 5;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
					this.ᜂ = this.ᜂ.\u171D;
					this.ᜃ++;
					this.ᜃ &= 7;
					num = 1;
					continue;
				case 1:
					goto IL_016E;
				case 2:
					goto IL_0187;
				case 3:
				{
					int num3;
					if (!this.ᜀ(ᜀ, A_0[num2][0].ᜀ, ᜀ.ᜂ[num3], this.ᜄ[this.ᜂ.ᜉ()[this.ᜂ.ᜬ[num3]].ᜆ()], this.ᜅ[this.ᜂ.ᜉ()[this.ᜂ.ᜬ[num3]].ᜈ()]))
					{
						num = 12;
						continue;
					}
					ᜀ.ᜂ[num3] = (int)A_0[num2][0].ᜀ(0);
					num2++;
					num = 7;
					continue;
				}
				case 4:
					if (true)
					{
					}
					num = 9;
					continue;
				case 5:
					if (this.ᜂ.\u171D != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0289;
				case 6:
					num = 15;
					continue;
				case 7:
					goto IL_0142;
				case 8:
					if (this.ᜂ.\u171D != 0)
					{
						num = 4;
						continue;
					}
					return true;
				case 9:
					if (this.ᜂ == 0)
					{
						num = 0;
						continue;
					}
					goto IL_016E;
				case 10:
					this.ᜁ = ᜀ;
					num = 8;
					continue;
				case 11:
				{
					if (num2 >= this.ᜂ.ᜯ)
					{
						num = 10;
						continue;
					}
					int num3 = this.ᜂ.ᜰ[num2];
					num = 3;
					continue;
				}
				case 12:
					return false;
				case 13:
					goto IL_0142;
				case 14:
					return false;
				case 15:
					if (this.ᜂ != 0)
					{
						goto IL_0289;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return false;
					default:
						if (false)
						{
						}
						num = 16;
						continue;
					}
					break;
				case 16:
					num = 17;
					continue;
				case 17:
					if (!this.ᜀ(ᜀ, this.ᜃ))
					{
						num = 14;
						continue;
					}
					goto IL_0289;
				}
				break;
				IL_0142:
				num = 11;
				continue;
				IL_016E:
				this.ᜂ--;
				num = 2;
				continue;
				IL_0289:
				num2 = 0;
				num = 13;
			}
		}
		return false;
		IL_0187:
		return true;
	}

	// Token: 0x06001954 RID: 6484 RVA: 0x00144EB8 File Offset: 0x00143EB8
	private new void ᜂ()
	{
		sprᩂ.ᜀ ᜀ;
		for (;;)
		{
			ᜀ = this.ᜁ;
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_002D;
				case 1:
					goto IL_0079;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_002D;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						this.ᜂ.ᜀ(J_MESSAGE_CODE.JERR_CANT_SUSPEND);
						num = 1;
						continue;
					}
					break;
				}
				break;
				IL_002D:
				if (this.ᜀ(ᜀ))
				{
					goto IL_007B;
				}
				num = 2;
			}
		}
		IL_0079:
		IL_007B:
		this.ᜁ = ᜀ;
	}

	// Token: 0x06001955 RID: 6485 RVA: 0x00144F48 File Offset: 0x00143F48
	private bool ᜁ(spr\u1939[][] A_0)
	{
		int num = 1;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				if (this.ᜂ == 0)
				{
					num = 11;
					continue;
				}
				goto IL_0193;
			case 2:
				if (num2 >= this.ᜂ.ᜯ)
				{
					num = 9;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01F3;
				default:
				{
					if (false)
					{
					}
					int num3 = this.ᜂ.ᜰ[num2];
					this.ᜀ(A_0[num2][0].ᜀ, this.ᜁ.ᜂ[num3], this.ᜆ[this.ᜂ.ᜉ()[this.ᜂ.ᜬ[num3]].ᜆ()], this.ᜇ[this.ᜂ.ᜉ()[this.ᜂ.ᜬ[num3]].ᜈ()]);
					this.ᜁ.ᜂ[num3] = (int)A_0[num2][0].ᜀ(0);
					num2++;
					num = 3;
					continue;
				}
				}
				break;
			case 3:
				goto IL_01B1;
			case 4:
				goto IL_006C;
			case 5:
				num = 0;
				continue;
			case 6:
				goto IL_01DA;
			case 7:
				this.ᜂ = this.ᜂ.\u171D;
				num = 10;
				continue;
			case 8:
				goto IL_01B1;
			case 9:
				return true;
			case 10:
				goto IL_0193;
			case 11:
			{
				if (true)
				{
				}
				int num4 = 0;
				num = 6;
				continue;
			}
			case 12:
				goto IL_01DA;
			case 13:
			{
				int num4;
				if (num4 >= this.ᜂ.ᜫ)
				{
					goto IL_01F3;
				}
				this.ᜁ.ᜂ[num4] = 0;
				num4++;
				num = 12;
				continue;
			}
			}
			if (this.ᜂ.\u171D != 0)
			{
				num = 5;
				continue;
			}
			IL_006C:
			num2 = 0;
			num = 8;
			continue;
			IL_0193:
			this.ᜂ--;
			num = 4;
			continue;
			IL_01B1:
			num = 2;
			continue;
			IL_01DA:
			num = 13;
			continue;
			IL_01F3:
			num = 7;
		}
		return true;
	}

	// Token: 0x06001956 RID: 6486 RVA: 0x00145178 File Offset: 0x00144178
	private void ᜁ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				bool[] array = new bool[4];
				bool[] array2 = new bool[4];
				int num = 0;
				int num2 = 7;
				for (;;)
				{
					int num3;
					int num4;
					switch (num2)
					{
					case 0:
						this.ᜂ.\u1714[num3] = new spr\u1DAF();
						num2 = 9;
						continue;
					case 1:
						if (true)
						{
						}
						num2 = 2;
						continue;
					case 2:
						if (this.ᜂ.\u1714[num3] == null)
						{
							num2 = 0;
							continue;
						}
						goto IL_01BB;
					case 3:
						goto IL_0075;
					case 4:
						return;
					case 5:
						if (num >= this.ᜂ.ᜫ)
						{
							num2 = 4;
							continue;
						}
						num3 = this.ᜂ.ᜉ()[this.ᜂ.ᜬ[num]].ᜆ();
						num2 = 6;
						continue;
					case 6:
						if (!array[num3])
						{
							num2 = 1;
							continue;
						}
						goto IL_0208;
					case 7:
						goto IL_018D;
					case 8:
						goto IL_0109;
					case 9:
						goto IL_01BB;
					case 10:
						num2 = 14;
						continue;
					case 11:
						goto IL_018D;
					case 12:
						if (!array2[num4])
						{
							num2 = 10;
							continue;
						}
						goto IL_0109;
					case 13:
						goto IL_0208;
					case 14:
						if (this.ᜂ.\u1715[num4] == null)
						{
							num2 = 15;
							continue;
						}
						goto IL_0075;
					case 15:
						this.ᜂ.\u1715[num4] = new spr\u1DAF();
						num2 = 3;
						continue;
					}
					break;
					IL_0075:
					base.ᜀ(this.ᜂ.\u1715[num4], this.ᜇ[num4]);
					array2[num4] = true;
					num2 = 8;
					continue;
					IL_0109:
					num++;
					num2 = 11;
					continue;
					IL_018D:
					num2 = 5;
					continue;
					IL_01DA:
					num2 = 13;
					continue;
					IL_0208:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01DA;
					default:
						if (false)
						{
						}
						num4 = this.ᜂ.ᜉ()[this.ᜂ.ᜬ[num]].ᜈ();
						num2 = 12;
						continue;
					}
					IL_01BB:
					base.ᜀ(this.ᜂ.\u1714[num3], this.ᜆ[num3]);
					array[num3] = true;
					goto IL_01DA;
				}
			}
			return;
		}
	}

	// Token: 0x06001957 RID: 6487 RVA: 0x001453F0 File Offset: 0x001443F0
	private new bool ᜀ(sprᩂ.ᜀ A_0, short[] A_1, int A_2, spr\u22CA.ᜀ A_3, spr\u22CA.ᜀ A_4)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = (int)A_1[0] - A_2;
				int num2 = num;
				int num3 = 5;
				for (;;)
				{
					int num4;
					int num5;
					int num6;
					int num7;
					switch (num3)
					{
					case 0:
						num4++;
						num3 = 46;
						continue;
					case 1:
						num3 = 25;
						continue;
					case 2:
						goto IL_025C;
					case 3:
						if (num == 0)
						{
							if (true)
							{
							}
							num3 = 1;
							continue;
						}
						num5++;
						num >>= 1;
						num3 = 29;
						continue;
					case 4:
						goto IL_0496;
					case 5:
						if (num < 0)
						{
							num3 = 10;
							continue;
						}
						goto IL_043B;
					case 6:
						goto IL_02B3;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0436;
						default:
							goto IL_014F;
						}
						break;
					case 8:
						this.ᜂ.ᜀ(J_MESSAGE_CODE.JERR_BAD_DCT_COEF);
						num3 = 2;
						continue;
					case 9:
						goto IL_0348;
					case 10:
						num = -num;
						num2--;
						num3 = 19;
						continue;
					case 11:
						num = -num;
						num2--;
						num3 = 31;
						continue;
					case 12:
						return false;
					case 13:
						if (num < 0)
						{
							num3 = 11;
							continue;
						}
						goto IL_044E;
					case 14:
						return false;
					case 15:
						if (!this.ᜀ(A_0, num2, num5))
						{
							num3 = 34;
							continue;
						}
						goto IL_0332;
					case 16:
						if (num == 0)
						{
							num3 = 0;
							continue;
						}
						goto IL_045E;
					case 17:
						goto IL_0414;
					case 18:
						goto IL_0436;
					case 19:
						goto IL_043B;
					case 20:
						goto IL_045E;
					case 21:
						if (num4 <= 15)
						{
							num3 = 40;
							continue;
						}
						num3 = 32;
						continue;
					case 22:
						if (num6 >= 64)
						{
							num3 = 39;
							continue;
						}
						num = (int)A_1[spr\u1BA7.ᜀ[num6]];
						num3 = 16;
						continue;
					case 23:
						if (!this.ᜀ(A_0, A_4.ᜀ[0], (int)A_4.ᜁ[0]))
						{
							num3 = 14;
							continue;
						}
						return true;
					case 24:
						if (!this.ᜀ(A_0, A_3.ᜀ[num5], (int)A_3.ᜁ[num5]))
						{
							num3 = 28;
							continue;
						}
						num3 = 37;
						continue;
					case 25:
						if (num5 > spr\u22CA.ᜀ + 1)
						{
							num3 = 8;
							continue;
						}
						goto IL_025C;
					case 26:
						num3 = 15;
						continue;
					case 27:
						goto IL_02B3;
					case 28:
						return false;
					case 29:
						goto IL_0348;
					case 30:
						if (!this.ᜀ(A_0, num2, num5))
						{
							num3 = 7;
							continue;
						}
						num4 = 0;
						num3 = 41;
						continue;
					case 31:
						goto IL_044E;
					case 32:
						if (!this.ᜀ(A_0, A_4.ᜀ[240], (int)A_4.ᜁ[240]))
						{
							num3 = 12;
							continue;
						}
						num4 -= 16;
						num3 = 20;
						continue;
					case 33:
						if ((num >>= 1) == 0)
						{
							num3 = 18;
							continue;
						}
						num5++;
						num3 = 45;
						continue;
					case 34:
						return false;
					case 35:
						num3 = 23;
						continue;
					case 36:
						if (num4 > 0)
						{
							num3 = 35;
							continue;
						}
						return true;
					case 37:
						if (num5 != 0)
						{
							num3 = 26;
							continue;
						}
						goto IL_0332;
					case 38:
						this.ᜂ.ᜀ(J_MESSAGE_CODE.JERR_BAD_DCT_COEF);
						num3 = 4;
						continue;
					case 39:
						num3 = 36;
						continue;
					case 40:
						num2 = num;
						num3 = 13;
						continue;
					case 41:
						goto IL_0216;
					case 42:
						if (!this.ᜀ(A_0, A_4.ᜀ[num7], (int)A_4.ᜁ[num7]))
						{
							num3 = 43;
							continue;
						}
						num3 = 30;
						continue;
					case 43:
						return false;
					case 44:
						if (num5 > spr\u22CA.ᜀ)
						{
							num3 = 38;
							continue;
						}
						goto IL_0496;
					case 45:
						goto IL_0414;
					case 46:
						goto IL_0216;
					}
					break;
					IL_0216:
					num6++;
					num3 = 6;
					continue;
					IL_025C:
					num3 = 24;
					continue;
					IL_02B3:
					num3 = 22;
					continue;
					IL_0332:
					num4 = 0;
					num6 = 1;
					num3 = 27;
					continue;
					IL_0348:
					num3 = 3;
					continue;
					IL_0414:
					num3 = 33;
					continue;
					IL_0436:
					num3 = 44;
					continue;
					IL_043B:
					num5 = 0;
					num3 = 9;
					continue;
					IL_044E:
					num5 = 1;
					num3 = 17;
					continue;
					IL_045E:
					num3 = 21;
					continue;
					IL_0496:
					num7 = (num4 << 4) + num5;
					num3 = 42;
				}
			}
			IL_014F:
			if (false)
			{
			}
			return false;
		}
	}

	// Token: 0x06001958 RID: 6488 RVA: 0x0014592C File Offset: 0x0014492C
	private new void ᜀ(short[] A_0, int A_1, long[] A_2, long[] A_3)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = (int)A_0[0] - A_1;
				int num2 = 25;
				for (;;)
				{
					int num3;
					int num4;
					int num5;
					switch (num2)
					{
					case 0:
						if (num == 0)
						{
							num2 = 28;
							continue;
						}
						num3++;
						num >>= 1;
						num2 = 8;
						continue;
					case 1:
						goto IL_02A5;
					case 2:
						goto IL_020D;
					case 3:
						num4++;
						num2 = 21;
						continue;
					case 4:
						goto IL_0184;
					case 5:
						goto IL_020D;
					case 6:
						goto IL_0282;
					case 7:
						if ((num >>= 1) == 0)
						{
							num2 = 26;
							continue;
						}
						num3++;
						num2 = 4;
						continue;
					case 8:
						goto IL_0282;
					case 9:
						if (num4 <= 15)
						{
							num2 = 30;
							continue;
						}
						A_3[240] += 1L;
						num4 -= 16;
						num2 = 18;
						continue;
					case 10:
						if (num3 > spr\u22CA.ᜀ + 1)
						{
							num2 = 29;
							continue;
						}
						goto IL_02A5;
					case 11:
						num = -num;
						num2 = 14;
						continue;
					case 12:
						goto IL_03AA;
					case 13:
						goto IL_0306;
					case 14:
						goto IL_0397;
					case 15:
						num2 = 20;
						continue;
					case 16:
						if (num < 0)
						{
							num2 = 11;
							continue;
						}
						goto IL_0397;
					case 17:
						this.ᜂ.ᜀ(J_MESSAGE_CODE.JERR_BAD_DCT_COEF);
						num2 = 13;
						continue;
					case 18:
						goto IL_0375;
					case 19:
						if (num == 0)
						{
							num2 = 3;
							continue;
						}
						goto IL_0375;
					case 20:
						if (num4 > 0)
						{
							num2 = 22;
							continue;
						}
						return;
					case 21:
						goto IL_014E;
					case 22:
						A_3[0] += 1L;
						num2 = 23;
						continue;
					case 23:
						return;
					case 24:
						num = -num;
						num2 = 12;
						continue;
					case 25:
						if (num < 0)
						{
							num2 = 24;
							continue;
						}
						goto IL_03AA;
					case 26:
						num2 = 27;
						continue;
					case 27:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0221;
						default:
							if (false)
							{
							}
							if (num3 > spr\u22CA.ᜀ)
							{
								num2 = 17;
								continue;
							}
							goto IL_0306;
						}
						break;
					case 28:
						num2 = 10;
						continue;
					case 29:
						this.ᜂ.ᜀ(J_MESSAGE_CODE.JERR_BAD_DCT_COEF);
						num2 = 1;
						continue;
					case 30:
						num2 = 16;
						continue;
					case 31:
						goto IL_014E;
					case 32:
						if (num5 >= 64)
						{
							goto IL_0221;
						}
						num = (int)A_0[spr\u1BA7.ᜀ[num5]];
						num2 = 19;
						continue;
					case 33:
						goto IL_0184;
					}
					break;
					IL_014E:
					num5++;
					if (true)
					{
					}
					num2 = 2;
					continue;
					IL_0184:
					num2 = 7;
					continue;
					IL_020D:
					num2 = 32;
					continue;
					IL_0221:
					num2 = 15;
					continue;
					IL_0282:
					num2 = 0;
					continue;
					IL_02A5:
					A_2[num3] += 1L;
					num4 = 0;
					num5 = 1;
					num2 = 5;
					continue;
					IL_0306:
					A_3[(num4 << 4) + num3] += 1L;
					num4 = 0;
					num2 = 31;
					continue;
					IL_0375:
					num2 = 9;
					continue;
					IL_0397:
					num3 = 1;
					num2 = 33;
					continue;
					IL_03AA:
					num3 = 0;
					num2 = 6;
				}
			}
			return;
		}
	}

	// Token: 0x06001959 RID: 6489 RVA: 0x00145D14 File Offset: 0x00144D14
	private new bool ᜀ(int A_0)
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
		return this.ᜂ.ᜊ.ᜁ(A_0);
	}

	// Token: 0x0600195A RID: 6490 RVA: 0x00145D60 File Offset: 0x00144D60
	private new bool ᜀ(sprᩂ.ᜀ A_0, int A_1, int A_2)
	{
		int num;
		int num2;
		for (;;)
		{
			if (true)
			{
			}
			num = A_1;
			num2 = A_0.ᜁ;
			int num3 = 5;
			for (;;)
			{
				switch (num3)
				{
				case 0:
				{
					if (num2 < 8)
					{
						num3 = 8;
						continue;
					}
					int num4 = (num >> 16) & 255;
					num3 = 10;
					continue;
				}
				case 1:
					goto IL_007E;
				case 2:
				{
					int num4;
					if (num4 == 255)
					{
						num3 = 11;
						continue;
					}
					goto IL_00C9;
				}
				case 3:
					return false;
				case 4:
					return false;
				case 5:
					if (A_2 == 0)
					{
						num3 = 9;
						continue;
					}
					goto IL_007E;
				case 6:
					if (!this.ᜀ(0))
					{
						num3 = 3;
						continue;
					}
					goto IL_00C9;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D1;
					default:
						if (false)
						{
						}
						goto IL_011C;
					}
					break;
				case 8:
					goto IL_0136;
				case 9:
					this.ᜂ.ᜀ(J_MESSAGE_CODE.JERR_HUFF_MISSING_CODE);
					num3 = 1;
					continue;
				case 10:
				{
					int num4;
					if (!this.ᜀ(num4))
					{
						num3 = 4;
						continue;
					}
					num3 = 2;
					continue;
				}
				case 11:
					num3 = 6;
					continue;
				case 12:
					goto IL_011C;
				}
				break;
				IL_007E:
				num &= (1 << A_2) - 1;
				num2 += A_2;
				num <<= 24 - num2;
				num |= A_0.ᜀ;
				num3 = 7;
				continue;
				IL_00D1:
				num3 = 12;
				continue;
				IL_00C9:
				num <<= 8;
				num2 -= 8;
				goto IL_00D1;
				IL_011C:
				num3 = 0;
			}
		}
		return false;
		IL_0136:
		A_0.ᜀ = num;
		A_0.ᜁ = num2;
		return true;
	}

	// Token: 0x0600195B RID: 6491 RVA: 0x00145EF0 File Offset: 0x00144EF0
	private new bool ᜀ(sprᩂ.ᜀ A_0)
	{
		while (this.ᜀ(A_0, 127, 7))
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
				A_0.ᜀ = 0;
				A_0.ᜁ = 0;
				return true;
			}
		}
		if (true)
		{
		}
		return false;
	}

	// Token: 0x0600195C RID: 6492 RVA: 0x00145F4C File Offset: 0x00144F4C
	private new bool ᜀ(sprᩂ.ᜀ A_0, int A_1)
	{
		int num = 9;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0083;
			case 1:
				return true;
			case 2:
			{
				if (!this.ᜀ(208 + A_1))
				{
					num = 7;
					continue;
				}
				int num2 = 0;
				if (true)
				{
				}
				num = 0;
				continue;
			}
			case 3:
				return false;
			case 4:
				if (!this.ᜀ(255))
				{
					num = 5;
					continue;
				}
				num = 2;
				continue;
			case 5:
				return false;
			case 6:
			{
				int num2;
				if (num2 >= this.ᜂ.ᜫ)
				{
					num = 1;
					continue;
				}
				A_0.ᜂ[num2] = 0;
				num2++;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0061;
				default:
					if (false)
					{
					}
					num = 8;
					continue;
				}
				break;
			}
			case 7:
				return false;
			case 8:
				goto IL_0083;
			}
			if (!this.ᜀ(A_0))
			{
				num = 3;
				continue;
			}
			IL_0061:
			num = 4;
			continue;
			IL_0083:
			num = 6;
		}
		return false;
	}

	// Token: 0x0400186F RID: 6255
	private new bool ᜀ;

	// Token: 0x04001870 RID: 6256
	private sprᩂ.ᜀ ᜁ = new sprᩂ.ᜀ();

	// Token: 0x04001871 RID: 6257
	private new int ᜂ;

	// Token: 0x04001872 RID: 6258
	private int ᜃ;

	// Token: 0x04001873 RID: 6259
	private spr\u22CA.ᜀ[] ᜄ = new spr\u22CA.ᜀ[4];

	// Token: 0x04001874 RID: 6260
	private spr\u22CA.ᜀ[] ᜅ = new spr\u22CA.ᜀ[4];

	// Token: 0x04001875 RID: 6261
	private long[][] ᜆ = new long[4][];

	// Token: 0x04001876 RID: 6262
	private long[][] ᜇ = new long[4][];

	// Token: 0x020003F0 RID: 1008
	private new class ᜀ
	{
		// Token: 0x04001877 RID: 6263
		public int ᜀ;

		// Token: 0x04001878 RID: 6264
		public int ᜁ;

		// Token: 0x04001879 RID: 6265
		public int[] ᜂ = new int[4];
	}
}
