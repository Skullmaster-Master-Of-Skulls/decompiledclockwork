using System;
using System.Drawing;
using Spire.Pdf.General.Paper.Drawing.Rendering.Ps;

// Token: 0x020006F5 RID: 1781
internal class spr\u1D48
{
	// Token: 0x06003459 RID: 13401 RVA: 0x002AE9DC File Offset: 0x002AD9DC
	public spr\u220E ᜀ(RectangleF A_0, PointF A_1, PointF A_2)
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
		return this.ᜀ(A_0, A_1, A_2, PsArcRotationDirection.Shortest);
	}

	// Token: 0x0600345A RID: 13402 RVA: 0x002AEA24 File Offset: 0x002ADA24
	public spr\u220E ᜀ(RectangleF A_0, PointF A_1, PointF A_2, PsArcRotationDirection A_3)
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
		SizeF sizeF = new SizeF(A_0.Width / 2f, A_0.Height / 2f);
		PointF pointF = new PointF(A_0.X + sizeF.Width, A_0.Y + sizeF.Height);
		double num = Math.Atan2((double)(A_1.Y - pointF.Y), (double)(A_1.X - pointF.X));
		double num2 = Math.Atan2((double)(A_2.Y - pointF.Y), (double)(A_2.X - pointF.X));
		double num3 = this.ᜁ(num, num2, A_3);
		num = spr\u2109.ᜃ(num);
		return new spr\u220E(A_0, num, num3);
	}

	// Token: 0x0600345B RID: 13403 RVA: 0x002AEB10 File Offset: 0x002ADB10
	private double ᜁ(double A_0, double A_1, PsArcRotationDirection A_2)
	{
		double num;
		for (;;)
		{
			num = this.ᜀ(A_0, A_1, A_2);
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0087:
				if (A_2 != PsArcRotationDirection.Shortest)
				{
					goto IL_00AA;
				}
				if (true)
				{
				}
				num2 = 0;
				break;
			default:
				if (false)
				{
				}
				num2 = 4;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = this.ᜀ(num);
					num2 = 3;
					continue;
				case 1:
					goto IL_0087;
				case 2:
					goto IL_005E;
				case 3:
					goto IL_0070;
				case 4:
					if (num == 0.0)
					{
						num2 = 2;
						continue;
					}
					num2 = 1;
					continue;
				}
				break;
			}
		}
		IL_005E:
		return 360.0;
		IL_0070:
		IL_00AA:
		return spr\u2109.ᜃ(num);
	}

	// Token: 0x0600345C RID: 13404 RVA: 0x002AEBD0 File Offset: 0x002ADBD0
	private double ᜀ(double A_0)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (A_0 < -3.141592653589793)
					{
						num = 4;
						continue;
					}
					return A_0;
				}
				break;
			case 2:
				return A_0;
			case 3:
				if (true)
				{
				}
				A_0 -= 6.283185307179586;
				num = 5;
				continue;
			case 4:
				A_0 += 6.283185307179586;
				num = 2;
				continue;
			case 5:
				return A_0;
			}
			if (A_0 > 3.141592653589793)
			{
				num = 3;
			}
			else
			{
				num = 0;
			}
		}
		return A_0;
	}

	// Token: 0x0600345D RID: 13405 RVA: 0x002AEC9C File Offset: 0x002ADC9C
	private double ᜀ(double A_0, double A_1, PsArcRotationDirection A_2)
	{
		for (;;)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch (A_2)
					{
					case PsArcRotationDirection.Clockwise:
						num = 7;
						continue;
					case PsArcRotationDirection.Counterclockwise:
						num = 6;
						continue;
					default:
						num = 3;
						continue;
					}
					break;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						A_0 += 6.283185307179586;
						num = 5;
						continue;
					}
					break;
				case 2:
					goto IL_0089;
				case 3:
					num = 4;
					continue;
				case 4:
					goto IL_0096;
				case 5:
					goto IL_00D4;
				case 6:
					if (A_1 > A_0)
					{
						num = 1;
						continue;
					}
					goto IL_00F5;
				case 7:
					if (A_1 < A_0)
					{
						num = 8;
						continue;
					}
					goto IL_00F5;
				case 8:
					A_1 += 6.283185307179586;
					num = 2;
					continue;
				}
				break;
			}
		}
		IL_0089:
		IL_0096:
		IL_00D4:
		IL_00F5:
		return A_1 - A_0;
	}
}
