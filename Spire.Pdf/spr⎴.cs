using System;
using System.Drawing;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts.Renderers;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts.SimpleTypes;

// Token: 0x0200056A RID: 1386
internal class spr\u23B4
{
	// Token: 0x060025DF RID: 9695 RVA: 0x001D1464 File Offset: 0x001D0464
	internal spr\u23B4(spr\u1D9D A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x060025E0 RID: 9696 RVA: 0x001D1480 File Offset: 0x001D0480
	private Grouping ᜀ()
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
		return (Grouping)this.ᜀ.\u1712().ᜀ(DmlChartAttrs.Grouping);
	}

	// Token: 0x060025E1 RID: 9697 RVA: 0x001D14D4 File Offset: 0x001D04D4
	internal void ᜀ(sprṆ A_0, sprᝨ A_1)
	{
		if (A_0.ᜊ() != DmlChartPlaneType.Cartesian)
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
				return;
			}
		}
		this.ᜀ((spr\u2286)A_0, A_1);
	}

	// Token: 0x060025E2 RID: 9698 RVA: 0x001D1528 File Offset: 0x001D0528
	private void ᜀ(spr\u2286 A_0, sprᝨ A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 0;
				int num2 = 10;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						goto IL_00BA;
					case 1:
						num2 = 3;
						continue;
					case 2:
					{
						sprᡯ sprᡯ;
						if (sprᡯ == null)
						{
							num2 = 1;
							continue;
						}
						goto IL_0177;
					}
					case 3:
					{
						sprᡯ sprᡯ2;
						if (sprᡯ2 != null)
						{
							num2 = 9;
							continue;
						}
						goto IL_007B;
					}
					case 4:
					{
						spr\u1F8A spr_u1F8A;
						if (spr_u1F8A.\u1712() != null)
						{
							num2 = 16;
							continue;
						}
						goto IL_007B;
					}
					case 5:
						goto IL_007B;
					case 6:
						return;
					case 7:
					{
						spr\u1F8A spr_u1F8A;
						if (spr_u1F8A.ᜍ() == null)
						{
							goto IL_021E;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0166;
						default:
							if (false)
							{
							}
							num2 = 8;
							continue;
						}
						break;
					}
					case 8:
					{
						sprᡯ sprᡯ;
						sprᡯ sprᡯ2;
						spr\u1F8A spr_u1F8A;
						spr\u23B4.ᜀ(A_0, spr_u1F8A.ᜍ(), A_1, sprᡯ, sprᡯ2, num3);
						num2 = 15;
						continue;
					}
					case 9:
						goto IL_0177;
					case 10:
						goto IL_0144;
					case 11:
					{
						if (num >= this.ᜀ.ᜎ().Count)
						{
							goto IL_0166;
						}
						spr\u1F8A spr_u1F8A = (spr\u1F8A)this.ᜀ.ᜎ()[num];
						PointF pointF = this.ᜀ(A_0, num);
						A_1.ᜀ(new spr\u24A6());
						num2 = 14;
						continue;
					}
					case 12:
						goto IL_0144;
					case 13:
						goto IL_01F8;
					case 14:
					{
						PointF pointF;
						if (!pointF.IsEmpty)
						{
							num2 = 20;
							continue;
						}
						goto IL_00BA;
					}
					case 15:
						goto IL_021E;
					case 16:
					{
						if (true)
						{
						}
						sprᡯ sprᡯ;
						sprᡯ sprᡯ2;
						spr\u1F8A spr_u1F8A;
						spr\u23B4.ᜀ(A_0, spr_u1F8A.\u1712(), A_1, sprᡯ, sprᡯ2, num3);
						num2 = 5;
						continue;
					}
					case 17:
						goto IL_01F8;
					case 18:
					{
						spr\u1F8A spr_u1F8A;
						if (num3 >= spr_u1F8A.ᜉ())
						{
							num2 = 19;
							continue;
						}
						sprᡯ sprᡯ = spr_u1F8A.ᜎ().ᜀ(num3);
						sprᡯ sprᡯ2 = spr_u1F8A.ᜌ().ᜀ(num3);
						num2 = 2;
						continue;
					}
					case 19:
						A_1.ᜁ();
						num++;
						num2 = 12;
						continue;
					case 20:
					{
						A_1.ᜄ().ᜀ(new spr\u25FD());
						PointF pointF;
						A_1.ᜄ().ᜀ().ᜀ(pointF.X, pointF.Y);
						num2 = 0;
						continue;
					}
					}
					break;
					IL_007B:
					num3++;
					num2 = 13;
					continue;
					IL_00BA:
					num3 = 0;
					num2 = 17;
					continue;
					IL_0144:
					num2 = 11;
					continue;
					IL_0166:
					num2 = 6;
					continue;
					IL_0177:
					num2 = 7;
					continue;
					IL_01F8:
					num2 = 18;
					continue;
					IL_021E:
					num2 = 4;
				}
			}
			return;
		}
	}

	// Token: 0x060025E3 RID: 9699 RVA: 0x001D17FC File Offset: 0x001D07FC
	private static void ᜀ(spr\u2286 A_0, spr\u1DAD A_1, sprᝨ A_2, sprᡯ A_3, sprᡯ A_4, int A_5)
	{
		int num = 0;
		for (;;)
		{
			PointF pointF;
			PointF pointF2;
			switch (num)
			{
			case 1:
				goto IL_0119;
			case 2:
				return;
			case 3:
				spr\u23B4.ᜀ(A_0, A_1, A_2, pointF, A_3, A_4, A_1.ᜂ().ᜀ(A_5));
				num = 1;
				continue;
			case 4:
				goto IL_0079;
			case 5:
				num = 8;
				continue;
			case 6:
				spr\u23B4.ᜀ(A_0, A_1, A_2, pointF, A_3, A_4, A_1.ᜍ().ᜀ(A_5));
				num = 2;
				continue;
			case 7:
				if (A_1.ᜉ())
				{
					num = 6;
					continue;
				}
				return;
			case 8:
				pointF2 = A_0.ᜈ(A_3.ᜀ(), A_4.ᜀ());
				goto IL_0090;
			case 9:
				if (!A_1.ᜏ())
				{
					goto IL_0119;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0079;
				default:
					if (false)
					{
					}
					num = 3;
					continue;
				}
				break;
			}
			if (!A_1.ᜄ())
			{
				num = 5;
				continue;
			}
			num = 4;
			continue;
			IL_0090:
			pointF = pointF2;
			num = 9;
			continue;
			IL_0079:
			pointF2 = spr\u23B4.ᜀ(A_0, A_1.ᜆ(), A_1.ᜅ(), A_3, A_4);
			goto IL_0090;
			IL_0119:
			if (true)
			{
			}
			num = 7;
		}
	}

	// Token: 0x060025E4 RID: 9700 RVA: 0x001D194C File Offset: 0x001D094C
	private static PointF ᜀ(sprṆ A_0, ErrorBarDirection A_1, sprᡯ A_2, sprᡯ A_3, sprᡯ A_4)
	{
		int num = 1;
		float num3;
		for (;;)
		{
			float num2;
			switch (num)
			{
			case 0:
				num2 = A_2.ᜀ();
				goto IL_00B2;
			case 2:
				goto IL_007C;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00BE;
				default:
					if (false)
					{
					}
					num = 4;
					continue;
				}
				break;
			case 4:
				goto IL_006B;
			case 5:
				if (true)
				{
				}
				num = 7;
				continue;
			case 6:
				goto IL_00BE;
			case 7:
				num2 = A_3.ᜀ();
				goto IL_00B2;
			}
			if (A_1 != ErrorBarDirection.X)
			{
				num = 5;
				continue;
			}
			num = 0;
			continue;
			IL_00BE:
			if (A_1 != ErrorBarDirection.Y)
			{
				num = 3;
				continue;
			}
			num = 2;
			continue;
			IL_00B2:
			num3 = num2;
			num = 6;
		}
		IL_006B:
		float num4 = A_4.ᜀ();
		goto IL_00D2;
		IL_007C:
		num4 = A_2.ᜀ();
		IL_00D2:
		float num5 = num4;
		return A_0.ᜈ(num3, num5);
	}

	// Token: 0x060025E5 RID: 9701 RVA: 0x001D1A34 File Offset: 0x001D0A34
	private PointF ᜀ(spr\u2286 A_0, int A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 4;
			float num2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 10;
					continue;
				case 1:
					num = 9;
					continue;
				case 2:
					if (this.ᜀ() == Grouping.PercentStacked)
					{
						goto IL_0103;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_018F;
					default:
						if (false)
						{
						}
						num = 1;
						continue;
					}
					break;
				case 3:
				{
					spr\u1D59 spr_u1D;
					float num3;
					float num4;
					num2 += (spr_u1D.ᜄ().\u1733() ? (num3 - num4 * (float)(A_1 + 1)) : (num4 * (float)A_1));
					num = 8;
					continue;
				}
				case 5:
					goto IL_0091;
				case 6:
					goto IL_0101;
				case 7:
					goto IL_018F;
				case 8:
				{
					spr\u1D59 spr_u1D;
					if (spr_u1D.ᜈ() != BarDirection.Bar)
					{
						num = 7;
						continue;
					}
					goto IL_019E;
				}
				case 9:
				{
					if (this.ᜀ() == Grouping.Stacked)
					{
						num = 6;
						continue;
					}
					spr\u1D59 spr_u1D = (spr\u1D59)this.ᜀ;
					int count = spr_u1D.ᜎ().Count;
					float num4 = A_0.ᜀ(count, spr_u1D.ᜆ());
					float num3 = num4 * (float)count;
					num2 = (num4 - num3) / 2f;
					num = 3;
					continue;
				}
				case 10:
					if (this.ᜀ.ᜀ() != DmlChartType.Bar3DChart)
					{
						num = 5;
						continue;
					}
					goto IL_00A1;
				}
				if (this.ᜀ.ᜀ() != DmlChartType.BarChart)
				{
					num = 0;
					continue;
				}
				IL_00A1:
				num = 2;
			}
			IL_0091:
			if (true)
			{
			}
			return PointF.Empty;
			IL_0101:
			IL_0103:
			return PointF.Empty;
			IL_018F:
			return new PointF(num2, 0f);
			IL_019E:
			return new PointF(0f, -num2);
		}
		}
	}

	// Token: 0x060025E6 RID: 9702 RVA: 0x001D1BEC File Offset: 0x001D0BEC
	private static void ᜀ(spr\u2286 A_0, spr\u1DAD A_1, sprᝨ A_2, PointF A_3, sprᡯ A_4, sprᡯ A_5, sprᡯ A_6)
	{
		switch (0)
		{
		default:
		{
			spr\u1B70 spr_u1B;
			for (;;)
			{
				IL_002F:
				PointF pointF = spr\u23B4.ᜀ(A_0, A_1.ᜆ(), A_6, A_4, A_5);
				for (;;)
				{
					IL_0042:
					int num = 4;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							PointF[] array;
							bool flag;
							float num2;
							array[3] = (flag ? new PointF(pointF.X + num2 / 2f, pointF.Y) : new PointF(pointF.X, pointF.Y + num2 / 2f));
							spr_u1B = spr\u1B70.ᜀ(array, false);
							num = 5;
							continue;
						}
						case 1:
							goto IL_0096;
						case 2:
						{
							PointF[] array;
							bool flag;
							float num2;
							array[2] = (flag ? new PointF(pointF.X - num2 / 2f, pointF.Y) : new PointF(pointF.X, pointF.Y - num2 / 2f));
							num = 0;
							continue;
						}
						case 3:
							if (true)
							{
							}
							spr_u1B = spr\u1B70.ᜀ(A_3, pointF);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0042;
							default:
								if (false)
								{
								}
								num = 1;
								continue;
							}
							break;
						case 4:
						{
							if (A_1.ᜎ())
							{
								num = 3;
								continue;
							}
							bool flag = spr\u2109.ᜀ((double)(A_3.X - pointF.X));
							float num2 = A_2.ᜃ().ᜀ;
							PointF[] array = new PointF[4];
							array[0] = A_3;
							array[1] = pointF;
							num = 2;
							continue;
						}
						case 5:
							goto IL_01B0;
						}
						goto IL_002F;
					}
				}
			}
			IL_0096:
			IL_01B0:
			spr\u1806.ᜀ(spr_u1B, A_1.ᜃ(), A_2.ᜃ().ᜉ(), 0);
			A_2.ᜄ().ᜁ(spr_u1B);
			return;
		}
		}
	}

	// Token: 0x04001EFE RID: 7934
	private readonly spr\u1D9D ᜀ;
}
