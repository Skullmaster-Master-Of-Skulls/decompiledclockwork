using System;
using System.Collections;
using Spire.Pdf.Actions;

// Token: 0x02000B51 RID: 2897
internal class sprᬖ
{
	// Token: 0x06005ADC RID: 23260 RVA: 0x0048CD88 File Offset: 0x0048BD88
	private sprᬖ()
	{
	}

	// Token: 0x06005ADD RID: 23261 RVA: 0x0048CD9C File Offset: 0x0048BD9C
	public static void ᜀ(spr\u2303 A_0, bool A_1)
	{
		switch (0)
		{
		default:
		{
			sprᬖ.ᜀ(A_0, A_0.ᜂ(), "", A_1);
			ArrayList arrayList = new ArrayList();
			IEnumerator enumerator = ((IEnumerable)A_0.ᜁ()).GetEnumerator();
			goto IL_011D;
			try
			{
				for (;;)
				{
					IL_011D:
					int num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							spr\u21B5 spr_u21B;
							if (spr_u21B.ᜂ().ᜁ() > 0)
							{
								num = 2;
								continue;
							}
							break;
						}
						case 2:
						{
							spr\u21B5 spr_u21B;
							arrayList.Add(spr_u21B);
							num = 1;
							continue;
						}
						case 4:
						{
							if (!enumerator.MoveNext())
							{
								num = 6;
								continue;
							}
							spr\u21B5 spr_u21B = (spr\u21B5)enumerator.Current;
							num = 0;
							continue;
						}
						case 5:
							goto IL_01D8;
						case 6:
							num = 5;
							continue;
						}
						IL_018E:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_011D;
						default:
							if (false)
							{
							}
							num = 4;
							continue;
						}
						goto IL_018E;
					}
				}
				IL_01D8:
				goto IL_0106;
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
								num = 2;
								continue;
							}
							goto IL_0224;
						case 1:
							goto IL_0222;
						case 2:
							disposable.Dispose();
							num = 1;
							continue;
						}
						break;
					}
				}
				IL_0222:
				IL_0224:;
			}
			return;
			for (;;)
			{
				IL_0106:
				IEnumerator enumerator2 = arrayList.GetEnumerator();
				try
				{
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 1:
							goto IL_00B8;
						case 2:
							goto IL_0067;
						case 3:
							num = 1;
							continue;
						case 4:
						{
							if (!enumerator2.MoveNext())
							{
								num = 3;
								continue;
							}
							spr\u21B5 spr_u21B2 = (spr\u21B5)enumerator2.Current;
							sprᬖ.ᜀ(A_0, spr_u21B2.ᜂ(), spr_u21B2.ᜁ(), A_1);
							num = 2;
							continue;
						}
						}
						goto IL_005D;
						IL_0067:
						num = 4;
						continue;
						IL_005D:
						if (true)
						{
						}
						goto IL_0067;
					}
					IL_00B8:
					break;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable2 = enumerator2 as IDisposable;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (disposable2 != null)
								{
									num = 2;
									continue;
								}
								goto IL_0105;
							case 1:
								goto IL_0103;
							case 2:
								disposable2.Dispose();
								num = 1;
								continue;
							}
							break;
						}
					}
					IL_0103:
					IL_0105:;
				}
			}
			return;
		}
		}
	}

	// Token: 0x06005ADE RID: 23262 RVA: 0x0048CFEC File Offset: 0x0048BFEC
	private static void ᜀ(spr\u2303 A_0, spr\u17C3 A_1, string A_2, bool A_3)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			int num2 = A_2.LastIndexOf('/');
			string text = A_2.Substring(0, num2 + 1);
			string text2 = A_2.Substring(num2 + 1);
			string text3 = PdfNamedAction.b("ﭿ늁旅ﶅ릇\uf789펋ﲍ\uf58fﺑ\ue793릕\ue397ꢙ\ue19b낝튟잡좣향", num);
			object obj;
			if (!text.StartsWith(PdfNamedAction.b("꽿", num)))
			{
				obj = PdfNamedAction.b("꽿", num);
				goto IL_0228;
			}
			IL_0211:
			obj = "";
			IL_0228:
			string text4 = string.Format(text3, obj, text, text2);
			spr\u21B5 spr_u21B = new spr\u21B5(text4, PdfNamedAction.b("\ue17f\uf281\uf483\uea85\ue187\ue989\ued8b揄憐\ufd91望릕\uee97\uf499\uf89b낝쾟튡솣좥킧잩삫좭\udfaf삱\ud9b3ힵ첷즹醻캽ꆿꇁ꿃Ʂ꿇꿉\ue2cb볍뗏뻑뗓ꋕ뇗뗙닛귝裟诡铣闥쏧鋩臫苭", num));
			sprḋ sprḋ = new sprḋ(spr_u21B.ᜅ(), A_3);
			sprḋ.ᜇ(PdfNamedAction.b("퉿\ue781\ue883\ue785ﲇ\ue389\ue38b\ue08d\ue38f晴ﶓ\ue695\ueb97", num));
			sprḋ.ᜅ(PdfNamedAction.b("\uf87f\uef81\ue883\ue885ﮇ", num), PdfNamedAction.b("\ue87f\uf681\uf083\uf685늇ꖉꎋﶍ\uf38f晴\uf193ﮕ聯\ue999늛\uf19d킟잡쪣\udea5얧용쪫솭슯\udfb1햳습쮷钹펻첽ꞿ\uedc1듃Ʂꯇꇉ귋꧍뗏\ufdd1\ue6d3\ue6d5\ue8d7\uecd9\uf3db곝藟軡藣鋥臧藩苫鷭飯鯱蓳藵", num));
			IEnumerator enumerator = ((IEnumerable)A_1).GetEnumerator();
			try
			{
				int num3 = 1;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						num3 = 4;
						continue;
					case 2:
					{
						sprἌ sprἌ;
						if (sprἌ.ᜀ())
						{
							num3 = 5;
							continue;
						}
						goto IL_0183;
					}
					case 4:
						goto IL_01C3;
					case 5:
						sprḋ.ᜅ(PdfNamedAction.b("푿\ue381\uf683\ue185\ued87ﺉ솋\ue18d\uf48f\uf791", num), PdfNamedAction.b("앿嬨\uf083\ue385慎\ue489\ued8b\ue28d", num));
						num3 = 6;
						continue;
					case 6:
						goto IL_0183;
					case 7:
					{
						IL_009E:
						if (!enumerator.MoveNext())
						{
							num3 = 0;
							continue;
						}
						sprἌ sprἌ = (sprἌ)enumerator.Current;
						sprḋ.ᜉ(PdfNamedAction.b("퉿\ue781\ue883\ue785ﲇ\ue389\ue38b\ue08d\ue38f晴ﶓ\ue695", num));
						sprḋ.ᜅ(PdfNamedAction.b("쥿\ue681", num), sprἌ.ᜁ());
						sprḋ.ᜅ(PdfNamedAction.b("푿ﮁ\uf483\ue385", num), sprἌ.ᜃ());
						sprḋ.ᜅ(PdfNamedAction.b("푿\ue381\uf683\ue185\ued87ﺉ", num), sprἌ.ᜂ());
						num3 = 2;
						continue;
					}
					}
					IL_0095:
					num3 = 7;
					continue;
					goto IL_0095;
					IL_0183:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009E;
					default:
						if (false)
						{
						}
						sprḋ.ᜈ();
						num3 = 3;
						break;
					}
				}
				IL_01C3:
				goto IL_029A;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num3 = 2;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_020E;
						case 1:
							disposable.Dispose();
							num3 = 0;
							continue;
						case 2:
							if (disposable != null)
							{
								num3 = 1;
								continue;
							}
							goto IL_0210;
						}
						break;
					}
				}
				IL_020E:
				IL_0210:;
			}
			goto IL_0211;
			IL_029A:
			if (true)
			{
			}
			sprḋ.ᜆ();
			A_0.ᜁ().ᜀ(spr_u21B);
			return;
		}
		}
	}
}
