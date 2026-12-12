using System;
using System.Collections;
using System.IO;
using System.Text.RegularExpressions;
using Spire.Pdf.Actions;

// Token: 0x0200090A RID: 2314
internal class spr\u232B : spr\u2303
{
	// Token: 0x06004760 RID: 18272 RVA: 0x0038B664 File Offset: 0x0038A664
	public spr\u232B()
	{
	}

	// Token: 0x06004761 RID: 18273 RVA: 0x0038B678 File Offset: 0x0038A678
	public spr\u232B(string A_0)
	{
		using (Stream stream = new FileStream(A_0, FileMode.Open, FileAccess.Read))
		{
			this.ᜂ(stream);
		}
	}

	// Token: 0x06004762 RID: 18274 RVA: 0x0038B6C0 File Offset: 0x0038A6C0
	public spr\u232B(Stream A_0)
	{
		this.ᜂ(A_0);
	}

	// Token: 0x06004763 RID: 18275 RVA: 0x0038B6DC File Offset: 0x0038A6DC
	private void ᜂ(Stream A_0)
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
		this.ᜁ(A_0);
		base.ᜃ();
	}

	// Token: 0x06004764 RID: 18276 RVA: 0x0038B724 File Offset: 0x0038A724
	private void ᜁ(Stream A_0)
	{
		int num = 5;
		for (;;)
		{
			spr\u20C4 spr_u20C = new spr\u20C4(A_0);
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00CC;
				case 1:
				{
					if (spr_u20C.ᜟ() != PdfNamedAction.b("\uf382\ue484\uf586ﶈ", num))
					{
						goto IL_0099;
					}
					spr\u21B5 spr_u21B = spr\u232B.ᜀ(spr_u20C);
					base.ᜁ().ᜀ(spr_u21B);
					if (true)
					{
					}
					num2 = 0;
					continue;
				}
				case 2:
					if (!spr_u20C.ᜃ(PdfNamedAction.b("\uf382\ue484\ue486\ue288\uea8a\uea8c\uea8e", num)))
					{
						num2 = 3;
						continue;
					}
					num2 = 1;
					continue;
				case 3:
					return;
				case 4:
					goto IL_00CC;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0099;
					default:
						if (false)
						{
						}
						spr_u20C.ᜁ();
						num2 = 6;
						continue;
					}
					break;
				case 6:
					goto IL_00CC;
				}
				break;
				IL_0099:
				num2 = 5;
				continue;
				IL_00CC:
				num2 = 2;
			}
		}
	}

	// Token: 0x06004765 RID: 18277 RVA: 0x0038B82C File Offset: 0x0038A82C
	private static spr\u21B5 ᜀ(spr\u20C4 A_0)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			spr\u21B5 spr_u21B;
			for (;;)
			{
				IL_004E:
				string text = A_0.ᜀ(PdfNamedAction.b("\ueb84\ue686\ue488\uee8a", num), "");
				string text2 = A_0.ᜀ(PdfNamedAction.b("\ue684\ue886\ue788ﾊ\ue88c\ue18e\ue590잒\uec94\ue796ﲘ", num), "");
				A_0.ᜀ(PdfNamedAction.b("\ue684\ue886\ue488ﮊﾌ\uea8e\ue290\ue092ﲔ\uf896\uf798", num), PdfNamedAction.b("\uf684\uf386\ue688力\ue88c", num));
				spr_u21B = new spr\u21B5(text, text2);
				A_0.ᜃ(PdfNamedAction.b("\uf584\ue686ﮈﾊ", num));
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00F8:
					num2 = 4;
					break;
				default:
					if (false)
					{
					}
					num2 = 2;
					break;
				}
				string text3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 5;
						continue;
					case 1:
						num2 = 6;
						continue;
					case 2:
						goto IL_00EA;
					case 3:
						goto IL_01BB;
					case 4:
						num2 = 7;
						continue;
					case 5:
						goto IL_0156;
					case 6:
					{
						if (!(text3 == PdfNamedAction.b("\ue784\uee86\ue788\uea8aﾌ\uf68e햐\uf292\ue194\uf696", num)))
						{
							num2 = 0;
							continue;
						}
						string text4 = A_0.\u1714();
						byte[] array = Convert.FromBase64String(text4);
						spr_u21B.ᜅ().Write(array, 0, array.Length);
						num2 = 3;
						continue;
					}
					case 7:
					{
						if (!(text3 == PdfNamedAction.b("ﶄ\uea86\ue588쾊\uec8cﮎ\uf090", num)))
						{
							num2 = 1;
							continue;
						}
						StreamWriter streamWriter = new StreamWriter(spr_u21B.ᜅ());
						A_0.ᜃ(PdfNamedAction.b("ﶄ\uea86\ue588쾊\uec8cﮎ\uf090", num));
						streamWriter.Write(A_0.\u171E());
						streamWriter.Flush();
						num2 = 8;
						continue;
					}
					case 8:
						goto IL_0145;
					}
					goto IL_004E;
				}
				IL_00EA:
				if ((text3 = A_0.ᜟ()) != null)
				{
					goto IL_00F8;
				}
				break;
			}
			IL_0145:
			IL_0156:
			goto IL_01F9;
			IL_01BB:
			if (true)
			{
			}
			IL_01F9:
			spr_u21B.ᜅ().Position = 0L;
			return spr_u21B;
		}
		}
	}

	// Token: 0x06004766 RID: 18278 RVA: 0x0038BA40 File Offset: 0x0038AA40
	public override void ᜀ(Stream A_0)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			sprḋ sprḋ = new sprḋ(A_0, true);
			sprḋ.ᜇ().WriteStartDocument(true);
			sprḋ.ᜇ().WriteProcessingInstruction(PdfNamedAction.b("\ue18bﶍﾏ뾑\uf593\ue695\ue897\uf699\uf59bﶝ솟횡춣즥욧", num), PdfNamedAction.b("ﲋﲍﾏ\uf591ﶓ\uf295ꖗ뢙쮛\uf19d튟욡誣\ue2a5잧즩\ud9ab쎭햯\udcb1삳钵", num));
			sprḋ.ᜉ(PdfNamedAction.b("ﲋ\ue58d\uf78fꢑ\ue493\uf795ﮗ\uf199ﶛ劣얟", num));
			sprḋ.ᜅ(PdfNamedAction.b("\uf48b\ue38dﲏﲑ\ue793겕\ue897\uf199ﮛ", num), PdfNamedAction.b("\ue48b揄\ue48f\ue291꺓릕랗\ue999ﾛ\uf69d얟쾡얣향蚧잩얫춭슯\uddb1잳\ud9b5\udeb7캹銻\uddbd꾿꿁\uebc3꧅껇곉ꗋ귍뗏\ufdd1\ue6d3\ue6d5\ue8d7\uecd9\uf3dbꛝ跟軡듣蟥诧臩跫觭闯", num));
			IEnumerator enumerator = ((IEnumerable)base.ᜁ()).GetEnumerator();
			try
			{
				int num2 = 2;
				for (;;)
				{
					spr\u21B5 spr_u21B;
					switch (num2)
					{
					case 0:
					{
						if (!spr_u21B.ᜄ().EndsWith(PdfNamedAction.b("\uf48b\ue38dﲏ", num)))
						{
							num2 = 8;
							continue;
						}
						StreamReader streamReader = new StreamReader(spr_u21B.ᜅ());
						string text = streamReader.ReadToEnd();
						Regex regex = new Regex(PdfNamedAction.b("낋튍꾏벑뺓쪕ꞗ꒙", num));
						text = regex.Replace(text, "");
						sprḋ.ᜉ(PdfNamedAction.b("ﲋ\ue58d\uf78fꢑ\uec93ﮕ\uf497\ude99ﶛ\uea9d솟", num));
						sprḋ.ᜊ(text);
						sprḋ.ᜈ();
						num2 = 5;
						continue;
					}
					case 1:
						goto IL_029F;
					case 3:
						if (!enumerator.MoveNext())
						{
							num2 = 4;
							continue;
						}
						spr_u21B = (spr\u21B5)enumerator.Current;
						spr_u21B.ᜅ().Position = 0L;
						sprḋ.ᜉ(PdfNamedAction.b("ﲋ\ue58d\uf78fꢑ\ue493\uf795\uea97\uee99", num));
						sprḋ.ᜅ(PdfNamedAction.b("ﲋ\ue58d\uf78fꢑ望\uf795\uf597ﾙ", num), spr_u21B.ᜁ());
						sprḋ.ᜅ(PdfNamedAction.b("ﲋ\ue58d\uf78fꢑ\uf793秊\uf697\uee99鍊\uf09d풟\uf6a1\udda3횥춧", num), spr_u21B.ᜄ());
						num2 = 0;
						continue;
					case 4:
						num2 = 1;
						continue;
					case 5:
						goto IL_01F8;
					case 7:
						goto IL_01F8;
					case 8:
						goto IL_00DC;
					}
					goto IL_00D7;
					IL_00DC:
					sprḋ.ᜅ(PdfNamedAction.b("ﲋ\ue58d\uf78fꢑ\uf793秊\uf597\uea99\uee9bﮝ펟톡춣즥욧", num), PdfNamedAction.b("ﾋ揄ﾏ\ue091\uf193", num));
					sprḋ.ᜉ(PdfNamedAction.b("ﲋ\ue58d\uf78fꢑ\uf693ﾕ\uf697ﮙ\uee9b\ue79d\ue49f쎡킣장", num));
					sprḋ.ᜀ(spr_u21B.ᜅ());
					sprḋ.ᜈ();
					num2 = 7;
					continue;
					IL_0135:
					num2 = 3;
					continue;
					IL_00D7:
					goto IL_0135;
					IL_01F8:
					sprḋ.ᜈ();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00DC;
					default:
						if (false)
						{
						}
						num2 = 6;
						break;
					}
				}
				IL_029F:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							disposable.Dispose();
							num2 = 1;
							continue;
						case 1:
							goto IL_02E7;
						case 2:
							if (disposable != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_02E9;
						}
						break;
					}
				}
				IL_02E7:
				IL_02E9:;
			}
			if (true)
			{
			}
			sprḋ.ᜆ();
			return;
		}
		}
	}
}
