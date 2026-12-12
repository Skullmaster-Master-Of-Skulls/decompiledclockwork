using System;
using System.Collections;
using System.Drawing;

// Token: 0x02000617 RID: 1559
internal class sprὍ
{
	// Token: 0x06002C9B RID: 11419 RVA: 0x00225B78 File Offset: 0x00224B78
	public static PointF ᜁ(RectangleF A_0)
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
		return new PointF(A_0.X + A_0.Width / 2f, A_0.Y + A_0.Height / 2f);
	}

	// Token: 0x06002C9C RID: 11420 RVA: 0x00225BE4 File Offset: 0x00224BE4
	public static PointF[] ᜀ(RectangleF A_0)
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
		return new PointF[]
		{
			new PointF(A_0.Left, A_0.Top),
			new PointF(A_0.Right, A_0.Top),
			new PointF(A_0.Right, A_0.Bottom),
			new PointF(A_0.Left, A_0.Bottom)
		};
	}

	// Token: 0x06002C9D RID: 11421 RVA: 0x00225CA4 File Offset: 0x00224CA4
	public static RectangleF ᜁ(RectangleF A_0, float A_1)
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
		return sprὍ.ᜁ(sprὍ.ᜀ(A_0, A_1));
	}

	// Token: 0x06002C9E RID: 11422 RVA: 0x00225CEC File Offset: 0x00224CEC
	public static RectangleF ᜁ(PointF[] A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 11;
			float num2;
			float num3;
			float num5;
			float num6;
			for (;;)
			{
				PointF pointF;
				int num4;
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0170;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						num2 = pointF.Y;
						num = 3;
						continue;
					}
					break;
				case 1:
					if (pointF.X < num3)
					{
						num = 8;
						continue;
					}
					goto IL_01C4;
				case 2:
					goto IL_0232;
				case 3:
					goto IL_00F0;
				case 4:
					goto IL_01C4;
				case 5:
					if (pointF.Y > num2)
					{
						num = 0;
						continue;
					}
					num = 14;
					continue;
				case 6:
					goto IL_012A;
				case 7:
					if (num4 >= A_0.Length)
					{
						num = 17;
						continue;
					}
					pointF = A_0[num4];
					num = 19;
					continue;
				case 8:
					goto IL_0170;
				case 9:
					goto IL_01C4;
				case 10:
					num = 13;
					continue;
				case 12:
					num5 = pointF.Y;
					num = 18;
					continue;
				case 13:
					if (A_0.Length == 0)
					{
						num = 2;
						continue;
					}
					num6 = A_0[0].X;
					num3 = num6;
					num2 = A_0[0].Y;
					num5 = num2;
					num4 = 0;
					num = 6;
					continue;
				case 14:
					if (pointF.Y < num5)
					{
						num = 12;
						continue;
					}
					goto IL_00F0;
				case 15:
					goto IL_012A;
				case 16:
					num6 = pointF.X;
					num = 9;
					continue;
				case 17:
					goto IL_0149;
				case 18:
					goto IL_00F0;
				case 19:
					if (pointF.X > num6)
					{
						num = 16;
						continue;
					}
					num = 1;
					continue;
				}
				if (A_0 != null)
				{
					num = 10;
					continue;
				}
				break;
				IL_00F0:
				num4++;
				num = 15;
				continue;
				IL_012A:
				num = 7;
				continue;
				IL_0170:
				num3 = pointF.X;
				num = 4;
				continue;
				IL_01C4:
				num = 5;
			}
			IL_0104:
			return RectangleF.Empty;
			IL_0149:
			return new RectangleF(num3, num5, num6 - num3, num2 - num5);
			IL_0232:
			goto IL_0104;
		}
		}
	}

	// Token: 0x06002C9F RID: 11423 RVA: 0x00225F58 File Offset: 0x00224F58
	public static PointF[] ᜀ(RectangleF A_0, float A_1)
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
		spr\u25FD spr_u25FD = new spr\u25FD();
		spr_u25FD.ᜀ(A_1, sprὍ.ᜁ(A_0));
		PointF[] array = sprὍ.ᜀ(A_0);
		spr_u25FD.ᜀ(array);
		return array;
	}

	// Token: 0x06002CA0 RID: 11424 RVA: 0x00225FB8 File Offset: 0x00224FB8
	public static PointF ᜁ(PointF A_0, PointF A_1, float A_2)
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
		spr\u25FD spr_u25FD = new spr\u25FD();
		spr_u25FD.ᜀ(A_2, A_1);
		return spr_u25FD.ᜀ(A_0);
	}

	// Token: 0x06002CA1 RID: 11425 RVA: 0x00226008 File Offset: 0x00225008
	public static RectangleF ᜀ(RectangleF A_0, RectangleF A_1)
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
		PointF[] array = sprὍ.ᜀ(A_0);
		PointF[] array2 = sprὍ.ᜀ(A_1);
		return sprὍ.ᜁ(new PointF[]
		{
			array[0],
			array[1],
			array[2],
			array[3],
			array2[0],
			array2[1],
			array2[2],
			array2[3]
		});
	}

	// Token: 0x06002CA2 RID: 11426 RVA: 0x00226120 File Offset: 0x00225120
	public static PointF ᜀ(float A_0, float A_1, RectangleF A_2)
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
		return new PointF(A_0 * A_2.Width + A_2.X, A_1 * A_2.Height + A_2.Y);
	}

	// Token: 0x06002CA3 RID: 11427 RVA: 0x00226184 File Offset: 0x00225184
	public static bool ᜀ(PointF[] A_0)
	{
		float num;
		for (;;)
		{
			num = 0f;
			int num2 = 2;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					goto IL_0114;
				case 1:
					goto IL_00A6;
				case 2:
					if (A_0.Length == 2)
					{
						num2 = 9;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A6;
					default:
						if (false)
						{
						}
						num3 = 0;
						num2 = 8;
						continue;
					}
					break;
				case 3:
					goto IL_0133;
				case 4:
					goto IL_0158;
				case 5:
					if (num3 == A_0.Length - 1)
					{
						num2 = 1;
						continue;
					}
					if (true)
					{
					}
					num += A_0[num3].X * A_0[num3 + 1].Y - A_0[num3 + 1].X * A_0[num3].Y;
					num2 = 4;
					continue;
				case 6:
					if (num3 >= A_0.Length)
					{
						num2 = 3;
						continue;
					}
					num2 = 5;
					continue;
				case 7:
					goto IL_0158;
				case 8:
					goto IL_0114;
				case 9:
					goto IL_004F;
				}
				break;
				IL_00A6:
				num += A_0[num3].X * A_0[0].Y - A_0[0].X * A_0[num3].Y;
				num2 = 7;
				continue;
				IL_0114:
				num2 = 6;
				continue;
				IL_0158:
				num3++;
				num2 = 0;
			}
		}
		IL_004F:
		float num4 = A_0[1].X - A_0[0].X;
		return num4 < 0f;
		IL_0133:
		return num < 0f;
	}

	// Token: 0x06002CA4 RID: 11428 RVA: 0x00226334 File Offset: 0x00225334
	public static bool ᜀ(ArrayList A_0)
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
		return sprὍ.ᜀ((PointF[])A_0.ToArray(typeof(PointF)));
	}

	// Token: 0x06002CA5 RID: 11429 RVA: 0x0022638C File Offset: 0x0022538C
	public static float ᜁ(PointF A_0, PointF A_1)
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
		return (float)Math.Sqrt((double)(sprὍ.ᜀ(A_0.X - A_1.X) + sprὍ.ᜀ(A_0.Y - A_1.Y)));
	}

	// Token: 0x06002CA6 RID: 11430 RVA: 0x002263F8 File Offset: 0x002253F8
	public static bool ᜀ(PointF A_0, PointF A_1, float A_2)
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
		return sprὍ.ᜁ(A_0, A_1) < A_2;
	}

	// Token: 0x06002CA7 RID: 11431 RVA: 0x00226440 File Offset: 0x00225440
	public static bool ᜀ(PointF A_0, PointF A_1)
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
		return sprὍ.ᜁ(A_0, A_1) < 0.001f;
	}

	// Token: 0x06002CA8 RID: 11432 RVA: 0x0022648C File Offset: 0x0022548C
	public static bool ᜀ(float A_0, float A_1)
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
		return Math.Abs(A_1 - A_0) < 0.001f;
	}

	// Token: 0x06002CA9 RID: 11433 RVA: 0x002264D8 File Offset: 0x002254D8
	public static float ᜀ(float A_0)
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
		return A_0 * A_0;
	}

	// Token: 0x06002CAA RID: 11434 RVA: 0x00226518 File Offset: 0x00225518
	public static float ᜀ(spr\u187D[] A_0)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0079:
			num = 2;
			break;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			goto IL_003C;
		}
		int num2;
		float num3;
		for (;;)
		{
			IL_0026:
			switch (num)
			{
			case 0:
				goto IL_004E;
			case 1:
				if (num2 >= A_0.Length)
				{
					num = 3;
					continue;
				}
				goto IL_0066;
			case 2:
				goto IL_004E;
			case 3:
				return num3;
			}
			goto IL_003C;
			IL_004E:
			num = 1;
		}
		return num3;
		IL_0066:
		num3 += A_0[num2].ᜃ();
		num2++;
		goto IL_0079;
		IL_003C:
		num3 = 0f;
		num2 = 0;
		num = 0;
		goto IL_0026;
	}

	// Token: 0x0400233E RID: 9022
	public const float ᜀ = 0.001f;
}
