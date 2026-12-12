using System;
using System.Drawing;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts.SimpleTypes;

// Token: 0x02000692 RID: 1682
internal class spr\u1D33
{
	// Token: 0x060030C8 RID: 12488 RVA: 0x00284E6C File Offset: 0x00283E6C
	internal static void ᜂ(PointF A_0, spr\u1DEF A_1, int A_2, sprᝨ A_3)
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 1:
				return;
			case 2:
			{
				spr\u1B70 spr_u1B;
				A_3.ᜄ().\u1715().ᜁ(spr_u1B);
				goto IL_0077;
			}
			case 3:
			{
				spr\u1B70 spr_u1B;
				if (spr_u1B != null)
				{
					num = 2;
					continue;
				}
				return;
			}
			}
			if (spr\u1D33.ᜀ(A_0, A_3))
			{
				spr\u1B70 spr_u1B = spr\u1D33.ᜁ(A_0, A_1, A_2, A_3);
				num = 3;
				continue;
			}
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
				num = 0;
				continue;
			}
			IL_0077:
			num = 1;
		}
	}

	// Token: 0x060030C9 RID: 12489 RVA: 0x00284F20 File Offset: 0x00283F20
	internal static spr\u1B70 ᜁ(PointF A_0, spr\u1DEF A_1, int A_2, sprᝨ A_3)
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
		return spr\u1D33.ᜀ(A_0, A_1, A_2, A_3, false);
	}

	// Token: 0x060030CA RID: 12490 RVA: 0x00284F68 File Offset: 0x00283F68
	internal static spr\u1B70 ᜀ(PointF A_0, spr\u1DEF A_1, int A_2, sprᝨ A_3)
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
		return spr\u1D33.ᜀ(A_0, A_1, A_2, A_3, true);
	}

	// Token: 0x060030CB RID: 12491 RVA: 0x00284FB0 File Offset: 0x00283FB0
	private static spr\u1B70 ᜀ(PointF A_0, spr\u1DEF A_1, int A_2, sprᝨ A_3, bool A_4)
	{
		switch (0)
		{
		default:
		{
			int num = 18;
			spr\u1B70 spr_u1B;
			for (;;)
			{
				MarkerStyle markerStyle;
				sprᤕ sprᤕ;
				MarkerStyle markerStyle3;
				switch (num)
				{
				case 0:
					goto IL_01FA;
				case 1:
					if (markerStyle != MarkerStyle.Plus)
					{
						num = 13;
						continue;
					}
					return spr_u1B;
				case 2:
					goto IL_01FA;
				case 3:
					goto IL_01FA;
				case 4:
					goto IL_01FA;
				case 5:
					if (markerStyle != MarkerStyle.X)
					{
						num = 21;
						continue;
					}
					return spr_u1B;
				case 6:
				{
					MarkerStyle markerStyle2;
					switch (markerStyle2)
					{
					case MarkerStyle.Circle:
					{
						RectangleF rectangleF;
						spr\u1D33.ᜃ(rectangleF, spr_u1B);
						num = 7;
						continue;
					}
					case MarkerStyle.Dash:
					{
						RectangleF rectangleF;
						spr\u1D33.ᜀ(rectangleF, spr_u1B);
						num = 9;
						continue;
					}
					case MarkerStyle.Diamond:
					{
						RectangleF rectangleF;
						spr\u1D33.ᜈ(rectangleF, spr_u1B);
						num = 2;
						continue;
					}
					case MarkerStyle.Dot:
					{
						RectangleF rectangleF;
						spr\u1D33.ᜁ(rectangleF, spr_u1B);
						num = 3;
						continue;
					}
					case MarkerStyle.None:
						goto IL_01FA;
					case MarkerStyle.Picture:
					case MarkerStyle.Square:
					{
						RectangleF rectangleF;
						spr\u1D33.ᜇ(rectangleF, spr_u1B);
						num = 4;
						continue;
					}
					case MarkerStyle.Plus:
					{
						RectangleF rectangleF;
						spr\u1D33.ᜂ(rectangleF, spr_u1B);
						num = 0;
						continue;
					}
					case MarkerStyle.Star:
					{
						RectangleF rectangleF;
						spr\u1D33.ᜄ(rectangleF, spr_u1B);
						num = 14;
						continue;
					}
					case MarkerStyle.Triangle:
					{
						RectangleF rectangleF;
						spr\u1D33.ᜆ(rectangleF, spr_u1B);
						num = 19;
						continue;
					}
					case MarkerStyle.X:
					{
						RectangleF rectangleF;
						spr\u1D33.ᜅ(rectangleF, spr_u1B);
						num = 17;
						continue;
					}
					default:
						num = 11;
						continue;
					}
					break;
				}
				case 7:
					goto IL_01FA;
				case 8:
					goto IL_02B4;
				case 9:
					goto IL_01FA;
				case 10:
					if (markerStyle != MarkerStyle.Star)
					{
						num = 12;
						continue;
					}
					return spr_u1B;
				case 11:
					num = 20;
					continue;
				case 12:
					spr_u1B.ᜀ(sprᤕ);
					num = 23;
					continue;
				case 13:
					goto IL_017E;
				case 14:
					goto IL_01FA;
				case 15:
				{
					if (markerStyle == MarkerStyle.None)
					{
						num = 8;
						continue;
					}
					RectangleF rectangleF = spr\u1D33.ᜀ(A_0, A_1, A_4);
					spr_u1B = new spr\u1B70();
					MarkerStyle markerStyle2 = markerStyle;
					num = 6;
					continue;
				}
				case 16:
					markerStyle3 = A_1.ᜀ();
					goto IL_0297;
				case 17:
					goto IL_01FA;
				case 19:
					goto IL_01FA;
				case 20:
					goto IL_01FA;
				case 21:
					num = 10;
					continue;
				case 22:
					num = 16;
					continue;
				case 23:
					goto IL_028A;
				case 24:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_017E;
					default:
						if (false)
						{
						}
						markerStyle3 = A_3.ᜃ().ᜏ().ᜂ(A_2);
						goto IL_0297;
					}
					break;
				}
				if (A_1.ᜀ() != MarkerStyle.Default)
				{
					num = 22;
					continue;
				}
				num = 24;
				continue;
				IL_017E:
				num = 5;
				continue;
				IL_01FA:
				sprᤕ = spr\u1806.ᜀ(A_1.ᜁ(), A_3.ᜃ().ᜏ(), A_2, spr_u1B);
				spr\u23F1 spr_u23F = spr\u1806.ᜀ(A_1.ᜁ(), A_3.ᜃ().ᜏ(), A_2);
				spr_u1B.ᜀ(spr_u23F);
				num = 1;
				continue;
				IL_0297:
				markerStyle = markerStyle3;
				num = 15;
			}
			IL_028A:
			if (true)
			{
			}
			return spr_u1B;
			IL_02B4:
			return null;
		}
		}
	}

	// Token: 0x060030CC RID: 12492 RVA: 0x002852DC File Offset: 0x002842DC
	private static RectangleF ᜀ(PointF A_0, spr\u1DEF A_1, bool A_2)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_006E;
			case 1:
				num = 0;
				continue;
			case 2:
				goto IL_0063;
			}
			if (!A_2)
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
					break;
				}
			}
			else
			{
				if (true)
				{
				}
				num = 2;
			}
		}
		IL_0063:
		double num2 = (double)7;
		goto IL_0076;
		IL_006E:
		num2 = (double)A_1.ᜂ();
		IL_0076:
		float num3 = (float)spr\u1AD4.ᜈ(num2);
		RectangleF rectangleF = new RectangleF(A_0.X - num3 / 2f, A_0.Y - num3 / 2f, num3, num3);
		return rectangleF;
	}

	// Token: 0x060030CD RID: 12493 RVA: 0x00285390 File Offset: 0x00284390
	private static void ᜈ(RectangleF A_0, spr\u1B70 A_1)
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
		spr\u1926 spr_u = spr\u1926.ᜀ(new PointF[]
		{
			new PointF(A_0.X + A_0.Width / 2f, A_0.Y),
			new PointF(A_0.X + A_0.Width, A_0.Y + A_0.Height / 2f),
			new PointF(A_0.X + A_0.Width / 2f, A_0.Y + A_0.Height),
			new PointF(A_0.X, A_0.Y + A_0.Height / 2f)
		}, true);
		A_1.ᜁ(spr_u);
	}

	// Token: 0x060030CE RID: 12494 RVA: 0x002854A8 File Offset: 0x002844A8
	private static void ᜇ(RectangleF A_0, spr\u1B70 A_1)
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
		spr\u1926 spr_u = spr\u1926.ᜀ(A_0);
		A_1.ᜁ(spr_u);
	}

	// Token: 0x060030CF RID: 12495 RVA: 0x002854F4 File Offset: 0x002844F4
	private static void ᜆ(RectangleF A_0, spr\u1B70 A_1)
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
		spr\u1926 spr_u = spr\u1926.ᜀ(new PointF[]
		{
			new PointF(A_0.X + A_0.Width / 2f, A_0.Y),
			new PointF(A_0.X + A_0.Width, A_0.Y + A_0.Height),
			new PointF(A_0.X, A_0.Y + A_0.Height)
		}, true);
		A_1.ᜁ(spr_u);
	}

	// Token: 0x060030D0 RID: 12496 RVA: 0x002855CC File Offset: 0x002845CC
	private static void ᜅ(RectangleF A_0, spr\u1B70 A_1)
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
		PointF pointF = new PointF(A_0.X, A_0.Y);
		PointF pointF2 = new PointF(A_0.X + A_0.Width, A_0.Y + A_0.Height);
		PointF pointF3 = new PointF(A_0.X, A_0.Y + A_0.Height);
		PointF pointF4 = new PointF(A_0.X + A_0.Width, A_0.Y);
		A_1.ᜁ(spr\u1926.ᜀ(pointF, pointF2));
		A_1.ᜁ(spr\u1926.ᜀ(pointF3, pointF4));
	}

	// Token: 0x060030D1 RID: 12497 RVA: 0x00285698 File Offset: 0x00284698
	private static void ᜄ(RectangleF A_0, spr\u1B70 A_1)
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
		spr\u1D33.ᜅ(A_0, A_1);
		PointF pointF = new PointF(A_0.X + A_0.Width / 2f, A_0.Y);
		PointF pointF2 = new PointF(A_0.X + A_0.Width / 2f, A_0.Y + A_0.Height);
		A_1.ᜁ(spr\u1926.ᜀ(pointF, pointF2));
	}

	// Token: 0x060030D2 RID: 12498 RVA: 0x00285738 File Offset: 0x00284738
	private static void ᜃ(RectangleF A_0, spr\u1B70 A_1)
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
		spr\u1926 spr_u = new spr\u1926();
		spr_u.ᜀ(new spr\u220E(A_0));
		A_1.ᜁ(spr_u);
	}

	// Token: 0x060030D3 RID: 12499 RVA: 0x00285790 File Offset: 0x00284790
	private static void ᜂ(RectangleF A_0, spr\u1B70 A_1)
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
		PointF pointF = new PointF(A_0.X + A_0.Width / 2f, A_0.Y);
		PointF pointF2 = new PointF(A_0.X + A_0.Width / 2f, A_0.Y + A_0.Height);
		PointF pointF3 = new PointF(A_0.X, A_0.Y + A_0.Height / 2f);
		PointF pointF4 = new PointF(A_0.X + A_0.Width, A_0.Y + A_0.Height / 2f);
		A_1.ᜁ(spr\u1926.ᜀ(pointF, pointF2));
		A_1.ᜁ(spr\u1926.ᜀ(pointF3, pointF4));
	}

	// Token: 0x060030D4 RID: 12500 RVA: 0x00285884 File Offset: 0x00284884
	private static void ᜁ(RectangleF A_0, spr\u1B70 A_1)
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
		PointF pointF = new PointF(A_0.X + A_0.Width / 2f, A_0.Y + A_0.Height / 2f);
		float num = A_0.Width / 4f;
		float num2 = A_0.Height / 4f;
		RectangleF rectangleF = new RectangleF(pointF.X - num / 2f, pointF.Y - num2 / 2f, num, num2);
		spr\u1D33.ᜇ(rectangleF, A_1);
	}

	// Token: 0x060030D5 RID: 12501 RVA: 0x0028593C File Offset: 0x0028493C
	private static void ᜀ(RectangleF A_0, spr\u1B70 A_1)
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
		PointF pointF = new PointF(A_0.X + A_0.Width / 2f, A_0.Y + A_0.Height / 2f);
		float width = A_0.Width;
		float num = A_0.Height / 4f;
		RectangleF rectangleF = new RectangleF(pointF.X - width / 2f, pointF.Y - num / 2f, width, num);
		spr\u1D33.ᜇ(rectangleF, A_1);
	}

	// Token: 0x060030D6 RID: 12502 RVA: 0x002859EC File Offset: 0x002849EC
	private static bool ᜀ(PointF A_0, sprᝨ A_1)
	{
		RectangleF rectangleF;
		for (;;)
		{
			spr\u197E spr_u197E = new spr\u197E();
			rectangleF = spr_u197E.ᜀ(A_1.ᜄ().ᜃ());
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_0.X <= rectangleF.Right)
					{
						num = 6;
						continue;
					}
					return false;
				case 1:
					if (!rectangleF.IsEmpty)
					{
						num = 7;
						continue;
					}
					return true;
				case 2:
					goto IL_0080;
				case 3:
					num = 0;
					continue;
				case 4:
					if (A_0.Y >= rectangleF.Y)
					{
						num = 2;
						continue;
					}
					return false;
				case 5:
					if (A_0.X >= rectangleF.X)
					{
						num = 3;
						continue;
					}
					return false;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005C;
					}
					if (false)
					{
					}
					num = 4;
					continue;
				case 7:
					goto IL_005C;
				}
				break;
				IL_005C:
				num = 5;
			}
		}
		return false;
		IL_0080:
		if (true)
		{
		}
		return A_0.Y <= rectangleF.Bottom;
	}
}
