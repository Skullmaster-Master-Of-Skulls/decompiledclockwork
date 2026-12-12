using System;
using System.Collections.Generic;
using System.Reflection;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Spreadsheet.Charts;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x02000358 RID: 856
[DefaultMember("Item")]
internal class spr\u2457 : CollectionExtended<IChartTrendLine>, IChartTrendLines
{
	// Token: 0x06003445 RID: 13381 RVA: 0x001E1F04 File Offset: 0x001E0F04
	internal spr\u2457(spr\u1DF5 A_0, object A_1)
	{
		int num = 17;
		base..ctor(A_0, A_1);
		this.ᜀ = (XlsChartSerie)base.FindParent(typeof(XlsChartSerie));
		if (this.ᜀ == null)
		{
			throw new ApplicationException(RecordTableEnumerator.b("ц⡈╊⍌⁎═獒㍔㹖㝘㽚絜⽞`ᅢd०ᵨ䭪ɬ൮\u1b70ᙲᙴͶ\u0a78啺", num));
		}
	}

	// Token: 0x06003446 RID: 13382 RVA: 0x001E1F5C File Offset: 0x001E0F5C
	public new IChartTrendLine ᜀ(int A_0)
	{
		int num = 11;
		int num2 = 2;
		IChartTrendLine chartTrendLine;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00D3;
			case 1:
				num2 = 3;
				continue;
			case 3:
				if (A_0 < 0)
				{
					num2 = 6;
					continue;
				}
				if (true)
				{
				}
				this.ᜁ();
				chartTrendLine = base.List[A_0];
				num2 = 4;
				continue;
			case 4:
				if (!this.ᜀ())
				{
					num2 = 5;
					continue;
				}
				return chartTrendLine;
			case 5:
				this.ᜀ(chartTrendLine.Type);
				num2 = 0;
				continue;
			case 6:
				goto IL_00B0;
			}
			if (A_0 >= base.List.Count)
			{
				break;
			}
			num2 = 1;
		}
		IL_0082:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ࡀⵂ⅄≆ㅈ歊\u244c㱎煐㱒\u2054⍖祘㑚㭜罞\u0360\u0c62\u1064०൨ᡪ䵬nᝰ卲ᙴᡶᕸ\u177a\u187c᱾\uf580\uea82\uea84\ue986ꞈ", num));
		IL_00B0:
		goto IL_0082;
		IL_00D3:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_00B0;
		default:
			if (false)
			{
			}
			break;
		}
		return chartTrendLine;
	}

	// Token: 0x06003447 RID: 13383 RVA: 0x001E205C File Offset: 0x001E105C
	public new IChartTrendLine ᜂ()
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
		return this.ᜁ(TrendLineType.Linear);
	}

	// Token: 0x06003448 RID: 13384 RVA: 0x001E20A0 File Offset: 0x001E10A0
	public new IChartTrendLine ᜁ(TrendLineType A_0)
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
		this.ᜁ();
		this.ᜀ(A_0);
		sprᴌ sprᴌ = new sprᴌ((spr\u2158)base.ReservedHandle, this);
		sprᴌ.ᜁ(A_0);
		base.Add(sprᴌ);
		return sprᴌ;
	}

	// Token: 0x06003449 RID: 13385 RVA: 0x001E210C File Offset: 0x001E110C
	public new void ᜁ(int A_0)
	{
		int num = 1;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0 >= base.Count)
				{
					goto IL_0082;
				}
				goto IL_0094;
			case 1:
				num2 = 0;
				continue;
			case 2:
				goto IL_0092;
			}
			if (A_0 < 0)
			{
				break;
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
				num2 = 1;
				continue;
			}
			IL_0082:
			if (true)
			{
			}
			num2 = 2;
		}
		IL_005D:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("帶圸强堼䜾", num));
		IL_0092:
		goto IL_005D;
		IL_0094:
		this.ᜁ();
		base.RemoveAt(A_0);
	}

	// Token: 0x0600344A RID: 13386 RVA: 0x001E21BC File Offset: 0x001E11BC
	[CLSCompliant(false)]
	public new void ᜀ(IList<IRecordStorage> A_0)
	{
		int num = 15;
		int num2 = 3;
		for (;;)
		{
			int num3;
			int count;
			switch (num2)
			{
			case 0:
			{
				if (true)
				{
				}
				if (num3 >= count)
				{
					num2 = 5;
					continue;
				}
				sprᴌ sprᴌ = (sprᴌ)base.List[num3];
				sprᴌ.ᜃ(A_0);
				num3++;
				num2 = 2;
				continue;
			}
			case 1:
				goto IL_003C;
			case 2:
				goto IL_0096;
			case 4:
				goto IL_0096;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0065;
				default:
					goto IL_00D0;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			IL_0065:
			num3 = 0;
			count = base.Count;
			num2 = 4;
			continue;
			IL_0096:
			num2 = 0;
		}
		IL_003C:
		throw new ArgumentNullException(RecordTableEnumerator.b("㝄≆⩈⑊㽌⭎≐", num));
		IL_00D0:
		if (false)
		{
		}
	}

	// Token: 0x0600344B RID: 13387 RVA: 0x001E22A0 File Offset: 0x001E12A0
	private new void ᜀ(TrendLineType A_0)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			int num2 = 6;
			for (;;)
			{
				int num3;
				int num4;
				IXLSRange[] cells;
				switch (num2)
				{
				case 0:
					goto IL_00B1;
				case 1:
					num2 = 4;
					continue;
				case 2:
					num2 = 7;
					continue;
				case 3:
				{
					IXLSRange ixlsrange;
					if (ixlsrange.HasNumber)
					{
						num2 = 2;
						continue;
					}
					goto IL_00F0;
				}
				case 4:
					if (A_0 != TrendLineType.Exponential)
					{
						num2 = 5;
						continue;
					}
					goto IL_0153;
				case 5:
					return;
				case 7:
				{
					IXLSRange ixlsrange;
					if (ixlsrange.NumberValue <= 0.0)
					{
						num2 = 9;
						continue;
					}
					goto IL_00F0;
				}
				case 8:
					goto IL_00B1;
				case 9:
					goto IL_00A6;
				case 10:
					if (num3 >= num4)
					{
						num2 = 11;
						continue;
					}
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
						IXLSRange ixlsrange = cells[num3];
						num2 = 3;
						continue;
					}
					}
					break;
				case 11:
					goto IL_00CD;
				}
				if (A_0 != TrendLineType.Power)
				{
					num2 = 1;
					continue;
				}
				goto IL_0153;
				IL_00B1:
				num2 = 10;
				continue;
				IL_00F0:
				num3++;
				num2 = 8;
				continue;
				IL_0153:
				IXLSRange values = this.ᜀ.Values;
				cells = values.Cells;
				num3 = 0;
				num4 = cells.Length;
				num2 = 0;
			}
			IL_00A6:
			if (true)
			{
			}
			throw new NotSupportedException(RecordTableEnumerator.b("\u0743❅♇⑉⍋㩍灏≑ㅓ\u2455㹗㕙⹛㍝䁟šᅣᑥ\u1a67ཀྵɫ\u1a6d偯ᵱѳ፵\u0a77᭹ࡻ\u177d\uef7f\uec81ꒃ\ue485\ued87\ue989\ue38bﮍ\ue38f\uf791뒓秊\uf697ﾙ벛\uf19d욟톡솣풥솧쾩\udfab躭욯펱\ud8b3쎵\uddb7즹鲻ힽ뎿\ue2c1\ua8c3ꏅ믇막\ueccbꇍꋏ\uf2d1뇓ꟕ귗믙냛ﻝ髟蟡難觥웧", num));
			IL_00CD:
			return;
		}
		}
	}

	// Token: 0x0600344C RID: 13388 RVA: 0x001E242C File Offset: 0x001E142C
	public new void ᜀ(sprᴌ A_0)
	{
		int num = 5;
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
			if (A_0 != null)
			{
				base.Add(A_0);
				return;
			}
			break;
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("伺似娾⽀❂", num));
	}

	// Token: 0x0600344D RID: 13389 RVA: 0x001E2490 File Offset: 0x001E1490
	public new void ᜁ()
	{
		int num = 10;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				num2 = 3;
				continue;
			case 2:
				goto IL_00A8;
			case 3:
				if (Array.IndexOf<ExcelChartType>(XlsChart.DEF_SUPPORT_TREND_LINES, this.ᜀ.SerieType) == -1)
				{
					goto IL_009D;
				}
				return;
			}
			if (this.ᜀ())
			{
				return;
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
				num2 = 0;
				continue;
			}
			IL_009D:
			num2 = 2;
		}
		IL_00A8:
		throw new ArgumentNullException(RecordTableEnumerator.b("\u033f㝁㙃㑅ⵇ⑉㡋湍⍏㝑♓㽕㵗穙⡛❝\u105fݡ䑣ɥݧཀྵὫmὯٱ味յ൷\u0a79౻ᅽ\uf27f\uf681ꒃ\uf285慎\uef89\ue28b\uea8d낏ﺑﶓ\uf895ﶗ\ue999늛", num));
	}

	// Token: 0x0600344E RID: 13390 RVA: 0x001E2548 File Offset: 0x001E1548
	internal new void ᜀ(bool[] A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				if (true)
				{
				}
				List<IChartTrendLine> innerList = base.InnerList;
				int num = 0;
				int count = innerList.Count;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_004A;
					case 1:
						goto IL_004A;
					case 2:
						if (num >= count)
						{
							num2 = 3;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
						{
							if (false)
							{
							}
							sprᴌ sprᴌ = (sprᴌ)innerList[num];
							sprᴌ.ᜀ(A_0);
							num++;
							break;
						}
						}
						num2 = 1;
						continue;
					case 3:
						return;
					}
					break;
					IL_004A:
					num2 = 2;
				}
			}
			return;
		}
	}

	// Token: 0x0600344F RID: 13391 RVA: 0x001E2604 File Offset: 0x001E1604
	internal new void ᜀ(int[] A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				List<IChartTrendLine> innerList = base.InnerList;
				int num = 0;
				int count = innerList.Count;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						goto IL_0042;
					case 2:
						if (num >= count)
						{
							num2 = 0;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
						{
							if (false)
							{
							}
							if (true)
							{
							}
							sprᴌ sprᴌ = (sprᴌ)innerList[num];
							sprᴌ.ᜀ(A_0);
							num++;
							break;
						}
						}
						num2 = 3;
						continue;
					case 3:
						goto IL_0042;
					}
					break;
					IL_0042:
					num2 = 2;
				}
			}
			return;
		}
	}

	// Token: 0x06003450 RID: 13392 RVA: 0x001E26C0 File Offset: 0x001E16C0
	private new bool ᜀ()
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
		return this.ᜀ.ParentChart.IsParsed;
	}

	// Token: 0x06003451 RID: 13393 RVA: 0x001E270C File Offset: 0x001E170C
	public new spr\u2457 ᜀ(object A_0, Dictionary<int, int> A_1, Dictionary<string, string> A_2)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			spr\u2457 spr_u;
			for (;;)
			{
				int num3;
				int count;
				switch (num2)
				{
				case 1:
					goto IL_00C4;
				case 2:
					goto IL_00AE;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00AE;
					default:
						goto IL_0103;
					}
					break;
				case 4:
					goto IL_004D;
				case 5:
				{
					if (num3 >= count)
					{
						num2 = 3;
						continue;
					}
					sprᴌ sprᴌ = (sprᴌ)base.List[num3];
					spr_u.ᜀ(sprᴌ.ᜀ(spr_u, A_1, A_2));
					num3++;
					num2 = 1;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 4;
					continue;
				}
				spr_u = new spr\u2457((spr\u2158)base.ReservedHandle, A_0);
				num3 = 0;
				count = base.Count;
				num2 = 2;
				continue;
				IL_00C4:
				num2 = 5;
				continue;
				IL_00AE:
				goto IL_00C4;
			}
			IL_004D:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("㑃❅㩇⽉≋㩍", num));
			IL_0103:
			if (false)
			{
			}
			return spr_u;
		}
		}
	}

	// Token: 0x040016E4 RID: 5860
	private new XlsChartSerie ᜀ;
}
