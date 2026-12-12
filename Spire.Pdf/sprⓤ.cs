using System;
using System.Drawing;

// Token: 0x02000714 RID: 1812
internal class spr\u24E4
{
	// Token: 0x0600351C RID: 13596 RVA: 0x002B4510 File Offset: 0x002B3510
	private spr\u24E4()
	{
	}

	// Token: 0x0600351D RID: 13597 RVA: 0x002B4524 File Offset: 0x002B3524
	internal static spr\u24A6 ᜁ(int A_0, spr\u18AD A_1, RectangleF A_2, sprᝨ A_3)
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
		spr\u24A6 spr_u24A = new spr\u24A6();
		spr\u1B70 spr_u1B = spr\u1B70.ᜀ(A_2);
		spr\u1806.ᜀ(spr_u1B, A_1.ᜃ(), A_3.ᜃ().\u1714(), A_0);
		spr_u24A.ᜁ(spr_u1B);
		return spr_u24A;
	}

	// Token: 0x0600351E RID: 13598 RVA: 0x002B4590 File Offset: 0x002B3590
	internal static spr\u24A6 ᜀ(int A_0, spr\u18AD A_1, RectangleF A_2, sprᝨ A_3)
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
		spr\u24A6 spr_u24A = new spr\u24A6();
		spr\u1B70 spr_u1B = spr\u1A5C.ᜀ(A_0, A_1, A_2, A_3);
		spr_u24A.ᜁ(spr_u1B);
		return spr_u24A;
	}

	// Token: 0x0600351F RID: 13599 RVA: 0x002B45E4 File Offset: 0x002B35E4
	internal static spr\u24A6 ᜀ(bool A_0, bool A_1, int A_2, spr\u18AD A_3, PointF A_4, PointF A_5, PointF A_6, sprᝨ A_7)
	{
		switch (0)
		{
		default:
		{
			spr\u24A6 spr_u24A;
			for (;;)
			{
				spr_u24A = new spr\u24A6();
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						spr\u1B70 spr_u1B;
						if (spr_u1B != null)
						{
							goto IL_007E;
						}
						return spr_u24A;
					}
					case 1:
						if (A_0)
						{
							num = 6;
							continue;
						}
						goto IL_008C;
					case 2:
					{
						spr\u1B70 spr_u1B = spr\u1D33.ᜀ(A_6, A_3.ᜇ(), A_2, A_7);
						num = 0;
						continue;
					}
					case 3:
						return spr_u24A;
					case 4:
						if (true)
						{
						}
						goto IL_008C;
					case 5:
						if (!A_1)
						{
							return spr_u24A;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_007E;
						default:
							if (false)
							{
							}
							num = 2;
							continue;
						}
						break;
					case 6:
					{
						PointF[] array = new PointF[] { A_4, A_5 };
						spr\u1B70 spr_u1B2 = spr\u1B70.ᜀ(array, false);
						spr\u1806.ᜀ(spr_u1B2, A_3.ᜃ(), A_7.ᜃ().\u1715(), A_2);
						spr_u24A.ᜁ(spr_u1B2);
						num = 4;
						continue;
					}
					case 7:
					{
						spr\u1B70 spr_u1B;
						spr_u24A.ᜁ(spr_u1B);
						num = 3;
						continue;
					}
					}
					break;
					IL_007E:
					num = 7;
					continue;
					IL_008C:
					num = 5;
				}
			}
			return spr_u24A;
		}
		}
	}

	// Token: 0x06003520 RID: 13600 RVA: 0x002B473C File Offset: 0x002B373C
	internal static spr\u24A6 ᜀ(int A_0, spr\u18AD A_1, PointF A_2, sprᝨ A_3)
	{
		spr\u24A6 spr_u24A;
		for (;;)
		{
			spr_u24A = new spr\u24A6();
			spr\u1B70 spr_u1B = spr\u1D33.ᜀ(A_2, A_1.ᜇ(), A_0, A_3);
			int num = 0;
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
						if (spr_u1B == null)
						{
							return spr_u24A;
						}
						break;
					}
					num = 2;
					continue;
				case 1:
					return spr_u24A;
				case 2:
					spr_u24A.ᜁ(spr_u1B);
					if (true)
					{
					}
					num = 1;
					continue;
				}
				break;
			}
		}
		return spr_u24A;
	}
}
