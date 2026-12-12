using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts;

// Token: 0x0200044D RID: 1101
internal class spr\u2268
{
	// Token: 0x06001BEA RID: 7146 RVA: 0x00157BC8 File Offset: 0x00156BC8
	private spr\u2268()
	{
	}

	// Token: 0x06001BEB RID: 7147 RVA: 0x00157BDC File Offset: 0x00156BDC
	internal static spr\u2289 ᜀ(spr\u1D9D A_0)
	{
		int num = 10;
		for (;;)
		{
			IL_001D:
			DmlChartType dmlChartType = A_0.ᜀ();
			for (;;)
			{
				IL_0024:
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch (dmlChartType)
						{
						case DmlChartType.AreaChart:
						case DmlChartType.Area3DChart:
							goto IL_00F2;
						case DmlChartType.LineChart:
						case DmlChartType.Line3DChart:
							goto IL_00B1;
						case DmlChartType.StockChart:
							goto IL_00A3;
						case DmlChartType.RadarChart:
							goto IL_00B8;
						case DmlChartType.ScatterChart:
							goto IL_00D6;
						case DmlChartType.PieChart:
						case DmlChartType.Pie3DChart:
						case DmlChartType.DoughnutChart:
						case DmlChartType.OfPieChart:
							goto IL_00E4;
						case DmlChartType.BarChart:
						case DmlChartType.Bar3DChart:
							goto IL_00AA;
						case DmlChartType.SurfaceChart:
						case DmlChartType.Surface3DChart:
							goto IL_00DD;
						case DmlChartType.BubbleChart:
							goto IL_00EB;
						default:
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0024;
							default:
								if (false)
								{
								}
								num2 = 1;
								continue;
							}
							break;
						}
						break;
					case 1:
						num2 = 2;
						continue;
					case 2:
						goto IL_00CA;
					}
					goto IL_001D;
				}
			}
		}
		IL_00A3:
		return new spr\u1C79(A_0);
		IL_00AA:
		return new spr\u217A(A_0);
		IL_00B1:
		return new sprί(A_0);
		IL_00B8:
		return new sprᦏ(A_0);
		IL_00CA:
		throw new ArgumentException(PdfNamedAction.b("\udd87\ue489\ue98b\uf68d\ue08f\uf791\uf793\ue295ﶗﺙ벛ﶝ좟쎡횣튥袧\udea9햫\udead햯鲱", num));
		IL_00D6:
		return new spr\u1F98(A_0);
		IL_00DD:
		return new spr\u175D(A_0);
		IL_00E4:
		return new spr\u1FEF(A_0);
		IL_00EB:
		return new spr\u1A5C(A_0);
		IL_00F2:
		return new spr\u19E6(A_0);
	}
}
