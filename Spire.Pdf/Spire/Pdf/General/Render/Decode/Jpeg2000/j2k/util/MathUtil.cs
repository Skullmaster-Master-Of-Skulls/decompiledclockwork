using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util
{
	// Token: 0x02000CF4 RID: 3316
	public class MathUtil
	{
		// Token: 0x060064A2 RID: 25762 RVA: 0x00502D30 File Offset: 0x00501D30
		public static int log2(int x)
		{
			int num = 17;
			int num2 = 5;
			for (;;)
			{
				int num3;
				int num4;
				switch (num2)
				{
				case 0:
					goto IL_003D;
				case 1:
					goto IL_0086;
				case 2:
					goto IL_0086;
				case 3:
					if (num3 <= 0)
					{
						num2 = 4;
						continue;
					}
					num3 >>= 1;
					num4++;
					num2 = 2;
					continue;
				case 4:
					return num4;
				}
				goto IL_0031;
				IL_0035:
				num2 = 0;
				continue;
				IL_0031:
				if (x <= 0)
				{
					goto IL_0035;
				}
				num3 = x;
				num4 = -1;
				num2 = 1;
				continue;
				IL_0086:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0035;
				default:
					if (false)
					{
					}
					num2 = 3;
					break;
				}
			}
			IL_003D:
			if (true)
			{
			}
			throw new ArgumentException(x + PdfNamedAction.b("꾎궐꺒떔Ꞗ", num));
		}

		// Token: 0x060064A3 RID: 25763 RVA: 0x00502E08 File Offset: 0x00501E08
		public static int lcm(int x1, int x2)
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				int num2 = 0;
				int num3;
				int num4;
				for (;;)
				{
					switch (num2)
					{
					case 1:
					{
						int num5;
						if (num3 * num4 % num5 == 0)
						{
							num2 = 9;
							continue;
						}
						if (true)
						{
						}
						num4++;
						num2 = 4;
						continue;
					}
					case 2:
					{
						num3 = x1;
						int num5 = x2;
						num2 = 3;
						continue;
					}
					case 3:
						goto IL_0148;
					case 4:
						goto IL_00FE;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0148;
						default:
						{
							if (false)
							{
							}
							int num5;
							if (num4 > num5)
							{
								num2 = 10;
								continue;
							}
							num2 = 1;
							continue;
						}
						}
						break;
					case 6:
					{
						if (x1 > x2)
						{
							num2 = 2;
							continue;
						}
						num3 = x2;
						int num5 = x1;
						num2 = 11;
						continue;
					}
					case 7:
						goto IL_00FE;
					case 8:
						goto IL_00D8;
					case 9:
						goto IL_00F9;
					case 10:
						goto IL_0136;
					case 11:
						goto IL_0074;
					case 12:
						num2 = 13;
						continue;
					case 13:
						if (x2 <= 0)
						{
							num2 = 8;
							continue;
						}
						num2 = 6;
						continue;
					}
					if (x1 > 0)
					{
						num2 = 12;
						continue;
					}
					break;
					IL_0074:
					num4 = 1;
					num2 = 7;
					continue;
					IL_0148:
					goto IL_0074;
					IL_00FE:
					num2 = 5;
				}
				IL_008B:
				throw new ArgumentException(PdfNamedAction.b("쮇\ueb89\ue28b\ue08dﾏ\ue691뒓\uf595\uf797\uf799\uec9b\ueb9d풟잡蒣튥삧쾩貫슭햯펱잳습颷\ud9b9펻펽궿귁\uaac3\ue6c5ꗇ뿉ꃋ뫍맏ꋑ룓돕\uf8d7뗙뫛ﻝ铟闡诣웥蛧鿩臫賭闯胱蟳훵釷鳹\udcfb釽滿朁⠃★椇縉Ⰻ戍甏猑朓戕㐗猙漛㸝丟䜡䌣䜥尧䌩娫䬭ḯ", num));
				IL_00D8:
				goto IL_008B;
				IL_00F9:
				return num4 * num3;
				IL_0136:
				throw new ApplicationException(string.Concat(new object[]
				{
					PdfNamedAction.b("쮇\ueb89\ue28b\ue08dﾏ\ue691뒓\uf095\uf197\uf499\uf89b뺝풟쪡솣蚥쒧쾩춫\uddad쒯銱ힳ\ud9b5햷ힹ펻킽\ue0bf꿁뇃\uaac5볇ꏉ볋ꋍ뗏\uf2d1믓냕\uf8d7듙\ua9db돝苟蟡難闥죧", num),
					x1,
					PdfNamedAction.b("ꢇ\ueb89\ue28b\uea8d낏", num),
					x2
				}));
			}
			}
		}

		// Token: 0x060064A4 RID: 25764 RVA: 0x00502FDC File Offset: 0x00501FDC
		public static int lcm(int[] x)
		{
			int num = 4;
			int num2 = 7;
			for (;;)
			{
				int num3;
				int num4;
				switch (num2)
				{
				case 0:
					goto IL_0081;
				case 1:
					return num3;
				case 2:
					goto IL_00FC;
				case 3:
					goto IL_0047;
				case 4:
					if (x[num4] <= 0)
					{
						num2 = 0;
						continue;
					}
					num3 = MathUtil.lcm(num3, x[num4]);
					num4--;
					num2 = 5;
					continue;
				case 5:
					goto IL_0097;
				case 6:
					if (num4 < 0)
					{
						num2 = 1;
						continue;
					}
					num2 = 4;
					continue;
				}
				if (x.Length < 2)
				{
					num2 = 3;
					continue;
				}
				num3 = MathUtil.lcm(x[x.Length - 1], x[x.Length - 2]);
				num4 = x.Length - 3;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num2 = 2;
					continue;
				}
				IL_0097:
				num2 = 6;
				continue;
				IL_00FC:
				goto IL_0097;
			}
			IL_0047:
			throw new ApplicationException(PdfNamedAction.b("욁\ueb83ꚅ\ue687\ue589\uf88b꺍\ue58f\ue191\uf193뚕\uec97\uf299\uf59b\ued9d肟쾡솣튥삧얩좫躭\ud9af풱钳습킷\udfb9캻\udbbd\ue0bfꏁ뛃ꏅ\ue8c7ꛉ꧋뷍ꏏ\uf2d1ꃓ뻕맗듙ﳛꫝ韟跡쓣裥鷧蟩軫语苯臱\udaf3", num));
			IL_0081:
			throw new ArgumentException(PdfNamedAction.b("솁\ue583\ue885\ue687\ue589\uf88b꺍\uf38f\ufd91煉\ue695\ued97\uee99鍊뺝풟쪡솣蚥쒧쾩춫\uddad쒯銱ힳ\ud9b5햷ힹ펻킽\ue0bf꿁뇃\uaac5볇ꏉ볋ꋍ뗏\uf2d1믓냕\uf8d7꧙맛\ua8dd藟郡藣諥죧蓩駫菭鋯韱蛳藵\ud8f7跹铻鯽狿朁␃椅昇漉\u200b⸍焏昑㐓稕紗笙漛樝ట䬡圣إ䘧伩䬫伭䐯嬱䈳匵ᘷ", num));
		}

		// Token: 0x060064A5 RID: 25765 RVA: 0x005030FC File Offset: 0x005020FC
		public static int gcd(int x1, int x2)
		{
			int num = 2;
			switch (0)
			{
			default:
			{
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0131;
					case 1:
						goto IL_00E4;
					case 2:
						goto IL_007D;
					case 4:
					{
						int num3;
						if (num3 == 0)
						{
							num2 = 8;
							continue;
						}
						int num4 = num3;
						num2 = 9;
						continue;
					}
					case 5:
					{
						if (true)
						{
						}
						if (x1 > x2)
						{
							num2 = 12;
							continue;
						}
						int num5 = x2;
						int num3 = x1;
						num2 = 2;
						continue;
					}
					case 6:
						if (x2 < 0)
						{
							num2 = 1;
							continue;
						}
						num2 = 5;
						continue;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0131;
						default:
						{
							if (false)
							{
							}
							int num4;
							if (num4 == 0)
							{
								num2 = 13;
								continue;
							}
							int num5;
							int num6 = num5 % num4;
							num5 = num4;
							num4 = num6;
							num2 = 11;
							continue;
						}
						}
						break;
					case 8:
						return 0;
					case 9:
						goto IL_00E8;
					case 10:
						num2 = 6;
						continue;
					case 11:
						goto IL_00E8;
					case 12:
					{
						int num5 = x1;
						int num3 = x2;
						num2 = 0;
						continue;
					}
					case 13:
					{
						int num5;
						return num5;
					}
					}
					if (x1 >= 0)
					{
						num2 = 10;
						continue;
					}
					goto IL_0094;
					IL_007D:
					num2 = 4;
					continue;
					IL_0131:
					goto IL_007D;
					IL_00E8:
					num2 = 7;
				}
				return 0;
				IL_0094:
				throw new ArgumentException(PdfNamedAction.b("썿\ue381\uea83\ue885\ue787ﺉ겋\ued8dﾏﾑ\ue493\ue395\uec97ﾙ벛\uea9d좟잡蒣\ue1a5\ueba7\ueea9貫잭횯銱\udbb3\ud8b5\uddb7骹햻킽뒿ꟁꏃꏅ뫇\ueac9ꗋ뷍\uf0cf병뇓뇕맗껙뗛\ua8dd藟쳡", num));
				IL_00E4:
				goto IL_0094;
			}
			}
		}

		// Token: 0x060064A6 RID: 25766 RVA: 0x0050327C File Offset: 0x0050227C
		public static int gcd(int[] x)
		{
			int num = 1;
			int num2 = 4;
			for (;;)
			{
				int num3;
				int num4;
				switch (num2)
				{
				case 0:
					goto IL_00A3;
				case 1:
					goto IL_00B9;
				case 2:
					return num3;
				case 3:
					if (x[num4] < 0)
					{
						num2 = 0;
						continue;
					}
					num3 = MathUtil.gcd(num3, x[num4]);
					num4--;
					num2 = 5;
					continue;
				case 5:
					goto IL_00B9;
				case 6:
					goto IL_004A;
				case 7:
					if (num4 >= 0)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
					}
					num2 = 2;
					continue;
				}
				if (x.Length < 2)
				{
					num2 = 6;
					continue;
				}
				num3 = MathUtil.gcd(x[x.Length - 1], x[x.Length - 2]);
				num4 = x.Length - 3;
				num2 = 1;
				continue;
				IL_00B9:
				if (true)
				{
				}
				num2 = 7;
			}
			IL_004A:
			throw new ApplicationException(PdfNamedAction.b("㭾\uee80ꎂ\ueb84\ue886ﶈꮊ\uf88cﲎ\uf490뎒\ue194ﾖ\uf098\ue89a붜\uf29e쒠힢춤좦춨讪쒬즮醰잲\uddb4튶쮸\udeba鶼\udebe돀ꛂ\ue5c4ꯆ곈룊뻌\uefceꗐ믒듔맖律꿚ꫜ냞쇠跢郤諦诨軪鿬鳮\udff0", num));
			IL_00A3:
			throw new ArgumentException(PdfNamedAction.b("㱾\ue080\ued82\ueb84\ue886ﶈꮊ\uee8c\ue08eﲐ\ue392\ue094\ue396ﲘ뮚\ue99c\uf79e쒠莢즤슦좨\ud8aa\ud9ac辮튰\udcb2\ud8b4\udab6횸햺鶼튾듀꿂뇄껆마ꟊ\ua8cc\uefce뻐뗒\uf5d4ꓖ볘귚룜귞胠迢엤触鳨蛪迬諮菰胲헴胶釸黺迼髾℀氂欄戆┈⬊氌笎ㄐ缒瀔瘖樘漚ㄜ瘞删\u0322䬤䈦丨䨪夬䘮䜰嘲\u1b34", num));
		}
	}
}
