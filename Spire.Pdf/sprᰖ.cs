using System;
using System.Collections.Generic;
using System.Threading;
using Spire.Pdf;
using Spire.Pdf.Actions;

// Token: 0x020009B0 RID: 2480
internal sealed class sprᰖ
{
	// Token: 0x06004C8F RID: 19599 RVA: 0x003DB378 File Offset: 0x003DA378
	private Dictionary<string, object> ᜁ(spr\u1C3E A_0, PdfPageBase A_1)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			Dictionary<string, object> dictionary;
			for (;;)
			{
				dictionary = new Dictionary<string, object>();
				int num2 = 15;
				for (;;)
				{
					spr\u23E2 spr_u23E;
					spr\u23E2 spr_u23E2;
					switch (num2)
					{
					case 0:
						try
						{
							num2 = 2;
							for (;;)
							{
								switch (num2)
								{
								case 0:
								{
									KeyValuePair<spr\u2017, spr\u23E2> keyValuePair;
									dictionary.Add(keyValuePair.Key.ᜅ(), new spr\u2283(A_1, (keyValuePair.Value as spr\u1736).ᜅ()));
									num2 = 7;
									continue;
								}
								case 1:
								{
									KeyValuePair<spr\u2017, spr\u23E2> keyValuePair;
									if (keyValuePair.Value is spr\u1736)
									{
										num2 = 0;
										continue;
									}
									dictionary.Add(keyValuePair.Key.ᜅ(), new spr\u2283(A_1, keyValuePair.Value));
									num2 = 5;
									continue;
								}
								case 3:
									goto IL_0409;
								case 4:
								{
									Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num2 = 6;
										continue;
									}
									KeyValuePair<spr\u2017, spr\u23E2> keyValuePair = enumerator.Current;
									num2 = 1;
									continue;
								}
								case 5:
									goto IL_03DA;
								case 6:
									num2 = 3;
									continue;
								case 7:
									goto IL_03D8;
								}
								goto IL_0328;
								IL_03DA:
								num2 = 4;
								continue;
								IL_03D8:
								goto IL_03DA;
								IL_0328:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_03D8;
								default:
									if (false)
									{
									}
									goto IL_03DA;
								}
							}
							IL_0409:
							goto IL_00B4;
						}
						finally
						{
							Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator;
							((IDisposable)enumerator).Dispose();
						}
						goto IL_041C;
					case 1:
					{
						spr\u1C3E spr_u1C3E;
						Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator = spr_u1C3E.\u1714().GetEnumerator();
						num2 = 0;
						continue;
					}
					case 2:
					{
						if (spr_u23E == null)
						{
							num2 = 17;
							continue;
						}
						spr\u1C3E spr_u1C3E2 = spr_u23E as spr\u1C3E;
						num2 = 5;
						continue;
					}
					case 3:
						goto IL_00AF;
					case 4:
						if (true)
						{
						}
						if (spr_u23E2 != null)
						{
							num2 = 8;
							continue;
						}
						return dictionary;
					case 5:
					{
						spr\u1C3E spr_u1C3E2;
						if (spr_u1C3E2 == null)
						{
							num2 = 3;
							continue;
						}
						Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator2 = spr_u1C3E2.\u1714().GetEnumerator();
						num2 = 6;
						continue;
					}
					case 6:
						goto IL_012D;
					case 7:
						goto IL_02D6;
					case 8:
						goto IL_041C;
					case 9:
					{
						spr\u1C3E spr_u1C3E;
						if (spr_u1C3E != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_00B4;
					}
					case 10:
					{
						spr\u1C3E spr_u1C3E = (spr_u23E as spr\u1736).ᜅ() as spr\u1C3E;
						num2 = 13;
						continue;
					}
					case 11:
					{
						if (spr_u23E is spr\u1736)
						{
							num2 = 10;
							continue;
						}
						spr\u1C3E spr_u1C3E = spr_u23E as spr\u1C3E;
						num2 = 7;
						continue;
					}
					case 12:
						if (spr_u23E != null)
						{
							num2 = 14;
							continue;
						}
						goto IL_00B4;
					case 13:
						goto IL_02D6;
					case 14:
						num2 = 11;
						continue;
					case 15:
						if (A_0 != null)
						{
							num2 = 16;
							continue;
						}
						return dictionary;
					case 16:
						spr_u23E = A_0.ᜈ(PdfNamedAction.b("잀\uec82\ueb84\uf386", num));
						num2 = 12;
						continue;
					case 17:
						return dictionary;
					}
					break;
					IL_00B4:
					spr_u23E2 = A_1.Dictionary.ᜈ(PdfNamedAction.b("톀\ue282\uf784\ue286\ue788ﾊ", num));
					num2 = 4;
					continue;
					IL_02D6:
					num2 = 9;
					continue;
					IL_041C:
					spr_u23E = new spr\u25C9((spr_u23E2 as spr\u1736).ᜅ() as spr\u1C3E).ᜈ(PdfNamedAction.b("잀\uec82\ueb84\uf386", num));
					num2 = 2;
				}
			}
			IL_00AF:
			return dictionary;
			IL_012D:
			try
			{
				int num2 = 6;
				for (;;)
				{
					KeyValuePair<spr\u2017, spr\u23E2> keyValuePair2;
					switch (num2)
					{
					case 0:
						if (keyValuePair2.Value is spr\u1C3E)
						{
							num2 = 3;
							continue;
						}
						goto IL_01D3;
					case 2:
					{
						Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator2;
						if (!enumerator2.MoveNext())
						{
							num2 = 5;
							continue;
						}
						keyValuePair2 = enumerator2.Current;
						num2 = 0;
						continue;
					}
					case 3:
						dictionary.Add(keyValuePair2.Key.ᜅ(), (keyValuePair2.Value as spr\u1736).ᜅ());
						num2 = 4;
						continue;
					case 4:
						goto IL_01D3;
					case 5:
						num2 = 7;
						continue;
					case 7:
						goto IL_026E;
					}
					IL_01B3:
					num2 = 2;
					continue;
					goto IL_01B3;
					IL_01D3:
					dictionary.Add(keyValuePair2.Key.ᜅ(), new spr\u2283(A_1, keyValuePair2.Value));
					num2 = 1;
				}
				IL_026E:
				return dictionary;
			}
			finally
			{
				Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator2;
				((IDisposable)enumerator2).Dispose();
			}
			return dictionary;
		}
		}
	}

	// Token: 0x06004C90 RID: 19600 RVA: 0x003DB824 File Offset: 0x003DA824
	internal static Dictionary<string, object> ᜀ(spr\u1C3E A_0, PdfPageBase A_1)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			Dictionary<string, object> dictionary;
			for (;;)
			{
				IL_004C:
				dictionary = new Dictionary<string, object>();
				for (;;)
				{
					IL_0052:
					int num2 = 10;
					for (;;)
					{
						spr\u23E2 spr_u23E;
						spr\u1C3E spr_u1C3E;
						switch (num2)
						{
						case 0:
							if (true)
							{
							}
							try
							{
								num2 = 4;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_0223;
									case 2:
									{
										KeyValuePair<spr\u2017, spr\u23E2> keyValuePair;
										dictionary.Add(keyValuePair.Key.ᜅ(), new spr\u2283(A_1, (keyValuePair.Value as spr\u1736).ᜅ()));
										num2 = 1;
										continue;
									}
									case 3:
									{
										KeyValuePair<spr\u2017, spr\u23E2> keyValuePair;
										if (keyValuePair.Value is spr\u1736)
										{
											num2 = 2;
											continue;
										}
										dictionary.Add(keyValuePair.Key.ᜅ(), new spr\u2283(A_1, keyValuePair.Value));
										num2 = 5;
										continue;
									}
									case 6:
									{
										Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator;
										if (!enumerator.MoveNext())
										{
											num2 = 7;
											continue;
										}
										KeyValuePair<spr\u2017, spr\u23E2> keyValuePair = enumerator.Current;
										num2 = 3;
										continue;
									}
									case 7:
										num2 = 0;
										continue;
									}
									IL_0193:
									num2 = 6;
									continue;
									goto IL_0193;
								}
								IL_0223:
								return dictionary;
							}
							finally
							{
								Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator;
								((IDisposable)enumerator).Dispose();
							}
							goto IL_0233;
						case 1:
							goto IL_0092;
						case 2:
							spr_u1C3E = (spr_u23E as spr\u1736).ᜅ() as spr\u1C3E;
							num2 = 1;
							continue;
						case 3:
							if (spr_u1C3E != null)
							{
								num2 = 8;
								continue;
							}
							return dictionary;
						case 4:
							goto IL_0092;
						case 5:
							if (spr_u23E is spr\u1736)
							{
								num2 = 2;
								continue;
							}
							goto IL_0233;
						case 6:
							num2 = 5;
							continue;
						case 7:
							if (spr_u23E != null)
							{
								num2 = 6;
								continue;
							}
							return dictionary;
						case 8:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0052;
							default:
							{
								if (false)
								{
								}
								Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator = spr_u1C3E.\u1714().GetEnumerator();
								num2 = 0;
								continue;
							}
							}
							break;
						case 9:
							spr_u23E = A_0.ᜈ(PdfNamedAction.b("삅\ue787\ue489\uf88b", num));
							num2 = 7;
							continue;
						case 10:
							if (A_0 != null)
							{
								num2 = 9;
								continue;
							}
							return dictionary;
						}
						goto IL_004C;
						IL_0092:
						num2 = 3;
						continue;
						IL_0233:
						spr_u1C3E = spr_u23E as spr\u1C3E;
						num2 = 4;
					}
				}
			}
			return dictionary;
		}
		}
	}

	// Token: 0x06004C91 RID: 19601 RVA: 0x003DBAB0 File Offset: 0x003DAAB0
	internal static Dictionary<string, object> ᜀ(spr\u1C3E A_0)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			Dictionary<string, object> dictionary;
			for (;;)
			{
				for (;;)
				{
					dictionary = new Dictionary<string, object>();
					int num2 = 6;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							try
							{
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
									{
										Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator;
										if (!enumerator.MoveNext())
										{
											num2 = 4;
											continue;
										}
										KeyValuePair<spr\u2017, spr\u23E2> keyValuePair = enumerator.Current;
										num2 = 1;
										continue;
									}
									case 1:
									{
										KeyValuePair<spr\u2017, spr\u23E2> keyValuePair;
										if (keyValuePair.Value is spr\u1736)
										{
											num2 = 7;
											continue;
										}
										spr\u1C3E spr_u1C3E = keyValuePair.Value as spr\u1C3E;
										dictionary.Add(keyValuePair.Key.ᜅ(), new spr\u2352(spr_u1C3E, keyValuePair.Key.ᜅ()));
										num2 = 6;
										continue;
									}
									case 3:
										goto IL_0236;
									case 4:
										num2 = 3;
										continue;
									case 7:
									{
										KeyValuePair<spr\u2017, spr\u23E2> keyValuePair;
										spr\u1C3E spr_u1C3E = (keyValuePair.Value as spr\u1736).ᜅ() as spr\u1C3E;
										dictionary.Add(keyValuePair.Key.ᜅ(), new spr\u2352(spr_u1C3E, keyValuePair.Key.ᜅ()));
										num2 = 5;
										continue;
									}
									}
									IL_014C:
									num2 = 0;
									continue;
									goto IL_014C;
								}
								IL_0236:
								return dictionary;
							}
							finally
							{
								Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator;
								((IDisposable)enumerator).Dispose();
							}
							goto IL_0249;
						case 1:
						{
							spr\u23E2 spr_u23E = A_0.ᜈ(PdfNamedAction.b("좏\udd91\uf693ﲕﶗ蓮\ue89b", num));
							num2 = 2;
							continue;
						}
						case 2:
							goto IL_00B5;
						case 3:
							if (A_0.ᜆ(PdfNamedAction.b("좏\udd91\uf693ﲕﶗ蓮\ue89b", num)))
							{
								num2 = 5;
								continue;
							}
							return dictionary;
						case 4:
						{
							if (A_0.ᜈ(PdfNamedAction.b("좏\udd91\uf693ﲕﶗ蓮\ue89b", num)) is spr\u1C3E)
							{
								num2 = 1;
								continue;
							}
							if (true)
							{
							}
							spr\u23E2 spr_u23E = (A_0.ᜈ(PdfNamedAction.b("좏\udd91\uf693ﲕﶗ蓮\ue89b", num)) as spr\u1736).ᜅ();
							num2 = 8;
							continue;
						}
						case 5:
							num2 = 4;
							continue;
						case 6:
							if (A_0 != null)
							{
								num2 = 10;
								continue;
							}
							return dictionary;
						case 7:
						{
							spr\u23E2 spr_u23E;
							if (!(spr_u23E is spr\u1C3E))
							{
								num2 = 9;
								continue;
							}
							Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator = ((spr\u1C3E)spr_u23E).\u1714().GetEnumerator();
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
							break;
						}
						case 8:
							goto IL_00B5;
						case 9:
							return dictionary;
						case 10:
							goto IL_0249;
						}
						break;
						IL_00B5:
						num2 = 7;
						continue;
						IL_0249:
						num2 = 3;
					}
				}
			}
			return dictionary;
		}
		}
	}

	// Token: 0x06004C92 RID: 19602 RVA: 0x003DBDBC File Offset: 0x003DADBC
	internal Dictionary<string, object> ᜁ(spr\u1C3E A_0)
	{
		int num = 18;
		switch (0)
		{
		default:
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
				break;
			}
			Dictionary<string, object> dictionary;
			for (;;)
			{
				dictionary = new Dictionary<string, object>();
				int num2 = 6;
				for (;;)
				{
					spr\u23E2 spr_u23E;
					switch (num2)
					{
					case 0:
						goto IL_00B7;
					case 1:
						goto IL_00B7;
					case 2:
						if (A_0.ᜈ(PdfNamedAction.b("햏\uea91\ue093톕쮗\uee99ﶛ\uea9d얟", num)) is spr\u1C3E)
						{
							num2 = 5;
							continue;
						}
						goto IL_0359;
					case 3:
						if (spr_u23E is spr\u1C3E)
						{
							num2 = 10;
							continue;
						}
						return dictionary;
					case 4:
						num2 = 7;
						continue;
					case 5:
						spr_u23E = A_0.ᜈ(PdfNamedAction.b("햏\uea91\ue093톕쮗\uee99ﶛ\uea9d얟", num));
						num2 = 0;
						continue;
					case 6:
						if (A_0 != null)
						{
							num2 = 4;
							continue;
						}
						return dictionary;
					case 7:
						if (A_0.ᜆ(PdfNamedAction.b("햏\uea91\ue093톕쮗\uee99ﶛ\uea9d얟", num)))
						{
							num2 = 9;
							continue;
						}
						return dictionary;
					case 8:
						try
						{
							num2 = 0;
							for (;;)
							{
								spr\u1C3E spr_u1C3E;
								KeyValuePair<spr\u2017, spr\u23E2> keyValuePair;
								switch (num2)
								{
								case 1:
									num2 = 11;
									continue;
								case 3:
								{
									spr\u23E2 spr_u23E2;
									if (spr_u23E2 is spr\u1C3E)
									{
										num2 = 4;
										continue;
									}
									num2 = 14;
									continue;
								}
								case 4:
								{
									spr\u23E2 spr_u23E2;
									spr_u1C3E = spr_u23E2 as spr\u1C3E;
									num2 = 10;
									continue;
								}
								case 5:
									goto IL_0307;
								case 6:
								{
									Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num2 = 7;
										continue;
									}
									keyValuePair = enumerator.Current;
									spr_u1C3E = new spr\u1C3E();
									num2 = 12;
									continue;
								}
								case 7:
									num2 = 15;
									continue;
								case 9:
								{
									spr\u23E2 spr_u23E2 = (keyValuePair.Value as spr\u1736).ᜅ();
									num2 = 3;
									continue;
								}
								case 10:
									goto IL_0307;
								case 11:
									if ((keyValuePair.Value as spr\u1736).ᜃ >= 0)
									{
										num2 = 9;
										continue;
									}
									goto IL_0307;
								case 12:
									if (keyValuePair.Value is spr\u1736)
									{
										num2 = 1;
										continue;
									}
									spr_u1C3E = keyValuePair.Value as spr\u1C3E;
									dictionary.Add(keyValuePair.Key.ᜅ(), new spr\u2352(spr_u1C3E, keyValuePair.Key.ᜅ()));
									num2 = 8;
									continue;
								case 13:
								{
									spr\u23E2 spr_u23E2;
									spr_u1C3E = (spr_u23E2 as spr\u1736).ᜅ() as spr\u1C3E;
									num2 = 5;
									continue;
								}
								case 14:
								{
									spr\u23E2 spr_u23E2;
									if (spr_u23E2 is spr\u1736)
									{
										num2 = 13;
										continue;
									}
									goto IL_0307;
								}
								case 15:
									goto IL_0349;
								}
								IL_0215:
								num2 = 6;
								continue;
								goto IL_0215;
								IL_0307:
								dictionary.Add(keyValuePair.Key.ᜅ(), new spr\u2352(spr_u1C3E, keyValuePair.Key.ᜅ()));
								num2 = 2;
							}
							IL_0349:
							return dictionary;
						}
						finally
						{
							Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator;
							((IDisposable)enumerator).Dispose();
						}
						goto IL_0359;
					case 9:
						num2 = 2;
						continue;
					case 10:
					{
						Dictionary<spr\u2017, spr\u23E2> dictionary2 = ((spr\u1C3E)spr_u23E).\u1714();
						Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator = dictionary2.GetEnumerator();
						num2 = 8;
						continue;
					}
					}
					break;
					IL_00B7:
					num2 = 3;
					continue;
					IL_0359:
					spr_u23E = (A_0.ᜈ(PdfNamedAction.b("햏\uea91\ue093톕쮗\uee99ﶛ\uea9d얟", num)) as spr\u1736).ᜅ();
					if (true)
					{
					}
					num2 = 1;
				}
			}
			return dictionary;
		}
		}
	}

	// Token: 0x06004C93 RID: 19603 RVA: 0x003DC1A0 File Offset: 0x003DB1A0
	public sprỳ ᜀ(PdfPageBase A_0)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			sprỳ sprỳ;
			for (;;)
			{
				sprỳ = new sprỳ();
				spr\u1C3E spr_u1C3E = A_0.GetResources();
				spr\u2077 spr_u = A_0.ᜃ();
				sprỳ = sprᰖ.ᜀ(sprỳ, this.ᜁ(spr_u1C3E, A_0));
				sprỳ = sprᰖ.ᜀ(sprỳ, sprᰖ.ᜀ(spr_u1C3E));
				sprỳ = sprᰖ.ᜀ(sprỳ, this.ᜁ(spr_u1C3E));
				int num2 = 2;
				for (;;)
				{
					Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator;
					spr\u1C3E spr_u1C3E3;
					switch (num2)
					{
					case 0:
						goto IL_00AE;
					case 1:
						try
						{
							num2 = 12;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_0362;
								case 1:
								{
									spr\u1C3E spr_u1C3E2;
									if (spr_u1C3E2.ᜈ(PdfNamedAction.b("톂\ue084\uf486\ue688ﺊﾌ\uec8e\uf490\ue092", num)) is spr\u1736)
									{
										num2 = 6;
										continue;
									}
									spr_u1C3E = spr_u1C3E2.ᜈ(PdfNamedAction.b("톂\ue084\uf486\ue688ﺊﾌ\uec8e\uf490\ue092", num)) as spr\u1C3E;
									num2 = 7;
									continue;
								}
								case 2:
									num2 = 0;
									continue;
								case 4:
								{
									spr\u1C3E spr_u1C3E2;
									if (spr_u1C3E2.ᜆ(PdfNamedAction.b("톂\ue084\uf486\ue688ﺊﾌ\uec8e\uf490\ue092", num)))
									{
										num2 = 10;
										continue;
									}
									break;
								}
								case 5:
								{
									KeyValuePair<spr\u2017, spr\u23E2> keyValuePair;
									spr\u1C3E spr_u1C3E2 = (keyValuePair.Value as spr\u1736).ᜅ() as spr\u1C3E;
									num2 = 11;
									continue;
								}
								case 6:
								{
									spr\u1C3E spr_u1C3E2;
									spr_u1C3E = (spr_u1C3E2.ᜈ(PdfNamedAction.b("톂\ue084\uf486\ue688ﺊﾌ\uec8e\uf490\ue092", num)) as spr\u1736).ᜅ() as spr\u1C3E;
									num2 = 13;
									continue;
								}
								case 7:
									goto IL_01C7;
								case 8:
									goto IL_0214;
								case 9:
								{
									KeyValuePair<spr\u2017, spr\u23E2> keyValuePair;
									if (keyValuePair.Value is spr\u1736)
									{
										num2 = 5;
										continue;
									}
									spr\u1C3E spr_u1C3E2 = keyValuePair.Value as spr\u1C3E;
									num2 = 8;
									continue;
								}
								case 10:
									num2 = 1;
									continue;
								case 11:
									goto IL_0214;
								case 13:
									goto IL_01C7;
								case 14:
								{
									if (!enumerator.MoveNext())
									{
										num2 = 2;
										continue;
									}
									KeyValuePair<spr\u2017, spr\u23E2> keyValuePair = enumerator.Current;
									num2 = 9;
									continue;
								}
								}
								goto IL_01C2;
								IL_01C7:
								sprỳ = sprᰖ.ᜀ(sprỳ, this.ᜁ(spr_u1C3E, A_0));
								sprỳ = sprᰖ.ᜀ(sprỳ, sprᰖ.ᜀ(spr_u1C3E));
								num2 = 3;
								continue;
								IL_01EE:
								num2 = 14;
								continue;
								IL_01C2:
								goto IL_01EE;
								IL_0214:
								num2 = 4;
							}
							IL_0362:
							goto IL_012B;
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
						goto IL_0375;
					case 2:
						if (spr_u != null)
						{
							num2 = 6;
							continue;
						}
						goto IL_012B;
					case 3:
						spr_u1C3E3 = (spr_u1C3E.ᜈ(PdfNamedAction.b("\udb82쪄\ue586\ue388\uee8a\uee8cﮎ", num)) as spr\u1736).ᜅ() as spr\u1C3E;
						num2 = 0;
						continue;
					case 4:
						goto IL_012B;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00D5;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							if (!spr_u1C3E.ᜆ(PdfNamedAction.b("\udb82쪄\ue586\ue388\uee8a\uee8cﮎ", num)))
							{
								num2 = 8;
								continue;
							}
							num2 = 10;
							continue;
						}
						break;
					case 6:
						sprỳ.ᜁ(PdfNamedAction.b("슂\ueb84\ue986\ue688ﾊﺌ", num), spr_u);
						num2 = 4;
						continue;
					case 7:
						if (spr_u1C3E != null)
						{
							num2 = 9;
							continue;
						}
						return sprỳ;
					case 8:
						return sprỳ;
					case 9:
						goto IL_0375;
					case 10:
						if (spr_u1C3E.ᜈ(PdfNamedAction.b("\udb82쪄\ue586\ue388\uee8a\uee8cﮎ", num)) is spr\u1736)
						{
							num2 = 3;
							continue;
						}
						spr_u1C3E3 = spr_u1C3E.ᜈ(PdfNamedAction.b("\udb82쪄\ue586\ue388\uee8a\uee8cﮎ", num)) as spr\u1C3E;
						num2 = 11;
						continue;
					case 11:
						goto IL_00AE;
					}
					break;
					IL_00D5:
					num2 = 1;
					continue;
					IL_00AE:
					spr_u1C3E = spr_u1C3E3.ᜈ(PdfNamedAction.b("톂\ue084\uf486\ue688ﺊﾌ\uec8e\uf490\ue092", num)) as spr\u1C3E;
					enumerator = spr_u1C3E3.\u1714().GetEnumerator();
					goto IL_00D5;
					IL_012B:
					num2 = 7;
					continue;
					IL_0375:
					num2 = 5;
				}
			}
			return sprỳ;
		}
		}
	}

	// Token: 0x06004C94 RID: 19604 RVA: 0x003DC5F8 File Offset: 0x003DB5F8
	internal static sprỳ ᜀ(sprỳ A_0, Dictionary<string, object> A_1)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (true)
			{
			}
			if (false)
			{
			}
			using (Dictionary<string, object>.Enumerator enumerator = A_1.GetEnumerator())
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 2;
						continue;
					case 2:
						goto IL_00A6;
					case 4:
					{
						if (!enumerator.MoveNext())
						{
							num = 0;
							continue;
						}
						KeyValuePair<string, object> keyValuePair = enumerator.Current;
						A_0.ᜁ(keyValuePair.Key, keyValuePair.Value);
						num = 1;
						continue;
					}
					}
					IL_0083:
					num = 4;
					continue;
					goto IL_0083;
				}
				IL_00A6:;
			}
			break;
		}
		}
		return A_0;
	}

	// Token: 0x06004C95 RID: 19605 RVA: 0x003DC6CC File Offset: 0x003DB6CC
	public static sprᰖ ᜀ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0070:
			num = 1;
			break;
		default:
			if (false)
			{
			}
			num = 2;
			break;
		}
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_004F;
			case 1:
				goto IL_0082;
			case 2:
				if (true)
				{
				}
				break;
			}
			if (sprᰖ.ᜀ != null)
			{
				goto IL_0084;
			}
			num = 0;
		}
		IL_004F:
		IL_0064:
		object obj;
		Monitor.Enter(obj = sprᰖ.ᜁ);
		goto IL_0070;
		IL_0082:
		try
		{
			sprᰖ.ᜀ = new sprᰖ();
			goto IL_0084;
		}
		finally
		{
			Monitor.Exit(obj);
		}
		goto IL_0064;
		IL_0084:
		return sprᰖ.ᜀ;
	}

	// Token: 0x06004C97 RID: 19607 RVA: 0x003DC788 File Offset: 0x003DB788
	// Note: this type is marked as 'beforefieldinit'.
	static sprᰖ()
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
		sprᰖ.ᜁ = new object();
	}

	// Token: 0x0400365B RID: 13915
	private static sprᰖ ᜀ;

	// Token: 0x0400365C RID: 13916
	private static object ᜁ;
}
