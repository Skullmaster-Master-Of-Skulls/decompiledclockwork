using System;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;

// Token: 0x02000A18 RID: 2584
internal class spr\u235F : spr\u2434
{
	// Token: 0x06004FDA RID: 20442 RVA: 0x00405714 File Offset: 0x00404714
	public spr\u235F(spr\u1A55 A_0)
	{
		this.ᜄ = A_0;
		for (int i = 0; i < 4; i++)
		{
			this.ᜄ[i] = null;
		}
		A_0.ᜠ = new int[A_0.ᜃ][];
		for (int j = 0; j < A_0.ᜃ; j++)
		{
			A_0.ᜠ[j] = new int[64];
		}
		for (int k = 0; k < A_0.ᜃ; k++)
		{
			for (int l = 0; l < 64; l++)
			{
				A_0.ᜠ[k][l] = -1;
			}
		}
	}

	// Token: 0x06004FDB RID: 20443 RVA: 0x004057C4 File Offset: 0x004047C4
	public override void ᜀ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				bool flag = false;
				bool flag2 = this.ᜄ.\u173E == 0;
				int num = 11;
				for (;;)
				{
					int num2;
					int num4;
					int num5;
					int num6;
					switch (num)
					{
					case 0:
						goto IL_07AB;
					case 1:
						goto IL_05B6;
					case 2:
						goto IL_0384;
					case 3:
					{
						if (num2 >= this.ᜄ.\u1738)
						{
							if (true)
							{
							}
							num = 55;
							continue;
						}
						spr\u2387 spr_u = this.ᜄ.\u1719()[this.ᜄ.\u1739[num2]];
						num = 41;
						continue;
					}
					case 4:
						goto IL_078D;
					case 5:
					{
						int num3;
						if (this.ᜄ.ᝀ != num3)
						{
							num = 60;
							continue;
						}
						goto IL_026D;
					}
					case 6:
						num = 28;
						continue;
					case 7:
						goto IL_0699;
					case 8:
					{
						if (num4 > this.ᜄ.\u173F)
						{
							num = 52;
							continue;
						}
						int num3 = this.ᜄ.ᜠ[num5][num4];
						num = 29;
						continue;
					}
					case 9:
						if (flag2)
						{
							num = 57;
							continue;
						}
						this.ᜀ = spr\u235F.MCUDecoder.mcu_AC_first_decoder;
						goto IL_07E0;
					case 10:
						if (this.ᜄ.\u173E <= this.ᜄ.\u173F)
						{
							num = 27;
							continue;
						}
						goto IL_01FC;
					case 11:
						if (flag2)
						{
							num = 45;
							continue;
						}
						num = 10;
						continue;
					case 12:
						this.ᜄ.ᜁ(J_MESSAGE_CODE.JWRN_BOGUS_PROGRESSION, new object[] { num5, 0 });
						num = 4;
						continue;
					case 13:
						goto IL_0384;
					case 14:
						goto IL_05C9;
					case 15:
						flag = true;
						num = 2;
						continue;
					case 16:
						if (flag2)
						{
							goto IL_078D;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_07E0;
						default:
							if (false)
							{
							}
							num = 6;
							continue;
						}
						break;
					case 17:
						if (this.ᜄ.\u173F >= 64)
						{
							num = 62;
							continue;
						}
						goto IL_05C9;
					case 18:
						goto IL_0699;
					case 19:
						goto IL_0699;
					case 20:
						goto IL_0699;
					case 21:
						num = 26;
						continue;
					case 22:
						num = 33;
						continue;
					case 23:
						goto IL_05F7;
					case 24:
						goto IL_026D;
					case 25:
						goto IL_0639;
					case 26:
						if (this.ᜄ.ᝀ == 0)
						{
							num = 31;
							continue;
						}
						num = 36;
						continue;
					case 27:
						num = 17;
						continue;
					case 28:
						if (this.ᜄ.ᜠ[num5][0] < 0)
						{
							num = 12;
							continue;
						}
						goto IL_078D;
					case 29:
					{
						int num3;
						if (num3 < 0)
						{
							num = 61;
							continue;
						}
						goto IL_0639;
					}
					case 30:
						flag = true;
						num = 13;
						continue;
					case 31:
						num = 9;
						continue;
					case 32:
						flag = true;
						num = 50;
						continue;
					case 33:
						if (this.ᜄ.ᝁ != this.ᜄ.ᝀ - 1)
						{
							num = 39;
							continue;
						}
						goto IL_0552;
					case 34:
						goto IL_02F1;
					case 35:
						goto IL_0552;
					case 36:
						if (flag2)
						{
							num = 46;
							continue;
						}
						this.ᜀ = spr\u235F.MCUDecoder.mcu_AC_refine_decoder;
						num = 20;
						continue;
					case 37:
						goto IL_05F7;
					case 38:
						goto IL_0767;
					case 39:
						flag = true;
						num = 35;
						continue;
					case 40:
						if (this.ᜄ.ᝀ != 0)
						{
							num = 22;
							continue;
						}
						goto IL_0552;
					case 41:
					{
						if (flag2)
						{
							num = 49;
							continue;
						}
						spr\u2387 spr_u;
						base.ᜀ(false, spr_u.ᜈ(), ref this.ᜄ[spr_u.ᜈ()]);
						this.ᜅ = this.ᜄ[spr_u.ᜈ()];
						num = 42;
						continue;
					}
					case 42:
						goto IL_0767;
					case 43:
						goto IL_02F1;
					case 44:
						if (num6 >= this.ᜄ.\u1738)
						{
							num = 21;
							continue;
						}
						num5 = this.ᜄ.\u1719()[this.ᜄ.\u1739[num6]].ᜂ();
						num = 16;
						continue;
					case 45:
						num = 56;
						continue;
					case 46:
						this.ᜀ = spr\u235F.MCUDecoder.mcu_DC_refine_decoder;
						num = 18;
						continue;
					case 47:
						if (this.ᜄ.ᝀ == 0)
						{
							num = 48;
							continue;
						}
						goto IL_0767;
					case 48:
					{
						spr\u2387 spr_u;
						base.ᜀ(true, spr_u.ᜆ(), ref this.ᜄ[spr_u.ᜆ()]);
						num = 38;
						continue;
					}
					case 49:
						num = 47;
						continue;
					case 50:
						goto IL_0596;
					case 51:
						if (flag)
						{
							num = 53;
							continue;
						}
						goto IL_05B6;
					case 52:
						num6++;
						num = 59;
						continue;
					case 53:
						this.ᜄ.ᜀ(J_MESSAGE_CODE.JERR_BAD_PROGRESSION, new object[]
						{
							this.ᜄ.\u173E,
							this.ᜄ.\u173F,
							this.ᜄ.ᝀ,
							this.ᜄ.ᝁ
						});
						num = 1;
						continue;
					case 54:
						if (this.ᜄ.\u1738 != 1)
						{
							num = 30;
							continue;
						}
						goto IL_0384;
					case 55:
						goto IL_0323;
					case 56:
						if (this.ᜄ.\u173F != 0)
						{
							num = 15;
							continue;
						}
						goto IL_0384;
					case 57:
						this.ᜀ = spr\u235F.MCUDecoder.mcu_DC_first_decoder;
						num = 7;
						continue;
					case 58:
						if (this.ᜄ.ᝁ > 13)
						{
							num = 32;
							continue;
						}
						goto IL_0596;
					case 59:
						goto IL_07AB;
					case 60:
						this.ᜄ.ᜁ(J_MESSAGE_CODE.JWRN_BOGUS_PROGRESSION, new object[] { num5, num4 });
						num = 24;
						continue;
					case 61:
					{
						int num3 = 0;
						num = 25;
						continue;
					}
					case 62:
						goto IL_01FC;
					}
					break;
					IL_01FC:
					flag = true;
					num = 14;
					continue;
					IL_026D:
					this.ᜄ.ᜠ[num5][num4] = this.ᜄ.ᝁ;
					num4++;
					num = 37;
					continue;
					IL_02F1:
					num = 3;
					continue;
					IL_0384:
					num = 40;
					continue;
					IL_0552:
					num = 58;
					continue;
					IL_0596:
					num = 51;
					continue;
					IL_05B6:
					num6 = 0;
					num = 0;
					continue;
					IL_05C9:
					num = 54;
					continue;
					IL_05F7:
					num = 8;
					continue;
					IL_0639:
					num = 5;
					continue;
					IL_0699:
					num2 = 0;
					num = 43;
					continue;
					IL_0767:
					this.ᜂ.ᜁ[num2] = 0;
					num2++;
					num = 34;
					continue;
					IL_078D:
					num4 = this.ᜄ.\u173E;
					num = 23;
					continue;
					IL_07AB:
					num = 44;
					continue;
					IL_07E0:
					num = 19;
				}
			}
			IL_0323:
			this.ᜁ.ᜁ = 0;
			this.ᜁ.ᜀ = 0;
			this.ᜅ = false;
			this.ᜂ.ᜀ = 0;
			this.ᜃ = this.ᜄ.ᜧ;
			return;
		}
	}

	// Token: 0x06004FDC RID: 20444 RVA: 0x00406018 File Offset: 0x00405018
	public override bool ᜀ(spr\u1939[] A_0)
	{
		for (;;)
		{
			IL_0014:
			spr\u235F.MCUDecoder mcudecoder = this.ᜀ;
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					switch (mcudecoder)
					{
					case spr\u235F.MCUDecoder.mcu_DC_first_decoder:
						goto IL_0089;
					case spr\u235F.MCUDecoder.mcu_AC_first_decoder:
						goto IL_006F;
					case spr\u235F.MCUDecoder.mcu_DC_refine_decoder:
						goto IL_004B;
					case spr\u235F.MCUDecoder.mcu_AC_refine_decoder:
						goto IL_0081;
					default:
						num = 1;
						continue;
					}
					break;
				case 1:
					num = 2;
					continue;
				case 2:
					goto IL_007F;
				}
				goto IL_0014;
			}
			IL_004B:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0061;
			}
		}
		IL_0061:
		if (false)
		{
		}
		return this.ᜂ(A_0);
		IL_006F:
		return this.ᜃ(A_0);
		IL_007F:
		this.ᜄ.ᜀ(J_MESSAGE_CODE.JERR_NOTIMPL);
		return false;
		IL_0081:
		return this.ᜁ(A_0);
		IL_0089:
		return this.ᜄ(A_0);
	}

	// Token: 0x06004FDD RID: 20445 RVA: 0x004060D0 File Offset: 0x004050D0
	private new bool ᜄ(spr\u1939[] A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 14;
			for (;;)
			{
				spr\u235F.ᜀ ᜀ;
				int num4;
				int num5;
				int num6;
				switch (num)
				{
				case 0:
				{
					spr\u21AD spr_u21AD = default(spr\u21AD);
					int num2;
					int num3;
					base.ᜀ(this.ᜁ, out num2, out num3, ref spr_u21AD);
					ᜀ = new spr\u235F.ᜀ();
					ᜀ.ᜀ(this.ᜂ);
					num4 = 0;
					num = 17;
					continue;
				}
				case 1:
					if (!this.ᜁ())
					{
						num = 5;
						continue;
					}
					goto IL_0172;
				case 2:
					if (num4 >= this.ᜄ.\u173C)
					{
						num = 13;
						continue;
					}
					num5 = this.ᜄ.\u173D[num4];
					num = 4;
					continue;
				case 3:
					goto IL_016B;
				case 4:
				{
					spr\u21AD spr_u21AD;
					int num2;
					int num3;
					if (!spr\u2434.ᜀ(out num6, ref spr_u21AD, this.ᜄ[this.ᜄ.\u1719()[this.ᜄ.\u1739[num5]].ᜆ()], ref num2, ref num3))
					{
						num = 16;
						continue;
					}
					num = 7;
					continue;
				}
				case 5:
					return false;
				case 6:
					if (true)
					{
					}
					num = 10;
					continue;
				case 7:
					if (num6 != 0)
					{
						num = 18;
						continue;
					}
					goto IL_00B0;
				case 8:
					if (this.ᜅ)
					{
						goto IL_02F0;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00FC;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				case 9:
				{
					spr\u21AD spr_u21AD;
					int num2;
					int num3;
					if (!spr\u2434.ᜀ(ref spr_u21AD, num6, ref num2, ref num3))
					{
						num = 12;
						continue;
					}
					int num7 = spr\u2434.ᜀ(num6, num2, ref num3);
					num6 = spr\u2434.ᜀ(num7, num6);
					num = 11;
					continue;
				}
				case 10:
					if (this.ᜃ == 0)
					{
						num = 15;
						continue;
					}
					goto IL_0172;
				case 11:
					goto IL_00B0;
				case 12:
					return false;
				case 13:
				{
					int num2;
					int num3;
					spr\u2434.ᜀ(ref this.ᜁ, num2, num3);
					this.ᜂ.ᜀ(ᜀ);
					num = 3;
					continue;
				}
				case 15:
					goto IL_00FC;
				case 16:
					return false;
				case 17:
					goto IL_01BD;
				case 18:
					num = 9;
					continue;
				case 19:
					goto IL_01BD;
				}
				if (this.ᜄ.ᜧ != 0)
				{
					num = 6;
					continue;
				}
				goto IL_0172;
				IL_00B0:
				num6 += ᜀ.ᜁ[num5];
				ᜀ.ᜁ[num5] = num6;
				A_0[num4].ᜀ(0, (short)(num6 << this.ᜄ.ᝁ));
				num4++;
				num = 19;
				continue;
				IL_00FC:
				num = 1;
				continue;
				IL_0172:
				num = 8;
				continue;
				IL_01BD:
				num = 2;
			}
			return false;
			IL_016B:
			IL_02F0:
			this.ᜃ--;
			return true;
		}
		}
	}

	// Token: 0x06004FDE RID: 20446 RVA: 0x004063DC File Offset: 0x004053DC
	private bool ᜃ(spr\u1939[] A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 10;
			for (;;)
			{
				int num2;
				int num4;
				int num5;
				int num6;
				switch (num)
				{
				case 0:
					if (!this.ᜁ())
					{
						num = 13;
						continue;
					}
					goto IL_02A6;
				case 1:
					return false;
				case 2:
					num = 11;
					continue;
				case 3:
					return false;
				case 4:
					if (num2 > this.ᜄ.\u173F)
					{
						num = 5;
						continue;
					}
					num = 25;
					continue;
				case 5:
					goto IL_0165;
				case 6:
				{
					int num3;
					num2 += num3;
					num = 20;
					continue;
				}
				case 7:
					num = 0;
					continue;
				case 8:
				{
					int num3;
					if (num3 == 15)
					{
						num = 29;
						continue;
					}
					num4 = 1 << num3;
					num = 30;
					continue;
				}
				case 9:
					goto IL_030D;
				case 11:
				{
					int num3;
					spr\u21AD spr_u21AD;
					if (!spr\u2434.ᜀ(ref spr_u21AD, num3, ref num5, ref num6))
					{
						num = 1;
						continue;
					}
					num3 = spr\u2434.ᜀ(num3, num5, ref num6);
					num4 += num3;
					num = 9;
					continue;
				}
				case 12:
					goto IL_020E;
				case 13:
					return false;
				case 14:
					goto IL_01DF;
				case 15:
					goto IL_020E;
				case 16:
					num4--;
					num = 12;
					continue;
				case 17:
					goto IL_02B2;
				case 18:
					if (this.ᜃ == 0)
					{
						num = 7;
						continue;
					}
					goto IL_02A6;
				case 19:
					num = 18;
					continue;
				case 20:
				{
					spr\u21AD spr_u21AD;
					int num7;
					if (!spr\u2434.ᜀ(ref spr_u21AD, num7, ref num5, ref num6))
					{
						num = 3;
						continue;
					}
					int num3 = spr\u2434.ᜀ(num7, num5, ref num6);
					num7 = spr\u2434.ᜀ(num3, num7);
					A_0[0].ᜀ(spr\u1BA7.ᜀ[num2], (short)(num7 << this.ᜄ.ᝁ));
					num = 23;
					continue;
				}
				case 21:
					goto IL_0226;
				case 22:
					goto IL_0165;
				case 23:
					goto IL_014A;
				case 24:
				{
					if (num4 > 0)
					{
						num = 16;
						continue;
					}
					spr\u21AD spr_u21AD = default(spr\u21AD);
					base.ᜀ(this.ᜁ, out num5, out num6, ref spr_u21AD);
					num2 = this.ᜄ.\u173E;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02B2;
					default:
						if (false)
						{
						}
						num = 32;
						continue;
					}
					break;
				}
				case 25:
				{
					spr\u21AD spr_u21AD;
					int num7;
					if (!spr\u2434.ᜀ(out num7, ref spr_u21AD, this.ᜅ, ref num5, ref num6))
					{
						num = 28;
						continue;
					}
					int num3 = num7 >> 4;
					num7 &= 15;
					num = 26;
					continue;
				}
				case 26:
				{
					if (true)
					{
					}
					int num7;
					if (num7 != 0)
					{
						num = 6;
						continue;
					}
					num = 8;
					continue;
				}
				case 27:
					num4 = this.ᜂ.ᜀ;
					num = 24;
					continue;
				case 28:
					return false;
				case 29:
					num2 += 15;
					num = 31;
					continue;
				case 30:
				{
					int num3;
					if (num3 != 0)
					{
						num = 2;
						continue;
					}
					goto IL_030D;
				}
				case 31:
					goto IL_014A;
				case 32:
					goto IL_01DF;
				}
				if (this.ᜄ.ᜧ != 0)
				{
					num = 19;
					continue;
				}
				goto IL_02A6;
				IL_014A:
				num2++;
				num = 14;
				continue;
				IL_0165:
				spr\u2434.ᜀ(ref this.ᜁ, num5, num6);
				num = 15;
				continue;
				IL_01DF:
				num = 4;
				continue;
				IL_020E:
				this.ᜂ.ᜀ = num4;
				num = 21;
				continue;
				IL_02A6:
				num = 17;
				continue;
				IL_02B2:
				if (!this.ᜅ)
				{
					num = 27;
					continue;
				}
				goto IL_0418;
				IL_030D:
				num4--;
				num = 22;
			}
			return false;
			IL_0226:
			IL_0418:
			this.ᜃ--;
			return true;
		}
		}
	}

	// Token: 0x06004FDF RID: 20447 RVA: 0x00406810 File Offset: 0x00405810
	private bool ᜂ(spr\u1939[] A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 13;
			int num2;
			int num3;
			for (;;)
			{
				spr\u21AD spr_u21AD;
				int num4;
				switch (num)
				{
				case 0:
					return false;
				case 1:
					goto IL_00D6;
				case 2:
					goto IL_0159;
				case 3:
					return false;
				case 4:
					if (this.ᜃ == 0)
					{
						num = 10;
						continue;
					}
					goto IL_0181;
				case 5:
					goto IL_0159;
				case 6:
					if (!spr\u2434.ᜀ(ref spr_u21AD, 1, ref num2, ref num3))
					{
						num = 0;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0135;
					default:
						if (false)
						{
						}
						num = 12;
						continue;
					}
					break;
				case 7:
					if (!this.ᜁ())
					{
						num = 3;
						continue;
					}
					goto IL_0181;
				case 8:
					goto IL_017F;
				case 9:
					num = 4;
					continue;
				case 10:
					num = 7;
					continue;
				case 11:
				{
					if (true)
					{
					}
					spr\u1939 spr_u;
					(spr_u = A_0[num4]).ᜀ(0, spr_u.ᜀ(0) | (short)(1 << this.ᜄ.ᝁ));
					num = 1;
					continue;
				}
				case 12:
					goto IL_0135;
				case 14:
					if (num4 >= this.ᜄ.\u173C)
					{
						num = 8;
						continue;
					}
					num = 6;
					continue;
				}
				if (this.ᜄ.ᜧ != 0)
				{
					num = 9;
					continue;
				}
				goto IL_0181;
				IL_00D6:
				num4++;
				num = 2;
				continue;
				IL_0135:
				if (spr\u2434.ᜀ(1, num2, ref num3) != 0)
				{
					num = 11;
					continue;
				}
				goto IL_00D6;
				IL_0159:
				num = 14;
				continue;
				IL_0181:
				spr_u21AD = default(spr\u21AD);
				base.ᜀ(this.ᜁ, out num2, out num3, ref spr_u21AD);
				num4 = 0;
				num = 5;
			}
			return false;
			IL_017F:
			spr\u2434.ᜀ(ref this.ᜁ, num2, num3);
			this.ᜃ--;
			return true;
		}
		}
	}

	// Token: 0x06004FE0 RID: 20448 RVA: 0x00406A20 File Offset: 0x00405A20
	private new bool ᜁ(spr\u1939[] A_0)
	{
		switch (0)
		{
		default:
		{
			int[] array;
			int num18;
			for (;;)
			{
				int num = 1 << this.ᜄ.ᝁ;
				int num2 = -1 << this.ᜄ.ᝁ;
				int num3 = 8;
				for (;;)
				{
					int num5;
					int num6;
					int num7;
					short num8;
					int num10;
					int num13;
					switch (num3)
					{
					case 0:
					{
						spr\u21AD spr_u21AD;
						int num4;
						if (!spr\u2434.ᜀ(ref spr_u21AD, num4, ref num5, ref num6))
						{
							num3 = 62;
							continue;
						}
						num4 = spr\u2434.ᜀ(num4, num5, ref num6);
						num7 += num4;
						num3 = 43;
						continue;
					}
					case 1:
						goto IL_08A0;
					case 2:
						num3 = 26;
						continue;
					case 3:
					{
						if (num8 >= 0)
						{
							num3 = 6;
							continue;
						}
						spr\u1939 spr_u;
						int num9;
						(spr_u = A_0[0]).ᜀ(num9 = num10, spr_u.ᜀ(num9) + (short)num2);
						num3 = 33;
						continue;
					}
					case 4:
					{
						spr\u21AD spr_u21AD;
						if (!spr\u2434.ᜀ(ref spr_u21AD, 1, ref num5, ref num6))
						{
							num3 = 54;
							continue;
						}
						if (true)
						{
						}
						num3 = 19;
						continue;
					}
					case 5:
						goto IL_07B0;
					case 6:
					{
						spr\u1939 spr_u2;
						int num11;
						(spr_u2 = A_0[0]).ᜀ(num11 = num10, spr_u2.ᜀ(num11) + (short)num);
						num3 = 70;
						continue;
					}
					case 7:
						num3 = 3;
						continue;
					case 8:
						if (this.ᜄ.ᜧ != 0)
						{
							num3 = 60;
							continue;
						}
						goto IL_075D;
					case 9:
						num7--;
						num3 = 18;
						continue;
					case 10:
						goto IL_02DB;
					case 11:
						goto IL_06DF;
					case 12:
					{
						short num12;
						if (num12 != 0)
						{
							num3 = 25;
							continue;
						}
						goto IL_065E;
					}
					case 13:
						if (num7 == 0)
						{
							num3 = 56;
							continue;
						}
						goto IL_07B0;
					case 14:
					{
						if (num13 > this.ᜄ.\u173F)
						{
							num3 = 9;
							continue;
						}
						int num14 = spr\u1BA7.ᜀ[num13];
						short num12 = A_0[0].ᜀ(num14);
						num3 = 12;
						continue;
					}
					case 15:
						goto IL_0268;
					case 16:
					{
						int num14;
						spr\u1939 spr_u3;
						int num15;
						(spr_u3 = A_0[0]).ᜀ(num15 = num14, spr_u3.ᜀ(num15) + (short)num);
						num3 = 20;
						continue;
					}
					case 17:
						goto IL_062B;
					case 18:
						goto IL_07FF;
					case 19:
					{
						if (spr\u2434.ᜀ(1, num5, ref num6) != 0)
						{
							goto IL_03E4;
						}
						int num16 = num2;
						num3 = 27;
						continue;
					}
					case 20:
						goto IL_065E;
					case 21:
						if (num13 > this.ᜄ.\u173F)
						{
							num3 = 5;
							continue;
						}
						num3 = 53;
						continue;
					case 22:
						this.ᜄ.ᜁ(J_MESSAGE_CODE.JWRN_HUFF_BAD_CODE);
						num3 = 10;
						continue;
					case 23:
						if (!this.ᜁ())
						{
							num3 = 44;
							continue;
						}
						goto IL_075D;
					case 24:
					{
						int num4;
						if (--num4 >= 0)
						{
							num3 = 42;
							continue;
						}
						goto IL_08A0;
					}
					case 25:
						num3 = 71;
						continue;
					case 26:
						goto IL_06DF;
					case 27:
						goto IL_05CB;
					case 28:
						if (num8 != 0)
						{
							num3 = 61;
							continue;
						}
						num3 = 24;
						continue;
					case 29:
						if (this.ᜃ == 0)
						{
							num3 = 48;
							continue;
						}
						goto IL_075D;
					case 30:
					{
						int num4;
						if (num4 != 0)
						{
							num3 = 69;
							continue;
						}
						goto IL_07B0;
					}
					case 31:
						if (spr\u2434.ᜀ(1, num5, ref num6) != 0)
						{
							num3 = 36;
							continue;
						}
						goto IL_065E;
					case 32:
						if (num7 > 0)
						{
							num3 = 2;
							continue;
						}
						goto IL_07FF;
					case 33:
						goto IL_0495;
					case 34:
					{
						int num4;
						num7 = 1 << num4;
						num3 = 30;
						continue;
					}
					case 35:
						goto IL_065E;
					case 36:
						num3 = 37;
						continue;
					case 37:
					{
						short num12;
						if (((int)num12 & num) != 0)
						{
							goto IL_065E;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_03E4;
						default:
							if (false)
							{
							}
							num3 = 58;
							continue;
						}
						break;
					}
					case 38:
					{
						int num16;
						if (num16 != 0)
						{
							num3 = 40;
							continue;
						}
						goto IL_0268;
					}
					case 39:
					{
						int num16;
						if (num16 != 0)
						{
							num3 = 45;
							continue;
						}
						num3 = 41;
						continue;
					}
					case 40:
					{
						int num17 = spr\u1BA7.ᜀ[num13];
						int num16;
						A_0[0].ᜀ(num17, (short)num16);
						array[num18++] = num17;
						num3 = 15;
						continue;
					}
					case 41:
					{
						int num4;
						if (num4 != 15)
						{
							num3 = 34;
							continue;
						}
						goto IL_05CB;
					}
					case 42:
						goto IL_0495;
					case 43:
						goto IL_07B0;
					case 44:
						return false;
					case 45:
						num3 = 68;
						continue;
					case 46:
						goto IL_0825;
					case 47:
						goto IL_0263;
					case 48:
						num3 = 23;
						continue;
					case 49:
						if (((int)num8 & num) == 0)
						{
							num3 = 7;
							continue;
						}
						goto IL_0495;
					case 50:
					{
						spr\u21AD spr_u21AD = default(spr\u21AD);
						base.ᜀ(this.ᜁ, out num5, out num6, ref spr_u21AD);
						num7 = this.ᜂ.ᜀ;
						num18 = 0;
						array = new int[64];
						num13 = this.ᜄ.\u173E;
						num3 = 13;
						continue;
					}
					case 51:
						if (spr\u2434.ᜀ(1, num5, ref num6) != 0)
						{
							num3 = 66;
							continue;
						}
						goto IL_0495;
					case 52:
						goto IL_05CB;
					case 53:
					{
						spr\u21AD spr_u21AD;
						int num16;
						if (!spr\u2434.ᜀ(out num16, ref spr_u21AD, this.ᜅ, ref num5, ref num6))
						{
							num3 = 47;
							continue;
						}
						int num4 = num16 >> 4;
						num16 &= 15;
						num3 = 39;
						continue;
					}
					case 54:
						goto IL_0304;
					case 55:
					{
						int num16 = num;
						num3 = 52;
						continue;
					}
					case 56:
						num3 = 64;
						continue;
					case 57:
						goto IL_0659;
					case 58:
						num3 = 72;
						continue;
					case 59:
					{
						spr\u21AD spr_u21AD;
						if (!spr\u2434.ᜀ(ref spr_u21AD, 1, ref num5, ref num6))
						{
							num3 = 57;
							continue;
						}
						num3 = 51;
						continue;
					}
					case 60:
						num3 = 29;
						continue;
					case 61:
						num3 = 59;
						continue;
					case 62:
						goto IL_0493;
					case 63:
						if (!this.ᜅ)
						{
							num3 = 50;
							continue;
						}
						goto IL_08D0;
					case 64:
						goto IL_018D;
					case 65:
						if (num13 > this.ᜄ.\u173F)
						{
							num3 = 1;
							continue;
						}
						goto IL_05CB;
					case 66:
						num3 = 49;
						continue;
					case 67:
						goto IL_018D;
					case 68:
					{
						int num16;
						if (num16 != 1)
						{
							num3 = 22;
							continue;
						}
						goto IL_02DB;
					}
					case 69:
						num3 = 0;
						continue;
					case 70:
						goto IL_0495;
					case 71:
					{
						spr\u21AD spr_u21AD;
						if (!spr\u2434.ᜀ(ref spr_u21AD, 1, ref num5, ref num6))
						{
							num3 = 17;
							continue;
						}
						num3 = 31;
						continue;
					}
					case 72:
					{
						short num12;
						if (num12 >= 0)
						{
							num3 = 16;
							continue;
						}
						int num14;
						spr\u1939 spr_u4;
						int num19;
						(spr_u4 = A_0[0]).ᜀ(num19 = num14, spr_u4.ᜀ(num19) + (short)num2);
						num3 = 35;
						continue;
					}
					}
					break;
					IL_018D:
					num3 = 21;
					continue;
					IL_0268:
					num13++;
					num3 = 67;
					continue;
					IL_02DB:
					num3 = 4;
					continue;
					IL_03E4:
					num3 = 55;
					continue;
					IL_0495:
					num13++;
					num3 = 65;
					continue;
					IL_05CB:
					num10 = spr\u1BA7.ᜀ[num13];
					num8 = A_0[0].ᜀ(num10);
					num3 = 28;
					continue;
					IL_065E:
					num13++;
					num3 = 11;
					continue;
					IL_06DF:
					num3 = 14;
					continue;
					IL_075D:
					num3 = 63;
					continue;
					IL_07B0:
					num3 = 32;
					continue;
					IL_07FF:
					spr\u2434.ᜀ(ref this.ᜁ, num5, num6);
					this.ᜂ.ᜀ = num7;
					num3 = 46;
					continue;
					IL_08A0:
					num3 = 38;
				}
			}
			IL_0263:
			spr\u235F.ᜀ(A_0, array, num18);
			return false;
			IL_0304:
			spr\u235F.ᜀ(A_0, array, num18);
			return false;
			IL_0493:
			spr\u235F.ᜀ(A_0, array, num18);
			return false;
			IL_062B:
			spr\u235F.ᜀ(A_0, array, num18);
			return false;
			IL_0659:
			spr\u235F.ᜀ(A_0, array, num18);
			return false;
			IL_0825:
			IL_08D0:
			this.ᜃ--;
			return true;
		}
		}
	}

	// Token: 0x06004FE1 RID: 20449 RVA: 0x0040730C File Offset: 0x0040630C
	private new bool ᜁ()
	{
		for (;;)
		{
			IL_002C:
			this.ᜄ.ᝈ.ᜀ(this.ᜁ.ᜁ / 8);
			this.ᜁ.ᜁ = 0;
			for (;;)
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return true;
					case 1:
						goto IL_0133;
					case 2:
						if (this.ᜄ.ᝂ == 0)
						{
							num = 7;
							continue;
						}
						return true;
					case 3:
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
					case 4:
						this.ᜂ.ᜀ = 0;
						this.ᜃ = this.ᜄ.ᜧ;
						if (true)
						{
						}
						num = 2;
						continue;
					case 5:
					{
						int num2;
						if (num2 >= this.ᜄ.\u1738)
						{
							num = 4;
							continue;
						}
						this.ᜂ.ᜁ[num2] = 0;
						num2++;
						num = 1;
						continue;
					}
					case 6:
						goto IL_007A;
					case 7:
						this.ᜅ = false;
						num = 0;
						continue;
					case 8:
						goto IL_0133;
					}
					goto IL_002C;
					IL_0133:
					num = 5;
				}
				IL_007A:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				goto Block_3;
			}
		}
		Block_3:
		if (false)
		{
		}
		return false;
	}

	// Token: 0x06004FE2 RID: 20450 RVA: 0x0040747C File Offset: 0x0040647C
	private new static void ᜀ(spr\u1939[] A_0, int[] A_1, int A_2)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (A_2 > 0)
				{
					A_0[0].ᜀ(A_1[--A_2], 0);
					num = 2;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num = 1;
					continue;
				}
				break;
			case 1:
				return;
			}
			IL_0022:
			num = 0;
			continue;
			goto IL_0022;
		}
	}

	// Token: 0x040039A2 RID: 14754
	private new spr\u235F.MCUDecoder ᜀ;

	// Token: 0x040039A3 RID: 14755
	private new sprᥢ ᜁ;

	// Token: 0x040039A4 RID: 14756
	private spr\u235F.ᜀ ᜂ = new spr\u235F.ᜀ();

	// Token: 0x040039A5 RID: 14757
	private int ᜃ;

	// Token: 0x040039A6 RID: 14758
	private new spr\u1942[] ᜄ = new spr\u1942[4];

	// Token: 0x040039A7 RID: 14759
	private new spr\u1942 ᜅ;

	// Token: 0x02000A19 RID: 2585
	private new class ᜀ
	{
		// Token: 0x06004FE3 RID: 20451 RVA: 0x0040750C File Offset: 0x0040650C
		public void ᜀ(spr\u235F.ᜀ A_0)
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
			this.ᜀ = A_0.ᜀ;
			Buffer.BlockCopy(A_0.ᜁ, 0, this.ᜁ, 0, this.ᜁ.Length * 4);
		}

		// Token: 0x040039A8 RID: 14760
		public int ᜀ;

		// Token: 0x040039A9 RID: 14761
		public int[] ᜁ = new int[4];
	}

	// Token: 0x02000A1A RID: 2586
	private enum MCUDecoder
	{
		// Token: 0x040039AB RID: 14763
		mcu_DC_first_decoder,
		// Token: 0x040039AC RID: 14764
		mcu_AC_first_decoder,
		// Token: 0x040039AD RID: 14765
		mcu_DC_refine_decoder,
		// Token: 0x040039AE RID: 14766
		mcu_AC_refine_decoder
	}
}
