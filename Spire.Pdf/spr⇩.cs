using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Font.Type1.Internals.Parsing.Objects;

// Token: 0x0200052A RID: 1322
internal class spr\u21E9 : spr\u21C6, sprᬫ
{
	// Token: 0x060023E1 RID: 9185 RVA: 0x001BC058 File Offset: 0x001BB058
	public spr\u21E9()
	{
		this.ᜅ = new spr\u1DAA();
	}

	// Token: 0x060023E2 RID: 9186 RVA: 0x001BC078 File Offset: 0x001BB078
	public spr\u2392 ᜁ(sprᢻ A_0)
	{
		int num = 14;
		spr\u2392 spr_u;
		try
		{
			for (;;)
			{
				this.ᜀ(A_0);
				int num2 = 7;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_005E;
					case 1:
						goto IL_010F;
					case 2:
						num2 = 6;
						continue;
					case 3:
						num2 = 9;
						continue;
					case 4:
						if (this.ᜃ == null)
						{
							num2 = 3;
							continue;
						}
						goto IL_0077;
					case 5:
						goto IL_010F;
					case 6:
						if (this.ᜀ != null)
						{
							num2 = 0;
							continue;
						}
						num2 = 4;
						continue;
					case 7:
						if (this.ᜁ == null)
						{
							num2 = 2;
							continue;
						}
						goto IL_005E;
					case 8:
						goto IL_0077;
					case 9:
						if (this.ᜂ != null)
						{
							num2 = 8;
							continue;
						}
						goto IL_010F;
					case 10:
						goto IL_0127;
					}
					break;
					IL_005E:
					this.ᜄ = new spr\u24B9(A_0);
					num2 = 5;
					continue;
					IL_0077:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						this.ᜄ = new spr\u2390(A_0);
						num2 = 1;
						continue;
					}
					IL_010F:
					this.ᜀ();
					spr_u = this.ᜄ;
					num2 = 10;
				}
			}
			IL_0127:;
		}
		catch (spr\u222D)
		{
			throw;
		}
		catch (Exception ex)
		{
			throw new sprḒ(PdfNamedAction.b("쪋\ue18dﺏ\ue691뒓\ue695聯\ue899\uef9b\uf79d캟얡蒣쎥킧즩즫\udead쒯\udbb1\udbb3\ud8b5", num), ex);
		}
		if (true)
		{
		}
		return spr_u;
	}

	// Token: 0x060023E3 RID: 9187 RVA: 0x001BC210 File Offset: 0x001BB210
	private void ᜀ(sprᢻ A_0)
	{
		int num = 18;
		int num2 = 12;
		for (;;)
		{
			int num3;
			switch (num2)
			{
			case 0:
				if (A_0.ᜅ().Length == 1)
				{
					num2 = 11;
					continue;
				}
				goto IL_0253;
			case 1:
				this.ᜁ = A_0.ᜅ()[num3];
				this.ᜅ.ᜀ(true);
				num2 = 5;
				continue;
			case 2:
				if (A_0.ᜅ()[num3].ᜂ() == spr\u25A2.ᜂ().ᜂ())
				{
					num2 = 7;
					continue;
				}
				num2 = 3;
				continue;
			case 3:
				if (A_0.ᜅ()[num3].ᜂ() == spr\u25A2.ᜂ().ᜄ())
				{
					num2 = 21;
					continue;
				}
				goto IL_0209;
			case 4:
				return;
			case 5:
				goto IL_0209;
			case 6:
				if (A_0.ᜅ()[num3].ᜂ() == spr\u25A2.ᜂ().ᜃ())
				{
					num2 = 1;
					continue;
				}
				num2 = 2;
				continue;
			case 7:
				this.ᜂ = A_0.ᜅ()[num3];
				num2 = 14;
				continue;
			case 8:
				goto IL_007F;
			case 9:
				if (A_0.ᜅ()[num3].ᜂ() == spr\u25A2.ᜂ().ᜁ())
				{
					num2 = 15;
					continue;
				}
				goto IL_02C3;
			case 10:
				if (A_0.ᜅ()[0].ᜂ() == null)
				{
					num2 = 16;
					continue;
				}
				goto IL_0253;
			case 11:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0269;
				default:
					if (false)
					{
					}
					num2 = 10;
					continue;
				}
				break;
			case 13:
				goto IL_0269;
			case 14:
				goto IL_0209;
			case 15:
				this.ᜀ = A_0.ᜅ()[num3];
				this.ᜅ.ᜀ(false);
				num2 = 19;
				continue;
			case 16:
				goto IL_011A;
			case 17:
				goto IL_0209;
			case 18:
				if (num3 < 0)
				{
					num2 = 4;
					continue;
				}
				num2 = 9;
				continue;
			case 19:
				goto IL_02C3;
			case 20:
				goto IL_01A2;
			case 21:
				this.ᜃ = A_0.ᜅ()[num3];
				num2 = 17;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 8;
				continue;
			}
			num2 = 0;
			continue;
			IL_01A2:
			num2 = 18;
			continue;
			IL_0269:
			goto IL_01A2;
			IL_0209:
			num3--;
			num2 = 20;
			continue;
			IL_0253:
			num3 = A_0.ᜅ().Length - 1;
			num2 = 13;
			continue;
			IL_02C3:
			num2 = 6;
		}
		IL_007F:
		if (true)
		{
		}
		throw new spr\u1B82(PdfNamedAction.b("횏\uf391ﶓ歹뢗\uee99\uf39b뺝쎟킡솣장\udca7쾩貫\ue8ad\udfaf\udcb1삳颵颷\udcb9펻킽뒿\ue2c1ꟃꟅꛇ\ueac9ꋋꇍ\ua4cf\uf2d1뛓돕\uf8d7볙돛ꯝ軟蛡쫣", num));
		IL_011A:
		this.ᜀ = A_0.ᜅ()[0];
		this.ᜅ.ᜀ(false);
	}

	// Token: 0x060023E4 RID: 9188 RVA: 0x001BC51C File Offset: 0x001BB51C
	private void ᜀ()
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2 = 16;
			for (;;)
			{
				spr\u2512 spr_u;
				spr\u2512 spr_u2;
				spr\u2512 spr_u3;
				Stream stream2;
				switch (num2)
				{
				case 0:
					spr_u = this.ᜀ.ᜁ();
					goto IL_0471;
				case 1:
					spr_u = this.ᜁ.ᜁ();
					goto IL_0471;
				case 2:
					spr_u2 = this.ᜂ.ᜁ();
					goto IL_0332;
				case 3:
					if (spr_u3 != null)
					{
						num2 = 11;
						continue;
					}
					goto IL_0293;
				case 4:
					num2 = 12;
					continue;
				case 5:
					if (!this.ᜅ.ᜁ())
					{
						num2 = 15;
						continue;
					}
					num2 = 1;
					continue;
				case 6:
					if (this.ᜂ == null)
					{
						num2 = 10;
						continue;
					}
					num2 = 2;
					continue;
				case 7:
					return;
				case 8:
					spr_u2 = this.ᜃ.ᜁ();
					goto IL_0332;
				case 9:
					if (this.ᜄ.ᜁ() == PdfNamedAction.b("\udc85\ue987憎\uea8b쪍憐ﲑ\uf393\uf495聯\uee99\uef9b", num))
					{
						num2 = 19;
						continue;
					}
					return;
				case 10:
					num2 = 21;
					continue;
				case 11:
				{
					Stream stream = spr_u3.ᜀ();
					num2 = 17;
					continue;
				}
				case 12:
					if (!(this.ᜄ is spr\u2390))
					{
						num2 = 20;
						continue;
					}
					goto IL_0386;
				case 13:
					num2 = 6;
					continue;
				case 14:
					try
					{
						for (;;)
						{
							stream2.Position = 0L;
							byte[] array = new byte[stream2.Length];
							stream2.Read(array, 0, (int)stream2.Length);
							this.ᜅ.ᜀ(array);
							spr\u2550 spr_u4 = new spr\u2550(this.ᜅ);
							spr_u4.ᜀ(this);
							num2 = 2;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_016D;
								case 1:
									goto IL_01CC;
								case 2:
									try
									{
										spr_u4.ᜀ();
										goto IL_0182;
									}
									finally
									{
										spr_u4.ᜀ(null);
									}
									goto Block_11;
								}
								break;
								IL_0182:
								this.ᜅ.ᜀ(this.ᜄ.ᜉ().ᜄ());
								spr\u215D spr_u215D = new spr\u215D(this.ᜅ);
								spr_u215D.ᜀ(this);
								num2 = 0;
								continue;
								Block_11:
								try
								{
									IL_016D:
									int num3;
									spr_u215D.ᜁ(0, out num3);
									goto IL_01C0;
								}
								finally
								{
									spr_u215D.ᜀ(null);
								}
								goto IL_0182;
								IL_01C0:
								num2 = 1;
							}
						}
						IL_01CC:
						goto IL_0386;
					}
					finally
					{
						num2 = 3;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								stream2.Close();
								num2 = 1;
								continue;
							case 1:
								goto IL_0214;
							case 2:
								num2 = 4;
								continue;
							case 4:
								if (spr_u3.ᜃ())
								{
									num2 = 0;
									continue;
								}
								goto IL_0232;
							}
							if (spr_u3 == null)
							{
								break;
							}
							num2 = 2;
						}
						IL_0214:
						IL_0232:;
					}
					goto IL_0233;
				case 15:
					num2 = 0;
					continue;
				case 17:
					goto IL_03AE;
					try
					{
						for (;;)
						{
							IL_03AE:
							Stream stream;
							stream.Position = 0L;
							byte[] array = new byte[stream.Length];
							stream.Read(array, 0, (int)stream.Length);
							this.ᜅ.ᜀ(array);
							spr\u2519 spr_u5 = new spr\u2519(this.ᜅ);
							spr_u5.ᜀ(this);
							try
							{
								spr_u5.ᜃ();
							}
							finally
							{
								spr_u5.ᜀ(null);
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_0422;
							}
						}
						IL_0422:
						if (false)
						{
						}
						goto IL_0293;
					}
					finally
					{
						num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
							{
								Stream stream;
								stream.Close();
								num2 = 1;
								continue;
							}
							case 1:
								goto IL_046E;
							}
							if (!spr_u3.ᜃ())
							{
								break;
							}
							num2 = 0;
						}
						IL_046E:;
					}
					goto IL_0471;
				case 18:
					if (this.ᜃ == null)
					{
						num2 = 13;
						continue;
					}
					goto IL_0233;
				case 19:
					((sprῸ)this.ᜄ.ᜅ()).ᜀ(spr\u2467.ᜀ());
					num2 = 7;
					continue;
				case 20:
					num2 = 5;
					continue;
				case 21:
					spr_u2 = null;
					goto IL_0332;
				}
				if (this.ᜄ != null)
				{
					num2 = 4;
					continue;
				}
				goto IL_0386;
				IL_0233:
				num2 = 8;
				continue;
				IL_0293:
				num2 = 9;
				continue;
				IL_0332:
				spr_u3 = spr_u2;
				if (true)
				{
				}
				num2 = 3;
				continue;
				IL_0386:
				num2 = 18;
				continue;
				IL_0471:
				spr_u3 = spr_u;
				stream2 = spr_u3.ᜀ();
				num2 = 14;
			}
			return;
		}
		}
	}

	// Token: 0x060023E5 RID: 9189 RVA: 0x001BC9F4 File Offset: 0x001BB9F4
	public void ᜃ(object A_0)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_007A;
			case 2:
				if (A_0 is spr\u215D)
				{
					num = 6;
					continue;
				}
				if (true)
				{
				}
				num = 4;
				continue;
			case 3:
				goto IL_0046;
			case 4:
				if (A_0 is spr\u2550)
				{
					num = 1;
					continue;
				}
				return;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007A;
				default:
					goto IL_009F;
				}
				break;
			case 6:
				goto IL_00C5;
			}
			if (A_0 is spr\u2519)
			{
				num = 3;
				continue;
			}
			num = 2;
			continue;
			IL_007A:
			this.ᜀ(A_0);
			num = 5;
		}
		IL_0046:
		this.ᜂ(A_0);
		return;
		IL_009F:
		if (false)
		{
		}
		return;
		IL_00C5:
		this.ᜁ(A_0);
	}

	// Token: 0x060023E6 RID: 9190 RVA: 0x001BCAC8 File Offset: 0x001BBAC8
	private void ᜂ(object A_0)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			spr\u2519 spr_u = (spr\u2519)A_0;
			IEnumerator enumerator = spr_u.ᜀ().ᜀ().GetEnumerator();
			try
			{
				int num2 = 15;
				for (;;)
				{
					sprṎ sprṎ;
					IEnumerator enumerator5;
					spr\u205D spr_u205D;
					switch (num2)
					{
					case 0:
						goto IL_104B;
					case 3:
					{
						string text;
						if (!(text == PdfNamedAction.b("얎\ud890삒꒔ꖖ뒘ꎚꖜ늞\ue2a0\ue5a2\ue0a4즦쪨쒪즬욮\udfb0풲", num)))
						{
							num2 = 19;
							continue;
						}
						break;
					}
					case 6:
						num2 = 42;
						continue;
					case 7:
						if (!enumerator.MoveNext())
						{
							num2 = 10;
							continue;
						}
						sprṎ = (sprṎ)enumerator.Current;
						num2 = 32;
						continue;
					case 8:
					{
						string text2 = (string)sprṎ.ᜁ();
						num2 = 14;
						continue;
					}
					case 9:
						num2 = 11;
						continue;
					case 10:
						num2 = 0;
						continue;
					case 13:
						num2 = 26;
						continue;
					case 14:
					{
						string text;
						string text2;
						if ((text = text2) != null)
						{
							num2 = 13;
							continue;
						}
						break;
					}
					case 16:
						try
						{
							num2 = 0;
							for (;;)
							{
								switch (num2)
								{
								case 1:
									num2 = 4;
									continue;
								case 2:
								{
									sprṎ sprṎ2;
									if (sprṎ2.ᜀ() == ObjectTypeEnum.String)
									{
										num2 = 8;
										continue;
									}
									break;
								}
								case 3:
								{
									Match match;
									if (match.Success)
									{
										num2 = 6;
										continue;
									}
									break;
								}
								case 4:
									goto IL_0C76;
								case 5:
								{
									IEnumerator enumerator2;
									if (!enumerator2.MoveNext())
									{
										num2 = 1;
										continue;
									}
									sprṎ sprṎ2 = (sprṎ)enumerator2.Current;
									num2 = 2;
									continue;
								}
								case 6:
								{
									Match match;
									string value = match.Groups[PdfNamedAction.b("첎ꂐ", num)].Value;
									string value2 = match.Groups[PdfNamedAction.b("첎ꎐ", num)].Value;
									string value3 = match.Groups[PdfNamedAction.b("年\uf090ﾒ\ue094\uf296", num)].Value;
									num2 = 7;
									continue;
								}
								case 7:
									try
									{
										string value;
										string value2;
										string value3;
										((sprề)this.ᜄ.ᜐ()).ᜀ(new spr\u17B4(value), new spr\u17B4(value2), sprᲄ.ᜀ(value3));
									}
									catch (FormatException)
									{
										string value;
										string value2;
										spr\u2358.ᜀ(string.Format(PdfNamedAction.b("쪎\ue390\ue192杖\ue596릘\ueb9aﲜ\ued9e튠쪢쮤삦覨첪솬횮솰\udbb2蒴趶馸삺趼슾變\ue3c2ꋄꯆ냈믊ꗌ\ufdce\uebd0\uf3d2껔\ue7d6ꓘ", num), value, value2));
									}
									break;
								case 8:
								{
									sprṎ sprṎ2;
									string text2 = (string)sprṎ2.ᜁ();
									Match match = spr\u21E9.ᜇ.Match(text2);
									num2 = 3;
									continue;
								}
								}
								IL_0BCD:
								num2 = 5;
								continue;
								goto IL_0BCD;
							}
							IL_0C76:
							break;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator2;
								IDisposable disposable = enumerator2 as IDisposable;
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										disposable.Dispose();
										num2 = 1;
										continue;
									case 1:
										goto IL_0CC1;
									case 2:
										if (disposable != null)
										{
											num2 = 0;
											continue;
										}
										goto IL_0CC3;
									}
									break;
								}
							}
							IL_0CC1:
							IL_0CC3:;
						}
						goto IL_0CC4;
					case 17:
						try
						{
							num2 = 5;
							for (;;)
							{
								string text4;
								string text5;
								switch (num2)
								{
								case 0:
								{
									string text3;
									if (text3 != string.Empty)
									{
										num2 = 3;
										continue;
									}
									goto IL_04D6;
								}
								case 1:
									num2 = 6;
									continue;
								case 2:
									try
									{
										string[] array;
										spr\u224C spr_u224C = new spr\u224C(sprᲄ.ᜀ(array[0]), sprᲄ.ᜀ(array[1]), sprᲄ.ᜀ(array[2]), sprᲄ.ᜀ(array[3]));
										goto IL_04D6;
									}
									catch (FormatException)
									{
										goto IL_04D6;
									}
									goto Block_19;
								case 3:
								{
									string text3;
									string[] array = text3.Split(new char[] { ' ', '\t' });
									num2 = 8;
									continue;
								}
								case 4:
									goto IL_0292;
								case 6:
									goto IL_0641;
								case 7:
								{
									sprṎ sprṎ3;
									if (sprṎ3.ᜀ() == ObjectTypeEnum.String)
									{
										num2 = 9;
										continue;
									}
									break;
								}
								case 8:
								{
									string[] array;
									if (array.Length == 4)
									{
										num2 = 2;
										continue;
									}
									goto IL_04D6;
								}
								case 9:
								{
									sprṎ sprṎ3;
									string text2 = (string)sprṎ3.ᜁ();
									MatchCollection matchCollection = spr\u21E9.ᜆ.Matches(text2);
									text4 = string.Empty;
									text5 = string.Empty;
									string text3 = string.Empty;
									spr\u224C spr_u224C = null;
									IEnumerator enumerator3 = matchCollection.GetEnumerator();
									num2 = 4;
									continue;
								}
								case 10:
								{
									IEnumerator enumerator4;
									if (!enumerator4.MoveNext())
									{
										num2 = 1;
										continue;
									}
									sprṎ sprṎ3 = (sprṎ)enumerator4.Current;
									num2 = 7;
									continue;
								}
								}
								IL_051B:
								num2 = 10;
								continue;
								goto IL_051B;
								Block_19:
								try
								{
									IL_0292:
									num2 = 6;
									for (;;)
									{
										switch (num2)
										{
										case 0:
										{
											Match match2;
											text5 = match2.Groups[PdfNamedAction.b("솎", num)].Value;
											switch ((1 == 1) ? 1 : 0)
											{
											case 0:
											case 2:
												goto IL_042B;
											default:
												if (false)
												{
												}
												num2 = 11;
												continue;
											}
											break;
										}
										case 1:
										{
											Match match2;
											text4 = match2.Groups[PdfNamedAction.b("\ud88e즐", num)].Value;
											num2 = 4;
											continue;
										}
										case 2:
										{
											Match match2;
											if (match2.Groups[PdfNamedAction.b("춎", num)].Success)
											{
												num2 = 7;
												continue;
											}
											break;
										}
										case 3:
										{
											Match match2;
											if (match2.Groups[PdfNamedAction.b("\ud88e즐", num)].Success)
											{
												num2 = 1;
												continue;
											}
											goto IL_038B;
										}
										case 4:
											goto IL_038B;
										case 5:
										{
											Match match2;
											if (match2.Groups[PdfNamedAction.b("솎", num)].Success)
											{
												num2 = 0;
												continue;
											}
											goto IL_03C9;
										}
										case 7:
										{
											Match match2;
											string text3 = match2.Groups[PdfNamedAction.b("춎", num)].Value.Trim();
											num2 = 10;
											continue;
										}
										case 8:
											goto IL_042B;
										case 9:
											goto IL_0488;
										case 11:
											goto IL_03C9;
										case 12:
										{
											IEnumerator enumerator3;
											if (!enumerator3.MoveNext())
											{
												num2 = 8;
												continue;
											}
											Match match2 = (Match)enumerator3.Current;
											num2 = 3;
											continue;
										}
										}
										goto IL_02D8;
										IL_038B:
										num2 = 5;
										continue;
										IL_03C9:
										num2 = 2;
										continue;
										IL_0407:
										num2 = 12;
										continue;
										IL_02D8:
										goto IL_0407;
										IL_042B:
										num2 = 9;
									}
									IL_0488:
									goto IL_0578;
								}
								finally
								{
									for (;;)
									{
										IEnumerator enumerator3;
										IDisposable disposable2 = enumerator3 as IDisposable;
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
												goto IL_04D3;
											case 2:
												if (disposable2 != null)
												{
													num2 = 0;
													continue;
												}
												goto IL_04D5;
											}
											break;
										}
									}
									IL_04D3:
									IL_04D5:;
								}
								goto Block_20;
								IL_0578:
								num2 = 0;
								continue;
								Block_20:
								try
								{
									IL_04D6:
									spr\u224C spr_u224C;
									((sprề)this.ᜄ.ᜐ()).ᜀ(new spr\u17B4(text5), (double)int.Parse(text4), spr_u224C);
								}
								catch (FormatException)
								{
									spr\u2358.ᜀ(string.Format(PdfNamedAction.b("쪎\ue390\ue192杖\ue596릘\ueb9aﲜ\ued9e튠쪢쮤삦覨첪솬횮솰\udbb2閴첶覸욺鶼튾꓀럂럄껆\uaac8룊", num), text5));
								}
								goto IL_051B;
							}
							IL_0641:;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator4;
								IDisposable disposable3 = enumerator4 as IDisposable;
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										disposable3.Dispose();
										num2 = 1;
										continue;
									case 1:
										goto IL_068C;
									case 2:
										if (disposable3 != null)
										{
											num2 = 0;
											continue;
										}
										goto IL_068E;
									}
									break;
								}
							}
							IL_068C:
							IL_068E:;
						}
						break;
					case 18:
						spr᱅.ឳ = new Dictionary<string, int>(19)
						{
							{
								PdfNamedAction.b("쪎ﾐ\uf092杖\uf396\uf098\uf59a煮첞슠쮢삤쪦첨", num),
								0
							},
							{
								PdfNamedAction.b("즎ﺐﶒ\ue194\ud996\uf898\uf69a\uf89c", num),
								1
							},
							{
								PdfNamedAction.b("즎\uf090ﺒﲔﮖ\ue098햚ﲜ\uf29e쒠", num),
								2
							},
							{
								PdfNamedAction.b("\ud88e\uf490朗\uf294ﾖ\ued98", num),
								3
							},
							{
								PdfNamedAction.b("욎\ue590\uf292璉ﺖ滛\uda9a\uf39c\uf89e춠욢", num),
								4
							},
							{
								PdfNamedAction.b("\uda8eﾐ\uf792\uf094\ue596\uf598\uf29a\uf39c爵\uf1a0첢횤캦\udda8슪슬솮", num),
								5
							},
							{
								PdfNamedAction.b("\uda8eﾐ\uf792\uf094\ue596\uf598\uf29a\uf39c爵\uf5a0쮢첤쒦슨얪좬\udcae슰", num),
								6
							},
							{
								PdfNamedAction.b("첎\uf090\ue392\udd94\uf296\uf098ﲚ\uf59c\ueb9e", num),
								7
							},
							{
								PdfNamedAction.b("힎\ud990\uf692ﲔ\uf096\uf198\uef9a", num),
								8
							},
							{
								PdfNamedAction.b("캎\ue290\uf092\uf094練ﶘﺚ\uef9c", num),
								9
							},
							{
								PdfNamedAction.b("쮎\uf490\ue092\uf694\uf296\uf798ﾚ\uf89c\ued9e", num),
								10
							},
							{
								PdfNamedAction.b("\udc8e\ue590\uf792\udd94삖", num),
								11
							},
							{
								PdfNamedAction.b("\udc8e\ue590\uf792쎔삖", num),
								12
							},
							{
								PdfNamedAction.b("욎\ue290햒ﲔ\uef96ﲘﾚ출\uf69e햠삢춤", num),
								13
							},
							{
								PdfNamedAction.b("즎ﺐﶒ\ue194햖\udb98\uf49a\ue59c", num),
								14
							},
							{
								PdfNamedAction.b("\udc8e\ue590\uf292\ue794\ue396\uda98\uf39aﲜ\ued9e\ueca0욢톤햦삨좪\udeac", num),
								15
							},
							{
								PdfNamedAction.b("\udc8e\ue590\uf292\ue794\ue396\uda98\uf49a\uf09c\uef9e캠킢첤펦첨\ud8aa", num),
								16
							},
							{
								PdfNamedAction.b("\udc8e\ue590\uf292\ue794\ue396튘ﺚ\uef9c\uf19e\uf1a0슢첤햦\udaa8", num),
								17
							},
							{
								PdfNamedAction.b("\udc8e\ue590\uf292\ue794\ue396춘\ue99aﲜﲞ쪠\ue8a2삤햦잨", num),
								18
							}
						};
						num2 = 28;
						continue;
					case 19:
						num2 = 2;
						continue;
					case 20:
						try
						{
							num2 = 1;
							for (;;)
							{
								switch (num2)
								{
								case 2:
								{
									if (!enumerator5.MoveNext())
									{
										num2 = 4;
										continue;
									}
									int num3 = (int)enumerator5.Current;
									((sprῸ)this.ᜄ.ᜅ()).ᜂ().ᜁ(num3, spr_u205D.ᜀ(num3));
									num2 = 0;
									continue;
								}
								case 3:
									goto IL_0F6A;
								case 4:
									num2 = 3;
									continue;
								}
								IL_0F41:
								num2 = 2;
								continue;
								goto IL_0F41;
							}
							IL_0F6A:
							break;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable4 = enumerator5 as IDisposable;
								num2 = 0;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										if (disposable4 != null)
										{
											num2 = 2;
											continue;
										}
										goto IL_0FB7;
									case 1:
										goto IL_0FB5;
									case 2:
										disposable4.Dispose();
										num2 = 1;
										continue;
									}
									break;
								}
							}
							IL_0FB5:
							IL_0FB7:;
						}
						goto IL_0FB8;
					case 22:
						num2 = 36;
						continue;
					case 26:
					{
						string text;
						if (!(text == PdfNamedAction.b("캎\uf590ﲒ\uf794\uf296쪘\uef9aﲜ\uf19e얠슢\ud7a4쎦\ueca8얪캬삮햰\udab2\udbb4킶", num)))
						{
							num2 = 35;
							continue;
						}
						((sprῸ)this.ᜄ.ᜅ()).ᜂ().ᜀ();
						num2 = 1;
						continue;
					}
					case 27:
						goto IL_0911;
					case 28:
						goto IL_0CC4;
					case 32:
					{
						string text6;
						if ((text6 = sprṎ.ᜂ()) != null)
						{
							num2 = 6;
							continue;
						}
						break;
					}
					case 35:
						num2 = 39;
						continue;
					case 36:
					{
						int num4;
						switch (num4)
						{
						case 0:
							num2 = 40;
							continue;
						case 1:
							((sprề)this.ᜄ.ᜐ()).ᜁ((string)sprṎ.ᜁ());
							num2 = 33;
							continue;
						case 2:
							((sprề)this.ᜄ.ᜐ()).ᜂ((string)sprṎ.ᜁ());
							num2 = 12;
							continue;
						case 3:
							((sprề)this.ᜄ.ᜐ()).ᜀ((string)sprṎ.ᜁ());
							num2 = 5;
							continue;
						case 4:
							((sprề)this.ᜄ.ᜐ()).ᜆ(this.ᜂ(sprṎ));
							num2 = 29;
							continue;
						case 5:
							((sprề)this.ᜄ.ᜐ()).ᜇ(this.ᜂ(sprṎ));
							num2 = 25;
							continue;
						case 6:
							((sprề)this.ᜄ.ᜐ()).ᜃ(this.ᜂ(sprṎ));
							num2 = 31;
							continue;
						case 7:
							((sprề)this.ᜄ.ᜐ()).ᜂ(this.ᜂ(sprṎ));
							num2 = 21;
							continue;
						case 8:
							((sprề)this.ᜄ.ᜐ()).ᜅ(this.ᜂ(sprṎ));
							num2 = 4;
							continue;
						case 9:
							((sprề)this.ᜄ.ᜐ()).ᜎ = this.ᜂ(sprṎ);
							num2 = 43;
							continue;
						case 10:
							((sprề)this.ᜄ.ᜐ()).ᜏ = this.ᜂ(sprṎ);
							num2 = 34;
							continue;
						case 11:
							((sprề)this.ᜄ.ᜐ()).ᜄ(this.ᜂ(sprṎ));
							num2 = 30;
							continue;
						case 12:
							((sprề)this.ᜄ.ᜐ()).ᜈ(this.ᜂ(sprṎ));
							num2 = 24;
							continue;
						case 13:
							goto IL_0FB8;
						case 14:
						{
							string text2 = (string)sprṎ.ᜁ();
							string[] array2 = text2.Split(new char[] { ' ', '\t' });
							num2 = 37;
							continue;
						}
						case 15:
						{
							spr\u24C7 spr_u24C = (spr\u24C7)sprṎ.ᜁ();
							IEnumerator enumerator4 = spr_u24C.ᜀ().GetEnumerator();
							num2 = 17;
							continue;
						}
						case 16:
						case 18:
							break;
						case 17:
						{
							spr\u24C7 spr_u24C = (spr\u24C7)sprṎ.ᜁ();
							IEnumerator enumerator2 = spr_u24C.ᜀ().GetEnumerator();
							num2 = 16;
							continue;
						}
						default:
							num2 = 9;
							continue;
						}
						break;
					}
					case 37:
					{
						string[] array2;
						if (array2.Length == 4)
						{
							num2 = 38;
							continue;
						}
						break;
					}
					case 38:
						try
						{
							string[] array2;
							((sprề)this.ᜄ.ᜐ()).ᜀ(new spr\u224C(sprᲄ.ᜀ(array2[0]), sprᲄ.ᜀ(array2[1]), sprᲄ.ᜀ(array2[2]), sprᲄ.ᜀ(array2[3])));
							break;
						}
						catch (FormatException)
						{
							break;
						}
						goto IL_0911;
					case 39:
					{
						string text;
						if (!(text == PdfNamedAction.b("즎ﺐﶒ\ue194쒖\ue998ﺚﺜ\uf69e잠쪢욤", num)))
						{
							num2 = 41;
							continue;
						}
						((sprῸ)this.ᜄ.ᜅ()).ᜂ().Clear();
						spr_u205D = spr\u23A2.ᜀ().ᜃ().ᜀ(this.ᜄ.ᜁ());
						num2 = 45;
						continue;
					}
					case 40:
						if (this.ᜄ is spr\u2390)
						{
							num2 = 8;
							continue;
						}
						break;
					case 41:
						num2 = 3;
						continue;
					case 42:
						if (spr᱅.ឳ == null)
						{
							num2 = 18;
							continue;
						}
						goto IL_0CC4;
					case 44:
					{
						string text6;
						int num4;
						if (spr᱅.ឳ.TryGetValue(text6, out num4))
						{
							num2 = 22;
							continue;
						}
						break;
					}
					case 45:
						if (spr_u205D != null)
						{
							num2 = 27;
							continue;
						}
						break;
					}
					IL_068F:
					num2 = 7;
					continue;
					goto IL_068F;
					IL_0911:
					enumerator5 = spr_u205D.Keys.GetEnumerator();
					num2 = 20;
					continue;
					IL_0CC4:
					num2 = 44;
					continue;
					IL_0FB8:
					((sprề)this.ᜄ.ᜐ()).ᜀ(this.ᜁ(sprṎ));
					num2 = 23;
				}
				IL_104B:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable5 = enumerator as IDisposable;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_1093;
						case 1:
							disposable5.Dispose();
							num2 = 0;
							continue;
						case 2:
							if (disposable5 != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_1095;
						}
						break;
					}
				}
				IL_1093:
				IL_1095:;
			}
			return;
		}
		}
	}

	// Token: 0x060023E7 RID: 9191 RVA: 0x001BDC48 File Offset: 0x001BCC48
	private void ᜁ(object A_0)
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
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				spr\u215D spr_u215D = (spr\u215D)A_0;
				IEnumerator enumerator = spr_u215D.ᜀ().GetEnumerator();
				try
				{
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							if (!enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							sprṎ sprṎ = (sprṎ)enumerator.Current;
							this.ᜀ(this.ᜄ, sprṎ);
							num = 4;
							continue;
						}
						case 1:
							num = 3;
							continue;
						case 3:
							goto IL_00C2;
						}
						IL_009D:
						num = 0;
						continue;
						goto IL_009D;
					}
					IL_00C2:;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								disposable.Dispose();
								num = 1;
								continue;
							case 1:
								goto IL_0106;
							case 2:
								if (disposable != null)
								{
									num = 0;
									continue;
								}
								goto IL_0108;
							}
							break;
						}
					}
					IL_0106:
					IL_0108:;
				}
				break;
			}
			}
			break;
		}
	}

	// Token: 0x060023E8 RID: 9192 RVA: 0x001BDD70 File Offset: 0x001BCD70
	private void ᜀ(object A_0)
	{
		spr\u2550 spr_u;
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
			switch (0)
			{
			default:
			{
				spr_u = (spr\u2550)A_0;
				IEnumerator enumerator = spr_u.ᜃ().GetEnumerator();
				try
				{
					int num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							if (!enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							sprṎ sprṎ = (sprṎ)enumerator.Current;
							this.ᜀ(this.ᜄ, sprṎ);
							num = 4;
							continue;
						}
						case 1:
							num = 2;
							continue;
						case 2:
							goto IL_00C2;
						}
						IL_009D:
						num = 0;
						continue;
						goto IL_009D;
					}
					IL_00C2:;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								disposable.Dispose();
								num = 1;
								continue;
							case 1:
								goto IL_0106;
							case 2:
								if (disposable != null)
								{
									num = 0;
									continue;
								}
								goto IL_0108;
							}
							break;
						}
					}
					IL_0106:
					IL_0108:;
				}
				break;
			}
			}
			break;
		}
		this.ᜄ.ᜉ().ᜀ(spr_u.ᜄ());
	}

	// Token: 0x060023E9 RID: 9193 RVA: 0x001BDEAC File Offset: 0x001BCEAC
	private void ᜁ(spr\u24B9 A_0, spr\u24C7 A_1)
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
			for (;;)
			{
				A_0.ᜉ().ᜍ().ᜀ = new sprᡎ[A_1.ᜀ().Count];
				A_0.ᜉ().ᜍ().ᜁ = new Hashtable();
				int num = 0;
				int num2 = 4;
				for (;;)
				{
					sprᡎ sprᡎ;
					switch (num2)
					{
					case 0:
					{
						sprṎ sprṎ;
						sprᡎ.ᜀ((byte[])sprṎ.ᜁ());
						num2 = 6;
						continue;
					}
					case 1:
						goto IL_0134;
					case 2:
						return;
					case 3:
					{
						if (num >= A_1.ᜀ().Count)
						{
							num2 = 2;
							continue;
						}
						sprṎ sprṎ = A_1.ᜀ().ᜀ(num);
						sprᡎ = new sprᡎ();
						sprᡎ.ᜀ(sprṎ.ᜂ());
						num2 = 5;
						continue;
					}
					case 4:
						goto IL_0134;
					case 5:
					{
						sprṎ sprṎ;
						if (sprṎ.ᜀ() == ObjectTypeEnum.PSProgramBytes)
						{
							num2 = 0;
							continue;
						}
						goto IL_0084;
					}
					case 6:
						goto IL_0084;
					}
					break;
					IL_0084:
					A_0.ᜉ().ᜍ().ᜀ[num] = sprᡎ;
					A_0.ᜉ().ᜍ().ᜁ[sprᡎ.ᜁ()] = num;
					num++;
					num2 = 1;
					continue;
					IL_0134:
					if (true)
					{
					}
					num2 = 3;
				}
			}
			break;
		}
	}

	// Token: 0x060023EA RID: 9194 RVA: 0x001BE01C File Offset: 0x001BD01C
	private void ᜀ(spr\u24B9 A_0, sprᡗ A_1)
	{
		for (;;)
		{
			A_0.ᜉ().ᜀ().ᜀ(new sprḑ());
			A_0.ᜉ().ᜀ().ᜃ()
				.ᜀ = new spr\u2043[A_1.ᜀ().Count];
			int num = 0;
			int num2 = 6;
			for (;;)
			{
				if (true)
				{
				}
				spr\u2043 spr_u;
				switch (num2)
				{
				case 0:
					num2 = 8;
					continue;
				case 1:
				{
					spr\u255B spr_u255B;
					spr_u.ᜀ((byte[])spr_u255B.ᜀ());
					num2 = 2;
					continue;
				}
				case 2:
					goto IL_0087;
				case 3:
					goto IL_011D;
				case 4:
				{
					if (num >= A_1.ᜀ().Count)
					{
						num2 = 7;
						continue;
					}
					spr\u255B spr_u255B = A_1.ᜀ().ᜀ(num);
					spr_u = new spr\u2043();
					num2 = 5;
					continue;
				}
				case 5:
				{
					spr\u255B spr_u255B;
					if (spr_u255B.ᜀ() == null)
					{
						goto IL_0087;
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
					break;
				}
				case 6:
					goto IL_011D;
				case 7:
					return;
				case 8:
				{
					spr\u255B spr_u255B;
					if (spr_u255B.ᜀ() is byte[])
					{
						num2 = 1;
						continue;
					}
					goto IL_0087;
				}
				}
				break;
				IL_0087:
				A_0.ᜉ().ᜀ().ᜃ()
					.ᜀ[num] = spr_u;
				num++;
				num2 = 3;
				continue;
				IL_011D:
				num2 = 4;
			}
		}
	}

	// Token: 0x060023EB RID: 9195 RVA: 0x001BE198 File Offset: 0x001BD198
	private void ᜀ(spr\u24B9 A_0, sprṎ A_1)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			string text2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (spr᱅.\u17B4 == null)
					{
						num2 = 15;
						continue;
					}
					goto IL_00FA;
				case 2:
					if (A_1.ᜀ() == ObjectTypeEnum.String)
					{
						num2 = 22;
						continue;
					}
					num2 = 17;
					continue;
				case 3:
				{
					int num3;
					switch (num3)
					{
					case 0:
						goto IL_020C;
					case 1:
						goto IL_00CA;
					case 2:
						goto IL_0398;
					case 3:
						goto IL_0170;
					case 4:
						goto IL_03F8;
					case 5:
						goto IL_02F0;
					case 6:
						goto IL_03E0;
					case 7:
						goto IL_03C8;
					case 8:
						goto IL_0380;
					case 9:
						goto IL_056A;
					case 10:
						num2 = 2;
						continue;
					case 11:
						goto IL_045F;
					case 12:
						goto IL_0DA3;
					case 13:
						goto IL_0410;
					case 14:
						goto IL_0158;
					case 15:
						goto IL_00B7;
					case 16:
						goto IL_0E06;
					case 17:
						goto IL_0D8F;
					case 18:
						goto IL_0DB6;
					case 19:
						goto IL_0368;
					case 20:
						goto IL_096E;
					case 21:
						goto IL_012C;
					case 22:
						goto IL_0E1E;
					case 23:
						goto IL_009F;
					case 24:
						goto IL_0D2B;
					case 25:
						goto IL_0D76;
					case 26:
						goto IL_04BA;
					case 27:
						goto IL_0320;
					case 28:
						goto IL_03B0;
					case 29:
						goto IL_00E2;
					case 30:
						goto IL_0903;
					case 31:
						goto IL_0D13;
					case 32:
						goto IL_0188;
					case 33:
						goto IL_0308;
					case 34:
						goto IL_04FC;
					case 35:
						goto IL_0140;
					case 36:
						goto IL_0552;
					case 37:
						goto IL_0D43;
					case 38:
						goto IL_01A0;
					case 39:
						A_0.ᜉ().ᜀ().ᜁ(this.ᜁ(A_1));
						num2 = 10;
						continue;
					default:
						if (true)
						{
						}
						num2 = 20;
						continue;
					}
					break;
				}
				case 4:
				{
					string text;
					if ((text = A_1.ᜂ()) != null)
					{
						num2 = 7;
						continue;
					}
					goto IL_0DCE;
				}
				case 5:
				{
					string text;
					if (text == PdfNamedAction.b("캌\ue78e\uf090\ue192요\ue396\ueb98\uf29a\uf39c\uf89e튠", num))
					{
						num2 = 6;
						continue;
					}
					goto IL_0DCE;
				}
				case 6:
					goto IL_045A;
				case 7:
					num2 = 5;
					continue;
				case 8:
					if (text2 == PdfNamedAction.b("\ude8cﮎ\uf090ﶒ\uf194\uf696\ueb98ﾚ\ud89c\uf19e슠첢솤캦잨첪", num))
					{
						num2 = 12;
						continue;
					}
					goto IL_034E;
				case 9:
					num2 = 3;
					continue;
				case 10:
					goto IL_0E04;
				case 11:
					num2 = 0;
					continue;
				case 12:
					goto IL_04AB;
				case 13:
				{
					sprᡗ sprᡗ = (sprᡗ)A_1.ᜁ();
					IEnumerator enumerator = sprᡗ.ᜀ().GetEnumerator();
					num2 = 14;
					continue;
				}
				case 14:
					goto IL_04F7;
				case 15:
					spr᱅.\u17B4 = new Dictionary<string, int>(40)
					{
						{
							PdfNamedAction.b("ﮌ\uea8e\ue390\ue092ﲔ\uf896\uf798", num),
							0
						},
						{
							PdfNamedAction.b("쎌\ue08e\ue590朗\uf694\uf296", num),
							1
						},
						{
							PdfNamedAction.b("쮌搜\ufd90ﾒ\udb94\uf696\uf498ﺚ", num),
							2
						},
						{
							PdfNamedAction.b("쮌\uee8eﲐ朗璉\uee96힘漢\uf09c爵", num),
							3
						},
						{
							PdfNamedAction.b("\uda8c\uea8e\uf890\uf492ﶔ\ue396", num),
							4
						},
						{
							PdfNamedAction.b("쒌ﮎ\uf090ﾒﲔ\uf496\ud898\uf59a煮\uf39e쒠", num),
							5
						},
						{
							PdfNamedAction.b("\ue48cﲎ힐朗\ued94\uf296ﶘ쮚\uf49c\ueb9e슠쮢", num),
							6
						},
						{
							PdfNamedAction.b("\ud88c\ue18e\uf590\uf692\ue794ﮖ\uf098\uf59a\uf89c쾞캠킢첤펦삨쒪쎬", num),
							7
						},
						{
							PdfNamedAction.b("\ud88c\ue18e\uf590\uf692\ue794ﮖ\uf098\uf59a\uf89c쮞즠쪢욤첦잨캪\udeac\udcae", num),
							8
						},
						{
							PdfNamedAction.b("쮌\ue08eﾐ\ue792\udb94\uf696\uf498ﺚ", num),
							9
						},
						{
							PdfNamedAction.b("좌\ue18e\uf290ﲒ\uf194ﺖ\uf798ﲚ", num),
							10
						},
						{
							PdfNamedAction.b("\udd8c\uee8e\uf890ﶒ\ue194쎖\ue098\ueb9a\uf89c", num),
							11
						},
						{
							PdfNamedAction.b("쮌\ue08eﾐ\ue792솔\uee96\ue998ﺚ", num),
							12
						},
						{
							PdfNamedAction.b("쮌\ue08eﾐ\ue792\ud894\uf696\ued98\ue99a\uf49c\ue79e", num),
							13
						},
						{
							PdfNamedAction.b("쮌\ue08eﾐ\ue792힔햖\uf698\ue39a", num),
							14
						},
						{
							PdfNamedAction.b("\ud88c\ue18e\uf890\ue292\ue094\uf296킘\udf9a", num),
							15
						},
						{
							PdfNamedAction.b("삌\uea8e\ue590\ue192ﲔ\uf496\uea98", num),
							16
						},
						{
							PdfNamedAction.b("\ude8cﮎ\ue390ﲒﺔ\uf296캘\uf29a列\ueb9e즠", num),
							17
						},
						{
							PdfNamedAction.b("\udf8c쮎", num),
							18
						},
						{
							PdfNamedAction.b("쎌쮎", num),
							19
						},
						{
							PdfNamedAction.b("쎌\udf8e", num),
							20
						},
						{
							PdfNamedAction.b("\ude8c搜\uf390\ue192\ue694", num),
							21
						},
						{
							PdfNamedAction.b("슌ﮎ戀\uf692\ue794쒖\uec98連\uef9c\uec9e", num),
							22
						},
						{
							PdfNamedAction.b("쾌\ue38e\ue490\uf692쎔\uf696\uf598\uee9a\uf89c\uec9e", num),
							23
						},
						{
							PdfNamedAction.b("슌ﮎ戀\uf692\ue794햖\uf598\uee9a\uf89c\uec9e", num),
							24
						},
						{
							PdfNamedAction.b("쮌\uee8eﲐ朗璉\uee96\udb98\uf79a\ue89c爵튠", num),
							25
						},
						{
							PdfNamedAction.b("쮌\uee8eﲐ朗璉\uee96횘\uef9a\uf59c爵펠\ue1a2즤튦첨\ud8aa", num),
							26
						},
						{
							PdfNamedAction.b("쾌\ue38e\ue490\uf692요\uf496\uf898\uf79a\uf89c", num),
							27
						},
						{
							PdfNamedAction.b("쾌\ue38e\ue490\uf692요ﾖ\uf098ﶚ\ue99c", num),
							28
						},
						{
							PdfNamedAction.b("쾌\ue38e\ue490\uf692펔\ue296\ue398\ue19a", num),
							29
						},
						{
							PdfNamedAction.b("\ude8cﮎ\uf590\udb92슔", num),
							30
						},
						{
							PdfNamedAction.b("\ude8cﮎ\uf590얒슔", num),
							31
						},
						{
							PdfNamedAction.b("\ude8cﮎ\uf490ﺒ요練\uf898\ueb9a햜", num),
							32
						},
						{
							PdfNamedAction.b("\ude8cﮎ\uf490ﺒ요練\uf898\ueb9a쮜", num),
							33
						},
						{
							PdfNamedAction.b("쮌\ue08e\ue390\uf092\uf094햖\uf698\uf79a列", num),
							34
						},
						{
							PdfNamedAction.b("소\uee8eﾐ\uf492\ue094\uf696ﺘﺚ\uda9c\ued9e캠횢햤", num),
							35
						},
						{
							PdfNamedAction.b("ﶌ\uee8e\ue290\ue092\ue294\uf896\ueb98ﾚ", num),
							36
						},
						{
							PdfNamedAction.b("\ue18c\uea8eﾐ\uda92쎔", num),
							37
						},
						{
							PdfNamedAction.b("삌\ue68eﾐ햒\uf094\uf696\ued98\uee9a\uef9c爵", num),
							38
						},
						{
							PdfNamedAction.b("\udf8c\ue18e\uf590삒\ue194\uf296\uf498캚\ued9c", num),
							39
						}
					};
					num2 = 19;
					continue;
				case 16:
				{
					string text3;
					if ((text3 = A_1.ᜂ()) != null)
					{
						num2 = 11;
						continue;
					}
					return;
				}
				case 17:
					if (A_1.ᜀ() == ObjectTypeEnum.Array)
					{
						num2 = 13;
						continue;
					}
					return;
				case 18:
				{
					int num3;
					string text3;
					if (spr᱅.\u17B4.TryGetValue(text3, out num3))
					{
						num2 = 9;
						continue;
					}
					return;
				}
				case 19:
					goto IL_00FA;
				case 20:
					return;
				case 21:
					num2 = 4;
					continue;
				case 22:
					text2 = this.ᜅ(A_1);
					num2 = 8;
					continue;
				}
				if (A_1.ᜀ() == ObjectTypeEnum.Dictionary)
				{
					num2 = 21;
					continue;
				}
				num2 = 16;
				continue;
				IL_00FA:
				num2 = 18;
			}
			IL_009F:
			A_0.ᜉ().ᜀ().ᜀ(this.ᜆ(A_1));
			return;
			IL_00B7:
			A_0.ᜉ().ᜀ(this.ᜄ(A_1));
			return;
			IL_00CA:
			A_0.ᜉ().ᜊ().ᜁ(this.ᜅ(A_1));
			return;
			IL_00E2:
			A_0.ᜉ().ᜀ().ᜀ(this.ᜄ(A_1));
			return;
			IL_012C:
			this.ᜀ(this.ᜄ, this.ᜀ(A_1));
			return;
			IL_0140:
			A_0.ᜉ().ᜀ().ᜄ(this.ᜄ(A_1));
			return;
			IL_0158:
			A_0.ᜉ().ᜌ().ᜀ(this.ᜆ(A_1));
			return;
			IL_0170:
			A_0.ᜉ().ᜊ().ᜂ(this.ᜅ(A_1));
			return;
			IL_0188:
			A_0.ᜉ().ᜀ().ᜂ(this.ᜅ(A_1));
			return;
			IL_01A0:
			A_0.ᜉ().ᜀ().ᜇ(this.ᜅ(A_1));
			return;
			IL_020C:
			A_0.ᜉ().ᜊ().ᜄ(this.ᜅ(A_1));
			return;
			IL_02F0:
			A_0.ᜉ().ᜊ().ᜀ(this.ᜃ(A_1));
			return;
			IL_0308:
			A_0.ᜉ().ᜀ().ᜆ(this.ᜅ(A_1));
			return;
			IL_0320:
			A_0.ᜉ().ᜀ().ᜀ(this.ᜃ(A_1));
			return;
			IL_034E:
			throw new NotSupportedException(string.Format(PdfNamedAction.b("ꪌ\uf48eꆐ\uee92는랖\uf098\ue89a붜\uf19e캠힢薤풦\udca8\udbaa\uddac삮쎰ힲ킴펶", num), text2));
			IL_0368:
			A_0.ᜉ().ᜀ().ᜃ(this.ᜅ(A_1));
			return;
			IL_0380:
			A_0.ᜉ().ᜊ().ᜁ(this.ᜃ(A_1));
			return;
			IL_0398:
			A_0.ᜉ().ᜊ().ᜀ(this.ᜅ(A_1));
			return;
			IL_03B0:
			A_0.ᜉ().ᜀ().ᜂ(this.ᜄ(A_1));
			return;
			IL_03C8:
			A_0.ᜉ().ᜊ().ᜂ(this.ᜃ(A_1));
			return;
			IL_03E0:
			A_0.ᜉ().ᜊ().ᜀ(this.ᜁ(A_1));
			return;
			IL_03F8:
			A_0.ᜉ().ᜊ().ᜃ(this.ᜅ(A_1));
			return;
			IL_0410:
			A_0.ᜉ().ᜇ().ᜀ(this.ᜆ(A_1));
			return;
			IL_045A:
			this.ᜁ(this.ᜄ, (spr\u24C7)A_1.ᜁ());
			return;
			IL_045F:
			A_0.ᜉ().ᜁ(this.ᜄ(A_1));
			return;
			IL_04AB:
			((sprῸ)A_0.ᜅ()).ᜂ().ᜀ();
			return;
			IL_04BA:
			A_0.ᜉ().ᜀ().ᜃ(this.ᜆ(A_1));
			return;
			IL_04F7:
			try
			{
				num2 = 7;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0CA9;
					case 1:
					{
						spr\u255B spr_u255B;
						if (spr_u255B.ᜁ() == ArrayItemTypeEnum.AutoFillInstruction)
						{
							num2 = 3;
							continue;
						}
						num2 = 12;
						continue;
					}
					case 2:
						num2 = 9;
						continue;
					case 3:
					{
						Regex regex = new Regex(PdfNamedAction.b("ꖌ낎궐\uf592\ue794\uf896\uf498ꖚ솜ﮞ誠誢捻풦膨钪醬\udcae얰횲어覶\ue5b8\udfba隼难鷀냂\uedc4\uf8c6\uf5c8뿊ꋌ\uf1ce跐럒ﻔﻖ", num));
						spr\u255B spr_u255B;
						string @string = Encoding.ASCII.GetString((byte[])spr_u255B.ᜀ());
						Match match = regex.Match(@string);
						num2 = 17;
						continue;
					}
					case 4:
						num2 = 11;
						continue;
					case 5:
						num2 = 19;
						continue;
					case 6:
						goto IL_0A71;
					case 8:
					{
						spr\u255B spr_u255B;
						((sprῸ)A_0.ᜅ()).ᜂ().ᜁ(spr_u255B.ᜂ(), Encoding.ASCII.GetString((byte[])spr_u255B.ᜀ()));
						num2 = 10;
						continue;
					}
					case 9:
					{
						Match match;
						if (match.Groups[PdfNamedAction.b("歷\ue08e", num)].Success)
						{
							num2 = 15;
							continue;
						}
						break;
					}
					case 11:
					{
						Match match;
						if (match.Groups[PdfNamedAction.b("ﺌﮎ\uf490\ue392", num)].Success)
						{
							num2 = 2;
							continue;
						}
						break;
					}
					case 12:
					{
						spr\u255B spr_u255B;
						if (spr_u255B.ᜁ() == ArrayItemTypeEnum.EncodingItem)
						{
							num2 = 8;
							continue;
						}
						break;
					}
					case 13:
						num2 = 0;
						continue;
					case 14:
					{
						int num4;
						int num5;
						if (num4 > num5)
						{
							num2 = 5;
							continue;
						}
						((sprῸ)A_0.ᜅ()).ᜂ().ᜁ(num4, PdfNamedAction.b("ꎌ\ue18eﺐ\ue792\uf194\uf296ﾘ", num));
						int num6;
						num4 += num6;
						num2 = 18;
						continue;
					}
					case 15:
					{
						Match match;
						int num7 = int.Parse(match.Groups[PdfNamedAction.b("\ueb8cﶎﺐﺒ", num)].Value);
						int num6 = int.Parse(match.Groups[PdfNamedAction.b("ﺌﮎ\uf490\ue392", num)].Value);
						int num5 = int.Parse(match.Groups[PdfNamedAction.b("歷\ue08e", num)].Value);
						int num4 = num7;
						num2 = 6;
						continue;
					}
					case 16:
					{
						IEnumerator enumerator;
						if (!enumerator.MoveNext())
						{
							num2 = 13;
							continue;
						}
						spr\u255B spr_u255B = (spr\u255B)enumerator.Current;
						num2 = 1;
						continue;
					}
					case 17:
					{
						Match match;
						if (match.Groups[PdfNamedAction.b("\ueb8cﶎﺐﺒ", num)].Success)
						{
							num2 = 4;
							continue;
						}
						break;
					}
					case 18:
						goto IL_0A71;
					}
					goto IL_09E8;
					IL_0A71:
					num2 = 14;
					continue;
					IL_0C77:
					num2 = 16;
					continue;
					IL_09E8:
					goto IL_0C77;
				}
				IL_0CA9:
				return;
			}
			finally
			{
				for (;;)
				{
					IEnumerator enumerator;
					IDisposable disposable = enumerator as IDisposable;
					num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								disposable.Dispose();
								break;
							}
							num2 = 2;
							continue;
						case 1:
							if (disposable != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_0D12;
						case 2:
							goto IL_0D10;
						}
						break;
					}
				}
				IL_0D10:
				IL_0D12:;
			}
			goto IL_0D13;
			IL_04FC:
			A_0.ᜉ().ᜀ().ᜁ(this.ᜁ(A_1));
			return;
			IL_0552:
			A_0.ᜉ().ᜀ().ᜅ(this.ᜄ(A_1));
			return;
			IL_056A:
			A_0.ᜉ().ᜀ(this.ᜅ(A_1));
			return;
			IL_0903:
			A_0.ᜉ().ᜀ().ᜀ(this.ᜅ(A_1));
			return;
			IL_096E:
			A_0.ᜉ().ᜀ().ᜄ(this.ᜅ(A_1));
			return;
			IL_0D13:
			A_0.ᜉ().ᜀ().ᜅ(this.ᜅ(A_1));
			return;
			IL_0D2B:
			A_0.ᜉ().ᜀ().ᜂ(this.ᜆ(A_1));
			return;
			IL_0D43:
			A_0.ᜉ().ᜀ().ᜁ(this.ᜄ(A_1));
			this.ᜅ.ᜀ(A_0.ᜉ().ᜀ().ᜆ());
			return;
			IL_0D76:
			A_0.ᜉ().ᜀ().ᜁ(this.ᜆ(A_1));
			return;
			IL_0D8F:
			A_0.ᜉ().ᜀ((double)this.ᜄ(A_1));
			return;
			IL_0DA3:
			A_0.ᜉ().ᜂ(this.ᜄ(A_1));
			return;
			IL_0DB6:
			A_0.ᜉ().ᜀ().ᜁ(this.ᜅ(A_1));
			return;
			IL_0DCE:
			this.ᜀ(A_0, (spr\u24C7)A_1.ᜁ());
			return;
			IL_0E04:
			return;
			IL_0E06:
			A_0.ᜉ().ᜅ().ᜀ(this.ᜅ(A_1));
			return;
			IL_0E1E:
			A_0.ᜉ().ᜀ().ᜄ(A_1.ᜁ().ToString());
			return;
		}
		}
	}

	// Token: 0x060023EC RID: 9196 RVA: 0x001BEFFC File Offset: 0x001BDFFC
	private double[] ᜆ(sprṎ A_0)
	{
		int num = 19;
		try
		{
			switch (0)
			{
			default:
			{
				int num2 = 15;
				double[] array;
				for (;;)
				{
					int num4;
					int num6;
					switch (num2)
					{
					case 0:
						goto IL_026A;
					case 1:
					{
						string text;
						if (text != string.Empty)
						{
							num2 = 9;
							continue;
						}
						goto IL_00C3;
					}
					case 2:
						goto IL_017A;
					case 3:
					{
						double[] array2;
						array = array2;
						num2 = 4;
						continue;
					}
					case 4:
						goto IL_0144;
					case 5:
						goto IL_01ED;
					case 6:
					{
						string text2;
						string[] array3 = text2.Trim().Split(new char[] { ' ', '\t' });
						int num3 = 0;
						string[] array4 = array3;
						num4 = 0;
						num2 = 7;
						continue;
					}
					case 7:
						goto IL_0236;
					case 8:
					{
						int num3;
						double[] array2 = new double[num3];
						int num5 = 0;
						string[] array3;
						string[] array5 = array3;
						num6 = 0;
						num2 = 2;
						continue;
					}
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0099;
						default:
						{
							if (false)
							{
							}
							string text;
							double[] array2;
							int num5;
							array2[num5++] = sprᲄ.ᜀ(text);
							num2 = 19;
							continue;
						}
						}
						break;
					case 10:
					{
						string[] array4;
						if (num4 >= array4.Length)
						{
							num2 = 8;
							continue;
						}
						string text3 = array4[num4];
						goto IL_0099;
					}
					case 11:
					{
						string text2;
						if (text2.Length > 0)
						{
							num2 = 6;
							continue;
						}
						goto IL_025E;
					}
					case 12:
					{
						string text3;
						if (text3 != string.Empty)
						{
							num2 = 16;
							continue;
						}
						goto IL_01ED;
					}
					case 13:
						goto IL_0236;
					case 14:
						goto IL_017A;
					case 16:
					{
						int num3;
						num3++;
						num2 = 5;
						continue;
					}
					case 17:
					{
						string text2 = (string)A_0.ᜁ();
						num2 = 11;
						continue;
					}
					case 18:
					{
						string[] array5;
						if (num6 >= array5.Length)
						{
							num2 = 3;
							continue;
						}
						string text = array5[num6];
						num2 = 1;
						continue;
					}
					case 19:
						goto IL_00C3;
					}
					if (A_0.ᜀ() == ObjectTypeEnum.InlineArray)
					{
						num2 = 17;
						continue;
					}
					goto IL_025E;
					IL_0099:
					num2 = 12;
					continue;
					IL_00C3:
					num6++;
					num2 = 14;
					continue;
					IL_017A:
					num2 = 18;
					continue;
					IL_01ED:
					num4++;
					num2 = 13;
					continue;
					IL_0236:
					num2 = 10;
					continue;
					IL_025E:
					num2 = 0;
				}
				IL_0144:
				return array;
				IL_026A:
				break;
			}
			}
		}
		catch (FormatException)
		{
			spr\u2358.ᜀ(string.Format(PdfNamedAction.b("풐\ue192\ue794\uf896\ueb98뮚\ued9cﺞ펠킢첤즦캨讪첬\uddae쎰튲체趶馸삺趼슾", num), (string)A_0.ᜁ()));
		}
		if (true)
		{
		}
		return new double[0];
	}

	// Token: 0x060023ED RID: 9197 RVA: 0x001BF2D4 File Offset: 0x001BE2D4
	private string ᜅ(sprṎ A_0)
	{
		while (A_0.ᜀ() != ObjectTypeEnum.String)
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
				return string.Empty;
			}
		}
		return (string)A_0.ᜁ();
	}

	// Token: 0x060023EE RID: 9198 RVA: 0x001BF32C File Offset: 0x001BE32C
	private int ᜄ(sprṎ A_0)
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00F0;
				default:
					if (false)
					{
					}
					num = 6;
					continue;
				}
				break;
			case 1:
				goto IL_00CD;
			case 2:
				goto IL_00F0;
			case 3:
				if (A_0.ᜁ() is int)
				{
					num = 7;
					continue;
				}
				return int.MinValue;
			case 4:
				if (true)
				{
				}
				break;
			case 5:
				if (A_0.ᜁ() is double)
				{
					num = 2;
					continue;
				}
				num = 3;
				continue;
			case 6:
				if (A_0.ᜀ() == ObjectTypeEnum.Integer)
				{
					num = 1;
					continue;
				}
				return int.MinValue;
			case 7:
				goto IL_0091;
			}
			if (A_0.ᜀ() != ObjectTypeEnum.Number)
			{
				num = 0;
				continue;
			}
			IL_00CD:
			num = 5;
		}
		IL_0091:
		return (int)A_0.ᜁ();
		IL_00F0:
		return (int)((double)A_0.ᜁ());
	}

	// Token: 0x060023EF RID: 9199 RVA: 0x001BF430 File Offset: 0x001BE430
	private double ᜃ(sprṎ A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (A_0.ᜁ() is double)
				{
					if (true)
					{
					}
					num = 1;
					continue;
				}
				goto IL_008C;
			case 1:
				goto IL_0080;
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
					num = 0;
					continue;
				}
				break;
			}
			IL_0020:
			if (A_0.ᜀ() == ObjectTypeEnum.Number)
			{
				num = 3;
				continue;
			}
			goto IL_008C;
			goto IL_0020;
		}
		IL_0080:
		return (double)A_0.ᜁ();
		IL_008C:
		return double.MinValue;
	}

	// Token: 0x060023F0 RID: 9200 RVA: 0x001BF4D4 File Offset: 0x001BE4D4
	private double ᜂ(sprṎ A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0109;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num = 6;
					continue;
				}
				break;
			case 1:
				num = 5;
				continue;
			case 3:
				goto IL_0094;
			case 4:
				if (A_0.ᜀ() == ObjectTypeEnum.String)
				{
					num = 1;
					continue;
				}
				goto IL_0115;
			case 5:
				if (A_0.ᜁ() is string)
				{
					num = 3;
					continue;
				}
				goto IL_0115;
			case 6:
				if (A_0.ᜁ() is double)
				{
					num = 7;
					continue;
				}
				goto IL_0096;
			case 7:
				goto IL_00D9;
			}
			if (A_0.ᜀ() == ObjectTypeEnum.Number)
			{
				num = 0;
				continue;
			}
			IL_0096:
			num = 4;
		}
		IL_0094:
		double minValue = double.MinValue;
		double.TryParse(sprᲄ.ᜁ((string)A_0.ᜁ()), NumberStyles.Float, CultureInfo.InvariantCulture, out minValue);
		return minValue;
		IL_00D9:
		IL_0109:
		return (double)A_0.ᜁ();
		IL_0115:
		return double.MinValue;
	}

	// Token: 0x060023F1 RID: 9201 RVA: 0x001BF600 File Offset: 0x001BE600
	private bool ᜁ(sprṎ A_0)
	{
		int num = 0;
		bool flag;
		for (;;)
		{
			switch (num)
			{
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (A_0.ᜁ() is string)
					{
						num = 2;
						continue;
					}
					return false;
				}
				break;
			case 2:
				try
				{
					flag = bool.Parse((string)A_0.ᜁ());
					goto IL_0085;
				}
				catch (FormatException)
				{
					return false;
				}
				goto IL_0048;
			case 3:
				goto IL_0048;
			}
			IL_0020:
			if (A_0.ᜀ() == ObjectTypeEnum.String)
			{
				num = 3;
				continue;
			}
			break;
			goto IL_0020;
			IL_0048:
			num = 1;
		}
		return false;
		IL_0085:
		if (true)
		{
		}
		return flag;
	}

	// Token: 0x060023F2 RID: 9202 RVA: 0x001BF6B8 File Offset: 0x001BE6B8
	private sprᡗ ᜀ(sprṎ A_0)
	{
		while (A_0.ᜀ() != ObjectTypeEnum.Array)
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
				return null;
			}
		}
		if (true)
		{
		}
		return (sprᡗ)A_0.ᜁ();
	}

	// Token: 0x060023F3 RID: 9203 RVA: 0x001BF70C File Offset: 0x001BE70C
	private void ᜀ(spr\u24B9 A_0, spr\u24C7 A_1)
	{
		IEnumerator enumerator = A_1.ᜀ().GetEnumerator();
		try
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 1:
				{
					if (!enumerator.MoveNext())
					{
						num = 4;
						continue;
					}
					sprṎ sprṎ = (sprṎ)enumerator.Current;
					this.ᜀ(A_0, sprṎ);
					num = 0;
					continue;
				}
				case 3:
					goto IL_0074;
				case 4:
					num = 3;
					continue;
				}
				IL_0052:
				num = 1;
				continue;
				goto IL_0052;
			}
			IL_0074:;
		}
		finally
		{
			for (;;)
			{
				IDisposable disposable = enumerator as IDisposable;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00B4;
					case 1:
						if (disposable != null)
						{
							num = 2;
							continue;
						}
						goto IL_00DA;
					case 2:
						disposable.Dispose();
						num = 0;
						continue;
					}
					break;
				}
			}
			IL_00B4:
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
				break;
			}
			IL_00DA:;
		}
	}

	// Token: 0x060023F4 RID: 9204 RVA: 0x001BF810 File Offset: 0x001BE810
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u21E9()
	{
		int num = 12;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		spr\u21E9.ᜆ = new Regex(PdfNamedAction.b("ꊉ튋튍잏뢑벓ꦕ꒗\ud999ꊛ뎝龟說钣讥醧쮩膫좭\uf1af龱\uf2b3\uebb5銷鎹閻뎽쪿뻁\uecc3釅郇雉鯋\ue5cd\uf8cf\uedd1\ue8d3臕胗\ue4d9\uf1db\ue1dd믟뻡胣믥쏧쏩엫\ue3ed\ufaef軱\udcf3룵ꓷ극ퟻ훽㿿㸁䨃㠅匇吉㜋刍䜏丑易䨕瘗䜙㜛㜝ट⼡⸣娥'栩瀫礭ᬯᨱଳਵ稷й朻怽笿ṁ㙃ᩅ♇ᝉ杋杍祏", num), RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace);
		spr\u21E9.ᜇ = new Regex(PdfNamedAction.b("풉킋\ud98d몏몑ꮓꪕ\udb97ꮙꊛ얝ﺟﺡ\uf3a3瘟\udaa7\uf6a9슫\uf3ad骯鮱\ue8b3\ue1b5銷銹莻芽莿\uf0c1遲鷅雇雉鯋鋍ꋏ軑뫓试\uf2d7\uf3d9胛觝쫟쫡\udbe3\udae5黧诩胫鯭闯쳱\ud9f3짵ꏷ\ua6f9飻ꏽ⫿⬁", num), RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace);
	}

	// Token: 0x04001E27 RID: 7719
	private spr᥍ ᜀ;

	// Token: 0x04001E28 RID: 7720
	private spr᥍ ᜁ;

	// Token: 0x04001E29 RID: 7721
	private spr᥍ ᜂ;

	// Token: 0x04001E2A RID: 7722
	private spr᥍ ᜃ;

	// Token: 0x04001E2B RID: 7723
	private spr\u24B9 ᜄ;

	// Token: 0x04001E2C RID: 7724
	private spr\u1DAA ᜅ;

	// Token: 0x04001E2D RID: 7725
	private static Regex ᜆ;

	// Token: 0x04001E2E RID: 7726
	private static Regex ᜇ;
}
