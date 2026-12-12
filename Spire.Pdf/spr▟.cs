using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing;

// Token: 0x020007C2 RID: 1986
internal class spr\u259F : spr\u1930
{
	// Token: 0x06003D09 RID: 15625 RVA: 0x0031F554 File Offset: 0x0031E554
	internal spr\u259F(spr\u1B70 A_0)
	{
		if (A_0.ᜆ().ᜌ().ᜋ() == PsBrushType.Solid)
		{
			this.ᜃ = spr\u1777.ᜀ(((spr\u253E)A_0.ᜆ().ᜌ()).ᜀ());
		}
		this.ᜄ = A_0.ᜆ().ᜀ();
		spr\u1926 spr_u = A_0.ᜀ(0) as spr\u1926;
		sprᴎ sprᴎ = spr_u.ᜀ(0) as sprᴎ;
		if (sprᴎ != null && sprᴎ.ᜀ().Count == 2)
		{
			this.ᜁ = (PointF)sprᴎ.ᜀ()[0];
			this.ᜂ = (PointF)sprᴎ.ᜀ()[1];
		}
	}

	// Token: 0x06003D0A RID: 15626 RVA: 0x0031F61C File Offset: 0x0031E61C
	internal spr\u259F(PointF A_0, PointF A_1)
	{
		this.ᜁ = A_0;
		this.ᜂ = A_1;
		this.ᜃ = Color.Empty;
	}

	// Token: 0x06003D0B RID: 15627 RVA: 0x0031F654 File Offset: 0x0031E654
	public virtual bool ᜀ(object A_0)
	{
		bool flag;
		for (;;)
		{
			flag = false;
			spr\u259F spr_u259F = A_0 as spr\u259F;
			int num = 8;
			for (;;)
			{
				bool flag2;
				switch (num)
				{
				case 0:
					num = 7;
					continue;
				case 1:
					flag2 = true;
					goto IL_00D0;
				case 2:
					goto IL_0163;
				case 3:
				{
					float num2;
					if (spr\u259F.ᜀ(this.ᜋ(), spr_u259F.ᜃ(), num2))
					{
						num = 4;
						continue;
					}
					num = 9;
					continue;
				}
				case 4:
					if (true)
					{
					}
					num = 11;
					continue;
				case 5:
				{
					float num2;
					if (spr\u259F.ᜀ(this.ᜃ(), spr_u259F.ᜃ(), num2))
					{
						num = 0;
						continue;
					}
					goto IL_0163;
				}
				case 6:
				{
					float num2 = Math.Max(this.ᜂ(), spr_u259F.ᜂ());
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						num = 5;
						continue;
					}
					break;
				}
				case 7:
				{
					float num2;
					if (!spr\u259F.ᜀ(this.ᜋ(), spr_u259F.ᜋ(), num2))
					{
						num = 2;
						continue;
					}
					num = 1;
					continue;
				}
				case 8:
					if (spr\u259F.ᜁ(spr_u259F, null))
					{
						num = 6;
						continue;
					}
					return flag;
				case 9:
					flag2 = false;
					goto IL_00D0;
				case 10:
					return flag;
				case 11:
				{
					float num2;
					flag2 = spr\u259F.ᜀ(this.ᜃ(), spr_u259F.ᜋ(), num2);
					goto IL_00D0;
				}
				}
				break;
				IL_00D0:
				flag = flag2;
				flag &= this.ᜎ() == spr_u259F.ᜎ();
				num = 10;
				continue;
				IL_0163:
				num = 3;
			}
		}
		return flag;
	}

	// Token: 0x06003D0C RID: 15628 RVA: 0x0031F7F8 File Offset: 0x0031E7F8
	public static bool ᜂ(spr\u259F A_0, spr\u259F A_1)
	{
		while (A_0 != null)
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
				return A_0.Equals(A_1);
			}
		}
		return A_1 == null;
	}

	// Token: 0x06003D0D RID: 15629 RVA: 0x0031F844 File Offset: 0x0031E844
	public static bool ᜁ(spr\u259F A_0, spr\u259F A_1)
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
		return !spr\u259F.ᜂ(A_0, A_1);
	}

	// Token: 0x06003D0E RID: 15630 RVA: 0x0031F88C File Offset: 0x0031E88C
	public virtual int ᜄ()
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
		return this.ᜁ.GetHashCode() ^ this.ᜂ.GetHashCode() ^ this.ᜃ.GetHashCode();
	}

	// Token: 0x06003D0F RID: 15631 RVA: 0x0031F8FC File Offset: 0x0031E8FC
	internal override void ᜀ(Graphics A_0, PointF A_1)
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
			switch (0)
			{
			}
			break;
		}
		Pen pen = new Pen(this.ᜎ(), this.ᜂ());
		try
		{
			if (true)
			{
			}
			PointF pointF = new PointF(this.ᜃ().X - A_1.X, this.ᜃ().Y - A_1.Y);
			PointF pointF2 = new PointF(this.ᜋ().X - A_1.X, this.ᜋ().Y - A_1.Y);
			A_0.DrawLine(pen, pointF, pointF2);
		}
		finally
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					((IDisposable)pen).Dispose();
					num = 1;
					continue;
				case 1:
					goto IL_00FF;
				}
				if (pen == null)
				{
					break;
				}
				num = 0;
			}
			IL_00FF:;
		}
	}

	// Token: 0x06003D10 RID: 15632 RVA: 0x0031FA1C File Offset: 0x0031EA1C
	internal bool ᜀ(spr\u259F A_0)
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
		PointF pointF;
		return this.ᜀ(A_0, out pointF);
	}

	// Token: 0x06003D11 RID: 15633 RVA: 0x0031FA60 File Offset: 0x0031EA60
	internal bool ᜀ(RectangleF A_0)
	{
		RectangleF rectangleF;
		for (;;)
		{
			rectangleF = RectangleF.Intersect(A_0, this.ᜈ());
			if (rectangleF.Width != 0f)
			{
				return true;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_003B;
			}
		}
		IL_003B:
		if (false)
		{
		}
		if (true)
		{
		}
		return rectangleF.Height != 0f;
	}

	// Token: 0x06003D12 RID: 15634 RVA: 0x0031FACC File Offset: 0x0031EACC
	internal RectangleF ᜈ()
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
		float num = this.ᜂ() / 2f;
		return RectangleF.FromLTRB(this.ᜌ().X - num, this.ᜉ().Y - num, this.ᜍ().X + num, this.ᜅ().Y + num);
	}

	// Token: 0x06003D13 RID: 15635 RVA: 0x0031FB5C File Offset: 0x0031EB5C
	internal bool ᜀ(PointF A_0)
	{
		while (!this.ᜇ())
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
				return spr\u259F.ᜀ(A_0.Y, this.ᜋ().Y, this.ᜄ);
			}
		}
		return spr\u259F.ᜀ(A_0.X, this.ᜋ().X, this.ᜄ);
	}

	// Token: 0x06003D14 RID: 15636 RVA: 0x0031FBE4 File Offset: 0x0031EBE4
	internal void ᜊ()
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
		PointF pointF = this.ᜁ;
		this.ᜁ = this.ᜂ;
		this.ᜂ = pointF;
	}

	// Token: 0x06003D15 RID: 15637 RVA: 0x0031FC3C File Offset: 0x0031EC3C
	internal static spr\u259F ᜀ(spr\u259F A_0, spr\u259F A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 4;
			spr\u259F spr_u259F;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					float num2 = Math.Min(A_0.ᜉ().Y, A_1.ᜉ().Y);
					float num3 = Math.Max(A_0.ᜅ().Y, A_1.ᜅ().Y);
					spr_u259F = new spr\u259F(new PointF(A_0.ᜃ().X, num2), new PointF(A_0.ᜃ().X, num3));
					num = 5;
					continue;
				}
				case 1:
					goto IL_011C;
				case 2:
					num = 6;
					continue;
				case 3:
					if (A_1.ᜇ())
					{
						num = 0;
						continue;
					}
					goto IL_0110;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_011C;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 5:
					goto IL_01F3;
				case 6:
					if (A_1.ᜆ())
					{
						num = 7;
						continue;
					}
					goto IL_015A;
				case 7:
				{
					float num4 = Math.Min(A_0.ᜌ().X, A_1.ᜌ().X);
					float num5 = Math.Max(A_0.ᜍ().X, A_1.ᜍ().X);
					spr_u259F = new spr\u259F(new PointF(num4, A_0.ᜃ().Y), new PointF(num5, A_0.ᜃ().Y));
					num = 8;
					continue;
				}
				case 8:
					goto IL_010B;
				case 9:
					if (true)
					{
					}
					num = 3;
					continue;
				}
				if (A_0.ᜇ())
				{
					num = 9;
					continue;
				}
				IL_0110:
				num = 1;
				continue;
				IL_011C:
				if (!A_0.ᜆ())
				{
					goto IL_015A;
				}
				num = 2;
			}
			IL_010B:
			goto IL_0220;
			IL_015A:
			throw new ArgumentException("");
			IL_01F3:
			IL_0220:
			spr_u259F.ᜀ(Math.Max(A_0.ᜂ(), A_1.ᜂ()));
			spr_u259F.ᜂ(Math.Min(A_0.ᜑ(), A_1.ᜑ()));
			spr_u259F.ᜀ(A_0.ᜎ());
			return spr_u259F;
		}
		}
	}

	// Token: 0x06003D16 RID: 15638 RVA: 0x0031FEA4 File Offset: 0x0031EEA4
	internal static bool ᜀ(spr\u1B70 A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 9;
				continue;
			case 1:
				num = 5;
				continue;
			case 3:
				if (!A_0.ᜁ())
				{
					num = 11;
					continue;
				}
				return false;
			case 4:
				if (((spr\u1926)A_0.ᜀ(0)).ᜀ(0) is sprᴎ)
				{
					num = 10;
					continue;
				}
				return false;
			case 5:
				goto IL_0151;
			case 6:
				num = 4;
				continue;
			case 7:
				num = 3;
				continue;
			case 8:
				if (A_0.ᜉ() == 1)
				{
					num = 1;
					continue;
				}
				return false;
			case 9:
				if (A_0.ᜆ() != null)
				{
					num = 7;
					continue;
				}
				return false;
			case 10:
				goto IL_00B5;
			case 11:
				num = 8;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0151:
				if (!(A_0.ᜀ(0) is spr\u1926))
				{
					return false;
				}
				num = 6;
				break;
			default:
				if (false)
				{
				}
				if (A_0.ᜅ() != null)
				{
					return false;
				}
				if (true)
				{
				}
				num = 0;
				break;
			}
		}
		IL_00B5:
		return ((sprᴎ)((spr\u1926)A_0.ᜀ(0)).ᜀ(0)).ᜀ().Count == 2;
	}

	// Token: 0x06003D17 RID: 15639 RVA: 0x00320024 File Offset: 0x0031F024
	internal bool ᜀ(spr\u259F A_0, out PointF A_1)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				flag = false;
				A_1 = PointF.Empty;
				float num = this.ᜂ() + A_0.ᜂ();
				int num2 = 13;
				for (;;)
				{
					bool flag2;
					bool flag3;
					switch (num2)
					{
					case 0:
						return flag;
					case 1:
					{
						PointF pointF;
						if (pointF.X >= this.ᜌ().X - num)
						{
							num2 = 26;
							continue;
						}
						goto IL_0394;
					}
					case 2:
					{
						PointF pointF2;
						if (pointF2.X >= A_0.ᜌ().X - num)
						{
							num2 = 8;
							continue;
						}
						goto IL_0449;
					}
					case 3:
					{
						PointF pointF3 = this.ᜃ();
						num2 = 23;
						continue;
					}
					case 4:
						if (flag)
						{
							num2 = 9;
							continue;
						}
						return flag;
					case 5:
						return flag;
					case 6:
					{
						PointF pointF4;
						flag2 = pointF4.X <= A_0.ᜍ().X + num;
						goto IL_0586;
					}
					case 7:
					{
						PointF pointF5 = A_0.ᜃ();
						num2 = 34;
						continue;
					}
					case 8:
					{
						PointF pointF4 = this.ᜃ();
						num2 = 6;
						continue;
					}
					case 9:
						A_1 = new PointF(this.ᜃ().X, A_0.ᜃ().Y);
						num2 = 17;
						continue;
					case 10:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0175;
						default:
							if (false)
							{
							}
							flag2 = false;
							goto IL_0586;
						}
						break;
					case 11:
						if (A_0.ᜇ())
						{
							num2 = 3;
							continue;
						}
						num2 = 21;
						continue;
					case 12:
						flag = spr\u2499.ᜁ(this.ᜉ(), A_0.ᜅ()) <= (double)num;
						num2 = 27;
						continue;
					case 13:
						if (this.ᜆ())
						{
							num2 = 18;
							continue;
						}
						num2 = 19;
						continue;
					case 14:
						A_1 = new PointF(A_0.ᜃ().X, this.ᜃ().Y);
						num2 = 5;
						continue;
					case 15:
					{
						PointF pointF6 = A_0.ᜃ();
						num2 = 31;
						continue;
					}
					case 16:
						flag = spr\u2499.ᜁ(this.ᜌ(), A_0.ᜍ()) <= (double)num;
						num2 = 36;
						continue;
					case 17:
						return flag;
					case 18:
						num2 = 11;
						continue;
					case 19:
						if (true)
						{
						}
						if (this.ᜇ())
						{
							num2 = 38;
							continue;
						}
						return flag;
					case 20:
						if (A_0.ᜇ())
						{
							num2 = 12;
							continue;
						}
						return flag;
					case 21:
						if (A_0.ᜆ())
						{
							num2 = 16;
							continue;
						}
						return flag;
					case 22:
					{
						PointF pointF = A_0.ᜃ();
						num2 = 1;
						continue;
					}
					case 23:
					{
						PointF pointF3;
						if (pointF3.Y >= A_0.ᜉ().Y - num)
						{
							num2 = 29;
							continue;
						}
						goto IL_0394;
					}
					case 24:
					{
						PointF pointF7;
						if (pointF7.Y <= A_0.ᜅ().Y + num)
						{
							num2 = 22;
							continue;
						}
						goto IL_0394;
					}
					case 25:
						return flag;
					case 26:
					{
						PointF pointF8 = A_0.ᜃ();
						goto IL_0175;
					}
					case 27:
						if (flag)
						{
							num2 = 33;
							continue;
						}
						flag = spr\u2499.ᜁ(this.ᜅ(), A_0.ᜉ()) <= (double)num;
						A_1 = this.ᜅ();
						num2 = 32;
						continue;
					case 28:
						flag3 = false;
						goto IL_02AE;
					case 29:
					{
						PointF pointF7 = this.ᜃ();
						num2 = 24;
						continue;
					}
					case 30:
						if (flag)
						{
							num2 = 14;
							continue;
						}
						return flag;
					case 31:
					{
						PointF pointF6;
						if (pointF6.Y >= this.ᜉ().Y - num)
						{
							num2 = 7;
							continue;
						}
						goto IL_0449;
					}
					case 32:
						return flag;
					case 33:
						A_1 = this.ᜉ();
						num2 = 35;
						continue;
					case 34:
					{
						PointF pointF5;
						if (pointF5.Y <= this.ᜅ().Y + num)
						{
							num2 = 41;
							continue;
						}
						goto IL_0449;
					}
					case 35:
						return flag;
					case 36:
						if (flag)
						{
							num2 = 39;
							continue;
						}
						flag = spr\u2499.ᜁ(this.ᜍ(), A_0.ᜌ()) <= (double)num;
						A_1 = A_0.ᜍ();
						num2 = 25;
						continue;
					case 37:
						if (A_0.ᜆ())
						{
							num2 = 15;
							continue;
						}
						num2 = 20;
						continue;
					case 38:
						num2 = 37;
						continue;
					case 39:
						A_1 = this.ᜌ();
						num2 = 0;
						continue;
					case 40:
					{
						PointF pointF8;
						flag3 = pointF8.X <= this.ᜍ().X + num;
						goto IL_02AE;
					}
					case 41:
					{
						PointF pointF2 = this.ᜃ();
						num2 = 2;
						continue;
					}
					}
					break;
					IL_0175:
					num2 = 40;
					continue;
					IL_02AE:
					flag = flag3;
					num2 = 30;
					continue;
					IL_0394:
					num2 = 28;
					continue;
					IL_0449:
					num2 = 10;
					continue;
					IL_0586:
					flag = flag2;
					num2 = 4;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x06003D18 RID: 15640 RVA: 0x00320620 File Offset: 0x0031F620
	internal static bool ᜀ(PointF A_0, PointF A_1, float A_2)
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
			if (!spr\u259F.ᜀ(A_0.X, A_1.X, A_2))
			{
				return false;
			}
			break;
		}
		return spr\u259F.ᜀ(A_0.Y, A_1.Y, A_2);
	}

	// Token: 0x06003D19 RID: 15641 RVA: 0x0032068C File Offset: 0x0031F68C
	internal static bool ᜀ(float A_0, float A_1)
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
		return spr\u259F.ᜀ(A_0, A_1, 0.01f);
	}

	// Token: 0x06003D1A RID: 15642 RVA: 0x003206D4 File Offset: 0x0031F6D4
	internal static bool ᜀ(float A_0, float A_1, float A_2)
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
		return spr\u2499.ᜀ(A_0, A_1, (double)A_2);
	}

	// Token: 0x06003D1B RID: 15643 RVA: 0x00320718 File Offset: 0x0031F718
	internal static bool ᜅ(PointF A_0, PointF A_1)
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
			if (!spr\u259F.ᜀ(A_0.X, A_1.X))
			{
				return false;
			}
			break;
		}
		return !spr\u259F.ᜀ(A_0.Y, A_1.Y);
	}

	// Token: 0x06003D1C RID: 15644 RVA: 0x00320784 File Offset: 0x0031F784
	internal static bool ᜄ(PointF A_0, PointF A_1)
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
			if (!spr\u259F.ᜀ(A_0.Y, A_1.Y))
			{
				if (true)
				{
				}
				return false;
			}
			break;
		}
		return !spr\u259F.ᜀ(A_0.X, A_1.X);
	}

	// Token: 0x06003D1D RID: 15645 RVA: 0x003207F0 File Offset: 0x0031F7F0
	internal static PointF ᜃ(PointF A_0, PointF A_1)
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
			if (A_0.Y < A_1.Y)
			{
				return A_0;
			}
			break;
		}
		return A_1;
	}

	// Token: 0x06003D1E RID: 15646 RVA: 0x00320840 File Offset: 0x0031F840
	internal static PointF ᜂ(PointF A_0, PointF A_1)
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
			if (A_1.Y > A_0.Y)
			{
				return A_1;
			}
			break;
		}
		if (true)
		{
		}
		return A_0;
	}

	// Token: 0x06003D1F RID: 15647 RVA: 0x00320890 File Offset: 0x0031F890
	internal static PointF ᜁ(PointF A_0, PointF A_1)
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
			if (A_1.X < A_0.X)
			{
				return A_1;
			}
			break;
		}
		if (true)
		{
		}
		return A_0;
	}

	// Token: 0x06003D20 RID: 15648 RVA: 0x003208E0 File Offset: 0x0031F8E0
	internal static PointF ᜀ(PointF A_0, PointF A_1)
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
			if (A_0.X > A_1.X)
			{
				return A_0;
			}
			break;
		}
		return A_1;
	}

	// Token: 0x06003D21 RID: 15649 RVA: 0x00320930 File Offset: 0x0031F930
	internal Color ᜎ()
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
		return this.ᜃ;
	}

	// Token: 0x06003D22 RID: 15650 RVA: 0x00320974 File Offset: 0x0031F974
	internal void ᜀ(Color A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x06003D23 RID: 15651 RVA: 0x003209B8 File Offset: 0x0031F9B8
	internal PointF ᜃ()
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
		return this.ᜁ;
	}

	// Token: 0x06003D24 RID: 15652 RVA: 0x003209FC File Offset: 0x0031F9FC
	internal PointF ᜋ()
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
		return this.ᜂ;
	}

	// Token: 0x06003D25 RID: 15653 RVA: 0x00320A40 File Offset: 0x0031FA40
	internal bool ᜇ()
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
		return spr\u259F.ᜅ(this.ᜁ, this.ᜂ);
	}

	// Token: 0x06003D26 RID: 15654 RVA: 0x00320A8C File Offset: 0x0031FA8C
	internal bool ᜆ()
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
		return spr\u259F.ᜄ(this.ᜁ, this.ᜂ);
	}

	// Token: 0x06003D27 RID: 15655 RVA: 0x00320AD8 File Offset: 0x0031FAD8
	internal PointF ᜉ()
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
		return spr\u259F.ᜃ(this.ᜁ, this.ᜂ);
	}

	// Token: 0x06003D28 RID: 15656 RVA: 0x00320B24 File Offset: 0x0031FB24
	internal PointF ᜅ()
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
		return spr\u259F.ᜂ(this.ᜁ, this.ᜂ);
	}

	// Token: 0x06003D29 RID: 15657 RVA: 0x00320B70 File Offset: 0x0031FB70
	internal PointF ᜌ()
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
		return spr\u259F.ᜁ(this.ᜁ, this.ᜂ);
	}

	// Token: 0x06003D2A RID: 15658 RVA: 0x00320BBC File Offset: 0x0031FBBC
	internal PointF ᜍ()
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
		return spr\u259F.ᜀ(this.ᜁ, this.ᜂ);
	}

	// Token: 0x06003D2B RID: 15659 RVA: 0x00320C08 File Offset: 0x0031FC08
	internal static IComparer ᜁ()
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
		return spr\u259F.ᜅ;
	}

	// Token: 0x06003D2C RID: 15660 RVA: 0x00320C48 File Offset: 0x0031FC48
	internal static IComparer ᜀ()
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
		return spr\u259F.ᜆ;
	}

	// Token: 0x06003D2D RID: 15661 RVA: 0x00320C88 File Offset: 0x0031FC88
	internal float ᜂ()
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
		return this.ᜄ;
	}

	// Token: 0x06003D2E RID: 15662 RVA: 0x00320CCC File Offset: 0x0031FCCC
	internal void ᜀ(float A_0)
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
		this.ᜄ = A_0;
	}

	// Token: 0x06003D2F RID: 15663 RVA: 0x00320D10 File Offset: 0x0031FD10
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u259F()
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
		spr\u259F.ᜅ = new spr\u259F.ᜀ();
		spr\u259F.ᜆ = new spr\u259F.ᜁ();
	}

	// Token: 0x04002BF7 RID: 11255
	private new const float ᜀ = 0.01f;

	// Token: 0x04002BF8 RID: 11256
	private PointF ᜁ;

	// Token: 0x04002BF9 RID: 11257
	private PointF ᜂ;

	// Token: 0x04002BFA RID: 11258
	private Color ᜃ;

	// Token: 0x04002BFB RID: 11259
	private float ᜄ = 0.01f;

	// Token: 0x04002BFC RID: 11260
	private static readonly IComparer ᜅ;

	// Token: 0x04002BFD RID: 11261
	private static readonly IComparer ᜆ;

	// Token: 0x020007C3 RID: 1987
	private new class ᜀ : IComparer
	{
		// Token: 0x06003D30 RID: 15664 RVA: 0x00320D60 File Offset: 0x0031FD60
		public int ᜀ(object A_0, object A_1)
		{
			int num = 13;
			switch (0)
			{
			default:
			{
				int num3;
				for (;;)
				{
					spr\u259F spr_u259F = A_0 as spr\u259F;
					spr\u259F spr_u259F2 = A_1 as spr\u259F;
					int num2 = 2;
					for (;;)
					{
						PointF pointF2;
						switch (num2)
						{
						case 0:
							goto IL_00A0;
						case 1:
							num3 = -1;
							num2 = 7;
							continue;
						case 2:
							if (!spr\u259F.ᜂ(spr_u259F, null))
							{
								num2 = 6;
								continue;
							}
							goto IL_00EA;
						case 3:
						{
							PointF pointF;
							if (pointF.X == spr_u259F2.ᜃ().X)
							{
								num2 = 13;
								continue;
							}
							goto IL_0150;
						}
						case 4:
							if (pointF2.X < spr_u259F2.ᜃ().X)
							{
								num2 = 12;
								continue;
							}
							num3 = 1;
							num2 = 8;
							continue;
						case 5:
							num3 = 1;
							num2 = 15;
							continue;
						case 6:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0150;
							default:
								if (false)
								{
								}
								num2 = 14;
								continue;
							}
							break;
						case 7:
							return num3;
						case 8:
							return num3;
						case 9:
						{
							PointF pointF3;
							if (pointF3.Y < spr_u259F2.ᜉ().Y)
							{
								num2 = 1;
								continue;
							}
							PointF pointF4 = spr_u259F.ᜉ();
							num2 = 10;
							continue;
						}
						case 10:
						{
							PointF pointF4;
							if (pointF4.Y < spr_u259F2.ᜉ().Y)
							{
								if (true)
								{
								}
								num2 = 5;
								continue;
							}
							num3 = 0;
							num2 = 0;
							continue;
						}
						case 11:
							goto IL_010C;
						case 12:
							num3 = -1;
							num2 = 11;
							continue;
						case 13:
						{
							PointF pointF3 = spr_u259F.ᜉ();
							num2 = 9;
							continue;
						}
						case 14:
						{
							if (spr\u259F.ᜂ(spr_u259F2, null))
							{
								num2 = 16;
								continue;
							}
							PointF pointF = spr_u259F.ᜃ();
							num2 = 3;
							continue;
						}
						case 15:
							return num3;
						case 16:
							goto IL_014E;
						}
						break;
						IL_0150:
						pointF2 = spr_u259F.ᜃ();
						num2 = 4;
					}
				}
				IL_00A0:
				return num3;
				IL_00EA:
				throw new ArgumentException(PdfNamedAction.b("ꮊ캌\ue08e\ue490ﾒ\uf194랖\uf798\uf49a\ue99c뾞튠첢\ud7a4펦覨\uf8aa좬좮\udcb0횲\udbb4쎶視풺톼펾꓀ꃂ뇄껆ꛈꗊ\ue3cc", num));
				IL_010C:
				return num3;
				IL_014E:
				goto IL_00EA;
			}
			}
		}
	}

	// Token: 0x020007C4 RID: 1988
	private class ᜁ : IComparer
	{
		// Token: 0x06003D32 RID: 15666 RVA: 0x00320FCC File Offset: 0x0031FFCC
		public int ᜀ(object A_0, object A_1)
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				int num3;
				for (;;)
				{
					spr\u259F spr_u259F = A_0 as spr\u259F;
					spr\u259F spr_u259F2 = A_1 as spr\u259F;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_012B;
						case 1:
							num2 = 6;
							continue;
						case 2:
							if (!spr\u259F.ᜂ(spr_u259F, null))
							{
								num2 = 1;
								continue;
							}
							goto IL_0109;
						case 3:
						{
							PointF pointF;
							if (pointF.Y == spr_u259F2.ᜃ().Y)
							{
								num2 = 16;
								continue;
							}
							PointF pointF2 = spr_u259F.ᜃ();
							num2 = 14;
							continue;
						}
						case 4:
							num3 = -1;
							num2 = 12;
							continue;
						case 5:
							goto IL_00BF;
						case 6:
						{
							if (spr\u259F.ᜂ(spr_u259F2, null))
							{
								num2 = 13;
								continue;
							}
							PointF pointF = spr_u259F.ᜃ();
							num2 = 3;
							continue;
						}
						case 7:
						{
							PointF pointF3;
							if (pointF3.X < spr_u259F2.ᜌ().X)
							{
								num2 = 4;
								continue;
							}
							if (true)
							{
							}
							PointF pointF4 = spr_u259F.ᜌ();
							num2 = 11;
							continue;
						}
						case 8:
							return num3;
						case 9:
							return num3;
						case 10:
							num3 = 1;
							num2 = 9;
							continue;
						case 11:
						{
							PointF pointF4;
							if (pointF4.X < spr_u259F2.ᜌ().X)
							{
								num2 = 10;
								continue;
							}
							num3 = 0;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								return num3;
							default:
								if (false)
								{
								}
								num2 = 5;
								continue;
							}
							break;
						}
						case 12:
							return num3;
						case 13:
							goto IL_0151;
						case 14:
						{
							PointF pointF2;
							if (pointF2.Y < spr_u259F2.ᜃ().Y)
							{
								num2 = 15;
								continue;
							}
							num3 = 1;
							num2 = 8;
							continue;
						}
						case 15:
							num3 = -1;
							num2 = 0;
							continue;
						case 16:
						{
							PointF pointF3 = spr_u259F.ᜌ();
							num2 = 7;
							continue;
						}
						}
						break;
					}
				}
				IL_00BF:
				return num3;
				IL_0109:
				throw new ArgumentException(PdfNamedAction.b("ꢇ즉\ue38bﮍﲏ\uf691뒓\uf895\uf797\uee99벛\ued9d쾟킡킣蚥ﮧ쾩쮫쎭햯\udcb1삳\uf5b5ힷ횹킻\udbbdꎿ뛁귃꧅ꛇ\ue4c9", num));
				IL_012B:
				return num3;
				IL_0151:
				goto IL_0109;
			}
			}
		}
	}
}
