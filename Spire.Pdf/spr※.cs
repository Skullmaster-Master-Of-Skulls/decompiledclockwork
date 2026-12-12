using System;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;

// Token: 0x02000B64 RID: 2916
internal class spr\u203B
{
	// Token: 0x06005B9B RID: 23451 RVA: 0x00492580 File Offset: 0x00491580
	public spr\u203B(spr\u207A A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x06005B9C RID: 23452 RVA: 0x0049259C File Offset: 0x0049159C
	public void ᜄ()
	{
		for (;;)
		{
			IL_0020:
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_007F:
				this.ᜂ();
				num = 1;
				break;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜀ(JPEG_MARKER.SOI);
				this.ᜁ = 0;
				num = 0;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜀ.ᜟ)
					{
						num = 4;
						continue;
					}
					goto IL_0092;
				case 1:
					return;
				case 2:
					goto IL_0092;
				case 3:
					goto IL_00B5;
				case 4:
					this.ᜀ();
					num = 2;
					continue;
				case 5:
					if (this.ᜀ.ᜥ)
					{
						num = 3;
						continue;
					}
					return;
				}
				goto IL_0020;
				IL_0092:
				num = 5;
			}
			IL_00B5:
			goto IL_007F;
		}
	}

	// Token: 0x06005B9D RID: 23453 RVA: 0x00492674 File Offset: 0x00491674
	public void ᜇ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 0;
				int num2 = 0;
				int num3 = 14;
				for (;;)
				{
					int num4;
					bool flag;
					switch (num3)
					{
					case 0:
						if (this.ᜀ.ᜉ()[num4].ᜈ() > 1)
						{
							num3 = 18;
							continue;
						}
						goto IL_00B8;
					case 1:
						goto IL_0197;
					case 2:
						num3 = 24;
						continue;
					case 3:
						if (flag)
						{
							num3 = 1;
							continue;
						}
						goto IL_031E;
					case 4:
						goto IL_01BC;
					case 5:
						if (flag)
						{
							num3 = 21;
							continue;
						}
						goto IL_01BC;
					case 6:
						if (num != 0)
						{
							num3 = 23;
							continue;
						}
						goto IL_01BC;
					case 7:
						if (this.ᜀ.ᜉ()[num4].ᜆ() <= 1)
						{
							num3 = 16;
							continue;
						}
						goto IL_0199;
					case 8:
						num3 = 13;
						continue;
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0288;
						default:
							if (false)
							{
							}
							goto IL_01AC;
						}
						break;
					case 10:
						if (num4 >= this.ᜀ.ᜐ)
						{
							num3 = 11;
							continue;
						}
						num3 = 7;
						continue;
					case 11:
						num3 = 6;
						continue;
					case 12:
						if (num2 >= this.ᜀ.ᜐ)
						{
							num3 = 8;
							continue;
						}
						num += this.ᜂ(this.ᜀ.ᜉ()[num2].ᜃ());
						num2++;
						num3 = 22;
						continue;
					case 13:
						if (!this.ᜀ.ᜧ)
						{
							num3 = 2;
							continue;
						}
						goto IL_01AC;
					case 14:
						goto IL_0123;
					case 15:
						goto IL_01E1;
					case 16:
						num3 = 0;
						continue;
					case 17:
						goto IL_01BC;
					case 18:
						goto IL_0199;
					case 19:
						goto IL_02F0;
					case 20:
						goto IL_00B8;
					case 21:
						flag = false;
						this.ᜀ.ᜀ(0, J_MESSAGE_CODE.JTRC_16BIT_TABLES);
						num3 = 4;
						continue;
					case 22:
						goto IL_0123;
					case 23:
						num3 = 5;
						continue;
					case 24:
						if (this.ᜀ.ᜏ != 8)
						{
							num3 = 9;
							continue;
						}
						goto IL_0288;
					case 25:
						goto IL_02F0;
					case 26:
						if (this.ᜀ.ᜧ)
						{
							num3 = 15;
							continue;
						}
						num3 = 3;
						continue;
					}
					break;
					IL_00B8:
					num4++;
					num3 = 19;
					continue;
					IL_0123:
					if (true)
					{
					}
					num3 = 12;
					continue;
					IL_0199:
					flag = false;
					num3 = 20;
					continue;
					IL_01AC:
					flag = false;
					num3 = 17;
					continue;
					IL_01BC:
					num3 = 26;
					continue;
					IL_0288:
					flag = true;
					num4 = 0;
					num3 = 25;
					continue;
					IL_02F0:
					num3 = 10;
				}
			}
			IL_0197:
			this.ᜁ(JPEG_MARKER.SOF0);
			return;
			IL_01E1:
			this.ᜁ(JPEG_MARKER.SOF2);
			return;
			IL_031E:
			this.ᜁ(JPEG_MARKER.SOF1);
			return;
		}
	}

	// Token: 0x06005B9E RID: 23454 RVA: 0x004929AC File Offset: 0x004919AC
	public void ᜈ()
	{
		for (;;)
		{
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0057;
				case 1:
					num2 = 8;
					continue;
				case 2:
					goto IL_0057;
				case 3:
					if (true)
					{
					}
					goto IL_017B;
				case 4:
					goto IL_017B;
				case 5:
					if (num >= this.ᜀ.ᜫ)
					{
						num2 = 15;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F1;
					default:
					{
						if (false)
						{
						}
						int num3 = this.ᜀ.ᜉ()[this.ᜀ.ᜬ[num]].ᜈ();
						int num4 = this.ᜀ.ᜉ()[this.ᜀ.ᜬ[num]].ᜆ();
						num2 = 7;
						continue;
					}
					}
					break;
				case 6:
					if (this.ᜀ.\u1733 == 0)
					{
						num2 = 11;
						continue;
					}
					goto IL_017B;
				case 7:
				{
					if (this.ᜀ.ᜧ)
					{
						num2 = 1;
						continue;
					}
					int num4;
					this.ᜀ(num4, false);
					int num3;
					this.ᜀ(num3, true);
					num2 = 12;
					continue;
				}
				case 8:
				{
					if (this.ᜀ.ᜱ == 0)
					{
						num2 = 10;
						continue;
					}
					int num3;
					this.ᜀ(num3, true);
					num2 = 4;
					continue;
				}
				case 9:
					goto IL_01B1;
				case 10:
					num2 = 6;
					continue;
				case 11:
				{
					int num4;
					this.ᜀ(num4, false);
					num2 = 3;
					continue;
				}
				case 12:
					goto IL_017B;
				case 13:
					if (this.ᜀ.\u171D != this.ᜁ)
					{
						num2 = 14;
						continue;
					}
					goto IL_0217;
				case 14:
					goto IL_00F1;
				case 15:
					num2 = 13;
					continue;
				}
				break;
				IL_0057:
				num2 = 5;
				continue;
				IL_00F1:
				this.ᜁ();
				this.ᜁ = this.ᜀ.\u171D;
				num2 = 9;
				continue;
				IL_017B:
				num++;
				num2 = 2;
			}
		}
		IL_01B1:
		IL_0217:
		this.ᜃ();
	}

	// Token: 0x06005B9F RID: 23455 RVA: 0x00492BD8 File Offset: 0x00491BD8
	public void ᜅ()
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
		this.ᜀ(JPEG_MARKER.EOI);
	}

	// Token: 0x06005BA0 RID: 23456 RVA: 0x00492C20 File Offset: 0x00491C20
	public void ᜆ()
	{
		for (;;)
		{
			this.ᜀ(JPEG_MARKER.SOI);
			int num = 0;
			int num2 = 4;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					num3 = 0;
					num2 = 7;
					continue;
				case 1:
					if (num >= 4)
					{
						num2 = 0;
						continue;
					}
					num2 = 15;
					continue;
				case 2:
					goto IL_015F;
				case 3:
					this.ᜀ(num3, true);
					num2 = 9;
					continue;
				case 4:
					goto IL_01A1;
				case 5:
					if (this.ᜀ.\u1715[num3] != null)
					{
						num2 = 3;
						continue;
					}
					goto IL_00D9;
				case 6:
					if (this.ᜀ.\u1714[num3] != null)
					{
						num2 = 10;
						continue;
					}
					goto IL_0066;
				case 7:
					goto IL_0142;
				case 8:
					goto IL_0142;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00DD;
					default:
						if (false)
						{
						}
						goto IL_00D9;
					}
					break;
				case 10:
					this.ᜀ(num3, false);
					num2 = 11;
					continue;
				case 11:
					goto IL_0066;
				case 12:
					goto IL_01A1;
				case 13:
					if (num3 >= 4)
					{
						num2 = 2;
						continue;
					}
					num2 = 6;
					continue;
				case 14:
					goto IL_0178;
				case 15:
					if (this.ᜀ.\u1713[num] != null)
					{
						num2 = 16;
						continue;
					}
					goto IL_0178;
				case 16:
					this.ᜂ(num);
					num2 = 14;
					continue;
				}
				break;
				IL_0066:
				num2 = 5;
				continue;
				IL_00DD:
				num2 = 8;
				continue;
				IL_00D9:
				num3++;
				goto IL_00DD;
				IL_0142:
				num2 = 13;
				continue;
				IL_0178:
				num++;
				num2 = 12;
				continue;
				IL_01A1:
				num2 = 1;
			}
		}
		IL_015F:
		if (true)
		{
		}
		this.ᜀ(JPEG_MARKER.EOI);
	}

	// Token: 0x06005BA1 RID: 23457 RVA: 0x00492DF8 File Offset: 0x00491DF8
	public void ᜀ(int A_0, int A_1)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0024:
			if (true)
			{
			}
			goto IL_0040;
		default:
			if (false)
			{
			}
			num = 1;
			break;
		}
		for (;;)
		{
			IL_002E:
			switch (num)
			{
			case 0:
				goto IL_0067;
			case 1:
				goto IL_0024;
			case 2:
				this.ᜀ.ᜀ(J_MESSAGE_CODE.JERR_BAD_LENGTH);
				num = 0;
				continue;
			}
			goto IL_0040;
		}
		IL_0067:
		goto IL_0073;
		IL_0040:
		if (A_1 > 65533)
		{
			num = 2;
			goto IL_002E;
		}
		IL_0073:
		this.ᜀ((JPEG_MARKER)A_0);
		this.ᜁ(A_1 + 2);
	}

	// Token: 0x06005BA2 RID: 23458 RVA: 0x00492E88 File Offset: 0x00491E88
	public void ᜀ(byte A_0)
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
		this.ᜀ((int)A_0);
	}

	// Token: 0x06005BA3 RID: 23459 RVA: 0x00492ECC File Offset: 0x00491ECC
	private void ᜃ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜀ(JPEG_MARKER.SOS);
				this.ᜁ(2 * this.ᜀ.ᜫ + 2 + 1 + 3);
				this.ᜀ(this.ᜀ.ᜫ);
				int num = 0;
				int num2 = 3;
				for (;;)
				{
					int num3;
					int num5;
					switch (num2)
					{
					case 0:
						goto IL_00E4;
					case 1:
						goto IL_01AE;
					case 2:
						if (this.ᜀ.ᜧ)
						{
							num2 = 9;
							continue;
						}
						goto IL_01AE;
					case 3:
						goto IL_0102;
					case 4:
						goto IL_0102;
					case 5:
						num3 = 0;
						num2 = 11;
						continue;
					case 6:
					{
						if (num >= this.ᜀ.ᜫ)
						{
							num2 = 10;
							continue;
						}
						int num4 = this.ᜀ.ᜬ[num];
						this.ᜀ(this.ᜀ.ᜉ()[num4].ᜁ());
						num5 = this.ᜀ.ᜉ()[num4].ᜆ();
						num3 = this.ᜀ.ᜉ()[num4].ᜈ();
						num2 = 2;
						continue;
					}
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00E4;
						default:
							if (false)
							{
							}
							num5 = 0;
							num2 = 1;
							continue;
						}
						break;
					case 8:
						goto IL_01AE;
					case 9:
						num2 = 0;
						continue;
					case 10:
						goto IL_012B;
					case 11:
						if (this.ᜀ.\u1733 != 0)
						{
							num2 = 7;
							continue;
						}
						goto IL_01AE;
					}
					break;
					IL_00E4:
					if (this.ᜀ.ᜱ == 0)
					{
						num2 = 5;
						continue;
					}
					num5 = 0;
					num2 = 8;
					continue;
					IL_0102:
					num2 = 6;
					continue;
					IL_01AE:
					this.ᜀ((num5 << 4) + num3);
					num++;
					num2 = 4;
				}
			}
			IL_012B:
			if (true)
			{
			}
			this.ᜀ(this.ᜀ.ᜱ);
			this.ᜀ(this.ᜀ.\u1732);
			this.ᜀ((this.ᜀ.\u1733 << 4) + this.ᜀ.\u1734);
			return;
		}
	}

	// Token: 0x06005BA4 RID: 23460 RVA: 0x00493114 File Offset: 0x00492114
	private void ᜁ(JPEG_MARKER A_0)
	{
		for (;;)
		{
			IL_0048:
			this.ᜀ(A_0);
			this.ᜁ(3 * this.ᜀ.ᜐ + 2 + 5 + 1);
			if (true)
			{
			}
			int num = 3;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (false)
					{
					}
					int num2;
					switch (num)
					{
					case 0:
						goto IL_019C;
					case 1:
						goto IL_00EC;
					case 2:
						if (this.ᜀ.ᜋ > 65535)
						{
							num = 0;
							continue;
						}
						goto IL_00EC;
					case 3:
						if (this.ᜀ.ᜌ <= 65535)
						{
							num = 8;
							continue;
						}
						goto IL_019C;
					case 4:
						goto IL_0173;
					case 5:
						return;
					case 6:
					{
						if (num2 >= this.ᜀ.ᜐ)
						{
							goto IL_018F;
						}
						spr\u2387 spr_u = this.ᜀ.ᜉ()[num2];
						this.ᜀ(spr_u.ᜁ());
						this.ᜀ((spr_u.ᜇ() << 4) + spr_u.ᜅ());
						this.ᜀ(spr_u.ᜃ());
						num2++;
						num = 4;
						continue;
					}
					case 7:
						goto IL_0173;
					case 8:
						num = 2;
						continue;
					}
					goto IL_0048;
					IL_00EC:
					this.ᜀ(this.ᜀ.ᜏ);
					this.ᜁ(this.ᜀ.ᜌ);
					this.ᜁ(this.ᜀ.ᜋ);
					this.ᜀ(this.ᜀ.ᜐ);
					num2 = 0;
					num = 7;
					continue;
					IL_0173:
					num = 6;
					continue;
					IL_019C:
					this.ᜀ.ᜀ(J_MESSAGE_CODE.JERR_IMAGE_TOO_BIG, new object[] { 65535 });
					num = 1;
					continue;
				}
				}
				IL_018F:
				num = 5;
			}
		}
	}

	// Token: 0x06005BA5 RID: 23461 RVA: 0x004932F0 File Offset: 0x004922F0
	private void ᜂ()
	{
		for (;;)
		{
			this.ᜀ(JPEG_MARKER.APP14);
			this.ᜁ(14);
			this.ᜀ(65);
			this.ᜀ(100);
			this.ᜀ(111);
			this.ᜀ(98);
			this.ᜀ(101);
			this.ᜁ(100);
			this.ᜁ(0);
			this.ᜁ(0);
			J_COLOR_SPACE ᜑ = this.ᜀ.ᜑ;
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch (ᜑ)
					{
					case J_COLOR_SPACE.JCS_YCbCr:
						goto IL_00AF;
					case J_COLOR_SPACE.JCS_CMYK:
						goto IL_00E8;
					case J_COLOR_SPACE.JCS_YCCK:
						goto IL_00A7;
					default:
						num = 1;
						continue;
					}
					break;
				case 1:
					num = 2;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						goto IL_00D8;
					}
					break;
				}
				break;
			}
		}
		IL_00A7:
		this.ᜀ(2);
		return;
		IL_00AF:
		this.ᜀ(1);
		return;
		IL_00D8:
		if (true)
		{
		}
		if (false)
		{
		}
		IL_00E8:
		this.ᜀ(0);
	}

	// Token: 0x06005BA6 RID: 23462 RVA: 0x004933EC File Offset: 0x004923EC
	private void ᜁ()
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
		this.ᜀ(JPEG_MARKER.DRI);
		this.ᜁ(4);
		this.ᜁ(this.ᜀ.\u171D);
	}

	// Token: 0x06005BA7 RID: 23463 RVA: 0x0049344C File Offset: 0x0049244C
	private void ᜀ(int A_0, bool A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u1DAF spr_u1DAF = this.ᜀ.\u1714[A_0];
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜀ.ᜀ(J_MESSAGE_CODE.JERR_NO_HUFF_TABLE, new object[] { A_0 });
						if (true)
						{
						}
						num = 11;
						continue;
					case 1:
						if (spr_u1DAF == null)
						{
							num = 0;
							continue;
						}
						goto IL_01CA;
					case 2:
						goto IL_01A5;
					case 3:
						goto IL_01A5;
					case 4:
						spr_u1DAF.ᜀ(true);
						num = 20;
						continue;
					case 5:
						if (A_1)
						{
							num = 19;
							continue;
						}
						goto IL_015F;
					case 6:
					{
						int num2;
						this.ᜁ(num2 + 2 + 1 + 16);
						this.ᜀ(A_0);
						int num3 = 1;
						num = 7;
						continue;
					}
					case 7:
						goto IL_0099;
					case 8:
					{
						this.ᜀ(JPEG_MARKER.DHT);
						int num2 = 0;
						int num4 = 1;
						num = 2;
						continue;
					}
					case 9:
					{
						int num4;
						if (num4 > 16)
						{
							num = 6;
							continue;
						}
						int num2;
						num2 += (int)spr_u1DAF.ᜁ()[num4];
						num4++;
						num = 3;
						continue;
					}
					case 10:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_015F;
						default:
						{
							if (false)
							{
							}
							int num5 = 0;
							num = 18;
							continue;
						}
						}
						break;
					case 11:
						goto IL_01CA;
					case 12:
					{
						int num3;
						if (num3 > 16)
						{
							num = 10;
							continue;
						}
						this.ᜀ((int)spr_u1DAF.ᜁ()[num3]);
						num3++;
						num = 14;
						continue;
					}
					case 13:
						goto IL_01EF;
					case 14:
						goto IL_0099;
					case 15:
					{
						int num2;
						int num5;
						if (num5 >= num2)
						{
							num = 4;
							continue;
						}
						this.ᜀ((int)spr_u1DAF.ᜂ()[num5]);
						num5++;
						num = 13;
						continue;
					}
					case 16:
						if (!spr_u1DAF.ᜀ())
						{
							num = 8;
							continue;
						}
						return;
					case 17:
						goto IL_015F;
					case 18:
						goto IL_01EF;
					case 19:
						spr_u1DAF = this.ᜀ.\u1715[A_0];
						A_0 += 16;
						num = 17;
						continue;
					case 20:
						return;
					}
					break;
					IL_0099:
					num = 12;
					continue;
					IL_015F:
					num = 1;
					continue;
					IL_01A5:
					num = 9;
					continue;
					IL_01CA:
					num = 16;
					continue;
					IL_01EF:
					num = 15;
				}
			}
			return;
		}
	}

	// Token: 0x06005BA8 RID: 23464 RVA: 0x00493700 File Offset: 0x00492700
	private int ᜂ(int A_0)
	{
		switch (0)
		{
		default:
		{
			int num2;
			for (;;)
			{
				spr\u2581 spr_u = this.ᜀ.\u1713[A_0];
				int num = 20;
				for (;;)
				{
					int num3;
					int num4;
					int num5;
					switch (num)
					{
					case 0:
						if (num2 != 0)
						{
							num = 18;
							continue;
						}
						goto IL_0279;
					case 1:
						goto IL_00B1;
					case 2:
						goto IL_0254;
					case 3:
						goto IL_01BA;
					case 4:
						spr_u.ᜀ(true);
						num = 14;
						continue;
					case 5:
						goto IL_01BA;
					case 6:
						goto IL_00B1;
					case 7:
						this.ᜀ.ᜀ(J_MESSAGE_CODE.JERR_NO_QUANT_TABLE, new object[] { A_0 });
						num = 10;
						continue;
					case 8:
						num = 12;
						continue;
					case 9:
						if (num3 >= 64)
						{
							num = 4;
							continue;
						}
						num4 = (int)spr_u.ᜁ[spr\u1BA7.ᜀ[num3]];
						num = 0;
						continue;
					case 10:
						goto IL_01DF;
					case 11:
						goto IL_0279;
					case 12:
						if (!spr_u.ᜀ())
						{
							num = 13;
							continue;
						}
						return num2;
					case 13:
						this.ᜀ(JPEG_MARKER.DQT);
						num = 16;
						continue;
					case 14:
						return num2;
					case 15:
						if (num5 >= 64)
						{
							if (true)
							{
							}
							num = 8;
							continue;
						}
						num = 19;
						continue;
					case 16:
						this.ᜁ((num2 != 0) ? 131 : 67);
						this.ᜀ(A_0 + (num2 << 4));
						num3 = 0;
						num = 5;
						continue;
					case 17:
						num2 = 1;
						num = 2;
						continue;
					case 18:
						this.ᜀ(num4 >> 8);
						num = 11;
						continue;
					case 19:
						IL_0133:
						if (spr_u.ᜁ[num5] > 255)
						{
							num = 17;
							continue;
						}
						goto IL_0254;
					case 20:
						if (spr_u == null)
						{
							num = 7;
							continue;
						}
						goto IL_01DF;
					}
					break;
					IL_00B1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0133;
					default:
						if (false)
						{
						}
						num = 15;
						continue;
					}
					IL_01BA:
					num = 9;
					continue;
					IL_01DF:
					num2 = 0;
					num5 = 0;
					num = 6;
					continue;
					IL_0254:
					num5++;
					num = 1;
					continue;
					IL_0279:
					this.ᜀ(num4 & 255);
					num3++;
					num = 3;
				}
			}
			return num2;
		}
		}
	}

	// Token: 0x06005BA9 RID: 23465 RVA: 0x004939AC File Offset: 0x004929AC
	private void ᜀ()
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
		this.ᜀ(JPEG_MARKER.APP0);
		this.ᜁ(16);
		this.ᜀ(74);
		this.ᜀ(70);
		this.ᜀ(73);
		this.ᜀ(70);
		this.ᜀ(0);
		this.ᜀ((int)this.ᜀ.ᜠ);
		this.ᜀ((int)this.ᜀ.ᜡ);
		this.ᜀ((int)this.ᜀ.ᜢ);
		this.ᜁ((int)this.ᜀ.ᜣ);
		this.ᜁ((int)this.ᜀ.ᜤ);
		this.ᜀ(0);
		this.ᜀ(0);
	}

	// Token: 0x06005BAA RID: 23466 RVA: 0x00493A84 File Offset: 0x00492A84
	private void ᜀ(JPEG_MARKER A_0)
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
		this.ᜀ(255);
		this.ᜀ((int)A_0);
	}

	// Token: 0x06005BAB RID: 23467 RVA: 0x00493AD4 File Offset: 0x00492AD4
	private void ᜁ(int A_0)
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
		this.ᜀ((A_0 >> 8) & 255);
		this.ᜀ(A_0 & 255);
	}

	// Token: 0x06005BAC RID: 23468 RVA: 0x00493B2C File Offset: 0x00492B2C
	private void ᜀ(int A_0)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0038;
		default:
			if (false)
			{
			}
			num = 2;
			break;
		}
		for (;;)
		{
			IL_0026:
			switch (num)
			{
			case 0:
				goto IL_0072;
			case 1:
				this.ᜀ.ᜀ(J_MESSAGE_CODE.JERR_CANT_SUSPEND);
				if (true)
				{
				}
				num = 0;
				continue;
			}
			goto IL_0038;
		}
		IL_0072:
		return;
		IL_0038:
		if (!this.ᜀ.ᜊ.ᜁ(A_0))
		{
			num = 1;
			goto IL_0026;
		}
	}

	// Token: 0x04003FAE RID: 16302
	private spr\u207A ᜀ;

	// Token: 0x04003FAF RID: 16303
	private int ᜁ;
}
