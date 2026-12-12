using System;
using System.Drawing;
using Spire.CompoundFile.Doc;
using Spire.Doc.Fields.Shape;

// Token: 0x02000410 RID: 1040
internal class sprᝀ
{
	// Token: 0x060039CC RID: 14796 RVA: 0x0035B214 File Offset: 0x0035A214
	internal static PointF[] ᜀ(spr\u2055[] A_0)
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
		return sprᝀ.ᜀ(A_0, null);
	}

	// Token: 0x060039CD RID: 14797 RVA: 0x0035B258 File Offset: 0x0035A258
	private static PointF[] ᜀ(spr\u2055[] A_0, int[] A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 5;
			for (;;)
			{
				PointF[] array;
				int num2;
				int num3;
				int num4;
				switch (num)
				{
				case 0:
					return array;
				case 1:
					if (A_1 != null)
					{
						num = 2;
						continue;
					}
					goto IL_00DC;
				case 2:
					num = 8;
					continue;
				case 3:
					goto IL_0064;
				case 4:
				{
					if (num2 >= A_0.Length)
					{
						num = 0;
						continue;
					}
					spr\u2055 spr_u = A_0[num2];
					num3 = spr_u.ᜂ().ᜂ();
					num4 = spr_u.ᜁ().ᜂ();
					num = 1;
					continue;
				}
				case 6:
				{
					spr\u2055 spr_u;
					if (spr_u.ᜁ().ᜁ())
					{
						num = 7;
						continue;
					}
					goto IL_00DC;
				}
				case 7:
				{
					spr\u2055 spr_u;
					num4 = A_1[spr_u.ᜁ().ᜂ()];
					num = 11;
					continue;
				}
				case 8:
				{
					spr\u2055 spr_u;
					if (spr_u.ᜂ().ᜁ())
					{
						num = 13;
						continue;
					}
					goto IL_0106;
				}
				case 9:
					goto IL_00DA;
				case 10:
					if (true)
					{
					}
					goto IL_0106;
				case 11:
					goto IL_00DC;
				case 12:
					goto IL_0130;
				case 13:
				{
					spr\u2055 spr_u;
					num3 = A_1[spr_u.ᜂ().ᜂ()];
					num = 10;
					continue;
				}
				}
				if (A_0 == null)
				{
					num = 3;
					continue;
				}
				array = new PointF[A_0.Length];
				num2 = 0;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00DA;
				default:
					if (false)
					{
					}
					num = 9;
					continue;
				}
				IL_00DC:
				array[num2] = new PointF((float)num3, (float)num4);
				num2++;
				num = 12;
				continue;
				IL_0106:
				num = 6;
				continue;
				IL_0130:
				num = 4;
				continue;
				IL_00DA:
				goto IL_0130;
			}
			IL_0064:
			return null;
		}
		}
	}

	// Token: 0x060039CE RID: 14798 RVA: 0x0035B428 File Offset: 0x0035A428
	private static RectangleF ᜀ(spr\u1937 A_0, int[] A_1)
	{
		spr\u1D34[] array;
		for (;;)
		{
			for (;;)
			{
				bool flag = sprᝀ.ᜁ(A_0);
				array = A_0.\u173D();
				int num = array.Length;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (!flag)
						{
							num2 = 4;
							continue;
						}
						num2 = 3;
						continue;
					case 1:
						switch (num)
						{
						case 1:
							goto IL_0072;
						case 2:
							num2 = 0;
							continue;
						case 3:
							goto IL_0085;
						case 4:
						case 5:
							goto IL_00DD;
						case 6:
							goto IL_007C;
						default:
							num2 = 5;
							continue;
						}
						break;
					case 2:
						goto IL_0099;
					case 3:
						goto IL_00D1;
					case 4:
						num2 = 2;
						continue;
					case 5:
						num2 = 6;
						continue;
					case 6:
						goto IL_00A9;
					}
					break;
				}
			}
			IL_00DD:
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			default:
				goto IL_00FB;
			}
			IL_00A9:
			goto IL_00DD;
		}
		IL_0072:
		return sprᝀ.ᜀ(array[0], A_1);
		IL_007C:
		return sprᝀ.ᜀ(A_0, array, A_1);
		IL_0085:
		return sprᝀ.ᜀ(A_0, array, A_1);
		IL_0099:
		spr\u1D34 spr_u1D = array[3];
		goto IL_00D6;
		IL_00D1:
		spr_u1D = array[0];
		IL_00D6:
		return sprᝀ.ᜀ(spr_u1D, A_1);
		IL_00FB:
		if (false)
		{
		}
		return new RectangleF(0f, 0f, (float)A_0.\u1776(), (float)A_0.ឍ());
	}

	// Token: 0x060039CF RID: 14799 RVA: 0x0035B554 File Offset: 0x0035A554
	private static RectangleF ᜀ(spr\u1937 A_0, spr\u1D34[] A_1, int[] A_2)
	{
		switch (0)
		{
		default:
		{
			int num;
			RectangleF rectangleF;
			RectangleF rectangleF2;
			float num6;
			for (;;)
			{
				num = 0;
				int num2 = 16;
				for (;;)
				{
					sprᥴ sprᥴ;
					float num4;
					float num5;
					float num7;
					switch (num2)
					{
					case 0:
						goto IL_02A3;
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
							if (A_0.\u1718() == null)
							{
								goto IL_01D2;
							}
							break;
						}
						num2 = 8;
						continue;
					case 2:
						num2 = 11;
						continue;
					case 3:
						if (sprᥴ.ᜇ.ᜀ() == 0)
						{
							num2 = 5;
							continue;
						}
						goto IL_0082;
					case 4:
					{
						if (A_0.\u1718().Length == 0)
						{
							num2 = 0;
							continue;
						}
						sprᥴ = A_0.\u1718()[0];
						int num3 = A_0.ᜂ(1);
						if (true)
						{
						}
						num2 = 18;
						continue;
					}
					case 5:
						num4 = sprᝀ.ᜁ(sprᥴ.ᜋ, A_2);
						num5 = sprᝀ.ᜁ(sprᥴ.ᜌ, A_2);
						num2 = 10;
						continue;
					case 6:
						goto IL_0204;
					case 7:
						num2 = 3;
						continue;
					case 8:
						num2 = 4;
						continue;
					case 9:
					{
						rectangleF = sprᝀ.ᜀ(A_1[num], A_2);
						rectangleF2 = sprᝀ.ᜀ(A_1[num + 1], A_2);
						int num3;
						num6 = sprᝀ.ᜁ(num4, num7, (float)num3);
						num2 = 12;
						continue;
					}
					case 10:
						goto IL_0204;
					case 11:
						if (!sprᝀ.ᜁ(A_0))
						{
							num2 = 15;
							continue;
						}
						goto IL_00E2;
					case 12:
						goto IL_0156;
					case 13:
						goto IL_01CD;
					case 14:
						goto IL_00E2;
					case 15:
						num = 3;
						num2 = 14;
						continue;
					case 16:
						if (A_1.Length == 6)
						{
							num2 = 2;
							continue;
						}
						goto IL_00E2;
					case 17:
					{
						int num3;
						if ((float)num3 < num7)
						{
							num2 = 9;
							continue;
						}
						rectangleF = sprᝀ.ᜀ(A_1[num + 1], A_2);
						rectangleF2 = sprᝀ.ᜀ(A_1[num + 2], A_2);
						num6 = sprᝀ.ᜁ(num7, num5, (float)num3 - num7);
						num2 = 13;
						continue;
					}
					case 18:
						if (sprᥴ.ᜇ.ᜂ() == HandlePositionType.Adjust)
						{
							num2 = 7;
							continue;
						}
						goto IL_0082;
					}
					break;
					IL_0082:
					num4 = sprᝀ.ᜁ(sprᥴ.ᜍ, A_2);
					num5 = sprᝀ.ᜁ(sprᥴ.ᜎ, A_2);
					num2 = 6;
					continue;
					IL_00E2:
					num2 = 1;
					continue;
					IL_0204:
					num7 = num4 + (num5 - num4) / 2f;
					num2 = 17;
				}
			}
			IL_0156:
			IL_01CD:
			goto IL_02A8;
			IL_01D2:
			return sprᝀ.ᜀ(A_1[num], A_2);
			IL_02A3:
			goto IL_01D2;
			IL_02A8:
			return sprᝀ.ᜀ(rectangleF, rectangleF2, num6);
		}
		}
	}

	// Token: 0x060039D0 RID: 14800 RVA: 0x0035B814 File Offset: 0x0035A814
	private static bool ᜁ(spr\u1937 A_0)
	{
		while (A_0.ᜧ().ᜀ() != LayoutFlow.Horizontal)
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
				return A_0.ᜧ().ᜀ() == LayoutFlow.HorizontalIdeographic;
			}
		}
		return true;
	}

	// Token: 0x060039D1 RID: 14801 RVA: 0x0035B870 File Offset: 0x0035A870
	private static float ᜁ(float A_0, float A_1, float A_2)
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
		return A_2 / (A_1 - A_0);
	}

	// Token: 0x060039D2 RID: 14802 RVA: 0x0035B8B4 File Offset: 0x0035A8B4
	private static RectangleF ᜀ(RectangleF A_0, RectangleF A_1, float A_2)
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
		float num = sprᝀ.ᜀ(A_0.X, A_1.X, A_2);
		float num2 = sprᝀ.ᜀ(A_0.Y, A_1.Y, A_2);
		float num3 = sprᝀ.ᜀ(A_0.Right, A_1.Right, A_2) - num;
		float num4 = sprᝀ.ᜀ(A_0.Bottom, A_1.Bottom, A_2) - num2;
		return new RectangleF(num, num2, num3, num4);
	}

	// Token: 0x060039D3 RID: 14803 RVA: 0x0035B950 File Offset: 0x0035A950
	private static float ᜀ(float A_0, float A_1, float A_2)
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
		return A_0 + (A_1 - A_0) * A_2;
	}

	// Token: 0x060039D4 RID: 14804 RVA: 0x0035B994 File Offset: 0x0035A994
	private static RectangleF ᜀ(spr\u1D34 A_0, int[] A_1)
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
		float num = sprᝀ.ᜀ(A_0.ᜀ, A_1);
		float num2 = sprᝀ.ᜀ(A_0.ᜁ, A_1);
		float num3 = sprᝀ.ᜀ(A_0.ᜂ, A_1) - num;
		float num4 = sprᝀ.ᜀ(A_0.ᜃ, A_1) - num2;
		return new RectangleF(num, num2, num3, num4);
	}

	// Token: 0x060039D5 RID: 14805 RVA: 0x0035BA10 File Offset: 0x0035AA10
	private static void ᜀ(sprṏ A_0, PointF[] A_1)
	{
		Size size;
		int num2;
		for (;;)
		{
			ShapeType shapeType = A_0.ᜉ().\u1774();
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 1:
					switch (shapeType)
					{
					case ShapeType.Rectangle:
						goto IL_00EA;
					case ShapeType.RoundRectangle:
						size = A_0.ᜉ().ព();
						num2 = A_0.ᜉ().ᜂ(1);
						num = 5;
						continue;
					case ShapeType.Ellipse:
						goto IL_0094;
					default:
						num = 3;
						continue;
					}
					break;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0054;
					default:
						goto IL_0107;
					}
					break;
				case 3:
					goto IL_0054;
				case 4:
					goto IL_00DD;
				case 5:
					if (num2 == 0)
					{
						num = 4;
						continue;
					}
					goto IL_0056;
				case 6:
					if (shapeType != ShapeType.Line)
					{
						num = 0;
						continue;
					}
					goto IL_0073;
				}
				break;
				IL_0054:
				num = 6;
			}
		}
		IL_0056:
		sprᝀ.ᜀ(A_0, num2, size);
		return;
		IL_0073:
		sprᝀ.ᜁ(A_0);
		return;
		IL_0094:
		A_0.ᜀ(sprᝀ.ᜀ(A_0));
		return;
		IL_00DD:
		if (true)
		{
		}
		sprᝀ.ᜂ(A_0);
		return;
		IL_00EA:
		sprᝀ.ᜂ(A_0);
		return;
		IL_0107:
		if (false)
		{
		}
		A_0.ᜀ(A_0.ᜉ().ᝀ());
		A_0.ᜀ(A_1);
	}

	// Token: 0x060039D6 RID: 14806 RVA: 0x0035BB44 File Offset: 0x0035AB44
	private static void ᜂ(sprṏ A_0)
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
		Size size = A_0.ᜉ().ព();
		A_0.ᜀ(new sprỬ[3]);
		A_0.ᜋ()[0] = new sprỬ(PathType.MoveTo, 0);
		A_0.ᜋ()[1] = new sprỬ(PathType.LineTo, 3);
		A_0.ᜀ(new PointF[]
		{
			PointF.Empty,
			PointF.Empty,
			PointF.Empty,
			PointF.Empty
		});
		A_0.ᜆ()[0] = new PointF(0f, 0f);
		A_0.ᜆ()[1] = new PointF((float)size.Width, 0f);
		A_0.ᜆ()[2] = new PointF((float)size.Width, (float)size.Height);
		A_0.ᜆ()[3] = new PointF(0f, (float)size.Height);
		A_0.ᜋ()[2] = new sprỬ(PathType.Close, 0);
	}

	// Token: 0x060039D7 RID: 14807 RVA: 0x0035BCA4 File Offset: 0x0035ACA4
	private static void ᜁ(sprṏ A_0)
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
		Size size = A_0.ᜉ().ព();
		A_0.ᜀ(new sprỬ[2]);
		A_0.ᜋ()[0] = new sprỬ(PathType.MoveTo, 0);
		A_0.ᜋ()[1] = new sprỬ(PathType.LineTo, 1);
		A_0.ᜀ(new PointF[]
		{
			PointF.Empty,
			PointF.Empty
		});
		A_0.ᜆ()[1] = new PointF((float)size.Width, (float)size.Height);
	}

	// Token: 0x060039D8 RID: 14808 RVA: 0x0035BD6C File Offset: 0x0035AD6C
	private static RectangleF ᜀ(sprṏ A_0)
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
		Size size = A_0.ᜉ().ព();
		A_0.ᜀ(new sprỬ[2]);
		A_0.ᜋ()[0] = new sprỬ(PathType.AngleEllipse, 3);
		A_0.ᜀ(new PointF[]
		{
			PointF.Empty,
			PointF.Empty,
			PointF.Empty
		});
		float num = (float)size.Width * 0.5f;
		float num2 = (float)size.Height * 0.5f;
		A_0.ᜆ()[0] = new PointF(num, num2);
		A_0.ᜆ()[1] = new PointF(num, num2);
		A_0.ᜆ()[2] = new PointF(0f, -23592960f);
		A_0.ᜋ()[1] = new sprỬ(PathType.Close, 0);
		return sprᝀ.ᜀ(size);
	}

	// Token: 0x060039D9 RID: 14809 RVA: 0x0035BE98 File Offset: 0x0035AE98
	private static RectangleF ᜀ(Size A_0)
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
		float num = (float)A_0.Height / (float)A_0.Width;
		float num2 = (float)A_0.Width * 0.5f;
		float num3 = (float)A_0.Height * 0.5f;
		float num4 = num3 * num3;
		float num5 = num2 * num2;
		float num6 = (float)Math.Sqrt((double)(num5 * num4 / (num4 + num * num * num5)));
		float num7 = num * num6;
		float num8 = -num6;
		float num9 = num * num8;
		PointF pointF = new PointF(num8 + num2, num9 + num3);
		PointF pointF2 = new PointF(num6 + num2, num7 + num3);
		SizeF sizeF = new SizeF(pointF2.X - pointF.X, pointF2.Y - pointF.Y);
		return new RectangleF(pointF, sizeF);
	}

	// Token: 0x060039DA RID: 14810 RVA: 0x0035BF84 File Offset: 0x0035AF84
	private static void ᜀ(sprṏ A_0, int A_1, Size A_2)
	{
		switch (0)
		{
		default:
		{
			int num2;
			int num3;
			for (;;)
			{
				SizeF sizeF = A_0.ᜌ();
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00ED;
					case 1:
						if (sizeF.Width <= A_0.ᜌ().Height)
						{
							num2 = A_1;
							num3 = (int)(A_0.ᜌ().Width / A_0.ᜌ().Height * (float)A_1);
							num = 3;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00ED;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num = 2;
							continue;
						}
						break;
					case 2:
						num3 = A_1;
						num2 = (int)(A_0.ᜌ().Height / A_0.ᜌ().Width * (float)A_1);
						num = 0;
						continue;
					case 3:
						goto IL_00B9;
					}
					break;
				}
			}
			IL_00B9:
			IL_00ED:
			A_0.ᜀ(new sprỬ[10]);
			A_0.ᜀ(new PointF[]
			{
				PointF.Empty,
				PointF.Empty,
				PointF.Empty,
				PointF.Empty,
				PointF.Empty,
				PointF.Empty,
				PointF.Empty,
				PointF.Empty
			});
			A_0.ᜋ()[0] = new sprỬ(PathType.MoveTo, 0);
			A_0.ᜆ()[0] = new PointF(0f, (float)num3);
			A_0.ᜋ()[1] = new sprỬ(PathType.EllipticalQuadrantY, 1);
			A_0.ᜆ()[1] = new PointF((float)num2, 0f);
			A_0.ᜋ()[2] = new sprỬ(PathType.LineTo, 1);
			A_0.ᜆ()[2] = new PointF((float)(A_2.Width - num2), 0f);
			A_0.ᜋ()[3] = new sprỬ(PathType.EllipticalQuadrantX, 1);
			A_0.ᜆ()[3] = new PointF((float)A_2.Width, (float)num3);
			A_0.ᜋ()[4] = new sprỬ(PathType.LineTo, 1);
			A_0.ᜆ()[4] = new PointF((float)A_2.Width, (float)(A_2.Height - num3));
			A_0.ᜋ()[5] = new sprỬ(PathType.EllipticalQuadrantY, 1);
			A_0.ᜆ()[5] = new PointF((float)(A_2.Width - num2), (float)A_2.Height);
			A_0.ᜋ()[6] = new sprỬ(PathType.LineTo, 1);
			A_0.ᜆ()[6] = new PointF((float)num2, (float)A_2.Height);
			A_0.ᜋ()[7] = new sprỬ(PathType.EllipticalQuadrantX, 1);
			A_0.ᜆ()[7] = new PointF(0f, (float)(A_2.Height - num3));
			A_0.ᜋ()[8] = new sprỬ(PathType.Close, 1);
			A_0.ᜋ()[9] = new sprỬ(PathType.End, 0);
			return;
		}
		}
	}

	// Token: 0x060039DB RID: 14811 RVA: 0x0035C2E8 File Offset: 0x0035B2E8
	private static float ᜁ(sprṚ A_0, int[] A_1)
	{
		if (true)
		{
		}
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				num = 3;
				continue;
			case 2:
				goto IL_0068;
			case 3:
				goto IL_007C;
			}
			if (!A_0.ᜁ())
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007C;
				default:
					if (false)
					{
					}
					num = 1;
					break;
				}
			}
			else
			{
				num = 2;
			}
		}
		IL_0068:
		float num2 = (float)A_1[A_0.ᜂ() - 3];
		goto IL_0084;
		IL_007C:
		num2 = (float)A_0.ᜂ();
		IL_0084:
		return num2;
	}

	// Token: 0x060039DC RID: 14812 RVA: 0x0035C37C File Offset: 0x0035B37C
	private static float ᜀ(sprṚ A_0, int[] A_1)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 3;
				continue;
			case 1:
				goto IL_00AB;
			case 3:
				goto IL_009D;
			case 4:
				if (!A_0.ᜁ())
				{
					num = 7;
					continue;
				}
				num = 6;
				continue;
			case 5:
				goto IL_0070;
			case 6:
				goto IL_00C0;
			case 7:
				num = 5;
				continue;
			}
			if (A_0.ᜁ())
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_009D;
				default:
					if (false)
					{
					}
					num = 0;
					continue;
				}
			}
			IL_0078:
			num = 4;
			continue;
			IL_009D:
			if (A_1 != null)
			{
				goto IL_0078;
			}
			num = 1;
		}
		IL_0070:
		float num2 = (float)A_0.ᜂ();
		goto IL_00D0;
		IL_00AB:
		if (true)
		{
		}
		return 0f;
		IL_00C0:
		num2 = (float)A_1[A_0.ᜂ()];
		IL_00D0:
		return num2;
	}

	// Token: 0x060039DD RID: 14813 RVA: 0x0035C45C File Offset: 0x0035B45C
	internal static int[] ᜀ(spr\u1937 A_0)
	{
		switch (0)
		{
		default:
		{
			int[] array2;
			for (;;)
			{
				spr\u2528[] array = A_0.\u1734();
				int num = 16;
				for (;;)
				{
					spr\u2528 spr_u;
					int num2;
					int num3;
					int num4;
					int num5;
					int num6;
					int num7;
					int num9;
					int num8;
					Operation ᜀ;
					int num10;
					switch (num)
					{
					case 0:
						num2 = sprᝀ.ᜀ(A_0, array2, spr_u.ᜄ);
						goto IL_040D;
					case 1:
						goto IL_0277;
					case 2:
						goto IL_0577;
					case 3:
						goto IL_0577;
					case 4:
						num = 12;
						continue;
					case 5:
						num3 /= num4;
						num = 38;
						continue;
					case 6:
						goto IL_0577;
					case 7:
						return array2;
					case 8:
						goto IL_0577;
					case 9:
						if (num5 >= array.Length)
						{
							num = 7;
							continue;
						}
						spr_u = array[num5];
						num = 20;
						continue;
					case 10:
						if (!spr_u.ᜁ())
						{
							num = 31;
							continue;
						}
						num = 0;
						continue;
					case 11:
						goto IL_0577;
					case 12:
						if (array.Length == 0)
						{
							num = 33;
							continue;
						}
						array2 = new int[array.Length];
						num5 = 0;
						num = 18;
						continue;
					case 13:
						goto IL_0577;
					case 14:
						goto IL_0577;
					case 15:
						num = 45;
						continue;
					case 16:
						if (array != null)
						{
							num = 4;
							continue;
						}
						goto IL_0526;
					case 17:
						num6 = sprᝀ.ᜀ(A_0, array2, spr_u.ᜂ);
						goto IL_0311;
					case 18:
						goto IL_0277;
					case 19:
						goto IL_0577;
					case 20:
						if (!spr_u.ᜂ())
						{
							num = 41;
							continue;
						}
						num = 17;
						continue;
					case 21:
						num7 = sprᝀ.ᜀ(A_0, array2, spr_u.ᜃ);
						goto IL_0211;
					case 22:
						num8 = num9;
						goto IL_0528;
					case 23:
						goto IL_04E5;
					case 24:
						goto IL_0577;
					case 25:
						goto IL_0577;
					case 26:
						goto IL_0577;
					case 27:
						num6 = spr_u.ᜂ;
						goto IL_0311;
					case 28:
						num2 = spr_u.ᜄ;
						goto IL_040D;
					case 29:
						goto IL_0577;
					case 30:
						goto IL_0577;
					case 31:
						num = 28;
						continue;
					case 32:
						switch (ᜀ)
						{
						case Operation.Sum:
							num3 = num10 + num9 - num4;
							num = 14;
							continue;
						case Operation.Prod:
							num3 = num10 * num9;
							if (true)
							{
							}
							num = 43;
							continue;
						case Operation.Mid:
							num3 = (num10 + num9) / 2;
							num = 29;
							continue;
						case Operation.Abs:
							num3 = Math.Abs(num10);
							num = 8;
							continue;
						case Operation.Min:
							num3 = Math.Min(num10, num9);
							num = 6;
							continue;
						case Operation.Max:
							num3 = Math.Max(num10, num9);
							num = 3;
							continue;
						case Operation.If:
							num = 39;
							continue;
						case Operation.Mod:
							num3 = (int)Math.Sqrt((double)(num10 * num10 + num9 * num9 + num4 * num4));
							num = 34;
							continue;
						case Operation.Atan2:
							num3 = (int)(spr\u2109.ᜃ(Math.Atan2((double)num9, (double)num10)) * 65536.0);
							num = 24;
							continue;
						case Operation.Sin:
							num3 = (int)((double)num10 * Math.Sin(spr\u2109.ᜄ((double)((float)num9 / 65536f))));
							num = 19;
							continue;
						case Operation.Cos:
							num3 = (int)((double)num10 * Math.Cos(spr\u2109.ᜄ((double)((float)num9 / 65536f))));
							num = 13;
							continue;
						case Operation.CosAtan2:
							num3 = (int)((double)num10 * Math.Cos(Math.Atan2((double)num4, (double)num9)));
							num = 25;
							continue;
						case Operation.SinAtan2:
							num3 = (int)((double)num10 * Math.Sin(Math.Atan2((double)num4, (double)num9)));
							num = 11;
							continue;
						case Operation.Sqrt:
							num3 = (int)Math.Floor(Math.Sqrt((double)num10));
							num = 30;
							continue;
						case Operation.SumAngle:
							num3 = num10 + num9 * 65536 - num4 * 65536;
							num = 2;
							continue;
						case Operation.Ellipse:
							num3 = (int)((double)num4 * Math.Sqrt(1.0 - Math.Pow((double)num10 / (double)num9, 2.0)));
							num = 40;
							continue;
						case Operation.Tan:
							goto IL_01C9;
						default:
							num = 42;
							continue;
						}
						break;
					case 33:
						goto IL_030C;
					case 34:
						goto IL_0577;
					case 35:
						num8 = num4;
						goto IL_0528;
					case 36:
						num = 35;
						continue;
					case 37:
						goto IL_0577;
					case 38:
						goto IL_0577;
					case 39:
						if (num10 <= 0)
						{
							num = 36;
							continue;
						}
						num = 22;
						continue;
					case 40:
						goto IL_0577;
					case 41:
						num = 27;
						continue;
					case 42:
						num = 23;
						continue;
					case 43:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01C9;
						default:
							if (false)
							{
							}
							if (num4 != 0)
							{
								num = 5;
								continue;
							}
							goto IL_0577;
						}
						break;
					case 44:
						if (!spr_u.ᜀ())
						{
							num = 15;
							continue;
						}
						num = 21;
						continue;
					case 45:
						num7 = spr_u.ᜃ;
						goto IL_0211;
					}
					break;
					IL_01C9:
					num3 = (int)((double)num10 * Math.Tan(spr\u2109.ᜄ((double)((float)num9 / 65536f))));
					num = 26;
					continue;
					IL_0211:
					num9 = num7;
					num = 10;
					continue;
					IL_0277:
					num = 9;
					continue;
					IL_0311:
					num10 = num6;
					num = 44;
					continue;
					IL_040D:
					num4 = num2;
					ᜀ = spr_u.ᜀ;
					num = 32;
					continue;
					IL_0528:
					num3 = num8;
					num = 37;
					continue;
					IL_0577:
					array2[num5] = num3;
					num5++;
					num = 1;
				}
			}
			return array2;
			IL_030C:
			goto IL_0526;
			IL_04E5:
			throw new ArgumentOutOfRangeException();
			IL_0526:
			return null;
		}
		}
	}

	// Token: 0x060039DE RID: 14814 RVA: 0x0035CA90 File Offset: 0x0035BA90
	private static int ᜀ(spr\u1937 A_0, int[] A_1, int A_2)
	{
		int num = 7;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_2 != 508)
				{
					num2 = 2;
					continue;
				}
				num2 = 8;
				continue;
			case 2:
				num2 = 4;
				continue;
			case 3:
				if (A_2 <= 1151)
				{
					num2 = 9;
					continue;
				}
				goto IL_01FB;
			case 4:
				switch (A_2)
				{
				case 1271:
					goto IL_0278;
				case 1272:
					goto IL_007F;
				case 1273:
					goto IL_01B2;
				case 1274:
				case 1275:
					goto IL_02C5;
				case 1276:
					goto IL_0103;
				case 1277:
					goto IL_00D5;
				case 1278:
					goto IL_02AF;
				case 1279:
					goto IL_010F;
				default:
					num2 = 11;
					continue;
				}
				break;
			case 5:
				num2 = 0;
				continue;
			case 6:
				num2 = 3;
				continue;
			case 7:
				switch (A_2)
				{
				case 320:
					goto IL_006F;
				case 321:
					goto IL_00F3;
				case 322:
					goto IL_01F4;
				case 323:
					goto IL_01AB;
				case 324:
				case 325:
				case 326:
				case 335:
				case 336:
				case 337:
				case 338:
					goto IL_02C5;
				case 327:
					goto IL_0286;
				case 328:
					goto IL_0125;
				case 329:
					goto IL_01DD;
				case 330:
					goto IL_01E5;
				case 331:
					goto IL_028E;
				case 332:
					goto IL_00E1;
				case 333:
					goto IL_0067;
				case 334:
					goto IL_02A7;
				case 339:
					goto IL_01ED;
				case 340:
					goto IL_02A0;
				default:
					num2 = 5;
					continue;
				}
				break;
			case 8:
				if (!A_0.ᜨ())
				{
					num2 = 12;
					continue;
				}
				return 1;
			case 9:
				goto IL_014E;
			case 10:
				goto IL_015E;
			case 11:
				num2 = 10;
				continue;
			case 12:
				return 0;
			}
			if (A_2 >= 1024)
			{
				num2 = 6;
				continue;
			}
			IL_01FB:
			num2 = 7;
		}
		IL_0067:
		return A_0.ᜂ(7);
		IL_006F:
		return A_0.ᝍ() + A_0.\u1776() / 2;
		IL_007F:
		return (int)spr\u1712.ᜄ(A_0.\u177D());
		IL_00D5:
		return spr\u23C4.ᜈ(A_0.ន());
		IL_00E1:
		return A_0.ᜂ(6);
		IL_00F3:
		return A_0.ឈ() + A_0.ឍ() / 2;
		IL_0103:
		return spr\u23C4.ᜈ(A_0.\u177D());
		IL_010F:
		return spr\u23C4.ᜈ(A_0.ន() * 0.5);
		IL_0125:
		return A_0.ᜂ(2);
		IL_014E:
		return A_1[A_2 - 1024];
		IL_015E:
		goto IL_02C5;
		IL_01AB:
		return A_0.ឍ();
		IL_01B2:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_00F3;
		default:
			if (false)
			{
			}
			return (int)spr\u1712.ᜄ(A_0.ន());
		}
		return 1;
		IL_01DD:
		return A_0.ᜂ(3);
		IL_01E5:
		return A_0.ᜂ(4);
		IL_01ED:
		return A_0.\u1717();
		IL_01F4:
		return A_0.\u1776();
		IL_0278:
		return (int)spr\u23C4.ᜈ((int)A_0.ᜭ());
		IL_0286:
		return A_0.ᜂ(1);
		IL_028E:
		return A_0.ᜂ(5);
		IL_02A0:
		return A_0.ᜬ();
		IL_02A7:
		return A_0.ᜂ(8);
		IL_02AF:
		return spr\u23C4.ᜈ(A_0.\u177D() * 0.5);
		IL_02C5:
		if (true)
		{
		}
		throw new ArgumentOutOfRangeException(ClipboardData.b("ᵬ\u0e6eͰቲᡴ", num), string.Format(ClipboardData.b("⭬nͰṲt᭶ᡸ孺ṼṾ\ued80\ue082\uf084\ueb86\ue888ﾊ\ue88c\ueb8e놐\ue392\uf494\ue596\uf898\uf69a\uf89c\ueb9e쒠톢薤쾦좨\ud8aa趬\ud9ae킰\udfb2살튶馸풺\udbbc薾\ue1c0룂\uf5c4뫆", num), A_2));
	}
}
