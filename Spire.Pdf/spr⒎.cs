using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text.RegularExpressions;
using Spire.Pdf.Actions;

// Token: 0x02000003 RID: 3
internal class spr\u248E
{
	// Token: 0x06000005 RID: 5 RVA: 0x00038AF8 File Offset: 0x00037AF8
	public string ᜀ(string A_0, ref int A_1)
	{
		int num = 6;
		string text = "";
		Match match = new Regex(PdfNamedAction.b("것\uda85\uf887\uf189삋ﮍ\ued8f\uee91좓\ue695\ue397횙\uf09b\ue39d\udc9fﺡ풣\udda5\ue4a7\udea9톫튭\uecaf슱쾳蝹ힷ잹삻\ue2bd낿링諃\uaac5뗇뛉鏋\ue7cd\uf8cf軑ꓓ귕铗꿙ꇛꋝ볟鋡鿣ꫥ蓧韩郫닭胯觱룳苵藷蛹ꃻ軽篿丁欃笅琇嘉簋甍帏縑椓樕䐗標望匝丟弡堣稥堧儩愫䴭䴯丱栳䘵䌷琹堻䌽㰿ᵁ浃汅", num)).Match(A_0, A_1);
		A_1++;
		if (match.Success)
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
				return match.Captures[0].Value;
			}
		}
		if (true)
		{
		}
		return text;
	}

	// Token: 0x06000006 RID: 6 RVA: 0x00038B84 File Offset: 0x00037B84
	public bool ᜁ(string A_0, ref int A_1)
	{
		int num = 13;
		bool flag = false;
		Match match = new Regex(PdfNamedAction.b("ﾊﾌ搜\uf490\uef92\uf394\uf696\uf598\ue89a\uf89c", num)).Match(A_0, A_1);
		A_1++;
		if (!match.Success)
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
				return flag;
			}
		}
		if (true)
		{
		}
		return bool.TryParse(match.Captures[0].Value, out flag);
	}

	// Token: 0x06000007 RID: 7 RVA: 0x00038C10 File Offset: 0x00037C10
	public float ᜂ(string A_0, ref int A_1)
	{
		int num = 5;
		float num2 = 0f;
		Match match = new Regex(PdfNamedAction.b("ꮂ궄\udb86ꒈ\uf78a톌\ua48e뢐겒붔뾖슘ꮚ난\ua69eﲠ袢趤ﮦ螨\uf0aa鶬芮袰\ueeb2麴麶蚸銺솼鞾鷀\uedc2黄\uf7c6\ue4c8\uf2ca郌\ue4ce\uf8d0㮝\ufdd4ￖ볘Ꟛ飜\uf6de짠뿢죤鯦뗨샪쓬탮꫰쏲\ud8f4컶ꓸ탺퓼샾⠀", num)).Match(A_0, A_1);
		A_1++;
		if (match.Success)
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
				float.TryParse(match.Captures[0].Value, out num2);
				return num2;
			}
		}
		return num2;
	}

	// Token: 0x06000008 RID: 8 RVA: 0x00038CA4 File Offset: 0x00037CA4
	public PointF ᜃ(string A_0, ref int A_1)
	{
		int num = 19;
		PointF empty = PointF.Empty;
		Match match = new Regex(PdfNamedAction.b("릐뮒즔몖\ue598잚뚜뚞麠订趤ﲦ馨蚪钬\uf2ae骰鮲\ue9b4馶\ue2b8论邼蚾鳀\ue8c2\uecc4\uf8c6\ue0c8럊\ue5cc鏎\uffd0裒\ue5d4𥳐\ue0d8蛚\uf6dc\uf6de죠쯢췤苦门껪쓬쟮귰\udef2觴꯶틸틺싼꓾\u3100⸂㰄娆∈∊㈌☎㤐㌒⨔㬖㤘␚㐜㜞ठ缢ࠤ嬦用*Ь\u102e\u1930ᬲ渴\u0736ᐸȺ怼ᐾ楀ὂ歄᱆祈晊瑌\u124e穐穒橔繖╘獚Ŝ煞㩠卢䡤幦㑨䁪䑬䙮奰孲\u1074୶㱸剺啼⍾검ﾂ\ud984겆ꂈ뒊회뾎벐ꪒ좔벖나꒚뒜", num)).Match(A_0, A_1);
		A_1++;
		if (match.Success)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				string[] array = match.Captures[0].Value.Split(this.ᜅ);
				empty = new PointF(float.Parse(array[0]), float.Parse(array[1]));
				return empty;
			}
			}
		}
		return empty;
	}

	// Token: 0x06000009 RID: 9 RVA: 0x00038D54 File Offset: 0x00037D54
	public Matrix ᜄ(string A_0, ref int A_1)
	{
		int num = 14;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		new Regex(PdfNamedAction.b("ꒋꚍ첏뾑\ue893쪕뎗뎙ꎛ뚝袟說钣讥醧\uf7a9螫蚭\uecaf鲱\uefb3蚵閷莹\ue1bb閽\ue9bfﷁ\uedc3뫅\ue0c7雉\ue2cb闍\ue0cf\uffd1\uedd3试\uf3d7\uf3d9\uf5db\uf6dd죟蟡飣ꏥ쇧싩냫쏭賯껱\udff3\udff5쟷ꇹ쳻폽㧿弁⼃⼅㜇⌉␋⸍⼏㸑㐓⤕ㄗ㈙㐛䈝ട帡砣ഥħᔩЫح欯ȱ\u1933\u0f35攷ᄹᐻ戽渿\u1941瑃歅煇ᝉ杋杍潏筑⡓繕ї瑙ݛ湝䵟孡㥣䵥䅧䍩䑫䙭ᕯ\u0e71ㅳ彵偷♹养ɽ\udc7f\ua981궃릅펇몉ꆋ랍춏릑붓ꦕ놗늙벛ꆝ貟芡鮣辥肧芩\uf0ab莭첯\ueeb1龳龵螷銹钻\ue5bd\uf0bf\uefc1ﷃ鯅\ue3c7\ue2c9郋\ue0cd诏\ue2d1陸\uefd5藗\uf1d9\uf5db\ue1dd짟黡쳣뫥웧뇩\udceb쏭짯꿱\udff3\udff5퇷틹퓻鯽糿䜁ⴃ⸅吇✉瀋刍㬏㬑⬓䴕⠗㜙┛䌝ଟଡᬣ༥'\u0a29ጫȭ\u102fറᴳḵ\u1037昹ᄻ䈽᰿楁浃祅恇扉ᝋ繍絏歑\u0953絕灗\u0659牛՝偟佡嵣㭥䍧䍩卫䝭౯婱⡳塵⍷䩹养䝽\udd7f\ua981궃꾅ꂇꊉ\ue98b\uf28d햏뮑벓쪕떗\ue699삛떝覟鶡ﾣ隥薧鎩\uf1ab薭馯趱鶳麵颷薹邻麽\uffbf\uebc1\uecc3\ueec5铇\ue7c9냋鋍\ufbcf\ufbd1\uebd3ﻕ\uf0d7臙\uecdb\uf3dd\ud9df뿡쿣컥듧쓩럫\udeed\uddef쯱꧳\uddf5퇷엹헻苽⣿币⨃崅㠇✉㔋匍㬏㬑㴓㸕〗缙怛嬝टਡ砣ଥ吧瘩ܫܭ༯椱г\u1b35ķ朹\u173b\u173d缿歁汃晅睇晉汋煍祏穑籓\u0a55畗♙[畝䥟嵡䱣乥㍧婩䅫坭ⵯ奱屳⩵噷ⅹ䱻卽륿\udf81꾃꾅랇ꎉ\uf08bꚍ첏벑쾓ꚕ떗ꎙ솛떝覟计貣躥춧횩\ue9ab螭颯\ueeb1馳쪵\ue4b7醹閻膽鮿\uf2c1\ue9c3ￅ闇\ue1c9\ue5cb\uf1cd紐", num)).Match(A_0, A_1);
		A_1++;
		return null;
	}

	// Token: 0x04000004 RID: 4
	private const string ᜀ = "(\\p{Lu}|\\p{Ll}|\\p{Lt}|\\p{Lo}|\\p{Nl}|_)(\\p{Lu}|\\p{Ll}|\\p{Lt}|\\p{Lo}|\\p{Nl}|\\p{Mn}|\\p{Mc}|\\p{Nd}|_)*";

	// Token: 0x04000005 RID: 5
	private const string ᜁ = "true|false";

	// Token: 0x04000006 RID: 6
	private const string ᜂ = "((\\-|\\+)?(([0-9]+(\\.[0-9]+)?)|(\\.[0-9]+))((e|E)(\\-|\\+)?[0-9]+)?)";

	// Token: 0x04000007 RID: 7
	private const string ᜃ = "((\\-|\\+)?(([0-9]+(\\.[0-9]+)?)|(\\.[0-9]+))((e|E)(\\-|\\+)?[0-9]+)?)( ?, ?)((\\-|\\+)?(([0-9]+(\\.[0-9]+)?)|(\\.[0-9]+))((e|E)(\\-|\\+)?[0-9]+)?)";

	// Token: 0x04000008 RID: 8
	private const string ᜄ = "((\\-|\\+)?(([0-9]+(\\.[0-9]+)?)|(\\.[0-9]+))((e|E)(\\-|\\+)?[0-9]+)?)( ?, ?)((\\-|\\+)?(([0-9]+(\\.[0-9]+)?)|(\\.[0-9]+))((e|E)(\\-|\\+)?[0-9]+)?)( ?, ?)((\\-|\\+)?(([0-9]+(\\.[0-9]+)?)|(\\.[0-9]+))((e|E)(\\-|\\+)?[0-9]+)?)( ?, ?)((\\-|\\+)?(([0-9]+(\\.[0-9]+)?)|(\\.[0-9]+))((e|E)(\\-|\\+)?[0-9]+)?)( ?, ?)((\\-|\\+)?(([0-9]+(\\.[0-9]+)?)|(\\.[0-9]+))((e|E)(\\-|\\+)?[0-9]+)?)( ?, ?)((\\-|\\+)?(([0-9]+(\\.[0-9]+)?)|(\\.[0-9]+))((e|E)(\\-|\\+)?[0-9]+)?)";

	// Token: 0x04000009 RID: 9
	private char[] ᜅ = new char[] { ',' };
}
