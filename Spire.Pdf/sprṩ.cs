using System;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;

// Token: 0x0200074D RID: 1869
internal class sprṩ : spr\u236D
{
	// Token: 0x0600387A RID: 14458 RVA: 0x002DBD58 File Offset: 0x002DAD58
	public sprṩ(spr\u1A55 A_0)
	{
		this.ᜀ = A_0;
		this.ᜀ = false;
		if (A_0.ᜰ)
		{
			A_0.ᜀ(J_MESSAGE_CODE.JERR_CCIR601_NOTIMPL);
		}
		bool flag = A_0.ᜋ && A_0.\u1734 > 1;
		for (int i = 0; i < A_0.ᜃ; i++)
		{
			spr\u2387 spr_u = A_0.\u1719()[i];
			int num = spr_u.ᜇ() * spr_u.ᜉ / A_0.\u1734;
			int num2 = spr_u.ᜅ() * spr_u.ᜉ / A_0.\u1734;
			int u = A_0.\u1732;
			int u2 = A_0.\u1733;
			this.ᜈ[i] = num2;
			bool flag2 = true;
			if (!spr_u.ᜌ)
			{
				this.ᜃ[i] = sprṩ.ComponentUpsampler.noop_upsampler;
				flag2 = false;
			}
			else if (num == u && num2 == u2)
			{
				this.ᜃ[i] = sprṩ.ComponentUpsampler.fullsize_upsampler;
				flag2 = false;
			}
			else if (num * 2 == u && num2 == u2)
			{
				if (flag && spr_u.ᜊ > 2)
				{
					this.ᜃ[i] = sprṩ.ComponentUpsampler.h2v1_fancy_upsampler;
				}
				else
				{
					this.ᜃ[i] = sprṩ.ComponentUpsampler.h2v1_upsampler;
				}
			}
			else if (num * 2 == u && num2 * 2 == u2)
			{
				if (flag && spr_u.ᜊ > 2)
				{
					this.ᜃ[i] = sprṩ.ComponentUpsampler.h2v2_fancy_upsampler;
					this.ᜀ = true;
				}
				else
				{
					this.ᜃ[i] = sprṩ.ComponentUpsampler.h2v2_upsampler;
				}
			}
			else if (u % num == 0 && u2 % num2 == 0)
			{
				this.ᜃ[i] = sprṩ.ComponentUpsampler.int_upsampler;
				this.ᜉ[i] = (byte)(u / num);
				this.ᜊ[i] = (byte)(u2 / num2);
			}
			else
			{
				A_0.ᜀ(J_MESSAGE_CODE.JERR_FRACT_SAMPLE_NOTIMPL);
			}
			if (flag2)
			{
				sprừ sprừ = new sprừ();
				sprừ.ᜀ(spr\u1DA9.ᜁ(spr\u1BA7.ᜀ(A_0.\u1714, A_0.\u1732), A_0.\u1733), null, 0);
				this.ᜁ[i] = sprừ;
			}
		}
	}

	// Token: 0x0600387B RID: 14459 RVA: 0x002DBFE8 File Offset: 0x002DAFE8
	public override void ᜀ()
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
		this.ᜆ = this.ᜀ.\u1733;
		this.ᜇ = this.ᜀ.\u1715;
	}

	// Token: 0x0600387C RID: 14460 RVA: 0x002DC048 File Offset: 0x002DB048
	public override void ᜀ(sprừ[] A_0, ref int A_1, int A_2, byte[][] A_3, ref int A_4, int A_5)
	{
		int num = 10;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				return;
			case 1:
				goto IL_01E1;
			case 2:
				if (num2 > this.ᜇ)
				{
					num = 4;
					continue;
				}
				goto IL_0185;
			case 3:
				this.ᜆ = 0;
				num = 9;
				continue;
			case 4:
				num2 = this.ᜇ;
				num = 14;
				continue;
			case 5:
				num2 = A_5;
				num = 6;
				continue;
			case 6:
				goto IL_00FD;
			case 7:
			{
				int num3 = 0;
				num = 1;
				continue;
			}
			case 8:
			{
				int num3;
				if (num3 >= this.ᜀ.ᜃ)
				{
					num = 3;
					continue;
				}
				this.ᜂ[num3] = 0;
				this.ᜄ = num3;
				this.ᜅ = A_1 * this.ᜈ[num3];
				this.ᜄ(ref A_0[num3]);
				num3++;
				num = 13;
				continue;
			}
			case 9:
				goto IL_020A;
			case 11:
				if (num2 > A_5)
				{
					num = 5;
					continue;
				}
				goto IL_00FD;
			case 12:
				if (this.ᜆ >= this.ᜀ.\u1733)
				{
					num = 15;
					continue;
				}
				return;
			case 13:
				goto IL_01E1;
			case 14:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					goto IL_0185;
				}
				break;
			case 15:
				A_1++;
				num = 0;
				continue;
			}
			if (this.ᜆ >= this.ᜀ.\u1733)
			{
				num = 7;
				continue;
			}
			goto IL_020A;
			IL_00FD:
			this.ᜀ.ᝌ.ᜀ(this.ᜁ, this.ᜂ, this.ᜆ, A_3, A_4, num2);
			A_4 += num2;
			this.ᜇ -= num2;
			this.ᜆ += num2;
			num = 12;
			continue;
			IL_0185:
			A_5 -= A_4;
			num = 11;
			continue;
			IL_01E1:
			num = 8;
			continue;
			IL_020A:
			num2 = this.ᜀ.\u1733 - this.ᜆ;
			num = 2;
		}
	}

	// Token: 0x0600387D RID: 14461 RVA: 0x002DC29C File Offset: 0x002DB29C
	private void ᜄ(ref sprừ A_0)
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
			for (;;)
			{
				sprṩ.ComponentUpsampler componentUpsampler = this.ᜃ[this.ᜄ];
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 1;
						continue;
					case 1:
						goto IL_00BC;
					case 2:
						switch (componentUpsampler)
						{
						case sprṩ.ComponentUpsampler.noop_upsampler:
							goto IL_0099;
						case sprṩ.ComponentUpsampler.fullsize_upsampler:
							goto IL_00ED;
						case sprṩ.ComponentUpsampler.h2v1_fancy_upsampler:
							goto IL_00CE;
						case sprṩ.ComponentUpsampler.h2v1_upsampler:
							goto IL_0091;
						case sprṩ.ComponentUpsampler.h2v2_fancy_upsampler:
							goto IL_0072;
						case sprṩ.ComponentUpsampler.h2v2_upsampler:
							goto IL_00BE;
						case sprṩ.ComponentUpsampler.int_upsampler:
							goto IL_009F;
						default:
							num = 0;
							continue;
						}
						break;
					}
					break;
				}
			}
			IL_0072:
			this.ᜀ(this.ᜀ.\u1719()[this.ᜄ].ᜊ, ref A_0);
			return;
			IL_0099:
			sprṩ.ᜁ();
			return;
			IL_009F:
			this.ᜀ(ref A_0);
			return;
			IL_00BC:
			this.ᜀ.ᜀ(J_MESSAGE_CODE.JERR_NOTIMPL);
			return;
			IL_00BE:
			if (true)
			{
			}
			this.ᜁ(ref A_0);
			return;
			IL_00CE:
			this.ᜁ(this.ᜀ.\u1719()[this.ᜄ].ᜊ, ref A_0);
			return;
			IL_00ED:
			this.ᜃ(ref A_0);
			return;
		}
		IL_0091:
		this.ᜂ(ref A_0);
	}

	// Token: 0x0600387E RID: 14462 RVA: 0x002DC3AC File Offset: 0x002DB3AC
	private static void ᜁ()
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
	}

	// Token: 0x0600387F RID: 14463 RVA: 0x002DC3E8 File Offset: 0x002DB3E8
	private void ᜃ(ref sprừ A_0)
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
		this.ᜁ[this.ᜄ] = A_0;
		this.ᜂ[this.ᜄ] = this.ᜅ;
	}

	// Token: 0x06003880 RID: 14464 RVA: 0x002DC448 File Offset: 0x002DB448
	private void ᜁ(int A_0, ref sprừ A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				sprừ sprừ = this.ᜁ[this.ᜄ];
				int num = 0;
				int num2 = 7;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00C1;
					case 1:
						goto IL_00C1;
					case 2:
						return;
					case 3:
					{
						int num3;
						if (num3 <= 0)
						{
							num2 = 4;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
						{
							if (false)
							{
							}
							int num5;
							int num6;
							int num4 = (int)(A_1.ᜀ(num5)[num6] * 3);
							num6++;
							int num7;
							sprừ.ᜀ(num)[num7] = (byte)(num4 + (int)A_1.ᜀ(num5)[num6 - 2] + 1 >> 2);
							num7++;
							sprừ.ᜀ(num)[num7] = (byte)(num4 + (int)A_1.ᜀ(num5)[num6] + 2 >> 2);
							num7++;
							num3--;
							num2 = 1;
							continue;
						}
						}
						break;
					}
					case 4:
					{
						int num5;
						int num6;
						int num4 = (int)A_1.ᜀ(num5)[num6];
						int num7;
						sprừ.ᜀ(num)[num7] = (byte)(num4 * 3 + (int)A_1.ᜀ(num5)[num6 - 1] + 1 >> 2);
						num7++;
						sprừ.ᜀ(num)[num7] = (byte)num4;
						num7++;
						num++;
						num2 = 6;
						continue;
					}
					case 5:
					{
						if (num >= this.ᜀ.\u1733)
						{
							num2 = 2;
							continue;
						}
						int num5 = this.ᜅ + num;
						int num6 = 0;
						int num7 = 0;
						int num4 = (int)A_1.ᜀ(num5)[num6];
						num6++;
						sprừ.ᜀ(num)[num7] = (byte)num4;
						num7++;
						sprừ.ᜀ(num)[num7] = (byte)(num4 * 3 + (int)A_1.ᜀ(num5)[num6] + 2 >> 2);
						num7++;
						int num3 = A_0 - 2;
						num2 = 0;
						continue;
					}
					case 6:
						if (true)
						{
						}
						goto IL_0151;
					case 7:
						goto IL_0151;
					}
					break;
					IL_00C1:
					num2 = 3;
					continue;
					IL_0151:
					num2 = 5;
				}
			}
			return;
		}
	}

	// Token: 0x06003881 RID: 14465 RVA: 0x002DC660 File Offset: 0x002DB660
	private void ᜂ(ref sprừ A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				sprừ sprừ = this.ᜁ[this.ᜄ];
				int num = 0;
				int num2 = 6;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num++;
						if (true)
						{
						}
						num2 = 4;
						continue;
					case 1:
						return;
					case 2:
						goto IL_0073;
					case 3:
					{
						if (num >= this.ᜀ.\u1733)
						{
							num2 = 1;
							continue;
						}
						int num3 = this.ᜅ + num;
						int num4 = 0;
						int num5 = 0;
						num2 = 5;
						continue;
					}
					case 4:
						goto IL_00B2;
					case 5:
						goto IL_0073;
					case 6:
						goto IL_00B2;
					case 7:
					{
						int num5;
						if (num5 >= this.ᜀ.\u1714)
						{
							num2 = 0;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
						{
							if (false)
							{
							}
							int num3;
							byte b = A_0.ᜀ(num3)[num5];
							int num4;
							sprừ.ᜀ(num)[num4] = b;
							num4++;
							sprừ.ᜀ(num)[num4] = b;
							num4++;
							num5++;
							num2 = 2;
							continue;
						}
						}
						break;
					}
					}
					break;
					IL_0073:
					num2 = 7;
					continue;
					IL_00B2:
					num2 = 3;
				}
			}
			return;
		}
	}

	// Token: 0x06003882 RID: 14466 RVA: 0x002DC7A8 File Offset: 0x002DB7A8
	private new void ᜀ(int A_0, ref sprừ A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				sprừ sprừ = this.ᜁ[this.ᜄ];
				int num = this.ᜅ;
				int num2 = 0;
				int num3 = 14;
				for (;;)
				{
					int num4;
					int num6;
					int num7;
					int num8;
					int num5;
					int num9;
					int num10;
					int num11;
					int num12;
					switch (num3)
					{
					case 0:
						return;
					case 1:
						goto IL_0217;
					case 2:
						goto IL_02D9;
					case 3:
						goto IL_01C0;
					case 4:
						goto IL_01C0;
					case 5:
						goto IL_0217;
					case 6:
						goto IL_02D9;
					case 7:
						if (num4 <= 0)
						{
							num3 = 8;
							continue;
						}
						num5 = (int)(A_1.ᜀ(num)[num6] * 3 + A_1.ᜀ(num7)[num8]);
						num6++;
						num8++;
						sprừ.ᜀ(num9)[num10] = (byte)(num11 * 3 + num12 + 8 >> 4);
						num10++;
						sprừ.ᜀ(num9)[num10] = (byte)(num11 * 3 + num5 + 7 >> 4);
						num10++;
						num12 = num11;
						num11 = num5;
						num4--;
						num3 = 6;
						continue;
					case 8:
					{
						sprừ.ᜀ(num9)[num10] = (byte)(num11 * 3 + num12 + 8 >> 4);
						num10++;
						sprừ.ᜀ(num9)[num10] = (byte)(num11 * 4 + 7 >> 4);
						num10++;
						int num13;
						num13++;
						num3 = 4;
						continue;
					}
					case 9:
					{
						int num13;
						if (num13 == 0)
						{
							num3 = 15;
							continue;
						}
						num7 = num + 1;
						num3 = 1;
						continue;
					}
					case 10:
						goto IL_01E9;
					case 11:
					{
						if (num2 >= this.ᜀ.\u1733)
						{
							num3 = 0;
							continue;
						}
						int num13 = 0;
						num3 = 3;
						continue;
					}
					case 12:
					{
						int num13;
						if (num13 >= 2)
						{
							num3 = 13;
							continue;
						}
						num6 = 0;
						num8 = 0;
						num7 = -1;
						num3 = 9;
						continue;
					}
					case 13:
						if (true)
						{
						}
						num++;
						num3 = 10;
						continue;
					case 14:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							goto IL_01E9;
						}
						break;
					case 15:
						num7 = num - 1;
						num3 = 5;
						continue;
					}
					break;
					IL_01C0:
					num3 = 12;
					continue;
					IL_01E9:
					num3 = 11;
					continue;
					IL_0217:
					num9 = num2;
					num10 = 0;
					num2++;
					num11 = (int)(A_1.ᜀ(num)[num6] * 3 + A_1.ᜀ(num7)[num8]);
					num6++;
					num8++;
					num5 = (int)(A_1.ᜀ(num)[num6] * 3 + A_1.ᜀ(num7)[num8]);
					num6++;
					num8++;
					sprừ.ᜀ(num9)[num10] = (byte)(num11 * 4 + 8 >> 4);
					num10++;
					sprừ.ᜀ(num9)[num10] = (byte)(num11 * 3 + num5 + 7 >> 4);
					num10++;
					num12 = num11;
					num11 = num5;
					num4 = A_0 - 2;
					num3 = 2;
					continue;
					IL_02D9:
					num3 = 7;
				}
			}
			return;
		}
	}

	// Token: 0x06003883 RID: 14467 RVA: 0x002DCACC File Offset: 0x002DBACC
	private void ᜁ(ref sprừ A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				sprừ sprừ = this.ᜁ[this.ᜄ];
				int num = 0;
				int num2 = 0;
				int num3 = 6;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_0093;
					case 1:
						if (num2 < this.ᜀ.\u1733)
						{
							int num4 = this.ᜅ + num;
							int num5 = 0;
							int num6 = 0;
							num3 = 0;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0057;
						default:
							if (false)
							{
							}
							num3 = 3;
							continue;
						}
						break;
					case 2:
						goto IL_0093;
					case 3:
						return;
					case 4:
						goto IL_00D9;
					case 5:
						goto IL_0057;
					case 6:
						goto IL_00D9;
					case 7:
					{
						int num6;
						if (num6 >= this.ᜀ.\u1714)
						{
							num3 = 5;
							continue;
						}
						int num4;
						byte b = A_0.ᜀ(num4)[num6];
						int num5;
						sprừ.ᜀ(num2)[num5] = b;
						num5++;
						sprừ.ᜀ(num2)[num5] = b;
						num5++;
						num6++;
						num3 = 2;
						continue;
					}
					}
					break;
					IL_0057:
					if (true)
					{
					}
					spr\u1BA7.ᜀ(sprừ, num2, sprừ, num2 + 1, 1, this.ᜀ.\u1714);
					num++;
					num2 += 2;
					num3 = 4;
					continue;
					IL_0093:
					num3 = 7;
					continue;
					IL_00D9:
					num3 = 1;
				}
			}
			return;
		}
	}

	// Token: 0x06003884 RID: 14468 RVA: 0x002DCC44 File Offset: 0x002DBC44
	private new void ᜀ(ref sprừ A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				sprừ sprừ = this.ᜁ[this.ᜄ];
				int num = (int)this.ᜉ[this.ᜄ];
				int num2 = (int)this.ᜊ[this.ᜄ];
				int num3 = 0;
				int num4 = 0;
				int num5 = 9;
				for (;;)
				{
					switch (num5)
					{
					case 0:
						goto IL_015E;
					case 1:
					{
						if (num4 >= this.ᜀ.\u1733)
						{
							num5 = 11;
							continue;
						}
						int num6 = this.ᜅ + num3;
						int num7 = 0;
						num5 = 2;
						continue;
					}
					case 2:
						goto IL_00B9;
					case 3:
					{
						int num7;
						num7++;
						num5 = 14;
						continue;
					}
					case 4:
						goto IL_018D;
					case 5:
					{
						int num7;
						if (num7 >= this.ᜀ.\u1714)
						{
							num5 = 6;
							continue;
						}
						int num6;
						byte b = A_0.ᜀ(num6)[num7];
						int num8 = 0;
						int num9 = num;
						num5 = 12;
						continue;
					}
					case 6:
						num5 = 13;
						continue;
					case 7:
					{
						int num9;
						if (num9 <= 0)
						{
							num5 = 3;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_008B;
						default:
						{
							if (true)
							{
							}
							if (false)
							{
							}
							byte b;
							int num8;
							sprừ.ᜀ(num4)[num8] = b;
							num8++;
							num9--;
							num5 = 4;
							continue;
						}
						}
						break;
					}
					case 8:
						goto IL_0107;
					case 9:
						goto IL_008B;
					case 10:
						spr\u1BA7.ᜀ(sprừ, num4, sprừ, num4 + 1, num2 - 1, this.ᜀ.\u1714);
						num5 = 8;
						continue;
					case 11:
						return;
					case 12:
						goto IL_018D;
					case 13:
						if (num2 > 1)
						{
							num5 = 10;
							continue;
						}
						goto IL_0107;
					case 14:
						goto IL_00B9;
					}
					break;
					IL_00B9:
					num5 = 5;
					continue;
					IL_0107:
					num3++;
					num4 += num2;
					num5 = 0;
					continue;
					IL_015E:
					num5 = 1;
					continue;
					IL_008B:
					goto IL_015E;
					IL_018D:
					num5 = 7;
				}
			}
			return;
		}
	}

	// Token: 0x04002A53 RID: 10835
	private new spr\u1A55 ᜀ;

	// Token: 0x04002A54 RID: 10836
	private sprừ[] ᜁ = new sprừ[10];

	// Token: 0x04002A55 RID: 10837
	private new int[] ᜂ = new int[10];

	// Token: 0x04002A56 RID: 10838
	private sprṩ.ComponentUpsampler[] ᜃ = new sprṩ.ComponentUpsampler[10];

	// Token: 0x04002A57 RID: 10839
	private int ᜄ;

	// Token: 0x04002A58 RID: 10840
	private int ᜅ;

	// Token: 0x04002A59 RID: 10841
	private int ᜆ;

	// Token: 0x04002A5A RID: 10842
	private int ᜇ;

	// Token: 0x04002A5B RID: 10843
	private int[] ᜈ = new int[10];

	// Token: 0x04002A5C RID: 10844
	private byte[] ᜉ = new byte[10];

	// Token: 0x04002A5D RID: 10845
	private byte[] ᜊ = new byte[10];

	// Token: 0x0200074E RID: 1870
	private enum ComponentUpsampler
	{
		// Token: 0x04002A5F RID: 10847
		noop_upsampler,
		// Token: 0x04002A60 RID: 10848
		fullsize_upsampler,
		// Token: 0x04002A61 RID: 10849
		h2v1_fancy_upsampler,
		// Token: 0x04002A62 RID: 10850
		h2v1_upsampler,
		// Token: 0x04002A63 RID: 10851
		h2v2_fancy_upsampler,
		// Token: 0x04002A64 RID: 10852
		h2v2_upsampler,
		// Token: 0x04002A65 RID: 10853
		int_upsampler
	}
}
