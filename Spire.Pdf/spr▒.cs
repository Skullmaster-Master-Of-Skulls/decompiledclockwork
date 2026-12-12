using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text.RegularExpressions;
using Spire.Pdf.Actions;

// Token: 0x02000505 RID: 1285
internal class spr\u2592
{
	// Token: 0x06002276 RID: 8822 RVA: 0x001A9B0C File Offset: 0x001A8B0C
	public bool ᜂ()
	{
		if (this.ᜈ != this.ᜇ.Length)
		{
			for (;;)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				break;
			}
			if (false)
			{
			}
			return this.ᜇ.IndexOfAny(this.ᜉ, this.ᜈ) == -1;
		}
		return true;
	}

	// Token: 0x06002277 RID: 8823 RVA: 0x001A9B78 File Offset: 0x001A8B78
	public int ᜅ()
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
		return this.ᜇ.Length;
	}

	// Token: 0x06002278 RID: 8824 RVA: 0x001A9BC0 File Offset: 0x001A8BC0
	public int ᜃ()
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
		return this.ᜈ;
	}

	// Token: 0x06002279 RID: 8825 RVA: 0x001A9C04 File Offset: 0x001A8C04
	public void ᜀ(int A_0)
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
		this.ᜈ = A_0;
	}

	// Token: 0x0600227A RID: 8826 RVA: 0x001A9C48 File Offset: 0x001A8C48
	public spr\u2592(string A_0)
	{
		this.ᜇ = A_0;
		this.ᜈ = 0;
	}

	// Token: 0x0600227B RID: 8827 RVA: 0x001A9CA8 File Offset: 0x001A8CA8
	public char ᜄ()
	{
		int num = this.ᜇ.IndexOfAny(this.ᜉ, this.ᜈ);
		if (num == -1)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0034;
				}
			}
			IL_0034:
			if (true)
			{
			}
			if (false)
			{
			}
			return '\0';
		}
		this.ᜊ = this.ᜇ[num];
		this.ᜈ = num + 1;
		return this.ᜊ;
	}

	// Token: 0x0600227C RID: 8828 RVA: 0x001A9D24 File Offset: 0x001A8D24
	public char ᜁ()
	{
		int num = this.ᜇ.IndexOfAny(this.ᜉ, this.ᜈ);
		if (num == -1)
		{
			for (;;)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				break;
			}
			if (false)
			{
			}
			return '\0';
		}
		return this.ᜇ[num];
	}

	// Token: 0x0600227D RID: 8829 RVA: 0x001A9D8C File Offset: 0x001A8D8C
	public void ᜁ(int A_0)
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
		this.ᜈ += A_0;
	}

	// Token: 0x0600227E RID: 8830 RVA: 0x001A9DD8 File Offset: 0x001A8DD8
	public bool ᜀ(out float A_0)
	{
		int num = 18;
		A_0 = 0f;
		Match match = Regex.Match(this.ᜇ.Substring(this.ᜈ), PdfNamedAction.b("뢏몑좓뮕\ue497욙랛랝龟誡貣ﶥ颧螩閫\uf3ad鮯骱\ue8b3颵\ue3b7誹醻螽鶿\ue9c1\uedc3暈\ue1c7뛉\ue4cb鋍ﻏ觑\ue4d3ﯕ\ue1d7蟙\uf7db\uf7dd짟쫡쳣菥铧꿩엫웭곯\udff1裳\uaaf5폷폹쏻ꗽヿ⼁㴃嬅⌇⌉㌋✍", num));
		if (match.Success)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0055;
				}
			}
			IL_0055:
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜁ(match.Index + match.Captures[0].Value.Length);
			A_0 = spr\u248D.ᜁ(match.Captures[0].Value);
			return true;
		}
		return false;
	}

	// Token: 0x0600227F RID: 8831 RVA: 0x001A9E90 File Offset: 0x001A8E90
	public bool ᜀ(out PointF A_0)
	{
		int num = 11;
		Match match;
		for (;;)
		{
			A_0 = PointF.Empty;
			match = Regex.Match(this.ᜇ.Substring(this.ᜈ), PdfNamedAction.b("ꆈꎊ톌ꊎ\ued90쾒뺔뺖Ꚙ뎚떜쒞醠躢鲤益芨莪\uf1ac膮\ueab0莲颴躶\ue4b8邺钼肾\ue8c0뿂\uedc4鯆\ue7c8郊\ufdcc\ue2ce\ue8d0軒ﻔﻖ\uf0d8\uf3da\uf5dc뫞鷠ꛢ쳤쿦뗨웪釬돮\udaf0\udaf2쫴곶째훺쓼ꋾ⨀⨂㨄⸆℈⬊㈌⌎ㄐⰒ㰔㼖ㄘ䜚〜挞素\u0822తᠦĨ\u032a瘬Ἦ\u1c30ਲ栴\u1c36ᄸ机ጼ搾煀湂籄ᩆ扈扊牌晎ⵐ筒\u0954祖ɘ歚灜晞㱠䡢䱤书䅨䍪\u086c፮㑰婲嵴⭶呸ݺⅼ呾\ua880벂\ude84랆ꒈ늊킌\ua48e뢐겒범뾖놘뎚솜늞\udda0ﾢ躤躦隨莪薬\uf4ae膰麲貴\ueab6銸鎺\ue1bc醾髀\uf3c2\ue8c4ﻆ铈\ue0ca\ue4cc\uf0ce\uf8d0꿒\ufdd4诖\uf7d8胚\ueddc\uf2de\ud8e0뻢커컦샨쏪여諮跰뛲\udcf4\udff6ꗸ훺臼ꏾ⨀⨂㨄将㤈☊㐌刎㨐㨒⨔㸖ㄘ㬚∜㌞Ġᰢత༦Ĩ眪,匮洰ᠲ\u1c34࠶ᄸጺ昼\u0f3e汀穂ᡄ汆慈ᝊ捌ᑎ慐繒汔\u0a56牘牚扜癞ᵠ䭢㥤䥦㉨孪䁬噮Ɒ塲屴并典卺\u187c;쒀ꪂ궄\udb86ꒈ\uf78a톌\ua48e뢐겒캔Ꞗ뒘ꊚ삜뒞袠鲢貤躦莨", num));
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 9;
					continue;
				case 1:
					num2 = 3;
					continue;
				case 2:
					if (char.IsLetter(this.ᜇ[this.ᜈ]))
					{
						num2 = 1;
						continue;
					}
					goto IL_01BC;
				case 3:
					if (this.ᜇ[this.ᜈ] != 'L')
					{
						num2 = 8;
						continue;
					}
					goto IL_01BC;
				case 4:
					if (char.IsLetter(this.ᜇ, this.ᜈ + 1))
					{
						num2 = 0;
						continue;
					}
					goto IL_0138;
				case 5:
					if (match.Success)
					{
						num2 = 7;
						continue;
					}
					return false;
				case 6:
					goto IL_00D3;
				case 7:
					num2 = 2;
					continue;
				case 8:
					return false;
				case 9:
					if (true)
					{
					}
					if (this.ᜇ[this.ᜈ + 1] != 'L')
					{
						num2 = 6;
						continue;
					}
					goto IL_0138;
				case 10:
					num2 = 4;
					continue;
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return false;
					default:
						if (false)
						{
						}
						if (!object.Equals(' ', this.ᜇ[this.ᜈ + 1]))
						{
							num2 = 10;
							continue;
						}
						goto IL_0138;
					}
					break;
				}
				break;
				IL_01BC:
				num2 = 11;
			}
		}
		IL_00D3:
		return false;
		IL_0138:
		string value = match.Captures[0].Value;
		this.ᜁ(match.Index + value.Length);
		string[] array = value.Split(this.ᜅ);
		A_0 = new PointF(spr\u248D.ᜁ(array[0]), spr\u248D.ᜁ(array[1]));
		return true;
	}

	// Token: 0x06002280 RID: 8832 RVA: 0x001AA0BC File Offset: 0x001A90BC
	public bool ᜀ(out PointF[] A_0)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			List<PointF> list;
			for (;;)
			{
				A_0 = null;
				Match match = Regex.Match(this.ᜇ.Substring(this.ᜈ), PdfNamedAction.b("꺅ꂇ횉ꆋ\uf28d첏릑붓ꦕ낗늙잛꺝趟鮡念趥肧\uf6a9芫\uf5ad肯龱足\uebb5鎷鎹莻鞽벿\ueac1飃\ue8c5鏇韛\ue1cb\uf7cd跏六\ufdd3ￕ\uf0d7\uf2d9맛ꋝꗟ쯡쳣뫥엧雩냫역\ud9ef췱꿳웵헷쏹ꇻ헽⧿㴁ⴃ⸅⠇㔉\u200b⸍⼏㬑㰓㸕䐗㜙怛䈝ଟଡᬣล'焩\u1c2b\u032dय漱ἳḵ搷ᐹ朻\u0e3d洿筁\u1943浅慇畉敋㉍硏๑穓ൕ桗睙敛\u035d䭟䭡䵣乥䁧ཀྵ\u106b⭭奯婱⡳孵ѷ♹坻坽뽿\ud981뒃ꮅ놇힉ꞋꞍ꾏뮑벓뚕낗늙삛뎝\udc9fﺡ辣辥鞧芩蒫\uf5ad肯龱足\uebb5鎷銹\ue0bb邽鮿\uf2c1\ue9c3ￅ闇\ue1c9\ue5cb\uf1cd紐껑ﳓ諕\uf6d7臙\uecdb\uf3dd\ud9df뿡쿣쿥쇧싩쓫语賯럱\uddf3\udef5ꓷퟹ胻ꋽ⯿⬁㬃崅㠇✉㔋匍㬏㬑⬓㼕〗㨙⌛㈝\u001fᴡണล'瘩ī刭氯\u1931ᴳव\u1037ሹ朻\u0e3d洿筁\u1943浅恇ᙉ手ᕍ恏网浓\u0b55獗獙捛睝ᱟ䩡㡣䡥㍧婩䅫坭ⵯ奱嵳彵偷剹\u197bɽ앿ꮁ것\uda85ꖇ\uf689킋ꖍ릏궑쾓ꚕ떗ꎙ솛떝覟鶡趣辥펧颩톫蚭颯銱鲳麵\ue4b7鞹삻\ue2bd\uebbf\uebc1\ufbc3\ueec5\ue0c7釉ﳋ\ue3cd\ue9cf近ￓﻕ蓗\uf4d9蟛\ueedd췟\udbe1맣췥쇧헩엫鋭\ud8ef껱\udaf3귵죷ퟹ엻ꏽ⯿⬁ⴃ⸅\u2007漉瀋䬍㤏㨑䠓㬕搗䘙㜛㜝\u1f1f礡ᐣଥᄧ眩ܫܭ༯ᬱ\u1c33ᘵ\u0737ᘹ᰻Ľ椿橁汃ᩅ敇㙉။敍祏浑籓繕\u0357橙煛杝㵟䥡䱣㩥䙧ㅩ屫䍭䥯⽱彳彵䝷卹{噽\udc7f겁\udf83뚅ꖇ뎉톋ꖍ릏뮑벓뺕ﶗ\ue699\ud99b랝袟ﺡ覣\udaa5\uf4a7膩薫醭\uebaf花馳辵\ue5b7醹閻膽\ue9bf\uebc1뿃\uf5c5뗇\ue3c9\ue6cb", num));
				list = new List<PointF>();
				int num2 = 4;
				for (;;)
				{
					int num3;
					string[] array;
					switch (num2)
					{
					case 0:
						if (!object.Equals(' ', this.ᜇ[this.ᜈ + 1]))
						{
							num2 = 5;
							continue;
						}
						goto IL_018C;
					case 1:
						goto IL_014F;
					case 2:
						num2 = 12;
						continue;
					case 3:
						goto IL_012D;
					case 4:
						if (match.Success)
						{
							num2 = 7;
							continue;
						}
						return false;
					case 5:
						if (true)
						{
						}
						num2 = 6;
						continue;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return false;
						default:
							if (false)
							{
							}
							if (char.IsLetter(this.ᜇ, this.ᜈ + 1))
							{
								num2 = 11;
								continue;
							}
							goto IL_018C;
						}
						break;
					case 7:
						num2 = 8;
						continue;
					case 8:
						if (char.IsLetter(this.ᜇ[this.ᜈ]))
						{
							num2 = 2;
							continue;
						}
						goto IL_01FF;
					case 9:
						return false;
					case 10:
						if (num3 >= array.Length)
						{
							num2 = 1;
							continue;
						}
						list.Add(new PointF(spr\u248D.ᜁ(array[num3].Split(this.ᜅ)[0]), spr\u248D.ᜁ(array[num3].Split(this.ᜅ)[1])));
						num3++;
						num2 = 3;
						continue;
					case 11:
						goto IL_02A2;
					case 12:
						if (this.ᜇ[this.ᜈ] != 'C')
						{
							num2 = 9;
							continue;
						}
						goto IL_01FF;
					case 13:
						goto IL_012D;
					}
					break;
					IL_012D:
					num2 = 10;
					continue;
					IL_018C:
					string text = match.Captures[0].Value;
					this.ᜁ(match.Index + text.Length);
					text = text.Replace(PdfNamedAction.b("ꪅꢇ", num), PdfNamedAction.b("ꪅ", num));
					array = text.Split(this.ᜆ);
					num3 = 0;
					num2 = 13;
					continue;
					IL_01FF:
					num2 = 0;
				}
			}
			return false;
			IL_014F:
			A_0 = list.ToArray();
			return true;
			IL_02A2:
			return false;
		}
		}
	}

	// Token: 0x06002281 RID: 8833 RVA: 0x001AA374 File Offset: 0x001A9374
	public bool ᜀ(out string[] A_0)
	{
		int num = 0;
		if (true)
		{
		}
		A_0 = null;
		Match match = Regex.Match(this.ᜇ.Substring(this.ᜈ), PdfNamedAction.b("噽\udc7f\ua981뮃꺅ꂇ톉벋ꎍꦏ쾑뾓뺕쒗뒙잛꺝趟鮡念趥膧閩薫튭颯\ueeb1骳\uedb5袷鞹薻\ue3bd\uebbf\uebc1\uedc3\ueec5\ue0c7꿉냋词紐𣏕裓ﯕꓗ蛙\uf7db\uf7dd\udfdf맡퓣쯥탧\udfe9헫컭짯꿱\udff3\udff5쟷폹\udcfb훽峿⤁㬃⸅\u2007儉㰋⌍⤏休㼓㸕䐗㐙䜛⸝ടᬡ礣ഥħᔩԫ刭ᠯ渱ᨳ洵࠷\u1739Ի挽欿歁浃湅恇⽉か\u0b4d祏穑ࡓ筕\u2457\u0659睛睝彟㥡呣䭥內㝩䝫䝭佯孱屳噵偷♹坻䅽\ua87fꪁ\udf83뚅ꖇ뎉톋ꖍ뢏캑몓축ꢗ랙꒛ꢝ邟芡鶣ﮥ莧莩鎫螭첯骱\ue8b3颵\ue3b7誹醻螽鶿\ue9c1\uedc3\uefc5\ue0c7\ue2c9꧋닍闏\ufbd1ﳓ諕\uf5d7ꛙ胛\uf5dd짟\udde1뿣훥엧폩뇫역\ud9ef췱\uddf3훵탷\ua6f9ퟻ쇽⣿⨁弃㘅┇㌉儋┍㠏丑㨓䴕⠗㜙┛䌝ଟଡᬣ༥吧ȩ瀫-欯ȱ\u1933\u0f35攷ᄹᔻ\u173d栿橁⅃㩅\u0d47捉摋ቍ絏橑打杕硗♙[畝䥟嵡㽣噥䕧卩ㅫ䕭奯䵱嵳彵剷", num));
		if (match.Success)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				break;
			}
			if (false)
			{
			}
			A_0 = match.Captures[0].Value.Split(this.ᜆ);
			return true;
		}
		return false;
	}

	// Token: 0x06002282 RID: 8834 RVA: 0x001AA40C File Offset: 0x001A940C
	public PointF[] ᜆ()
	{
		List<PointF> list;
		for (;;)
		{
			list = new List<PointF>();
			int num = 4;
			for (;;)
			{
				PointF pointF;
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					if (!this.ᜀ(out pointF))
					{
						num = 2;
						continue;
					}
					goto IL_0078;
				case 1:
					if (!this.ᜀ())
					{
						num = 3;
						continue;
					}
					goto IL_00A8;
				case 2:
					goto IL_0052;
				case 3:
					num = 0;
					continue;
				case 4:
					goto IL_0054;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0078;
					default:
						if (false)
						{
						}
						goto IL_0054;
					}
					break;
				}
				break;
				IL_0054:
				num = 1;
				continue;
				IL_0078:
				list.Add(pointF);
				num = 5;
			}
		}
		IL_0052:
		IL_00A8:
		return list.ToArray();
	}

	// Token: 0x06002283 RID: 8835 RVA: 0x001AA4C8 File Offset: 0x001A94C8
	private bool ᜀ()
	{
		if (this.ᜇ.IndexOfAny(this.ᜉ, this.ᜈ) != this.ᜈ + 1)
		{
			for (;;)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				break;
			}
			if (false)
			{
			}
			return false;
		}
		return true;
	}

	// Token: 0x04001D70 RID: 7536
	private const string ᜀ = "((\\-|\\+)?(([0-9]+(\\.[0-9]+)?)|(\\.[0-9]+))((e|E)(\\-|\\+)?[0-9]+)?)";

	// Token: 0x04001D71 RID: 7537
	private const string ᜁ = "((\\-|\\+)?(([0-9]+(\\.[0-9]+)?)|(\\.[0-9]+))((e|E)(\\-|\\+)?[0-9]+)?)( ?, ?)((\\-|\\+)?(([0-9]+(\\.[0-9]+)?)|(\\.[0-9]+))((e|E)(\\-|\\+)?[0-9]+)?)";

	// Token: 0x04001D72 RID: 7538
	private const string ᜂ = "(\\+?(([0-9]+(\\.[0-9]+)?)|(\\.[0-9]+))((e|E)(\\-|\\+)?[0-859 9]+)?) (\\+?(([0-9]+(\\.[0-9]+)?)|(\\.[0-9]+))((e|E)(\\-|\\+)?[0-9]+)?)( (\\+?(([0-9]+(\\.[0-860 9]+)?)|(\\.[0-9]+))((e|E)(\\-|\\+)?[0-9]+)?) (\\+?(([0-9]+(\\.[0-9]+)?)|(\\.[0-9]+))((e|E)(\\-861 |\\+)?[0-9]+)?))*";

	// Token: 0x04001D73 RID: 7539
	private const string ᜃ = "((\\-|\\+)?(([0-9]+(\\.[0-9]+)?)|(\\.[0-9]+))((e|E)(\\-|\\+)?[0-9]+)?)( ?, ?)((\\-|\\+)?(([0-9]+(\\.[0-9]+)?)|(\\.[0-9]+))((e|E)(\\-|\\+)?[0-9]+)?)(((\\-|\\+)?(([0-9]+(\\.[0-9]+)?)|(\\.[0-9]+))((e|E)(\\-|\\+)?[0-9]+)?)( ?, ?)((\\-|\\+)?(([0-9]+(\\.[0-9]+)?)|(\\.[0-9]+))((e|E)(\\-|\\+)?[0-9]+)?))*";

	// Token: 0x04001D74 RID: 7540
	private const string ᜄ = "((\\-|\\+)?(([0-9]+(\\.[0-9]+)?)|(\\.[0-9]+))((e|E)(\\-|\\+)?[0-9]+)?)( ?, ?)((\\-|\\+)?(([0-9]+(\\.[0-9]+)?)|(\\.[0-9]+))((e|E)(\\-|\\+)?[0-9]+)?)( ((\\-|\\+)?(([0-9]+(\\.[0-9]+)?)|(\\.[0-9]+))((e|E)(\\-|\\+)?[0-9]+)?)( ?, ?)((\\-|\\+)?(([0-9]+(\\.[0-9]+)?)|(\\.[0-9]+))((e|E)(\\-|\\+)?[0-9]+)?)){2}(( ((\\-|\\+)?(([0-9]+(\\.[0-9]+)?)|(\\.[0-9]+))((e|E)(\\-|\\+)?[0-9]+)?)( ?, ?)((\\-|\\+)?(([0-9]+(\\.[0-9]+)?)|(\\.[0-9]+))((e|E)(\\-|\\+)?[0-9]+)?)){3})*";

	// Token: 0x04001D75 RID: 7541
	private char[] ᜅ = new char[] { ',' };

	// Token: 0x04001D76 RID: 7542
	private char[] ᜆ = new char[] { ' ' };

	// Token: 0x04001D77 RID: 7543
	private string ᜇ;

	// Token: 0x04001D78 RID: 7544
	private int ᜈ;

	// Token: 0x04001D79 RID: 7545
	private char[] ᜉ = new char[]
	{
		'F', 'f', 'm', 'M', 'l', 'L', 'h', 'H', 'v', 'V',
		'c', 'C', 'q', 'Q', 's', 'S', 'a', 'A', 'z', 'Z'
	};

	// Token: 0x04001D7A RID: 7546
	private char ᜊ;
}
