using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Spire.Pdf.Actions;

// Token: 0x02000A63 RID: 2659
internal class spr\u25FD
{
	// Token: 0x060052B5 RID: 21173 RVA: 0x00424BC8 File Offset: 0x00423BC8
	public spr\u25FD()
	{
		this.ᜐ = (this.\u1714 = 1f);
	}

	// Token: 0x060052B6 RID: 21174 RVA: 0x00424BF0 File Offset: 0x00423BF0
	public spr\u25FD(float A_0, float A_1, float A_2, float A_3, float A_4, float A_5)
	{
		this.ᜐ = A_0;
		this.\u1713 = A_1;
		this.ᜑ = A_2;
		this.\u1714 = A_3;
		this.\u1712 = A_4;
		this.\u1715 = A_5;
		this.ᜁ();
	}

	// Token: 0x060052B7 RID: 21175 RVA: 0x00424C38 File Offset: 0x00423C38
	public bool ᜈ()
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.\u1714 == 1f)
				{
					num = 1;
					continue;
				}
				return false;
			case 1:
				goto IL_00AC;
			case 2:
				if (this.\u1713 != 0f)
				{
					return false;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00AC;
				default:
					if (false)
					{
					}
					num = 7;
					continue;
				}
				break;
			case 4:
				if (this.ᜑ == 0f)
				{
					num = 6;
					continue;
				}
				return false;
			case 5:
				num = 2;
				continue;
			case 6:
				num = 0;
				continue;
			case 7:
				num = 4;
				continue;
			case 8:
				if (true)
				{
				}
				if (this.\u1712 == 0f)
				{
					num = 9;
					continue;
				}
				return false;
			case 9:
				goto IL_0084;
			}
			if (this.ᜐ == 1f)
			{
				num = 5;
				continue;
			}
			return false;
			IL_00AC:
			num = 8;
		}
		IL_0084:
		return this.\u1715 == 0f;
	}

	// Token: 0x060052B8 RID: 21176 RVA: 0x00424D6C File Offset: 0x00423D6C
	public double \u1715()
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
		return (double)(this.ᜐ * this.\u1714 - this.ᜑ * this.\u1713);
	}

	// Token: 0x060052B9 RID: 21177 RVA: 0x00424DC4 File Offset: 0x00423DC4
	public float ᜏ()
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
		return this.ᜐ;
	}

	// Token: 0x060052BA RID: 21178 RVA: 0x00424E08 File Offset: 0x00423E08
	public float \u1712()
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
		return this.\u1713;
	}

	// Token: 0x060052BB RID: 21179 RVA: 0x00424E4C File Offset: 0x00423E4C
	public float \u1714()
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
		return this.ᜑ;
	}

	// Token: 0x060052BC RID: 21180 RVA: 0x00424E90 File Offset: 0x00423E90
	public float ᜌ()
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
		return this.\u1714;
	}

	// Token: 0x060052BD RID: 21181 RVA: 0x00424ED4 File Offset: 0x00423ED4
	public float ᜊ()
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
		return this.\u1712;
	}

	// Token: 0x060052BE RID: 21182 RVA: 0x00424F18 File Offset: 0x00423F18
	public float ᜍ()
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
		return this.\u1715;
	}

	// Token: 0x060052BF RID: 21183 RVA: 0x00424F5C File Offset: 0x00423F5C
	public float[] ᜉ()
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
		return new float[] { this.ᜐ, this.\u1713, this.ᜑ, this.\u1714, this.\u1712, this.\u1715 };
	}

	// Token: 0x060052C0 RID: 21184 RVA: 0x00424FD8 File Offset: 0x00423FD8
	public static bool ᜀ(spr\u25FD A_0)
	{
		while (!spr\u25FD.ᜁ(A_0, null))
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
				if (true)
				{
				}
				return A_0.ᜈ();
			}
		}
		return true;
	}

	// Token: 0x060052C1 RID: 21185 RVA: 0x00425028 File Offset: 0x00424028
	public static spr\u25FD ᜀ(RectangleF A_0, RectangleF A_1)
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
		spr\u25FD spr_u25FD = new spr\u25FD();
		float num = A_0.X + A_0.Width / 2f;
		float num2 = A_0.Y + A_0.Height / 2f;
		spr_u25FD.ᜀ(-num, -num2);
		float num3 = A_1.Width / A_0.Width;
		float num4 = A_1.Height / A_0.Height;
		spr_u25FD.ᜁ(num3, num4, MatrixOrder.Append);
		float num5 = A_1.X + A_1.Width / 2f;
		float num6 = A_1.Y + A_1.Height / 2f;
		spr_u25FD.ᜀ(num5, num6, MatrixOrder.Append);
		return spr_u25FD;
	}

	// Token: 0x060052C2 RID: 21186 RVA: 0x00425104 File Offset: 0x00424104
	public static spr\u25FD ᜀ(RectangleF A_0, PointF[] A_1)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0097;
				case 2:
					goto IL_0069;
				case 3:
					if (A_1.Length != 3)
					{
						num2 = 0;
						continue;
					}
					goto IL_00B7;
				}
				if (A_1 == null)
				{
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0097;
					default:
						if (false)
						{
						}
						num2 = 2;
						break;
					}
				}
				else
				{
					num2 = 3;
				}
			}
			IL_0069:
			throw new ArgumentNullException(PdfNamedAction.b("\ue88bﶍ\ue48f슑\uf593\ue495聯\uf699\uf09bﮝ첟춡쎣풥즧잩", num));
			IL_0097:
			throw new ArgumentException(PdfNamedAction.b("\udc8b\uef8d\ue28f\uf391\uf893歹ﶗ\uf699\uf39b劣튟쎡즣蚥\ud8a7얩얫삭쒯솱钳ힵ쪷좹\uddbb잽\ue0bf뇁곃꧅뷇ꛉ\ua8cb\ueecd돏뷑뫓ꋕ맗동닛ﻝ폟싡铣觥臧蓩飫鷭\udeef", num));
			IL_00B7:
			PointF pointF = A_1[0];
			PointF pointF2 = A_1[1];
			PointF pointF3 = A_1[2];
			float num3 = (pointF2.X - pointF.X) / A_0.Width;
			float num4 = (pointF2.Y - pointF.Y) / A_0.Width;
			float num5 = (pointF3.X - pointF.X) / A_0.Height;
			float num6 = (pointF3.Y - pointF.Y) / A_0.Height;
			float num7 = pointF.X - (num3 * A_0.Left + num5 * A_0.Top);
			float num8 = pointF.Y - (num4 * A_0.Left + num6 * A_0.Top);
			return new spr\u25FD(num3, num4, num5, num6, num7, num8);
		}
		}
	}

	// Token: 0x060052C3 RID: 21187 RVA: 0x004252A0 File Offset: 0x004242A0
	public void ᜀ(PointF[] A_0, int A_1, int A_2)
	{
		for (;;)
		{
			IL_0024:
			int num;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0091:
				goto IL_00BD;
			default:
				if (false)
				{
				}
				num = A_1 + A_2;
				if (true)
				{
				}
				num2 = 0;
				break;
			}
			for (;;)
			{
				IL_0002:
				int num3;
				switch (num2)
				{
				case 0:
					if (num > A_0.Length)
					{
						num2 = 3;
						continue;
					}
					goto IL_0093;
				case 1:
					return;
				case 2:
					if (num3 >= num)
					{
						num2 = 1;
						continue;
					}
					A_0[num3] = this.ᜀ(A_0[num3]);
					num3++;
					num2 = 4;
					continue;
				case 3:
					num = A_0.Length;
					num2 = 5;
					continue;
				case 4:
					goto IL_0091;
				case 5:
					goto IL_0093;
				case 6:
					goto IL_00A0;
				}
				goto IL_0024;
				IL_0093:
				num3 = A_1;
				num2 = 6;
			}
			IL_00A0:
			IL_00BD:
			num2 = 2;
			goto IL_0002;
		}
	}

	// Token: 0x060052C4 RID: 21188 RVA: 0x00425388 File Offset: 0x00424388
	public PointF ᜀ(PointF A_0)
	{
		switch (0)
		{
		default:
		{
			PointF pointF;
			for (;;)
			{
				pointF = new PointF(A_0.X, A_0.Y);
				int u = this.\u1716;
				float x = pointF.X;
				float y = pointF.Y;
				int num = u;
				int num2 = 7;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return pointF;
					case 1:
						return pointF;
					case 2:
						return pointF;
					case 3:
						num2 = 10;
						continue;
					case 4:
						return pointF;
					case 5:
						return pointF;
					case 6:
						return pointF;
					case 7:
						switch (num)
						{
						case 0:
							return pointF;
						case 1:
							pointF = new PointF(x + this.\u1712, y + this.\u1715);
							num2 = 0;
							continue;
						case 2:
							if (true)
							{
							}
							pointF = new PointF(x * this.ᜐ, y * this.\u1714);
							num2 = 5;
							continue;
						case 3:
							pointF = new PointF(x * this.ᜐ + this.\u1712, y * this.\u1714 + this.\u1715);
							num2 = 9;
							continue;
						case 4:
							pointF = new PointF(y * this.ᜑ, x * this.\u1713);
							num2 = 2;
							continue;
						case 5:
							break;
						case 6:
							pointF = new PointF(x * this.ᜐ + y * this.ᜑ, x * this.\u1713 + y * this.\u1714);
							num2 = 8;
							continue;
						case 7:
							pointF = new PointF(x * this.ᜐ + y * this.ᜑ + this.\u1712, x * this.\u1713 + y * this.\u1714 + this.\u1715);
							num2 = 6;
							continue;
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
								num2 = 3;
								continue;
							}
							break;
						}
						pointF = new PointF(y * this.ᜑ + this.\u1712, x * this.\u1713 + this.\u1715);
						num2 = 1;
						continue;
					case 8:
						return pointF;
					case 9:
						return pointF;
					case 10:
						this.ᜀ();
						num2 = 4;
						continue;
					}
					break;
				}
			}
			return pointF;
		}
		}
	}

	// Token: 0x060052C5 RID: 21189 RVA: 0x00425600 File Offset: 0x00424600
	public void ᜀ(PointF[] A_0)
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

	// Token: 0x060052C6 RID: 21190 RVA: 0x00425648 File Offset: 0x00424648
	public spr\u25FD \u1713()
	{
		int num = 17;
		if (true)
		{
		}
		double num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			num2 = this.\u1715();
			if (num2 == 0.0)
			{
				throw new InvalidOperationException(PdfNamedAction.b("첎\uf090ﶒ는\ue396릘\uf29a\uf39c\ue99e쒠톢톤螦\udda8\ud9aa첬솮슰햲\udab4얶풸", num));
			}
			break;
		}
		double num3 = (double)this.\u1714 / num2;
		double num4 = (double)(-(double)this.\u1713) / num2;
		double num5 = (double)(-(double)this.ᜑ) / num2;
		double num6 = (double)this.ᜐ / num2;
		double num7 = (double)(this.ᜑ * this.\u1715 - this.\u1712 * this.\u1714) / num2;
		double num8 = (double)(-(double)this.ᜐ * this.\u1715 + this.\u1713 * this.\u1712) / num2;
		return new spr\u25FD((float)num3, (float)num4, (float)num5, (float)num6, (float)num7, (float)num8);
	}

	// Token: 0x060052C7 RID: 21191 RVA: 0x00425738 File Offset: 0x00424738
	public RectangleF ᜀ(RectangleF A_0)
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
		PointF pointF = this.ᜀ(new PointF(A_0.Left, A_0.Top));
		PointF pointF2 = this.ᜀ(new PointF(A_0.Right, A_0.Bottom));
		return sprὍ.ᜁ(new PointF[] { pointF, pointF2 });
	}

	// Token: 0x060052C8 RID: 21192 RVA: 0x004257D0 File Offset: 0x004247D0
	public void ᜁ(float A_0, float A_1, MatrixOrder A_2)
	{
		int num = 15;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.\u1712 *= A_0;
				this.\u1715 *= A_1;
				num = 4;
				continue;
			case 1:
				goto IL_00F3;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01A7;
				default:
					goto IL_012E;
				}
				break;
			case 3:
				goto IL_0199;
			case 4:
				goto IL_0197;
			case 5:
				num = 14;
				continue;
			case 6:
				this.ᜐ *= A_0;
				this.\u1714 *= A_1;
				num = 1;
				continue;
			case 7:
				if ((this.\u1716 & 1) != 0)
				{
					num = 0;
					continue;
				}
				goto IL_01FC;
			case 8:
				if ((this.\u1716 & 4) != 0)
				{
					num = 9;
					continue;
				}
				this.ᜐ *= A_0;
				this.\u1714 *= A_1;
				num = 11;
				continue;
			case 9:
				this.ᜑ *= A_0;
				this.\u1713 *= A_1;
				num = 10;
				continue;
			case 10:
				if ((this.\u1716 & 2) != 0)
				{
					num = 6;
					continue;
				}
				goto IL_00F3;
			case 11:
				goto IL_00F3;
			case 12:
				goto IL_01D4;
			case 13:
				if (true)
				{
				}
				if (this.\u1716 != 1)
				{
					num = 5;
					continue;
				}
				goto IL_0199;
			case 14:
				if (this.\u1716 == 0)
				{
					num = 3;
					continue;
				}
				goto IL_01D4;
			}
			if (A_2 == MatrixOrder.Prepend)
			{
				num = 2;
				continue;
			}
			num = 13;
			continue;
			IL_00F3:
			num = 7;
			continue;
			IL_01A7:
			num = 12;
			continue;
			IL_0199:
			this.\u1716 |= 2;
			goto IL_01A7;
			IL_01D4:
			num = 8;
		}
		IL_012E:
		if (false)
		{
		}
		this.ᜁ(A_0, A_1);
		return;
		IL_0197:
		IL_01FC:
		this.\u1717 = -1;
	}

	// Token: 0x060052C9 RID: 21193 RVA: 0x004259E0 File Offset: 0x004249E0
	public void ᜁ(float A_0, float A_1)
	{
		int num;
		for (;;)
		{
			num = this.\u1716;
			int num2 = 22;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					goto IL_02AB;
				case 1:
					if (this.\u1714 == 1f)
					{
						num2 = 23;
						continue;
					}
					goto IL_02BD;
				case 2:
					return;
				case 3:
					if (A_1 != 1f)
					{
						num2 = 15;
						continue;
					}
					goto IL_0330;
				case 4:
					goto IL_011A;
				case 5:
					if (this.\u1713 == 0f)
					{
						num2 = 25;
						continue;
					}
					return;
				case 6:
					goto IL_00CF;
				case 7:
					this.ᜐ *= A_0;
					this.\u1714 *= A_1;
					num2 = 6;
					continue;
				case 8:
					switch (num3)
					{
					case 0:
					case 1:
						this.ᜐ = A_0;
						this.\u1714 = A_1;
						num2 = 16;
						continue;
					case 2:
					case 3:
						num2 = 10;
						continue;
					case 4:
					case 5:
					case 6:
					case 7:
						this.ᜑ *= A_1;
						this.\u1713 *= A_0;
						num2 = 20;
						continue;
					default:
						num2 = 17;
						continue;
					}
					break;
				case 9:
					if (this.ᜐ == 1f)
					{
						num2 = 26;
						continue;
					}
					goto IL_0202;
				case 10:
					if (this.ᜐ == 1f)
					{
						num2 = 27;
						continue;
					}
					goto IL_02BD;
				case 11:
					if (this.\u1714 == 1f)
					{
						num2 = 18;
						continue;
					}
					goto IL_0202;
				case 12:
					num2 = 5;
					continue;
				case 13:
					this.\u1717 = ((num == 0) ? 0 : 1);
					num2 = 19;
					continue;
				case 14:
					goto IL_032E;
				case 15:
					goto IL_0313;
				case 16:
					if (A_0 == 1f)
					{
						num2 = 24;
						continue;
					}
					goto IL_0313;
				case 17:
					num2 = 4;
					continue;
				case 18:
					num2 = 13;
					continue;
				case 19:
					goto IL_0236;
				case 20:
					if (this.ᜑ == 0f)
					{
						num2 = 12;
						continue;
					}
					return;
				case 21:
					goto IL_0236;
				case 22:
					if ((num & 2) != 0)
					{
						num2 = 7;
						continue;
					}
					goto IL_00CF;
				case 23:
					num = (this.\u1716 = num & 1);
					num2 = 0;
					continue;
				case 24:
					num2 = 3;
					continue;
				case 25:
					num &= 1;
					num2 = 9;
					continue;
				case 26:
					num2 = 11;
					continue;
				case 27:
					num2 = 1;
					continue;
				}
				break;
				IL_00CF:
				num3 = num;
				num2 = 8;
				continue;
				IL_0202:
				num |= 2;
				this.\u1717 = -1;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_032E;
				default:
					if (false)
					{
					}
					num2 = 21;
					continue;
				}
				IL_0236:
				this.\u1716 = num;
				num2 = 2;
				continue;
				IL_0313:
				this.\u1716 = num | 2;
				this.\u1717 = -1;
				num2 = 14;
			}
		}
		IL_011A:
		this.ᜀ();
		return;
		IL_02AB:
		this.\u1717 = ((num == 0) ? 0 : 1);
		return;
		IL_02BD:
		this.\u1717 = -1;
		return;
		IL_032E:
		IL_0330:
		if (true)
		{
		}
	}

	// Token: 0x060052CA RID: 21194 RVA: 0x00425D2C File Offset: 0x00424D2C
	public void ᜀ(float A_0, float A_1, MatrixOrder A_2)
	{
		int num = 1;
		for (;;)
		{
			if (true)
			{
			}
			switch (num)
			{
			case 0:
				goto IL_0033;
			case 2:
			{
				int u;
				switch (u)
				{
				case 0:
				case 2:
				case 4:
				case 6:
					goto IL_009A;
				case 1:
				case 3:
				case 5:
				case 7:
					goto IL_00CF;
				default:
					num = 3;
					continue;
				}
				break;
			}
			case 3:
				goto IL_0073;
			}
			if (A_2 == MatrixOrder.Prepend)
			{
				num = 0;
			}
			else
			{
				int u = this.\u1716;
				num = 2;
			}
		}
		IL_0033:
		this.ᜀ(A_0, A_1);
		return;
		IL_0073:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0033;
		default:
			if (false)
			{
			}
			return;
		}
		IL_009A:
		this.\u1712 = A_0;
		this.\u1715 = A_1;
		this.\u1716 |= 1;
		this.\u1717 |= 1;
		return;
		IL_00CF:
		this.\u1712 += A_0;
		this.\u1715 += A_1;
	}

	// Token: 0x060052CB RID: 21195 RVA: 0x00425E24 File Offset: 0x00424E24
	public void ᜀ(float A_0, float A_1)
	{
		for (;;)
		{
			int u = this.\u1716;
			int num = 23;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.\u1715 == 0f)
					{
						num = 19;
						continue;
					}
					return;
				case 1:
					if (A_0 == 0f)
					{
						num = 40;
						continue;
					}
					goto IL_0662;
				case 2:
					if ((double)this.\u1715 != 0.0)
					{
						num = 22;
						continue;
					}
					return;
				case 3:
					num = 25;
					continue;
				case 4:
					goto IL_03C6;
				case 5:
					num = 48;
					continue;
				case 6:
					if ((double)this.\u1712 == 0.0)
					{
						num = 41;
						continue;
					}
					goto IL_06BA;
				case 7:
					goto IL_02BC;
				case 8:
					if ((double)this.\u1715 != 0.0)
					{
						num = 7;
						continue;
					}
					return;
				case 9:
					if ((double)this.\u1715 == 0.0)
					{
						num = 43;
						continue;
					}
					return;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0594;
					default:
						goto IL_0465;
					}
					break;
				case 11:
					goto IL_0662;
				case 12:
					if (A_1 != 0f)
					{
						num = 11;
						continue;
					}
					return;
				case 13:
					num = 9;
					continue;
				case 14:
					goto IL_060E;
				case 15:
					num = 8;
					continue;
				case 16:
					num = 46;
					continue;
				case 17:
					if ((double)this.\u1712 == 0.0)
					{
						num = 3;
						continue;
					}
					return;
				case 18:
					this.\u1717--;
					num = 38;
					continue;
				case 19:
					this.\u1716 = 0;
					this.\u1717 = 0;
					num = 4;
					continue;
				case 20:
					num = 24;
					continue;
				case 21:
					this.\u1716 = 6;
					num = 28;
					continue;
				case 22:
					goto IL_06BA;
				case 23:
					switch (u)
					{
					case 0:
						this.\u1712 = A_0;
						this.\u1715 = A_1;
						num = 1;
						continue;
					case 1:
						this.\u1712 = A_0 + this.\u1712;
						this.\u1715 = A_1 + this.\u1715;
						num = 35;
						continue;
					case 2:
						this.\u1712 = A_0 * this.ᜐ;
						this.\u1715 = A_1 * this.\u1714;
						num = 6;
						continue;
					case 3:
						this.\u1712 = A_0 * this.ᜐ + this.\u1712;
						this.\u1715 = A_1 * this.\u1714 + this.\u1715;
						num = 33;
						continue;
					case 4:
						this.\u1712 = A_1 * this.ᜑ;
						this.\u1715 = A_0 * this.\u1713;
						num = 37;
						continue;
					case 5:
						this.\u1712 = A_1 * this.ᜑ + this.\u1712;
						this.\u1715 = A_0 * this.\u1713 + this.\u1715;
						num = 32;
						continue;
					case 6:
						this.\u1712 = A_0 * this.ᜐ + A_1 * this.ᜑ;
						this.\u1715 = A_0 * this.\u1713 + A_1 * this.\u1714;
						num = 36;
						continue;
					case 7:
						this.\u1712 = A_0 * this.ᜐ + A_1 * this.ᜑ + this.\u1712;
						this.\u1715 = A_0 * this.\u1713 + A_1 * this.\u1714 + this.\u1715;
						num = 17;
						continue;
					default:
						num = 5;
						continue;
					}
					break;
				case 24:
					if ((double)this.\u1715 == 0.0)
					{
						num = 45;
						continue;
					}
					return;
				case 25:
					if ((double)this.\u1715 == 0.0)
					{
						num = 21;
						continue;
					}
					return;
				case 26:
					goto IL_067B;
				case 27:
					this.\u1717--;
					num = 34;
					continue;
				case 28:
					if (this.\u1717 != -1)
					{
						num = 27;
						continue;
					}
					return;
				case 29:
					this.\u1717--;
					num = 10;
					continue;
				case 30:
					return;
				case 31:
					if (this.\u1717 != -1)
					{
						goto IL_0594;
					}
					return;
				case 32:
					if ((double)this.\u1712 == 0.0)
					{
						num = 13;
						continue;
					}
					return;
				case 33:
					if ((double)this.\u1712 == 0.0)
					{
						num = 20;
						continue;
					}
					return;
				case 34:
					goto IL_01EB;
				case 35:
					if (true)
					{
					}
					if (this.\u1712 == 0f)
					{
						num = 44;
						continue;
					}
					return;
				case 36:
					if ((double)this.\u1712 == 0.0)
					{
						num = 15;
						continue;
					}
					goto IL_02BC;
				case 37:
					if ((double)this.\u1712 == 0.0)
					{
						num = 16;
						continue;
					}
					goto IL_060E;
				case 38:
					goto IL_0431;
				case 39:
					goto IL_02DC;
				case 40:
					num = 12;
					continue;
				case 41:
					num = 2;
					continue;
				case 42:
					goto IL_06DA;
				case 43:
					this.\u1716 = 4;
					num = 47;
					continue;
				case 44:
					num = 0;
					continue;
				case 45:
					this.\u1716 = 2;
					num = 31;
					continue;
				case 46:
					if ((double)this.\u1715 != 0.0)
					{
						num = 14;
						continue;
					}
					return;
				case 47:
					if (this.\u1717 != -1)
					{
						num = 18;
						continue;
					}
					return;
				case 48:
					goto IL_02EF;
				}
				break;
				IL_02BC:
				this.\u1716 = 7;
				this.\u1717 |= 1;
				num = 39;
				continue;
				IL_0594:
				num = 29;
				continue;
				IL_060E:
				this.\u1716 = 5;
				this.\u1717 |= 1;
				num = 30;
				continue;
				IL_0662:
				this.\u1716 = 1;
				this.\u1717 = 1;
				num = 26;
				continue;
				IL_06BA:
				this.\u1716 = 3;
				this.\u1717 |= 1;
				num = 42;
			}
		}
		IL_01EB:
		return;
		IL_02DC:
		return;
		IL_02EF:
		this.ᜀ();
		return;
		IL_03C6:
		return;
		IL_0431:
		return;
		IL_0465:
		if (false)
		{
		}
		return;
		IL_067B:
		return;
		IL_06DA:;
	}

	// Token: 0x060052CC RID: 21196 RVA: 0x00426518 File Offset: 0x00425518
	public void ᜀ(spr\u25FD A_0, MatrixOrder A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 24;
			int num2;
			float num5;
			float num6;
			float num7;
			float num9;
			float num10;
			float num11;
			float num12;
			int u;
			for (;;)
			{
				int num3;
				int num13;
				switch (num)
				{
				case 0:
					goto IL_06A8;
				case 1:
					if (num2 == 3)
					{
						goto IL_00EE;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_05AA;
					default:
						if (false)
						{
						}
						num = 14;
						continue;
					}
					break;
				case 2:
					goto IL_0256;
				case 3:
					switch (num3)
					{
					case 0:
						return;
					case 1:
					{
						int num4 = num2;
						num = 20;
						continue;
					}
					case 2:
						num = 32;
						continue;
					case 3:
						goto IL_03C5;
					case 4:
						num = 36;
						continue;
					default:
						num = 5;
						continue;
					}
					break;
				case 4:
					goto IL_0151;
				case 5:
					if (true)
					{
					}
					num = 17;
					continue;
				case 6:
					if (num2 == 0)
					{
						num = 22;
						continue;
					}
					goto IL_0498;
				case 7:
					num = 15;
					continue;
				case 8:
					if ((num2 & 1) != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0650;
				case 9:
					this.\u1712 *= num5;
					this.\u1715 *= num6;
					num = 10;
					continue;
				case 10:
					goto IL_0591;
				case 11:
				{
					num7 = this.\u1712;
					float num8 = this.\u1715;
					num9 = num9 + num7 * num5 + num8 * num10;
					num11 = num11 + num7 * num12 + num8 * num6;
					num = 4;
					continue;
				}
				case 12:
					this.ᜀ();
					num = 37;
					continue;
				case 13:
					num = 35;
					continue;
				case 14:
					num = 29;
					continue;
				case 15:
					if (num2 != 0)
					{
						num = 27;
						continue;
					}
					goto IL_00EE;
				case 16:
					goto IL_00E9;
				case 17:
					goto IL_03C5;
				case 18:
					goto IL_0419;
				case 19:
					goto IL_0596;
				case 20:
				{
					int num4;
					switch (num4)
					{
					case 0:
					case 2:
					case 4:
					case 6:
						goto IL_0367;
					case 1:
					case 3:
					case 5:
					case 7:
						goto IL_012A;
					default:
						num = 39;
						continue;
					}
					break;
				}
				case 21:
					num = 12;
					continue;
				case 22:
					goto IL_0399;
				case 23:
					goto IL_0104;
				case 25:
					goto IL_0109;
				case 26:
					goto IL_0498;
				case 27:
					num = 1;
					continue;
				case 28:
					if ((num2 & 4) != 0)
					{
						num = 44;
						continue;
					}
					this.ᜐ *= num5;
					this.\u1714 *= num6;
					num = 38;
					continue;
				case 29:
					if (num2 == 2)
					{
						num = 30;
						continue;
					}
					goto IL_0724;
				case 30:
					goto IL_00EE;
				case 31:
					num = 6;
					continue;
				case 32:
					if (num2 != 1)
					{
						num = 31;
						continue;
					}
					goto IL_0399;
				case 33:
					if ((num2 & 1) != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0151;
				case 34:
					if ((num2 & 2) != 0)
					{
						num = 40;
						continue;
					}
					goto IL_0419;
				case 35:
					if (num2 == 4)
					{
						num = 25;
						continue;
					}
					goto IL_0596;
				case 36:
					if (num2 != 5)
					{
						num = 13;
						continue;
					}
					goto IL_0109;
				case 37:
					goto IL_032C;
				case 38:
					goto IL_0419;
				case 39:
					return;
				case 40:
					this.ᜐ *= num5;
					this.\u1714 *= num6;
					num = 18;
					continue;
				case 41:
					if (num2 != 1)
					{
						goto IL_05AA;
					}
					goto IL_00EE;
				case 42:
					goto IL_0315;
				case 43:
					switch (num13)
					{
					case 0:
					case 1:
						goto IL_06D2;
					case 2:
					case 3:
						this.\u1712 = num9;
						this.\u1715 = num11;
						num7 = this.ᜐ;
						this.ᜐ = num7 * num5;
						this.\u1713 = num7 * num12;
						num7 = this.\u1714;
						this.ᜑ = num7 * num10;
						this.\u1714 = num7 * num6;
						num = 2;
						continue;
					case 4:
					case 5:
						this.\u1712 = num9;
						this.\u1715 = num11;
						num7 = this.\u1713;
						this.ᜐ = num7 * num10;
						this.\u1713 = num7 * num6;
						num7 = this.ᜑ;
						this.ᜑ = num7 * num5;
						this.\u1714 = num7 * num12;
						num = 0;
						continue;
					case 6:
					case 7:
					{
						this.\u1712 = num9;
						this.\u1715 = num11;
						num7 = this.ᜐ;
						float num8 = this.\u1713;
						this.ᜐ = num7 * num5 + num8 * num10;
						this.\u1713 = num7 * num12 + num8 * num6;
						num7 = this.ᜑ;
						num8 = this.\u1714;
						this.ᜑ = num7 * num5 + num8 * num10;
						this.\u1714 = num7 * num12 + num8 * num6;
						num = 42;
						continue;
					}
					default:
						num = 21;
						continue;
					}
					break;
				case 44:
					this.ᜑ *= num5;
					this.\u1713 *= num6;
					num = 34;
					continue;
				}
				if (A_1 == MatrixOrder.Prepend)
				{
					num = 16;
					continue;
				}
				num2 = this.\u1716;
				u = A_0.\u1716;
				num3 = u;
				num = 3;
				continue;
				IL_00EE:
				this.\u1716 = num2 ^ 4;
				num = 23;
				continue;
				IL_0109:
				num2 |= 2;
				this.\u1716 = num2 ^ 4;
				num = 19;
				continue;
				IL_0151:
				num13 = num2;
				num = 43;
				continue;
				IL_0399:
				this.\u1716 = num2 | 2;
				num = 26;
				continue;
				IL_03C5:
				num5 = A_0.ᜐ;
				num10 = A_0.ᜑ;
				num9 = A_0.\u1712;
				num12 = A_0.\u1713;
				num6 = A_0.\u1714;
				num11 = A_0.\u1715;
				num = 33;
				continue;
				IL_0419:
				num = 8;
				continue;
				IL_0498:
				num5 = A_0.ᜐ;
				num6 = A_0.\u1714;
				num = 28;
				continue;
				IL_0596:
				num = 41;
				continue;
				IL_05AA:
				num = 7;
			}
			IL_00E9:
			this.ᜁ(A_0);
			return;
			IL_0104:
			goto IL_0724;
			IL_012A:
			this.\u1712 += A_0.\u1712;
			this.\u1715 += A_0.\u1715;
			return;
			IL_0256:
			IL_0315:
			IL_032C:
			goto IL_0798;
			IL_0367:
			this.\u1712 = A_0.\u1712;
			this.\u1715 = A_0.\u1715;
			this.\u1716 = num2 | 1;
			this.\u1717 |= 1;
			return;
			IL_0591:
			IL_0650:
			this.\u1717 = -1;
			return;
			IL_06A8:
			goto IL_0798;
			IL_06D2:
			this.\u1712 = num9;
			this.\u1715 = num11;
			this.ᜐ = num5;
			this.\u1713 = num12;
			this.ᜑ = num10;
			this.\u1714 = num6;
			this.\u1716 = num2 | u;
			this.\u1717 = -1;
			return;
			IL_0724:
			num10 = A_0.ᜑ;
			num12 = A_0.\u1713;
			num7 = this.ᜐ;
			this.ᜐ = this.\u1713 * num10;
			this.\u1713 = num7 * num12;
			num7 = this.ᜑ;
			this.ᜑ = this.\u1714 * num10;
			this.\u1714 = num7 * num12;
			num7 = this.\u1712;
			this.\u1712 = this.\u1715 * num10;
			this.\u1715 = num7 * num12;
			this.\u1717 = -1;
			return;
			IL_0798:
			this.ᜁ();
			return;
		}
		}
	}

	// Token: 0x060052CD RID: 21197 RVA: 0x00426CC4 File Offset: 0x00425CC4
	public void ᜁ(spr\u25FD A_0)
	{
		switch (0)
		{
		default:
		{
			int u;
			int u2;
			float num3;
			float num4;
			float num5;
			float u3;
			float num6;
			float u4;
			float u5;
			for (;;)
			{
				u = this.\u1716;
				u2 = A_0.\u1716;
				if (true)
				{
				}
				int num = 22;
				for (;;)
				{
					int num2;
					switch (num)
					{
					case 0:
						goto IL_0438;
					case 1:
						this.\u1716 = u | u2;
						num = 17;
						continue;
					case 2:
						num = 24;
						continue;
					case 3:
						if ((u2 & 1) != 0)
						{
							num = 15;
							continue;
						}
						goto IL_02E7;
					case 4:
						switch (num2)
						{
						case 1:
							goto IL_0555;
						case 2:
						case 3:
							num3 = this.ᜐ;
							this.ᜐ = num4 * num3;
							this.ᜑ = num5 * num3;
							this.\u1712 += u3 * num3;
							num3 = this.\u1714;
							this.\u1713 = num6 * num3;
							this.\u1714 = u4 * num3;
							this.\u1715 += u5 * num3;
							num = 8;
							continue;
						case 4:
						case 5:
							num3 = this.ᜑ;
							this.ᜐ = num6 * num3;
							this.ᜑ = u4 * num3;
							this.\u1712 += u5 * num3;
							num3 = this.\u1713;
							this.\u1713 = num4 * num3;
							this.\u1714 = num5 * num3;
							this.\u1715 += u3 * num3;
							num = 5;
							continue;
						case 6:
						case 7:
							num = 14;
							continue;
						default:
							num = 9;
							continue;
						}
						break;
					case 5:
						goto IL_037A;
					case 6:
						this.ᜀ();
						num = 16;
						continue;
					case 7:
						this.ᜑ = A_0.ᜑ;
						this.\u1713 = A_0.\u1713;
						num = 12;
						continue;
					case 8:
						goto IL_02D1;
					case 9:
						num = 6;
						continue;
					case 10:
						num = 18;
						continue;
					case 11:
					{
						int num7;
						switch (num7)
						{
						case 0:
							return;
						case 1:
							goto IL_0396;
						case 2:
							goto IL_0487;
						case 3:
							goto IL_00BB;
						case 4:
						{
							int num8 = u;
							num = 23;
							continue;
						}
						default:
							num = 0;
							continue;
						}
						break;
					}
					case 12:
						goto IL_03D9;
					case 13:
						goto IL_052E;
					case 14:
						if (u == 6)
						{
							num = 1;
							continue;
						}
						goto IL_01AD;
					case 15:
						this.\u1712 = A_0.\u1712;
						this.\u1715 = A_0.\u1715;
						num = 20;
						continue;
					case 16:
						goto IL_0391;
					case 17:
						goto IL_0460;
					case 18:
						goto IL_00BB;
					case 19:
						this.ᜐ = A_0.ᜐ;
						this.\u1714 = A_0.\u1714;
						num = 13;
						continue;
					case 20:
						goto IL_02E7;
					case 21:
						goto IL_00BB;
					case 22:
					{
						if (u == 0)
						{
							num = 2;
							continue;
						}
						int num7 = u2;
						num = 11;
						continue;
					}
					case 23:
					{
						int num8;
						switch (num8)
						{
						case 1:
							goto IL_061A;
						case 2:
						case 3:
							goto IL_04E0;
						case 4:
						case 5:
							goto IL_05CC;
						case 6:
						case 7:
							goto IL_012F;
						default:
							num = 10;
							continue;
						}
						break;
					}
					case 24:
						if ((u2 & 2) != 0)
						{
							num = 19;
							continue;
						}
						goto IL_052E;
					case 25:
						if ((u2 & 4) != 0)
						{
							num = 7;
							continue;
						}
						goto IL_03D9;
					}
					break;
					IL_00BB:
					num4 = A_0.ᜐ;
					num5 = A_0.ᜑ;
					u3 = A_0.\u1712;
					num6 = A_0.\u1713;
					u4 = A_0.\u1714;
					u5 = A_0.\u1715;
					num2 = u;
					num = 4;
					continue;
					IL_03D9:
					num = 3;
					continue;
					IL_0438:
					num = 21;
					continue;
					IL_02E7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0438;
					default:
						goto IL_02FD;
					}
					IL_052E:
					num = 25;
				}
			}
			IL_012F:
			num5 = A_0.ᜑ;
			num6 = A_0.\u1713;
			num3 = this.ᜐ;
			this.ᜐ = this.ᜑ * num6;
			this.ᜑ = num3 * num5;
			num3 = this.\u1713;
			this.\u1713 = this.\u1714 * num6;
			this.\u1714 = num3 * num5;
			this.\u1717 = -1;
			return;
			IL_01AD:
			num3 = this.ᜐ;
			float u6 = this.ᜑ;
			this.ᜐ = num4 * num3 + num6 * u6;
			this.ᜑ = num5 * num3 + u4 * u6;
			this.\u1712 = this.\u1712 + u3 * num3 + u5 * u6;
			num3 = this.\u1713;
			u6 = this.\u1714;
			this.\u1713 = num4 * num3 + num6 * u6;
			this.\u1714 = num5 * num3 + u4 * u6;
			this.\u1715 = this.\u1715 + u3 * num3 + u5 * u6;
			this.\u1717 = -1;
			return;
			IL_02D1:
			goto IL_0657;
			IL_02FD:
			if (false)
			{
			}
			this.\u1716 = u2;
			this.\u1717 = A_0.\u1717;
			return;
			IL_037A:
			IL_0391:
			goto IL_0657;
			IL_0396:
			this.ᜀ(A_0.\u1712, A_0.\u1715);
			return;
			IL_0460:
			goto IL_01AD;
			IL_0487:
			this.ᜁ(A_0.ᜐ, A_0.\u1714);
			return;
			IL_04E0:
			this.ᜑ = this.ᜐ * A_0.ᜑ;
			this.ᜐ = 0f;
			this.\u1713 = this.\u1714 * A_0.\u1713;
			this.\u1714 = 0f;
			this.\u1716 = u ^ 6;
			this.\u1717 = -1;
			return;
			IL_0555:
			this.ᜐ = num4;
			this.ᜑ = num5;
			this.\u1712 += u3;
			this.\u1713 = num6;
			this.\u1714 = u4;
			this.\u1715 += u5;
			this.\u1716 = u2 | 1;
			this.\u1717 = -1;
			return;
			IL_05CC:
			this.ᜐ = this.ᜑ * A_0.\u1713;
			this.ᜑ = 0f;
			this.\u1714 = this.\u1713 * A_0.ᜑ;
			this.\u1713 = 0f;
			this.\u1716 = u ^ 6;
			this.\u1717 = -1;
			return;
			IL_061A:
			this.ᜐ = 0f;
			this.ᜑ = A_0.ᜑ;
			this.\u1713 = A_0.\u1713;
			this.\u1714 = 0f;
			this.\u1716 = 5;
			this.\u1717 = -1;
			return;
			IL_0657:
			this.ᜁ();
			return;
		}
		}
	}

	// Token: 0x060052CE RID: 21198 RVA: 0x00427330 File Offset: 0x00426330
	public void ᜀ(float A_0, MatrixOrder A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 7;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 1:
					if (A_0 == -270f)
					{
						num = 13;
						continue;
					}
					num = 9;
					continue;
				case 2:
					goto IL_0118;
				case 3:
				{
					if (true)
					{
					}
					float u = this.ᜐ;
					float num2 = this.\u1713;
					double num3;
					double num4;
					this.ᜐ = (float)(num3 * (double)u - num4 * (double)num2);
					this.\u1713 = (float)(num4 * (double)u + num3 * (double)num2);
					u = this.ᜑ;
					num2 = this.\u1714;
					this.ᜑ = (float)(num3 * (double)u - num4 * (double)num2);
					this.\u1714 = (float)(num4 * (double)u + num3 * (double)num2);
					u = this.\u1712;
					num2 = this.\u1715;
					this.\u1712 = (float)(num3 * (double)u - num4 * (double)num2);
					this.\u1715 = (float)(num4 * (double)u + num3 * (double)num2);
					this.ᜁ();
					num = 10;
					continue;
				}
				case 4:
					if (A_1 == MatrixOrder.Prepend)
					{
						num = 8;
						continue;
					}
					num = 15;
					continue;
				case 5:
					goto IL_00F5;
				case 6:
					goto IL_00C1;
				case 8:
					goto IL_00F3;
				case 9:
					if (A_0 != -90f)
					{
						num = 11;
						continue;
					}
					goto IL_0265;
				case 10:
					goto IL_01BF;
				case 11:
					num = 18;
					continue;
				case 12:
				{
					double num3;
					if (num3 != 1.0)
					{
						num = 3;
						continue;
					}
					return;
				}
				case 13:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F5;
					default:
						goto IL_02A5;
					}
					break;
				case 14:
					if (A_0 != 180f)
					{
						num = 5;
						continue;
					}
					goto IL_00CE;
				case 15:
					if (A_0 != 90f)
					{
						num = 0;
						continue;
					}
					goto IL_02AE;
				case 16:
				{
					if (A_0 == -180f)
					{
						num = 2;
						continue;
					}
					double num5 = spr\u2109.ᜄ((double)A_0);
					double num4 = Math.Sin(num5);
					double num3 = Math.Cos(num5);
					num = 12;
					continue;
				}
				case 17:
					return;
				case 18:
					if (A_0 == 270f)
					{
						num = 6;
						continue;
					}
					num = 14;
					continue;
				}
				if (A_0 == 0f)
				{
					num = 17;
					continue;
				}
				num = 4;
				continue;
				IL_00F5:
				num = 16;
			}
			return;
			IL_00C1:
			goto IL_0265;
			IL_00CE:
			this.ᜃ();
			return;
			IL_00F3:
			this.ᜀ(A_0);
			return;
			IL_0118:
			goto IL_00CE;
			IL_01BF:
			return;
			IL_0265:
			this.ᜂ();
			return;
			IL_02A5:
			if (false)
			{
			}
			IL_02AE:
			this.ᜄ();
			return;
		}
		}
	}

	// Token: 0x060052CF RID: 21199 RVA: 0x004275F4 File Offset: 0x004265F4
	public void ᜀ(float A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 12;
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
					{
						float u = this.ᜐ;
						float u2 = this.ᜑ;
						double num2;
						double num3;
						this.ᜐ = (float)(num2 * (double)u + num3 * (double)u2);
						this.ᜑ = (float)(-(float)num3 * (double)u + num2 * (double)u2);
						u = this.\u1713;
						u2 = this.\u1714;
						this.\u1713 = (float)(num2 * (double)u + num3 * (double)u2);
						this.\u1714 = (float)(-(float)num3 * (double)u + num2 * (double)u2);
						this.ᜁ();
						num = 10;
						continue;
					}
					case 1:
						goto IL_00A5;
					case 2:
						num = 1;
						continue;
					case 3:
						goto IL_00F2;
					case 4:
						goto IL_00B9;
					case 5:
						if (A_0 == -270f)
						{
							num = 3;
							continue;
						}
						num = 14;
						continue;
					case 6:
						if (A_0 != 90f)
						{
							num = 9;
							continue;
						}
						goto IL_0253;
					case 7:
						if (A_0 == 270f)
						{
							num = 15;
							continue;
						}
						num = 13;
						continue;
					case 8:
						num = 7;
						continue;
					case 9:
						num = 5;
						continue;
					case 10:
						goto IL_01FC;
					case 11:
						return;
					case 13:
						if (A_0 != 180f)
						{
							num = 2;
							continue;
						}
						goto IL_0224;
					case 14:
						if (A_0 != -90f)
						{
							num = 8;
							continue;
						}
						goto IL_00BE;
					case 15:
						goto IL_024E;
					case 16:
					{
						double num2;
						if (num2 != 1.0)
						{
							num = 0;
							continue;
						}
						return;
					}
					}
					if (A_0 == 0f)
					{
						num = 11;
						continue;
					}
					num = 6;
					continue;
				}
				IL_00A5:
				if (A_0 == -180f)
				{
					num = 4;
				}
				else
				{
					double num4 = spr\u2109.ᜄ((double)A_0);
					double num3 = Math.Sin(num4);
					double num2 = Math.Cos(num4);
					num = 16;
				}
			}
			return;
			IL_00B9:
			goto IL_0224;
			IL_00BE:
			this.ᜅ();
			return;
			IL_00F2:
			goto IL_0253;
			IL_01FC:
			return;
			IL_0224:
			this.ᜆ();
			return;
			IL_024E:
			goto IL_00BE;
			IL_0253:
			if (true)
			{
			}
			this.ᜇ();
			return;
		}
		}
	}

	// Token: 0x060052D0 RID: 21200 RVA: 0x00427864 File Offset: 0x00426864
	public void ᜀ(float A_0, PointF A_1, MatrixOrder A_2)
	{
		if (A_2 == MatrixOrder.Prepend)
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
				this.ᜀ(A_0, A_1);
				return;
			}
		}
		if (true)
		{
		}
		this.ᜀ(-A_1.X, -A_1.Y, MatrixOrder.Append);
		this.ᜀ(A_0, MatrixOrder.Append);
		this.ᜀ(A_1.X, A_1.Y, MatrixOrder.Append);
	}

	// Token: 0x060052D1 RID: 21201 RVA: 0x004278E4 File Offset: 0x004268E4
	public void ᜀ(float A_0, PointF A_1)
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
		this.ᜀ(A_1.X, A_1.Y);
		this.ᜀ(A_0);
		this.ᜀ(-A_1.X, -A_1.Y);
	}

	// Token: 0x060052D2 RID: 21202 RVA: 0x00427950 File Offset: 0x00426950
	private void ᜇ()
	{
		int num;
		for (;;)
		{
			float u = this.ᜐ;
			this.ᜐ = this.ᜑ;
			this.ᜑ = -u;
			u = this.\u1713;
			this.\u1713 = this.\u1714;
			this.\u1714 = -u;
			num = spr\u25FD.ᜏ[this.\u1716];
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00B7;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F1;
					default:
						if (false)
						{
						}
						num -= 2;
						num2 = 0;
						continue;
					}
					break;
				case 2:
					goto IL_00F1;
				case 3:
					if ((num & 6) == 2)
					{
						num2 = 6;
						continue;
					}
					goto IL_010B;
				case 4:
					if (this.\u1714 == 1f)
					{
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					goto IL_010B;
				case 5:
					num2 = 4;
					continue;
				case 6:
					num2 = 2;
					continue;
				}
				break;
				IL_00F1:
				if (this.ᜐ != 1f)
				{
					goto IL_010B;
				}
				num2 = 5;
			}
		}
		IL_00B7:
		IL_010B:
		this.\u1716 = num;
		this.\u1717 = -1;
	}

	// Token: 0x060052D3 RID: 21203 RVA: 0x00427A78 File Offset: 0x00426A78
	private void ᜆ()
	{
		for (;;)
		{
			this.ᜐ = -this.ᜐ;
			this.\u1714 = -this.\u1714;
			int u = this.\u1716;
			int num = 8;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0107;
				case 1:
					goto IL_00F1;
				case 2:
					if (this.ᜐ == 1f)
					{
						num = 6;
						continue;
					}
					goto IL_00F3;
				case 3:
					goto IL_00A2;
				case 4:
					if (this.\u1714 == 1f)
					{
						num = 5;
						continue;
					}
					goto IL_00F3;
				case 5:
					this.\u1716 = u & -3;
					num = 3;
					continue;
				case 6:
					num = 4;
					continue;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						this.ᜑ = -this.ᜑ;
						this.\u1713 = -this.\u1713;
						break;
					}
					num = 1;
					continue;
				case 8:
					if ((u & 4) != 0)
					{
						num = 7;
						continue;
					}
					num = 2;
					continue;
				}
				break;
				IL_00F3:
				this.\u1716 = u | 2;
				num = 0;
			}
		}
		IL_00A2:
		IL_00F1:
		goto IL_0139;
		IL_0107:
		if (true)
		{
		}
		IL_0139:
		this.\u1717 = -1;
	}

	// Token: 0x060052D4 RID: 21204 RVA: 0x00427BC8 File Offset: 0x00426BC8
	private void ᜅ()
	{
		int num;
		for (;;)
		{
			if (true)
			{
			}
			float u = this.ᜐ;
			this.ᜐ = -this.ᜑ;
			this.ᜑ = u;
			u = this.\u1713;
			this.\u1713 = -this.\u1714;
			this.\u1714 = u;
			num = spr\u25FD.ᜏ[this.\u1716];
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 5;
					continue;
				case 1:
					goto IL_00C2;
				case 2:
					goto IL_00F4;
				case 3:
					if ((num & 6) == 2)
					{
						num2 = 4;
						continue;
					}
					goto IL_010E;
				case 4:
					num2 = 2;
					continue;
				case 5:
					if (this.\u1714 == 1f)
					{
						num2 = 6;
						continue;
					}
					goto IL_010E;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F4;
					default:
						if (false)
						{
						}
						num -= 2;
						num2 = 1;
						continue;
					}
					break;
				}
				break;
				IL_00F4:
				if (this.ᜐ != 1f)
				{
					goto IL_010E;
				}
				num2 = 0;
			}
		}
		IL_00C2:
		IL_010E:
		this.\u1716 = num;
		this.\u1717 = -1;
	}

	// Token: 0x060052D5 RID: 21205 RVA: 0x00427CF4 File Offset: 0x00426CF4
	private void ᜄ()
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
		float u = this.ᜐ;
		this.ᜐ = -this.\u1713;
		this.\u1713 = u;
		u = this.ᜑ;
		this.ᜑ = -this.\u1714;
		this.\u1714 = u;
		u = this.\u1712;
		this.\u1712 = -this.\u1715;
		this.\u1715 = u;
		this.ᜁ();
	}

	// Token: 0x060052D6 RID: 21206 RVA: 0x00427D88 File Offset: 0x00426D88
	private void ᜃ()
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
		this.ᜐ = -this.ᜐ;
		this.ᜑ = -this.ᜑ;
		this.\u1713 = -this.\u1713;
		this.\u1714 = -this.\u1714;
		this.\u1712 = -this.\u1712;
		this.\u1715 = -this.\u1715;
		this.ᜁ();
	}

	// Token: 0x060052D7 RID: 21207 RVA: 0x00427E18 File Offset: 0x00426E18
	private void ᜂ()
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
		float u = this.ᜐ;
		this.ᜐ = this.\u1713;
		this.\u1713 = -u;
		u = this.ᜑ;
		this.ᜑ = this.\u1714;
		this.\u1714 = -u;
		u = this.\u1712;
		this.\u1712 = this.\u1715;
		this.\u1715 = -u;
		this.ᜁ();
	}

	// Token: 0x060052D8 RID: 21208 RVA: 0x00427EAC File Offset: 0x00426EAC
	public void ᜋ()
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
		this.ᜐ = (this.\u1714 = 1f);
		this.\u1713 = (this.ᜑ = (this.\u1712 = (this.\u1715 = 0f)));
		this.\u1716 = 0;
		this.\u1717 = 0;
	}

	// Token: 0x060052D9 RID: 21209 RVA: 0x00427F30 File Offset: 0x00426F30
	public spr\u25FD ᜎ()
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
		return new spr\u25FD
		{
			ᜐ = this.ᜐ,
			\u1713 = this.\u1713,
			ᜑ = this.ᜑ,
			\u1714 = this.\u1714,
			\u1712 = this.\u1712,
			\u1715 = this.\u1715,
			\u1716 = this.\u1716,
			\u1717 = this.\u1717
		};
	}

	// Token: 0x060052DA RID: 21210 RVA: 0x00427FD4 File Offset: 0x00426FD4
	public virtual int ᜐ()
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
		long num = (long)this.ᜐ.GetHashCode();
		num = num * 31L + (long)this.ᜑ.GetHashCode();
		num = num * 31L + (long)this.\u1712.GetHashCode();
		num = num * 31L + (long)this.\u1713.GetHashCode();
		num = num * 31L + (long)this.\u1714.GetHashCode();
		num = num * 31L + (long)this.\u1715.GetHashCode();
		return (int)num ^ (int)(num >> 32);
	}

	// Token: 0x060052DB RID: 21211 RVA: 0x00428084 File Offset: 0x00427084
	public virtual bool ᜀ(object A_0)
	{
		if (A_0 is spr\u25FD)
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
				return spr\u25FD.ᜂ(this, (spr\u25FD)A_0);
			}
		}
		return false;
	}

	// Token: 0x060052DC RID: 21212 RVA: 0x004280D8 File Offset: 0x004270D8
	public static bool ᜂ(spr\u25FD A_0, spr\u25FD A_1)
	{
		if (true)
		{
		}
		int num = 8;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (A_0.ᜑ == A_1.ᜑ)
				{
					num = 4;
					continue;
				}
				return false;
			case 1:
				num = 2;
				continue;
			case 2:
				if (A_0.\u1713 == A_1.\u1713)
				{
					num = 13;
					continue;
				}
				return false;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00EB;
				default:
					if (false)
					{
					}
					if (object.ReferenceEquals(null, A_1))
					{
						num = 12;
						continue;
					}
					num = 9;
					continue;
				}
				break;
			case 4:
				num = 7;
				continue;
			case 5:
				if (A_0.\u1712 == A_1.\u1712)
				{
					num = 14;
					continue;
				}
				return false;
			case 6:
				goto IL_00EB;
			case 7:
				if (A_0.\u1714 == A_1.\u1714)
				{
					num = 6;
					continue;
				}
				return false;
			case 9:
				if (A_0.ᜐ == A_1.ᜐ)
				{
					num = 1;
					continue;
				}
				return false;
			case 10:
				return false;
			case 11:
				return true;
			case 12:
				return false;
			case 13:
				num = 0;
				continue;
			case 14:
				goto IL_0112;
			case 15:
				if (object.ReferenceEquals(null, A_0))
				{
					num = 10;
					continue;
				}
				num = 3;
				continue;
			}
			if (object.ReferenceEquals(A_0, A_1))
			{
				num = 11;
				continue;
			}
			num = 15;
			continue;
			IL_00EB:
			num = 5;
		}
		return true;
		IL_0112:
		return A_0.\u1715 == A_1.\u1715;
	}

	// Token: 0x060052DD RID: 21213 RVA: 0x004282A4 File Offset: 0x004272A4
	public static bool ᜁ(spr\u25FD A_0, spr\u25FD A_1)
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
		return spr\u25FD.ᜂ(A_0, A_1);
	}

	// Token: 0x060052DE RID: 21214 RVA: 0x004282E8 File Offset: 0x004272E8
	public static bool ᜀ(spr\u25FD A_0, spr\u25FD A_1)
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
		return !spr\u25FD.ᜂ(A_0, A_1);
	}

	// Token: 0x060052DF RID: 21215 RVA: 0x00428330 File Offset: 0x00427330
	public virtual string ᜑ()
	{
		int num = 12;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		return string.Format(PdfNamedAction.b("\uf189벋\uf38d벏늑\uef93ꞕ\ue597뚙벛\ue59d銟\udfa1袣蚥펧馩톫芭邯즱肳쮵钷骹잻讽붿", num), new object[] { this.ᜐ, this.\u1713, this.ᜑ, this.\u1714, this.\u1712, this.\u1715 });
	}

	// Token: 0x060052E0 RID: 21216 RVA: 0x004283E4 File Offset: 0x004273E4
	private void ᜁ()
	{
		int num = 23;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.\u1712 == 0f)
				{
					num = 19;
					continue;
				}
				goto IL_034E;
			case 1:
				goto IL_02BC;
			case 2:
				num = 7;
				continue;
			case 3:
				goto IL_0191;
			case 4:
				if (this.ᜐ == 1f)
				{
					num = 25;
					continue;
				}
				goto IL_020F;
			case 5:
				num = 9;
				continue;
			case 6:
				num = 21;
				continue;
			case 7:
				if (this.\u1714 == 0f)
				{
					num = 14;
					continue;
				}
				goto IL_01CD;
			case 8:
				num = 4;
				continue;
			case 9:
				if (this.\u1715 == 0f)
				{
					num = 11;
					continue;
				}
				goto IL_0102;
			case 10:
				num = 20;
				continue;
			case 11:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0090;
				default:
					goto IL_02D7;
				}
				break;
			case 12:
				if (this.\u1715 == 0f)
				{
					num = 3;
					continue;
				}
				goto IL_034E;
			case 13:
				num = 22;
				continue;
			case 14:
				num = 24;
				continue;
			case 15:
				goto IL_01C8;
			case 16:
				if (this.ᜐ == 0f)
				{
					num = 2;
					continue;
				}
				goto IL_01CD;
			case 17:
				if (this.\u1714 == 1f)
				{
					num = 6;
					continue;
				}
				goto IL_020F;
			case 18:
				num = 26;
				continue;
			case 19:
				num = 12;
				continue;
			case 20:
				if (this.\u1715 == 0f)
				{
					num = 1;
					continue;
				}
				goto IL_00C8;
			case 21:
				if (this.\u1712 == 0f)
				{
					num = 18;
					continue;
				}
				goto IL_0317;
			case 22:
				if (this.\u1713 == 0f)
				{
					num = 8;
					continue;
				}
				goto IL_0326;
			case 24:
				if (this.\u1712 == 0f)
				{
					num = 5;
					continue;
				}
				goto IL_0102;
			case 25:
				num = 17;
				continue;
			case 26:
				if (this.\u1715 == 0f)
				{
					num = 15;
					continue;
				}
				goto IL_0317;
			case 27:
				if (this.\u1712 == 0f)
				{
					num = 10;
					continue;
				}
				goto IL_00C8;
			}
			goto IL_0080;
			IL_0090:
			num = 13;
			continue;
			IL_0080:
			if (this.ᜑ == 0f)
			{
				goto IL_0090;
			}
			goto IL_0326;
			IL_01CD:
			num = 0;
			continue;
			IL_020F:
			num = 27;
			continue;
			IL_0326:
			num = 16;
		}
		IL_00C8:
		this.\u1716 = 3;
		this.\u1717 = -1;
		return;
		IL_0102:
		this.\u1716 = 5;
		this.\u1717 = -1;
		return;
		IL_0191:
		if (true)
		{
		}
		this.\u1716 = 6;
		this.\u1717 = -1;
		return;
		IL_01C8:
		this.\u1716 = 0;
		this.\u1717 = 0;
		return;
		IL_02BC:
		this.\u1716 = 2;
		this.\u1717 = -1;
		return;
		IL_02D7:
		if (false)
		{
		}
		this.\u1716 = 4;
		this.\u1717 = -1;
		return;
		IL_0317:
		this.\u1716 = 1;
		this.\u1717 = 1;
		return;
		IL_034E:
		this.\u1716 = 7;
		this.\u1717 = -1;
	}

	// Token: 0x060052E1 RID: 21217 RVA: 0x00428750 File Offset: 0x00427750
	private void ᜀ()
	{
		int num = 4;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		throw new ExecutionEngineException(PdfNamedAction.b("\uef81\ued83\uf585ﮇ\ue389\ue28b\ue98d낏\uf191\uf593\ue595ﶗ몙\uf59b\uf09d肟횡횣장욧\ud9a9쪫솭슯\udfb1钳억첷\udbb9좻\udbbd\ue0bf뇁돃꿅볇꧉\ua4cb", num));
	}

	// Token: 0x060052E2 RID: 21218 RVA: 0x004287A8 File Offset: 0x004277A8
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u25FD()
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
		spr\u25FD.ᜏ = new int[] { 4, 5, 4, 5, 2, 3, 6, 7 };
	}

	// Token: 0x04003B18 RID: 15128
	private const int ᜀ = -1;

	// Token: 0x04003B19 RID: 15129
	public const int ᜁ = 0;

	// Token: 0x04003B1A RID: 15130
	public const int ᜂ = 1;

	// Token: 0x04003B1B RID: 15131
	public const int ᜃ = 2;

	// Token: 0x04003B1C RID: 15132
	public const int ᜄ = 4;

	// Token: 0x04003B1D RID: 15133
	public const int ᜅ = 6;

	// Token: 0x04003B1E RID: 15134
	public const int ᜆ = 64;

	// Token: 0x04003B1F RID: 15135
	public const int ᜇ = 8;

	// Token: 0x04003B20 RID: 15136
	public const int ᜈ = 16;

	// Token: 0x04003B21 RID: 15137
	public const int ᜉ = 24;

	// Token: 0x04003B22 RID: 15138
	public const int ᜊ = 32;

	// Token: 0x04003B23 RID: 15139
	private const int ᜋ = 0;

	// Token: 0x04003B24 RID: 15140
	private const int ᜌ = 1;

	// Token: 0x04003B25 RID: 15141
	private const int ᜍ = 2;

	// Token: 0x04003B26 RID: 15142
	private const int ᜎ = 4;

	// Token: 0x04003B27 RID: 15143
	private static readonly int[] ᜏ;

	// Token: 0x04003B28 RID: 15144
	private float ᜐ;

	// Token: 0x04003B29 RID: 15145
	private float ᜑ;

	// Token: 0x04003B2A RID: 15146
	private float \u1712;

	// Token: 0x04003B2B RID: 15147
	private float \u1713;

	// Token: 0x04003B2C RID: 15148
	private float \u1714;

	// Token: 0x04003B2D RID: 15149
	private float \u1715;

	// Token: 0x04003B2E RID: 15150
	private int \u1716;

	// Token: 0x04003B2F RID: 15151
	private int \u1717;
}
