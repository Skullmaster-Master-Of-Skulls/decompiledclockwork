using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Parser.Biff_Records.Formula;
using Spire.Xls.Core.Spreadsheet.Collections;

namespace Spire.Xls.Core.Spreadsheet
{
	// Token: 0x02000621 RID: 1569
	public class FormulaUtil : XlsObject
	{
		// Token: 0x14000025 RID: 37
		// (add) Token: 0x06005F24 RID: 24356 RVA: 0x003B7030 File Offset: 0x003B6030
		// (remove) Token: 0x06005F25 RID: 24357 RVA: 0x003B70C4 File Offset: 0x003B60C4
		public static event EvaluateEventHandler FormulaEvaluator
		{
			add
			{
				for (;;)
				{
					EvaluateEventHandler evaluateEventHandler = FormulaUtil.ᜩ;
					if (true)
					{
					}
					int num = 2;
					for (;;)
					{
						EvaluateEventHandler evaluateEventHandler2;
						switch (num)
						{
						case 0:
							if (evaluateEventHandler == evaluateEventHandler2)
							{
								num = 1;
								continue;
							}
							goto IL_0036;
						case 1:
							goto IL_0066;
						case 2:
							goto IL_0036;
						}
						break;
						IL_0036:
						evaluateEventHandler2 = evaluateEventHandler;
						EvaluateEventHandler evaluateEventHandler3 = (EvaluateEventHandler)Delegate.Combine(evaluateEventHandler2, value);
						evaluateEventHandler = Interlocked.CompareExchange<EvaluateEventHandler>(ref FormulaUtil.ᜩ, evaluateEventHandler3, evaluateEventHandler2);
						num = 0;
					}
				}
				IL_0066:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					break;
				}
			}
			remove
			{
				for (;;)
				{
					EvaluateEventHandler evaluateEventHandler = FormulaUtil.ᜩ;
					if (true)
					{
					}
					int num = 1;
					for (;;)
					{
						EvaluateEventHandler evaluateEventHandler2;
						switch (num)
						{
						case 0:
							goto IL_0066;
						case 1:
							goto IL_0036;
						case 2:
							if (evaluateEventHandler == evaluateEventHandler2)
							{
								num = 0;
								continue;
							}
							goto IL_0036;
						}
						break;
						IL_0036:
						evaluateEventHandler2 = evaluateEventHandler;
						EvaluateEventHandler evaluateEventHandler3 = (EvaluateEventHandler)Delegate.Remove(evaluateEventHandler2, value);
						evaluateEventHandler = Interlocked.CompareExchange<EvaluateEventHandler>(ref FormulaUtil.ᜩ, evaluateEventHandler3, evaluateEventHandler2);
						num = 2;
					}
				}
				IL_0066:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					break;
				}
			}
		}

		// Token: 0x06005F26 RID: 24358 RVA: 0x003B7158 File Offset: 0x003B6158
		static FormulaUtil()
		{
			int num = 8;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			FormulaUtil.\u1712 = RegexOptions.Compiled;
			FormulaUtil.\u1713 = new int[][][]
			{
				new int[][]
				{
					new int[] { 1, 1, 1 },
					new int[] { 2, 3, 3 },
					new int[] { 3, 3, 3 }
				},
				new int[][]
				{
					new int[] { 2, 2, 3 },
					new int[] { 2, 2, 3 },
					new int[] { 2, 2, 3 }
				},
				new int[][]
				{
					new int[] { 3, 3, 3 },
					new int[] { 3, 3, 3 },
					new int[] { 3, 3, 3 }
				},
				new int[][]
				{
					new int[] { 2, 2, 1 },
					new int[] { 2, 2, 3 },
					new int[] { 2, 2, 3 }
				}
			};
			FormulaUtil.OpenBrackets = new char[] { '{', '(', '"', '\'', '[' };
			FormulaUtil.CloseBrackets = new char[] { '}', ')', '"', '\'', ']' };
			FormulaUtil.StringBrackets = new char[] { '"' };
			FormulaUtil.UnaryOperations = new string[]
			{
				RecordTableEnumerator.b("\u1b3d", num),
				RecordTableEnumerator.b("ᘽ", num),
				RecordTableEnumerator.b("ᔽ", num),
				RecordTableEnumerator.b("ጽ", num)
			};
			FormulaUtil.PlusMinusArray = new string[]
			{
				RecordTableEnumerator.b("ᔽ", num),
				RecordTableEnumerator.b("ጽ", num)
			};
			FormulaUtil.\u1714 = FormulaUtil.ᜀ(FormulaUtil.PlusMinusArray);
			FormulaUtil.FunctionIdToAlias = new Dictionary<ExcelFunction, string>(356);
			FormulaUtil.FunctionIdToParamCount = new Dictionary<ExcelFunction, int>(356);
			FormulaUtil.FunctionAliasToId = new Dictionary<string, ExcelFunction>();
			FormulaUtil.\u1715 = new Dictionary<ExcelFunction, Dictionary<Type, sprᨳ>>(356);
			FormulaUtil.ErrorNameToConstructor = new Dictionary<string, ConstructorInfo>(7);
			FormulaUtil.\u1716 = new Dictionary<int, string>(7);
			FormulaUtil.\u1717 = new Dictionary<string, int>(7);
			FormulaUtil.\u1718 = new Dictionary<FormulaToken, FormulaUtil.ᜀ>(25);
			FormulaUtil.\u1719 = new Dictionary<FormulaToken, Ptg>();
			FormulaUtil.CellRegex = new Regex(RecordTableEnumerator.b("ᘽ缿繁\u0743⥅⑇㽉⅋⁍慏汑ན\u0a55籗ݙ捛՝⅟佡㹣㭥፧孩䁫嵭൯孱屳䥵䑷⡹፻ॽ녿벁\udf83\uda85겇힉뎋튍\uf48f릑붓", num), FormulaUtil.\u1712);
			FormulaUtil.CellR1C1Regex = new Regex(RecordTableEnumerator.b("ᘽ缿繁ᙃ⥅㽇等牋ᱍ\u0b4f๑ན\u0b55杗ř[獝㵟嵡㽣噥䕧卩ㅫ䑭⭯\u2e71⥳\u2b75䝷卹呻䅽뱿솁\ueb83\uea85ﶇ\ue789\ue28b뾍꺏톑쾓쪕쎗잙ꎛ얝ﲟ辡\uf8a3趥\uf5a7閩\uf7ab麭鶯讱\ue9b3鲵\ue3b7\ue6b9\ue1bb\ue3bd\uffbf\uebc1", num), FormulaUtil.\u1712);
			FormulaUtil.CellRangeRegex = new Regex(RecordTableEnumerator.b("ᘽ缿繁\u0743⥅⑇㽉⅋⁍慏汑ན\u0a55籗ݙ捛՝⅟佡㹣ݥ䕧\u1069ㅫᕭ䅯幱䝳୵具剹䍻䉽퉿\ued81\uf383랅뚇톉킋ꪍ춏궑좓\uf295뎗뎙ꚛ뚝龟麡\ue7a3즥쒧\udfa9솫삭芯貱\uefb3\ueab5鲷\ue7b9莻\ue5bd膿\uefc1黃Ʂ\ue5c7냉釋뗍\ue1cfﻑ\ue7d3ꯕ\uf1d7\uf2d9\ue3db\ue2dd닟跡鏣퓥훧뇩냫쫭귯췱ꣳ鋵폷폹", num), FormulaUtil.\u1712);
			FormulaUtil.FullRowRangeRegex = new Regex(RecordTableEnumerator.b("ᘽ缿繁ᙃ⥅㽇等牋ᕍ\u0c4f癑\u0953楕ї㹙睛睝婟䩡季婥㩧թ\u1b6b屭乯⥱⡳創╷䕹⁻\u1a7dꭿꮁ", num), FormulaUtil.\u1712);
			FormulaUtil.FullColumnRangeRegex = new Regex(RecordTableEnumerator.b("ᘽ缿繁\u0743⥅⑇㽉⅋⁍慏汑ན\u0a55籗ݙ捛՝⅟佡㹣ݥ䕧\u1069ㅫᕭ䅯幱䝳୵具䁹呻䅽뱿솁\ueb83\uea85ﶇ\ue789\ue28b벍꺏즑좓늕얗ꖙ잛\udf9d趟\uf8a1얣讥튧\uf7a9\ud7ab龭鲯膱즳龵", num), FormulaUtil.\u1712);
			FormulaUtil.Full3DRowRangeRegex = new Regex(RecordTableEnumerator.b("ᘽ缿繁ᝃ⹅ⵇ⽉㡋Mㅏ㽑ㅓ桕\u0357љś՝婟㹡䭣奥㕧䁩䕫㕭Ɐ危⥳幵䝷䙹\u2e7bᅽ\uf77f뎁몃\udd85풇꺉톋튍\uf48f릑붓겕낗ꖙꂛ첝쾟햡隣颥\uf3a7\uf6a9被\uf3ad\uecaf횱龳龵", num), FormulaUtil.\u1712);
			FormulaUtil.Full3DColumnRangeRegex = new Regex(RecordTableEnumerator.b("ᘽ缿繁ᝃ⹅ⵇ⽉㡋Mㅏ㽑ㅓ桕\u0357љś՝婟㹡䭣奥㕧䁩䕫㕭Ɐ危⥳幵䝷䙹㽻ᅽ\uec7f\uf781\ue983\ue885릇뒉힋튍뒏쾑쾓힕떗삙ﶛ뎝\uda9fﾡ\udfa3鞥蒧馩톫螭誯骱讳誵\ufbb7햹킻쮽궿곁\uf6c3\uf8c5鏇雉\ue8cb鏍诏鏑陸賕맗\uf7d9ꛛ菝鯟폡죣헥闧쏩", num), FormulaUtil.\u1712);
			FormulaUtil.CellRangeR1C1Regex = new Regex(RecordTableEnumerator.b("ᘽ缿繁ᙃ⥅㽇等牋ᱍ\u0b4f๑ན\u0b55杗ř[獝㵟嵡㽣噥䕧卩ㅫ䑭⭯\u2e71⥳\u2b75䝷卹呻䅽뱿솁\ueb83\uea85ﶇ\ue789\ue28b뾍꺏톑쾓쪕쎗잙ꎛ얝ﲟ辡念馥\uf3a7骩膫鞭\uedaf颱\uefb3\ueab5\ue5b7\ue7b9莻鞽謹\ueac1\ufbc3鉶髇ꗉ믋ﳍ\ueecf胑迓諕菗蟙\ue3db藝볟쿡맣\ud9e5돧\udae9쇫ퟭ귯\ud8f1꿳\uaaf5ꗷꟹ쏻\ud7fd⣿㴁㠃䔅朇昉礋挍縏‑⨓唕䌗䘙䜛䌝\u1f1f礡砣ଥ甧ᔩ眫ḭᴯ\u0b31椳\u1c35挷昹愻挽缿歁", num), FormulaUtil.\u1712);
			FormulaUtil.CellRangeR1C1ShortRegex = new Regex(RecordTableEnumerator.b("攽ሿ㹁\u0743ᭅፇᙉᝋፍ潏\u0951ࡓ筕\u0557教ݛɝ䵟剡䥣彥㕧䁩㝫㉭ⵯ⽱䭳", num), FormulaUtil.\u1712);
			FormulaUtil.CellRangeR1C13DShortRegex = new Regex(RecordTableEnumerator.b("ᘽ缿繁ᝃ⹅ⵇ⽉㡋Mㅏ㽑ㅓ桕\u0357љś՝婟㹡䭣奥㕧䁩䕫㕭Ɐ危⥳\u2d75⩷ٹ㽻⍽\udb7f\ude81\udf83\udb85랇톉킋ꎍ춏궑쾓ꚕ떗ꎙ솛뒝ﮟﺡ念ﮥ鞧", num), FormulaUtil.\u1712);
			FormulaUtil.Cell3DRegex = new Regex(RecordTableEnumerator.b("ᘽ缿繁ᝃ⹅ⵇ⽉㡋Mㅏ㽑ㅓ桕\u0357љś՝婟㹡䭣奥㕧䁩䕫㕭Ɐ危⥳幵䝷䙹㽻ᅽ\uec7f\uf781\ue983\ue885릇뒉힋튍뒏쾑ꮓ축\ud997랙욛ﾝ趟\ud8a1念\udda5馧蚩龫펭馯骱讳誵\ueab7햹쮻辽ﺿ駁飃\ue2c5闇\uf5c9郋\uaacd\ufbcf\ufbd1", num), FormulaUtil.\u1712);
			FormulaUtil.CellR1C13DRegex = new Regex(RecordTableEnumerator.b("ᘽ缿繁ᝃ⹅ⵇ⽉㡋Mㅏ㽑ㅓ桕\u0357љś՝婟㹡䭣奥㕧䁩䕫㕭Ɐ危⥳幵䝷䙹\u2e7bᅽ\uf77f뎁몃풅펇횉힋펍꾏즑좓뮕얗ꖙ잛꺝趟鮡念貥\uf3a7\uf6a9\uf1ab\uf3ad辯鮱鲳覵蒷惡펻튽떿꿁\uaac3\uf7c5\uf6c7觉韋鋍诏近\uebd3跕蓗\uf7d9臛\ue1dd믟틡짣\udfe5뗧샩럫닭귯꿱쯳\udff5", num), FormulaUtil.\u1712);
			FormulaUtil.CellRange3DRegex = new Regex(RecordTableEnumerator.b("ᘽ缿繁ᝃ⹅ⵇ⽉㡋Mㅏ㽑ㅓ桕\u0357љś՝婟㹡䭣奥㕧䁩䕫㕭Ɐ危⥳幵䝷䙹㽻ᅽ\uec7f\uf781\ue983\ue885릇뒉힋튍뒏쾑ꮓ축\ud997랙욛ﾝ趟\ud8a1念\udda5馧蚩龫펭馯骱讳誵\ueab7햹쮻辽ﺿ駁飃\ue2c5闇\uf5c9郋\uaacd\ufbcf\ufbd1\ueed3ﻕ\ue7d7\ue6d9鿛뇝賟韡解裥\udae7퓩럫닭퓯꿱쯳귵맷ퟹ\ua6fb鿽\u2dff码夃紅㤇☉㼋猍㤏㨑⬓⨕䨗甙欛Ⱍḟ礡砣ȥ甧ᔩ瀫䨭ᬯᬱ", num), FormulaUtil.\u1712);
			FormulaUtil.CellRange3DRegex2 = new Regex(RecordTableEnumerator.b("ᘽ缿繁ᝃ⹅ⵇ⽉㡋Mㅏ㽑ㅓ桕\u0357љś՝婟㹡䭣奥㕧䁩䕫㕭Ɐ危⥳幵䝷䙹㽻ᅽ\uec7f\uf781\ue983\ue885릇뒉힋튍뒏쾑ꮓ축\ud997랙욛ﾝ趟\ud8a1念\udda5馧蚩龫펭馯骱讳誵\ueab7햹쮻辽ﺿ駁飃\ue2c5闇\uf5c9郋\uaacd\ufbcf\ufbd1\ueed3ﻕ\ue7d7\ue6d9进뛝藟蟡郣\ua8e5觧蟩觫\udced컯꧱ꫳ꯵ꏷ샹ꃻ퇽㿿弁⸃⼅匇嘉ⴋ匍㠏ⴑ⠓唕眗瘙椛猝丟အᨣ紥琧ษ焫ᄭ欯猱\u1933氵夷\u1739䘻挽㬿獁桃畅㕇捉摋煍汏Q㭓⅕橗摙ݛɝ䑟㽡季㩥౧䅩䕫", num), FormulaUtil.\u1712);
			FormulaUtil.CellRangeR1C13DRegex = new Regex(RecordTableEnumerator.b("ᘽ缿繁ᝃ⹅ⵇ⽉㡋Mㅏ㽑ㅓ桕\u0357љś՝婟㹡䭣奥㕧䁩䕫㕭Ɐ危⥳幵䝷䙹\u2e7bᅽ\uf77f뎁몃\udd85\uda87힉뎋햍첏즑즓ꦕ쎗욙놛쎝龟說钣讥醧\uf7a9蚫\uf5ad\uecaf\uefb1\ue9b3覵醷銹莻芽莿귁\ua8c3독ꗇ\ua4c9\ufdcb\uf0cd诏金觓\ue9d5菗蛙蟛菝\udfdf맡룣쯥뗧헩럫\udeed\uddef쯱꧳\udcf5ꏷ\ua6f9ꇻꏽ㿿⬁㸃⸅㜇㘉帋愍朏‑⨓䴕䨗䜙⌛䔝簟礡礣\u1925猧瘩ī猭༯椱г\u1b35ķ朹ᘻ攽᰿ὁ\u1943祅慇扉獋牍ፏ㵑㡓⍕㕗㑙湛恝㭟Ⅱ㥣奥㍧㙩㝫㍭佯⥱⡳孵╷䕹❻乽굿뮁\ud983겅펇횉톋펍꾏뮑", num), FormulaUtil.\u1712);
			FormulaUtil.CellRangeR1C13DRegex2 = new Regex(RecordTableEnumerator.b("ᘽ缿繁ᝃ⹅ⵇ⽉㡋Mㅏ㽑ㅓ桕\u0357љś՝婟㹡䭣奥㕧䁩䕫㕭Ɐ危⥳幵䝷䙹\u2e7bᅽ\uf77f뎁몃\udd85\uda87힉뎋햍첏즑즓ꦕ쎗욙놛쎝龟說钣讥醧\uf7a9蚫\uf5ad\uecaf\uefb1\ue9b3覵醷銹莻芽莿귁\ua8c3독ꗇ\ua4c9\ufdcb\uf0cd诏金觓\ue9d5菗蛙蟛菝\udfdf맡룣쯥뗧헩럫\udeed\uddef쯱꧳\udcf5ꏷ\ua6f9ꇻꏽ㿿⬁㸃⸅㜇㘉弋昍甏眑怓堕礗眙礛Ⱍḟ礡稣笥猧ဩ瀫ĭ༯漱ḳἵ挷昹ᴻ挽栿絁硃ᑅ❇㵉繋灍\u0b4fQ\u0953楕\u0357\u0659ݛ\u035d彟㥡㡣䭥㕧啩㝫幭嵯䭱⥳屵⍷♹ⅻ⍽뽿ꮁ것릅뒇즉\ue38b\ue28d\ue58fﾑ望꒕ꚗ솙\udf9b쎝龟說\uf8a3ﶥ\uf5a7閩\uf7ab\uf2ad鶯\uefb1讳\uedb5袷鞹薻\ue3bd\ueabf駁飃鯅闇\uf5c9\ue5cb", num), FormulaUtil.\u1712);
			FormulaUtil.\u171A = new Regex(RecordTableEnumerator.b("ᘽ朿絁浃湅睇癉\u1c4b⽍\u244f㩑橓ൕ\u0657絙ś՝㹟㹡㽣㭥䍧㙩に䝭佯婱䭳䩵㩷ᕹ፻ᕽ칿\ue381\ue983\ue385뚇톉튋튍춏쾑뾓쪕얗뎙ꎛ뚝龟麡\uf7a3캥춧쾩\ud8ab\ue0ad톯\udfb1톳袵\ue3b7\ue4b9\ue1bb\ue5bd謹黁\uebc3暈闇\ue0c9\ue5cb鋍\ue1cf\uf3d1ﳓ\ue9d5\ue4d7裙뷛냝蟟蟡ꫣ蟥藧迩틫뗭껯꿱꿳쳵ꓷ헹쏻ꏽ⫿⬁", num), FormulaUtil.\u1712);
			FormulaUtil.\u171B = new ExcelFunction[]
			{
				ExcelFunction.CELL,
				ExcelFunction.INFO,
				ExcelFunction.NOW,
				ExcelFunction.TODAY
			};
			FormulaUtil.\u171C = new FormulaToken[]
			{
				FormulaToken.tNameX1,
				FormulaToken.tNameX2,
				FormulaToken.tNameX3
			};
			FormulaUtil.\u171D = new FormulaToken[]
			{
				FormulaToken.tName1,
				FormulaToken.tName2,
				FormulaToken.tName3
			};
			FormulaUtil.\u171E = new ExcelFunction[]
			{
				ExcelFunction.HEX2BIN,
				ExcelFunction.HEX2DEC,
				ExcelFunction.HEX2OCT,
				ExcelFunction.COUNTIFS,
				ExcelFunction.BIN2DEC,
				ExcelFunction.BIN2HEX,
				ExcelFunction.BIN2OCT,
				ExcelFunction.DEC2BIN,
				ExcelFunction.DEC2HEX,
				ExcelFunction.DEC2OCT,
				ExcelFunction.OCT2BIN,
				ExcelFunction.OCT2DEC,
				ExcelFunction.OCT2HEX,
				ExcelFunction.ODDFPRICE,
				ExcelFunction.ODDFYIELD,
				ExcelFunction.ODDLPRICE,
				ExcelFunction.ODDLYIELD,
				ExcelFunction.ISODD,
				ExcelFunction.ISEVEN,
				ExcelFunction.LCM,
				ExcelFunction.GCD,
				ExcelFunction.SUMIFS,
				ExcelFunction.AVERAGEIF,
				ExcelFunction.AVERAGEIFS,
				ExcelFunction.CONVERT,
				ExcelFunction.COMPLEX,
				ExcelFunction.COUPDAYBS,
				ExcelFunction.COUPDAYS,
				ExcelFunction.COUPDAYSNC,
				ExcelFunction.COUPNCD,
				ExcelFunction.COUPNUM,
				ExcelFunction.COUPPCD,
				ExcelFunction.DELTA,
				ExcelFunction.DISC,
				ExcelFunction.DOLLARDE,
				ExcelFunction.DOLLARFR,
				ExcelFunction.DURATION,
				ExcelFunction.EDATE,
				ExcelFunction.EFFECT,
				ExcelFunction.EOMONTH,
				ExcelFunction.ERF,
				ExcelFunction.ERFC,
				ExcelFunction.FACTDOUBLE,
				ExcelFunction.GESTEP,
				ExcelFunction.IFERROR,
				ExcelFunction.IMABS,
				ExcelFunction.IMAGINARY,
				ExcelFunction.IMARGUMENT,
				ExcelFunction.IMCONJUGATE,
				ExcelFunction.IMCOS,
				ExcelFunction.IMEXP,
				ExcelFunction.IMLN,
				ExcelFunction.IMLOG10,
				ExcelFunction.IMLOG2,
				ExcelFunction.IMREAL,
				ExcelFunction.IMSIN,
				ExcelFunction.IMSQRT,
				ExcelFunction.IMSUB,
				ExcelFunction.IMSUM,
				ExcelFunction.IMDIV,
				ExcelFunction.IMPOWER,
				ExcelFunction.IMPRODUCT,
				ExcelFunction.ACCRINT,
				ExcelFunction.ACCRINTM
			};
			FormulaUtil.ᜟ = new ExcelFunction[]
			{
				ExcelFunction.AGGREGATE,
				ExcelFunction.CHISQ_DIST,
				ExcelFunction.CHISQ_DIST,
				ExcelFunction.BETA_INV,
				ExcelFunction.BETA_DIST,
				ExcelFunction.BINOM_DIST,
				ExcelFunction.BINOM_INV,
				ExcelFunction.CEILING_PRECISE,
				ExcelFunction.CHISQ_DIST_RT,
				ExcelFunction.CHISQ_INV_RT,
				ExcelFunction.CHISQ_TEST,
				ExcelFunction.CONFIDENCE_NORM,
				ExcelFunction.CONFIDENCE_T,
				ExcelFunction.COVARIANCE_P,
				ExcelFunction.COVARIANCE_S,
				ExcelFunction.ERF_PRECISE,
				ExcelFunction.ERFC_PRECISE,
				ExcelFunction.EXPON_DIST,
				ExcelFunction.F_DIST,
				ExcelFunction.F_DIST_RT,
				ExcelFunction.F_INV,
				ExcelFunction.F_INV_RT,
				ExcelFunction.F_TEST,
				ExcelFunction.FLOOR_PRECISE,
				ExcelFunction.GAMMA_DIST,
				ExcelFunction.GAMMA_INV,
				ExcelFunction.GAMMALN_PRECISE,
				ExcelFunction.HYPGEOM_DIST,
				ExcelFunction.LOGNORM_DIST,
				ExcelFunction.LOGNORM_INV,
				ExcelFunction.MODE_MULT,
				ExcelFunction.MODE_SNGL,
				ExcelFunction.NEGBINOM_DIST,
				ExcelFunction.NETWORKDAYS_INTL,
				ExcelFunction.NORM_DIST,
				ExcelFunction.NORM_INV,
				ExcelFunction.NORM_S_DIST,
				ExcelFunction.PERCENTILE_EXC,
				ExcelFunction.PERCENTILE_INC,
				ExcelFunction.PERCENTRANK_EXC,
				ExcelFunction.PERCENTRANK_INC,
				ExcelFunction.POISSON_DIST,
				ExcelFunction.QUARTILE_EXC,
				ExcelFunction.QUARTILE_INC,
				ExcelFunction.RANK_AVG,
				ExcelFunction.RANK_EQ,
				ExcelFunction.STDEV_P,
				ExcelFunction.STDEV_S,
				ExcelFunction.T_DIST,
				ExcelFunction.T_DIST_2T,
				ExcelFunction.T_DIST_RT,
				ExcelFunction.T_INV,
				ExcelFunction.T_INV_2T,
				ExcelFunction.T_TEST,
				ExcelFunction.VAR_P,
				ExcelFunction.VAR_S,
				ExcelFunction.WEIBULL_DIST,
				ExcelFunction.WORKDAY_INTL,
				ExcelFunction.Z_TEST
			};
			FormulaUtil.ᜢ = new string[]
			{
				RecordTableEnumerator.b("ḽ", num),
				RecordTableEnumerator.b("ᠽ", num),
				RecordTableEnumerator.b("ᐽ", num),
				RecordTableEnumerator.b("ᔽ", num),
				RecordTableEnumerator.b("ሽ", num),
				RecordTableEnumerator.b("ጽ", num),
				RecordTableEnumerator.b("ᄽ", num),
				RecordTableEnumerator.b("Ƚ縿", num),
				RecordTableEnumerator.b("Ƚ紿", num),
				RecordTableEnumerator.b("Ƚ", num),
				RecordTableEnumerator.b("\u033d", num),
				RecordTableEnumerator.b("=紿", num),
				RecordTableEnumerator.b("=", num),
				RecordTableEnumerator.b("怽", num)
			};
			FormulaUtil.ᜄ();
			FormulaUtil.ᜂ();
			FormulaUtil.ᜁ();
		}

		// Token: 0x06005F27 RID: 24359 RVA: 0x003B7C70 File Offset: 0x003B6C70
		internal FormulaUtil(spr\u1DF5 A_0, object A_1)
		{
			int num = 11;
			this.ᜣ = new string[][]
			{
				new string[]
				{
					RecordTableEnumerator.b("慀", num),
					RecordTableEnumerator.b("浀", num)
				},
				new string[] { RecordTableEnumerator.b("ὀ", num) },
				new string[]
				{
					RecordTableEnumerator.b("歀", num),
					RecordTableEnumerator.b("湀", num)
				},
				new string[]
				{
					RecordTableEnumerator.b("橀", num),
					RecordTableEnumerator.b("汀", num)
				},
				new string[] { RecordTableEnumerator.b("杀", num) },
				new string[]
				{
					RecordTableEnumerator.b("絀", num),
					RecordTableEnumerator.b("絀繂", num),
					RecordTableEnumerator.b("絀終", num),
					RecordTableEnumerator.b("籀", num),
					RecordTableEnumerator.b("罀", num),
					RecordTableEnumerator.b("罀繂", num)
				}
			};
			this.ᜤ = new SortedList(new StringComparer());
			this.ᜦ = RecordTableEnumerator.b("穀", num);
			this.ᜧ = RecordTableEnumerator.b("浀", num);
			base..ctor(A_0, A_1);
			this.ᜆ();
			this.ᜅ();
			this.ᜥ = new SortedList[this.ᜣ.Length];
			this.ᜀ();
			spr\u1DF5 spr_u1DF = base.ReservedHandle;
			this.ᜨ = new spr\u236F(this.ᜡ);
			this.SetSeparators(spr_u1DF.\u1717(), spr_u1DF.\u1716());
		}

		// Token: 0x06005F28 RID: 24360 RVA: 0x003B7E68 File Offset: 0x003B6E68
		internal FormulaUtil(spr\u1DF5 A_0, object A_1, NumberFormatInfo A_2, char A_3, char A_4)
		{
			int num = 5;
			this.ᜣ = new string[][]
			{
				new string[]
				{
					RecordTableEnumerator.b("\u1b3a", num),
					RecordTableEnumerator.b("\u173a", num)
				},
				new string[] { RecordTableEnumerator.b("攺", num) },
				new string[]
				{
					RecordTableEnumerator.b("ᄺ", num),
					RecordTableEnumerator.b("ᐺ", num)
				},
				new string[]
				{
					RecordTableEnumerator.b("\u103a", num),
					RecordTableEnumerator.b("ᘺ", num)
				},
				new string[] { RecordTableEnumerator.b("ᴺ", num) },
				new string[]
				{
					RecordTableEnumerator.b("\u073a", num),
					RecordTableEnumerator.b("\u073a<", num),
					RecordTableEnumerator.b("\u073a\u033c", num),
					RecordTableEnumerator.b("غ", num),
					RecordTableEnumerator.b("Ժ", num),
					RecordTableEnumerator.b("Ժ<", num)
				}
			};
			this.ᜤ = new SortedList(new StringComparer());
			this.ᜦ = RecordTableEnumerator.b(":", num);
			this.ᜧ = RecordTableEnumerator.b("\u173a", num);
			base..ctor(A_0, A_1);
			this.ᜆ();
			this.ᜅ();
			this.ᜥ = new SortedList[this.ᜣ.Length];
			this.ᜀ();
			this.ᜨ = new spr\u236F(this.ᜡ);
			this.ᜨ.ᜀ(A_2);
			this.ᜠ = A_2;
			this.SetSeparators(A_3, A_4);
		}

		// Token: 0x06005F29 RID: 24361 RVA: 0x003B8060 File Offset: 0x003B7060
		private void ᜆ()
		{
			int num = 2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				this.ᜡ = base.FindParent(typeof(XlsWorkbook)) as XlsWorkbook;
				if (this.ᜡ != null)
				{
					return;
				}
				break;
			}
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("漷唹主唽∿ⵁ⭃ⵅ", num), RecordTableEnumerator.b("笷嬹刻\u193d㐿扁≃⽅♇⹉汋㹍ㅏ⁑ㅓ㡕ⱗ穙⭛ㅝ\u125fॡ٣॥ݧũ", num));
		}

		// Token: 0x06005F2A RID: 24362 RVA: 0x003B80EC File Offset: 0x003B70EC
		private void ᜅ()
		{
			for (;;)
			{
				int num = 0;
				int num2 = FormulaUtil.ᜢ.Length;
				int num3 = 0;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_002A;
					case 1:
						if (num < num2)
						{
							this.ᜤ.Add(FormulaUtil.ᜢ[num], null);
							num++;
							num3 = 3;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_002A;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num3 = 2;
							continue;
						}
						break;
					case 2:
						return;
					case 3:
						goto IL_002C;
					}
					break;
					IL_002C:
					num3 = 1;
					continue;
					IL_002A:
					goto IL_002C;
				}
			}
		}

		// Token: 0x06005F2B RID: 24363 RVA: 0x003B8190 File Offset: 0x003B7190
		private static void ᜄ()
		{
			for (;;)
			{
				Type[] array = spr\u17FF.ᜑ;
				Type typeFromHandle = typeof(Ptg);
				int num = 0;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (array[num].IsSubclassOf(typeFromHandle))
						{
							num2 = 6;
							continue;
						}
						goto IL_0041;
					case 1:
						goto IL_00B5;
					case 2:
						goto IL_00B5;
					case 3:
						return;
					case 4:
						goto IL_0041;
					case 5:
						if (num >= array.Length)
						{
							goto IL_00C6;
						}
						num2 = 0;
						continue;
					case 6:
						FormulaUtil.RegisterTokenClass(array[num]);
						num2 = 4;
						continue;
					}
					break;
					IL_0041:
					num++;
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_00C6:
						num2 = 3;
						continue;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					IL_00B5:
					num2 = 5;
				}
			}
		}

		// Token: 0x06005F2C RID: 24364 RVA: 0x003B8270 File Offset: 0x003B7270
		private static void ᜃ()
		{
			switch (0)
			{
			default:
				for (;;)
				{
					string[] names = Enum.GetNames(typeof(ExcelFunction));
					Type typeFromHandle = typeof(ExcelFunction);
					int num = 0;
					int num2 = names.Length;
					int num3 = 6;
					for (;;)
					{
						string text;
						ExcelFunction excelFunction;
						DefaultValueAttribute defaultValueAttribute;
						sprᨳ[] array;
						switch (num3)
						{
						case 0:
						{
							DescriptionAttribute descriptionAttribute;
							text = descriptionAttribute.Description;
							goto IL_00AF;
						}
						case 1:
							num3 = 4;
							continue;
						case 2:
							goto IL_018B;
						case 3:
						{
							DescriptionAttribute descriptionAttribute;
							if (descriptionAttribute == null)
							{
								num3 = 1;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								return;
							default:
								if (true)
								{
								}
								if (false)
								{
								}
								num3 = 0;
								continue;
							}
							break;
						}
						case 4:
						{
							string text2;
							text = text2;
							goto IL_00AF;
						}
						case 5:
							return;
						case 6:
							goto IL_018B;
						case 7:
						{
							if (num >= num2)
							{
								num3 = 5;
								continue;
							}
							string text2 = names[num];
							excelFunction = (ExcelFunction)Enum.Parse(typeof(ExcelFunction), text2, true);
							MemberInfo[] member = typeFromHandle.GetMember(text2);
							MemberInfo memberInfo = member[0];
							defaultValueAttribute = (DefaultValueAttribute)Attribute.GetCustomAttribute(memberInfo, typeof(DefaultValueAttribute));
							DescriptionAttribute descriptionAttribute = (DescriptionAttribute)Attribute.GetCustomAttribute(memberInfo, typeof(DescriptionAttribute));
							array = (sprᨳ[])Attribute.GetCustomAttributes(memberInfo, typeof(sprᨳ));
							num3 = 3;
							continue;
						}
						}
						break;
						IL_00AF:
						FormulaUtil.ᜁ(text, excelFunction, array, (defaultValueAttribute != null) ? ((int)defaultValueAttribute.Value) : (-1));
						num++;
						num3 = 2;
						continue;
						IL_018B:
						num3 = 7;
					}
				}
				return;
			}
		}

		// Token: 0x06005F2D RID: 24365 RVA: 0x003B842C File Offset: 0x003B742C
		private static void ᜂ()
		{
			int num = 7;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			sprᨳ[] array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼瀾ᑀ\u0d42ᅄ", num), ExcelFunction.COUNT, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼社", num), ExcelFunction.IF, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼氾ཀɂ", num), ExcelFunction.ISNA, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼氾рᅂᝄࡆᭈ", num), ExcelFunction.ISERROR, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼樾\u0c40", num), ExcelFunction.SUM, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("簼椾рᅂфF\u0c48", num), ExcelFunction.AVERAGE, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(spr\u2372), 3),
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("瀼瘾ཀ", num), ExcelFunction.MIN, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(spr\u2372), 3),
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("瀼績᥀", num), ExcelFunction.MAX, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("漼瀾ᙀ", num), ExcelFunction.ROW, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼瀾\u0d40ᙂࡄ\u0946", num), ExcelFunction.COLUMN, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("猼績", num), ExcelFunction.NA, array, 0);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2),
				new sprᨳ(typeof(sprᲔ), new int[] { 2, 1 })
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("猼漾ᝀ", num), ExcelFunction.NPV, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼款Հقፄ", num), ExcelFunction.STDEV, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼瀾\u0d40གфᕆ", num), ExcelFunction.DOLLAR, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("笼瘾᥀قń", num), ExcelFunction.FIXED, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼瘾ཀ", num), ExcelFunction.SIN, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼瀾ቀ", num), ExcelFunction.COS, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("椼績ཀ", num), ExcelFunction.TAN, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("簼款@\u0d42", num), ExcelFunction.ATAN, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("洼瘾", num), ExcelFunction.PI, array, 0);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼渾ፀᝂ", num), ExcelFunction.SQRT, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("砼朾ᅀ", num), ExcelFunction.EXP, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("焼焾", num), ExcelFunction.LN, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("焼瀾ـ牂畄", num), ExcelFunction.LOG10, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("簼紾ቀ", num), ExcelFunction.ABS, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼焾ᕀ", num), ExcelFunction.INT, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼瘾ـ\u0d42", num), ExcelFunction.SIGN, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("漼瀾ᑀ\u0d42ń", num), ExcelFunction.ROUND, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("甼稾᥀煂\u0744ๆ\u0748", num), ExcelFunction.HEX2BIN, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("甼稾᥀煂ńɆ\u0a48", num), ExcelFunction.HEX2DEC, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), new int[] { 1, 2 })
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("甼稾᥀煂\u0a44цᵈ", num), ExcelFunction.HEX2OCT, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("缼瘾ཀ煂ńɆ\u0a48", num), ExcelFunction.BIN2DEC, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("缼瘾ཀ煂\u0d44Ɇᅈ", num), ExcelFunction.BIN2HEX, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("缼瘾ཀ煂\u0a44цᵈ", num), ExcelFunction.BIN2OCT, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), new int[] { 1, 2 })
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼稾ɀ煂\u0744ๆ\u0748", num), ExcelFunction.DEC2BIN, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), new int[] { 1, 2 })
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼稾ɀ煂\u0d44Ɇᅈ", num), ExcelFunction.DEC2HEX, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), new int[] { 1, 2 })
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼稾ɀ煂\u0a44цᵈ", num), ExcelFunction.DEC2OCT, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), new int[] { 1, 2 })
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("爼簾ᕀ煂\u0744ๆ\u0748", num), ExcelFunction.OCT2BIN, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("爼簾ᕀ煂ńɆ\u0a48", num), ExcelFunction.OCT2DEC, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), new int[] { 1, 2 })
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("爼簾ᕀ煂\u0d44Ɇᅈ", num), ExcelFunction.OCT2HEX, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("爼笾ՀՂᕄᕆHࡊࡌ", num), ExcelFunction.ODDFPRICE, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("爼笾ՀՂ᱄ๆ\u0c48\u074a\u094c", num), ExcelFunction.ODDFYIELD, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("爼笾ՀགᕄᕆHࡊࡌ", num), ExcelFunction.ODDLPRICE, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("爼笾Հག᱄ๆ\u0c48\u074a\u094c", num), ExcelFunction.ODDLYIELD, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼氾рᕂD\u0946", num), ExcelFunction.ISEVEN, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼氾เ\u0742ń", num), ExcelFunction.ISODD, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("簼椾рᅂфF\u0c48Ɋ\u0b4cᱎ", num), ExcelFunction.AVERAGEIFS, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("簼椾рᅂфF\u0c48Ɋ\u0b4c", num), ExcelFunction.AVERAGEIF, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼瀾ཀᕂDᕆᵈ", num), ExcelFunction.CONVERT, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼瀾\u0c40ፂ\u0944Ɇᅈ", num), ExcelFunction.COMPLEX, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼瀾ᑀፂńن၈\u094aṌ", num), ExcelFunction.COUPDAYBS, array, 4);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼瀾ᑀፂńن၈ᡊ", num), ExcelFunction.COUPDAYS, array, 4);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼瀾ᑀፂńن၈ᡊ\u034c\u0c4e", num), ExcelFunction.COUPDAYSNC, array, 4);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼瀾ᑀፂ\u0b44ц\u0d48", num), ExcelFunction.COUPNCD, array, 4);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼瀾ᑀፂ\u0b44ቆш", num), ExcelFunction.COUPNUM, array, 4);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼瀾ᑀፂᕄц\u0d48", num), ExcelFunction.COUPPCD, array, 4);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), new int[] { 1, 2 })
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼稾\u0d40ᝂф", num), ExcelFunction.DELTA, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼瘾ቀB", num), ExcelFunction.DISC, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼瀾\u0d40གфᕆ\u0d48\u0e4a", num), ExcelFunction.DOLLARDE, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼瀾\u0d40གфᕆ\u0f48᥊", num), ExcelFunction.DOLLARFR, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼樾ፀɂᅄๆوՊ", num), ExcelFunction.DURATION, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("砼笾@ᝂD", num), ExcelFunction.EDATE, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("砼社\u0740قلፆ", num), ExcelFunction.EFFECT, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("砼瀾\u0c40\u0c42\u0b44ፆň", num), ExcelFunction.EOMONTH, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), new int[] { 1, 2 })
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("砼派\u0740", num), ExcelFunction.ERF, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("砼派\u0740B", num), ExcelFunction.ERFC, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("笼績ɀᝂńࡆ᱈\u094aŌ\u0a4e", num), ExcelFunction.FACTDOUBLE, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), new int[] { 1, 2 })
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("稼稾ቀᝂDᝆ", num), ExcelFunction.GESTEP, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼社рᅂᝄࡆᭈ", num), ExcelFunction.IFERROR, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼爾@łᙄ", num), ExcelFunction.IMABS, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼爾@т\u0c44\u0946ࡈ᥊ᑌ", num), ExcelFunction.IMAGINARY, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼爾@ᅂɄቆш\u0e4a\u034c᭎", num), ExcelFunction.IMARGUMENT, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼爾ɀ\u0c42\u0b44\u0d46᱈\u0c4a\u0c4c᭎ᑐ", num), ExcelFunction.IMCONJUGATE, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼爾ɀ\u0c42ᙄ", num), ExcelFunction.IMCOS, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼爾р\u1b42ᕄ", num), ExcelFunction.IMEXP, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼爾\u0d40\u0d42", num), ExcelFunction.IMLN, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼爾\u0d40\u0c42Ʉ癆祈", num), ExcelFunction.IMLOG10, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼爾\u0d40\u0c42Ʉ畆", num), ExcelFunction.IMLOG2, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼爾ᅀ\u0c42ቄɆᭈ", num), ExcelFunction.IMPOWER, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼爾ᅀᅂ\u0a44\u0346᱈ࡊ᥌", num), ExcelFunction.IMPRODUCT, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼爾ፀقф\u0b46", num), ExcelFunction.IMREAL, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼爾ቀ\u0a42\u0b44", num), ExcelFunction.IMSIN, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼爾ቀቂᝄፆ", num), ExcelFunction.IMSQRT, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼爾ቀᙂ\u0744", num), ExcelFunction.IMSUB, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼爾ቀᙂࡄ", num), ExcelFunction.IMSUM, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼爾Հ\u0a42ፄ", num), ExcelFunction.IMDIV, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("焼簾\u0c40", num), ExcelFunction.LCM, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼樾\u0c40\u0a42\u0344ᑆ", num), ExcelFunction.SUMIFS, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("稼簾Հ", num), ExcelFunction.GCD, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼瀾ᑀ\u0d42ᅄๆ\u0f48ᡊ", num), ExcelFunction.COUNTIFS, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("簼簾ɀᅂ\u0c44\u0946ᵈ", num), ExcelFunction.ACCRINT, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("簼簾ɀᅂ\u0c44\u0946ᵈي", num), ExcelFunction.ACCRINTM, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1),
				new sprᨳ(typeof(spr\u2372), 3)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("簼砾ـᅂDFࡈὊࡌ", num), ExcelFunction.AGGREGATE, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("簼爾เᅂńɆ\u0e48᥊\u0e4c", num), ExcelFunction.AMORDEGRC, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("簼爾เᅂ\u0944ๆ\u0748ࡊ", num), ExcelFunction.AMORLINC, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("缼績\u0940ᝂᅄɆᅈὊ", num), ExcelFunction.BAHTTEXT, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("缼稾ቀ၂D\u0b46H", num), ExcelFunction.BESSELI, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("缼稾ቀ၂D\u0b46\u0348", num), ExcelFunction.BESSELJ, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("缼稾ቀ၂D\u0b46Ɉ", num), ExcelFunction.BESSELK, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("缼稾ቀ၂D\u0b46၈", num), ExcelFunction.BESSELY, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼樾\u0340قไᝆHيࡌɎፐᙒݔ", num), ExcelFunction.CUBEKPIMEMBER, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼樾\u0340قࡄɆш\u094aࡌᵎ", num), ExcelFunction.CUBEMEMBER, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼樾\u0340قᝄن\u0748Jࡌ\u0b4e᱐ᙒᡔᕖ᱘ग़", num), ExcelFunction.CUBERANKEDMEMBER, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼樾\u0340قᙄɆᵈ", num), ExcelFunction.CUBESET, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼樾\u0340قᙄɆᵈࡊɌᩎὐݒ", num), ExcelFunction.CUBESETCOUNT, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼樾\u0340قࡄɆш\u094aࡌᵎŐŒᩔݖ᱘ग़ड़\u065e", num), ExcelFunction.CUBEMEMBERPROPERTY, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼樾\u0c40\u0a42ᕄ\u0a46ᵈ", num), ExcelFunction.CUMIPMT, array, 6);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼樾\u0c40ፂᝄๆ\u0748ࡊ", num), ExcelFunction.CUMPRINC, array, 6);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("笼椾ቀB\u0d44Ɇ\u0d48ṊŌ\u0a4e", num), ExcelFunction.FVSCHEDULE, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼焾ᕀᅂфፆ\u0c48", num), ExcelFunction.INTRATE, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼樾\u0340قፄنՈṊࡌ", num), ExcelFunction.CUBEVALUE, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("瀼笾ᑀᅂфፆHъ\u034c", num), ExcelFunction.MDURATION, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("瀼派เᙂ\u0b44\u0346", num), ExcelFunction.MROUND, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("瀼樾\u0d40ᝂ\u0c44\u0946ويь\u0e4eᵐ", num), ExcelFunction.MULTINOMIAL, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("猼稾ᕀᑂ\u0a44ᕆɈཊ\u0c4cᙎɐ", num), ExcelFunction.NETWORKDAYS, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("猼瀾\u0c40\u0a42\u0b44نՈ", num), ExcelFunction.NOMINAL, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("洼派ࡀBD", num), ExcelFunction.PRICE, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("洼派ࡀBD\u0346Hᡊ\u0e4c", num), ExcelFunction.PRICEDISC, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("洼派ࡀBD\u0a46ࡈὊ", num), ExcelFunction.PRICEMAT, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("氼樾เᝂ\u0c44Ɇ\u0748Ὂ", num), ExcelFunction.QUOTIENT, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("漼績ཀ\u0742\u0744Ɇᵈ\u1c4aࡌ\u0a4eὐ", num), ExcelFunction.RANDBETWEEN, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("漼稾ɀق\u0c44ᅆ\u0c48ཊ", num), ExcelFunction.RECEIVED, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼稾ፀ\u0a42DᑆᩈṊL", num), ExcelFunction.SERIESSUM, array, 4);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼渾ፀᝂᕄๆ", num), ExcelFunction.SQRTPI, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("椼紾ࡀག\u0944Ɇᡈ", num), ExcelFunction.TBILLEQ, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("椼紾ࡀག\u0944ᝆᭈɊ\u0e4c\u0a4e", num), ExcelFunction.TBILLPRICE, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("椼紾ࡀག\u0944ṆH\u0e4aŌ\u0b4e", num), ExcelFunction.TBILLYIELD, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("樼稾рࡂ\u0b44ቆш", num), ExcelFunction.WEEKNUM, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("樼瀾ፀࡂńن၈", num), ExcelFunction.WORKDAY, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("攼瘾ፀᅂ", num), ExcelFunction.XIRR, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("攼焾ᅀᕂ", num), ExcelFunction.XNPV, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("搼稾@ᅂ\u0344ᕆࡈࡊ", num), ExcelFunction.YEARFRAC, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("搼瘾рགń", num), ExcelFunction.YIELD, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("搼瘾рགń\u0346Hᡊ\u0e4c", num), ExcelFunction.YIELDDISC, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("搼瘾рགń\u0a46ࡈὊ", num), ExcelFunction.YIELDMAT, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("樼瀾ፀࡂńن၈敊ьŎՐὒ", num), ExcelFunction.WORKDAYINTL, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("缼稾ᕀɂ歄ๆ\u0748ᵊ", num), ExcelFunction.BETA_INV, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("缼瘾ཀ\u0c42ࡄ楆\u0d48ɊṌ᭎", num), ExcelFunction.BINOM_DIST, array, 4);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("缼瘾ཀ\u0c42ࡄ楆HՊᭌ", num), ExcelFunction.BINOM_INV, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼稾ࡀག\u0c44\u0946\u0e48敊ᵌᵎᑐၒ᱔і᱘", num), ExcelFunction.CEILING_PRECISE, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼眾ࡀ၂ᑄ楆\u0d48ɊṌ᭎", num), ExcelFunction.CHISQ_DIST, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼眾ࡀ၂ᑄ楆\u0d48ɊṌ᭎罐ŒŔ", num), ExcelFunction.CHISQ_DIST_RT, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼眾ࡀ၂ᑄ楆HՊᭌ", num), ExcelFunction.CHISQ_INV, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼眾ࡀ၂ᑄ楆HՊᭌ慎\u0350ݒ", num), ExcelFunction.CHISQ_INV_RT, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼眾ࡀ၂ᑄ楆ᵈ\u0e4aṌ᭎", num), ExcelFunction.CHISQ_TEST, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼瀾ཀՂ\u0c44\u0346\u0c48Պ\u0e4c\u0a4e罐ᵒᩔՖᑘ", num), ExcelFunction.CONFIDENCE_NORM, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼瀾ཀՂ\u0c44\u0346\u0c48Պ\u0e4c\u0a4e罐ݒ", num), ExcelFunction.CONFIDENCE_T, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼瀾ᝀɂᝄๆࡈՊ\u0e4c\u0a4e罐\u0352", num), ExcelFunction.COVARIANCE_P, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼瀾ᝀɂᝄๆࡈՊ\u0e4c\u0a4e罐R", num), ExcelFunction.COVARIANCE_S, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("砼派\u0740浂ᕄᕆ\u0c48ࡊьᱎᑐ", num), ExcelFunction.ERF_PRECISE, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("砼派\u0740B歄ᝆᭈ\u0e4a\u0e4c\u064eɐᙒ", num), ExcelFunction.ERFC_PRECISE, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("笼ᄾՀ\u0a42ᙄፆ", num), ExcelFunction.F_DIST, array, 4);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("笼ᄾՀ\u0a42ᙄፆ杈᥊᥌", num), ExcelFunction.F_DIST_RT, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("笼ᄾࡀ\u0d42ፄ", num), ExcelFunction.F_INV, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("笼ᄾᕀقᙄፆ", num), ExcelFunction.F_TEST, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("笼猾เ\u0c42ᝄ楆᥈᥊ࡌ\u0c4eᡐRၔ", num), ExcelFunction.FLOOR_PRECISE, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("笼ᄾࡀ\u0d42ፄ楆ᭈὊ", num), ExcelFunction.F_INV_RT, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("稼績\u0c40โф楆\u0d48ɊṌ᭎", num), ExcelFunction.GAMMA_DIST, array, 4);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("稼績\u0c40โф楆HՊᭌ", num), ExcelFunction.GAMMA_INV, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("稼績\u0c40โф\u0b46\u0748敊ᵌᵎᑐၒ᱔і᱘", num), ExcelFunction.GAMMALN_PRECISE, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("甼显ᅀтDࡆш敊\u094c\u064eɐݒ", num), ExcelFunction.HYPGEOM_DIST, array, 5);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("焼瀾ـ\u0d42\u0a44ᕆш敊\u094c\u064eɐݒ", num), ExcelFunction.LOGNORM_DIST, array, 4);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("焼瀾ـ\u0d42\u0a44ᕆш敊ьŎݐ", num), ExcelFunction.LOGNORM_INV, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("瀼瀾Հق歄\u0a46᱈\u074a᥌", num), ExcelFunction.MODE_MULT, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("瀼瀾Հق歄ᑆ\u0748\u0c4aŌ", num), ExcelFunction.MODE_SNGL, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("猼稾ـł\u0c44\u0946وي捌\u0b4eᡐRŔ", num), ExcelFunction.NEGBINOM_DIST, array, 4);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("猼稾ᕀᑂ\u0a44ᕆɈཊ\u0c4cᙎɐ絒᱔ᥖ൘\u175a", num), ExcelFunction.NETWORKDAYS_INTL, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("猼瀾ፀโ歄\u0346Hᡊ᥌", num), ExcelFunction.NORM_DIST, array, 4);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("猼瀾ፀโ歄ๆ\u0748ᵊ", num), ExcelFunction.NORM_INV, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("猼瀾ፀโ歄ᑆ杈ཊьᱎՐ", num), ExcelFunction.NORM_S_DIST, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("洼稾ፀBD\u0946ᵈɊŌ\u0a4e罐ᙒൔᑖ", num), ExcelFunction.PERCENTILE_EXC, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("洼稾ፀBD\u0946ᵈɊŌ\u0a4e罐ᩒ᭔ᑖ", num), ExcelFunction.PERCENTILE_INC, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("洼稾ፀBD\u0946ᵈ᥊\u0c4cŎᩐ絒ၔབ\u1a58", num), ExcelFunction.PERCENTRANK_EXC, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("洼稾ፀBD\u0946ᵈ᥊\u0c4cŎᩐ絒᱔ᥖ\u1a58", num), ExcelFunction.PERCENTRANK_INC, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("洼瀾ࡀ၂ᙄࡆ\u0748敊\u094c\u064eɐݒ", num), ExcelFunction.POISSON_DIST, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("氼樾@ᅂᅄๆՈ\u0e4a捌\u0a4eॐၒ", num), ExcelFunction.QUARTILE_EXC, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("氼樾@ᅂᅄๆՈ\u0e4a捌\u064eὐၒ", num), ExcelFunction.QUARTILE_INC, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("漼績ཀࡂ歄نὈ\u0c4a", num), ExcelFunction.RANK_AVG, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("漼績ཀࡂ歄Ɇᡈ", num), ExcelFunction.RANK_EQ, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼款Հقፄ楆᥈", num), ExcelFunction.STDEV_P, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼款Հقፄ楆ᩈ", num), ExcelFunction.STDEV_S, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("椼ᄾՀ\u0a42ᙄፆ", num), ExcelFunction.T_DIST, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("椼ᄾՀ\u0a42ᙄፆ杈祊᥌", num), ExcelFunction.T_DIST_2T, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("椼ᄾՀ\u0a42ᙄፆ杈᥊᥌", num), ExcelFunction.T_DIST_RT, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("椼ᄾࡀ\u0d42ፄ", num), ExcelFunction.T_INV, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("欼績ፀ浂ᕄ", num), ExcelFunction.VAR_P, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("欼績ፀ浂ᙄ", num), ExcelFunction.VAR_S, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("樼稾ࡀł၄\u0b46Ո敊\u094c\u064eɐݒ", num), ExcelFunction.WEIBULL_DIST, array, 4);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("朼ᄾᕀقᙄፆ", num), ExcelFunction.Z_TEST, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), new int[] { 2, 1, 1 }),
				new sprᨳ(typeof(spr\u2372), 3)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("焼瀾เࡂ၄ᝆ", num), ExcelFunction.LOOKUP, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1),
				new sprᨳ(typeof(spr\u2372), 3)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼焾Հقᵄ", num), ExcelFunction.INDEX, array, -1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("漼稾ᅀᝂ", num), ExcelFunction.REPT, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("瀼瘾Հ", num), ExcelFunction.MID, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("焼稾ཀ", num), ExcelFunction.LEN, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("欼績\u0d40ᙂD", num), ExcelFunction.VALUE, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("椼派ᑀق", num), ExcelFunction.TRUE, array, 0);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("笼績\u0d40၂D", num), ExcelFunction.FALSE, array, 0);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("簼焾Հ", num), ExcelFunction.AND, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("爼派", num), ExcelFunction.OR, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("猼瀾ᕀ", num), ExcelFunction.NOT, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("瀼瀾Հ", num), ExcelFunction.MOD, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼簾เᙂ\u0b44ፆ", num), ExcelFunction.DCOUNT, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼氾ᑀโ", num), ExcelFunction.DSUM, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼績ᝀقᝄن\u0e48\u0e4a", num), ExcelFunction.DAVERAGE, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼爾ࡀ\u0d42", num), ExcelFunction.DMIN, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼爾@\u1b42", num), ExcelFunction.DMAX, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼氾ᕀ\u0742Dᅆ", num), ExcelFunction.DSTDEV, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("欼績ፀ", num), ExcelFunction.VAR, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼椾@ᅂ", num), ExcelFunction.DVAR, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("椼稾᥀ᝂ", num), ExcelFunction.TEXT, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("焼瘾ཀقᙄፆ", num), ExcelFunction.LINEST, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1),
				new sprᨳ(typeof(spr\u2372), 3)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("椼派р\u0d42ń", num), ExcelFunction.TREND, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1),
				new sprᨳ(typeof(spr\u2372), 3)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("焼瀾ـقᙄፆ", num), ExcelFunction.LOGEST, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("稼派เᑂᅄཆ", num), ExcelFunction.GROWTH, array, -1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("稼瀾ᕀ\u0c42", num), ExcelFunction.GOTO, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("甼績\u0d40ᝂ", num), ExcelFunction.HALT, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("洼椾", num), ExcelFunction.PV, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("笼椾", num), ExcelFunction.FV, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("猼漾рᅂ", num), ExcelFunction.NPER, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("洼爾ᕀ", num), ExcelFunction.PMT, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("漼績ᕀق", num), ExcelFunction.RATE, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(spr\u2372), 3),
				new sprᨳ(typeof(sprᦊ), new int[] { 1, 2, 2 })
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("瀼瘾ፀᅂ", num), ExcelFunction.MIRR, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(spr\u2372), 3),
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼派ፀ", num), ExcelFunction.IRR, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("漼績ཀ\u0742", num), ExcelFunction.RAND, array, 0);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), new int[] { 2, 1 }),
				new sprᨳ(typeof(spr\u2372), 3)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("瀼績ᕀB\u0d44", num), ExcelFunction.MATCH, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼績ᕀق", num), ExcelFunction.DATE, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("椼瘾\u0c40ق", num), ExcelFunction.TIME, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼績ᡀ", num), ExcelFunction.DAY, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("瀼瀾ཀᝂ\u0d44", num), ExcelFunction.MONTH, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("搼稾@ᅂ", num), ExcelFunction.YEAR, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("樼稾рࡂńن၈", num), ExcelFunction.WEEKDAY, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("甼瀾ᑀᅂ", num), ExcelFunction.HOUR, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("瀼瘾ཀᙂᅄɆ", num), ExcelFunction.MINUTE, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼稾ɀ\u0c42\u0b44\u0346", num), ExcelFunction.SECOND, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("猼瀾ᙀ", num), ExcelFunction.NOW, array, 0);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("簼派рɂᙄ", num), ExcelFunction.AREAS, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("漼瀾ᙀ၂", num), ExcelFunction.ROWS, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼瀾\u0d40ᙂࡄ\u0946ᩈ", num), ExcelFunction.COLUMNS, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("爼社\u0740၂Dፆ", num), ExcelFunction.OFFSET, array, -1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("簼紾ቀᅂDņ", num), ExcelFunction.ABSREF, array, 0);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("漼稾\u0d40ᅂDņ", num), ExcelFunction.RELREF, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("簼派ـᙂࡄɆ\u0748Ὂ", num), ExcelFunction.ARGUMENT, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼稾@ᅂلཆ", num), ExcelFunction.SEARCH, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(spr\u2372), 3),
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("椼派@\u0d42ᙄᝆوᡊࡌ", num), ExcelFunction.TRANSPOSE, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("砼派ፀ\u0c42ᝄ", num), ExcelFunction.ERROR, array, -1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼款рፂ", num), ExcelFunction.STEP, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2),
				new sprᨳ(typeof(spr\u2372), 3)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("椼显ᅀق", num), ExcelFunction.TYPE, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("砼簾\u0940\u0c42", num), ExcelFunction.ECHO, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼稾ᕀ\u0d42ф\u0a46\u0c48", num), ExcelFunction.SETNAME, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼績\u0d40གDᕆ", num), ExcelFunction.CALLER, array, 0);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼稾ፀق\u0344", num), ExcelFunction.DEREF, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("樼瘾ཀ\u0742\u0a44၆ᩈ", num), ExcelFunction.WINDOWS, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼稾ፀ\u0a42Dᑆ", num), ExcelFunction.SERIES, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼瀾ɀᙂࡄɆ\u0748ὊṌ", num), ExcelFunction.DOCUMENTS, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("簼簾ᕀ\u0a42ፄɆ\u0a48\u0e4aŌ\u034e", num), ExcelFunction.ACTIVECELL, array, 0);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼稾\u0d40قلፆHъ\u034c", num), ExcelFunction.SELECTION, array, 0);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("漼稾ቀᙂ\u0944ፆ", num), ExcelFunction.RESULT, array, 0);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("簼款@\u0d42睄", num), ExcelFunction.ATAN2, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("簼氾ࡀ\u0d42", num), ExcelFunction.ASIN, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("簼簾เ၂", num), ExcelFunction.ACOS, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼眾เ\u0c42ᙄɆ", num), ExcelFunction.CHOOSE, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), new int[] { 2, 1 })
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("甼猾เ\u0c42ไቆ᥈", num), ExcelFunction.HLOOKUP, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), new int[] { 2, 1 })
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("欼猾เ\u0c42ไቆ᥈", num), ExcelFunction.VLOOKUP, array, -1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("焼瘾ཀࡂᙄ", num), ExcelFunction.LINKS, array, 0);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼焾ᅀᙂᅄ", num), ExcelFunction.INPUT, array, 0);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼氾ፀق\u0344", num), ExcelFunction.ISREF, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("稼稾ᕀՂ\u0a44ᕆшṊŌ\u0e4e", num), ExcelFunction.GETFORMULA, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("稼稾ᕀ\u0d42ф\u0a46\u0c48", num), ExcelFunction.GETNAME, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼稾ᕀᕂф\u0b46᱈\u0e4a", num), ExcelFunction.SETVALUE, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("焼瀾ـ", num), ExcelFunction.LOG, array, -1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("砼朾рB", num), ExcelFunction.EXEC, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼眾@ᅂ", num), ExcelFunction.CHAR, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("焼瀾ᙀقᝄ", num), ExcelFunction.LOWER, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("格漾ᅀقᝄ", num), ExcelFunction.UPPER, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("洼派เፂDᕆ", num), ExcelFunction.PROPER, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("焼稾\u0740ᝂ", num), ExcelFunction.LEFT, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("漼瘾ـ\u0b42ᅄ", num), ExcelFunction.RIGHT, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("砼朾@Bᅄ", num), ExcelFunction.EXACT, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("椼派ࡀโ", num), ExcelFunction.TRIM, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("漼稾ᅀགфц\u0c48", num), ExcelFunction.REPLACE, array, 4);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼樾\u0340၂ᅄๆᵈṊ᥌\u0a4e", num), ExcelFunction.SUBSTITUTE, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼瀾Հق", num), ExcelFunction.CODE, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("猼績\u0c40قᙄ", num), ExcelFunction.NAMES, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼瘾ፀقلፆو᥊ᑌ", num), ExcelFunction.DIRECTORY, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("笼瘾ཀ\u0742", num), ExcelFunction.FIND, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), new int[] { 2, 1 })
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼稾\u0d40ག", num), ExcelFunction.CELL, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼氾рᅂᝄ", num), ExcelFunction.ISERR, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼氾ᕀقᵄፆ", num), ExcelFunction.ISTEXT, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼氾ཀᙂࡄՆ\u0c48᥊", num), ExcelFunction.ISNUMBER, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼氾\u0340གф\u0946Ɉ", num), ExcelFunction.ISBLANK, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("椼", num), ExcelFunction.T, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("猼", num), ExcelFunction.N, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("笼瀾ᅀق\u0b44", num), ExcelFunction.FOPEN, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("笼簾\u0d40\u0c42ᙄɆ", num), ExcelFunction.FCLOSE, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("笼氾ࡀ\u1942D", num), ExcelFunction.FSIZE, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("笼派рɂń\u0b46\u0748", num), ExcelFunction.FREADLN, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("笼派рɂń", num), ExcelFunction.FREAD, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("笼栾ፀ\u0a42ᅄɆՈՊ", num), ExcelFunction.FWRITELN, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("笼栾ፀ\u0a42ᅄɆ", num), ExcelFunction.FWRITE, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("笼漾เ၂", num), ExcelFunction.FPOS, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼績ᕀقፄنՈṊࡌ", num), ExcelFunction.DATEVALUE, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("椼瘾\u0c40قፄنՈṊࡌ", num), ExcelFunction.TIMEVALUE, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼猾ཀ", num), ExcelFunction.SLN, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼显Հ", num), ExcelFunction.SYD, array, 4);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼笾\u0340", num), ExcelFunction.DDB, array, -1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("稼稾ᕀ\u0742Dņ", num), ExcelFunction.GETDEF, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("漼稾\u0740ᝂD\u1f46ᵈ", num), ExcelFunction.REFTEXT, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("椼稾᥀ᝂᝄɆ\u0f48", num), ExcelFunction.TEXTREF, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼焾Հ\u0a42ᝄɆ\u0a48Ὂ", num), ExcelFunction.INDIRECT, array, -1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("漼稾ـ\u0a42ᙄፆ\u0c48᥊", num), ExcelFunction.REGISTER, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼績\u0d40ག", num), ExcelFunction.CALL, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("簼笾Հłфᕆ", num), ExcelFunction.ADDBAR, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("簼笾ՀโD\u0946᱈", num), ExcelFunction.ADDMENU, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("簼笾ՀB\u0a44\u0a46ш\u0a4a\u034c\u0b4e", num), ExcelFunction.ADDCOMMAND, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("砼焾@ł\u0944Ɇ\u0a48ъLɎၐᵒᅔ", num), ExcelFunction.ENABLECOMMAND, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼眾рBไцويL\u0e4eὐ\u1752", num), ExcelFunction.CHECKCOMMAND, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("漼稾ཀɂࡄɆ\u0a48ъLɎၐᵒᅔ", num), ExcelFunction.RENAMECOMMAND, array, 2);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼眾เᑂ\u0744نᭈ", num), ExcelFunction.SHOWBAR, array, 0);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼稾\u0d40قᅄɆш\u0e4a\u034cᩎ", num), ExcelFunction.DELETEMENU, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼稾\u0d40قᅄɆ\u0a48ъLɎၐᵒᅔ", num), ExcelFunction.DELETECOMMAND, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("稼稾ᕀB\u0d44نᭈὊь᭎ᑐṒ", num), ExcelFunction.GETCHARTITEM, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼瘾@ག\u0a44F\u0b48ъᕌ", num), ExcelFunction.DIALOGBOX, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼猾рɂ\u0b44", num), ExcelFunction.CLEAN, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 3)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("瀼笾рᝂDᕆш", num), ExcelFunction.MDETERM, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 3)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("瀼瘾ཀᕂDᕆᩈ\u0e4a", num), ExcelFunction.MINVERSE, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 3)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("瀼爾ᑀགᅄ", num), ExcelFunction.MMULT, array, 2);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("笼瘾\u0d40قᙄ", num), ExcelFunction.FILES, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼漾\u0c40ᝂ", num), ExcelFunction.IPMT, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("洼漾\u0c40ᝂ", num), ExcelFunction.PPMT, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼瀾ᑀ\u0d42ᅄن", num), ExcelFunction.COUNTA, array, -1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼績ཀBD\u0b46Ɉ\u0e4aᑌ", num), ExcelFunction.CANCELKEY, array, 0);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼焾ࡀᝂ\u0c44نᵈ\u0e4a", num), ExcelFunction.INITIATE, array, 0);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("漼稾၀ᙂDᑆᵈ", num), ExcelFunction.REQUEST, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("洼瀾\u0a40ق", num), ExcelFunction.POKE, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("砼朾рB၄ፆ\u0c48", num), ExcelFunction.EXECUTE, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("椼稾ፀโ\u0c44\u0946ࡈὊࡌ", num), ExcelFunction.TERMINATE, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("漼稾ቀᝂфᕆᵈ", num), ExcelFunction.RESTART, array, 0);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("甼稾\u0d40ፂ", num), ExcelFunction.HELP, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("稼稾ᕀłфᕆ", num), ExcelFunction.GETBAR, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1),
				new sprᨳ(typeof(spr\u2372), 3)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("洼派เ\u0742၄цᵈ", num), ExcelFunction.PRODUCT, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("笼績ɀᝂ", num), ExcelFunction.FACT, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("稼稾ᕀBD\u0b46Ո", num), ExcelFunction.GETCELL, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("稼稾ᕀᑂ\u0a44ᕆɈᡊᵌ\u0e4eቐᙒ", num), ExcelFunction.GETWORKSPACE, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("稼稾ᕀᑂ\u0c44\u0946\u0d48ъᩌ", num), ExcelFunction.GETWINDOW, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("稼稾ᕀ\u0742\u0a44ц᱈يࡌŎՐ", num), ExcelFunction.GETDOCUMENT, array, 0);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼漾ፀ\u0c42ńቆ\u0a48Ὂ", num), ExcelFunction.DPRODUCT, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼氾ཀ\u0c42\u0b44ፆ\u0c48ፊ᥌", num), ExcelFunction.ISNONTEXT, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("稼稾ᕀ\u0d42\u0a44ፆ\u0c48", num), ExcelFunction.GETNOTE, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("猼瀾ᕀق", num), ExcelFunction.NOTE, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼款Հقፄᝆ", num), ExcelFunction.STDEVP, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("欼績ፀፂ", num), ExcelFunction.VARP, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼氾ᕀ\u0742Dᅆ᥈", num), ExcelFunction.DSTDEVP, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼椾@ᅂᕄ", num), ExcelFunction.DVARP, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("椼派ᑀ\u0d42ل", num), ExcelFunction.TRUNC, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼氾\u0d40\u0c42Ʉๆ\u0a48\u0a4aŌ", num), ExcelFunction.ISLOGICAL, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼簾เᙂ\u0b44ፆࡈ", num), ExcelFunction.DCOUNTA, array, 3);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼稾\u0d40قᅄɆ\u0b48\u0a4aὌ", num), ExcelFunction.DELETEBAR, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("格焾ፀقɄๆᩈὊࡌᵎ", num), ExcelFunction.UNREGISTER, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("格氾Հ\u0c42\u0944\u0b46ࡈ᥊", num), ExcelFunction.USDOLLAR, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("笼瘾ཀ\u0742\u0744", num), ExcelFunction.FINDB, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼稾@ᅂلཆ\u0b48", num), ExcelFunction.SEARCHB, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("漼稾ᅀགфц\u0c48\u094a", num), ExcelFunction.REPLACEB, array, 4);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("焼稾\u0740ᝂ\u0744", num), ExcelFunction.LEFTB, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("漼瘾ـ\u0b42ᅄՆ", num), ExcelFunction.RIGHTB, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("瀼瘾Հł", num), ExcelFunction.MIDB, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("焼稾ཀł", num), ExcelFunction.LENB, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("漼瀾ᑀ\u0d42ńቆ᥈", num), ExcelFunction.ROUNDUP, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("漼瀾ᑀ\u0d42ń\u0346و\u1c4a\u034c", num), ExcelFunction.ROUNDDOWN, array, 2);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("簼氾ɀ", num), ExcelFunction.ASC, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼紾ɀ၂", num), ExcelFunction.DBCS, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), new int[] { 2, 1 })
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("漼績ཀࡂ", num), ExcelFunction.RANK, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("簼笾ՀᅂDᑆᩈ", num), ExcelFunction.ADDRESS, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼績ᡀ၂癄煆祈", num), ExcelFunction.DAYS360, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("椼瀾Հɂ᱄", num), ExcelFunction.TODAY, array, 0);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("欼笾\u0340", num), ExcelFunction.VDB, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1),
				new sprᨳ(typeof(spr\u2372), 3)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("瀼稾Հ\u0a42ф\u0946", num), ExcelFunction.MEDIAN, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 3)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼樾\u0c40ፂᝄࡆ\u0d48Ṋ\u0e4c᭎", num), ExcelFunction.SUMPRODUCT, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼瘾ཀ\u0b42", num), ExcelFunction.SINH, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼瀾ቀ\u0b42", num), ExcelFunction.COSH, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("椼績ཀ\u0b42", num), ExcelFunction.TANH, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("簼氾ࡀ\u0d42\u0d44", num), ExcelFunction.ASINH, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("簼簾เ၂\u0d44", num), ExcelFunction.ACOSH, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("簼款@\u0d42\u0d44", num), ExcelFunction.ATANH, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼砾рᝂ", num), ExcelFunction.DGET, array, 3);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼派рɂᅄɆو\u094a\u074c\u0a4eቐݒ", num), ExcelFunction.CREATEOBJECT, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("欼瀾\u0d40ɂᅄๆՈ\u0e4a", num), ExcelFunction.VOLATILE, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("焼績ቀᝂDᕆᭈъὌ", num), ExcelFunction.LASTERROR, array, 0);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼樾ቀᝂ\u0a44\u0a46᱈Պ\u094cN", num), ExcelFunction.CUSTOMUNDO, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼樾ቀᝂ\u0a44\u0a46ᭈ\u0e4aᵌ\u0a4eၐݒ", num), ExcelFunction.CUSTOMREPEAT, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("笼瀾ፀโ၄\u0b46ࡈࡊɌŎݐᙒݔ\u0356", num), ExcelFunction.FORMULACONVERT, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("稼稾ᕀག\u0c44\u0946ɈɊ\u034c\u094eṐ", num), ExcelFunction.GETLINKINFO, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("椼稾᥀ᝂ\u0744ࡆᅈ", num), ExcelFunction.TEXTBOX, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼焾\u0740\u0c42", num), ExcelFunction.INFO, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("稼派เᙂᕄ", num), ExcelFunction.GROUP, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("稼稾ᕀ\u0c42\u0744\u0d46\u0c48ࡊ᥌", num), ExcelFunction.GETOBJECT, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼紾", num), ExcelFunction.DB, array, -1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("洼績ᑀ၂D", num), ExcelFunction.PAUSE, array, 0);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("漼稾ቀᙂࡄɆ", num), ExcelFunction.RESUME, array, 0);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("笼派рቂ၄Ɇ\u0748ࡊᑌ", num), ExcelFunction.FREQUENCY, array, 2);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("簼笾Հᝂ\u0a44ࡆՈ\u094a\u0c4cᵎ", num), ExcelFunction.ADDTOOLBAR, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼稾\u0d40قᅄɆᵈъɌ\u034eፐቒݔ", num), ExcelFunction.DELETETOOLBAR, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼䨾㉀㝂⩄⩆\u0f48㹊⍌ⱎ═㩒㩔㥖", num), ExcelFunction.CustomFunction, array, -1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("漼稾ቀقᅄፆوъŌൎၐŒ", num), ExcelFunction.RESETTOOLBAR, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("砼椾@ག၄نᵈ\u0e4a", num), ExcelFunction.EVALUATE, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("稼稾ᕀᝂ\u0a44ࡆՈ\u094a\u0c4cᵎ", num), ExcelFunction.GETTOOLBAR, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("稼稾ᕀᝂ\u0a44ࡆՈ", num), ExcelFunction.GETTOOL, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼漾рག\u0944ๆ\u0748\u0c4a\u0e4cݎᑐၒṔ", num), ExcelFunction.SPELLINGCHECK, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("砼派ፀ\u0c42ᝄ楆ᵈቊᵌ\u0a4e", num), ExcelFunction.ERRORTYPE, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("簼漾ᅀᝂ\u0c44ፆՈ\u0e4a", num), ExcelFunction.APPTITLE, array, 0);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("樼瘾ཀ\u0742\u0a44၆ᵈɊ᥌\u034eᑐ", num), ExcelFunction.WINDOWTITLE, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼績ᝀقᅄࡆو\u074aཌ\u0e4e\u0350", num), ExcelFunction.SAVETOOLBAR, array, 0);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("砼焾@ł\u0944ɆᵈъɌ\u034e", num), ExcelFunction.ENABLETOOL, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("洼派р၂ᙄፆوъŌ", num), ExcelFunction.PRESSTOOL, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("漼稾ـ\u0a42ᙄፆ\u0c48᥊ь\u0b4e", num), ExcelFunction.REGISTERID, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("稼稾ᕀᑂ\u0a44ᕆɈ\u094aɌNᩐ", num), ExcelFunction.GETWORKBOOK, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1),
				new sprᨳ(typeof(spr\u2372), 3)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("簼椾р\u0742Dᅆ", num), ExcelFunction.AVEDEV, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("缼稾ᕀɂ歄\u0346Hᡊ᥌", num), ExcelFunction.BETA_DIST, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("椼ᄾᕀقᙄፆ", num), ExcelFunction.T_TEST, array, 4);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("椼ᄾࡀ\u0d42ፄ楆筈Ὂ", num), ExcelFunction.T_INV_2T, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("砼朾ᅀ\u0c42\u0b44楆\u0d48ɊṌ᭎", num), ExcelFunction.EXPON_DIST, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("缼稾ᕀɂńๆᩈὊ", num), ExcelFunction.BETADIST, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("砼樾ፀ\u0c42لࡆ\u0748ᵊࡌᵎՐ", num), ExcelFunction.EUROCONVERT, array, 5);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("漼稾ـ\u0a42ᙄፆ\u0c48᥊捌\u064eᕐ", num), ExcelFunction.REGISTER_ID, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("洼眾เ\u0d42DፆHࡊ", num), ExcelFunction.PHONETIC, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼渾\u0d40浂ᝄɆᡈṊࡌᱎՐ", num), ExcelFunction.SQL_REQUEST, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("眼瘾ቀ", num), ExcelFunction.JIS, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("稼績\u0c40โф\u0b46\u0748", num), ExcelFunction.GAMMALN, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("缼稾ᕀɂ\u0c44\u0946Ὀ", num), ExcelFunction.BETAINV, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("缼瘾ཀ\u0c42ࡄ\u0346Hᡊ᥌", num), ExcelFunction.BINOMDIST, array, 4);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼眾ࡀ\u0742\u0c44ᑆᵈ", num), ExcelFunction.CHIDIST, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼眾ࡀ\u0a42\u0b44ᅆ", num), ExcelFunction.CHIINV, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼瀾\u0c40ł\u0c44\u0946", num), ExcelFunction.COMBIN, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼瀾ཀՂ\u0c44\u0346\u0c48Պ\u0e4c\u0a4e", num), ExcelFunction.CONFIDENCE, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼派ࡀᝂ\u0744ๆ\u0748ъL", num), ExcelFunction.CRITBINOM, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("砼椾р\u0d42", num), ExcelFunction.EVEN, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("砼朾ᅀ\u0c42\u0b44\u0346Hᡊ᥌", num), ExcelFunction.EXPONDIST, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("笼笾ࡀ၂ᅄ", num), ExcelFunction.FDIST, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("笼瘾ཀᕂ", num), ExcelFunction.FINV, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("笼瘾ቀ\u0b42Dᕆ", num), ExcelFunction.FISHER, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("笼瘾ቀ\u0b42DᕆHՊᭌ", num), ExcelFunction.FISHERINV, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("笼猾เ\u0c42ᝄ", num), ExcelFunction.FLOOR, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("稼績\u0c40โф\u0346Hᡊ᥌", num), ExcelFunction.GAMMADIST, array, 4);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("稼績\u0c40โфๆ\u0748ᵊ", num), ExcelFunction.GAMMAINV, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼稾ࡀག\u0c44\u0946\u0e48", num), ExcelFunction.CEILING, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("甼显ᅀтDࡆшཊьᱎՐ", num), ExcelFunction.HYPGEOMDIST, array, 4);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("焼瀾ـ\u0d42\u0a44ᕆшཊьᱎՐ", num), ExcelFunction.LOGNORMDIST, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("焼瀾ـ\u0a42\u0b44ᅆ", num), ExcelFunction.LOGINV, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("猼稾ـł\u0c44\u0946وي\u094c\u064eɐݒ", num), ExcelFunction.NEGBINOMDIST, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("猼瀾ፀโńๆᩈὊ", num), ExcelFunction.NORMDIST, array, 4);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("猼瀾ፀโᙄ\u0346Hᡊ᥌", num), ExcelFunction.NORMSDIST, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("猼瀾ፀโ\u0c44\u0946Ὀ", num), ExcelFunction.NORMINV, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("猼瀾ፀโᙄๆ\u0748ᵊ", num), ExcelFunction.NORMSINV, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼款@\u0d42ńنᭈཊьᕎᑐ", num), ExcelFunction.STANDARDIZE, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("爼笾Հ", num), ExcelFunction.ODD, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("洼稾ፀโ၄ፆ", num), ExcelFunction.PERMUT, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("洼瀾ࡀ၂ᙄࡆ\u0748", num), ExcelFunction.POISSON, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("椼笾ࡀ၂ᅄ", num), ExcelFunction.TDIST, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("樼稾ࡀł၄\u0b46Ո", num), ExcelFunction.WEIBULL, array, 4);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 3)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼樾\u0c40\u1b42ࡄṆ筈", num), ExcelFunction.SUMXMY2, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 3)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼樾\u0c40\u1b42睄\u0a46၈祊", num), ExcelFunction.SUMX2MY2, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 3)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼樾\u0c40\u1b42睄ᝆ၈祊", num), ExcelFunction.SUMX2PY2, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 3)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼眾ࡀᝂDᑆᵈ", num), ExcelFunction.CHITEST, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 3)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼瀾ፀᅂD\u0b46", num), ExcelFunction.CORREL, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 3)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼瀾ᝀɂᝄ", num), ExcelFunction.COVAR, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), new int[] { 2, 3, 3 })
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("笼瀾ፀقلنᩈὊ", num), ExcelFunction.FORECAST, array, 3);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 3)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("笼款р၂ᅄ", num), ExcelFunction.FTEST, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 3)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼焾ᕀقᝄц\u0c48ᭊ᥌", num), ExcelFunction.INTERCEPT, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 3)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("洼稾@ᅂᙄࡆ\u0748", num), ExcelFunction.PEARSON, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 3)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("漼氾၀", num), ExcelFunction.RSQ, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 3)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼款рᩂᵄ", num), ExcelFunction.STEYX, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 3)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼猾เፂD", num), ExcelFunction.SLOPE, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 3)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("椼款р၂ᅄ", num), ExcelFunction.TTEST, array, 4);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), new int[] { 3, 3, 2 })
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("洼派เł", num), ExcelFunction.PROB, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼稾ᝀ၂ᑄ", num), ExcelFunction.DEVSQ, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("稼稾เโDن\u0748", num), ExcelFunction.GEOMEAN, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("甼績ፀโDن\u0748", num), ExcelFunction.HARMEAN, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼樾\u0c40၂ᑄ", num), ExcelFunction.SUMSQ, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(spr\u2372), 3),
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("瘼樾ፀᝂ", num), ExcelFunction.KURT, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼琾рᑂ", num), ExcelFunction.SKEW, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1),
				new sprᨳ(typeof(spr\u2372), 3)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("朼款р၂ᅄ", num), ExcelFunction.ZTEST, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1),
				new sprᨳ(typeof(spr\u2372), 3)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("焼績ፀтD", num), ExcelFunction.LARGE, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼爾@ག\u0944", num), ExcelFunction.SMALL, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), new int[] { 1, 2 })
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("氼樾@ᅂᅄๆՈ\u0e4a", num), ExcelFunction.QUARTILE, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), new int[] { 1, 2 })
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("洼稾ፀBD\u0946ᵈɊŌ\u0a4e", num), ExcelFunction.PERCENTILE, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), new int[] { 1, 2 })
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("洼稾ፀBD\u0946ᵈ᥊\u0c4cŎᩐ", num), ExcelFunction.PERCENTRANK, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 3)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("瀼瀾Հق", num), ExcelFunction.MODE, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 3)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("椼派ࡀโࡄɆࡈՊ", num), ExcelFunction.TRIMMEAN, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("椼瘾ཀᕂ", num), ExcelFunction.TINV, array, 2);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("瀼瀾ᝀ\u0a42DцويL\u0e4eὐ\u1752", num), ExcelFunction.MOVIECOMMAND, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("稼稾ᕀโ\u0a44ᅆH\u0e4a", num), ExcelFunction.GETMOVIE, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼瀾ཀBфፆ\u0c48Պ\u0c4c᭎ᑐ", num), ExcelFunction.CONCATENATE, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("洼瀾ᙀقᝄ", num), ExcelFunction.POWER, array, 2);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("洼瘾ᝀ\u0c42ᅄن\u0d48ཊ\u094c\u0e4eՐቒ", num), ExcelFunction.PIVOTADDDATA, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("稼稾ᕀፂ\u0c44ᅆوὊ᥌\u0e4eፐὒၔ", num), ExcelFunction.GETPIVOTTABLE, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("稼稾ᕀፂ\u0c44ᅆوὊ\u0b4c\u064eᑐὒᅔ", num), ExcelFunction.GETPIVOTFIELD, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("稼稾ᕀፂ\u0c44ᅆوὊь᭎ᑐṒ", num), ExcelFunction.GETPIVOTITEM, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("漼績Հ\u0a42ф\u0946ᩈ", num), ExcelFunction.RADIANS, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼稾ـᅂDɆᩈ", num), ExcelFunction.DEGREES, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), new int[] { 2, 1 })
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼樾\u0340ᝂ\u0a44ፆࡈ\u074a", num), ExcelFunction.SUBTOTAL, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), new int[] { 1, 2, 1 })
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼樾\u0c40\u0a42\u0344", num), ExcelFunction.SUMIF, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), new int[] { 1, 2 })
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼瀾ᑀ\u0d42ᅄๆ\u0f48", num), ExcelFunction.COUNTIF, array, 2);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("縼瀾ᑀ\u0d42ᅄՆՈ\u0a4a\u034cю", num), ExcelFunction.COUNTBLANK, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼簾р\u0d42фᕆHъ\u0a4c\u0a4eՐ", num), ExcelFunction.SCENARIOGET, array, 0);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("爼漾ᕀ\u0a42\u0a44\u0946ᩈ\u074aьᱎՐRቔቖ൘", num), ExcelFunction.OPTIONSLISTSGET, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("琼氾ᅀโᅄ", num), ExcelFunction.ISPMT, array, 4);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼績ᕀقńๆ\u0f48", num), ExcelFunction.DATEDIF, array, 3);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("礼績ᕀقᙄፆᭈɊ\u034cࡎ", num), ExcelFunction.DATESTRING, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("猼樾\u0c40łDᕆᩈὊὌ\u064eὐᑒ", num), ExcelFunction.NUMBERSTRING, array, 1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("漼瀾\u0c40ɂ\u0b44", num), ExcelFunction.ROMAN, array, -1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("爼漾р\u0d42ńๆࡈ\u074aɌࡎ", num), ExcelFunction.OPENDIALOG, array, 1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼績ᝀقńๆࡈ\u074aɌࡎ", num), ExcelFunction.SAVEDIALOG, array, 0);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("稼稾ᕀፂ\u0c44ᅆوὊ\u094c\u0e4eՐቒ", num), ExcelFunction.GETPIVOTDATA, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 2)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("甼显ᅀقᝄ\u0b46HՊ\u064c", num), ExcelFunction.HYPERLINK, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("簼椾рᅂфF\u0c48\u0a4a", num), ExcelFunction.AVERAGEA, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1),
				new sprᨳ(typeof(spr\u2372), 3)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("瀼績᥀ɂ", num), ExcelFunction.MAXA, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1),
				new sprᨳ(typeof(spr\u2372), 3)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("瀼瘾ཀɂ", num), ExcelFunction.MINA, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼款Հقፄᝆࡈ", num), ExcelFunction.STDEVPA, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("欼績ፀፂф", num), ExcelFunction.VARPA, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("渼款Հقፄن", num), ExcelFunction.STDEVA, array, -1);
			array = new sprᨳ[]
			{
				new sprᨳ(typeof(sprᦊ), 1)
			};
			FormulaUtil.ᜁ(RecordTableEnumerator.b("欼績ፀɂ", num), ExcelFunction.VARA, array, -1);
			array = new sprᨳ[0];
			FormulaUtil.ᜁ(RecordTableEnumerator.b("猼瀾ཀق", num), ExcelFunction.NONE, array, -1);
		}

		// Token: 0x06005F2E RID: 24366 RVA: 0x003BEBBC File Offset: 0x003BDBBC
		private static void ᜁ()
		{
			for (;;)
			{
				IL_0000:
				for (;;)
				{
					IL_003C:
					Type[] array = spr\u17FF.ᜑ;
					int num = 0;
					int num2 = array.Length;
					int num3 = 3;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0000;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							switch (num3)
							{
							case 0:
								return;
							case 1:
								goto IL_0052;
							case 2:
								if (num >= num2)
								{
									num3 = 0;
									continue;
								}
								FormulaUtil.ᜀ(array[num]);
								num++;
								num3 = 1;
								continue;
							case 3:
								goto IL_0052;
							}
							goto IL_003C;
							IL_0052:
							num3 = 2;
							break;
						}
					}
				}
			}
		}

		// Token: 0x06005F2F RID: 24367 RVA: 0x003BEC54 File Offset: 0x003BDC54
		private static void ᜀ(Type A_0)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					for (;;)
					{
						object[] customAttributes = A_0.GetCustomAttributes(typeof(spr\u1CD7), false);
						int num = 0;
						int num2 = customAttributes.Length;
						int num3 = 2;
						for (;;)
						{
							switch (num3)
							{
							case 0:
								goto IL_0070;
							case 1:
								return;
							case 2:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									goto IL_0070;
								}
								break;
							case 3:
							{
								if (num >= num2)
								{
									num3 = 1;
									continue;
								}
								if (true)
								{
								}
								spr\u1CD7 spr_u1CD = customAttributes[num] as spr\u1CD7;
								ConstructorInfo constructor = A_0.GetConstructor(new Type[] { typeof(string) });
								FormulaUtil.ErrorNameToConstructor.Add(spr_u1CD.ᜁ(), constructor);
								FormulaUtil.\u1716.Add(spr_u1CD.ᜀ(), spr_u1CD.ᜁ());
								FormulaUtil.\u1717.Add(spr_u1CD.ᜁ(), spr_u1CD.ᜀ());
								num++;
								num3 = 0;
								continue;
							}
							}
							break;
							IL_0070:
							num3 = 3;
						}
					}
				}
				return;
			}
		}

		// Token: 0x06005F30 RID: 24368 RVA: 0x003BED70 File Offset: 0x003BDD70
		private void ᜀ()
		{
			switch (0)
			{
			default:
				for (;;)
				{
					if (true)
					{
					}
					int num = this.ᜣ.Length;
					int num2 = 0;
					int num3 = 10;
					for (;;)
					{
						string[] array;
						int num8;
						string[] array2;
						switch (num3)
						{
						case 0:
							num2++;
							num3 = 8;
							continue;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0129;
							default:
								goto IL_0207;
							}
							break;
						case 2:
							goto IL_00D9;
						case 3:
						{
							int num4;
							int num5;
							if (num4 >= num5)
							{
								num3 = 0;
								continue;
							}
							this.ᜤ[this.ᜣ[num2][num4]] = num2;
							num4++;
							num3 = 4;
							continue;
						}
						case 4:
							goto IL_01AC;
						case 5:
							goto IL_01AC;
						case 6:
						{
							int num6 = 0;
							int num7 = 0;
							array = null;
							num8 = num - 1;
							num3 = 13;
							continue;
						}
						case 7:
							goto IL_017B;
						case 8:
							goto IL_01CD;
						case 9:
						{
							if (num8 < 0)
							{
								num3 = 1;
								continue;
							}
							int num7 = this.ᜣ[num8].Length;
							int num6;
							num6 += num7;
							array2 = new string[num6];
							num3 = 11;
							continue;
						}
						case 10:
							goto IL_01CD;
						case 11:
							if (num8 < num - 1)
							{
								num3 = 14;
								continue;
							}
							goto IL_00D9;
						case 12:
						{
							if (num2 >= num)
							{
								num3 = 6;
								continue;
							}
							int num4 = 0;
							int num5 = this.ᜣ[num2].Length;
							goto IL_0129;
						}
						case 13:
							goto IL_017B;
						case 14:
						{
							int num7;
							array.CopyTo(array2, num7);
							num3 = 2;
							continue;
						}
						}
						break;
						IL_00D9:
						this.ᜣ[num8].CopyTo(array2, 0);
						this.ᜥ[num8] = FormulaUtil.ᜀ(array2);
						array = array2;
						num8--;
						num3 = 7;
						continue;
						IL_0129:
						num3 = 5;
						continue;
						IL_017B:
						num3 = 9;
						continue;
						IL_01AC:
						num3 = 3;
						continue;
						IL_01CD:
						num3 = 12;
					}
				}
				IL_0207:
				if (false)
				{
				}
				return;
			}
		}

		// Token: 0x06005F31 RID: 24369 RVA: 0x003BEF8C File Offset: 0x003BDF8C
		private static SortedList ᜀ(string[] A_0)
		{
			int num = 18;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00B7;
				case 1:
				{
					int num3;
					int num4;
					if (num3 >= num4)
					{
						num2 = 2;
						continue;
					}
					if (true)
					{
					}
					SortedList sortedList;
					sortedList.Add(A_0[num3], null);
					num3++;
					num2 = 4;
					continue;
				}
				case 2:
				{
					SortedList sortedList;
					return sortedList;
				}
				case 4:
					goto IL_00B7;
				case 5:
					goto IL_003C;
				}
				if (A_0 == null)
				{
					num2 = 5;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (false)
					{
					}
					int num4 = A_0.Length;
					SortedList sortedList = new SortedList(new StringComparer(), num4);
					int num3 = 0;
					num2 = 0;
					continue;
				}
				}
				IL_00B7:
				num2 = 1;
			}
			IL_003C:
			throw new ArgumentNullException(RecordTableEnumerator.b("⥇㡉㹋ᵍ\u244f⁑㵓㡕㽗⥙", num));
		}

		// Token: 0x06005F32 RID: 24370 RVA: 0x003BF070 File Offset: 0x003BE070
		internal Ptg[] ᜀ(string A_0, int A_1, int A_2, IWorksheet A_3)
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
			Ptg[] array = this.ᜀ(A_0, A_3, null);
			IWorkbook workbook = A_3.Workbook;
			return this.ᜀ(array, A_1, A_2, workbook);
		}

		// Token: 0x06005F33 RID: 24371 RVA: 0x003BF0C8 File Offset: 0x003BE0C8
		internal Ptg[] ᜀ(Ptg[] A_0, int A_1, int A_2, IWorkbook A_3)
		{
			int num = 2;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
					return A_0;
				case 1:
				{
					int num3;
					if (num2 >= num3)
					{
						num = 0;
						continue;
					}
					sprẄ sprẄ = A_0[num2] as sprẄ;
					num = 6;
					continue;
				}
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 3:
				{
					if (true)
					{
					}
					int num3 = A_0.Length;
					num2 = 0;
					num = 8;
					continue;
				}
				case 4:
					goto IL_0068;
				case 5:
					goto IL_00B0;
				case 6:
				{
					sprẄ sprẄ;
					if (sprẄ == null)
					{
						num = 7;
						continue;
					}
					goto IL_0068;
				}
				case 7:
					A_0[num2] = A_0[num2].ConvertPtgToNPtg(A_3, A_1 - 1, A_2 - 1);
					num = 4;
					continue;
				case 8:
					goto IL_00B0;
				}
				if (A_0 != null)
				{
					num = 3;
					continue;
				}
				break;
				IL_0068:
				num2++;
				num = 5;
				continue;
				IL_00B0:
				num = 1;
			}
			return A_0;
		}

		// Token: 0x06005F34 RID: 24372 RVA: 0x003BF1C8 File Offset: 0x003BE1C8
		internal Ptg[] ᜃ(string A_0)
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
			return this.ᜀ(A_0, null, null);
		}

		// Token: 0x06005F35 RID: 24373 RVA: 0x003BF20C File Offset: 0x003BE20C
		internal Ptg[] ᜀ(string A_0, IWorksheet A_1, Dictionary<string, string> A_2)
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
			return this.ᜁ(A_0, A_1, null, 0, A_2, ParseFormulaOptions.RootLevel, 0, 0);
		}

		// Token: 0x06005F36 RID: 24374 RVA: 0x003BF258 File Offset: 0x003BE258
		internal Ptg[] ᜀ(string A_0, IWorksheet A_1, Dictionary<string, string> A_2, int A_3, int A_4, bool A_5)
		{
			int num = 3;
			for (;;)
			{
				IL_000A:
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					num = 1;
					continue;
				case 1:
					goto IL_0070;
				case 2:
					goto IL_005C;
				}
				while (A_5)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					if (false)
					{
					}
					num = 2;
					goto IL_000A;
				}
				num = 0;
			}
			IL_005C:
			ParseFormulaOptions parseFormulaOptions = ParseFormulaOptions.RootLevel | ParseFormulaOptions.UseR1C1;
			goto IL_0073;
			IL_0070:
			parseFormulaOptions = ParseFormulaOptions.RootLevel;
			IL_0073:
			ParseFormulaOptions parseFormulaOptions2 = parseFormulaOptions;
			ParseParameters parseParameters = new ParseParameters(A_1, A_2, A_5, A_3, A_4, this, this.ᜡ);
			this.ᜨ.ᜁ(A_0, null, 0, parseFormulaOptions2, parseParameters);
			return this.ᜨ.ᜀ().ToArray();
		}

		// Token: 0x06005F37 RID: 24375 RVA: 0x003BF310 File Offset: 0x003BE310
		internal Ptg[] ᜁ(string A_0, IWorksheet A_1, Dictionary<Type, sprᨳ> A_2, int A_3, Dictionary<string, string> A_4, ParseFormulaOptions A_5, int A_6, int A_7)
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
			bool flag = (A_5 & ParseFormulaOptions.UseR1C1) != ParseFormulaOptions.None;
			ParseParameters parseParameters = new ParseParameters(A_1, A_4, flag, A_6, A_7, this, this.ᜡ);
			this.ᜨ.ᜁ(A_0, A_2, A_3, A_5, parseParameters);
			return this.ᜨ.ᜀ().ToArray();
		}

		// Token: 0x06005F38 RID: 24376 RVA: 0x003BF390 File Offset: 0x003BE390
		public string GetLeftUnaryOperand(string strFormula, int OpIndex)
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
			return FormulaUtil.GetOperand(strFormula, OpIndex, this.ᜤ, true);
		}

		// Token: 0x06005F39 RID: 24377 RVA: 0x003BF3DC File Offset: 0x003BE3DC
		public string GetRightUnaryOperand(string strFormula, int OpIndex)
		{
			string text;
			for (;;)
			{
				if (true)
				{
				}
				text = FormulaUtil.GetOperand(strFormula, OpIndex, this.ᜤ, false);
				int length = text.Length;
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return text;
					case 1:
						text = '%' + text.Substring(0, length - 1);
						num = 0;
						continue;
					case 2:
						num = 3;
						continue;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return text;
						default:
							if (false)
							{
							}
							if (text[length - 1] == '%')
							{
								num = 1;
								continue;
							}
							return text;
						}
						break;
					case 4:
						if (length > 0)
						{
							num = 2;
							continue;
						}
						return text;
					}
					break;
				}
			}
			return text;
		}

		// Token: 0x06005F3A RID: 24378 RVA: 0x003BF4A8 File Offset: 0x003BE4A8
		public string GetRightBinaryOperand(string strFormula, int iFirstChar, string operation)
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
			int num = (int)this.ᜤ[operation];
			return FormulaUtil.GetOperand(strFormula, iFirstChar - 1, this.ᜥ[num], false);
		}

		// Token: 0x06005F3B RID: 24379 RVA: 0x003BF508 File Offset: 0x003BE508
		public string GetFunctionOperand(string strFormula, int iFirstChar)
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
			SortedList sortedList = FormulaUtil.ᜀ(new string[] { this.OperandsSeparator });
			return FormulaUtil.GetOperand(strFormula, iFirstChar, sortedList, false);
		}

		// Token: 0x06005F3C RID: 24380 RVA: 0x003BF564 File Offset: 0x003BE564
		[CLSCompliant(false)]
		internal string ᜀ(spr᱒ A_0)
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
			return this.ᜀ(A_0, false);
		}

		// Token: 0x06005F3D RID: 24381 RVA: 0x003BF5A8 File Offset: 0x003BE5A8
		[CLSCompliant(false)]
		internal string ᜀ(spr᱒ A_0, bool A_1)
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
			Ptg[] array = A_0.ᜑ();
			return this.ᜀ(array, A_0.\u1714(), A_0.\u1713(), A_1, false);
		}

		// Token: 0x06005F3E RID: 24382 RVA: 0x003BF600 File Offset: 0x003BE600
		[CLSCompliant(false)]
		internal string ᜀ(spr\u2614 A_0)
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
			Ptg[] array = A_0.ᜄ();
			return this.ᜀ(array, 0, 0, false, false);
		}

		// Token: 0x06005F3F RID: 24383 RVA: 0x003BF650 File Offset: 0x003BE650
		[CLSCompliant(false)]
		internal string ᜀ(spr\u2614 A_0, int A_1, int A_2)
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
			return this.ᜀ(A_0, A_1, A_2, false, false);
		}

		// Token: 0x06005F40 RID: 24384 RVA: 0x003BF698 File Offset: 0x003BE698
		[CLSCompliant(false)]
		internal string ᜀ(spr\u2614 A_0, int A_1, int A_2, bool A_3, bool A_4)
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
			Ptg[] array = A_0.ᜄ();
			return this.ᜀ(array, A_1, A_2, A_3, A_4);
		}

		// Token: 0x06005F41 RID: 24385 RVA: 0x003BF6E8 File Offset: 0x003BE6E8
		internal string ᜁ(Ptg[] A_0)
		{
			while (A_0 == null)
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
					if (true)
					{
					}
					return null;
				}
			}
			return this.ᜀ(A_0, 0, 0, false, false);
		}

		// Token: 0x06005F42 RID: 24386 RVA: 0x003BF738 File Offset: 0x003BE738
		internal string ᜀ(Ptg[] A_0, int A_1, int A_2, bool A_3, bool A_4)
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
			return this.ᜀ(A_0, A_1, A_2, A_3, null, A_4);
		}

		// Token: 0x06005F43 RID: 24387 RVA: 0x003BF784 File Offset: 0x003BE784
		internal string ᜀ(Ptg[] A_0, int A_1, int A_2, bool A_3, NumberFormatInfo A_4, bool A_5)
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
			return this.ᜀ(A_0, A_1, A_2, A_3, A_4, false, A_5, null);
		}

		// Token: 0x06005F44 RID: 24388 RVA: 0x003BF7D0 File Offset: 0x003BE7D0
		internal string ᜀ(Ptg[] A_0, int A_1, int A_2, bool A_3, NumberFormatInfo A_4, bool A_5, bool A_6, IWorksheet A_7)
		{
			switch (0)
			{
			default:
			{
				int num = 6;
				for (;;)
				{
					if (true)
					{
					}
					string text;
					Stack<object> stack;
					int num2;
					int num3;
					Ptg ptg;
					spr\u2086 spr_u;
					string text2;
					switch (num)
					{
					case 0:
						text += stack.Pop().ToString();
						num = 14;
						continue;
					case 1:
						goto IL_0152;
					case 2:
						goto IL_0110;
					case 3:
						goto IL_0251;
					case 4:
						goto IL_0110;
					case 5:
						if (stack.Count != 0)
						{
							num = 0;
							continue;
						}
						return text;
					case 7:
						num = 21;
						continue;
					case 8:
						if (num2 >= num3)
						{
							num = 18;
							continue;
						}
						ptg = A_0[num2];
						num = 17;
						continue;
					case 9:
						text2 = spr_u.ᜀ(this, A_1, A_2, A_3);
						num = 20;
						continue;
					case 10:
						goto IL_008F;
					case 11:
						if (A_4 == null)
						{
							num = 19;
							continue;
						}
						goto IL_01BC;
					case 12:
						goto IL_020F;
					case 13:
						goto IL_01BC;
					case 14:
						return text;
					case 15:
						if (A_5)
						{
							num = 7;
							continue;
						}
						goto IL_00D5;
					case 16:
						goto IL_020F;
					case 17:
					{
						if (!ptg.IsOperation)
						{
							num = 3;
							continue;
						}
						sprឯ sprឯ = (sprឯ)ptg;
						sprឯ.ᜀ(this, stack, A_6);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0251;
						default:
							if (false)
							{
							}
							num = 16;
							continue;
						}
						break;
					}
					case 18:
						num = 5;
						continue;
					case 19:
						A_4 = this.ᜠ;
						num = 13;
						continue;
					case 20:
						goto IL_0152;
					case 21:
						if (spr_u != null)
						{
							num = 9;
							continue;
						}
						goto IL_00D5;
					}
					if (A_0 == null)
					{
						num = 10;
						continue;
					}
					num = 11;
					continue;
					IL_00D5:
					text2 = ptg.ToString(this, A_1, A_2, A_3, A_4, A_6, A_7);
					num = 1;
					continue;
					IL_0110:
					num = 8;
					continue;
					IL_0152:
					FormulaUtil.PushOperandToStack(stack, text2);
					num = 12;
					continue;
					IL_01BC:
					A_0 = FormulaUtil.ᜀ(A_0);
					text = string.Empty;
					stack = new Stack<object>();
					num2 = 0;
					num3 = A_0.Length;
					num = 4;
					continue;
					IL_020F:
					num2++;
					num = 2;
					continue;
					IL_0251:
					spr_u = ptg as spr\u2086;
					num = 15;
				}
				IL_008F:
				return null;
			}
			}
		}

		// Token: 0x06005F45 RID: 24389 RVA: 0x003BFA7C File Offset: 0x003BEA7C
		internal void ᜃ(Ptg[] A_0)
		{
			int num = 9;
			switch (0)
			{
			default:
			{
				int num2 = 10;
				for (;;)
				{
					int num3;
					int num4;
					switch (num2)
					{
					case 0:
						if (this.ᜡ.Version != ExcelVersion.Version2010)
						{
							goto IL_009C;
						}
						goto IL_00DD;
					case 1:
						if (true)
						{
						}
						goto IL_00BB;
					case 2:
						num2 = 0;
						continue;
					case 3:
					{
						spr\u1B43 spr_u1B;
						if (FormulaUtil.ᜁ(spr_u1B.ᜑ()))
						{
							num2 = 2;
							continue;
						}
						goto IL_00DD;
					}
					case 4:
					{
						spr\u1B43 spr_u1B;
						if (spr_u1B == null)
						{
							goto IL_00DD;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009C;
						default:
							if (false)
							{
							}
							num2 = 9;
							continue;
						}
						break;
					}
					case 5:
					{
						if (num3 >= num4)
						{
							num2 = 7;
							continue;
						}
						Ptg ptg = A_0[num3];
						spr\u1B43 spr_u1B = ptg as spr\u1B43;
						num2 = 4;
						continue;
					}
					case 6:
						goto IL_00BB;
					case 7:
						return;
					case 8:
						goto IL_00A5;
					case 9:
						num2 = 3;
						continue;
					case 11:
						return;
					}
					if (A_0 == null)
					{
						num2 = 11;
						continue;
					}
					num3 = 0;
					num4 = A_0.Length;
					num2 = 6;
					continue;
					IL_009C:
					num2 = 8;
					continue;
					IL_00BB:
					num2 = 5;
					continue;
					IL_00DD:
					num3++;
					num2 = 1;
				}
				return;
				IL_00A5:
				throw new NotSupportedException(RecordTableEnumerator.b("款⥀♂敄ⅆ♈㥊⁌㩎㵐㉒畔㹖⩘筚㍜ぞᕠ䍢ᙤቦᥨ᭪ɬᵮհᙲᅴ坶ၸᕺ嵼\u0b7e\ue980\uea82\uf684Ꞇ\udf88\uee8aﾌﲎ\uf890ﲒﮔ", num));
			}
			}
		}

		// Token: 0x06005F46 RID: 24390 RVA: 0x003BFBF0 File Offset: 0x003BEBF0
		public List<string> SplitArray(string strFormula, string strSeparator)
		{
			int num = 15;
			switch (0)
			{
			default:
			{
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_00B4;
					case 2:
						goto IL_010E;
					case 3:
					{
						List<string> list;
						return list;
					}
					case 4:
						if (strFormula.Length == 0)
						{
							num2 = 2;
							continue;
						}
						goto IL_0113;
					case 5:
						goto IL_0058;
					case 6:
						goto IL_00B4;
					case 7:
					{
						int num3;
						int length;
						if (num3 >= length)
						{
							num2 = 3;
							continue;
						}
						SortedList sortedList;
						string operand = FormulaUtil.GetOperand(strFormula, num3, sortedList, false);
						num3 += operand.Length + 1;
						List<string> list;
						list.Add(operand);
						num2 = 1;
						continue;
					}
					}
					if (strFormula == null)
					{
						num2 = 5;
						continue;
					}
					num2 = 4;
					continue;
					IL_00B4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
					{
						IL_0113:
						List<string> list = new List<string>();
						SortedList sortedList = new SortedList(1);
						sortedList.Add(strSeparator, null);
						int num3 = -1;
						int length = strFormula.Length;
						num2 = 6;
						break;
					}
					default:
						if (false)
						{
						}
						num2 = 7;
						break;
					}
				}
				IL_0058:
				if (true)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("㙄㍆㭈\u0d4a≌㵎㱐♒㥔㙖", num));
				IL_010E:
				throw new ArgumentException(RecordTableEnumerator.b("㙄㍆㭈\u0d4a≌㵎㱐♒㥔㙖祘癚絜ⱞᕠᅢ\u0c64०\u0e68䭪\u0e6c\u0e6eὰᵲ\u1a74Ͷ奸\u197a\u187c彾\ue480\uee82\uf584\uf386\uf088", num));
			}
			}
		}

		// Token: 0x06005F47 RID: 24391 RVA: 0x003BFD4C File Offset: 0x003BED4C
		internal bool ᜀ(Ptg A_0, int[] A_1)
		{
			switch (0)
			{
			default:
			{
				int num = 13;
				bool flag;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						int num2;
						int num3;
						if (num2 != num3)
						{
							num = 1;
							continue;
						}
						return flag;
					}
					case 1:
					{
						int num3;
						spr\u25A0 spr_u25A;
						spr_u25A.ᜀ((ushort)(num3 + 1));
						flag = true;
						num = 12;
						continue;
					}
					case 2:
						if (FormulaUtil.ᜀ(FormulaUtil.\u171C, A_0.TokenCode) != -1)
						{
							num = 11;
							continue;
						}
						return flag;
					case 3:
					{
						spr\u1B76 spr_u1B;
						int num4;
						spr_u1B.ᜀ((ushort)(num4 + 1));
						flag = true;
						num = 9;
						continue;
					}
					case 4:
						if (FormulaUtil.ᜀ(FormulaUtil.\u171D, A_0.TokenCode) != -1)
						{
							num = 6;
							continue;
						}
						num = 2;
						continue;
					case 5:
					{
						spr\u1B76 spr_u1B;
						int num5 = (int)(spr_u1B.ᜂ() - 1);
						int num4 = A_1[num5];
						num = 8;
						continue;
					}
					case 6:
					{
						if (true)
						{
						}
						spr\u25A0 spr_u25A = (spr\u25A0)A_0;
						int num2 = (int)(spr_u25A.ᜀ() - 1);
						int num3 = A_1[num2];
						num = 0;
						continue;
					}
					case 7:
						return false;
					case 8:
					{
						int num4;
						int num5;
						if (num4 != num5)
						{
							num = 3;
							continue;
						}
						return flag;
					}
					case 9:
						goto IL_0133;
					case 10:
					{
						spr\u1B76 spr_u1B;
						if (this.ᜡ.IsLocalReference((int)spr_u1B.ᜃ()))
						{
							num = 5;
							continue;
						}
						return flag;
					}
					case 11:
					{
						spr\u1B76 spr_u1B = (spr\u1B76)A_0;
						num = 10;
						continue;
					}
					case 12:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00DF;
						default:
							goto IL_0199;
						}
						break;
					}
					if (A_0 == null)
					{
						num = 7;
						continue;
					}
					IL_00DF:
					flag = false;
					num = 4;
				}
				return false;
				IL_0133:
				return flag;
				IL_0199:
				if (false)
				{
				}
				return flag;
			}
			}
		}

		// Token: 0x06005F48 RID: 24392 RVA: 0x003BFF30 File Offset: 0x003BEF30
		internal bool ᜀ(Ptg A_0, IDictionary<int, int> A_1)
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				int num2 = 15;
				bool flag;
				for (;;)
				{
					int num3;
					int num6;
					int num7;
					int num8;
					switch (num2)
					{
					case 0:
					{
						int num4;
						num3 = A_1[num4];
						goto IL_01F1;
					}
					case 1:
					{
						int num5;
						if (num5 != num6)
						{
							num2 = 7;
							continue;
						}
						return flag;
					}
					case 2:
					{
						int num4;
						if (!A_1.ContainsKey(num4))
						{
							num2 = 11;
							continue;
						}
						num2 = 0;
						continue;
					}
					case 3:
					{
						int num4;
						num3 = num4;
						goto IL_01F1;
					}
					case 4:
					{
						int num5;
						num7 = num5;
						goto IL_0278;
					}
					case 5:
						num2 = 4;
						continue;
					case 6:
						if (FormulaUtil.ᜀ(FormulaUtil.\u171C, A_0.TokenCode) != -1)
						{
							num2 = 8;
							continue;
						}
						return flag;
					case 7:
					{
						spr\u25A0 spr_u25A;
						spr_u25A.ᜀ((ushort)(num6 + 1));
						flag = true;
						num2 = 21;
						continue;
					}
					case 8:
					{
						spr\u1B76 spr_u1B = (spr\u1B76)A_0;
						num2 = 10;
						continue;
					}
					case 9:
					{
						int num5;
						if (!A_1.ContainsKey(num5))
						{
							num2 = 5;
							continue;
						}
						num2 = 14;
						continue;
					}
					case 10:
					{
						spr\u1B76 spr_u1B;
						if (this.ᜡ.IsLocalReference((int)spr_u1B.ᜃ()))
						{
							num2 = 12;
							continue;
						}
						return flag;
					}
					case 11:
						num2 = 3;
						continue;
					case 12:
					{
						spr\u1B76 spr_u1B;
						int num4 = (int)(spr_u1B.ᜂ() - 1);
						num2 = 2;
						continue;
					}
					case 13:
					{
						int num4;
						if (num8 != num4)
						{
							num2 = 18;
							continue;
						}
						return flag;
					}
					case 14:
					{
						int num5;
						num7 = A_1[num5];
						goto IL_0278;
					}
					case 16:
						if (FormulaUtil.ᜀ(FormulaUtil.\u171D, A_0.TokenCode) != -1)
						{
							num2 = 20;
							continue;
						}
						num2 = 6;
						continue;
					case 17:
						goto IL_0090;
					case 18:
					{
						spr\u1B76 spr_u1B;
						spr_u1B.ᜀ((ushort)(num8 + 1));
						flag = true;
						num2 = 19;
						continue;
					}
					case 19:
						goto IL_01B5;
					case 20:
					{
						spr\u25A0 spr_u25A = (spr\u25A0)A_0;
						int num5 = (int)(spr_u25A.ᜀ() - 1);
						num2 = 9;
						continue;
					}
					case 21:
						return flag;
					}
					if (A_0 == null)
					{
						num2 = 17;
						continue;
					}
					flag = false;
					num2 = 16;
					continue;
					IL_01F3:
					num2 = 13;
					continue;
					IL_0278:
					num6 = num7;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01F3;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					IL_01F1:
					num8 = num3;
					goto IL_01F3;
				}
				IL_0090:
				throw new ArgumentNullException(RecordTableEnumerator.b("〿㙁⍃", num));
				IL_01B5:
				if (true)
				{
				}
				return flag;
			}
			}
		}

		// Token: 0x06005F49 RID: 24393 RVA: 0x003C01F4 File Offset: 0x003BF1F4
		internal bool ᜀ(Ptg[] A_0, IDictionary<int, int> A_1)
		{
			int num = 14;
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_009B;
				case 1:
					goto IL_00D0;
				case 2:
				{
					int num3;
					int num4;
					if (num3 >= num4)
					{
						num2 = 5;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00E4;
					default:
					{
						if (false)
						{
						}
						bool flag;
						flag |= this.ᜀ(A_0[num3], A_1);
						num3++;
						num2 = 0;
						continue;
					}
					}
					break;
				}
				case 3:
				{
					if (A_1 == null)
					{
						num2 = 1;
						continue;
					}
					bool flag = false;
					int num3 = 0;
					int num4 = A_0.Length;
					goto IL_00E4;
				}
				case 5:
				{
					bool flag;
					return flag;
				}
				case 6:
					goto IL_009B;
				case 7:
					return false;
				}
				if (A_0 == null)
				{
					if (true)
					{
					}
					num2 = 7;
					continue;
				}
				num2 = 3;
				continue;
				IL_009B:
				num2 = 2;
				continue;
				IL_00E4:
				num2 = 6;
			}
			return false;
			IL_00D0:
			throw new ArgumentNullException(RecordTableEnumerator.b("⁃⽅⭇щ⥋㥍᥏㱑こ㍕⁗", num));
		}

		// Token: 0x06005F4A RID: 24394 RVA: 0x003C02F4 File Offset: 0x003BF2F4
		internal bool ᜁ(Ptg[] A_0, int[] A_1)
		{
			int num = 19;
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00D0;
				case 1:
				{
					bool flag;
					return flag;
				}
				case 2:
					goto IL_009B;
				case 3:
					return false;
				case 4:
					goto IL_009B;
				case 5:
				{
					if (A_1 == null)
					{
						num2 = 0;
						continue;
					}
					bool flag = false;
					int num3 = 0;
					int num4 = A_0.Length;
					goto IL_00E4;
				}
				case 6:
				{
					int num3;
					int num4;
					if (num3 >= num4)
					{
						num2 = 1;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00E4;
					default:
					{
						if (false)
						{
						}
						bool flag;
						flag |= this.ᜀ(A_0[num3], A_1);
						num3++;
						num2 = 2;
						continue;
					}
					}
					break;
				}
				}
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 5;
				continue;
				IL_009B:
				num2 = 6;
				continue;
				IL_00E4:
				num2 = 4;
			}
			return false;
			IL_00D0:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("⡈㥊㽌Ŏ㑐\u2452᱔㥖㵘㹚╜", num));
		}

		// Token: 0x06005F4B RID: 24395 RVA: 0x003C03F4 File Offset: 0x003BF3F4
		public void SetSeparators(char operandsSeparator, char arrayRowsSeparator)
		{
			if (true)
			{
			}
			switch (0)
			{
			default:
			{
				string text;
				string text2;
				for (;;)
				{
					text = operandsSeparator.ToString();
					text2 = arrayRowsSeparator.ToString();
					int num = 2;
					for (;;)
					{
						int num2;
						int num3;
						string[] array;
						string[] array2;
						switch (num)
						{
						case 0:
							num = 6;
							continue;
						case 1:
							return;
						case 2:
							if (text == this.ᜧ)
							{
								num = 0;
								continue;
							}
							goto IL_009D;
						case 3:
							goto IL_0141;
						case 4:
						{
							if (num2 >= num3)
							{
								goto IL_0156;
							}
							SortedList sortedList = this.ᜥ[num2];
							this.ᜀ(sortedList, array, array2);
							num2++;
							num = 3;
							continue;
						}
						case 5:
							goto IL_0141;
						case 6:
							if (text2 == this.ᜦ)
							{
								num = 1;
								continue;
							}
							goto IL_009D;
						case 7:
							goto IL_0162;
						}
						break;
						IL_009D:
						array = new string[] { this.ᜧ, this.ᜦ };
						array2 = new string[] { text, text2 };
						this.ᜀ(this.ᜤ, array, array2);
						num2 = 0;
						num3 = this.ᜥ.Length;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_0156:
							num = 7;
							continue;
						default:
							if (false)
							{
							}
							num = 5;
							continue;
						}
						IL_0141:
						num = 4;
					}
				}
				return;
				IL_0162:
				this.ᜧ = text;
				this.ᜦ = text2;
				this.ᜨ.ᜀ(operandsSeparator, arrayRowsSeparator);
				return;
			}
			}
		}

		// Token: 0x06005F4C RID: 24396 RVA: 0x003C058C File Offset: 0x003BF58C
		private void ᜀ(IDictionary A_0, string[] A_1, string[] A_2)
		{
			int num = 11;
			switch (0)
			{
			default:
			{
				int num2 = 6;
				for (;;)
				{
					int num3;
					int num4;
					switch (num2)
					{
					case 0:
					{
						object[] array;
						string text;
						array[num3] = A_0[text];
						A_0.Remove(text);
						num2 = 17;
						continue;
					}
					case 1:
						goto IL_020F;
					case 2:
						goto IL_01C8;
					case 3:
					{
						int num5;
						if (num4 >= num5)
						{
							num2 = 14;
							continue;
						}
						goto IL_01A5;
					}
					case 4:
						goto IL_0102;
					case 5:
						num4 = 0;
						num2 = 2;
						continue;
					case 7:
					{
						bool flag;
						if (flag)
						{
							num2 = 0;
							continue;
						}
						goto IL_02A1;
					}
					case 8:
					{
						int num5;
						if (num5 != A_2.Length)
						{
							num2 = 1;
							continue;
						}
						object[] array = new object[num5];
						bool[] array2 = new bool[num5];
						num3 = 0;
						num2 = 9;
						continue;
					}
					case 9:
						goto IL_009F;
					case 10:
						goto IL_01C8;
					case 11:
					{
						int num5;
						if (num3 >= num5)
						{
							num2 = 5;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01A5;
						default:
						{
							if (false)
							{
							}
							string text = A_1[num3];
							bool[] array2;
							bool flag = (array2[num3] = A_0.Contains(text));
							num2 = 7;
							continue;
						}
						}
						break;
					}
					case 12:
						goto IL_015C;
					case 13:
						goto IL_009A;
					case 14:
						return;
					case 15:
						goto IL_0146;
					case 16:
					{
						if (A_2 == null)
						{
							num2 = 4;
							continue;
						}
						int num5 = A_1.Length;
						num2 = 8;
						continue;
					}
					case 17:
						goto IL_02A1;
					case 18:
					{
						bool[] array2;
						if (array2[num4])
						{
							num2 = 21;
							continue;
						}
						goto IL_015C;
					}
					case 19:
						goto IL_009F;
					case 20:
						if (A_1 == null)
						{
							num2 = 15;
							continue;
						}
						num2 = 16;
						continue;
					case 21:
					{
						object[] array;
						A_0.Add(A_2[num4], array[num4]);
						num2 = 12;
						continue;
					}
					}
					if (A_0 == null)
					{
						num2 = 13;
						continue;
					}
					if (true)
					{
					}
					num2 = 20;
					continue;
					IL_009F:
					num2 = 11;
					continue;
					IL_015C:
					num4++;
					num2 = 10;
					continue;
					IL_01A5:
					num2 = 18;
					continue;
					IL_01C8:
					num2 = 3;
					continue;
					IL_02A1:
					num3++;
					num2 = 19;
				}
				IL_009A:
				throw new ArgumentNullException(RecordTableEnumerator.b("ⵀ⩂㙄㍆", num));
				IL_0102:
				throw new ArgumentNullException(RecordTableEnumerator.b("\u2040ㅂ㝄\u0946ⱈ㱊\u064c⩎⡐", num));
				IL_0146:
				throw new ArgumentNullException(RecordTableEnumerator.b("\u2040ㅂ㝄ࡆ╈⽊\u064c⩎⡐", num));
				IL_020F:
				throw new ArgumentException(RecordTableEnumerator.b("\u2040ㅂ㝄ࡆ╈⽊\u064c⩎⡐獒㑔㥖㵘筚㱜ⵞ፠ⵢdၦ≨\u0e6aᑬ佮ᕰᱲ啴\u1976ᙸ\u0f7a嵼᱾\uee80\uf182\uf784\ue286愈ﮊ\ue28c\ue18e\uf590뎒\uf094\uf696滛\uf39a붜\uf09e햠쮢삤햦", num));
			}
			}
		}

		// Token: 0x06005F4D RID: 24397 RVA: 0x003C0850 File Offset: 0x003BF850
		internal static void ᜀ(Ptg[] A_0, bool[] A_1)
		{
			int num = 1;
			for (;;)
			{
				sprẄ sprẄ;
				int num2;
				int num3;
				switch (num)
				{
				case 0:
					goto IL_008A;
				case 2:
					if (sprẄ != null)
					{
						num = 6;
						continue;
					}
					goto IL_0041;
				case 3:
					goto IL_0041;
				case 4:
					return;
				case 5:
					if (num2 >= num3)
					{
						num = 7;
						continue;
					}
					sprẄ = A_0[num2] as sprẄ;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0087;
					default:
						if (false)
						{
						}
						num = 2;
						continue;
					}
					break;
				case 6:
					goto IL_0087;
				case 7:
					return;
				case 8:
					goto IL_008A;
				}
				if (A_0 == null)
				{
					num = 4;
					continue;
				}
				num2 = 0;
				num3 = A_0.Length;
				num = 8;
				continue;
				IL_0041:
				num2++;
				num = 0;
				continue;
				IL_008A:
				num = 5;
				continue;
				IL_0087:
				if (true)
				{
				}
				A_1[(int)sprẄ.ᜁ()] = true;
				num = 3;
			}
		}

		// Token: 0x06005F4E RID: 24398 RVA: 0x003C0944 File Offset: 0x003BF944
		internal static bool ᜀ(Ptg[] A_0, int[] A_1)
		{
			switch (0)
			{
			default:
			{
				bool flag;
				for (;;)
				{
					if (true)
					{
					}
					flag = false;
					int num = 0;
					for (;;)
					{
						int num2;
						int num3;
						switch (num)
						{
						case 0:
							if (A_0 != null)
							{
								num = 2;
								continue;
							}
							return flag;
						case 1:
						{
							sprẄ sprẄ;
							if (sprẄ != null)
							{
								num = 4;
								continue;
							}
							goto IL_005F;
						}
						case 2:
							num2 = 0;
							num3 = A_0.Length;
							num = 7;
							continue;
						case 3:
							return flag;
						case 4:
						{
							sprẄ sprẄ;
							int num4 = (int)sprẄ.ᜁ();
							int num5 = A_1[num4];
							sprẄ.ᜂ((ushort)num5);
							flag = true;
							num = 8;
							continue;
						}
						case 5:
							goto IL_00CE;
						case 6:
							goto IL_00C2;
						case 7:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00CE;
							default:
								if (false)
								{
								}
								goto IL_00C2;
							}
							break;
						case 8:
							goto IL_005F;
						}
						break;
						IL_005F:
						num2++;
						num = 6;
						continue;
						IL_00C2:
						num = 5;
						continue;
						IL_00CE:
						if (num2 >= num3)
						{
							num = 3;
						}
						else
						{
							sprẄ sprẄ = A_0[num2] as sprẄ;
							num = 1;
						}
					}
				}
				return flag;
			}
			}
		}

		// Token: 0x06005F4F RID: 24399 RVA: 0x003C0A68 File Offset: 0x003BFA68
		private Ptg ᜀ(string A_0, IWorksheet A_1, Dictionary<string, string> A_2, ParseFormulaOptions A_3)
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
			return this.ᜀ(A_0, A_1, null, 0, A_2, A_3, 0, 0);
		}

		// Token: 0x06005F50 RID: 24400 RVA: 0x003C0AB4 File Offset: 0x003BFAB4
		private Ptg ᜀ(string A_0, IWorksheet A_1, Dictionary<Type, sprᨳ> A_2, int A_3, Dictionary<string, string> A_4, ParseFormulaOptions A_5, int A_6, int A_7)
		{
			int num = 4;
			switch (0)
			{
			default:
			{
				bool flag;
				string text;
				string text2;
				string text3;
				string text4;
				string text5;
				FormulaToken formulaToken;
				double num3;
				for (;;)
				{
					flag = (A_5 & ParseFormulaOptions.UseR1C1) != ParseFormulaOptions.None;
					int num2 = 18;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num2 = 23;
							continue;
						case 1:
						{
							bool flag2;
							if (!flag2)
							{
								num2 = 39;
								continue;
							}
							goto IL_0193;
						}
						case 2:
							num2 = 10;
							continue;
						case 3:
							goto IL_00F6;
						case 4:
							goto IL_065E;
						case 5:
							goto IL_0193;
						case 6:
							if (A_4 != null)
							{
								num2 = 26;
								continue;
							}
							goto IL_045C;
						case 7:
							A_0 = A_0.Replace(text, A_4[text]);
							num2 = 34;
							continue;
						case 8:
							if (!this.ᜡ.ThrowOnUnknownNames)
							{
								num2 = 40;
								continue;
							}
							goto IL_02E2;
						case 9:
							if (this.IsCellRange3D(A_0, flag, out text, out text2, out text3, out text4, out text5))
							{
								num2 = 16;
								continue;
							}
							num2 = 21;
							continue;
						case 10:
							if (A_4.ContainsKey(text))
							{
								num2 = 15;
								continue;
							}
							goto IL_0660;
						case 11:
							if (A_0[0] == '{')
							{
								num2 = 30;
								continue;
							}
							num2 = 33;
							continue;
						case 12:
							goto IL_018E;
						case 13:
							if (A_1 != null)
							{
								num2 = 36;
								continue;
							}
							goto IL_04BD;
						case 14:
							if (A_0[0] == '"')
							{
								num2 = 29;
								continue;
							}
							num2 = 11;
							continue;
						case 15:
							text = A_4[text];
							num2 = 4;
							continue;
						case 16:
							formulaToken = spr\u1BFD.ᜀ(FormulaUtil.ᜀ(typeof(spr\u1BFD), 0, A_2, A_3, A_5));
							num2 = 6;
							continue;
						case 17:
						{
							bool flag2;
							if (flag2)
							{
								num2 = 22;
								continue;
							}
							try
							{
								bool.Parse(A_0);
								return FormulaUtil.ᜀ(FormulaToken.tBoolean, A_0);
							}
							catch (FormatException)
							{
								goto IL_021A;
							}
							goto IL_02E2;
							IL_021A:
							num2 = 8;
							continue;
						}
						case 18:
							if (A_0.Length == 0)
							{
								num2 = 3;
								continue;
							}
							num2 = 14;
							continue;
						case 19:
							if (true)
							{
							}
							formulaToken = sprᣋ.ᜀ(FormulaUtil.ᜀ(typeof(sprᣋ), 0, A_2, A_3, A_5));
							num2 = 35;
							continue;
						case 20:
						{
							bool flag2;
							if (flag2)
							{
								num2 = 32;
								continue;
							}
							goto IL_03F1;
						}
						case 21:
							if (FormulaUtil.IsCell3D(A_0, flag, out text, out text2, out text3))
							{
								num2 = 19;
								continue;
							}
							num2 = 28;
							continue;
						case 22:
							goto IL_01B2;
						case 23:
							if (num3 >= 0.0)
							{
								num2 = 31;
								continue;
							}
							goto IL_03F1;
						case 24:
							if (num3 <= 65535.0)
							{
								num2 = 0;
								continue;
							}
							goto IL_03F1;
						case 25:
							formulaToken = spr\u25A0.ᜀ(FormulaUtil.ᜀ(typeof(spr\u25A0), 0, A_2, A_3, A_5));
							num2 = 13;
							continue;
						case 26:
							num2 = 38;
							continue;
						case 27:
							if (FormulaUtil.IsCell(A_0, flag, out text2, out text3))
							{
								num2 = 12;
								continue;
							}
							num2 = 9;
							continue;
						case 28:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_032B;
							default:
							{
								if (false)
								{
								}
								if (FormulaUtil.ᜀ(A_0, this.ᜡ, A_1))
								{
									num2 = 25;
									continue;
								}
								bool flag2 = double.TryParse(A_0, NumberStyles.Integer, null, out num3);
								num2 = 20;
								continue;
							}
							}
							break;
						case 29:
							goto IL_0612;
						case 30:
							goto IL_0597;
						case 31:
							goto IL_0123;
						case 32:
							num2 = 24;
							continue;
						case 33:
							if (this.ᜀ(A_0, flag, out text2, out text3, out text4, out text5))
							{
								num2 = 37;
								continue;
							}
							num2 = 27;
							continue;
						case 34:
							goto IL_056C;
						case 35:
							if (A_4 != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_0660;
						case 36:
							goto IL_0161;
						case 37:
							goto IL_0393;
						case 38:
							if (A_4.ContainsKey(text))
							{
								num2 = 7;
								continue;
							}
							goto IL_045C;
						case 39:
						{
							bool flag2 = double.TryParse(A_0, NumberStyles.Any, this.ᜠ, out num3);
							num2 = 5;
							continue;
						}
						case 40:
							goto IL_0242;
						}
						break;
						IL_0193:
						num2 = 17;
						continue;
						IL_03F1:
						num2 = 1;
					}
				}
				IL_00F6:
				goto IL_032B;
				IL_0123:
				return FormulaUtil.ᜀ(FormulaToken.tInteger, A_0);
				IL_0161:
				return FormulaUtil.ᜀ(formulaToken, new object[] { A_0, this.ᜡ, A_1 });
				IL_018E:
				formulaToken = sprᦊ.ᜀ(FormulaUtil.ᜀ(typeof(sprᦊ), 0, A_2, A_3, A_5));
				return FormulaUtil.ᜀ(formulaToken, A_6, A_7, text2, text3, flag);
				IL_01B2:
				return FormulaUtil.ᜀ(FormulaToken.tNumber, new object[] { num3 });
				IL_0242:
				this.ᜡ.Names.Add(A_0);
				formulaToken = spr\u25A0.ᜀ(FormulaUtil.ᜀ(typeof(spr\u25A0), 0, A_2, A_3, A_5));
				return FormulaUtil.ᜀ(formulaToken, A_0, this.ᜡ);
				IL_02E2:
				throw new ArgumentException(RecordTableEnumerator.b("礹崻倽朿㙁摃㙅⥇㡉㽋⭍灏㑑㭓\u2455㕗⽙せ㽝婟䉡", num) + A_0);
				IL_032B:
				return FormulaUtil.ᜁ(FormulaToken.tMissingArgument);
				IL_0393:
				formulaToken = sprᲔ.ᜀ(FormulaUtil.ᜀ(typeof(sprᲔ), 0, A_2, A_3, A_5));
				return FormulaUtil.ᜀ(formulaToken, A_6, A_7, text2, text3, text4, text5, flag, this.ᜡ);
				IL_045C:
				int num4 = this.ᜡ.AddSheetReference(text);
				return FormulaUtil.ᜀ(formulaToken, new object[] { A_6, A_7, num4, text2, text3, text4, text5, flag });
				IL_04BD:
				return FormulaUtil.ᜀ(formulaToken, A_0, this.ᜡ);
				IL_056C:
				goto IL_045C;
				IL_0597:
				formulaToken = spr\u2372.ᜀ(FormulaUtil.ᜀ(typeof(spr\u2372), 2, A_2, A_3, A_5));
				return FormulaUtil.ᜀ(formulaToken, new object[] { A_0, this });
				IL_0612:
				return FormulaUtil.ᜀ(FormulaToken.tStringConstant, A_0.Substring(1, A_0.Length - 2));
				IL_065E:
				IL_0660:
				int num5 = this.ᜡ.AddSheetReference(text);
				return FormulaUtil.ᜀ(formulaToken, new object[] { A_6, A_7, num5, text2, text3, flag });
			}
			}
		}

		// Token: 0x06005F51 RID: 24401 RVA: 0x003C11E4 File Offset: 0x003C01E4
		private static string ᜂ(string A_0)
		{
			int num = 6;
			for (;;)
			{
				int length;
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006B;
					default:
						if (false)
						{
						}
						num = 4;
						continue;
					}
					break;
				case 1:
					return A_0;
				case 2:
					num = 7;
					continue;
				case 3:
					goto IL_003F;
				case 4:
					goto IL_006B;
				case 5:
					if (length >= 2)
					{
						num = 0;
						continue;
					}
					return A_0;
				case 7:
					if ('\'' == A_0[length - 1])
					{
						num = 8;
						continue;
					}
					return A_0;
				case 8:
					if (true)
					{
					}
					A_0 = A_0.Substring(1, length - 2);
					num = 1;
					continue;
				}
				if (A_0 == null)
				{
					num = 3;
					continue;
				}
				length = A_0.Length;
				num = 5;
				continue;
				IL_006B:
				if (A_0[0] != '\'')
				{
					return A_0;
				}
				num = 2;
			}
			IL_003F:
			return null;
		}

		// Token: 0x06005F52 RID: 24402 RVA: 0x003C12E4 File Offset: 0x003C02E4
		internal static Ptg[] ᜀ(DataProvider A_0, int A_1, ExcelVersion A_2)
		{
			List<Ptg> list;
			for (;;)
			{
				int num;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_005A:
					num = 3;
					break;
				default:
					if (false)
					{
					}
					list = new List<Ptg>();
					num2 = 0;
					num = 0;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						goto IL_004E;
					case 1:
						if (num2 >= A_1)
						{
							goto IL_005A;
						}
						list.Add(FormulaUtil.ᜀ(A_0, ref num2, A_2));
						num = 2;
						continue;
					case 2:
						goto IL_004E;
					case 3:
						goto IL_0062;
					}
					break;
					IL_004E:
					num = 1;
				}
			}
			IL_0062:
			return list.ToArray();
		}

		// Token: 0x06005F53 RID: 24403 RVA: 0x003C1380 File Offset: 0x003C0380
		internal static Ptg[] ᜀ(DataProvider A_0, int A_1, int A_2, out int A_3, ExcelVersion A_4)
		{
			List<Ptg> list;
			for (;;)
			{
				list = new List<Ptg>();
				int num = A_1 + A_2;
				int num2 = 5;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						goto IL_00D1;
					case 1:
						if (num3 >= list.Count)
						{
							num2 = 0;
							continue;
						}
						num2 = 7;
						continue;
					case 2:
						goto IL_008C;
					case 3:
						goto IL_00B2;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_008C;
						default:
							if (false)
							{
							}
							A_3 = A_1;
							num3 = 0;
							num2 = 3;
							continue;
						}
						break;
					case 5:
						goto IL_008E;
					case 6:
						if (A_1 >= num)
						{
							num2 = 4;
							continue;
						}
						list.Add(FormulaUtil.ᜀ(A_0, ref A_1, A_4));
						num2 = 9;
						continue;
					case 7:
						if (list[num3] is sprḝ)
						{
							num2 = 2;
							continue;
						}
						goto IL_00FA;
					case 8:
						goto IL_00B2;
					case 9:
						goto IL_008E;
					case 10:
						goto IL_00FA;
					}
					break;
					IL_008C:
					A_3 = (list[num3] as sprḝ).ᜀ(A_0, A_3);
					num2 = 10;
					continue;
					IL_008E:
					if (true)
					{
					}
					num2 = 6;
					continue;
					IL_00B2:
					num2 = 1;
					continue;
					IL_00FA:
					num3++;
					num2 = 8;
				}
			}
			IL_00D1:
			return list.ToArray();
		}

		// Token: 0x06005F54 RID: 24404 RVA: 0x003C14D0 File Offset: 0x003C04D0
		internal static byte[] ᜀ(Ptg[] A_0, ExcelVersion A_1)
		{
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
				if (A_0 == null)
				{
					return null;
				}
				break;
			}
			int num;
			return FormulaUtil.ᜀ(A_0, out num, A_1);
		}

		// Token: 0x06005F55 RID: 24405 RVA: 0x003C151C File Offset: 0x003C051C
		internal static byte[] ᜀ(Ptg[] A_0, out int A_1, ExcelVersion A_2)
		{
			int num = 1;
			switch (0)
			{
			default:
			{
				int num2 = 3;
				spr\u177A spr_u177A;
				for (;;)
				{
					int num3;
					int num4;
					int num6;
					switch (num2)
					{
					case 0:
						if (num3 >= num4)
						{
							num2 = 1;
							continue;
						}
						goto IL_018B;
					case 1:
					{
						A_1 = spr_u177A.ᜁ();
						int num5 = 0;
						num2 = 4;
						continue;
					}
					case 2:
						goto IL_00D5;
					case 4:
						goto IL_014B;
					case 5:
						goto IL_016A;
					case 6:
						goto IL_0069;
					case 7:
					{
						int num5;
						spr\u177A spr_u177A2 = (A_0[num5] as spr\u2372).ᜂ();
						spr_u177A.ᜀ(spr_u177A2);
						num2 = 2;
						continue;
					}
					case 8:
						goto IL_016A;
					case 9:
						goto IL_0168;
					case 10:
						goto IL_014B;
					case 11:
					{
						int num5;
						if (A_0[num5] is spr\u2372)
						{
							num2 = 7;
							continue;
						}
						goto IL_00D5;
					}
					case 12:
					{
						int num5;
						if (num5 >= num6)
						{
							num2 = 9;
							continue;
						}
						num2 = 11;
						continue;
					}
					}
					if (A_0 == null)
					{
						num2 = 6;
						continue;
					}
					spr_u177A = new spr\u177A(true);
					num6 = A_0.Length;
					num3 = 0;
					num4 = num6;
					num2 = 8;
					continue;
					IL_00D5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_018B:
						spr_u177A.ᜀ(A_0[num3].ToByteArray(A_2));
						num3++;
						num2 = 5;
						continue;
					default:
					{
						if (false)
						{
						}
						int num5;
						num5++;
						num2 = 10;
						continue;
					}
					}
					IL_014B:
					num2 = 12;
					continue;
					IL_016A:
					num2 = 0;
				}
				IL_0069:
				if (true)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("嘶䬸䤺椼倾⩀♂⭄㑆", num));
				IL_0168:
				return spr_u177A.ᜀ();
			}
			}
		}

		// Token: 0x06005F56 RID: 24406 RVA: 0x003C16DC File Offset: 0x003C06DC
		public static string GetLeftBinaryOperand(string strFormula, int OpIndex)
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
			return FormulaUtil.GetOperand(strFormula, OpIndex, FormulaUtil.\u1714, true);
		}

		// Token: 0x06005F57 RID: 24407 RVA: 0x003C1724 File Offset: 0x003C0724
		public static int FindCorrespondingBracket(string strFormula, int BracketPos)
		{
			int num = 14;
			int num2 = 0;
			int num3;
			char[] array;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					if (FormulaUtil.ᜀ(FormulaUtil.CloseBrackets, strFormula[BracketPos]) != -1)
					{
						num2 = 3;
						continue;
					}
					goto IL_00CD;
				case 2:
					goto IL_0085;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004D;
					default:
						if (false)
						{
						}
						num3 = -1;
						array = FormulaUtil.CloseBrackets;
						num2 = 2;
						continue;
					}
					break;
				case 4:
					goto IL_00CB;
				case 5:
					goto IL_004D;
				}
				if (FormulaUtil.ᜀ(FormulaUtil.OpenBrackets, strFormula[BracketPos]) != -1)
				{
					num2 = 5;
					continue;
				}
				num2 = 1;
				continue;
				IL_004D:
				if (true)
				{
				}
				num3 = 1;
				array = FormulaUtil.OpenBrackets;
				num2 = 4;
			}
			IL_0085:
			IL_00CB:
			goto IL_00E1;
			IL_00CD:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ᝃ㙅ⵇ⥉╋⡍㥏㝑こ癕⡗㕙⽛㝝ᑟୡ\u0b63ࡥ䡧\u0369Ὣ乭ṯᵱs噵\u1977婹౻ᅽ\uf37f\ueb81\uf083\uef85\ue787\ue489겋\ue18d\uf68f늑\uf693\ue495聯蓮\uf79bﮝ풟", num));
			IL_00E1:
			return FormulaUtil.ᜀ(strFormula, BracketPos, array, num3);
		}

		// Token: 0x06005F58 RID: 24408 RVA: 0x003C181C File Offset: 0x003C081C
		public static string GetOperand(string strFormula, int OpIndex, SortedList arrBreakStrings, bool IsLeft)
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				int num2 = 28;
				int num3;
				string text;
				for (;;)
				{
					char[] array;
					int length;
					char[] array2;
					char[] array3;
					int num4;
					int num5;
					char[] array4;
					switch (num2)
					{
					case 0:
						if (FormulaUtil.ᜀ(strFormula, num3, arrBreakStrings) != -1)
						{
							num2 = 54;
							continue;
						}
						goto IL_024B;
					case 1:
						if (FormulaUtil.ᜀ(array, strFormula[num3]) != -1)
						{
							num2 = 7;
							continue;
						}
						goto IL_04FC;
					case 2:
						if (FormulaUtil.ᜀ(array, strFormula[num3]) != -1)
						{
							num2 = 18;
							continue;
						}
						goto IL_02F4;
					case 3:
						if (num3 < strFormula.Length)
						{
							num2 = 11;
							continue;
						}
						return text;
					case 4:
						num2 = 19;
						continue;
					case 5:
						goto IL_0203;
					case 6:
						num2 = 12;
						continue;
					case 7:
						goto IL_03A2;
					case 8:
						goto IL_0551;
					case 9:
						goto IL_02C5;
					case 10:
						if (!IsLeft)
						{
							num2 = 4;
							continue;
						}
						num2 = 44;
						continue;
					case 11:
						num2 = 39;
						continue;
					case 12:
						if (num3 >= length)
						{
							num2 = 8;
							continue;
						}
						num2 = 53;
						continue;
					case 13:
						if (!IsLeft)
						{
							num2 = 47;
							continue;
						}
						num2 = 43;
						continue;
					case 14:
						if (FormulaUtil.FindCorrespondingBracket(strFormula, num3) == -1)
						{
							num2 = 42;
							continue;
						}
						goto IL_0588;
					case 15:
						if (num3 >= 0)
						{
							num2 = 20;
							continue;
						}
						goto IL_01DF;
					case 16:
						num2 = 36;
						continue;
					case 17:
						goto IL_04C7;
					case 18:
						num2 = 14;
						continue;
					case 19:
						array2 = FormulaUtil.OpenBrackets;
						goto IL_02A6;
					case 20:
						num2 = 24;
						continue;
					case 21:
						if (!IsLeft)
						{
							num2 = 35;
							continue;
						}
						num2 = 48;
						continue;
					case 22:
						if (num3 >= 0)
						{
							num2 = 6;
							continue;
						}
						goto IL_0551;
					case 23:
						goto IL_01DF;
					case 24:
						if (num3 < length)
						{
							num2 = 46;
							continue;
						}
						goto IL_01DF;
					case 25:
						goto IL_024B;
					case 26:
						goto IL_0124;
					case 27:
						goto IL_056C;
					case 29:
						if (!IsLeft)
						{
							num2 = 9;
							continue;
						}
						num2 = 50;
						continue;
					case 30:
						array3 = FormulaUtil.CloseBrackets;
						goto IL_0227;
					case 31:
						if (arrBreakStrings == null)
						{
							num2 = 17;
							continue;
						}
						num2 = 10;
						continue;
					case 32:
						num3 = FormulaUtil.FindCorrespondingBracket(strFormula, num3);
						num2 = 25;
						continue;
					case 33:
						num2 = 40;
						continue;
					case 34:
						if (!IsLeft)
						{
							num2 = 27;
							continue;
						}
						goto IL_05D2;
					case 35:
						num2 = 49;
						continue;
					case 36:
						goto IL_01DF;
					case 37:
						text = FormulaUtil.ᜀ(strFormula, num3);
						num3 += text.Length;
						num2 = 3;
						continue;
					case 38:
						if (FormulaUtil.IndexOf(FormulaUtil.PlusMinusArray, strFormula[num3].ToString()) == -1)
						{
							num2 = 16;
							continue;
						}
						num3 += num4;
						if (true)
						{
						}
						num2 = 45;
						continue;
					case 39:
						if (FormulaUtil.ᜀ(strFormula, num3, arrBreakStrings) == -1)
						{
							num2 = 52;
							continue;
						}
						return text;
					case 40:
						if (strFormula[num3] == '#')
						{
							num2 = 37;
							continue;
						}
						goto IL_04FC;
					case 41:
						num5 = 1;
						goto IL_03B8;
					case 42:
						goto IL_02F4;
					case 43:
						num5 = -1;
						goto IL_03B8;
					case 44:
						array2 = FormulaUtil.CloseBrackets;
						goto IL_02A6;
					case 45:
						goto IL_0203;
					case 46:
						num2 = 38;
						continue;
					case 47:
						num2 = 41;
						continue;
					case 48:
						goto IL_01A0;
					case 49:
						goto IL_03FF;
					case 50:
						array3 = FormulaUtil.OpenBrackets;
						goto IL_0227;
					case 51:
						if (!IsLeft)
						{
							num2 = 33;
							continue;
						}
						goto IL_04FC;
					case 52:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02C5;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					case 53:
						if (FormulaUtil.ᜀ(array4, strFormula[num3]) != -1)
						{
							num2 = 32;
							continue;
						}
						num2 = 2;
						continue;
					case 54:
						goto IL_0588;
					}
					if (strFormula == null)
					{
						num2 = 26;
						continue;
					}
					num2 = 31;
					continue;
					IL_01DF:
					num2 = 22;
					continue;
					IL_0203:
					num2 = 15;
					continue;
					IL_0227:
					array = array3;
					num2 = 13;
					continue;
					IL_024B:
					num3 += num4;
					num2 = 23;
					continue;
					IL_02A6:
					array4 = array2;
					num2 = 29;
					continue;
					IL_02C5:
					num2 = 30;
					continue;
					IL_02F4:
					num2 = 0;
					continue;
					IL_03B8:
					num4 = num5;
					num3 = OpIndex + num4;
					num2 = 51;
					continue;
					IL_04FC:
					length = strFormula.Length;
					num2 = 5;
					continue;
					IL_0551:
					num2 = 34;
					continue;
					IL_0588:
					num2 = 21;
				}
				IL_0124:
				throw new ArgumentNullException(RecordTableEnumerator.b("㌿㙁㙃E❇㡉⅋㭍㱏㍑", num));
				IL_01A0:
				string text2 = strFormula.Substring(num3 + 1, OpIndex - num3 - 1);
				IL_02EF:
				text = text2;
				return text;
				IL_03A2:
				return text;
				IL_03FF:
				text2 = strFormula.Substring(OpIndex + 1, num3 - OpIndex - 1);
				goto IL_02EF;
				IL_04C7:
				throw new ArgumentNullException(RecordTableEnumerator.b("ℿぁ㙃х㩇⽉ⵋ╍\u034f♑♓㽕㙗㵙⽛", num));
				IL_056C:
				return strFormula.Substring(OpIndex + 1);
				IL_05D2:
				return strFormula.Substring(0, OpIndex);
			}
			}
		}

		// Token: 0x06005F59 RID: 24409 RVA: 0x003C1E04 File Offset: 0x003C0E04
		[CLSCompliant(false)]
		internal static void ᜀ(string A_0, ExcelFunction A_1, sprᨳ[] A_2)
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
			FormulaUtil.ᜁ(A_0, A_1, A_2, -1);
		}

		// Token: 0x06005F5A RID: 24410 RVA: 0x003C1E48 File Offset: 0x003C0E48
		[CLSCompliant(false)]
		internal static void ᜁ(string A_0, ExcelFunction A_1, sprᨳ[] A_2, int A_3)
		{
			for (;;)
			{
				IL_0044:
				Dictionary<Type, sprᨳ> dictionary = null;
				for (;;)
				{
					IL_0046:
					int num = 10;
					for (;;)
					{
						int num2;
						switch (num)
						{
						case 0:
							goto IL_0093;
						case 1:
							goto IL_00D7;
						case 2:
							if (dictionary == null)
							{
								num = 11;
								continue;
							}
							goto IL_00D7;
						case 3:
							goto IL_01B5;
						case 4:
							if (A_2.Length != 0)
							{
								num = 8;
								continue;
							}
							goto IL_01B5;
						case 5:
							if (num2 >= A_2.Length)
							{
								num = 9;
								continue;
							}
							dictionary.Add(A_2[num2].ᜁ(), A_2[num2]);
							num2++;
							num = 12;
							continue;
						case 6:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0046;
							default:
								if (false)
								{
								}
								num = 4;
								continue;
							}
							break;
						case 7:
							FormulaUtil.FunctionIdToParamCount.Add(A_1, A_3);
							num = 14;
							continue;
						case 8:
							dictionary = new Dictionary<Type, sprᨳ>();
							num = 3;
							continue;
						case 9:
							num = 2;
							continue;
						case 10:
							if (A_2 != null)
							{
								num = 6;
								continue;
							}
							goto IL_01B5;
						case 11:
							if (true)
							{
							}
							dictionary = new Dictionary<Type, sprᨳ>(1);
							dictionary.Add(typeof(sprᦊ), new sprᨳ(2));
							num = 1;
							continue;
						case 12:
							goto IL_0093;
						case 13:
							if (A_3 != -1)
							{
								num = 7;
								continue;
							}
							return;
						case 14:
							return;
						}
						goto IL_0044;
						IL_0093:
						num = 5;
						continue;
						IL_00D7:
						FormulaUtil.\u1715.Add(A_1, dictionary);
						FormulaUtil.FunctionIdToAlias.Add(A_1, A_0);
						FormulaUtil.FunctionAliasToId.Add(A_0, A_1);
						num = 13;
						continue;
						IL_01B5:
						num2 = 0;
						num = 0;
					}
				}
			}
		}

		// Token: 0x06005F5B RID: 24411 RVA: 0x003C201C File Offset: 0x003C101C
		[CLSCompliant(false)]
		public static void RegisterFunction(string functionName, ExcelFunction index, int paramCount)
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
			FormulaUtil.ᜁ(functionName, index, null, paramCount);
		}

		// Token: 0x06005F5C RID: 24412 RVA: 0x003C2060 File Offset: 0x003C1060
		[CLSCompliant(false)]
		public static void RegisterFunction(string functionName, ExcelFunction index)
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
			FormulaUtil.RegisterFunction(functionName, index, -1);
		}

		// Token: 0x06005F5D RID: 24413 RVA: 0x003C20A4 File Offset: 0x003C10A4
		public static void RaiseFormulaEvaluation(object sender, EvaluateEventArgs e)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					if (true)
					{
					}
					FormulaUtil.ᜩ(sender, e);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0023;
					default:
						if (false)
						{
						}
						num = 1;
						continue;
					}
					break;
				}
				goto IL_001C;
				IL_0023:
				num = 2;
				continue;
				IL_001C:
				if (FormulaUtil.ᜩ != null)
				{
					goto IL_0023;
				}
				break;
			}
		}

		// Token: 0x06005F5E RID: 24414 RVA: 0x003C2124 File Offset: 0x003C1124
		public static void RegisterTokenClass(Type type)
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						goto IL_00DB;
					case 2:
						if (type.IsSubclassOf(typeof(Ptg)))
						{
							spr\u2400[] array = (spr\u2400[])type.GetCustomAttributes(typeof(spr\u2400), false);
							num2 = 3;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0054;
						default:
							if (false)
							{
							}
							num2 = 6;
							continue;
						}
						break;
					case 3:
					{
						spr\u2400[] array;
						if (array.Length == 0)
						{
							num2 = 8;
							continue;
						}
						if (true)
						{
						}
						FormulaUtil.ᜀ ᜀ = new FormulaUtil.ᜀ(type);
						Ptg ptg = ᜀ.ᜊ();
						int num3 = 0;
						num2 = 9;
						continue;
					}
					case 5:
						goto IL_005D;
					case 6:
						goto IL_00D6;
					case 7:
					{
						spr\u2400[] array;
						int num3;
						if (num3 >= array.Length)
						{
							num2 = 0;
							continue;
						}
						FormulaToken formulaToken = array[num3].ᜀ();
						FormulaUtil.ᜀ ᜀ;
						FormulaUtil.\u1718.Add(array[num3].ᜀ(), ᜀ);
						Ptg ptg;
						FormulaUtil.\u1719.Add(formulaToken, ptg);
						num3++;
						num2 = 1;
						continue;
					}
					case 8:
						return;
					case 9:
						goto IL_00DB;
					}
					goto IL_0051;
					IL_0054:
					num2 = 5;
					continue;
					IL_0051:
					if (type == null)
					{
						goto IL_0054;
					}
					num2 = 2;
					continue;
					IL_00DB:
					num2 = 7;
				}
				IL_005D:
				throw new ArgumentNullException(RecordTableEnumerator.b("㐿㭁㑃⍅", num));
				IL_00D6:
				throw new ArgumentException(RecordTableEnumerator.b("⌿⹁╃㕅㭇橉⅋㭍⍏♑瑓㑕㵗穙㡛㭝\u125fୡባ\u0365౧䩩੫ᱭὯά味♵౷ᵹ屻ᵽ\uec7f\ue381\uf783\uf585", num), RecordTableEnumerator.b("㐿㭁㑃⍅", num));
			}
			}
		}

		// Token: 0x06005F5F RID: 24415 RVA: 0x003C22E0 File Offset: 0x003C12E0
		[CLSCompliant(false)]
		public static void RegisterAdditionalAlias(string aliasName, ExcelFunction functionIndex)
		{
			int num = 7;
			if (true)
			{
			}
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (FormulaUtil.FunctionAliasToId.ContainsKey(aliasName))
					{
						num2 = 2;
						continue;
					}
					goto IL_00FB;
				case 1:
					goto IL_0047;
				case 2:
					goto IL_008C;
				case 4:
					if (aliasName.Length == 0)
					{
						num2 = 5;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0047;
					default:
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				case 5:
					goto IL_00F9;
				}
				if (aliasName == null)
				{
					num2 = 1;
				}
				else
				{
					num2 = 4;
				}
			}
			IL_0047:
			throw new ArgumentNullException(RecordTableEnumerator.b("尼匾⡀≂㙄\u0946⡈♊⡌", num));
			IL_008C:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("尼匾⡀≂㙄\u0946⡈♊⡌", num), RecordTableEnumerator.b("簼匾⡀≂㙄杆❈⩊⁌⩎煐㉒㥔╖㱘㩚㥜♞䅠٢ᵤ\u0e66\u1a68ὪṬ䅮", num));
			IL_00F9:
			throw new ArgumentException(RecordTableEnumerator.b("尼匾⡀≂㙄\u0946⡈♊⡌潎籐獒♔⍖⭘㉚㍜㡞䅠bѤ०ݨѪᥬ佮፰ᙲ啴ቶᑸ\u0b7aॼپ", num));
			IL_00FB:
			FormulaUtil.FunctionAliasToId.Add(aliasName, functionIndex);
		}

		// Token: 0x06005F60 RID: 24416 RVA: 0x003C23F4 File Offset: 0x003C13F4
		internal static void ᜀ(Ptg A_0, int A_1, int A_2)
		{
			int num = 10;
			int num2 = 6;
			spr\u25A0 spr_u25A;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					spr\u1B76 spr_u1B = (spr\u1B76)A_0;
					num2 = 8;
					continue;
				}
				case 1:
					spr_u25A = (spr\u25A0)A_0;
					if (true)
					{
					}
					num2 = 9;
					continue;
				case 2:
					goto IL_015B;
				case 3:
					if (FormulaUtil.ᜀ(FormulaUtil.\u171D, A_0.TokenCode) != -1)
					{
						num2 = 1;
						continue;
					}
					num2 = 7;
					continue;
				case 4:
				{
					spr\u1B76 spr_u1B;
					spr_u1B.ᜀ((ushort)(A_2 + 1));
					num2 = 5;
					continue;
				}
				case 5:
					goto IL_00C2;
				case 7:
					if (FormulaUtil.ᜀ(FormulaUtil.\u171C, A_0.TokenCode) != -1)
					{
						num2 = 0;
						continue;
					}
					return;
				case 8:
				{
					spr\u1B76 spr_u1B;
					if ((int)(spr_u1B.ᜂ() - 1) != A_1)
					{
						return;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0050;
					default:
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					break;
				}
				case 9:
					if ((int)(spr_u25A.ᜀ() - 1) == A_1)
					{
						num2 = 2;
						continue;
					}
					return;
				case 10:
					goto IL_0050;
				}
				if (A_0 == null)
				{
					num2 = 10;
				}
				else
				{
					num2 = 3;
				}
			}
			IL_0050:
			throw new ArgumentNullException(RecordTableEnumerator.b("〿㙁⍃", num));
			IL_00C2:
			return;
			IL_015B:
			spr_u25A.ᜀ((ushort)(A_2 + 1));
		}

		// Token: 0x06005F61 RID: 24417 RVA: 0x003C2564 File Offset: 0x003C1564
		internal static int ᜀ(FormulaToken[] A_0, FormulaToken A_1)
		{
			int num = 17;
			int num2 = 3;
			for (;;)
			{
				int num3;
				int num4;
				switch (num2)
				{
				case 0:
					goto IL_0047;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00DB;
					default:
						if (false)
						{
						}
						if (num3 >= num4)
						{
							num2 = 5;
							continue;
						}
						num2 = 6;
						continue;
					}
					break;
				case 2:
					goto IL_0083;
				case 4:
					return num3;
				case 5:
					return -1;
				case 6:
					if (A_0[num3] == A_1)
					{
						num2 = 4;
						continue;
					}
					num3++;
					num2 = 2;
					continue;
				case 7:
					goto IL_00DB;
				}
				if (A_0 == null)
				{
					num2 = 0;
					continue;
				}
				if (true)
				{
				}
				num3 = 0;
				num4 = A_0.Length;
				num2 = 7;
				continue;
				IL_0083:
				num2 = 1;
				continue;
				IL_00DB:
				goto IL_0083;
			}
			IL_0047:
			throw new ArgumentNullException(RecordTableEnumerator.b("♆㭈㥊ⱌ㙎", num));
		}

		// Token: 0x06005F62 RID: 24418 RVA: 0x003C2654 File Offset: 0x003C1654
		public static int IndexOf(string[] array, string value)
		{
			int num = 3;
			int num2 = 0;
			for (;;)
			{
				int num3;
				int num4;
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					break;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00E0;
					default:
						if (false)
						{
						}
						if (num3 >= num4)
						{
							num2 = 3;
							continue;
						}
						num2 = 6;
						continue;
					}
					break;
				case 2:
					goto IL_0090;
				case 3:
					return -1;
				case 4:
					goto IL_004F;
				case 5:
					return num3;
				case 6:
					if (array[num3] == value)
					{
						num2 = 5;
						continue;
					}
					num3++;
					num2 = 2;
					continue;
				case 7:
					goto IL_00E0;
				}
				if (array == null)
				{
					num2 = 4;
					continue;
				}
				num3 = 0;
				num4 = array.Length;
				num2 = 7;
				continue;
				IL_0090:
				num2 = 1;
				continue;
				IL_00E0:
				goto IL_0090;
			}
			IL_004F:
			throw new ArgumentNullException(RecordTableEnumerator.b("堸䤺似帾㡀", num));
		}

		// Token: 0x06005F63 RID: 24419 RVA: 0x003C2748 File Offset: 0x003C1748
		[CLSCompliant(false)]
		public static int IndexOf(ExcelFunction[] array, ExcelFunction value)
		{
			int num = 13;
			int num2 = 0;
			for (;;)
			{
				int num3;
				int num4;
				switch (num2)
				{
				case 1:
					if (array[num3] == value)
					{
						num2 = 5;
						continue;
					}
					num3++;
					num2 = 6;
					continue;
				case 2:
					goto IL_00DB;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00DB;
					default:
						if (false)
						{
						}
						if (num3 >= num4)
						{
							num2 = 7;
							continue;
						}
						num2 = 1;
						continue;
					}
					break;
				case 4:
					goto IL_0047;
				case 5:
					return num3;
				case 6:
					goto IL_0083;
				case 7:
					return -1;
				}
				if (array == null)
				{
					num2 = 4;
					continue;
				}
				num3 = 0;
				num4 = array.Length;
				num2 = 2;
				continue;
				IL_0083:
				if (true)
				{
				}
				num2 = 3;
				continue;
				IL_00DB:
				goto IL_0083;
			}
			IL_0047:
			throw new ArgumentNullException(RecordTableEnumerator.b("≂㝄㕆⡈㉊", num));
		}

		// Token: 0x06005F64 RID: 24420 RVA: 0x003C2838 File Offset: 0x003C1838
		private static int ᜀ(char[] A_0, char A_1)
		{
			int num = 4;
			int num2 = 5;
			for (;;)
			{
				int num3;
				int num4;
				switch (num2)
				{
				case 0:
				{
					char c;
					if (A_1 == c)
					{
						num2 = 4;
						continue;
					}
					num3++;
					num2 = 3;
					continue;
				}
				case 1:
					goto IL_00C2;
				case 2:
					goto IL_0051;
				case 3:
					goto IL_008F;
				case 4:
					return num3;
				case 6:
					goto IL_008F;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return num3;
					default:
					{
						if (false)
						{
						}
						if (num3 >= num4)
						{
							num2 = 1;
							continue;
						}
						char c = A_0[num3];
						num2 = 0;
						continue;
					}
					}
					break;
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				num3 = 0;
				num4 = A_0.Length;
				num2 = 6;
				continue;
				IL_008F:
				num2 = 7;
			}
			IL_0051:
			throw new ArgumentNullException(RecordTableEnumerator.b("嬹主䰽ℿ㭁", num));
			IL_00C2:
			if (true)
			{
			}
			return -1;
		}

		// Token: 0x06005F65 RID: 24421 RVA: 0x003C2928 File Offset: 0x003C1928
		private static int ᜀ(string A_0, int A_1, string[] A_2)
		{
			int num = 11;
			switch (0)
			{
			default:
			{
				int num2 = 17;
				int num3;
				for (;;)
				{
					int length;
					string text;
					switch (num2)
					{
					case 0:
						if (length != 1)
						{
							num2 = 21;
							continue;
						}
						return num3;
					case 1:
						if (text == null)
						{
							num2 = 8;
							continue;
						}
						num2 = 20;
						continue;
					case 2:
						return -1;
					case 3:
						return -1;
					case 4:
						goto IL_0119;
					case 5:
					{
						int num4;
						if (num4 == 0)
						{
							num2 = 18;
							continue;
						}
						char c = A_0[A_1];
						int num5 = FormulaUtil.ᜀ(A_2, c);
						num2 = 16;
						continue;
					}
					case 6:
						goto IL_021A;
					case 7:
						return -1;
					case 8:
						goto IL_0298;
					case 9:
						goto IL_00A2;
					case 10:
						goto IL_0137;
					case 11:
					{
						char c;
						if (text[0] != c)
						{
							num2 = 7;
							continue;
						}
						num2 = 0;
						continue;
					}
					case 12:
					{
						int num4;
						if (num3 >= num4)
						{
							num2 = 3;
							continue;
						}
						text = A_2[num3];
						length = text.Length;
						num2 = 1;
						continue;
					}
					case 13:
						goto IL_0194;
					case 14:
						goto IL_00E1;
					case 15:
						goto IL_0194;
					case 16:
					{
						int num5;
						if (num5 < 0)
						{
							num2 = 2;
							continue;
						}
						num3 = num5;
						num2 = 13;
						continue;
					}
					case 18:
						return -1;
					case 19:
					{
						if (A_2 == null)
						{
							num2 = 6;
							continue;
						}
						int num4 = A_2.Length;
						num2 = 5;
						continue;
					}
					case 20:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0119;
						default:
							if (false)
							{
							}
							if (length == 0)
							{
								num2 = 14;
								continue;
							}
							num2 = 11;
							continue;
						}
						break;
					case 21:
						num2 = 4;
						continue;
					}
					if (A_0 == null)
					{
						if (true)
						{
						}
						num2 = 9;
						continue;
					}
					num2 = 19;
					continue;
					IL_0119:
					if (string.Compare(A_0, A_1 + 1, text, 1, length - 1) == 0)
					{
						num2 = 10;
						continue;
					}
					num3++;
					num2 = 15;
					continue;
					IL_0194:
					num2 = 12;
				}
				IL_00A2:
				throw new ArgumentNullException(RecordTableEnumerator.b("㉀㝂㝄ņ♈㥊⁌㩎㵐㉒", num));
				IL_00E1:
				throw new ArgumentException(RecordTableEnumerator.b("ቀ㝂㝄⹆❈ⱊ浌ⱎぐ㵒牔⍖祘㥚㡜罞Ѡ\u0e62ᕤ፦\u1068", num));
				IL_0137:
				return num3;
				IL_021A:
				throw new ArgumentNullException(RecordTableEnumerator.b("\u2040ㅂ㝄Ն㭈⹊ⱌ\u244eɐ❒❔㹖㝘㱚⹜", num));
				IL_0298:
				throw new ArgumentNullException();
			}
			}
		}

		// Token: 0x06005F66 RID: 24422 RVA: 0x003C2BD4 File Offset: 0x003C1BD4
		private static int ᜀ(string A_0, int A_1, SortedList A_2)
		{
			int num = 13;
			switch (0)
			{
			default:
			{
				int num2 = 2;
				int num4;
				for (;;)
				{
					string text;
					int length;
					switch (num2)
					{
					case 0:
						return -1;
					case 1:
						goto IL_00D6;
					case 3:
						num2 = 8;
						continue;
					case 4:
						return -1;
					case 5:
					{
						int num3;
						if (num3 < 0)
						{
							num2 = 18;
							continue;
						}
						num4 = num3;
						num2 = 12;
						continue;
					}
					case 6:
					{
						char c;
						if (text[0] != c)
						{
							num2 = 20;
							continue;
						}
						num2 = 17;
						continue;
					}
					case 7:
						goto IL_018C;
					case 8:
						goto IL_0111;
					case 9:
						goto IL_009A;
					case 10:
						if (text == null)
						{
							num2 = 21;
							continue;
						}
						num2 = 11;
						continue;
					case 11:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0111;
						default:
							if (false)
							{
							}
							if (length == 0)
							{
								num2 = 1;
								continue;
							}
							num2 = 6;
							continue;
						}
						break;
					case 12:
						goto IL_018C;
					case 13:
					{
						if (A_2 == null)
						{
							if (true)
							{
							}
							num2 = 14;
							continue;
						}
						int count = A_2.Count;
						num2 = 15;
						continue;
					}
					case 14:
						goto IL_021A;
					case 15:
					{
						int count;
						if (count == 0)
						{
							num2 = 4;
							continue;
						}
						char c = A_0[A_1];
						int num3 = FormulaUtil.ᜀ(A_2, c);
						num2 = 5;
						continue;
					}
					case 16:
						if (num4 < 0)
						{
							num2 = 0;
							continue;
						}
						text = (string)A_2.GetKey(num4);
						length = text.Length;
						num2 = 10;
						continue;
					case 17:
						if (length != 1)
						{
							num2 = 3;
							continue;
						}
						return num4;
					case 18:
						return -1;
					case 19:
						goto IL_012F;
					case 20:
						return -1;
					case 21:
						goto IL_02A1;
					}
					if (A_0 == null)
					{
						num2 = 9;
						continue;
					}
					num2 = 13;
					continue;
					IL_0111:
					if (string.Compare(A_0, A_1 + 1, text, 1, length - 1) == 0)
					{
						num2 = 19;
						continue;
					}
					num4--;
					num2 = 7;
					continue;
					IL_018C:
					num2 = 16;
				}
				IL_009A:
				throw new ArgumentNullException(RecordTableEnumerator.b("あㅄ㕆\u0f48⑊㽌≎\u2450㽒㑔", num));
				IL_00D6:
				throw new ArgumentException(RecordTableEnumerator.b("၂ㅄ㕆⁈╊⩌潎㉐㉒㭔灖ⵘ筚㽜㩞䅠٢ࡤᝦᵨቪ", num));
				IL_012F:
				return num4;
				IL_021A:
				throw new ArgumentNullException(RecordTableEnumerator.b("≂㝄㕆\u0b48㥊⡌⹎㩐R⅔╖じ㕚㩜ⱞ", num));
				IL_02A1:
				throw new ArgumentNullException();
			}
			}
		}

		// Token: 0x06005F67 RID: 24423 RVA: 0x003C2E88 File Offset: 0x003C1E88
		private static int ᜀ(string[] A_0, char A_1)
		{
			int num = 0;
			switch (0)
			{
			default:
			{
				int num2 = 7;
				for (;;)
				{
					int num3;
					int num4;
					string text;
					switch (num2)
					{
					case 0:
						return num3;
					case 1:
						num2 = 6;
						continue;
					case 2:
					{
						char c;
						if (c < A_1)
						{
							num2 = 1;
							continue;
						}
						goto IL_00C9;
					}
					case 3:
						goto IL_00C9;
					case 4:
					{
						int num5;
						num4 = num5;
						num2 = 19;
						continue;
					}
					case 5:
						goto IL_0149;
					case 6:
					{
						int num5;
						if (num4 != num5)
						{
							num2 = 4;
							continue;
						}
						goto IL_026F;
					}
					case 8:
						if (text == null)
						{
							num2 = 23;
							continue;
						}
						num2 = 21;
						continue;
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_015D;
						default:
						{
							if (false)
							{
							}
							int num5;
							if (num3 != num5)
							{
								num2 = 15;
								continue;
							}
							goto IL_026F;
						}
						}
						break;
					case 10:
						num2 = 9;
						continue;
					case 11:
						goto IL_009C;
					case 12:
					{
						if (num3 == num4)
						{
							num2 = 20;
							continue;
						}
						int num5 = (num3 + num4) / 2;
						string text2 = A_0[num5];
						num2 = 22;
						continue;
					}
					case 13:
						goto IL_0293;
					case 14:
						return num4;
					case 15:
					{
						int num5;
						num3 = num5;
						num2 = 24;
						continue;
					}
					case 16:
					{
						char c;
						if (c >= A_1)
						{
							num2 = 10;
							continue;
						}
						num2 = 2;
						continue;
					}
					case 17:
						if (text[0] == A_1)
						{
							num2 = 14;
							continue;
						}
						text = A_0[num3];
						num2 = 8;
						continue;
					case 18:
						if (text == null)
						{
							num2 = 13;
							continue;
						}
						num2 = 17;
						continue;
					case 19:
						goto IL_00C9;
					case 20:
						goto IL_026F;
					case 21:
						goto IL_015D;
					case 22:
					{
						string text2;
						if (text2 == null)
						{
							num2 = 5;
							continue;
						}
						char c = text2[0];
						num2 = 16;
						continue;
					}
					case 23:
						goto IL_011F;
					case 24:
						goto IL_00C9;
					}
					if (A_0 == null)
					{
						num2 = 11;
						continue;
					}
					num4 = 0;
					num3 = A_0.Length - 1;
					num2 = 3;
					continue;
					IL_00C9:
					num2 = 12;
					continue;
					IL_015D:
					if (true)
					{
					}
					if (text[0] == A_1)
					{
						num2 = 0;
						continue;
					}
					return -1;
					IL_026F:
					text = A_0[num4];
					num2 = 18;
				}
				IL_009C:
				throw new ArgumentNullException(RecordTableEnumerator.b("圵䨷䠹漻䨽㈿⭁⩃ⅅṇ⭉⁋㭍㕏⅑", num));
				IL_011F:
				throw new ArgumentNullException();
				IL_0149:
				throw new ArgumentNullException(RecordTableEnumerator.b("攵䰷䠹唻倽✿扁ⵃ⡅桇㹉\u244b⭍灏㍑♓\u2455㥗⍙籛㵝şౡ䍣ብ䡧ࡩ५乭ṯݱᡳ\u1a75噷", num));
				IL_0293:
				throw new ArgumentNullException();
			}
			}
		}

		// Token: 0x06005F68 RID: 24424 RVA: 0x003C3150 File Offset: 0x003C2150
		private static int ᜁ(SortedList A_0, char A_1)
		{
			int num = 2;
			switch (0)
			{
			default:
			{
				int num2 = 17;
				for (;;)
				{
					string text;
					int num3;
					int num4;
					switch (num2)
					{
					case 0:
					{
						char c;
						if (c < A_1)
						{
							num2 = 8;
							continue;
						}
						goto IL_00D4;
					}
					case 1:
						goto IL_017A;
					case 2:
						if (text == null)
						{
							num2 = 15;
							continue;
						}
						num2 = 1;
						continue;
					case 3:
						goto IL_02B4;
					case 4:
						return num3;
					case 5:
						goto IL_00D4;
					case 6:
					{
						string text2;
						if (text2 == null)
						{
							num2 = 13;
							continue;
						}
						char c = text2[0];
						num2 = 19;
						continue;
					}
					case 7:
						goto IL_00A7;
					case 8:
						num2 = 9;
						continue;
					case 9:
					{
						int num5;
						if (num4 != num5)
						{
							num2 = 12;
							continue;
						}
						goto IL_0287;
					}
					case 10:
						goto IL_00D4;
					case 11:
						if (text[0] == A_1)
						{
							num2 = 18;
							continue;
						}
						text = (string)A_0.GetKey(num3);
						num2 = 2;
						continue;
					case 12:
					{
						int num5;
						num4 = num5;
						num2 = 14;
						continue;
					}
					case 13:
						goto IL_0166;
					case 14:
						goto IL_00D4;
					case 15:
						goto IL_0133;
					case 16:
					{
						int num5;
						num3 = num5;
						num2 = 10;
						continue;
					}
					case 18:
						return num4;
					case 19:
					{
						char c;
						if (c >= A_1)
						{
							num2 = 21;
							continue;
						}
						num2 = 0;
						continue;
					}
					case 20:
					{
						if (num3 == num4)
						{
							num2 = 24;
							continue;
						}
						int num5 = (num3 + num4) / 2;
						string text2 = (string)A_0.GetKey(num5);
						num2 = 6;
						continue;
					}
					case 21:
						num2 = 23;
						continue;
					case 22:
						if (text == null)
						{
							num2 = 3;
							continue;
						}
						num2 = 11;
						continue;
					case 23:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_017A;
						default:
						{
							if (false)
							{
							}
							int num5;
							if (num3 != num5)
							{
								num2 = 16;
								continue;
							}
							goto IL_0287;
						}
						}
						break;
					case 24:
						goto IL_0287;
					}
					if (true)
					{
					}
					if (A_0 == null)
					{
						num2 = 7;
						continue;
					}
					num4 = 0;
					num3 = A_0.Count - 1;
					num2 = 5;
					continue;
					IL_00D4:
					num2 = 20;
					continue;
					IL_017A:
					if (text[0] == A_1)
					{
						num2 = 4;
						continue;
					}
					return -1;
					IL_0287:
					text = (string)A_0.GetKey(num4);
					num2 = 22;
				}
				IL_00A7:
				throw new ArgumentNullException(RecordTableEnumerator.b("夷䠹主洽㐿ぁⵃ⡅⽇᱉ⵋ≍╏㝑❓", num));
				IL_0133:
				throw new ArgumentNullException();
				IL_0166:
				throw new ArgumentNullException(RecordTableEnumerator.b("欷丹主圽⸿╁摃⽅♇橉㡋♍㕏牑㕓\u2455⩗㭙╛繝\u035f\u0361\u0a63䅥ᱧ䩩\u0e6b୭偯ᱱų\u1a75ᑷ呹", num));
				IL_02B4:
				throw new ArgumentNullException();
			}
			}
		}

		// Token: 0x06005F69 RID: 24425 RVA: 0x003C3438 File Offset: 0x003C2438
		private static int ᜀ(SortedList A_0, char A_1)
		{
			int num = 8;
			switch (0)
			{
			default:
			{
				int num2 = 22;
				for (;;)
				{
					string text;
					int num3;
					int num5;
					switch (num2)
					{
					case 0:
						if (text == null)
						{
							num2 = 24;
							continue;
						}
						num2 = 14;
						continue;
					case 1:
					{
						int num4;
						if (num3 != num4)
						{
							num2 = 7;
							continue;
						}
						goto IL_0287;
					}
					case 2:
					{
						int num4;
						if (num5 != num4)
						{
							num2 = 11;
							continue;
						}
						goto IL_0287;
					}
					case 3:
						return num5;
					case 4:
						goto IL_0132;
					case 5:
					{
						char c;
						if (c > A_1)
						{
							num2 = 13;
							continue;
						}
						num2 = 15;
						continue;
					}
					case 6:
						if (true)
						{
						}
						goto IL_00C9;
					case 7:
					{
						int num4;
						num3 = num4;
						num2 = 21;
						continue;
					}
					case 8:
					{
						if (num5 == num3)
						{
							num2 = 16;
							continue;
						}
						int num4 = (num5 + num3) / 2;
						string text2 = (string)A_0.GetKey(num4);
						num2 = 20;
						continue;
					}
					case 9:
						return num3;
					case 10:
						num2 = 1;
						continue;
					case 11:
					{
						int num4;
						num5 = num4;
						num2 = 23;
						continue;
					}
					case 12:
						goto IL_009C;
					case 13:
						num2 = 2;
						continue;
					case 14:
						if (text[0] == A_1)
						{
							num2 = 9;
							continue;
						}
						text = (string)A_0.GetKey(num5);
						num2 = 19;
						continue;
					case 15:
					{
						char c;
						if (c <= A_1)
						{
							num2 = 10;
							continue;
						}
						goto IL_00C9;
					}
					case 16:
						goto IL_0287;
					case 17:
						goto IL_0181;
					case 18:
						if (text[0] == A_1)
						{
							num2 = 3;
							continue;
						}
						return -1;
					case 19:
						if (text == null)
						{
							num2 = 4;
							continue;
						}
						num2 = 18;
						continue;
					case 20:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0295;
						default:
						{
							if (false)
							{
							}
							string text2;
							if (text2 == null)
							{
								num2 = 17;
								continue;
							}
							char c = text2[0];
							num2 = 5;
							continue;
						}
						}
						break;
					case 21:
						goto IL_00C9;
					case 23:
						goto IL_00C9;
					case 24:
						goto IL_02B4;
					}
					if (A_0 == null)
					{
						num2 = 12;
						continue;
					}
					num3 = 0;
					num5 = A_0.Count - 1;
					num2 = 6;
					continue;
					IL_00C9:
					num2 = 8;
					continue;
					IL_0295:
					num2 = 0;
					continue;
					IL_0287:
					text = (string)A_0.GetKey(num3);
					goto IL_0295;
				}
				IL_009C:
				throw new ArgumentNullException(RecordTableEnumerator.b("弽㈿ぁᝃ㉅㩇⍉≋⥍\u064f㍑㡓⍕㵗⥙", num));
				IL_0132:
				throw new ArgumentNullException();
				IL_0181:
				throw new ArgumentNullException(RecordTableEnumerator.b("洽㐿ぁⵃ⡅⽇橉╋⁍灏♑㱓㍕硗㭙⹛ⱝş᭡䑣ե१ѩ䭫\u1a6d偯\u1071ᅳ噵ᙷ\u0f79ၻች깿", num));
				IL_02B4:
				throw new ArgumentNullException();
			}
			}
		}

		// Token: 0x06005F6A RID: 24426 RVA: 0x003C3720 File Offset: 0x003C2720
		[CLSCompliant(false)]
		internal static Ptg[] ᜀ(spr\u1DE2 A_0, IWorkbook A_1, int A_2, int A_3)
		{
			int num = 9;
			Ptg[] array;
			int num2;
			int num3;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
			{
				IL_0075:
				Ptg[] array2;
				array[num2] = array2[num2].ConvertSharedToken(A_1, A_2, A_3);
				num2++;
				num3 = 1;
				break;
			}
			default:
				if (false)
				{
				}
				switch (0)
				{
				default:
					num3 = 2;
					break;
				}
				break;
			}
			for (;;)
			{
				int num4;
				switch (num3)
				{
				case 0:
					goto IL_0073;
				case 1:
					goto IL_00CD;
				case 3:
					goto IL_00CD;
				case 4:
					if (num2 >= num4)
					{
						num3 = 5;
						continue;
					}
					goto IL_0075;
				case 5:
					return array;
				}
				if (A_0 == null)
				{
					num3 = 0;
					continue;
				}
				Ptg[] array2 = A_0.ᜁ();
				num4 = array2.Length;
				array = new Ptg[num4];
				num2 = 0;
				num3 = 3;
				continue;
				IL_00CD:
				num3 = 4;
			}
			IL_0073:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䰾⥀≂㝄≆ⵈ", num));
		}

		// Token: 0x06005F6B RID: 24427 RVA: 0x003C381C File Offset: 0x003C281C
		internal Ptg[] ᜀ(Ptg[] A_0, int A_1, int A_2, Rectangle A_3, int A_4, Rectangle A_5, int A_6, int A_7)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int i = 0;
					int num = A_0.Length;
					if (true)
					{
					}
					int num2 = 3;
					for (;;)
					{
						IL_0010:
						switch (num2)
						{
						case 0:
							return A_0;
						case 1:
							while (i < num)
							{
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
								{
									if (false)
									{
									}
									Ptg ptg = A_0[i];
									bool flag;
									A_0[i] = ptg.Offset(A_1, A_6 - 1, A_7 - 1, A_2, A_3, A_4, A_5, out flag, this.ᜡ);
									i++;
									num2 = 2;
									goto IL_0010;
								}
								}
							}
							num2 = 0;
							continue;
						case 2:
							goto IL_004A;
						case 3:
							goto IL_004A;
						}
						break;
						IL_004A:
						num2 = 1;
					}
				}
				return A_0;
			}
		}

		// Token: 0x06005F6C RID: 24428 RVA: 0x003C38E0 File Offset: 0x003C28E0
		internal Ptg[] ᜀ(Ptg[] A_0, int A_1, int A_2)
		{
			for (;;)
			{
				int num = 0;
				int num2 = A_0.Length;
				int num3 = 3;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return A_0;
						default:
						{
							if (true)
							{
							}
							if (false)
							{
							}
							if (num >= num2)
							{
								num3 = 1;
								continue;
							}
							Ptg ptg = A_0[num];
							A_0[num] = ptg.Offset(A_1, A_2, this.ᜡ);
							num++;
							num3 = 2;
							continue;
						}
						}
						break;
					case 1:
						return A_0;
					case 2:
						goto IL_0028;
					case 3:
						goto IL_0028;
					}
					break;
					IL_0028:
					num3 = 0;
				}
			}
			return A_0;
		}

		// Token: 0x06005F6D RID: 24429 RVA: 0x003C3980 File Offset: 0x003C2980
		public static void PushOperandToStack(Stack<object> operands, string operand)
		{
			int num = 16;
			int num2 = 2;
			string text;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					sprᯡ sprᯡ;
					if (sprᯡ != null)
					{
						num2 = 6;
						continue;
					}
					goto IL_012B;
				}
				case 1:
					goto IL_00E0;
				case 3:
					goto IL_00FB;
				case 4:
					if (operand == null)
					{
						num2 = 3;
						continue;
					}
					if (true)
					{
					}
					text = operand;
					num2 = 7;
					continue;
				case 5:
				{
					object obj = operands.Peek();
					sprᯡ sprᯡ = obj as sprᯡ;
					goto IL_005B;
				}
				case 6:
				{
					operands.Pop();
					sprᯡ sprᯡ;
					text = sprᯡ.ToString() + operand;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005B;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				}
				case 7:
					if (operands.Count > 0)
					{
						num2 = 5;
						continue;
					}
					goto IL_012B;
				case 8:
					goto IL_004B;
				}
				if (operands == null)
				{
					num2 = 8;
					continue;
				}
				num2 = 4;
				continue;
				IL_005B:
				num2 = 0;
			}
			IL_004B:
			throw new ArgumentNullException(RecordTableEnumerator.b("⥅㡇⽉㹋⽍㹏㙑❓", num));
			IL_00E0:
			goto IL_012B;
			IL_00FB:
			throw new ArgumentNullException(RecordTableEnumerator.b("⥅㡇⽉㹋⽍㹏㙑", num));
			IL_012B:
			operands.Push(text);
		}

		// Token: 0x06005F6E RID: 24430 RVA: 0x003C3AC0 File Offset: 0x003C2AC0
		private Ptg[] ᜀ(string A_0, int A_1, IWorkbook A_2, IWorksheet A_3, Dictionary<Type, sprᨳ> A_4, int A_5, Dictionary<string, string> A_6, ParseFormulaOptions A_7, int A_8, int A_9)
		{
			int num = 16;
			if (true)
			{
			}
			switch (0)
			{
			default:
			{
				List<Ptg> list;
				string text2;
				int num2;
				sprឯ sprឯ;
				int num5;
				int num8;
				for (;;)
				{
					list = new List<Ptg>();
					string text = A_0.Substring(0, A_1);
					text2 = text.ToUpper();
					num2 = FormulaUtil.ᜀ(typeof(spr\u231A), 1, A_4, A_5, A_7);
					int num3 = 25;
					for (;;)
					{
						ExcelFunction excelFunction;
						Dictionary<Type, sprᨳ> dictionary;
						int num7;
						ParseFormulaOptions parseFormulaOptions;
						int num9;
						int num10;
						string[] array;
						switch (num3)
						{
						case 0:
							excelFunction = FormulaUtil.FunctionAliasToId[text2];
							num3 = 5;
							continue;
						case 1:
							goto IL_00F2;
						case 2:
							if ((A_7 & ParseFormulaOptions.RootLevel) != ParseFormulaOptions.None)
							{
								num3 = 15;
								continue;
							}
							goto IL_01AB;
						case 3:
							goto IL_01AB;
						case 4:
							goto IL_015D;
						case 5:
							excelFunction = FormulaUtil.FunctionAliasToId[text2];
							sprឯ = null;
							num3 = 9;
							continue;
						case 6:
						{
							int num4 = FormulaUtil.ᜀ(typeof(spr\u1B43), 1, A_4, A_5, A_7);
							FormulaToken formulaToken = spr\u1B43.ᜀ(num4);
							sprឯ = (sprឯ)FormulaUtil.ᜀ(formulaToken, excelFunction);
							num3 = 20;
							continue;
						}
						case 7:
							if (FormulaUtil.FunctionAliasToId.ContainsKey(text2))
							{
								num3 = 0;
								continue;
							}
							goto IL_02D4;
						case 8:
							if (num5 != -1)
							{
								num3 = 4;
								continue;
							}
							goto IL_02FE;
						case 9:
						{
							if (FormulaUtil.FunctionIdToParamCount.ContainsKey(excelFunction))
							{
								num3 = 6;
								continue;
							}
							int num6 = FormulaUtil.ᜀ(typeof(spr\u231A), 1, A_4, A_5, A_7);
							FormulaToken formulaToken2 = spr\u231A.ᜀ(num6);
							sprឯ = (sprឯ)FormulaUtil.ᜀ(formulaToken2, excelFunction);
							num3 = 22;
							continue;
						}
						case 10:
							num3 = 8;
							continue;
						case 11:
						{
							if (dictionary != null)
							{
								num3 = 16;
								continue;
							}
							string text3;
							list.AddRange(this.ᜀ(text3, A_2, A_3, null, num7, A_6, parseFormulaOptions, A_8, A_9));
							num3 = 24;
							continue;
						}
						case 12:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_02D4;
							default:
								if (false)
								{
								}
								goto IL_0383;
							}
							break;
						case 13:
							goto IL_0270;
						case 14:
							if (FormulaUtil.ᜀ(text, A_2, out num8, out num5))
							{
								num3 = 10;
								continue;
							}
							goto IL_0296;
						case 15:
							parseFormulaOptions--;
							num3 = 3;
							continue;
						case 16:
						{
							string text3;
							list.AddRange(this.ᜀ(text3, A_2, A_3, dictionary, num7, A_6, parseFormulaOptions, A_8, A_9));
							num3 = 19;
							continue;
						}
						case 17:
							list.Add(FormulaUtil.ᜀ(FormulaToken.tAttr, 1, 0));
							num3 = 12;
							continue;
						case 18:
						{
							if (num9 >= num10)
							{
								num3 = 26;
								continue;
							}
							string text3 = array[num9];
							num3 = 11;
							continue;
						}
						case 19:
							goto IL_01CB;
						case 20:
							goto IL_010E;
						case 21:
							if (FormulaUtil.IndexOf(FormulaUtil.\u171B, excelFunction) != -1)
							{
								num3 = 17;
								continue;
							}
							goto IL_0383;
						case 22:
							goto IL_010E;
						case 23:
							goto IL_0270;
						case 24:
							goto IL_01CB;
						case 25:
							if (text2 == RecordTableEnumerator.b("ཅ\u0e47", num))
							{
								num3 = 1;
								continue;
							}
							num3 = 7;
							continue;
						case 26:
							goto IL_0291;
						}
						break;
						IL_010E:
						num3 = 21;
						continue;
						IL_01AB:
						parseFormulaOptions |= ParseFormulaOptions.ParseOperand;
						num9 = 0;
						num10 = array.Length;
						num3 = 13;
						continue;
						IL_01CB:
						num7++;
						num9++;
						num3 = 23;
						continue;
						IL_0270:
						num3 = 18;
						continue;
						IL_02D4:
						num3 = 14;
						continue;
						IL_0383:
						array = sprឯ.ᜀ(A_0, ref A_1, this);
						num7 = 0;
						dictionary = FormulaUtil.\u1715[excelFunction];
						parseFormulaOptions = A_7;
						num3 = 2;
					}
				}
				IL_00F2:
				return this.ᜁ(num2, A_0, A_1, A_2, A_3, A_6, A_7, A_8, A_9);
				IL_015D:
				return this.ᜀ(num2, A_0, A_1, num8, num5, A_2, A_3, A_6, A_7, A_8, A_9);
				IL_0291:
				list.Add(sprឯ);
				return list.ToArray();
				IL_0296:
				throw new ArgumentException(RecordTableEnumerator.b("ፅ♇ⅉ≋⅍❏㱑瑓さⵗ㑙㽛⩝य़ൡ\u0a63䙥٧୩ū୭䩯剱即", num) + text2 + RecordTableEnumerator.b("慅桇ⱉ⍋㱍㵏❑㡓㝕扗穙", num) + A_0);
				IL_02FE:
				return this.ᜀ(num2, A_0, A_1, A_2, A_3, A_6, A_7, A_8, A_9);
			}
			}
		}

		// Token: 0x06005F6F RID: 24431 RVA: 0x003C3F54 File Offset: 0x003C2F54
		internal static bool ᜀ(string A_0, IWorkbook A_1, out int A_2, out int A_3)
		{
			int num = 16;
			switch (0)
			{
			default:
			{
				int num2 = 1;
				for (;;)
				{
					bool flag;
					INamedRange namedRange;
					switch (num2)
					{
					case 0:
					{
						if (A_1 == null)
						{
							num2 = 7;
							continue;
						}
						XlsWorkbook xlsWorkbook = (XlsWorkbook)A_1;
						Match match = FormulaUtil.\u171A.Match(A_0);
						flag = false;
						num2 = 2;
						continue;
					}
					case 2:
					{
						Match match;
						if (match.Success)
						{
							num2 = 11;
							continue;
						}
						goto IL_00CE;
					}
					case 3:
					{
						Match match;
						if (match.Value == A_0)
						{
							num2 = 21;
							continue;
						}
						goto IL_00CE;
					}
					case 4:
						goto IL_00AB;
					case 5:
					{
						XlsWorkbook xlsWorkbook;
						namedRange = xlsWorkbook.Names.Add(A_0);
						num2 = 12;
						continue;
					}
					case 6:
						goto IL_00AB;
					case 7:
						return false;
					case 8:
						goto IL_00AB;
					case 9:
						return flag;
					case 10:
						if (!flag)
						{
							num2 = 13;
							continue;
						}
						return flag;
					case 11:
						num2 = 3;
						continue;
					case 12:
						goto IL_01AF;
					case 13:
						num2 = 17;
						continue;
					case 14:
						goto IL_018D;
					case 15:
						if (A_0.Length == 0)
						{
							num2 = 14;
							continue;
						}
						A_2 = -1;
						A_3 = -1;
						num2 = 0;
						continue;
					case 16:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0093;
						default:
						{
							if (false)
							{
							}
							XlsWorkbook xlsWorkbook;
							namedRange = xlsWorkbook.Names[A_0];
							num2 = 19;
							continue;
						}
						}
						break;
					case 17:
					{
						XlsWorkbook xlsWorkbook;
						if (!xlsWorkbook.ThrowOnUnknownNames)
						{
							num2 = 16;
							continue;
						}
						return flag;
					}
					case 18:
						goto IL_009C;
					case 19:
						if (namedRange == null)
						{
							num2 = 5;
							continue;
						}
						goto IL_01AF;
					case 20:
					{
						XlsWorkbook xlsWorkbook;
						if (FormulaUtil.ᜀ(xlsWorkbook, A_0, ref A_3))
						{
							num2 = 22;
							continue;
						}
						flag = xlsWorkbook.ExternWorkbooks.ContainsExternName(A_0, ref A_2, ref A_3);
						num2 = 8;
						continue;
					}
					case 21:
					{
						XlsWorkbook xlsWorkbook;
						Match match;
						flag = FormulaUtil.ᜀ(xlsWorkbook, match, ref A_2, ref A_3);
						num2 = 6;
						continue;
					}
					case 22:
						flag = true;
						num2 = 4;
						continue;
					}
					goto IL_0085;
					IL_0093:
					num2 = 18;
					continue;
					IL_0085:
					if (true)
					{
					}
					if (A_0 == null)
					{
						goto IL_0093;
					}
					num2 = 15;
					continue;
					IL_00AB:
					num2 = 10;
					continue;
					IL_00CE:
					num2 = 20;
					continue;
					IL_01AF:
					A_3 = namedRange.Index;
					flag = true;
					num2 = 9;
				}
				IL_009C:
				throw new ArgumentNullException(RecordTableEnumerator.b("㕅㱇㡉\u0a4b㭍㹏ㅑ⁓㽕㝗㑙ቛ㽝ൟݡ", num));
				IL_018D:
				throw new ArgumentException(RecordTableEnumerator.b("㕅㱇㡉\u0a4b㭍㹏ㅑ⁓㽕㝗㑙ቛ㽝ൟݡ䑣䭥䡧ᥩᡫᱭ\u196fᱱ፳噵᭷᭹ቻၽ\uef7f\uf681ꒃ\ue485\ued87ꪉ\ue98b\ue38d\ue08f\ue691\ued93", num));
			}
			}
		}

		// Token: 0x06005F70 RID: 24432 RVA: 0x003C4230 File Offset: 0x003C3230
		private static bool ᜀ(XlsWorkbook A_0, string A_1, ref int A_2)
		{
			int num = 3;
			int num2 = 6;
			XlsName xlsName;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return false;
				case 1:
					goto IL_007C;
				case 2:
					if (A_1 == null)
					{
						num2 = 5;
						continue;
					}
					num2 = 4;
					continue;
				case 3:
					if (xlsName == null)
					{
						num2 = 0;
						continue;
					}
					goto IL_010C;
				case 4:
					if (A_1.Length == 0)
					{
						num2 = 1;
						continue;
					}
					xlsName = A_0.InnerNamesColection.ᜅ(A_1) as XlsName;
					num2 = 3;
					continue;
				case 5:
					goto IL_00B3;
				case 7:
					goto IL_0044;
				}
				if (A_0 == null)
				{
					num2 = 7;
				}
				else
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0044;
					default:
						if (false)
						{
						}
						num2 = 2;
						break;
					}
				}
			}
			IL_0044:
			throw new ArgumentNullException(RecordTableEnumerator.b("嬸吺刼吾", num));
			IL_007C:
			throw new ArgumentException(RecordTableEnumerator.b("䨸伺似社㑀ⵂ♄㍆⁈⑊⍌Ŏぐ㹒ご睖瑘筚⹜⭞፠\u0a62\u0b64f䥨ࡪ౬ŮὰᱲŴ坶᭸Ṻ嵼\u1a7e\uec80\uf382\uf184ﺆ", num));
			IL_00B3:
			throw new ArgumentNullException(RecordTableEnumerator.b("䨸伺似社㑀ⵂ♄㍆⁈⑊⍌Ŏぐ㹒ご", num));
			IL_010C:
			if (true)
			{
			}
			A_2 = xlsName.Index;
			return xlsName.IsFunction;
		}

		// Token: 0x06005F71 RID: 24433 RVA: 0x003C4360 File Offset: 0x003C3360
		private static bool ᜀ(XlsWorkbook A_0, Match A_1, ref int A_2, ref int A_3)
		{
			int num = 13;
			switch (0)
			{
			default:
			{
				int num2 = 14;
				XlsExternWorkbook xlsExternWorkbook;
				string value2;
				for (;;)
				{
					string text;
					int length;
					string value;
					switch (num2)
					{
					case 0:
						goto IL_0088;
					case 1:
						return false;
					case 2:
						if (text != null)
						{
							num2 = 11;
							continue;
						}
						goto IL_02A0;
					case 3:
						if (text.Length == 0)
						{
							num2 = 9;
							continue;
						}
						goto IL_0225;
					case 4:
						num2 = 5;
						continue;
					case 5:
						if (text[length - 1] == ']')
						{
							num2 = 17;
							continue;
						}
						goto IL_01F7;
					case 6:
						goto IL_01F7;
					case 7:
						if (xlsExternWorkbook == null)
						{
							num2 = 1;
							continue;
						}
						goto IL_02B5;
					case 8:
						if (xlsExternWorkbook == null)
						{
							num2 = 16;
							continue;
						}
						goto IL_02B5;
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02A0;
						default:
							if (false)
							{
							}
							goto IL_02A0;
						}
						break;
					case 10:
						if (value.Length > 0)
						{
							num2 = 13;
							continue;
						}
						xlsExternWorkbook = A_0.ExternWorkbooks.GetBookByShortName(text);
						num2 = 8;
						continue;
					case 11:
						num2 = 3;
						continue;
					case 12:
						if (text[0] == '[')
						{
							num2 = 4;
							continue;
						}
						goto IL_01F7;
					case 13:
						xlsExternWorkbook = A_0.ExternWorkbooks[value + text];
						num2 = 7;
						continue;
					case 15:
						goto IL_0225;
					case 16:
						return false;
					case 17:
						text = text.Substring(1, length - 2);
						num2 = 6;
						continue;
					}
					if (true)
					{
					}
					if (A_1 == null)
					{
						num2 = 0;
						continue;
					}
					value = A_1.Groups[RecordTableEnumerator.b("ፂ⑄㍆ⅈ", num)].Value;
					text = A_1.Groups[RecordTableEnumerator.b("ł⩄⡆≈Պⱌ≎㑐", num)].Value;
					string text2 = A_1.Groups[RecordTableEnumerator.b("၂ⵄ≆ⱈ㽊\u034c⹎㱐㙒", num)].Value;
					value2 = A_1.Groups[RecordTableEnumerator.b("ᅂ⑄⥆⹈⹊\u034c⹎㱐㙒", num)].Value;
					num2 = 2;
					continue;
					IL_01F7:
					xlsExternWorkbook = null;
					num2 = 10;
					continue;
					IL_0225:
					length = text.Length;
					num2 = 12;
					continue;
					IL_02A0:
					text = text2;
					text2 = null;
					num2 = 15;
				}
				IL_0088:
				throw new ArgumentNullException(RecordTableEnumerator.b("⹂", num));
				IL_02B5:
				A_2 = xlsExternWorkbook.Index;
				A_3 = xlsExternWorkbook.ExternNames.ᜂ(value2);
				return A_3 >= 0;
			}
			}
		}

		// Token: 0x06005F72 RID: 24434 RVA: 0x003C4644 File Offset: 0x003C3644
		private Ptg[] ᜁ(int A_0, string A_1, int A_2, IWorkbook A_3, IWorksheet A_4, Dictionary<string, string> A_5, ParseFormulaOptions A_6, int A_7, int A_8)
		{
			int num = 18;
			switch (0)
			{
			default:
			{
				List<Ptg> list;
				sprឯ sprឯ;
				for (;;)
				{
					list = new List<Ptg>();
					ExcelFunction excelFunction = ExcelFunction.IF;
					FormulaToken formulaToken = spr\u231A.ᜀ(A_0);
					sprឯ = (sprឯ)FormulaUtil.ᜀ(formulaToken, excelFunction);
					int num2 = 5;
					for (;;)
					{
						int num3;
						int num6;
						int num7;
						int num8;
						Ptg[] array2;
						int num11;
						int num12;
						string[] array3;
						bool flag;
						int num13;
						switch (num2)
						{
						case 0:
						{
							List<Ptg[]> list2;
							string text;
							Dictionary<Type, sprᨳ> dictionary;
							ParseFormulaOptions parseFormulaOptions;
							list2.Add(this.ᜀ(text, A_3, A_4, dictionary, num3, A_5, parseFormulaOptions, A_7, A_8));
							num2 = 3;
							continue;
						}
						case 1:
							goto IL_03CC;
						case 2:
						{
							List<Ptg[]> list2;
							Ptg[] array = list2[2];
							int num4 = 0;
							int num5 = array.Length;
							num2 = 33;
							continue;
						}
						case 3:
							goto IL_0259;
						case 4:
							goto IL_00FC;
						case 5:
							if (FormulaUtil.IndexOf(FormulaUtil.\u171B, excelFunction) != -1)
							{
								num2 = 9;
								continue;
							}
							goto IL_029A;
						case 6:
							num2 = 30;
							continue;
						case 7:
							goto IL_01F9;
						case 8:
						{
							Ptg[] array;
							list.AddRange(array);
							list.Add(FormulaUtil.ᜀ(FormulaToken.tAttr, new object[] { num6, 3 }));
							num2 = 12;
							continue;
						}
						case 9:
							list.Add(FormulaUtil.ᜀ(FormulaToken.tAttr, 1, 0));
							num2 = 13;
							continue;
						case 10:
						{
							int num4;
							int num5;
							if (num4 >= num5)
							{
								num2 = 11;
								continue;
							}
							Ptg[] array;
							ExcelVersion version;
							num7 += array[num4].GetSize(version);
							num4++;
							num2 = 32;
							continue;
						}
						case 11:
							num7 += 4;
							num2 = 7;
							continue;
						case 12:
							goto IL_04D1;
						case 13:
							goto IL_029A;
						case 14:
						{
							Ptg[] array;
							if (array != null)
							{
								num2 = 8;
								continue;
							}
							goto IL_0546;
						}
						case 15:
							goto IL_0417;
						case 16:
						{
							List<Ptg[]> list2;
							list.AddRange(list2[0]);
							num8 = 0;
							num7 = 0;
							array2 = list2[1];
							Ptg[] array = null;
							ExcelVersion version = ((XlsWorkbook)A_3).Version;
							int num9 = 0;
							int num10 = array2.Length;
							num2 = 15;
							continue;
						}
						case 17:
						{
							if (num11 >= num12)
							{
								num2 = 16;
								continue;
							}
							string text = array3[num11];
							num2 = 29;
							continue;
						}
						case 18:
							goto IL_0417;
						case 19:
							goto IL_03C7;
						case 20:
							goto IL_0259;
						case 21:
							num2 = 22;
							continue;
						case 22:
							if (array3.Length == 3)
							{
								num2 = 2;
								continue;
							}
							goto IL_01F9;
						case 23:
						{
							if (array3.Length < 2)
							{
								num2 = 19;
								continue;
							}
							num3 = 0;
							Dictionary<Type, sprᨳ> dictionary = FormulaUtil.\u1715[excelFunction];
							List<Ptg[]> list2 = new List<Ptg[]>(4);
							ParseFormulaOptions parseFormulaOptions = A_6;
							num2 = 25;
							continue;
						}
						case 24:
							if (!flag)
							{
								num2 = 6;
								continue;
							}
							num2 = 27;
							continue;
						case 25:
							if ((A_6 & ParseFormulaOptions.RootLevel) != ParseFormulaOptions.None)
							{
								num2 = 26;
								continue;
							}
							goto IL_00FC;
						case 26:
						{
							ParseFormulaOptions parseFormulaOptions;
							parseFormulaOptions--;
							num2 = 4;
							continue;
						}
						case 27:
							num13 = 8;
							goto IL_02CA;
						case 28:
						{
							int num9;
							int num10;
							if (num9 >= num10)
							{
								num2 = 21;
								continue;
							}
							ExcelVersion version;
							num8 += array2[num9].GetSize(version);
							num9++;
							num2 = 18;
							continue;
						}
						case 29:
						{
							Dictionary<Type, sprᨳ> dictionary;
							if (dictionary != null)
							{
								num2 = 0;
								continue;
							}
							if (true)
							{
							}
							List<Ptg[]> list2;
							string text;
							ParseFormulaOptions parseFormulaOptions;
							list2.Add(this.ᜀ(text, A_3, A_4, null, num3, A_5, parseFormulaOptions, A_7, A_8));
							num2 = 20;
							continue;
						}
						case 30:
							num13 = 0;
							goto IL_02CA;
						case 31:
							goto IL_03CC;
						case 32:
							goto IL_046B;
						case 33:
							goto IL_046B;
						case 34:
							if (array3.Length <= 3)
							{
								num2 = 35;
								continue;
							}
							goto IL_0285;
						case 35:
							num2 = 23;
							continue;
						}
						break;
						IL_00FC:
						num11 = 0;
						num12 = array3.Length;
						num2 = 1;
						continue;
						IL_01F9:
						list.Add(FormulaUtil.ᜀ(FormulaToken.tAttr, new object[]
						{
							2,
							num8 + 4
						}));
						list.AddRange(array2);
						flag = (A_6 & ParseFormulaOptions.InArray) == ParseFormulaOptions.None;
						num2 = 24;
						continue;
						IL_0259:
						num3++;
						num11++;
						num2 = 31;
						continue;
						IL_029A:
						array3 = sprឯ.ᜀ(A_1, ref A_2, this);
						num2 = 34;
						continue;
						IL_02CA:
						num6 = num13;
						list.Add(FormulaUtil.ᜀ(FormulaToken.tAttr, new object[]
						{
							num6,
							num7 + 3
						}));
						num2 = 14;
						continue;
						IL_03CC:
						num2 = 17;
						continue;
						IL_0417:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0285;
						default:
							if (false)
							{
							}
							num2 = 28;
							continue;
						}
						IL_046B:
						num2 = 10;
					}
				}
				IL_0285:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("\u0947㡉⭋㭍㵏㝑㩓≕硗㥙㍛⭝\u0e5fᙡ䑣\u0b65ᵧᥩᡫ乭ቯ\u1771味䑵塷ᕹ\u0e7b幽덿", num), A_1);
				IL_03C7:
				goto IL_0285;
				IL_04D1:
				IL_0546:
				list.Add(sprឯ);
				return list.ToArray();
			}
			}
		}

		// Token: 0x06005F73 RID: 24435 RVA: 0x003C4BA4 File Offset: 0x003C3BA4
		private Ptg[] ᜀ(int A_0, string A_1, int A_2, IWorkbook A_3, IWorksheet A_4, Dictionary<string, string> A_5, ParseFormulaOptions A_6, int A_7, int A_8)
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
			string leftUnaryOperand = this.GetLeftUnaryOperand(A_1, A_2);
			XlsWorkbook xlsWorkbook = (XlsWorkbook)A_3;
			int num;
			int nameIndexes = xlsWorkbook.ExternWorkbooks.GetNameIndexes(leftUnaryOperand, out num);
			return this.ᜀ(A_0, A_1, A_2, nameIndexes, num, A_3, A_4, A_5, A_6, A_7, A_8);
		}

		// Token: 0x06005F74 RID: 24436 RVA: 0x003C4C18 File Offset: 0x003C3C18
		private Ptg[] ᜀ(int A_0, string A_1, int A_2, int A_3, int A_4, IWorkbook A_5, IWorksheet A_6, Dictionary<string, string> A_7, ParseFormulaOptions A_8, int A_9, int A_10)
		{
			switch (0)
			{
			default:
			{
				List<Ptg> list;
				sprឯ sprឯ;
				for (;;)
				{
					list = new List<Ptg>();
					ExcelFunction excelFunction = ExcelFunction.CustomFunction;
					FormulaToken formulaToken = spr\u231A.ᜀ(A_0);
					sprឯ = (sprឯ)FormulaUtil.ᜀ(formulaToken, excelFunction);
					int num = 5;
					for (;;)
					{
						Ptg ptg;
						int num2;
						int num3;
						string[] array;
						Dictionary<Type, sprᨳ> dictionary;
						int num4;
						ParseFormulaOptions parseFormulaOptions;
						switch (num)
						{
						case 0:
							ptg = FormulaUtil.ᜀ(FormulaToken.tNameX1, new object[] { A_3, A_4 });
							goto IL_0188;
						case 1:
							num = 10;
							continue;
						case 2:
							if (A_3 == -1)
							{
								if (true)
								{
								}
								num = 1;
								continue;
							}
							num = 0;
							continue;
						case 3:
							goto IL_0134;
						case 4:
						{
							if (num2 >= num3)
							{
								num = 8;
								continue;
							}
							string text = array[num2];
							num = 12;
							continue;
						}
						case 5:
							if (FormulaUtil.IndexOf(FormulaUtil.\u171B, excelFunction) != -1)
							{
								num = 6;
								continue;
							}
							goto IL_020D;
						case 6:
							list.Add(FormulaUtil.ᜀ(FormulaToken.tAttr, 1, 0));
							num = 13;
							continue;
						case 7:
							IL_02C4:
							goto IL_0134;
						case 8:
							goto IL_0155;
						case 9:
							goto IL_00C9;
						case 10:
							ptg = FormulaUtil.ᜀ(FormulaToken.tName1, new object[] { A_4 });
							goto IL_0188;
						case 11:
							goto IL_02A2;
						case 12:
						{
							if (dictionary != null)
							{
								num = 17;
								continue;
							}
							string text;
							list.AddRange(this.ᜀ(text, A_5, A_6, null, num4, A_7, parseFormulaOptions, A_9, A_10));
							num = 14;
							continue;
						}
						case 13:
							goto IL_020D;
						case 14:
							goto IL_02A2;
						case 15:
							if ((A_8 & ParseFormulaOptions.RootLevel) != ParseFormulaOptions.None)
							{
								num = 16;
								continue;
							}
							goto IL_00C9;
						case 16:
							parseFormulaOptions--;
							num = 9;
							continue;
						case 17:
						{
							string text;
							list.AddRange(this.ᜀ(text, A_5, A_6, dictionary, num4, A_7, parseFormulaOptions, A_9, A_10));
							num = 11;
							continue;
						}
						}
						break;
						IL_00C9:
						num = 2;
						continue;
						IL_0134:
						num = 4;
						continue;
						IL_020D:
						XlsWorkbook xlsWorkbook = (XlsWorkbook)A_5;
						array = sprឯ.ᜀ(A_1, ref A_2, this);
						num4 = 0;
						dictionary = FormulaUtil.\u1715[excelFunction];
						parseFormulaOptions = A_8;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02C4;
						default:
							if (false)
							{
							}
							num = 15;
							continue;
						}
						IL_0188:
						Ptg ptg2 = ptg;
						list.Add(ptg2);
						num2 = 0;
						num3 = array.Length;
						num = 3;
						continue;
						IL_02A2:
						num4++;
						num2++;
						num = 7;
					}
				}
				IL_0155:
				list.Add(sprឯ);
				return list.ToArray();
			}
			}
		}

		// Token: 0x06005F75 RID: 24437 RVA: 0x003C4EFC File Offset: 0x003C3EFC
		internal static Ptg ᜃ(string A_0, int A_1)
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
			string text = FormulaUtil.ᜀ(A_0, A_1);
			ConstructorInfo constructorInfo = FormulaUtil.ErrorNameToConstructor[text];
			return (Ptg)constructorInfo.Invoke(new object[] { A_0 });
		}

		// Token: 0x06005F76 RID: 24438 RVA: 0x003C4F64 File Offset: 0x003C3F64
		private Ptg[] ᜀ(string A_0, IWorkbook A_1, IWorksheet A_2, Dictionary<Type, sprᨳ> A_3, int A_4, Dictionary<string, string> A_5, ParseFormulaOptions A_6, int A_7, int A_8)
		{
			while (A_0.Length != 0)
			{
				Ptg[] array;
				try
				{
					A_6 |= ParseFormulaOptions.ParseOperand;
					array = this.ᜁ(A_0, A_2, A_3, A_4, A_5, A_6, A_7, A_8);
					goto IL_0046;
				}
				catch (Exception)
				{
					throw;
				}
				break;
				IL_0046:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				if (false)
				{
				}
				return array;
				IL_002A:
				if (true)
				{
				}
				return new Ptg[] { FormulaUtil.ᜀ(FormulaToken.tMissingArgument, A_0) };
			}
			goto IL_002A;
		}

		// Token: 0x06005F77 RID: 24439 RVA: 0x003C4FF0 File Offset: 0x003C3FF0
		private static sprឯ ᜀ(char A_0)
		{
			string text;
			for (;;)
			{
				if (true)
				{
				}
				text = A_0.ToString();
				if (A_0 == '(')
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				goto Block_1;
			}
			return (sprឯ)FormulaUtil.ᜀ(FormulaToken.tParentheses, text);
			Block_1:
			if (false)
			{
			}
			FormulaToken formulaToken = spr\u23FA.ᜀ(text);
			return (sprឯ)FormulaUtil.ᜀ(formulaToken, text);
		}

		// Token: 0x06005F78 RID: 24440 RVA: 0x003C505C File Offset: 0x003C405C
		private sprឯ ᜁ(string A_0)
		{
			for (;;)
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0048;
					case 1:
						goto IL_0054;
					case 2:
						num = 1;
						continue;
					}
					if (!(A_0 == this.ᜧ))
					{
						if (true)
						{
						}
						num = 2;
					}
					else
					{
						num = 0;
					}
				}
				IL_0054:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0074;
				}
			}
			IL_0048:
			FormulaToken formulaToken = FormulaToken.tCellRangeList;
			goto IL_0082;
			IL_0074:
			if (false)
			{
			}
			formulaToken = spr᱃.ᜀ(A_0);
			IL_0082:
			FormulaToken formulaToken2 = formulaToken;
			return (sprឯ)FormulaUtil.ᜀ(formulaToken2, A_0);
		}

		// Token: 0x06005F79 RID: 24441 RVA: 0x003C50F8 File Offset: 0x003C40F8
		public static bool IsCell(string strFormula, bool bR1C1, out string strRow, out string strColumn)
		{
			int num = 8;
			int num2 = 11;
			bool flag2;
			for (;;)
			{
				Match match;
				bool flag;
				Regex regex;
				switch (num2)
				{
				case 0:
					num2 = 1;
					continue;
				case 1:
					flag = match.Value == strFormula;
					goto IL_015E;
				case 2:
					strRow = match.Groups[RecordTableEnumerator.b("氽⼿㕁畃", num)].Value;
					strColumn = match.Groups[RecordTableEnumerator.b("紽⼿⹁ㅃ⭅♇等", num)].Value;
					num2 = 10;
					continue;
				case 3:
					flag = false;
					goto IL_015E;
				case 4:
					if (match.Success)
					{
						num2 = 0;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0104;
					default:
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				case 5:
					if (flag2)
					{
						num2 = 2;
						continue;
					}
					strRow = null;
					strColumn = null;
					num2 = 9;
					continue;
				case 6:
					goto IL_0104;
				case 7:
					regex = FormulaUtil.CellR1C1Regex;
					goto IL_010B;
				case 8:
					num2 = 6;
					continue;
				case 9:
					return flag2;
				case 10:
					return flag2;
				case 11:
					if (true)
					{
					}
					break;
				}
				if (!bR1C1)
				{
					num2 = 8;
					continue;
				}
				num2 = 7;
				continue;
				IL_010B:
				Regex regex2 = regex;
				match = regex2.Match(strFormula);
				num2 = 4;
				continue;
				IL_0104:
				regex = FormulaUtil.CellRegex;
				goto IL_010B;
				IL_015E:
				flag2 = flag;
				num2 = 5;
			}
			return flag2;
		}

		// Token: 0x06005F7A RID: 24442 RVA: 0x003C5288 File Offset: 0x003C4288
		internal bool ᜀ(string A_0, bool A_1, out string A_2, out string A_3, out string A_4, out string A_5)
		{
			int num = 1;
			switch (0)
			{
			default:
			{
				bool flag;
				for (;;)
				{
					A_3 = null;
					A_5 = null;
					A_2 = null;
					A_4 = null;
					int num2 = 8;
					for (;;)
					{
						Regex regex;
						Match match;
						switch (num2)
						{
						case 0:
							A_2 = A_0;
							A_4 = A_0;
							num2 = 18;
							continue;
						case 1:
							if (flag)
							{
								goto IL_039B;
							}
							return flag;
						case 2:
							regex = FormulaUtil.CellRangeRegex;
							goto IL_014C;
						case 3:
							match = FormulaUtil.CellRangeR1C1ShortRegex.Match(A_0);
							flag = FormulaUtil.ᜀ(match, A_0);
							num2 = 6;
							continue;
						case 4:
							return flag;
						case 5:
							num2 = 2;
							continue;
						case 6:
							if (A_0[0] == 'R')
							{
								num2 = 0;
								continue;
							}
							A_5 = A_0;
							A_3 = A_0;
							num2 = 4;
							continue;
						case 7:
							if (flag)
							{
								num2 = 17;
								continue;
							}
							match = FormulaUtil.FullColumnRangeRegex.Match(A_0);
							flag = FormulaUtil.ᜀ(match, A_0);
							num2 = 1;
							continue;
						case 8:
							if (!A_1)
							{
								num2 = 5;
								continue;
							}
							num2 = 14;
							continue;
						case 9:
							return flag;
						case 10:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_039B;
							default:
								if (false)
								{
								}
								A_3 = match.Groups[RecordTableEnumerator.b("琶嘸场䠼刾⽀牂", num)].Value;
								A_5 = match.Groups[RecordTableEnumerator.b("琶嘸场䠼刾⽀煂", num)].Value;
								A_2 = RecordTableEnumerator.b("ጶ࠸", num);
								A_4 = RecordTableEnumerator.b("ጶ", num) + this.ᜡ.MaxRowCount.ToString();
								num2 = 9;
								continue;
							}
							break;
						case 11:
							if (true)
							{
							}
							if (flag)
							{
								num2 = 12;
								continue;
							}
							num2 = 16;
							continue;
						case 12:
							A_3 = match.Groups[RecordTableEnumerator.b("琶嘸场䠼刾⽀牂", num)].Value;
							A_5 = match.Groups[RecordTableEnumerator.b("琶嘸场䠼刾⽀煂", num)].Value;
							A_2 = match.Groups[RecordTableEnumerator.b("收嘸䰺\u0c3c", num)].Value;
							A_4 = match.Groups[RecordTableEnumerator.b("收嘸䰺༼", num)].Value;
							num2 = 13;
							continue;
						case 13:
							return flag;
						case 14:
							regex = FormulaUtil.CellRangeR1C1Regex;
							goto IL_014C;
						case 15:
							return flag;
						case 16:
							if (A_1)
							{
								num2 = 3;
								continue;
							}
							match = FormulaUtil.FullRowRangeRegex.Match(A_0);
							flag = FormulaUtil.ᜀ(match, A_0);
							num2 = 7;
							continue;
						case 17:
							A_3 = RecordTableEnumerator.b("ጶ砸", num);
							A_5 = RecordTableEnumerator.b("ጶ", num) + sprṔ.ᜀ(this.ᜡ.MaxColumnCount);
							A_2 = match.Groups[RecordTableEnumerator.b("收嘸䰺\u0c3c", num)].Value;
							A_4 = match.Groups[RecordTableEnumerator.b("收嘸䰺༼", num)].Value;
							num2 = 15;
							continue;
						case 18:
							return flag;
						}
						break;
						IL_014C:
						Regex regex2 = regex;
						match = regex2.Match(A_0);
						flag = FormulaUtil.ᜀ(match, A_0);
						num2 = 11;
						continue;
						IL_039B:
						num2 = 10;
					}
				}
				return flag;
			}
			}
		}

		// Token: 0x06005F7B RID: 24443 RVA: 0x003C5660 File Offset: 0x003C4660
		private static bool ᜀ(Match A_0, string A_1)
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_0.Index == 0)
					{
						num = 2;
						continue;
					}
					return false;
				case 1:
					num = 0;
					continue;
				case 2:
					goto IL_007D;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (!A_0.Success)
					{
						return false;
					}
					break;
				}
				if (true)
				{
				}
				num = 1;
			}
			IL_007D:
			return A_0.Length == A_1.Length;
		}

		// Token: 0x06005F7C RID: 24444 RVA: 0x003C56F8 File Offset: 0x003C46F8
		public static bool IsCell3D(string strFormula, bool bR1C1, out string strSheetName, out string strRow, out string strColumn)
		{
			int num = 12;
			int num2 = 2;
			Match match;
			for (;;)
			{
				Regex regex;
				bool flag;
				bool flag2;
				switch (num2)
				{
				case 0:
					regex = FormulaUtil.CellR1C13DRegex;
					goto IL_016C;
				case 1:
					num2 = 8;
					continue;
				case 3:
					flag = false;
					goto IL_0124;
				case 4:
					goto IL_0141;
				case 5:
					if (flag2)
					{
						num2 = 4;
						continue;
					}
					goto IL_01B4;
				case 6:
					if (match.Index == 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_0059;
				case 7:
					if (true)
					{
					}
					regex = FormulaUtil.Cell3DRegex;
					goto IL_016C;
				case 8:
					goto IL_006F;
				case 9:
					if (match.Success)
					{
						num2 = 10;
						continue;
					}
					goto IL_0059;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006F;
					default:
						if (false)
						{
						}
						num2 = 6;
						continue;
					}
					break;
				case 11:
					num2 = 7;
					continue;
				}
				if (!bR1C1)
				{
					num2 = 11;
					continue;
				}
				num2 = 0;
				continue;
				IL_0059:
				num2 = 3;
				continue;
				IL_0124:
				flag2 = flag;
				num2 = 5;
				continue;
				IL_006F:
				flag = match.Length == strFormula.Length;
				goto IL_0124;
				IL_016C:
				Regex regex2 = regex;
				match = regex2.Match(strFormula);
				num2 = 9;
			}
			IL_0141:
			strSheetName = match.Groups[RecordTableEnumerator.b("ᅁⱃ⍅ⵇ㹉ɋ⽍㵏㝑", num)].Value;
			strSheetName = FormulaUtil.ᜂ(strSheetName);
			strRow = match.Groups[RecordTableEnumerator.b("၁⭃ㅅ祇", num)].Value;
			strColumn = match.Groups[RecordTableEnumerator.b("Ł⭃⩅㵇❉≋罍", num)].Value;
			return true;
			IL_01B4:
			strSheetName = null;
			strRow = null;
			strColumn = null;
			return false;
		}

		// Token: 0x06005F7D RID: 24445 RVA: 0x003C58C4 File Offset: 0x003C48C4
		public bool IsCellRange3D(string strFormula, bool bR1C1, out string strSheetName, out string strRow1, out string strColumn1, out string strRow2, out string strColumn2)
		{
			int num = 19;
			switch (0)
			{
			default:
			{
				Match match;
				bool flag;
				for (;;)
				{
					IL_00CB:
					strSheetName = null;
					strRow1 = null;
					strColumn1 = null;
					strRow2 = null;
					strColumn2 = null;
					int num2;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_02B8:
						if (match.Index != 0)
						{
							goto IL_0263;
						}
						num2 = 14;
						break;
					default:
						if (false)
						{
						}
						num2 = 7;
						break;
					}
					for (;;)
					{
						IL_001C:
						Regex regex;
						bool flag2;
						bool flag3;
						Regex regex2;
						switch (num2)
						{
						case 0:
							num2 = 36;
							continue;
						case 1:
							goto IL_0319;
						case 2:
							goto IL_04D9;
						case 3:
							num2 = 41;
							continue;
						case 4:
							goto IL_05FE;
						case 5:
							num2 = 22;
							continue;
						case 6:
							if (!flag)
							{
								num2 = 19;
								continue;
							}
							goto IL_04FD;
						case 7:
							if (!bR1C1)
							{
								num2 = 21;
								continue;
							}
							num2 = 11;
							continue;
						case 8:
							strSheetName = match.Groups[RecordTableEnumerator.b("ᩈ⍊⡌⩎═ᵒ㑔㩖㱘", num)].Value;
							num2 = 31;
							continue;
						case 9:
							if (bR1C1)
							{
								num2 = 12;
								continue;
							}
							goto IL_03BC;
						case 10:
							if (match.Success)
							{
								num2 = 17;
								continue;
							}
							goto IL_0130;
						case 11:
							regex = FormulaUtil.CellRangeR1C13DRegex;
							goto IL_051D;
						case 12:
							match = FormulaUtil.CellRangeR1C13DShortRegex.Match(strFormula);
							flag = FormulaUtil.ᜀ(match, strFormula);
							num2 = 18;
							continue;
						case 13:
							if (match.Success)
							{
								num2 = 5;
								continue;
							}
							goto IL_0263;
						case 14:
							if (true)
							{
							}
							num2 = 40;
							continue;
						case 15:
							flag2 = false;
							goto IL_06A7;
						case 16:
							goto IL_04FD;
						case 17:
							num2 = 26;
							continue;
						case 18:
							if (flag)
							{
								num2 = 8;
								continue;
							}
							goto IL_06B9;
						case 19:
							num2 = 35;
							continue;
						case 20:
							regex = FormulaUtil.CellRange3DRegex;
							goto IL_051D;
						case 21:
							num2 = 20;
							continue;
						case 22:
							goto IL_02B8;
						case 23:
							if (!flag)
							{
								num2 = 34;
								continue;
							}
							goto IL_03BC;
						case 24:
							if (flag)
							{
								num2 = 2;
								continue;
							}
							match = FormulaUtil.Full3DColumnRangeRegex.Match(strFormula);
							flag = FormulaUtil.ᜀ(match, strFormula);
							num2 = 30;
							continue;
						case 25:
							strSheetName = match.Groups[RecordTableEnumerator.b("ᩈ⍊⡌⩎═ᵒ㑔㩖㱘", num)].Value;
							strRow1 = match.Groups[RecordTableEnumerator.b("ᭈ⑊㩌繎", num)].Value;
							strColumn1 = match.Groups[RecordTableEnumerator.b("\u0a48⑊⅌㩎㱐㵒摔", num)].Value;
							strRow2 = match.Groups[RecordTableEnumerator.b("ᭈ⑊㩌絎", num)].Value;
							strColumn2 = match.Groups[RecordTableEnumerator.b("\u0a48⑊⅌㩎㱐㵒杔", num)].Value;
							num2 = 4;
							continue;
						case 26:
							if (match.Index == 0)
							{
								num2 = 3;
								continue;
							}
							goto IL_0130;
						case 27:
						{
							string text;
							strRow1 = (text = strFormula.Substring(strSheetName.Length + 1));
							strRow2 = text;
							num2 = 29;
							continue;
						}
						case 28:
							flag3 = false;
							goto IL_0486;
						case 29:
							goto IL_01D6;
						case 30:
							if (flag)
							{
								num2 = 1;
								continue;
							}
							goto IL_0399;
						case 31:
						{
							if (strFormula[strSheetName.Length + 1] == 'R')
							{
								num2 = 27;
								continue;
							}
							string text2;
							strColumn2 = (text2 = strFormula.Substring(strSheetName.Length + 1));
							strColumn1 = text2;
							num2 = 33;
							continue;
						}
						case 32:
							if (flag)
							{
								num2 = 25;
								continue;
							}
							goto IL_06B9;
						case 33:
							goto IL_023E;
						case 34:
							num2 = 9;
							continue;
						case 35:
							if (!bR1C1)
							{
								num2 = 0;
								continue;
							}
							num2 = 39;
							continue;
						case 36:
							regex2 = FormulaUtil.CellRange3DRegex2;
							goto IL_0182;
						case 37:
							match = FormulaUtil.Full3DRowRangeRegex.Match(strFormula);
							flag = FormulaUtil.ᜀ(match, strFormula);
							num2 = 24;
							continue;
						case 38:
							if (!flag)
							{
								num2 = 37;
								continue;
							}
							goto IL_0399;
						case 39:
							regex2 = FormulaUtil.CellRangeR1C13DRegex2;
							goto IL_0182;
						case 40:
							flag3 = match.Length == strFormula.Length;
							goto IL_0486;
						case 41:
							flag2 = match.Length == strFormula.Length;
							goto IL_06A7;
						}
						goto IL_00CB;
						IL_0130:
						num2 = 15;
						continue;
						IL_0182:
						Regex regex3 = regex2;
						match = regex3.Match(strFormula);
						num2 = 10;
						continue;
						IL_0399:
						num2 = 23;
						continue;
						IL_03BC:
						num2 = 32;
						continue;
						IL_0486:
						flag = flag3;
						num2 = 6;
						continue;
						IL_04FD:
						num2 = 38;
						continue;
						IL_051D:
						regex3 = regex;
						match = regex3.Match(strFormula);
						num2 = 13;
						continue;
						IL_06A7:
						flag = flag2;
						num2 = 16;
					}
					IL_0263:
					num2 = 28;
					goto IL_001C;
				}
				IL_01D6:
				IL_023E:
				goto IL_06B9;
				IL_0319:
				strSheetName = match.Groups[RecordTableEnumerator.b("ᩈ⍊⡌⩎═ᵒ㑔㩖㱘", num)].Value;
				strColumn1 = match.Groups[RecordTableEnumerator.b("\u0a48⑊⅌㩎㱐㵒摔", num)].Value;
				strColumn2 = match.Groups[RecordTableEnumerator.b("\u0a48⑊⅌㩎㱐㵒杔", num)].Value;
				strRow1 = RecordTableEnumerator.b("浈穊", num);
				strRow2 = RecordTableEnumerator.b("浈", num) + this.ᜡ.MaxRowCount.ToString();
				strSheetName = FormulaUtil.ᜂ(strSheetName);
				return flag;
				IL_04D9:
				strSheetName = match.Groups[RecordTableEnumerator.b("ᩈ⍊⡌⩎═ᵒ㑔㩖㱘", num)].Value;
				strColumn1 = RecordTableEnumerator.b("浈\u0a4a", num);
				strColumn2 = RecordTableEnumerator.b("浈", num) + sprṔ.ᜀ(this.ᜡ.MaxColumnCount);
				strRow1 = match.Groups[RecordTableEnumerator.b("ᭈ⑊㩌繎", num)].Value;
				strRow2 = match.Groups[RecordTableEnumerator.b("ᭈ⑊㩌絎", num)].Value;
				strSheetName = FormulaUtil.ᜂ(strSheetName);
				return flag;
				IL_05FE:
				IL_06B9:
				strSheetName = FormulaUtil.ᜂ(strSheetName);
				return flag;
			}
			}
		}

		// Token: 0x06005F7E RID: 24446 RVA: 0x003C5F94 File Offset: 0x003C4F94
		private static bool ᜂ(string A_0, int A_1)
		{
			bool flag;
			using (Dictionary<string, ConstructorInfo>.KeyCollection.Enumerator enumerator = FormulaUtil.ErrorNameToConstructor.Keys.GetEnumerator())
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00B0:
					num = 5;
					break;
				default:
					if (false)
					{
					}
					num = 0;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 1:
						flag = true;
						num = 4;
						continue;
					case 2:
					{
						string text;
						if (string.Compare(A_0, A_1, text, 0, text.Length) == 0)
						{
							num = 1;
							continue;
						}
						break;
					}
					case 3:
					{
						if (!enumerator.MoveNext())
						{
							num = 6;
							continue;
						}
						string text = enumerator.Current;
						num = 2;
						continue;
					}
					case 4:
						goto IL_00AE;
					case 5:
						goto IL_00B8;
					case 6:
						goto IL_0077;
					}
					IL_005E:
					num = 3;
					continue;
					goto IL_005E;
				}
				IL_0077:
				goto IL_00B0;
				IL_00AE:
				goto IL_00CB;
				IL_00B8:
				return false;
			}
			IL_00CB:
			if (true)
			{
			}
			return flag;
		}

		// Token: 0x06005F7F RID: 24447 RVA: 0x003C6090 File Offset: 0x003C5090
		private static bool ᜀ(string A_0, IWorkbook A_1, IWorksheet A_2)
		{
			bool flag;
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
				for (;;)
				{
					flag = false;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (!flag)
							{
								num = 7;
								continue;
							}
							return flag;
						case 1:
							return flag;
						case 2:
							if (A_2 != null)
							{
								num = 4;
								continue;
							}
							goto IL_0082;
						case 3:
							goto IL_0082;
						case 4:
							flag = ((XlsWorksheet)A_2).Names.Contains(A_0);
							num = 3;
							continue;
						case 5:
							if (A_1 != null)
							{
								num = 6;
								continue;
							}
							return flag;
						case 6:
							flag = A_1.Names.Contains(A_0);
							num = 1;
							continue;
						case 7:
							num = 5;
							continue;
						}
						break;
						IL_0082:
						num = 0;
					}
				}
				break;
			}
			return flag;
		}

		// Token: 0x06005F80 RID: 24448 RVA: 0x003C6170 File Offset: 0x003C5170
		private static int ᜀ(string A_0, int A_1, char[] A_2, int A_3)
		{
			int num = 3;
			switch (0)
			{
			default:
				for (;;)
				{
					bool flag = false;
					int num2 = FormulaUtil.ᜀ(FormulaUtil.OpenBrackets, A_0[A_1]);
					int num3 = 19;
					for (;;)
					{
						int num4;
						int length;
						switch (num3)
						{
						case 0:
							if (FormulaUtil.ᜀ(A_2, A_0[num4]) != -1)
							{
								num3 = 6;
								continue;
							}
							goto IL_00ED;
						case 1:
							goto IL_0176;
						case 2:
							if (num4 < 0)
							{
								num3 = 8;
								continue;
							}
							if (true)
							{
							}
							num3 = 10;
							continue;
						case 3:
							flag = true;
							num3 = 1;
							continue;
						case 4:
						{
							char c;
							if (FormulaUtil.ᜀ(FormulaUtil.StringBrackets, c) != -1)
							{
								num3 = 3;
								continue;
							}
							goto IL_0176;
						}
						case 5:
							return num4;
						case 6:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0152;
							default:
								if (false)
								{
								}
								num4 = FormulaUtil.ᜀ(A_0, num4, A_2, A_3);
								num3 = 18;
								continue;
							}
							break;
						case 7:
						{
							char c = FormulaUtil.CloseBrackets[num2];
							num3 = 20;
							continue;
						}
						case 8:
							goto IL_0171;
						case 9:
							if (!flag)
							{
								num3 = 17;
								continue;
							}
							goto IL_00ED;
						case 10:
						{
							char c;
							if (A_0[num4] == c)
							{
								num3 = 5;
								continue;
							}
							num3 = 9;
							continue;
						}
						case 11:
							if (num4 < length)
							{
								num3 = 16;
								continue;
							}
							goto IL_028F;
						case 12:
							goto IL_01B0;
						case 13:
							goto IL_0130;
						case 14:
							goto IL_0209;
						case 15:
						{
							if (num2 == -1)
							{
								num3 = 13;
								continue;
							}
							char c = FormulaUtil.OpenBrackets[num2];
							num3 = 14;
							continue;
						}
						case 16:
							goto IL_0152;
						case 17:
							num3 = 0;
							continue;
						case 18:
							goto IL_00ED;
						case 19:
							if (num2 != -1)
							{
								num3 = 7;
								continue;
							}
							num2 = FormulaUtil.ᜀ(FormulaUtil.CloseBrackets, A_0[A_1]);
							num3 = 15;
							continue;
						case 20:
							goto IL_0209;
						case 21:
							goto IL_01B0;
						}
						break;
						IL_00ED:
						num4 += A_3;
						num3 = 21;
						continue;
						IL_0152:
						num3 = 2;
						continue;
						IL_0176:
						num4 = A_1 + A_3;
						length = A_0.Length;
						num3 = 12;
						continue;
						IL_01B0:
						num3 = 11;
						continue;
						IL_0209:
						num3 = 4;
					}
				}
				IL_0130:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("樸䬺堼尾⡀╂ⱄ≆ⵈ歊㵌⁎≐㩒⅔㹖㙘㕚絜㙞በ䍢\u0b64ࡦᵨ䭪౬佮ŰᱲٴṶ൸ቺቼᅾꆀ\uec82\ue384Ꞇ\ueb88力\uec8c\uec8e敖\uf692\ue194", num));
				IL_0171:
				IL_028F:
				throw new ArgumentException(RecordTableEnumerator.b("簸䌺䴼䴾⑀あ㙄⹆♈╊浌♎≐獒㱔㥖⽘㩚ㅜ㙞ՠ䵢䕤⑦ࡨժ䩬\u1b6e兰ᕲᱴ\u1976ᵸ孺Ṽၾ\uf380\uf182\ue084\uf486麗\ue48a\ue38c\ueb8e\uf890ﶒ\uf294랖ﮘ\ue99aﲜﲞ쪠욢톤", num));
			}
		}

		// Token: 0x06005F81 RID: 24449 RVA: 0x003C6420 File Offset: 0x003C5420
		private static bool ᜁ(string A_0, int A_1)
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
			return FormulaUtil.ᜀ(A_0, A_1, FormulaUtil.UnaryOperations) != -1;
		}

		// Token: 0x06005F82 RID: 24450 RVA: 0x003C6470 File Offset: 0x003C5470
		private bool ᜀ(string A_0, int A_1, out int A_2)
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
			A_2 = FormulaUtil.ᜀ(A_0, A_1, this.ᜤ);
			return A_2 != -1;
		}

		// Token: 0x06005F83 RID: 24451 RVA: 0x003C64C4 File Offset: 0x003C54C4
		private static bool ᜀ(string A_0, out int A_1)
		{
			for (;;)
			{
				A_1 = -1;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00A7;
					case 1:
						if (A_1 != -1)
						{
							num = 0;
							continue;
						}
						return false;
					case 2:
						if (FormulaUtil.ᜀ(FormulaUtil.StringBrackets, A_0[0]) == -1)
						{
							A_1 = A_0.IndexOf('(');
							num = 1;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A7;
						default:
							if (false)
							{
							}
							num = 3;
							continue;
						}
						break;
					case 3:
						goto IL_0065;
					}
					break;
				}
			}
			IL_0065:
			if (true)
			{
			}
			return false;
			IL_00A7:
			return FormulaUtil.FindCorrespondingBracket(A_0, A_1) == A_0.Length - 1;
		}

		// Token: 0x06005F84 RID: 24452 RVA: 0x003C6580 File Offset: 0x003C5580
		private static string ᜀ(string A_0, int A_1)
		{
			int num = 14;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_014F;
				case 2:
					goto IL_003B;
				}
				if (A_0[A_1] != '#')
				{
					num2 = 2;
				}
				else
				{
					Dictionary<string, ConstructorInfo>.KeyCollection.Enumerator enumerator = FormulaUtil.ErrorNameToConstructor.Keys.GetEnumerator();
					if (true)
					{
					}
					num2 = 0;
				}
			}
			IL_003B:
			IL_00FA:
			throw new ArgumentException(RecordTableEnumerator.b("\u0a43⥅㱇橉⥋㱍≏㵑♓癕⭗⹙⹛㝝\u0e5fա", num));
			IL_014F:
			try
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00DF:
					num2 = 5;
					break;
				default:
					if (false)
					{
					}
					num2 = 1;
					break;
				}
				string text2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00A3;
					case 2:
					{
						string text;
						if (string.Compare(A_0, A_1, text, 0, text.Length) == 0)
						{
							num2 = 3;
							continue;
						}
						break;
					}
					case 3:
					{
						string text;
						text2 = text;
						num2 = 6;
						continue;
					}
					case 4:
					{
						Dictionary<string, ConstructorInfo>.KeyCollection.Enumerator enumerator;
						if (!enumerator.MoveNext())
						{
							num2 = 0;
							continue;
						}
						string text = enumerator.Current;
						num2 = 2;
						continue;
					}
					case 5:
						goto IL_00EA;
					case 6:
						goto IL_00AF;
					}
					IL_008A:
					num2 = 4;
					continue;
					goto IL_008A;
				}
				IL_00A3:
				goto IL_00DF;
				IL_00AF:
				return text2;
				IL_00EA:
				goto IL_010E;
			}
			finally
			{
				Dictionary<string, ConstructorInfo>.KeyCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			goto IL_00FA;
			IL_010E:
			throw new ArgumentException(RecordTableEnumerator.b("Ń㑅㩇╉㹋湍㹏㍑㥓㍕硗ⵙ㵛ⵝ䁟ౡ\u0b63ብ䡧౩\u036b\u1b6dṯᙱ", num));
		}

		// Token: 0x06005F85 RID: 24453 RVA: 0x003C66F4 File Offset: 0x003C56F4
		private static int ᜀ(Type A_0, Dictionary<Type, sprᨳ> A_1, int A_2)
		{
			int num = 3;
			sprᨳ sprᨳ;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (A_1.TryGetValue(A_0, out sprᨳ))
						{
							num = 5;
							continue;
						}
						break;
					}
					num = 1;
					continue;
				case 1:
					if (sprᨳ == null)
					{
						num = 2;
						continue;
					}
					return 2;
				case 2:
					num = 4;
					continue;
				case 4:
					if (A_0 != typeof(sprᦊ))
					{
						num = 7;
						continue;
					}
					return 2;
				case 5:
					goto IL_00CA;
				case 6:
					return 2;
				case 7:
					goto IL_0067;
				}
				if (A_1 == null)
				{
					num = 6;
				}
				else
				{
					num = 0;
				}
			}
			return 2;
			IL_0067:
			return FormulaUtil.ᜀ(typeof(sprᦊ), A_1, A_2);
			IL_00CA:
			return sprᨳ.ᜀ(A_2);
		}

		// Token: 0x06005F86 RID: 24454 RVA: 0x003C67EC File Offset: 0x003C57EC
		internal static int ᜀ(Type A_0, int A_1, Dictionary<Type, sprᨳ> A_2, int A_3, ParseFormulaOptions A_4)
		{
			int num3;
			for (;;)
			{
				switch (0)
				{
				default:
					for (;;)
					{
						bool flag = (A_4 & ParseFormulaOptions.InName) != ParseFormulaOptions.None;
						int num = 15;
						for (;;)
						{
							int num2;
							int num4;
							switch (num)
							{
							case 0:
								num2 = 3;
								goto IL_01A0;
							case 1:
								return 2;
							case 2:
								num = 8;
								continue;
							case 3:
								num = 4;
								continue;
							case 4:
							{
								bool flag2;
								if (!flag2)
								{
									num = 19;
									continue;
								}
								num = 12;
								continue;
							}
							case 5:
								num3 = 2;
								num = 6;
								continue;
							case 6:
								goto IL_0215;
							case 7:
								if (!flag)
								{
									num = 3;
									continue;
								}
								num = 11;
								continue;
							case 8:
							{
								bool flag3;
								if (!flag3)
								{
									num = 5;
									continue;
								}
								return num3;
							}
							case 9:
								num = 10;
								continue;
							case 10:
							{
								bool flag4;
								if (flag4)
								{
									if (true)
									{
									}
									num = 2;
									continue;
								}
								return num3;
							}
							case 11:
								num4 = 2;
								goto IL_00C9;
							case 12:
								num4 = 2;
								goto IL_00C9;
							case 13:
								goto IL_0095;
							case 14:
								num4 = 0;
								goto IL_00C9;
							case 15:
								if (flag)
								{
									num = 13;
									continue;
								}
								num = 16;
								continue;
							case 16:
							{
								if (A_2 == null)
								{
									num = 1;
									continue;
								}
								int num5 = FormulaUtil.ᜀ(A_0, A_2, A_3) - 1;
								bool flag3 = (A_4 & ParseFormulaOptions.RootLevel) != ParseFormulaOptions.None;
								bool flag2 = (A_4 & ParseFormulaOptions.InArray) != ParseFormulaOptions.None;
								bool flag4 = (A_4 & ParseFormulaOptions.ParseComplexOperand) != ParseFormulaOptions.None;
								num = 21;
								continue;
							}
							case 17:
								if (num3 == 1)
								{
									num = 9;
									continue;
								}
								return num3;
							case 18:
								num = 20;
								continue;
							case 19:
								num = 14;
								continue;
							case 20:
							{
								int num5;
								num2 = num5;
								goto IL_01A0;
							}
							case 21:
							{
								bool flag3;
								if (!flag3)
								{
									num = 18;
									continue;
								}
								num = 0;
								continue;
							}
							}
							break;
							IL_00C9:
							int num6 = num4;
							int num7;
							num3 = FormulaUtil.\u1713[num7][A_1][num6];
							num = 17;
							continue;
							IL_01A0:
							num7 = num2;
							num = 7;
						}
					}
					IL_0095:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_022D;
					}
					break;
				}
			}
			IL_0215:
			return num3;
			IL_022D:
			if (false)
			{
			}
			return 1;
		}

		// Token: 0x06005F87 RID: 24455 RVA: 0x003C6A50 File Offset: 0x003C5A50
		internal static Ptg ᜀ(DataProvider A_0, ref int A_1, ExcelVersion A_2)
		{
			int num = 12;
			FormulaToken formulaToken;
			Ptg ptg;
			for (;;)
			{
				formulaToken = (FormulaToken)A_0.ReadByte(A_1);
				if (!FormulaUtil.\u1719.TryGetValue(formulaToken, out ptg))
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					break;
				}
				goto IL_0070;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			throw new ArgumentException(RecordTableEnumerator.b("Ł╃⡅♇╉㡋湍㙏㭑㩓㉕硗᱙㍛ⱝൟᝡࡣݥ䡧ṩ\u036bխᕯᱱ味ŵᅷ\u0e79ᑻ幽\ue37f\ued81\ue083\ue385늇ꪉ", num) + formulaToken);
			IL_0070:
			ptg = (Ptg)ptg.Clone();
			ptg.TokenCode = formulaToken;
			A_1++;
			ptg.InfillPTG(A_0, ref A_1, A_2);
			return ptg;
		}

		// Token: 0x06005F88 RID: 24456 RVA: 0x003C6AF0 File Offset: 0x003C5AF0
		internal static Ptg ᜁ(FormulaToken A_0)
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
			FormulaUtil.ᜀ ᜀ = FormulaUtil.\u1718[A_0];
			Ptg ptg = ᜀ.ᜊ();
			ptg.TokenCode = A_0;
			return ptg;
		}

		// Token: 0x06005F89 RID: 24457 RVA: 0x003C6B48 File Offset: 0x003C5B48
		internal static Ptg ᜀ(FormulaToken A_0)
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
			FormulaUtil.ᜀ ᜀ = FormulaUtil.\u1718[A_0];
			Ptg ptg = ᜀ.ᜀ(A_0);
			ptg.TokenCode = A_0;
			return ptg;
		}

		// Token: 0x06005F8A RID: 24458 RVA: 0x003C6BA0 File Offset: 0x003C5BA0
		internal static Ptg ᜀ(FormulaToken A_0, string A_1)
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
			FormulaUtil.ᜀ ᜀ = FormulaUtil.\u1718[A_0];
			Ptg ptg = ᜀ.ᜀ(A_1);
			ptg.TokenCode = A_0;
			return ptg;
		}

		// Token: 0x06005F8B RID: 24459 RVA: 0x003C6BF8 File Offset: 0x003C5BF8
		internal static Ptg ᜀ(FormulaToken A_0, string A_1, IWorkbook A_2)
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
			FormulaUtil.ᜀ ᜀ = FormulaUtil.\u1718[A_0];
			Ptg ptg = ᜀ.ᜀ(A_1, A_2);
			ptg.TokenCode = A_0;
			return ptg;
		}

		// Token: 0x06005F8C RID: 24460 RVA: 0x003C6C50 File Offset: 0x003C5C50
		internal static Ptg ᜀ(FormulaToken A_0, params object[] A_1)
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
			FormulaUtil.ᜀ ᜀ = FormulaUtil.\u1718[A_0];
			Ptg ptg = ᜀ.ᜀ(A_1);
			ptg.TokenCode = A_0;
			return ptg;
		}

		// Token: 0x06005F8D RID: 24461 RVA: 0x003C6CA8 File Offset: 0x003C5CA8
		[CLSCompliant(false)]
		internal static Ptg ᜀ(FormulaToken A_0, ushort A_1, ushort A_2)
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
			FormulaUtil.ᜀ ᜀ = FormulaUtil.\u1718[A_0];
			Ptg ptg = ᜀ.ᜀ(A_1, A_2);
			ptg.TokenCode = A_0;
			return ptg;
		}

		// Token: 0x06005F8E RID: 24462 RVA: 0x003C6D00 File Offset: 0x003C5D00
		[CLSCompliant(false)]
		internal static Ptg ᜀ(FormulaToken A_0, ExcelFunction A_1)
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
			FormulaUtil.ᜀ ᜀ = FormulaUtil.\u1718[A_0];
			Ptg ptg = ᜀ.ᜀ(A_1);
			ptg.TokenCode = A_0;
			return ptg;
		}

		// Token: 0x06005F8F RID: 24463 RVA: 0x003C6D58 File Offset: 0x003C5D58
		internal static Ptg ᜀ(FormulaToken A_0, int A_1, int A_2, string A_3, string A_4, bool A_5)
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
			FormulaUtil.ᜀ ᜀ = FormulaUtil.\u1718[A_0];
			Ptg ptg = ᜀ.ᜀ(A_1, A_2, A_3, A_4, A_5);
			ptg.TokenCode = A_0;
			return ptg;
		}

		// Token: 0x06005F90 RID: 24464 RVA: 0x003C6DB8 File Offset: 0x003C5DB8
		internal static Ptg ᜀ(FormulaToken A_0, int A_1, int A_2, string A_3, string A_4, string A_5, string A_6, bool A_7, IWorkbook A_8)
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
			FormulaUtil.ᜀ ᜀ = FormulaUtil.\u1718[A_0];
			Ptg ptg = ᜀ.ᜀ(A_1, A_2, A_3, A_4, A_5, A_6, A_7, A_8);
			ptg.TokenCode = A_0;
			return ptg;
		}

		// Token: 0x06005F91 RID: 24465 RVA: 0x003C6E1C File Offset: 0x003C5E1C
		internal static Ptg ᜀ(FormulaToken A_0, int A_1, int A_2, int A_3, string A_4, string A_5, string A_6, string A_7, bool A_8, IWorkbook A_9)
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
			FormulaUtil.ᜀ ᜀ = FormulaUtil.\u1718[A_0];
			Ptg ptg = ᜀ.ᜀ(A_1, A_2, A_3, A_4, A_5, A_6, A_7, A_8, A_9);
			ptg.TokenCode = A_0;
			return ptg;
		}

		// Token: 0x06005F92 RID: 24466 RVA: 0x003C6E84 File Offset: 0x003C5E84
		private static Ptg[] ᜀ(Ptg[] A_0)
		{
			switch (0)
			{
			default:
			{
				List<Ptg> list;
				for (;;)
				{
					list = new List<Ptg>();
					int num = 0;
					int num2 = 16;
					for (;;)
					{
						Ptg ptg;
						switch (num2)
						{
						case 0:
							if (!(ptg is spr\u1DFC))
							{
								num2 = 5;
								continue;
							}
							goto IL_00E6;
						case 1:
						{
							sprᯡ sprᯡ = ptg as sprᯡ;
							num2 = 2;
							continue;
						}
						case 2:
						{
							sprᯡ sprᯡ;
							if (!sprᯡ.ᜅ())
							{
								num2 = 6;
								continue;
							}
							goto IL_00E6;
						}
						case 3:
							goto IL_00E6;
						case 4:
							goto IL_0083;
						case 5:
							num2 = 14;
							continue;
						case 6:
							num2 = 15;
							continue;
						case 7:
						{
							sprᯡ sprᯡ;
							if (!sprᯡ.ᜆ())
							{
								num2 = 9;
								continue;
							}
							goto IL_00E6;
						}
						case 8:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_010C;
							default:
								if (false)
								{
								}
								num2 = 7;
								continue;
							}
							break;
						case 9:
							goto IL_01D4;
						case 10:
							if (num >= A_0.Length)
							{
								num2 = 12;
								continue;
							}
							ptg = A_0[num];
							num2 = 11;
							continue;
						case 11:
							goto IL_010C;
						case 12:
							goto IL_0169;
						case 13:
							goto IL_0149;
						case 14:
							if (ptg is sprᢜ)
							{
								num2 = 17;
								continue;
							}
							goto IL_0083;
						case 15:
						{
							sprᯡ sprᯡ;
							if (!sprᯡ.ᜏ())
							{
								num2 = 8;
								continue;
							}
							goto IL_00E6;
						}
						case 16:
							goto IL_0149;
						case 17:
						{
							sprᢜ sprᢜ = ptg as sprᢜ;
							list.AddRange(sprᢜ.ᜂ());
							num2 = 4;
							continue;
						}
						}
						break;
						IL_0083:
						list.Add(ptg);
						num2 = 3;
						continue;
						IL_00E6:
						num++;
						num2 = 13;
						continue;
						IL_010C:
						if (ptg is sprᯡ)
						{
							num2 = 1;
							continue;
						}
						goto IL_01D4;
						IL_0149:
						num2 = 10;
						continue;
						IL_01D4:
						num2 = 0;
					}
				}
				IL_0169:
				if (true)
				{
				}
				return list.ToArray();
			}
			}
		}

		// Token: 0x06005F93 RID: 24467 RVA: 0x003C709C File Offset: 0x003C609C
		private string ᜀ(string A_0)
		{
			int num = 16;
			int num2 = 1;
			for (;;)
			{
				int num4;
				switch (num2)
				{
				case 0:
				{
					if (A_0[A_0.Length - 1] != '%')
					{
						num2 = 6;
						continue;
					}
					string leftUnaryOperand = this.GetLeftUnaryOperand(A_0, A_0.Length - 1);
					int num3 = A_0.Length - leftUnaryOperand.Length - 1;
					A_0 = A_0.Insert(num3, RecordTableEnumerator.b("捅", num));
					A_0 = A_0.Substring(0, A_0.Length - 1);
					num4--;
					num2 = 2;
					continue;
				}
				case 2:
					if (true)
					{
					}
					if (num4 == 0)
					{
						num2 = 5;
						continue;
					}
					goto IL_0108;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0147;
					default:
						goto IL_0059;
					}
					break;
				case 4:
					goto IL_0147;
				case 5:
					goto IL_00EF;
				case 6:
					return A_0;
				}
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
				num4 = A_0.Length;
				num2 = 4;
				continue;
				IL_0108:
				num2 = 0;
				continue;
				IL_0147:
				goto IL_0108;
			}
			IL_0059:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("㕅㱇㡉\u0a4b⅍≏㽑⅓㩕㥗", num));
			IL_00EF:
			throw new ArgumentException(RecordTableEnumerator.b("㕅㱇㡉\u0a4b⅍≏㽑⅓㩕㥗", num));
		}

		// Token: 0x06005F94 RID: 24468 RVA: 0x003C71F4 File Offset: 0x003C61F4
		internal static void ᜀ(string A_0, ExcelFunction A_1, sprᨳ[] A_2, int A_3)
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
			FormulaUtil.FunctionAliasToId.Remove(A_0);
			FormulaUtil.\u1715.Remove(A_1);
			FormulaUtil.FunctionIdToAlias.Remove(A_1);
			FormulaUtil.FunctionIdToParamCount.Remove(A_1);
			FormulaUtil.ᜁ(A_0, A_1, A_2, A_3);
		}

		// Token: 0x17000F83 RID: 3971
		// (get) Token: 0x06005F95 RID: 24469 RVA: 0x003C7268 File Offset: 0x003C6268
		public static Dictionary<int, string> ErrorCodeToName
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
				return FormulaUtil.\u1716;
			}
		}

		// Token: 0x17000F84 RID: 3972
		// (get) Token: 0x06005F96 RID: 24470 RVA: 0x003C72A8 File Offset: 0x003C62A8
		public static Dictionary<string, int> ErrorNameToCode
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
				return FormulaUtil.\u1717;
			}
		}

		// Token: 0x17000F85 RID: 3973
		// (get) Token: 0x06005F97 RID: 24471 RVA: 0x003C72E8 File Offset: 0x003C62E8
		public string ArrayRowSeparator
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
				return this.ᜦ;
			}
		}

		// Token: 0x17000F86 RID: 3974
		// (get) Token: 0x06005F98 RID: 24472 RVA: 0x003C732C File Offset: 0x003C632C
		public string OperandsSeparator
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
				return this.ᜧ;
			}
		}

		// Token: 0x17000F87 RID: 3975
		// (get) Token: 0x06005F99 RID: 24473 RVA: 0x003C7370 File Offset: 0x003C6370
		// (set) Token: 0x06005F9A RID: 24474 RVA: 0x003C73B4 File Offset: 0x003C63B4
		public NumberFormatInfo NumberFormat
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
				return this.ᜠ;
			}
			set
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
				this.ᜠ = value;
			}
		}

		// Token: 0x17000F88 RID: 3976
		// (get) Token: 0x06005F9B RID: 24475 RVA: 0x003C73F8 File Offset: 0x003C63F8
		public IWorkbook ParentWorkbook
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
				return this.ᜡ;
			}
		}

		// Token: 0x06005F9C RID: 24476 RVA: 0x003C743C File Offset: 0x003C643C
		internal static bool ᜁ(ExcelFunction A_0)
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
			return Array.IndexOf<ExcelFunction>(FormulaUtil.ᜟ, A_0) >= 0;
		}

		// Token: 0x06005F9D RID: 24477 RVA: 0x003C7488 File Offset: 0x003C6488
		internal static bool ᜀ(ExcelFunction A_0)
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
			return Array.IndexOf<ExcelFunction>(FormulaUtil.\u171E, A_0) >= 0;
		}

		// Token: 0x06005F9E RID: 24478 RVA: 0x003C74D4 File Offset: 0x003C64D4
		internal bool ᜂ(Ptg[] A_0)
		{
			switch (0)
			{
			default:
			{
				int num = 9;
				for (;;)
				{
					int num2;
					int num3;
					bool flag;
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A7;
						default:
						{
							if (false)
							{
							}
							if (num2 >= num3)
							{
								num = 2;
								continue;
							}
							Ptg ptg = A_0[num2];
							sprẄ sprẄ = ptg as sprẄ;
							num = 7;
							continue;
						}
						}
						break;
					case 1:
						goto IL_00B5;
					case 2:
						return flag;
					case 3:
					{
						sprẄ sprẄ;
						if (this.ᜡ.IsExternalReference((int)sprẄ.ᜁ()))
						{
							num = 4;
							continue;
						}
						goto IL_00F1;
					}
					case 4:
						flag = true;
						num = 10;
						continue;
					case 5:
						return false;
					case 6:
						goto IL_00B5;
					case 7:
					{
						sprẄ sprẄ;
						if (sprẄ != null)
						{
							num = 8;
							continue;
						}
						goto IL_00F1;
					}
					case 8:
						if (true)
						{
						}
						num = 3;
						continue;
					case 10:
						return flag;
					}
					if (A_0 == null)
					{
						num = 5;
						continue;
					}
					flag = false;
					num2 = 0;
					num3 = A_0.Length;
					IL_00A7:
					num = 6;
					continue;
					IL_00B5:
					num = 0;
					continue;
					IL_00F1:
					num2++;
					num = 1;
				}
				return false;
			}
			}
		}

		// Token: 0x04002DC5 RID: 11717
		internal const int ᜀ = 0;

		// Token: 0x04002DC6 RID: 11718
		internal const int ᜁ = 1;

		// Token: 0x04002DC7 RID: 11719
		private const int ᜂ = 2;

		// Token: 0x04002DC8 RID: 11720
		private const int ᜃ = 0;

		// Token: 0x04002DC9 RID: 11721
		private const int ᜄ = 1;

		// Token: 0x04002DCA RID: 11722
		private const int ᜅ = 2;

		// Token: 0x04002DCB RID: 11723
		private const int ᜆ = 3;

		// Token: 0x04002DCC RID: 11724
		public const int DEF_NAME_INDEX = 1;

		// Token: 0x04002DCD RID: 11725
		public const int DEF_REFERENCE_INDEX = 2;

		// Token: 0x04002DCE RID: 11726
		public const int DEF_ARRAY_INDEX = 2;

		// Token: 0x04002DCF RID: 11727
		internal const int ᜇ = 8;

		// Token: 0x04002DD0 RID: 11728
		internal const int ᜈ = 0;

		// Token: 0x04002DD1 RID: 11729
		private const char ᜉ = '[';

		// Token: 0x04002DD2 RID: 11730
		private const char ᜊ = ']';

		// Token: 0x04002DD3 RID: 11731
		internal const string ᜋ = "Column1";

		// Token: 0x04002DD4 RID: 11732
		internal const string ᜌ = "Column2";

		// Token: 0x04002DD5 RID: 11733
		internal const string ᜍ = "Row1";

		// Token: 0x04002DD6 RID: 11734
		internal const string ᜎ = "Row2";

		// Token: 0x04002DD7 RID: 11735
		private const char ᜏ = '\'';

		// Token: 0x04002DD8 RID: 11736
		public const string Excel2010FunctionPrefix = "_xlfn.";

		// Token: 0x04002DD9 RID: 11737
		public const string DEF_SHEETNAME_GROUP = "SheetName";

		// Token: 0x04002DDA RID: 11738
		public const string DEF_BOOKNAME_GROUP = "BookName";

		// Token: 0x04002DDB RID: 11739
		public const string DEF_RANGENAME_GROUP = "RangeName";

		// Token: 0x04002DDC RID: 11740
		public const string DEF_ROW_GROUP = "Row1";

		// Token: 0x04002DDD RID: 11741
		public const string DEF_COLUMN_GROUP = "Column1";

		// Token: 0x04002DDE RID: 11742
		public const string DEF_PATH_GROUP = "Path";

		// Token: 0x04002DDF RID: 11743
		private const string ᜐ = "SheetName";

		// Token: 0x04002DE0 RID: 11744
		private const string ᜑ = "[^][:\\/?]*";

		// Token: 0x04002DE1 RID: 11745
		private static RegexOptions \u1712;

		// Token: 0x04002DE2 RID: 11746
		private static readonly int[][][] \u1713;

		// Token: 0x04002DE3 RID: 11747
		public static readonly char[] OpenBrackets;

		// Token: 0x04002DE4 RID: 11748
		public static readonly char[] CloseBrackets;

		// Token: 0x04002DE5 RID: 11749
		public static readonly char[] StringBrackets;

		// Token: 0x04002DE6 RID: 11750
		public static readonly string[] UnaryOperations;

		// Token: 0x04002DE7 RID: 11751
		public static readonly string[] PlusMinusArray;

		// Token: 0x04002DE8 RID: 11752
		private static readonly SortedList \u1714;

		// Token: 0x04002DE9 RID: 11753
		public static readonly Dictionary<ExcelFunction, string> FunctionIdToAlias;

		// Token: 0x04002DEA RID: 11754
		public static readonly Dictionary<ExcelFunction, int> FunctionIdToParamCount;

		// Token: 0x04002DEB RID: 11755
		public static readonly Dictionary<string, ExcelFunction> FunctionAliasToId;

		// Token: 0x04002DEC RID: 11756
		internal static readonly Dictionary<ExcelFunction, Dictionary<Type, sprᨳ>> \u1715;

		// Token: 0x04002DED RID: 11757
		public static readonly Dictionary<string, ConstructorInfo> ErrorNameToConstructor;

		// Token: 0x04002DEE RID: 11758
		private static readonly Dictionary<int, string> \u1716;

		// Token: 0x04002DEF RID: 11759
		private static readonly Dictionary<string, int> \u1717;

		// Token: 0x04002DF0 RID: 11760
		private static readonly Dictionary<FormulaToken, FormulaUtil.ᜀ> \u1718;

		// Token: 0x04002DF1 RID: 11761
		private static readonly Dictionary<FormulaToken, Ptg> \u1719;

		// Token: 0x04002DF2 RID: 11762
		public static readonly Regex CellRegex;

		// Token: 0x04002DF3 RID: 11763
		public static readonly Regex CellR1C1Regex;

		// Token: 0x04002DF4 RID: 11764
		public static readonly Regex CellRangeRegex;

		// Token: 0x04002DF5 RID: 11765
		public static readonly Regex FullRowRangeRegex;

		// Token: 0x04002DF6 RID: 11766
		public static readonly Regex FullColumnRangeRegex;

		// Token: 0x04002DF7 RID: 11767
		public static readonly Regex Full3DRowRangeRegex;

		// Token: 0x04002DF8 RID: 11768
		public static readonly Regex Full3DColumnRangeRegex;

		// Token: 0x04002DF9 RID: 11769
		public static readonly Regex CellRangeR1C1Regex;

		// Token: 0x04002DFA RID: 11770
		public static readonly Regex CellRangeR1C1ShortRegex;

		// Token: 0x04002DFB RID: 11771
		public static readonly Regex CellRangeR1C13DShortRegex;

		// Token: 0x04002DFC RID: 11772
		public static readonly Regex Cell3DRegex;

		// Token: 0x04002DFD RID: 11773
		public static readonly Regex CellR1C13DRegex;

		// Token: 0x04002DFE RID: 11774
		public static readonly Regex CellRange3DRegex;

		// Token: 0x04002DFF RID: 11775
		public static readonly Regex CellRange3DRegex2;

		// Token: 0x04002E00 RID: 11776
		public static readonly Regex CellRangeR1C13DRegex;

		// Token: 0x04002E01 RID: 11777
		public static readonly Regex CellRangeR1C13DRegex2;

		// Token: 0x04002E02 RID: 11778
		private static readonly Regex \u171A;

		// Token: 0x04002E03 RID: 11779
		internal static readonly ExcelFunction[] \u171B;

		// Token: 0x04002E04 RID: 11780
		internal static readonly FormulaToken[] \u171C;

		// Token: 0x04002E05 RID: 11781
		internal static readonly FormulaToken[] \u171D;

		// Token: 0x04002E06 RID: 11782
		private static readonly ExcelFunction[] \u171E;

		// Token: 0x04002E07 RID: 11783
		private static readonly ExcelFunction[] ᜟ;

		// Token: 0x04002E08 RID: 11784
		private NumberFormatInfo ᜠ;

		// Token: 0x04002E09 RID: 11785
		private XlsWorkbook ᜡ;

		// Token: 0x04002E0A RID: 11786
		private static readonly string[] ᜢ;

		// Token: 0x04002E0B RID: 11787
		private string[][] ᜣ;

		// Token: 0x04002E0C RID: 11788
		private SortedList ᜤ;

		// Token: 0x04002E0D RID: 11789
		private SortedList[] ᜥ;

		// Token: 0x04002E0E RID: 11790
		private string ᜦ;

		// Token: 0x04002E0F RID: 11791
		private string ᜧ;

		// Token: 0x04002E10 RID: 11792
		private spr\u236F ᜨ;

		// Token: 0x04002E11 RID: 11793
		private static EvaluateEventHandler ᜩ;

		// Token: 0x02000622 RID: 1570
		internal enum ConstructorId
		{
			// Token: 0x04002E13 RID: 11795
			Default,
			// Token: 0x04002E14 RID: 11796
			String,
			// Token: 0x04002E15 RID: 11797
			ByteArrayOffset,
			// Token: 0x04002E16 RID: 11798
			StringParent,
			// Token: 0x04002E17 RID: 11799
			TwoUShorts,
			// Token: 0x04002E18 RID: 11800
			FunctionIndex,
			// Token: 0x04002E19 RID: 11801
			TwoStrings,
			// Token: 0x04002E1A RID: 11802
			FourStrings,
			// Token: 0x04002E1B RID: 11803
			Int3String4Bool,
			// Token: 0x04002E1C RID: 11804
			TokenType
		}

		// Token: 0x02000623 RID: 1571
		internal class ᜀ
		{
			// Token: 0x06005F9F RID: 24479 RVA: 0x003C761C File Offset: 0x003C661C
			private ᜀ()
			{
				this.ᜀ = new Dictionary<int, ConstructorInfo>();
				base..ctor();
			}

			// Token: 0x06005FA0 RID: 24480 RVA: 0x003C763C File Offset: 0x003C663C
			public ᜀ(Type A_0)
			{
				int num = 13;
				this.ᜀ = new Dictionary<int, ConstructorInfo>();
				base..ctor();
				if (A_0 == null)
				{
					throw new ArgumentNullException(RecordTableEnumerator.b("㝂㱄㝆ⱈ", num), RecordTableEnumerator.b("ᝂ⩄ⱆⱈ╊浌㭎⡐⍒ご睖㩘㩚㍜硞ᕠ䍢ݤɦ䥨ժᡬ\u036eᵰ", num));
				}
				if (!A_0.IsSubclassOf(typeof(Ptg)))
				{
					throw new ArgumentException(RecordTableEnumerator.b("⁂⥄♆㩈㡊浌㱎㥐㱒\u2054㭖㵘筚㽜㩞䅠ݢdᑦ੨\u0e6a\u036c୮ၰᵲŴ坶ᙸᵺ嵼⽾\uf580\ue482", num), RecordTableEnumerator.b("㝂㱄㝆ⱈ", num));
				}
				this.ᜁ = A_0;
				this.ᜉ(A_0.GetConstructor(Type.EmptyTypes));
				this.ᜈ(A_0.GetConstructor(new Type[] { typeof(string) }));
				this.ᜇ(A_0.GetConstructor(new Type[]
				{
					typeof(DataProvider),
					typeof(int)
				}));
				this.ᜆ(A_0.GetConstructor(new Type[]
				{
					typeof(string),
					typeof(IWorkbook)
				}));
				this.ᜅ(A_0.GetConstructor(new Type[]
				{
					typeof(ushort),
					typeof(ushort)
				}));
				this.ᜄ(A_0.GetConstructor(new Type[] { typeof(ExcelFunction) }));
				Type[] array = new Type[]
				{
					typeof(int),
					typeof(int),
					typeof(string),
					typeof(string),
					typeof(bool)
				};
				this.ᜃ(A_0.GetConstructor(array));
				array = new Type[]
				{
					typeof(int),
					typeof(int),
					typeof(string),
					typeof(string),
					typeof(string),
					typeof(string),
					typeof(bool),
					typeof(IWorkbook)
				};
				this.ᜂ(A_0.GetConstructor(array));
				array = new Type[]
				{
					typeof(int),
					typeof(int),
					typeof(int),
					typeof(string),
					typeof(string),
					typeof(string),
					typeof(string),
					typeof(bool),
					typeof(IWorkbook)
				};
				this.ᜁ(A_0.GetConstructor(array));
				array = new Type[] { typeof(FormulaToken) };
				this.ᜀ(A_0.GetConstructor(array));
			}

			// Token: 0x06005FA1 RID: 24481 RVA: 0x003C7950 File Offset: 0x003C6950
			public Ptg ᜊ()
			{
				Ptg ptg;
				try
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
					ptg = (Ptg)this.ᜉ().Invoke(null);
				}
				catch (TargetInvocationException ex)
				{
					throw ex.InnerException;
				}
				return ptg;
			}

			// Token: 0x06005FA2 RID: 24482 RVA: 0x003C79B8 File Offset: 0x003C69B8
			public Ptg ᜀ(FormulaToken A_0)
			{
				Ptg ptg;
				try
				{
					switch (1 == 1)
					{
					}
					if (false)
					{
					}
					ptg = (Ptg)this.ᜀ().Invoke(new object[] { A_0 });
				}
				catch (TargetInvocationException ex)
				{
					throw ex.InnerException;
				}
				if (true)
				{
				}
				return ptg;
			}

			// Token: 0x06005FA3 RID: 24483 RVA: 0x003C7A30 File Offset: 0x003C6A30
			public Ptg ᜀ(string A_0)
			{
				Ptg ptg;
				try
				{
					switch (1 == 1)
					{
					}
					if (false)
					{
					}
					ptg = (Ptg)this.ᜈ().Invoke(new object[] { A_0 });
				}
				catch (TargetInvocationException ex)
				{
					throw ex.InnerException;
				}
				if (true)
				{
				}
				return ptg;
			}

			// Token: 0x06005FA4 RID: 24484 RVA: 0x003C7AA4 File Offset: 0x003C6AA4
			public Ptg ᜀ(DataProvider A_0, ref int A_1, ParseParameters A_2)
			{
				Ptg ptg2;
				try
				{
					switch (1 == 1)
					{
					}
					if (false)
					{
					}
					Ptg ptg = (Ptg)this.ᜇ().Invoke(new object[] { A_0, A_1 });
					A_1 += ptg.GetSize(A_2.Version);
					ptg2 = ptg;
				}
				catch (TargetInvocationException ex)
				{
					throw ex.InnerException;
				}
				if (true)
				{
				}
				return ptg2;
			}

			// Token: 0x06005FA5 RID: 24485 RVA: 0x003C7B34 File Offset: 0x003C6B34
			public Ptg ᜀ(params object[] A_0)
			{
				switch (0)
				{
				default:
				{
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_00AE:
						num = 0;
						break;
					default:
						if (false)
						{
						}
						goto IL_0047;
					}
					int num2;
					Type[] array;
					for (;;)
					{
						IL_002C:
						ConstructorInfo constructor;
						switch (num)
						{
						case 0:
							goto IL_00BC;
						case 1:
							try
							{
								return (Ptg)constructor.Invoke(A_0);
							}
							catch (TargetInvocationException ex)
							{
								throw ex.InnerException;
							}
							goto IL_0087;
						case 2:
							goto IL_0087;
						case 3:
							goto IL_00BC;
						case 4:
							if (num2 >= A_0.Length)
							{
								num = 2;
								continue;
							}
							goto IL_009F;
						}
						goto IL_0047;
						IL_0087:
						constructor = this.ᜁ.GetConstructor(array);
						num = 1;
						continue;
						IL_00BC:
						num = 4;
					}
					IL_009F:
					array[num2] = A_0[num2].GetType();
					num2++;
					goto IL_00AE;
					IL_0047:
					if (true)
					{
					}
					array = new Type[A_0.Length];
					num2 = 0;
					num = 3;
					goto IL_002C;
				}
				}
			}

			// Token: 0x06005FA6 RID: 24486 RVA: 0x003C7C30 File Offset: 0x003C6C30
			public Ptg ᜀ(string A_0, IWorkbook A_1)
			{
				Ptg ptg;
				try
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
					ptg = (Ptg)this.ᜆ().Invoke(new object[] { A_0, A_1 });
				}
				catch (TargetInvocationException ex)
				{
					throw ex.InnerException;
				}
				return ptg;
			}

			// Token: 0x06005FA7 RID: 24487 RVA: 0x003C7CA8 File Offset: 0x003C6CA8
			public Ptg ᜀ(ushort A_0, ushort A_1)
			{
				Ptg ptg;
				try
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
					ptg = (Ptg)this.ᜅ().Invoke(new object[] { A_0, A_1 });
				}
				catch (TargetInvocationException ex)
				{
					throw ex.InnerException;
				}
				return ptg;
			}

			// Token: 0x06005FA8 RID: 24488 RVA: 0x003C7D2C File Offset: 0x003C6D2C
			public Ptg ᜀ(ExcelFunction A_0)
			{
				Ptg ptg;
				try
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
					ptg = (Ptg)this.ᜄ().Invoke(new object[] { A_0 });
				}
				catch (TargetInvocationException ex)
				{
					throw ex.InnerException;
				}
				return ptg;
			}

			// Token: 0x06005FA9 RID: 24489 RVA: 0x003C7DA4 File Offset: 0x003C6DA4
			public Ptg ᜀ(int A_0, int A_1, string A_2, string A_3, bool A_4)
			{
				Ptg ptg;
				try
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
					ptg = (Ptg)this.ᜃ().Invoke(new object[] { A_0, A_1, A_2, A_3, A_4 });
				}
				catch (TargetInvocationException ex)
				{
					throw ex.InnerException;
				}
				return ptg;
			}

			// Token: 0x06005FAA RID: 24490 RVA: 0x003C7E38 File Offset: 0x003C6E38
			public Ptg ᜀ(int A_0, int A_1, string A_2, string A_3, string A_4, string A_5, bool A_6, IWorkbook A_7)
			{
				Ptg ptg;
				try
				{
					switch (1 == 1)
					{
					}
					if (false)
					{
					}
					object[] array = new object[] { A_0, A_1, A_2, A_3, A_4, A_5, A_6, A_7 };
					ptg = (Ptg)this.ᜂ().Invoke(array);
				}
				catch (TargetInvocationException ex)
				{
					throw ex.InnerException;
				}
				if (true)
				{
				}
				return ptg;
			}

			// Token: 0x06005FAB RID: 24491 RVA: 0x003C7EE0 File Offset: 0x003C6EE0
			public Ptg ᜀ(int A_0, int A_1, int A_2, string A_3, string A_4, string A_5, string A_6, bool A_7, IWorkbook A_8)
			{
				Ptg ptg;
				try
				{
					switch (1 == 1)
					{
					}
					if (false)
					{
					}
					object[] array = new object[] { A_0, A_1, A_2, A_3, A_4, A_5, A_6, A_7, A_8 };
					ptg = (Ptg)this.ᜁ().Invoke(array);
				}
				catch (TargetInvocationException ex)
				{
					throw ex.InnerException;
				}
				if (true)
				{
				}
				return ptg;
			}

			// Token: 0x06005FAC RID: 24492 RVA: 0x003C7F90 File Offset: 0x003C6F90
			private ConstructorInfo ᜉ()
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
				return this.ᜀ(FormulaUtil.ConstructorId.Default);
			}

			// Token: 0x06005FAD RID: 24493 RVA: 0x003C7FD4 File Offset: 0x003C6FD4
			private void ᜉ(ConstructorInfo A_0)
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
				this.ᜀ(FormulaUtil.ConstructorId.Default, A_0);
			}

			// Token: 0x06005FAE RID: 24494 RVA: 0x003C8018 File Offset: 0x003C7018
			private ConstructorInfo ᜈ()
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
				return this.ᜀ(FormulaUtil.ConstructorId.String);
			}

			// Token: 0x06005FAF RID: 24495 RVA: 0x003C805C File Offset: 0x003C705C
			private void ᜈ(ConstructorInfo A_0)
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
				this.ᜀ(FormulaUtil.ConstructorId.String, A_0);
			}

			// Token: 0x06005FB0 RID: 24496 RVA: 0x003C80A0 File Offset: 0x003C70A0
			private ConstructorInfo ᜇ()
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
				return this.ᜀ(FormulaUtil.ConstructorId.ByteArrayOffset);
			}

			// Token: 0x06005FB1 RID: 24497 RVA: 0x003C80E4 File Offset: 0x003C70E4
			private void ᜇ(ConstructorInfo A_0)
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
				this.ᜀ(FormulaUtil.ConstructorId.ByteArrayOffset, A_0);
			}

			// Token: 0x06005FB2 RID: 24498 RVA: 0x003C8128 File Offset: 0x003C7128
			private ConstructorInfo ᜆ()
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
				return this.ᜀ(FormulaUtil.ConstructorId.StringParent);
			}

			// Token: 0x06005FB3 RID: 24499 RVA: 0x003C816C File Offset: 0x003C716C
			private void ᜆ(ConstructorInfo A_0)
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
				this.ᜀ(FormulaUtil.ConstructorId.StringParent, A_0);
			}

			// Token: 0x06005FB4 RID: 24500 RVA: 0x003C81B0 File Offset: 0x003C71B0
			private ConstructorInfo ᜅ()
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
				return this.ᜀ(FormulaUtil.ConstructorId.TwoUShorts);
			}

			// Token: 0x06005FB5 RID: 24501 RVA: 0x003C81F4 File Offset: 0x003C71F4
			private void ᜅ(ConstructorInfo A_0)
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
				this.ᜀ(FormulaUtil.ConstructorId.TwoUShorts, A_0);
			}

			// Token: 0x06005FB6 RID: 24502 RVA: 0x003C8238 File Offset: 0x003C7238
			private ConstructorInfo ᜄ()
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
				return this.ᜀ(FormulaUtil.ConstructorId.FunctionIndex);
			}

			// Token: 0x06005FB7 RID: 24503 RVA: 0x003C827C File Offset: 0x003C727C
			private void ᜄ(ConstructorInfo A_0)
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
				this.ᜀ(FormulaUtil.ConstructorId.FunctionIndex, A_0);
			}

			// Token: 0x06005FB8 RID: 24504 RVA: 0x003C82C0 File Offset: 0x003C72C0
			private ConstructorInfo ᜃ()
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
				return this.ᜀ(FormulaUtil.ConstructorId.TwoStrings);
			}

			// Token: 0x06005FB9 RID: 24505 RVA: 0x003C8304 File Offset: 0x003C7304
			private void ᜃ(ConstructorInfo A_0)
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
				this.ᜀ(FormulaUtil.ConstructorId.TwoStrings, A_0);
			}

			// Token: 0x06005FBA RID: 24506 RVA: 0x003C8348 File Offset: 0x003C7348
			private ConstructorInfo ᜂ()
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
				return this.ᜀ(FormulaUtil.ConstructorId.FourStrings);
			}

			// Token: 0x06005FBB RID: 24507 RVA: 0x003C838C File Offset: 0x003C738C
			private void ᜂ(ConstructorInfo A_0)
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
				this.ᜀ(FormulaUtil.ConstructorId.FourStrings, A_0);
			}

			// Token: 0x06005FBC RID: 24508 RVA: 0x003C83D0 File Offset: 0x003C73D0
			private ConstructorInfo ᜁ()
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
				return this.ᜀ(FormulaUtil.ConstructorId.Int3String4Bool);
			}

			// Token: 0x06005FBD RID: 24509 RVA: 0x003C8414 File Offset: 0x003C7414
			private void ᜁ(ConstructorInfo A_0)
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
				this.ᜀ(FormulaUtil.ConstructorId.Int3String4Bool, A_0);
			}

			// Token: 0x06005FBE RID: 24510 RVA: 0x003C8458 File Offset: 0x003C7458
			private ConstructorInfo ᜀ()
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
				return this.ᜀ(FormulaUtil.ConstructorId.TokenType);
			}

			// Token: 0x06005FBF RID: 24511 RVA: 0x003C849C File Offset: 0x003C749C
			private void ᜀ(ConstructorInfo A_0)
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
				this.ᜀ(FormulaUtil.ConstructorId.TokenType, A_0);
			}

			// Token: 0x06005FC0 RID: 24512 RVA: 0x003C84E0 File Offset: 0x003C74E0
			private ConstructorInfo ᜀ(FormulaUtil.ConstructorId A_0)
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
				ConstructorInfo constructorInfo;
				this.ᜀ.TryGetValue((int)A_0, out constructorInfo);
				return constructorInfo;
			}

			// Token: 0x06005FC1 RID: 24513 RVA: 0x003C852C File Offset: 0x003C752C
			private void ᜀ(FormulaUtil.ConstructorId A_0, ConstructorInfo A_1)
			{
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
					if (A_1 != null)
					{
						this.ᜀ[(int)A_0] = A_1;
						return;
					}
					break;
				}
				this.ᜀ.Remove((int)A_0);
			}

			// Token: 0x04002E1D RID: 11805
			private Dictionary<int, ConstructorInfo> ᜀ;

			// Token: 0x04002E1E RID: 11806
			private Type ᜁ;
		}
	}
}
