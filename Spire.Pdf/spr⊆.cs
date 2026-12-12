using System;
using System.Drawing;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts.ComplexTypes;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts.Renderers;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts.SimpleTypes;

// Token: 0x02000BAA RID: 2986
internal class spr\u2286 : spr\u23EF
{
	// Token: 0x06005D4D RID: 23885 RVA: 0x004A550C File Offset: 0x004A450C
	internal spr\u2286(spr\u25BE A_0, spr\u25BE A_1, sprᝨ A_2, RectangleF A_3, bool A_4)
		: base(A_0, A_1, A_2, A_3)
	{
		base.ᜂ(A_4);
	}

	// Token: 0x06005D4E RID: 23886 RVA: 0x004A5544 File Offset: 0x004A4544
	public virtual DmlChartPlaneType \u171D()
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
		return DmlChartPlaneType.Cartesian;
	}

	// Token: 0x06005D4F RID: 23887 RVA: 0x004A5580 File Offset: 0x004A4580
	private float \u171C()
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
		return base.ᜤ() / this.ᜇ.\u1718();
	}

	// Token: 0x06005D50 RID: 23888 RVA: 0x004A55D0 File Offset: 0x004A45D0
	private float \u171B()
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
		return base.ᜢ() / this.ᜀ.\u1718();
	}

	// Token: 0x06005D51 RID: 23889 RVA: 0x004A5620 File Offset: 0x004A4620
	private float \u171A()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0091;
			case 2:
				goto IL_005B;
			case 3:
				if (true)
				{
				}
				num = 0;
				continue;
			}
			IL_0020:
			if (this.ᜇ.\u1733())
			{
				num = 2;
				continue;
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
				num = 3;
				continue;
			}
			goto IL_0020;
		}
		IL_005B:
		float num2 = this.ᜇ.\u171B() - this.ᜇ.ᜆ();
		goto IL_00AA;
		IL_0091:
		num2 = this.ᜇ.ᜆ() - this.ᜇ.ᜋ();
		IL_00AA:
		return Math.Abs(num2);
	}

	// Token: 0x06005D52 RID: 23890 RVA: 0x004A56DC File Offset: 0x004A46DC
	private float \u1719()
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
		return this.ᜇ.\u1718() - this.\u171A();
	}

	// Token: 0x06005D53 RID: 23891 RVA: 0x004A572C File Offset: 0x004A472C
	private float \u1718()
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 2;
				continue;
			case 1:
				goto IL_0063;
			case 2:
				goto IL_0091;
			}
			IL_0020:
			if (true)
			{
			}
			if (this.ᜀ.\u1733())
			{
				num = 1;
				continue;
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
				num = 0;
				continue;
			}
			goto IL_0020;
		}
		IL_0063:
		float num2 = this.ᜀ.\u171B() - this.ᜀ.ᜆ();
		goto IL_00AA;
		IL_0091:
		num2 = this.ᜀ.ᜆ() - this.ᜀ.ᜋ();
		IL_00AA:
		return Math.Abs(num2);
	}

	// Token: 0x06005D54 RID: 23892 RVA: 0x004A57E8 File Offset: 0x004A47E8
	private float \u1717()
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
		return this.ᜀ.\u1718() - this.\u1718();
	}

	// Token: 0x06005D55 RID: 23893 RVA: 0x004A5838 File Offset: 0x004A4838
	private bool \u1716()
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
		return this.\u1714() > this.ᜐ() * (float)this.ᜏ();
	}

	// Token: 0x06005D56 RID: 23894 RVA: 0x004A588C File Offset: 0x004A488C
	private float \u1715()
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
		return this.ᜋ().Width;
	}

	// Token: 0x06005D57 RID: 23895 RVA: 0x004A58D8 File Offset: 0x004A48D8
	private float \u1714()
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
		return this.ᜌ().Width;
	}

	// Token: 0x06005D58 RID: 23896 RVA: 0x004A5924 File Offset: 0x004A4924
	private float \u1713()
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
			if (!this.\u1716())
			{
				return this.ᜌ().Height;
			}
			break;
		}
		return spr\u2286.ᜀ(this.ᜌ());
	}

	// Token: 0x06005D59 RID: 23897 RVA: 0x004A5984 File Offset: 0x004A4984
	private new float \u1712()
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
		return base.ᜤ() / (float)(this.ᜇ.\u171C().Length - 1);
	}

	// Token: 0x06005D5A RID: 23898 RVA: 0x004A59D8 File Offset: 0x004A49D8
	private new int ᜑ()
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
		return spr\u1806.ᜀ(this.\u1712(), this.ᜇ.\u1734(), this.ᜂ);
	}

	// Token: 0x06005D5B RID: 23899 RVA: 0x004A5A30 File Offset: 0x004A4A30
	private new float ᜐ()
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
		return base.ᜢ() / (float)(this.ᜀ.\u171C().Length - 1);
	}

	// Token: 0x06005D5C RID: 23900 RVA: 0x004A5A84 File Offset: 0x004A4A84
	private new int ᜏ()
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
		return spr\u1806.ᜀ(this.ᜐ(), this.ᜀ.\u1734(), this.ᜂ);
	}

	// Token: 0x06005D5D RID: 23901 RVA: 0x004A5ADC File Offset: 0x004A4ADC
	private float ᜎ()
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
			if (!this.ᜀ.ᜪ())
			{
				return 0f;
			}
			break;
		}
		return this.ᜐ() / 2f;
	}

	// Token: 0x06005D5E RID: 23902 RVA: 0x004A5B38 File Offset: 0x004A4B38
	private new float ᜍ()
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
			if (!this.ᜇ.ᜪ())
			{
				if (true)
				{
				}
				return 0f;
			}
			break;
		}
		return this.\u1712() / 2f;
	}

	// Token: 0x06005D5F RID: 23903 RVA: 0x004A5B94 File Offset: 0x004A4B94
	private SizeF ᜌ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜀ = this.ᜀ(this.ᜀ.\u171C(), this.ᜀ);
				num = 2;
				continue;
			case 2:
				goto IL_007C;
			}
			IL_001C:
			if (true)
			{
			}
			if (!this.ᜀ.IsEmpty)
			{
				break;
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
				num = 0;
				continue;
			}
			goto IL_001C;
		}
		IL_007C:
		return this.ᜀ;
	}

	// Token: 0x06005D60 RID: 23904 RVA: 0x004A5C30 File Offset: 0x004A4C30
	private new SizeF ᜋ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜁ = this.ᜀ(this.ᜇ.\u171C(), this.ᜇ);
				num = 2;
				continue;
			case 2:
				goto IL_0074;
			}
			IL_001C:
			if (!this.ᜁ.IsEmpty)
			{
				break;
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
				num = 0;
				continue;
			}
			goto IL_001C;
		}
		IL_0074:
		if (true)
		{
		}
		return this.ᜁ;
	}

	// Token: 0x06005D61 RID: 23905 RVA: 0x004A5CCC File Offset: 0x004A4CCC
	public virtual PointF \u171E()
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
		return this.ᜀ(this.ᜀ.ᜆ(), this.ᜇ.ᜆ());
	}

	// Token: 0x06005D62 RID: 23906 RVA: 0x004A5D24 File Offset: 0x004A4D24
	public virtual PointF ᜁ(float A_0, float A_1)
	{
		int num = 0;
		float num3;
		for (;;)
		{
			float num2;
			switch (num)
			{
			case 1:
				if (true)
				{
				}
				num2 = A_0;
				goto IL_0095;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0069;
				default:
					if (false)
					{
					}
					num = 6;
					continue;
				}
				break;
			case 3:
				goto IL_0066;
			case 4:
				goto IL_0071;
			case 5:
				num = 3;
				continue;
			case 6:
				num2 = A_1;
				goto IL_0095;
			case 7:
				if (!this.ᜈ)
				{
					num = 5;
					continue;
				}
				goto IL_0069;
			}
			if (!this.ᜈ)
			{
				num = 2;
				continue;
			}
			num = 1;
			continue;
			IL_0069:
			num = 4;
			continue;
			IL_0095:
			num3 = num2;
			num = 7;
		}
		IL_0066:
		float num4 = A_0;
		goto IL_00C0;
		IL_0071:
		num4 = A_1;
		IL_00C0:
		float num5 = num4;
		PointF pointF = this.ᜀ(num3, num5);
		return new PointF(pointF.X + this.ᜎ(), pointF.Y - this.ᜍ());
	}

	// Token: 0x06005D63 RID: 23907 RVA: 0x004A5E1C File Offset: 0x004A4E1C
	private new PointF ᜀ(float A_0, float A_1)
	{
		float num3;
		for (;;)
		{
			A_0 -= this.ᜀ.ᜋ();
			A_1 -= this.ᜇ.ᜋ();
			int num = 5;
			for (;;)
			{
				float num2;
				switch (num)
				{
				case 0:
					goto IL_00C0;
				case 1:
					num = 7;
					continue;
				case 2:
					goto IL_008C;
				case 3:
					if (!this.ᜇ.\u1733())
					{
						num = 1;
						continue;
					}
					num = 2;
					continue;
				case 4:
					num2 = A_0 * this.\u171B();
					goto IL_00F0;
				case 5:
					if (!this.ᜀ.\u1733())
					{
						num = 6;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C0;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				case 6:
					num = 4;
					continue;
				case 7:
					goto IL_006D;
				}
				break;
				IL_00F0:
				num3 = num2;
				num3 += this.ᜏ;
				if (true)
				{
				}
				num = 3;
				continue;
				IL_00C0:
				num2 = base.ᜢ() - A_0 * this.\u171B();
				goto IL_00F0;
			}
		}
		IL_006D:
		float num4 = base.ᜤ() - A_1 * this.\u171C();
		goto IL_012D;
		IL_008C:
		num4 = A_1 * this.\u171C();
		IL_012D:
		float num5 = num4;
		num5 += this.\u1712;
		return new PointF(num3, num5);
	}

	// Token: 0x06005D64 RID: 23908 RVA: 0x004A5F68 File Offset: 0x004A4F68
	protected override void ᜃ()
	{
		for (;;)
		{
			PointF pointF = this.ᜀ(this.ᜀ.ᜆ(), this.ᜇ.ᜋ());
			PointF pointF2 = this.ᜀ(this.ᜀ.ᜆ(), this.ᜇ.\u171B());
			int num = 5;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					if (this.ᜀ.\u1732() != null)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					this.ᜀ(this.ᜀ, pointF, pointF2, true, true);
					goto IL_00B0;
				case 2:
					goto IL_00BD;
				case 3:
					return;
				case 4:
					this.ᜀ(this.ᜀ, pointF, pointF2, true, false);
					num = 2;
					continue;
				case 5:
					if (this.ᜀ.ᜩ() == null)
					{
						goto IL_00BD;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B0;
					default:
						if (false)
						{
						}
						num = 4;
						continue;
					}
					break;
				}
				break;
				IL_00B0:
				num = 3;
				continue;
				IL_00BD:
				num = 0;
			}
		}
	}

	// Token: 0x06005D65 RID: 23909 RVA: 0x004A6080 File Offset: 0x004A5080
	protected override void ᜁ()
	{
		for (;;)
		{
			PointF pointF = this.ᜀ(this.ᜀ.ᜋ(), this.ᜇ.ᜆ());
			PointF pointF2 = this.ᜀ(this.ᜀ.\u171B(), this.ᜇ.ᜆ());
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					this.ᜀ(this.ᜇ, pointF, pointF2, false, false);
					num = 2;
					continue;
				case 2:
					goto IL_00B5;
				case 3:
					if (this.ᜇ.ᜩ() == null)
					{
						goto IL_00B5;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A8;
					default:
						if (false)
						{
						}
						num = 1;
						continue;
					}
					break;
				case 4:
					if (true)
					{
					}
					this.ᜀ(this.ᜇ, pointF, pointF2, false, true);
					goto IL_00A8;
				case 5:
					if (this.ᜇ.\u1732() != null)
					{
						num = 4;
						continue;
					}
					return;
				}
				break;
				IL_00A8:
				num = 0;
				continue;
				IL_00B5:
				num = 5;
			}
		}
	}

	// Token: 0x06005D66 RID: 23910 RVA: 0x004A6198 File Offset: 0x004A5198
	private new void ᜀ(spr\u25BE A_0, PointF A_1, PointF A_2, bool A_3, bool A_4)
	{
		switch (0)
		{
		default:
		{
			int num = 15;
			for (;;)
			{
				PointF pointF;
				sprᡯ[] array;
				PointF pointF3;
				spr\u2494 spr_u;
				int num2;
				sprᡯ[] array2;
				switch (num)
				{
				case 0:
					num = 9;
					continue;
				case 1:
					goto IL_019F;
				case 2:
				{
					PointF pointF2;
					pointF = new PointF(pointF2.X, A_2.Y);
					goto IL_012A;
				}
				case 3:
					if (!A_4)
					{
						num = 0;
						continue;
					}
					num = 14;
					continue;
				case 4:
					array = A_0.\u171C();
					goto IL_014D;
				case 5:
					goto IL_019F;
				case 6:
					if (!A_3)
					{
						num = 10;
						continue;
					}
					num = 7;
					continue;
				case 7:
				{
					PointF pointF2;
					pointF3 = new PointF(pointF2.X, A_1.Y);
					goto IL_0244;
				}
				case 8:
					array = A_0.ᜥ();
					goto IL_014D;
				case 9:
					spr_u = A_0.ᜩ();
					goto IL_0112;
				case 10:
					num = 17;
					continue;
				case 11:
					return;
				case 12:
					num = 8;
					continue;
				case 13:
					if (!A_3)
					{
						num = 19;
						continue;
					}
					num = 2;
					continue;
				case 14:
					spr_u = A_0.\u1732();
					goto IL_0112;
				case 16:
				{
					PointF pointF2;
					pointF = new PointF(A_2.X, pointF2.Y);
					goto IL_012A;
				}
				case 17:
				{
					PointF pointF2;
					pointF3 = new PointF(A_1.X, pointF2.Y);
					goto IL_0244;
				}
				case 18:
				{
					if (num2 >= array2.Length)
					{
						num = 11;
						continue;
					}
					sprᡯ sprᡯ = array2[num2];
					PointF pointF2 = this.ᜀ(sprᡯ.ᜀ(), sprᡯ.ᜀ());
					goto IL_00B9;
				}
				case 19:
					if (true)
					{
					}
					num = 16;
					continue;
				}
				if (!A_4)
				{
					num = 12;
					continue;
				}
				num = 4;
				continue;
				IL_00B9:
				num = 6;
				continue;
				IL_014D:
				sprᡯ[] array3 = array;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00B9;
				default:
					if (false)
					{
					}
					num = 3;
					continue;
				}
				IL_0112:
				spr\u2494 spr_u2 = spr_u;
				array2 = array3;
				num2 = 0;
				num = 5;
				continue;
				IL_012A:
				PointF pointF4 = pointF;
				PointF pointF5;
				base.ᜀ(pointF5, pointF4, spr_u2, A_4);
				num2++;
				num = 1;
				continue;
				IL_019F:
				num = 18;
				continue;
				IL_0244:
				pointF5 = pointF3;
				num = 13;
			}
			return;
		}
		}
	}

	// Token: 0x06005D67 RID: 23911 RVA: 0x004A6414 File Offset: 0x004A5414
	protected override void ᜀ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				PointF pointF = this.ᜀ(this.ᜀ.ᜋ(), this.ᜇ.ᜆ());
				PointF pointF2 = this.ᜀ(this.ᜀ.\u171B(), this.ᜇ.ᜆ());
				base.ᜀ(pointF, pointF2, this.ᜀ.ᜊ());
				int num = 0;
				int num2 = 0;
				for (;;)
				{
					PointF pointF3;
					float num3;
					switch (num2)
					{
					case 0:
						goto IL_00E2;
					case 1:
						num3 = pointF3.Y - this.ᜁ;
						goto IL_01AE;
					case 2:
						goto IL_00E2;
					case 3:
						num3 = pointF3.Y + this.ᜁ;
						goto IL_01AE;
					case 4:
						return;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							if (this.ᜀ.ᜬ() != AxisPosition.Top)
							{
								num2 = 6;
								continue;
							}
							num2 = 1;
							continue;
						}
						break;
					case 6:
						num2 = 3;
						continue;
					case 7:
						goto IL_0112;
					case 8:
					{
						sprᡯ sprᡯ;
						base.ᜁ(sprᡯ, false);
						num2 = 7;
						continue;
					}
					case 9:
						if (num % this.ᜏ() == 0)
						{
							num2 = 8;
							continue;
						}
						goto IL_0112;
					case 10:
					{
						if (num >= this.ᜀ.\u171C().Length)
						{
							num2 = 4;
							continue;
						}
						sprᡯ sprᡯ = this.ᜀ.\u171C()[num];
						pointF3 = this.ᜀ(sprᡯ.ᜀ(), this.ᜇ.ᜆ());
						num2 = 5;
						continue;
					}
					}
					break;
					IL_00E2:
					num2 = 10;
					continue;
					IL_0112:
					num++;
					num2 = 2;
					continue;
					IL_01AE:
					float num4 = num3;
					PointF pointF4 = new PointF(pointF3.X, num4);
					base.ᜀ(pointF4, pointF3, this.ᜀ.ᜊ());
					if (true)
					{
					}
					num2 = 9;
				}
			}
			return;
		}
	}

	// Token: 0x06005D68 RID: 23912 RVA: 0x004A6628 File Offset: 0x004A5628
	protected override void ᜄ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				PointF pointF = this.ᜀ(this.ᜀ.ᜆ(), this.ᜇ.ᜋ());
				PointF pointF2 = this.ᜀ(this.ᜀ.ᜆ(), this.ᜇ.\u171B());
				base.ᜀ(pointF, pointF2, this.ᜇ.ᜊ());
				int num = 0;
				int num2 = 7;
				for (;;)
				{
					PointF pointF3;
					float num3;
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							if (this.ᜇ.ᜬ() != AxisPosition.Left)
							{
								num2 = 9;
								continue;
							}
							num2 = 3;
							continue;
						}
						break;
					case 1:
						goto IL_00EA;
					case 2:
					{
						sprᡯ sprᡯ;
						base.ᜁ(sprᡯ, true);
						num2 = 8;
						continue;
					}
					case 3:
						num3 = pointF3.X - this.ᜉ;
						goto IL_01B6;
					case 4:
						if (num % this.ᜑ() == 0)
						{
							num2 = 2;
							continue;
						}
						goto IL_011A;
					case 5:
					{
						if (num >= this.ᜇ.\u171C().Length)
						{
							num2 = 10;
							continue;
						}
						sprᡯ sprᡯ = this.ᜇ.\u171C()[num];
						pointF3 = this.ᜀ(this.ᜀ.ᜆ(), sprᡯ.ᜀ());
						num2 = 0;
						continue;
					}
					case 6:
						num3 = pointF3.X + this.ᜉ;
						goto IL_01B6;
					case 7:
						goto IL_00EA;
					case 8:
						if (true)
						{
						}
						goto IL_011A;
					case 9:
						num2 = 6;
						continue;
					case 10:
						return;
					}
					break;
					IL_00EA:
					num2 = 5;
					continue;
					IL_011A:
					num++;
					num2 = 1;
					continue;
					IL_01B6:
					float num4 = num3;
					PointF pointF4 = new PointF(num4, pointF3.Y);
					base.ᜀ(pointF4, pointF3, this.ᜇ.ᜊ());
					num2 = 4;
				}
			}
			return;
		}
	}

	// Token: 0x06005D69 RID: 23913 RVA: 0x004A683C File Offset: 0x004A583C
	protected override void ᜀ(sprᡯ A_0, bool A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 7;
			spr\u24A6 spr_u24A;
			for (;;)
			{
				spr\u25BE ᜇ;
				float num2;
				spr\u25BE spr_u25BE;
				sprᨏ sprᨏ;
				float num3;
				float num4;
				PointF pointF;
				float num5;
				float num6;
				float num7;
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 1:
					ᜇ = this.ᜀ;
					goto IL_01A4;
				case 2:
					num2 += (spr_u25BE.ᜮ() ? this.ᜃ : (-(sprᨏ.ᜁ().Height + this.ᜃ)));
					num = 34;
					continue;
				case 3:
					num3 = this.ᜇ.ᜐ();
					goto IL_0142;
				case 4:
					if (A_1)
					{
						num = 12;
						continue;
					}
					num = 2;
					continue;
				case 5:
					if (!A_1)
					{
						num = 0;
						continue;
					}
					num = 22;
					continue;
				case 6:
					num = 11;
					continue;
				case 8:
					num3 = A_0.ᜀ();
					goto IL_0142;
				case 9:
					num4 = this.ᜀ.ᜐ();
					goto IL_00ED;
				case 10:
					num = 23;
					continue;
				case 11:
					if (!spr_u25BE.ᜮ())
					{
						num = 31;
						continue;
					}
					num = 14;
					continue;
				case 12:
					num2 += -this.ᜍ() - sprᨏ.ᜁ().Height / 2f;
					num = 30;
					continue;
				case 13:
					if (!spr_u25BE.ᜮ())
					{
						num = 28;
						continue;
					}
					num = 29;
					continue;
				case 14:
					num5 = pointF.X + sprᨏ.ᜁ().Width;
					goto IL_0439;
				case 15:
					if (this.\u1716())
					{
						num = 6;
						continue;
					}
					goto IL_04CE;
				case 16:
					num = 27;
					continue;
				case 17:
					goto IL_034F;
				case 18:
					num5 = pointF.X;
					goto IL_0439;
				case 19:
					goto IL_034F;
				case 20:
					num = 3;
					continue;
				case 21:
					if (!A_1)
					{
						goto IL_00FD;
					}
					num = 8;
					continue;
				case 22:
					ᜇ = this.ᜇ;
					goto IL_01A4;
				case 23:
					num6 += (spr_u25BE.ᜮ() ? (this.ᜎ() - sprᨏ.ᜁ().Width) : this.ᜎ());
					num = 17;
					continue;
				case 24:
					goto IL_034F;
				case 25:
					goto IL_04CC;
				case 26:
					num7 = pointF.Y;
					goto IL_0498;
				case 27:
					num4 = A_0.ᜀ();
					goto IL_00ED;
				case 28:
					num = 26;
					continue;
				case 29:
					num7 = pointF.Y + sprᨏ.ᜁ().Height;
					goto IL_0498;
				case 30:
					num6 += (spr_u25BE.ᜮ() ? (-(sprᨏ.ᜁ().Width + this.ᜄ)) : this.ᜄ);
					num = 24;
					continue;
				case 31:
					num = 18;
					continue;
				case 32:
					if (true)
					{
					}
					num = 15;
					continue;
				case 33:
					if (!A_1)
					{
						num = 32;
						continue;
					}
					goto IL_04CE;
				case 34:
					if (this.\u1716())
					{
						num = 10;
						continue;
					}
					num6 += this.ᜎ() - sprᨏ.ᜁ().Width / 2f;
					num = 19;
					continue;
				}
				if (!A_1)
				{
					num = 16;
					continue;
				}
				num = 9;
				continue;
				IL_00ED:
				float num8 = num4;
				num = 21;
				continue;
				IL_00FD:
				num = 20;
				continue;
				IL_0142:
				float num9 = num3;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00FD;
				default:
					if (false)
					{
					}
					num = 5;
					continue;
				}
				IL_01A4:
				spr_u25BE = ᜇ;
				PointF pointF2 = this.ᜀ(num8, num9);
				sprᨏ = A_0.ᜀ(this.ᜂ.ᜆ(), spr_u25BE.\u1734(), spr_u25BE.ᜊ(), this.ᜂ);
				num2 = pointF2.Y;
				num6 = pointF2.X;
				num = 4;
				continue;
				IL_034F:
				pointF = new PointF(num6, num2);
				sprᨏ.ᜀ().ᜀ().ᜀ(pointF.X, pointF.Y);
				spr_u24A = new spr\u24A6();
				spr_u24A.ᜁ(sprᨏ.ᜀ());
				num = 33;
				continue;
				IL_0439:
				float num10 = num5;
				num = 13;
				continue;
				IL_0498:
				float num11 = num7;
				spr_u24A.ᜀ(new spr\u25FD());
				spr_u24A.ᜀ().ᜀ(-45f, new PointF(num10, num11));
				num = 25;
			}
			IL_04CC:
			IL_04CE:
			this.ᜂ.ᜄ().ᜁ(spr_u24A);
			return;
		}
		}
	}

	// Token: 0x06005D6A RID: 23914 RVA: 0x004A6D2C File Offset: 0x004A5D2C
	internal new float ᜀ(int A_0, int A_1)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				if (true)
				{
				}
				num = 3;
				continue;
			case 2:
				goto IL_0060;
			case 3:
				goto IL_0078;
			}
			if (this.ᜈ)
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
					num = 2;
					continue;
				}
			}
			num = 1;
		}
		IL_0060:
		float num2 = this.ᜐ();
		goto IL_0080;
		IL_0078:
		num2 = this.\u1712();
		IL_0080:
		return num2 / ((float)A_0 + (float)A_1 / 100f);
	}

	// Token: 0x06005D6B RID: 23915 RVA: 0x004A6DC8 File Offset: 0x004A5DC8
	protected override void ᜂ()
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
		this.ᜅ();
		this.ᜆ();
		this.ᜈ();
	}

	// Token: 0x06005D6C RID: 23916 RVA: 0x004A6E18 File Offset: 0x004A5E18
	private new void ᜈ()
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜇ.\u1712())
					{
						num = 4;
						continue;
					}
					goto IL_0226;
				case 1:
					goto IL_00A1;
				case 3:
					goto IL_01DD;
				case 4:
					num = 10;
					continue;
				case 5:
					goto IL_014F;
				case 6:
					this.ᜏ = spr\u2286.ᜀ(this.ᜏ, this.ᜊ.Width, this.\u1718(), this.ᜀ.\u1718(), this.ᜁ(true));
					num = 3;
					continue;
				case 7:
					this.ᜍ = spr\u2286.ᜀ(this.ᜍ, this.ᜊ.Height, this.\u171A(), this.ᜇ.\u1718(), this.ᜆ);
					num = 8;
					continue;
				case 8:
					goto IL_00A1;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0093;
					default:
						if (false)
						{
						}
						if (this.ᜀ.ᜮ())
						{
							num = 7;
							continue;
						}
						this.\u1712 = spr\u2286.ᜀ(this.\u1712, this.ᜊ.Height, this.\u1719(), this.ᜇ.\u1718(), this.ᜆ);
						num = 1;
						continue;
					}
					break;
				case 10:
					if (this.ᜇ.ᜮ())
					{
						goto IL_0093;
					}
					this.ᜑ = spr\u2286.ᜀ(this.ᜑ, this.ᜊ.Width, this.\u1717(), this.ᜀ.\u1718(), this.ᜁ(false));
					num = 5;
					continue;
				case 11:
					num = 9;
					continue;
				}
				if (this.ᜀ.\u1712())
				{
					num = 11;
					continue;
				}
				goto IL_00A1;
				IL_0093:
				num = 6;
				continue;
				IL_00A1:
				num = 0;
			}
			IL_014F:
			IL_01DD:
			IL_0226:
			this.ᜇ();
			return;
		}
		}
	}

	// Token: 0x06005D6D RID: 23917 RVA: 0x004A7054 File Offset: 0x004A6054
	private new void ᜇ()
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
		this.ᜏ = Math.Max(this.ᜏ, this.ᜅ);
		this.ᜑ = Math.Max(this.ᜑ, this.ᜅ);
		this.\u1712 = Math.Max(this.\u1712, this.ᜆ);
		this.ᜍ = Math.Max(this.ᜍ, this.ᜆ);
	}

	// Token: 0x06005D6E RID: 23918 RVA: 0x004A70EC File Offset: 0x004A60EC
	private new static float ᜀ(float A_0, float A_1, float A_2, float A_3, float A_4)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (true)
			{
			}
			if (false)
			{
			}
			float num = A_0 / A_1;
			float num2 = A_2 / A_3;
			if (num > num2)
			{
				return (1f - num2) * A_0;
			}
			break;
		}
		}
		return A_4;
	}

	// Token: 0x06005D6F RID: 23919 RVA: 0x004A7144 File Offset: 0x004A6144
	private new void ᜆ()
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
			{
				float num2 = this.\u1713() + this.ᜃ;
				num = 2;
				continue;
			}
			case 1:
				if (!this.ᜀ.ᜄ())
				{
					num = 0;
					continue;
				}
				goto IL_00E8;
			case 2:
			{
				float num2;
				this.\u1712 = (this.ᜀ.ᜮ() ? this.ᜆ : num2);
				if (true)
				{
				}
				num = 3;
				continue;
			}
			case 3:
			{
				float num2;
				this.ᜍ = (this.ᜀ.ᜮ() ? num2 : this.ᜆ);
				num = 6;
				continue;
			}
			case 5:
				IL_0044:
				num = 1;
				continue;
			case 6:
				goto IL_00E8;
			}
			if (!this.ᜀ.\u1715())
			{
				num = 5;
				continue;
			}
			IL_00E8:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0044;
			default:
				goto IL_00FE;
			}
		}
		IL_00FE:
		if (false)
		{
		}
	}

	// Token: 0x06005D70 RID: 23920 RVA: 0x004A7258 File Offset: 0x004A6258
	private new void ᜅ()
	{
		int num = 5;
		for (;;)
		{
			float num2;
			float num4;
			switch (num)
			{
			case 0:
				if (this.ᜏ >= num2)
				{
					num = 4;
					continue;
				}
				goto IL_0120;
			case 1:
			{
				float num3 = this.\u1715() + this.ᜄ;
				num = 7;
				continue;
			}
			case 2:
				goto IL_0103;
			case 3:
				goto IL_0161;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					num = 9;
					continue;
				}
				break;
			case 6:
				goto IL_0161;
			case 7:
			{
				float num3;
				this.ᜏ = (this.ᜇ.ᜮ() ? num3 : this.ᜅ);
				num = 8;
				continue;
			}
			case 8:
			{
				float num3;
				this.ᜑ = (this.ᜇ.ᜮ() ? this.ᜅ : num3);
				if (true)
				{
				}
				num = 2;
				continue;
			}
			case 9:
				if (this.ᜑ >= num4)
				{
					num = 10;
					continue;
				}
				goto IL_0120;
			case 10:
				return;
			case 11:
				num = 12;
				continue;
			case 12:
				if (!this.ᜇ.ᜄ())
				{
					num = 1;
					continue;
				}
				goto IL_0103;
			}
			if (!this.ᜇ.\u1715())
			{
				num = 11;
				continue;
			}
			IL_0103:
			num2 = this.ᜁ(true);
			num4 = this.ᜁ(false);
			num = 3;
			continue;
			IL_0120:
			this.ᜏ = Math.Max(this.ᜏ, num2);
			this.ᜑ = Math.Max(this.ᜑ, num4);
			num2 = this.ᜁ(true);
			num4 = this.ᜁ(false);
			num = 6;
			continue;
			IL_0161:
			num = 0;
		}
	}

	// Token: 0x06005D71 RID: 23921 RVA: 0x004A7428 File Offset: 0x004A6428
	private new float ᜁ(bool A_0)
	{
		int num = 10;
		float num2;
		SizeF sizeF;
		for (;;)
		{
			bool flag;
			switch (num)
			{
			case 0:
				return num2;
			case 1:
				flag = !this.ᜀ.\u1733();
				goto IL_0183;
			case 2:
				num = 14;
				continue;
			case 3:
				num = 13;
				continue;
			case 4:
				goto IL_0197;
			case 5:
				if (!A_0)
				{
					num = 2;
					continue;
				}
				num = 1;
				continue;
			case 6:
				goto IL_0085;
			case 7:
				num = 9;
				continue;
			case 8:
				goto IL_00D9;
			case 9:
				if (!A_0)
				{
					num = 6;
					continue;
				}
				goto IL_00D9;
			case 11:
				goto IL_01D5;
			case 12:
				if (true)
				{
				}
				num = 15;
				continue;
			case 13:
				if (!this.ᜀ.ᜪ())
				{
					num = 17;
					continue;
				}
				goto IL_00B8;
			case 14:
				flag = this.ᜀ.\u1733();
				goto IL_0183;
			case 15:
				if (!A_0)
				{
					num = 8;
					continue;
				}
				goto IL_0278;
			case 16:
				num = 18;
				continue;
			case 17:
				goto IL_0225;
			case 18:
				if (this.ᜀ.ᜄ())
				{
					num = 11;
					continue;
				}
				num = 5;
				continue;
			case 19:
				if (!this.ᜀ.ᜮ())
				{
					num = 12;
					continue;
				}
				goto IL_0278;
			case 20:
				if (!this.ᜀ.ᜮ())
				{
					goto IL_0085;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0197;
				default:
					if (false)
					{
					}
					num = 7;
					continue;
				}
				break;
			case 21:
				if (!this.ᜀ.ᜪ())
				{
					num = 0;
					continue;
				}
				goto IL_0122;
			}
			if (!this.ᜀ.\u1715())
			{
				num = 16;
				continue;
			}
			goto IL_00FE;
			IL_0085:
			num = 19;
			continue;
			IL_00D9:
			num = 21;
			continue;
			IL_0183:
			bool flag2 = flag;
			sizeF = this.ᜀ(flag2);
			num = 4;
			continue;
			IL_0197:
			if (!this.\u1716())
			{
				num = 3;
			}
			else
			{
				num2 = spr\u2286.ᜀ(sizeF);
				num = 20;
			}
		}
		IL_00B8:
		return 0f;
		IL_00FE:
		return 0f;
		IL_0122:
		return num2 - this.ᜐ() / 2f;
		IL_01D5:
		goto IL_00FE;
		IL_0225:
		return sizeF.Width / 2f;
		IL_0278:
		return 0f;
	}

	// Token: 0x06005D72 RID: 23922 RVA: 0x004A76B4 File Offset: 0x004A66B4
	private new SizeF ᜀ(bool A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 10;
			sprᡯ sprᡯ;
			for (;;)
			{
				int num2;
				int num3;
				switch (num)
				{
				case 0:
					if (num2 >= this.ᜀ.\u171C().Length)
					{
						num = 8;
						continue;
					}
					sprᡯ = this.ᜀ.\u171C()[num2++];
					num = 4;
					continue;
				case 1:
					if (A_0)
					{
						num = 7;
						continue;
					}
					goto IL_00E1;
				case 2:
					if (sprᡯ.ᜈ() == DmlChartValueType.None)
					{
						num = 15;
						continue;
					}
					goto IL_01FC;
				case 3:
					goto IL_0167;
				case 4:
					goto IL_00AA;
				case 5:
					goto IL_00A5;
				case 6:
					if (sprᡯ.ᜈ() == DmlChartValueType.None)
					{
						num = 11;
						continue;
					}
					goto IL_01FC;
				case 7:
					num = 14;
					continue;
				case 8:
					num = 5;
					continue;
				case 9:
					num3 = this.ᜀ.\u171C().Length - 1;
					goto IL_018F;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01F7;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 11:
					num = 12;
					continue;
				case 12:
					if (num2 < 0)
					{
						num = 3;
						continue;
					}
					sprᡯ = this.ᜀ.\u171C()[num2--];
					num = 13;
					continue;
				case 13:
					goto IL_00E1;
				case 14:
					goto IL_01F7;
				case 15:
					num = 0;
					continue;
				case 16:
					num3 = 0;
					goto IL_018F;
				case 17:
					if (true)
					{
					}
					num = 9;
					continue;
				}
				if (!A_0)
				{
					num = 17;
					continue;
				}
				num = 16;
				continue;
				IL_00AA:
				num = 2;
				continue;
				IL_01F7:
				goto IL_00AA;
				IL_00E1:
				num = 6;
				continue;
				IL_018F:
				num2 = num3;
				sprᡯ = this.ᜀ.\u171C()[num2];
				num = 1;
			}
			IL_00A5:
			IL_0167:
			IL_01FC:
			sprᨏ sprᨏ = sprᡯ.ᜀ(this.ᜂ.ᜆ(), this.ᜀ.\u1734(), this.ᜀ.ᜊ(), this.ᜂ);
			return sprᨏ.ᜁ().Size;
		}
		}
	}

	// Token: 0x06005D73 RID: 23923 RVA: 0x004A78FC File Offset: 0x004A68FC
	private new SizeF ᜀ(sprᡯ[] A_0, spr\u25BE A_1)
	{
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			float num2;
			float num3;
			for (;;)
			{
				IL_002F:
				int num;
				int num4;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00D4:
					num = 2;
					break;
				default:
					if (false)
					{
					}
					num2 = 0f;
					num3 = 0f;
					num4 = 0;
					num = 3;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_007C;
					case 1:
						if (num4 >= A_0.Length)
						{
							num = 0;
							continue;
						}
						goto IL_007E;
					case 2:
						goto IL_0064;
					case 3:
						goto IL_0064;
					}
					goto IL_002F;
					IL_0064:
					num = 1;
				}
				IL_007E:
				sprᨏ sprᨏ = A_0[num4].ᜀ(this.ᜂ.ᜆ(), A_1.\u1734(), A_1.ᜊ(), this.ᜂ);
				num2 = Math.Max(num2, sprᨏ.ᜁ().Width);
				num3 = Math.Max(num3, sprᨏ.ᜁ().Height);
				num4++;
				goto IL_00D4;
			}
			IL_007C:
			return new SizeF(num2, num3);
		}
		}
	}

	// Token: 0x06005D74 RID: 23924 RVA: 0x004A79FC File Offset: 0x004A69FC
	private new static float ᜀ(SizeF A_0)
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
		float num = (float)Math.Sqrt((double)(A_0.Width * A_0.Width / 2f));
		float num2 = (float)Math.Sqrt((double)(A_0.Height * A_0.Height / 2f));
		return num + num2;
	}

	// Token: 0x04004025 RID: 16421
	private new SizeF ᜀ = SizeF.Empty;

	// Token: 0x04004026 RID: 16422
	private new SizeF ᜁ = SizeF.Empty;
}
