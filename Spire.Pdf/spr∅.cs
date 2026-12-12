using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using Spire.Pdf;
using Spire.Pdf.Actions;
using Spire.Pdf.Exporting;

// Token: 0x020006AB RID: 1707
internal sealed class spr\u2205
{
	// Token: 0x060031DE RID: 12766 RVA: 0x00290E38 File Offset: 0x0028FE38
	public static spr\u2205 ᜀ()
	{
		int num = 0;
		for (;;)
		{
			object obj;
			switch (num)
			{
			case 1:
				goto IL_0052;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0084;
				default:
					if (false)
					{
					}
					try
					{
						spr\u2205.ᜀ = new spr\u2205();
						goto IL_0084;
					}
					finally
					{
						Monitor.Exit(obj);
					}
					goto IL_0052;
				}
				break;
			}
			if (true)
			{
			}
			if (spr\u2205.ᜀ == null)
			{
				num = 1;
				continue;
			}
			break;
			IL_0052:
			Monitor.Enter(obj = spr\u2205.ᜁ);
			num = 2;
		}
		IL_0084:
		return spr\u2205.ᜀ;
	}

	// Token: 0x060031DF RID: 12767 RVA: 0x00290EE0 File Offset: 0x0028FEE0
	public PdfPageResources ᜀ(PdfPageBase A_0)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			PdfPageResources pdfPageResources;
			for (;;)
			{
				pdfPageResources = new PdfPageResources();
				spr\u1C3E spr_u1C3E = A_0.GetResources();
				pdfPageResources = this.ᜀ(pdfPageResources, this.ᜀ(spr_u1C3E, A_0));
				pdfPageResources = this.ᜀ(pdfPageResources, this.ᜁ(spr_u1C3E));
				int num2 = 1;
				for (;;)
				{
					Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator;
					spr\u1C3E spr_u1C3E3;
					switch (num2)
					{
					case 0:
						try
						{
							num2 = 1;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_0291;
								case 2:
								{
									spr\u1C3E spr_u1C3E2;
									if (spr_u1C3E2.ᜈ(PdfNamedAction.b("톂\ue084\uf486\ue688ﺊﾌ\uec8e\uf490\ue092", num)) is spr\u1736)
									{
										goto IL_0215;
									}
									spr_u1C3E = spr_u1C3E2.ᜈ(PdfNamedAction.b("톂\ue084\uf486\ue688ﺊﾌ\uec8e\uf490\ue092", num)) as spr\u1C3E;
									num2 = 10;
									continue;
								}
								case 3:
									num2 = 0;
									continue;
								case 4:
									goto IL_0144;
								case 5:
									num2 = 2;
									continue;
								case 6:
									goto IL_00EE;
								case 7:
								{
									spr\u1C3E spr_u1C3E2;
									spr_u1C3E = (spr_u1C3E2.ᜈ(PdfNamedAction.b("톂\ue084\uf486\ue688ﺊﾌ\uec8e\uf490\ue092", num)) as spr\u1736).ᜅ() as spr\u1C3E;
									num2 = 6;
									continue;
								}
								case 8:
								{
									KeyValuePair<spr\u2017, spr\u23E2> keyValuePair;
									spr\u1C3E spr_u1C3E2 = (keyValuePair.Value as spr\u1736).ᜅ() as spr\u1C3E;
									num2 = 11;
									continue;
								}
								case 9:
								{
									KeyValuePair<spr\u2017, spr\u23E2> keyValuePair;
									if (keyValuePair.Value is spr\u1736)
									{
										num2 = 8;
										continue;
									}
									spr\u1C3E spr_u1C3E2 = keyValuePair.Value as spr\u1C3E;
									num2 = 4;
									continue;
								}
								case 10:
									goto IL_00EE;
								case 11:
									goto IL_0144;
								case 12:
									if (!enumerator.MoveNext())
									{
										num2 = 3;
										continue;
									}
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0215;
									default:
									{
										if (false)
										{
										}
										KeyValuePair<spr\u2017, spr\u23E2> keyValuePair = enumerator.Current;
										num2 = 9;
										continue;
									}
									}
									break;
								case 14:
								{
									spr\u1C3E spr_u1C3E2;
									if (spr_u1C3E2.ᜆ(PdfNamedAction.b("톂\ue084\uf486\ue688ﺊﾌ\uec8e\uf490\ue092", num)))
									{
										num2 = 5;
										continue;
									}
									break;
								}
								}
								goto IL_00D0;
								IL_00EE:
								pdfPageResources = this.ᜀ(pdfPageResources, this.ᜀ(spr_u1C3E, A_0));
								pdfPageResources = this.ᜀ(pdfPageResources, this.ᜁ(spr_u1C3E));
								num2 = 13;
								continue;
								IL_011B:
								num2 = 12;
								continue;
								IL_00D0:
								goto IL_011B;
								IL_0144:
								num2 = 14;
								continue;
								IL_0215:
								num2 = 7;
							}
							IL_0291:
							goto IL_034F;
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
						goto IL_02A4;
					case 1:
						goto IL_034F;
					case 2:
						goto IL_036F;
					case 3:
						goto IL_036F;
					case 4:
						return pdfPageResources;
					case 5:
						if (!spr_u1C3E.ᜆ(PdfNamedAction.b("\udb82쪄\ue586\ue388\uee8a\uee8cﮎ", num)))
						{
							num2 = 4;
							continue;
						}
						num2 = 8;
						continue;
					case 6:
						goto IL_02A4;
					case 7:
						num2 = 5;
						continue;
					case 8:
						if (spr_u1C3E.ᜈ(PdfNamedAction.b("\udb82쪄\ue586\ue388\uee8a\uee8cﮎ", num)) is spr\u1736)
						{
							num2 = 6;
							continue;
						}
						spr_u1C3E3 = spr_u1C3E.ᜈ(PdfNamedAction.b("\udb82쪄\ue586\ue388\uee8a\uee8cﮎ", num)) as spr\u1C3E;
						num2 = 2;
						continue;
					case 9:
						if (spr_u1C3E != null)
						{
							num2 = 7;
							continue;
						}
						return pdfPageResources;
					}
					break;
					IL_02A4:
					if (true)
					{
					}
					spr_u1C3E3 = (spr_u1C3E.ᜈ(PdfNamedAction.b("\udb82쪄\ue586\ue388\uee8a\uee8cﮎ", num)) as spr\u1736).ᜅ() as spr\u1C3E;
					num2 = 3;
					continue;
					IL_034F:
					num2 = 9;
					continue;
					IL_036F:
					spr_u1C3E = spr_u1C3E3.ᜈ(PdfNamedAction.b("톂\ue084\uf486\ue688ﺊﾌ\uec8e\uf490\ue092", num)) as spr\u1C3E;
					enumerator = spr_u1C3E3.\u1714().GetEnumerator();
					num2 = 0;
				}
			}
			return pdfPageResources;
		}
		}
	}

	// Token: 0x060031E0 RID: 12768 RVA: 0x002912E4 File Offset: 0x002902E4
	internal Dictionary<string, object> ᜀ(spr\u1C3E A_0)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			Dictionary<string, object> dictionary;
			for (;;)
			{
				dictionary = new Dictionary<string, object>();
				spr\u23E2 spr_u23E = A_0.ᜈ(PdfNamedAction.b("㡽\uef7f\uec81\uf083", num));
				int num2 = 8;
				for (;;)
				{
					spr\u1C3E spr_u1C3E;
					switch (num2)
					{
					case 0:
						num2 = 9;
						continue;
					case 1:
						goto IL_0099;
					case 2:
						num2 = 4;
						continue;
					case 3:
						try
						{
							num2 = 1;
							for (;;)
							{
								switch (num2)
								{
								case 0:
								{
									KeyValuePair<spr\u2017, spr\u23E2> keyValuePair;
									if (keyValuePair.Value is spr\u1736)
									{
										num2 = 4;
										continue;
									}
									dictionary.Add(keyValuePair.Key.ᜅ(), new spr\u24C5(keyValuePair.Value));
									num2 = 3;
									continue;
								}
								case 2:
									goto IL_020C;
								case 3:
									goto IL_017B;
								case 4:
								{
									KeyValuePair<spr\u2017, spr\u23E2> keyValuePair;
									dictionary.Add(keyValuePair.Key.ᜅ(), new spr\u24C5((keyValuePair.Value as spr\u1736).ᜅ()));
									num2 = 7;
									continue;
								}
								case 5:
								{
									Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num2 = 6;
										continue;
									}
									KeyValuePair<spr\u2017, spr\u23E2> keyValuePair = enumerator.Current;
									num2 = 0;
									continue;
								}
								case 6:
									num2 = 2;
									continue;
								case 7:
									goto IL_017B;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									continue;
								default:
									if (false)
									{
									}
									break;
								}
								IL_017B:
								num2 = 5;
							}
							IL_020C:
							return dictionary;
						}
						finally
						{
							Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator;
							((IDisposable)enumerator).Dispose();
						}
						goto IL_021C;
					case 4:
						if (spr_u23E is spr\u1736)
						{
							num2 = 10;
							continue;
						}
						goto IL_021C;
					case 5:
						if (spr_u1C3E != null)
						{
							num2 = 7;
							continue;
						}
						return dictionary;
					case 6:
						goto IL_0099;
					case 7:
					{
						Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator = spr_u1C3E.\u1714().GetEnumerator();
						num2 = 3;
						continue;
					}
					case 8:
						if (A_0 != null)
						{
							num2 = 0;
							continue;
						}
						return dictionary;
					case 9:
						if (spr_u23E != null)
						{
							num2 = 2;
							continue;
						}
						return dictionary;
					case 10:
						spr_u1C3E = (spr_u23E as spr\u1736).ᜅ() as spr\u1C3E;
						num2 = 1;
						continue;
					}
					break;
					IL_0099:
					num2 = 5;
					continue;
					IL_021C:
					spr_u1C3E = spr_u23E as spr\u1C3E;
					if (true)
					{
					}
					num2 = 6;
				}
			}
			return dictionary;
		}
		}
	}

	// Token: 0x060031E1 RID: 12769 RVA: 0x00291578 File Offset: 0x00290578
	public string ᜀ(PdfPageBase A_0, string A_1, string A_2)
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
		PdfPageResources pdfPageResources = this.ᜀ(A_0);
		Encoding.Default.GetBytes(A_2);
		object obj = pdfPageResources[A_1];
		return (obj as spr\u24C5).ᜉ(A_2);
	}

	// Token: 0x060031E2 RID: 12770 RVA: 0x002915DC File Offset: 0x002905DC
	internal Dictionary<string, object> ᜀ(spr\u1C3E A_0, PdfPageBase A_1)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			Dictionary<string, object> dictionary;
			for (;;)
			{
				dictionary = new Dictionary<string, object>();
				int num2 = 14;
				for (;;)
				{
					spr\u1C3E spr_u1C3E2;
					spr\u23E2 spr_u23E;
					spr\u23E2 spr_u23E3;
					switch (num2)
					{
					case 0:
					{
						spr\u1C3E spr_u1C3E;
						if (spr_u1C3E != null)
						{
							num2 = 7;
							continue;
						}
						return dictionary;
					}
					case 1:
					{
						Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator = spr_u1C3E2.\u1714().GetEnumerator();
						num2 = 12;
						continue;
					}
					case 2:
						spr_u23E = A_0.ᜈ(PdfNamedAction.b("춊\ue28c\ue18e\ue590", num));
						num2 = 11;
						continue;
					case 3:
					{
						spr\u23E2 spr_u23E2 = (spr_u23E3 as spr\u1736).ᜅ();
						spr\u25C9 spr_u25C = new spr\u25C9(spr_u23E2 as spr\u1C3E);
						spr_u23E = spr_u25C.ᜈ(PdfNamedAction.b("춊\ue28c\ue18e\ue590", num));
						num2 = 13;
						continue;
					}
					case 4:
						try
						{
							num2 = 4;
							for (;;)
							{
								KeyValuePair<spr\u2017, spr\u23E2> keyValuePair;
								switch (num2)
								{
								case 0:
									goto IL_0311;
								case 1:
									dictionary.Add(keyValuePair.Key.ᜅ(), (keyValuePair.Value as spr\u1736).ᜅ());
									num2 = 0;
									continue;
								case 3:
								{
									Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator2;
									if (!enumerator2.MoveNext())
									{
										num2 = 5;
										continue;
									}
									keyValuePair = enumerator2.Current;
									num2 = 7;
									continue;
								}
								case 5:
									num2 = 6;
									continue;
								case 6:
									goto IL_039D;
								case 7:
									if (keyValuePair.Value is spr\u1C3E)
									{
										num2 = 1;
										continue;
									}
									goto IL_0311;
								}
								goto IL_02E1;
								IL_0311:
								dictionary.Add(keyValuePair.Key.ᜅ(), new spr\u24C5(keyValuePair.Value));
								num2 = 2;
								continue;
								IL_033A:
								num2 = 3;
								continue;
								IL_02E1:
								goto IL_033A;
							}
							IL_039D:
							return dictionary;
						}
						finally
						{
							Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator2;
							((IDisposable)enumerator2).Dispose();
						}
						goto IL_03B0;
					case 5:
						goto IL_03F7;
					case 6:
						if (spr_u1C3E2 != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_03B0;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_03B0;
						default:
						{
							if (false)
							{
							}
							spr\u1C3E spr_u1C3E;
							Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator2 = spr_u1C3E.\u1714().GetEnumerator();
							num2 = 4;
							continue;
						}
						}
						break;
					case 8:
						num2 = 9;
						continue;
					case 9:
						if (spr_u23E is spr\u1736)
						{
							num2 = 17;
							continue;
						}
						goto IL_0297;
					case 10:
					{
						spr\u1C3E spr_u1C3E = spr_u23E as spr\u1C3E;
						num2 = 0;
						continue;
					}
					case 11:
						if (spr_u23E != null)
						{
							num2 = 8;
							continue;
						}
						goto IL_03B0;
					case 12:
						try
						{
							num2 = 1;
							for (;;)
							{
								switch (num2)
								{
								case 0:
								{
									KeyValuePair<spr\u2017, spr\u23E2> keyValuePair2;
									if (keyValuePair2.Value is spr\u1736)
									{
										num2 = 4;
										continue;
									}
									dictionary.Add(keyValuePair2.Key.ᜅ(), new spr\u24C5(keyValuePair2.Value));
									num2 = 7;
									continue;
								}
								case 2:
								{
									Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num2 = 5;
										continue;
									}
									KeyValuePair<spr\u2017, spr\u23E2> keyValuePair2 = enumerator.Current;
									num2 = 0;
									continue;
								}
								case 3:
									goto IL_0284;
								case 4:
								{
									KeyValuePair<spr\u2017, spr\u23E2> keyValuePair2;
									dictionary.Add(keyValuePair2.Key.ᜅ(), new spr\u24C5((keyValuePair2.Value as spr\u1736).ᜅ()));
									num2 = 6;
									continue;
								}
								case 5:
									num2 = 3;
									continue;
								}
								IL_0229:
								num2 = 2;
								continue;
								goto IL_0229;
							}
							IL_0284:
							goto IL_03B0;
						}
						finally
						{
							Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator;
							((IDisposable)enumerator).Dispose();
						}
						goto IL_0297;
					case 13:
						if (spr_u23E != null)
						{
							num2 = 10;
							continue;
						}
						return dictionary;
					case 14:
						if (A_0 != null)
						{
							num2 = 2;
							continue;
						}
						return dictionary;
					case 15:
						goto IL_03F7;
					case 16:
						if (spr_u23E3 != null)
						{
							num2 = 3;
							continue;
						}
						return dictionary;
					case 17:
						spr_u1C3E2 = (spr_u23E as spr\u1736).ᜅ() as spr\u1C3E;
						num2 = 5;
						continue;
					}
					break;
					IL_0297:
					spr_u1C3E2 = spr_u23E as spr\u1C3E;
					num2 = 15;
					continue;
					IL_03B0:
					if (true)
					{
					}
					spr_u23E3 = A_1.Dictionary.ᜈ(PdfNamedAction.b("\udb8a\uec8cﶎ\uf490ﶒ\ue194", num));
					num2 = 16;
					continue;
					IL_03F7:
					num2 = 6;
				}
			}
			return dictionary;
		}
		}
	}

	// Token: 0x060031E3 RID: 12771 RVA: 0x00291A74 File Offset: 0x00290A74
	internal Dictionary<string, object> ᜁ(spr\u1C3E A_0)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			Dictionary<string, object> dictionary;
			for (;;)
			{
				dictionary = new Dictionary<string, object>();
				int num2 = 4;
				for (;;)
				{
					spr\u23E2 spr_u23E;
					switch (num2)
					{
					case 0:
						if (spr_u23E is spr\u1C3E)
						{
							num2 = 5;
							continue;
						}
						return dictionary;
					case 1:
						if (A_0.ᜆ(PdfNamedAction.b("좏\udd91\uf693ﲕﶗ蓮\ue89b", num)))
						{
							num2 = 2;
							continue;
						}
						return dictionary;
					case 2:
						num2 = 9;
						continue;
					case 3:
						try
						{
							num2 = 1;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_0271;
								case 3:
								{
									KeyValuePair<spr\u2017, spr\u23E2> keyValuePair;
									if (keyValuePair.Value is spr\u1736)
									{
										num2 = 6;
										continue;
									}
									spr\u1C3E spr_u1C3E = keyValuePair.Value as spr\u1C3E;
									dictionary.Add(keyValuePair.Key.ᜅ(), new spr\u1FFD(spr_u1C3E, keyValuePair.Key.ᜅ()));
									num2 = 2;
									continue;
								}
								case 4:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0175;
									default:
										if (false)
										{
										}
										break;
									}
									break;
								case 5:
								{
									Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num2 = 7;
										continue;
									}
									KeyValuePair<spr\u2017, spr\u23E2> keyValuePair = enumerator.Current;
									goto IL_0175;
								}
								case 6:
								{
									KeyValuePair<spr\u2017, spr\u23E2> keyValuePair;
									spr\u1C3E spr_u1C3E = (keyValuePair.Value as spr\u1736).ᜅ() as spr\u1C3E;
									dictionary.Add(keyValuePair.Key.ᜅ(), new spr\u1FFD(spr_u1C3E, keyValuePair.Key.ᜅ()));
									num2 = 4;
									continue;
								}
								case 7:
									num2 = 0;
									continue;
								}
								goto IL_0168;
								IL_0175:
								num2 = 3;
								continue;
								IL_0197:
								num2 = 5;
								continue;
								IL_0168:
								goto IL_0197;
							}
							IL_0271:
							return dictionary;
						}
						finally
						{
							Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator;
							((IDisposable)enumerator).Dispose();
						}
						goto IL_0281;
					case 4:
						if (A_0 != null)
						{
							num2 = 7;
							continue;
						}
						return dictionary;
					case 5:
					{
						Dictionary<spr\u2017, spr\u23E2> dictionary2 = ((spr\u1C3E)spr_u23E).\u1714();
						Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator = dictionary2.GetEnumerator();
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					case 6:
						spr_u23E = A_0.ᜈ(PdfNamedAction.b("좏\udd91\uf693ﲕﶗ蓮\ue89b", num));
						num2 = 8;
						continue;
					case 7:
						num2 = 1;
						continue;
					case 8:
						goto IL_0099;
					case 9:
						if (A_0.ᜈ(PdfNamedAction.b("좏\udd91\uf693ﲕﶗ蓮\ue89b", num)) is spr\u1C3E)
						{
							num2 = 6;
							continue;
						}
						goto IL_0281;
					case 10:
						goto IL_0099;
					}
					break;
					IL_0099:
					num2 = 0;
					continue;
					IL_0281:
					spr_u23E = (A_0.ᜈ(PdfNamedAction.b("좏\udd91\uf693ﲕﶗ蓮\ue89b", num)) as spr\u1736).ᜅ();
					num2 = 10;
				}
			}
			return dictionary;
		}
		}
	}

	// Token: 0x060031E4 RID: 12772 RVA: 0x00291D78 File Offset: 0x00290D78
	internal PdfPageResources ᜀ(PdfPageResources A_0, Dictionary<string, object> A_1)
	{
		using (Dictionary<string, object>.Enumerator enumerator = A_1.GetEnumerator())
		{
			int num = 4;
			for (;;)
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
					switch (num)
					{
					case 0:
						goto IL_009F;
					case 1:
						num = 0;
						continue;
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							goto IL_008A;
						}
						KeyValuePair<string, object> keyValuePair = enumerator.Current;
						A_0.Add(keyValuePair.Key, keyValuePair.Value);
						num = 3;
						continue;
					}
					case 3:
						if (true)
						{
						}
						break;
					}
					IL_0079:
					num = 2;
					continue;
					goto IL_0079;
				}
				IL_008A:
				num = 1;
			}
			IL_009F:;
		}
		return A_0;
	}

	// Token: 0x060031E6 RID: 12774 RVA: 0x00291E64 File Offset: 0x00290E64
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u2205()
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
		spr\u2205.ᜁ = new object();
	}

	// Token: 0x0400277F RID: 10111
	private static spr\u2205 ᜀ;

	// Token: 0x04002780 RID: 10112
	private static object ᜁ;
}
