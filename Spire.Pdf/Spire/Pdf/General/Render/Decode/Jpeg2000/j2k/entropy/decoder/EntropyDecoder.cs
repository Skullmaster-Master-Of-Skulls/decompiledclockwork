using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.quantization.dequantizer;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.synthesis;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy.decoder
{
	// Token: 0x02000D1D RID: 3357
	public abstract class EntropyDecoder : MultiResImgDataAdapter, CBlkQuantDataSrcDec
	{
		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x060065A1 RID: 26017 RVA: 0x0050E138 File Offset: 0x0050D138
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

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x060065A2 RID: 26018 RVA: 0x0050E180 File Offset: 0x0050D180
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

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x060065A3 RID: 26019 RVA: 0x0050E1C8 File Offset: 0x0050D1C8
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
				return EntropyDecoder.ᜀ;
			}
		}

		// Token: 0x060065A4 RID: 26020 RVA: 0x0050E208 File Offset: 0x0050D208
		public EntropyDecoder(CodedCBlkDataSrcDec src)
			: base(src)
		{
			this.src = src;
		}

		// Token: 0x060065A5 RID: 26021 RVA: 0x0050E224 File Offset: 0x0050D224
		public override SubbandSyn getSynSubbandTree(int t, int c)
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
			return this.src.getSynSubbandTree(t, c);
		}

		// Token: 0x060065A6 RID: 26022
		public abstract DataBlk getCodeBlock(int param1, int param2, int param3, SubbandSyn param4, DataBlk param5);

		// Token: 0x060065A7 RID: 26023
		public abstract DataBlk getInternCodeBlock(int param1, int param2, int param3, SubbandSyn param4, DataBlk param5);

		// Token: 0x060065A8 RID: 26024 RVA: 0x0050E26C File Offset: 0x0050D26C
		// Note: this type is marked as 'beforefieldinit'.
		static EntropyDecoder()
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
			EntropyDecoder.ᜀ = new string[][]
			{
				new string[]
				{
					PdfNamedAction.b("펏\ue491\uf193\ue495流ﾙ\uee9b", num),
					PdfNamedAction.b("쮏\ufd91望\uea95\uf797ﲙ瀞쎝", num),
					PdfNamedAction.b("쎏\ue291\uf193\uf595\uf197ﲙ\uf59bﮝ펟芡춣삥袧\udea9쒫쮭邯ힱ\udab3습쪷햹첻잽\ue0bfꛁꇃꗅꟇ껉꧋볍\uf0cfꇑ볓맕귗뛙룛ﻝ苟蟡쓣郥跧飩軫臭華韱퓳韵髷闹觻諽\u20ff昁愃爅洇椉砋欍琏㈑焓搕樗甙減洝ฟȡ洣䀥\u0827ഩ䌫䀭ᜯሱ唳ᘵ唷弹伻䴽ℿ╁⅃晅ⅇ㥉汋㹍≏㭑㩓≕㵗㹙籛⥝\u085fݡ\u0a63\u0365ṧཀྵṫ乭ᅯᱱ味፵\u0a77ࡹ፻౽ꁿ\ueb81\uf783ꚅ\uec87\uef89\uf88b\ueb8d\uf38f\ue691\uf193\uf295뚗", num),
					PdfNamedAction.b("ﾏﲑ", num)
				},
				new string[]
				{
					PdfNamedAction.b("펏\uf791\ue693", num),
					PdfNamedAction.b("쮏\ufd91望\uea95\uf797ﲙ瀞쎝", num),
					PdfNamedAction.b("쎏\ue291\uf193\uf595\uf197ﲙ\uf59bﮝ펟芡춣삥袧쾩\udeab\udcad\udfaf삱钳튵\uddb7캹\ud9bb\uddbd뒿ꯁꯃ\ua8c5\ue8c7막\ua4cbꇍꗏ뻑냓\uf6d5뫗뿙ﳛ껝藟郡苣觥髧蟩觫諭탯郱跳훵賷鋹駻\udefd旿氁瀃琅朇稉甋⸍琏眑眓礕簗缙減㸝䔟䰡䌣伥䘧伩ȫอ礯吱ᐳ匵䨷䠹医䰽㌿扁╃㑅ⵇ橉⡋⭍\u244f㝑㝓≕㵗㹙籛⩝\u085fݡᵣ䙥ὧ\u0369kɭ偯\u1071ᅳ噵᭷ᕹቻᵽ\ue57f\ue381\ue883\ue385\uec87ꪉ\ued8b\ue08d\uf48f늑\ue093ﺕﶗ몙\uee9bﮝ펟힡좣튥솧쒩쮫躭풯\udbb1잳습ힷ좹좻ힽ꾿곁\ue4c3뇅ꇇꛉꃋ\ueecd닏럑\uf4d3뫕뷗꧙꿛ﻝ觟迡铣觥髧黩跫胭蓯\udcf1퓳룵韷軹駻\udefd瓿樁攃爅⠇漉縋簍缏怑朓㘕笗笙爛㸝伟䰡䠣弥\u0827䠩䤫อ启圱䀳匵嬷丹夻娽怿⭁≃晅㱇≉⥋湍㕏㱑㝓㥕㱗㽙⹛繝ᑟ\u0a61գብ䡧൩५mᕯqᕳɵᵷṹ屻\u0a7d\ue87f\ue781ꒃ\ue285\ue987ﺉ\ued8b꺍憐ﲑ\uf793歹\ued97ﺙ鍊瞧肟잡횣풥잧\ud8a9貫\udcad햯솱\uddb3\udab5톷\udfb9튻\uddbdꖿ\ue2c1귃\ua8c5껇ꗉ뻋ꏍ뇏ꛑ뷓맕뛗\uf4d9", num),
					PdfNamedAction.b("ﾏﲑ", num)
				}
			};
		}

		// Token: 0x04004BAC RID: 19372
		public const char OPT_PREFIX = 'C';

		// Token: 0x04004BAD RID: 19373
		private float[] \u2593\u0099\u008D\u0081;

		// Token: 0x04004BAE RID: 19374
		private float[] \u2593\u0083\u0091\u008E;

		// Token: 0x04004BAF RID: 19375
		private string \u2460\u0080\u008B\u00AE;

		// Token: 0x04004BB0 RID: 19376
		private static readonly string[][] ᜀ;

		// Token: 0x04004BB1 RID: 19377
		private bool \u2460\u0080\u00AB\u0082;

		// Token: 0x04004BB2 RID: 19378
		protected internal CodedCBlkDataSrcDec src;
	}
}
