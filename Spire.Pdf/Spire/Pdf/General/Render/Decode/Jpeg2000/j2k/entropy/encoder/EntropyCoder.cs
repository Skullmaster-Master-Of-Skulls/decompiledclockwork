using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.quantization.quantizer;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.analysis;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy.encoder
{
	// Token: 0x02000D2B RID: 3371
	public abstract class EntropyCoder : ImgDataAdapter, CodedCBlkDataSrcEnc
	{
		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x06006613 RID: 26131 RVA: 0x0051F650 File Offset: 0x0051E650
		public virtual int CbULX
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
				return this.src.CbULX;
			}
		}

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x06006614 RID: 26132 RVA: 0x0051F698 File Offset: 0x0051E698
		public virtual int CbULY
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
				return this.src.CbULY;
			}
		}

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x06006615 RID: 26133 RVA: 0x0051F6E0 File Offset: 0x0051E6E0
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
				return EntropyCoder.ᜀ;
			}
		}

		// Token: 0x06006616 RID: 26134 RVA: 0x0051F720 File Offset: 0x0051E720
		public EntropyCoder(CBlkQuantDataSrcEnc src)
			: base(src)
		{
			this.src = src;
		}

		// Token: 0x06006617 RID: 26135
		public abstract int getCBlkWidth(int t, int c);

		// Token: 0x06006618 RID: 26136
		public abstract int getCBlkHeight(int t, int c);

		// Token: 0x06006619 RID: 26137 RVA: 0x0051F73C File Offset: 0x0051E73C
		public virtual bool isReversible(int t, int c)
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
			return this.src.isReversible(t, c);
		}

		// Token: 0x0600661A RID: 26138 RVA: 0x0051F784 File Offset: 0x0051E784
		public virtual SubbandAn getAnSubbandTree(int t, int c)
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
			return this.src.getAnSubbandTree(t, c);
		}

		// Token: 0x0600661B RID: 26139 RVA: 0x0051F7CC File Offset: 0x0051E7CC
		public static EntropyCoder createInstance(CBlkQuantDataSrcEnc src, ParameterList pl, CBlkSizeSpec cblks, PrecinctSizeSpec pss, StringSpec bms, StringSpec mqrs, StringSpec rts, StringSpec css, StringSpec sss, StringSpec lcs, StringSpec tts)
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
			pl.checkList('C', ParameterList.toNameArray(EntropyCoder.ᜀ));
			return new StdEntropyCoder(src, cblks, pss, bms, mqrs, rts, css, sss, lcs, tts);
		}

		// Token: 0x0600661C RID: 26140
		public abstract CBlkRateDistStats getNextCodeBlock(int param1, CBlkRateDistStats param2);

		// Token: 0x0600661D RID: 26141
		public abstract bool precinctPartitionUsed(int param1, int param2);

		// Token: 0x0600661E RID: 26142
		public abstract int getPPX(int param1, int param2, int param3);

		// Token: 0x0600661F RID: 26143
		public abstract int getPPY(int param1, int param2, int param3);

		// Token: 0x06006620 RID: 26144 RVA: 0x0051F830 File Offset: 0x0051E830
		// Note: this type is marked as 'beforefieldinit'.
		static EntropyCoder()
		{
			int num = 15;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			string[][] array = new string[9][];
			array[0] = new string[]
			{
				PdfNamedAction.b("캌\ued8e\ufd90\uf892\ue694ﺖ\ue398", num),
				PdfNamedAction.b("회뎎\ue590朗璉\uf296뒘\uf89a\uf29c\uf29e토첢쮤슦잨\udfaa趬욮햰쮲讴\ueab6馸螺쪼횾ꗀ럂귄阮\ue9c8\uf7caꗌ\uaace룐듒뷔ꏖ\ue7d8ﯚ蛜蓞\udde0韢賤详賨웪軬胮鳰菲髴駶鳸闺觼\udffe栀朂約㤆合⬊ㄌ砎砐眒愔编✘㬚ℜ眞䐠䨢䈤伦崨ᔪ瀬", num),
				PdfNamedAction.b("\ude8cﾎ\uf490\uf092ﲔ\uf196\uf098ﺚ\uee9c뾞햠쮢삤螦쒨쪪햬욮\udcb0욲\ud8b4鞶\udab8풺\ud9bc\udabe\uecc0ꇂ꧄\ua8c6\uaac8ꃊ\uedcc볎룐꧒냔\uf7d6귘듚\ufddc꫞鋠蛢엤臦蛨駪췬鯮飰鿲郴\udaf6髸铺郼迾渀洂怄椆紈┊ⴌ嬎礐瘒㔔稖砘挚琜爞吠丢Ԥ倦䀨伪夬䜮ᄰ刲嬴匶\u1938区堼嘾♀⭂ㅄ杆⁈㡊浌繎慐慒慔策祘㍚㉜⡞Ѡᕢdᕦ䥨Ὢլ੮兰rtնὸ\u1a7aṼ\u1a7eꆀ\ue282\uf784\ue286\ue888ꮊꖌ\ue68e뾐\uf692뮔랖\uee98\uf29a列\ueb9e즠莢\udda4螦솨캪쒬좮\ud9b0잲鲴鞶풸캺캼쮾\ue1c0귂\uaac4돆\ue9c8껊뗌곎듐뛒뇔\uf7d6\uedd8\uebda\ue4dc\ue9de쿠쏢뇤迦賨쯪胬蛮鿰髲飴苶铸\udbfa諼雾攀眂洄✆栈攊椌⼎礐瘒簔瀖焘漚㴜瘞删\u0322ᄤद", num),
				PdfNamedAction.b("뮌뮎놐ꖒꆔ", num)
			};
			array[1] = new string[]
			{
				PdfNamedAction.b("캌\ued8e\ue890\ue392\uf494\ue496\uea98", num),
				PdfNamedAction.b("회뎎\ue590朗璉\uf296뒘\uf89a\uf29c\uf29e토첢쮤슦잨\udfaa趬욮햰쮲讴\ueab6馸풺펼쎾껀ꗂꏄ鳆\ue9c8郊\uf1cc믎룐뿒냔𥳐뫘듚냜꿞軠跢胤触鷨쯪蓬诮觰췲ꣴퟶ雸闺臼郾最攂┄⤆✈┊倌", num),
				PdfNamedAction.b("\ud88cﲎ\uf490\ue092떔\ue396\uf198ﺚ붜\uf39e삠\ud9a2\udca4螦쪨쒪즬욮\udfb0풲閴\udab6횸\udfba\ud8bc龾뛀ꫂ뇄꿆\ue9c8뿊ꗌ\uaace\uf1d0뛒믔ꏖꯘ듚규ꛞ쇠胢諤菦賨駪쏬쿮ꗰ鯲鳴蓶\ud9f8賺铼鏾洀⌂朄縆礈樊縌簎ㄐ朒純爖㤘嘚䰜㼞䈠䰢䄤䈦嬨ପ䬬䀮䌰ጲ䘴堶吸帺ᴼ倾❀捂ㅄ⽆ⱈ歊⹌⁎㕐㩒㭔ざ祘⭚㱜ⱞበ٢ᙤ䭦䥨ᱪլ੮Ͱᙲ啴ͶᅸṺ嵼᭾\ue880\uf082\uf184\uf586\ue088\ue98a\uf88cﮎ\uf890ﲒﮔ랖\uf098\ue89a붜\uf09e잠힢삤즦覨좪솬삮슰횲閴쎶횸鮺좼톾\ua8c0ꗂ\uaac4뗆\ua4c8\ue5ca\uedcc鳎룐뷒뛔닖律꿚뗜뫞쇠껢들쟦諨蓪觬諮蛰鳲蟴鏶\ud9f8賺铼鏾洀⌂朄戆⤈缊栌紎簐稒笔瘖洘縚礜㼞䀠圢Ԥ䬦䰨䨪帬嬮ᄰ尲嬴吶尸\u1b3a䴼娾㍀捂⥄♆㍈㉊浌㽎ぐ⁒♔策祘㉚⥜罞ࡠ\u1062䕤\u0e66Ѩ᭪ɬᵮհቲ᭴Ͷ奸\u0f7aቼ彾\uf480\uf082\ue084Ꞇ\ue888\ue58a권\uea8e\uf790\uf592ﲔ\uf496\uf098ﺚ\uf39c\ueb9e膠힢삤햦쒨슪쎬캮얰\udab2\udab4\ud9b6馸\udaba톼\ud8be껀뇂계돆ꇈꛊ\ue1cc\uefceꋐ뛒냔\uf7d6귘돚룜\uffde웠ꃢ釤苦鯨蛪달鯮裰菲郴탶\ud9f8铺跼课栀氂欄⤆⸈搊挌⠎ㄐ瘒笔瘖笘眚砜氞ഠ\u0322Ȥ䠦伨䴪ਬ༮唰娲䘴嘶嬸场堼䰾慀⩂ㅄ楆", num),
				PdfNamedAction.b("\ue28c\ue98e\uf790", num)
			};
			array[2] = new string[]
			{
				PdfNamedAction.b("캌ﶎ\uf490\ue092\uf094\ue396풘쪚", num),
				PdfNamedAction.b("회뎎\ue590朗璉\uf296뒘\uf89a\uf29c\uf29e토첢쮤슦잨\udfaa趬욮햰쮲讴\ueab6馸풺펼쎾껀ꗂꏄ鳆\ue9c8郊\uf1cc믎룐뿒냔𥳐뫘듚냜꿞軠跢胤触鷨쯪蓬诮觰췲ꣴퟶ雸闺臼郾最攂┄⤆✈┊倌", num),
				PdfNamedAction.b("쒌\ue98e놐\ue792ﶔﺖ\uea98뮚\uf49c\uec9e膠욢쮤욦쮨잪좬쮮醰잲\uddb4튶馸쮺쾼킾ꏀꋂꟄ껆ꗈꋊ만뛎\uf1d0뛒ꛔꏖ냘뛚볜ꯞ蓠郢엤裦迨쯪駬蟮铰폲룴꛶\ud9f8飺鋼鯾搀焂┄昆笈渊ⴌ紎琐怒瀔挖㤘稚笜欞䐠儢Ԥ䈦䠨䠪䔬༮倰䄲尴䌶儸嘺堼䬾⡀⁂⑄⭆╈㉊浌ⱎ㹐㝒ご㍖祘獚㑜煞Ѡ䵢䕤०٨ժ䁬\u036eၰॲ\u0c74并奸\u187aቼ᭾\ue880\ued82\ue284Ꞇ麗\uea8aﺌﲎ뾐뎒는\uf896\uf798벚붜爵쾠슢잤쮦첨\ud8aa膬辮隰\udcb2펴톶麸鮺\ud9bc횾닀ꋂꟄꯆ곈룊\uedccꛎꗐ\ufdd2", num),
				PdfNamedAction.b("\ue28c\ue98e\uf790", num)
			};
			array[3] = new string[]
			{
				PdfNamedAction.b("캌ﮎ\uf490\ue192\uf894ﺖ\uf798漢\ue99c爵", num),
				PdfNamedAction.b("회뎎\ue590朗璉\uf296뒘\uf89a\uf29c\uf29e토첢쮤슦잨\udfaa趬욮햰쮲讴\ueab6馸풺펼쎾껀ꗂꏄ鳆\ue9c8郊\uf1cc믎룐뿒냔𥳐뫘듚냜꿞軠跢胤触鷨쯪蓬诮觰췲ꣴퟶ雸闺臼郾最攂┄⤆✈┊倌", num),
				PdfNamedAction.b("쒌\ue98e놐\ue792ﶔﺖ\uea98뮚\uf49c\uec9e膠욢쮤욦쮨잪좬쮮醰잲\uddb4튶馸\ud8ba튼\udbbe꓀듂\uaac4뗆귈\uebca\ue5cc뷎냐ꓒ\uf5d4룖ꯘﯚ郜軞죠쏢賤铦짨鿪裬鷮鳰髲鯴零跸黺駼\udffe渀洂┄昆⤈椊琌笎琐㌒眔砖氘甚礜縞匠娢Ԥ䘦伨弪䠬崮ᄰ嘲吴吶儸\u1b3a帼倾╀⩂⭄⁆楈㭊ⱌ㱎≐絒畔Ṗ㝘筚⥜㝞ࡠ\u1062䕤Ѧࡨᡪ\u086c佮ᡰݲ啴Ṷ\u0a78孺ᑼቾ\uf180\uec82\uf784\uf386\ue888\ue58a歷꾎\ue590ﲒ떔\ue296\uea98ﺚ붜ﺞ쾠莢삤솦쾨슪캬욮풰\uddb2솴鞶춸\udeba쾼튾\ua8c0귂꓄돆ꃈ\ua4caꏌ\uefce냐뿒닔룖ꯘ닚\ua9dc럞賠쿢엤铦賨軪췬鯮駰雲헴탶뫸迺飼跾氀␂┄栆礈缊搌怎缐㴒㔔〖瘘甚㨜㼞䐠䴢䐤䔦䔨个帬\u032eᄰᐲ娴儶弸\u1c3aᴼ嬾⡀あ⑄╆╈⹊㹌潎㡐❒答", num),
				PdfNamedAction.b("\ue28c\ue98e\uf790", num)
			};
			array[4] = new string[]
			{
				PdfNamedAction.b("캌\uec8e\uf090\ue692\ue694\uf696\uf598", num),
				PdfNamedAction.b("회뎎\ue590朗璉\uf296뒘\uf89a\uf29c\uf29e토첢쮤슦잨\udfaa趬욮햰쮲讴\ueab6馸풺펼쎾껀ꗂꏄ鳆\ue9c8郊\uf1cc믎룐뿒냔𥳐뫘듚냜꿞軠跢胤触鷨쯪蓬诮觰췲ꣴퟶ雸闺臼郾最攂┄⤆✈┊倌", num),
				PdfNamedAction.b("\ud88cﲎ\uf490\ue092떔\ue196ﲘ\ue99a\ue99c\uf69e슠슢즤쮦킨讪\udeac\udbae쎰\udab2어튶馸\ud8ba\udcbc쪾닀ꋂ꧄\ue7c6\uaac8\ua4caꏌ믎듐ꯒꇔ\uf7d6뿘듚꿜닞胠韢賤裦蟨엪췬ꛮ韰폲致鿶郸裺\uddfc雾爀⌂怄椆栈椊愌樎甐㌒愔编簘㬚縜瀞传圢䀤弦崨ପ䬬䀮䌰帲吴䌶倸吺匼Ἶㅀㅂ⩄⑆ⱈ㡊㹌潎㡐㵒畔㡖㝘㹚絜ⱞᕠᅢ\u0c64ᝦ౨䭪Ѭᱮ兰\u1a72᭴፶ᱸ\u0b7a\u187cᅾ\ue580\ue282\ueb84\uf386ꦈ\ue48a\ueb8c꾎\ue590ﮒ\uf094랖\uf798ﺚ\ue59c\ueb9e膠킢톤햦삨\udbaa좬辮馰\udab2鮴튶鞸鮺즼ힾ꓀\ue3c2\uaac4꧆곈\uebca꿌\uaace뷐볒ꋔ\uf7d6냘꿚\uf4dc\uf1de쇠쓢諤触컨쯪裬臮郰釲駴鋶諸ퟺ\uddfc\ud8fe渀攂挄\u2006⤈漊搌簎瀐焒礔爖樘㬚琜欞༠", num),
				PdfNamedAction.b("\ue28c\ue98e\uf790", num)
			};
			array[5] = new string[]
			{
				PdfNamedAction.b("캌ﲎ\uf490\uf492쪔\ue496\ue098\uf69aﾜ\uf09e춠", num),
				PdfNamedAction.b("회뎎\ue590朗璉\uf296뒘\uf89a\uf29c\uf29e토첢쮤슦잨\udfaa趬욮햰쮲讴\ueab6馸풺펼쎾껀ꗂꏄ鳆\ue9c8郊\uf1cc믎룐뿒냔𥳐뫘듚냜꿞軠跢胤触鷨쯪蓬诮觰췲ꣴퟶ雸闺臼郾最攂┄⤆✈┊倌", num),
				PdfNamedAction.b("쒌\ue18e\ue290\uf692\ue794\ue396\uea98뮚ﲜ\uf19e膠욢\ud7a4햦욨\ud9aa趬\uddae풰삲\udcb4\udbb6킸\udeba펼\udcbe꓀\ue3c2뛄ꋆ껈ꛊ\ua8ccꇎꗐ닒ꇔ뻖뛘뗚\ufddc곞飠転蟤裦藨쯪蓬臮퇰蟲鷴鋶\ud9f8뛺과\udffe戀氂愄戆縈搊缌欎ㄐ爒愔㜖洘猚砜㼞䐠䴢䄤ܦ䘨䴪ബ䨮倰倲崴᜶嬸刺䤼ሾㅀ⽂⑄⥆ⱈ歊敌ⱎ㵐㙒㑔㥖ⱘ⭚絜⽞`\u1062ᙤ书䝨䭪⥬੮ተᱲᅴቶ\u0b78ࡺ嵼᱾\ue080\ued82ꖄ\uf286愈\uee8a권ﮎ戀朗\ue694랖\uf098\uf59aﮜ\uf09e펠캢쒤펦삨쒪쎬辮얰\udcb2閴펶\udcb8쾺\ud8bc\udcbe뗀\ue3c2꓄꧆귈\uebca껌ꃎ뿐냒냔뛖뗘ﯚ룜귞鏠賢韤铦쟨쳪苬臮훰폲郴駶飸駺釼髾爀⼂┄\u2006昈洊欌⠎ㄐ眒簔搖砘礚焜稞删\u0322䰤匦ܨ", num),
				PdfNamedAction.b("\ue28c\ue98e\uf790", num)
			};
			array[6] = new string[]
			{
				PdfNamedAction.b("캌ﮎ\uf490\ue192\uf894좖\ued98\ue29a\ued9c爵", num),
				PdfNamedAction.b("회뎎\ue590朗璉\uf296뒘\uf89a\uf29c\uf29e토첢쮤슦잨\udfaa趬욮햰쮲讴\ueab6馸햺\ud8bc\udebe돀鳂\uaac4럆뷈럊\ua8cc껎ꋐ\uaad2꧔Ꟗꯘ뻚맜뛞苠韢駤臦鳨蟪臬듮퇰ꣲ짴菶郸韺飼틾戀氂栄眆昈攊栌愎攐㌒簔猖愘┚䀜㼞传䘢䐤唦瘨䐪崬嬮䴰嘲吴䐶䀸䜺䴼䴾⑀❂ⱄ⑆㵈㝊⭌㩎㵐㽒畔祖睘畚\\", num),
				PdfNamedAction.b("\ude8cﾎ\uf490\uf092ﲔ\uf196\uf098ﺚ\uee9c뾞햠쮢삤螦좨잪쪬삮쎰\udab2솴\udfb6풸鮺좼첾꓀Ꟃ\ue5c4돆ꛈ\uebca만\uaaceꏐ뻒볔맖룘꿚룜\uffde闠询胤쟦ꓨ뫪췬賮黰韲郴胶雸觺駼퇾℀圂洄戆⤈昊戌簎攐㌒瀔焖缘爚縜瘞䐠䴢儤ܦ䘨䔪䠬༮堰䀲ᔴ\u1036圸帺尼䴾Ṁⱂ㕄㍆湈杊浌㡎㥐㩒㙔㽖祘㽚㡜㍞ࡠᕢdᕦ\u1a68䭪౬佮ተᱲᅴቶ\u0e78ᑺ\u0f7c᭾ꆀ\uf482\ued84\uee86\uea88\ue38a권\ue68eﾐ뎒\uf494ﮖ\uf498\uf49a\uee9c\ueb9e膠슢즤쮦覨좪첬\udcae풰삲閴\udeb6쪸鮺즼ힾ꓀\ue3c2뛄꿆ꛈ맊만\uaaceꋐ\ua7d2\uf5d4Ꟗ뛘\ua8da껜뛞菠迢胤짦짨뿪藬諮퇰퓲郴零諸苺\udafc\udffe栀瀂┄昆⤈砊搌戎愐缒瀔攖㤘稚焜砞丠儢䰤匦䄨䘪ബ嬮夰刲䄴᜶崸帺儼嘾㝀♂㝄㑆楈⩊浌ⱎ㹐㝒ご⁖㙘⥚㥜罞ൠ٢\u0b64fᵨ\u036a䵬\u1b6eᥰቲŴ坶ၸࡺ嵼᱾\ued80\uec82\uf684\ue286ꦈﾊ\ue28c꾎\ue590ﮒ\uf094랖\ue998\ue99a\uf89c\ue99e좠첢키풦覨쒪쎬쪮醰鮲\udcb4\ud9b6馸\udaba쮼\udabe돀ꋂꋄꋆ\ue9c8響\uedcc귎룐\ua7d2\uf5d4믖뛘뗚뫜뫞鏠쫢쯤쟦뷨菪裬쿮훰菲蟴鋶鷸鋺黼课☀⌂氄理⤈樊愌戎縐怒愔㜖洘猚砜㼞删䈢䠤䈦न䨪帬༮䔰嬲倴᜶Ḹ帺尼䰾㡀摂敄╆㱈㽊浌♎═獒㥔㉖㡘ⵚ㡜ⱞ䅠٢ᝤᕦ٨ᥪ䵬ᵮᑰrᱴ᭶ၸṺ፼\u0b7eꆀ\uea82\ueb84\ue186\ue688力\ue08c\uee8e\ue590朗杖練릘\uf49a\uf39c뾞햠쮢삤螦\udaa8\udbaa첬\uddae풰鎲\ud9b4튶\ud8b8좺즼龾닀ꫂꋄ꧆ꃈ귊\ua4cc곎냐뷒ꇔ\uf7d6믘닚\ua9dc곞쇠쯢賤触짨諪鯬諮菰鋲鋴鋶\ud9f8죺폼쫾℀愂氄猆稈∊ℌ⼎昐笒簔琖焘㬚縜縞传\u0322䜤䈦न帪帬䨮唰ጲ圴丶\u1938娺ᴼ嬾⑀⁂⩄⍆ⱈ㥊浌㭎㹐獒ㅔ㉖ⵘ㹚㹜⭞䅠٢ᝤᕦ٨ᥪṬ䅮兰❲ᵴቶ奸屺᭼\u0a7e\ued80\uef82ꊄꞆ\ue888\ue78a\uea8c\ue08e\ue390朗\ue194ﾖ\uf498뮚\ued9c爵펠얢쪤햦쒨\ud8aa趬캮醰햲살\udbb6햸鮺\udbbc펾듀냂귄\ue7c6ꛈ귊\uedcc믎말뛒\uf5d4髖裘ﯚ뻜냞藠蛢韤쟦裨藪觬쿮飰胲헴鿶郸鳺闼鏾砀⌂氄椆氈洊欌明爐稒瀔礖洘㔚\u171c嘞唠\u0322䰤否न䈪䀬弮帰䄲䄴嘶圸伺ᴼ䬾⹀捂い㑆ⱈ歊ⱌ潎㙐㱒㩔㍖祘⽚㡜ⵞౠ\u0a62\u0b64٦ᵨɪɬŮ兰Ͳ\u1a74᭶ၸ\u187aѼ彾\uf280\uea82\ueb84\ue486\uec88ꮊ歷\ue78e\uf490뎒\ud894욖릘\uf89a\uf29cﮞ쒠풢쪤햦춨讪캬캮\udfb0鎲ힴ튶馸쾺\ud8bc춾곀ꫂꯄꛆ뷈껊꧌\uefceꃐꛒ볔ꏖ볘ﯚ닜맞闠蛢诤쯦짨飪鷬諮鋰髲铴鯶闸苺\uddfc雾最⌂焄漆氈⬊⨌䰎猐樒攔瘖樘栚㨜㼞丠儢Ԥ&樨弪䠬崮尰娲嬴嘶䴸帺ᨼἾ⹀㍂ㅄ⹆♈╊㹌潎ぐ⅒ご睖㱘㕚㱜㵞ൠ٢Ť䝦䅨ɪ\u036c佮հ\u1b72\u1074坶\u1778ᑺ\u0f7cቾ\ue080\uef82ꖄ\ue486\ue888\uf88a\ue88c꾎\uf890\ue792떔\ue096\uf698\uee9a\uf19cﮞ膠솢삤螦\udda8캪\udfac슮\ud8b0\uddb2풴쎶\udcb8\udfba鶼킾꿀ꃂꃄ\ue7c6마껊뿌\uefce닐볒뇔닖\uf4d8맚뇜냞苠裢짤쟦黨菪蓬菮铰폲鳴釶\ud9f8\udcfa뻼课搀焂栄渆月樊礌樎㘐㌒簔搖㤘栚洜稞䈠䨢䌤並䰨伪ബ䘮䔰ጲ䈴帶唸场ᴼ崾⑀捂⅄⡆❈⹊浌⹎㵐㹒㩔\u2456ⵘ筚湜罞ᕠ\u0a62ࡤɦ\u1a68䭪ᵬ੮Ͱ卲\u1774Ṷ൸噺ർ\u137e\ue080\ued82\ue084Ꞇ\ue088\ue58a권\uea8e\uf090\uf092ﶔ랖滛\uf49a列爵負솢즤좦쪨삪蒬膮", num),
				PdfNamedAction.b("\ue38c\uea8e\uf090\ue192쪔\uf896\ue998\uef9a", num)
			};
			array[7] = new string[]
			{
				PdfNamedAction.b("캌\ue38e\uf490ﶒ쪔\uf496\uf898\uf79aﺜ", num),
				PdfNamedAction.b("회뎎\ue590朗璉\uf296뒘\uf89a\uf29c\uf29e토첢쮤슦잨\udfaa趬욮햰쮲讴\ueab6馸햺\ud8bc\udebe돀鳂\uaac4럆뷈럊ꇌ껎ꯐ\uaad2諔냖뛘듚맜ꏞ跠苢鿤黦단쯪뛬폮藰髲駴鋶퓸飺鋼鋾焀氂欄戆月缊ⴌ明甐欒⬔䨖㤘㔚㌜ㄞ簠", num),
				PdfNamedAction.b("\ude8cﾎ\uf490\uf092ﲔ\uf196\uf098ﺚ\uee9c뾞햠쮢삤螦좨잪쪬삮쎰\udab2솴\udfb6풸鮺즼킾\ue1c0뛂뛄ꋆ\ue9c8ꋊꏌ\uefce닐닒맔듖곘럚볜ꯞ裠跢苤쟦鷨菪裬쿮鿰雲雴鋶諸裺鳼跾砀⌂䠄嘆⤈朊栌愎瘐朒純㜖缘琚漜㼞䐠䈢䘤伦न伪䠬䰮帰圲尴夶常\u1b3a䴼帾㉀あ歄杆ᵈ⍊⡌潎㍐㙒♔⍖祘㑚㍜㩞䅠\u0a62ᙤ䝦乨ժ\u086c\u0e6eͰⱲ\u1a74ݶ൸屺兼彾\uf680\ueb82\uec84\ue486\ue188ꮊﶌ\uea8e\ue390\uf592杖\ue596\uf498\ue89a붜ﺞ膠톢쒤펦솨캪\udfac辮슰\udcb2어\udfb6킸좺즼횾ꋀꋂ뇄ꋆ귈\uebca껌껎뷐냒ꃔ믖룘꿚드냞迠쏢蓤触跨쯪鷬鷮黰藲鳴鏶鳸裺\uddfc课椀昂┄攆氈砊礌⼎挐瘒昔或甘漚渜ㄞĠ眢䴤䈦नప䄬丮䬰䨲樴倶嘸吺夼ᠾ慀≂⭄⍆楈汊⅌⹎⭐⩒牔睖㡘⥚㡜罞ᝠ٢ᝤṦ䥨ᡪѬɮŰὲ\u1074坶ᡸ\u177a\u1a7cၾ\uf380\uea82\uf184\uef86\ue488\uf88a권ﮎ戀\uf292\ue194랖\ue998\ue99a\uf29c\ue99e좠잢삤螦\udba8쪪\ud9ac잮풰솲閴풶횸햺캼\udabe돀뗂꓄돆ꃈ뷊\ua8cc\uefceꏐ뛒ꛔꋖ뗘꿚껜\uf3de쇠쓢觤蛦鏨鋪달裮黰鳲釴탶\ud9f8铺鏼髾℀愂怄渆月氊ⴌ簎紐稒爔编洘眚搜㼞䌠䘢儤匦䰨太\u032c༮田尲ᔴ夶嘸伺ᴼ尾⥀≂⭄⁆ⱈ歊㥌❎㡐⁒畔㡖⥘⽚㑜ぞའ䍢\u1064०ը\u0e6aṬᱮ兰ੲ\u1a74ɶ奸౺ᱼᅾ\uf580ꎂ\uf184\ue886ꦈ\uee8a\uf58cﾎ\uf490\ue192ﲔ殺ﲘ\uf59a\ue99c뾞햠쮢삤螦첨춪쮬쪮튰잲閴\ud8b6\udfb8鮺\ud9bc횾Ꟁꗂꃄ뗆곈ꗊ만\uefce뷐뛒믔냖귘돚\ufddc볞胠迢蛤鋦藨諪駬蛮黰鷲헴零闸鳺鋼跾栀眂洄樆稈┊", num),
				PdfNamedAction.b("\ue38c\uea8e\uf090\ue192쪔\uf896\ue998\uef9a", num)
			};
			string[][] array2 = array;
			int num2 = 8;
			string[] array3 = new string[4];
			array3[0] = PdfNamedAction.b("캌ﾎ\ue190", num);
			array3[1] = PdfNamedAction.b("회뎎\ue590朗璉\uf296뒘\uf89a\uf29c\uf29e토첢쮤슦잨\udfaa趬욮햰쮲讴\ueab6馸螺\ud9bc횾곀ﷂ\ue5c4\ufbc6귈ꋊꃌ\uf1ce\uf1d0裒\ue9d4돖냘뛚\ue3dc\uffde\udde0蟢賤諦ퟨ뛪췬듮퇰ꣲ짴菶郸韺飼틾戀氂栄眆昈攊栌愎攐㌒簔猖愘┚䀜㼞༠ഢତ稦", num);
			array3[2] = PdfNamedAction.b("\ude8cﾎ\uf490\uf092ﲔ\uf196\uf098ﺚ\uee9c뾞토톢삤쒦삨얪캬\udbae醰쎲풴얶춸튺즼횾껀귂\ue5c4ꏆꃈꛊ\ua8ccꇎꋐ뫒뫔맖\uaad8ﯚ믜냞鏠쏢釤軦藨軪샬賮黰黲藴飶韸黺鏼课⼀⌂億漆氈⬊欌明挐怒愔㜖洘氚爜㼞圠䈢䤤刦䰨堪ബ丮䄰䌲头丶\u1938伺刼Ἶ㕀⭂⁄杆ⅈ≊⩌❎㑐⁒⅔睖⭘㹚⹜ぞൠᙢᅤ\u0e66٨ժ䵬\u0e6eὰ\u1772啴ͶᅸṺ嵼\u197e\uee80\uef82\ue984\ue886ﺈ\ue28a\ue38c\ue88e놐ﲒﮔ\uf296\uea98뮚떜\uf69e잠莢쒤즦킨芪趬캮솰쎲\ud9b4캶馸쾺튼龾뗀ꯂꃄ\ue7c6믈껊ꃌ껎룐뷒볔맖뻘ﯚ꿜뫞鋠賢觤鋦鷨苪苬臮苰폲鳴駶\ud9f8鿺飼鳾猀昂搄理怈攊樌⼎縐愒焔爖欘㔚㴜嘞䜠\u0322䤤䈦娨堪ബ央倰弲䀴制䨸\u1b3a䤼圾\u2040ⵂ敄㍆ⅈ⹊浌ⅎ\u2450㹒㝔㉖⭘筚㉜㥞䅠ݢdѦ٨٪ᵬnɰ\u1a72ŴṶᙸᕺ嵼\u137e\ue480\uf582\ue084\ueb86愈ꮊ\uec8cﶎ\uf490뎒\ue694\ue796ﲘ\uf89a\uf49c咽좠욢솤讦覨\udfaa얬쪮\udfb0鎲솴\udfb6\udcb8鮺톼\udebe닀럂\ue5c4돆뻈\ua4ca\uedcc많냐뿒ꃔ닖\uaad8ﯚ볜귞蓠쏢郤铦賨迪췬觮黰臲헴菶釸黺\uddfc跾搀渂搄渆月戊挌栎ㄐ愒瀔搖瘘眚栜欞䠠䰢䬤否ܨ", num);
			array2[num2] = array3;
			EntropyCoder.ᜀ = array;
		}

		// Token: 0x04004C61 RID: 19553
		public const char OPT_PREFIX = 'C';

		// Token: 0x04004C62 RID: 19554
		private static readonly string[][] ᜀ;

		// Token: 0x04004C63 RID: 19555
		private byte \u2609\u008C\u00B0\u00AD;

		// Token: 0x04004C64 RID: 19556
		private byte \u2460\u00AF\u0083\u009A;

		// Token: 0x04004C65 RID: 19557
		private int[] \u2609\u009F\u0099\u009B;

		// Token: 0x04004C66 RID: 19558
		protected internal CBlkQuantDataSrcEnc src;
	}
}
