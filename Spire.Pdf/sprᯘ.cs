using System;
using System.Drawing;
using Spire.Pdf.Actions;

// Token: 0x020009FD RID: 2557
internal class sprᯘ
{
	// Token: 0x06004EB2 RID: 20146 RVA: 0x003F745C File Offset: 0x003F645C
	public sprᯘ()
	{
		this.ᜆ = (this.ᜋ = (this.ᜐ = (this.\u1715 = 1f)));
	}

	// Token: 0x06004EB3 RID: 20147 RVA: 0x003F7498 File Offset: 0x003F6498
	public sprᯘ(float A_0, float A_1, float A_2, float A_3, float A_4, float A_5, float A_6, float A_7, float A_8, float A_9, float A_10, float A_11, float A_12, float A_13, float A_14, float A_15)
	{
		this.ᜆ = A_0;
		this.ᜊ = A_1;
		this.ᜎ = A_2;
		this.\u1712 = A_3;
		this.ᜇ = A_4;
		this.ᜋ = A_5;
		this.ᜏ = A_6;
		this.\u1713 = A_7;
		this.ᜈ = A_8;
		this.ᜌ = A_9;
		this.ᜐ = A_10;
		this.\u1714 = A_11;
		this.ᜉ = A_12;
		this.ᜍ = A_13;
		this.ᜑ = A_14;
		this.\u1715 = A_15;
		this.ᜁ();
	}

	// Token: 0x06004EB4 RID: 20148 RVA: 0x003F7530 File Offset: 0x003F6530
	public static sprᯘ ᜀ(spr\u1F8E A_0, PointF A_1)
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
		float num = A_1.X + A_0.ᜁ();
		float num2 = A_1.Y + A_0.ᜀ();
		float num3 = 1f / A_0.ᜃ();
		return new sprᯘ(1f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, num * num3, num2 * num3, 0f, num3, 0f, 0f, 0f, 1f);
	}

	// Token: 0x06004EB5 RID: 20149 RVA: 0x003F75E4 File Offset: 0x003F65E4
	public static sprᯘ ᜂ(float A_0)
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
		float num = (float)(3.141592653589793 - spr\u2109.ᜄ((double)A_0));
		float num2 = (float)Math.Cos((double)num) / 2f;
		float num3 = (float)Math.Sin((double)num) / 2f;
		return new sprᯘ(1f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, num2, num3, 0f, 0f, 0f, 0f, 0f, 1f);
	}

	// Token: 0x06004EB6 RID: 20150 RVA: 0x003F76A0 File Offset: 0x003F66A0
	public void ᜀ(float A_0, float A_1, float A_2)
	{
		if ((this.\u1716 & 1) == 1)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_002D;
				}
			}
			IL_002D:
			if (false)
			{
			}
			if (true)
			{
			}
			this.ᜉ += A_0;
			this.ᜍ += A_1;
			this.ᜑ += A_2;
			return;
		}
		this.ᜉ = A_0;
		this.ᜍ = A_1;
		this.ᜑ = A_2;
		this.\u1716 |= 1;
	}

	// Token: 0x06004EB7 RID: 20151 RVA: 0x003F7738 File Offset: 0x003F6738
	public void ᜀ(float A_0, float A_1)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0044;
				default:
					goto IL_0069;
				}
				break;
			case 2:
				if (true)
				{
				}
				this.ᜀ(A_1);
				num = 3;
				continue;
			case 3:
				goto IL_0071;
			case 4:
				goto IL_0044;
			case 5:
				if (A_0 != 0f)
				{
					num = 4;
					continue;
				}
				return;
			}
			if (A_1 != 0f)
			{
				num = 2;
				continue;
			}
			goto IL_0071;
			IL_0044:
			this.ᜁ(A_0);
			num = 0;
			continue;
			IL_0071:
			num = 5;
		}
		IL_0069:
		if (false)
		{
		}
	}

	// Token: 0x06004EB8 RID: 20152 RVA: 0x003F77EC File Offset: 0x003F67EC
	private void ᜁ(float A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				double num = spr\u2109.ᜄ((double)A_0);
				double num2 = Math.Sin(num);
				double num3 = Math.Cos(num);
				int num4 = 2;
				for (;;)
				{
					switch (num4)
					{
					case 0:
					{
						if (true)
						{
						}
						float num5 = this.ᜊ;
						float num6 = this.ᜎ;
						this.ᜊ = (float)(num3 * (double)num5 - num2 * (double)num6);
						this.ᜎ = (float)(num2 * (double)num5 + num3 * (double)num6);
						num5 = this.ᜋ;
						num6 = this.ᜏ;
						this.ᜋ = (float)(num3 * (double)num5 - num2 * (double)num6);
						this.ᜏ = (float)(num2 * (double)num5 + num3 * (double)num6);
						num5 = this.ᜌ;
						num6 = this.ᜐ;
						this.ᜌ = (float)(num3 * (double)num5 - num2 * (double)num6);
						this.ᜐ = (float)(num2 * (double)num5 + num3 * (double)num6);
						num5 = this.ᜍ;
						num6 = this.ᜑ;
						this.ᜍ = (float)(num3 * (double)num5 - num2 * (double)num6);
						this.ᜑ = (float)(num2 * (double)num5 + num3 * (double)num6);
						this.ᜁ();
						num4 = 1;
						continue;
					}
					case 1:
						return;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							if (num3 != 1.0)
							{
								num4 = 0;
								continue;
							}
							return;
						}
						break;
					}
					break;
				}
			}
			return;
		}
	}

	// Token: 0x06004EB9 RID: 20153 RVA: 0x003F795C File Offset: 0x003F695C
	private void ᜀ(float A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				double num = spr\u2109.ᜄ((double)A_0);
				double num2 = Math.Sin(num);
				double num3 = Math.Cos(num);
				if (true)
				{
				}
				int num4 = 0;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							if (num3 != 1.0)
							{
								num4 = 1;
								continue;
							}
							return;
						}
						break;
					case 1:
					{
						float num5 = this.ᜆ;
						float num6 = this.ᜎ;
						this.ᜆ = (float)(num3 * (double)num5 + num2 * (double)num6);
						this.ᜎ = (float)(-(float)num2 * (double)num5 + num3 * (double)num6);
						num5 = this.ᜇ;
						num6 = this.ᜏ;
						this.ᜇ = (float)(num3 * (double)num5 + num2 * (double)num6);
						this.ᜏ = (float)(-(float)num2 * (double)num5 + num3 * (double)num6);
						num5 = this.ᜈ;
						num6 = this.ᜐ;
						this.ᜈ = (float)(num3 * (double)num5 + num2 * (double)num6);
						this.ᜐ = (float)(-(float)num2 * (double)num5 + num3 * (double)num6);
						num5 = this.ᜉ;
						num6 = this.ᜑ;
						this.ᜉ = (float)(num3 * (double)num5 + num2 * (double)num6);
						this.ᜑ = (float)(-(float)num2 * (double)num5 + num3 * (double)num6);
						this.ᜁ();
						num4 = 2;
						continue;
					}
					case 2:
						return;
					}
					break;
				}
			}
			return;
		}
	}

	// Token: 0x06004EBA RID: 20154 RVA: 0x003F7AD0 File Offset: 0x003F6AD0
	public void ᜀ(spr\u1F8E[] A_0, int A_1, int A_2)
	{
		for (;;)
		{
			IL_0024:
			int num = A_1 + A_2;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_008B:
				goto IL_009E;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				num2 = 1;
				break;
			}
			for (;;)
			{
				IL_0002:
				int num3;
				switch (num2)
				{
				case 0:
					goto IL_008B;
				case 1:
					if (num > A_0.Length)
					{
						num2 = 6;
						continue;
					}
					goto IL_007E;
				case 2:
					if (num3 >= num)
					{
						num2 = 5;
						continue;
					}
					A_0[num3] = this.ᜀ(A_0[num3]);
					num3++;
					num2 = 4;
					continue;
				case 3:
					goto IL_007E;
				case 4:
					goto IL_007C;
				case 5:
					return;
				case 6:
					num = A_0.Length;
					num2 = 3;
					continue;
				}
				goto IL_0024;
				IL_007E:
				num3 = A_1;
				num2 = 0;
			}
			IL_007C:
			IL_009E:
			num2 = 2;
			goto IL_0002;
		}
	}

	// Token: 0x06004EBB RID: 20155 RVA: 0x003F7BA4 File Offset: 0x003F6BA4
	public spr\u1F8E ᜀ(spr\u1F8E A_0)
	{
		switch (0)
		{
		default:
		{
			spr\u1F8E spr_u1F8E;
			float num8;
			for (;;)
			{
				spr_u1F8E = new spr\u1F8E(A_0.ᜁ(), A_0.ᜀ(), A_0.ᜃ());
				int num = this.\u1716;
				float num2 = spr_u1F8E.ᜁ();
				float num3 = spr_u1F8E.ᜀ();
				float num4 = spr_u1F8E.ᜃ();
				int num5 = 12;
				for (;;)
				{
					float num6;
					switch (num5)
					{
					case 0:
						num6 = num2 * this.\u1712 + num3 * this.\u1713 + num4 * this.\u1714 + this.\u1715;
						goto IL_021C;
					case 1:
						goto IL_01D6;
					case 2:
						goto IL_0302;
					case 3:
						num5 = 0;
						continue;
					case 4:
						goto IL_029A;
					case 5:
					{
						int num7;
						switch (num7)
						{
						case 0:
							goto IL_0400;
						case 1:
							spr_u1F8E = new spr\u1F8E(num2 + this.ᜉ, num3 + this.ᜍ, num4 + this.ᜑ);
							num5 = 10;
							continue;
						case 2:
							spr_u1F8E = new spr\u1F8E(num2 * this.ᜆ, num3 * this.ᜋ, num4 * this.ᜐ);
							num5 = 1;
							continue;
						case 3:
							spr_u1F8E = new spr\u1F8E(num2 * this.ᜆ + this.ᜉ, num3 * this.ᜋ + this.ᜍ, num4 * this.ᜐ + this.ᜑ);
							num5 = 14;
							continue;
						case 4:
							spr_u1F8E = new spr\u1F8E(num3 * this.ᜇ + num4 * this.ᜈ, num2 * this.ᜊ + num4 * this.ᜌ, num2 * this.ᜎ + num3 * this.ᜏ);
							num5 = 7;
							continue;
						case 5:
							spr_u1F8E = new spr\u1F8E(num3 * this.ᜇ + num4 * this.ᜈ + this.ᜉ, num2 * this.ᜊ + num4 * this.ᜌ + this.ᜍ, num2 * this.ᜎ + num3 * this.ᜏ + this.ᜑ);
							num5 = 11;
							continue;
						case 6:
							spr_u1F8E = new spr\u1F8E(num2 * this.ᜆ + num3 * this.ᜇ + num4 * this.ᜈ, num2 * this.ᜊ + num3 * this.ᜋ + num4 * this.ᜌ, num2 * this.ᜎ + num3 * this.ᜏ + num4 * this.ᜐ);
							num5 = 2;
							continue;
						case 7:
							spr_u1F8E = new spr\u1F8E(num2 * this.ᜆ + num3 * this.ᜇ + num4 * this.ᜈ + this.ᜉ, num2 * this.ᜊ + num3 * this.ᜋ + num4 * this.ᜌ + this.ᜍ, num2 * this.ᜎ + num3 * this.ᜏ + num4 * this.ᜐ + this.ᜑ);
							num5 = 6;
							continue;
						default:
							num5 = 16;
							continue;
						}
						break;
					}
					case 6:
						goto IL_015E;
					case 7:
						goto IL_03FE;
					case 8:
						goto IL_0242;
					case 9:
						num6 = 1f;
						goto IL_021C;
					case 10:
						goto IL_0217;
					case 11:
						goto IL_03B2;
					case 12:
						if ((num & 24) != 0)
						{
							num5 = 3;
							continue;
						}
						num5 = 9;
						continue;
					case 13:
					{
						if (num8 == 0f)
						{
							num5 = 8;
							continue;
						}
						num &= 7;
						int num7 = num;
						num5 = 5;
						continue;
					}
					case 14:
						goto IL_0351;
					case 15:
						this.ᜀ();
						num5 = 4;
						continue;
					case 16:
						num5 = 15;
						continue;
					}
					break;
					IL_021C:
					num8 = num6;
					num5 = 13;
				}
			}
			IL_015E:
			IL_01D6:
			IL_0217:
			goto IL_0400;
			IL_0242:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
			{
				IL_0400:
				spr\u1F8E spr_u1F8E2 = spr_u1F8E;
				spr_u1F8E2.ᜁ(spr_u1F8E2.ᜁ() / num8);
				spr\u1F8E spr_u1F8E3 = spr_u1F8E;
				spr_u1F8E3.ᜀ(spr_u1F8E3.ᜀ() / num8);
				spr\u1F8E spr_u1F8E4 = spr_u1F8E;
				spr_u1F8E4.ᜂ(spr_u1F8E4.ᜃ() / num8);
				return spr_u1F8E;
			}
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				float num2;
				float num3;
				float num4;
				return new spr\u1F8E(num2, num3, num4);
			}
			}
			IL_029A:
			IL_0302:
			IL_0351:
			IL_03B2:
			IL_03FE:
			goto IL_0400;
		}
		}
	}

	// Token: 0x06004EBC RID: 20156 RVA: 0x003F7FE0 File Offset: 0x003F6FE0
	public void ᜀ(spr\u1F8E[] A_0)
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
		this.ᜀ(A_0, 0, A_0.Length);
	}

	// Token: 0x06004EBD RID: 20157 RVA: 0x003F8028 File Offset: 0x003F7028
	public void ᜀ(sprᯘ A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 2;
			float num6;
			float num7;
			float num8;
			float num10;
			float num11;
			float num12;
			float num14;
			float num15;
			float num16;
			float u;
			float u2;
			float u3;
			int u5;
			for (;;)
			{
				float num9;
				float num13;
				float num17;
				float u4;
				int num18;
				int num19;
				switch (num)
				{
				case 0:
				{
					float num2 = this.ᜉ;
					float num3 = this.ᜍ;
					float num4 = this.ᜑ;
					float num5 = this.\u1715;
					this.ᜉ = num2 * num6 + num3 * num7 + num4 * num8 + num5 * num9;
					this.ᜍ = num2 * num10 + num3 * num11 + num4 * num12 + num5 * num13;
					this.ᜑ = num2 * num14 + num3 * num15 + num4 * num16 + num5 * num17;
					this.\u1715 = num2 * u + num3 * u2 + num4 * u3 + num5 * u4;
					num = 16;
					continue;
				}
				case 1:
					goto IL_03FB;
				case 3:
					return;
				case 4:
					goto IL_09C6;
				case 5:
					goto IL_07AF;
				case 6:
					switch (num18)
					{
					case 0:
						goto IL_0650;
					case 1:
					case 3:
					case 5:
						goto IL_05F7;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0829;
						default:
						{
							if (false)
							{
							}
							float num2 = this.ᜆ;
							this.ᜆ = num2 * num6;
							this.ᜊ = num2 * num10;
							this.ᜎ = num2 * num14;
							this.\u1712 = num2 * u;
							num2 = this.ᜋ;
							this.ᜇ = num2 * num7;
							this.ᜋ = num2 * num11;
							this.ᜏ = num2 * num15;
							this.\u1713 = num2 * u2;
							num2 = this.ᜐ;
							this.ᜈ = num2 * num8;
							this.ᜌ = num2 * num12;
							this.ᜐ = num2 * num16;
							this.\u1714 = num2 * u3;
							num = 1;
							continue;
						}
						}
						break;
					case 4:
					{
						float num3 = this.ᜊ;
						float num4 = this.ᜎ;
						this.ᜆ = num3 * num7 + num4 * num8;
						this.ᜊ = num3 * num11 + num4 * num12;
						this.ᜎ = num3 * num15 + num4 * num16;
						this.\u1712 = num3 * u2 + num4 * u3;
						float num2 = this.ᜇ;
						num4 = this.ᜏ;
						this.ᜇ = num2 * num6 + num4 * num8;
						this.ᜋ = num2 * num10 + num4 * num12;
						this.ᜏ = num2 * num14 + num4 * num16;
						this.\u1713 = num2 * u + num4 * u3;
						num2 = this.ᜈ;
						num3 = this.ᜌ;
						this.ᜈ = num2 * num6 + num3 * num7;
						this.ᜌ = num2 * num10 + num3 * num11;
						this.ᜐ = num2 * num14 + num3 * num15;
						this.\u1714 = num2 * u + num3 * u2;
						num = 13;
						continue;
					}
					case 6:
					{
						float num2 = this.ᜆ;
						float num3 = this.ᜊ;
						float num4 = this.ᜎ;
						this.ᜆ = num2 * num6 + num3 * num7 + num4 * num8;
						this.ᜊ = num2 * num10 + num3 * num11 + num4 * num12;
						this.ᜎ = num2 * num14 + num3 * num15 + num4 * num16;
						this.\u1712 = num2 * u + num3 * u2 + num4 * u3;
						num2 = this.ᜇ;
						num3 = this.ᜋ;
						num4 = this.ᜏ;
						this.ᜇ = num2 * num6 + num3 * num7 + num4 * num8;
						this.ᜋ = num2 * num10 + num3 * num11 + num4 * num12;
						this.ᜏ = num2 * num14 + num3 * num15 + num4 * num16;
						this.\u1713 = num2 * u + num3 * u2 + num4 * u3;
						num2 = this.ᜈ;
						num3 = this.ᜌ;
						num4 = this.ᜐ;
						this.ᜈ = num2 * num6 + num3 * num7 + num4 * num8;
						this.ᜌ = num2 * num10 + num3 * num11 + num4 * num12;
						this.ᜐ = num2 * num14 + num3 * num15 + num4 * num16;
						this.\u1714 = num2 * u + num3 * u2 + num4 * u3;
						num = 9;
						continue;
					}
					default:
						if (true)
						{
						}
						num = 17;
						continue;
					}
					break;
				case 7:
					if ((num19 & 17) != 0)
					{
						num = 0;
						continue;
					}
					this.ᜉ = num9;
					this.ᜍ = num13;
					this.ᜑ = num17;
					this.\u1715 = u4;
					num = 5;
					continue;
				case 8:
					goto IL_05F7;
				case 9:
					goto IL_02A6;
				case 10:
					num = 8;
					continue;
				case 11:
					goto IL_07AA;
				case 12:
					switch (num18)
					{
					case 10:
					{
						float num2 = this.ᜆ;
						float num5 = this.\u1712;
						this.ᜆ = num2 * num6 + num5 * num9;
						this.ᜊ = num2 * num10 + num5 * num13;
						this.ᜎ = num2 * num14 + num5 * num17;
						this.\u1712 = num2 * u + num5 * u4;
						num2 = this.ᜋ;
						num5 = this.\u1713;
						this.ᜇ = num2 * num7 + num5 * num9;
						this.ᜋ = num2 * num11 + num5 * num13;
						this.ᜏ = num2 * num15 + num5 * num17;
						this.\u1713 = num2 * u2 + num5 * u4;
						num2 = this.ᜐ;
						num5 = this.\u1714;
						this.ᜈ = num2 * num8 + num5 * num9;
						this.ᜌ = num2 * num12 + num5 * num13;
						this.ᜐ = num2 * num16 + num5 * num17;
						this.\u1714 = num2 * u3 + num5 * u4;
						num = 11;
						continue;
					}
					case 11:
					case 13:
						goto IL_05F7;
					case 12:
					{
						float num3 = this.ᜊ;
						float num4 = this.ᜎ;
						float num5 = this.\u1712;
						this.ᜆ = num3 * num7 + num4 * num8 + num5 * num9;
						this.ᜊ = num3 * num11 + num4 * num12 + num5 * num13;
						this.ᜎ = num3 * num15 + num4 * num16 + num5 * num17;
						this.\u1712 = num3 * u2 + num4 * u3 + num5 * u4;
						float num2 = this.ᜇ;
						num4 = this.ᜏ;
						num5 = this.\u1713;
						this.ᜇ = num2 * num6 + num4 * num8 + num5 * num9;
						this.ᜋ = num2 * num10 + num4 * num12 + num5 * num13;
						this.ᜏ = num2 * num14 + num4 * num16 + num5 * num17;
						this.\u1713 = num2 * u + num4 * u3 + num5 * u4;
						num2 = this.ᜈ;
						num3 = this.ᜌ;
						num5 = this.\u1714;
						this.ᜈ = num2 * num6 + num3 * num7 + num5 * num9;
						this.ᜌ = num2 * num10 + num3 * num11 + num5 * num13;
						this.ᜐ = num2 * num14 + num3 * num15 + num5 * num17;
						this.\u1714 = num2 * u + num3 * u2 + num5 * u4;
						num = 15;
						continue;
					}
					case 14:
					{
						float num2 = this.ᜆ;
						float num3 = this.ᜊ;
						float num4 = this.ᜎ;
						float num5 = this.\u1712;
						this.ᜆ = num2 * num6 + num3 * num7 + num4 * num8 + num5 * num9;
						this.ᜊ = num2 * num10 + num3 * num11 + num4 * num12 + num5 * num13;
						this.ᜎ = num2 * num14 + num3 * num15 + num4 * num16 + num5 * num17;
						this.\u1712 = num2 * u + num3 * u2 + num4 * u3 + num5 * u4;
						num2 = this.ᜇ;
						num3 = this.ᜋ;
						num4 = this.ᜏ;
						num5 = this.\u1713;
						this.ᜇ = num2 * num6 + num3 * num7 + num4 * num8 + num5 * num9;
						this.ᜋ = num2 * num10 + num3 * num11 + num4 * num12 + num5 * num13;
						this.ᜏ = num2 * num14 + num3 * num15 + num4 * num16 + num5 * num17;
						this.\u1713 = num2 * u + num3 * u2 + num4 * u3 + num5 * u4;
						num2 = this.ᜈ;
						num3 = this.ᜌ;
						num4 = this.ᜐ;
						num5 = this.\u1714;
						this.ᜈ = num2 * num6 + num3 * num7 + num4 * num8 + num5 * num9;
						this.ᜌ = num2 * num10 + num3 * num11 + num4 * num12 + num5 * num13;
						this.ᜐ = num2 * num14 + num3 * num15 + num4 * num16 + num5 * num17;
						this.\u1714 = num2 * u + num3 * u2 + num4 * u3 + num5 * u4;
						num = 4;
						continue;
					}
					}
					goto IL_0829;
				case 13:
					goto IL_0166;
				case 14:
					goto IL_0609;
				case 15:
					goto IL_05F2;
				case 16:
					goto IL_07AF;
				case 17:
					num = 12;
					continue;
				}
				if (A_0 == null)
				{
					num = 3;
					continue;
				}
				num19 = this.\u1716;
				u5 = A_0.\u1716;
				num6 = A_0.ᜆ;
				num7 = A_0.ᜇ;
				num8 = A_0.ᜈ;
				num9 = A_0.ᜉ;
				num10 = A_0.ᜊ;
				num11 = A_0.ᜋ;
				num12 = A_0.ᜌ;
				num13 = A_0.ᜍ;
				num14 = A_0.ᜎ;
				num15 = A_0.ᜏ;
				num16 = A_0.ᜐ;
				num17 = A_0.ᜑ;
				u = A_0.\u1712;
				u2 = A_0.\u1713;
				u3 = A_0.\u1714;
				u4 = A_0.\u1715;
				num = 7;
				continue;
				IL_05F7:
				this.ᜀ();
				num = 14;
				continue;
				IL_07AF:
				num19 &= 6;
				num18 = num19;
				num = 6;
				continue;
				IL_0829:
				num = 10;
			}
			return;
			IL_0166:
			IL_02A6:
			IL_03FB:
			IL_05F2:
			IL_0609:
			goto IL_09CB;
			IL_0650:
			this.ᜆ = num6;
			this.ᜊ = num10;
			this.ᜎ = num14;
			this.\u1712 = u;
			this.ᜇ = num7;
			this.ᜋ = num11;
			this.ᜏ = num15;
			this.\u1713 = u2;
			this.ᜈ = num8;
			this.ᜌ = num12;
			this.ᜐ = num16;
			this.\u1714 = u3;
			this.\u1716 |= u5;
			return;
			IL_07AA:
			IL_09C6:
			IL_09CB:
			this.ᜁ();
			return;
		}
		}
	}

	// Token: 0x06004EBE RID: 20158 RVA: 0x003F8A08 File Offset: 0x003F7A08
	public sprᯘ ᜂ()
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
		return new sprᯘ(this.ᜆ, this.ᜊ, this.ᜎ, this.\u1712, this.ᜇ, this.ᜋ, this.ᜏ, this.\u1713, this.ᜈ, this.ᜌ, this.ᜐ, this.\u1714, this.ᜉ, this.ᜍ, this.ᜑ, this.\u1715)
		{
			\u1716 = this.\u1716
		};
	}

	// Token: 0x06004EBF RID: 20159 RVA: 0x003F8AB8 File Offset: 0x003F7AB8
	private void ᜁ()
	{
		for (;;)
		{
			this.\u1716 = 0;
			int num = 10;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 21;
					continue;
				case 1:
					return;
				case 2:
					goto IL_01DE;
				case 3:
					if (this.ᜐ == 0f)
					{
						num = 14;
						continue;
					}
					goto IL_0496;
				case 4:
					num = 44;
					continue;
				case 5:
					goto IL_0287;
				case 6:
					if (this.\u1716 == 0)
					{
						num = 29;
						continue;
					}
					return;
				case 7:
					goto IL_03D3;
				case 8:
					goto IL_0198;
				case 9:
					if (this.\u1714 != 0f)
					{
						num = 42;
						continue;
					}
					goto IL_0440;
				case 10:
					if (this.ᜉ == 0f)
					{
						num = 31;
						continue;
					}
					goto IL_0198;
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_03D3;
					}
					if (false)
					{
					}
					num = 38;
					continue;
				case 12:
					if (this.\u1712 == 0f)
					{
						num = 11;
						continue;
					}
					goto IL_0234;
				case 13:
					num = 30;
					continue;
				case 14:
					this.\u1716 |= 4;
					num = 33;
					continue;
				case 15:
					this.\u1716 |= 16;
					num = 5;
					continue;
				case 16:
					if (this.ᜎ == 0f)
					{
						if (true)
						{
						}
						num = 37;
						continue;
					}
					goto IL_03A0;
				case 17:
					if (this.ᜋ == 0f)
					{
						num = 46;
						continue;
					}
					goto IL_0496;
				case 18:
					num = 45;
					continue;
				case 19:
					if (this.ᜇ == 0f)
					{
						num = 40;
						continue;
					}
					goto IL_03A0;
				case 20:
					num = 9;
					continue;
				case 21:
					if (this.ᜌ == 0f)
					{
						num = 28;
						continue;
					}
					goto IL_03A0;
				case 22:
					if (this.ᜆ == 0f)
					{
						num = 26;
						continue;
					}
					goto IL_0496;
				case 23:
					goto IL_0440;
				case 24:
					if (this.ᜈ == 0f)
					{
						num = 39;
						continue;
					}
					goto IL_03A0;
				case 25:
					goto IL_00F9;
				case 26:
					num = 17;
					continue;
				case 27:
					if (this.ᜆ == 1f)
					{
						num = 4;
						continue;
					}
					goto IL_00F9;
				case 28:
					num = 16;
					continue;
				case 29:
					this.\u1716 = 0;
					num = 1;
					continue;
				case 30:
					if (this.ᜑ != 0f)
					{
						num = 8;
						continue;
					}
					goto IL_0308;
				case 31:
					num = 36;
					continue;
				case 32:
					num = 27;
					continue;
				case 33:
					goto IL_01DE;
				case 34:
					goto IL_01DE;
				case 35:
					if (this.ᜏ == 0f)
					{
						num = 32;
						continue;
					}
					goto IL_03A0;
				case 36:
					if (this.ᜍ == 0f)
					{
						num = 13;
						continue;
					}
					goto IL_0198;
				case 37:
					num = 35;
					continue;
				case 38:
					if (this.\u1713 == 0f)
					{
						num = 20;
						continue;
					}
					goto IL_0234;
				case 39:
					num = 7;
					continue;
				case 40:
					num = 24;
					continue;
				case 41:
					goto IL_0308;
				case 42:
					goto IL_0234;
				case 43:
					if (this.\u1715 != 1f)
					{
						num = 15;
						continue;
					}
					goto IL_0287;
				case 44:
					if (this.ᜋ == 1f)
					{
						num = 18;
						continue;
					}
					goto IL_00F9;
				case 45:
					if (this.ᜐ != 1f)
					{
						num = 25;
						continue;
					}
					goto IL_01DE;
				case 46:
					num = 3;
					continue;
				}
				break;
				IL_00F9:
				this.\u1716 |= 2;
				num = 2;
				continue;
				IL_0198:
				this.\u1716 |= 1;
				num = 41;
				continue;
				IL_01DE:
				num = 6;
				continue;
				IL_0234:
				this.\u1716 |= 8;
				num = 23;
				continue;
				IL_0287:
				num = 19;
				continue;
				IL_0308:
				num = 12;
				continue;
				IL_03A0:
				num = 22;
				continue;
				IL_03D3:
				if (this.ᜊ == 0f)
				{
					num = 0;
					continue;
				}
				goto IL_03A0;
				IL_0440:
				num = 43;
				continue;
				IL_0496:
				this.\u1716 |= 6;
				num = 34;
			}
		}
	}

	// Token: 0x06004EC0 RID: 20160 RVA: 0x003F8FD0 File Offset: 0x003F7FD0
	public void ᜃ()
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
		this.ᜆ = (this.ᜋ = (this.ᜐ = (this.\u1715 = 1f)));
		this.ᜇ = (this.ᜈ = (this.ᜉ = (this.ᜊ = (this.ᜌ = (this.ᜍ = (this.ᜎ = (this.ᜏ = (this.ᜑ = (this.\u1712 = (this.\u1713 = (this.\u1714 = 0f)))))))))));
		this.\u1716 = 0;
	}

	// Token: 0x06004EC1 RID: 20161 RVA: 0x003F90BC File Offset: 0x003F80BC
	private void ᜀ()
	{
		int num = 3;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		throw new ExecutionEngineException(PdfNamedAction.b("\uec80\uea82\uf684\uf486\ue088\ue58a\uea8c꾎\uf290\uf292\ue694\uf296릘\uf29a\uf39c뾞햠톢쒤즦\udaa8춪슬\uddae\udcb0鎲운쎶\ud8b8쾺\ud8bc龾닀듂계돆\uaac8ꏊ", num));
	}

	// Token: 0x0400388F RID: 14479
	private const int ᜀ = 0;

	// Token: 0x04003890 RID: 14480
	private const int ᜁ = 1;

	// Token: 0x04003891 RID: 14481
	private const int ᜂ = 2;

	// Token: 0x04003892 RID: 14482
	private const int ᜃ = 4;

	// Token: 0x04003893 RID: 14483
	private const int ᜄ = 8;

	// Token: 0x04003894 RID: 14484
	private const int ᜅ = 16;

	// Token: 0x04003895 RID: 14485
	private float ᜆ;

	// Token: 0x04003896 RID: 14486
	private float ᜇ;

	// Token: 0x04003897 RID: 14487
	private float ᜈ;

	// Token: 0x04003898 RID: 14488
	private float ᜉ;

	// Token: 0x04003899 RID: 14489
	private float ᜊ;

	// Token: 0x0400389A RID: 14490
	private float ᜋ;

	// Token: 0x0400389B RID: 14491
	private float ᜌ;

	// Token: 0x0400389C RID: 14492
	private float ᜍ;

	// Token: 0x0400389D RID: 14493
	private float ᜎ;

	// Token: 0x0400389E RID: 14494
	private float ᜏ;

	// Token: 0x0400389F RID: 14495
	private float ᜐ;

	// Token: 0x040038A0 RID: 14496
	private float ᜑ;

	// Token: 0x040038A1 RID: 14497
	private float \u1712;

	// Token: 0x040038A2 RID: 14498
	private float \u1713;

	// Token: 0x040038A3 RID: 14499
	private float \u1714;

	// Token: 0x040038A4 RID: 14500
	private float \u1715;

	// Token: 0x040038A5 RID: 14501
	private int \u1716;
}
