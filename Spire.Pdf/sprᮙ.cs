using System;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic.Internal;

// Token: 0x02000642 RID: 1602
internal class sprᮙ
{
	// Token: 0x06002E1E RID: 11806 RVA: 0x00246EF4 File Offset: 0x00245EF4
	public sprᮙ(spr\u207A A_0, bool A_1)
	{
		this.ᜀ = A_0;
		if (A_1)
		{
			if (A_0.\u1719)
			{
				this.ᜃ = sprᮙ.c_pass_type.huff_opt_pass;
			}
			else
			{
				this.ᜃ = sprᮙ.c_pass_type.output_pass;
			}
		}
		else
		{
			this.ᜃ = sprᮙ.c_pass_type.main_pass;
		}
		if (A_0.\u1719)
		{
			this.ᜅ = A_0.\u1716 * 2;
			return;
		}
		this.ᜅ = A_0.\u1716;
	}

	// Token: 0x06002E1F RID: 11807 RVA: 0x00246F60 File Offset: 0x00245F60
	public void ᜉ()
	{
		for (;;)
		{
			sprᮙ.c_pass_type c_pass_type = this.ᜃ;
			int num = 9;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					this.ᜀ.ᜀ(J_MESSAGE_CODE.JERR_NOT_COMPILED);
					num = 10;
					continue;
				case 2:
					if (this.ᜀ.ᜁ != null)
					{
						num = 5;
						continue;
					}
					return;
				case 3:
					goto IL_00F7;
				case 4:
					this.ᜂ();
					num = 3;
					continue;
				case 5:
					this.ᜀ.ᜁ.ᜃ(this.ᜄ);
					this.ᜀ.ᜁ.ᜂ(this.ᜅ);
					goto IL_00D7;
				case 6:
					if (this.ᜃ())
					{
						num = 4;
						continue;
					}
					goto IL_00F7;
				case 7:
					goto IL_00F7;
				case 8:
					goto IL_00F7;
				case 9:
					switch (c_pass_type)
					{
					case sprᮙ.c_pass_type.main_pass:
						this.ᜄ();
						num = 7;
						continue;
					case sprᮙ.c_pass_type.huff_opt_pass:
						num = 6;
						continue;
					case sprᮙ.c_pass_type.output_pass:
						if (true)
						{
						}
						this.ᜂ();
						num = 8;
						continue;
					default:
						num = 11;
						continue;
					}
					break;
				case 10:
					goto IL_00F7;
				case 11:
					num = 1;
					continue;
				}
				break;
				IL_00D7:
				num = 0;
				continue;
				IL_00F7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00D7;
				default:
					if (false)
					{
					}
					this.ᜂ = this.ᜄ == this.ᜅ - 1;
					num = 2;
					break;
				}
			}
		}
	}

	// Token: 0x06002E20 RID: 11808 RVA: 0x00247100 File Offset: 0x00246100
	public void ᜇ()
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
		this.ᜀ.\u1735.ᜁ = false;
		this.ᜀ.\u1739.ᜇ();
		this.ᜀ.\u1739.ᜈ();
	}

	// Token: 0x06002E21 RID: 11809 RVA: 0x0024716C File Offset: 0x0024616C
	public void ᜆ()
	{
		for (;;)
		{
			this.ᜀ.\u173D.ᜀ();
			sprᮙ.c_pass_type c_pass_type = this.ᜃ;
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00F6;
				case 1:
					if (!this.ᜀ.\u1719)
					{
						num = 9;
						continue;
					}
					goto IL_0162;
				case 2:
					goto IL_00A9;
				case 3:
					switch (c_pass_type)
					{
					case sprᮙ.c_pass_type.main_pass:
						goto IL_00AE;
					case sprᮙ.c_pass_type.huff_opt_pass:
						this.ᜃ = sprᮙ.c_pass_type.output_pass;
						num = 2;
						continue;
					case sprᮙ.c_pass_type.output_pass:
						num = 6;
						continue;
					default:
						num = 5;
						continue;
					}
					break;
				case 4:
					if (true)
					{
					}
					this.ᜃ = sprᮙ.c_pass_type.huff_opt_pass;
					num = 10;
					continue;
				case 5:
					num = 7;
					continue;
				case 6:
					if (this.ᜀ.\u1719)
					{
						num = 4;
						continue;
					}
					goto IL_00DD;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00AE;
					default:
						goto IL_0119;
					}
					break;
				case 8:
					goto IL_0160;
				case 9:
					this.ᜆ++;
					num = 8;
					continue;
				case 10:
					goto IL_00DD;
				}
				break;
				IL_00AE:
				this.ᜃ = sprᮙ.c_pass_type.output_pass;
				num = 1;
				continue;
				IL_00DD:
				this.ᜆ++;
				num = 0;
			}
		}
		IL_00A9:
		IL_00F6:
		goto IL_0162;
		IL_0119:
		if (false)
		{
		}
		IL_0160:
		IL_0162:
		this.ᜄ++;
	}

	// Token: 0x06002E22 RID: 11810 RVA: 0x002472EC File Offset: 0x002462EC
	public bool ᜅ()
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
		return this.ᜂ;
	}

	// Token: 0x06002E23 RID: 11811 RVA: 0x00247330 File Offset: 0x00246330
	public bool ᜈ()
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
		return this.ᜁ;
	}

	// Token: 0x06002E24 RID: 11812 RVA: 0x00247374 File Offset: 0x00246374
	private void ᜄ()
	{
		for (;;)
		{
			this.ᜁ();
			this.ᜀ();
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_008B;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						this.ᜀ.\u1738.ᜀ((this.ᜅ > 1) ? J_BUF_MODE.JBUF_SAVE_AND_PASS : J_BUF_MODE.JBUF_PASS_THRU);
						this.ᜀ.\u1736.ᜀ(J_BUF_MODE.JBUF_PASS_THRU);
						num = 4;
						continue;
					}
					break;
				case 2:
					if (true)
					{
					}
					this.ᜀ.\u173A.ᜂ();
					this.ᜀ.\u1737.ᜀ(J_BUF_MODE.JBUF_PASS_THRU);
					num = 0;
					continue;
				case 3:
					goto IL_013A;
				case 4:
					if (this.ᜀ.\u1719)
					{
						num = 3;
						continue;
					}
					goto IL_013C;
				case 5:
					if (!this.ᜀ.\u1718)
					{
						num = 2;
						continue;
					}
					goto IL_008B;
				}
				break;
				IL_008B:
				this.ᜀ.\u173C.ᜀ();
				this.ᜀ.\u173D.ᜀ(this.ᜀ.\u1719);
				num = 1;
			}
		}
		IL_013A:
		this.ᜁ = false;
		return;
		IL_013C:
		this.ᜁ = true;
	}

	// Token: 0x06002E25 RID: 11813 RVA: 0x002474C4 File Offset: 0x002464C4
	private bool ᜃ()
	{
		for (;;)
		{
			IL_0034:
			if (true)
			{
			}
			this.ᜁ();
			this.ᜀ();
			int num = 3;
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
					switch (num)
					{
					case 0:
						num = 1;
						continue;
					case 1:
						if (this.ᜀ.\u1733 == 0)
						{
							num = 2;
							continue;
						}
						goto IL_00C1;
					case 2:
						goto IL_00BF;
					case 3:
						if (this.ᜀ.ᜱ == 0)
						{
							goto IL_005D;
						}
						goto IL_0067;
					}
					goto IL_0034;
				}
				IL_005D:
				num = 0;
			}
		}
		IL_0067:
		this.ᜀ.\u173D.ᜀ(true);
		this.ᜀ.\u1738.ᜀ(J_BUF_MODE.JBUF_CRANK_DEST);
		this.ᜁ = false;
		return false;
		IL_00BF:
		goto IL_0067;
		IL_00C1:
		this.ᜃ = sprᮙ.c_pass_type.output_pass;
		this.ᜄ++;
		return true;
	}

	// Token: 0x06002E26 RID: 11814 RVA: 0x002475A8 File Offset: 0x002465A8
	private void ᜂ()
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜁ();
				this.ᜀ();
				num = 3;
				continue;
			case 1:
				if (this.ᜆ == 0)
				{
					num = 5;
					continue;
				}
				goto IL_00E2;
			case 2:
				goto IL_007D;
			case 3:
				goto IL_007F;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00E2;
				}
				if (false)
				{
				}
				break;
			case 5:
				this.ᜀ.\u1739.ᜇ();
				num = 2;
				continue;
			}
			if (!this.ᜀ.\u1719)
			{
				num = 0;
				continue;
			}
			IL_007F:
			if (true)
			{
			}
			this.ᜀ.\u173D.ᜀ(false);
			this.ᜀ.\u1738.ᜀ(J_BUF_MODE.JBUF_CRANK_DEST);
			num = 1;
		}
		IL_007D:
		IL_00E2:
		this.ᜀ.\u1739.ᜈ();
		this.ᜁ = false;
	}

	// Token: 0x06002E27 RID: 11815 RVA: 0x002476B0 File Offset: 0x002466B0
	private void ᜁ()
	{
		switch (0)
		{
		default:
		{
			int num = 2;
			spr\u25D0 spr_u25D;
			for (;;)
			{
				int num3;
				switch (num)
				{
				case 0:
				{
					spr_u25D = this.ᜀ.\u1717[this.ᜆ];
					this.ᜀ.ᜫ = spr_u25D.ᜀ;
					int num2 = 0;
					num = 4;
					continue;
				}
				case 1:
					if (this.ᜀ.ᜐ > 4)
					{
						num = 12;
						continue;
					}
					goto IL_0072;
				case 3:
					goto IL_020E;
				case 4:
					goto IL_020E;
				case 5:
					goto IL_01C4;
				case 6:
					goto IL_0072;
				case 7:
					if (true)
					{
					}
					goto IL_019B;
				case 8:
					if (num3 >= this.ᜀ.ᜐ)
					{
						num = 5;
						continue;
					}
					this.ᜀ.ᜬ[num3] = num3;
					num3++;
					num = 10;
					continue;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D3;
					default:
					{
						if (false)
						{
						}
						int num2;
						if (num2 >= spr_u25D.ᜀ)
						{
							num = 11;
							continue;
						}
						this.ᜀ.ᜬ[num2] = spr_u25D.ᜁ[num2];
						num2++;
						num = 3;
						continue;
					}
					}
					break;
				case 10:
					goto IL_019B;
				case 11:
					goto IL_024E;
				case 12:
					goto IL_00D3;
				}
				if (this.ᜀ.\u1717 != null)
				{
					num = 0;
					continue;
				}
				num = 1;
				continue;
				IL_0072:
				this.ᜀ.ᜫ = this.ᜀ.ᜐ;
				num3 = 0;
				num = 7;
				continue;
				IL_00D3:
				this.ᜀ.ᜀ(J_MESSAGE_CODE.JERR_COMPONENT_COUNT, new object[]
				{
					this.ᜀ.ᜐ,
					4
				});
				num = 6;
				continue;
				IL_019B:
				num = 8;
				continue;
				IL_020E:
				num = 9;
			}
			IL_01C4:
			this.ᜀ.ᜱ = 0;
			this.ᜀ.\u1732 = 63;
			this.ᜀ.\u1733 = 0;
			this.ᜀ.\u1734 = 0;
			return;
			IL_024E:
			this.ᜀ.ᜱ = spr_u25D.ᜂ;
			this.ᜀ.\u1732 = spr_u25D.ᜃ;
			this.ᜀ.\u1733 = spr_u25D.ᜄ;
			this.ᜀ.\u1734 = spr_u25D.ᜅ;
			return;
		}
		}
	}

	// Token: 0x06002E28 RID: 11816 RVA: 0x00247944 File Offset: 0x00246944
	private void ᜀ()
	{
		switch (0)
		{
		default:
		{
			int num = 12;
			for (;;)
			{
				int num2;
				int num3;
				int ᜏ;
				int num5;
				int num4;
				int num6;
				switch (num)
				{
				case 0:
					if (num2 == 0)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01A6;
						}
						if (true)
						{
						}
						if (false)
						{
						}
						num = 26;
						continue;
					}
					goto IL_01E5;
				case 1:
					this.ᜀ.ᜀ(J_MESSAGE_CODE.JERR_BAD_MCU_SIZE);
					goto IL_01A6;
				case 2:
					if (this.ᜀ.ᜫ > 4)
					{
						num = 24;
						continue;
					}
					goto IL_02E1;
				case 3:
					goto IL_0272;
				case 4:
					num3++;
					num = 11;
					continue;
				case 5:
					goto IL_02E1;
				case 6:
					goto IL_05D3;
				case 7:
					if (this.ᜀ.ᜯ + ᜏ > 10)
					{
						num = 1;
						continue;
					}
					goto IL_05D3;
				case 8:
					return;
				case 9:
					goto IL_01B7;
				case 10:
					goto IL_01E5;
				case 11:
					goto IL_0272;
				case 13:
					num = 2;
					continue;
				case 14:
					num4 = this.ᜀ.ᜉ()[num5].ᜅ();
					num = 28;
					continue;
				case 15:
					if (num4 == 0)
					{
						num = 14;
						continue;
					}
					goto IL_015B;
				case 16:
					if (this.ᜀ.\u171E > 0)
					{
						num = 21;
						continue;
					}
					return;
				case 17:
					goto IL_05D3;
				case 18:
					num2 = this.ᜀ.ᜉ()[num6].ᜎ;
					num = 20;
					continue;
				case 19:
					num5 = this.ᜀ.ᜬ[0];
					this.ᜀ.ᜭ = this.ᜀ.ᜉ()[num5].ᜀ();
					this.ᜀ.ᜮ = this.ᜀ.ᜉ()[num5].ᜈ;
					this.ᜀ.ᜉ()[num5].ᜍ = 1;
					this.ᜀ.ᜉ()[num5].ᜎ = 1;
					this.ᜀ.ᜉ()[num5].ᜏ = 1;
					this.ᜀ.ᜉ()[num5].ᜐ = 8;
					this.ᜀ.ᜉ()[num5].ᜑ = 1;
					num4 = this.ᜀ.ᜉ()[num5].ᜈ % this.ᜀ.ᜉ()[num5].ᜅ();
					num = 15;
					continue;
				case 20:
					goto IL_05FD;
				case 21:
				{
					int num7 = this.ᜀ.\u171E * this.ᜀ.ᜭ;
					this.ᜀ.\u171D = Math.Min(num7, 65535);
					num = 8;
					continue;
				}
				case 22:
					goto IL_01B7;
				case 23:
					if (ᜏ-- <= 0)
					{
						num = 4;
						continue;
					}
					this.ᜀ.ᜰ[this.ᜀ.ᜯ++] = num3;
					num = 17;
					continue;
				case 24:
					goto IL_043D;
				case 25:
					if (this.ᜀ.ᜫ > 0)
					{
						num = 13;
						continue;
					}
					goto IL_043D;
				case 26:
					num2 = this.ᜀ.ᜉ()[num6].ᜍ;
					num = 10;
					continue;
				case 27:
					if (num3 >= this.ᜀ.ᜫ)
					{
						num = 22;
						continue;
					}
					num6 = this.ᜀ.ᜬ[num3];
					this.ᜀ.ᜉ()[num6].ᜍ = this.ᜀ.ᜉ()[num6].ᜇ();
					this.ᜀ.ᜉ()[num6].ᜎ = this.ᜀ.ᜉ()[num6].ᜅ();
					this.ᜀ.ᜉ()[num6].ᜏ = this.ᜀ.ᜉ()[num6].ᜍ * this.ᜀ.ᜉ()[num6].ᜎ;
					this.ᜀ.ᜉ()[num6].ᜐ = this.ᜀ.ᜉ()[num6].ᜍ * 8;
					num2 = this.ᜀ.ᜉ()[num6].ᜀ() % this.ᜀ.ᜉ()[num6].ᜍ;
					num = 0;
					continue;
				case 28:
					goto IL_015B;
				case 29:
					if (num2 == 0)
					{
						num = 18;
						continue;
					}
					goto IL_05FD;
				}
				if (this.ᜀ.ᜫ == 1)
				{
					num = 19;
					continue;
				}
				num = 25;
				continue;
				IL_015B:
				this.ᜀ.ᜉ()[num5].\u1712 = num4;
				this.ᜀ.ᜯ = 1;
				this.ᜀ.ᜰ[0] = 0;
				num = 9;
				continue;
				IL_01A6:
				num = 6;
				continue;
				IL_01B7:
				num = 16;
				continue;
				IL_01E5:
				this.ᜀ.ᜉ()[num6].ᜑ = num2;
				num2 = this.ᜀ.ᜉ()[num6].ᜈ % this.ᜀ.ᜉ()[num6].ᜎ;
				num = 29;
				continue;
				IL_0272:
				num = 27;
				continue;
				IL_02E1:
				this.ᜀ.ᜭ = spr\u1BA7.ᜁ(this.ᜀ.ᜋ, this.ᜀ.ᜨ * 8);
				this.ᜀ.ᜮ = spr\u1BA7.ᜁ(this.ᜀ.ᜌ, this.ᜀ.ᜩ * 8);
				this.ᜀ.ᜯ = 0;
				num3 = 0;
				num = 3;
				continue;
				IL_043D:
				this.ᜀ.ᜀ(J_MESSAGE_CODE.JERR_COMPONENT_COUNT, new object[]
				{
					this.ᜀ.ᜫ,
					4
				});
				num = 5;
				continue;
				IL_05D3:
				num = 23;
				continue;
				IL_05FD:
				this.ᜀ.ᜉ()[num6].\u1712 = num2;
				ᜏ = this.ᜀ.ᜉ()[num6].ᜏ;
				num = 7;
			}
			return;
		}
		}
	}

	// Token: 0x04002493 RID: 9363
	private spr\u207A ᜀ;

	// Token: 0x04002494 RID: 9364
	private bool ᜁ;

	// Token: 0x04002495 RID: 9365
	private bool ᜂ;

	// Token: 0x04002496 RID: 9366
	private sprᮙ.c_pass_type ᜃ;

	// Token: 0x04002497 RID: 9367
	private int ᜄ;

	// Token: 0x04002498 RID: 9368
	private int ᜅ;

	// Token: 0x04002499 RID: 9369
	private int ᜆ;

	// Token: 0x02000643 RID: 1603
	private enum c_pass_type
	{
		// Token: 0x0400249B RID: 9371
		main_pass,
		// Token: 0x0400249C RID: 9372
		huff_opt_pass,
		// Token: 0x0400249D RID: 9373
		output_pass
	}
}
