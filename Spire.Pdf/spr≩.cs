using System;
using System.Collections;
using System.Drawing;

// Token: 0x02000705 RID: 1797
internal class spr\u2269 : spr\u1CE0
{
	// Token: 0x060034CB RID: 13515 RVA: 0x002B1CCC File Offset: 0x002B0CCC
	public RectangleF ᜀ(spr\u25CB A_0)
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
		PointF[] array = new PointF[4];
		spr\u2269.ᜀ(array, 0, A_0);
		return this.ᜀ(array);
	}

	// Token: 0x060034CC RID: 13516 RVA: 0x002B1D20 File Offset: 0x002B0D20
	public RectangleF ᜁ(ArrayList A_0)
	{
		if (A_0.Count == 0)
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
				return default(RectangleF);
			}
		}
		PointF[] array = this.ᜀ(A_0);
		return this.ᜀ(array);
	}

	// Token: 0x060034CD RID: 13517 RVA: 0x002B1D80 File Offset: 0x002B0D80
	private static void ᜀ(PointF[] A_0, int A_1, spr\u25CB A_2)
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
		A_0[A_1] = new PointF((float)A_2.\u1719(), (float)A_2.\u1718());
		A_0[A_1 + 1] = new PointF((float)(A_2.\u1719() + A_2.ᜐ()), (float)A_2.\u1718());
		A_0[A_1 + 2] = new PointF((float)(A_2.\u1719() + A_2.ᜐ()), (float)(A_2.\u1718() + A_2.\u1714()));
		A_0[A_1 + 3] = new PointF((float)A_2.\u1719(), (float)(A_2.\u1718() + A_2.\u1714()));
		spr\u25FD spr_u25FD = A_2.\u1712();
		spr_u25FD.ᜀ(A_0, A_1, 4);
	}

	// Token: 0x060034CE RID: 13518 RVA: 0x002B1E6C File Offset: 0x002B0E6C
	private PointF[] ᜀ(ArrayList A_0)
	{
		switch (0)
		{
		default:
		{
			PointF[] array;
			for (;;)
			{
				IL_0027:
				array = new PointF[A_0.Count * 4];
				int num = 0;
				for (;;)
				{
					IL_0037:
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0037;
							default:
								if (false)
								{
								}
								goto IL_005E;
							}
							break;
						case 1:
							return array;
						case 2:
							goto IL_005E;
						case 3:
						{
							if (num >= A_0.Count)
							{
								num2 = 1;
								continue;
							}
							sprᦐ sprᦐ = (sprᦐ)A_0[num];
							int num3 = num * 4;
							spr\u2269.ᜀ(array, num3, sprᦐ.ᜁ());
							num++;
							if (true)
							{
							}
							num2 = 2;
							continue;
						}
						}
						goto IL_0027;
						IL_005E:
						num2 = 3;
					}
				}
			}
			return array;
		}
		}
	}

	// Token: 0x060034CF RID: 13519 RVA: 0x002B1F38 File Offset: 0x002B0F38
	private RectangleF ᜀ(PointF[] A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 0;
			float num2;
			float num3;
			float num4;
			float num5;
			for (;;)
			{
				int num6;
				switch (num)
				{
				case 1:
				{
					PointF pointF;
					num2 = pointF.Y;
					num = 8;
					continue;
				}
				case 2:
				{
					PointF pointF;
					num3 = pointF.X;
					num = 10;
					continue;
				}
				case 3:
					goto IL_0079;
				case 4:
					goto IL_0102;
				case 5:
				{
					PointF pointF;
					num4 = pointF.X;
					num = 17;
					continue;
				}
				case 6:
					goto IL_019D;
				case 7:
				{
					PointF pointF;
					if (pointF.Y > num5)
					{
						num = 13;
						continue;
					}
					goto IL_0102;
				}
				case 8:
					goto IL_0102;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A2;
					default:
						if (false)
						{
						}
						goto IL_019D;
					}
					break;
				case 10:
					goto IL_00A2;
				case 11:
				{
					if (num6 >= A_0.Length)
					{
						num = 15;
						continue;
					}
					PointF pointF = A_0[num6];
					num = 12;
					continue;
				}
				case 12:
				{
					PointF pointF;
					if (pointF.X < num4)
					{
						num = 5;
						continue;
					}
					num = 16;
					continue;
				}
				case 13:
				{
					PointF pointF;
					num5 = pointF.Y;
					num = 4;
					continue;
				}
				case 14:
				{
					PointF pointF;
					if (pointF.Y < num2)
					{
						num = 1;
						continue;
					}
					num = 7;
					continue;
				}
				case 15:
					goto IL_01BF;
				case 16:
				{
					PointF pointF;
					if (pointF.X > num3)
					{
						num = 2;
						continue;
					}
					goto IL_00A2;
				}
				case 17:
					goto IL_00A2;
				}
				if (A_0.Length == 0)
				{
					num = 3;
					continue;
				}
				num4 = A_0[0].X;
				num3 = A_0[0].X;
				num2 = A_0[0].Y;
				num5 = A_0[0].Y;
				num6 = 0;
				num = 9;
				continue;
				IL_00A2:
				num = 14;
				continue;
				IL_0102:
				num6++;
				num = 6;
				continue;
				IL_019D:
				num = 11;
			}
			IL_0079:
			return default(RectangleF);
			IL_01BF:
			if (true)
			{
			}
			return new RectangleF(num4, num2, num3 - num4, num5 - num2);
		}
		}
	}
}
