using System;
using System.Collections;
using System.Collections.Generic;
using Spire.Pdf.Actions;

// Token: 0x02000501 RID: 1281
internal class spr\u1A9D
{
	// Token: 0x0600225A RID: 8794 RVA: 0x001A821C File Offset: 0x001A721C
	private spr\u1A9D()
	{
	}

	// Token: 0x0600225B RID: 8795 RVA: 0x001A8230 File Offset: 0x001A7230
	public static void ᜀ(sprῑ A_0, bool A_1)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			sprḋ sprḋ;
			for (;;)
			{
				spr\u177C spr_u177C = new spr\u177C();
				spr\u177C spr_u177C2 = new spr\u177C();
				IEnumerator enumerator = ((IEnumerable)A_0.ᜁ()).GetEnumerator();
				if (true)
				{
				}
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0487;
					case 1:
						try
						{
							num2 = 6;
							for (;;)
							{
								spr\u21B5 spr_u21B;
								switch (num2)
								{
								case 0:
									goto IL_0256;
								case 1:
								{
									string text;
									int num3;
									if (spr᱅.វ.TryGetValue(text, out num3))
									{
										num2 = 8;
										continue;
									}
									goto IL_01F1;
								}
								case 2:
									if (spr᱅.វ == null)
									{
										num2 = 13;
										continue;
									}
									goto IL_0256;
								case 3:
									num2 = 14;
									continue;
								case 4:
									num2 = 11;
									continue;
								case 5:
									num2 = 2;
									continue;
								case 7:
								{
									string text;
									if ((text = spr_u21B.ᜄ()) != null)
									{
										num2 = 5;
										continue;
									}
									goto IL_01F1;
								}
								case 8:
									num2 = 12;
									continue;
								case 11:
									goto IL_01F1;
								case 12:
								{
									int num3;
									switch (num3)
									{
									case 0:
										break;
									case 1:
									case 2:
									case 3:
									case 4:
									case 5:
									case 6:
									case 7:
									case 8:
										spr_u177C[spr_u21B.ᜃ()] = spr_u21B.ᜄ();
										num2 = 9;
										continue;
									default:
										num2 = 4;
										continue;
									}
									break;
								}
								case 13:
									spr᱅.វ = new Dictionary<string, int>(9)
									{
										{
											PdfNamedAction.b("\uef8d\ue08f\ue291\uf893ﾕﮗﮙ\ue89b\uf79d쾟첡讣킥욧캩芫솭삯ힱ\udab3캵햷횹\udabb톽늿꿁ꗃ닅믇\ue7c9볋꿍돏맑뗓뇕뷗\uf4d9껛믝賟菡郣迥蟧蓩鿫蛭駯英蟳\uddf5胷韹郻", num),
											0
										},
										{
											PdfNamedAction.b("\ue78dﶏ\uf391\uf393\uf395랗\uf899\uf19b\uee9d", num),
											1
										},
										{
											PdfNamedAction.b("\ue78dﶏ\uf391\uf393\uf395랗\ue299놛ﮝ춟쒡", num),
											2
										},
										{
											PdfNamedAction.b("\ue78dﶏ\uf391\uf393\uf395랗ﶙ\uf59b\uf89d", num),
											3
										},
										{
											PdfNamedAction.b("\ue78dﶏ\uf391\uf393\uf395랗\uf099\uec9bﮝ잟", num),
											4
										},
										{
											PdfNamedAction.b("\ue78dﶏ\uf391\uf393\uf395랗\ue299놛\uee9d쎟\ud8a1", num),
											5
										},
										{
											PdfNamedAction.b("\ue78dﶏ\uf391\uf393\uf395랗\uea99\uf29b劣", num),
											6
										},
										{
											PdfNamedAction.b("\ue78dﶏ\uf391\uf393\uf395랗\ue299놛\ue99d춟쒡", num),
											7
										},
										{
											PdfNamedAction.b("\uef8d\ue08f\ue291\uf893ﾕﮗﮙ\ue89b\uf79d쾟첡讣킥욧캩芫솭삯ힱ\udab3캵햷횹\udabb톽늿꿁ꗃ닅믇\ue7c9ꏋ\ua8cd뛏믑럓돕볗뗙뿛ꯝ跟蟡諣鋥웧藩軫裭藯臱音韵賷鿹飻룽濿氁瀃", num),
											8
										}
									};
									goto IL_01E3;
								case 14:
									goto IL_0365;
								case 15:
									if (!enumerator.MoveNext())
									{
										num2 = 3;
										continue;
									}
									spr_u21B = (spr\u21B5)enumerator.Current;
									num2 = 7;
									continue;
								}
								goto IL_0113;
								IL_01E3:
								num2 = 0;
								continue;
								IL_01F1:
								spr_u177C2.Add(spr_u21B.ᜁ(), spr_u21B.ᜄ());
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_01E3;
								default:
									if (false)
									{
									}
									num2 = 10;
									continue;
								}
								IL_022D:
								num2 = 15;
								continue;
								IL_0113:
								goto IL_022D;
								IL_0256:
								num2 = 1;
							}
							IL_0365:
							goto IL_055B;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								num2 = 0;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										if (disposable != null)
										{
											num2 = 2;
											continue;
										}
										goto IL_03B2;
									case 1:
										goto IL_03B0;
									case 2:
										disposable.Dispose();
										num2 = 1;
										continue;
									}
									break;
								}
							}
							IL_03B0:
							IL_03B2:;
						}
						goto Block_2;
					case 2:
						goto IL_03B3;
					}
					break;
					Block_3:
					IDictionaryEnumerator enumerator2;
					try
					{
						IL_0487:
						num2 = 0;
						for (;;)
						{
							switch (num2)
							{
							case 1:
								num2 = 2;
								continue;
							case 2:
								goto IL_050D;
							case 3:
							{
								if (!enumerator2.MoveNext())
								{
									num2 = 1;
									continue;
								}
								DictionaryEntry dictionaryEntry = (DictionaryEntry)enumerator2.Current;
								spr\u1A9D.ᜁ((string)dictionaryEntry.Key, (string)dictionaryEntry.Value, sprḋ);
								num2 = 4;
								continue;
							}
							}
							IL_04E7:
							num2 = 3;
							continue;
							goto IL_04E7;
						}
						IL_050D:
						goto IL_0062;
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
									goto IL_0558;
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
									goto IL_055A;
								}
								break;
							}
						}
						IL_0558:
						IL_055A:;
					}
					goto IL_055B;
					IL_0062:
					spr\u1A9D.ᜁ(PdfNamedAction.b("ﲍ\uf58fﺑ\ue793", num), PdfNamedAction.b("\uef8d\ue08f\ue291\uf893ﾕﮗﮙ\ue89b\uf79d쾟첡讣킥욧캩芫솭삯ힱ\udab3캵햷횹\udabb톽늿꿁ꗃ닅믇\ue7c9볋꿍돏맑뗓뇕뷗\uf4d9껛믝賟菡郣迥蟧蓩鿫蛭駯英蟳\uddf5胷韹郻", num), sprḋ);
					spr\u1A9D.ᜁ(PdfNamedAction.b("\uf68dﶏﺑ", num), PdfNamedAction.b("\uef8d\ue08f\ue291\uf893ﾕﮗﮙ\ue89b\uf79d쾟첡讣\udea5얧용", num), sprḋ);
					IDictionaryEnumerator enumerator3 = spr_u177C2.GetEnumerator();
					num2 = 2;
					continue;
					Block_2:
					try
					{
						IL_03B3:
						num2 = 4;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_0439;
							case 1:
								num2 = 0;
								continue;
							case 2:
							{
								if (!enumerator3.MoveNext())
								{
									num2 = 1;
									continue;
								}
								DictionaryEntry dictionaryEntry2 = (DictionaryEntry)enumerator3.Current;
								spr\u1A9D.ᜀ((string)dictionaryEntry2.Key, (string)dictionaryEntry2.Value, sprḋ);
								num2 = 3;
								continue;
							}
							}
							IL_03DB:
							num2 = 2;
							continue;
							goto IL_03DB;
						}
						IL_0439:
						goto IL_05DF;
					}
					finally
					{
						for (;;)
						{
							IDisposable disposable3 = enumerator3 as IDisposable;
							num2 = 2;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_0484;
								case 1:
									disposable3.Dispose();
									num2 = 0;
									continue;
								case 2:
									if (disposable3 != null)
									{
										num2 = 1;
										continue;
									}
									goto IL_0486;
								}
								break;
							}
						}
						IL_0484:
						IL_0486:;
					}
					goto Block_3;
					IL_055B:
					spr\u21B5 spr_u21B2 = new spr\u21B5(PdfNamedAction.b("ꆍ쮏톑ﮓ\uf895\uec97ﾙ\uf29b\uea9dﾟ\uf6a1\udda3횥춧\ud9a9\uf1ab肭좯\udfb1\ud8b3", num), "");
					A_0.ᜁ().ᜀ(spr_u21B2);
					sprḋ = new sprḋ(spr_u21B2.ᜅ(), A_1);
					sprḋ.ᜇ(PdfNamedAction.b("\uda8d\ue98f\ue291\uf193\ue595", num));
					sprḋ.ᜅ(PdfNamedAction.b("\uf68dﶏﺑ望\ue595", num), PdfNamedAction.b("\ue68d\ue48f\ue691\ue493겕랗떙\uef9bﶝ좟잡즣장\udba7蒩쎫\udead햯\udcb1첳\udbb5풷\udcb9펻첽궿ꏁ냃뗅\ue6c7ꗉ뻋꧍ￏꋑ뗓뗕돗믙믛믝쿟탡퓣훥\udee7엩迫臭黯蛱釳飵賷ퟹ裻蟽烿朁眃", num));
					enumerator2 = spr_u177C.GetEnumerator();
					num2 = 0;
				}
			}
			IL_05DF:
			sprḋ.ᜆ();
			return;
		}
		}
	}

	// Token: 0x0600225C RID: 8796 RVA: 0x001A8870 File Offset: 0x001A7870
	private static void ᜁ(string A_0, string A_1, sprḋ A_2)
	{
		int num = 4;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		A_2.ᜉ(PdfNamedAction.b("욁\ue183\ue085\ue987ﾉ\ue08b揄", num));
		A_2.ᜅ(PdfNamedAction.b("잁ﲃ\uf285\ued87\ue489ﾋ\ue78dﾏﲑ", num), A_0);
		A_2.ᜅ(PdfNamedAction.b("솁\ueb83\ue885ﲇ\uef89\ue28b揄쒏\ueb91\ue493\uf395", num), A_1);
		A_2.ᜈ();
	}

	// Token: 0x0600225D RID: 8797 RVA: 0x001A88F8 File Offset: 0x001A78F8
	private static void ᜀ(string A_0, string A_1, sprḋ A_2)
	{
		int num = 13;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		A_2.ᜉ(PdfNamedAction.b("쒊ﮌ\uea8e\ue390\ue192ﲔ\uf396ﲘ", num));
		A_2.ᜅ(PdfNamedAction.b("\udb8a\uec8cﶎ\ue590\udd92\uf494殺ﲘ", num), A_0);
		A_2.ᜅ(PdfNamedAction.b("좊\ue28c\ue18e\ue590\uf692ﮔ\ue396춘\ue29a\ued9c爵", num), A_1);
		A_2.ᜈ();
	}
}
