using System;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;

// Token: 0x02000B65 RID: 2917
internal class spr\u1BAC
{
	// Token: 0x06005BAD RID: 23469 RVA: 0x00493BB8 File Offset: 0x00492BB8
	public spr\u1BAC(spr\u1A55 A_0)
	{
		this.ᜃ = A_0;
		this.ᜄ = new spr\u1A55.ᜀ(spr\u1BAC.ᜁ);
		for (int i = 0; i < 16; i++)
		{
			this.ᜅ[i] = new spr\u1A55.ᜀ(spr\u1BAC.ᜁ);
			this.ᜇ[i] = 0;
		}
		this.ᜅ[0] = new spr\u1A55.ᜀ(spr\u1BAC.ᜀ);
		this.ᜅ[14] = new spr\u1A55.ᜀ(spr\u1BAC.ᜀ);
		this.ᜍ();
	}

	// Token: 0x06005BAE RID: 23470 RVA: 0x00493C5C File Offset: 0x00492C5C
	public void ᜍ()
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
		this.ᜃ.ᜀ(null);
		this.ᜃ.\u171C = 0;
		this.ᜃ.ᝂ = 0;
		this.ᜈ = false;
		this.ᜉ = false;
		this.ᜋ = 0;
		this.ᜌ = null;
	}

	// Token: 0x06005BAF RID: 23471 RVA: 0x00493CD8 File Offset: 0x00492CD8
	public ReadResult ᜊ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 11;
				for (;;)
				{
					JPEG_MARKER ᝂ;
					switch (num)
					{
					case 0:
						return ReadResult.JPEG_SUSPENDED;
					case 1:
						if (!this.ᜃ())
						{
							num = 22;
							continue;
						}
						goto IL_05DD;
					case 2:
						if (!this.ᜋ())
						{
							num = 5;
							continue;
						}
						goto IL_0356;
					case 3:
						goto IL_0549;
					case 4:
						if (!this.ᜃ.ᝈ.ᜅ[this.ᜃ.ᝂ - 224](this.ᜃ))
						{
							num = 13;
							continue;
						}
						goto IL_05DD;
					case 5:
						goto IL_04A3;
					case 6:
						if (!this.ᜃ.ᝈ.ᜈ)
						{
							num = 27;
							continue;
						}
						num = 2;
						continue;
					case 7:
						return ReadResult.JPEG_SUSPENDED;
					case 8:
						if (true)
						{
						}
						goto IL_05DD;
					case 9:
						num = 10;
						continue;
					case 10:
						switch (ᝂ)
						{
						case JPEG_MARKER.SOF0:
						case JPEG_MARKER.SOF1:
							num = 21;
							continue;
						case JPEG_MARKER.SOF2:
							num = 12;
							continue;
						case JPEG_MARKER.SOF3:
						case JPEG_MARKER.SOF5:
						case JPEG_MARKER.SOF6:
						case JPEG_MARKER.SOF7:
						case JPEG_MARKER.JPG:
						case JPEG_MARKER.SOF9:
						case JPEG_MARKER.SOF10:
						case JPEG_MARKER.SOF11:
						case JPEG_MARKER.SOF13:
						case JPEG_MARKER.SOF14:
						case JPEG_MARKER.SOF15:
							this.ᜃ.ᜀ(J_MESSAGE_CODE.JERR_SOF_UNSUPPORTED, new object[] { this.ᜃ.ᝂ });
							num = 30;
							continue;
						case JPEG_MARKER.DHT:
							num = 1;
							continue;
						case JPEG_MARKER.DAC:
							num = 29;
							continue;
						case JPEG_MARKER.RST0:
						case JPEG_MARKER.RST1:
						case JPEG_MARKER.RST2:
						case JPEG_MARKER.RST3:
						case JPEG_MARKER.RST4:
						case JPEG_MARKER.RST5:
						case JPEG_MARKER.RST6:
						case JPEG_MARKER.RST7:
							goto IL_03AF;
						case JPEG_MARKER.SOI:
							num = 14;
							continue;
						case JPEG_MARKER.EOI:
							goto IL_0176;
						case JPEG_MARKER.SOS:
							num = 31;
							continue;
						case JPEG_MARKER.DQT:
							num = 16;
							continue;
						case JPEG_MARKER.DNL:
							num = 32;
							continue;
						case JPEG_MARKER.DRI:
							num = 34;
							continue;
						case JPEG_MARKER.DHP:
						case JPEG_MARKER.EXP:
						case JPEG_MARKER.JPG0:
						case (JPEG_MARKER)241:
						case (JPEG_MARKER)242:
						case (JPEG_MARKER)243:
						case (JPEG_MARKER)244:
						case (JPEG_MARKER)245:
						case (JPEG_MARKER)246:
						case (JPEG_MARKER)247:
						case (JPEG_MARKER)248:
						case (JPEG_MARKER)249:
						case (JPEG_MARKER)250:
						case (JPEG_MARKER)251:
						case (JPEG_MARKER)252:
						case JPEG_MARKER.JPG13:
							goto IL_01BC;
						case JPEG_MARKER.APP0:
						case JPEG_MARKER.APP1:
						case JPEG_MARKER.APP2:
						case JPEG_MARKER.APP3:
						case JPEG_MARKER.APP4:
						case JPEG_MARKER.APP5:
						case JPEG_MARKER.APP6:
						case JPEG_MARKER.APP7:
						case JPEG_MARKER.APP8:
						case JPEG_MARKER.APP9:
						case JPEG_MARKER.APP10:
						case JPEG_MARKER.APP11:
						case JPEG_MARKER.APP12:
						case JPEG_MARKER.APP13:
						case JPEG_MARKER.APP14:
						case JPEG_MARKER.APP15:
							num = 4;
							continue;
						case JPEG_MARKER.COM:
							num = 20;
							continue;
						default:
							num = 36;
							continue;
						}
						break;
					case 12:
						if (!this.ᜀ(true))
						{
							num = 25;
							continue;
						}
						goto IL_05DD;
					case 13:
						return ReadResult.JPEG_SUSPENDED;
					case 14:
						if (!this.ᜅ())
						{
							num = 24;
							continue;
						}
						goto IL_05DD;
					case 15:
						if (!this.ᜀ())
						{
							num = 3;
							continue;
						}
						goto IL_0356;
					case 16:
						if (!this.ᜂ())
						{
							num = 23;
							continue;
						}
						goto IL_05DD;
					case 17:
						goto IL_01BC;
					case 18:
						return ReadResult.JPEG_SUSPENDED;
					case 19:
						goto IL_05F5;
					case 20:
						if (!this.ᜃ.ᝈ.ᜄ(this.ᜃ))
						{
							num = 37;
							continue;
						}
						goto IL_05DD;
					case 21:
						if (!this.ᜀ(false))
						{
							num = 33;
							continue;
						}
						goto IL_05DD;
					case 22:
						return ReadResult.JPEG_SUSPENDED;
					case 23:
						return ReadResult.JPEG_SUSPENDED;
					case 24:
						return ReadResult.JPEG_SUSPENDED;
					case 25:
						return ReadResult.JPEG_SUSPENDED;
					case 26:
						num = 6;
						continue;
					case 27:
						num = 15;
						continue;
					case 28:
						if (ᝂ != JPEG_MARKER.TEM)
						{
							num = 9;
							continue;
						}
						goto IL_03AF;
					case 29:
						if (!spr\u1BAC.ᜁ(this.ᜃ))
						{
							num = 7;
							continue;
						}
						goto IL_05DD;
					case 30:
						goto IL_05DD;
					case 31:
						if (!this.ᜄ())
						{
							num = 18;
							continue;
						}
						goto IL_054D;
					case 32:
						if (!spr\u1BAC.ᜁ(this.ᜃ))
						{
							num = 38;
							continue;
						}
						goto IL_05DD;
					case 33:
						return ReadResult.JPEG_SUSPENDED;
					case 34:
						if (!this.ᜁ())
						{
							num = 0;
							continue;
						}
						goto IL_05DD;
					case 35:
						goto IL_05DD;
					case 36:
						num = 17;
						continue;
					case 37:
						return ReadResult.JPEG_SUSPENDED;
					case 38:
						return ReadResult.JPEG_SUSPENDED;
					}
					if (this.ᜃ.ᝂ == 0)
					{
						num = 26;
						continue;
					}
					goto IL_0356;
					IL_01BC:
					this.ᜃ.ᜀ(J_MESSAGE_CODE.JERR_UNKNOWN_MARKER, new object[] { this.ᜃ.ᝂ });
					num = 8;
					continue;
					IL_0356:
					ᝂ = (JPEG_MARKER)this.ᜃ.ᝂ;
					num = 28;
					continue;
					IL_03AF:
					this.ᜃ.ᜀ(1, J_MESSAGE_CODE.JTRC_PARMLESS_MARKER, new object[] { this.ᜃ.ᝂ });
					num = 35;
					continue;
					IL_05DD:
					this.ᜃ.ᝂ = 0;
					num = 19;
				}
				IL_05F5:;
			}
			return ReadResult.JPEG_SUSPENDED;
			IL_0176:
			this.ᜃ.ᜀ(1, J_MESSAGE_CODE.JTRC_EOI);
			this.ᜃ.ᝂ = 0;
			return ReadResult.JPEG_REACHED_EOI;
			IL_04A3:
			return ReadResult.JPEG_SUSPENDED;
			IL_0549:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return ReadResult.JPEG_SUSPENDED;
			default:
				if (false)
				{
				}
				return ReadResult.JPEG_SUSPENDED;
			}
			IL_054D:
			this.ᜃ.ᝂ = 0;
			return ReadResult.JPEG_REACHED_SOS;
		}
	}

	// Token: 0x06005BB0 RID: 23472 RVA: 0x004942E0 File Offset: 0x004932E0
	public bool ᜈ()
	{
		int num = 7;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (!this.ᜃ.ᜀ.ᜀ(this.ᜃ, this.ᜃ.ᝈ.ᜊ))
				{
					num = 5;
					continue;
				}
				goto IL_0143;
			case 1:
				this.ᜃ.ᜀ(3, J_MESSAGE_CODE.JTRC_RST, new object[] { this.ᜃ.ᝈ.ᜊ });
				this.ᜃ.ᝂ = 0;
				num = 4;
				continue;
			case 2:
				if (!this.ᜋ())
				{
					num = 6;
					continue;
				}
				goto IL_0095;
			case 3:
				num = 2;
				continue;
			case 4:
				goto IL_0139;
			case 5:
				return false;
			case 6:
				return false;
			case 8:
				if (this.ᜃ.ᝂ == 208 + this.ᜃ.ᝈ.ᜊ)
				{
					num = 1;
					continue;
				}
				num = 0;
				continue;
			}
			if (this.ᜃ.ᝂ == 0)
			{
				num = 3;
				continue;
			}
			IL_0095:
			num = 8;
		}
		return false;
		IL_0139:
		if (true)
		{
		}
		IL_0143:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return false;
		default:
			if (false)
			{
			}
			this.ᜃ.ᝈ.ᜊ = (this.ᜃ.ᝈ.ᜊ + 1) & 7;
			return true;
		}
	}

	// Token: 0x06005BB1 RID: 23473 RVA: 0x00494474 File Offset: 0x00493474
	public bool ᜋ()
	{
		int num2;
		for (;;)
		{
			int num = 14;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return false;
				case 1:
					goto IL_00D3;
				case 2:
					this.ᜃ.ᜁ(J_MESSAGE_CODE.JWRN_EXTRANEOUS_DATA, new object[]
					{
						this.ᜃ.ᝈ.ᜋ,
						num2
					});
					this.ᜃ.ᝈ.ᜋ = 0;
					num = 7;
					continue;
				case 3:
					if (num2 == 255)
					{
						num = 4;
						continue;
					}
					this.ᜃ.ᝈ.ᜋ++;
					num = 15;
					continue;
				case 4:
					goto IL_01A2;
				case 5:
					if (!this.ᜃ.ᜀ.ᜀ(out num2))
					{
						num = 0;
						continue;
					}
					num = 10;
					continue;
				case 6:
					num = 9;
					continue;
				case 7:
					goto IL_019D;
				case 8:
					goto IL_0146;
				case 9:
					if (num2 == 0)
					{
						num = 11;
						continue;
					}
					num = 12;
					continue;
				case 10:
					if (num2 != 255)
					{
						if (true)
						{
						}
						num = 6;
						continue;
					}
					goto IL_01A2;
				case 11:
					this.ᜃ.ᝈ.ᜋ += 2;
					num = 8;
					continue;
				case 12:
					if (this.ᜃ.ᝈ.ᜋ != 0)
					{
						num = 2;
						continue;
					}
					goto IL_022E;
				case 13:
					goto IL_006F;
				case 15:
					if (!this.ᜃ.ᜀ.ᜀ(out num2))
					{
						num = 1;
						continue;
					}
					goto IL_01FE;
				}
				if (!this.ᜃ.ᜀ.ᜀ(out num2))
				{
					num = 13;
					continue;
				}
				goto IL_01FE;
				IL_01A2:
				num = 5;
				continue;
				IL_01FE:
				num = 3;
			}
			IL_0146:;
		}
		IL_006F:
		return false;
		IL_00D3:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return false;
		default:
			if (false)
			{
			}
			return false;
		}
		IL_019D:
		IL_022E:
		this.ᜃ.ᝂ = num2;
		return true;
	}

	// Token: 0x06005BB2 RID: 23474 RVA: 0x004946BC File Offset: 0x004936BC
	public void ᜀ(int A_0, spr\u1A55.ᜀ A_1)
	{
		int num = 5;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_009F;
				default:
					if (false)
					{
					}
					if (A_0 <= 239)
					{
						num = 4;
						continue;
					}
					goto IL_00B7;
				}
				break;
			case 1:
				if (A_0 >= 224)
				{
					num = 2;
					continue;
				}
				goto IL_00B7;
			case 2:
				num = 0;
				continue;
			case 3:
				goto IL_0038;
			case 4:
				goto IL_006E;
			}
			if (A_0 == 254)
			{
				num = 3;
			}
			else
			{
				if (true)
				{
				}
				num = 1;
			}
		}
		IL_0038:
		goto IL_009F;
		IL_006E:
		this.ᜅ[A_0 - 224] = A_1;
		return;
		IL_009F:
		this.ᜄ = A_1;
		return;
		IL_00B7:
		this.ᜃ.ᜀ(J_MESSAGE_CODE.JERR_UNKNOWN_MARKER, new object[] { A_0 });
	}

	// Token: 0x06005BB3 RID: 23475 RVA: 0x004947A0 File Offset: 0x004937A0
	public void ᜀ(int A_0, int A_1)
	{
		int num = 0;
		spr\u1A55.ᜀ ᜀ;
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_007F;
			case 2:
				num = 12;
				continue;
			case 3:
				if (A_0 == 238)
				{
					num = 8;
					continue;
				}
				goto IL_007F;
			case 4:
				num = 22;
				continue;
			case 5:
				A_1 = 14;
				num = 14;
				continue;
			case 6:
				A_1 = 12;
				num = 1;
				continue;
			case 7:
				if (A_0 == 224)
				{
					num = 4;
					continue;
				}
				goto IL_01A5;
			case 8:
				num = 10;
				continue;
			case 9:
				num = 19;
				continue;
			case 10:
				if (A_1 < 12)
				{
					num = 6;
					continue;
				}
				goto IL_007F;
			case 11:
				if (A_0 != 224)
				{
					num = 9;
					continue;
				}
				goto IL_01EE;
			case 12:
				if (A_0 <= 239)
				{
					num = 16;
					continue;
				}
				goto IL_0272;
			case 13:
				if (A_0 >= 224)
				{
					num = 2;
					continue;
				}
				goto IL_0272;
			case 14:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0272;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					goto IL_007F;
				}
				break;
			case 15:
				goto IL_01EE;
			case 16:
				goto IL_01E9;
			case 17:
				if (A_0 == 254)
				{
					num = 21;
					continue;
				}
				num = 13;
				continue;
			case 18:
				ᜀ = new spr\u1A55.ᜀ(spr\u1BAC.ᜂ);
				num = 7;
				continue;
			case 19:
				if (A_0 == 238)
				{
					num = 15;
					continue;
				}
				goto IL_007F;
			case 20:
				goto IL_007F;
			case 21:
				goto IL_009A;
			case 22:
				if (A_1 < 14)
				{
					num = 5;
					continue;
				}
				goto IL_01A5;
			}
			if (A_1 != 0)
			{
				num = 18;
				continue;
			}
			ᜀ = new spr\u1A55.ᜀ(spr\u1BAC.ᜁ);
			num = 11;
			continue;
			IL_007F:
			num = 17;
			continue;
			IL_01A5:
			num = 3;
			continue;
			IL_01EE:
			ᜀ = new spr\u1A55.ᜀ(spr\u1BAC.ᜀ);
			num = 20;
		}
		IL_009A:
		this.ᜄ = ᜀ;
		this.ᜆ = A_1;
		return;
		IL_01E9:
		this.ᜅ[A_0 - 224] = ᜀ;
		this.ᜇ[A_0 - 224] = A_1;
		return;
		IL_0272:
		this.ᜃ.ᜀ(J_MESSAGE_CODE.JERR_UNKNOWN_MARKER, new object[] { A_0 });
	}

	// Token: 0x06005BB4 RID: 23476 RVA: 0x00494A40 File Offset: 0x00493A40
	public bool ᜌ()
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
		return this.ᜈ;
	}

	// Token: 0x06005BB5 RID: 23477 RVA: 0x00494A84 File Offset: 0x00493A84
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
		return this.ᜉ;
	}

	// Token: 0x06005BB6 RID: 23478 RVA: 0x00494AC8 File Offset: 0x00493AC8
	public int ᜇ()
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
		return this.ᜊ;
	}

	// Token: 0x06005BB7 RID: 23479 RVA: 0x00494B0C File Offset: 0x00493B0C
	public int ᜉ()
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
		return this.ᜋ;
	}

	// Token: 0x06005BB8 RID: 23480 RVA: 0x00494B50 File Offset: 0x00493B50
	public void ᜀ(int A_0)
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
		this.ᜋ += A_0;
	}

	// Token: 0x06005BB9 RID: 23481 RVA: 0x00494B9C File Offset: 0x00493B9C
	private static bool ᜂ(spr\u1A55 A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u2187 spr_u = A_0.ᝈ.ᜌ;
				byte[] array = null;
				int num = 0;
				int num2 = 0;
				int num3 = 25;
				for (;;)
				{
					JPEG_MARKER ᝂ;
					byte[] array2;
					int num4;
					int num5;
					int num6;
					JPEG_MARKER ᝂ2;
					switch (num3)
					{
					case 0:
						if (ᝂ != JPEG_MARKER.APP0)
						{
							num3 = 29;
							continue;
						}
						spr\u1BAC.ᜁ(A_0, array2, num4, num);
						num3 = 13;
						continue;
					case 1:
						if (num > 0)
						{
							num3 = 19;
							continue;
						}
						return true;
					case 2:
						A_0.ᜱ.Add(spr_u);
						array = spr_u.ᜀ();
						num2 = 0;
						num = spr_u.ᜂ() - num4;
						num3 = 24;
						continue;
					case 3:
						if (num5 >= num4)
						{
							num3 = 23;
							continue;
						}
						A_0.ᝈ.ᜍ = num5;
						num3 = 11;
						continue;
					case 4:
						return false;
					case 5:
						num6 = num;
						num3 = 35;
						continue;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_03BC;
						default:
							if (false)
							{
							}
							goto IL_0150;
						}
						break;
					case 7:
						return false;
					case 8:
						goto IL_0150;
					case 9:
						num3 = 32;
						continue;
					case 10:
						goto IL_028E;
					case 11:
						goto IL_03BC;
					case 12:
						num3 = 43;
						continue;
					case 13:
						goto IL_05A7;
					case 14:
						if (num >= 0)
						{
							num3 = 12;
							continue;
						}
						num4 = (num5 = 0);
						array = null;
						num3 = 33;
						continue;
					case 15:
						if (num4 != 0)
						{
							num3 = 9;
							continue;
						}
						goto IL_0376;
					case 16:
						if (num < num6)
						{
							num3 = 5;
							continue;
						}
						goto IL_04C8;
					case 17:
						num6 = A_0.ᝈ.ᜆ;
						num3 = 6;
						continue;
					case 18:
						if (!A_0.ᜀ.ᜁ(out num))
						{
							num3 = 4;
							continue;
						}
						num -= 2;
						num3 = 14;
						continue;
					case 19:
						A_0.ᜀ.ᜀ(num);
						num3 = 10;
						continue;
					case 20:
						goto IL_0219;
					case 21:
						num3 = 40;
						continue;
					case 22:
						goto IL_03DD;
					case 23:
						num3 = 41;
						continue;
					case 24:
						goto IL_0404;
					case 25:
						if (spr_u == null)
						{
							num3 = 28;
							continue;
						}
						num5 = A_0.ᝈ.ᜍ;
						num4 = spr_u.ᜀ().Length;
						array = spr_u.ᜀ();
						num2 = num5;
						num3 = 26;
						continue;
					case 26:
						goto IL_03DD;
					case 27:
						A_0.ᜀ(1, J_MESSAGE_CODE.JTRC_MISC_MARKER, new object[]
						{
							A_0.ᝂ,
							num4 + num
						});
						num3 = 30;
						continue;
					case 28:
						num3 = 18;
						continue;
					case 29:
						num3 = 42;
						continue;
					case 30:
						goto IL_05A7;
					case 31:
						goto IL_0376;
					case 32:
						if (ᝂ2 != JPEG_MARKER.APP0)
						{
							num3 = 21;
							continue;
						}
						goto IL_0548;
					case 33:
						goto IL_03DD;
					case 34:
						array2 = new byte[array.Length];
						num3 = 20;
						continue;
					case 35:
						if (true)
						{
						}
						goto IL_04C8;
					case 36:
						goto IL_0219;
					case 37:
						goto IL_0548;
					case 38:
						num3 = 27;
						continue;
					case 39:
						goto IL_05A7;
					case 40:
						if (ᝂ2 == JPEG_MARKER.APP14)
						{
							num3 = 37;
							continue;
						}
						goto IL_0376;
					case 41:
						if (spr_u != null)
						{
							num3 = 2;
							continue;
						}
						goto IL_0404;
					case 42:
						if (ᝂ != JPEG_MARKER.APP14)
						{
							num3 = 38;
							continue;
						}
						spr\u1BAC.ᜀ(A_0, array2, num4, num);
						num3 = 39;
						continue;
					case 43:
						if (A_0.ᝂ == 254)
						{
							num3 = 17;
							continue;
						}
						num6 = A_0.ᝈ.ᜇ[A_0.ᝂ - 224];
						num3 = 8;
						continue;
					case 44:
						if (num4 != 0)
						{
							num3 = 34;
							continue;
						}
						goto IL_0219;
					}
					break;
					IL_0150:
					num3 = 16;
					continue;
					IL_0219:
					num3 = 3;
					continue;
					IL_0376:
					ᝂ = (JPEG_MARKER)A_0.ᝂ;
					num3 = 0;
					continue;
					IL_03BC:
					if (!A_0.ᜀ.ᜃ())
					{
						num3 = 7;
						continue;
					}
					int num7 = A_0.ᜀ.ᜀ(array2, num4 - num5);
					Buffer.BlockCopy(array2, 0, array, num2, num4 - num5);
					num5 += num7;
					num3 = 36;
					continue;
					IL_03DD:
					array2 = null;
					num3 = 44;
					continue;
					IL_0404:
					A_0.ᝈ.ᜌ = null;
					ᝂ2 = (JPEG_MARKER)A_0.ᝂ;
					num3 = 15;
					continue;
					IL_04C8:
					spr_u = new spr\u2187((byte)A_0.ᝂ, num, num6);
					array = spr_u.ᜀ();
					A_0.ᝈ.ᜌ = spr_u;
					A_0.ᝈ.ᜍ = 0;
					num5 = 0;
					num4 = num6;
					num3 = 22;
					continue;
					IL_0548:
					array2 = new byte[array.Length];
					Buffer.BlockCopy(array, num2, array2, 0, array.Length - num2);
					num3 = 31;
					continue;
					IL_05A7:
					num3 = 1;
				}
			}
			IL_028E:
			return true;
		}
	}

	// Token: 0x06005BBA RID: 23482 RVA: 0x00495174 File Offset: 0x00494174
	private static bool ᜁ(spr\u1A55 A_0)
	{
		int num = 1;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				A_0.ᜀ.ᜀ(num2);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007A;
				default:
					if (false)
					{
					}
					num = 3;
					continue;
				}
				break;
			case 2:
				if (num2 > 0)
				{
					num = 0;
					continue;
				}
				return true;
			case 3:
				return true;
			case 4:
				return false;
			}
			if (!A_0.ᜀ.ᜁ(out num2))
			{
				if (true)
				{
				}
				num = 4;
				continue;
			}
			IL_007A:
			num2 -= 2;
			A_0.ᜀ(1, J_MESSAGE_CODE.JTRC_MISC_MARKER, new object[] { A_0.ᝂ, num2 });
			num = 2;
		}
		return false;
	}

	// Token: 0x06005BBB RID: 23483 RVA: 0x00495254 File Offset: 0x00494254
	private static bool ᜀ(spr\u1A55 A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 0;
			for (;;)
			{
				byte[] array;
				int num3;
				int num4;
				int num5;
				switch (num)
				{
				case 1:
					num = 13;
					continue;
				case 2:
					goto IL_00B5;
				case 3:
				{
					int num2;
					if (!A_0.ᜀ.ᜀ(out num2))
					{
						num = 18;
						continue;
					}
					array[num3] = (byte)num2;
					num3++;
					num = 22;
					continue;
				}
				case 4:
					goto IL_018F;
				case 5:
					num = 14;
					continue;
				case 6:
					if (true)
					{
					}
					if (num4 >= 14)
					{
						num = 10;
						continue;
					}
					num = 16;
					continue;
				case 7:
					A_0.ᜀ.ᜀ(num4);
					num = 9;
					continue;
				case 8:
					num5 = num4;
					num = 17;
					continue;
				case 9:
					goto IL_0226;
				case 10:
					num5 = 14;
					num = 20;
					continue;
				case 11:
				{
					JPEG_MARKER ᝂ;
					if (ᝂ != JPEG_MARKER.APP0)
					{
						num = 5;
						continue;
					}
					spr\u1BAC.ᜁ(A_0, array, num5, num4);
					num = 4;
					continue;
				}
				case 12:
					return false;
				case 13:
					A_0.ᜀ(J_MESSAGE_CODE.JERR_UNKNOWN_MARKER, new object[] { A_0.ᝂ });
					num = 19;
					continue;
				case 14:
				{
					JPEG_MARKER ᝂ;
					if (ᝂ != JPEG_MARKER.APP14)
					{
						num = 1;
						continue;
					}
					spr\u1BAC.ᜀ(A_0, array, num5, num4);
					num = 15;
					continue;
				}
				case 15:
					goto IL_018F;
				case 16:
					if (num4 > 0)
					{
						num = 8;
						continue;
					}
					goto IL_026A;
				case 17:
					goto IL_026A;
				case 18:
					return false;
				case 19:
					goto IL_018F;
				case 20:
					goto IL_026A;
				case 21:
				{
					if (num3 >= num5)
					{
						num = 23;
						continue;
					}
					int num2 = 0;
					num = 3;
					continue;
				}
				case 22:
					goto IL_00B5;
				case 23:
				{
					num4 -= num5;
					JPEG_MARKER ᝂ = (JPEG_MARKER)A_0.ᝂ;
					num = 11;
					continue;
				}
				case 24:
					if (num4 <= 0)
					{
						return true;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_026A;
					default:
						if (false)
						{
						}
						num = 7;
						continue;
					}
					break;
				}
				if (!A_0.ᜀ.ᜁ(out num4))
				{
					num = 12;
					continue;
				}
				num4 -= 2;
				num5 = 0;
				num = 6;
				continue;
				IL_00B5:
				num = 21;
				continue;
				IL_018F:
				num = 24;
				continue;
				IL_026A:
				array = new byte[14];
				num3 = 0;
				num = 2;
			}
			return false;
			IL_0226:
			return true;
		}
		}
	}

	// Token: 0x06005BBC RID: 23484 RVA: 0x00495538 File Offset: 0x00494538
	private static void ᜁ(spr\u1A55 A_0, byte[] A_1, int A_2, int A_3)
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				num = A_2 + A_3;
				int num2 = 34;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_03C0;
					case 1:
						if ((A_1[12] | A_1[13]) != 0)
						{
							num2 = 5;
							continue;
						}
						goto IL_04A2;
					case 2:
						num2 = 29;
						continue;
					case 3:
						goto IL_02F9;
					case 4:
						num2 = 27;
						continue;
					case 5:
						A_0.ᜀ(1, J_MESSAGE_CODE.JTRC_JFIF_THUMBNAIL, new object[]
						{
							A_1[12],
							A_1[13]
						});
						num2 = 28;
						continue;
					case 6:
						num2 = 9;
						continue;
					case 7:
						num2 = 22;
						continue;
					case 8:
						num2 = 10;
						continue;
					case 9:
						if (A_1[1] == 70)
						{
							num2 = 4;
							continue;
						}
						goto IL_0520;
					case 10:
						if (A_1[3] == 70)
						{
							num2 = 7;
							continue;
						}
						goto IL_0520;
					case 11:
						num2 = 19;
						continue;
					case 12:
						if (true)
						{
						}
						A_0.ᜁ(J_MESSAGE_CODE.JWRN_JFIF_MAJOR, new object[] { A_0.ᜩ, A_0.ᜪ });
						num2 = 0;
						continue;
					case 13:
						goto IL_0550;
					case 14:
						num2 = 24;
						continue;
					case 15:
						if (A_1[3] == 88)
						{
							num2 = 11;
							continue;
						}
						goto IL_02D0;
					case 16:
						num2 = 35;
						continue;
					case 17:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0550;
						default:
							if (false)
							{
							}
							if (A_0.ᜩ != 1)
							{
								num2 = 12;
								continue;
							}
							goto IL_03C0;
						}
						break;
					case 18:
					{
						byte b = A_1[5];
						num2 = 31;
						continue;
					}
					case 19:
						if (A_1[4] == 0)
						{
							num2 = 18;
							continue;
						}
						goto IL_02D0;
					case 20:
						num2 = 23;
						continue;
					case 21:
						if (num != (int)(A_1[12] * A_1[13] * 3))
						{
							num2 = 26;
							continue;
						}
						return;
					case 22:
						if (A_1[4] == 0)
						{
							num2 = 25;
							continue;
						}
						goto IL_0520;
					case 23:
						if (A_1[0] == 74)
						{
							num2 = 6;
							continue;
						}
						goto IL_0520;
					case 24:
						if (A_1[1] == 70)
						{
							num2 = 2;
							continue;
						}
						goto IL_02D0;
					case 25:
						A_0.ᜨ = true;
						A_0.ᜩ = A_1[5];
						A_0.ᜪ = A_1[6];
						A_0.ᜫ = (DensityUnit)A_1[7];
						A_0.ᜬ = (short)(((int)A_1[8] << 8) + (int)A_1[9]);
						A_0.ᜭ = (short)(((int)A_1[10] << 8) + (int)A_1[11]);
						num2 = 17;
						continue;
					case 26:
						goto IL_04D0;
					case 27:
						if (A_1[2] == 73)
						{
							num2 = 8;
							continue;
						}
						goto IL_0520;
					case 28:
						goto IL_04A2;
					case 29:
						if (A_1[2] == 88)
						{
							num2 = 30;
							continue;
						}
						goto IL_02D0;
					case 30:
						num2 = 15;
						continue;
					case 31:
					{
						byte b;
						switch (b)
						{
						case 16:
							goto IL_043F;
						case 17:
							goto IL_014E;
						case 18:
							goto IL_01CF;
						case 19:
							goto IL_02B2;
						default:
							num2 = 32;
							continue;
						}
						break;
					}
					case 32:
						num2 = 13;
						continue;
					case 33:
						if (A_2 >= 6)
						{
							num2 = 16;
							continue;
						}
						goto IL_02D0;
					case 34:
						if (A_2 >= 14)
						{
							num2 = 20;
							continue;
						}
						goto IL_0520;
					case 35:
						if (A_1[0] == 74)
						{
							num2 = 14;
							continue;
						}
						goto IL_02D0;
					}
					break;
					IL_02D0:
					A_0.ᜀ(1, J_MESSAGE_CODE.JTRC_APP0, new object[] { num });
					num2 = 3;
					continue;
					IL_03C0:
					A_0.ᜀ(1, J_MESSAGE_CODE.JTRC_JFIF, new object[] { A_0.ᜩ, A_0.ᜪ, A_0.ᜬ, A_0.ᜭ, A_0.ᜫ });
					num2 = 1;
					continue;
					IL_04A2:
					num -= 14;
					num2 = 21;
					continue;
					IL_0520:
					num2 = 33;
				}
			}
			IL_014E:
			A_0.ᜀ(1, J_MESSAGE_CODE.JTRC_THUMB_PALETTE, new object[] { num });
			return;
			IL_01CF:
			A_0.ᜀ(1, J_MESSAGE_CODE.JTRC_JFIF_EXTENSION, new object[]
			{
				A_1[5],
				num
			});
			return;
			IL_02B2:
			A_0.ᜀ(1, J_MESSAGE_CODE.JTRC_THUMB_RGB, new object[] { num });
			return;
			IL_02F9:
			return;
			IL_043F:
			A_0.ᜀ(1, J_MESSAGE_CODE.JTRC_THUMB_JPEG, new object[] { num });
			return;
			IL_04D0:
			A_0.ᜀ(1, J_MESSAGE_CODE.JTRC_JFIF_BADTHUMBNAILSIZE, new object[] { num });
			return;
			IL_0550:
			goto IL_01CF;
		}
		}
	}

	// Token: 0x06005BBD RID: 23485 RVA: 0x00495A9C File Offset: 0x00494A9C
	private static void ᜀ(spr\u1A55 A_0, byte[] A_1, int A_2, int A_3)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			int num = 11;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 1:
					if (A_1[1] == 100)
					{
						num = 7;
						continue;
					}
					goto IL_01B2;
				case 2:
					num = 8;
					continue;
				case 3:
					if (A_1[3] == 98)
					{
						num = 2;
						continue;
					}
					goto IL_01B2;
				case 4:
					goto IL_0091;
				case 5:
					num = 3;
					continue;
				case 6:
					num = 9;
					continue;
				case 7:
					num = 10;
					continue;
				case 8:
					if (A_1[4] == 101)
					{
						num = 4;
						continue;
					}
					goto IL_01B2;
				case 9:
					if (A_1[0] == 65)
					{
						num = 0;
						continue;
					}
					goto IL_01B2;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (A_1[2] == 111)
						{
							num = 5;
							continue;
						}
						goto IL_01B2;
					}
					break;
				}
				if (A_2 < 12)
				{
					goto IL_01B2;
				}
				num = 6;
			}
			IL_0091:
			int num2 = ((int)A_1[5] << 8) + (int)A_1[6];
			int num3 = ((int)A_1[7] << 8) + (int)A_1[8];
			int num4 = ((int)A_1[9] << 8) + (int)A_1[10];
			int num5 = (int)A_1[11];
			A_0.ᜀ(1, J_MESSAGE_CODE.JTRC_ADOBE, new object[] { num2, num3, num4, num5 });
			A_0.ᜮ = true;
			A_0.ᜯ = (byte)num5;
			return;
			IL_01B2:
			A_0.ᜀ(1, J_MESSAGE_CODE.JTRC_APP14, new object[] { A_2 + A_3 });
			return;
		}
		}
	}

	// Token: 0x06005BBE RID: 23486 RVA: 0x00495C7C File Offset: 0x00494C7C
	private bool ᜅ()
	{
		for (;;)
		{
			this.ᜃ.ᜀ(1, J_MESSAGE_CODE.JTRC_SOI);
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					IL_0044:
					this.ᜃ.ᜀ(J_MESSAGE_CODE.JERR_SOI_DUPLICATE);
					num = 1;
					continue;
				case 1:
					goto IL_0067;
				case 2:
					if (this.ᜃ.ᝈ.ᜈ)
					{
						num = 0;
						continue;
					}
					goto IL_0067;
				}
				break;
				IL_0067:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0044;
				default:
					goto IL_007D;
				}
			}
		}
		IL_007D:
		if (true)
		{
		}
		if (false)
		{
		}
		this.ᜃ.ᜧ = 0;
		this.ᜃ.ᜄ = J_COLOR_SPACE.JCS_UNKNOWN;
		this.ᜃ.ᜰ = false;
		this.ᜃ.ᜨ = false;
		this.ᜃ.ᜩ = 1;
		this.ᜃ.ᜪ = 1;
		this.ᜃ.ᜫ = DensityUnit.Unknown;
		this.ᜃ.ᜬ = 1;
		this.ᜃ.ᜭ = 1;
		this.ᜃ.ᜮ = false;
		this.ᜃ.ᜯ = 0;
		this.ᜃ.ᝈ.ᜈ = true;
		return true;
	}

	// Token: 0x06005BBF RID: 23487 RVA: 0x00495DAC File Offset: 0x00494DAC
	private bool ᜀ(bool A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜃ.ᜦ = A_0;
				int num = 20;
				for (;;)
				{
					int num3;
					switch (num)
					{
					case 0:
					{
						int num2;
						if (!this.ᜃ.ᜀ.ᜀ(out num2))
						{
							num = 2;
							continue;
						}
						this.ᜃ.\u1719()[num3].ᜄ(num2);
						num = 14;
						continue;
					}
					case 1:
						if (num3 >= this.ᜃ.ᜃ)
						{
							num = 7;
							continue;
						}
						this.ᜃ.\u1719()[num3].ᜈ(num3);
						num = 0;
						continue;
					case 2:
						return false;
					case 3:
					{
						if (!this.ᜃ.ᜀ.ᜀ(out this.ᜃ.ᜃ))
						{
							num = 4;
							continue;
						}
						int num4;
						num4 -= 8;
						this.ᜃ.ᜀ(1, J_MESSAGE_CODE.JTRC_SOF, new object[]
						{
							this.ᜃ.ᝂ,
							this.ᜃ.ᜁ,
							this.ᜃ.ᜂ,
							this.ᜃ.ᜃ
						});
						num = 28;
						continue;
					}
					case 4:
						return false;
					case 5:
						this.ᜃ.ᜀ(spr\u2387.ᜀ(this.ᜃ.ᜃ));
						num = 6;
						continue;
					case 6:
						goto IL_00EA;
					case 7:
						goto IL_02A1;
					case 8:
						if (this.ᜃ.ᜁ > 0)
						{
							num = 27;
							continue;
						}
						goto IL_01EC;
					case 9:
						if (true)
						{
						}
						goto IL_00FD;
					case 10:
						if (this.ᜃ.ᜃ <= 0)
						{
							num = 19;
							continue;
						}
						goto IL_00FD;
					case 11:
						if (this.ᜃ.\u1719() == null)
						{
							num = 5;
							continue;
						}
						goto IL_00EA;
					case 12:
					{
						int num4;
						if (num4 == this.ᜃ.ᜃ * 3)
						{
							goto IL_03F4;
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
							num = 32;
							continue;
						}
						break;
					}
					case 13:
						goto IL_0278;
					case 14:
					{
						int num5;
						if (!this.ᜃ.ᜀ.ᜀ(out num5))
						{
							num = 21;
							continue;
						}
						this.ᜃ.\u1719()[num3].ᜅ((num5 >> 4) & 15);
						this.ᜃ.\u1719()[num3].ᜃ(num5 & 15);
						num = 25;
						continue;
					}
					case 15:
						return false;
					case 16:
						return false;
					case 17:
						num = 8;
						continue;
					case 18:
					{
						if (!this.ᜃ.ᜀ.ᜀ(out this.ᜃ.ᜤ))
						{
							num = 15;
							continue;
						}
						int num6 = 0;
						num = 29;
						continue;
					}
					case 19:
						goto IL_01EC;
					case 20:
					{
						int num4;
						if (!this.ᜃ.ᜀ.ᜁ(out num4))
						{
							num = 22;
							continue;
						}
						num = 18;
						continue;
					}
					case 21:
						return false;
					case 22:
						return false;
					case 23:
						goto IL_01B9;
					case 24:
						this.ᜃ.ᜀ(J_MESSAGE_CODE.JERR_SOF_DUPLICATE);
						num = 26;
						continue;
					case 25:
					{
						int num7;
						if (!this.ᜃ.ᜀ.ᜀ(out num7))
						{
							num = 16;
							continue;
						}
						this.ᜃ.\u1719()[num3].ᜂ(num7);
						this.ᜃ.ᜀ(1, J_MESSAGE_CODE.JTRC_SOF_COMPONENT, new object[]
						{
							this.ᜃ.\u1719()[num3].ᜁ(),
							this.ᜃ.\u1719()[num3].ᜇ(),
							this.ᜃ.\u1719()[num3].ᜅ(),
							this.ᜃ.\u1719()[num3].ᜃ()
						});
						num3++;
						num = 35;
						continue;
					}
					case 26:
						goto IL_039B;
					case 27:
						num = 10;
						continue;
					case 28:
						if (this.ᜃ.ᝈ.ᜉ)
						{
							num = 24;
							continue;
						}
						goto IL_039B;
					case 29:
					{
						int num6;
						if (!this.ᜃ.ᜀ.ᜁ(out num6))
						{
							num = 23;
							continue;
						}
						this.ᜃ.ᜂ = num6;
						num = 33;
						continue;
					}
					case 30:
						goto IL_03F4;
					case 31:
						if (this.ᜃ.ᜂ > 0)
						{
							num = 17;
							continue;
						}
						goto IL_01EC;
					case 32:
						this.ᜃ.ᜀ(J_MESSAGE_CODE.JERR_BAD_LENGTH);
						num = 30;
						continue;
					case 33:
					{
						int num6;
						if (!this.ᜃ.ᜀ.ᜁ(out num6))
						{
							num = 34;
							continue;
						}
						this.ᜃ.ᜁ = num6;
						num = 3;
						continue;
					}
					case 34:
						return false;
					case 35:
						goto IL_0278;
					}
					break;
					IL_00EA:
					num3 = 0;
					num = 13;
					continue;
					IL_00FD:
					num = 12;
					continue;
					IL_01EC:
					this.ᜃ.ᜀ(J_MESSAGE_CODE.JERR_EMPTY_IMAGE);
					num = 9;
					continue;
					IL_0278:
					num = 1;
					continue;
					IL_039B:
					num = 31;
					continue;
					IL_03F4:
					num = 11;
				}
			}
			return false;
			IL_01B9:
			return false;
			IL_02A1:
			this.ᜃ.ᝈ.ᜉ = true;
			return true;
		}
	}

	// Token: 0x06005BC0 RID: 23488 RVA: 0x004963D0 File Offset: 0x004953D0
	private bool ᜄ()
	{
		switch (0)
		{
		default:
		{
			int num = 14;
			int num2;
			for (;;)
			{
				int num3;
				int num4;
				int num5;
				int num7;
				int num8;
				switch (num)
				{
				case 0:
				{
					bool flag;
					if (!flag)
					{
						num = 6;
						continue;
					}
					goto IL_0322;
				}
				case 1:
					goto IL_0478;
				case 2:
					return false;
				case 3:
					num = 9;
					continue;
				case 4:
					if (true)
					{
					}
					goto IL_01C6;
				case 5:
					if (!this.ᜃ.ᜀ.ᜀ(out num2))
					{
						num = 24;
						continue;
					}
					this.ᜃ.\u173E = num2;
					num = 10;
					continue;
				case 6:
					this.ᜃ.ᜀ(J_MESSAGE_CODE.JERR_BAD_COMPONENT_ID, new object[] { num3 });
					num = 21;
					continue;
				case 7:
					return false;
				case 8:
					if (num4 >= num5)
					{
						num = 11;
						continue;
					}
					num = 27;
					continue;
				case 9:
					goto IL_02B5;
				case 10:
					if (!this.ᜃ.ᜀ.ᜀ(out num2))
					{
						num = 23;
						continue;
					}
					this.ᜃ.\u173F = num2;
					num = 18;
					continue;
				case 11:
					num = 5;
					continue;
				case 12:
					goto IL_02CF;
				case 13:
				{
					int num6;
					if (!this.ᜃ.ᜀ.ᜁ(out num6))
					{
						num = 2;
						continue;
					}
					num = 35;
					continue;
				}
				case 15:
					goto IL_0524;
				case 16:
				{
					if (!this.ᜃ.ᜀ.ᜀ(out num7))
					{
						num = 34;
						continue;
					}
					bool flag = false;
					num8 = -1;
					int num9 = 0;
					num = 30;
					continue;
				}
				case 17:
					if (num5 > 4)
					{
						num = 37;
						continue;
					}
					goto IL_02CF;
				case 18:
					if (!this.ᜃ.ᜀ.ᜀ(out num2))
					{
						num = 25;
						continue;
					}
					goto IL_055B;
				case 19:
					goto IL_0478;
				case 20:
					this.ᜃ.ᜀ(J_MESSAGE_CODE.JERR_SOS_NO_SOF);
					num = 31;
					continue;
				case 21:
					goto IL_0322;
				case 22:
				{
					int num9;
					if (num9 >= this.ᜃ.ᜃ)
					{
						num = 4;
						continue;
					}
					num = 33;
					continue;
				}
				case 23:
					return false;
				case 24:
					return false;
				case 25:
					return false;
				case 26:
				{
					int num6;
					if (num6 == num5 * 2 + 6)
					{
						num = 3;
						continue;
					}
					goto IL_0458;
				}
				case 27:
					if (!this.ᜃ.ᜀ.ᜀ(out num3))
					{
						num = 7;
						continue;
					}
					num = 16;
					continue;
				case 28:
					goto IL_01C6;
				case 29:
				{
					int num9;
					num8 = num9;
					bool flag = true;
					num = 28;
					continue;
				}
				case 30:
					goto IL_0524;
				case 31:
					goto IL_04B5;
				case 32:
					return false;
				case 33:
				{
					int num9;
					if (num3 == this.ᜃ.\u1719()[num9].ᜁ())
					{
						num = 29;
						continue;
					}
					num9++;
					num = 15;
					continue;
				}
				case 34:
					return false;
				case 35:
					if (!this.ᜃ.ᜀ.ᜀ(out num5))
					{
						num = 32;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02B5;
					default:
						if (false)
						{
						}
						this.ᜃ.ᜀ(1, J_MESSAGE_CODE.JTRC_SOS, new object[] { num5 });
						num = 26;
						continue;
					}
					break;
				case 36:
					num = 17;
					continue;
				case 37:
					goto IL_0458;
				}
				if (!this.ᜃ.ᝈ.ᜉ)
				{
					num = 20;
					continue;
				}
				goto IL_04B5;
				IL_01C6:
				num = 0;
				continue;
				IL_02B5:
				if (num5 >= 1)
				{
					num = 36;
					continue;
				}
				goto IL_0458;
				IL_02CF:
				this.ᜃ.\u1738 = num5;
				num4 = 0;
				num = 1;
				continue;
				IL_0322:
				this.ᜃ.\u1739[num4] = num8;
				this.ᜃ.\u1719()[num8].ᜁ((num7 >> 4) & 15);
				this.ᜃ.\u1719()[num8].ᜇ(num7 & 15);
				this.ᜃ.ᜀ(1, J_MESSAGE_CODE.JTRC_SOS_COMPONENT, new object[]
				{
					num3,
					this.ᜃ.\u1719()[num8].ᜆ(),
					this.ᜃ.\u1719()[num8].ᜈ()
				});
				num4++;
				num = 19;
				continue;
				IL_0458:
				this.ᜃ.ᜀ(J_MESSAGE_CODE.JERR_BAD_LENGTH);
				num = 12;
				continue;
				IL_0478:
				num = 8;
				continue;
				IL_04B5:
				num = 13;
				continue;
				IL_0524:
				num = 22;
			}
			return false;
			IL_055B:
			this.ᜃ.ᝀ = (num2 >> 4) & 15;
			this.ᜃ.ᝁ = num2 & 15;
			this.ᜃ.ᜀ(1, J_MESSAGE_CODE.JTRC_SOS_PARAMS, new object[]
			{
				this.ᜃ.\u173E,
				this.ᜃ.\u173F,
				this.ᜃ.ᝀ,
				this.ᜃ.ᝁ
			});
			this.ᜃ.ᝈ.ᜊ = 0;
			this.ᜃ.\u171C++;
			return true;
		}
		}
	}

	// Token: 0x06005BC1 RID: 23489 RVA: 0x004969E8 File Offset: 0x004959E8
	private bool ᜃ()
	{
		switch (0)
		{
		default:
		{
			int num = 34;
			for (;;)
			{
				int num2;
				int num3;
				int num6;
				byte[] array;
				byte[] array2;
				spr\u1DAF spr_u1DAF;
				switch (num)
				{
				case 0:
					if (this.ᜃ.ᜢ[num2] != null)
					{
						goto IL_047A;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0500;
					default:
						if (false)
						{
						}
						num = 35;
						continue;
					}
					break;
				case 1:
					goto IL_0567;
				case 2:
					goto IL_0448;
				case 3:
					goto IL_01E2;
				case 4:
					goto IL_01BD;
				case 5:
					goto IL_0289;
				case 6:
					this.ᜃ.ᜀ(J_MESSAGE_CODE.JERR_BAD_LENGTH);
					num = 5;
					continue;
				case 7:
				{
					int num4;
					if (num3 >= num4)
					{
						num = 37;
						continue;
					}
					int num5 = 0;
					num = 21;
					continue;
				}
				case 8:
					goto IL_019D;
				case 9:
					num6 -= 17;
					this.ᜃ.ᜀ(2, J_MESSAGE_CODE.JTRC_HUFFBITS, new object[]
					{
						array[1],
						array[2],
						array[3],
						array[4],
						array[5],
						array[6],
						array[7],
						array[8]
					});
					this.ᜃ.ᜀ(2, J_MESSAGE_CODE.JTRC_HUFFBITS, new object[]
					{
						array[9],
						array[10],
						array[11],
						array[12],
						array[13],
						array[14],
						array[15],
						array[16]
					});
					num = 10;
					continue;
				case 10:
				{
					int num4;
					if (num4 <= 256)
					{
						num = 39;
						continue;
					}
					goto IL_04D1;
				}
				case 11:
					goto IL_04D1;
				case 12:
					goto IL_058B;
				case 13:
					if (true)
					{
					}
					if ((num2 & 16) != 0)
					{
						num = 30;
						continue;
					}
					num = 0;
					continue;
				case 14:
					return false;
				case 15:
					goto IL_022F;
				case 16:
					if (num2 >= 4)
					{
						num = 2;
						continue;
					}
					goto IL_022F;
				case 17:
					return false;
				case 18:
				{
					if (!this.ᜃ.ᜀ.ᜀ(out num2))
					{
						num = 25;
						continue;
					}
					this.ᜃ.ᜀ(1, J_MESSAGE_CODE.JTRC_DHT, new object[] { num2 });
					array[0] = 0;
					int num4 = 0;
					int num7 = 1;
					num = 38;
					continue;
				}
				case 19:
				{
					int num8;
					if (!this.ᜃ.ᜀ.ᜀ(out num8))
					{
						num = 17;
						continue;
					}
					int num7;
					array[num7] = (byte)num8;
					int num4;
					num4 += (int)array[num7];
					num7++;
					num = 12;
					continue;
				}
				case 20:
				{
					int num7;
					if (num7 > 16)
					{
						num = 9;
						continue;
					}
					int num8 = 0;
					num = 19;
					continue;
				}
				case 21:
				{
					int num5;
					if (!this.ᜃ.ᜀ.ᜀ(out num5))
					{
						num = 42;
						continue;
					}
					array2[num3] = (byte)num5;
					num3++;
					num = 3;
					continue;
				}
				case 22:
					goto IL_0567;
				case 23:
				{
					int num4;
					if (num4 > num6)
					{
						num = 11;
						continue;
					}
					goto IL_028E;
				}
				case 24:
					goto IL_01BD;
				case 25:
					return false;
				case 26:
					if (this.ᜃ.ᜣ[num2] == null)
					{
						num = 29;
						continue;
					}
					goto IL_019D;
				case 27:
					if (num2 >= 0)
					{
						num = 40;
						continue;
					}
					goto IL_0448;
				case 28:
					num = 33;
					continue;
				case 29:
					this.ᜃ.ᜣ[num2] = new spr\u1DAF();
					goto IL_0500;
				case 30:
					num2 -= 16;
					num = 26;
					continue;
				case 31:
					goto IL_047A;
				case 32:
					goto IL_028E;
				case 33:
					if (num6 != 0)
					{
						num = 6;
						continue;
					}
					return true;
				case 35:
					this.ᜃ.ᜢ[num2] = new spr\u1DAF();
					num = 31;
					continue;
				case 36:
					goto IL_01E2;
				case 37:
				{
					int num4;
					num6 -= num4;
					spr_u1DAF = null;
					num = 13;
					continue;
				}
				case 38:
					goto IL_058B;
				case 39:
					num = 23;
					continue;
				case 40:
					num = 16;
					continue;
				case 41:
					if (num6 <= 16)
					{
						num = 28;
						continue;
					}
					num = 18;
					continue;
				case 42:
					return false;
				}
				if (!this.ᜃ.ᜀ.ᜁ(out num6))
				{
					num = 14;
					continue;
				}
				num6 -= 2;
				array = new byte[17];
				array2 = new byte[256];
				num = 4;
				continue;
				IL_019D:
				spr_u1DAF = this.ᜃ.ᜣ[num2];
				num = 1;
				continue;
				IL_01BD:
				num = 41;
				continue;
				IL_01E2:
				num = 7;
				continue;
				IL_022F:
				Buffer.BlockCopy(array, 0, spr_u1DAF.ᜁ(), 0, spr_u1DAF.ᜁ().Length);
				Buffer.BlockCopy(array2, 0, spr_u1DAF.ᜂ(), 0, spr_u1DAF.ᜂ().Length);
				num = 24;
				continue;
				IL_028E:
				num3 = 0;
				num = 36;
				continue;
				IL_0448:
				this.ᜃ.ᜀ(J_MESSAGE_CODE.JERR_DHT_INDEX, new object[] { num2 });
				num = 15;
				continue;
				IL_047A:
				spr_u1DAF = this.ᜃ.ᜢ[num2];
				num = 22;
				continue;
				IL_04D1:
				this.ᜃ.ᜀ(J_MESSAGE_CODE.JERR_BAD_HUFF_TABLE);
				num = 32;
				continue;
				IL_0500:
				num = 8;
				continue;
				IL_0567:
				num = 27;
				continue;
				IL_058B:
				num = 20;
			}
			return false;
			IL_0289:
			return true;
		}
		}
	}

	// Token: 0x06005BC2 RID: 23490 RVA: 0x00497068 File Offset: 0x00496068
	private bool ᜂ()
	{
		switch (0)
		{
		default:
		{
			int num = 14;
			for (;;)
			{
				int num3;
				int num4;
				spr\u2581 spr_u;
				int num7;
				int num9;
				switch (num)
				{
				case 0:
					goto IL_017E;
				case 1:
					if (this.ᜃ.ᜀ.ᜂ >= 2)
					{
						num = 24;
						continue;
					}
					goto IL_0143;
				case 2:
					return false;
				case 3:
				{
					int num2 = 0;
					num = 15;
					continue;
				}
				case 4:
					return false;
				case 5:
					goto IL_031A;
				case 6:
					if (true)
					{
					}
					goto IL_0143;
				case 7:
					goto IL_0429;
				case 8:
					num = 1;
					continue;
				case 9:
					if (this.ᜃ.ᜡ[num3] == null)
					{
						num = 17;
						continue;
					}
					goto IL_02F8;
				case 10:
					num4 -= 64;
					num = 19;
					continue;
				case 11:
				{
					int num5;
					if (num5 >= 64)
					{
						num = 6;
						continue;
					}
					this.ᜃ.ᜀ(2, J_MESSAGE_CODE.JTRC_QUANTVALS, new object[]
					{
						spr_u.ᜁ[num5],
						spr_u.ᜁ[num5 + 1],
						spr_u.ᜁ[num5 + 2],
						spr_u.ᜁ[num5 + 3],
						spr_u.ᜁ[num5 + 4],
						spr_u.ᜁ[num5 + 5],
						spr_u.ᜁ[num5 + 6],
						spr_u.ᜁ[num5 + 7]
					});
					num5 += 8;
					num = 5;
					continue;
				}
				case 12:
				{
					if (!this.ᜃ.ᜀ.ᜀ(out num3))
					{
						num = 22;
						continue;
					}
					int num6 = num3 >> 4;
					num3 &= 15;
					this.ᜃ.ᜀ(1, J_MESSAGE_CODE.JTRC_DQT, new object[] { num3, num6 });
					num = 25;
					continue;
				}
				case 13:
					num = 23;
					continue;
				case 15:
				{
					int num2;
					if (!this.ᜃ.ᜀ.ᜁ(out num2))
					{
						num = 32;
						continue;
					}
					num7 = num2;
					num = 7;
					continue;
				}
				case 16:
				{
					int num8;
					if (!this.ᜃ.ᜀ.ᜀ(out num8))
					{
						num = 2;
						continue;
					}
					num7 = num8;
					num = 28;
					continue;
				}
				case 17:
					goto IL_0203;
				case 18:
					goto IL_031A;
				case 19:
					goto IL_017E;
				case 20:
					if (num9 >= 64)
					{
						num = 8;
						continue;
					}
					num = 33;
					continue;
				case 21:
					goto IL_050F;
				case 22:
					return false;
				case 23:
					if (num4 == 0)
					{
						return true;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0203;
					default:
						if (false)
						{
						}
						num = 30;
						continue;
					}
					break;
				case 24:
				{
					int num5 = 0;
					num = 18;
					continue;
				}
				case 25:
					if (num3 >= 4)
					{
						num = 27;
						continue;
					}
					goto IL_01D9;
				case 26:
					goto IL_01D9;
				case 27:
					this.ᜃ.ᜀ(J_MESSAGE_CODE.JERR_DQT_INDEX, new object[] { num3 });
					num = 26;
					continue;
				case 28:
					goto IL_0429;
				case 29:
					goto IL_050F;
				case 30:
					this.ᜃ.ᜀ(J_MESSAGE_CODE.JERR_BAD_LENGTH);
					num = 31;
					continue;
				case 31:
					goto IL_0237;
				case 32:
					return false;
				case 33:
				{
					int num6;
					if (num6 != 0)
					{
						num = 3;
						continue;
					}
					int num8 = 0;
					num = 16;
					continue;
				}
				case 34:
					goto IL_02F8;
				case 35:
					if (num4 <= 0)
					{
						num = 13;
						continue;
					}
					num = 12;
					continue;
				case 36:
				{
					int num6;
					if (num6 != 0)
					{
						num = 10;
						continue;
					}
					goto IL_017E;
				}
				}
				if (!this.ᜃ.ᜀ.ᜁ(out num4))
				{
					num = 4;
					continue;
				}
				num4 -= 2;
				num = 0;
				continue;
				IL_0143:
				num4 -= 65;
				num = 36;
				continue;
				IL_017E:
				num = 35;
				continue;
				IL_01D9:
				num = 9;
				continue;
				IL_0203:
				this.ᜃ.ᜡ[num3] = new spr\u2581();
				num = 34;
				continue;
				IL_02F8:
				spr_u = this.ᜃ.ᜡ[num3];
				num9 = 0;
				num = 29;
				continue;
				IL_031A:
				num = 11;
				continue;
				IL_0429:
				spr_u.ᜁ[spr\u1BA7.ᜀ[num9]] = (short)num7;
				num9++;
				num = 21;
				continue;
				IL_050F:
				num = 20;
			}
			return false;
			IL_0237:
			return true;
		}
		}
	}

	// Token: 0x06005BC3 RID: 23491 RVA: 0x004975AC File Offset: 0x004965AC
	private bool ᜁ()
	{
		switch (0)
		{
		default:
		{
			int num = 0;
			int num3;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 1:
					return false;
				case 2:
					this.ᜃ.ᜀ(J_MESSAGE_CODE.JERR_BAD_LENGTH);
					num = 6;
					continue;
				case 3:
					if (num2 != 4)
					{
						num = 2;
						continue;
					}
					goto IL_005B;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0017;
					}
					goto Block_3;
				case 5:
					if (!this.ᜃ.ᜀ.ᜁ(out num3))
					{
						num = 4;
						continue;
					}
					goto IL_00F3;
				case 6:
					goto IL_005B;
				}
				IL_003C:
				if (!this.ᜃ.ᜀ.ᜁ(out num2))
				{
					num = 1;
					continue;
				}
				if (true)
				{
				}
				num = 3;
				continue;
				IL_0017:
				goto IL_003C;
				IL_005B:
				num3 = 0;
				num = 5;
			}
			return false;
			Block_3:
			if (false)
			{
			}
			return false;
			IL_00F3:
			int num4 = num3;
			this.ᜃ.ᜀ(1, J_MESSAGE_CODE.JTRC_DRI, new object[] { num4 });
			this.ᜃ.ᜧ = num4;
			return true;
		}
		}
	}

	// Token: 0x06005BC4 RID: 23492 RVA: 0x004976DC File Offset: 0x004966DC
	private bool ᜀ()
	{
		int num = 2;
		int num3;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				goto IL_00D6;
			case 1:
				num = 7;
				continue;
			case 2:
				if (true)
				{
				}
				break;
			case 3:
				if (num2 == 255)
				{
					num = 1;
					continue;
				}
				goto IL_00A4;
			case 4:
				return false;
			case 5:
				goto IL_00A4;
			case 6:
				if (!this.ᜃ.ᜀ.ᜀ(out num3))
				{
					num = 8;
					continue;
				}
				num = 3;
				continue;
			case 7:
				if (num3 != 216)
				{
					num = 5;
					continue;
				}
				goto IL_012A;
			case 8:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				goto Block_3;
			}
			if (!this.ᜃ.ᜀ.ᜀ(out num2))
			{
				num = 4;
				continue;
			}
			num = 6;
			continue;
			IL_00A4:
			this.ᜃ.ᜀ(J_MESSAGE_CODE.JERR_NO_SOI, new object[] { num2, num3 });
			num = 0;
		}
		return false;
		Block_3:
		if (false)
		{
		}
		return false;
		IL_00D6:
		IL_012A:
		this.ᜃ.ᝂ = num3;
		return true;
	}

	// Token: 0x04003FB0 RID: 16304
	private const int ᜀ = 14;

	// Token: 0x04003FB1 RID: 16305
	private const int ᜁ = 12;

	// Token: 0x04003FB2 RID: 16306
	private const int ᜂ = 14;

	// Token: 0x04003FB3 RID: 16307
	private spr\u1A55 ᜃ;

	// Token: 0x04003FB4 RID: 16308
	private spr\u1A55.ᜀ ᜄ;

	// Token: 0x04003FB5 RID: 16309
	private spr\u1A55.ᜀ[] ᜅ = new spr\u1A55.ᜀ[16];

	// Token: 0x04003FB6 RID: 16310
	private int ᜆ;

	// Token: 0x04003FB7 RID: 16311
	private int[] ᜇ = new int[16];

	// Token: 0x04003FB8 RID: 16312
	private bool ᜈ;

	// Token: 0x04003FB9 RID: 16313
	private bool ᜉ;

	// Token: 0x04003FBA RID: 16314
	private int ᜊ;

	// Token: 0x04003FBB RID: 16315
	private int ᜋ;

	// Token: 0x04003FBC RID: 16316
	private spr\u2187 ᜌ;

	// Token: 0x04003FBD RID: 16317
	private int ᜍ;
}
