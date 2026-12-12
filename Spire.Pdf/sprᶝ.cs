using System;
using System.Collections;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts.ComplexTypes;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts.SimpleTypes;

// Token: 0x0200044F RID: 1103
internal abstract class spr\u1D9D
{
	// Token: 0x06001BEF RID: 7151
	internal abstract DmlChartType ᜀ();

	// Token: 0x06001BF0 RID: 7152 RVA: 0x00157DA4 File Offset: 0x00156DA4
	internal sprὛ \u1713()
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
		return this.ᜃ;
	}

	// Token: 0x06001BF1 RID: 7153 RVA: 0x00157DE8 File Offset: 0x00156DE8
	internal spr\u1F8A ᜑ()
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
		return (spr\u1F8A)this.ᜎ()[0];
	}

	// Token: 0x06001BF2 RID: 7154 RVA: 0x00157E34 File Offset: 0x00156E34
	internal ArrayList ᜎ()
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
		return (ArrayList)this.ᜀ.ᜀ(DmlChartAttrs.Series);
	}

	// Token: 0x06001BF3 RID: 7155 RVA: 0x00157E84 File Offset: 0x00156E84
	internal bool ᜏ()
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
		return (bool)this.\u1712().ᜀ(DmlChartAttrs.VaryColors);
	}

	// Token: 0x06001BF4 RID: 7156 RVA: 0x00157ED4 File Offset: 0x00156ED4
	internal void ᜂ(bool A_0)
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
		this.\u1712().ᜀ(DmlChartAttrs.VaryColors, A_0);
	}

	// Token: 0x06001BF5 RID: 7157 RVA: 0x00157F24 File Offset: 0x00156F24
	internal sprᭋ ᜐ()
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
		return (sprᭋ)this.\u1712().ᜀ(DmlChartAttrs.DLbls);
	}

	// Token: 0x06001BF6 RID: 7158 RVA: 0x00157F70 File Offset: 0x00156F70
	internal void ᜀ(sprᭋ A_0)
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
		this.\u1712().ᜀ(DmlChartAttrs.DLbls, A_0);
	}

	// Token: 0x06001BF7 RID: 7159 RVA: 0x00157FB8 File Offset: 0x00156FB8
	internal spr\u22CF \u1712()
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
		return this.ᜀ;
	}

	// Token: 0x06001BF8 RID: 7160 RVA: 0x00157FFC File Offset: 0x00156FFC
	internal bool \u1715()
	{
		for (;;)
		{
			if (true)
			{
			}
			DmlChartType dmlChartType = this.ᜀ();
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 1:
					goto IL_0097;
				case 2:
					switch (dmlChartType)
					{
					case DmlChartType.AreaChart:
					case DmlChartType.Area3DChart:
					case DmlChartType.LineChart:
					case DmlChartType.Line3DChart:
					case DmlChartType.StockChart:
					case DmlChartType.RadarChart:
					case DmlChartType.ScatterChart:
					case DmlChartType.BarChart:
					case DmlChartType.Bar3DChart:
					case DmlChartType.SurfaceChart:
					case DmlChartType.Surface3DChart:
					case DmlChartType.BubbleChart:
						return true;
					case DmlChartType.PieChart:
					case DmlChartType.Pie3DChart:
					case DmlChartType.DoughnutChart:
					case DmlChartType.OfPieChart:
						goto IL_0097;
					default:
						num = 0;
						continue;
					}
					break;
				}
				break;
				IL_0097:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_00AD;
				}
			}
		}
		return true;
		IL_00AD:
		if (false)
		{
		}
		return false;
	}

	// Token: 0x06001BF9 RID: 7161 RVA: 0x001580C0 File Offset: 0x001570C0
	internal int \u1714()
	{
		int num = 1;
		for (;;)
		{
			IEnumerator enumerator;
			switch (num)
			{
			case 0:
				goto IL_010C;
			case 2:
				try
				{
					num = 4;
					for (;;)
					{
						switch (num)
						{
						case 1:
						{
							if (!enumerator.MoveNext())
							{
								num = 3;
								continue;
							}
							spr\u1F8A spr_u1F8A = (spr\u1F8A)enumerator.Current;
							this.ᜂ = Math.Max(this.ᜂ, spr_u1F8A.ᜉ());
							num = 0;
							continue;
						}
						case 2:
							goto IL_00C9;
						case 3:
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
								continue;
							}
							break;
						}
						IL_005B:
						num = 1;
						continue;
						IL_0059:
						goto IL_005B;
						goto IL_0059;
					}
					IL_00C9:
					goto IL_0130;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_0109;
							case 1:
								if (disposable != null)
								{
									num = 2;
									continue;
								}
								goto IL_010B;
							case 2:
								disposable.Dispose();
								num = 0;
								continue;
							}
							break;
						}
					}
					IL_0109:
					IL_010B:;
				}
				goto IL_010C;
			}
			if (this.ᜂ < 0)
			{
				num = 0;
				continue;
			}
			break;
			IL_010C:
			enumerator = this.ᜎ().GetEnumerator();
			if (true)
			{
			}
			num = 2;
		}
		IL_0130:
		return this.ᜂ;
	}

	// Token: 0x06001BFA RID: 7162 RVA: 0x00158220 File Offset: 0x00157220
	private spr\u2289 ᜁ()
	{
		if (true)
		{
		}
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0066;
			case 2:
				goto IL_0050;
			}
			if (this.ᜄ != null)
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
				num = 2;
				continue;
			}
			IL_0050:
			this.ᜄ = spr\u2268.ᜀ(this);
			num = 0;
		}
		IL_0066:
		return this.ᜄ;
	}

	// Token: 0x06001BFB RID: 7163 RVA: 0x001582A8 File Offset: 0x001572A8
	internal void ᜃ(int A_0)
	{
		int num = 6;
		for (;;)
		{
			IL_0029:
			int num2 = this.ᜁ;
			for (;;)
			{
				int num3 = 0;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						switch (num2)
						{
						case 0:
							this.ᜀ.ᜀ(DmlChartAttrs.AxIdX, A_0);
							num3 = 4;
							continue;
						case 1:
							this.ᜀ.ᜀ(DmlChartAttrs.AxIdY, A_0);
							num3 = 1;
							continue;
						case 2:
							if (true)
							{
							}
							this.ᜀ.ᜀ(DmlChartAttrs.AxIdZ, A_0);
							num3 = 3;
							continue;
						default:
							num3 = 5;
							continue;
						}
						break;
					case 1:
						goto IL_009F;
					case 2:
						goto IL_00C8;
					case 3:
						goto IL_0080;
					case 4:
						goto IL_00FB;
					case 5:
						num3 = 2;
						continue;
					}
					goto IL_0029;
				}
				IL_009F:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_00B5;
				}
			}
		}
		IL_0080:
		goto IL_00FD;
		IL_00B5:
		if (false)
		{
		}
		goto IL_00FD;
		IL_00C8:
		throw new ArgumentException(PdfNamedAction.b("\uf083\uee85\ued87\uf889\ue98b꺍\uf38f\uf391望\uf895\uf797\uee99벛ﲝ얟芡즣즥\udaa7쾩貫\udaad\ud8afힱ\udab3隵讷骹\uddbb욽\ua9bf뇁\ueac3", num));
		IL_00FB:
		IL_00FD:
		this.ᜁ++;
	}

	// Token: 0x06001BFC RID: 7164 RVA: 0x001583C0 File Offset: 0x001573C0
	internal void ᜀ(sprὛ A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x06001BFD RID: 7165 RVA: 0x00158404 File Offset: 0x00157404
	internal void ᜀ(spr\u1F8A A_0)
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
		A_0.ᜀ(this);
		this.ᜎ().Add(A_0);
	}

	// Token: 0x06001BFE RID: 7166 RVA: 0x00158454 File Offset: 0x00157454
	internal void ᜍ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				Grouping grouping = (Grouping)this.\u1712().ᜀ(DmlChartAttrs.Grouping);
				int num = 3;
				for (;;)
				{
					float[] array;
					float[] array2;
					bool flag;
					IEnumerator enumerator;
					switch (num)
					{
					case 0:
						num = 4;
						continue;
					case 1:
						return;
					case 2:
						try
						{
							num = 17;
							for (;;)
							{
								sprἸ sprἸ;
								int num2;
								string text;
								float num3;
								switch (num)
								{
								case 0:
									if (sprἸ.ᜁ().ᜁ() == DmlChartValueType.Numeric)
									{
										num = 3;
										continue;
									}
									goto IL_0265;
								case 1:
									goto IL_023E;
								case 2:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0289;
									default:
										if (false)
										{
										}
										num = 7;
										continue;
									}
									break;
								case 3:
									num2 = 0;
									num = 1;
									continue;
								case 4:
									goto IL_0289;
								case 5:
									goto IL_0297;
								case 6:
								{
									spr\u1B38 spr_u1B;
									array[num2] += ((spr_u1B != null) ? spr_u1B.ᜀ() : 0f);
									num = 12;
									continue;
								}
								case 7:
									text = null;
									goto IL_0192;
								case 8:
									num = 15;
									continue;
								case 9:
									num3 = array[num2] / array2[num2];
									goto IL_0210;
								case 10:
									goto IL_023E;
								case 11:
								{
									if (num2 >= this.\u1714())
									{
										num = 18;
										continue;
									}
									spr\u1B38 spr_u1B = (spr\u1B38)sprἸ.ᜀ(num2);
									num = 13;
									continue;
								}
								case 12:
									if (!flag)
									{
										num = 8;
										continue;
									}
									num = 9;
									continue;
								case 13:
								{
									spr\u1B38 spr_u1B;
									if (spr_u1B == null)
									{
										num = 2;
										continue;
									}
									num = 16;
									continue;
								}
								case 14:
								{
									if (!enumerator.MoveNext())
									{
										num = 4;
										continue;
									}
									spr\u1F8A spr_u1F8A = (spr\u1F8A)enumerator.Current;
									sprἸ = spr_u1F8A.ᜌ();
									num = 0;
									continue;
								}
								case 15:
									num3 = array[num2];
									goto IL_0210;
								case 16:
								{
									spr\u1B38 spr_u1B;
									text = spr_u1B.ᜅ();
									goto IL_0192;
								}
								case 18:
									goto IL_0265;
								}
								goto IL_00C3;
								IL_0192:
								string text2 = text;
								num = 6;
								continue;
								IL_0210:
								float num4 = num3;
								sprἸ.ᜁ().ᜀ(new spr\u1B38(num2, (double)num4, text2));
								num2++;
								num = 10;
								continue;
								IL_023E:
								num = 11;
								continue;
								IL_0265:
								num = 14;
								continue;
								IL_00C3:
								if (true)
								{
								}
								goto IL_0265;
								IL_0289:
								num = 5;
							}
							IL_0297:
							return;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								num = 1;
								for (;;)
								{
									switch (num)
									{
									case 0:
										disposable.Dispose();
										num = 2;
										continue;
									case 1:
										if (disposable != null)
										{
											num = 0;
											continue;
										}
										goto IL_02E4;
									case 2:
										goto IL_02E2;
									}
									break;
								}
							}
							IL_02E2:
							IL_02E4:;
						}
						goto IL_02E5;
					case 3:
						if (grouping != Grouping.Clustered)
						{
							num = 0;
							continue;
						}
						return;
					case 4:
						if (grouping == Grouping.Standard)
						{
							num = 1;
							continue;
						}
						goto IL_02E5;
					}
					break;
					IL_02E5:
					flag = grouping == Grouping.PercentStacked;
					array2 = spr\u1806.ᜀ(this);
					array = new float[this.\u1714()];
					enumerator = this.ᜎ().GetEnumerator();
					num = 2;
				}
			}
			return;
		}
	}

	// Token: 0x06001BFF RID: 7167 RVA: 0x001587B8 File Offset: 0x001577B8
	internal void ᜀ(sprṆ A_0, sprᝨ A_1)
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
		this.ᜁ().ᜀ(A_0, A_1);
	}

	// Token: 0x06001C00 RID: 7168 RVA: 0x00158800 File Offset: 0x00157800
	internal void ᜀ(spr\u1D51 A_0, sprᝨ A_1)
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
		this.ᜁ().ᜂ(A_0, A_1);
	}

	// Token: 0x06001C01 RID: 7169 RVA: 0x00158848 File Offset: 0x00157848
	internal void ᜀ(sprᝨ A_0)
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
		this.ᜁ().ᜀ(A_0);
	}

	// Token: 0x04001947 RID: 6471
	private readonly spr\u22CF ᜀ = new spr\u22CF();

	// Token: 0x04001948 RID: 6472
	private int ᜁ;

	// Token: 0x04001949 RID: 6473
	private int ᜂ = -1;

	// Token: 0x0400194A RID: 6474
	private sprὛ ᜃ;

	// Token: 0x0400194B RID: 6475
	private spr\u2289 ᜄ;
}
