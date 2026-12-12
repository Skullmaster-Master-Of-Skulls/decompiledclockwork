using System;
using System.Drawing;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts.Renderers;

// Token: 0x02000ADE RID: 2782
internal class sprន : spr\u23EF
{
	// Token: 0x06005731 RID: 22321 RVA: 0x0045BEBC File Offset: 0x0045AEBC
	internal sprន(spr\u25BE A_0, spr\u25BE A_1, sprᝨ A_2, RectangleF A_3, bool A_4)
		: base(A_0, A_1, A_2, A_3)
	{
		base.ᜂ(A_4);
	}

	// Token: 0x06005732 RID: 22322 RVA: 0x0045BEDC File Offset: 0x0045AEDC
	public virtual DmlChartPlaneType ᜌ()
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
		return DmlChartPlaneType.Polar;
	}

	// Token: 0x06005733 RID: 22323 RVA: 0x0045BF18 File Offset: 0x0045AF18
	internal float ᜎ()
	{
		while (base.ᜢ() <= base.ᜤ())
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
				return base.ᜢ() / 2f;
			}
		}
		return base.ᜤ() / 2f;
	}

	// Token: 0x06005734 RID: 22324 RVA: 0x0045BF7C File Offset: 0x0045AF7C
	private new float ᜋ()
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
		return this.ᜎ() / (float)(this.ᜇ.\u171C().Length - 1);
	}

	// Token: 0x06005735 RID: 22325 RVA: 0x0045BFD0 File Offset: 0x0045AFD0
	private new int ᜈ()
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
		return spr\u1806.ᜀ(this.ᜋ(), this.ᜇ.\u1734(), this.ᜂ);
	}

	// Token: 0x06005736 RID: 22326 RVA: 0x0045C028 File Offset: 0x0045B028
	private new float ᜇ()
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
		return this.ᜎ() / this.ᜇ.\u1718();
	}

	// Token: 0x06005737 RID: 22327 RVA: 0x0045C078 File Offset: 0x0045B078
	private new float ᜆ()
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
		return 360f / this.ᜀ.\u1718();
	}

	// Token: 0x06005738 RID: 22328 RVA: 0x0045C0C4 File Offset: 0x0045B0C4
	public virtual PointF ᜁ(float A_0, float A_1)
	{
		int num = 0;
		float num3;
		for (;;)
		{
			IL_000A:
			float num2;
			switch (num)
			{
			case 1:
				goto IL_005C;
			case 2:
				num2 = A_1;
				goto IL_0080;
			case 3:
				num = 2;
				continue;
			case 4:
				num2 = A_0;
				goto IL_0080;
			case 5:
				while (!this.ᜈ)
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
						num = 6;
						goto IL_000A;
					}
				}
				num = 7;
				continue;
			case 6:
				if (true)
				{
				}
				num = 1;
				continue;
			case 7:
				goto IL_0067;
			}
			if (!this.ᜈ)
			{
				num = 3;
				continue;
			}
			num = 4;
			continue;
			IL_0080:
			num3 = num2;
			num = 5;
		}
		IL_005C:
		float num4 = A_0;
		goto IL_00BA;
		IL_0067:
		num4 = A_1;
		IL_00BA:
		float num5 = num4;
		return this.ᜀ(num3, num5);
	}

	// Token: 0x06005739 RID: 22329 RVA: 0x0045C194 File Offset: 0x0045B194
	private new PointF ᜀ(float A_0, float A_1)
	{
		for (;;)
		{
			A_0 -= this.ᜀ.ᜋ();
			A_1 -= this.ᜇ.ᜋ();
			if (!spr\u2109.ᜀ((double)A_1))
			{
				goto IL_005E;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0049;
			}
		}
		IL_0049:
		if (true)
		{
		}
		if (false)
		{
		}
		return this.ᜉ();
		IL_005E:
		float num = A_0 * this.ᜆ();
		float num2 = A_1 * this.ᜇ();
		PointF pointF = this.ᜉ();
		RectangleF rectangleF = new RectangleF(pointF.X - num2, pointF.Y - num2, num2 * 2f, num2 * 2f);
		spr\u220E spr_u220E = new spr\u220E(rectangleF, -90.0, (double)num);
		return spr_u220E.ᜀ();
	}

	// Token: 0x0600573A RID: 22330 RVA: 0x0045C25C File Offset: 0x0045B25C
	public virtual PointF ᜍ()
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
		return new PointF(this.ᜏ + base.ᜢ() / 2f, this.\u1712 + base.ᜤ() / 2f);
	}

	// Token: 0x0600573B RID: 22331 RVA: 0x0045C2C4 File Offset: 0x0045B2C4
	protected override void ᜀ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				PointF pointF = this.ᜉ();
				sprᡯ[] array = this.ᜀ.\u171C();
				int num = 0;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A1;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							goto IL_0048;
						}
						break;
					case 1:
					{
						if (num >= array.Length)
						{
							num2 = 3;
							continue;
						}
						sprᡯ sprᡯ = array[num];
						PointF pointF2 = this.ᜀ(sprᡯ.ᜀ(), this.ᜇ.\u171B());
						base.ᜀ(pointF, pointF2, this.ᜇ.ᜊ());
						base.ᜁ(sprᡯ, false);
						num++;
						goto IL_00A1;
					}
					case 2:
						goto IL_0048;
					case 3:
						return;
					}
					break;
					IL_0048:
					num2 = 1;
					continue;
					IL_00A1:
					num2 = 0;
				}
			}
			return;
		}
	}

	// Token: 0x0600573C RID: 22332 RVA: 0x0045C3B4 File Offset: 0x0045B3B4
	protected override void ᜄ()
	{
		for (;;)
		{
			int num = 0;
			int num2 = 1;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					return;
				case 1:
					goto IL_00AF;
				case 2:
					IL_006A:
					goto IL_00AF;
				case 3:
					goto IL_0038;
				case 4:
					if (num % this.ᜈ() == 0)
					{
						num2 = 6;
						continue;
					}
					goto IL_0038;
				case 5:
					if (num >= this.ᜇ.\u171C().Length)
					{
						num2 = 0;
						continue;
					}
					num2 = 4;
					continue;
				case 6:
					base.ᜁ(this.ᜇ.\u171C()[num], true);
					num2 = 3;
					continue;
				}
				break;
				IL_0038:
				num++;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006A;
				}
				if (false)
				{
				}
				num2 = 2;
				continue;
				IL_00AF:
				num2 = 5;
			}
		}
	}

	// Token: 0x0600573D RID: 22333 RVA: 0x0045C498 File Offset: 0x0045B498
	protected override void ᜀ(sprᡯ A_0, bool A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 23;
			PointF pointF;
			sprᨏ sprᨏ;
			for (;;)
			{
				spr\u25BE spr_u25BE;
				PointF pointF2;
				float num3;
				float num4;
				switch (num)
				{
				case 0:
					spr_u25BE = this.ᜀ;
					goto IL_02D8;
				case 1:
				{
					float num2;
					if (num2 > 180f)
					{
						num = 13;
						continue;
					}
					goto IL_0495;
				}
				case 2:
					goto IL_033B;
				case 3:
				{
					float num2;
					if (num2 > 0f)
					{
						num = 7;
						continue;
					}
					goto IL_0153;
				}
				case 4:
					num = 26;
					continue;
				case 5:
					pointF = new PointF(pointF2.X + this.ᜃ, pointF2.Y - sprᨏ.ᜁ().Height / 2f);
					num = 2;
					continue;
				case 6:
					pointF = new PointF(pointF2.X - sprᨏ.ᜁ().Width - this.ᜃ, pointF2.Y - sprᨏ.ᜁ().Height / 2f);
					num = 11;
					continue;
				case 7:
					num = 15;
					continue;
				case 8:
					pointF = new PointF(pointF2.X - sprᨏ.ᜁ().Width / 2f, pointF2.Y + this.ᜃ);
					num = 20;
					continue;
				case 9:
				{
					float num2;
					if (num2 < 360f)
					{
						num = 6;
						continue;
					}
					goto IL_0495;
				}
				case 10:
					num = 22;
					continue;
				case 11:
					goto IL_047C;
				case 12:
					num = 0;
					continue;
				case 13:
					num = 9;
					continue;
				case 14:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_03FE;
					default:
					{
						if (false)
						{
						}
						float num2;
						if (num2 == 0f)
						{
							num = 24;
							continue;
						}
						num = 3;
						continue;
					}
					}
					break;
				case 15:
				{
					float num2;
					if (num2 < 180f)
					{
						num = 5;
						continue;
					}
					goto IL_0153;
				}
				case 16:
				{
					if (A_1)
					{
						num = 18;
						continue;
					}
					float num2 = (A_0.ᜀ() - this.ᜀ.ᜋ()) * this.ᜆ();
					num = 14;
					continue;
				}
				case 17:
					num3 = A_0.ᜀ();
					goto IL_03AE;
				case 18:
					goto IL_03FE;
				case 19:
					if (!A_1)
					{
						num = 10;
						continue;
					}
					num = 17;
					continue;
				case 20:
					goto IL_01BD;
				case 21:
					if (!A_1)
					{
						num = 4;
						continue;
					}
					num = 25;
					continue;
				case 22:
					num3 = this.ᜇ.\u171B();
					goto IL_03AE;
				case 24:
					pointF = new PointF(pointF2.X - sprᨏ.ᜁ().Width / 2f, pointF2.Y - (sprᨏ.ᜁ().Height + this.ᜃ));
					num = 30;
					continue;
				case 25:
					num4 = this.ᜀ.\u171B();
					goto IL_0109;
				case 26:
					num4 = A_0.ᜀ();
					goto IL_0109;
				case 27:
					goto IL_02D3;
				case 28:
				{
					if (true)
					{
					}
					float num2;
					if (num2 == 180f)
					{
						num = 8;
						continue;
					}
					num = 1;
					continue;
				}
				case 29:
					spr_u25BE = this.ᜇ;
					goto IL_02D8;
				case 30:
					goto IL_0390;
				}
				if (!A_1)
				{
					num = 12;
					continue;
				}
				num = 29;
				continue;
				IL_0109:
				float num5 = num4;
				num = 19;
				continue;
				IL_0153:
				num = 28;
				continue;
				IL_02D8:
				spr\u25BE spr_u25BE2 = spr_u25BE;
				num = 21;
				continue;
				IL_03AE:
				float num6 = num3;
				pointF2 = this.ᜀ(num5, num6);
				pointF = pointF2;
				sprᨏ = A_0.ᜀ(this.ᜂ.ᜆ(), spr_u25BE2.\u1734(), spr_u25BE2.ᜊ(), this.ᜂ);
				num = 16;
				continue;
				IL_03FE:
				pointF = new PointF(pointF2.X - (sprᨏ.ᜁ().Width + this.ᜄ), pointF2.Y - sprᨏ.ᜁ().Height / 2f);
				num = 27;
			}
			IL_01BD:
			IL_02D3:
			IL_033B:
			IL_0390:
			IL_047C:
			IL_0495:
			sprᨏ.ᜀ().ᜀ().ᜀ(pointF.X, pointF.Y);
			this.ᜂ.ᜄ().ᜁ(sprᨏ.ᜀ());
			return;
		}
		}
	}

	// Token: 0x0600573E RID: 22334 RVA: 0x0045C974 File Offset: 0x0045B974
	protected override void ᜃ()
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
	}

	// Token: 0x0600573F RID: 22335 RVA: 0x0045C9B0 File Offset: 0x0045B9B0
	protected override void ᜁ()
	{
		int num = 5;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 1:
				if (true)
				{
				}
				this.ᜀ(false);
				num = 3;
				continue;
			case 2:
				goto IL_006A;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006A;
				default:
					if (false)
					{
					}
					goto IL_0062;
				}
				break;
			case 4:
				this.ᜀ(true);
				num = 0;
				continue;
			}
			if (this.ᜇ.ᜩ() != null)
			{
				num = 1;
				continue;
			}
			IL_0062:
			num = 2;
			continue;
			IL_006A:
			if (this.ᜇ.\u1732() == null)
			{
				break;
			}
			num = 4;
		}
	}

	// Token: 0x06005740 RID: 22336 RVA: 0x0045CA6C File Offset: 0x0045BA6C
	private new void ᜀ(bool A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 6;
			for (;;)
			{
				sprᡯ[] array;
				spr\u2494 spr_u;
				int num3;
				sprᡯ[] array3;
				spr\u2494 spr_u2;
				switch (num)
				{
				case 0:
					array = this.ᜇ.ᜥ();
					goto IL_00FB;
				case 1:
					goto IL_019A;
				case 2:
				{
					int num2;
					if (num2 >= this.ᜀ.\u171C().Length)
					{
						num = 11;
						continue;
					}
					sprᡯ sprᡯ = this.ᜀ.\u171C()[num2];
					sprᡯ sprᡯ2;
					PointF pointF = this.ᜈ(sprᡯ.ᜀ(), sprᡯ2.ᜀ());
					PointF[] array2;
					array2[num2] = pointF;
					num2++;
					num = 1;
					continue;
				}
				case 3:
					num = 15;
					continue;
				case 4:
					return;
				case 5:
					goto IL_00B7;
				case 7:
					goto IL_019A;
				case 8:
					num = 0;
					continue;
				case 9:
					goto IL_0175;
				case 10:
					goto IL_00B7;
				case 11:
				{
					PointF[] array2;
					base.ᜁ(array2, spr_u, A_0);
					num3++;
					num = 5;
					continue;
				}
				case 12:
					if (!A_0)
					{
						num = 3;
						continue;
					}
					num = 9;
					continue;
				case 13:
					array = this.ᜇ.\u171C();
					goto IL_00FB;
				case 14:
				{
					if (num3 >= array3.Length)
					{
						num = 4;
						continue;
					}
					sprᡯ sprᡯ2 = array3[num3];
					PointF[] array2 = new PointF[this.ᜀ.\u171C().Length];
					int num2 = 0;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0175;
					default:
						if (false)
						{
						}
						num = 7;
						continue;
					}
					break;
				}
				case 15:
					spr_u2 = this.ᜇ.ᜩ();
					goto IL_0182;
				}
				if (!A_0)
				{
					num = 8;
					continue;
				}
				num = 13;
				continue;
				IL_00B7:
				num = 14;
				continue;
				IL_00FB:
				sprᡯ[] array4 = array;
				if (true)
				{
				}
				num = 12;
				continue;
				IL_0182:
				spr_u = spr_u2;
				array3 = array4;
				num3 = 0;
				num = 10;
				continue;
				IL_0175:
				spr_u2 = this.ᜇ.\u1732();
				goto IL_0182;
				IL_019A:
				num = 2;
			}
			return;
		}
		}
	}

	// Token: 0x06005741 RID: 22337 RVA: 0x0045CC98 File Offset: 0x0045BC98
	protected override void ᜂ()
	{
		switch (0)
		{
		default:
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0252:
				num = 11;
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				goto IL_0087;
			}
			int num2;
			sprᡯ[] array;
			float num8;
			for (;;)
			{
				IL_0034:
				double num4;
				float num5;
				float num6;
				switch (num)
				{
				case 0:
				{
					if (num2 >= array.Length)
					{
						num = 4;
						continue;
					}
					sprᡯ sprᡯ = array[num2];
					float num3 = (sprᡯ.ᜀ() - this.ᜀ.ᜋ()) * this.ᜆ();
					num4 = spr\u2109.ᜄ((double)num3);
					sprᨏ sprᨏ = sprᡯ.ᜀ(this.ᜂ.ᜆ(), this.ᜀ.\u1734(), this.ᜀ.ᜊ(), this.ᜂ);
					num5 = sprᨏ.ᜁ().Width + this.ᜃ;
					num = 10;
					continue;
				}
				case 1:
				{
					float num3;
					if (num3 > 180f)
					{
						num = 8;
						continue;
					}
					goto IL_012B;
				}
				case 2:
					goto IL_012B;
				case 3:
					goto IL_022A;
				case 4:
					goto IL_024D;
				case 5:
					this.ᜑ = Math.Max(this.ᜑ, num6);
					num = 2;
					continue;
				case 6:
				{
					float num3;
					if (num3 == 180f)
					{
						num = 15;
						continue;
					}
					goto IL_02ED;
				}
				case 7:
					goto IL_022A;
				case 8:
					num = 17;
					continue;
				case 9:
					this.ᜏ = Math.Max(this.ᜏ, num6);
					num = 16;
					continue;
				case 10:
				{
					float num3;
					if (num3 != 0f)
					{
						num = 12;
						continue;
					}
					goto IL_0277;
				}
				case 11:
				{
					float num3;
					if (num3 < 180f)
					{
						num = 5;
						continue;
					}
					goto IL_02C5;
				}
				case 12:
					num = 6;
					continue;
				case 13:
					goto IL_032C;
				case 14:
				{
					float num3;
					if (num3 > 0f)
					{
						num = 13;
						continue;
					}
					goto IL_02C5;
				}
				case 15:
					goto IL_0277;
				case 16:
					goto IL_012B;
				case 17:
				{
					float num3;
					if (num3 < 360f)
					{
						num = 9;
						continue;
					}
					goto IL_012B;
				}
				case 18:
					goto IL_02ED;
				}
				goto IL_0087;
				IL_012B:
				float num7 = num8 - (this.ᜎ() + (float)Math.Cos(num4) * this.ᜎ());
				this.ᜍ = Math.Max(this.ᜍ, num7);
				num2++;
				num = 7;
				continue;
				IL_022A:
				num = 0;
				continue;
				IL_0277:
				this.ᜏ = Math.Max(this.ᜏ, num5 / 2f - this.ᜎ());
				this.ᜑ = Math.Max(this.ᜏ, num5 / 2f - this.ᜎ());
				num = 18;
				continue;
				IL_02C5:
				num = 1;
				continue;
				IL_02ED:
				num6 = num5 - (this.ᜎ() - (float)Math.Abs(Math.Sin(num4)) * this.ᜎ());
				num = 14;
			}
			IL_024D:
			this.ᜅ();
			return;
			IL_032C:
			goto IL_0252;
			IL_0087:
			num8 = this.ᜋ + this.ᜃ;
			this.\u1712 = num8;
			array = this.ᜀ.\u171C();
			num2 = 0;
			num = 3;
			goto IL_0034;
		}
		}
	}

	// Token: 0x06005742 RID: 22338 RVA: 0x0045CFE8 File Offset: 0x0045BFE8
	private new void ᜅ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				float num = (this.ᜊ.Width - this.ᜎ() * 2f) / 2f;
				float num2 = (this.ᜊ.Height - this.ᜎ() * 2f) / 2f;
				int num3 = 9;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						this.ᜏ = num;
						this.ᜑ = num;
						num3 = 7;
						continue;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num3 = 8;
							continue;
						}
						break;
					case 2:
						return;
					case 3:
						if (this.\u1712 < num2)
						{
							num3 = 1;
							continue;
						}
						return;
					case 4:
						num3 = 6;
						continue;
					case 5:
						this.\u1712 = num2;
						this.ᜍ = num2;
						if (true)
						{
						}
						num3 = 2;
						continue;
					case 6:
						if (this.ᜑ < num)
						{
							num3 = 0;
							continue;
						}
						goto IL_00E5;
					case 7:
						goto IL_00E5;
					case 8:
						if (this.ᜍ < num2)
						{
							num3 = 5;
							continue;
						}
						return;
					case 9:
						if (this.ᜏ < num)
						{
							num3 = 4;
							continue;
						}
						goto IL_00E5;
					}
					break;
					IL_00E5:
					num3 = 3;
				}
			}
			return;
		}
	}
}
