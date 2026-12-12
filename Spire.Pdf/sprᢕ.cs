using System;
using System.Drawing;

// Token: 0x02000891 RID: 2193
internal class sprᢕ
{
	// Token: 0x0600439F RID: 17311 RVA: 0x003635B8 File Offset: 0x003625B8
	public sprᢕ(double A_0, double A_1, double A_2, double A_3)
	{
		this.ᜁ = A_0;
		this.ᜂ = A_1;
		this.ᜃ = A_2;
		this.ᜀ = A_3;
	}

	// Token: 0x060043A0 RID: 17312 RVA: 0x003635E8 File Offset: 0x003625E8
	public bool ᜁ()
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_008E;
			case 1:
				num = 2;
				continue;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006A;
				default:
					if (false)
					{
					}
					if (this.ᜂ == 0.0)
					{
						num = 5;
						continue;
					}
					return false;
				}
				break;
			case 4:
				if (this.ᜃ == 0.0)
				{
					num = 0;
					continue;
				}
				return false;
			case 5:
				goto IL_006A;
			}
			if (this.ᜁ == 0.0)
			{
				if (true)
				{
				}
				num = 1;
				continue;
			}
			return false;
			IL_006A:
			num = 4;
		}
		IL_008E:
		return this.ᜀ == 0.0;
	}

	// Token: 0x060043A1 RID: 17313 RVA: 0x003636CC File Offset: 0x003626CC
	public bool ᜃ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.ᜃ <= 0.0)
				{
					num = 1;
					continue;
				}
				return true;
			case 1:
				goto IL_008E;
			case 3:
				if (true)
				{
				}
				num = 5;
				continue;
			case 4:
				goto IL_006A;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006A;
				default:
					if (false)
					{
					}
					if (this.ᜂ <= 0.0)
					{
						num = 4;
						continue;
					}
					return true;
				}
				break;
			}
			if (this.ᜁ <= 0.0)
			{
				num = 3;
				continue;
			}
			return true;
			IL_006A:
			num = 0;
		}
		IL_008E:
		return this.ᜀ > 0.0;
	}

	// Token: 0x060043A2 RID: 17314 RVA: 0x003637B0 File Offset: 0x003627B0
	public bool ᜂ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0062;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					if (this.ᜂ >= 0.0)
					{
						num = 2;
						continue;
					}
					return true;
				}
				break;
			case 2:
				goto IL_0062;
			case 3:
				if (this.ᜃ >= 0.0)
				{
					num = 4;
					continue;
				}
				return true;
			case 4:
				goto IL_0083;
			case 5:
				num = 1;
				continue;
			}
			if (this.ᜁ >= 0.0)
			{
				num = 5;
				continue;
			}
			return true;
			IL_0062:
			num = 3;
		}
		IL_0083:
		return this.ᜀ < 0.0;
	}

	// Token: 0x060043A3 RID: 17315 RVA: 0x00363890 File Offset: 0x00362890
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
		double num = (double)A_0.Left + (double)A_0.Width * this.ᜁ;
		double num2 = (double)A_0.Left + (double)A_0.Width * (1.0 - this.ᜂ);
		double num3 = (double)A_0.Top + (double)A_0.Height * this.ᜃ;
		double num4 = (double)A_0.Top + (double)A_0.Height * (1.0 - this.ᜀ);
		return RectangleF.FromLTRB((float)num, (float)num3, (float)num2, (float)num4);
	}

	// Token: 0x060043A4 RID: 17316 RVA: 0x00363950 File Offset: 0x00362950
	public Rectangle ᜀ(Rectangle A_0)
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
		double num = (double)A_0.Left + (double)A_0.Width * Math.Max(0.0, this.ᜁ);
		double num2 = (double)A_0.Left + (double)A_0.Width * (1.0 - Math.Max(0.0, this.ᜂ));
		double num3 = (double)A_0.Top + (double)A_0.Height * Math.Max(0.0, this.ᜃ);
		double num4 = (double)A_0.Top + (double)A_0.Height * (1.0 - Math.Max(0.0, this.ᜀ));
		return Rectangle.FromLTRB(spr\u2109.ᜂ(num), spr\u2109.ᜂ(num3), spr\u2109.ᜂ(num2), spr\u2109.ᜂ(num4));
	}

	// Token: 0x060043A5 RID: 17317 RVA: 0x00363A58 File Offset: 0x00362A58
	public RectangleF ᜁ(RectangleF A_0)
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
		double num = 1.0 / (1.0 - Math.Min(0.0, this.ᜁ + this.ᜂ));
		double num2 = 1.0 / (1.0 - Math.Min(0.0, this.ᜃ + this.ᜀ));
		double num3 = -Math.Min(0.0, this.ᜁ);
		double num4 = -Math.Min(0.0, this.ᜂ);
		double num5 = -Math.Min(0.0, this.ᜃ);
		double num6 = -Math.Min(0.0, this.ᜀ);
		double num7 = (double)A_0.Left + (double)A_0.Width * num3 * num;
		double num8 = (double)A_0.Left + (double)A_0.Width * (1.0 - num4 * num);
		double num9 = (double)A_0.Top + (double)A_0.Height * num5 * num2;
		double num10 = (double)A_0.Top + (double)A_0.Height * (1.0 - num6 * num2);
		return RectangleF.FromLTRB((float)num7, (float)num9, (float)num8, (float)num10);
	}

	// Token: 0x060043A6 RID: 17318 RVA: 0x00363BD0 File Offset: 0x00362BD0
	public spr\u2091 ᜀ(byte[] A_0)
	{
		spr\u2091 spr_u2;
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
			spr\u2091 spr_u = new spr\u2091(A_0);
			try
			{
				Rectangle rectangle = this.ᜀ(new Rectangle(0, 0, spr_u.ᜃ(), spr_u.ᜍ()));
				spr_u2 = spr_u.ᜀ(rectangle);
			}
			finally
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						((IDisposable)spr_u).Dispose();
						num = 2;
						continue;
					case 2:
						goto IL_0092;
					}
					if (spr_u == null)
					{
						break;
					}
					num = 0;
				}
				IL_0092:;
			}
			break;
		}
		}
		return spr_u2;
	}

	// Token: 0x060043A7 RID: 17319 RVA: 0x00363C84 File Offset: 0x00362C84
	public virtual int ᜀ()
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
		return (spr\u2122.ᜀ(this.ᜁ) >> 1) ^ (spr\u2122.ᜀ(this.ᜂ) << 3) ^ (spr\u2122.ᜀ(this.ᜃ) << 1) ^ (spr\u2122.ᜀ(this.ᜀ) >> 3);
	}

	// Token: 0x060043A8 RID: 17320 RVA: 0x00363CF8 File Offset: 0x00362CF8
	public static bool ᜀ(sprᢕ A_0)
	{
		while (A_0 != null)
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
				return A_0.ᜁ();
			}
		}
		return true;
	}

	// Token: 0x060043A9 RID: 17321 RVA: 0x00363D40 File Offset: 0x00362D40
	public static int ᜀ(byte[] A_0, sprᢕ A_1)
	{
		int hashCode;
		for (;;)
		{
			hashCode = sprᤝ.ᜀ(A_0).GetHashCode();
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					if (!A_1.ᜃ())
					{
						num = 3;
						continue;
					}
					num = 4;
					continue;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0080;
					}
					if (false)
					{
					}
					if (A_1 != null)
					{
						num = 5;
						continue;
					}
					goto IL_0080;
				case 2:
					goto IL_008B;
				case 3:
					goto IL_0080;
				case 4:
					goto IL_0078;
				case 5:
					num = 0;
					continue;
				}
				break;
				IL_0080:
				num = 2;
			}
		}
		IL_0078:
		int num2 = A_1.GetHashCode();
		goto IL_00B6;
		IL_008B:
		num2 = 0;
		IL_00B6:
		int num3 = num2;
		return hashCode ^ num3;
	}

	// Token: 0x060043AA RID: 17322 RVA: 0x00363E08 File Offset: 0x00362E08
	public static int ᜀ(byte[] A_0, sprᢕ A_1, spr\u22DC A_2)
	{
		int num;
		for (;;)
		{
			num = sprᢕ.ᜀ(A_0, A_1);
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return num;
			default:
			{
				if (false)
				{
				}
				int num2 = 1;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						return num;
					case 1:
						if (A_2 != null)
						{
							num2 = 2;
							continue;
						}
						return num;
					case 2:
						num = (num * 397) ^ A_2.GetHashCode();
						num2 = 0;
						continue;
					}
					break;
				}
				break;
			}
			}
		}
		return num;
	}

	// Token: 0x040030CB RID: 12491
	private readonly double ᜀ;

	// Token: 0x040030CC RID: 12492
	private readonly double ᜁ;

	// Token: 0x040030CD RID: 12493
	private readonly double ᜂ;

	// Token: 0x040030CE RID: 12494
	private readonly double ᜃ;
}
