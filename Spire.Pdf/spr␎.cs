using System;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;

// Token: 0x02000932 RID: 2354
internal class spr\u240E
{
	// Token: 0x06004833 RID: 18483 RVA: 0x0039D96C File Offset: 0x0039C96C
	public spr\u240E(spr\u1A55 A_0, bool A_1)
	{
		this.ᜆ = A_0;
		if (A_1)
		{
			for (int i = 0; i < A_0.ᜃ; i++)
			{
				this.ᜍ[i] = spr\u1DA9.ᜂ(spr\u1BA7.ᜀ(A_0.\u1719()[i].ᜀ(), A_0.\u1719()[i].ᜇ()), spr\u1BA7.ᜀ(A_0.\u1719()[i].ᜈ, A_0.\u1719()[i].ᜅ()));
				this.ᜍ[i].ᜀ(A_0);
			}
			this.ᜇ = false;
			this.ᜈ = spr\u240E.DecompressorType.Ordinary;
			this.ᜎ = this.ᜍ;
			return;
		}
		spr\u1939[] array = new spr\u1939[10];
		for (int j = 0; j < 10; j++)
		{
			array[j] = new spr\u1939();
			for (int k = 0; k < array[j].ᜀ.Length; k++)
			{
				array[j].ᜀ[k] = -12851;
			}
			this.ᜌ[j] = array[j];
		}
		this.ᜇ = true;
		this.ᜈ = spr\u240E.DecompressorType.OnePass;
		this.ᜎ = null;
	}

	// Token: 0x06004834 RID: 18484 RVA: 0x0039DAAC File Offset: 0x0039CAAC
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
		this.ᜆ.\u171D = 0;
		this.ᜀ();
	}

	// Token: 0x06004835 RID: 18485 RVA: 0x0039DAFC File Offset: 0x0039CAFC
	public ReadResult ᜃ()
	{
		switch (0)
		{
		default:
		{
			int num = 19;
			int num2;
			int num4;
			for (;;)
			{
				int num6;
				spr\u1939[][][] array;
				int num7;
				int num9;
				switch (num)
				{
				case 0:
					num = 6;
					continue;
				case 1:
					this.ᜉ = 0;
					num2++;
					num = 23;
					continue;
				case 2:
					goto IL_0332;
				case 3:
					goto IL_01B6;
				case 4:
				{
					int num3;
					num3++;
					num = 29;
					continue;
				}
				case 5:
					goto IL_0355;
				case 6:
					if (!this.ᜆ.ᝉ.ᜀ(this.ᜌ))
					{
						num = 3;
						continue;
					}
					num4++;
					num = 15;
					continue;
				case 7:
					goto IL_0326;
				case 8:
					goto IL_0209;
				case 9:
					goto IL_03B6;
				case 10:
					if (this.ᜆ.\u171D < this.ᜆ.\u1735)
					{
						num = 8;
						continue;
					}
					goto IL_0426;
				case 11:
					this.ᜆ.\u171D++;
					if (true)
					{
					}
					num = 10;
					continue;
				case 12:
					goto IL_00C8;
				case 13:
					goto IL_028C;
				case 14:
				{
					int num5;
					spr\u2387 spr_u;
					if (num5 >= spr_u.ᜍ)
					{
						num = 4;
						continue;
					}
					int num3;
					int num8;
					this.ᜌ[num6] = array[num7][num3 + num2][num8 + num5];
					num6++;
					num5++;
					num = 9;
					continue;
				}
				case 15:
					goto IL_0326;
				case 16:
				{
					if (num7 >= this.ᜆ.\u1738)
					{
						num = 0;
						continue;
					}
					spr\u2387 spr_u = this.ᜆ.\u1719()[this.ᜆ.\u1739[num7]];
					int num8 = num4 * spr_u.ᜍ;
					int num3 = 0;
					num = 12;
					continue;
				}
				case 17:
					if (num2 >= this.ᜋ)
					{
						num = 11;
						continue;
					}
					num4 = this.ᜉ;
					num = 7;
					continue;
				case 18:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0332;
					default:
						if (false)
						{
						}
						num2 = this.ᜊ;
						num = 21;
						continue;
					}
					break;
				case 20:
					return ReadResult.JPEG_SUSPENDED;
				case 21:
					goto IL_023B;
				case 22:
					num7++;
					num = 24;
					continue;
				case 23:
					goto IL_023B;
				case 24:
					goto IL_0355;
				case 25:
				{
					int num3;
					spr\u2387 spr_u;
					if (num3 >= spr_u.ᜎ)
					{
						num = 22;
						continue;
					}
					int num5 = 0;
					num = 27;
					continue;
				}
				case 26:
					goto IL_028C;
				case 27:
					goto IL_03B6;
				case 28:
				{
					if (num9 >= this.ᜆ.\u1738)
					{
						num = 18;
						continue;
					}
					spr\u2387 spr_u2 = this.ᜆ.\u1719()[this.ᜆ.\u1739[num9]];
					array[num9] = this.ᜍ[spr_u2.ᜂ()].ᜀ(this.ᜆ.\u171D * spr_u2.ᜅ(), spr_u2.ᜅ());
					num9++;
					num = 13;
					continue;
				}
				case 29:
					goto IL_00C8;
				}
				if (this.ᜇ)
				{
					num = 20;
					continue;
				}
				array = new spr\u1939[4][][];
				num9 = 0;
				num = 26;
				continue;
				IL_00C8:
				num = 25;
				continue;
				IL_023B:
				num = 17;
				continue;
				IL_028C:
				num = 28;
				continue;
				IL_0332:
				if (num4 >= this.ᜆ.\u173A)
				{
					num = 1;
					continue;
				}
				num6 = 0;
				num7 = 0;
				num = 5;
				continue;
				IL_0326:
				num = 2;
				continue;
				IL_0355:
				num = 16;
				continue;
				IL_03B6:
				num = 14;
			}
			return ReadResult.JPEG_SUSPENDED;
			IL_01B6:
			this.ᜊ = num2;
			this.ᜉ = num4;
			return ReadResult.JPEG_SUSPENDED;
			IL_0209:
			this.ᜀ();
			return ReadResult.JPEG_ROW_COMPLETED;
			IL_0426:
			this.ᜆ.ᝇ.ᜇ();
			return ReadResult.JPEG_SCAN_COMPLETED;
		}
		}
	}

	// Token: 0x06004836 RID: 18486 RVA: 0x0039DF40 File Offset: 0x0039CF40
	public void ᜄ()
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.ᜆ.ᜌ)
				{
					num = 6;
					continue;
				}
				goto IL_009F;
			case 1:
				goto IL_00D5;
			case 2:
				if (this.ᜁ())
				{
					num = 7;
					continue;
				}
				goto IL_009F;
			case 3:
				goto IL_007D;
			case 5:
				goto IL_0054;
			case 6:
				num = 2;
				continue;
			case 7:
				this.ᜈ = spr\u240E.DecompressorType.Smooth;
				num = 5;
				continue;
			}
			if (this.ᜎ != null)
			{
				num = 3;
				continue;
			}
			break;
			IL_007D:
			num = 0;
			continue;
			IL_009F:
			this.ᜈ = spr\u240E.DecompressorType.Ordinary;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_007D;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				num = 1;
				break;
			}
		}
		IL_0054:
		IL_00D5:
		this.ᜆ.ᜟ = 0;
	}

	// Token: 0x06004837 RID: 18487 RVA: 0x0039E030 File Offset: 0x0039D030
	public ReadResult ᜃ(sprừ[] A_0)
	{
		for (;;)
		{
			spr\u240E.DecompressorType decompressorType = this.ᜈ;
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch (decompressorType)
					{
					case spr\u240E.DecompressorType.Ordinary:
						goto IL_0051;
					case spr\u240E.DecompressorType.Smooth:
						goto IL_0049;
					case spr\u240E.DecompressorType.OnePass:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0079;
						}
						break;
					}
					num = 1;
					continue;
				case 1:
					num = 2;
					continue;
				case 2:
					goto IL_0061;
				}
				break;
			}
		}
		IL_0049:
		return this.ᜀ(A_0);
		IL_0051:
		return this.ᜁ(A_0);
		IL_0061:
		this.ᜆ.ᜀ(J_MESSAGE_CODE.JERR_NOTIMPL);
		return ReadResult.JPEG_SUSPENDED;
		IL_0079:
		if (true)
		{
		}
		if (false)
		{
		}
		return this.ᜂ(A_0);
	}

	// Token: 0x06004838 RID: 18488 RVA: 0x0039E0DC File Offset: 0x0039D0DC
	public spr\u2544<spr\u1939>[] ᜂ()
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
		return this.ᜎ;
	}

	// Token: 0x06004839 RID: 18489 RVA: 0x0039E120 File Offset: 0x0039D120
	private ReadResult ᜂ(sprừ[] A_0)
	{
		switch (0)
		{
		default:
		{
			int num3;
			int num5;
			for (;;)
			{
				int num = this.ᜆ.\u173A - 1;
				int num2 = this.ᜆ.\u1735 - 1;
				num3 = this.ᜊ;
				int num4 = 32;
				for (;;)
				{
					spr\u2387 spr_u;
					int ᜑ;
					int num7;
					int num8;
					int num9;
					int num10;
					int num11;
					int num12;
					int num13;
					switch (num4)
					{
					case 0:
						goto IL_0331;
					case 1:
						goto IL_0503;
					case 2:
						if (num3 >= this.ᜋ)
						{
							num4 = 6;
							continue;
						}
						num5 = this.ᜉ;
						num4 = 10;
						continue;
					case 3:
						goto IL_0503;
					case 4:
						this.ᜉ = 0;
						num3++;
						num4 = 12;
						continue;
					case 5:
					{
						if (num5 > num)
						{
							num4 = 4;
							continue;
						}
						int num6 = 0;
						num4 = 26;
						continue;
					}
					case 6:
						this.ᜆ.ᜟ++;
						this.ᜆ.\u171D++;
						num4 = 27;
						continue;
					case 7:
						goto IL_013D;
					case 8:
						goto IL_0161;
					case 9:
						ᜑ = spr_u.ᜑ;
						goto IL_035D;
					case 10:
						goto IL_013D;
					case 11:
						num5++;
						num4 = 7;
						continue;
					case 12:
						goto IL_01BF;
					case 13:
						ᜑ = spr_u.ᜍ;
						goto IL_035D;
					case 14:
						goto IL_00EA;
					case 15:
						if (num5 >= num)
						{
							num4 = 38;
							continue;
						}
						num4 = 13;
						continue;
					case 16:
						num7 += spr_u.ᜏ;
						num4 = 0;
						continue;
					case 17:
						goto IL_00EA;
					case 18:
						goto IL_0475;
					case 19:
						if (num8 >= spr_u.ᜎ)
						{
							num4 = 22;
							continue;
						}
						num4 = 18;
						continue;
					case 20:
						num4 = 24;
						continue;
					case 21:
						goto IL_0464;
					case 22:
						goto IL_0331;
					case 23:
						goto IL_0190;
					case 24:
						if (!this.ᜆ.ᝉ.ᜀ(this.ᜌ))
						{
							num4 = 34;
							continue;
						}
						if (true)
						{
						}
						num7 = 0;
						num9 = 0;
						num4 = 1;
						continue;
					case 25:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0475;
						default:
							if (false)
							{
							}
							if (num9 >= this.ᜆ.\u1738)
							{
								num4 = 11;
								continue;
							}
							spr_u = this.ᜆ.\u1719()[this.ᜆ.\u1739[num9]];
							num4 = 31;
							continue;
						}
						break;
					case 26:
						goto IL_0161;
					case 27:
						if (this.ᜆ.\u171D < this.ᜆ.\u1735)
						{
							num4 = 21;
							continue;
						}
						goto IL_0558;
					case 28:
						num4 = 29;
						continue;
					case 29:
						if (num3 + num8 < spr_u.\u1712)
						{
							num4 = 35;
							continue;
						}
						goto IL_0190;
					case 30:
						goto IL_0389;
					case 31:
						if (!spr_u.ᜌ)
						{
							num4 = 16;
							continue;
						}
						num4 = 15;
						continue;
					case 32:
						goto IL_01BF;
					case 33:
					{
						int num6;
						if (num6 >= this.ᜆ.\u173C)
						{
							num4 = 20;
							continue;
						}
						Array.Clear(this.ᜌ[num6].ᜀ, 0, this.ᜌ[num6].ᜀ.Length);
						num6++;
						num4 = 8;
						continue;
					}
					case 34:
						goto IL_02B8;
					case 35:
						goto IL_0115;
					case 36:
						goto IL_0389;
					case 37:
						if (num10 >= num11)
						{
							num4 = 23;
							continue;
						}
						this.ᜆ.ᝊ.ᜀ(spr_u.ᜂ(), this.ᜌ[num7 + num10].ᜀ, A_0[spr_u.ᜂ()], num12, num13);
						num13 += spr_u.ᜉ;
						num10++;
						num4 = 30;
						continue;
					case 38:
						num4 = 9;
						continue;
					}
					break;
					IL_00EA:
					num4 = 19;
					continue;
					IL_0115:
					int num14;
					num13 = num14;
					num10 = 0;
					num4 = 36;
					continue;
					IL_0475:
					if (this.ᜆ.\u171D >= num2)
					{
						num4 = 28;
						continue;
					}
					goto IL_0115;
					IL_013D:
					num4 = 5;
					continue;
					IL_0161:
					num4 = 33;
					continue;
					IL_0190:
					num7 += spr_u.ᜍ;
					num12 += spr_u.ᜉ;
					num8++;
					num4 = 17;
					continue;
					IL_01BF:
					num4 = 2;
					continue;
					IL_0331:
					num9++;
					num4 = 3;
					continue;
					IL_035D:
					num11 = ᜑ;
					num12 = num3 * spr_u.ᜉ;
					num14 = num5 * spr_u.ᜐ;
					num8 = 0;
					num4 = 14;
					continue;
					IL_0389:
					num4 = 37;
					continue;
					IL_0503:
					num4 = 25;
				}
			}
			IL_02B8:
			this.ᜊ = num3;
			this.ᜉ = num5;
			return ReadResult.JPEG_SUSPENDED;
			IL_0464:
			this.ᜀ();
			return ReadResult.JPEG_ROW_COMPLETED;
			IL_0558:
			this.ᜆ.ᝇ.ᜇ();
			return ReadResult.JPEG_SCAN_COMPLETED;
		}
		}
	}

	// Token: 0x0600483A RID: 18490 RVA: 0x0039E698 File Offset: 0x0039D698
	private ReadResult ᜁ(sprừ[] A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 16;
			for (;;)
			{
				int num2;
				int num3;
				int num7;
				int num8;
				switch (num)
				{
				case 0:
					this.ᜆ.ᜟ++;
					num = 5;
					continue;
				case 1:
					num = 4;
					continue;
				case 2:
					goto IL_00A4;
				case 3:
				{
					if (num2 >= this.ᜆ.ᜃ)
					{
						num = 0;
						continue;
					}
					spr\u2387 spr_u = this.ᜆ.\u1719()[num2];
					goto IL_0338;
				}
				case 4:
					if (this.ᜆ.\u171C == this.ᜆ.\u171E)
					{
						num = 18;
						continue;
					}
					goto IL_01F5;
				case 5:
					if (this.ᜆ.ᜟ < this.ᜆ.\u1735)
					{
						num = 22;
						continue;
					}
					return ReadResult.JPEG_SCAN_COMPLETED;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0338;
					default:
						if (false)
						{
						}
						if (this.ᜆ.ᝇ.ᜄ() == ReadResult.JPEG_SUSPENDED)
						{
							num = 10;
							continue;
						}
						break;
					}
					break;
				case 7:
					goto IL_01F5;
				case 8:
				{
					int num4;
					if (num3 >= num4)
					{
						num = 27;
						continue;
					}
					int num5 = 0;
					int num6 = 0;
					num = 2;
					continue;
				}
				case 9:
					goto IL_00CE;
				case 10:
					return ReadResult.JPEG_SUSPENDED;
				case 11:
					goto IL_0379;
				case 12:
				{
					if (true)
					{
					}
					spr\u2387 spr_u;
					num7 += spr_u.ᜉ;
					num3++;
					num = 19;
					continue;
				}
				case 13:
				{
					spr\u2387 spr_u;
					int num4 = spr_u.ᜅ();
					num = 30;
					continue;
				}
				case 14:
				{
					if (this.ᜆ.ᜟ < num8)
					{
						num = 15;
						continue;
					}
					spr\u2387 spr_u;
					int num4 = spr_u.ᜈ % spr_u.ᜅ();
					num = 26;
					continue;
				}
				case 15:
				{
					spr\u2387 spr_u;
					int num4 = spr_u.ᜅ();
					num = 9;
					continue;
				}
				case 17:
					if (this.ᜆ.\u171D > this.ᜆ.ᜟ)
					{
						num = 7;
						continue;
					}
					goto IL_02A4;
				case 18:
					num = 17;
					continue;
				case 19:
					goto IL_0379;
				case 20:
				{
					spr\u2387 spr_u;
					spr\u1939[][] array = this.ᜍ[num2].ᜀ(this.ᜆ.ᜟ * spr_u.ᜅ(), spr_u.ᜅ());
					num = 14;
					continue;
				}
				case 21:
					goto IL_0216;
				case 22:
					return ReadResult.JPEG_ROW_COMPLETED;
				case 23:
				{
					spr\u2387 spr_u;
					int num6;
					if (num6 >= spr_u.ᜀ())
					{
						num = 12;
						continue;
					}
					int num5;
					spr\u1939[][] array;
					this.ᜆ.ᝊ.ᜀ(spr_u.ᜂ(), array[num3][num6].ᜀ, A_0[num2], num7, num5);
					num5 += spr_u.ᜉ;
					num6++;
					num = 29;
					continue;
				}
				case 24:
				{
					spr\u2387 spr_u;
					if (spr_u.ᜌ)
					{
						num = 20;
						continue;
					}
					goto IL_011D;
				}
				case 25:
					goto IL_0216;
				case 26:
				{
					int num4;
					if (num4 == 0)
					{
						num = 13;
						continue;
					}
					goto IL_00CE;
				}
				case 27:
					goto IL_011D;
				case 28:
					if (this.ᜆ.\u171C >= this.ᜆ.\u171E)
					{
						num = 1;
						continue;
					}
					goto IL_02A4;
				case 29:
					goto IL_00A4;
				case 30:
					goto IL_00CE;
				}
				goto IL_009F;
				IL_00A4:
				num = 23;
				continue;
				IL_00CE:
				num7 = 0;
				num3 = 0;
				num = 11;
				continue;
				IL_011D:
				num2++;
				num = 25;
				continue;
				IL_0132:
				num = 28;
				continue;
				IL_009F:
				goto IL_0132;
				IL_01F5:
				num8 = this.ᜆ.\u1735 - 1;
				num2 = 0;
				num = 21;
				continue;
				IL_0216:
				num = 3;
				continue;
				IL_02A4:
				num = 6;
				continue;
				IL_0338:
				num = 24;
				continue;
				IL_0379:
				num = 8;
			}
			return ReadResult.JPEG_ROW_COMPLETED;
		}
		}
	}

	// Token: 0x0600483B RID: 18491 RVA: 0x0039EADC File Offset: 0x0039DADC
	private ReadResult ᜀ(sprừ[] A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 42;
			for (;;)
			{
				int num2;
				spr\u1939 spr_u;
				int num4;
				int num5;
				int num6;
				int num7;
				int num8;
				int num9;
				int num10;
				spr\u1939[][] array;
				int num11;
				int num12;
				int num15;
				int num14;
				int num16;
				int num17;
				int num18;
				spr\u2387 spr_u2;
				int num19;
				int num20;
				int num22;
				int num21;
				int num24;
				int num23;
				int num25;
				bool flag2;
				int num27;
				int num28;
				int num29;
				int num30;
				int num31;
				int num34;
				int num35;
				int num36;
				int num37;
				int num38;
				int num39;
				int num40;
				int num41;
				switch (num)
				{
				case 0:
					if (num2 != 0)
					{
						num = 20;
						continue;
					}
					goto IL_03A7;
				case 1:
					goto IL_03DF;
				case 2:
					if (num2 > 0)
					{
						num = 76;
						continue;
					}
					goto IL_0C18;
				case 3:
					if (spr_u.ᜀ(8) == 0)
					{
						num = 58;
						continue;
					}
					goto IL_02AB;
				case 4:
					goto IL_1132;
				case 5:
					num = 30;
					continue;
				case 6:
					if (spr_u.ᜀ(16) == 0)
					{
						num = 52;
						continue;
					}
					goto IL_03A7;
				case 7:
					goto IL_059C;
				case 8:
					if (num2 > 0)
					{
						num = 100;
						continue;
					}
					goto IL_04A0;
				case 9:
					num = 36;
					continue;
				case 10:
					goto IL_0984;
				case 11:
				{
					int num3 = 36 * num4 * (num5 - num6);
					num = 56;
					continue;
				}
				case 12:
					goto IL_02E3;
				case 13:
					num7 = (1 << num2) - 1;
					num = 43;
					continue;
				case 14:
					goto IL_0C18;
				case 15:
					if (num8 < num9)
					{
						num = 46;
						continue;
					}
					goto IL_1132;
				case 16:
					this.ᜆ.ᜟ++;
					num = 69;
					continue;
				case 17:
					goto IL_0C18;
				case 18:
					if (num10 >= 1 << num2)
					{
						num = 37;
						continue;
					}
					goto IL_0C6E;
				case 19:
					if (num8 > num9)
					{
						num = 133;
						continue;
					}
					spr_u = new spr\u1939();
					Buffer.BlockCopy(array[num11][0].ᜀ, 0, spr_u.ᜀ, 0, spr_u.ᜀ.Length * 2);
					num = 15;
					continue;
				case 20:
					num = 6;
					continue;
				case 21:
					num = 54;
					continue;
				case 22:
					num12 = (1 << num2) - 1;
					num = 28;
					continue;
				case 23:
					if (num2 > 0)
					{
						num = 63;
						continue;
					}
					goto IL_0E87;
				case 24:
					goto IL_0472;
				case 25:
					goto IL_1087;
				case 26:
					if (num10 >= 1 << num2)
					{
						num = 95;
						continue;
					}
					goto IL_0B49;
				case 27:
					if (num2 > 0)
					{
						num = 70;
						continue;
					}
					goto IL_059C;
				case 28:
					goto IL_04A0;
				case 29:
				{
					int num13;
					if (num13 >= 0)
					{
						num = 123;
						continue;
					}
					num14 = ((num15 << 7) - num13) / (num15 << 8);
					num = 127;
					continue;
				}
				case 30:
					if (num14 >= 1 << num2)
					{
						num = 96;
						continue;
					}
					goto IL_03DF;
				case 31:
					goto IL_0C6E;
				case 32:
					goto IL_09D4;
				case 33:
					if (this.ᜆ.ᝇ.ᜄ() == ReadResult.JPEG_SUSPENDED)
					{
						num = 92;
						continue;
					}
					break;
				case 34:
					goto IL_08C7;
				case 35:
					goto IL_03A7;
				case 36:
					num16 = 0;
					goto IL_0F26;
				case 37:
					num10 = (1 << num2) - 1;
					num = 31;
					continue;
				case 38:
					num17 = (1 << num2) - 1;
					num = 144;
					continue;
				case 39:
					goto IL_09D4;
				case 40:
				{
					num18 += spr_u2.ᜅ();
					array = this.ᜍ[num19].ᜀ((this.ᜆ.ᜟ - 1) * spr_u2.ᜅ(), num18);
					num20 = spr_u2.ᜅ();
					bool flag = false;
					num = 12;
					continue;
				}
				case 41:
					goto IL_0726;
				case 43:
					goto IL_11B2;
				case 44:
				{
					bool flag;
					if (flag)
					{
						num = 89;
						continue;
					}
					goto IL_0553;
				}
				case 45:
					if (num2 > 0)
					{
						num = 5;
						continue;
					}
					goto IL_03DF;
				case 46:
					num21 = (int)array[num22][1].ᜀ(0);
					num6 = (int)array[num11][1].ᜀ(0);
					num23 = (int)array[num24][1].ᜀ(0);
					num = 4;
					continue;
				case 47:
					num = 112;
					continue;
				case 48:
					if (num25 == 0)
					{
						num = 74;
						continue;
					}
					goto IL_0D81;
				case 49:
					goto IL_0D16;
				case 50:
					if (num17 >= 1 << num2)
					{
						num = 38;
						continue;
					}
					goto IL_1033;
				case 51:
					if (flag2)
					{
						num = 139;
						continue;
					}
					goto IL_06EA;
				case 52:
				{
					int num26 = 9 * num4 * (num27 + num28 - 2 * num29);
					num = 134;
					continue;
				}
				case 53:
					if (this.ᜆ.\u171D <= this.ᜆ.ᜟ + num30)
					{
						num = 142;
						continue;
					}
					goto IL_0D9B;
				case 54:
					if (spr_u.ᜀ(9) == 0)
					{
						num = 65;
						continue;
					}
					goto IL_0D16;
				case 55:
					if (num2 > 0)
					{
						num = 91;
						continue;
					}
					goto IL_1033;
				case 56:
				{
					int num3;
					if (num3 >= 0)
					{
						num = 62;
						continue;
					}
					num12 = ((num31 << 7) - num3) / (num31 << 8);
					num = 8;
					continue;
				}
				case 57:
					goto IL_0726;
				case 58:
				{
					int num32 = 36 * num4 * (num27 - num28);
					num = 137;
					continue;
				}
				case 59:
					if (spr_u2.ᜌ)
					{
						num = 117;
						continue;
					}
					goto IL_1087;
				case 60:
					goto IL_03DF;
				case 61:
					num24 = num11;
					num = 39;
					continue;
				case 62:
				{
					int num3;
					num12 = ((num31 << 7) + num3) / (num31 << 8);
					num = 2;
					continue;
				}
				case 63:
					num = 93;
					continue;
				case 64:
					num = 3;
					continue;
				case 65:
				{
					int num33 = 5 * num4 * (num34 - num21 - num35 + num23);
					num = 71;
					continue;
				}
				case 66:
					if (spr_u.ᜀ(2) == 0)
					{
						num = 73;
						continue;
					}
					goto IL_109C;
				case 67:
				{
					int num26;
					num17 = ((num36 << 7) + num26) / (num36 << 8);
					num = 23;
					continue;
				}
				case 68:
					if (num37 >= num25)
					{
						num = 25;
						continue;
					}
					num11 = num20 + num37;
					num22 = 0;
					num = 44;
					continue;
				case 69:
					if (this.ᜆ.ᜟ < this.ᜆ.\u1735)
					{
						num = 106;
						continue;
					}
					return ReadResult.JPEG_SCAN_COMPLETED;
				case 70:
					num = 104;
					continue;
				case 71:
				{
					int num33;
					if (num33 >= 0)
					{
						num = 145;
						continue;
					}
					num7 = ((num38 << 7) - num33) / (num38 << 8);
					num = 105;
					continue;
				}
				case 72:
					goto IL_02E3;
				case 73:
				{
					int num13 = 9 * num4 * (num5 + num6 - 2 * num29);
					num = 29;
					continue;
				}
				case 74:
					num25 = spr_u2.ᜅ();
					num = 103;
					continue;
				case 75:
					if (num7 >= 1 << num2)
					{
						num = 13;
						continue;
					}
					goto IL_11B2;
				case 76:
					num = 110;
					continue;
				case 77:
					goto IL_109C;
				case 78:
					if (num37 == num25 - 1)
					{
						num = 61;
						continue;
					}
					goto IL_06EA;
				case 79:
					goto IL_0E87;
				case 80:
					num = 109;
					continue;
				case 81:
					if (num37 == 0)
					{
						num = 122;
						continue;
					}
					goto IL_0553;
				case 82:
					num25 = spr_u2.ᜅ();
					num18 = num25 * 2;
					flag2 = false;
					num = 121;
					continue;
				case 83:
					if (spr_u.ᜀ(1) == 0)
					{
						num = 11;
						continue;
					}
					goto IL_0CC2;
				case 84:
					num = 75;
					continue;
				case 85:
					goto IL_056A;
				case 86:
					num14 = (1 << num2) - 1;
					num = 85;
					continue;
				case 87:
				{
					int num32;
					num10 = ((num39 << 7) + num32) / (num39 << 8);
					num = 101;
					continue;
				}
				case 88:
					if (num12 >= 1 << num2)
					{
						num = 22;
						continue;
					}
					goto IL_04A0;
				case 89:
					num = 81;
					continue;
				case 90:
					goto IL_0B49;
				case 91:
					num = 50;
					continue;
				case 92:
					return ReadResult.JPEG_SUSPENDED;
				case 93:
					if (num17 >= 1 << num2)
					{
						num = 129;
						continue;
					}
					goto IL_0E87;
				case 94:
					num = 18;
					continue;
				case 95:
					num10 = (1 << num2) - 1;
					num = 90;
					continue;
				case 96:
					num14 = (1 << num2) - 1;
					num = 1;
					continue;
				case 97:
					num7 = (1 << num2) - 1;
					num = 136;
					continue;
				case 98:
					num12 = (1 << num2) - 1;
					num = 14;
					continue;
				case 99:
					goto IL_0CC2;
				case 100:
					IL_05E7:
					num = 88;
					continue;
				case 101:
					if (num2 > 0)
					{
						num = 111;
						continue;
					}
					goto IL_0B49;
				case 102:
					goto IL_0B49;
				case 103:
					goto IL_0D81;
				case 104:
					if (num7 >= 1 << num2)
					{
						num = 97;
						continue;
					}
					goto IL_059C;
				case 105:
					if (num2 > 0)
					{
						num = 84;
						continue;
					}
					goto IL_11B2;
				case 106:
					return ReadResult.JPEG_ROW_COMPLETED;
				case 107:
					num = 83;
					continue;
				case 108:
					num = 113;
					continue;
				case 109:
					if (num14 >= 1 << num2)
					{
						num = 86;
						continue;
					}
					goto IL_056A;
				case 110:
					if (num12 >= 1 << num2)
					{
						num = 98;
						continue;
					}
					goto IL_0C18;
				case 111:
					num = 26;
					continue;
				case 112:
					if (this.ᜆ.ᝇ.ᜈ())
					{
						num = 146;
						continue;
					}
					num = 116;
					continue;
				case 113:
					if (this.ᜆ.\u173E != 0)
					{
						num = 9;
						continue;
					}
					num = 115;
					continue;
				case 114:
					if (num2 != 0)
					{
						num = 107;
						continue;
					}
					goto IL_0CC2;
				case 115:
					num16 = 1;
					goto IL_0F26;
				case 116:
					if (this.ᜆ.\u171C == this.ᜆ.\u171E)
					{
						num = 108;
						continue;
					}
					goto IL_0F68;
				case 117:
					num = 124;
					continue;
				case 118:
					goto IL_110C;
				case 119:
					if (num2 != 0)
					{
						num = 126;
						continue;
					}
					goto IL_109C;
				case 120:
					if (num2 != 0)
					{
						num = 21;
						continue;
					}
					goto IL_0D16;
				case 121:
					goto IL_0984;
				case 122:
					num22 = num11;
					num = 41;
					continue;
				case 123:
				{
					int num13;
					num14 = ((num15 << 7) + num13) / (num15 << 8);
					num = 45;
					continue;
				}
				case 124:
					if (this.ᜆ.ᜟ < num40)
					{
						num = 82;
						continue;
					}
					num25 = spr_u2.ᜈ % spr_u2.ᜅ();
					num = 48;
					continue;
				case 125:
					goto IL_0472;
				case 126:
					num = 66;
					continue;
				case 127:
					if (num2 > 0)
					{
						num = 80;
						continue;
					}
					goto IL_056A;
				case 128:
					if (this.ᜆ.\u171C <= this.ᜆ.\u171E)
					{
						num = 47;
						continue;
					}
					goto IL_0D9B;
				case 129:
					num17 = (1 << num2) - 1;
					num = 79;
					continue;
				case 130:
					goto IL_08C7;
				case 131:
					if (num2 > 0)
					{
						num = 94;
						continue;
					}
					goto IL_0C6E;
				case 132:
					if (num2 != 0)
					{
						num = 64;
						continue;
					}
					goto IL_02AB;
				case 133:
					num41 += spr_u2.ᜉ;
					num37++;
					num = 135;
					continue;
				case 134:
				{
					int num26;
					if (num26 >= 0)
					{
						num = 67;
						continue;
					}
					num17 = ((num36 << 7) - num26) / (num36 << 8);
					num = 55;
					continue;
				}
				case 135:
					goto IL_110C;
				case 136:
					goto IL_059C;
				case 137:
				{
					int num32;
					if (num32 >= 0)
					{
						num = 87;
						continue;
					}
					num10 = ((num39 << 7) - num32) / (num39 << 8);
					num = 131;
					continue;
				}
				case 138:
					if (num19 >= this.ᜆ.ᜃ)
					{
						num = 16;
						continue;
					}
					spr_u2 = this.ᜆ.\u1719()[num19];
					num = 59;
					continue;
				case 139:
					num = 78;
					continue;
				case 140:
					goto IL_0E87;
				case 141:
					goto IL_02AB;
				case 142:
					goto IL_0F68;
				case 143:
				{
					if (this.ᜆ.ᜟ > 0)
					{
						num = 40;
						continue;
					}
					array = this.ᜍ[num19].ᜀ(0, num18);
					bool flag = true;
					num = 72;
					continue;
				}
				case 144:
					goto IL_1033;
				case 145:
				{
					int num33;
					num7 = ((num38 << 7) + num33) / (num38 << 8);
					num = 27;
					continue;
				}
				case 146:
					goto IL_0D9B;
				}
				goto IL_026F;
				IL_02AB:
				int num42;
				num2 = this.ᜏ[this.ᜐ + num42 + 3];
				num = 0;
				continue;
				IL_02E3:
				num42 = num19 * 6;
				num4 = (int)spr_u2.\u1713.ᜁ[0];
				num31 = (int)spr_u2.\u1713.ᜁ[1];
				num39 = (int)spr_u2.\u1713.ᜁ[8];
				num36 = (int)spr_u2.\u1713.ᜁ[16];
				num38 = (int)spr_u2.\u1713.ᜁ[9];
				num15 = (int)spr_u2.\u1713.ᜁ[2];
				num41 = num19;
				num37 = 0;
				num = 118;
				continue;
				IL_03A7:
				num2 = this.ᜏ[this.ᜐ + num42 + 4];
				num = 120;
				continue;
				IL_03DF:
				spr_u.ᜀ(2, (short)num14);
				num = 77;
				continue;
				IL_0472:
				num = 138;
				continue;
				IL_04A0:
				num12 = -num12;
				num = 17;
				continue;
				IL_0553:
				num22 = num11 - 1;
				num = 57;
				continue;
				IL_056A:
				num14 = -num14;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_05E7;
				default:
					if (false)
					{
					}
					num = 60;
					continue;
				}
				IL_059C:
				spr_u.ᜀ(9, (short)num7);
				num = 49;
				continue;
				IL_06EA:
				num24 = num11 + 1;
				num = 32;
				continue;
				IL_0726:
				num24 = 0;
				num = 51;
				continue;
				IL_08C7:
				num = 19;
				continue;
				IL_094C:
				num = 128;
				continue;
				IL_026F:
				goto IL_094C;
				IL_0984:
				array = null;
				num20 = 0;
				num = 143;
				continue;
				IL_09D4:
				num34 = (int)array[num22][0].ᜀ(0);
				num27 = num34;
				num21 = num34;
				num5 = (int)array[num11][0].ᜀ(0);
				num29 = num5;
				num6 = num5;
				num35 = (int)array[num24][0].ᜀ(0);
				num28 = num35;
				num23 = num35;
				int num43 = 0;
				num9 = spr_u2.ᜀ() - 1;
				num8 = 0;
				num = 34;
				continue;
				IL_0B49:
				spr_u.ᜀ(8, (short)num10);
				num = 141;
				continue;
				IL_0C18:
				spr_u.ᜀ(1, (short)num12);
				if (true)
				{
				}
				num = 99;
				continue;
				IL_0C6E:
				num10 = -num10;
				num = 102;
				continue;
				IL_0CC2:
				num2 = this.ᜏ[this.ᜐ + num42 + 2];
				num = 132;
				continue;
				IL_0D16:
				num2 = this.ᜏ[this.ᜐ + num42 + 5];
				num = 119;
				continue;
				IL_0D81:
				num18 = num25;
				flag2 = true;
				num = 10;
				continue;
				IL_0D9B:
				num40 = this.ᜆ.\u1735 - 1;
				num19 = 0;
				num = 125;
				continue;
				IL_0E87:
				spr_u.ᜀ(16, (short)num17);
				num = 35;
				continue;
				IL_0F26:
				num30 = num16;
				num = 53;
				continue;
				IL_0F68:
				num = 33;
				continue;
				IL_1033:
				num17 = -num17;
				num = 140;
				continue;
				IL_1087:
				num19++;
				num = 24;
				continue;
				IL_109C:
				this.ᜆ.ᝊ.ᜀ(spr_u2.ᜂ(), spr_u.ᜀ, A_0[num41], 0, num43);
				num34 = num27;
				num27 = num21;
				num5 = num29;
				num29 = num6;
				num35 = num28;
				num28 = num23;
				num11++;
				num22++;
				num24++;
				num43 += spr_u2.ᜉ;
				num8++;
				num = 130;
				continue;
				IL_110C:
				num = 68;
				continue;
				IL_1132:
				num2 = this.ᜏ[this.ᜐ + num42 + 1];
				num = 114;
				continue;
				IL_11B2:
				num7 = -num7;
				num = 7;
			}
			return ReadResult.JPEG_SUSPENDED;
		}
		}
	}

	// Token: 0x0600483C RID: 18492 RVA: 0x0039FD14 File Offset: 0x0039ED14
	private bool ᜁ()
	{
		switch (0)
		{
		default:
		{
			int num = 3;
			for (;;)
			{
				int num2;
				bool flag;
				int num3;
				switch (num)
				{
				case 0:
				{
					spr\u2581 u;
					if (u == null)
					{
						num = 26;
						continue;
					}
					num = 21;
					continue;
				}
				case 1:
				{
					spr\u2581 u;
					if (u.ᜁ[2] == 0)
					{
						num = 17;
						continue;
					}
					num = 29;
					continue;
				}
				case 2:
					this.ᜐ += 6;
					num2++;
					num = 23;
					continue;
				case 4:
					goto IL_011E;
				case 5:
					flag = true;
					num = 4;
					continue;
				case 6:
					this.ᜏ = new int[this.ᜆ.ᜃ * 6];
					this.ᜐ = 0;
					num = 18;
					continue;
				case 7:
					if (this.ᜏ == null)
					{
						num = 6;
						continue;
					}
					goto IL_0109;
				case 8:
					return flag;
				case 9:
					num = 11;
					continue;
				case 10:
					goto IL_0202;
				case 11:
				{
					spr\u2581 u;
					if (u.ᜁ[1] != 0)
					{
						num = 13;
						continue;
					}
					return false;
				}
				case 12:
					if (num3 > 5)
					{
						num = 2;
						continue;
					}
					this.ᜏ[this.ᜐ + num3] = this.ᜆ.ᜠ[num2][num3];
					num = 19;
					continue;
				case 13:
					num = 20;
					continue;
				case 14:
				{
					spr\u2581 u;
					if (u.ᜁ[9] != 0)
					{
						num = 22;
						continue;
					}
					return false;
				}
				case 15:
					num = 31;
					continue;
				case 16:
					num = 14;
					continue;
				case 17:
					goto IL_0104;
				case 18:
					goto IL_0109;
				case 19:
					if (this.ᜆ.ᜠ[num2][num3] != 0)
					{
						num = 5;
						continue;
					}
					goto IL_011E;
				case 20:
				{
					spr\u2581 u;
					if (u.ᜁ[8] != 0)
					{
						num = 15;
						continue;
					}
					return false;
				}
				case 21:
				{
					spr\u2581 u;
					if (u.ᜁ[0] != 0)
					{
						num = 9;
						continue;
					}
					return false;
				}
				case 22:
					num = 1;
					continue;
				case 23:
					goto IL_0226;
				case 24:
					if (this.ᜆ.ᜠ != null)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num = 7;
							continue;
						}
					}
					num = 32;
					continue;
				case 25:
					num = 24;
					continue;
				case 26:
					return false;
				case 27:
				{
					if (num2 >= this.ᜆ.ᜃ)
					{
						num = 8;
						continue;
					}
					spr\u2581 u = this.ᜆ.\u1719()[num2].\u1713;
					num = 0;
					continue;
				}
				case 28:
					return false;
				case 29:
					if (this.ᜆ.ᜠ[num2][0] < 0)
					{
						num = 28;
						continue;
					}
					num3 = 1;
					num = 30;
					continue;
				case 30:
					goto IL_0202;
				case 31:
				{
					spr\u2581 u;
					if (u.ᜁ[16] != 0)
					{
						num = 16;
						continue;
					}
					return false;
				}
				case 32:
					goto IL_02A6;
				case 33:
					goto IL_0226;
				}
				if (this.ᜆ.ᜦ)
				{
					num = 25;
					continue;
				}
				return false;
				IL_0109:
				flag = false;
				num2 = 0;
				num = 33;
				continue;
				IL_011E:
				num3++;
				num = 10;
				continue;
				IL_0202:
				num = 12;
				continue;
				IL_0226:
				num = 27;
			}
			IL_0104:
			return false;
			IL_02A6:
			return false;
		}
		}
	}

	// Token: 0x0600483D RID: 18493 RVA: 0x003A0118 File Offset: 0x0039F118
	private void ᜀ()
	{
		int num = 6;
		for (;;)
		{
			spr\u2387 spr_u;
			switch (num)
			{
			case 0:
				this.ᜋ = 1;
				num = 3;
				continue;
			case 1:
				goto IL_00FF;
			case 2:
				goto IL_0074;
			case 3:
				goto IL_00DE;
			case 4:
				this.ᜋ = spr_u.ᜅ();
				num = 2;
				continue;
			case 5:
				if (this.ᜆ.\u171D < this.ᜆ.\u1735 - 1)
				{
					num = 4;
					continue;
				}
				this.ᜋ = spr_u.\u1712;
				num = 1;
				continue;
			case 6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0056;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			}
			goto IL_0048;
			IL_0056:
			num = 0;
			continue;
			IL_0048:
			if (this.ᜆ.\u1738 > 1)
			{
				goto IL_0056;
			}
			spr_u = this.ᜆ.\u1719()[this.ᜆ.\u1739[0]];
			num = 5;
		}
		IL_0074:
		goto IL_0101;
		IL_00DE:
		if (true)
		{
		}
		IL_00FF:
		IL_0101:
		this.ᜉ = 0;
		this.ᜊ = 0;
	}

	// Token: 0x04003483 RID: 13443
	private const int ᜀ = 6;

	// Token: 0x04003484 RID: 13444
	private const int ᜁ = 1;

	// Token: 0x04003485 RID: 13445
	private const int ᜂ = 8;

	// Token: 0x04003486 RID: 13446
	private const int ᜃ = 16;

	// Token: 0x04003487 RID: 13447
	private const int ᜄ = 9;

	// Token: 0x04003488 RID: 13448
	private const int ᜅ = 2;

	// Token: 0x04003489 RID: 13449
	private spr\u1A55 ᜆ;

	// Token: 0x0400348A RID: 13450
	private bool ᜇ;

	// Token: 0x0400348B RID: 13451
	private spr\u240E.DecompressorType ᜈ;

	// Token: 0x0400348C RID: 13452
	private int ᜉ;

	// Token: 0x0400348D RID: 13453
	private int ᜊ;

	// Token: 0x0400348E RID: 13454
	private int ᜋ;

	// Token: 0x0400348F RID: 13455
	private spr\u1939[] ᜌ = new spr\u1939[10];

	// Token: 0x04003490 RID: 13456
	private spr\u2544<spr\u1939>[] ᜍ = new spr\u2544<spr\u1939>[10];

	// Token: 0x04003491 RID: 13457
	private spr\u2544<spr\u1939>[] ᜎ;

	// Token: 0x04003492 RID: 13458
	private int[] ᜏ;

	// Token: 0x04003493 RID: 13459
	private int ᜐ;

	// Token: 0x02000933 RID: 2355
	private enum DecompressorType
	{
		// Token: 0x04003495 RID: 13461
		Ordinary,
		// Token: 0x04003496 RID: 13462
		Smooth,
		// Token: 0x04003497 RID: 13463
		OnePass
	}
}
