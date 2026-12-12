using System;
using System.Collections;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x020004AE RID: 1198
internal class spr\u22ED : spr៤
{
	// Token: 0x0600208F RID: 8335 RVA: 0x00196C4C File Offset: 0x00195C4C
	public spr\u22ED(spr\u20DA A_0)
		: base(A_0)
	{
		this.ᜂ = new spr\u22ED.ᜁ();
		this.ᜃ = new Hashtable();
	}

	// Token: 0x06002090 RID: 8336 RVA: 0x00196C78 File Offset: 0x00195C78
	public spr\u22ED(spr\u2579 A_0, uint A_1, uint A_2, uint A_3)
		: base(A_0, A_1, A_2, A_3)
	{
		this.ᜃ = new Hashtable();
		this.ᜄ = new byte[base.ᜦ()];
		long position = A_0.ᜀ().ᜁ().ᜀ()
			.Position;
		A_0.ᜀ().ᜁ().ᜀ()
			.Position = (long)((ulong)A_2);
		A_0.ᜀ().ᜁ().ᜀ()
			.Read(this.ᜄ, 0, (int)A_3);
		A_0.ᜀ().ᜁ().ᜀ()
			.Position = position;
	}

	// Token: 0x06002091 RID: 8337 RVA: 0x00196D10 File Offset: 0x00195D10
	internal override void ᜀ(spr\u2545 A_0)
	{
		int num = 4;
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜄ = new byte[base.ᜦ()];
				A_0.ᜀ((long)((ulong)base.ᜨ()));
				A_0.ᜁ((int)base.ᜦ()).CopyTo(this.ᜄ, 0);
				A_0.ᜀ((long)((ulong)base.ᜨ()));
				A_0.ᜄ();
				ushort num2 = A_0.ᜄ();
				this.ᜂ = new spr\u22ED.ᜁ();
				ushort num3 = A_0.ᜄ();
				int num4 = 0;
				int num5 = 17;
				for (;;)
				{
					spr\u22ED.ᜀ ᜀ;
					string text;
					switch (num5)
					{
					case 0:
						goto IL_022C;
					case 1:
						if (ᜀ.ᜀ == 2)
						{
							num5 = 4;
							continue;
						}
						spr\u2358.ᜀ(string.Format(PdfNamedAction.b("\ue181\ueb83\uf385\ue487\uee89겋\ue08dﾏ\ue691뒓\ue495ﶗﮙ\uf89b뺝캟쎡즣쎥\udba7誩쪫솭슯銱쾳蚵얷骹첻튽ꆿ뛁ꋃ꧅뫇Ꟊ", num), ᜀ.ᜀ));
						num5 = 16;
						continue;
					case 2:
						goto IL_018F;
					case 3:
						goto IL_028E;
					case 4:
						num5 = 9;
						continue;
					case 5:
						if (ᜀ.ᜀ == 3)
						{
							num5 = 20;
							continue;
						}
						num5 = 1;
						continue;
					case 6:
						goto IL_018F;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_022C;
						default:
							if (false)
							{
							}
							if (ᜀ.ᜁ == 1)
							{
								num5 = 24;
								continue;
							}
							num5 = 8;
							continue;
						}
						break;
					case 8:
						if (ᜀ.ᜁ == 2)
						{
							num5 = 22;
							continue;
						}
						goto IL_018F;
					case 9:
						if (ᜀ.ᜁ == 0)
						{
							num5 = 11;
							continue;
						}
						num5 = 7;
						continue;
					case 10:
						goto IL_0220;
					case 11:
						text = PdfNamedAction.b("\uf781\uf783ꮅ\ue987黎\uef8b\ue78d憐", num);
						num5 = 21;
						continue;
					case 12:
						goto IL_018F;
					case 13:
						if (ᜀ.ᜀ == 0)
						{
							num5 = 14;
							continue;
						}
						num5 = 15;
						continue;
					case 14:
						text = PdfNamedAction.b("\uf781\uf083\ue085ꖇ뮉몋\uec8d\uf58f", num);
						num5 = 6;
						continue;
					case 15:
						if (ᜀ.ᜀ != 1)
						{
							num5 = 23;
							continue;
						}
						goto IL_018F;
					case 16:
						goto IL_028E;
					case 17:
						goto IL_0220;
					case 18:
						goto IL_018F;
					case 19:
						goto IL_023F;
					case 20:
						if (true)
						{
						}
						text = PdfNamedAction.b("\uf781\uf083\ue085ꖇ뮉몋\uec8d\uf58f", num);
						num5 = 2;
						continue;
					case 21:
						goto IL_018F;
					case 22:
						text = PdfNamedAction.b("쮁힃즅ꖇ늉뒋뮍ꦏ뾑ꖓ", num);
						num5 = 12;
						continue;
					case 23:
						num5 = 5;
						continue;
					case 24:
						text = PdfNamedAction.b("쮁힃즅ꖇ뮉벋뢍\ua48f꒑릓쎕\udb97즙놛겝", num);
						num5 = 18;
						continue;
					}
					break;
					IL_018F:
					long num6 = A_0.ᜊ();
					int num7;
					A_0.ᜀ((long)((ulong)(base.ᜨ() + (uint)num3) + (ulong)((long)num7)));
					int num8;
					ᜀ.ᜄ = A_0.ᜀ(num8, text, true);
					this.ᜀ(ᜀ, true);
					A_0.ᜀ(num6);
					num5 = 3;
					continue;
					IL_0220:
					num5 = 0;
					continue;
					IL_022C:
					if (num4 >= (int)num2)
					{
						num5 = 19;
						continue;
					}
					ᜀ = new spr\u22ED.ᜀ();
					ᜀ.ᜀ = A_0.ᜄ();
					ᜀ.ᜁ = A_0.ᜄ();
					ᜀ.ᜂ = A_0.ᜄ();
					ᜀ.ᜃ = A_0.ᜄ();
					num8 = (int)A_0.ᜄ();
					num7 = (int)A_0.ᜄ();
					text = PdfNamedAction.b("쮁힃즅ꖇ늉뒋뮍ꦏ뾑ꖓ", num);
					num5 = 13;
					continue;
					IL_028E:
					num4++;
					num5 = 10;
				}
			}
			IL_023F:
			base.ᜀ(A_0);
			return;
		}
	}

	// Token: 0x06002092 RID: 8338 RVA: 0x00197110 File Offset: 0x00196110
	internal override void ᜀ(out byte[] A_0, out uint A_1, out uint A_2)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			for (;;)
			{
				MemoryStream memoryStream;
				switch (num2)
				{
				case 0:
					goto IL_062B;
				case 1:
					return;
				case 2:
					try
					{
						spr\u21CE spr_u21CE = new spr\u21CE(memoryStream, true);
						try
						{
							for (;;)
							{
								string text = this.ᜀ(spr\u22ED.NameID.FullName);
								num2 = 6;
								for (;;)
								{
									IEnumerator enumerator;
									int num3;
									IEnumerator enumerator2;
									switch (num2)
									{
									case 0:
										try
										{
											num2 = 3;
											for (;;)
											{
												switch (num2)
												{
												case 0:
													num2 = 2;
													continue;
												case 1:
												{
													if (!enumerator.MoveNext())
													{
														num2 = 0;
														continue;
													}
													string text2 = (string)enumerator.Current;
													spr\u22ED.ᜀ ᜀ = (spr\u22ED.ᜀ)this.ᜂ[text2];
													spr_u21CE.ᜁ(ᜀ.ᜀ);
													spr_u21CE.ᜁ(ᜀ.ᜁ);
													spr_u21CE.ᜁ(ᜀ.ᜂ);
													spr_u21CE.ᜁ(ᜀ.ᜃ);
													num2 = 4;
													continue;
												}
												case 2:
													goto IL_0222;
												case 4:
												{
													spr\u22ED.ᜀ ᜀ;
													if (ᜀ.ᜀ == 3)
													{
														num2 = 5;
														continue;
													}
													spr_u21CE.ᜁ((ushort)ᜀ.ᜄ.Length);
													spr_u21CE.ᜁ((ushort)num3);
													num3 += ᜀ.ᜄ.Length;
													num2 = 7;
													continue;
												}
												case 5:
												{
													spr\u22ED.ᜀ ᜀ;
													spr_u21CE.ᜁ((ushort)(ᜀ.ᜄ.Length * 2));
													spr_u21CE.ᜁ((ushort)num3);
													num3 += ᜀ.ᜄ.Length * 2;
													num2 = 6;
													continue;
												}
												}
												IL_0175:
												num2 = 1;
												continue;
												goto IL_0175;
											}
											IL_0222:
											goto IL_0416;
										}
										finally
										{
											for (;;)
											{
												IDisposable disposable = enumerator as IDisposable;
												num2 = 1;
												for (;;)
												{
													switch (num2)
													{
													case 0:
														disposable.Dispose();
														num2 = 2;
														continue;
													case 1:
														if (disposable != null)
														{
															num2 = 0;
															continue;
														}
														goto IL_026F;
													case 2:
														goto IL_026D;
													}
													break;
												}
											}
											IL_026D:
											IL_026F:;
										}
										goto IL_0270;
									case 1:
										text = this.ᜀ(spr\u22ED.NameID.FontFamily);
										num2 = 7;
										continue;
									case 2:
										goto IL_058C;
									case 3:
										if (text == null)
										{
											num2 = 5;
											continue;
										}
										goto IL_0475;
									case 4:
										goto IL_0475;
									case 5:
										text = Guid.NewGuid().ToString();
										num2 = 4;
										continue;
									case 6:
										if (text == null)
										{
											num2 = 1;
											continue;
										}
										goto IL_0270;
									case 7:
										goto IL_0270;
									case 8:
										try
										{
											num2 = 5;
											for (;;)
											{
												switch (num2)
												{
												case 0:
												{
													spr\u22ED.ᜀ ᜀ2;
													spr_u21CE.ᜀ(ᜀ2.ᜄ, PdfNamedAction.b("ﾉ\uf88b\ue88d붏ꎑꊓ\uf495ﶗ", num));
													num2 = 6;
													continue;
												}
												case 1:
													goto IL_03C8;
												case 2:
												{
													spr\u22ED.ᜀ ᜀ2;
													if (ᜀ2.ᜀ == 1)
													{
														num2 = 3;
														continue;
													}
													break;
												}
												case 3:
												{
													spr\u22ED.ᜀ ᜀ2;
													spr_u21CE.ᜀ(ᜀ2.ᜄ, PdfNamedAction.b("쮉\udf8b춍\ud98f\udb91", num));
													num2 = 4;
													continue;
												}
												case 7:
													num2 = 1;
													continue;
												case 8:
												{
													spr\u22ED.ᜀ ᜀ2;
													if (ᜀ2.ᜀ == 3)
													{
														num2 = 0;
														continue;
													}
													num2 = 2;
													continue;
												}
												case 9:
												{
													if (!enumerator2.MoveNext())
													{
														num2 = 7;
														continue;
													}
													string text3 = (string)enumerator2.Current;
													spr\u22ED.ᜀ ᜀ2 = (spr\u22ED.ᜀ)this.ᜂ[text3];
													num2 = 8;
													continue;
												}
												}
												IL_0396:
												num2 = 9;
												continue;
												goto IL_0396;
											}
											IL_03C8:
											goto IL_0575;
										}
										finally
										{
											for (;;)
											{
												IDisposable disposable2 = enumerator2 as IDisposable;
												num2 = 2;
												for (;;)
												{
													switch (num2)
													{
													case 0:
														disposable2.Dispose();
														num2 = 1;
														continue;
													case 1:
														goto IL_0413;
													case 2:
														if (disposable2 != null)
														{
															num2 = 0;
															continue;
														}
														goto IL_0415;
													}
													break;
												}
											}
											IL_0413:
											IL_0415:;
										}
										goto IL_0416;
										IL_0575:
										base.ᜀ(spr_u21CE, memoryStream, out A_0, out A_1, out A_2);
										num2 = 2;
										continue;
									}
									break;
									IL_0270:
									num2 = 3;
									continue;
									IL_0416:
									enumerator2 = this.ᜂ.Keys.GetEnumerator();
									num2 = 8;
									continue;
									IL_0475:
									this.ᜀ(1, text, false);
									this.ᜀ(2, PdfNamedAction.b("\ud889\ue98b\ue98d\ue58fﺑ\uf593\ue495", num), false);
									this.ᜀ(3, text, false);
									this.ᜀ(4, text, false);
									this.ᜀ(5, PdfNamedAction.b("\udc89\ue98bﲍ\ue38fﮑﮓ\uf895뢗ꮙ늛꾝", num), false);
									this.ᜀ(6, text, false);
									this.ᜁ(1, text, false);
									this.ᜁ(2, PdfNamedAction.b("\ud889\ue98b\ue98d\ue58fﺑ\uf593\ue495", num), false);
									this.ᜁ(3, text, false);
									this.ᜁ(4, text, false);
									this.ᜁ(5, PdfNamedAction.b("\udc89\ue98bﲍ\ue38fﮑﮓ\uf895뢗ꮙ늛꾝", num), false);
									this.ᜁ(6, text, false);
									num3 = 0;
									int num4 = 12;
									int num5 = 6;
									spr_u21CE.ᜁ(0);
									spr_u21CE.ᜁ((ushort)this.ᜂ.Count);
									spr_u21CE.ᜁ((ushort)(num4 * this.ᜂ.Count + num5));
									enumerator = this.ᜂ.Keys.GetEnumerator();
									num2 = 0;
								}
							}
							IL_058C:;
						}
						finally
						{
							num2 = 0;
							for (;;)
							{
								switch (num2)
								{
								case 1:
									goto IL_05C9;
								case 2:
									((IDisposable)spr_u21CE).Dispose();
									num2 = 1;
									continue;
								}
								if (spr_u21CE == null)
								{
									break;
								}
								num2 = 2;
							}
							IL_05C9:;
						}
						return;
					}
					finally
					{
						num2 = 1;
						for (;;)
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_062A;
							default:
								if (false)
								{
								}
								switch (num2)
								{
								case 0:
									goto IL_0628;
								case 2:
									((IDisposable)memoryStream).Dispose();
									num2 = 0;
									continue;
								}
								if (memoryStream == null)
								{
									goto IL_062A;
								}
								num2 = 2;
								break;
							}
						}
						IL_0628:
						IL_062A:;
					}
					goto IL_062B;
				}
				if (true)
				{
				}
				if (base.ᜤ())
				{
					num2 = 0;
					continue;
				}
				base.ᜀ(out A_0, out A_1, out A_2);
				num2 = 1;
				continue;
				IL_062B:
				memoryStream = new MemoryStream();
				num2 = 2;
			}
			return;
		}
		}
	}

	// Token: 0x06002093 RID: 8339 RVA: 0x001977DC File Offset: 0x001967DC
	private void ᜁ(int A_0, string A_1, bool A_2)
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
		this.ᜀ(1033, A_0, 3, 1, A_1, A_2);
	}

	// Token: 0x06002094 RID: 8340 RVA: 0x00197828 File Offset: 0x00196828
	private void ᜀ(int A_0, string A_1, bool A_2)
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
		this.ᜀ(0, A_0, 1, 0, A_1, A_2);
	}

	// Token: 0x06002095 RID: 8341 RVA: 0x00197870 File Offset: 0x00196870
	private void ᜀ(int A_0, int A_1, int A_2, int A_3, string A_4, bool A_5)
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
		this.ᜀ(new spr\u22ED.ᜀ
		{
			ᜂ = (ushort)A_0,
			ᜃ = (ushort)A_1,
			ᜀ = (ushort)A_2,
			ᜁ = (ushort)A_3,
			ᜄ = A_4
		}, A_5);
	}

	// Token: 0x06002096 RID: 8342 RVA: 0x001978E4 File Offset: 0x001968E4
	internal void ᜀ(string A_0)
	{
		int num = 10;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		this.ᜂ.Clear();
		this.ᜃ.Clear();
		this.ᜀ(spr\u22ED.NameID.FontFamily, A_0);
		this.ᜀ(spr\u22ED.NameID.FullName, A_0);
		this.ᜀ(spr\u22ED.NameID.PostScriptName, A_0.Replace(PdfNamedAction.b("ꢇ", num), ""));
		base.ᜀ(true);
	}

	// Token: 0x06002097 RID: 8343 RVA: 0x00197978 File Offset: 0x00196978
	private void ᜀ(spr\u22ED.ᜀ A_0, bool A_1)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0121;
				default:
					if (false)
					{
					}
					if (!this.ᜃ.ContainsKey(A_0.ᜃ))
					{
						num = 4;
						continue;
					}
					goto IL_0131;
				}
				break;
			case 2:
				this.ᜂ.ᜂ(A_0);
				this.ᜂ.ᜃ(A_0);
				goto IL_0121;
			case 3:
				goto IL_0107;
			case 4:
				this.ᜃ.Add(A_0.ᜃ, new ArrayList());
				num = 3;
				continue;
			case 5:
				num = 7;
				continue;
			case 6:
				goto IL_004C;
			case 7:
				if (A_1)
				{
					num = 2;
					continue;
				}
				goto IL_004C;
			case 8:
				goto IL_004C;
			}
			if (this.ᜂ.ᜁ(A_0))
			{
				num = 5;
				continue;
			}
			this.ᜂ.ᜃ(A_0);
			num = 6;
			continue;
			IL_004C:
			num = 1;
			continue;
			IL_0121:
			num = 8;
		}
		IL_0107:
		IL_0131:
		((ArrayList)this.ᜃ[A_0.ᜃ]).Add(A_0);
	}

	// Token: 0x06002098 RID: 8344 RVA: 0x00197AD8 File Offset: 0x00196AD8
	public spr\u17DD ᜁ(spr\u22ED.NameID A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 1;
			for (;;)
			{
				spr\u17DD spr_u17DD;
				IEnumerator enumerator;
				switch (num)
				{
				case 0:
					goto IL_0055;
				case 2:
					try
					{
						num = 4;
						for (;;)
						{
							switch (num)
							{
							case 0:
							{
								spr\u22ED.ᜀ ᜀ;
								if ((int)ᜀ.ᜀ == spr\u23A2.ᜀ().ᜁ())
								{
									num = 1;
									continue;
								}
								break;
							}
							case 1:
							{
								spr\u22ED.ᜀ ᜀ;
								spr_u17DD.ᜀ(ᜀ.ᜄ, (spr\u17DD.LanguageID)ᜀ.ᜂ);
								num = 2;
								continue;
							}
							case 3:
								goto IL_0104;
							case 5:
							{
								if (!enumerator.MoveNext())
								{
									num = 6;
									continue;
								}
								spr\u22ED.ᜀ ᜀ = (spr\u22ED.ᜀ)enumerator.Current;
								num = 0;
								continue;
							}
							case 6:
								num = 3;
								continue;
							}
							IL_00BC:
							num = 5;
							continue;
							goto IL_00BC;
						}
						IL_0104:
						return spr_u17DD;
					}
					finally
					{
						for (;;)
						{
							IL_011E:
							if (true)
							{
							}
							IDisposable disposable = enumerator as IDisposable;
							for (;;)
							{
								num = 0;
								for (;;)
								{
									switch (num)
									{
									case 0:
										if (disposable != null)
										{
											num = 1;
											continue;
										}
										goto IL_0158;
									case 1:
										disposable.Dispose();
										num = 2;
										continue;
									case 2:
										goto IL_0156;
									}
									goto IL_011E;
								}
								IL_0158:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									continue;
								default:
									goto IL_016E;
								}
								IL_0156:
								goto IL_0158;
							}
						}
						IL_016E:
						if (false)
						{
						}
					}
					goto IL_0175;
				}
				if (!this.ᜃ.ContainsKey((ushort)A_0))
				{
					num = 0;
					continue;
				}
				IL_0175:
				spr_u17DD = new spr\u17DD();
				ArrayList arrayList = (ArrayList)this.ᜃ[(ushort)A_0];
				enumerator = arrayList.GetEnumerator();
				num = 2;
			}
			IL_0055:
			return null;
		}
		}
	}

	// Token: 0x06002099 RID: 8345 RVA: 0x00197CA4 File Offset: 0x00196CA4
	public void ᜀ(spr\u22ED.NameID A_0, string A_1)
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
		this.ᜁ((int)A_0, A_1, true);
		this.ᜀ((int)A_0, A_1, true);
	}

	// Token: 0x0600209A RID: 8346 RVA: 0x00197CF4 File Offset: 0x00196CF4
	public string ᜀ(spr\u22ED.NameID A_0)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			int num = 0;
			ArrayList arrayList;
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_020F;
				case 2:
					goto IL_0053;
				}
				if (!this.ᜃ.ContainsKey((ushort)A_0))
				{
					num = 2;
				}
				else
				{
					arrayList = (ArrayList)this.ᜃ[(ushort)A_0];
					IEnumerator enumerator = arrayList.GetEnumerator();
					num = 1;
				}
			}
			IL_0053:
			IL_01C7:
			return null;
			IL_020F:
			try
			{
				num = 6;
				string text;
				for (;;)
				{
					spr\u22ED.ᜀ ᜀ;
					switch (num)
					{
					case 0:
						goto IL_0098;
					case 1:
						goto IL_00A8;
					case 2:
						num = 9;
						continue;
					case 3:
						if (ᜀ.ᜂ == 2057)
						{
							num = 0;
							continue;
						}
						break;
					case 4:
						num = 7;
						continue;
					case 5:
					{
						IEnumerator enumerator;
						if (!enumerator.MoveNext())
						{
							num = 4;
							continue;
						}
						ᜀ = (spr\u22ED.ᜀ)enumerator.Current;
						num = 8;
						continue;
					}
					case 7:
						goto IL_0161;
					case 8:
						if ((int)ᜀ.ᜀ == spr\u23A2.ᜀ().ᜁ())
						{
							num = 2;
							continue;
						}
						break;
					case 9:
						if (ᜀ.ᜂ != 1033)
						{
							num = 10;
							continue;
						}
						goto IL_0098;
					case 10:
						num = 3;
						continue;
					}
					goto IL_0096;
					IL_0098:
					text = ᜀ.ᜄ;
					num = 1;
					continue;
					IL_00AD:
					num = 5;
					continue;
					IL_0096:
					goto IL_00AD;
				}
				IL_00A8:
				return text;
				IL_0161:
				goto IL_01C9;
			}
			finally
			{
				for (;;)
				{
					IL_0178:
					IEnumerator enumerator;
					IDisposable disposable = enumerator as IDisposable;
					for (;;)
					{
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
								goto IL_01AA;
							case 2:
								goto IL_01A8;
							}
							goto IL_0178;
						}
						IL_01AA:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							goto IL_01C0;
						}
						IL_01A8:
						goto IL_01AA;
					}
				}
				IL_01C0:
				if (false)
				{
				}
			}
			goto IL_01C7;
			IL_01C9:
			return ((spr\u22ED.ᜀ)arrayList[0]).ᜄ;
		}
		}
	}

	// Token: 0x04001BC5 RID: 7109
	public new const string ᜀ = "name";

	// Token: 0x04001BC6 RID: 7110
	public new const string ᜁ = "name";

	// Token: 0x04001BC7 RID: 7111
	private spr\u22ED.ᜁ ᜂ;

	// Token: 0x04001BC8 RID: 7112
	private Hashtable ᜃ;

	// Token: 0x04001BC9 RID: 7113
	private byte[] ᜄ;

	// Token: 0x020004AF RID: 1199
	private new class ᜀ
	{
		// Token: 0x04001BCA RID: 7114
		public ushort ᜀ;

		// Token: 0x04001BCB RID: 7115
		public ushort ᜁ;

		// Token: 0x04001BCC RID: 7116
		public ushort ᜂ;

		// Token: 0x04001BCD RID: 7117
		public ushort ᜃ;

		// Token: 0x04001BCE RID: 7118
		public string ᜄ;
	}

	// Token: 0x020004B0 RID: 1200
	public enum PlatformIDEnum
	{
		// Token: 0x04001BD0 RID: 7120
		AppleUnicode,
		// Token: 0x04001BD1 RID: 7121
		Macintosh,
		// Token: 0x04001BD2 RID: 7122
		ISO,
		// Token: 0x04001BD3 RID: 7123
		Microsoft
	}

	// Token: 0x020004B1 RID: 1201
	public enum UnicodePlatformSpecificID
	{
		// Token: 0x04001BD5 RID: 7125
		Default,
		// Token: 0x04001BD6 RID: 7126
		Version1_1,
		// Token: 0x04001BD7 RID: 7127
		ISO10646_1993,
		// Token: 0x04001BD8 RID: 7128
		Unicode2_0
	}

	// Token: 0x020004B2 RID: 1202
	public enum MacPlatformSpecificID
	{
		// Token: 0x04001BDA RID: 7130
		Roman,
		// Token: 0x04001BDB RID: 7131
		Japanese,
		// Token: 0x04001BDC RID: 7132
		Traditional_Chinese,
		// Token: 0x04001BDD RID: 7133
		Korean,
		// Token: 0x04001BDE RID: 7134
		Arabic,
		// Token: 0x04001BDF RID: 7135
		Hebrew,
		// Token: 0x04001BE0 RID: 7136
		Greek,
		// Token: 0x04001BE1 RID: 7137
		Russian,
		// Token: 0x04001BE2 RID: 7138
		RSymbol,
		// Token: 0x04001BE3 RID: 7139
		Devanagari,
		// Token: 0x04001BE4 RID: 7140
		Gurmukhi,
		// Token: 0x04001BE5 RID: 7141
		Gujarati,
		// Token: 0x04001BE6 RID: 7142
		Oriya,
		// Token: 0x04001BE7 RID: 7143
		Bengali,
		// Token: 0x04001BE8 RID: 7144
		Tamil,
		// Token: 0x04001BE9 RID: 7145
		Telugu,
		// Token: 0x04001BEA RID: 7146
		Kannada,
		// Token: 0x04001BEB RID: 7147
		Malayalam,
		// Token: 0x04001BEC RID: 7148
		Sinhalese,
		// Token: 0x04001BED RID: 7149
		Burmese,
		// Token: 0x04001BEE RID: 7150
		Khmer,
		// Token: 0x04001BEF RID: 7151
		Thai,
		// Token: 0x04001BF0 RID: 7152
		Laotian,
		// Token: 0x04001BF1 RID: 7153
		Georgian,
		// Token: 0x04001BF2 RID: 7154
		Armenian,
		// Token: 0x04001BF3 RID: 7155
		Simplified_Chinese,
		// Token: 0x04001BF4 RID: 7156
		Tibetan,
		// Token: 0x04001BF5 RID: 7157
		Mongolian,
		// Token: 0x04001BF6 RID: 7158
		Geez,
		// Token: 0x04001BF7 RID: 7159
		Slavic,
		// Token: 0x04001BF8 RID: 7160
		Vietnamese,
		// Token: 0x04001BF9 RID: 7161
		Sindhi,
		// Token: 0x04001BFA RID: 7162
		Uninterpreted
	}

	// Token: 0x020004B3 RID: 1203
	public enum NameID : ushort
	{
		// Token: 0x04001BFC RID: 7164
		CopyrightNotice,
		// Token: 0x04001BFD RID: 7165
		FontFamily,
		// Token: 0x04001BFE RID: 7166
		FontSubfamily,
		// Token: 0x04001BFF RID: 7167
		UniqueFontID,
		// Token: 0x04001C00 RID: 7168
		FullName,
		// Token: 0x04001C01 RID: 7169
		Version,
		// Token: 0x04001C02 RID: 7170
		PostScriptName,
		// Token: 0x04001C03 RID: 7171
		TrademarkNotice,
		// Token: 0x04001C04 RID: 7172
		ManufacturerName,
		// Token: 0x04001C05 RID: 7173
		DesignerName,
		// Token: 0x04001C06 RID: 7174
		Description,
		// Token: 0x04001C07 RID: 7175
		URLVendor,
		// Token: 0x04001C08 RID: 7176
		URLDesigner,
		// Token: 0x04001C09 RID: 7177
		LicenseDescription,
		// Token: 0x04001C0A RID: 7178
		LicenseInfoUrl,
		// Token: 0x04001C0B RID: 7179
		PreferredFamily = 16,
		// Token: 0x04001C0C RID: 7180
		PreferredSubfamily,
		// Token: 0x04001C0D RID: 7181
		CompatibleFull,
		// Token: 0x04001C0E RID: 7182
		SampleText
	}

	// Token: 0x020004B4 RID: 1204
	public enum MSLanguageID
	{
		// Token: 0x04001C10 RID: 7184
		English_American = 1033,
		// Token: 0x04001C11 RID: 7185
		English_British = 2057,
		// Token: 0x04001C12 RID: 7186
		English_Australian = 3081,
		// Token: 0x04001C13 RID: 7187
		English_Canadian = 4105,
		// Token: 0x04001C14 RID: 7188
		English_NewZealand = 5129
	}

	// Token: 0x020004B5 RID: 1205
	public enum MSPlatformSpecificID
	{
		// Token: 0x04001C16 RID: 7190
		Symbol,
		// Token: 0x04001C17 RID: 7191
		Unicode_BMP_UCS2,
		// Token: 0x04001C18 RID: 7192
		ShiftJIS,
		// Token: 0x04001C19 RID: 7193
		PRC,
		// Token: 0x04001C1A RID: 7194
		Big5,
		// Token: 0x04001C1B RID: 7195
		Wansung,
		// Token: 0x04001C1C RID: 7196
		Johab,
		// Token: 0x04001C1D RID: 7197
		Reserved1,
		// Token: 0x04001C1E RID: 7198
		Reserved2,
		// Token: 0x04001C1F RID: 7199
		Reserved3,
		// Token: 0x04001C20 RID: 7200
		Unicode_UCS4
	}

	// Token: 0x020004B6 RID: 1206
	public enum MacLanguageID
	{
		// Token: 0x04001C22 RID: 7202
		English,
		// Token: 0x04001C23 RID: 7203
		French,
		// Token: 0x04001C24 RID: 7204
		German,
		// Token: 0x04001C25 RID: 7205
		Italian,
		// Token: 0x04001C26 RID: 7206
		Dutch,
		// Token: 0x04001C27 RID: 7207
		Swedish,
		// Token: 0x04001C28 RID: 7208
		Spanish,
		// Token: 0x04001C29 RID: 7209
		Danish,
		// Token: 0x04001C2A RID: 7210
		Portuguese,
		// Token: 0x04001C2B RID: 7211
		Norwegian,
		// Token: 0x04001C2C RID: 7212
		Hebrew,
		// Token: 0x04001C2D RID: 7213
		Japanese,
		// Token: 0x04001C2E RID: 7214
		Arabic,
		// Token: 0x04001C2F RID: 7215
		Finnish,
		// Token: 0x04001C30 RID: 7216
		Greek,
		// Token: 0x04001C31 RID: 7217
		Icelandic,
		// Token: 0x04001C32 RID: 7218
		Maltese,
		// Token: 0x04001C33 RID: 7219
		Turkish,
		// Token: 0x04001C34 RID: 7220
		Croatian,
		// Token: 0x04001C35 RID: 7221
		Chinese_traditional,
		// Token: 0x04001C36 RID: 7222
		Urdu,
		// Token: 0x04001C37 RID: 7223
		Hindi,
		// Token: 0x04001C38 RID: 7224
		Thai,
		// Token: 0x04001C39 RID: 7225
		Korean,
		// Token: 0x04001C3A RID: 7226
		Lithuanian,
		// Token: 0x04001C3B RID: 7227
		Polish,
		// Token: 0x04001C3C RID: 7228
		Hungarian,
		// Token: 0x04001C3D RID: 7229
		Estonian,
		// Token: 0x04001C3E RID: 7230
		Latvian,
		// Token: 0x04001C3F RID: 7231
		Sami,
		// Token: 0x04001C40 RID: 7232
		Faroese,
		// Token: 0x04001C41 RID: 7233
		Farsi_Persian,
		// Token: 0x04001C42 RID: 7234
		Russian,
		// Token: 0x04001C43 RID: 7235
		Chinese_simplified,
		// Token: 0x04001C44 RID: 7236
		Flemish,
		// Token: 0x04001C45 RID: 7237
		Irish_Gaelic,
		// Token: 0x04001C46 RID: 7238
		Albanian,
		// Token: 0x04001C47 RID: 7239
		Romanian,
		// Token: 0x04001C48 RID: 7240
		Czech,
		// Token: 0x04001C49 RID: 7241
		Slovak,
		// Token: 0x04001C4A RID: 7242
		Slovenian,
		// Token: 0x04001C4B RID: 7243
		Yiddish,
		// Token: 0x04001C4C RID: 7244
		Serbian,
		// Token: 0x04001C4D RID: 7245
		Macedonian,
		// Token: 0x04001C4E RID: 7246
		Bulgarian,
		// Token: 0x04001C4F RID: 7247
		Ukrainian,
		// Token: 0x04001C50 RID: 7248
		Byelorussian,
		// Token: 0x04001C51 RID: 7249
		Uzbek,
		// Token: 0x04001C52 RID: 7250
		Kazakh,
		// Token: 0x04001C53 RID: 7251
		Azerbaijani_Cyrillic_script,
		// Token: 0x04001C54 RID: 7252
		Azerbaijani_Arabic_script,
		// Token: 0x04001C55 RID: 7253
		Armenian,
		// Token: 0x04001C56 RID: 7254
		Georgian,
		// Token: 0x04001C57 RID: 7255
		Moldavian,
		// Token: 0x04001C58 RID: 7256
		Kirghiz,
		// Token: 0x04001C59 RID: 7257
		Tajiki,
		// Token: 0x04001C5A RID: 7258
		Turkmen,
		// Token: 0x04001C5B RID: 7259
		Mongolian_Mongolian_script,
		// Token: 0x04001C5C RID: 7260
		Mongolian_Cyrillic_script,
		// Token: 0x04001C5D RID: 7261
		Pashto,
		// Token: 0x04001C5E RID: 7262
		Kurdish,
		// Token: 0x04001C5F RID: 7263
		Kashmiri,
		// Token: 0x04001C60 RID: 7264
		Sindhi,
		// Token: 0x04001C61 RID: 7265
		Tibetan,
		// Token: 0x04001C62 RID: 7266
		Nepali,
		// Token: 0x04001C63 RID: 7267
		Sanskrit,
		// Token: 0x04001C64 RID: 7268
		Marathi,
		// Token: 0x04001C65 RID: 7269
		Bengali,
		// Token: 0x04001C66 RID: 7270
		Assamese,
		// Token: 0x04001C67 RID: 7271
		Gujarati,
		// Token: 0x04001C68 RID: 7272
		Punjabi,
		// Token: 0x04001C69 RID: 7273
		Oriya,
		// Token: 0x04001C6A RID: 7274
		Malayalam,
		// Token: 0x04001C6B RID: 7275
		Kannada,
		// Token: 0x04001C6C RID: 7276
		Tamil,
		// Token: 0x04001C6D RID: 7277
		Telugu,
		// Token: 0x04001C6E RID: 7278
		Sinhalese,
		// Token: 0x04001C6F RID: 7279
		Burmese,
		// Token: 0x04001C70 RID: 7280
		Khmer,
		// Token: 0x04001C71 RID: 7281
		Lao,
		// Token: 0x04001C72 RID: 7282
		Vietnamese,
		// Token: 0x04001C73 RID: 7283
		Indonesian,
		// Token: 0x04001C74 RID: 7284
		Tagalog,
		// Token: 0x04001C75 RID: 7285
		Malay_Roman_script,
		// Token: 0x04001C76 RID: 7286
		Malay_Arabic_script,
		// Token: 0x04001C77 RID: 7287
		Amharic,
		// Token: 0x04001C78 RID: 7288
		Tigrinya,
		// Token: 0x04001C79 RID: 7289
		Galla,
		// Token: 0x04001C7A RID: 7290
		Somali,
		// Token: 0x04001C7B RID: 7291
		Swahili,
		// Token: 0x04001C7C RID: 7292
		Kinyarwanda_Ruanda,
		// Token: 0x04001C7D RID: 7293
		Rundi,
		// Token: 0x04001C7E RID: 7294
		Nyanja_Chewa,
		// Token: 0x04001C7F RID: 7295
		Malagasy,
		// Token: 0x04001C80 RID: 7296
		Esperanto,
		// Token: 0x04001C81 RID: 7297
		Welsh = 128,
		// Token: 0x04001C82 RID: 7298
		Basque,
		// Token: 0x04001C83 RID: 7299
		Catalan,
		// Token: 0x04001C84 RID: 7300
		Latin,
		// Token: 0x04001C85 RID: 7301
		Quechua,
		// Token: 0x04001C86 RID: 7302
		Guarani,
		// Token: 0x04001C87 RID: 7303
		Aymara,
		// Token: 0x04001C88 RID: 7304
		Tatar,
		// Token: 0x04001C89 RID: 7305
		Uighur,
		// Token: 0x04001C8A RID: 7306
		Dzongkha,
		// Token: 0x04001C8B RID: 7307
		Javanese_Roman_script,
		// Token: 0x04001C8C RID: 7308
		Sundanese_Roman_script,
		// Token: 0x04001C8D RID: 7309
		Galician,
		// Token: 0x04001C8E RID: 7310
		Afrikaans,
		// Token: 0x04001C8F RID: 7311
		Breton,
		// Token: 0x04001C90 RID: 7312
		Inuktitut,
		// Token: 0x04001C91 RID: 7313
		Scottish_Gaelic,
		// Token: 0x04001C92 RID: 7314
		Manx_Gaelic,
		// Token: 0x04001C93 RID: 7315
		Irish_Gaelic_with_dot_above,
		// Token: 0x04001C94 RID: 7316
		Tongan,
		// Token: 0x04001C95 RID: 7317
		Greek_polytonic,
		// Token: 0x04001C96 RID: 7318
		Greenlandic,
		// Token: 0x04001C97 RID: 7319
		Azerbaijani_Roman_script
	}

	// Token: 0x020004B7 RID: 1207
	private new class ᜁ : Hashtable
	{
		// Token: 0x0600209C RID: 8348 RVA: 0x00197F48 File Offset: 0x00196F48
		public void ᜃ(spr\u22ED.ᜀ A_0)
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
			string text = this.ᜀ(A_0);
			this.Add(text, A_0);
		}

		// Token: 0x0600209D RID: 8349 RVA: 0x00197F94 File Offset: 0x00196F94
		public bool ᜁ(spr\u22ED.ᜀ A_0)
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
			string text = this.ᜀ(A_0);
			return this.ContainsKey(text);
		}

		// Token: 0x0600209E RID: 8350 RVA: 0x00197FE0 File Offset: 0x00196FE0
		public void ᜂ(spr\u22ED.ᜀ A_0)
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
			string text = this.ᜀ(A_0);
			this.Remove(text);
		}

		// Token: 0x0600209F RID: 8351 RVA: 0x0019802C File Offset: 0x0019702C
		private string ᜀ(spr\u22ED.ᜀ A_0)
		{
			int num = 3;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return string.Format(PdfNamedAction.b("婢뎂\uf884\ud886\uf288몊\uf08c킎\uea90ꆒ\ue894좖\ue298ꢚ\ue09c", num), new object[] { A_0.ᜃ, A_0.ᜀ, A_0.ᜁ, A_0.ᜂ });
		}
	}
}
