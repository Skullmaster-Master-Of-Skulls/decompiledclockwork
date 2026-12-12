using System;
using System.Collections;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using Spire.DataExport.CollectionEditors;
using Spire.DataExport.Collections;
using Spire.DataExport.Common;
using Spire.DataExport.PDF;
using Spire.DataExport.ResourceMgr;

// Token: 0x02000045 RID: 69
internal class spr\u23E9
{
	// Token: 0x06000228 RID: 552 RVA: 0x000138E0 File Offset: 0x000128E0
	public spr\u23E9(ExportBase A_0, Stream A_1)
	{
		int num = 0;
		this.ᜂ = new StringListCollection();
		this.ᜃ = new ArrayList();
		this.ᜄ = new SortedList();
		this.ᜅ = new PdfFont();
		this.ᜈ = 1.0;
		this.ᜉ = 1.0;
		this.ᜊ = Color.Black;
		this.ᜋ = Color.Black;
		this.ᜎ = CultureInfo.CurrentCulture;
		base..ctor();
		this.ᜀ = A_0;
		this.ᜁ = A_1;
		if (this.ᜀ != null)
		{
			this.ᜎ = new CultureInfo(this.ᜀ.Culture.LCID);
		}
		this.ᜎ.NumberFormat.NumberDecimalSeparator = HyperlinksCollectionEditor.b("㈛", num);
		this.ᜌ = new sprᶆ();
		this.ᜌ.ᜂ(0);
		this.ᜌ.ᜀ(0);
		this.ᜌ.ᜃ(612);
		this.ᜌ.ᜁ(792);
		this.ᜍ = new sprᶆ();
		this.ᜍ.ᜂ(50);
		this.ᜍ.ᜀ(50);
		this.ᜍ.ᜃ(562);
		this.ᜍ.ᜁ(742);
	}

	// Token: 0x06000229 RID: 553 RVA: 0x00013A44 File Offset: 0x00012A44
	private int ᜅ()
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
		this.ᜇ++;
		this.ᜃ.Add((int)this.ᜁ.Length);
		return this.ᜇ;
	}

	// Token: 0x0600022A RID: 554 RVA: 0x00013AB0 File Offset: 0x00012AB0
	private string ᜀ(string A_0, params object[] A_1)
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
		return string.Format(this.ᜎ, A_0, A_1);
	}

	// Token: 0x0600022B RID: 555 RVA: 0x00013AF8 File Offset: 0x00012AF8
	private void ᜁ(string A_0)
	{
		int num = 14;
		for (;;)
		{
			this.ᜁ.Seek(0L, SeekOrigin.End);
			if (this.ᜀ == null)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_004C;
			}
		}
		throw new NullReferenceException(HyperlinksCollectionEditor.b("✩☫縭启吱瀳夵嬷伹儻嬽⸿㙁繃籅\u1f47㡉╋㩍㕏ő⁓\u2455橗ਖ਼ᡛᡝ䱟ᑡգᑥ剧㕩\u036bᥭṯ\u1771ٳ", num));
		IL_004C:
		if (true)
		{
		}
		if (false)
		{
		}
		byte[] bytes = (this.ᜀ as TextExport).CurrentEncoding.GetBytes(A_0);
		this.ᜁ.Write(bytes, 0, bytes.Length);
	}

	// Token: 0x0600022C RID: 556 RVA: 0x00013B90 File Offset: 0x00012B90
	private void ᜄ()
	{
		int num = 17;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		this.ᜁ(HyperlinksCollectionEditor.b("\u082c缮田甲ᠴض\u1738࠺〼", num));
	}

	// Token: 0x0600022D RID: 557 RVA: 0x00013BE8 File Offset: 0x00012BE8
	private int ᜁ(int A_0, int A_1)
	{
		int num = 18;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		int num2 = this.ᜅ();
		this.ᜁ(this.ᜀ(HyperlinksCollectionEditor.b("唭/伱ᐳصᠷ唹帻吽䴿繁硃晅杇ṉ㕋㹍㕏牑筓ᕕ㥗⹙㵛㉝ཟա䑣步䝧㩩൫७ᕯű味൵䥷ݹ屻乽ꁿ킁ꒃ讅ꞇ얉曆揄ﲏﮑ望\uf395\ueb97몙\ue79b겝\udd9f芡钣蚥盛誩ꆫ邭躯뾱톳\ud8b5\udcb7햹\udebb풽춿", num), new object[] { num2, A_0, A_1 }));
		return num2;
	}

	// Token: 0x0600022E RID: 558 RVA: 0x00013C74 File Offset: 0x00012C74
	private int ᜃ()
	{
		int num = 12;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		int num2 = this.ᜅ();
		this.ᜁ(this.ᜀ(HyperlinksCollectionEditor.b("匧ᨩ儫อ/ሱ嬳吵刷㜹;Ƚ怿流၃㽅㡇⽉汋慍\u1f4f❑⁓㩕ㅗ㑙㥛ⵝ浟䵡❣॥ᵧѩᡫ乭䁯罱䩳䡵畷όቻ\u1a7d\uef7f\ue081\uee83讅", num), new object[] { num2 }));
		return num2;
	}

	// Token: 0x0600022F RID: 559 RVA: 0x00013CEC File Offset: 0x00012CEC
	private string ᜀ(string A_0, Font A_1)
	{
		int num = 19;
		StringBuilder stringBuilder;
		for (;;)
		{
			stringBuilder = new StringBuilder(A_0);
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					if ((A_1.Style & FontStyle.Italic) != FontStyle.Italic)
					{
						goto IL_0161;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0057;
					default:
						if (false)
						{
						}
						num2 = 6;
						continue;
					}
					break;
				case 1:
					if ((A_1.Style & FontStyle.Bold) == FontStyle.Bold)
					{
						goto IL_0057;
					}
					goto IL_00B2;
				case 2:
					goto IL_006B;
				case 3:
					num2 = 7;
					continue;
				case 4:
					stringBuilder.Append(HyperlinksCollectionEditor.b("\u032e猰尲头匶", num));
					num2 = 2;
					continue;
				case 5:
					stringBuilder.Append(HyperlinksCollectionEditor.b("\u032e猰尲头匶瀸伺尼匾⡀⁂", num));
					num2 = 9;
					continue;
				case 6:
					stringBuilder.Append(HyperlinksCollectionEditor.b("\u032e砰䜲吴嬶倸堺", num));
					num2 = 8;
					continue;
				case 7:
					if ((A_1.Style & FontStyle.Italic) == FontStyle.Italic)
					{
						num2 = 5;
						continue;
					}
					goto IL_00B2;
				case 8:
					goto IL_0118;
				case 9:
					goto IL_013A;
				case 10:
					if ((A_1.Style & FontStyle.Bold) == FontStyle.Bold)
					{
						num2 = 4;
						continue;
					}
					goto IL_006B;
				}
				break;
				IL_0057:
				num2 = 3;
				continue;
				IL_006B:
				num2 = 0;
				continue;
				IL_00B2:
				num2 = 10;
			}
		}
		IL_0118:
		IL_013A:
		IL_0161:
		return stringBuilder.ToString();
	}

	// Token: 0x06000230 RID: 560 RVA: 0x00013E60 File Offset: 0x00012E60
	private string ᜀ(string A_0)
	{
		int num = 9;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		StringBuilder stringBuilder = new StringBuilder(A_0);
		stringBuilder.Replace(HyperlinksCollectionEditor.b("Ԥ", num), string.Empty);
		return stringBuilder.ToString();
	}

	// Token: 0x06000231 RID: 561 RVA: 0x00013ECC File Offset: 0x00012ECC
	private int ᜂ()
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			StringBuilder stringBuilder;
			for (;;)
			{
				stringBuilder = new StringBuilder(this.ᜄ.Count);
				int num2 = 0;
				int num3 = 1;
				for (;;)
				{
					int num4;
					PdfFont pdfFont;
					switch (num3)
					{
					case 0:
						goto IL_0251;
					case 1:
						goto IL_0194;
					case 2:
						goto IL_0203;
					case 3:
						goto IL_01BD;
					case 4:
						goto IL_0251;
					case 5:
					{
						if (true)
						{
						}
						StringBuilder stringBuilder2;
						this.ᜁ(this.ᜀ(HyperlinksCollectionEditor.b("儩\u1c2b匭\u102fȱᐳ夵娷倹ㄻȽ簿扁歃ቅㅇ㩉⥋湍罏ᑑ㭓㡕ⱗ坙獛൝ᕟa\u1063ὥᡧཀྵ䱫䅭⑯qų፵ⱷ\u0379౻᭽赿궁쪃\ue785\ue587\uef89겋ꆍ\ueb8fꎑ\ue993鮕랗\ud899ﶛ\ued9d얟\ue4a1쮣좥\udca7誩莫햭芯쾱릳馵ﶷ풹\udfbb톽꒿ꯁ\uaac3ꇅ\ue8c7\ue5c9럋\ufdcd귏\udfd1ﯓ郕뇗꣙꿛ꫝꏟ諡藣铥죧\udae9\ue1eb쇭볯鏱蟳苵믷鋹鷻賽\u20ff、\u3103㌅ԇ┉嬋服琏昑簓攕㠗䄙望⨝崟缡⤣थ渧䔩䈫娭琯圱䜳唵䨷匹䰻䨽⼿ぁ摃穅瑇敉ᡋ㝍⁏㝑瑓祕ṗ㕙㉛⩝\u245fݡᝣե\u1a67\u0369ᱫ\u1a6dὯq味奵㹷ᙹᵻ\u197d\uf37fꊁ랃뒅ꢇꖉ쪋\ue18dﺏ\ue691횓풕\uf797\ue299벛얝邟芡钣蚥颧誩鲫\uf3ad躯貱릳袵蚷랹\ud9bb킽꒿귁ꛃ곅엇", num), new object[]
						{
							num4,
							pdfFont.FontName,
							this.ᜀ(this.ᜀ(pdfFont.CustomFont.Name), pdfFont.CustomFont),
							sprᤓ.\u1718[(int)pdfFont.Encoding],
							stringBuilder2.ToString()
						}));
						num3 = 8;
						continue;
					}
					case 6:
						if (pdfFont.AllowCustomFont)
						{
							num3 = 10;
							continue;
						}
						goto IL_0071;
					case 7:
						if (num2 >= this.ᜄ.Count)
						{
							num3 = 3;
							continue;
						}
						pdfFont = this.ᜄ.GetByIndex(num2) as PdfFont;
						num4 = this.ᜅ();
						num3 = 6;
						continue;
					case 8:
						goto IL_0203;
					case 9:
						goto IL_0194;
					case 10:
					{
						StringBuilder stringBuilder2 = new StringBuilder(pdfFont.ReturnFontLength() * 2);
						int num5 = 0;
						num3 = 4;
						continue;
					}
					case 11:
					{
						int num5;
						if (num5 < pdfFont.ReturnFontLength())
						{
							StringBuilder stringBuilder2;
							stringBuilder2.Append(((int)((float)pdfFont.GetWidth(num5) * 1000f / pdfFont.CustomFont.Size)).ToString());
							stringBuilder2.Append(' ');
							num5++;
							num3 = 0;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0071;
						default:
							if (false)
							{
							}
							num3 = 5;
							continue;
						}
						break;
					}
					}
					break;
					IL_0071:
					this.ᜁ(this.ᜀ(HyperlinksCollectionEditor.b("儩\u1c2b匭\u102fȱᐳ夵娷倹ㄻȽ簿扁歃ቅㅇ㩉⥋湍罏ᑑ㭓㡕ⱗ坙獛൝ᕟa\u1063ὥᡧཀྵ䱫䅭⑯ୱѳ፵䥷睹卻ぽ\ue17f\uef81\ue183ꚅꞇ\uf189붋\uf38d鶏붑횓\uf795\ueb97ﾙ\uda9b\uf19d캟횡蒣覥펧颩톫ꎭ龯\uf7b1\udab3햵ힷ\udeb9햻킽ꞿ\ue2c1\uebc3뷅\ufbc7량쇋\ue1cd雏믑ꛓꗕ곗駙듛뿝鋟싡퓣\uebe5쟧ꛩ跫鷭蓯뇱鳳韵諷\udaf9컻쯽㗿༁㨃㠅ԇ漉戋樍缏瀑縓ᬕ", num), new object[]
					{
						num4,
						pdfFont.FontName,
						sprᤓ.\u1717[(int)pdfFont.PdfFontName],
						sprᤓ.\u1718[(int)pdfFont.Encoding]
					}));
					num3 = 2;
					continue;
					IL_0194:
					num3 = 7;
					continue;
					IL_0203:
					stringBuilder.Append(this.ᜀ(HyperlinksCollectionEditor.b("ԩ圫ḭ䴯ሱ伳\u0735䔷ᨹ\u0c3bḽሿ扁", num), new object[] { pdfFont.FontName, num4 }));
					num2++;
					num3 = 9;
					continue;
					IL_0251:
					num3 = 11;
				}
			}
			IL_01BD:
			int num6 = this.ᜅ();
			this.ᜁ(this.ᜀ(HyperlinksCollectionEditor.b("儩\u1c2b匭\u102fȱᐳ夵娷倹ㄻȽ簿扁歃E❇⑉㡋湍汏湑⽓杕╗穙扛恝䁟䵡㑣ᑥݧ३㽫୭ѯ剱⽳噵坷⩹㡻㡽ꁿ궁킃\ue385\uf087ﺉ겋펍낏겑ꪓ鮕ﶗ\uf499\uf89b\uf19d슟좡ꦣ", num), new object[]
			{
				num6,
				stringBuilder.ToString()
			}));
			return num6;
		}
		}
	}

	// Token: 0x06000232 RID: 562 RVA: 0x00014200 File Offset: 0x00013200
	private int ᜀ(int A_0)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num4;
			for (;;)
			{
				StringBuilder stringBuilder = new StringBuilder(this.ᜂ.Count);
				int num2 = 0;
				int num3 = 1;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_0235;
					case 1:
						goto IL_0261;
					case 2:
						goto IL_0235;
					case 3:
						return num4;
					case 4:
						if (num2 < this.ᜂ.Count)
						{
							stringBuilder.AppendFormat(this.ᜎ, HyperlinksCollectionEditor.b("崥ᠧ圩ఫḭ\u102f怱ᐳ", num), new object[] { this.ᜇ + 2 + num2 });
							num2++;
							num3 = 6;
							continue;
						}
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return num4;
						default:
							if (false)
							{
							}
							num3 = 7;
							continue;
						}
						break;
					case 5:
					{
						int num5;
						if (num5 >= this.ᜂ.Count)
						{
							num3 = 3;
							continue;
						}
						int num6 = this.ᜅ();
						this.ᜁ(this.ᜀ(HyperlinksCollectionEditor.b("崥ᠧ圩ఫḭ\u102f崱嘳尵㔷ع;ḽ漿ᙁ㵃㙅ⵇ橉捋ṍㅏ㕑ㅓ孕睗ਖ਼㵛ⱝ՟ౡ\u1063䙥፧孩ᅫ乭䁯剱♳筵坷⡹\u197bൽ\uef7f\uf781\uf683\ue585\ued87黎겋\uf58dꊏ\uef91뒓ꚕ뢗좙醛놝\ued9f잡삣쾥즧\ue8a9쎫횭邯\ue9b1쾳薵얷骹잻誽붿\ue2c1뿃\uf3c5뗇\ueac9럋\uf8cd귏近\ud9d3崙賗꣙뗛돝ꋟ跡鳣웥돧釩\udbeb鏭탯觱쳳诵\ud8f7臹엻菽\u20ff礁㔃㘅甇圉ċℍ匏紑稓戕紗琙栛洝\u001f夡ᔣᜥ唧✩ራ\u102d㴯圱娳刵圷堹嘻㌽", num), new object[]
						{
							num6,
							num4,
							A_0,
							this.ᜌ.ᜃ(),
							this.ᜌ.ᜀ(),
							this.ᜌ.ᜄ(),
							this.ᜌ.ᜁ(),
							this.ᜍ.ᜃ(),
							this.ᜍ.ᜀ(),
							this.ᜍ.ᜄ(),
							this.ᜍ.ᜁ(),
							this.ᜂ[num5]
						}));
						num5++;
						num3 = 2;
						continue;
					}
					case 6:
						goto IL_0261;
					case 7:
					{
						string text = stringBuilder.ToString();
						num4 = this.ᜅ();
						this.ᜁ(this.ᜀ(HyperlinksCollectionEditor.b("崥ᠧ圩ఫḭ\u102f崱嘳尵㔷ع;ḽ漿ᙁ㵃㙅ⵇ橉捋ṍㅏ㕑ㅓ╕啗留Ὓㅝᕟౡ\u1063䙥፧孩ᅫ捭彯㥱ᵳት୷婹❻ս뉿ﾁ\ud983讅뚇뒉膋\ueb8dﺏ\uf691ﮓ\uf495\uf297鞙", num), new object[]
						{
							num4,
							this.ᜂ.Count,
							text
						}));
						int num5 = 0;
						num3 = 0;
						continue;
					}
					}
					break;
					IL_0235:
					num3 = 5;
					continue;
					IL_0261:
					num3 = 4;
				}
			}
			return num4;
		}
		}
	}

	// Token: 0x06000233 RID: 563 RVA: 0x000144C4 File Offset: 0x000134C4
	private int ᜁ()
	{
		int num = 14;
		if (true)
		{
		}
		int num2;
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
				num2 = (int)this.ᜁ.Position;
				this.ᜁ(this.ᜀ(HyperlinksCollectionEditor.b("利師䬭嘯㼱гᘵ䌷ਹ䄻㌽瀿牁瑃癅硇穉籋繍恏扑瑓恕浗潙潛歝䁟ѡ䑣步", num), new object[] { this.ᜇ + 1 }));
				IEnumerator enumerator = this.ᜃ.GetEnumerator();
				try
				{
					int num3 = 1;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							num3 = 2;
							continue;
						case 2:
							goto IL_011D;
						case 4:
						{
							if (!enumerator.MoveNext())
							{
								num3 = 0;
								continue;
							}
							int num4 = (int)enumerator.Current;
							this.ᜁ(this.ᜀ(HyperlinksCollectionEditor.b("儩\u1c2bȭįȱำ刵षਹ䄻ḽ瀿牁瑃癅硇橉≋湍嵏", num), new object[] { num4 }));
							num3 = 3;
							continue;
						}
						}
						IL_00F5:
						num3 = 4;
						continue;
						goto IL_00F5;
					}
					IL_011D:;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num3 = 1;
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
								goto IL_0166;
							case 2:
								goto IL_0164;
							}
							break;
						}
					}
					IL_0164:
					IL_0166:;
				}
				break;
			}
			}
			break;
		}
		return num2;
	}

	// Token: 0x06000234 RID: 564 RVA: 0x00014654 File Offset: 0x00013654
	private void ᜀ(int A_0, int A_1)
	{
		int num = 11;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		this.ᜁ(this.ᜀ(HyperlinksCollectionEditor.b("匦嬨䨪䐬䌮吰䄲㠴ଶԸ\u1b3aሼ氾⡀㥂⁄杆㉈筊が䉎繐Œ㩔㡖ⵘ筚♜湞ᱠ䍢啤䝦㭨晪卬兮籰rŴᙶ\u0b78\u0f7aռൾ\ue480\ue582袄ﲆ뮈\uf68a肌", num), new object[]
		{
			this.ᜇ + 1,
			A_0,
			A_1
		}));
	}

	// Token: 0x06000235 RID: 565 RVA: 0x000146DC File Offset: 0x000136DC
	private void ᜀ()
	{
		int num = 18;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		this.ᜁ(HyperlinksCollectionEditor.b("ଭ甯紱爳", num));
	}

	// Token: 0x06000236 RID: 566 RVA: 0x00014734 File Offset: 0x00013734
	public void ᜇ()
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
		this.ᜂ.Clear();
		this.ᜃ.Clear();
		this.ᜇ = 0;
		this.ᜄ.Clear();
		this.ᜈ = 1.0;
		this.ᜉ = 1.0;
		this.ᜊ = Color.Black;
		this.ᜋ = Color.Black;
		this.ᜄ();
	}

	// Token: 0x06000237 RID: 567 RVA: 0x000147D4 File Offset: 0x000137D4
	public void ᜉ()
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
		this.ᜋ();
		int num = this.ᜃ();
		int num2 = this.ᜂ();
		int num3 = this.ᜀ(num2);
		int num4 = this.ᜁ(num3, num);
		int num5 = this.ᜁ();
		this.ᜀ(num4, num5);
		this.ᜀ();
	}

	// Token: 0x06000238 RID: 568 RVA: 0x0001484C File Offset: 0x0001384C
	public void ᜂ(PdfFont A_0)
	{
		int num = 2;
		if (true)
		{
		}
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_004A;
		}
		if (false)
		{
		}
		if (this.ᜄ.ContainsKey(A_0.FontName))
		{
			throw new Exception(this.ᜀ(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("圝丟吡䔣䨥䄧丩挫席唯䀱唳䈵儷唹刻愽ؿⵁ⩃㉅\u0d47㉉╋㵍\u244f", num)), new object[] { A_0.FontName }));
		}
		IL_004A:
		this.ᜄ.Add(A_0.FontName, A_0);
	}

	// Token: 0x06000239 RID: 569 RVA: 0x000148EC File Offset: 0x000138EC
	public void ᜈ()
	{
		int num = 2;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		this.ᜋ();
		int num2 = this.ᜅ();
		this.ᜂ.Add(this.ᜀ(HyperlinksCollectionEditor.b("攝ဟ弡Уᘥ\u0827砩", num), new object[] { num2 }));
		this.ᜁ(this.ᜀ(HyperlinksCollectionEditor.b("攝ဟ弡Уᘥ\u0827䔩丫䐭㴯\u0e31࠳ᘵ\u1737瘹夻倽✿㙁ⱃ晅㍇等ㅋ湍恏牑\u0653癕晗摙兛ⵝᑟၡţݥէ杩", num), new object[]
		{
			num2,
			num2 + 1
		}));
		this.ᜆ = (int)this.ᜁ.Position;
	}

	// Token: 0x0600023A RID: 570 RVA: 0x000149B8 File Offset: 0x000139B8
	public void ᜋ()
	{
		int num = 4;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				return;
			case 2:
			{
				int num3 = (int)(this.ᜁ.Position - (long)this.ᜆ);
				this.ᜁ(HyperlinksCollectionEditor.b("䔟䰡䀣唥尧堩䤫伭崯㼱儳堵尷唹帻吽䴿", num));
				this.ᜁ(this.ᜀ(HyperlinksCollectionEditor.b("嬟ሡ夣إᠧ\u0a29䌫䰭娯㼱伳\u0735䔷ᨹㄻ嬽⸿♁⭃⑅≇䝉", num), new object[]
				{
					this.ᜅ(),
					num3
				}));
				num2 = 1;
				continue;
			}
			}
			if (true)
			{
			}
			if (this.ᜂ.Count <= 0)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			default:
				if (false)
				{
				}
				num2 = 2;
				break;
			}
		}
	}

	// Token: 0x0600023B RID: 571 RVA: 0x00014AA4 File Offset: 0x00013AA4
	public void ᜀ(int A_0, int A_1, string A_2, Color A_3)
	{
		int num = 9;
		for (;;)
		{
			Color color = Color.Black;
			int num2 = 8;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_3 != this.ᜋ)
					{
						num2 = 4;
						continue;
					}
					goto IL_01E0;
				case 1:
					goto IL_0145;
				case 2:
					this.ᜁ(this.ᜀ(HyperlinksCollectionEditor.b("朤猦␨Ъ嘬Ἦ䰰ጲ临ض䐸\u1b3a椼夾䱀㡂睄㩆楈お繌㉎煐ݒㅔ睖煘⁚楜≞䡠䍢ㅤ൦摨\u2e6a㥬扮", num), new object[]
					{
						this.ᜅ.FontName,
						this.ᜅ.CustomFont.Size,
						A_0,
						A_1,
						A_2
					}));
					num2 = 6;
					continue;
				case 3:
					if (this.ᜅ.AllowCustomFont)
					{
						num2 = 2;
						continue;
					}
					this.ᜁ(this.ᜀ(HyperlinksCollectionEditor.b("朤猦␨Ъ嘬Ἦ䰰ጲ临ض䐸\u1b3a椼夾䱀㡂睄㩆楈お繌㉎煐ݒㅔ睖煘⁚楜≞䡠䍢ㅤ൦摨\u2e6a㥬扮", num), new object[]
					{
						this.ᜅ.FontName,
						this.ᜅ.Size,
						A_0,
						A_1,
						A_2
					}));
					num2 = 9;
					continue;
				case 4:
					goto IL_0088;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0088;
					default:
						if (false)
						{
						}
						color = this.ᜀ(A_3);
						num2 = 1;
						continue;
					}
					break;
				case 6:
					goto IL_0066;
				case 7:
					goto IL_0140;
				case 8:
					if (A_3 != this.ᜋ)
					{
						num2 = 5;
						continue;
					}
					goto IL_0145;
				case 9:
					goto IL_0066;
				}
				break;
				IL_0066:
				num2 = 0;
				continue;
				IL_0088:
				this.ᜀ(color);
				num2 = 7;
				continue;
				IL_0145:
				num2 = 3;
			}
		}
		IL_0140:
		IL_01E0:
		if (true)
		{
		}
	}

	// Token: 0x0600023C RID: 572 RVA: 0x00014C9C File Offset: 0x00013C9C
	public void ᜀ(int A_0, int A_1, StringListCollection A_2)
	{
		for (;;)
		{
			int num = 0;
			if (true)
			{
			}
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					this.ᜀ(A_0, A_1 - (int)((double)num * this.ᜉ * (double)this.ᜅ.CustomFont.Size), A_2[num], this.ᜋ);
					num2 = 7;
					continue;
				case 2:
					if (this.ᜅ.AllowCustomFont)
					{
						num2 = 1;
						continue;
					}
					this.ᜀ(A_0, A_1 - (int)((double)num * this.ᜉ * (double)this.ᜅ.Size), A_2[num], this.ᜋ);
					num2 = 6;
					continue;
				case 3:
					goto IL_00A6;
				case 4:
					goto IL_00A6;
				case 5:
					if (num >= A_2.Count)
					{
						num2 = 0;
						continue;
					}
					num2 = 2;
					continue;
				case 6:
					goto IL_003C;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_003C;
					default:
						if (false)
						{
						}
						goto IL_003C;
					}
					break;
				}
				break;
				IL_003C:
				num++;
				num2 = 4;
				continue;
				IL_00A6:
				num2 = 5;
			}
		}
	}

	// Token: 0x0600023D RID: 573 RVA: 0x00014DD8 File Offset: 0x00013DD8
	public void ᜀ(double A_0, double A_1, double A_2, double A_3, Color A_4)
	{
		int num = 10;
		for (;;)
		{
			Color color = Color.Black;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					if (A_4 != this.ᜊ)
					{
						num2 = 5;
						continue;
					}
					goto IL_0068;
				case 2:
					goto IL_00C8;
				case 3:
					this.ᜁ(color);
					num2 = 0;
					continue;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C8;
					default:
						if (false)
						{
						}
						goto IL_0068;
					}
					break;
				case 5:
					color = this.ᜁ(A_4);
					num2 = 4;
					continue;
				}
				break;
				IL_0068:
				this.ᜁ(this.ᜀ(HyperlinksCollectionEditor.b("崥ᠧဩ䨫Ἥ䴯ሱ伳\u0735ȷ尹\u0d3b䌽怿⽁摃䭅㍇硉癋⡍慏⽑瑓ⵕ歗恙㩛潝ᵟ䉡ࡣ䙥敧ᅩ填呭ᙯ䍱ॳ噵\u0f77婹煻\u2d7d赿", num), new object[] { A_0, A_1, A_2, A_3, this.ᜈ }));
				num2 = 2;
				continue;
				IL_00C8:
				if (!(A_4 != this.ᜊ))
				{
					return;
				}
				if (true)
				{
				}
				num2 = 3;
			}
		}
	}

	// Token: 0x0600023E RID: 574 RVA: 0x00014F14 File Offset: 0x00013F14
	public void ᜁ(double A_0, double A_1, double A_2, double A_3, Color A_4)
	{
		int num = 7;
		for (;;)
		{
			Color color = Color.Black;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					if (A_4 != this.ᜋ)
					{
						num2 = 3;
						continue;
					}
					goto IL_0068;
				case 2:
					this.ᜀ(color);
					num2 = 0;
					continue;
				case 3:
					color = this.ᜀ(A_4);
					num2 = 5;
					continue;
				case 4:
					goto IL_00C4;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C4;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						goto IL_0068;
					}
					break;
				}
				break;
				IL_0068:
				this.ᜁ(this.ᜀ(HyperlinksCollectionEditor.b("堢ᔤᴦ伨ᨪ倬༮䨰Ȳ༴儶࠸䘺ᴼ䐾獀祂⍄癆㑈歊㙌籎歐㕒摔⩖祘⥚㡜罞\u1a60坢ᡤ橦", num), new object[] { A_0, A_1, A_2, A_3, 'f' }));
				num2 = 4;
				continue;
				IL_00C4:
				if (!(A_4 != this.ᜋ))
				{
					return;
				}
				num2 = 2;
			}
		}
	}

	// Token: 0x0600023F RID: 575 RVA: 0x0001504C File Offset: 0x0001404C
	public void ᜁ(PdfFont A_0)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.ᜅ = A_0.Clone() as PdfFont;
	}

	// Token: 0x06000240 RID: 576 RVA: 0x00015098 File Offset: 0x00014098
	public Color ᜀ(Color A_0)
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
		Color color = this.ᜋ;
		byte r = A_0.R;
		byte g = A_0.G;
		byte b = A_0.B;
		this.ᜁ(this.ᜀ(HyperlinksCollectionEditor.b("搞ᄠ帢Ԥ尦ᠨ嘪ബ吮\u0330串ᔴ䔶常㘺", num), new object[]
		{
			(int)(r / byte.MaxValue),
			(int)(g / byte.MaxValue),
			(int)(b / byte.MaxValue)
		}));
		this.ᜋ = A_0;
		return color;
	}

	// Token: 0x06000241 RID: 577 RVA: 0x00015158 File Offset: 0x00014158
	public Color ᜁ(Color A_0)
	{
		int num = 7;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		Color color = this.ᜊ;
		byte r = A_0.R;
		byte g = A_0.G;
		byte b = A_0.B;
		this.ᜁ(this.ᜀ(HyperlinksCollectionEditor.b("堢ᔤᴦ伨\u192a倬༮䨰Ȳ༴儶ସ䘺ᴼ䐾獀祂⍄畆㑈歊Ὄࡎ屐", num), new object[]
		{
			(float)r / 255f,
			(float)g / 255f,
			(float)b / 255f
		}));
		this.ᜊ = A_0;
		return color;
	}

	// Token: 0x06000242 RID: 578 RVA: 0x0001521C File Offset: 0x0001421C
	public CultureInfo \u1712()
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
		return this.ᜎ;
	}

	// Token: 0x06000243 RID: 579 RVA: 0x00015260 File Offset: 0x00014260
	public void ᜀ(CultureInfo A_0)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜎ = A_0;
				num = 1;
				continue;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0081;
				default:
					goto IL_0068;
				}
				break;
			case 2:
				num = 4;
				continue;
			case 4:
				if (A_0 != this.ᜎ)
				{
					goto IL_0081;
				}
				return;
			}
			if (A_0 != null)
			{
				if (true)
				{
				}
				num = 2;
				continue;
			}
			return;
			IL_0081:
			num = 0;
		}
		IL_0068:
		if (false)
		{
		}
	}

	// Token: 0x06000244 RID: 580 RVA: 0x000152F8 File Offset: 0x000142F8
	public int ᜍ()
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
		return this.ᜇ;
	}

	// Token: 0x06000245 RID: 581 RVA: 0x0001533C File Offset: 0x0001433C
	public PdfFont ᜐ()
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
		return this.ᜅ;
	}

	// Token: 0x06000246 RID: 582 RVA: 0x00015380 File Offset: 0x00014380
	public void ᜀ(PdfFont A_0)
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜅ = A_0;
				num = 1;
				continue;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0081;
				default:
					goto IL_0068;
				}
				break;
			case 2:
				num = 3;
				continue;
			case 3:
				if (A_0 != this.ᜅ)
				{
					goto IL_0081;
				}
				return;
			}
			if (true)
			{
			}
			if (A_0 != null)
			{
				num = 2;
				continue;
			}
			return;
			IL_0081:
			num = 0;
		}
		IL_0068:
		if (false)
		{
		}
	}

	// Token: 0x06000247 RID: 583 RVA: 0x00015418 File Offset: 0x00014418
	public double ᜎ()
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		return this.ᜈ;
	}

	// Token: 0x06000248 RID: 584 RVA: 0x0001545C File Offset: 0x0001445C
	public void ᜁ(double A_0)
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
		this.ᜈ = A_0;
	}

	// Token: 0x06000249 RID: 585 RVA: 0x000154A0 File Offset: 0x000144A0
	public double ᜆ()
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
		return this.ᜉ;
	}

	// Token: 0x0600024A RID: 586 RVA: 0x000154E4 File Offset: 0x000144E4
	public void ᜀ(double A_0)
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
		this.ᜉ = A_0;
	}

	// Token: 0x0600024B RID: 587 RVA: 0x00015528 File Offset: 0x00014528
	public Color ᜌ()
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
		return this.ᜊ;
	}

	// Token: 0x0600024C RID: 588 RVA: 0x0001556C File Offset: 0x0001456C
	public Color ᜊ()
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		return this.ᜋ;
	}

	// Token: 0x0600024D RID: 589 RVA: 0x000155B0 File Offset: 0x000145B0
	public sprᶆ ᜏ()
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
		return this.ᜌ;
	}

	// Token: 0x0600024E RID: 590 RVA: 0x000155F4 File Offset: 0x000145F4
	public void ᜁ(sprᶆ A_0)
	{
		if (true)
		{
		}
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
					goto IL_0081;
				default:
					goto IL_0068;
				}
				break;
			case 1:
				num = 4;
				continue;
			case 3:
				this.ᜌ = A_0;
				num = 0;
				continue;
			case 4:
				if (A_0 != this.ᜌ)
				{
					goto IL_0081;
				}
				return;
			}
			if (A_0 != null)
			{
				num = 1;
				continue;
			}
			return;
			IL_0081:
			num = 3;
		}
		IL_0068:
		if (false)
		{
		}
	}

	// Token: 0x0600024F RID: 591 RVA: 0x0001568C File Offset: 0x0001468C
	public sprᶆ ᜑ()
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
		return this.ᜍ;
	}

	// Token: 0x06000250 RID: 592 RVA: 0x000156D0 File Offset: 0x000146D0
	public void ᜀ(sprᶆ A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (true)
				{
				}
				this.ᜍ = A_0;
				num = 1;
				continue;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0079;
				default:
					goto IL_0060;
				}
				break;
			case 3:
				num = 4;
				continue;
			case 4:
				if (A_0 != this.ᜍ)
				{
					goto IL_0079;
				}
				return;
			}
			if (A_0 != null)
			{
				num = 3;
				continue;
			}
			return;
			IL_0079:
			num = 0;
		}
		IL_0060:
		if (false)
		{
		}
	}

	// Token: 0x040000A5 RID: 165
	private ExportBase ᜀ;

	// Token: 0x040000A6 RID: 166
	private Stream ᜁ;

	// Token: 0x040000A7 RID: 167
	private StringListCollection ᜂ;

	// Token: 0x040000A8 RID: 168
	private ArrayList ᜃ;

	// Token: 0x040000A9 RID: 169
	private SortedList ᜄ;

	// Token: 0x040000AA RID: 170
	private PdfFont ᜅ;

	// Token: 0x040000AB RID: 171
	private int ᜆ;

	// Token: 0x040000AC RID: 172
	private int ᜇ;

	// Token: 0x040000AD RID: 173
	private double ᜈ;

	// Token: 0x040000AE RID: 174
	private double ᜉ;

	// Token: 0x040000AF RID: 175
	private Color ᜊ;

	// Token: 0x040000B0 RID: 176
	private Color ᜋ;

	// Token: 0x040000B1 RID: 177
	private sprᶆ ᜌ;

	// Token: 0x040000B2 RID: 178
	private sprᶆ ᜍ;

	// Token: 0x040000B3 RID: 179
	private CultureInfo ᜎ;
}
