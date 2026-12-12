using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts;

// Token: 0x020008F6 RID: 2294
internal class spr\u20AC
{
	// Token: 0x060046C8 RID: 18120 RVA: 0x0038538C File Offset: 0x0038438C
	private spr\u20AC()
	{
	}

	// Token: 0x060046C9 RID: 18121 RVA: 0x003853A0 File Offset: 0x003843A0
	internal static spr\u1D9D ᜀ(DmlChartType A_0)
	{
		int num = 1;
		for (;;)
		{
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00F8;
				case 1:
					num2 = 0;
					continue;
				case 2:
					for (;;)
					{
						switch (A_0)
						{
						case DmlChartType.AreaChart:
							goto IL_00A1;
						case DmlChartType.Area3DChart:
							goto IL_00FA;
						case DmlChartType.LineChart:
							goto IL_008B;
						case DmlChartType.Line3DChart:
							goto IL_00B9;
						case DmlChartType.StockChart:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								goto IL_00E1;
							}
							break;
						case DmlChartType.RadarChart:
							goto IL_0100;
						case DmlChartType.ScatterChart:
							goto IL_00B3;
						case DmlChartType.PieChart:
							goto IL_0106;
						case DmlChartType.Pie3DChart:
							goto IL_0085;
						case DmlChartType.DoughnutChart:
							goto IL_010C;
						case DmlChartType.BarChart:
							goto IL_0077;
						case DmlChartType.Bar3DChart:
							goto IL_00A7;
						case DmlChartType.OfPieChart:
							goto IL_00BF;
						case DmlChartType.SurfaceChart:
							goto IL_0091;
						case DmlChartType.Surface3DChart:
							goto IL_00AD;
						case DmlChartType.BubbleChart:
							goto IL_00C5;
						}
						break;
					}
					num2 = 1;
					continue;
				}
				break;
			}
		}
		IL_0077:
		if (true)
		{
		}
		return new spr\u1D59();
		IL_0085:
		return new spr\u2337();
		IL_008B:
		return new sprΆ();
		IL_0091:
		return new sprὭ();
		IL_00A1:
		return new sprᨿ();
		IL_00A7:
		return new spr\u2164();
		IL_00AD:
		return new spr\u21DB();
		IL_00B3:
		return new spr\u2395();
		IL_00B9:
		return new sprᨁ();
		IL_00BF:
		return new sprᶉ();
		IL_00C5:
		return new sprᬞ();
		IL_00E1:
		if (false)
		{
		}
		return new sprẦ();
		IL_00F8:
		throw new ArgumentException(PdfNamedAction.b("⩾\uef80\ue682ﶄ\uf786\uec88\ue88a歷\uea8e\uf590뎒\uf694ﾖ\uf898\ue99a\ue99c뾞햠\udaa2햤슦螨", num));
		IL_00FA:
		return new spr\u1CD6();
		IL_0100:
		return new spr\u22DF();
		IL_0106:
		return new spr\u23DA();
		IL_010C:
		return new sprគ();
	}
}
