using System;
using System.Collections;
using System.Drawing;

// Token: 0x02000C67 RID: 3175
internal class spr\u2120
{
	// Token: 0x0600624D RID: 25165 RVA: 0x004E21FC File Offset: 0x004E11FC
	public RectangleF ᜀ(spr\u17F0 A_0)
	{
		if (A_0 == null)
		{
			for (;;)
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
					goto IL_0023;
				}
			}
			IL_0023:
			if (false)
			{
			}
			return RectangleF.Empty;
		}
		spr\u1A68 spr_u1A = A_0.ᜀ();
		return this.ᜂ(spr_u1A.ᜂ(), spr_u1A.ᜄ(), spr_u1A.ᜃ(), spr_u1A.ᜀ());
	}

	// Token: 0x0600624E RID: 25166 RVA: 0x004E226C File Offset: 0x004E126C
	public RectangleF ᜂ(PointF A_0, PointF A_1, PointF A_2, PointF A_3)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 4;
				continue;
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
					if (A_0 == A_2)
					{
						num = 0;
						continue;
					}
					goto IL_00B2;
				}
				break;
			case 2:
				if (true)
				{
				}
				num = 1;
				continue;
			case 4:
				if (A_0 == A_3)
				{
					num = 5;
					continue;
				}
				goto IL_00B2;
			case 5:
				goto IL_006C;
			}
			IL_0028:
			if (A_0 == A_1)
			{
				num = 2;
				continue;
			}
			goto IL_00B2;
			goto IL_0028;
		}
		IL_006C:
		return new RectangleF(A_0, SizeF.Empty);
		IL_00B2:
		this.ᜁ = 0;
		this.ᜁ(A_0, A_1, A_2, A_3);
		ArrayList arrayList = this.ᜀ(A_0, A_1, A_2, A_3);
		return this.ᜀ(arrayList);
	}

	// Token: 0x0600624F RID: 25167 RVA: 0x004E2350 File Offset: 0x004E1350
	private static double ᜀ(double A_0, double A_1, double A_2, double A_3, double A_4)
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
		return (A_3 - 3.0 * A_2 + 3.0 * A_1 - A_0) * Math.Pow(A_4, 3.0) + (3.0 * A_2 - 6.0 * A_1 + 3.0 * A_0) * Math.Pow(A_4, 2.0) + (3.0 * A_1 - 3.0 * A_0) * A_4 + A_0;
	}

	// Token: 0x06006250 RID: 25168 RVA: 0x004E240C File Offset: 0x004E140C
	private static double ᜀ(double A_0, double A_1, double A_2, double A_3)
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
		return 3.0 * A_3 - 9.0 * A_2 + 9.0 * A_1 - 3.0 * A_0;
	}

	// Token: 0x06006251 RID: 25169 RVA: 0x004E2478 File Offset: 0x004E1478
	private static double ᜂ(double A_0, double A_1, double A_2)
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
		return 6.0 * A_2 - 12.0 * A_1 + 6.0 * A_0;
	}

	// Token: 0x06006252 RID: 25170 RVA: 0x004E24D8 File Offset: 0x004E14D8
	private static double ᜀ(double A_0, double A_1)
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
		return 3.0 * A_1 - 3.0 * A_0;
	}

	// Token: 0x06006253 RID: 25171 RVA: 0x004E252C File Offset: 0x004E152C
	private static double ᜁ(double A_0, double A_1, double A_2)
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
		return Math.Pow(A_1, 2.0) - 4.0 * A_0 * A_2;
	}

	// Token: 0x06006254 RID: 25172 RVA: 0x004E2584 File Offset: 0x004E1584
	private static double ᜀ(double A_0, double A_1, double A_2, bool A_3)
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
		double num = spr\u2120.ᜁ(A_0, A_1, A_2);
		return (-A_1 + Math.Sqrt(num) * (A_3 ? 1.0 : (-1.0))) / (2.0 * A_0);
	}

	// Token: 0x06006255 RID: 25173 RVA: 0x004E25FC File Offset: 0x004E15FC
	private void ᜁ(PointF A_0, PointF A_1, PointF A_2, PointF A_3)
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
		double num = spr\u2120.ᜀ((double)A_0.X, (double)A_1.X, (double)A_2.X, (double)A_3.X);
		double num2 = spr\u2120.ᜂ((double)A_0.X, (double)A_1.X, (double)A_2.X);
		double num3 = spr\u2120.ᜀ((double)A_0.X, (double)A_1.X);
		double num4 = spr\u2120.ᜀ((double)A_0.Y, (double)A_1.Y, (double)A_2.Y, (double)A_3.Y);
		double num5 = spr\u2120.ᜂ((double)A_0.Y, (double)A_1.Y, (double)A_2.Y);
		double num6 = spr\u2120.ᜀ((double)A_0.Y, (double)A_1.Y);
		this.ᜀ(num, num2, num3);
		this.ᜀ(num4, num5, num6);
	}

	// Token: 0x06006256 RID: 25174 RVA: 0x004E2704 File Offset: 0x004E1704
	private ArrayList ᜀ(PointF A_0, PointF A_1, PointF A_2, PointF A_3)
	{
		switch (0)
		{
		default:
		{
			ArrayList arrayList;
			for (;;)
			{
				arrayList = new ArrayList();
				arrayList.Add(A_0);
				arrayList.Add(A_3);
				int num = 0;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0055;
					case 1:
						goto IL_0055;
					case 2:
						return arrayList;
					case 3:
						if (num >= this.ᜁ)
						{
							num2 = 2;
							continue;
						}
						goto IL_0091;
					}
					break;
					IL_0055:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
					{
						IL_0091:
						if (true)
						{
						}
						double num3 = this.ᜀ[num];
						double num4 = spr\u2120.ᜀ((double)A_0.X, (double)A_1.X, (double)A_2.X, (double)A_3.X, num3);
						double num5 = spr\u2120.ᜀ((double)A_0.Y, (double)A_1.Y, (double)A_2.Y, (double)A_3.Y, num3);
						PointF pointF = new PointF((float)num4, (float)num5);
						arrayList.Add(pointF);
						num++;
						num2 = 0;
						break;
					}
					default:
						if (false)
						{
						}
						num2 = 3;
						break;
					}
				}
			}
			return arrayList;
		}
		}
	}

	// Token: 0x06006257 RID: 25175 RVA: 0x004E283C File Offset: 0x004E183C
	private RectangleF ᜀ(ArrayList A_0)
	{
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			float num = float.MaxValue;
			float num2 = float.MaxValue;
			float num3 = float.MinValue;
			float num4 = float.MinValue;
			IEnumerator enumerator = A_0.GetEnumerator();
			try
			{
				int num5 = 4;
				for (;;)
				{
					switch (num5)
					{
					case 1:
						num5 = 2;
						continue;
					case 2:
						goto IL_00E7;
					case 3:
					{
						if (!enumerator.MoveNext())
						{
							num5 = 1;
							continue;
						}
						PointF pointF = (PointF)enumerator.Current;
						num = Math.Min(pointF.X, num);
						num2 = Math.Min(pointF.Y, num2);
						num3 = Math.Max(pointF.X, num3);
						num4 = Math.Max(pointF.Y, num4);
						num5 = 0;
						continue;
					}
					}
					IL_00BB:
					num5 = 3;
					continue;
					goto IL_00BB;
				}
				IL_00E7:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num5 = 1;
					for (;;)
					{
						switch (num5)
						{
						case 0:
							goto IL_014B;
						case 1:
							goto IL_0110;
						case 2:
							disposable.Dispose();
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0110;
							default:
								if (false)
								{
								}
								num5 = 0;
								continue;
							}
							break;
						}
						break;
						IL_0110:
						if (disposable == null)
						{
							goto IL_014D;
						}
						num5 = 2;
					}
				}
				IL_014B:
				IL_014D:;
			}
			return new RectangleF(num, num2, num3 - num, num4 - num2);
		}
		}
	}

	// Token: 0x06006258 RID: 25176 RVA: 0x004E29B4 File Offset: 0x004E19B4
	private void ᜀ(double A_0, double A_1, double A_2)
	{
		for (;;)
		{
			double num = spr\u2120.ᜁ(A_0, A_1, A_2);
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_1 != 0.0)
					{
						num2 = 5;
						continue;
					}
					return;
				case 1:
					goto IL_006E;
				case 2:
					goto IL_003D;
				case 3:
					if (A_0 == 0.0)
					{
						num2 = 8;
						continue;
					}
					num2 = 4;
					continue;
				case 4:
					if (num == 0.0)
					{
						num2 = 6;
						continue;
					}
					goto IL_0116;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_003D;
					default:
						if (false)
						{
						}
						this.ᜀ(-A_2 / A_1);
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				case 6:
					goto IL_00CE;
				case 7:
					return;
				case 8:
					num2 = 0;
					continue;
				}
				break;
				IL_003D:
				if (num < 0.0)
				{
					num2 = 7;
				}
				else
				{
					num2 = 3;
				}
			}
		}
		return;
		IL_006E:
		return;
		IL_00CE:
		this.ᜀ(spr\u2120.ᜀ(A_0, A_1, A_2, true));
		return;
		IL_0116:
		this.ᜀ(spr\u2120.ᜀ(A_0, A_1, A_2, true));
		this.ᜀ(spr\u2120.ᜀ(A_0, A_1, A_2, false));
	}

	// Token: 0x06006259 RID: 25177 RVA: 0x004E2AF8 File Offset: 0x004E1AF8
	private void ᜀ(double A_0)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (1.0 >= A_0)
				{
					goto IL_0083;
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
					num = 3;
					continue;
				}
				break;
			case 2:
				num = 0;
				continue;
			case 3:
				goto IL_0081;
			}
			if (true)
			{
			}
			if (A_0 < 0.0)
			{
				break;
			}
			num = 2;
		}
		return;
		IL_0081:
		return;
		IL_0083:
		this.ᜀ[this.ᜁ] = A_0;
		this.ᜁ++;
	}

	// Token: 0x04004439 RID: 17465
	private readonly double[] ᜀ = new double[4];

	// Token: 0x0400443A RID: 17466
	private int ᜁ;
}
