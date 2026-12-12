using System;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;

// Token: 0x020005A3 RID: 1443
internal class spr\u1A5A : spr\u22CA
{
	// Token: 0x060029CF RID: 10703 RVA: 0x0020B454 File Offset: 0x0020A454
	public spr\u1A5A(spr\u207A A_0)
	{
		this.ᜂ = A_0;
		for (int i = 0; i < 4; i++)
		{
			this.ᜌ[i] = null;
			this.ᜍ[i] = null;
		}
	}

	// Token: 0x060029D0 RID: 10704 RVA: 0x0020B4B4 File Offset: 0x0020A4B4
	public override void ᜀ(bool A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜂ = A_0;
				bool flag = this.ᜂ.ᜱ == 0;
				int num = 3;
				for (;;)
				{
					int num2;
					int num3;
					switch (num)
					{
					case 0:
						if (flag)
						{
							num = 2;
							continue;
						}
						this.ᜁ = spr\u1A5A.MCUEncoder.mcu_AC_first_encoder;
						num = 5;
						continue;
					case 1:
						goto IL_030F;
					case 2:
						this.ᜁ = spr\u1A5A.MCUEncoder.mcu_DC_first_encoder;
						num = 14;
						continue;
					case 3:
						if (this.ᜂ.\u1733 == 0)
						{
							num = 6;
							continue;
						}
						num = 8;
						continue;
					case 4:
						goto IL_0260;
					case 5:
						goto IL_030F;
					case 6:
						num = 0;
						continue;
					case 7:
						goto IL_0340;
					case 8:
						if (flag)
						{
							num = 17;
							continue;
						}
						this.ᜁ = spr\u1A5A.MCUEncoder.mcu_AC_refine_encoder;
						num = 9;
						continue;
					case 9:
						if (this.ᜉ == null)
						{
							num = 11;
							continue;
						}
						goto IL_030F;
					case 10:
						if (this.ᜍ[num2] == null)
						{
							num = 18;
							continue;
						}
						goto IL_0157;
					case 11:
						this.ᜉ = new char[1000];
						num = 31;
						continue;
					case 12:
						if (num2 >= 0)
						{
							num = 32;
							continue;
						}
						goto IL_00E5;
					case 13:
						num = 30;
						continue;
					case 14:
						goto IL_030F;
					case 15:
						goto IL_0237;
					case 16:
						goto IL_0117;
					case 17:
						this.ᜁ = spr\u1A5A.MCUEncoder.mcu_DC_refine_encoder;
						num = 1;
						continue;
					case 18:
						this.ᜍ[num2] = new long[257];
						num = 7;
						continue;
					case 19:
						if (true)
						{
						}
						if (num2 >= 4)
						{
							num = 22;
							continue;
						}
						goto IL_0345;
					case 20:
						goto IL_01BC;
					case 21:
						goto IL_0117;
					case 22:
						goto IL_00E5;
					case 23:
					{
						if (flag)
						{
							num = 13;
							continue;
						}
						spr\u2387 spr_u;
						this.ᜆ = spr_u.ᜈ();
						num2 = spr_u.ᜈ();
						num = 16;
						continue;
					}
					case 24:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0340;
						default:
						{
							if (false)
							{
							}
							spr\u2387 spr_u;
							num2 = spr_u.ᜆ();
							num = 21;
							continue;
						}
						}
						break;
					case 25:
					{
						if (num3 >= this.ᜂ.ᜫ)
						{
							num = 4;
							continue;
						}
						spr\u2387 spr_u = this.ᜂ.ᜉ()[this.ᜂ.ᜬ[num3]];
						this.ᜅ[num3] = 0;
						num = 23;
						continue;
					}
					case 26:
						num = 12;
						continue;
					case 27:
						goto IL_0237;
					case 28:
						goto IL_01BC;
					case 29:
						if (this.ᜂ)
						{
							num = 26;
							continue;
						}
						base.ᜀ(flag, num2, ref this.ᜌ[num2]);
						num = 20;
						continue;
					case 30:
						if (this.ᜂ.\u1733 == 0)
						{
							num = 24;
							continue;
						}
						goto IL_01BC;
					case 31:
						goto IL_030F;
					case 32:
						num = 19;
						continue;
					case 33:
						goto IL_0345;
					}
					break;
					IL_00E5:
					this.ᜂ.ᜀ(J_MESSAGE_CODE.JERR_NO_HUFF_TABLE, new object[] { num2 });
					num = 33;
					continue;
					IL_0117:
					num = 29;
					continue;
					IL_0157:
					Array.Clear(this.ᜍ[num2], 0, 257);
					num = 28;
					continue;
					IL_0340:
					goto IL_0157;
					IL_01BC:
					num3++;
					num = 15;
					continue;
					IL_0237:
					num = 25;
					continue;
					IL_030F:
					num3 = 0;
					num = 27;
					continue;
					IL_0345:
					num = 10;
				}
			}
			IL_0260:
			this.ᜇ = 0;
			this.ᜈ = 0;
			this.ᜃ = 0;
			this.ᜄ = 0;
			this.ᜊ = this.ᜂ.\u171D;
			this.ᜋ = 0;
			return;
		}
	}

	// Token: 0x060029D1 RID: 10705 RVA: 0x0020B914 File Offset: 0x0020A914
	public override bool ᜀ(spr\u1939[][] A_0)
	{
		for (;;)
		{
			IL_001E:
			spr\u1A5A.MCUEncoder mcuencoder = this.ᜁ;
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
					switch (mcuencoder)
					{
					case spr\u1A5A.MCUEncoder.mcu_DC_first_encoder:
						goto IL_0093;
					case spr\u1A5A.MCUEncoder.mcu_AC_first_encoder:
						goto IL_005D;
					case spr\u1A5A.MCUEncoder.mcu_DC_refine_encoder:
						goto IL_0055;
					case spr\u1A5A.MCUEncoder.mcu_AC_refine_encoder:
						goto IL_008B;
					default:
						num = 0;
						continue;
					}
					break;
				case 2:
					goto IL_0089;
				}
				goto IL_001E;
			}
			IL_005D:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0073;
			}
		}
		IL_0055:
		return this.ᜂ(A_0);
		IL_0073:
		if (false)
		{
		}
		return this.ᜃ(A_0);
		IL_0089:
		this.ᜂ.ᜀ(J_MESSAGE_CODE.JERR_NOTIMPL);
		return false;
		IL_008B:
		return this.ᜁ(A_0);
		IL_0093:
		return this.ᜄ(A_0);
	}

	// Token: 0x060029D2 RID: 10706 RVA: 0x0020B9CC File Offset: 0x0020A9CC
	public override void ᜀ()
	{
		while (this.ᜂ)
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
				if (true)
				{
				}
				this.ᜃ();
				return;
			}
		}
		this.ᜄ();
	}

	// Token: 0x060029D3 RID: 10707 RVA: 0x0020BA20 File Offset: 0x0020AA20
	private bool ᜄ(spr\u1939[][] A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 26;
			for (;;)
			{
				int num2;
				int num5;
				int num6;
				switch (num)
				{
				case 0:
					if (this.ᜂ.\u171D != 0)
					{
						num = 7;
						continue;
					}
					return true;
				case 1:
					goto IL_028D;
				case 2:
					goto IL_02F8;
				case 3:
					num = 5;
					continue;
				case 4:
					goto IL_0258;
				case 5:
					if (num2 > spr\u22CA.ᜀ + 1)
					{
						num = 22;
						continue;
					}
					goto IL_032E;
				case 6:
					return true;
				case 7:
					num = 12;
					continue;
				case 8:
					this.ᜊ = this.ᜂ.\u171D;
					this.ᜋ++;
					this.ᜋ &= 7;
					num = 4;
					continue;
				case 9:
					goto IL_032E;
				case 10:
				{
					int num3;
					if (num3 < 0)
					{
						num = 19;
						continue;
					}
					goto IL_02C7;
				}
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_028D;
					default:
					{
						if (false)
						{
						}
						int num4;
						this.ᜃ(num4, num2);
						num = 17;
						continue;
					}
					}
					break;
				case 12:
					if (this.ᜊ == 0)
					{
						num = 8;
						continue;
					}
					goto IL_0258;
				case 13:
					this.ᜀ(this.ᜋ);
					num = 20;
					continue;
				case 14:
				{
					if (true)
					{
					}
					if (num5 >= this.ᜂ.ᜯ)
					{
						num = 18;
						continue;
					}
					int num4 = spr\u1A5A.ᜀ((int)A_0[num5][0].ᜀ(0), this.ᜂ.\u1734);
					num6 = this.ᜂ.ᜰ[num5];
					int num3 = num4 - this.ᜅ[num6];
					this.ᜅ[num6] = num4;
					num4 = num3;
					num = 10;
					continue;
				}
				case 15:
					goto IL_02D8;
				case 16:
				{
					int num3;
					if (num3 == 0)
					{
						num = 3;
						continue;
					}
					num2++;
					num3 >>= 1;
					num = 1;
					continue;
				}
				case 17:
					goto IL_00B1;
				case 18:
					num = 0;
					continue;
				case 19:
				{
					int num3 = -num3;
					int num4;
					num4--;
					num = 25;
					continue;
				}
				case 20:
					goto IL_02B4;
				case 21:
					if (num2 != 0)
					{
						num = 11;
						continue;
					}
					goto IL_00B1;
				case 22:
					this.ᜂ.ᜀ(J_MESSAGE_CODE.JERR_BAD_DCT_COEF);
					num = 9;
					continue;
				case 23:
					goto IL_02F8;
				case 24:
					num = 27;
					continue;
				case 25:
					goto IL_02C7;
				case 27:
					if (this.ᜊ == 0)
					{
						num = 13;
						continue;
					}
					goto IL_02B4;
				}
				if (this.ᜂ.\u171D != 0)
				{
					num = 24;
					continue;
				}
				goto IL_02B4;
				IL_00B1:
				num5++;
				num = 2;
				continue;
				IL_0258:
				this.ᜊ--;
				num = 6;
				continue;
				IL_02B4:
				num5 = 0;
				num = 23;
				continue;
				IL_02C7:
				num2 = 0;
				num = 15;
				continue;
				IL_02D8:
				num = 16;
				continue;
				IL_028D:
				goto IL_02D8;
				IL_02F8:
				num = 14;
				continue;
				IL_032E:
				this.ᜂ(this.ᜂ.ᜉ()[this.ᜂ.ᜬ[num6]].ᜆ(), num2);
				num = 21;
			}
			return true;
		}
		}
	}

	// Token: 0x060029D4 RID: 10708 RVA: 0x0020BDC4 File Offset: 0x0020ADC4
	private bool ᜃ(spr\u1939[][] A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 17;
			for (;;)
			{
				int num2;
				int num3;
				int num5;
				int num6;
				switch (num)
				{
				case 0:
					goto IL_01C3;
				case 1:
					this.ᜇ++;
					num = 4;
					continue;
				case 2:
					goto IL_00F4;
				case 3:
					if (this.ᜂ.\u171D != 0)
					{
						num = 16;
						continue;
					}
					return true;
				case 4:
					if (this.ᜇ == 32767)
					{
						num = 6;
						continue;
					}
					goto IL_0251;
				case 5:
					if (num2 > spr\u22CA.ᜀ)
					{
						num = 13;
						continue;
					}
					goto IL_01C3;
				case 6:
					this.ᜁ();
					num = 14;
					continue;
				case 7:
					num = 35;
					continue;
				case 8:
					num = 5;
					continue;
				case 9:
					goto IL_047B;
				case 10:
					goto IL_0369;
				case 11:
					this.ᜀ(this.ᜋ);
					num = 38;
					continue;
				case 12:
					goto IL_0109;
				case 13:
					this.ᜂ.ᜀ(J_MESSAGE_CODE.JERR_BAD_DCT_COEF);
					num = 0;
					continue;
				case 14:
					goto IL_0251;
				case 15:
				{
					if (num3 > this.ᜂ.\u1732)
					{
						num = 30;
						continue;
					}
					int num4 = (int)A_0[0][0].ᜀ(spr\u1BA7.ᜀ[num3]);
					num = 22;
					continue;
				}
				case 16:
					num = 24;
					continue;
				case 18:
					goto IL_0418;
				case 19:
					goto IL_0418;
				case 20:
				{
					int num4;
					if (num4 >= 0)
					{
						num4 >>= this.ᜂ.\u1734;
						num5 = num4;
						num = 18;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F8;
					default:
						if (false)
						{
						}
						num = 39;
						continue;
					}
					break;
				}
				case 21:
					num2 = 1;
					num = 12;
					continue;
				case 22:
				{
					int num4;
					if (num4 == 0)
					{
						num = 41;
						continue;
					}
					num = 20;
					continue;
				}
				case 23:
					goto IL_0369;
				case 24:
					if (this.ᜊ == 0)
					{
						num = 42;
						continue;
					}
					goto IL_027E;
				case 25:
					if (num6 > 0)
					{
						num = 1;
						continue;
					}
					goto IL_0251;
				case 26:
				{
					int num4;
					if ((num4 >>= 1) == 0)
					{
						num = 8;
						continue;
					}
					num2++;
					num = 40;
					continue;
				}
				case 27:
				{
					int num4;
					if (num4 == 0)
					{
						num = 32;
						continue;
					}
					if (true)
					{
					}
					num = 28;
					continue;
				}
				case 28:
					if (this.ᜇ > 0)
					{
						num = 31;
						continue;
					}
					goto IL_047B;
				case 29:
					goto IL_047B;
				case 30:
					num = 25;
					continue;
				case 31:
					this.ᜁ();
					num = 9;
					continue;
				case 32:
					num6++;
					num = 37;
					continue;
				case 33:
					goto IL_00F4;
				case 34:
					return true;
				case 35:
					if (this.ᜊ == 0)
					{
						num = 11;
						continue;
					}
					goto IL_0438;
				case 36:
					if (num6 <= 15)
					{
						num = 21;
						continue;
					}
					this.ᜂ(this.ᜆ, 240);
					num6 -= 16;
					num = 29;
					continue;
				case 37:
					goto IL_00F4;
				case 38:
					goto IL_0438;
				case 39:
				{
					int num4 = -num4;
					num4 >>= this.ᜂ.\u1734;
					num5 = ~num4;
					num = 19;
					continue;
				}
				case 40:
					goto IL_0109;
				case 41:
					num6++;
					num = 33;
					continue;
				case 42:
					this.ᜊ = this.ᜂ.\u171D;
					this.ᜋ++;
					this.ᜋ &= 7;
					num = 43;
					continue;
				case 43:
					goto IL_027E;
				}
				if (this.ᜂ.\u171D != 0)
				{
					num = 7;
					continue;
				}
				goto IL_0438;
				IL_00F8:
				num = 23;
				continue;
				IL_00F4:
				num3++;
				goto IL_00F8;
				IL_0109:
				num = 26;
				continue;
				IL_01C3:
				this.ᜂ(this.ᜆ, (num6 << 4) + num2);
				this.ᜃ(num5, num2);
				num6 = 0;
				num = 2;
				continue;
				IL_0251:
				num = 3;
				continue;
				IL_027E:
				this.ᜊ--;
				num = 34;
				continue;
				IL_0369:
				num = 15;
				continue;
				IL_0418:
				num = 27;
				continue;
				IL_0438:
				num6 = 0;
				num3 = this.ᜂ.ᜱ;
				num = 10;
				continue;
				IL_047B:
				num = 36;
			}
			return true;
		}
		}
	}

	// Token: 0x060029D5 RID: 10709 RVA: 0x0020C2FC File Offset: 0x0020B2FC
	private new bool ᜂ(spr\u1939[][] A_0)
	{
		int num = 13;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				this.ᜀ(this.ᜋ);
				num = 3;
				continue;
			case 1:
				goto IL_0162;
			case 2:
				this.ᜊ = this.ᜂ.\u171D;
				this.ᜋ++;
				this.ᜋ &= 7;
				num = 1;
				continue;
			case 3:
				goto IL_01B4;
			case 4:
				goto IL_01C6;
			case 5:
				num = 14;
				continue;
			case 6:
				num = 10;
				continue;
			case 7:
				if (this.ᜊ == 0)
				{
					num = 0;
					continue;
				}
				goto IL_01B4;
			case 8:
				goto IL_0086;
			case 9:
			{
				if (num2 >= this.ᜂ.ᜯ)
				{
					if (true)
					{
					}
					num = 6;
					continue;
				}
				int num3 = (int)A_0[num2][0].ᜀ(0);
				this.ᜃ(num3 >> this.ᜂ.\u1734, 1);
				num2++;
				num = 8;
				continue;
			}
			case 10:
				IL_013B:
				if (this.ᜂ.\u171D != 0)
				{
					num = 5;
					continue;
				}
				goto IL_01C6;
			case 11:
				num = 7;
				continue;
			case 12:
				goto IL_0086;
			case 14:
				if (this.ᜊ == 0)
				{
					num = 2;
					continue;
				}
				goto IL_0162;
			}
			if (this.ᜂ.\u171D != 0)
			{
				num = 11;
				continue;
			}
			goto IL_01B4;
			IL_0086:
			num = 9;
			continue;
			IL_01C6:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_013B;
			default:
				goto IL_01DC;
			}
			IL_0162:
			this.ᜊ--;
			num = 4;
			continue;
			IL_01B4:
			num2 = 0;
			num = 12;
		}
		IL_01DC:
		if (false)
		{
		}
		return true;
	}

	// Token: 0x060029D6 RID: 10710 RVA: 0x0020C4EC File Offset: 0x0020B4EC
	private bool ᜁ(spr\u1939[][] A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 26;
			for (;;)
			{
				int num2;
				int num3;
				int num4;
				int[] array;
				int num6;
				int num7;
				int num8;
				int num9;
				int num10;
				switch (num)
				{
				case 0:
					num = 28;
					continue;
				case 1:
					goto IL_010C;
				case 2:
					if (this.ᜂ.\u171D != 0)
					{
						num = 11;
						continue;
					}
					return true;
				case 3:
					num2++;
					num = 17;
					continue;
				case 4:
					if (num3 == 0)
					{
						num = 3;
						continue;
					}
					goto IL_040D;
				case 5:
					goto IL_048B;
				case 6:
					num = 32;
					continue;
				case 7:
					if (num4 < 0)
					{
						num = 21;
						continue;
					}
					goto IL_035B;
				case 8:
					if (this.ᜈ > 937)
					{
						goto IL_01C1;
					}
					goto IL_02A8;
				case 9:
					this.ᜊ = this.ᜂ.\u171D;
					this.ᜋ++;
					this.ᜋ &= 7;
					num = 48;
					continue;
				case 10:
					if (num4 == 1)
					{
						num = 47;
						continue;
					}
					goto IL_0293;
				case 11:
					num = 36;
					continue;
				case 12:
				{
					int num5;
					if (num5 > this.ᜂ.\u1732)
					{
						num = 34;
						continue;
					}
					num3 = array[num5];
					num = 4;
					continue;
				}
				case 13:
					goto IL_051A;
				case 14:
					goto IL_035B;
				case 15:
					goto IL_010C;
				case 16:
					goto IL_048B;
				case 17:
					goto IL_0208;
				case 18:
					if (num6 > this.ᜂ.\u1732)
					{
						num = 43;
						continue;
					}
					num4 = (int)A_0[0][0].ᜀ(spr\u1BA7.ᜀ[num6]);
					num = 7;
					continue;
				case 19:
					goto IL_04B9;
				case 20:
					if (num2 > 15)
					{
						num = 23;
						continue;
					}
					goto IL_0541;
				case 21:
					num4 = -num4;
					num = 14;
					continue;
				case 22:
					goto IL_03D1;
				case 23:
					num = 33;
					continue;
				case 24:
					this.ᜀ(this.ᜋ);
					num = 13;
					continue;
				case 25:
					num = 8;
					continue;
				case 27:
				{
					int num5;
					if (A_0[0][0].ᜀ(spr\u1BA7.ᜀ[num5]) >= 0)
					{
						num = 6;
						continue;
					}
					num = 39;
					continue;
				}
				case 28:
					if (this.ᜊ == 0)
					{
						num = 24;
						continue;
					}
					goto IL_051A;
				case 29:
					goto IL_0541;
				case 30:
					goto IL_040D;
				case 31:
					if (num3 > 1)
					{
						num = 49;
						continue;
					}
					this.ᜁ();
					this.ᜂ(this.ᜆ, (num2 << 4) + 1);
					num = 27;
					continue;
				case 32:
					num7 = 1;
					goto IL_0566;
				case 33:
				{
					int num5;
					if (num5 > num8)
					{
						num = 29;
						continue;
					}
					this.ᜁ();
					this.ᜂ(this.ᜆ, 240);
					num2 -= 16;
					this.ᜁ(num9, num10);
					num9 = 0;
					num10 = 0;
					num = 30;
					continue;
				}
				case 34:
					num = 41;
					continue;
				case 35:
					return true;
				case 36:
					if (this.ᜊ == 0)
					{
						if (true)
						{
						}
						num = 9;
						continue;
					}
					goto IL_02D5;
				case 37:
					if (num10 > 0)
					{
						num = 19;
						continue;
					}
					goto IL_02A8;
				case 38:
					goto IL_0293;
				case 39:
					num7 = 0;
					goto IL_0566;
				case 40:
					if (this.ᜇ != 32767)
					{
						num = 25;
						continue;
					}
					goto IL_03D1;
				case 41:
					if (num2 <= 0)
					{
						num = 46;
						continue;
					}
					goto IL_04B9;
				case 42:
					goto IL_02A8;
				case 43:
				{
					num2 = 0;
					num10 = 0;
					num9 = this.ᜈ;
					int num5 = this.ᜂ.ᜱ;
					num = 15;
					continue;
				}
				case 44:
					goto IL_0208;
				case 45:
					goto IL_0208;
				case 46:
					num = 37;
					continue;
				case 47:
					num8 = num6;
					num = 38;
					continue;
				case 48:
					goto IL_02D5;
				case 49:
					this.ᜉ[num9 + num10] = (char)(num3 & 1);
					num10++;
					num = 44;
					continue;
				}
				if (this.ᜂ.\u171D != 0)
				{
					num = 0;
					continue;
				}
				goto IL_051A;
				IL_010C:
				num = 12;
				continue;
				IL_01C1:
				num = 22;
				continue;
				IL_0208:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01C1;
				default:
				{
					if (false)
					{
					}
					int num5;
					num5++;
					num = 1;
					continue;
				}
				}
				IL_0293:
				num6++;
				num = 16;
				continue;
				IL_02A8:
				num = 2;
				continue;
				IL_02D5:
				this.ᜊ--;
				num = 35;
				continue;
				IL_035B:
				num4 >>= this.ᜂ.\u1734;
				array[num6] = num4;
				num = 10;
				continue;
				IL_03D1:
				this.ᜁ();
				num = 42;
				continue;
				IL_040D:
				num = 20;
				continue;
				IL_048B:
				num = 18;
				continue;
				IL_04B9:
				this.ᜇ++;
				this.ᜈ += num10;
				num = 40;
				continue;
				IL_051A:
				num8 = 0;
				array = new int[64];
				num6 = this.ᜂ.ᜱ;
				num = 5;
				continue;
				IL_0541:
				num = 31;
				continue;
				IL_0566:
				num3 = num7;
				this.ᜃ(num3, 1);
				this.ᜁ(num9, num10);
				num9 = 0;
				num10 = 0;
				num2 = 0;
				num = 45;
			}
			return true;
		}
		}
	}

	// Token: 0x060029D7 RID: 10711 RVA: 0x0020CB20 File Offset: 0x0020BB20
	private void ᜄ()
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
		this.ᜁ();
		this.ᜂ();
	}

	// Token: 0x060029D8 RID: 10712 RVA: 0x0020CB68 File Offset: 0x0020BB68
	private void ᜃ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜁ();
				bool[] array = new bool[4];
				bool flag = this.ᜂ.ᜱ == 0;
				int num = 0;
				int num2 = 21;
				for (;;)
				{
					int num3;
					spr\u1DAF spr_u1DAF;
					spr\u2387 spr_u;
					switch (num2)
					{
					case 0:
						goto IL_00C2;
					case 1:
						num2 = 17;
						continue;
					case 2:
						if (this.ᜂ.\u1733 == 0)
						{
							num2 = 16;
							continue;
						}
						goto IL_0204;
					case 3:
						if (this.ᜂ.\u1715[num3] == null)
						{
							num2 = 19;
							continue;
						}
						goto IL_0171;
					case 4:
						goto IL_018F;
					case 5:
						if (flag)
						{
							num2 = 11;
							continue;
						}
						goto IL_01E1;
					case 6:
						if (flag)
						{
							num2 = 1;
							continue;
						}
						num2 = 3;
						continue;
					case 7:
						if (!array[num3])
						{
							num2 = 13;
							continue;
						}
						goto IL_0204;
					case 8:
						goto IL_0204;
					case 9:
						return;
					case 10:
						goto IL_0171;
					case 11:
						num2 = 2;
						continue;
					case 12:
						goto IL_01E1;
					case 13:
						spr_u1DAF = null;
						num2 = 6;
						continue;
					case 14:
						this.ᜂ.\u1714[num3] = new spr\u1DAF();
						num2 = 0;
						continue;
					case 15:
						if (num >= this.ᜂ.ᜫ)
						{
							num2 = 9;
							continue;
						}
						goto IL_0273;
					case 16:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0273;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num3 = spr_u.ᜆ();
							num2 = 12;
							continue;
						}
						break;
					case 17:
						if (this.ᜂ.\u1714[num3] == null)
						{
							num2 = 14;
							continue;
						}
						goto IL_00C2;
					case 18:
						goto IL_011D;
					case 19:
						this.ᜂ.\u1715[num3] = new spr\u1DAF();
						num2 = 10;
						continue;
					case 20:
						goto IL_011D;
					case 21:
						goto IL_018F;
					}
					break;
					IL_00C2:
					spr_u1DAF = this.ᜂ.\u1714[num3];
					num2 = 20;
					continue;
					IL_011D:
					base.ᜀ(spr_u1DAF, this.ᜍ[num3]);
					array[num3] = true;
					num2 = 8;
					continue;
					IL_0171:
					spr_u1DAF = this.ᜂ.\u1715[num3];
					num2 = 18;
					continue;
					IL_018F:
					num2 = 15;
					continue;
					IL_01E1:
					num2 = 7;
					continue;
					IL_0204:
					num++;
					num2 = 4;
					continue;
					IL_0273:
					spr_u = this.ᜂ.ᜉ()[this.ᜂ.ᜬ[num]];
					num3 = spr_u.ᜈ();
					num2 = 5;
				}
			}
			return;
		}
	}

	// Token: 0x060029D9 RID: 10713 RVA: 0x0020CE60 File Offset: 0x0020BE60
	private void ᜁ(int A_0)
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
		this.ᜂ.ᜊ.ᜁ(A_0);
	}

	// Token: 0x060029DA RID: 10714 RVA: 0x0020CEB0 File Offset: 0x0020BEB0
	private void ᜃ(int A_0, int A_1)
	{
		int num;
		for (;;)
		{
			if (true)
			{
			}
			num = A_0;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					goto IL_0101;
				case 2:
					this.ᜂ.ᜀ(J_MESSAGE_CODE.JERR_HUFF_MISSING_CODE);
					num2 = 4;
					continue;
				case 3:
					if (A_1 == 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_00BC;
				case 4:
					goto IL_00BC;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00CF;
					default:
					{
						if (false)
						{
						}
						int num3;
						if (num3 == 255)
						{
							num2 = 8;
							continue;
						}
						goto IL_0120;
					}
					}
					break;
				case 6:
					goto IL_00DF;
				case 7:
					goto IL_0120;
				case 8:
					this.ᜁ(0);
					num2 = 7;
					continue;
				case 9:
					goto IL_00DF;
				case 10:
					if (this.ᜂ)
					{
						goto IL_00CF;
					}
					num &= (1 << A_1) - 1;
					this.ᜄ += A_1;
					num <<= 24 - this.ᜄ;
					num |= this.ᜃ;
					num2 = 6;
					continue;
				case 11:
				{
					if (this.ᜄ < 8)
					{
						num2 = 1;
						continue;
					}
					int num3 = (num >> 16) & 255;
					this.ᜁ(num3);
					num2 = 5;
					continue;
				}
				}
				break;
				IL_00BC:
				num2 = 10;
				continue;
				IL_00CF:
				num2 = 0;
				continue;
				IL_00DF:
				num2 = 11;
				continue;
				IL_0120:
				num <<= 8;
				this.ᜄ -= 8;
				num2 = 9;
			}
		}
		return;
		IL_0101:
		this.ᜃ = num;
	}

	// Token: 0x060029DB RID: 10715 RVA: 0x0020D050 File Offset: 0x0020C050
	private new void ᜂ()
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
		this.ᜃ(127, 7);
		this.ᜃ = 0;
		this.ᜄ = 0;
	}

	// Token: 0x060029DC RID: 10716 RVA: 0x0020D0A4 File Offset: 0x0020C0A4
	private new void ᜂ(int A_0, int A_1)
	{
		if (this.ᜂ)
		{
			if (true)
			{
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
				this.ᜍ[A_0][A_1] += 1L;
				return;
			}
		}
		this.ᜃ(this.ᜌ[A_0].ᜀ[A_1], (int)this.ᜌ[A_0].ᜁ[A_1]);
	}

	// Token: 0x060029DD RID: 10717 RVA: 0x0020D12C File Offset: 0x0020C12C
	private void ᜁ(int A_0, int A_1)
	{
		int num = 3;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				return;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					goto IL_0094;
				}
				break;
			case 2:
				goto IL_0094;
			case 4:
				if (num2 >= A_1)
				{
					num = 0;
					continue;
				}
				if (true)
				{
				}
				this.ᜃ((int)this.ᜉ[A_0 + num2], 1);
				num2++;
				num = 2;
				continue;
			case 5:
				return;
			}
			if (this.ᜂ)
			{
				num = 5;
				continue;
			}
			num2 = 0;
			num = 1;
			continue;
			IL_0094:
			num = 4;
		}
	}

	// Token: 0x060029DE RID: 10718 RVA: 0x0020D1EC File Offset: 0x0020C1EC
	private void ᜁ()
	{
		int num = 8;
		for (;;)
		{
			int num3;
			switch (num)
			{
			case 0:
				goto IL_0135;
			case 1:
				goto IL_0135;
			case 2:
			{
				int num2 = this.ᜇ;
				num3 = 0;
				num = 1;
				continue;
			}
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0099;
				default:
					if (false)
					{
					}
					num = 9;
					continue;
				}
				break;
			case 4:
				this.ᜂ.ᜀ(J_MESSAGE_CODE.JERR_HUFF_MISSING_CODE);
				num = 12;
				continue;
			case 5:
				return;
			case 6:
				this.ᜃ(this.ᜇ, num3);
				num = 11;
				continue;
			case 7:
				if (num3 != 0)
				{
					num = 6;
					continue;
				}
				goto IL_00AF;
			case 9:
				if (num3 > 14)
				{
					num = 4;
					continue;
				}
				goto IL_005D;
			case 10:
			{
				int num2;
				if ((num2 >>= 1) == 0)
				{
					num = 3;
					continue;
				}
				num3++;
				num = 0;
				continue;
			}
			case 11:
				goto IL_00AF;
			case 12:
				goto IL_0099;
			}
			if (this.ᜇ > 0)
			{
				num = 2;
				continue;
			}
			break;
			IL_005D:
			this.ᜂ(this.ᜆ, num3 << 4);
			num = 7;
			continue;
			IL_0099:
			goto IL_005D;
			IL_00AF:
			if (true)
			{
			}
			this.ᜇ = 0;
			this.ᜁ(0, this.ᜈ);
			this.ᜈ = 0;
			num = 5;
			continue;
			IL_0135:
			num = 10;
		}
	}

	// Token: 0x060029DF RID: 10719 RVA: 0x0020D378 File Offset: 0x0020C378
	private new void ᜀ(int A_0)
	{
		for (;;)
		{
			this.ᜁ();
			int num = 4;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					goto IL_00E6;
				case 1:
				{
					int num2;
					if (num2 >= this.ᜂ.ᜫ)
					{
						num = 8;
						continue;
					}
					this.ᜅ[num2] = 0;
					num2++;
					num = 6;
					continue;
				}
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00E6;
					default:
						if (false)
						{
						}
						goto IL_00DB;
					}
					break;
				case 3:
				{
					int num2 = 0;
					num = 5;
					continue;
				}
				case 4:
					if (!this.ᜂ)
					{
						num = 7;
						continue;
					}
					goto IL_00DB;
				case 5:
					goto IL_0061;
				case 6:
					goto IL_0061;
				case 7:
					this.ᜂ();
					this.ᜁ(255);
					this.ᜁ(208 + A_0);
					num = 2;
					continue;
				case 8:
					return;
				}
				break;
				IL_0061:
				num = 1;
				continue;
				IL_00DB:
				num = 0;
				continue;
				IL_00E6:
				if (this.ᜂ.ᜱ != 0)
				{
					goto IL_011D;
				}
				num = 3;
			}
		}
		return;
		IL_011D:
		this.ᜇ = 0;
		this.ᜈ = 0;
	}

	// Token: 0x060029E0 RID: 10720 RVA: 0x0020D4B0 File Offset: 0x0020C4B0
	private new static int ᜀ(int A_0, int A_1)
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
		return A_0 >> A_1;
	}

	// Token: 0x0400212C RID: 8492
	private new const int ᜀ = 1000;

	// Token: 0x0400212D RID: 8493
	private spr\u1A5A.MCUEncoder ᜁ;

	// Token: 0x0400212E RID: 8494
	private new bool ᜂ;

	// Token: 0x0400212F RID: 8495
	private int ᜃ;

	// Token: 0x04002130 RID: 8496
	private int ᜄ;

	// Token: 0x04002131 RID: 8497
	private int[] ᜅ = new int[4];

	// Token: 0x04002132 RID: 8498
	private int ᜆ;

	// Token: 0x04002133 RID: 8499
	private int ᜇ;

	// Token: 0x04002134 RID: 8500
	private int ᜈ;

	// Token: 0x04002135 RID: 8501
	private char[] ᜉ;

	// Token: 0x04002136 RID: 8502
	private int ᜊ;

	// Token: 0x04002137 RID: 8503
	private int ᜋ;

	// Token: 0x04002138 RID: 8504
	private spr\u22CA.ᜀ[] ᜌ = new spr\u22CA.ᜀ[4];

	// Token: 0x04002139 RID: 8505
	private long[][] ᜍ = new long[4][];

	// Token: 0x020005A4 RID: 1444
	private enum MCUEncoder
	{
		// Token: 0x0400213B RID: 8507
		mcu_DC_first_encoder,
		// Token: 0x0400213C RID: 8508
		mcu_AC_first_encoder,
		// Token: 0x0400213D RID: 8509
		mcu_DC_refine_encoder,
		// Token: 0x0400213E RID: 8510
		mcu_AC_refine_encoder
	}
}
