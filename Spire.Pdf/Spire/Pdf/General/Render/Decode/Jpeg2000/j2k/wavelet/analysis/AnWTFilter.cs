using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.analysis
{
	// Token: 0x02000D0A RID: 3338
	public abstract class AnWTFilter : WaveletFilter
	{
		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x060064DB RID: 25819
		public abstract int FilterType { get; }

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x060064DC RID: 25820 RVA: 0x00505ED4 File Offset: 0x00504ED4
		public static string[][] ParameterInfo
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
				return AnWTFilter.ᜀ;
			}
		}

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x060064DD RID: 25821
		public abstract int AnHighPosSupport { get; }

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x060064DE RID: 25822
		public abstract int AnLowNegSupport { get; }

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x060064DF RID: 25823
		public abstract int AnLowPosSupport { get; }

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x060064E0 RID: 25824
		public abstract bool Reversible { get; }

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x060064E1 RID: 25825
		public abstract int ImplType { get; }

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x060064E2 RID: 25826
		public abstract int SynHighNegSupport { get; }

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x060064E3 RID: 25827
		public abstract int SynHighPosSupport { get; }

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x060064E4 RID: 25828
		public abstract int AnHighNegSupport { get; }

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x060064E5 RID: 25829
		public abstract int DataType { get; }

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x060064E6 RID: 25830
		public abstract int SynLowNegSupport { get; }

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x060064E7 RID: 25831
		public abstract int SynLowPosSupport { get; }

		// Token: 0x060064E8 RID: 25832
		public abstract void analyze_lpf(object inSig, int inOff, int inLen, int inStep, object lowSig, int lowOff, int lowStep, object highSig, int highOff, int highStep);

		// Token: 0x060064E9 RID: 25833
		public abstract void analyze_hpf(object inSig, int inOff, int inLen, int inStep, object lowSig, int lowOff, int lowStep, object highSig, int highOff, int highStep);

		// Token: 0x060064EA RID: 25834
		public abstract float[] getLPSynthesisFilter();

		// Token: 0x060064EB RID: 25835
		public abstract float[] getHPSynthesisFilter();

		// Token: 0x060064EC RID: 25836 RVA: 0x00505F14 File Offset: 0x00504F14
		public virtual float[] getLPSynWaveForm(float[] in_Renamed, float[] out_Renamed)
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
			return AnWTFilter.ᜀ(in_Renamed, this.getLPSynthesisFilter(), out_Renamed);
		}

		// Token: 0x060064ED RID: 25837 RVA: 0x00505F5C File Offset: 0x00504F5C
		public virtual float[] getHPSynWaveForm(float[] in_Renamed, float[] out_Renamed)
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
			return AnWTFilter.ᜀ(in_Renamed, this.getHPSynthesisFilter(), out_Renamed);
		}

		// Token: 0x060064EE RID: 25838 RVA: 0x00505FA4 File Offset: 0x00504FA4
		private static float[] ᜀ(float[] A_0, float[] A_1, float[] A_2)
		{
			switch (0)
			{
			default:
			{
				int num = 11;
				for (;;)
				{
					int num2;
					float num3;
					int num4;
					int num5;
					int num6;
					switch (num)
					{
					case 0:
						goto IL_0134;
					case 1:
						goto IL_01C0;
					case 2:
						A_2[num2] = num3;
						num2++;
						num = 15;
						continue;
					case 3:
						if (true)
						{
						}
						A_0 = new float[] { 1f };
						num = 0;
						continue;
					case 4:
						A_2 = new float[A_0.Length * 2 + A_1.Length - 2];
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0177;
						default:
							if (false)
							{
							}
							num = 7;
							continue;
						}
						break;
					case 5:
						if (num4 > A_0.Length)
						{
							num = 9;
							continue;
						}
						goto IL_0151;
					case 6:
						if (num5 >= num4)
						{
							num = 2;
							continue;
						}
						num3 += A_0[num5] * A_1[num6];
						num5++;
						num6 += 2;
						num = 1;
						continue;
					case 7:
						goto IL_01A3;
					case 8:
						goto IL_0151;
					case 9:
						num4 = A_0.Length;
						num = 8;
						continue;
					case 10:
						goto IL_00B1;
					case 12:
						if (num5 < 0)
						{
							num = 19;
							continue;
						}
						goto IL_00B1;
					case 13:
						if (A_2 == null)
						{
							num = 4;
							continue;
						}
						goto IL_01A3;
					case 14:
						goto IL_016B;
					case 15:
						goto IL_016B;
					case 16:
						goto IL_0177;
					case 17:
						goto IL_01C0;
					case 18:
						return A_2;
					case 19:
						num5 = 0;
						num = 10;
						continue;
					}
					if (A_0 == null)
					{
						num = 3;
						continue;
					}
					goto IL_0134;
					IL_00B1:
					num4 = num2 / 2 + 1;
					num = 5;
					continue;
					IL_0134:
					num = 13;
					continue;
					IL_0151:
					num6 = 2 * num5 - num2 + A_1.Length - 1;
					num = 17;
					continue;
					IL_016B:
					num = 16;
					continue;
					IL_0177:
					int num7;
					if (num2 >= num7)
					{
						num = 18;
						continue;
					}
					num3 = 0f;
					num5 = (num2 - A_1.Length + 2) / 2;
					num = 12;
					continue;
					IL_01A3:
					num2 = 0;
					num7 = A_0.Length * 2 + A_1.Length - 2;
					num = 14;
					continue;
					IL_01C0:
					num = 6;
				}
				return A_2;
			}
			}
		}

		// Token: 0x060064EF RID: 25839
		public abstract bool isSameAsFullWT(int param1, int param2, int param3);

		// Token: 0x060064F1 RID: 25841 RVA: 0x00506220 File Offset: 0x00505220
		// Note: this type is marked as 'beforefieldinit'.
		static AnWTFilter()
		{
			int num = 10;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			string[][] array = new string[1][];
			string[][] array2 = array;
			int num2 = 0;
			string[] array3 = new string[4];
			array3[0] = PdfNamedAction.b("캇\uec89\ue58b\ue28d\ue48f\uf791\ue693\ue595", num);
			array3[1] = PdfNamedAction.b("펇뚉\uf88b\ue78dﲏ\uf791릓\uf595\uf797\uf799\uec9b\uf19d캟잡쪣튥袧쎩좫횭躯\uefb1钳誵톷\udeb9芻麽鮿\ue2c1鿃鉶볇ꏉꃋꯍ﷏뇑믓믕꣗뗙닛믝軟雡쓣迥賧鋩틫돭탯컱鷳鋵웷\udaf9틻탽\u2eff弁", num);
			array3[2] = PdfNamedAction.b("\udb87憎\ue98b\ued8d憐\uf491ﶓ\uf395\ueb97몙\ueb9b\uf69d즟송첣蚥캧쎩삫\udaad햯삱잳隵첷햹鲻쮽뎿ꟁ\ue4c3ꃅꟇ룉\ueccb뷍ꃏ럑럓뿕뻗동맛뫝샟雡跣諥跧쟩迫臭鷯英鯳飵鷷铹裻탽\u20ff䬁戃★簇戉攋納』紑搓戕焗甙爛㸝䤟儡У䠥䜧帩ఫ嬭䌯圱倳ᨵᠷ丹吻嬽怿❁⩃╅❇⹉⥋㱍灏ㅑ㱓㥕⭗㽙⽛繝ᑟ\u0a61ţ䙥\u0e67\u0369k\u1a6dᕯqݳ噵塷ᕹ\u1a7b幽\uf47f\uea81\ue183ꚅﲇ\ue389\ue08b\ueb8d붏\uf191ﮓﮕ\ue897\uf599\uf29bﮝ캟횡힣蚥즧즩쾫솭슯횱\uddb3\ud8b5\udfb7骹좻톽\ue0bf뛁곃ꏅꇇ룉\ueccb뿍ꗏ돑뫓ꋕ뇗ꃙ뷛ꫝ觟跡諣웥죧黩闫黭闯\udcf1퓳뿵黷\udaf9裻雽槿焁␃椅砇縉攋愍縏㈑紓攕㠗漙漛笝䐟มУ䜥\u0827䤩䌫䌭䀯崱娳匵嘷丹᰻䨽㈿⍁⩃㕅⹇╉㹋⍍ㅏ♑㵓㥕㙗穙㕛ⵝ䁟\u0361ᑣᙥѧ\u0369५੭偯ٱ\u1b73噵౷ቹ\u197b幽\uf47f\uea81\uf683\ue385\ued87ꪉ\uea8b\ue78d\ue28f\ue191\ue093뚕ﮗ\uf599\uf19b\uee9d쾟첡솣좥\udca7\ud9a9芫꒭貯욱\uddb3\udab5\uddb7鞹\udfbb톽궿닁ꯃ\ua8c5귇\ua4c9룋\ueecd맏뛑곓\ue8d5\ue2d7龎꿛믝藟싡菣菥蛧迩黫迭鳯틱髳駵賷鿹\uf6fb싽槿昁㨃㰅⠇ⴉ\u200b⤍』愑焓昕礗栙紛樝䔟儡У严䜧堩䔫吭弯就䀳圵吷ᨹ崻倽\u243f扁㉃⍅㩇㹉╋ⵍㅏ㹑瑓さㅗ㙙⡛㭝\u125fᅡ䡣䙥佧偩䭫乭\u036f\u1771ѳ\u1775\u0a77᭹ࡻ᭽\uf37fꊁ\ue083\ue385\ueb87\ue589\ue18bﺍﾏ\ue191ﶓ\ue295\uf197\uf599\uf29b뺝첟잡튣쎥쒧\ud9a9貫좭\ud9af\udeb1삳펵쪷즹銻麽調鋁臃臅\ue8c7\uf8c9ﳋﻍ\ue0cf\uf2d1ꓓ럕\uaad7껙ﳛ\uefdd샟跡諣諥釧쫩鿫鯭胯英鯳蓵賷觹\udcfb觽㗿稁㜃★椇搉栋⸍朏⬑氓ℕ㠗簙甛爝吟䜡嘣唥ا", num);
			array2[num2] = array3;
			AnWTFilter.ᜀ = array;
		}

		// Token: 0x04004B46 RID: 19270
		private byte \u2460\u00A4\u008F\u00A1;

		// Token: 0x04004B47 RID: 19271
		private string \u25D8\u0096\u009E\u00A7;

		// Token: 0x04004B48 RID: 19272
		private int \u25D8\u00AD\u00B0\u009D;

		// Token: 0x04004B49 RID: 19273
		public const char OPT_PREFIX = 'F';

		// Token: 0x04004B4A RID: 19274
		private long[] \u2460\u0090\u0085\u007F;

		// Token: 0x04004B4B RID: 19275
		private static readonly string[][] ᜀ;
	}
}
