using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.Actions;

// Token: 0x020003F4 RID: 1012
internal class sprᯒ
{
	// Token: 0x0600199C RID: 6556 RVA: 0x00149C9C File Offset: 0x00148C9C
	internal static float ᜁ(float A_0, float A_1)
	{
		while (A_0 <= A_1)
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
				return A_0;
			}
		}
		return A_1;
	}

	// Token: 0x0600199D RID: 6557 RVA: 0x00149CE0 File Offset: 0x00148CE0
	internal static float ᜀ(float A_0, float A_1)
	{
		while (A_0 >= A_1)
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
				return A_0;
			}
		}
		return A_1;
	}

	// Token: 0x0600199E RID: 6558 RVA: 0x00149D24 File Offset: 0x00148D24
	internal static PointF ᜀ(RectangleF A_0)
	{
		int num = 16;
		while (!A_0.IsEmpty)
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
				return new PointF(A_0.Location.X + A_0.Width / 2f, A_0.Location.Y + A_0.Height / 2f);
			}
		}
		throw new ArgumentNullException(PdfNamedAction.b("꺍햏ﾑ\ue493\ue295\ue197몙\uee9bﮝ쎟횡얣좥쾧용즫肭", num));
	}

	// Token: 0x0600199F RID: 6559 RVA: 0x00149DC8 File Offset: 0x00148DC8
	internal static int[] ᜀ(float[] A_0)
	{
		int[] array;
		for (;;)
		{
			array = new int[A_0.Length];
			int num = 0;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_005F;
			default:
			{
				if (false)
				{
				}
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0049;
					case 1:
						goto IL_005F;
					case 2:
						goto IL_0049;
					case 3:
						if (num >= A_0.Length)
						{
							num2 = 1;
							continue;
						}
						array[num] = num;
						num++;
						if (true)
						{
						}
						num2 = 2;
						continue;
					}
					break;
					IL_0049:
					num2 = 3;
				}
				break;
			}
			}
		}
		IL_005F:
		Array.Sort<float, int>(A_0, array, 0, A_0.Length);
		return array;
	}

	// Token: 0x060019A0 RID: 6560 RVA: 0x00149E6C File Offset: 0x00148E6C
	internal static byte ᜁ(int A_0)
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
		return (byte)((A_0 & 65280) >> 8);
	}

	// Token: 0x060019A1 RID: 6561 RVA: 0x00149EB4 File Offset: 0x00148EB4
	internal static byte ᜀ(int A_0)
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
		return (byte)(A_0 & 255);
	}

	// Token: 0x060019A2 RID: 6562 RVA: 0x00149EF8 File Offset: 0x00148EF8
	internal static void ᜀ(ref float A_0, ref float A_1)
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
		float num = A_0;
		A_0 = A_1;
		A_1 = num;
	}

	// Token: 0x060019A3 RID: 6563 RVA: 0x00149F40 File Offset: 0x00148F40
	internal static void ᜀ(Graphics A_0, Pen A_1, RectangleF A_2)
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
		A_0.DrawRectangle(A_1, A_2.X, A_2.Y, A_2.Width, A_2.Height);
	}

	// Token: 0x060019A4 RID: 6564 RVA: 0x00149FA0 File Offset: 0x00148FA0
	internal static bool ᜀ(Color A_0, Color A_1)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_00B1;
			case 2:
				if (Math.Abs((int)(A_0.G - A_1.G)) < 1)
				{
					goto IL_00A6;
				}
				return false;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A6;
				default:
					if (false)
					{
					}
					num = 2;
					continue;
				}
				break;
			}
			if (true)
			{
			}
			if (Math.Abs((int)(A_0.R - A_1.R)) < 1)
			{
				num = 3;
				continue;
			}
			return false;
			IL_00A6:
			num = 1;
		}
		IL_00B1:
		return Math.Abs((int)(A_0.B - A_1.B)) < 1;
	}

	// Token: 0x060019A5 RID: 6565 RVA: 0x0014A064 File Offset: 0x00149064
	internal static IComparer ᜀ()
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
		return new sprᯒ.ᜀ();
	}

	// Token: 0x060019A6 RID: 6566 RVA: 0x0014A0A4 File Offset: 0x001490A4
	internal static void ᜀ(bool[] A_0, bool A_1)
	{
		for (;;)
		{
			int num = 0;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			default:
			{
				if (false)
				{
				}
				int num2 = 2;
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
						if (num >= A_0.Length)
						{
							num2 = 0;
							continue;
						}
						A_0[num] = A_1;
						num++;
						num2 = 3;
						continue;
					case 2:
						goto IL_0048;
					case 3:
						goto IL_0048;
					}
					break;
					IL_0048:
					num2 = 1;
				}
				break;
			}
			}
		}
	}

	// Token: 0x04001888 RID: 6280
	private const int ᜀ = 1;

	// Token: 0x020003F5 RID: 1013
	private class ᜀ : IComparer
	{
		// Token: 0x060019A8 RID: 6568 RVA: 0x0014A144 File Offset: 0x00149144
		public int ᜀ(object A_0, object A_1)
		{
			int num4;
			for (;;)
			{
				IL_0040:
				int num = (int)A_0;
				int num2 = (int)A_1;
				if (true)
				{
				}
				int num3 = 5;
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
							return num4;
						case 1:
							if (num < num2)
							{
								num3 = 4;
								continue;
							}
							num4 = 0;
							num3 = 6;
							continue;
						case 2:
							return num4;
						case 3:
							num4 = -1;
							num3 = 0;
							continue;
						case 4:
							num4 = 1;
							num3 = 2;
							continue;
						case 5:
							if (num > num2)
							{
								goto IL_006C;
							}
							num3 = 1;
							continue;
						case 6:
							return num4;
						}
						goto IL_0040;
					}
					IL_006C:
					num3 = 3;
				}
			}
			return num4;
		}
	}
}
