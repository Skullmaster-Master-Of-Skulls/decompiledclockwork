using System;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;

// Token: 0x02000B0B RID: 2827
internal class sprᾤ
{
	// Token: 0x0600586F RID: 22639 RVA: 0x0046C634 File Offset: 0x0046B634
	public sprᾤ(spr\u1A55 A_0)
	{
		this.ᜀ = A_0;
		this.ᜂ = true;
	}

	// Token: 0x06005870 RID: 22640 RVA: 0x0046C658 File Offset: 0x0046B658
	public ReadResult ᜄ()
	{
		if (this.ᜁ)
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
					break;
				default:
					goto IL_0028;
				}
			}
			IL_0028:
			if (false)
			{
			}
			return this.ᜀ.ᝅ.ᜃ();
		}
		return this.ᜃ();
	}

	// Token: 0x06005871 RID: 22641 RVA: 0x0046C6B4 File Offset: 0x0046B6B4
	public void ᜅ()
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
		this.ᜁ = false;
		this.ᜃ = false;
		this.ᜄ = false;
		this.ᜂ = true;
		this.ᜀ.ᜀ.ᜅ();
		this.ᜀ.ᝈ.ᜍ();
		this.ᜀ.ᜠ = null;
	}

	// Token: 0x06005872 RID: 22642 RVA: 0x0046C738 File Offset: 0x0046B738
	public void ᜉ()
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
		this.ᜀ();
		this.ᜁ();
		this.ᜀ.ᝉ.ᜀ();
		this.ᜀ.ᝅ.ᜅ();
		this.ᜁ = true;
	}

	// Token: 0x06005873 RID: 22643 RVA: 0x0046C7A8 File Offset: 0x0046B7A8
	public void ᜇ()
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
		this.ᜁ = false;
	}

	// Token: 0x06005874 RID: 22644 RVA: 0x0046C7EC File Offset: 0x0046B7EC
	public bool ᜆ()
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
		return this.ᜃ;
	}

	// Token: 0x06005875 RID: 22645 RVA: 0x0046C830 File Offset: 0x0046B830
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
		return this.ᜄ;
	}

	// Token: 0x06005876 RID: 22646 RVA: 0x0046C874 File Offset: 0x0046B874
	private ReadResult ᜃ()
	{
		int num = 5;
		for (;;)
		{
			ReadResult readResult;
			ReadResult readResult2;
			switch (num)
			{
			case 0:
				this.ᜀ.ᜀ(J_MESSAGE_CODE.JERR_EOI_EXPECTED);
				num = 2;
				continue;
			case 1:
				return readResult;
			case 2:
				if (true)
				{
				}
				goto IL_0224;
			case 3:
				return readResult;
			case 4:
				this.ᜀ.ᜀ(J_MESSAGE_CODE.JERR_SOF_NO_SOS);
				num = 19;
				continue;
			case 6:
				if (!this.ᜃ)
				{
					num = 0;
					continue;
				}
				goto IL_0224;
			case 7:
				if (this.ᜂ)
				{
					num = 14;
					continue;
				}
				num = 6;
				continue;
			case 8:
				if (this.ᜂ)
				{
					num = 16;
					continue;
				}
				num = 12;
				continue;
			case 9:
				if (this.ᜀ.ᝈ.ᜆ())
				{
					num = 4;
					continue;
				}
				return readResult;
			case 10:
				num = 1;
				continue;
			case 11:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0164;
				default:
					goto IL_0089;
				}
				break;
			case 12:
				if (this.ᜀ.\u171E > this.ᜀ.\u171C)
				{
					num = 13;
					continue;
				}
				return readResult;
			case 13:
				this.ᜀ.\u171E = this.ᜀ.\u171C;
				num = 15;
				continue;
			case 14:
				this.ᜂ();
				this.ᜂ = false;
				num = 3;
				continue;
			case 15:
				return readResult;
			case 16:
				num = 9;
				continue;
			case 17:
				switch (readResult2)
				{
				case ReadResult.JPEG_SUSPENDED:
				case ReadResult.JPEG_HEADER_OK:
				case ReadResult.JPEG_HEADER_TABLES_ONLY:
					return readResult;
				case ReadResult.JPEG_REACHED_SOS:
					num = 7;
					continue;
				case ReadResult.JPEG_REACHED_EOI:
					this.ᜄ = true;
					num = 8;
					continue;
				}
				goto IL_0164;
			case 18:
				return readResult;
			case 19:
				return readResult;
			}
			if (this.ᜄ)
			{
				num = 11;
				continue;
			}
			readResult = this.ᜀ.ᝈ.ᜊ();
			readResult2 = readResult;
			num = 17;
			continue;
			IL_0164:
			num = 10;
			continue;
			IL_0224:
			this.ᜀ.ᝇ.ᜉ();
			num = 18;
		}
		IL_0089:
		if (false)
		{
		}
		return ReadResult.JPEG_REACHED_EOI;
	}

	// Token: 0x06005877 RID: 22647 RVA: 0x0046CAEC File Offset: 0x0046BAEC
	private void ᜂ()
	{
		switch (0)
		{
		default:
		{
			int num = 27;
			for (;;)
			{
				int num3;
				switch (num)
				{
				case 0:
					goto IL_0208;
				case 1:
					goto IL_039D;
				case 2:
				{
					this.ᜀ.\u1734 = 8;
					int num2 = 0;
					goto IL_00D7;
				}
				case 3:
					if (this.ᜀ.\u1719()[num3].ᜇ() > 0)
					{
						if (true)
						{
						}
						num = 8;
						continue;
					}
					goto IL_060D;
				case 4:
					num = 5;
					continue;
				case 5:
					if (this.ᜀ.\u1719()[num3].ᜅ() > 4)
					{
						num = 24;
						continue;
					}
					goto IL_0573;
				case 6:
					num = 20;
					continue;
				case 7:
					if (this.ᜀ.ᜤ != 8)
					{
						num = 13;
						continue;
					}
					goto IL_0242;
				case 8:
					num = 21;
					continue;
				case 9:
					goto IL_0242;
				case 10:
					goto IL_0156;
				case 11:
					if (this.ᜀ.\u1719()[num3].ᜅ() > 0)
					{
						num = 4;
						continue;
					}
					goto IL_060D;
				case 12:
					goto IL_0184;
				case 13:
					this.ᜀ.ᜀ(J_MESSAGE_CODE.JERR_BAD_PRECISION, new object[] { this.ᜀ.ᜤ });
					num = 9;
					continue;
				case 14:
					goto IL_01B2;
				case 15:
					if (this.ᜀ.\u1738 >= this.ᜀ.ᜃ)
					{
						num = 6;
						continue;
					}
					goto IL_02CE;
				case 16:
				{
					int num2;
					if (num2 >= this.ᜀ.ᜃ)
					{
						num = 18;
						continue;
					}
					this.ᜀ.\u1719()[num2].ᜉ = 8;
					this.ᜀ.\u1719()[num2].ᜆ(spr\u1BA7.ᜁ(this.ᜀ.ᜁ * this.ᜀ.\u1719()[num2].ᜇ(), this.ᜀ.\u1732 * 8));
					this.ᜀ.\u1719()[num2].ᜈ = spr\u1BA7.ᜁ(this.ᜀ.ᜂ * this.ᜀ.\u1719()[num2].ᜅ(), this.ᜀ.\u1733 * 8);
					this.ᜀ.\u1719()[num2].ᜊ = spr\u1BA7.ᜁ(this.ᜀ.ᜁ * this.ᜀ.\u1719()[num2].ᜇ(), this.ᜀ.\u1732);
					this.ᜀ.\u1719()[num2].ᜋ = spr\u1BA7.ᜁ(this.ᜀ.ᜂ * this.ᜀ.\u1719()[num2].ᜅ(), this.ᜀ.\u1733);
					this.ᜀ.\u1719()[num2].ᜌ = true;
					this.ᜀ.\u1719()[num2].\u1713 = null;
					num2++;
					num = 30;
					continue;
				}
				case 17:
					goto IL_01B2;
				case 18:
					this.ᜀ.\u1735 = spr\u1BA7.ᜁ(this.ᜀ.ᜂ, this.ᜀ.\u1733 * 8);
					num = 15;
					continue;
				case 19:
					goto IL_05E2;
				case 20:
					if (this.ᜀ.ᜦ)
					{
						num = 0;
						continue;
					}
					goto IL_062B;
				case 21:
					if (this.ᜀ.\u1719()[num3].ᜇ() <= 4)
					{
						num = 28;
						continue;
					}
					goto IL_060D;
				case 22:
					this.ᜀ.ᜀ(J_MESSAGE_CODE.JERR_COMPONENT_COUNT, new object[]
					{
						this.ᜀ.ᜃ,
						10
					});
					num = 19;
					continue;
				case 23:
					goto IL_0573;
				case 24:
					goto IL_060D;
				case 25:
					if (this.ᜀ.ᜃ > 10)
					{
						num = 22;
						continue;
					}
					goto IL_05E2;
				case 26:
					num = 29;
					continue;
				case 28:
					num = 11;
					continue;
				case 29:
					if (this.ᜀ.ᜁ > 65500)
					{
						num = 1;
						continue;
					}
					goto IL_0184;
				case 30:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D7;
					default:
						if (false)
						{
						}
						goto IL_0156;
					}
					break;
				case 31:
					if (num3 >= this.ᜀ.ᜃ)
					{
						num = 2;
						continue;
					}
					num = 3;
					continue;
				}
				if (this.ᜀ.ᜂ <= 65500)
				{
					num = 26;
					continue;
				}
				goto IL_039D;
				IL_00D7:
				num = 10;
				continue;
				IL_0156:
				num = 16;
				continue;
				IL_0184:
				num = 7;
				continue;
				IL_01B2:
				num = 31;
				continue;
				IL_0242:
				num = 25;
				continue;
				IL_039D:
				this.ᜀ.ᜀ(J_MESSAGE_CODE.JERR_IMAGE_TOO_BIG, new object[] { 65500 });
				num = 12;
				continue;
				IL_0573:
				this.ᜀ.\u1732 = Math.Max(this.ᜀ.\u1732, this.ᜀ.\u1719()[num3].ᜇ());
				this.ᜀ.\u1733 = Math.Max(this.ᜀ.\u1733, this.ᜀ.\u1719()[num3].ᜅ());
				num3++;
				num = 17;
				continue;
				IL_05E2:
				this.ᜀ.\u1732 = 1;
				this.ᜀ.\u1733 = 1;
				num3 = 0;
				num = 14;
				continue;
				IL_060D:
				this.ᜀ.ᜀ(J_MESSAGE_CODE.JERR_BAD_SAMPLING);
				num = 23;
			}
			IL_0208:
			IL_02CE:
			this.ᜀ.ᝇ.ᜃ = true;
			return;
			IL_062B:
			this.ᜀ.ᝇ.ᜃ = false;
			return;
		}
		}
	}

	// Token: 0x06005878 RID: 22648 RVA: 0x0046D138 File Offset: 0x0046C138
	private void ᜁ()
	{
		switch (0)
		{
		default:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				for (;;)
				{
					int num = 0;
					int num2 = 0;
					for (;;)
					{
						int num3;
						spr\u2387 spr_u;
						switch (num2)
						{
						case 0:
							goto IL_0156;
						case 1:
							goto IL_01C6;
						case 2:
							if (this.ᜀ.ᜡ[num3] == null)
							{
								num2 = 6;
								continue;
							}
							goto IL_007B;
						case 3:
							num2 = 5;
							continue;
						case 4:
							if (num >= this.ᜀ.\u1738)
							{
								num2 = 10;
								continue;
							}
							spr_u = this.ᜀ.\u1719()[this.ᜀ.\u1739[num]];
							num2 = 12;
							continue;
						case 5:
							if (num3 < 4)
							{
								num2 = 9;
								continue;
							}
							goto IL_00FC;
						case 6:
							goto IL_00FC;
						case 7:
							goto IL_0156;
						case 8:
							if (num3 >= 0)
							{
								num2 = 3;
								continue;
							}
							goto IL_00FC;
						case 9:
							num2 = 2;
							continue;
						case 10:
							return;
						case 11:
							goto IL_007B;
						case 12:
							if (spr_u.\u1713 == null)
							{
								num2 = 13;
								continue;
							}
							goto IL_01C6;
						case 13:
							num3 = spr_u.ᜃ();
							num2 = 8;
							continue;
						}
						break;
						IL_007B:
						spr\u2581 spr_u2 = new spr\u2581();
						Buffer.BlockCopy(this.ᜀ.ᜡ[num3].ᜁ, 0, spr_u2.ᜁ, 0, spr_u2.ᜁ.Length * 2);
						spr_u2.ᜀ(this.ᜀ.ᜡ[num3].ᜀ());
						spr_u.\u1713 = spr_u2;
						this.ᜀ.\u1719()[this.ᜀ.\u1739[num]] = spr_u;
						if (true)
						{
						}
						num2 = 1;
						continue;
						IL_00FC:
						this.ᜀ.ᜀ(J_MESSAGE_CODE.JERR_NO_QUANT_TABLE, new object[] { num3 });
						num2 = 11;
						continue;
						IL_0156:
						num2 = 4;
						continue;
						IL_01C6:
						num++;
						num2 = 7;
					}
				}
				break;
			}
			return;
		}
	}

	// Token: 0x06005879 RID: 22649 RVA: 0x0046D37C File Offset: 0x0046C37C
	private void ᜀ()
	{
		switch (0)
		{
		default:
		{
			int num = 12;
			int num2;
			spr\u2387 spr_u;
			for (;;)
			{
				spr\u2387 spr_u2;
				int num3;
				int num4;
				int ᜏ;
				switch (num)
				{
				case 0:
					if (num2 == 0)
					{
						num = 5;
						continue;
					}
					goto IL_039D;
				case 1:
					goto IL_00CC;
				case 2:
					goto IL_016F;
				case 3:
					if (this.ᜀ.\u1738 > 4)
					{
						num = 18;
						continue;
					}
					goto IL_029C;
				case 4:
					goto IL_0252;
				case 5:
					num2 = spr_u.ᜅ();
					num = 2;
					continue;
				case 6:
					goto IL_0135;
				case 7:
					num3 = spr_u2.ᜍ;
					num = 1;
					continue;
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
						if (num4 >= this.ᜀ.\u1738)
						{
							num = 23;
							continue;
						}
						spr_u2 = this.ᜀ.\u1719()[this.ᜀ.\u1739[num4]];
						spr_u2.ᜍ = spr_u2.ᜇ();
						spr_u2.ᜎ = spr_u2.ᜅ();
						spr_u2.ᜏ = spr_u2.ᜍ * spr_u2.ᜎ;
						spr_u2.ᜐ = spr_u2.ᜍ * spr_u2.ᜉ;
						num3 = spr_u2.ᜀ() % spr_u2.ᜍ;
						num = 9;
						continue;
					}
					break;
				case 9:
					if (num3 == 0)
					{
						num = 7;
						continue;
					}
					goto IL_00CC;
				case 10:
					if (this.ᜀ.\u173C + ᜏ > 10)
					{
						num = 22;
						continue;
					}
					goto IL_04B2;
				case 11:
					num = 3;
					continue;
				case 13:
					num4++;
					num = 25;
					continue;
				case 14:
					if (ᜏ-- <= 0)
					{
						num = 13;
						continue;
					}
					this.ᜀ.\u173D[this.ᜀ.\u173C++] = num4;
					num = 6;
					continue;
				case 15:
					goto IL_0174;
				case 16:
					spr_u = this.ᜀ.\u1719()[this.ᜀ.\u1739[0]];
					this.ᜀ.\u173A = spr_u.ᜀ();
					this.ᜀ.\u173B = spr_u.ᜈ;
					spr_u.ᜍ = 1;
					spr_u.ᜎ = 1;
					spr_u.ᜏ = 1;
					spr_u.ᜐ = spr_u.ᜉ;
					spr_u.ᜑ = 1;
					num2 = spr_u.ᜈ % spr_u.ᜅ();
					num = 0;
					continue;
				case 17:
					goto IL_029C;
				case 18:
					goto IL_03D9;
				case 19:
					if (num3 == 0)
					{
						num = 20;
						continue;
					}
					goto IL_0174;
				case 20:
					num3 = spr_u2.ᜎ;
					num = 15;
					continue;
				case 21:
					goto IL_0135;
				case 22:
					this.ᜀ.ᜀ(J_MESSAGE_CODE.JERR_BAD_MCU_SIZE);
					num = 24;
					continue;
				case 23:
					return;
				case 24:
					goto IL_04B2;
				case 25:
					goto IL_0252;
				case 26:
					if (this.ᜀ.\u1738 > 0)
					{
						num = 11;
						continue;
					}
					goto IL_03D9;
				}
				if (this.ᜀ.\u1738 == 1)
				{
					num = 16;
					continue;
				}
				num = 26;
				continue;
				IL_00CC:
				spr_u2.ᜑ = num3;
				num3 = spr_u2.ᜈ % spr_u2.ᜎ;
				num = 19;
				continue;
				IL_0135:
				num = 14;
				continue;
				IL_0174:
				spr_u2.\u1712 = num3;
				ᜏ = spr_u2.ᜏ;
				num = 10;
				continue;
				IL_0252:
				num = 8;
				continue;
				IL_029C:
				this.ᜀ.\u173A = spr\u1BA7.ᜁ(this.ᜀ.ᜁ, this.ᜀ.\u1732 * 8);
				this.ᜀ.\u173B = spr\u1BA7.ᜁ(this.ᜀ.ᜂ, this.ᜀ.\u1733 * 8);
				this.ᜀ.\u173C = 0;
				num4 = 0;
				num = 4;
				continue;
				IL_03D9:
				if (true)
				{
				}
				this.ᜀ.ᜀ(J_MESSAGE_CODE.JERR_COMPONENT_COUNT, new object[]
				{
					this.ᜀ.\u1738,
					4
				});
				num = 17;
				continue;
				IL_04B2:
				this.ᜀ.\u1719()[this.ᜀ.\u1739[num4]] = spr_u2;
				num = 21;
			}
			IL_016F:
			IL_039D:
			spr_u.\u1712 = num2;
			this.ᜀ.\u1719()[this.ᜀ.\u1739[0]] = spr_u;
			this.ᜀ.\u173C = 1;
			this.ᜀ.\u173D[0] = 0;
			return;
		}
		}
	}

	// Token: 0x04003E46 RID: 15942
	private spr\u1A55 ᜀ;

	// Token: 0x04003E47 RID: 15943
	private bool ᜁ;

	// Token: 0x04003E48 RID: 15944
	private bool ᜂ;

	// Token: 0x04003E49 RID: 15945
	private bool ᜃ;

	// Token: 0x04003E4A RID: 15946
	private bool ᜄ;
}
