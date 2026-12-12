using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.encoder;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.analysis;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.quantization.quantizer
{
	// Token: 0x02000039 RID: 57
	public abstract class Quantizer : ImgDataAdapter, CBlkQuantDataSrcEnc
	{
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001DC RID: 476 RVA: 0x0006A27C File Offset: 0x0006927C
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

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060001DD RID: 477 RVA: 0x0006A2C4 File Offset: 0x000692C4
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

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001DE RID: 478 RVA: 0x0006A30C File Offset: 0x0006930C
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
				return Quantizer.ᜀ;
			}
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0006A34C File Offset: 0x0006934C
		public Quantizer(CBlkWTDataSrc src)
			: base(src)
		{
			this.src = src;
		}

		// Token: 0x060001E0 RID: 480
		public abstract int getNumGuardBits(int t, int c);

		// Token: 0x060001E1 RID: 481
		public abstract bool isDerived(int t, int c);

		// Token: 0x060001E2 RID: 482
		protected internal abstract void calcSbParams(SubbandAn sb, int n);

		// Token: 0x060001E3 RID: 483 RVA: 0x0006A368 File Offset: 0x00069368
		public virtual SubbandAn getAnSubbandTree(int t, int c)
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
			SubbandAn anSubbandTree = this.src.getAnSubbandTree(t, c);
			this.calcSbParams(anSubbandTree, c);
			return anSubbandTree;
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x0006A3BC File Offset: 0x000693BC
		public static Quantizer createInstance(CBlkWTDataSrc src, EncoderSpecs encSpec)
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
			return new StdQuantizer(src, encSpec);
		}

		// Token: 0x060001E5 RID: 485
		public abstract int getMaxMagBits(int c);

		// Token: 0x060001E6 RID: 486
		public abstract CBlkWTData getNextInternCodeBlock(int param1, CBlkWTData param2);

		// Token: 0x060001E7 RID: 487
		public abstract CBlkWTData getNextCodeBlock(int param1, CBlkWTData param2);

		// Token: 0x060001E8 RID: 488
		public abstract bool isReversible(int param1, int param2);

		// Token: 0x060001E9 RID: 489 RVA: 0x0006A400 File Offset: 0x00069400
		// Note: this type is marked as 'beforefieldinit'.
		static Quantizer()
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
			string[][] array = new string[3][];
			string[][] array2 = array;
			int num2 = 0;
			string[] array3 = new string[4];
			array3[0] = PdfNamedAction.b("\ude8e\ue590\uea92\ue594\uf296", num);
			array3[1] = PdfNamedAction.b("풎궐\ue792ﲔﮖﲘ뚚ﺜ\uf09e철펢쪤즦첨얪\ud9ac辮\ud8b0ힲ춴覶\ue4b8鮺膼횾ꗀﷂ\ue5c4鳆\ue9c8郊\uf1cc믎룐뿒냔𥳐뫘듚냜꿞軠跢胤触鷨쯪蓬诮觰췲ꣴퟶ엸鋺駼쇾℀ⴂ⬄⤆合", num);
			array3[2] = PdfNamedAction.b("\udc8e\ue190\uf692\uf694ﺖﾘ\uf29a\uf89c\uec9e膠풢춤캦쪨쎪趬\udeae쒰튲\udbb4쎶킸솺\udcbc쮾\ua8c0곂ꯄ\ue7c6뷈닊뷌\uaace\uf1d0\ua7d2뫔\uf7d6곘\ua8da룜\uffde蟠賢韤쟦髨鯪裬賮飰闲鳴鋶鷸\udbfa觼雾洀昂⠄搆昈昊紌怎缐瘒笔挖㜘㬚䤜眞䐠\u0322䄤䈦伨䨪堬䌮䔰ጲ䄴丶䤸帺ᴼ嘾㉀捂⁄⹆㵈⍊⡌㵎煐瑒❔㉖⽘㹚⽜ⱞࡠŢ।ɦ乨䭪ɬᵮ兰呲\u1074\u0f76ॸᑺࡼᅾ\ue580\ue682\ue184ꂆꦈ\uef8a\ue88cﾎ\uf490ﶒ\uf194ﺖ\uf798ﲚ붜\uf09e쾠莢튤쾦첨\udfaa얬쪮쎰鎲\udab4얶馸햺튼쮾\ue1c0럂귄ꋆ\ue9c8\uecca\ue0ccꏎ뻐ꃒꛔ믖볘\ua8da껜\uf8de쇠賢闤鏦胨蓪菬쿮퇰髲蛴ퟶ諸诺飼鳾栀攂氄戆洈┊܌㌎攐稒礔爖㐘砚爜爞儠䰢䬤䈦䜨弪ബ䘮唰䬲\u0b34᜶\u0338\u1b3a丼娾⑀捂≄≆❈⹊㽌⹎㵐獒㭔㡖ⵘ㹚獜啞嵠\u0a62Ť奦卨䭪㹬\u1a6eŰͲ\u1a74ն൸Ṻ\u197c彾\uf080\uf682\ue484\ue986ﶈ\ue28a\uf78c\uee8e\ue590朗杖練릘\uef9a\ue49c\uef9e쒠킢薤풦\ud9a8캪캬욮ힰ\udab2횴횶춸튺튼톾\ue1c0ꋂ럄ꋆ\ue9c8\uf1ca\uedcc\ue8ceꏐ뛒ꏔ닖ꯘ\ua8da드뷞跠蛢실쟦쇨藪苬쿮胰蛲铴駶跸鋺蟼黾甀樂樄椆\u2008✊ⴌ⠎甐瘒朔縖漘縚礜㠞Ġଢ䄤䈦嬨䈪嬬䨮唰ጲ䐴䈶堸唺䤼嘾㭀≂ㅄ⹆♈╊浌㱎═㙒╔睖⩘㉚❜㩞䡠䍢Ѥ०൨䭪䩬੮॰Ͳ\u1a74ɶ\u1778ὺ\u187c᭾Ꚁ궂辄슆\uf188\uea8a\ue08cﾎ\ufd90\uf692꾔랖뒘쪚\ue99c\ue69e토욢薤햦첨\uddaa좬\uddae슰\udab2ힴ\udbb6\udcb8鮺튼춾\ue1c0\ueec2铄돆냈믊\ua8cc\uefceꗐ\ue1d2倫\ue3d6\uf4d8\ue3da\ufddc볞폠쏢韤苦鿨軪鿬鳮飰釲駴鋶\ud9f8迺쓼\udffe攀昂眄渆缈渊椌ℎ", num);
			array2[num2] = array3;
			array[1] = new string[]
			{
				PdfNamedAction.b("\ude8e\ue290\ue792\uf094\ue796", num),
				PdfNamedAction.b("풎궐\ue792ﲔﮖﲘ뚚ﺜ\uf09e철펢쪤즦첨얪\ud9ac辮\ud8b0ힲ춴覶\ue4b8鮺膼\uddbe꿀냂뛄阮\ue9c8郊\uedcc铎\uedd0\ua7d2볔믖볘\uf6da뻜냞賠鏢諤触賨藪駬쿮飰韲跴짶ꓸ\udbfa쇼鷾漀瀂瘄㤆⤈┊⌌ℎ䰐", num),
				PdfNamedAction.b("\udb8e戀朗\ue694랖\uf698\ueb9a\ue99c\uf69e캠춢薤풦\ud9a8캪캬욮ힰ\udab2킴쒶馸쾺햼\udabe\ue1c0ꇂ꓄듆곈\uebcaꏌꃎꏐ뻒듔믖냘ꇚ룜믞쇠鋢郤蛦蟨鿪蓬问郰蟲鳴飶韸\udbfa軼课搀猂┄理怈焊栌⼎㤐焒笔搖樘㈚㴜礞丠儢Ԥ匦䀨䜪䠬Ȯ到尲場䜶嘸唺堼儾㕀あ歄杆H㽊浌♎≐獒㭔㡖⭘㙚㱜㍞ࡠᥢd\u0366䥨Ὢɬ佮ၰ卲ᅴ\u0e76\u1778\u1a7aၼᙾ\ue280ꎂ\uf784\ue686\ue788\uec8a\ue88c꾎ﺐ\uf592떔Ꚗ릘\uf29a\uf39c뾞햠쮢삤螦삨욪첬좮풰鎲톴\ud8b6풸\udaba풼톾\uefc0\ue3c2釄꿆ꃈ룊\uedcc뿎냐ꇒ듔뫖볘꿚룜귞쇠諢雤쟦胨質菬胮菰雲釴ퟶ郸闺\uddfc跾搀甂怄甆稈戊漌挎琐㌒瘔砖紘爚猜砞༠\u0322焤伦䰨ପ䤬䨮地刲䀴嬶䴸\u1b3a䬼帾ⵀ㙂⁄杆⁈㡊浌桎恐籒摔敖慘籚絜睞ࡠ䵢d䥦䥨孪䍬彮䅰䑲䵴䙶䭸乺呼兾", num),
				PdfNamedAction.b("뾎뾐ꎒꖔꂖꆘꪚ꾜ꪞ", num)
			};
			array[2] = new string[]
			{
				PdfNamedAction.b("\ude8e\uf690\ue692\uf494\ue596ﶘ쒚ﾜ\uf69e햠킢", num),
				PdfNamedAction.b("풎궐\ue792ﲔﮖﲘ뚚ﺜ\uf09e철펢쪤즦첨얪\ud9ac辮\ud8b0ힲ춴覶\ue4b8鮺膼\ud8beꏀﷂ\ue5c4鳆\ue9c8郊\uf1cc믎룐뿒냔𥳐뫘듚냜꿞軠跢胤触鷨쯪蓬诮觰췲ꣴퟶ엸鳺鿼쇾℀ⴂ⬄⤆合", num),
				PdfNamedAction.b("\udb8e戀\uf692떔練\uec98\uf69aﾜ爵펠莢쪤솦覨즪쒬\udbae슰鎲살쒶\udcb8\udfba鶼\ud9be껀뇂\ue5c4ꋆ\ua8c8\ua8caꗌ\uefceꗐ뫒맔닖\uf4d8룚닜닞釠賢诤苦蟨鿪췬蛮鿰폲致鿶鳸\udbfa購諾怀洂焄渆猈渊缌⼎攐簒㔔瘖漘琚琜笞Ġ䰢匤䈦嬨䴪䄬䀮䘰ጲᴴ倶嬸ሺጼ", num),
				PdfNamedAction.b("붎", num)
			};
			Quantizer.ᜀ = array;
		}

		// Token: 0x04000239 RID: 569
		private int \u2593\u0095\u009E\u0090;

		// Token: 0x0400023A RID: 570
		private string[] \u25D9\u009Cª\u008B;

		// Token: 0x0400023B RID: 571
		private int[] \u25D8\u00A1\u009E\u0085;

		// Token: 0x0400023C RID: 572
		private float \u25D8\u00A0\u0089\u00A4;

		// Token: 0x0400023D RID: 573
		public const char OPT_PREFIX = 'Q';

		// Token: 0x0400023E RID: 574
		private static readonly string[][] ᜀ;

		// Token: 0x0400023F RID: 575
		private string \u2460\u0086\u0086\u00AF;

		// Token: 0x04000240 RID: 576
		protected internal CBlkWTDataSrc src;
	}
}
