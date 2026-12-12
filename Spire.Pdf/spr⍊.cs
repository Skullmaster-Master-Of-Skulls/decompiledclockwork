using System;
using System.Collections;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment.Format;

// Token: 0x0200084F RID: 2127
internal class spr\u234A : spr\u2252
{
	// Token: 0x06004166 RID: 16742 RVA: 0x0034A440 File Offset: 0x00349440
	internal spr\u234A(sprḎ A_0)
		: base(A_0)
	{
		this.ᜀ = new spr\u1CCB(A_0);
		this.ᜀ.ᜀ(true);
	}

	// Token: 0x06004167 RID: 16743 RVA: 0x0034A46C File Offset: 0x0034946C
	protected override bool ᜀ(spr\u23D0 A_0, spr\u1DBB A_1)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			bool flag = true;
			spr\u234A.ᜀ(A_0);
			IEnumerator enumerator = A_0.GetEnumerator();
			try
			{
				int num = 14;
				for (;;)
				{
					sprᠡ sprᠡ;
					spr\u1758 spr_u;
					spr\u20E6 spr_u20E;
					switch (num)
					{
					case 0:
					{
						sprឫ sprឫ = sprᠡ.ᜇ() as sprឫ;
						num = 12;
						continue;
					}
					case 1:
						goto IL_0154;
					case 2:
						goto IL_00EA;
					case 3:
						num = 11;
						continue;
					case 4:
						base.ᜀ(spr_u);
						num = 2;
						continue;
					case 5:
						if (!A_1.ᜀ(sprᠡ))
						{
							num = 0;
							continue;
						}
						break;
					case 6:
						if (spr_u20E != null)
						{
							num = 13;
							continue;
						}
						break;
					case 7:
					{
						sprឫ sprឫ;
						this.ᜀ(sprឫ);
						num = 1;
						continue;
					}
					case 8:
						if (spr_u != null)
						{
							num = 4;
							continue;
						}
						goto IL_00EA;
					case 10:
						if (enumerator.MoveNext())
						{
							sprᠡ = (sprᠡ)enumerator.Current;
							num = 5;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0113;
						default:
							if (false)
							{
							}
							num = 3;
							continue;
						}
						break;
					case 11:
						goto IL_01B9;
					case 12:
					{
						sprឫ sprឫ;
						if (sprឫ != null)
						{
							num = 7;
							continue;
						}
						goto IL_0154;
					}
					case 13:
						goto IL_0113;
					}
					goto IL_0076;
					IL_00EA:
					spr_u20E = sprᠡ.ᜇ() as spr\u20E6;
					num = 6;
					continue;
					IL_0113:
					this.ᜀ(spr_u20E);
					num = 9;
					continue;
					IL_0115:
					num = 10;
					continue;
					IL_0076:
					goto IL_0115;
					IL_0154:
					spr_u = sprᠡ.ᜇ() as spr\u1758;
					num = 8;
				}
				IL_01B9:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 0;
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
							goto IL_0203;
						case 1:
							disposable.Dispose();
							num = 2;
							continue;
						case 2:
							goto IL_0201;
						}
						break;
					}
				}
				IL_0201:
				IL_0203:;
			}
			return flag;
		}
		}
	}

	// Token: 0x06004168 RID: 16744 RVA: 0x0034A6A4 File Offset: 0x003496A4
	private new static void ᜀ(spr\u23D0 A_0)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			spr᮱ spr᮱;
			sprᠽ sprᠽ;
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
				spr᮱ = new spr᮱();
				sprᠽ = new sprᠽ();
				IEnumerator enumerator = A_0.GetEnumerator();
				try
				{
					int num2 = 21;
					for (;;)
					{
						spr\u24C1 spr_u24C;
						sprឫ sprឫ;
						switch (num2)
						{
						case 0:
							if (!spr_u24C.ᜣ())
							{
								num2 = 8;
								continue;
							}
							break;
						case 1:
						{
							IEnumerator enumerator2 = spr_u24C.GetEnumerator();
							num2 = 11;
							continue;
						}
						case 2:
						{
							bool flag;
							if (flag)
							{
								num2 = 1;
								continue;
							}
							break;
						}
						case 3:
							goto IL_048D;
						case 4:
							if (spr_u24C.ᜌ() != 1)
							{
								num2 = 23;
								continue;
							}
							break;
						case 5:
							if (sprឫ != null)
							{
								num2 = 18;
								continue;
							}
							break;
						case 6:
							goto IL_0220;
						case 7:
							num2 = 4;
							continue;
						case 8:
						{
							float num3 = sprᠽ.ᜀ(PdfNamedAction.b("ꎂ", num), ((sprᾖ)spr_u24C.ᜀ(0)).ᜁ()).Width * sprឫ.ᜉ();
							bool flag = false;
							int num4 = 1;
							num2 = 20;
							continue;
						}
						case 9:
							goto IL_0507;
						case 11:
						{
							try
							{
								num2 = 3;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_043F;
									case 2:
									{
										IEnumerator enumerator2;
										if (!enumerator2.MoveNext())
										{
											num2 = 4;
											continue;
										}
										sprᠡ sprᠡ = (sprᠡ)enumerator2.Current;
										sprឫ sprឫ2 = new sprឫ();
										sprឫ2.ᜀ(sprᠡ.ᜇ());
										spr᮱.ᜀ(sprឫ2);
										num2 = 1;
										continue;
									}
									case 4:
										num2 = 0;
										continue;
									}
									IL_03E1:
									num2 = 2;
									continue;
									goto IL_03E1;
								}
								IL_043F:
								goto IL_039A;
							}
							finally
							{
								for (;;)
								{
									IEnumerator enumerator2;
									IDisposable disposable = enumerator2 as IDisposable;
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
											goto IL_048C;
										case 2:
											goto IL_048A;
										}
										break;
									}
								}
								IL_048A:
								IL_048C:;
							}
							goto IL_048D;
							IL_039A:
							IEnumerator enumerator3 = spr_u24C.ᜄ().ᜎ();
							num2 = 13;
							continue;
						}
						case 12:
							goto IL_01D4;
						case 13:
						{
							try
							{
								num2 = 4;
								for (;;)
								{
									switch (num2)
									{
									case 1:
										num2 = 2;
										continue;
									case 2:
										goto IL_0186;
									case 3:
									{
										IEnumerator enumerator3;
										if (!enumerator3.MoveNext())
										{
											num2 = 1;
											continue;
										}
										sprᠡ sprᠡ2 = (sprᠡ)enumerator3.Current;
										sprឫ sprឫ3 = new sprឫ();
										sprឫ3.ᜀ(sprᠡ2.ᜇ());
										spr᮱.ᜀ(sprឫ3);
										num2 = 0;
										continue;
									}
									}
									IL_0160:
									num2 = 3;
									continue;
									goto IL_0160;
								}
								IL_0186:
								goto IL_020C;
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
											goto IL_01D1;
										case 1:
											disposable2.Dispose();
											num2 = 0;
											continue;
										case 2:
											if (disposable2 != null)
											{
												num2 = 1;
												continue;
											}
											goto IL_01D3;
										}
										break;
									}
								}
								IL_01D1:
								IL_01D3:;
							}
							goto IL_01D4;
							IL_020C:
							sprᠡ sprᠡ3;
							sprᠡ3.ᜆ();
							num2 = 10;
							continue;
						}
						case 14:
						{
							float num3;
							sprᾖ sprᾖ;
							sprᾖ sprᾖ2;
							if (spr\u2499.\u1714(sprᾖ, sprᾖ2) >= (double)num3)
							{
								num2 = 15;
								continue;
							}
							int num4;
							num4++;
							num2 = 3;
							continue;
						}
						case 15:
						{
							bool flag = true;
							num2 = 17;
							continue;
						}
						case 16:
							if (sprឫ.\u1712() == 1)
							{
								num2 = 12;
								continue;
							}
							break;
						case 17:
							goto IL_0220;
						case 18:
							num2 = 16;
							continue;
						case 19:
						{
							if (!enumerator.MoveNext())
							{
								num2 = 25;
								continue;
							}
							sprᠡ sprᠡ3 = (sprᠡ)enumerator.Current;
							sprឫ = sprᠡ3.ᜇ() as sprឫ;
							num2 = 5;
							continue;
						}
						case 20:
							goto IL_048D;
						case 22:
							if (spr_u24C != null)
							{
								num2 = 7;
								continue;
							}
							break;
						case 23:
							num2 = 0;
							continue;
						case 24:
						{
							int num4;
							if (num4 >= spr_u24C.ᜌ())
							{
								num2 = 6;
								continue;
							}
							sprᾖ sprᾖ = (sprᾖ)spr_u24C.ᜀ(num4 - 1);
							sprᾖ sprᾖ2 = (sprᾖ)spr_u24C.ᜀ(num4);
							num2 = 14;
							continue;
						}
						case 25:
							num2 = 9;
							continue;
						}
						goto IL_00D5;
						IL_01D4:
						spr_u24C = sprឫ.ᜀ(0).ᜀ(0) as spr\u24C1;
						num2 = 22;
						continue;
						IL_0220:
						num2 = 2;
						continue;
						IL_0293:
						num2 = 19;
						continue;
						IL_00D5:
						goto IL_0293;
						IL_048D:
						num2 = 24;
					}
					IL_0507:;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable3 = enumerator as IDisposable;
						int num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								disposable3.Dispose();
								num2 = 1;
								continue;
							case 1:
								goto IL_054F;
							case 2:
								if (disposable3 != null)
								{
									num2 = 0;
									continue;
								}
								goto IL_0551;
							}
							break;
						}
					}
					IL_054F:
					IL_0551:;
				}
				break;
			}
			}
			sprᠽ.ᜁ();
			A_0.ᜢ();
			A_0.ᜀ(spr᮱);
			return;
		}
		}
	}

	// Token: 0x06004169 RID: 16745 RVA: 0x0034AC64 File Offset: 0x00349C64
	private new void ᜀ(sprឫ A_0)
	{
		int num = 9;
		switch (0)
		{
		default:
			for (;;)
			{
				sprត sprត = this.ᜁ.ᜄ();
				spr\u244F spr_u244F = base.ᜁ(A_0);
				spr\u2246 spr_u = new spr\u2246(spr_u244F);
				this.ᜁ.ᜄ().ᜀ(spr_u);
				this.ᜁ.ᜀ(spr_u);
				ArrayList arrayList = new ArrayList();
				int num2 = 0;
				int num3 = 11;
				for (;;)
				{
					sprἂ sprἂ;
					sprώ sprώ;
					int num4;
					switch (num3)
					{
					case 0:
					{
						sprឫ sprឫ;
						if (!this.ᜀ.ᜀ(sprឫ))
						{
							num3 = 6;
							continue;
						}
						goto IL_02C2;
					}
					case 1:
						try
						{
							num3 = 1;
							for (;;)
							{
								switch (num3)
								{
								case 2:
								{
									IEnumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num3 = 3;
										continue;
									}
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										continue;
									default:
									{
										if (false)
										{
										}
										spr\u1758 spr_u2 = (spr\u1758)enumerator.Current;
										base.ᜀ(spr_u2);
										num3 = 0;
										continue;
									}
									}
									break;
								}
								case 3:
									num3 = 4;
									continue;
								case 4:
									goto IL_01AB;
								}
								IL_0185:
								num3 = 2;
								continue;
								goto IL_0185;
							}
							IL_01AB:
							return;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator;
								IDisposable disposable = enumerator as IDisposable;
								num3 = 1;
								for (;;)
								{
									switch (num3)
									{
									case 0:
										disposable.Dispose();
										num3 = 2;
										continue;
									case 1:
										if (disposable != null)
										{
											num3 = 0;
											continue;
										}
										goto IL_01F8;
									case 2:
										goto IL_01F6;
									}
									break;
								}
							}
							IL_01F6:
							IL_01F8:;
						}
						goto IL_01F9;
					case 2:
						arrayList.Add(sprἂ);
						num3 = 5;
						continue;
					case 3:
					{
						this.ᜁ.ᜀ(sprត);
						this.ᜁ.ᜀ((float)spr_u244F.ᜂ(FormatAttributeEnum.Height) + A_0.ᜆ().Y);
						IEnumerator enumerator = arrayList.GetEnumerator();
						num3 = 1;
						continue;
					}
					case 4:
						num2++;
						num3 = 12;
						continue;
					case 5:
						goto IL_02C2;
					case 6:
						goto IL_0321;
					case 7:
					{
						if (sprἂ is spr\u1758)
						{
							num3 = 2;
							continue;
						}
						sprឫ sprឫ = new sprឫ();
						sprឫ.ᜀ(sprἂ);
						sprឫ.ᜅ(A_0);
						num3 = 0;
						continue;
					}
					case 8:
						if (num2 >= A_0.\u1712())
						{
							num3 = 3;
							continue;
						}
						sprώ = A_0.ᜀ(num2);
						num4 = 0;
						num3 = 10;
						continue;
					case 9:
						goto IL_00DB;
					case 10:
						goto IL_00DB;
					case 11:
						goto IL_00A7;
					case 12:
						goto IL_00A7;
					case 13:
						if (num4 >= sprώ.ᜌ())
						{
							num3 = 4;
							continue;
						}
						goto IL_01F9;
					}
					break;
					IL_00A7:
					num3 = 8;
					continue;
					IL_00DB:
					num3 = 13;
					continue;
					IL_01F9:
					sprἂ = sprώ.ᜀ(num4);
					num3 = 7;
					continue;
					IL_02C2:
					num4++;
					if (true)
					{
					}
					num3 = 9;
				}
			}
			IL_0321:
			throw new InvalidOperationException(PdfNamedAction.b("힆\ue888\uec8a\ue88c꾎\ue390\uf692\uf694\uf896ﺘ\uf59a\uf49c\ueb9e좠첢쮤螦쾨쪪쒬쎮풰ힲ鮴", num));
		}
	}

	// Token: 0x0600416A RID: 16746 RVA: 0x0034AFA8 File Offset: 0x00349FA8
	private new void ᜀ(spr\u20E6 A_0)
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
		this.ᜁ.ᜄ().ᜀ(new spr\u259A(A_0));
	}

	// Token: 0x04002E70 RID: 11888
	private new spr\u1CCB ᜀ;
}
