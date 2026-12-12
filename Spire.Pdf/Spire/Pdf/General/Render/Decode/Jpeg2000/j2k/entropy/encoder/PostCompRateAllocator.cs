using System;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.codestream.writer;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.encoder;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy.encoder
{
	// Token: 0x02000D28 RID: 3368
	public abstract class PostCompRateAllocator : ImgDataAdapter
	{
		// Token: 0x170007F2 RID: 2034
		// (set) Token: 0x060065F6 RID: 26102 RVA: 0x00517B7C File Offset: 0x00516B7C
		public virtual HeaderEncoder HeaderEncoder
		{
			set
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
				this.ᜂ = value;
			}
		}

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x060065F7 RID: 26103 RVA: 0x00517BC0 File Offset: 0x00516BC0
		public virtual int NumLayers
		{
			get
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
				return this.num_Layers;
			}
		}

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x060065F8 RID: 26104 RVA: 0x00517C04 File Offset: 0x00516C04
		public static string[][] ParameterInfo
		{
			get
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
				return PostCompRateAllocator.ᜀ;
			}
		}

		// Token: 0x060065F9 RID: 26105 RVA: 0x00517C44 File Offset: 0x00516C44
		public PostCompRateAllocator(CodedCBlkDataSrcEnc src, int nl, CodestreamWriter bw, EncoderSpecs encSpec)
			: base(src)
		{
			this.src = src;
			this.encSpec = encSpec;
			this.num_Layers = nl;
			this.ᜁ = bw;
		}

		// Token: 0x060065FA RID: 26106
		public abstract void initialize();

		// Token: 0x060065FB RID: 26107
		public abstract void runAndWrite();

		// Token: 0x060065FC RID: 26108 RVA: 0x00517C78 File Offset: 0x00516C78
		public static PostCompRateAllocator createInstance(CodedCBlkDataSrcEnc src, ParameterList pl, float rate, CodestreamWriter bw, EncoderSpecs encSpec)
		{
			int num = 15;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			pl.checkList('A', ParameterList.toNameArray(PostCompRateAllocator.ᜀ));
			LayersInfo layersInfo = PostCompRateAllocator.ᜀ(pl.getParameter(PdfNamedAction.b("첌\ue38e\uf090\uea92\uf094\ue596\uea98", num)), rate);
			int nTiles = encSpec.nTiles;
			int nComp = encSpec.nComp;
			int totNumLayers = layersInfo.TotNumLayers;
			encSpec.pocs = new ProgressionSpec(nTiles, nComp, totNumLayers, encSpec.dls, 2, pl);
			return new EBCOTRateAllocator(src, layersInfo, bw, encSpec, pl);
		}

		// Token: 0x060065FD RID: 26109 RVA: 0x00517D24 File Offset: 0x00516D24
		private static LayersInfo ᜀ(string A_0, float A_1)
		{
			int num = 16;
			switch (0)
			{
			default:
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_035A:
					goto IL_0123;
				default:
					if (false)
					{
					}
					goto IL_00A4;
				}
				int num2;
				spr\u238D.ᜃ ᜃ;
				LayersInfo layersInfo;
				for (;;)
				{
					IL_0035:
					float num3;
					bool flag2;
					switch (num2)
					{
					case 0:
						goto IL_02B7;
					case 1:
						goto IL_035A;
					case 2:
						goto IL_02B7;
					case 3:
						if (ᜃ.ᜱ != -1)
						{
							num2 = 15;
							continue;
						}
						goto IL_02B7;
					case 4:
					{
						bool flag;
						if (flag)
						{
							num2 = 13;
							continue;
						}
						goto IL_0326;
					}
					case 5:
						try
						{
							layersInfo.addOptPoint(num3, 0);
							goto IL_02D8;
						}
						catch (ArgumentException ex)
						{
							throw new ArgumentException(PdfNamedAction.b("쮍\ue28f\ue091ﮓ\ue495뢗\uf399\uf29b뺝螟\ue3a1좣장톧쾩\udeab\uddad鞯銱\udbb3욵첷펹펻킽謹\ue2c1", num) + ex.Message);
						}
						goto IL_0326;
					case 6:
						num2 = 23;
						continue;
					case 7:
						goto IL_01CA;
					case 8:
					{
						if (ᜃ.ᜱ == -1)
						{
							num2 = 21;
							continue;
						}
						int ᜱ = ᜃ.ᜱ;
						num2 = 9;
						continue;
					}
					case 9:
					{
						int ᜱ;
						switch (ᜱ)
						{
						case -3:
							try
							{
								ᜃ.ᜇ();
								goto IL_0183;
							}
							catch (IOException)
							{
								throw new ApplicationException(PdfNamedAction.b("쾍ﺏ늑\udd93\ud995\udd97\ue299ﾛﮝ킟횡춣즥욧誩쒫쾭쎯銱\udbb3햵춷좹캻\udbbd꒿\ue2c1돃껅귇룉꧋\ueecd맏ꛑ\uf4d3ꗕ냗뗙\ua9db닝蓟싡諣菥黧迩黫컭鿯釱音菵諷", num));
							}
							goto Block_16;
							IL_0183:
							num2 = 3;
							continue;
						case -2:
							num2 = 4;
							continue;
						default:
							num2 = 6;
							continue;
						}
						break;
					}
					case 10:
						goto IL_039D;
					case 11:
						if (flag2)
						{
							num2 = 5;
							continue;
						}
						goto IL_02D8;
					case 12:
						if (flag2)
						{
							num2 = 7;
							continue;
						}
						return layersInfo;
					case 13:
					{
						try
						{
							layersInfo.addOptPoint(num3, (int)ᜃ.ᜯ);
							goto IL_0282;
						}
						catch (ArgumentException ex2)
						{
							throw new ArgumentException(PdfNamedAction.b("쮍\ue28f\ue091ﮓ\ue495뢗\uf399\uf29b뺝螟\ue3a1좣장톧쾩\udeab\uddad鞯銱\udbb3욵첷펹펻킽謹\ue2c1", num) + ex2.Message);
						}
						goto IL_0219;
						IL_0282:
						flag2 = false;
						bool flag = false;
						num2 = 2;
						continue;
					}
					case 14:
						goto IL_02B7;
					case 15:
						goto IL_01A7;
					case 16:
					{
						bool flag;
						if (flag)
						{
							num2 = 20;
							continue;
						}
						num2 = 12;
						continue;
					}
					case 17:
						goto IL_025A;
					case 18:
						num2 = 25;
						continue;
					case 19:
						goto IL_024E;
					case 20:
						goto IL_02B2;
					case 21:
						num2 = 16;
						continue;
					case 22:
						if (flag2)
						{
							num2 = 18;
							continue;
						}
						goto IL_01CF;
					case 23:
					{
						int ᜱ;
						if (ᜱ != 43)
						{
							num2 = 19;
							continue;
						}
						num2 = 22;
						continue;
					}
					case 24:
					{
						try
						{
							ᜃ.ᜇ();
							goto IL_0343;
						}
						catch (IOException)
						{
							throw new ApplicationException(PdfNamedAction.b("쾍ﺏ늑\udd93\ud995\udd97\ue299ﾛﮝ킟횡춣즥욧誩쒫쾭쎯銱\udbb3햵춷좹캻\udbbd꒿\ue2c1돃껅귇룉꧋\ueecd맏ꛑ\uf4d3ꗕ냗뗙\ua9db닝蓟싡諣菥黧迩黫컭鿯釱音菵諷", num));
						}
						goto IL_024E;
						IL_0343:
						flag2 = false;
						bool flag = false;
						num3 = 0f;
						num2 = 1;
						continue;
					}
					case 25:
					{
						bool flag;
						if (flag)
						{
							num2 = 10;
							continue;
						}
						flag = true;
						num2 = 0;
						continue;
					}
					}
					goto IL_00A4;
					IL_024E:
					num2 = 17;
					continue;
					IL_02D8:
					if (true)
					{
					}
					num3 = (float)ᜃ.ᜯ;
					flag2 = true;
					num2 = 14;
					continue;
					try
					{
						IL_02B7:
						ᜃ.ᜇ();
						goto IL_0123;
					}
					catch (IOException)
					{
						throw new ApplicationException(PdfNamedAction.b("쾍ﺏ늑\udd93\ud995\udd97\ue299ﾛﮝ킟횡춣즥욧誩쒫쾭쎯銱\udbb3햵춷좹캻\udbbd꒿\ue2c1돃껅귇룉꧋\ueecd맏ꛑ\uf4d3ꗕ냗뗙\ua9db닝蓟싡諣菥黧迩黫컭鿯釱音菵諷", num));
					}
					goto IL_02D8;
					IL_0326:
					num2 = 11;
				}
				IL_01A7:
				throw new ArgumentException(PdfNamedAction.b("ꦍ\ue38fﺑ뎓뚕聯\ue899ﮛ\ueb9d춟잡쪣튥袧얩쪫躭鞯龱\uf5b3\udab5\ud9b7쎹\ud9bb첽뎿\ue5c1\ue4c3꧅룇뻉ꗋꇍ뻏\uf2d1맓ꏕꯗ껙ﳛ볝藟싡釣闥跧軩쳫迭鳯鷱髳鏵훷", num));
				IL_01CA:
				goto IL_03D7;
				IL_01CF:
				throw new ArgumentException(PdfNamedAction.b("슍\uf18f\ueb91\uf193\ue495뢗\uea99ﶛ\uec9d솟쾡솣튥춧\ud8a9貫\ud9ad\ud9af욱\udcb3\ud9b5춷캹鲻캽늿ꟁ닃꿅Ꟈ뿉뿋\ueecdꋏ돑ꃓ돕\uf8d7\uaad9뷛곝臟迡臣鋥跧飩쳫蟭黯틱폳럵铷鯹藻鯽狿焁⌃★朇稉砋服缏簑", num));
				IL_0219:
				throw new ArgumentException(PdfNamedAction.b("쮍\ue28f\ue091ﮓ\ue495뢗\uea99ﶛ\uec9d펟쮡쪣솥袧趩\uedab슭톯쮱톳쒵쮷鶹鲻톽낿뛁귃꧅ꛇ", num));
				IL_025A:
				throw new ArgumentException(PdfNamedAction.b("쮍\ue28f\ue091ﮓ\ue495뢗\uea99ﶛ\uec9d펟쮡쪣솥袧趩\uedab슭톯쮱톳쒵쮷鶹鲻톽낿뛁귃꧅ꛇ", num));
				IL_02B2:
				goto IL_0219;
				IL_039D:
				goto IL_01CF;
				Block_16:
				try
				{
					IL_03D7:
					float num3;
					layersInfo.addOptPoint(num3, 0);
				}
				catch (ArgumentException ex3)
				{
					throw new ArgumentException(PdfNamedAction.b("쮍\ue28f\ue091ﮓ\ue495뢗\uf399\uf29b뺝螟\ue3a1좣장톧쾩\udeab\uddad鞯銱\udbb3욵첷펹펻킽謹\ue2c1", num) + ex3.Message);
				}
				return layersInfo;
				IL_00A4:
				layersInfo = new LayersInfo(A_1);
				ᜃ = new spr\u238D.ᜃ(new StringReader(A_0));
				ᜃ.ᜀ(false);
				num2 = 24;
				goto IL_0035;
				IL_0123:
				num2 = 8;
				goto IL_0035;
			}
			}
		}

		// Token: 0x060065FE RID: 26110 RVA: 0x00518184 File Offset: 0x00517184
		// Note: this type is marked as 'beforefieldinit'.
		static PostCompRateAllocator()
		{
			int num = 17;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			string[][] array = new string[2][];
			string[][] array2 = array;
			int num2 = 0;
			string[] array3 = new string[4];
			array3[0] = PdfNamedAction.b("캎\ue190\ue792\uec94\ue796ﲘ", num);
			array3[1] = PdfNamedAction.b("풎궐\ue792ﲔﮖﲘ뮚\uf49cﮞ\ud9a0鶢\uf8a4螦\udba8캪\udeac펮\uddb0튲체튶쮸잺쾼\udabe닀\ueec2뗄\ua8c6뫈럊뷌ꃎꋐﻒ뛔룖듘ꯚꇜ볞軠転闤쫦駨蓪黬쿮꫰臲郴蓶\ua6f8裺觼黾猀眂┄搆昈昊紌倎成朒琔攖洘㬚焜縞堠䘢圤砦䰨䔪䤬༮䌰嘲䘴栶尸唺夼Ἶ≀ⱂ⡄㝆ᙈ⹊⍌⭎煐⍒❔㡖㹘\u065a絜ў㩠ᅢdᑦ㙨ᡪᥬ\u0e6eͰݲ啴ᑶᙸᙺർ⁾\uf280\uf782\ue484\uf586ﶈꮊ\ue18c\uf68e캐\uf692ﮔ\uf396릘\ue99a\uf89c\uec9eﺠ욢쮤쎦覨좪슬슮솰\uecb2킴\ud9b6\uddb8鮺춼춾껀꓂飄\ue7c6\ue7c8\ue5ca\ue3cc鋎\uf1d0裒軔\uebd6귘닚뇜뫞쳠胢諤諦駨蓪菬諮鿰蟲헴黶鷸菺쏼ꋾ℀ⴂ⬄⤆合", num);
			array3[2] = PdfNamedAction.b("\udc8e\ue190\uf692\uf694ﺖﾘ\uf29a\uf89c\uec9e膠풢춤캦쪨쎪趬\udbae좰쎲킴鞶횸\uddba鶼쾾돀곂ꋄ뗆곈룊뻌ꛎ뻐뷒\uf5d4ꓖ뇘듚\ua8dc돞藠쏢蟤苦짨黪黬諮闰폲苴鿶鳸闺\uddfc飾搀洂怄甆栈缊搌愎瘐㌒愔编簘㬚縜瀞䔠䘢嘤匦嬨个䰬䈮ἰጲ愴弶尸\u1b3aᨼ䴾⑀あ扄杆㽈⩊⅌㩎㑐獒㉔㉖㝘㹚⽜㹞ᕠ٢ᙤ䝦ࡨ䭪Ὤ੮ɰᱲᥴɶ൸ቺቼᅾꆀ\uf382\uf784\ue886\uee88力\ue88cﲎ\ue290朗\ue394\uf296릘\uf89a\uf29cﮞ쒠킢톤햦첨쪪사辮우\udab2솴\udfb6馸쾺햼\udabe\ue1c0귂냄\uaac6ꯈ껊뿌\uefce뻐뗒\uf5d4믖룘ꋚ룜귞鋠쏢雤韦賨裪蓬觮飰雲釴ퟶ鯸苺\uddfc\ud8fe䀀漂搄縆氈礊縌⠎ㄐ簒攔挖瀘琚猜ㄞĠ眢䴤䈦नప䄬丮䠰嘲䜴\u1036\u1938䴺尼匾㑀♂敄⁆ⱈ╊⡌㵎ぐ❒ご\u2456祘㩚絜㍞`\u1a62dᕦ䥨᭪ὬnᙰŲ\u1074Ѷ\u0a78ቺ\u0b7c\u1a7eꆀ\ue082\uea84\ue386\uec88\uf88a歷ﶎ\uf490\uf292\uf894랖\uee98\uf29a\ue99c\uf79e膠캢키쮦\udda8슪\uddac쎮풰鎲\ud9b4횶삸\udeba쾼첾\uefc0\ue3c2賄꧆\ue9c8\uaacaꏌ뛎\uf1d0냒듔ꓖ볘ﯚ\ua9dc럞蓠쏢韤蛦鷨軪샬軮鷰鿲髴银飸迺铼郾漀⌂搄欆済搊缌明攐笒研㜖瘘欚検瘞䰠䨢弤䈦娨ପ䬬䀮䌰ጲ圴制䨸伺ᴼ举㑀≂⥄⹆㵈㉊浌♎㽐獒ご㙖㩘㍚絜㍞`\u1a62dᕦ䝨䭪㥬ݮᑰ卲Ѵɶᡸ\u177aᑼ\u0b7e\uf880ꎂ\ue884\ue286\ue888\uf88a\uf88cﶎ\uf490뎒ﲔ\ue496릘\uf69a\uf89cﺞ쾠莢횤횦\udca8쪪\udfac쪮햰鎲킴얶쮸풺쾼龾\ue9c0軂雄苆\ue0c8\uebcaꋌ뷎\uf1d0닒\uf5d4ꃖ볘닚뫜럞闠蛢臤쟦鿨軪鿬鳮飰鳲鯴ퟶ雸鷺\uddfc雾甀⌂ⴄ倆䐈堊䠌☎㼐㌒尔焖㤘甚爜㼞儠儢䨤䀦嬨个帬尮堰尲嬴᜶䴸䈺䴼娾慀⩂㙄杆㩈㭊⡌ⱎ㡐㕒㱔㉖㵘筚㉜ⵞ䅠\u0a62ࡤᝦ٨ᡪ\u086c୮兰ᅲ\u0c74坶ᙸ\u0f7aᕼ\u1a7e\uf380ꎂ\ue884\ue886\ued88ﺊ\ue18c\uea8e\ue290뾒떔\ue396\uf198ﺚ붜ﮞ쒠얢쒤튦얨\udfaa趬\ud9ae킰\udfb2살튶馸튺캼龾\ue6c0꿂꓄뻆곈맊\ueacc\ue1ce\udbd0髒ꇔ\uf7d6냘\ua8da\ufddc뻞跠郢諤쟦駨蓪黬鳮飰釲駴鋶\ud9f8迺鋼\udffe攀昂瘄搆笈戊漌樎ㄐ挒朔砖縘椚砜氞删䨢䨤䤦न䐪弬䬮吰䄲ᔴ吶儸娺匼堾⑀あ歄杆H╊浌㭎㥐㩒♔睖㩘㩚⹜㩞䵠䍢䉤ᕦ౨ᡪ㉬ᱮհቲݴͶ幸孺ᑼ౾ꆀ\uf782\ued84\ue286ꦈ\ue28a\ue38c\ueb8e\uf490\ueb92떔뾖ﾘ\ue99a\uf29c\uf29e膠鎢貤螦욨춪趬\udbae\ud9b0횲閴톶킸즺캼쮾\ue1c0뇂ꃄ듆ꛈꟊ료믎룐볒믔\uf7d6뗘뻚ꯜ뫞跠쿢엤샦諨蓪胬鿮껰胲致零诸迺\udafc\udffe栀瀂┄猆愈渊ⴌ明缐眒瀔漖㤘㌚笜洞丠丢Ԥᜦ(ପ䈬䤮ᄰ䜲崴制\u1938崺吼䴾㉀㝂敄⑆♈♊㵌⁎㽐㙒㭔⍖畘筚穜㍞ᡠ㱢d०൨䱪䵬ٮɰ卲Ŵὶᱸ孺ᑼᅾ\ue580\ue682ﶄꞆꆈ\ued8aﾌ\ue08eﲐ뎒ꖔ뺖릘\uf49aﮜ뾞햠쮢삤螦쾨슪\udfac\udcae얰鎲\ud9b4횶삸\udeba쾼龾꿀곂뇄\ue7c6ꃈꗊ껌ꏎꓐ럒냔돖\uf5d8ﯚ\ufadc귞蓠郢뫤苦蟨迪쫬쿮飰胲헴菶釸黺\uddfc雾漀朂怄缆⤈⌊欌紎縐縒㔔✖〘㬚爜礞Ġ圢䴤䈦न䴪䐬崮䈰䜲ᔴ䔶尸䠺刼匾㑀㝂ⱄ⡆❈歊⅌⩎❐㙒㥔睖㝘㑚⥜罞ࡠ\u0d62٤୦ᱨཪ\u086c୮嵰卲剴ᑶᙸᙺർ⁾\ue480\ued82\ue184ꂆꦈ\ue28aﺌ꾎\uf890ﶒ\uf194\uf296\ue198뮚떜咽펠첢좤螦馨芪趬삮ힰ鎲솴\udfb6\udcb8鮺\udbbc횾돀냂뇄\ue7c6\uaac8\ua4caꃌ뿎뻐뷒냔맖귘ﯚ돜냞闠쏢賤触諨蟪飬诮铰韲헴零韸鿺\uddfc\ud8fe焀焂樄怆⸈⬊搌簎ㄐ朒純爖㤘欚漜瀞䘠儢䀤否娨䈪䈬䄮ᄰ䜲䰴䜶尸\u1b3a䤼倾慀⅂⁄杆㱈㡊⡌⭎煐㕒㩔╖祘⽚㕜㩞䅠ᅢdᑦᵨ䭪ɬ८兰ݲᵴቶ奸\u0f7aᑼ\u137e\ue480겂\uec84\uea86\ue888\uec8a\ue88cꆎ놐삒\uf094\ue196ﲘ\ue99aﲜ\uf39e膠펢\ud7a4좦캨\ud9aa좬\udcae슰\udab2\udab4\ud9b6馸풺쾼\udbbe꓀뇂\ue5c4꓆ꇈ\uaacaꏌ꣎듐ꃒ\uf5d4듖룘뗚\ufddc뷞蓠쏢雤韦賨裪蓬觮飰雲釴\udbf6\ud9f8铺鏼髾℀戂挄猆氈礊ⴌ笎礐瘒㔔砖洘猚砜洞༠", num);
			array2[num2] = array3;
			array[1] = new string[]
			{
				PdfNamedAction.b("캎\ufd90\uf292\uec94\uf296\ueb98\ue89a", num),
				PdfNamedAction.b("풎궐\ue192\uf494\ue396ﲘꖚ붜쒞誠龢즤욦킨캪\udfac\udcae辰\ueeb2閴\uecb6薸즺\udcbc쮾꓀\ue3c2黄\uecc6\uf5c8ꟊ곌뛎듐ꇒꛔ\ue9d6蓘ﯚ蛜\uf1de쿠췢룤뫦짨韪췬鳮鷰껲", num),
				PdfNamedAction.b("쪎\ue990\ue392璉ﺖ滛\uf29a\ue99c\uf39e\ud8a0莢횤\ud7a6첨좪쒬즮\ud8b0횲운鞶춸펺\ud8bc龾ꋀ곂ꇄꋆ뫈뿊뿌\uaace냐뻒\uf5d4믖룘ꋚ룜귞쇠藢諤闦蓨諪駬蛮黰鷲헴蟶飸觺鳼鋾搀眂怄甆稈┊ⴌ嬎礐瘒㔔⬖欘稚検稞ἠ\u0322唤䘦嬨䨪䀬䨮䔰嘲䜴᜶䨸䬺堼尾⡀╂ⱄ≆㩈歊㥌❎㑐獒㝔㹖ⵘ⥚㱜⭞Ѡ䍢ᅤࡦ䥨ᱪլٮተ\u1b72啴ͶᅸṺ嵼\u197e\ue880\uf182\uf684\uf386ꦈ\ue78a\uec8c\uf68e\uf490\ue192떔\ue496\uf198\uf49a\ue89c\uf39e얠莢잤슦覨쒪\uddac\udbae\ud8b0\udeb2\udcb4춶\udcb8\udfba鎼龾闀ꯂꃄ\ue7c6\uf5c8ꟊ곌뛎듐ꇒꛔ\ue9d6律ꯚ볜귞胠転胤鏦賨駪쇬쿮飰闲헴蟶诸黺軼髾漀眂⤄✆稈笊栌氎砐甒簔爖樘㬚検眞䐠\u0322䬤刦䐨䤪䠬崮ᄰ尲匴᜶尸䌺䤼䴾\u2040捂⥄♆え⹊㽌㱎煐❒㵔㙖ⵘ筚⹜㝞\u0e60ᙢ।\u0366䥨४\u086c佮ၰ\u1772ᅴቶᵸ孺᭼ၾ\uf380ꎂ\uf684\ue486\ue888\ue78a\uec8c\ued8e\uf890ﾒﲔ\ue396\ue098떚붜쮞즠욢횤슦覨캪햬\udbae쎰튲閴\udbb6\ud8b8슺\ud8bc춾닀\ue3c2꓄뗆곈\uebcaꏌꃎꗐ\uf3d2뫔Ꟗ귘닚냜뛞鯠蛢臤짦짨ꫪ菬雮퇰雲跴菶诸髺\uddfc쏾猀戂焄戆㜈⬊氌愎甐㌒⤔笖砘戚砜洞删ᴢԤ圦䠨太䰬䈮吰䜲倴䔶䨸\u1b3a尼嬾╀捂⡄⡆㭈⹊浌⍎ぐ⩒ご╖⩘睚絜㙞འ䍢ᅤས౨䭪Ṭ\u0e6eᱰᙲ啴vᡸɺ卼彾삀\ued82ꖄ\ue686\ued88\uef8a\ue48cﮎ\uf890ﲒﮔ\uf696\uf598뮚\uf19cﺞ\ud8a0욢\ud7a4螦삨\ud8aa趬캮\uddb0쒲풴캶쪸鮺\udcbc\udbbeꗀꛂꇄ\ue7c6\ua8c8뿊\uedcc믎말뛒\uf5d4닖럘뿚\uf1dc\uffde雠询賤蓦臨쯪蓬鳮퇰鳲藴菶郸雺铼藾搀朂┄猆昈⬊礌朎琐㌒稔愖簘椚簜猞䴠\u0322儤䘦嬨䰪䠬嬮ᄰ儲尴䌶䬸娺䤼娾慀ⱂ⍄杆㵈⍊⡌潎㍐㩒⅔睖⩘⽚⽜㩞`\u0e62䭤䝦⡨ժᑬ佮ᵰቲ\u0c74ቶ\u0b78ࡺ嵼坾\uee80\uf382\uf184\uee86\ue488\ue28a\uf78c\uea8e\uf590뎒杖\ue596릘\uf59a\uf29c\ueb9e袠莢튤쾦욨\ud8aa좬辮얰튲잴킶\udcb8쾺鶼\uddbe\ua8c0럂럄ꛆ뷈껊\uedccꛎꋐ\uf3d2뷔뻖뻘돚룜귞쇠韢跤蛦鷨쯪駬蟮铰폲髴臶鳸觺鳼鏾洀⌂焄昆笈氊栌笎ㄐ焒簔挖欘稚検稞Ġ䈢圤䈦न堪䐬䌮吰崲䄴嬶䀸\u1b3a吼堾⽀ⱂ㝄≆ⵈ敊浌᭎㥐㙒畔㕖じ⽚⽜㹞ᕠ٢ᙤ䝦٨൪䵬\u1b6eᥰᙲ啴ቶŸ\u0f7a\u0f7cṾꆀ\uef82\ue484ﺆ\uec88力ﺌ꾎\ue590ﮒ\uf494\ue396릘漢\uef9c爵膠슢솤쎦첨쾪趬\udbae\ud9b0솲\udab4슶\udeb8펺鶼쮾\ua9c0ꛂ\ue5c4\ufbc6ꗈ\uaaca듌\uaaceꏐꃒ\uebd4\uf7d6꧘뫚꿜뻞賠蛢釤苦鯨쯪賬鷮铰폲铴蟶觸觺鋼蟾栀渂搄猆氈朊琌⼎紐簒爔㨖樘欚簜簞䐠䜢Ԥ䔦䰨弪娬䨮吰崲ᔴ䌶儸帺ᴼ倾㕀⭂⁄㕆楈㽊ⱌ㵎㙐㙒⅔睖㭘㉚⥜ⵞ`ᝢdᑦ䝨䭪⑬८兰r\u1074Ŷᱸॺᱼ\u137eꆀ뾂\uf784\ue686ﶈ\uee8a뎌꾎쪐뢒ꦔﮖ\uf898\ue29a\uf89c\ued9e튠鶢\uf8a4螦쪨쒪쎬\udcae얰솲살풶춸좺鶼\udebe뇀돂ꃄꛆ믈\uebca만\ua7ce듐\uf3d2\ue9d4ꗖ룘꿚룜\ue1de쇠鏢蓤闦裨蛪裬鯮铰臲蛴ퟶ铸軺軼课℀戂甄眆氈樊缌⼎砐紒㔔縖眘砚漜稞䀠倢䰤䤦丨ପ䈬崮唰嘲䜴\u1936\u1938漺唼娾慀ㅂ⑄㍆ⱈ歊ⱌ⍎㵐㱒㙔㙖ⵘ㉚㉜ㅞ䅠ɢ।f٨ᥪѬ\u1b6eᥰṲ啴ቶ\u1778ࡺࡼൾ\ue480\uf082ꖄ\uf386\ue188\uea8a歷꾎\uf090ﾒ璉랖滛\uf49a列爵얠莢즤욦킨캪\udfac\udcae醰\udbb2풴솶\udcb8鮺\udcbc龾곀ꫂꯄ껆\ua4c8\uaacaꇌ\uefceꏐ뛒듔ꓖ뛘뗚볜뷞跠蛢엤铦胨釪裬쏮퇰髲鏴ퟶ韸铺觼\udffe甀欂怄理氈⬊愌渎栐瘒朔搖㤘稚漜稞Ġ倢䰤䬦䰨䔪夬䌮䠰ጲ尴倶圸吺似娾╀浂佄ๆ⽈歊㥌❎㑐獒牔\u2456㕘籚絜睞ࡠ䵢d䥦䥨䱪Ṭٮὰᑲᥴቶ奸\u177aᱼپ\ue480\uf182ꊄ꺆ꦈ\uea8aﾌ\ue88e\ue490ﺒ\uf094練\ued98뮚\uf49c\uec9e膠킢햤슦쪨슪쮬욮풰ힲ馴鞶춸펺\ud8bc龾ꛀꛂꯄꋆ믈\uaaca만\uaace뗐\uf3d2뛔룖뷘뻚껜ꯞ鏠蛢蓤諦짨鳪蓬菮鷰폲髴駶闸苺\uddfc鳾渀洂焄昆怈攊ⴌ怎缐瘒㔔笖砘戚砜洞Ġଢ判並崨䌪ബ丮ᄰ儲尴䌶\u1938䤺尼䬾⑀捂㙄㝆ⱈ⡊\u244c⥎㡐㙒ㅔ睖ⵘ㍚㱜ㅞ\u0a60\u1062䕤፦٨䭪ᥬݮᑰ卲剴婶\u0b78\u1a7aॼ\u1a7eꚀꎂ\uea84\uf586ꦈ겊\ue38c\ued8e\ue890\ue792\uf094\ue496뺘뮚\uf29c\uef9e햠쪢쪤즦\udaa8芪莬", num),
				PdfNamedAction.b("뾎뾐ꎒ꒔ꊖ릘낚꾜꾞膠醢认鞦覨肪鲬龮", num)
			};
			PostCompRateAllocator.ᜀ = array;
		}

		// Token: 0x04004C47 RID: 19527
		public const char OPT_PREFIX = 'A';

		// Token: 0x04004C48 RID: 19528
		private static readonly string[][] ᜀ;

		// Token: 0x04004C49 RID: 19529
		protected internal CodedCBlkDataSrcEnc src;

		// Token: 0x04004C4A RID: 19530
		protected internal EncoderSpecs encSpec;

		// Token: 0x04004C4B RID: 19531
		protected internal int num_Layers;

		// Token: 0x04004C4C RID: 19532
		private float[] \u25D8\u009B\u0087\u00A6;

		// Token: 0x04004C4D RID: 19533
		internal CodestreamWriter ᜁ;

		// Token: 0x04004C4E RID: 19534
		internal HeaderEncoder ᜂ;
	}
}
