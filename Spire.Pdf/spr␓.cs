using System;
using System.Drawing;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts.SimpleTypes;

// Token: 0x02000BAC RID: 2988
internal class spr\u2413
{
	// Token: 0x06005D8D RID: 23949 RVA: 0x004A8EF4 File Offset: 0x004A7EF4
	private spr\u2413(spr\u253D A_0, spr\u24A6 A_1, RectangleF A_2, sprᝨ A_3, RectangleF A_4, PointF A_5, PointF A_6, float A_7)
	{
		this.ᜂ = A_0;
		this.ᜃ = A_1;
		this.ᜇ = A_2;
		this.ᜁ = A_3;
		this.ᜅ = A_4;
		this.ᜄ = A_5;
		this.ᜆ = A_6;
		this.ᜀ = A_7;
	}

	// Token: 0x06005D8E RID: 23950 RVA: 0x004A8F44 File Offset: 0x004A7F44
	private float ᜄ()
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
		return 1.5f * this.ᜁ.ᜃ().ᜀ;
	}

	// Token: 0x06005D8F RID: 23951 RVA: 0x004A8F98 File Offset: 0x004A7F98
	internal void ᜅ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					this.ᜁ.ᜄ().ᜁ(this.ᜃ);
					break;
				}
				num = 0;
				continue;
			}
			if (true)
			{
			}
			if (this.ᜃ == null)
			{
				break;
			}
			num = 2;
		}
	}

	// Token: 0x06005D90 RID: 23952 RVA: 0x004A9024 File Offset: 0x004A8024
	internal static spr\u2413 ᜀ(int A_0, spr\u1F8A A_1, spr\u1D9D A_2, sprᝨ A_3, RectangleF A_4, PointF A_5, PointF A_6)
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
		return spr\u2413.ᜀ(A_2, A_1, A_0, A_3, A_4, A_5, A_6, 0f);
	}

	// Token: 0x06005D91 RID: 23953 RVA: 0x004A9074 File Offset: 0x004A8074
	internal static spr\u2413 ᜀ(int A_0, spr\u1F8A A_1, spr\u1D9D A_2, sprᝨ A_3, spr\u23EC A_4)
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
		RectangleF rectangleF = new RectangleF(A_4.ᜀ().X - A_4.ᜁ() / 2f, A_4.ᜀ().Y - A_4.ᜁ() / 2f, A_4.ᜁ(), A_4.ᜁ());
		return spr\u2413.ᜀ(A_2, A_1, A_0, A_3, rectangleF, A_4.ᜀ(), A_4.ᜀ(), 0f);
	}

	// Token: 0x06005D92 RID: 23954 RVA: 0x004A911C File Offset: 0x004A811C
	internal static spr\u2413 ᜀ(int A_0, spr\u1F8A A_1, spr\u1D9D A_2, sprᝨ A_3, RectangleF A_4, RectangleF A_5, float A_6, float A_7)
	{
		switch (0)
		{
		default:
		{
			PointF pointF;
			PointF pointF2;
			for (;;)
			{
				spr\u220E spr_u220E = new spr\u220E(A_4, (double)A_6, (double)(A_7 / 2f));
				pointF = spr_u220E.ᜆ();
				pointF2 = spr_u220E.ᜀ();
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (A_5.IsEmpty)
						{
							goto IL_00B9;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0086;
						default:
							if (false)
							{
							}
							num = 2;
							continue;
						}
						break;
					case 1:
						goto IL_00B7;
					case 2:
						goto IL_0086;
					}
					break;
					IL_0086:
					if (true)
					{
					}
					spr\u220E spr_u220E2 = new spr\u220E(A_5, (double)A_6, (double)(A_7 / 2f));
					pointF = spr_u220E2.ᜀ();
					num = 1;
				}
			}
			IL_00B7:
			IL_00B9:
			return spr\u2413.ᜀ(A_2, A_1, A_0, A_3, A_4, pointF, pointF2, A_6 + A_7 / 2f);
		}
		}
	}

	// Token: 0x06005D93 RID: 23955 RVA: 0x004A91FC File Offset: 0x004A81FC
	internal static spr\u2413[] ᜀ(spr\u1F8A A_0, spr\u1D9D A_1, sprᝨ A_2, PointF[] A_3)
	{
		switch (0)
		{
		default:
		{
			spr\u2413[] array;
			for (;;)
			{
				array = new spr\u2413[A_3.Length];
				int num = 0;
				int num2 = 0;
				int num3 = 6;
				for (;;)
				{
					sprᡯ sprᡯ;
					sprᡯ sprᡯ2;
					switch (num3)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_011D;
						default:
							if (false)
							{
							}
							if (sprᡯ != null)
							{
								num3 = 2;
								continue;
							}
							goto IL_0060;
						}
						break;
					case 1:
						if (true)
						{
						}
						goto IL_0111;
					case 2:
						num3 = 5;
						continue;
					case 3:
						goto IL_0060;
					case 4:
						goto IL_011D;
					case 5:
						if (sprᡯ2 != null)
						{
							num3 = 8;
							continue;
						}
						goto IL_0060;
					case 6:
						goto IL_0111;
					case 7:
						return array;
					case 8:
						array[num] = spr\u2413.ᜀ(A_1, A_0, num2, A_2, RectangleF.Empty, A_3[num], A_3[num], 0f);
						num++;
						num3 = 3;
						continue;
					}
					break;
					IL_0060:
					num2++;
					num3 = 1;
					continue;
					IL_011D:
					if (num2 >= A_0.ᜉ())
					{
						num3 = 7;
						continue;
					}
					sprᡯ = A_0.ᜎ().ᜀ(num2);
					sprᡯ2 = A_0.ᜌ().ᜀ(num2);
					num3 = 0;
					continue;
					IL_0111:
					num3 = 4;
				}
			}
			return array;
		}
		}
	}

	// Token: 0x06005D94 RID: 23956 RVA: 0x004A9364 File Offset: 0x004A8364
	private static spr\u2413 ᜀ(spr\u1D9D A_0, spr\u1F8A A_1, int A_2, sprᝨ A_3, RectangleF A_4, PointF A_5, PointF A_6, float A_7)
	{
		switch (0)
		{
		default:
		{
			spr\u253D spr_u253D;
			spr\u24A6 spr_u24A2;
			RectangleF rectangleF2;
			for (;;)
			{
				IL_0033:
				spr_u253D = spr\u2413.ᜀ(A_0, A_1, A_2);
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_018E;
					case 1:
					{
						spr\u24A6 spr_u24A = spr\u2413.ᜀ(A_0, A_1, A_2, A_3);
						spr\u197E spr_u197E = new spr\u197E();
						RectangleF rectangleF = spr_u197E.ᜀ(spr_u24A);
						sprᨏ sprᨏ;
						sprᨏ.ᜀ().ᜀ().ᜀ(rectangleF.Right + A_3.ᜃ().ᜀ, 0f);
						spr_u24A2.ᜁ(spr_u24A);
						spr_u24A.ᜀ(new spr\u25FD());
						spr_u24A.ᜀ().ᜀ(0f, rectangleF2.Y + (rectangleF2.Height - rectangleF.Height));
						rectangleF2 = spr_u197E.ᜀ(spr_u24A2);
						num = 0;
						continue;
					}
					case 2:
						goto IL_00D9;
					case 3:
					{
						if (spr_u253D.ᜂ())
						{
							num = 2;
							continue;
						}
						spr_u24A2 = new spr\u24A6();
						spr_u24A2.ᜀ(new spr\u25FD());
						sprᨏ sprᨏ = spr\u2413.ᜀ(spr_u253D, A_3);
						spr_u24A2.ᜁ(sprᨏ.ᜀ());
						rectangleF2 = sprᨏ.ᜁ();
						num = 6;
						continue;
					}
					case 4:
						num = 3;
						continue;
					case 5:
						if (spr_u253D != null)
						{
							if (true)
							{
							}
							num = 4;
							continue;
						}
						goto IL_00AD;
					case 6:
						if (spr_u253D.ᜆ())
						{
							num = 1;
							continue;
						}
						goto IL_0190;
					}
					goto IL_0033;
				}
				IL_00D9:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_00EF;
				}
			}
			IL_00AD:
			return null;
			IL_00EF:
			if (false)
			{
			}
			goto IL_00AD;
			IL_018E:
			IL_0190:
			spr\u2413 spr_u = new spr\u2413(spr_u253D, spr_u24A2, rectangleF2, A_3, A_4, A_5, A_6, A_7);
			spr_u.ᜁ(A_0);
			return spr_u;
		}
		}
	}

	// Token: 0x06005D95 RID: 23957 RVA: 0x004A9520 File Offset: 0x004A8520
	private static spr\u253D ᜀ(spr\u1D9D A_0, spr\u1F8A A_1, int A_2)
	{
		spr\u253D spr_u253D;
		for (;;)
		{
			spr_u253D = null;
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_0.ᜐ() != null)
					{
						num = 8;
						continue;
					}
					goto IL_0071;
				case 1:
					if (spr_u253D != null)
					{
						num = 6;
						continue;
					}
					return spr_u253D;
				case 2:
					if (true)
					{
					}
					goto IL_0071;
				case 3:
					if (A_1.ᜋ() != null)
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
							num = 7;
							continue;
						}
					}
					num = 0;
					continue;
				case 4:
					return spr_u253D;
				case 5:
					goto IL_0071;
				case 6:
					spr_u253D.ᜁ(A_1);
					num = 4;
					continue;
				case 7:
					spr_u253D = A_1.ᜋ().ᜀ(A_2);
					num = 5;
					continue;
				case 8:
					spr_u253D = A_0.ᜐ().ᜀ(A_2);
					num = 2;
					continue;
				}
				break;
				IL_0071:
				num = 1;
			}
		}
		return spr_u253D;
	}

	// Token: 0x06005D96 RID: 23958 RVA: 0x004A9628 File Offset: 0x004A8628
	private static sprᨏ ᜀ(spr\u253D A_0, sprᝨ A_1)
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
		return sprᨏ.ᜀ(A_0.ᜊ(), A_0.ᜁ(), A_0.ᜉ(), A_1.ᜃ().ᜑ().ᜀ(), A_1.ᜆ(), A_1, A_1.ᜃ().ᜍ(), true);
	}

	// Token: 0x06005D97 RID: 23959 RVA: 0x004A96A0 File Offset: 0x004A86A0
	private static spr\u24A6 ᜀ(spr\u1D9D A_0, spr\u1F8A A_1, int A_2, sprᝨ A_3)
	{
		switch (0)
		{
		default:
		{
			int num = 8;
			spr\u18AD spr_u18AD2;
			float num2;
			RectangleF rectangleF;
			for (;;)
			{
				IL_0019:
				spr\u18AD spr_u18AD;
				bool flag;
				DmlChartType dmlChartType;
				bool flag2;
				switch (num)
				{
				case 0:
					num = 3;
					continue;
				case 1:
					goto IL_0203;
				case 2:
					spr_u18AD = A_1.ᜅ().ᜀ(A_2);
					goto IL_014C;
				case 3:
					spr_u18AD = A_1.ᜈ();
					goto IL_014C;
				case 4:
					num = 9;
					continue;
				case 5:
					flag = false;
					goto IL_00DD;
				case 6:
					if (true)
					{
					}
					switch (dmlChartType)
					{
					case DmlChartType.AreaChart:
					case DmlChartType.Area3DChart:
					case DmlChartType.BarChart:
					case DmlChartType.Bar3DChart:
					case DmlChartType.SurfaceChart:
					case DmlChartType.Surface3DChart:
						goto IL_0205;
					case DmlChartType.LineChart:
					case DmlChartType.Line3DChart:
					case DmlChartType.RadarChart:
					case DmlChartType.ScatterChart:
						goto IL_00FB;
					case DmlChartType.StockChart:
						goto IL_0086;
					case DmlChartType.PieChart:
					case DmlChartType.Pie3DChart:
					case DmlChartType.DoughnutChart:
					case DmlChartType.OfPieChart:
						goto IL_00BF;
					case DmlChartType.BubbleChart:
						goto IL_01E3;
					default:
						num = 7;
						continue;
					}
					break;
				case 7:
					num = 1;
					continue;
				case 9:
					flag = A_0.ᜎ().Count == 1;
					goto IL_00DD;
				case 10:
					if (!flag2)
					{
						num = 0;
						continue;
					}
					num = 2;
					continue;
				}
				while (A_0.\u1713().ᜀ().Count == 1)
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
						num = 4;
						goto IL_0019;
					}
				}
				num = 5;
				continue;
				IL_00DD:
				flag2 = flag;
				num = 10;
				continue;
				IL_014C:
				spr_u18AD2 = spr_u18AD;
				num2 = A_3.ᜃ().ᜀ * 1.2f;
				rectangleF = new RectangleF(0f, 0f, num2, num2);
				dmlChartType = A_0.ᜀ();
				num = 6;
			}
			IL_0086:
			return spr\u24E4.ᜀ(A_2, spr_u18AD2, PointF.Empty, A_3);
			IL_00BF:
			return spr\u24E4.ᜁ(A_2, spr_u18AD2, rectangleF, A_3);
			IL_00FB:
			return spr\u24E4.ᜀ(true, true, A_1.ᜊ(), spr_u18AD2, PointF.Empty, new PointF(num2 * 3f, 0f), new PointF(num2 * 1.5f, 0f), A_3);
			IL_01E3:
			return spr\u24E4.ᜀ(A_2, spr_u18AD2, rectangleF, A_3);
			IL_0203:
			IL_0205:
			return spr\u24E4.ᜁ(A_1.ᜊ(), spr_u18AD2, rectangleF, A_3);
		}
		}
	}

	// Token: 0x06005D98 RID: 23960 RVA: 0x004A98C0 File Offset: 0x004A88C0
	private void ᜁ(spr\u1D9D A_0)
	{
		int num = 0;
		for (;;)
		{
			DmlChartType dmlChartType;
			switch (num)
			{
			case 0:
				if (true)
				{
				}
				break;
			case 1:
				return;
			case 2:
				switch (dmlChartType)
				{
				case DmlChartType.AreaChart:
				case DmlChartType.Area3DChart:
					this.ᜀ(DataLabelPosition.Center);
					num = 4;
					continue;
				case DmlChartType.LineChart:
				case DmlChartType.Line3DChart:
				case DmlChartType.StockChart:
				case DmlChartType.RadarChart:
				case DmlChartType.ScatterChart:
					goto IL_0077;
				case DmlChartType.PieChart:
				case DmlChartType.Pie3DChart:
				case DmlChartType.DoughnutChart:
				case DmlChartType.OfPieChart:
					goto IL_0152;
				case DmlChartType.BarChart:
				case DmlChartType.Bar3DChart:
					goto IL_015A;
				case DmlChartType.SurfaceChart:
				case DmlChartType.Surface3DChart:
					return;
				case DmlChartType.BubbleChart:
					goto IL_0070;
				default:
					num = 1;
					continue;
				}
				break;
			case 3:
				goto IL_014D;
			case 4:
				goto IL_00F6;
			case 5:
			{
				RectangleF rectangleF = spr\u1806.ᜀ(new RectangleF(PointF.Empty, this.ᜁ.ᜂ()), this.ᜂ.ᜌ(), this.ᜁ);
				this.ᜃ.ᜀ().ᜀ(rectangleF.X, rectangleF.Y);
				num = 3;
				continue;
			}
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_014D:
				break;
			default:
				if (false)
				{
				}
				if (this.ᜂ.ᜌ() != null)
				{
					num = 5;
					continue;
				}
				break;
			}
			dmlChartType = A_0.ᜀ();
			num = 2;
		}
		IL_0070:
		this.ᜃ();
		return;
		IL_0077:
		this.ᜀ(DataLabelPosition.Right);
		return;
		IL_00F6:
		return;
		IL_0152:
		this.ᜀ(A_0);
		return;
		IL_015A:
		this.ᜀ((spr\u1D59)A_0);
	}

	// Token: 0x06005D99 RID: 23961 RVA: 0x004A9A38 File Offset: 0x004A8A38
	private void ᜀ(DataLabelPosition A_0)
	{
		int num = 2;
		for (;;)
		{
			DataLabelPosition dataLabelPosition;
			DataLabelPosition dataLabelPosition2;
			switch (num)
			{
			case 0:
				goto IL_0079;
			case 1:
				num = 3;
				continue;
			case 3:
				dataLabelPosition = this.ᜂ.ᜄ();
				goto IL_00D9;
			case 4:
				switch (dataLabelPosition2)
				{
				case DataLabelPosition.Bottom:
					goto IL_00BE;
				case DataLabelPosition.BestFit:
				case DataLabelPosition.InsideBase:
				case DataLabelPosition.InsideEnd:
				case DataLabelPosition.OutsideEnd:
				case DataLabelPosition.Right:
					goto IL_0120;
				case DataLabelPosition.Center:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0079;
					default:
						goto IL_0092;
					}
					break;
				case DataLabelPosition.Left:
					goto IL_005B;
				case DataLabelPosition.Top:
					goto IL_004D;
				default:
					num = 5;
					continue;
				}
				break;
			case 5:
				num = 6;
				continue;
			case 6:
				goto IL_00D7;
			}
			if (this.ᜂ.ᜄ() != DataLabelPosition.Default)
			{
				num = 1;
				continue;
			}
			num = 0;
			continue;
			IL_00D9:
			DataLabelPosition dataLabelPosition3 = dataLabelPosition;
			dataLabelPosition2 = dataLabelPosition3;
			num = 4;
			continue;
			IL_0079:
			dataLabelPosition = A_0;
			goto IL_00D9;
		}
		IL_004D:
		this.ᜀ(this.ᜄ, spr\u2413.DataLabelRenderPosition.Top);
		return;
		IL_005B:
		if (true)
		{
		}
		this.ᜀ(this.ᜄ, spr\u2413.DataLabelRenderPosition.Left);
		return;
		IL_0092:
		if (false)
		{
		}
		this.ᜀ(this.ᜄ, spr\u2413.DataLabelRenderPosition.Center);
		return;
		IL_00BE:
		this.ᜀ(this.ᜄ, spr\u2413.DataLabelRenderPosition.Bottom);
		return;
		IL_00D7:
		IL_0120:
		this.ᜀ(this.ᜄ, spr\u2413.DataLabelRenderPosition.Right);
	}

	// Token: 0x06005D9A RID: 23962 RVA: 0x004A9B74 File Offset: 0x004A8B74
	private void ᜀ(spr\u1D59 A_0)
	{
		switch (0)
		{
		default:
		{
			PointF pointF;
			spr\u2413.DataLabelRenderPosition dataLabelRenderPosition4;
			for (;;)
			{
				bool flag = A_0.ᜈ() == BarDirection.Column;
				DataLabelPosition dataLabelPosition = this.ᜂ.ᜄ();
				int num = 17;
				for (;;)
				{
					spr\u2413.DataLabelRenderPosition dataLabelRenderPosition;
					spr\u2413.DataLabelRenderPosition dataLabelRenderPosition2;
					spr\u2413.DataLabelRenderPosition dataLabelRenderPosition3;
					switch (num)
					{
					case 0:
						goto IL_01F4;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01F4;
						default:
							if (false)
							{
							}
							num = 19;
							continue;
						}
						break;
					case 2:
						dataLabelRenderPosition = spr\u2413.DataLabelRenderPosition.Top;
						goto IL_044C;
					case 3:
						dataLabelRenderPosition2 = spr\u2413.DataLabelRenderPosition.Right;
						goto IL_02E2;
					case 4:
						goto IL_0467;
					case 5:
						dataLabelRenderPosition3 = spr\u2413.DataLabelRenderPosition.Left;
						goto IL_0212;
					case 6:
						if (!flag)
						{
							num = 22;
							continue;
						}
						num = 2;
						continue;
					case 7:
						if (!flag)
						{
							num = 0;
							continue;
						}
						num = 21;
						continue;
					case 8:
						if (!flag)
						{
							num = 16;
							continue;
						}
						num = 9;
						continue;
					case 9:
						dataLabelRenderPosition2 = spr\u2413.DataLabelRenderPosition.Top;
						goto IL_02E2;
					case 10:
						goto IL_0348;
					case 11:
						pointF = new PointF(flag ? (this.ᜅ.X + this.ᜅ.Width / 2f) : this.ᜆ.X, flag ? this.ᜆ.Y : (this.ᜅ.Y + this.ᜅ.Height / 2f));
						num = 6;
						continue;
					case 12:
						if (A_0.ᜇ() == Grouping.Stacked)
						{
							num = 10;
							continue;
						}
						num = 11;
						continue;
					case 13:
						pointF = new PointF(flag ? (this.ᜅ.X + this.ᜅ.Width / 2f) : this.ᜄ.X, flag ? this.ᜄ.Y : (this.ᜅ.Y + this.ᜅ.Height / 2f));
						num = 8;
						continue;
					case 14:
						dataLabelRenderPosition = spr\u2413.DataLabelRenderPosition.Right;
						goto IL_044C;
					case 15:
						goto IL_02FD;
					case 16:
						num = 3;
						continue;
					case 17:
						switch (dataLabelPosition)
						{
						case DataLabelPosition.Center:
							pointF = new PointF(this.ᜅ.X + this.ᜅ.Width / 2f, this.ᜅ.Y + this.ᜅ.Height / 2f);
							dataLabelRenderPosition4 = spr\u2413.DataLabelRenderPosition.Center;
							num = 25;
							continue;
						case DataLabelPosition.InsideBase:
							num = 13;
							continue;
						case DataLabelPosition.InsideEnd:
							num = 24;
							continue;
						case DataLabelPosition.Left:
						case DataLabelPosition.OutsideEnd:
							goto IL_0302;
						default:
							num = 1;
							continue;
						}
						break;
					case 18:
						num = 12;
						continue;
					case 19:
						goto IL_0302;
					case 20:
						if (A_0.ᜇ() != Grouping.PercentStacked)
						{
							num = 18;
							continue;
						}
						goto IL_0348;
					case 21:
						dataLabelRenderPosition3 = spr\u2413.DataLabelRenderPosition.Bottom;
						goto IL_0212;
					case 22:
						num = 14;
						continue;
					case 23:
						goto IL_0397;
					case 24:
						pointF = new PointF(flag ? (this.ᜅ.X + this.ᜅ.Width / 2f) : this.ᜆ.X, flag ? this.ᜆ.Y : (this.ᜅ.Y + this.ᜅ.Height / 2f));
						if (true)
						{
						}
						num = 7;
						continue;
					case 25:
						goto IL_014B;
					case 26:
						goto IL_022D;
					}
					break;
					IL_01F4:
					num = 5;
					continue;
					IL_0212:
					dataLabelRenderPosition4 = dataLabelRenderPosition3;
					dataLabelRenderPosition4 = spr\u2413.ᜀ(this.ᜅ, flag, dataLabelRenderPosition4);
					num = 26;
					continue;
					IL_02E2:
					dataLabelRenderPosition4 = dataLabelRenderPosition2;
					dataLabelRenderPosition4 = spr\u2413.ᜀ(this.ᜅ, flag, dataLabelRenderPosition4);
					num = 15;
					continue;
					IL_0302:
					num = 20;
					continue;
					IL_0348:
					pointF = new PointF(this.ᜅ.X + this.ᜅ.Width / 2f, this.ᜅ.Y + this.ᜅ.Height / 2f);
					dataLabelRenderPosition4 = spr\u2413.DataLabelRenderPosition.Center;
					num = 23;
					continue;
					IL_044C:
					dataLabelRenderPosition4 = dataLabelRenderPosition;
					dataLabelRenderPosition4 = spr\u2413.ᜀ(this.ᜅ, flag, dataLabelRenderPosition4);
					num = 4;
				}
			}
			IL_014B:
			IL_022D:
			IL_02FD:
			IL_0397:
			IL_0467:
			this.ᜀ(pointF, dataLabelRenderPosition4);
			return;
		}
		}
	}

	// Token: 0x06005D9B RID: 23963 RVA: 0x004A9FF4 File Offset: 0x004A8FF4
	private static spr\u2413.DataLabelRenderPosition ᜀ(RectangleF A_0, bool A_1, spr\u2413.DataLabelRenderPosition A_2)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0077;
				default:
					if (false)
					{
					}
					num = 6;
					continue;
				}
				break;
			case 2:
				num = 5;
				continue;
			case 3:
				goto IL_0096;
			case 4:
				if (!A_1)
				{
					if (true)
					{
					}
					num = 1;
					continue;
				}
				return A_2;
			case 5:
				goto IL_0077;
			case 6:
				if (A_0.Width < 0f)
				{
					num = 3;
					continue;
				}
				return A_2;
			case 7:
				switch (A_2)
				{
				case spr\u2413.DataLabelRenderPosition.Center:
					return A_2;
				case spr\u2413.DataLabelRenderPosition.Left:
					return spr\u2413.DataLabelRenderPosition.Right;
				case spr\u2413.DataLabelRenderPosition.Right:
					return spr\u2413.DataLabelRenderPosition.Left;
				case spr\u2413.DataLabelRenderPosition.Top:
					return spr\u2413.DataLabelRenderPosition.Bottom;
				case spr\u2413.DataLabelRenderPosition.Bottom:
					return spr\u2413.DataLabelRenderPosition.Top;
				default:
					num = 10;
					continue;
				}
				break;
			case 8:
				goto IL_004D;
			case 9:
				goto IL_0117;
			case 10:
				num = 9;
				continue;
			}
			if (A_1)
			{
				num = 2;
				continue;
			}
			IL_004D:
			num = 4;
			continue;
			IL_0077:
			if (A_0.Height >= 0f)
			{
				num = 8;
				continue;
			}
			IL_0096:
			num = 7;
		}
		return spr\u2413.DataLabelRenderPosition.Bottom;
		IL_0117:
		return A_2;
	}

	// Token: 0x06005D9C RID: 23964 RVA: 0x004AA128 File Offset: 0x004A9128
	private void ᜃ()
	{
		PointF pointF;
		spr\u2413.DataLabelRenderPosition dataLabelRenderPosition;
		for (;;)
		{
			DataLabelPosition dataLabelPosition = this.ᜂ.ᜄ();
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_010F;
				case 1:
					goto IL_00F2;
				case 2:
					goto IL_00B1;
				case 3:
					switch (dataLabelPosition)
					{
					case DataLabelPosition.Bottom:
						pointF = new PointF(this.ᜅ.X + this.ᜅ.Width / 2f, this.ᜅ.Bottom);
						dataLabelRenderPosition = spr\u2413.DataLabelRenderPosition.Bottom;
						num = 2;
						continue;
					case DataLabelPosition.BestFit:
					case DataLabelPosition.Center:
					case DataLabelPosition.InsideBase:
					case DataLabelPosition.InsideEnd:
					case DataLabelPosition.OutsideEnd:
						goto IL_010F;
					case DataLabelPosition.Left:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00FF;
						default:
							if (false)
							{
							}
							pointF = new PointF(this.ᜅ.X, this.ᜅ.Y + this.ᜅ.Height / 2f);
							dataLabelRenderPosition = spr\u2413.DataLabelRenderPosition.Left;
							num = 7;
							continue;
						}
						break;
					case DataLabelPosition.Right:
						pointF = new PointF(this.ᜅ.Right, this.ᜅ.Y + this.ᜅ.Height / 2f);
						dataLabelRenderPosition = spr\u2413.DataLabelRenderPosition.Right;
						num = 1;
						continue;
					case DataLabelPosition.Top:
						pointF = new PointF(this.ᜅ.X + this.ᜅ.Width / 2f, this.ᜅ.Y);
						dataLabelRenderPosition = spr\u2413.DataLabelRenderPosition.Top;
						num = 6;
						continue;
					default:
						num = 4;
						continue;
					}
					break;
				case 4:
					goto IL_00FF;
				case 5:
					goto IL_015D;
				case 6:
					goto IL_01FB;
				case 7:
					goto IL_01BA;
				}
				break;
				IL_00FF:
				num = 0;
				continue;
				IL_010F:
				pointF = new PointF(this.ᜅ.X + this.ᜅ.Width / 2f, this.ᜅ.Y + this.ᜅ.Height / 2f);
				dataLabelRenderPosition = spr\u2413.DataLabelRenderPosition.Center;
				num = 5;
			}
		}
		IL_00B1:
		goto IL_0207;
		IL_00F2:
		if (true)
		{
		}
		IL_015D:
		IL_01BA:
		IL_01FB:
		IL_0207:
		this.ᜀ(pointF, dataLabelRenderPosition);
	}

	// Token: 0x06005D9D RID: 23965 RVA: 0x004AA344 File Offset: 0x004A9344
	private void ᜀ(spr\u1D9D A_0)
	{
		switch (0)
		{
		default:
		{
			PointF pointF2;
			for (;;)
			{
				if (true)
				{
				}
				bool flag = A_0.ᜀ() == DmlChartType.DoughnutChart;
				int num = 7;
				for (;;)
				{
					DataLabelPosition dataLabelPosition;
					PointF pointF;
					DataLabelPosition dataLabelPosition2;
					switch (num)
					{
					case 0:
						dataLabelPosition = this.ᜂ.ᜄ();
						goto IL_016B;
					case 1:
						pointF = this.ᜂ();
						goto IL_0141;
					case 2:
						goto IL_0129;
					case 3:
						switch (dataLabelPosition2)
						{
						case DataLabelPosition.BestFit:
						case DataLabelPosition.InsideBase:
						case DataLabelPosition.Left:
							goto IL_0129;
						case DataLabelPosition.Center:
							pointF2 = this.ᜂ();
							num = 4;
							continue;
						case DataLabelPosition.InsideEnd:
							pointF2 = this.ᜁ();
							num = 9;
							continue;
						case DataLabelPosition.OutsideEnd:
							pointF2 = this.ᜀ();
							num = 15;
							continue;
						default:
							num = 11;
							continue;
						}
						break;
					case 4:
						goto IL_0166;
					case 5:
						num = 12;
						continue;
					case 6:
						goto IL_014E;
					case 7:
						if (this.ᜂ.ᜌ() == null)
						{
							num = 5;
							continue;
						}
						num = 10;
						continue;
					case 8:
						num = 14;
						continue;
					case 9:
						goto IL_01DC;
					case 10:
						if (!flag)
						{
							num = 8;
							continue;
						}
						num = 1;
						continue;
					case 11:
						num = 2;
						continue;
					case 12:
						if (!flag)
						{
							num = 13;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0110;
						default:
							if (false)
							{
							}
							num = 17;
							continue;
						}
						break;
					case 13:
						goto IL_0110;
					case 14:
						pointF = this.ᜀ();
						goto IL_0141;
					case 15:
						goto IL_00CC;
					case 16:
						goto IL_013C;
					case 17:
						dataLabelPosition = DataLabelPosition.Center;
						goto IL_016B;
					}
					break;
					IL_0110:
					num = 0;
					continue;
					IL_0129:
					pointF2 = this.ᜁ();
					num = 16;
					continue;
					IL_0141:
					pointF2 = pointF;
					num = 6;
					continue;
					IL_016B:
					DataLabelPosition dataLabelPosition3 = dataLabelPosition;
					dataLabelPosition2 = dataLabelPosition3;
					num = 3;
				}
			}
			IL_00CC:
			IL_013C:
			IL_014E:
			IL_0166:
			IL_01DC:
			this.ᜀ(pointF2, spr\u2413.DataLabelRenderPosition.Center);
			return;
		}
		}
	}

	// Token: 0x06005D9E RID: 23966 RVA: 0x004AA56C File Offset: 0x004A956C
	private PointF ᜂ()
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
		return new PointF((this.ᜄ.X + this.ᜆ.X) / 2f, (this.ᜄ.Y + this.ᜆ.Y) / 2f);
	}

	// Token: 0x06005D9F RID: 23967 RVA: 0x004AA5E8 File Offset: 0x004A95E8
	private PointF ᜁ()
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
		RectangleF rectangleF = new RectangleF(this.ᜅ.X + this.ᜇ.Width / 2f, this.ᜅ.Y + this.ᜇ.Height / 2f, this.ᜅ.Width - this.ᜇ.Width, this.ᜅ.Height - this.ᜇ.Height);
		spr\u220E spr_u220E = new spr\u220E(rectangleF, 0.0, (double)this.ᜀ);
		return spr_u220E.ᜀ();
	}

	// Token: 0x06005DA0 RID: 23968 RVA: 0x004AA6B0 File Offset: 0x004A96B0
	private PointF ᜀ()
	{
		switch (0)
		{
		default:
		{
			PointF pointF;
			float num2;
			float num3;
			for (;;)
			{
				RectangleF rectangleF = new RectangleF(this.ᜅ.X - this.ᜄ(), this.ᜅ.Y - this.ᜄ(), this.ᜅ.Width + 2f * this.ᜄ(), this.ᜅ.Height + 2f * this.ᜄ());
				spr\u220E spr_u220E = new spr\u220E(rectangleF, 0.0, (double)this.ᜀ);
				pointF = spr_u220E.ᜀ();
				float num = this.ᜀ + 90f;
				num2 = 0f;
				num3 = 0f;
				int num4 = 11;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						if (num >= 90f)
						{
							num4 = 9;
							continue;
						}
						goto IL_013A;
					case 1:
						if (num > 90f)
						{
							goto IL_029F;
						}
						goto IL_033E;
					case 2:
						if (num <= 360f)
						{
							num4 = 18;
							continue;
						}
						goto IL_0288;
					case 3:
						num4 = 2;
						continue;
					case 4:
						num2 = -this.ᜇ.Width / 2f;
						num4 = 13;
						continue;
					case 5:
						goto IL_023E;
					case 6:
						goto IL_015A;
					case 7:
						if (num > 270f)
						{
							num4 = 3;
							continue;
						}
						goto IL_0288;
					case 8:
						num4 = 23;
						continue;
					case 9:
						goto IL_02B0;
					case 10:
						goto IL_0239;
					case 11:
						if (num > 0f)
						{
							num4 = 17;
							continue;
						}
						goto IL_0184;
					case 12:
						if (num >= 0f)
						{
							num4 = 22;
							continue;
						}
						goto IL_02B0;
					case 13:
						goto IL_023E;
					case 14:
						if (num < 180f)
						{
							num4 = 20;
							continue;
						}
						goto IL_0184;
					case 15:
						num4 = 16;
						continue;
					case 16:
						if (num < 270f)
						{
							num4 = 21;
							continue;
						}
						goto IL_033E;
					case 17:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_029F;
						default:
							if (false)
							{
							}
							num4 = 14;
							continue;
						}
						break;
					case 18:
						goto IL_013A;
					case 19:
						if (num > 180f)
						{
							num4 = 8;
							continue;
						}
						goto IL_023E;
					case 20:
						num2 = this.ᜇ.Width / 2f;
						num4 = 5;
						continue;
					case 21:
						num3 = this.ᜇ.Height / 2f;
						num4 = 10;
						continue;
					case 22:
						num4 = 0;
						continue;
					case 23:
						if (num < 360f)
						{
							num4 = 4;
							continue;
						}
						goto IL_023E;
					}
					break;
					IL_013A:
					num3 = -this.ᜇ.Height / 2f;
					num4 = 6;
					continue;
					IL_0184:
					num4 = 19;
					continue;
					IL_023E:
					num4 = 12;
					continue;
					IL_0288:
					num4 = 1;
					continue;
					IL_029F:
					num4 = 15;
					continue;
					IL_02B0:
					num4 = 7;
				}
			}
			IL_015A:
			IL_0239:
			IL_033E:
			if (true)
			{
			}
			return new PointF(pointF.X + num2, pointF.Y + num3);
		}
		}
	}

	// Token: 0x06005DA1 RID: 23969 RVA: 0x004AAA1C File Offset: 0x004A9A1C
	private void ᜀ(PointF A_0, spr\u2413.DataLabelRenderPosition A_1)
	{
		for (;;)
		{
			this.ᜃ.ᜀ().ᜀ(A_0.X, A_0.Y - this.ᜇ.Y / 2f);
			switch (A_1)
			{
			case spr\u2413.DataLabelRenderPosition.Center:
				goto IL_00F6;
			case spr\u2413.DataLabelRenderPosition.Left:
				goto IL_0089;
			case spr\u2413.DataLabelRenderPosition.Right:
				goto IL_0060;
			case spr\u2413.DataLabelRenderPosition.Top:
				goto IL_00C0;
			case spr\u2413.DataLabelRenderPosition.Bottom:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_0141;
				}
				break;
			}
			break;
		}
		if (true)
		{
		}
		return;
		IL_0060:
		this.ᜃ.ᜀ().ᜀ(this.ᜄ(), -this.ᜇ.Height / 2f);
		return;
		IL_0089:
		this.ᜃ.ᜀ().ᜀ(-(this.ᜇ.Width + this.ᜄ()), -this.ᜇ.Height / 2f);
		return;
		IL_00C0:
		this.ᜃ.ᜀ().ᜀ(-this.ᜇ.Width / 2f, -(this.ᜇ.Height + this.ᜄ()));
		return;
		IL_00F6:
		this.ᜃ.ᜀ().ᜀ(-this.ᜇ.Width / 2f, -this.ᜇ.Height / 2f);
		return;
		IL_0141:
		if (false)
		{
		}
		this.ᜃ.ᜀ().ᜀ(-this.ᜇ.Width / 2f, this.ᜄ());
	}

	// Token: 0x04004035 RID: 16437
	private readonly float ᜀ;

	// Token: 0x04004036 RID: 16438
	private readonly sprᝨ ᜁ;

	// Token: 0x04004037 RID: 16439
	private readonly spr\u253D ᜂ;

	// Token: 0x04004038 RID: 16440
	private readonly spr\u24A6 ᜃ;

	// Token: 0x04004039 RID: 16441
	private PointF ᜄ;

	// Token: 0x0400403A RID: 16442
	private RectangleF ᜅ;

	// Token: 0x0400403B RID: 16443
	private PointF ᜆ;

	// Token: 0x0400403C RID: 16444
	private RectangleF ᜇ;

	// Token: 0x02000BAD RID: 2989
	private enum DataLabelRenderPosition
	{
		// Token: 0x0400403E RID: 16446
		Center,
		// Token: 0x0400403F RID: 16447
		Left,
		// Token: 0x04004040 RID: 16448
		Right,
		// Token: 0x04004041 RID: 16449
		Top,
		// Token: 0x04004042 RID: 16450
		Bottom
	}
}
