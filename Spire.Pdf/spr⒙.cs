using System;
using System.Drawing;
using Spire.Pdf.Actions;

// Token: 0x02000B13 RID: 2835
internal class spr\u2499
{
	// Token: 0x060058AD RID: 22701 RVA: 0x00475CA0 File Offset: 0x00474CA0
	internal static bool ᜀ(float A_0, float A_1)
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
		return spr\u2499.ᜀ(A_0, A_1, 0.02500000037252903);
	}

	// Token: 0x060058AE RID: 22702 RVA: 0x00475CEC File Offset: 0x00474CEC
	internal static bool ᜀ(float A_0, float A_1, double A_2)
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
		return (double)Math.Abs(A_0 - A_1) <= A_2;
	}

	// Token: 0x060058AF RID: 22703 RVA: 0x00475D38 File Offset: 0x00474D38
	internal static bool ᜀ(double A_0, double A_1, double A_2)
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
		return Math.Abs(A_0 - A_1) <= A_2;
	}

	// Token: 0x060058B0 RID: 22704 RVA: 0x00475D84 File Offset: 0x00474D84
	internal static double ᜁ(PointF A_0, PointF A_1)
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
		double num = 0.0;
		num += Math.Pow((double)(A_0.X - A_1.X), 2.0);
		num += Math.Pow((double)(A_0.Y - A_1.Y), 2.0);
		return Math.Sqrt(num);
	}

	// Token: 0x060058B1 RID: 22705 RVA: 0x00475E14 File Offset: 0x00474E14
	internal static double ᜀ(PointF A_0, PointF A_1)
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
		double num = (double)(A_1.X - A_0.X);
		double num2 = (double)(A_1.Y - A_0.Y);
		return Math.Atan2(num2, num);
	}

	// Token: 0x060058B2 RID: 22706 RVA: 0x00475E7C File Offset: 0x00474E7C
	internal static float ᜀ(RectangleF A_0)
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
		return A_0.Width * A_0.Height;
	}

	// Token: 0x060058B3 RID: 22707 RVA: 0x00475EC8 File Offset: 0x00474EC8
	internal static bool ᜀ(RectangleF A_0, RectangleF A_1, float A_2)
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
		return RectangleF.Intersect(A_0, A_1).Height > A_2 * 0.75f;
	}

	// Token: 0x060058B4 RID: 22708 RVA: 0x00475F1C File Offset: 0x00474F1C
	internal static double \u1714(sprἂ A_0, sprἂ A_1)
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
		double num = (double)Math.Min(Math.Abs(A_0.ᜆ().Left - A_1.ᜆ().Left), Math.Abs(A_0.ᜆ().Left - A_1.ᜆ().Right));
		num = Math.Min(num, (double)Math.Abs(A_0.ᜆ().Right - A_1.ᜆ().Left));
		num = Math.Min(num, (double)Math.Abs(A_0.ᜆ().Right - A_1.ᜆ().Right));
		return num / spr\u2499.ᜀ(A_0, A_1);
	}

	// Token: 0x060058B5 RID: 22709 RVA: 0x00476004 File Offset: 0x00475004
	internal static double \u1713(sprἂ A_0, sprἂ A_1)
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
		double num = (double)Math.Min(Math.Abs(A_0.ᜆ().Top - A_1.ᜆ().Top), Math.Abs(A_0.ᜆ().Top - A_1.ᜆ().Bottom));
		num = Math.Min(num, (double)Math.Abs(A_0.ᜆ().Bottom - A_1.ᜆ().Top));
		num = Math.Min(num, (double)Math.Abs(A_0.ᜆ().Bottom - A_1.ᜆ().Bottom));
		return num / spr\u2499.ᜀ(A_0, A_1);
	}

	// Token: 0x060058B6 RID: 22710 RVA: 0x004760EC File Offset: 0x004750EC
	internal static bool \u1712(sprἂ A_0, sprἂ A_1)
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
		return spr\u2499.ᜐ(A_0, A_1) == 1f;
	}

	// Token: 0x060058B7 RID: 22711 RVA: 0x00476138 File Offset: 0x00475138
	internal static float ᜑ(sprἂ A_0, sprἂ A_1)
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
		return spr\u2499.ᜇ(A_0.ᜆ(), A_1.ᜆ());
	}

	// Token: 0x060058B8 RID: 22712 RVA: 0x00476184 File Offset: 0x00475184
	internal static float ᜇ(RectangleF A_0, RectangleF A_1)
	{
		switch (0)
		{
		default:
		{
			float num;
			for (;;)
			{
				num = 0f;
				int num2 = 15;
				for (;;)
				{
					float num3;
					float num4;
					float num5;
					RectangleF rectangleF;
					RectangleF rectangleF2;
					switch (num2)
					{
					case 0:
						if (A_1.IsEmpty)
						{
							num2 = 6;
							continue;
						}
						num2 = 8;
						continue;
					case 1:
						goto IL_02A8;
					case 2:
						num3 = A_1.Height / A_0.Height;
						goto IL_0285;
					case 3:
						num2 = 0;
						continue;
					case 4:
						num2 = 2;
						continue;
					case 5:
						num4 = 1f;
						goto IL_015D;
					case 6:
						goto IL_024B;
					case 7:
						num4 = A_1.Height / A_0.Height;
						goto IL_015D;
					case 8:
						if (spr\u2499.ᜀ(A_0.Y, A_1.Y))
						{
							num2 = 21;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02CE;
						default:
							if (false)
							{
							}
							num2 = 20;
							continue;
						}
						break;
					case 9:
						if (num5 > rectangleF.Height)
						{
							num2 = 16;
							continue;
						}
						num = num5 / A_0.Height;
						num2 = 11;
						continue;
					case 10:
						goto IL_016A;
					case 11:
						goto IL_0212;
					case 12:
						return num;
					case 13:
						if (num5 > 0f)
						{
							goto IL_02CE;
						}
						return num;
					case 14:
						num2 = 5;
						continue;
					case 15:
						if (!A_0.IsEmpty)
						{
							num2 = 3;
							continue;
						}
						goto IL_0133;
					case 16:
						num2 = 23;
						continue;
					case 17:
						num3 = 1f;
						goto IL_0285;
					case 18:
						goto IL_02A8;
					case 19:
						num2 = 9;
						continue;
					case 20:
					{
						if (A_0.Y < A_1.Y)
						{
							num2 = 22;
							continue;
						}
						rectangleF2 = A_1;
						rectangleF = A_0;
						bool flag = false;
						num2 = 18;
						continue;
					}
					case 21:
						num2 = 24;
						continue;
					case 22:
					{
						rectangleF2 = A_0;
						rectangleF = A_1;
						bool flag = true;
						num2 = 1;
						continue;
					}
					case 23:
					{
						bool flag;
						if (!flag)
						{
							num2 = 14;
							continue;
						}
						num2 = 7;
						continue;
					}
					case 24:
						if (A_0.Height > A_1.Height)
						{
							num2 = 4;
							continue;
						}
						num2 = 17;
						continue;
					}
					break;
					IL_015D:
					num = num4;
					num2 = 10;
					continue;
					IL_0285:
					num = num3;
					num2 = 12;
					continue;
					IL_02A8:
					num5 = rectangleF2.Bottom - rectangleF.Top;
					num2 = 13;
					continue;
					IL_02CE:
					num2 = 19;
				}
			}
			IL_0133:
			if (true)
			{
			}
			return num;
			IL_016A:
			IL_0212:
			return num;
			IL_024B:
			goto IL_0133;
		}
		}
	}

	// Token: 0x060058B9 RID: 22713 RVA: 0x00476474 File Offset: 0x00475474
	internal static float ᜐ(sprἂ A_0, sprἂ A_1)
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
		return spr\u2499.ᜆ(A_0.ᜆ(), A_1.ᜆ());
	}

	// Token: 0x060058BA RID: 22714 RVA: 0x004764C0 File Offset: 0x004754C0
	internal static float ᜆ(RectangleF A_0, RectangleF A_1)
	{
		switch (0)
		{
		default:
		{
			float num;
			for (;;)
			{
				num = 0f;
				int num2 = 18;
				for (;;)
				{
					float num3;
					RectangleF rectangleF;
					float num4;
					float num5;
					RectangleF rectangleF2;
					switch (num2)
					{
					case 0:
						goto IL_02A2;
					case 1:
						if (num3 > 0f)
						{
							num2 = 20;
							continue;
						}
						return num;
					case 2:
						num2 = 14;
						continue;
					case 3:
						num2 = 6;
						continue;
					case 4:
					{
						bool flag;
						if (!flag)
						{
							num2 = 16;
							continue;
						}
						num2 = 8;
						continue;
					}
					case 5:
						if (num3 > rectangleF.Width)
						{
							num2 = 24;
							continue;
						}
						num = num3 / A_0.Width;
						num2 = 13;
						continue;
					case 6:
						if (A_0.Width > A_1.Width)
						{
							num2 = 2;
							continue;
						}
						num2 = 7;
						continue;
					case 7:
						num4 = 1f;
						goto IL_0263;
					case 8:
						if (true)
						{
						}
						num5 = A_1.Width / A_0.Width;
						goto IL_0164;
					case 9:
						goto IL_02A2;
					case 10:
						num5 = 1f;
						goto IL_0164;
					case 11:
					{
						if (A_0.X < A_1.X)
						{
							num2 = 12;
							continue;
						}
						rectangleF2 = A_1;
						rectangleF = A_0;
						bool flag = false;
						num2 = 9;
						continue;
					}
					case 12:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02D4;
						default:
						{
							if (false)
							{
							}
							rectangleF2 = A_0;
							rectangleF = A_1;
							bool flag = true;
							num2 = 0;
							continue;
						}
						}
						break;
					case 13:
						goto IL_01F0;
					case 14:
						num4 = A_1.Width / A_0.Width;
						goto IL_0263;
					case 15:
						num2 = 21;
						continue;
					case 16:
						num2 = 10;
						continue;
					case 17:
						goto IL_0171;
					case 18:
						if (!A_0.IsEmpty)
						{
							num2 = 15;
							continue;
						}
						return num;
					case 19:
						return num;
					case 20:
						goto IL_02D4;
					case 21:
						if (A_1.IsEmpty)
						{
							num2 = 22;
							continue;
						}
						num2 = 23;
						continue;
					case 22:
						goto IL_0229;
					case 23:
						if (spr\u2499.ᜀ(A_0.X, A_1.X))
						{
							num2 = 3;
							continue;
						}
						num2 = 11;
						continue;
					case 24:
						num2 = 4;
						continue;
					}
					break;
					IL_0164:
					num = num5;
					num2 = 17;
					continue;
					IL_0263:
					num = num4;
					num2 = 19;
					continue;
					IL_02A2:
					num3 = rectangleF2.Right - rectangleF.Left;
					num2 = 1;
					continue;
					IL_02D4:
					num2 = 5;
				}
			}
			return num;
			IL_0171:
			IL_01F0:
			return num;
			IL_0229:
			return num;
		}
		}
	}

	// Token: 0x060058BB RID: 22715 RVA: 0x004767A8 File Offset: 0x004757A8
	internal static bool ᜏ(sprἂ A_0, sprἂ A_1)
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
		float num = spr\u2499.ᜐ(A_0, A_1);
		float num2 = spr\u2499.ᜑ(A_0, A_1);
		return num * num2 >= 0.05f;
	}

	// Token: 0x060058BC RID: 22716 RVA: 0x00476800 File Offset: 0x00475800
	internal static bool ᜅ(RectangleF A_0, RectangleF A_1)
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
		float num = spr\u2499.ᜆ(A_0, A_1);
		float num2 = spr\u2499.ᜇ(A_0, A_1);
		return num * num2 >= 0.05f;
	}

	// Token: 0x060058BD RID: 22717 RVA: 0x00476858 File Offset: 0x00475858
	internal static bool ᜎ(sprἂ A_0, sprἂ A_1)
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
		float num = spr\u2499.ᜐ(A_1, A_0);
		return num > 0.95f;
	}

	// Token: 0x060058BE RID: 22718 RVA: 0x004768A4 File Offset: 0x004758A4
	internal static bool ᜄ(RectangleF A_0, RectangleF A_1)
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
		float num = spr\u2499.ᜆ(A_1, A_0);
		return num > 0.95f;
	}

	// Token: 0x060058BF RID: 22719 RVA: 0x004768F0 File Offset: 0x004758F0
	internal static bool ᜍ(sprἂ A_0, sprἂ A_1)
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
		float num = spr\u2499.ᜐ(A_1, A_0);
		return num > 0.75f;
	}

	// Token: 0x060058C0 RID: 22720 RVA: 0x0047693C File Offset: 0x0047593C
	internal static bool ᜃ(RectangleF A_0, RectangleF A_1)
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
		float num = spr\u2499.ᜆ(A_1, A_0);
		return num > 0.75f;
	}

	// Token: 0x060058C1 RID: 22721 RVA: 0x00476988 File Offset: 0x00475988
	internal static bool ᜌ(sprἂ A_0, sprἂ A_1)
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
		float num = spr\u2499.ᜑ(A_1, A_0);
		return num > 0.75f;
	}

	// Token: 0x060058C2 RID: 22722 RVA: 0x004769D4 File Offset: 0x004759D4
	internal static bool ᜂ(RectangleF A_0, RectangleF A_1)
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
		float num = spr\u2499.ᜇ(A_1, A_0);
		return num > 0.75f;
	}

	// Token: 0x060058C3 RID: 22723 RVA: 0x00476A20 File Offset: 0x00475A20
	internal static bool ᜋ(sprἂ A_0, sprἂ A_1)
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
		float num = spr\u2499.ᜐ(A_0, A_1);
		return num < 0.05f;
	}

	// Token: 0x060058C4 RID: 22724 RVA: 0x00476A6C File Offset: 0x00475A6C
	internal static bool ᜁ(RectangleF A_0, RectangleF A_1)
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
		float num = spr\u2499.ᜆ(A_0, A_1);
		return num < 0.05f;
	}

	// Token: 0x060058C5 RID: 22725 RVA: 0x00476AB8 File Offset: 0x00475AB8
	internal static bool ᜊ(sprἂ A_0, sprἂ A_1)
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
		float num = spr\u2499.ᜑ(A_0, A_1);
		return num < 0.05f;
	}

	// Token: 0x060058C6 RID: 22726 RVA: 0x00476B04 File Offset: 0x00475B04
	internal static bool ᜀ(RectangleF A_0, RectangleF A_1)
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
		float num = spr\u2499.ᜇ(A_0, A_1);
		return num < 0.05f;
	}

	// Token: 0x060058C7 RID: 22727 RVA: 0x00476B50 File Offset: 0x00475B50
	internal static bool ᜉ(sprἂ A_0, sprἂ A_1)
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
			if (spr\u2499.ᜌ(A_0, A_1))
			{
				return spr\u2499.ᜌ(A_1, A_0);
			}
			break;
		}
		return false;
	}

	// Token: 0x060058C8 RID: 22728 RVA: 0x00476BA0 File Offset: 0x00475BA0
	internal static bool ᜈ(sprἂ A_0, sprἂ A_1)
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
			if (spr\u2499.ᜎ(A_0, A_1))
			{
				if (true)
				{
				}
				return spr\u2499.ᜎ(A_1, A_0);
			}
			break;
		}
		return false;
	}

	// Token: 0x060058C9 RID: 22729 RVA: 0x00476BF0 File Offset: 0x00475BF0
	internal static bool ᜃ(sprἂ A_0)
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
		return A_0.ᜆ().Height > 2f * A_0.ᜍ();
	}

	// Token: 0x060058CA RID: 22730 RVA: 0x00476C48 File Offset: 0x00475C48
	internal static bool ᜂ(sprἂ A_0)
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
			if (A_0.ᜆ().Width <= 0f)
			{
				return false;
			}
			break;
		}
		return A_0.ᜆ().Height / A_0.ᜆ().Width > 1.05f;
	}

	// Token: 0x060058CB RID: 22731 RVA: 0x00476CC0 File Offset: 0x00475CC0
	internal static float ᜁ(sprἂ A_0)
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
			if (A_0.ᜍ() == 0f)
			{
				return 0f;
			}
			break;
		}
		return A_0.ᜆ().Height / A_0.ᜍ();
	}

	// Token: 0x060058CC RID: 22732 RVA: 0x00476D28 File Offset: 0x00475D28
	internal static bool ᜇ(sprἂ A_0, sprἂ A_1)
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
			if (spr\u2499.\u1713(A_0, A_1) > 0.30000001192092896)
			{
				if (true)
				{
				}
				return spr\u2499.ᜅ(A_0, A_1);
			}
			break;
		}
		return true;
	}

	// Token: 0x060058CD RID: 22733 RVA: 0x00476D80 File Offset: 0x00475D80
	internal static bool ᜆ(sprἂ A_0, sprἂ A_1)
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
		return spr\u2499.ᜐ(A_0, A_1) > 0f;
	}

	// Token: 0x060058CE RID: 22734 RVA: 0x00476DCC File Offset: 0x00475DCC
	internal static bool ᜅ(sprἂ A_0, sprἂ A_1)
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
		return spr\u2499.ᜑ(A_0, A_1) > 0f;
	}

	// Token: 0x060058CF RID: 22735 RVA: 0x00476E18 File Offset: 0x00475E18
	internal static bool ᜄ(sprἂ A_0, sprἂ A_1)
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
		return Math.Abs(A_0.ᜍ() - A_1.ᜍ()) < 1f;
	}

	// Token: 0x060058D0 RID: 22736 RVA: 0x00476E6C File Offset: 0x00475E6C
	internal static bool ᜃ(sprἂ A_0, sprἂ A_1)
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
			if (spr\u2499.ᜂ(A_0, A_1))
			{
				return spr\u2499.ᜁ(A_0, A_1);
			}
			break;
		}
		return false;
	}

	// Token: 0x060058D1 RID: 22737 RVA: 0x00476EBC File Offset: 0x00475EBC
	internal static bool ᜂ(sprἂ A_0, sprἂ A_1)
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
		return spr\u2499.ᜐ(A_0, A_1) > 0.75f;
	}

	// Token: 0x060058D2 RID: 22738 RVA: 0x00476F08 File Offset: 0x00475F08
	internal static bool ᜁ(sprἂ A_0, sprἂ A_1)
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
		return spr\u2499.ᜑ(A_0, A_1) > 0.75f;
	}

	// Token: 0x060058D3 RID: 22739 RVA: 0x00476F54 File Offset: 0x00475F54
	internal static bool ᜀ(sprἂ A_0)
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
		return A_0.ᜆ().Width / A_0.ᜆ().Height > 2f;
	}

	// Token: 0x060058D4 RID: 22740 RVA: 0x00476FB4 File Offset: 0x00475FB4
	internal static float ᜀ(sprᝊ A_0)
	{
		int num = 2;
		float num2;
		try
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			num2 = spr\u2499.ᜌ.ᜀ(PdfNamedAction.b("ꁿ", num), A_0).Width * 0.35f;
		}
		catch (Exception)
		{
			sprᝊ sprᝊ = spr\u1ABE.ᜁ().ᜀ(A_0.ᜀ(), A_0.ᜐ(), FontStyle.Regular);
			num2 = spr\u2499.ᜌ.ᜀ(PdfNamedAction.b("ꁿ", num), sprᝊ).Width * 0.35f;
		}
		if (true)
		{
		}
		return num2;
	}

	// Token: 0x060058D5 RID: 22741 RVA: 0x00477078 File Offset: 0x00476078
	private static double ᜀ(sprἂ A_0, sprἂ A_1)
	{
		int num = 7;
		double num4;
		double num5;
		for (;;)
		{
			double num2;
			double num3;
			switch (num)
			{
			case 0:
				num2 = (double)A_0.ᜍ();
				goto IL_00FA;
			case 1:
				num3 = (double)A_1.ᜍ();
				goto IL_00D2;
			case 2:
				if (num4 + num5 != 0.0)
				{
					num = 8;
					continue;
				}
				goto IL_0127;
			case 3:
				num2 = (double)1f;
				goto IL_00FA;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_008C;
				default:
					if (false)
					{
					}
					num3 = (double)1f;
					goto IL_00D2;
				}
				break;
			case 5:
				num = 0;
				continue;
			case 6:
				if (A_0.ᜍ() != 0f)
				{
					num = 9;
					continue;
				}
				num = 4;
				continue;
			case 8:
				goto IL_00F8;
			case 9:
				goto IL_008C;
			}
			if (true)
			{
			}
			if (A_0.ᜍ() != 0f)
			{
				num = 5;
				continue;
			}
			num = 3;
			continue;
			IL_008C:
			num = 1;
			continue;
			IL_00D2:
			num5 = num3;
			num = 2;
			continue;
			IL_00FA:
			num4 = num2;
			num = 6;
		}
		IL_00F8:
		return (num4 + num5) / 2.0;
		IL_0127:
		return 1.0;
	}

	// Token: 0x060058D7 RID: 22743 RVA: 0x004771CC File Offset: 0x004761CC
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u2499()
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
		spr\u2499.ᜌ = new sprᠽ();
	}

	// Token: 0x04003E7C RID: 15996
	internal const float ᜀ = 2f;

	// Token: 0x04003E7D RID: 15997
	internal const float ᜁ = 0.3f;

	// Token: 0x04003E7E RID: 15998
	internal const float ᜂ = 0.025f;

	// Token: 0x04003E7F RID: 15999
	internal const float ᜃ = 0.75f;

	// Token: 0x04003E80 RID: 16000
	internal const float ᜄ = 0.05f;

	// Token: 0x04003E81 RID: 16001
	internal const float ᜅ = 0.15f;

	// Token: 0x04003E82 RID: 16002
	internal const float ᜆ = 0.95f;

	// Token: 0x04003E83 RID: 16003
	internal const float ᜇ = 0.75f;

	// Token: 0x04003E84 RID: 16004
	internal const float ᜈ = 0.3f;

	// Token: 0x04003E85 RID: 16005
	internal const float ᜉ = 0.3f;

	// Token: 0x04003E86 RID: 16006
	internal const float ᜊ = 1.05f;

	// Token: 0x04003E87 RID: 16007
	internal const float ᜋ = 0.35f;

	// Token: 0x04003E88 RID: 16008
	private static readonly sprᠽ ᜌ;
}
