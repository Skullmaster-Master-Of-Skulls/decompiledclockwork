using System;
using System.Drawing;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts;

// Token: 0x0200078F RID: 1935
internal class spr\u1FEF : spr\u2289
{
	// Token: 0x06003A70 RID: 14960 RVA: 0x002F3474 File Offset: 0x002F2474
	public spr\u1FEF(spr\u1D9D A_0)
		: base(A_0)
	{
		this.ᜀ = (spr\u23DA)A_0;
	}

	// Token: 0x06003A71 RID: 14961 RVA: 0x002F3494 File Offset: 0x002F2494
	private spr\u1F8A ᜁ()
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
		return (spr\u1F8A)this.ᜀ.ᜎ()[0];
	}

	// Token: 0x06003A72 RID: 14962 RVA: 0x002F34E8 File Offset: 0x002F24E8
	private bool ᜀ()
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
		return this.ᜀ.ᜀ() == DmlChartType.DoughnutChart;
	}

	// Token: 0x06003A73 RID: 14963 RVA: 0x002F3534 File Offset: 0x002F2534
	internal override void ᜀ(sprṆ A_0, sprᝨ A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u1C2E spr_u1C2E = (spr\u1C2E)A_0;
				PointF pointF = spr_u1C2E.ᜋ();
				float num = this.ᜀ(spr_u1C2E);
				RectangleF rectangleF = this.ᜁ(pointF, num);
				RectangleF rectangleF2 = this.ᜀ(pointF, num);
				float[] array = spr\u1FEF.ᜀ(this.ᜁ());
				float num2 = spr\u1FEF.ᜀ(array);
				float num3 = (float)(this.ᜀ.ᜁ() - 90);
				int num4 = 0;
				int num5 = 1;
				for (;;)
				{
					switch (num5)
					{
					case 0:
					{
						if (num4 >= array.Length)
						{
							num5 = 2;
							continue;
						}
						if (true)
						{
						}
						float num6 = array[num4] * num2;
						spr\u18AD spr_u18AD = this.ᜁ().ᜅ().ᜀ(num4);
						spr\u25FD spr_u25FD = spr\u1FEF.ᜀ(num3, num6, num, spr_u18AD.ᜀ(), spr_u1C2E);
						RectangleF rectangleF3 = spr_u25FD.ᜀ(rectangleF);
						RectangleF rectangleF4 = spr_u25FD.ᜀ(rectangleF2);
						spr\u1B70 spr_u1B = spr\u1FEF.ᜀ(rectangleF3, rectangleF4, num3, num6);
						spr\u1806.ᜀ(spr_u1B, spr_u18AD.ᜃ(), A_1.ᜃ().\u1714(), num4);
						A_1.ᜄ().ᜁ(spr_u1B);
						spr\u2413 spr_u = spr\u2413.ᜀ(num4, this.ᜁ(), this.ᜀ, A_1, rectangleF3, rectangleF4, num3, num6);
						base.ᜀ(spr_u);
						num3 += num6;
						num4++;
						num5 = 3;
						continue;
					}
					case 1:
						goto IL_0088;
					case 2:
						goto IL_00AB;
					case 3:
						goto IL_0088;
					}
					break;
					IL_0088:
					num5 = 0;
				}
			}
			IL_00AB:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				break;
			}
			return;
		}
	}

	// Token: 0x06003A74 RID: 14964 RVA: 0x002F36E4 File Offset: 0x002F26E4
	protected override void ᜀ(spr\u1D51 A_0, sprᝨ A_1)
	{
		for (;;)
		{
			IL_0018:
			string[] array;
			int num;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00B4:
				goto IL_005C;
			default:
				if (false)
				{
				}
				array = spr\u2289.ᜀ(this.ᜀ, this.ᜁ());
				num = 0;
				num2 = 1;
				break;
			}
			for (;;)
			{
				IL_0002:
				switch (num2)
				{
				case 0:
				{
					if (num >= array.Length)
					{
						num2 = 3;
						continue;
					}
					spr\u24A6 spr_u24A = spr\u24E4.ᜁ(num, this.ᜁ().ᜅ().ᜀ(num), A_0.ᜋ(), A_1);
					A_0.ᜀ(spr_u24A, array[num]);
					num++;
					if (true)
					{
					}
					num2 = 2;
					continue;
				}
				case 1:
					goto IL_005A;
				case 2:
					goto IL_00B4;
				case 3:
					return;
				}
				goto IL_0018;
			}
			IL_005A:
			IL_005C:
			num2 = 0;
			goto IL_0002;
		}
	}

	// Token: 0x06003A75 RID: 14965 RVA: 0x002F37A8 File Offset: 0x002F27A8
	private RectangleF ᜁ(PointF A_0, float A_1)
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
		return new RectangleF(A_0.X - A_1, A_0.Y - A_1, A_1 * 2f, A_1 * 2f);
	}

	// Token: 0x06003A76 RID: 14966 RVA: 0x002F3808 File Offset: 0x002F2808
	private RectangleF ᜀ(PointF A_0, float A_1)
	{
		RectangleF empty;
		for (;;)
		{
			empty = RectangleF.Empty;
			if (true)
			{
			}
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜀ())
					{
						num = 2;
						continue;
					}
					goto IL_0096;
				case 1:
					goto IL_0094;
				case 2:
				{
					sprគ sprគ = (sprគ)this.ᜀ;
					float num2 = A_1 * (float)sprគ.ᜂ() / 100f;
					empty = new RectangleF(A_0.X - num2, A_0.Y - num2, num2 * 2f, num2 * 2f);
					num = 1;
					continue;
				}
				}
				break;
			}
		}
		IL_0094:
		IL_0096:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0094;
		default:
			if (false)
			{
			}
			return empty;
		}
	}

	// Token: 0x06003A77 RID: 14967 RVA: 0x002F38C8 File Offset: 0x002F28C8
	private float ᜀ(spr\u1C2E A_0)
	{
		float num;
		for (;;)
		{
			num = A_0.ᜃ();
			if (true)
			{
			}
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_007A;
				case 1:
					num /= 1f + (float)this.ᜁ().ᜈ().ᜀ() / 100f;
					num2 = 0;
					continue;
				case 2:
					if (this.ᜁ().ᜈ().ᜀ() >= 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_007C;
				}
				break;
			}
		}
		IL_007A:
		IL_007C:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_007A;
		default:
			if (false)
			{
			}
			return num;
		}
	}

	// Token: 0x06003A78 RID: 14968 RVA: 0x002F3970 File Offset: 0x002F2970
	private static spr\u25FD ᜀ(float A_0, float A_1, float A_2, int A_3, spr\u1C2E A_4)
	{
		switch (0)
		{
		default:
		{
			int num = 7;
			float num2;
			float num3;
			for (;;)
			{
				SizeF sizeF;
				RectangleF rectangleF;
				double num4;
				switch (num)
				{
				case 0:
					goto IL_015E;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_015E;
					default:
						if (false)
						{
						}
						if (sizeF.Width + Math.Abs(num2) > rectangleF.Width / 2f)
						{
							num = 3;
							continue;
						}
						goto IL_0152;
					}
					break;
				case 2:
					goto IL_01E2;
				case 3:
					num = 5;
					continue;
				case 4:
					goto IL_0152;
				case 5:
					num2 = (rectangleF.Width / 2f - sizeF.Width) * (float)((num2 < 0f) ? (-1) : 1);
					num3 = -num2 / (float)Math.Tan(num4);
					if (true)
					{
					}
					num = 4;
					continue;
				case 6:
					num3 = (rectangleF.Height / 2f - sizeF.Height) * (float)((num3 < 0f) ? (-1) : 1);
					num2 = -num3 * (float)Math.Tan(num4);
					num = 2;
					continue;
				case 8:
					num = 6;
					continue;
				case 9:
					goto IL_0055;
				}
				if (A_3 <= 0)
				{
					num = 9;
					continue;
				}
				float num5 = A_0 + 90f;
				num4 = spr\u2109.ᜄ((double)(num5 + A_1 / 2f));
				float num6 = A_2 * ((float)A_3 / 100f);
				num2 = num6 * (float)Math.Sin(num4);
				num3 = -num6 * (float)Math.Cos(num4);
				sizeF = spr\u1FEF.ᜀ(num5, A_1, A_2);
				rectangleF = A_4.ᜍ();
				num = 1;
				continue;
				IL_0152:
				num = 0;
				continue;
				IL_015E:
				if (sizeF.Height + Math.Abs(num3) <= rectangleF.Height / 2f)
				{
					goto IL_01E4;
				}
				num = 8;
			}
			IL_0055:
			return new spr\u25FD();
			IL_01E2:
			IL_01E4:
			spr\u25FD spr_u25FD = new spr\u25FD();
			spr_u25FD.ᜀ(num2, num3);
			return spr_u25FD;
		}
		}
	}

	// Token: 0x06003A79 RID: 14969 RVA: 0x002F3B74 File Offset: 0x002F2B74
	private static SizeF ᜀ(float A_0, float A_1, float A_2)
	{
		switch (0)
		{
		default:
		{
			float num;
			for (;;)
			{
				num = A_0 + A_1;
				float num2 = A_0 + A_1 / 2f;
				int num3 = 43;
				for (;;)
				{
					float num4;
					float num5;
					float num6;
					float num7;
					float num8;
					float num9;
					float num10;
					float num11;
					switch (num3)
					{
					case 0:
						if (num2 > 180f)
						{
							num3 = 5;
							continue;
						}
						goto IL_0272;
					case 1:
						num3 = 29;
						continue;
					case 2:
						num3 = 7;
						continue;
					case 3:
						if (num2 <= 180f)
						{
							num3 = 1;
							continue;
						}
						goto IL_04F9;
					case 4:
						num3 = 10;
						continue;
					case 5:
						num3 = 19;
						continue;
					case 6:
						goto IL_037F;
					case 7:
						num4 = A_0;
						goto IL_03E3;
					case 8:
						if (num <= 270f)
						{
							num3 = 27;
							continue;
						}
						num3 = 14;
						continue;
					case 9:
						num3 = 17;
						continue;
					case 10:
						if (A_0 >= 270f)
						{
							num3 = 22;
							continue;
						}
						num3 = 34;
						continue;
					case 11:
						goto IL_02C3;
					case 12:
						if (num2 > 90f)
						{
							num3 = 16;
							continue;
						}
						goto IL_04F9;
					case 13:
						num5 = A_0;
						goto IL_0348;
					case 14:
						num6 = 270f;
						goto IL_044A;
					case 15:
						if (num2 <= 360f)
						{
							num3 = 4;
							continue;
						}
						goto IL_051E;
					case 16:
						num3 = 3;
						continue;
					case 17:
						if (A_0 >= 0f)
						{
							num3 = 35;
							continue;
						}
						num3 = 50;
						continue;
					case 18:
						num3 = 28;
						continue;
					case 19:
						if (num2 <= 270f)
						{
							num3 = 18;
							continue;
						}
						goto IL_0272;
					case 20:
						if (num <= 180f)
						{
							num3 = 45;
							continue;
						}
						num3 = 42;
						continue;
					case 21:
						num3 = 51;
						continue;
					case 22:
						num3 = 44;
						continue;
					case 23:
						num3 = 24;
						continue;
					case 24:
						num7 = num;
						goto IL_0311;
					case 25:
						num4 = 180f;
						goto IL_03E3;
					case 26:
						num8 = 90f;
						goto IL_0420;
					case 27:
						num3 = 30;
						continue;
					case 28:
						if (A_0 >= 180f)
						{
							num3 = 2;
							continue;
						}
						num3 = 25;
						continue;
					case 29:
						if (A_0 >= 90f)
						{
							num3 = 21;
							continue;
						}
						num3 = 26;
						continue;
					case 30:
						num6 = num;
						goto IL_044A;
					case 31:
						if (num <= 360f)
						{
							num3 = 23;
							continue;
						}
						num3 = 32;
						continue;
					case 32:
						num7 = 360f;
						goto IL_0311;
					case 33:
						goto IL_031E;
					case 34:
						num9 = 270f;
						goto IL_0205;
					case 35:
						num3 = 13;
						continue;
					case 36:
						if (num <= 90f)
						{
							num3 = 39;
							continue;
						}
						num3 = 47;
						continue;
					case 37:
						num10 = num;
						goto IL_02B6;
					case 38:
						goto IL_019C;
					case 39:
						num3 = 38;
						continue;
					case 40:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_019C;
						default:
							if (false)
							{
							}
							num3 = 15;
							continue;
						}
						break;
					case 41:
						num3 = 48;
						continue;
					case 42:
						num10 = 180f;
						goto IL_02B6;
					case 43:
						if (num2 >= 0f)
						{
							num3 = 41;
							continue;
						}
						goto IL_0396;
					case 44:
						num9 = A_0;
						goto IL_0205;
					case 45:
						num3 = 37;
						continue;
					case 46:
						goto IL_0457;
					case 47:
						num11 = 90f;
						goto IL_0372;
					case 48:
						if (num2 <= 90f)
						{
							num3 = 9;
							continue;
						}
						goto IL_0396;
					case 49:
						if (num2 > 270f)
						{
							num3 = 40;
							continue;
						}
						goto IL_051E;
					case 50:
						num5 = 0f;
						goto IL_0348;
					case 51:
						num8 = A_0;
						goto IL_0420;
					}
					break;
					IL_0205:
					A_0 = num9;
					if (true)
					{
					}
					num3 = 31;
					continue;
					IL_0272:
					num3 = 49;
					continue;
					IL_02B6:
					num = num10;
					num3 = 11;
					continue;
					IL_0311:
					num = num7;
					num3 = 33;
					continue;
					IL_0348:
					A_0 = num5;
					num3 = 36;
					continue;
					IL_0372:
					num = num11;
					num3 = 6;
					continue;
					IL_019C:
					num11 = num;
					goto IL_0372;
					IL_0396:
					num3 = 12;
					continue;
					IL_03E3:
					A_0 = num4;
					num3 = 8;
					continue;
					IL_0420:
					A_0 = num8;
					num3 = 20;
					continue;
					IL_044A:
					num = num6;
					num3 = 46;
					continue;
					IL_04F9:
					num3 = 0;
				}
			}
			IL_02C3:
			IL_031E:
			IL_037F:
			IL_0457:
			IL_051E:
			double num12 = spr\u2109.ᜄ((double)A_0);
			double num13 = spr\u2109.ᜄ((double)num);
			float num14 = spr\u1FEF.ᜀ(A_2 * (float)Math.Sin(num12), A_2 * (float)Math.Sin(num13));
			float num15 = spr\u1FEF.ᜀ(A_2 * (float)Math.Cos(num12), A_2 * (float)Math.Cos(num13));
			return new SizeF(num14, num15);
		}
		}
	}

	// Token: 0x06003A7A RID: 14970 RVA: 0x002F40EC File Offset: 0x002F30EC
	private static float ᜀ(float A_0, float A_1)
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
		return Math.Max(Math.Abs(A_0), Math.Abs(A_1));
	}

	// Token: 0x06003A7B RID: 14971 RVA: 0x002F4138 File Offset: 0x002F3138
	private static spr\u1B70 ᜀ(RectangleF A_0, RectangleF A_1, float A_2, float A_3)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			spr\u1B70 spr_u1B;
			spr\u1926 spr_u;
			for (;;)
			{
				spr_u1B = new spr\u1B70();
				spr_u = new spr\u1926();
				spr\u220E spr_u220E = new spr\u220E(A_0, (double)A_2, (double)A_3);
				spr_u.ᜀ(spr_u220E);
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						if (A_1.IsEmpty)
						{
							num = 2;
							continue;
						}
						spr\u220E spr_u220E2 = new spr\u220E(A_1, (double)(A_2 + A_3), (double)(-(double)A_3));
						spr_u.ᜁ(spr_u220E.ᜀ(), spr_u220E2.ᜄ());
						spr_u.ᜀ(spr_u220E2);
						spr_u.ᜁ(spr_u220E2.ᜀ(), spr_u220E.ᜄ());
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_012E;
						default:
							if (false)
							{
							}
							num = 3;
							continue;
						}
						break;
					}
					case 1:
						goto IL_012C;
					case 2:
						spr_u.ᜂ(new PointF[]
						{
							spr_u220E.ᜀ(),
							spr_u220E.ᜆ(),
							spr_u220E.ᜄ()
						});
						num = 1;
						continue;
					case 3:
						goto IL_00D5;
					}
					break;
				}
			}
			IL_00D5:
			IL_012C:
			IL_012E:
			spr_u.ᜀ(true);
			spr_u1B.ᜁ(spr_u);
			return spr_u1B;
		}
		}
	}

	// Token: 0x06003A7C RID: 14972 RVA: 0x002F4284 File Offset: 0x002F3284
	private static float[] ᜀ(spr\u1F8A A_0)
	{
		float[] array;
		for (;;)
		{
			array = new float[A_0.ᜉ()];
			int i = 0;
			int num = 0;
			for (;;)
			{
				IL_0002:
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					goto IL_0042;
				case 1:
					while (i >= A_0.ᜉ())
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
							num = 2;
							goto IL_0002;
						}
					}
					array[i] = (float)((spr\u1B38)A_0.ᜌ().ᜀ(i)).ᜆ();
					i++;
					num = 3;
					continue;
				case 2:
					return array;
				case 3:
					goto IL_0042;
				}
				break;
				IL_0042:
				num = 1;
			}
		}
		return array;
	}

	// Token: 0x06003A7D RID: 14973 RVA: 0x002F4338 File Offset: 0x002F3338
	private static float ᜀ(float[] A_0)
	{
		float num;
		for (;;)
		{
			num = 0f;
			int i = 0;
			if (true)
			{
			}
			int num2 = 1;
			for (;;)
			{
				IL_0002:
				switch (num2)
				{
				case 0:
					goto IL_006E;
				case 1:
					goto IL_003C;
				case 2:
					goto IL_003C;
				case 3:
					while (i >= A_0.Length)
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
							num2 = 0;
							goto IL_0002;
						}
					}
					num += A_0[i];
					i++;
					num2 = 2;
					continue;
				}
				break;
				IL_003C:
				num2 = 3;
			}
		}
		IL_006E:
		return 360f / num;
	}

	// Token: 0x04002B0D RID: 11021
	private new readonly spr\u23DA ᜀ;
}
