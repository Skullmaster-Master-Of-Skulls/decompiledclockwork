using System;
using System.Collections;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x020004C7 RID: 1223
internal class spr\u2589 : spr\u227D
{
	// Token: 0x060020CB RID: 8395 RVA: 0x0019877C File Offset: 0x0019777C
	public spr\u2589(string A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x060020CC RID: 8396 RVA: 0x00198798 File Offset: 0x00197798
	public sprᢻ[] ᜀ()
	{
		int num = 9;
		sprᢻ[] array2;
		try
		{
			switch (0)
			{
			default:
				for (;;)
				{
					string[] files = Directory.GetFiles(this.ᜀ);
					int num2 = 3;
					for (;;)
					{
						ArrayList arrayList;
						switch (num2)
						{
						case 0:
							goto IL_041E;
						case 1:
						{
							int num3;
							if (num3 >= files.Length)
							{
								num2 = 0;
								continue;
							}
							try
							{
								for (;;)
								{
									string text = "";
									int num4 = files[num3].LastIndexOf('.');
									num2 = 10;
									for (;;)
									{
										sprᢻ sprᢻ;
										sprᢻ sprᢻ2;
										int num5;
										sprᢻ[] array;
										switch (num2)
										{
										case 0:
											if (string.Compare(text, spr\u25A2.ᜂ().ᜃ(), true) != 0)
											{
												num2 = 3;
												continue;
											}
											goto IL_01C1;
										case 1:
											if (sprᢻ != null)
											{
												num2 = 23;
												continue;
											}
											goto IL_03F6;
										case 2:
											goto IL_03F6;
										case 3:
											num2 = 18;
											continue;
										case 4:
											goto IL_0393;
										case 5:
											goto IL_03F6;
										case 6:
											if (sprᢻ2 != null)
											{
												num2 = 14;
												continue;
											}
											goto IL_03F6;
										case 7:
											if (string.Compare(text, spr\u25A2.ᜁ().ᜂ(), true) != 0)
											{
												num2 = 15;
												continue;
											}
											goto IL_0180;
										case 8:
											if (string.Compare(text, spr\u25A2.ᜁ().ᜃ(), true) == 0)
											{
												num2 = 12;
												continue;
											}
											num2 = 24;
											continue;
										case 9:
											goto IL_03C3;
										case 10:
											if (num4 < files[num3].Length - 1)
											{
												num2 = 17;
												continue;
											}
											goto IL_03C3;
										case 11:
											goto IL_01C1;
										case 12:
											goto IL_0180;
										case 13:
											goto IL_0393;
										case 14:
											arrayList.Add(sprᢻ2);
											num2 = 19;
											continue;
										case 15:
											switch ((1 == 1) ? 1 : 0)
											{
											case 0:
											case 2:
												goto IL_036F;
											default:
												if (false)
												{
												}
												num2 = 8;
												continue;
											}
											break;
										case 16:
											num2 = 2;
											continue;
										case 17:
											text = files[num3].Substring(num4 + 1, files[num3].Length - num4 - 1);
											num2 = 9;
											continue;
										case 18:
											if (string.Compare(text, spr\u25A2.ᜂ().ᜁ(), true) == 0)
											{
												num2 = 11;
												continue;
											}
											goto IL_03F6;
										case 19:
											goto IL_03F6;
										case 20:
											goto IL_0402;
										case 21:
											if (num5 >= array.Length)
											{
												num2 = 16;
												continue;
											}
											goto IL_036F;
										case 22:
										{
											spr\u227D spr_u227D = spr\u20B9.ᜀ().ᜄ().ᜀ(files[num3]);
											array = spr_u227D.ᜀ();
											num5 = 0;
											num2 = 13;
											continue;
										}
										case 23:
											arrayList.Add(sprᢻ);
											num2 = 5;
											continue;
										case 24:
											if (string.Compare(text, spr\u25A2.ᜁ().ᜁ(), true) == 0)
											{
												num2 = 22;
												continue;
											}
											num2 = 0;
											continue;
										}
										break;
										IL_0180:
										spr\u2512 spr_u = new spr\u1D2D(files[num3]);
										spr\u242A spr_u242A = new spr\u242A();
										sprᢻ = spr_u242A.ᜀ(spr_u);
										num2 = 1;
										continue;
										IL_01C1:
										spr\u2512 spr_u2 = new spr\u1D2D(files[num3]);
										spr\u20D6 spr_u20D = new spr\u20D6();
										sprᢻ2 = spr_u20D.ᜀ(spr_u2);
										num2 = 6;
										continue;
										IL_036F:
										sprᢻ sprᢻ3 = array[num5];
										arrayList.Add(sprᢻ3);
										num5++;
										num2 = 4;
										continue;
										IL_0393:
										num2 = 21;
										continue;
										IL_03C3:
										num2 = 7;
										continue;
										IL_03F6:
										num2 = 20;
									}
								}
								IL_0402:
								goto IL_00BF;
							}
							catch
							{
								if (spr\u23A2.ᜀ().ᜂ() != spr\u23A2.ParsingStrictness.Tolerant)
								{
									throw;
								}
								goto IL_00BF;
							}
							goto IL_041E;
							IL_00BF:
							num3++;
							num2 = 7;
							continue;
						}
						case 2:
							goto IL_0441;
						case 3:
						{
							if (files.Length < 1)
							{
								num2 = 5;
								continue;
							}
							arrayList = new ArrayList(files.Length);
							int num3 = 0;
							num2 = 6;
							continue;
						}
						case 4:
							goto IL_00BA;
						case 5:
							array2 = new sprᢻ[0];
							num2 = 4;
							continue;
						case 6:
							goto IL_0082;
						case 7:
							goto IL_0082;
						}
						break;
						IL_0082:
						num2 = 1;
						continue;
						IL_041E:
						array2 = (sprᢻ[])arrayList.ToArray(typeof(sprᢻ));
						num2 = 2;
					}
				}
				IL_00BA:
				IL_0441:
				break;
			}
		}
		catch (spr\u222D)
		{
			throw;
		}
		catch (Exception ex)
		{
			throw new spr\u222D(PdfNamedAction.b("솆\ue688\ue58a歷꾎\ue190\uf292\ue794\ue496\uf098\uf59a煮뾞쒠\udba2욤슦\ud9a8\udfaa쒬삮\udfb0", num), ex);
		}
		if (true)
		{
		}
		return array2;
	}

	// Token: 0x04001CAB RID: 7339
	private string ᜀ;
}
