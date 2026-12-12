using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing;

// Token: 0x020003F3 RID: 1011
internal class spr\u20DF : spr\u1930
{
	// Token: 0x06001966 RID: 6502 RVA: 0x00146390 File Offset: 0x00145390
	internal spr\u20DF(spr\u1B70 A_0)
	{
		this.ᜅ = spr\u20DF.ᜀ(A_0);
		this.ᜇ = spr\u20DF.ᜂ(A_0);
		if (this.ᜇ != Color.Empty)
		{
			this.ᜉ = true;
		}
	}

	// Token: 0x06001967 RID: 6503 RVA: 0x001463F0 File Offset: 0x001453F0
	internal spr\u20DF(RectangleF A_0)
	{
		this.ᜅ = A_0;
	}

	// Token: 0x06001968 RID: 6504 RVA: 0x00146420 File Offset: 0x00145420
	internal spr\u20DF(spr\u250B A_0)
	{
		this.ᜅ = new RectangleF(0f, 0f, A_0.ᜅ(), A_0.ᜁ());
		this.ᜉ = true;
		this.ᜇ = Color.White;
	}

	// Token: 0x06001969 RID: 6505 RVA: 0x0014647C File Offset: 0x0014547C
	internal spr\u20DF(spr\u20DF A_0)
	{
		this.ᜄ(A_0);
		this.ᜅ = A_0.ᜅ;
		this.ᜄ = A_0.ᜍ();
	}

	// Token: 0x0600196A RID: 6506 RVA: 0x001464C4 File Offset: 0x001454C4
	internal override void ᜀ(Graphics A_0, PointF A_1)
	{
		RectangleF rectangleF;
		Pen pen;
		for (;;)
		{
			rectangleF = this.ᜎ();
			rectangleF.X -= A_1.X;
			rectangleF.Y -= A_1.Y;
			int num = 3;
			for (;;)
			{
				SolidBrush solidBrush;
				switch (num)
				{
				case 0:
					pen = new Pen(this.ᜅ(), this.ᜐ());
					num = 5;
					continue;
				case 1:
					goto IL_0109;
				case 2:
					if (this.ᜈ())
					{
						num = 0;
						continue;
					}
					return;
				case 3:
					if (this.ᜉ())
					{
						if (true)
						{
						}
						num = 1;
						continue;
					}
					goto IL_00A2;
				case 4:
					try
					{
						A_0.FillRectangle(solidBrush, rectangleF);
						goto IL_00A2;
					}
					finally
					{
						num = 0;
						for (;;)
						{
							switch (num)
							{
							case 1:
								goto IL_0106;
							case 2:
								((IDisposable)solidBrush).Dispose();
								num = 1;
								continue;
							}
							if (solidBrush == null)
							{
								break;
							}
							num = 2;
						}
						IL_0106:;
					}
					goto IL_0109;
				case 5:
					goto IL_009D;
				}
				break;
				IL_00A2:
				num = 2;
				continue;
				IL_0109:
				solidBrush = new SolidBrush(this.ᜌ());
				num = 4;
			}
		}
		IL_009D:
		try
		{
			sprᯒ.ᜀ(A_0, pen, rectangleF);
		}
		finally
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					((IDisposable)pen).Dispose();
					num = 2;
					continue;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0181;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 2:
					goto IL_017F;
				}
				if (pen == null)
				{
					break;
				}
				num = 0;
			}
			IL_017F:
			IL_0181:;
		}
	}

	// Token: 0x0600196B RID: 6507 RVA: 0x00146670 File Offset: 0x00145670
	internal void ᜄ(spr\u20DF A_0)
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
		this.ᜇ = A_0.ᜌ();
		this.ᜉ = A_0.ᜉ();
		this.ᜆ = A_0.ᜅ();
		this.ᜈ = A_0.ᜈ();
	}

	// Token: 0x0600196C RID: 6508 RVA: 0x001466DC File Offset: 0x001456DC
	public virtual bool ᜀ(object A_0)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				flag = false;
				spr\u20DF spr_u20DF = A_0 as spr\u20DF;
				int num = 8;
				for (;;)
				{
					RectangleF rectangleF;
					bool flag2;
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01AB;
						default:
							if (false)
							{
							}
							rectangleF = this.ᜎ();
							num = 1;
							continue;
						}
						break;
					case 1:
						goto IL_01AB;
					case 2:
					{
						RectangleF rectangleF2 = this.ᜎ();
						num = 6;
						continue;
					}
					case 3:
						if (sprᯒ.ᜀ(this.ᜅ(), spr_u20DF.ᜅ()))
						{
							num = 10;
							continue;
						}
						goto IL_016C;
					case 4:
					{
						RectangleF rectangleF3 = this.ᜎ();
						num = 12;
						continue;
					}
					case 5:
						num = 3;
						continue;
					case 6:
					{
						RectangleF rectangleF2;
						if (spr\u20DF.ᜀ(rectangleF2.Left, spr_u20DF.ᜎ().Left))
						{
							num = 14;
							continue;
						}
						goto IL_016C;
					}
					case 7:
					{
						RectangleF rectangleF4;
						if (spr\u20DF.ᜀ(rectangleF4.Right, spr_u20DF.ᜎ().Right))
						{
							num = 4;
							continue;
						}
						goto IL_016C;
					}
					case 8:
						if (spr\u20DF.ᜂ(spr_u20DF, null))
						{
							num = 2;
							continue;
						}
						return flag;
					case 9:
						flag2 = false;
						goto IL_0117;
					case 10:
						num = 11;
						continue;
					case 11:
						flag2 = sprᯒ.ᜀ(this.ᜌ(), spr_u20DF.ᜌ());
						goto IL_0117;
					case 12:
					{
						RectangleF rectangleF3;
						if (spr\u20DF.ᜀ(rectangleF3.Top, spr_u20DF.ᜎ().Top))
						{
							num = 0;
							continue;
						}
						goto IL_016C;
					}
					case 13:
						return flag;
					case 14:
					{
						RectangleF rectangleF4 = this.ᜎ();
						num = 7;
						continue;
					}
					}
					break;
					IL_0117:
					flag = flag2;
					num = 13;
					continue;
					IL_016C:
					num = 9;
					continue;
					IL_01AB:
					if (!spr\u20DF.ᜀ(rectangleF.Bottom, spr_u20DF.ᜎ().Bottom))
					{
						goto IL_016C;
					}
					if (true)
					{
					}
					num = 5;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x0600196D RID: 6509 RVA: 0x00146910 File Offset: 0x00145910
	public virtual int ᜇ()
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
		return this.ᜅ.GetHashCode() ^ this.ᜅ().GetHashCode() ^ this.ᜌ().GetHashCode();
	}

	// Token: 0x0600196E RID: 6510 RVA: 0x00146988 File Offset: 0x00145988
	public static bool ᜃ(spr\u20DF A_0, spr\u20DF A_1)
	{
		if (A_0 == null)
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
				return A_1 == null;
			}
		}
		return A_0.Equals(A_1);
	}

	// Token: 0x0600196F RID: 6511 RVA: 0x001469D4 File Offset: 0x001459D4
	public static bool ᜂ(spr\u20DF A_0, spr\u20DF A_1)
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
		return !spr\u20DF.ᜃ(A_0, A_1);
	}

	// Token: 0x06001970 RID: 6512 RVA: 0x00146A1C File Offset: 0x00145A1C
	internal bool ᜀ(out spr\u20DF A_0)
	{
		bool flag;
		for (;;)
		{
			flag = false;
			A_0 = null;
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
					{
						if (false)
						{
						}
						A_0 = new spr\u20DF(this.ᜍ());
						double num2;
						A_0.ᜊ = (float)num2;
						A_0.ᜁ(this.ᜍ().ᜌ());
						A_0.ᜀ(this.ᜌ());
						flag = true;
						num = 1;
						continue;
					}
					}
					break;
				case 1:
					return flag;
				case 2:
					num = 3;
					continue;
				case 3:
				{
					double num2;
					if (spr\u20DF.ᜀ(this.ᜎ(), this.ᜍ().ᜎ(), out num2))
					{
						num = 0;
						continue;
					}
					return flag;
				}
				case 4:
					if (true)
					{
					}
					if (spr\u20DF.ᜂ(this.ᜍ(), null))
					{
						num = 2;
						continue;
					}
					return flag;
				}
				break;
			}
		}
		return flag;
	}

	// Token: 0x06001971 RID: 6513 RVA: 0x00146B18 File Offset: 0x00145B18
	internal bool ᜅ(spr\u20DF A_0)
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
		return RectangleF.Union(this.ᜎ(), A_0.ᜎ()) == A_0.ᜎ();
	}

	// Token: 0x06001972 RID: 6514 RVA: 0x00146B70 File Offset: 0x00145B70
	internal bool ᜂ(PointF A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00D2;
				case 1:
					num = 5;
					continue;
				case 2:
					num = 4;
					continue;
				case 4:
					if (A_0.Y < this.ᜎ().Top)
					{
						return false;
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
						num = 0;
						continue;
					}
					break;
				case 5:
					if (A_0.X <= this.ᜎ().Right)
					{
						num = 2;
						continue;
					}
					return false;
				}
				if (true)
				{
				}
				if (A_0.X < this.ᜎ().Left)
				{
					return false;
				}
				num = 1;
			}
			IL_00D2:
			return A_0.Y <= this.ᜎ().Bottom;
		}
		}
	}

	// Token: 0x06001973 RID: 6515 RVA: 0x00146C88 File Offset: 0x00145C88
	internal spr\u237E ᜆ()
	{
		spr\u237E spr_u237E;
		for (;;)
		{
			spr_u237E = new spr\u237E();
			int i = 0;
			int num = 0;
			for (;;)
			{
				IL_0002:
				switch (num)
				{
				case 0:
					goto IL_002A;
				case 1:
					return spr_u237E;
				case 2:
					goto IL_002A;
				case 3:
					while (i >= this.ᜋ().Length)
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
							num = 1;
							goto IL_0002;
						}
					}
					if (true)
					{
					}
					spr_u237E.ᜂ(this.ᜋ()[i]);
					i++;
					num = 2;
					continue;
				}
				break;
				IL_002A:
				num = 3;
			}
		}
		return spr_u237E;
	}

	// Token: 0x06001974 RID: 6516 RVA: 0x00146D2C File Offset: 0x00145D2C
	internal static spr\u20F9 ᜁ(spr\u20DF A_0, spr\u20DF A_1)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			spr\u20F9 spr_u20F;
			for (;;)
			{
				if (true)
				{
				}
				spr_u20F = null;
				RectangleF rectangleF = RectangleF.Intersect(A_0.ᜎ(), A_1.ᜎ());
				int num2 = 7;
				for (;;)
				{
					int num3;
					spr\u20F9 spr_u20F2;
					switch (num2)
					{
					case 0:
						goto IL_0262;
					case 1:
						goto IL_02B2;
					case 2:
						goto IL_0262;
					case 3:
					{
						ArrayList arrayList;
						PointF[] array;
						arrayList.Add(array[num3]);
						num2 = 1;
						continue;
					}
					case 4:
						goto IL_0326;
					case 5:
						if (rectangleF.Height > 3f)
						{
							num2 = 11;
							continue;
						}
						goto IL_0328;
					case 6:
						goto IL_01BD;
					case 7:
						if (rectangleF.Width > 3f)
						{
							num2 = 19;
							continue;
						}
						goto IL_0328;
					case 8:
					{
						ArrayList arrayList;
						spr_u20F2 = spr\u20DF.ᜁ(A_0, A_1, (PointF)arrayList[0], (PointF)arrayList[1]);
						goto IL_012C;
					}
					case 9:
						if (num3 >= 4)
						{
							num2 = 15;
							continue;
						}
						num2 = 17;
						continue;
					case 10:
						goto IL_00FC;
					case 11:
					{
						spr_u20F = new spr\u20F9();
						int num4 = 4;
						ArrayList arrayList = new ArrayList(num4);
						PointF[] array = A_1.ᜊ();
						num3 = 0;
						num2 = 2;
						continue;
					}
					case 12:
					{
						ArrayList arrayList;
						if (!A_0.ᜀ((PointF)arrayList[0]))
						{
							num2 = 14;
							continue;
						}
						num2 = 8;
						continue;
					}
					case 13:
						goto IL_0139;
					case 14:
						num2 = 16;
						continue;
					case 15:
					{
						ArrayList arrayList;
						int count = arrayList.Count;
						num2 = 18;
						continue;
					}
					case 16:
					{
						ArrayList arrayList;
						spr_u20F2 = spr\u20DF.ᜀ(A_0, A_1, (PointF)arrayList[0], (PointF)arrayList[1]);
						goto IL_012C;
					}
					case 17:
					{
						PointF[] array;
						if (!spr\u20DF.ᜀ(array[num3], A_0))
						{
							goto IL_02B2;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_019D;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					}
					case 18:
					{
						int count;
						switch (count)
						{
						case 0:
							spr_u20F = spr\u20DF.ᜀ(A_0, A_1);
							num2 = 10;
							continue;
						case 1:
						{
							ArrayList arrayList;
							spr_u20F = spr\u20DF.ᜀ(A_0, A_1, (PointF)arrayList[0]);
							num2 = 4;
							continue;
						}
						case 2:
							num2 = 12;
							continue;
						case 3:
							goto IL_021E;
						case 4:
							goto IL_0328;
						default:
							num2 = 20;
							continue;
						}
						break;
					}
					case 19:
						num2 = 5;
						continue;
					case 20:
						num2 = 6;
						continue;
					}
					break;
					IL_012C:
					spr_u20F = spr_u20F2;
					num2 = 13;
					continue;
					IL_0262:
					num2 = 9;
					continue;
					IL_02B2:
					num3++;
					num2 = 0;
				}
			}
			IL_00FC:
			IL_0139:
			goto IL_0328;
			IL_019D:
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("ꆀ춂\uea84\ue986ꒈ\ue98a\ue28c\uf78e놐ﲒ\uf794ﶖﲘ\uf89a\ue99c뾞잠첢키즦춨薪", num));
			IL_01BD:
			goto IL_019D;
			IL_021E:
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("ꆀ솂\ue484\ue386ꦈ\ue98a\ue28c\uf78e놐\ue192杖\ue396\uf898\uef9a\uf49c\uf09e쾠莢쒤즦캨잪좬膮", num));
			IL_0326:
			IL_0328:
			spr\u20DF.ᜀ(spr_u20F);
			return spr_u20F;
		}
		}
	}

	// Token: 0x06001975 RID: 6517 RVA: 0x00147068 File Offset: 0x00146068
	private static void ᜀ(spr\u20F9 A_0)
	{
		int num = 5;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				return;
			case 1:
			{
				RectangleF rectangleF;
				if (rectangleF.Height == 0f)
				{
					goto IL_00AE;
				}
				goto IL_0056;
			}
			case 2:
				goto IL_0123;
			case 3:
			{
				if (num2 < 0)
				{
					num = 0;
					continue;
				}
				RectangleF rectangleF2 = A_0.ᜁ(num2).ᜎ();
				num = 10;
				continue;
			}
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00AE;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					goto IL_00D1;
				}
				break;
			case 6:
				num2 = A_0.ᜀ() - 1;
				num = 7;
				continue;
			case 7:
				goto IL_00D1;
			case 8:
				goto IL_0056;
			case 9:
			{
				RectangleF rectangleF = A_0.ᜁ(num2).ᜎ();
				num = 1;
				continue;
			}
			case 10:
			{
				RectangleF rectangleF2;
				if (rectangleF2.Width != 0f)
				{
					num = 9;
					continue;
				}
				goto IL_0123;
			}
			}
			if (A_0 != null)
			{
				num = 6;
				continue;
			}
			break;
			IL_0056:
			num2--;
			num = 4;
			continue;
			IL_00AE:
			num = 2;
			continue;
			IL_00D1:
			num = 3;
			continue;
			IL_0123:
			A_0.ᜀ(num2);
			num = 8;
		}
	}

	// Token: 0x06001976 RID: 6518 RVA: 0x001471B0 File Offset: 0x001461B0
	private static spr\u20F9 ᜁ(spr\u20DF A_0, spr\u20DF A_1, PointF A_2, PointF A_3)
	{
		switch (0)
		{
		default:
		{
			spr\u237E spr_u237E;
			PointF[] array;
			for (;;)
			{
				spr_u237E = A_1.ᜆ();
				spr_u237E.ᜀ(A_1.ᜁ(A_2));
				spr_u237E.ᜀ(A_1.ᜁ(A_3));
				int num = 5;
				for (;;)
				{
					int num2;
					switch (num)
					{
					case 0:
						if (num2 >= A_0.ᜋ().Length)
						{
							num = 4;
							continue;
						}
						num = 1;
						continue;
					case 1:
						if (spr_u237E.ᜀ(0).ᜆ() != A_0.ᜋ()[num2].ᜆ())
						{
							goto IL_00E5;
						}
						goto IL_0086;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00E5;
						default:
							if (false)
							{
							}
							goto IL_00FE;
						}
						break;
					case 3:
						goto IL_0086;
					case 4:
						goto IL_0121;
					case 5:
					{
						if (spr_u237E.ᜁ() != 1)
						{
							num = 7;
							continue;
						}
						array = new PointF[4];
						int num3 = 0;
						num2 = 0;
						num = 6;
						continue;
					}
					case 6:
						goto IL_00FE;
					case 7:
						goto IL_007C;
					case 8:
					{
						int num3;
						array[num3++] = A_0.ᜋ()[num2].ᜃ();
						array[num3++] = A_0.ᜋ()[num2].ᜋ();
						num = 3;
						continue;
					}
					}
					break;
					IL_0086:
					num2++;
					num = 2;
					continue;
					IL_00E5:
					num = 8;
					continue;
					IL_00FE:
					num = 0;
				}
			}
			IL_007C:
			if (true)
			{
			}
			throw new InvalidOperationException("");
			IL_0121:
			spr\u20DF spr_u20DF = new spr\u20DF(spr\u20DF.ᜀ(spr_u237E.ᜀ(0).ᜋ(), spr_u237E.ᜀ(0).ᜃ(), spr\u20DF.ᜀ(spr_u237E.ᜀ(0).ᜃ(), array)));
			spr_u20DF.ᜄ(A_1);
			spr\u20F9 spr_u20F = new spr\u20F9(1);
			spr_u20F.ᜀ(spr_u20DF);
			return spr_u20F;
		}
		}
	}

	// Token: 0x06001977 RID: 6519 RVA: 0x00147398 File Offset: 0x00146398
	internal bool ᜀ(PointF A_0)
	{
		bool flag;
		for (;;)
		{
			flag = false;
			int num = 0;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num >= 4)
					{
						num2 = 2;
						continue;
					}
					num2 = 4;
					continue;
				case 1:
					goto IL_009F;
				case 2:
					return flag;
				case 3:
					goto IL_009F;
				case 4:
					if (this.ᜋ()[num].ᜀ(A_0))
					{
						num2 = 5;
						continue;
					}
					num++;
					if (true)
					{
					}
					num2 = 3;
					continue;
				case 5:
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_005E;
						}
					}
					IL_005E:
					if (false)
					{
					}
					flag = true;
					num2 = 6;
					continue;
				case 6:
					return flag;
				}
				break;
				IL_009F:
				num2 = 0;
			}
		}
		return flag;
	}

	// Token: 0x06001978 RID: 6520 RVA: 0x00147464 File Offset: 0x00146464
	internal static RectangleF ᜀ(PointF A_0, PointF A_1, PointF A_2)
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
		return spr\u20DF.ᜀ(new ArrayList(3) { A_0, A_1, A_2 });
	}

	// Token: 0x06001979 RID: 6521 RVA: 0x001474D4 File Offset: 0x001464D4
	internal static spr\u20F9 ᜀ(spr\u20DF A_0, PointF A_1)
	{
		switch (0)
		{
		default:
		{
			spr\u20F9 spr_u20F;
			for (;;)
			{
				spr_u20F = new spr\u20F9(4);
				spr\u259F[] array = A_0.ᜋ();
				float[] array2 = new float[12];
				int num = 0;
				int num2 = 0;
				int num3 = 6;
				for (;;)
				{
					if (true)
					{
					}
					int num4;
					switch (num3)
					{
					case 0:
						spr_u20F.ᜀ(new spr\u20DF(RectangleF.FromLTRB(array2[11], array2[0], array2[1], array2[10])));
						spr_u20F.ᜀ(new spr\u20DF(RectangleF.FromLTRB(array2[1], array2[2], array2[3], array2[4])));
						spr_u20F.ᜀ(new spr\u20DF(RectangleF.FromLTRB(array2[7], array2[4], array2[5], array2[6])));
						spr_u20F.ᜀ(new spr\u20DF(RectangleF.FromLTRB(array2[9], array2[10], array2[7], array2[8])));
						num4 = 0;
						num3 = 10;
						continue;
					case 1:
						array2[num++] = array[num2].ᜌ().Y;
						array2[num++] = A_1.X;
						array2[num++] = array[num2].ᜍ().Y;
						num3 = 4;
						continue;
					case 2:
						goto IL_0119;
					case 3:
						if (num4 >= spr_u20F.ᜀ())
						{
							num3 = 11;
							continue;
						}
						goto IL_01DB;
					case 4:
						goto IL_01FD;
					case 5:
						goto IL_018C;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01DB;
						default:
							if (false)
							{
							}
							goto IL_0119;
						}
						break;
					case 7:
						if (array[num2].ᜆ())
						{
							num3 = 1;
							continue;
						}
						array2[num++] = array[num2].ᜉ().X;
						array2[num++] = A_1.Y;
						array2[num++] = array[num2].ᜅ().X;
						num3 = 9;
						continue;
					case 8:
						if (num2 >= 4)
						{
							num3 = 0;
							continue;
						}
						num3 = 7;
						continue;
					case 9:
						goto IL_01FD;
					case 10:
						goto IL_018C;
					case 11:
						return spr_u20F;
					}
					break;
					IL_0119:
					num3 = 8;
					continue;
					IL_018C:
					num3 = 3;
					continue;
					IL_01DB:
					spr_u20F.ᜁ(num4).ᜄ(A_0);
					num4++;
					num3 = 5;
					continue;
					IL_01FD:
					num2++;
					num3 = 2;
				}
			}
			return spr_u20F;
		}
		}
	}

	// Token: 0x0600197A RID: 6522 RVA: 0x00147750 File Offset: 0x00146750
	internal spr\u237E ᜀ(spr\u259F A_0, out PointF[] A_1)
	{
		switch (0)
		{
		default:
		{
			spr\u237E spr_u237E;
			for (;;)
			{
				spr_u237E = new spr\u237E();
				int num = 0;
				int num2 = 1;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009B;
						default:
							if (false)
							{
							}
							goto IL_00B9;
						}
						break;
					case 1:
						goto IL_0174;
					case 2:
						goto IL_009B;
					case 3:
						if (A_0.ᜇ())
						{
							num2 = 5;
							continue;
						}
						A_1[num3].Y = A_0.ᜃ().Y;
						A_1[num3].X = spr_u237E.ᜀ(num3).ᜃ().X;
						num2 = 0;
						continue;
					case 4:
						goto IL_01C5;
					case 5:
						A_1[num3].X = A_0.ᜃ().X;
						A_1[num3].Y = spr_u237E.ᜀ(num3).ᜃ().Y;
						num2 = 13;
						continue;
					case 6:
						if (true)
						{
						}
						if (num3 >= spr_u237E.ᜁ())
						{
							num2 = 12;
							continue;
						}
						num2 = 3;
						continue;
					case 7:
						goto IL_01C5;
					case 8:
						spr_u237E.ᜂ(this.ᜋ()[num]);
						num2 = 9;
						continue;
					case 9:
						goto IL_006D;
					case 10:
						goto IL_0174;
					case 11:
						if (this.ᜋ()[num].ᜀ(A_0))
						{
							num2 = 8;
							continue;
						}
						goto IL_006D;
					case 12:
						return spr_u237E;
					case 13:
						goto IL_00B9;
					case 14:
						if (num >= 4)
						{
							num2 = 2;
							continue;
						}
						num2 = 11;
						continue;
					case 15:
						A_1 = ((spr_u237E.ᜁ() > 0) ? new PointF[spr_u237E.ᜁ()] : null);
						num3 = 0;
						num2 = 7;
						continue;
					}
					break;
					IL_006D:
					num++;
					num2 = 10;
					continue;
					IL_009B:
					num2 = 15;
					continue;
					IL_00B9:
					num3++;
					num2 = 4;
					continue;
					IL_0174:
					num2 = 14;
					continue;
					IL_01C5:
					num2 = 6;
				}
			}
			return spr_u237E;
		}
		}
	}

	// Token: 0x0600197B RID: 6523 RVA: 0x001479C0 File Offset: 0x001469C0
	internal spr\u259F ᜀ(spr\u259F A_0)
	{
		spr\u259F spr_u259F;
		for (;;)
		{
			spr_u259F = null;
			int num = 0;
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0038;
					default:
						if (false)
						{
						}
						if (this.ᜋ()[num].ᜇ() == A_0.ᜇ())
						{
							num2 = 3;
							continue;
						}
						goto IL_003A;
					}
					break;
				case 1:
					num2 = 0;
					continue;
				case 2:
					goto IL_0095;
				case 3:
					if (true)
					{
					}
					spr_u259F = this.ᜋ()[num];
					num2 = 5;
					continue;
				case 4:
					goto IL_0038;
				case 5:
					return spr_u259F;
				case 6:
					if (num >= 4)
					{
						num2 = 7;
						continue;
					}
					num2 = 8;
					continue;
				case 7:
					return spr_u259F;
				case 8:
					if (!spr\u259F.ᜂ(this.ᜋ()[num], A_0))
					{
						num2 = 1;
						continue;
					}
					goto IL_003A;
				}
				break;
				IL_003A:
				num++;
				num2 = 2;
				continue;
				IL_0095:
				num2 = 6;
				continue;
				IL_0038:
				goto IL_0095;
			}
		}
		return spr_u259F;
	}

	// Token: 0x0600197C RID: 6524 RVA: 0x00147AD0 File Offset: 0x00146AD0
	internal spr\u237E ᜁ(PointF A_0)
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
		spr\u237E spr_u237E = new spr\u237E();
		spr\u259F spr_u259F;
		spr\u259F spr_u259F2;
		this.ᜀ(A_0, out spr_u259F, out spr_u259F2);
		spr_u237E.ᜂ(spr_u259F);
		spr_u237E.ᜂ(spr_u259F2);
		return spr_u237E;
	}

	// Token: 0x0600197D RID: 6525 RVA: 0x00147B2C File Offset: 0x00146B2C
	internal void ᜀ(PointF A_0, out spr\u259F A_1, out spr\u259F A_2)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				A_1 = null;
				A_2 = null;
				int num = 0;
				int num2 = 15;
				for (;;)
				{
					int num3;
					PointF pointF3;
					switch (num2)
					{
					case 0:
					{
						PointF pointF = this.ᜋ()[num3].ᜃ();
						num2 = 6;
						continue;
					}
					case 1:
						A_1 = this.ᜋ()[num3];
						num2 = 12;
						continue;
					case 2:
						A_2 = this.ᜋ()[num3];
						num2 = 10;
						continue;
					case 3:
						return;
					case 4:
						goto IL_0162;
					case 5:
					{
						PointF pointF2;
						if (pointF2.X == A_0.X)
						{
							num2 = 2;
							continue;
						}
						goto IL_007D;
					}
					case 6:
					{
						PointF pointF;
						if (pointF.Y == A_0.Y)
						{
							num2 = 9;
							continue;
						}
						goto IL_007D;
					}
					case 7:
						goto IL_01B4;
					case 8:
						if (num == 0)
						{
							num2 = 0;
							continue;
						}
						pointF3 = this.ᜋ()[num3].ᜋ();
						num2 = 19;
						continue;
					case 9:
					{
						PointF pointF4 = this.ᜋ()[num3].ᜃ();
						num2 = 16;
						continue;
					}
					case 10:
						goto IL_010E;
					case 11:
						if (num3 >= 4)
						{
							num2 = 13;
							continue;
						}
						num2 = 8;
						continue;
					case 12:
						goto IL_010E;
					case 13:
						goto IL_010E;
					case 14:
						goto IL_01B4;
					case 15:
						goto IL_0162;
					case 16:
					{
						PointF pointF4;
						if (pointF4.X != A_0.X)
						{
							goto IL_007D;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01F3;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					}
					case 17:
					{
						PointF pointF2 = this.ᜋ()[num3].ᜋ();
						num2 = 5;
						continue;
					}
					case 18:
						if (num > 1)
						{
							num2 = 3;
							continue;
						}
						num3 = 0;
						num2 = 7;
						continue;
					case 19:
						goto IL_01F3;
					}
					break;
					IL_007D:
					num3++;
					if (true)
					{
					}
					num2 = 14;
					continue;
					IL_010E:
					num++;
					num2 = 4;
					continue;
					IL_0162:
					num2 = 18;
					continue;
					IL_01B4:
					num2 = 11;
					continue;
					IL_01F3:
					if (pointF3.Y != A_0.Y)
					{
						goto IL_007D;
					}
					num2 = 17;
				}
			}
			return;
		}
	}

	// Token: 0x0600197E RID: 6526 RVA: 0x00147DAC File Offset: 0x00146DAC
	internal static bool ᜀ(PointF A_0, spr\u20DF A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00D2;
				case 2:
					if (A_0.X <= A_1.ᜎ().Right)
					{
						num = 4;
						continue;
					}
					return false;
				case 3:
					if (A_0.Y < A_1.ᜎ().Top)
					{
						return false;
					}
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
						num = 0;
						continue;
					}
					break;
				case 4:
					num = 3;
					continue;
				case 5:
					num = 2;
					continue;
				}
				if (A_0.X < A_1.ᜎ().Left)
				{
					return false;
				}
				num = 5;
			}
			IL_00D2:
			return A_0.Y <= A_1.ᜎ().Bottom;
		}
		}
	}

	// Token: 0x0600197F RID: 6527 RVA: 0x00147EC4 File Offset: 0x00146EC4
	internal static Color ᜂ(spr\u1B70 A_0)
	{
		if (A_0.ᜅ().ᜋ() == PsBrushType.Solid)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_002F;
				}
			}
			IL_002F:
			if (false)
			{
			}
			if (true)
			{
			}
			return ((spr\u253E)A_0.ᜅ()).ᜀ().ᜈ();
		}
		return Color.Empty;
	}

	// Token: 0x06001980 RID: 6528 RVA: 0x00147F2C File Offset: 0x00146F2C
	internal static bool ᜁ(spr\u1B70 A_0)
	{
		int num = 5;
		for (;;)
		{
			if (true)
			{
			}
			switch (num)
			{
			case 0:
				if (A_0.ᜁ())
				{
					num = 2;
					continue;
				}
				return false;
			case 1:
				if (A_0.ᜆ() == null)
				{
					num = 7;
					continue;
				}
				return false;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0093;
				default:
					if (false)
					{
					}
					num = 10;
					continue;
				}
				break;
			case 3:
				num = 6;
				continue;
			case 4:
				goto IL_0158;
			case 6:
				if (A_0.ᜀ(0) is spr\u1926)
				{
					num = 13;
					continue;
				}
				return false;
			case 7:
				num = 0;
				continue;
			case 8:
				num = 1;
				continue;
			case 9:
				if (A_0.ᜅ().ᜋ() == PsBrushType.Solid)
				{
					num = 8;
					continue;
				}
				return false;
			case 10:
				if (A_0.ᜉ() == 1)
				{
					num = 3;
					continue;
				}
				return false;
			case 11:
				if (((spr\u1926)A_0.ᜀ(0)).ᜀ(0) is sprᴎ)
				{
					num = 4;
					continue;
				}
				return false;
			case 12:
				num = 9;
				continue;
			case 13:
				goto IL_0093;
			}
			if (A_0.ᜅ() != null)
			{
				num = 12;
				continue;
			}
			return false;
			IL_0093:
			num = 11;
		}
		IL_0158:
		return ((sprᴎ)((spr\u1926)A_0.ᜀ(0)).ᜀ(0)).ᜀ().Count == 4;
	}

	// Token: 0x06001981 RID: 6529 RVA: 0x001480D4 File Offset: 0x001470D4
	internal static RectangleF ᜀ(spr\u1B70 A_0)
	{
		switch (0)
		{
		default:
		{
			RectangleF rectangleF;
			for (;;)
			{
				rectangleF = RectangleF.Empty;
				spr\u1926 spr_u = A_0.ᜀ(0) as spr\u1926;
				sprᴎ sprᴎ = spr_u.ᜀ(0) as sprᴎ;
				int num = 20;
				for (;;)
				{
					bool flag;
					int num2;
					bool flag2;
					int num3;
					bool flag3;
					bool flag4;
					bool flag5;
					bool flag6;
					switch (num)
					{
					case 0:
						num = 14;
						continue;
					case 1:
						num = 25;
						continue;
					case 2:
						if (flag)
						{
							num = 8;
							continue;
						}
						goto IL_0201;
					case 3:
						if (num2 == 3)
						{
							num = 1;
							continue;
						}
						num = 6;
						continue;
					case 4:
						if (sprᴎ.ᜀ().Count == 4)
						{
							if (true)
							{
							}
							num = 19;
							continue;
						}
						return rectangleF;
					case 5:
						if (!flag2)
						{
							num = 0;
							continue;
						}
						goto IL_0201;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01EA;
						default:
							if (false)
							{
							}
							num3 = num2 + 1;
							goto IL_021B;
						}
						break;
					case 7:
						goto IL_01EA;
					case 8:
						goto IL_00CA;
					case 9:
						if (flag3 != flag)
						{
							num = 13;
							continue;
						}
						goto IL_00CA;
					case 10:
						rectangleF = spr\u20DF.ᜀ(sprᴎ.ᜀ());
						num = 21;
						continue;
					case 11:
						num = 12;
						continue;
					case 12:
						if (!flag3)
						{
							num = 17;
							continue;
						}
						goto IL_00CA;
					case 13:
						num = 5;
						continue;
					case 14:
						if (flag4)
						{
							num = 11;
							continue;
						}
						goto IL_036F;
					case 15:
						goto IL_0110;
					case 16:
						num = 2;
						continue;
					case 17:
						goto IL_036F;
					case 18:
						goto IL_01DE;
					case 19:
						flag5 = true;
						flag2 = true;
						flag3 = false;
						flag = false;
						num2 = 0;
						num = 15;
						continue;
					case 20:
						if (sprᴎ != null)
						{
							num = 26;
							continue;
						}
						return rectangleF;
					case 21:
						return rectangleF;
					case 22:
						goto IL_0110;
					case 23:
						if (num2 >= 4)
						{
							num = 18;
							continue;
						}
						num = 3;
						continue;
					case 24:
						goto IL_01DE;
					case 25:
						num3 = 0;
						goto IL_021B;
					case 26:
						num = 4;
						continue;
					case 27:
						if (flag6)
						{
							num = 16;
							continue;
						}
						goto IL_0201;
					}
					break;
					IL_00CA:
					flag5 = false;
					num = 24;
					continue;
					IL_0110:
					num = 23;
					continue;
					IL_01DE:
					num = 7;
					continue;
					IL_01EA:
					if (flag5)
					{
						num = 10;
						continue;
					}
					return rectangleF;
					IL_0201:
					flag2 = false;
					num2++;
					num = 22;
					continue;
					IL_021B:
					int num4 = num3;
					flag4 = flag3;
					flag6 = flag;
					flag3 = !spr\u2499.ᜀ(((PointF)sprᴎ.ᜀ()[num2]).X, ((PointF)sprᴎ.ᜀ()[num4]).X, 0.009999999776482582);
					flag = !spr\u2499.ᜀ(((PointF)sprᴎ.ᜀ()[num2]).Y, ((PointF)sprᴎ.ᜀ()[num4]).Y, 0.009999999776482582);
					num = 9;
					continue;
					IL_036F:
					num = 27;
				}
			}
			return rectangleF;
		}
		}
	}

	// Token: 0x06001982 RID: 6530 RVA: 0x00148478 File Offset: 0x00147478
	private static spr\u20F9 ᜀ(spr\u20DF A_0, spr\u20DF A_1)
	{
		if (A_0.ᜅ(A_1))
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_002B;
				}
			}
			IL_002B:
			if (false)
			{
			}
			return new spr\u20F9(0);
		}
		if (true)
		{
		}
		spr\u237E spr_u237E;
		spr\u237E spr_u237E2;
		PointF[] array;
		byte b = spr\u20DF.ᜀ(A_0, A_1, out spr_u237E, out spr_u237E2, out array);
		return spr\u20DF.ᜀ(b, A_1, spr_u237E, spr_u237E2, array);
	}

	// Token: 0x06001983 RID: 6531 RVA: 0x001484E0 File Offset: 0x001474E0
	private static byte ᜀ(spr\u20DF A_0, spr\u20DF A_1, out spr\u237E A_2, out spr\u237E A_3, out PointF[] A_4)
	{
		switch (0)
		{
		default:
		{
			byte b;
			for (;;)
			{
				IL_0065:
				A_2 = new spr\u237E();
				A_3 = new spr\u237E();
				A_4 = new PointF[4];
				int num = 0;
				b = 0;
				int num2 = 0;
				int num3 = 3;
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
						switch (num3)
						{
						case 0:
							goto IL_016A;
						case 1:
						{
							spr\u237E spr_u237E;
							if (spr_u237E.ᜁ() != 0)
							{
								num3 = 2;
								continue;
							}
							goto IL_0090;
						}
						case 2:
						{
							A_3.ᜂ(A_1.ᜋ()[num2]);
							b += 1;
							int num4 = 0;
							num3 = 0;
							continue;
						}
						case 3:
							goto IL_011D;
						case 4:
							goto IL_0090;
						case 5:
							return b;
						case 6:
						{
							spr\u237E spr_u237E;
							int num4;
							if (num4 >= spr_u237E.ᜁ())
							{
								num3 = 4;
								continue;
							}
							A_2.ᜂ(spr_u237E.ᜀ(num4));
							PointF[] array;
							A_4[num++] = array[num4];
							num4++;
							num3 = 9;
							continue;
						}
						case 7:
							goto IL_011D;
						case 8:
						{
							if (num2 >= A_1.ᜋ().Length)
							{
								num3 = 5;
								continue;
							}
							PointF[] array;
							spr\u237E spr_u237E = A_0.ᜀ(A_1.ᜋ()[num2], out array);
							num3 = 1;
							continue;
						}
						case 9:
							goto IL_016A;
						}
						goto IL_0065;
						IL_0090:
						num2++;
						num3 = 7;
						continue;
						IL_016A:
						if (true)
						{
						}
						num3 = 6;
						continue;
					}
					IL_011D:
					num3 = 8;
				}
			}
			return b;
		}
		}
	}

	// Token: 0x06001984 RID: 6532 RVA: 0x0014868C File Offset: 0x0014768C
	private static spr\u20F9 ᜀ(byte A_0, spr\u20DF A_1, spr\u237E A_2, spr\u237E A_3, PointF[] A_4)
	{
		int num = 4;
		spr\u20F9 spr_u20F;
		for (;;)
		{
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					for (;;)
					{
						if (true)
						{
						}
						switch (A_0)
						{
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								goto IL_0085;
							}
							break;
						case 2:
							goto IL_005B;
						}
						break;
					}
					num2 = 2;
					continue;
					IL_005B:
					spr_u20F = spr\u20DF.ᜀ(A_1, A_3, A_4);
					num2 = 1;
					continue;
					IL_0085:
					if (false)
					{
					}
					spr_u20F = spr\u20DF.ᜀ(A_1, A_2, A_3, A_4);
					num2 = 4;
					continue;
				case 1:
					goto IL_006D;
				case 2:
					num2 = 3;
					continue;
				case 3:
					goto IL_00AE;
				case 4:
					goto IL_00A1;
				}
				break;
			}
		}
		IL_006D:
		IL_00A1:
		return spr_u20F;
		IL_00AE:
		throw new InvalidOperationException(PdfNamedAction.b("튁\ue883\ue385\ue987黎\ue98b꺍\ue28f\uf791\ue493秊\uea97\uee99벛ﮝ\ud89f송솣횥\udca7쎩쎫삭", num));
	}

	// Token: 0x06001985 RID: 6533 RVA: 0x00148760 File Offset: 0x00147760
	private static spr\u20F9 ᜀ(spr\u20DF A_0, spr\u237E A_1, spr\u237E A_2, PointF[] A_3)
	{
		switch (0)
		{
		default:
		{
			int num = 1;
			spr\u259F spr_u259F;
			spr\u20F9 spr_u20F;
			PointF pointF2;
			for (;;)
			{
				PointF pointF;
				PointF[] array;
				PointF[] array2;
				int num3;
				switch (num)
				{
				case 0:
					goto IL_0210;
				case 2:
					pointF = A_2.ᜀ(0).ᜃ();
					goto IL_0169;
				case 3:
				{
					int num2;
					array[num2] = (A_0.ᜂ(A_1.ᜀ(num2).ᜃ()) ? A_1.ᜀ(num2).ᜃ() : A_1.ᜀ(num2).ᜋ());
					array2[num2] = A_3[num2];
					num2++;
					num = 18;
					continue;
				}
				case 4:
					goto IL_01D9;
				case 5:
					if (spr_u259F.ᜇ())
					{
						num = 12;
						continue;
					}
					goto IL_0235;
				case 6:
				{
					if (A_2.ᜁ() != 1)
					{
						num = 7;
						continue;
					}
					byte b = 3;
					spr_u20F = new spr\u20F9((int)b);
					array2 = new PointF[2];
					array = new PointF[2];
					int num2 = 0;
					num = 4;
					continue;
				}
				case 7:
					goto IL_0291;
				case 8:
					spr_u259F = A_0.ᜀ(A_2.ᜀ(0));
					pointF2 = spr_u259F.ᜃ();
					num = 5;
					continue;
				case 9:
					pointF = A_2.ᜀ(0).ᜋ();
					goto IL_0169;
				case 10:
				{
					int num2;
					if (num2 >= 2)
					{
						num = 17;
						continue;
					}
					num = 3;
					continue;
				}
				case 11:
					goto IL_01D4;
				case 12:
					pointF2.X = array[0].X;
					num = 11;
					continue;
				case 13:
					goto IL_0210;
				case 14:
					if (num3 >= 2)
					{
						num = 8;
						continue;
					}
					num = 19;
					continue;
				case 15:
					goto IL_0254;
				case 16:
					if (true)
					{
					}
					num = 6;
					continue;
				case 17:
					num3 = 0;
					num = 0;
					continue;
				case 18:
					goto IL_01D9;
				case 19:
					if (num3 != 0)
					{
						num = 20;
						continue;
					}
					num = 2;
					continue;
				case 20:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0235;
					default:
						if (false)
						{
						}
						num = 9;
						continue;
					}
					break;
				}
				if (A_1.ᜁ() == 2)
				{
					num = 16;
					continue;
				}
				break;
				IL_0169:
				PointF pointF3 = pointF;
				PointF pointF4 = spr\u20DF.ᜀ(pointF3, array2);
				PointF pointF5 = spr\u20DF.ᜀ(pointF4, array);
				spr\u20DF spr_u20DF = new spr\u20DF(spr\u20DF.ᜀ(pointF3, pointF4, pointF5));
				spr_u20DF.ᜄ(A_0);
				spr_u20F.ᜀ(spr_u20DF);
				num3++;
				num = 13;
				continue;
				IL_01D9:
				num = 10;
				continue;
				IL_0210:
				num = 14;
				continue;
				IL_0235:
				pointF2.Y = array[0].Y;
				num = 15;
			}
			IL_015E:
			throw new ArgumentOutOfRangeException("");
			IL_01D4:
			IL_0254:
			goto IL_0328;
			IL_0291:
			goto IL_015E;
			IL_0328:
			spr\u20DF spr_u20DF2 = new spr\u20DF(spr\u20DF.ᜀ(spr_u259F.ᜃ(), spr_u259F.ᜋ(), pointF2));
			spr_u20DF2.ᜄ(A_0);
			spr_u20F.ᜀ(spr_u20DF2);
			return spr_u20F;
		}
		}
	}

	// Token: 0x06001986 RID: 6534 RVA: 0x00148AC4 File Offset: 0x00147AC4
	private static spr\u20F9 ᜀ(spr\u20DF A_0, spr\u237E A_1, PointF[] A_2)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_000E:
				int num = 1;
				for (;;)
				{
					spr\u20F9 spr_u20F;
					int num2;
					spr\u237E spr_u237E;
					switch (num)
					{
					case 0:
						return spr_u20F;
					case 2:
						goto IL_0145;
					case 3:
					{
						if (true)
						{
						}
						if (num2 >= 2)
						{
							num = 0;
							continue;
						}
						spr\u20DF spr_u20DF = new spr\u20DF(spr\u20DF.ᜀ(new ArrayList(4)
						{
							spr_u237E.ᜀ(num2).ᜃ(),
							spr\u20DF.ᜀ(spr_u237E.ᜀ(num2).ᜃ(), A_2),
							spr_u237E.ᜀ(num2).ᜋ(),
							spr\u20DF.ᜀ(spr_u237E.ᜀ(num2).ᜋ(), A_2)
						}));
						spr_u20DF.ᜄ(A_0);
						spr_u20F.ᜀ(spr_u20DF);
						num2++;
						num = 4;
						continue;
					}
					case 4:
						goto IL_0145;
					case 5:
						goto IL_004D;
					}
					if (A_1.ᜁ() < 2)
					{
						num = 5;
						continue;
					}
					spr_u20F = new spr\u20F9();
					spr_u237E = A_0.ᜆ();
					spr_u237E.ᜁ(A_1.ᜀ(0));
					spr_u237E.ᜁ(A_1.ᜀ(1));
					num2 = 0;
					num = 2;
					continue;
					IL_0145:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_000E;
					default:
						if (false)
						{
						}
						num = 3;
						break;
					}
				}
			}
			IL_004D:
			throw new ArgumentOutOfRangeException("");
		}
	}

	// Token: 0x06001987 RID: 6535 RVA: 0x00148C5C File Offset: 0x00147C5C
	private static PointF ᜀ(PointF A_0, PointF[] A_1)
	{
		switch (0)
		{
		default:
		{
			PointF pointF;
			for (;;)
			{
				IL_0057:
				pointF = PointF.Empty;
				double num = double.PositiveInfinity;
				int num2 = 0;
				int num3 = 2;
				for (;;)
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
						switch (num3)
						{
						case 0:
							goto IL_0078;
						case 1:
							return pointF;
						case 2:
							goto IL_00DA;
						case 3:
						{
							if (num2 >= A_1.Length)
							{
								num3 = 1;
								continue;
							}
							PointF pointF2 = A_1[num2];
							double num4 = spr\u2499.ᜁ(A_0, pointF2);
							num3 = 6;
							continue;
						}
						case 4:
						{
							PointF pointF2;
							pointF = pointF2;
							double num4;
							num = num4;
							num3 = 0;
							continue;
						}
						case 5:
							goto IL_00DA;
						case 6:
						{
							double num4;
							if (num4 < num)
							{
								num3 = 4;
								continue;
							}
							goto IL_0078;
						}
						}
						goto IL_0057;
						IL_00DA:
						num3 = 3;
						continue;
						IL_0078:
						num2++;
						break;
					}
					num3 = 5;
				}
			}
			return pointF;
		}
		}
	}

	// Token: 0x06001988 RID: 6536 RVA: 0x00148D68 File Offset: 0x00147D68
	private static bool ᜀ(float A_0, float A_1)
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
		return spr\u2499.ᜀ(A_0, A_1, 0.009999999776482582);
	}

	// Token: 0x06001989 RID: 6537 RVA: 0x00148DB4 File Offset: 0x00147DB4
	private static spr\u20F9 ᜀ(spr\u20DF A_0, spr\u20DF A_1, PointF A_2)
	{
		spr\u20F9 spr_u20F;
		for (;;)
		{
			for (;;)
			{
				spr_u20F = spr\u20DF.ᜀ(A_1, A_2);
				int num = spr_u20F.ᜀ() - 1;
				int num2 = 6;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return spr_u20F;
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
							if (num < 0)
							{
								num2 = 0;
								continue;
							}
							num2 = 2;
							continue;
						}
						break;
					case 2:
						if (spr_u20F.ᜁ(num).ᜅ(A_0))
						{
							num2 = 3;
							continue;
						}
						num--;
						num2 = 5;
						continue;
					case 3:
						if (true)
						{
						}
						spr_u20F.ᜀ(num);
						num2 = 4;
						continue;
					case 4:
						return spr_u20F;
					case 5:
						goto IL_0087;
					case 6:
						goto IL_0087;
					}
					break;
					IL_0087:
					num2 = 1;
				}
			}
		}
		return spr_u20F;
	}

	// Token: 0x0600198A RID: 6538 RVA: 0x00148E8C File Offset: 0x00147E8C
	private static spr\u20F9 ᜀ(spr\u20DF A_0, spr\u20DF A_1, PointF A_2, PointF A_3)
	{
		switch (0)
		{
		default:
		{
			ArrayList arrayList;
			for (;;)
			{
				arrayList = new ArrayList(4);
				int num = 0;
				int num2 = 0;
				for (;;)
				{
					spr\u237E spr_u237E;
					PointF pointF;
					spr\u259F spr_u259F;
					PointF pointF2;
					PointF[] array;
					spr\u259F spr_u259F2;
					switch (num2)
					{
					case 0:
						goto IL_024B;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_019A;
						default:
							if (false)
							{
							}
							if (spr_u237E.ᜁ() >= 1)
							{
								num2 = 12;
								continue;
							}
							num2 = 6;
							continue;
						}
						break;
					case 2:
						pointF = A_2;
						goto IL_00AB;
					case 3:
						goto IL_0239;
					case 4:
						if (spr_u237E.ᜁ() < 1)
						{
							num2 = 8;
							continue;
						}
						num2 = 13;
						continue;
					case 5:
						num2 = 17;
						continue;
					case 6:
						if (spr_u237E.ᜁ() == 0)
						{
							num2 = 7;
							continue;
						}
						goto IL_0239;
					case 7:
						goto IL_019A;
					case 8:
						goto IL_01CA;
					case 9:
						goto IL_026A;
					case 10:
						goto IL_0239;
					case 11:
						if (num != 0)
						{
							num2 = 5;
							continue;
						}
						num2 = 2;
						continue;
					case 12:
						num2 = 16;
						continue;
					case 13:
						arrayList.Add((spr_u259F.ᜃ() == pointF2) ? spr_u259F.ᜋ() : spr_u259F.ᜃ());
						arrayList.Add(array[0]);
						num2 = 3;
						continue;
					case 14:
						goto IL_024B;
					case 15:
						if (num > 1)
						{
							num2 = 9;
							continue;
						}
						num2 = 11;
						continue;
					case 16:
						arrayList.Add((spr_u259F2.ᜃ() == pointF2) ? spr_u259F2.ᜋ() : spr_u259F2.ᜃ());
						arrayList.Add(array[0]);
						num2 = 10;
						continue;
					case 17:
						pointF = A_3;
						goto IL_00AB;
					}
					break;
					IL_00AB:
					pointF2 = pointF;
					A_1.ᜀ(pointF2, out spr_u259F2, out spr_u259F);
					spr_u237E = A_0.ᜀ(spr_u259F2, out array);
					if (true)
					{
					}
					num2 = 1;
					continue;
					IL_019A:
					spr_u237E = A_0.ᜀ(spr_u259F, out array);
					num2 = 4;
					continue;
					IL_0239:
					num++;
					num2 = 14;
					continue;
					IL_024B:
					num2 = 15;
				}
			}
			IL_01CA:
			throw new InvalidOperationException("");
			IL_026A:
			spr\u20DF spr_u20DF = new spr\u20DF(spr\u20DF.ᜀ(arrayList));
			spr_u20DF.ᜄ(A_1);
			spr\u20F9 spr_u20F = new spr\u20F9();
			spr_u20F.ᜀ(spr_u20DF);
			return spr_u20F;
		}
		}
	}

	// Token: 0x0600198B RID: 6539 RVA: 0x0014912C File Offset: 0x0014812C
	private static bool ᜀ(RectangleF A_0, RectangleF A_1, out double A_2)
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
		A_2 = sprℯ.ᜀ(new ArrayList(4)
		{
			(double)Math.Abs(A_0.Left - A_1.Left),
			(double)Math.Abs(A_0.Right - A_1.Right),
			(double)Math.Abs(A_0.Top - A_1.Top),
			(double)Math.Abs(A_0.Bottom - A_1.Bottom)
		});
		return A_2 < 3.0;
	}

	// Token: 0x0600198C RID: 6540 RVA: 0x00149208 File Offset: 0x00148208
	private static RectangleF ᜀ(ArrayList A_0)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num2 = 17;
			float num3;
			float num4;
			float num5;
			float num6;
			for (;;)
			{
				int num7;
				switch (num2)
				{
				case 0:
					goto IL_008B;
				case 1:
				{
					PointF pointF;
					num3 = pointF.X;
					num2 = 6;
					continue;
				}
				case 2:
				{
					PointF pointF;
					if (pointF.X >= num4)
					{
						goto IL_01C0;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0196;
					default:
						if (false)
						{
						}
						num2 = 15;
						continue;
					}
					break;
				}
				case 3:
				{
					PointF pointF;
					num5 = pointF.Y;
					num2 = 13;
					continue;
				}
				case 4:
				{
					PointF pointF;
					if (pointF.Y < num6)
					{
						num2 = 11;
						continue;
					}
					goto IL_008B;
				}
				case 5:
					goto IL_0196;
				case 6:
					goto IL_00B2;
				case 7:
				{
					if (num7 >= A_0.Count)
					{
						num2 = 10;
						continue;
					}
					PointF pointF = (PointF)A_0[num7];
					num2 = 2;
					continue;
				}
				case 8:
					goto IL_01C0;
				case 9:
					goto IL_0086;
				case 10:
					goto IL_01BB;
				case 11:
				{
					PointF pointF;
					num6 = pointF.Y;
					num2 = 0;
					continue;
				}
				case 12:
					goto IL_0196;
				case 13:
					goto IL_0138;
				case 14:
				{
					PointF pointF;
					if (pointF.X > num3)
					{
						num2 = 1;
						continue;
					}
					goto IL_00B2;
				}
				case 15:
				{
					PointF pointF;
					num4 = pointF.X;
					num2 = 8;
					continue;
				}
				case 16:
				{
					PointF pointF;
					if (pointF.Y > num5)
					{
						num2 = 3;
						continue;
					}
					goto IL_0138;
				}
				}
				if (A_0.Count < 3)
				{
					num2 = 9;
					continue;
				}
				num4 = float.PositiveInfinity;
				num3 = float.NegativeInfinity;
				num6 = float.PositiveInfinity;
				num5 = float.NegativeInfinity;
				num7 = 0;
				if (true)
				{
				}
				num2 = 12;
				continue;
				IL_008B:
				num2 = 16;
				continue;
				IL_00B2:
				num2 = 4;
				continue;
				IL_0138:
				num7++;
				num2 = 5;
				continue;
				IL_0196:
				num2 = 7;
				continue;
				IL_01C0:
				num2 = 14;
			}
			IL_0086:
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("㽽\uf47fꊁ\ue883\ue385\ue987黎\uf88b꺍ꎏ늑\ue493秊\uf197\uf499\ue89b\ued9d肟킡솣\ud7a5\udda7쎩\udeab쮭풯鲱", num));
			IL_01BB:
			return RectangleF.FromLTRB(num4, num6, num3, num5);
		}
		}
	}

	// Token: 0x0600198D RID: 6541 RVA: 0x00149464 File Offset: 0x00148464
	internal RectangleF ᜎ()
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
		return this.ᜅ;
	}

	// Token: 0x0600198E RID: 6542 RVA: 0x001494A8 File Offset: 0x001484A8
	internal Color ᜌ()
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
		return this.ᜇ;
	}

	// Token: 0x0600198F RID: 6543 RVA: 0x001494EC File Offset: 0x001484EC
	internal void ᜀ(Color A_0)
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
		this.ᜇ = A_0;
		this.ᜉ = true;
	}

	// Token: 0x06001990 RID: 6544 RVA: 0x00149538 File Offset: 0x00148538
	internal Color ᜅ()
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
		return this.ᜆ;
	}

	// Token: 0x06001991 RID: 6545 RVA: 0x0014957C File Offset: 0x0014857C
	internal void ᜁ(Color A_0)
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
		this.ᜆ = A_0;
		this.ᜈ = true;
	}

	// Token: 0x06001992 RID: 6546 RVA: 0x001495C8 File Offset: 0x001485C8
	internal bool ᜈ()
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
		return this.ᜈ;
	}

	// Token: 0x06001993 RID: 6547 RVA: 0x0014960C File Offset: 0x0014860C
	internal bool ᜉ()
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

	// Token: 0x06001994 RID: 6548 RVA: 0x00149650 File Offset: 0x00148650
	internal virtual bool ᜀ()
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
		return false;
	}

	// Token: 0x06001995 RID: 6549 RVA: 0x0014968C File Offset: 0x0014868C
	internal spr\u1CE8 ᜍ()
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
		return this.ᜄ;
	}

	// Token: 0x06001996 RID: 6550 RVA: 0x001496D0 File Offset: 0x001486D0
	internal void ᜁ(spr\u1CE8 A_0)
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

	// Token: 0x06001997 RID: 6551 RVA: 0x00149714 File Offset: 0x00148714
	internal PointF[] ᜊ()
	{
		switch (0)
		{
		default:
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0184;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0186;
					default:
						if (false)
						{
						}
						this.ᜃ = new PointF[4];
						this.ᜃ[0].X = this.ᜎ().Left;
						this.ᜃ[0].Y = this.ᜎ().Top;
						this.ᜃ[1].X = this.ᜎ().Right;
						this.ᜃ[1].Y = this.ᜎ().Top;
						this.ᜃ[2].X = this.ᜎ().Right;
						this.ᜃ[2].Y = this.ᜎ().Bottom;
						this.ᜃ[3].X = this.ᜎ().Left;
						this.ᜃ[3].Y = this.ᜎ().Bottom;
						num = 0;
						continue;
					}
					break;
				}
				if (this.ᜃ != null)
				{
					break;
				}
				if (true)
				{
				}
				num = 1;
			}
			IL_0184:
			IL_0186:
			return this.ᜃ;
		}
		}
	}

	// Token: 0x06001998 RID: 6552 RVA: 0x001498B0 File Offset: 0x001488B0
	internal bool ᜄ()
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_00A3;
			case 1:
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				if (false)
				{
				}
				RectangleF rectangleF;
				if (rectangleF.Width > 3f)
				{
					num = 0;
					continue;
				}
				goto IL_0032;
			}
			case 2:
			{
				RectangleF rectangleF = this.ᜎ();
				num = 1;
				continue;
			}
			}
			if (this.ᜀ())
			{
				return false;
			}
			num = 2;
		}
		IL_0032:
		if (true)
		{
		}
		return true;
		IL_00A3:
		return this.ᜎ().Height <= 3f;
	}

	// Token: 0x06001999 RID: 6553 RVA: 0x00149964 File Offset: 0x00148964
	internal spr\u259F ᜏ()
	{
		switch (0)
		{
		default:
		{
			float num;
			PointF location;
			PointF pointF;
			for (;;)
			{
				IL_0027:
				if (true)
				{
				}
				int num2;
				RectangleF rectangleF;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00E9:
					num = this.ᜎ().Height;
					location.Y += num / 2f;
					pointF = new PointF(this.ᜎ().Right, location.Y);
					num2 = 2;
					break;
				default:
					if (false)
					{
					}
					location = this.ᜎ().Location;
					rectangleF = this.ᜎ();
					num2 = 1;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_008D;
					case 1:
						if (rectangleF.Width > this.ᜎ().Height)
						{
							num2 = 0;
							continue;
						}
						num = this.ᜎ().Width;
						location.X += num / 2f;
						pointF = new PointF(location.X, this.ᜎ().Bottom);
						num2 = 3;
						continue;
					case 2:
						goto IL_0137;
					case 3:
						goto IL_00E7;
					}
					goto IL_0027;
				}
				IL_008D:
				goto IL_00E9;
			}
			IL_00E7:
			IL_0137:
			spr\u259F spr_u259F = new spr\u259F(location, pointF);
			spr_u259F.ᜀ(this.ᜌ());
			spr_u259F.ᜂ(base.ᜑ());
			spr_u259F.ᜀ(num);
			return spr_u259F;
		}
		}
	}

	// Token: 0x0600199A RID: 6554 RVA: 0x00149AD4 File Offset: 0x00148AD4
	internal float ᜐ()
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

	// Token: 0x0600199B RID: 6555 RVA: 0x00149B18 File Offset: 0x00148B18
	internal spr\u259F[] ᜋ()
	{
		int num = 1;
		for (;;)
		{
			int num2;
			int num3;
			switch (num)
			{
			case 0:
				num2 = 0;
				goto IL_0091;
			case 2:
				goto IL_0064;
			case 3:
				goto IL_004D;
			case 4:
				goto IL_004D;
			case 5:
				IL_0147:
				num2 = num3 + 1;
				goto IL_0091;
			case 6:
			{
				int num4;
				if (num3 >= num4)
				{
					num = 2;
					continue;
				}
				num = 8;
				continue;
			}
			case 7:
				num = 0;
				continue;
			case 8:
			{
				int num4;
				if (num3 >= num4 - 1)
				{
					num = 7;
					continue;
				}
				if (true)
				{
				}
				num = 5;
				continue;
			}
			case 9:
			{
				int num4 = 4;
				this.ᜂ = new spr\u259F[num4];
				num3 = 0;
				num = 3;
				continue;
			}
			}
			if (this.ᜂ == null)
			{
				num = 9;
				continue;
			}
			break;
			IL_004D:
			num = 6;
			continue;
			IL_0091:
			int num5 = num2;
			this.ᜂ[num3] = new spr\u259F(this.ᜊ()[num3], this.ᜊ()[num5]);
			this.ᜂ[num3].ᜀ(this.ᜅ());
			this.ᜂ[num3].ᜀ(this.ᜐ());
			this.ᜂ[num3].ᜂ(base.ᜑ());
			num3++;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0147;
			default:
				if (false)
				{
				}
				num = 4;
				break;
			}
		}
		IL_0064:
		return this.ᜂ;
	}

	// Token: 0x0400187D RID: 6269
	private new const float ᜀ = 0.01f;

	// Token: 0x0400187E RID: 6270
	internal const float ᜁ = 3f;

	// Token: 0x0400187F RID: 6271
	private spr\u259F[] ᜂ;

	// Token: 0x04001880 RID: 6272
	private PointF[] ᜃ;

	// Token: 0x04001881 RID: 6273
	private spr\u1CE8 ᜄ;

	// Token: 0x04001882 RID: 6274
	private RectangleF ᜅ;

	// Token: 0x04001883 RID: 6275
	private Color ᜆ = Color.Empty;

	// Token: 0x04001884 RID: 6276
	private Color ᜇ = Color.Empty;

	// Token: 0x04001885 RID: 6277
	private bool ᜈ;

	// Token: 0x04001886 RID: 6278
	private bool ᜉ;

	// Token: 0x04001887 RID: 6279
	private float ᜊ;
}
