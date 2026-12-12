using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.encoder;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.analysis
{
	// Token: 0x02000D11 RID: 3345
	public abstract class ForwardWT : ImgDataAdapter, ForwWT, CBlkWTDataSrc
	{
		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x06006523 RID: 25891 RVA: 0x005076C0 File Offset: 0x005066C0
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
				return ForwardWT.ᜀ;
			}
		}

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x06006524 RID: 25892
		public abstract int CbULY { get; }

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x06006525 RID: 25893
		public abstract int CbULX { get; }

		// Token: 0x06006526 RID: 25894 RVA: 0x00507700 File Offset: 0x00506700
		protected internal ForwardWT(ImgData src)
			: base(src)
		{
		}

		// Token: 0x06006527 RID: 25895 RVA: 0x00507714 File Offset: 0x00506714
		public static ForwardWT createInstance(BlkImgDataSrc src, ParameterList pl, EncoderSpecs encSpec)
		{
			int num = 17;
			switch (0)
			{
			default:
			{
				int num4;
				int num5;
				for (;;)
				{
					pl.checkList('W', ParameterList.toNameArray(ForwardWT.ᜀ));
					int num2 = (int)encSpec.dls.getDefault();
					string text = "";
					int num3 = 3;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							if (num4 == 0)
							{
								num3 = 11;
								continue;
							}
							goto IL_01F7;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00C6;
							default:
							{
								if (false)
								{
								}
								if (num4 > 1)
								{
									num3 = 8;
									continue;
								}
								num5 = 0;
								spr\u238D.ᜁ ᜁ;
								text = ᜁ.ᜄ();
								num3 = 16;
								continue;
							}
							}
							break;
						case 2:
							num3 = 4;
							continue;
						case 3:
						{
							if (pl.getParameter(PdfNamedAction.b("\ud88e\uf290\uf192杖\uf196ﾘ", num)) == null)
							{
								num3 = 13;
								continue;
							}
							spr\u238D.ᜁ ᜁ = new spr\u238D.ᜁ(pl.getParameter(PdfNamedAction.b("\ud88e\uf290\uf192杖\uf196ﾘ", num)));
							num3 = 17;
							continue;
						}
						case 4:
							if (num5 > 1)
							{
								num3 = 6;
								continue;
							}
							num3 = 0;
							continue;
						case 5:
							goto IL_0186;
						case 6:
							goto IL_02D3;
						case 7:
							goto IL_021C;
						case 8:
							goto IL_02AF;
						case 9:
							num3 = 1;
							continue;
						case 10:
							if (num5 >= 0)
							{
								num3 = 2;
								continue;
							}
							goto IL_01E3;
						case 11:
							num3 = 14;
							continue;
						case 12:
							goto IL_01F7;
						case 13:
							goto IL_00C6;
						case 14:
							if (num5 != 0)
							{
								num3 = 12;
								continue;
							}
							goto IL_02FF;
						case 15:
							if (true)
							{
							}
							try
							{
								num4 = int.Parse(text);
								goto IL_0221;
							}
							catch (FormatException)
							{
								throw new ArgumentException(PdfNamedAction.b("춎\uf090\uf792떔\uf196\uf098\ue99a\uee9c\ueb9e膠펢쒤햦좨욪좬\udbae풰솲閴톶횸즺鶼쮾\ua9c0ꛂ\ue5c4\ue0c6\ue4c8鳊껌귎뻐뗒돔\uf0d6律듚규ꯞ裠賢诤\udde6짨", num) + text);
							}
							goto IL_01E3;
							IL_0221:
							num3 = 18;
							continue;
						case 16:
							try
							{
								num5 = int.Parse(text);
								goto IL_00CB;
							}
							catch (FormatException)
							{
								throw new ArgumentException(PdfNamedAction.b("춎\uf090\uf792떔\ue496ﲘ\uf89a\uf29c\uf19e얠莢햤욦\udba8쪪사쪮얰횲잴鞶\udfb8풺쾼龾뗀ꯂꃄ\ue7c6\ueec8\ue6ca髌곎돐볒돔뇖ﻘﯚ닜꿞闠諢諤触폨쯪", num) + text);
							}
							goto IL_02FF;
							IL_00CB:
							num3 = 10;
							continue;
						case 17:
						{
							spr\u238D.ᜁ ᜁ;
							if (ᜁ.ᜁ() != 2)
							{
								num3 = 5;
								continue;
							}
							num4 = 0;
							text = ᜁ.ᜄ();
							num3 = 15;
							continue;
						}
						case 18:
							if (num4 >= 0)
							{
								num3 = 9;
								continue;
							}
							goto IL_01AB;
						}
						break;
						IL_01F7:
						FacilityManager.getMsgLogger().printmsg(2, PdfNamedAction.b("첎ﺐ\uf792\uf094몖ﮘ\uf79a\uf29cﲞ쪠킢薤\ud7a6좨\ud9aa\ud9ac욮얰\udab2\udab4\ud9b6馸풺쾼횾ꛀꫂꯄ\ue7c6ꃈ룊\uedccꯎ룐뗒돔닖ꯘ뻚돜ꯞ쇠藢韤裦蓨쯪여\udfee\uddf0쏲\udcf4\ud9f6\ud9f8꿺闼雾爀⌂氄理⤈漊栌椎砐紒瀔猖㤘爚猜㼞欠猢怤怦न\u192aᴬἮİጲ䔴嘶䬸伺ᴼ\u0d3e慀≂⭄⍆楈♊ⱌ㙎煐ㅒご睖㝘㑚⥜罞በᙢᕤᝦ٨ᥪᥬ੮ᕰ卲\u1774\u0e76奸\u1a7aᅼ\u137eꆀ즂햄슆캈ꮊ뾌뾎ꆐꎒ떔\uf396ﲘ\uf89a\uf29cﮞ쒠톢횤覦", num));
						num3 = 7;
					}
				}
				IL_00C6:
				throw new ApplicationException(PdfNamedAction.b("횎ﺐ\ue692떔殺\uec98\ue89a\ue99c뾞튠펢삤쒦삨춪풬辮킰\uddb2閴횶쮸\udcba좼튾꓀귂뇄\ue7c6뷈\ua4ca\uedcc믎말뛒\uf5d4\uf0d6\uf4d8賚뻜뷞軠藢菤샦짨蓪鷬鯮飰鳲鯴\ud9f6\ud9f8꣺飼髾℀瘂瘄昆済渊ⴌ砎砐朒純㜖洘猚砜㼞ؠย値&न䐪崬嬮堰尲嬴", num));
				IL_0186:
				throw new ArgumentException(PdfNamedAction.b("ꢎ벐쒒\uf694\uf596\uf698ﶚﮜ뢞膠첢햤펦삨쒪쎬辮\udfb0횲킴펶쪸鮺즼좾껀\ue3c2꓄뗆껈뻊ꃌ\uaace뿐\ua7d2ꛔ淪律裚룜뫞쇠離雤蛦軨軪췬飮飰蟲鷴ퟶ跸鏺飼\udffe☀⸂瀄\u2006⤈搊紌笎砐簒笔㤖", num));
				IL_01AB:
				throw new ArgumentException(PdfNamedAction.b("욎ﾐ\ue592\uf494ﮖ\uf098ﾚ붜\uf79e캠톢첤\udda6욨얪\ud9ac캮\uddb0鎲횴\ud8b6\uddb8\udeba邼\uddbe귀곂ꛄ곆\ue9c8믊곌뷎ꗐ뫒ꇔ뻖뛘뗚\ufddc냞鏠諢苤軦蟨엪", num));
				IL_01E3:
				throw new ArgumentException(PdfNamedAction.b("욎ﾐ\ue592\uf494ﮖ\uf098ﾚ붜\ue99e쒠톢톤캦쪨쪪솬辮튰\udcb2톴튶钸\ud9ba톼킾ꋀ\ua8c2\ue5c4럆\ua8c8맊만ꛎꗐ뫒뫔맖律듚꿜뛞蛠諢诤짦", num));
				IL_021C:
				goto IL_02FF;
				IL_02AF:
				goto IL_01AB;
				IL_02D3:
				goto IL_01E3;
				IL_02FF:
				return new ForwWTFull(src, encSpec, num4, num5);
			}
			}
		}

		// Token: 0x06006528 RID: 25896
		public abstract bool isReversible(int param1, int param2);

		// Token: 0x06006529 RID: 25897
		public abstract CBlkWTData getNextInternCodeBlock(int param1, CBlkWTData param2);

		// Token: 0x0600652A RID: 25898
		public abstract int getFixedPoint(int param1);

		// Token: 0x0600652B RID: 25899
		public abstract AnWTFilter[] getHorAnWaveletFilters(int param1, int param2);

		// Token: 0x0600652C RID: 25900
		public abstract AnWTFilter[] getVertAnWaveletFilters(int param1, int param2);

		// Token: 0x0600652D RID: 25901
		public abstract SubbandAn getAnSubbandTree(int param1, int param2);

		// Token: 0x0600652E RID: 25902
		public abstract int getDecompLevels(int param1, int param2);

		// Token: 0x0600652F RID: 25903
		public abstract CBlkWTData getNextCodeBlock(int param1, CBlkWTData param2);

		// Token: 0x06006530 RID: 25904
		public abstract int getImplementationType(int param1);

		// Token: 0x06006531 RID: 25905
		public abstract int getDataType(int param1, int param2);

		// Token: 0x06006532 RID: 25906
		public abstract int getDecomp(int param1, int param2);

		// Token: 0x06006533 RID: 25907 RVA: 0x00507A48 File Offset: 0x00506A48
		// Note: this type is marked as 'beforefieldinit'.
		static ForwardWT()
		{
			int num = 0;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			ForwardWT.ᜀ = new string[][]
			{
				new string[]
				{
					PdfNamedAction.b("⥽\uec7f\ue781\uf283", num),
					PdfNamedAction.b("䉽\uee7f\uf781\ue983\ue485\ued87\uf889겋\ue18d\uf68f늑\uf093\uf395ﮗ\uf599\uf19b\uee9d쾟톡춣튥솧얩슫躭\udcafힱ슳펵풷즹芻", num),
					PdfNamedAction.b("\u2d7d\uf07f\ue781\ue783\uef85\uee87\ue389\ue98bﶍ낏\ue691ﲓ\uf395뢗\uf499\ue99b\uf39d슟잡횣蚥잧첩貫\ud9ad톯쒱톳\udab5\uddb7캹鲻\udabdꖿꇁꯃꯅ룇ꗉ뿋ꟍ\ua4cf믑믓룕\uf8d7뛙맛\ua8dd藟軡韣웥鳧藩쳫迭胯英飳迵\ud8f7軹鏻\udefd瓿樁愃★愇有洋植甏㰑㐓引縗㨙Ⱋ㸝丟䴡У儥䤧尩䤫䈭唯䘱ᐳ䈵䨷嬹刻䴽☿ⵁ㙃⭅桇⍉㽋湍⁏㝑♓さ㝗⡙ㅛ㭝џ䱡䑣❥ѧ٩䱫൭Ὧάѳ\u1975ᙷόቻ\u0a7d\uf37fꊁ\ue583\ue885\uec87ꪉ\ued8b\ue28dﲏ늑\ue093ﾕ\uf497ﾙ\uef9b뺝좟쎡튣쎥袧\udea9쒫쮭邯솱햳\udbb5\uddb7骹튻쮽궿ꃁꇃ듅\ue8c7ꗉ\uaacb\ueecd듏럑럓맕뗗\uaad9돛귝觟雡跣觥蛧쫩胫语蛯韱飳藵훷", num),
					PdfNamedAction.b("䭽", num)
				},
				new string[]
				{
					PdfNamedAction.b("⥽\uf77f\uf681", num),
					PdfNamedAction.b("╽\ue67f\uf781\ue883\uea85햇", num),
					PdfNamedAction.b("\u2d7d\uf07f\ue781\ue783\uef85\uee87\ue389\ue98bﶍ낏\ue691ﲓ\uf395뢗\ued99ﶛ\ue89d얟캡솣튥袧\udea9\udeab쾭\udeaf솱튳\ud9b5쪷ힹ鲻쪽꾿\ue2c1ꛃꏅ\ue8c7뿉뿋ꯍ듏ﳑ\uf4d3蛕럗꧙꿛럝苟軡臣웥黧诩胫鯭闯틱鷳藵싷\udaf9\udbfb飽痿渁栃℅⠇∉樋笍簏縑㐓昕礗紙礛㜝ฟȡ瀣严䴧\u0a29娫伭尯䜱儳ᘵἷ尹䤻刽ⰿ敁摃㙅ⵇ㡉⩋⅍≏㽑❓癕㥗穙㉛ㅝ\u125fཡգ\u0a65䡧\u2e69㭫㩭幯", num),
					PdfNamedAction.b("\u187d\uf57f\uee81\ue883", num)
				},
				new string[]
				{
					PdfNamedAction.b("⥽\ue37f\ue081\ueb83\ue085\uee87", num),
					PdfNamedAction.b("䉽\uf87fꊁﶃ뢅", num),
					PdfNamedAction.b("㵽\uef7f\ue681\ue183ꮅ\uea87\ue689\ue38b\ued8dﮏ\ue191뒓\ue695聯\ue899\ue89b\uf79d풟쮡쮣좥袧얩쪫좭쎯ힱ삳隵톷풹鲻쪽\ua8bfꟁ\ue4c3듅귇곉꧋볍뗏병럓돕\uf8d7뷙껛럝蓟쳡쓣\ua7e5蓧蛩菫駭闯雱퓳郵韷裹\udcfb싽磿㰁␃朅昇渉Ⰻ㈍椏Ⱁ㐓眕樗缙㰛⸝\u001f䌡䨣䈥\u0827ᬩȫ\u242d縯崱䀳匵ȷᨹ栻嘽⤿ㅁ摃⥅㡇㹉╋⅍㹏牑㵓╕硗㹙㥛㡝य़ౡţɥ䡧\u0369ɫ乭㩯≱ㅳㅵ塷䡹䱻乽끿ꊁ\uf483\ue785慎ﺉ겋벍낏\uf391望\uf295뢗\uf799ﶛ\ue79d肟첡쮣튥袧좩즫躭쎯잱쒳욵ힷ좹좻\udbbd꒿\ue2c1ꛃ뿅\ue8c7ꯉꃋꋍ\uf0cf飑蓓鏕鿗龎\ueedb\ueedd탟틡쓣若跧觩菫諭闯胱蟳\ud8f5", num),
					PdfNamedAction.b("乽ꁿ늁", num)
				}
			};
		}

		// Token: 0x04004B5A RID: 19290
		private long \u25D9\u0080\u00AE\u0099;

		// Token: 0x04004B5B RID: 19291
		public const int WT_DECOMP_DYADIC = 0;

		// Token: 0x04004B5C RID: 19292
		private long \u25D9\u0095\u0083\u009C;

		// Token: 0x04004B5D RID: 19293
		public const char OPT_PREFIX = 'W';

		// Token: 0x04004B5E RID: 19294
		private static readonly string[][] ᜀ;
	}
}
