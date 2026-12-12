using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.IO;

// Token: 0x020006AE RID: 1710
internal class spr\u1C29
{
	// Token: 0x06003206 RID: 12806 RVA: 0x00293BA4 File Offset: 0x00292BA4
	internal string ᜈ()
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
		return this.ᜁ();
	}

	// Token: 0x06003207 RID: 12807 RVA: 0x00293BE8 File Offset: 0x00292BE8
	internal int ᜊ()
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
		return this.\u1713;
	}

	// Token: 0x06003208 RID: 12808 RVA: 0x00293C2C File Offset: 0x00292C2C
	internal StringBuilder ᜎ()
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
		return this.ᜊ;
	}

	// Token: 0x06003209 RID: 12809 RVA: 0x00293C70 File Offset: 0x00292C70
	internal int ᜌ()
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
		return (int)(this.ᜍ as spr\u239C).ᜆ() - this.ᜏ + this.ᜎ;
	}

	// Token: 0x0600320A RID: 12810 RVA: 0x00293CCC File Offset: 0x00292CCC
	internal bool ᜏ()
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
		return this.ᜌ;
	}

	// Token: 0x0600320B RID: 12811 RVA: 0x00293D10 File Offset: 0x00292D10
	internal void ᜀ(bool A_0)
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
		this.ᜌ = A_0;
	}

	// Token: 0x0600320C RID: 12812 RVA: 0x00293D54 File Offset: 0x00292D54
	internal void ᜉ()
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
		this.\u1712 = new char[4096];
		this.ᜏ = 0;
		this.ᜎ = 0;
		this.ᜐ = 0;
		this.ᜑ = 0;
		this.\u1713 = 0;
		this.\u1715 = true;
		this.\u1716 = spr\u1C29.State.YYINITIAL;
	}

	// Token: 0x0600320D RID: 12813 RVA: 0x00293DD0 File Offset: 0x00292DD0
	internal byte[] ᜀ(int A_0)
	{
		List<byte> list;
		for (;;)
		{
			list = new List<byte>(A_0);
			this.ᜄ();
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_015A;
				case 1:
					goto IL_00C8;
				case 2:
				{
					int num2;
					if (num2 >= this.ᜐ + A_0)
					{
						num = 6;
						continue;
					}
					list.Add((byte)this.\u1712[num2]);
					num2++;
					this.ᜎ = num2;
					num = 1;
					continue;
				}
				case 3:
					goto IL_015F;
				case 4:
				{
					if (this.ᜏ - this.ᜐ < A_0)
					{
						num = 0;
						continue;
					}
					int num2 = this.ᜐ;
					num = 8;
					continue;
				}
				case 5:
					if (this.ᜏ - this.ᜐ < A_0)
					{
						num = 7;
						continue;
					}
					goto IL_012A;
				case 6:
					goto IL_00E9;
				case 7:
					if (true)
					{
					}
					num = 11;
					continue;
				case 8:
					goto IL_00C8;
				case 9:
					if (this.\u1712.Length - this.ᜐ >= A_0)
					{
						num = 10;
						continue;
					}
					this.\u1712 = this.ᜀ(this.\u1712);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						num = 3;
						continue;
					}
					break;
				case 10:
					goto IL_012A;
				case 11:
					goto IL_015F;
				}
				break;
				IL_00C8:
				num = 2;
				continue;
				IL_012A:
				this.ᜆ();
				num = 4;
				continue;
				IL_015F:
				num = 9;
			}
		}
		IL_00E9:
		this.ᜄ();
		this.ᜃ();
		return list.ToArray();
		IL_015A:
		return null;
	}

	// Token: 0x0600320E RID: 12814 RVA: 0x00293F7C File Offset: 0x00292F7C
	internal void ᜍ()
	{
		for (;;)
		{
			this.ᜎ = this.ᜐ + 1;
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.\u1712[this.ᜎ] == '\n')
					{
						num = 2;
						continue;
					}
					goto IL_0111;
				case 1:
					goto IL_003E;
				case 2:
					this.ᜎ++;
					num = 5;
					continue;
				case 3:
					if (this.\u1712[this.ᜎ + 1] == '\n')
					{
						num = 6;
						continue;
					}
					goto IL_0111;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_003E;
					default:
						goto IL_00B9;
					}
					break;
				case 5:
					goto IL_0105;
				case 6:
					this.ᜎ += 2;
					num = 4;
					continue;
				case 7:
					num = 3;
					continue;
				}
				break;
				IL_003E:
				if (this.\u1712[this.ᜎ] == '\r')
				{
					if (true)
					{
					}
					num = 7;
				}
				else
				{
					num = 0;
				}
			}
		}
		IL_00B9:
		if (false)
		{
		}
		IL_0105:
		IL_0111:
		this.ᜄ();
	}

	// Token: 0x0600320F RID: 12815 RVA: 0x002940A0 File Offset: 0x002930A0
	internal void ᜐ()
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
		this.ᜐ = this.ᜑ;
	}

	// Token: 0x06003210 RID: 12816 RVA: 0x002940E8 File Offset: 0x002930E8
	internal spr\u1C29(TextReader A_0)
	{
		int num = 14;
		this..ctor();
		if (A_0 == null)
		{
			throw new Exception(PdfNamedAction.b("즋ﲍ\ue28f\ufd91\ue693겕뢗\ud899ﶛ瞧肟쮡쪣횥\udda7\udea9貫\uddad쒯삱톳ힵ햷骹햻킽\ua9bf뛁귃Ʂ\ua4c7ꏉ뛋ꯍꋏﳑ", num));
		}
		this.ᜍ = A_0;
	}

	// Token: 0x06003211 RID: 12817 RVA: 0x00294124 File Offset: 0x00293124
	internal spr\u1C29(Stream A_0)
	{
		int num = 7;
		this..ctor();
		if (A_0 == null)
		{
			throw new Exception(PdfNamedAction.b("삄\uf586ﮈ\ue48aﾌ떎놐톒\uf494\uf396릘\uf29a\uf39c\uef9e풠힢薤풦\udda8\ud9aa좬캮\udcb0鎲\udcb4\ud9b6킸쾺풼\udebe귀ꫂ뿄ꋆ믈\ue5ca", num));
		}
		this.ᜍ = new StreamReader(A_0);
	}

	// Token: 0x06003212 RID: 12818 RVA: 0x00294168 File Offset: 0x00293168
	private spr\u1C29()
	{
		int num = 0;
		this.ᜊ = new StringBuilder();
		this.\u1714 = true;
		this.\u1719 = new string[]
		{
			PdfNamedAction.b("㭽\uf27f\uf081\ueb83\uf485늇ꪉ얋\ue08d\ue48f\uf791\ue693\uf895聯\uf699벛ﮝ튟킡쮣풥蚧ꂩ", num),
			PdfNamedAction.b("㭽\uf27f\uf081\ueb83\uf485늇ꪉ\ud98b\ue08dﶏ\uf391\ue093\uf595\uf097ﾙ\uf89b뺝즟첡풣펥\udca7蒩ꚫ", num)
		};
		this.\u171A = new int[]
		{
			0, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
			4, 4, 4, 4, 4, 4, 0, 4, 4, 4,
			4, 0, 4, 0, 4, 0, 4, 0, 4, 0,
			4, 0, 4, 0, 4, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0
		};
		this.\u171B = spr\u1C29.ᜀ(1, 258, PdfNamedAction.b("䵽걿뎁뎃벅낇ꚉ뾋ꊍꆏꎑ뢓ꞕ꾗뚙꾛늝钟躡閣醥銧鮩钫芭莯麱薳膵芷躹邻辽\uecbf\uf3c1\uf3c3ﳅ難\ue6c9\ufbcb\ue2cd\ue2cfﻑ\ue5d3\ue1d5\uf4d7\ue8d9\ueadb\uf2dd퇟헡죣퓥\udee7웩\udeeb훭\udcef쏱싳\udaf5쫷췹웻쿽ヿ⸁㔃ㄅ㈇㠉\u200b㬍㰏⌑⌓㨕⸗㘙ⴛ⤝᨟အ\u0823ᜥᬧဩᨫȭįԱำ\u0735षᘹ༻ଽ氿獁獃籅灇晉絋積籏捑晓穕楗潙灛潝坟塡坣䩥婧奩䁫嵭䁯幱䕳䕵呷䥹佻剽뉿뎁ꢃ뒅몇ꚉ붋릍ꪏꂑ뢓ꖕ꺗뚙꾛꾝貟鎡鎣誥骧麩肫鶭蒯麱螳蒵钷袹薻銽\uf1bf\uf5c1ﻃ\uf4c5\ue4c7\ufbc9\uf5cb\ue2cd\ue2cf\ue7d1\uf8d3\ue7d5\ue0d7\uf6d9\ueedb\ueedd쳟폡폣\udce5\udae7웩\udfeb\ud9ed\udcef쏱쏳쳵쫷훹췻컽⳿㌁㌃⨅㤇㨉\u200b㼍✏⠑┓␕‗㘙␛㈝\u191fมᐣ\u1c25ᨧ", num))[0];
		this.\u171C = spr\u1C29.ᜀ(1, 88, PdfNamedAction.b("乽걿뎁ꢃ뒅ꒇ뮉뚋벍벏ꆑ뢓ꊕ뒗ꮙꚛ겝貟鞡袣邥蒧鶩肫龭誯膱颳躵钷讹蚻辽\uf8bf\ueec1ﷃ\ueac5劉\ue6c9\ufdcbﻍﳏ\ue3d1\ue5d3𥉉\ue9d7\ue8d9\uf0db\uefdd폟컡헣틥쓧\udbe9\ud9eb십쇯쓱\ud8f3쟵쿷훹췻웽⳿㌁㴃⨅㨇㨉\u200b㰍ℏ㸑⌓㨕‗’⸛㈝ሟအ\u0823ᐥᬧةḫᨭ\u1c2f1ĳᨵषह\u103bఽ瘿湁癃煅摇硉瑋才扏歑硓敕桗癙潛潝䱟兡噣䩥孧奩䁫嵭䑯幱䝳䍵呷䥹䩻剽덿떁ꢃ떅낇ꚉ뾋랍벏ꚑ꒓몕겗ꮙ낛ꪝ銟躡那閥蒧麩颫芭蒯螱颳芵躷隹袻覽\uecbf\uf6c1ﳃ\ueac5ﳇ\uf3c9\ue0cb\ufbcd\ue0cfﻑ\ue1d3\ue7d5\uf4d7\uefd9\ueedb\uf2dd헟퇡죣폥\udce7웩\ud9eb\udbed\udcef쟱싳\udaf5췷췹", num))[0];
		this.\u171D = spr\u1C29.ᜀ(58, 38, PdfNamedAction.b("佽걿낁ꢃ떅ꒇ뺉뚋벍벏ꞑ뢓ꖕ꾗뚙ꪛ늝鎟颡鞣誥鲧蚩龫钭芯麱莳骵肷隹薻銽\uf3bf\ueec1\uf0c3\uf4c5\ue4c7柳\uf6cbﳍﳏ\ue6d1\ue0d3𥉉\ue9d7\uead9\uf0db\ueddd\udadf탡죣틥\udee7웩\ud8eb훭\udcef쏱엳\udaf5췷쫹탻쯽㋿⸁㜃㰅㨇☉㼋㘍㰏ℑ⸓␕㐗⬙⸛㈝ጟมᄣሥЧܩᴫᐭ\u032f\u0b31ᠳеȷह\u103bጽ焿湁癃籅繇晉態罍籏恑湓摕湗癙煛潝婟坡䡣坥孧䙩䅫彭䩯䙱䑳婵䭷䱹偻卽녿뢁랃놅ꒇ뎉뚋벍벏뾑ꖓ겕ꪗ뚙ꖛ꒝銟躡覣鞥銧馩肫鞭誯肱薳骵閷讹蚻貽\uf3bf\ueec1\uf0c3\uf3c5\ue4c7\ue7c9\ufdcb\uf4cd\ue4cf\ue3d1\uf8d3\ue7d5\ue9d7\uf6d9\ue8db\ue7dd쳟쿡헣\udce5\udbe7\udce9샫\udfed엯\udef1\ud9f3쟵싷쯹췻틽㏿㜁㸃㔅␇㈉㠋∍⌏✑⸓┕⬗㘙ㄛ⼝᨟ᬡ\u0823ጥᴧةīἭਯı3ᨵष\u0e39\u103bጽ焿硁煃睅摇牉祋才絏捑湓杕恗癙橛浝䱟卡卣䩥幧奩噫噭屯䑱䁳婵乷䥹䙻䱽뙿꺁\ua983랅ꒇ릉벋뒍ꎏ뺑겓꒕뒗ꦙ겛꒝鎟醡袣讥馧邩麫麭鲯螱芳骵閷讹蚻貽\uecbf\uf7c1\uf3c3\ueac5\ue5c7\ufbc9\uf6cb\ufdcd\ue3cfﻑ\ue0d3\ue7d5\uf4d7\uf7d9\ueddb\ue4dd헟폡죣폥탧웩쇫\udfed쫯쇱싳\udaf5쳷짹탻폽ㇿ㠁㘃㼅␇㼉㔋∍㴏⌑⸓┕⤗㘙⠛⤝ట༡ᔣ\u1c25ᬧሩ+ᘭدḱ\u1933\u0735ȷह\u103b࠽瀿湁楃睅片繉祋才慏摑硓筕楗恙潛桝䱟坡啣䩥䕧孩噫屭䡯幱䉳䑵呷坹䵻䑽덿랁ꢃ뎅뮇ꚉꆋ뾍ꪏꆑ궓몕ꦗꊙ낛뎝醟颡醣钥蒧鲩馫芭鶯莱躳蒵躷隹誻袽\uecbf\uefc1\uf5c3ﳅ\ufbc7\ue6c9頋留ﳏ\uffd1\ue5d3\uecd5\uebd7\ue9d9\uf0db\uebdd훟컡짣ퟥ틧\ud9e9\uddeb십죯엱\ud8f3\udbf5짷샹죻쳽⳿㌁㴃⨅┇㬉㘋㴍┏㸑☓☕㐗㜙ⴛ␝ᄟᐡ\u0823ጥᴧဩἫȭᴯ\u0331ᠳ\u0335ഷ9\u0a3bሽ洿獁桃獅絇灉繋硍籏网敓穕湗湙灛浝奟乡剣剥䑧屩彫䉭䙯䙱乳䕵䭷噹养佽멿낁낃ꪅ뺇뎉ꂋꎍꆏꢑꞓꞕ뒗궙겛늝趟鎡麣銥醧蚩鮫龭鲯龱薳貵讷誹邻覽\uf2bf\ueec1\ue9c3\uf7c5\uf2c7柳溜\ue2cd\ue7cf\ue6d1\uf8d3ﯕ\ue9d7\ue0d9\uefdb\uebdd쳟헡퇣쫥엧\udbe9훫\udaed짯\udef1웳쟵퓷ퟹ췻쓽㓿㈁⠃㐅㨇☉ℋ㼍⨏☑␓㨕⼗Ⱉ〛㌝ᄟᠡᔣἥЧᠩἫȭᴯ\u0331ำԵķᘹ\u0b3bऽ氿潁畃籅筇罉恋祍桏繑祓杕扗湙浛牝坟孡䡣䭥奧偩彫孭屯䩱䑳婵啷䭹䙻䭽끿꺁뚃늅ꒇ\ua789붋뒍ꊏꞑ뢓꒕궗뚙놛꾝骟鎡醣誥馧蚩麫颭誯肱颳蒵辷肹躻銽\uf2bf\uf4c1\ue8c3\uf4c5\uf0c7\ue6c9ﻋ\uf8cd\ueacf\ue6d1\uf8d3\ue4d5\uefd7\uf6d9\ue8db\ueedd쳟탡\udde3쫥\udae7\udce9훫\ud9ed\udcef샱췳쳵쯷훹컻죽㫿\u3101⠃㐅ㄇ☉㸋㠍⨏‑㠓␕℗㘙⸛⠝᨟အ\u0823ᐥᄧةḫᠭਯرᠳ\u1b35ष9\u0d3b༽氿煁瑃橅敇等癋籍晏繑敓穕歗歙灛浝剟乡坣坥剧幩䁫嵭䍯幱䝳䝵䉷乹偻䵽둿꺁랃랅늇뢉릋ꊍ붏ꎑ꺓ꞕꦗ뚙꾛ꮝ貟辡閣鲥鶧骩肫颭膯麱馳螵芷覹袻銽\uf6bf贈\ue8c3\uebc5劉\uf0c9ￋ鬒ﳏ\ue5d1\ue7d3𥉉\uf5d7\uebd9\ue6db\uefdd\ud9df", num));
		base..ctor();
		this.\u1712 = new char[4096];
		this.ᜏ = 0;
		this.ᜎ = 0;
		this.ᜐ = 0;
		this.ᜑ = 0;
		this.\u1713 = 0;
		this.\u1715 = true;
		this.\u1716 = spr\u1C29.State.YYINITIAL;
	}

	// Token: 0x06003213 RID: 12819 RVA: 0x0029427C File Offset: 0x0029327C
	public TokenType ᜋ()
	{
		int num = 19;
		switch (0)
		{
		default:
			for (;;)
			{
				int num2 = 4;
				int num3 = spr\u1C29.\u1717[(int)this.\u1716];
				int num4 = -1;
				int num5 = -1;
				bool flag = true;
				this.ᜄ();
				int num6 = this.\u171A[num3];
				int num7 = 14;
				for (;;)
				{
					int num8;
					int num9;
					switch (num7)
					{
					case 0:
						num5 = num3;
						this.ᜃ();
						num7 = 2;
						continue;
					case 1:
					{
						string text;
						if (!(text == PdfNamedAction.b("궐꾒", num)))
						{
							num7 = 8;
							continue;
						}
						goto IL_07AF;
					}
					case 2:
						goto IL_05AF;
					case 3:
						goto IL_07AF;
					case 4:
						if (this.\u1715)
						{
							num7 = 16;
							continue;
						}
						goto IL_0679;
					case 5:
						num7 = 36;
						continue;
					case 6:
						return TokenType.Unknown;
					case 7:
						if (num6 != 0)
						{
							num7 = 0;
							continue;
						}
						goto IL_05AF;
					case 8:
						return TokenType.Number;
					case 9:
						goto IL_01DF;
					case 10:
						if (flag)
						{
							num7 = 44;
							continue;
						}
						goto IL_0679;
					case 11:
						if (this.ᜁ() != PdfNamedAction.b("뢐", num))
						{
							num7 = 6;
							continue;
						}
						goto IL_07AF;
					case 12:
						return TokenType.Eof;
					case 13:
						goto IL_07AF;
					case 14:
						if (num6 != 0)
						{
							num7 = 32;
							continue;
						}
						goto IL_05AF;
					case 15:
						goto IL_07AF;
					case 16:
						num8 = 256;
						num7 = 27;
						continue;
					case 17:
						goto IL_07AF;
					case 18:
						this.ᜎ().Append(this.ᜁ());
						this.ᜋ--;
						num7 = 13;
						continue;
					case 19:
						goto IL_05AF;
					case 20:
						if (flag)
						{
							num7 = 12;
							continue;
						}
						goto IL_019C;
					case 21:
						if (-1 == num5)
						{
							num7 = 23;
							continue;
						}
						num2 = this.\u171A[num5];
						num7 = 42;
						continue;
					case 22:
						if (this.\u1712.Length > this.ᜐ + (this.ᜑ - this.ᜐ) + 2)
						{
							num7 = 46;
							continue;
						}
						goto IL_03C3;
					case 23:
						goto IL_06B1;
					case 24:
						goto IL_05AF;
					case 25:
						num7 = 20;
						continue;
					case 26:
						if (num6 != 0)
						{
							num7 = 43;
							continue;
						}
						goto IL_05AF;
					case 27:
						goto IL_0759;
					case 28:
						if (257 == num8)
						{
							num7 = 25;
							continue;
						}
						goto IL_019C;
					case 29:
						goto IL_07AF;
					case 30:
						num3 = num4;
						flag = false;
						num6 = this.\u171A[num3];
						num7 = 7;
						continue;
					case 31:
						goto IL_07AF;
					case 32:
						num5 = num3;
						this.ᜃ();
						num7 = 19;
						continue;
					case 33:
						goto IL_0759;
					case 34:
						this.ᜅ();
						num7 = 9;
						continue;
					case 35:
						goto IL_03C3;
					case 36:
						goto IL_03AA;
					case 37:
						if (-1 != num4)
						{
							num7 = 30;
							continue;
						}
						num7 = 21;
						continue;
					case 38:
						goto IL_07AF;
					case 39:
						switch (num9)
						{
						case -47:
						case -46:
						case -45:
						case -44:
						case -43:
						case -42:
						case -41:
						case -40:
						case -39:
						case -38:
						case -37:
						case -36:
						case -35:
						case -34:
						case -33:
						case -32:
						case -31:
						case -30:
						case -29:
						case -28:
						case -27:
						case -26:
						case -25:
						case -24:
						case -23:
						case -22:
						case -21:
						case -20:
						case -19:
						case -18:
						case -17:
						case -16:
						case -15:
						case -14:
						case -13:
						case -12:
						case -11:
						case -10:
						case -9:
						case -8:
						case -7:
						case -6:
						case -5:
						case -4:
						case -3:
						case -2:
						case 1:
						case 2:
						case 4:
						case 34:
						case 37:
						case 42:
						case 52:
							goto IL_07AF;
						case -1:
						case 0:
						case 36:
						case 41:
						case 43:
						case 45:
						case 47:
						case 49:
						case 51:
						case 53:
							goto IL_03AA;
						case 3:
							num7 = 11;
							continue;
						case 5:
							goto IL_050F;
						case 6:
							this.ᜀ(spr\u1C29.State.String);
							this.ᜎ().Length = 0;
							num7 = 47;
							continue;
						case 7:
							return TokenType.ArrayStart;
						case 8:
							return TokenType.ArrayEnd;
						case 9:
							return TokenType.Name;
						case 10:
							return TokenType.ObjectType;
						case 11:
						{
							string text = string.Empty;
							num7 = 22;
							continue;
						}
						case 12:
							return TokenType.Reference;
						case 13:
							return TokenType.DictionaryStart;
						case 14:
							return TokenType.DictionaryEnd;
						case 15:
							return TokenType.Real;
						case 16:
							return TokenType.ObjectStart;
						case 17:
							return TokenType.UnicodeString;
						case 18:
							return TokenType.Boolean;
						case 19:
							goto IL_0131;
						case 20:
							return TokenType.XRef;
						case 21:
							return TokenType.ObjectEnd;
						case 22:
							return TokenType.StreamStart;
						case 23:
							return TokenType.Trailer;
						case 24:
							return TokenType.StreamEnd;
						case 25:
							return TokenType.StartXRef;
						case 26:
							return TokenType.HexStringWeird;
						case 27:
							return TokenType.WhiteSpace;
						case 28:
							goto IL_07A6;
						case 29:
							return TokenType.HexDigit;
						case 30:
							return TokenType.HexStringWeirdEscape;
						case 31:
							this.ᜎ().Append(this.ᜁ());
							num7 = 15;
							continue;
						case 32:
							num7 = 41;
							continue;
						case 33:
							this.ᜎ().Append(this.ᜁ());
							this.ᜋ++;
							num7 = 31;
							continue;
						case 35:
							this.ᜎ().Append(this.ᜁ());
							num7 = 45;
							continue;
						case 38:
							return TokenType.ObjectType;
						case 39:
							return TokenType.UnicodeString;
						case 40:
							return TokenType.HexStringWeird;
						case 44:
							return TokenType.Unknown;
						case 46:
							this.ᜀ(spr\u1C29.YYError.Match, true);
							num7 = 17;
							continue;
						case 48:
							this.ᜀ(spr\u1C29.YYError.Match, true);
							num7 = 3;
							continue;
						case 50:
							this.ᜀ(spr\u1C29.YYError.Match, true);
							num7 = 40;
							continue;
						case 54:
							this.ᜀ(spr\u1C29.YYError.Match, true);
							num7 = 38;
							continue;
						default:
							num7 = 5;
							continue;
						}
						break;
					case 40:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0680;
						default:
							if (false)
							{
							}
							goto IL_07AF;
						}
						break;
					case 41:
						if (this.ᜋ > 0)
						{
							num7 = 18;
							continue;
						}
						goto IL_0506;
					case 42:
						if ((2 & num2) != 0)
						{
							num7 = 34;
							continue;
						}
						goto IL_01DF;
					case 43:
						num5 = num3;
						this.ᜃ();
						num7 = 24;
						continue;
					case 44:
						num7 = 4;
						continue;
					case 45:
						goto IL_07AF;
					case 46:
					{
						string text = new string(this.\u1712, this.ᜐ + (this.ᜑ - this.ᜐ), 2);
						num7 = 35;
						continue;
					}
					case 47:
						goto IL_07AF;
					}
					break;
					IL_019C:
					num7 = 37;
					continue;
					IL_01DF:
					this.ᜂ();
					num9 = num5;
					num7 = 39;
					continue;
					IL_03AA:
					this.ᜀ(spr\u1C29.YYError.Internal, false);
					num7 = 29;
					continue;
					IL_03C3:
					num7 = 1;
					continue;
					IL_05AF:
					num7 = 10;
					continue;
					IL_0680:
					num7 = 33;
					continue;
					IL_0679:
					num8 = this.ᜇ();
					goto IL_0680;
					IL_0759:
					num4 = this.\u171D[this.\u171C[num3]][this.\u171B[num8]];
					num7 = 28;
					continue;
					IL_07AF:
					flag = true;
					num3 = spr\u1C29.\u1717[(int)this.\u1716];
					num4 = -1;
					num5 = -1;
					this.ᜄ();
					num6 = this.\u171A[num3];
					num7 = 26;
				}
			}
			return TokenType.WhiteSpace;
			IL_0131:
			if (true)
			{
			}
			return TokenType.Null;
			IL_0506:
			this.ᜀ(spr\u1C29.State.YYINITIAL);
			return TokenType.String;
			IL_050F:
			this.ᜀ(spr\u1C29.State.HexString);
			return TokenType.HexStringStart;
			IL_06B1:
			throw new Exception(PdfNamedAction.b("\udd90\uf692\ued94ﺖ滛漢\uf19c뾞\ue4a0톢\ud7a4좦\udba8醪趬类\udfb0\udeb2풴쎶\udab8펺\ud8bc\udbbe\ue1c0諂ꯄ럆볈뿊\ue3cc", num));
			IL_07A6:
			this.ᜀ(spr\u1C29.State.YYINITIAL);
			return TokenType.HexStringEnd;
		}
	}

	// Token: 0x06003214 RID: 12820 RVA: 0x00294ACC File Offset: 0x00293ACC
	private void ᜀ(spr\u1C29.State A_0)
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
		this.\u1716 = A_0;
	}

	// Token: 0x06003215 RID: 12821 RVA: 0x00294B10 File Offset: 0x00293B10
	private int ᜇ()
	{
		switch (0)
		{
		default:
		{
			int num = 16;
			for (;;)
			{
				int num4;
				switch (num)
				{
				case 0:
					goto IL_014E;
				case 1:
					goto IL_0149;
				case 2:
				{
					int num2 = this.ᜐ;
					int num3 = 0;
					num = 13;
					continue;
				}
				case 3:
					return 257;
				case 4:
					if (this.ᜎ < this.ᜏ)
					{
						num = 1;
						continue;
					}
					num = 11;
					continue;
				case 5:
				{
					this.ᜑ -= this.ᜐ;
					this.ᜐ = 0;
					int num3;
					this.ᜏ = num3;
					this.ᜎ = num3;
					num4 = this.ᜆ();
					num = 12;
					continue;
				}
				case 6:
					goto IL_018D;
				case 7:
					goto IL_007B;
				case 8:
				{
					int num2;
					if (num2 >= this.ᜏ)
					{
						num = 5;
						continue;
					}
					int num3;
					this.\u1712[num3] = this.\u1712[num2];
					num2++;
					num3++;
					num = 0;
					continue;
				}
				case 9:
					this.\u1712 = this.ᜀ(this.\u1712);
					num = 6;
					continue;
				case 10:
					return 257;
				case 11:
					if (this.ᜎ >= this.\u1712.Length)
					{
						num = 9;
						continue;
					}
					goto IL_018D;
				case 12:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0194;
					default:
						if (false)
						{
						}
						if (num4 <= 0)
						{
							num = 3;
							continue;
						}
						goto IL_0123;
					}
					break;
				case 13:
					if (true)
					{
					}
					goto IL_014E;
				case 14:
					if (num4 <= 0)
					{
						num = 10;
						continue;
					}
					goto IL_0123;
				case 15:
					if (this.ᜐ != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0123;
				}
				if (this.ᜎ < this.ᜏ)
				{
					num = 7;
					continue;
				}
				num = 15;
				continue;
				IL_0123:
				num = 4;
				continue;
				IL_014E:
				num = 8;
				continue;
				IL_0194:
				num = 14;
				continue;
				IL_018D:
				num4 = this.ᜆ();
				goto IL_0194;
			}
			IL_007B:
			return (int)this.\u1712[this.ᜎ++];
			IL_0149:
			return (int)this.\u1712[this.ᜎ++];
		}
		}
	}

	// Token: 0x06003216 RID: 12822 RVA: 0x00294D94 File Offset: 0x00293D94
	private int ᜆ()
	{
		int num;
		for (;;)
		{
			IL_0042:
			num = this.ᜍ.Read(this.\u1712, this.ᜏ, this.\u1712.Length - this.ᜏ);
			int num2 = 1;
			for (;;)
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
					switch (num2)
					{
					case 0:
						return num;
					case 1:
						if (num > 0)
						{
							num2 = 2;
							continue;
						}
						return num;
					case 2:
						goto IL_007F;
					}
					goto IL_0042;
				}
				IL_007F:
				this.ᜏ += num;
				num2 = 0;
			}
		}
		return num;
	}

	// Token: 0x06003217 RID: 12823 RVA: 0x00294E3C File Offset: 0x00293E3C
	private void ᜅ()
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
				this.ᜑ--;
				num = 1;
				continue;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					num = 6;
					continue;
				}
				break;
			case 4:
				num = 7;
				continue;
			case 5:
				if (this.ᜑ > this.ᜐ)
				{
					num = 4;
					continue;
				}
				return;
			case 6:
				if ('\n' == this.\u1712[this.ᜑ - 1])
				{
					num = 8;
					continue;
				}
				goto IL_00A9;
			case 7:
				if ('\r' == this.\u1712[this.ᜑ - 1])
				{
					num = 2;
					continue;
				}
				return;
			case 8:
				this.ᜑ--;
				num = 9;
				continue;
			case 9:
				goto IL_00A9;
			}
			if (this.ᜑ > this.ᜐ)
			{
				num = 3;
				continue;
			}
			IL_00A9:
			num = 5;
		}
	}

	// Token: 0x06003218 RID: 12824 RVA: 0x00294F7C File Offset: 0x00293F7C
	private void ᜄ()
	{
		for (;;)
		{
			if (true)
			{
			}
			int num = this.ᜐ;
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num >= this.ᜎ)
					{
						num2 = 11;
						continue;
					}
					num2 = 3;
					continue;
				case 1:
					if (!this.\u1718)
					{
						num2 = 7;
						continue;
					}
					goto IL_012C;
				case 2:
					goto IL_011B;
				case 3:
					if ('\n' == this.\u1712[num])
					{
						num2 = 8;
						continue;
					}
					goto IL_012C;
				case 4:
					goto IL_011B;
				case 5:
					goto IL_00B4;
				case 6:
					this.\u1713++;
					this.\u1718 = true;
					num2 = 2;
					continue;
				case 7:
					this.\u1713++;
					num2 = 10;
					continue;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0146;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				case 9:
					goto IL_00B4;
				case 10:
					goto IL_012C;
				case 11:
					goto IL_00D3;
				case 12:
					if ('\r' == this.\u1712[num])
					{
						goto IL_0146;
					}
					this.\u1718 = false;
					num2 = 4;
					continue;
				}
				break;
				IL_00B4:
				num2 = 0;
				continue;
				IL_011B:
				num++;
				num2 = 9;
				continue;
				IL_012C:
				num2 = 12;
				continue;
				IL_0146:
				num2 = 6;
			}
		}
		IL_00D3:
		this.ᜐ = this.ᜎ;
	}

	// Token: 0x06003219 RID: 12825 RVA: 0x00295110 File Offset: 0x00294110
	private void ᜃ()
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
		this.ᜑ = this.ᜎ;
	}

	// Token: 0x0600321A RID: 12826 RVA: 0x00295158 File Offset: 0x00294158
	private void ᜂ()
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
		this.ᜎ = this.ᜑ;
		this.\u1715 = this.ᜑ > this.ᜐ && ('\r' == this.\u1712[this.ᜑ - 1] || '\n' == this.\u1712[this.ᜑ - 1] || '\u07ec' == this.\u1712[this.ᜑ - 1] || '\u07ed' == this.\u1712[this.ᜑ - 1]);
	}

	// Token: 0x0600321B RID: 12827 RVA: 0x00295218 File Offset: 0x00294218
	private string ᜁ()
	{
		switch (0)
		{
		default:
		{
			int num = 7;
			for (;;)
			{
				string text;
				int num2;
				char c2;
				switch (num)
				{
				case 0:
					num = 17;
					continue;
				case 1:
				{
					char c;
					if (c == '0')
					{
						num = 28;
						continue;
					}
					goto IL_037D;
				}
				case 2:
				{
					char c;
					if (c != '\\')
					{
						num = 11;
						continue;
					}
					goto IL_022A;
				}
				case 3:
					if (true)
					{
					}
					goto IL_0267;
				case 4:
					goto IL_027A;
				case 5:
					if (text[num2 - 2] != '\\')
					{
						num = 18;
						continue;
					}
					num2 = text.IndexOf(c2, num2) + 1;
					num = 21;
					continue;
				case 6:
					if (c2 == ')')
					{
						num = 25;
						continue;
					}
					goto IL_037D;
				case 8:
					this.ᜎ = num2;
					this.ᜀ(false);
					num = 3;
					continue;
				case 9:
					goto IL_01E0;
				case 10:
					goto IL_027F;
				case 11:
					num = 1;
					continue;
				case 12:
					if (text.Length > num2 + 2)
					{
						num = 20;
						continue;
					}
					this.ᜀ(true);
					num = 26;
					continue;
				case 13:
					if (text[num2] == '>')
					{
						num = 0;
						continue;
					}
					goto IL_00B3;
				case 14:
					goto IL_0267;
				case 15:
					goto IL_0267;
				case 16:
					this.ᜎ = num2;
					this.ᜀ(false);
					num = 15;
					continue;
				case 17:
					if (text[num2 + 1] == '>')
					{
						num = 8;
						continue;
					}
					goto IL_00B3;
				case 18:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_027F;
					default:
						if (false)
						{
						}
						num = 13;
						continue;
					}
					break;
				case 19:
					if (text[num2 + 2] == '/')
					{
						num = 16;
						continue;
					}
					this.ᜀ(true);
					num = 14;
					continue;
				case 20:
					num = 19;
					continue;
				case 21:
					goto IL_01E0;
				case 22:
					if (this.ᜑ > 2)
					{
						num = 24;
						continue;
					}
					goto IL_037D;
				case 23:
					num = 22;
					continue;
				case 24:
				{
					c2 = this.\u1712[this.ᜑ - 1];
					char c = this.\u1712[this.ᜑ - 2];
					int num3 = this.ᜑ - this.ᜐ;
					num = 6;
					continue;
				}
				case 25:
					num = 2;
					continue;
				case 26:
					goto IL_0267;
				case 27:
				{
					int num3;
					if (num3 > 3)
					{
						num = 10;
						continue;
					}
					goto IL_037D;
				}
				case 28:
					goto IL_022A;
				}
				if (this.\u1712.Length > 2)
				{
					num = 23;
					continue;
				}
				break;
				IL_00B3:
				num = 12;
				continue;
				IL_01E0:
				num = 5;
				continue;
				IL_022A:
				num = 27;
				continue;
				IL_0267:
				this.ᜑ = num2;
				num = 4;
				continue;
				IL_027F:
				num2 = this.ᜑ;
				text = new string(this.\u1712);
				num2 = text.IndexOf(c2, this.ᜐ) + 1;
				num = 9;
			}
			IL_027A:
			IL_037D:
			return new string(this.\u1712, this.ᜐ, this.ᜑ - this.ᜐ);
		}
		}
	}

	// Token: 0x0600321C RID: 12828 RVA: 0x002955C0 File Offset: 0x002945C0
	private int ᜀ()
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
		return this.ᜑ - this.ᜐ;
	}

	// Token: 0x0600321D RID: 12829 RVA: 0x00295608 File Offset: 0x00294608
	private char[] ᜀ(char[] A_0)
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
		int num = A_0.Length;
		char[] array = new char[2 * num];
		int num2 = 2;
		Buffer.BlockCopy(A_0, 0, array, 0, num * num2);
		return array;
	}

	// Token: 0x0600321E RID: 12830 RVA: 0x00295660 File Offset: 0x00294660
	private void ᜀ(spr\u1C29.YYError A_0, bool A_1)
	{
		int num = 16;
		if (A_1)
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
				if (true)
				{
				}
				int num2 = this.ᜌ();
				throw new Exception(string.Format(PdfNamedAction.b("좍\uf18f\ue691\uf593歹뢗\udf99\uee9b\uec9d쾟킡蒣장\udca7誩\ud7ab麭춯鲱뺳", num), num2));
			}
			}
		}
	}

	// Token: 0x0600321F RID: 12831 RVA: 0x002956D0 File Offset: 0x002946D0
	private static int[][] ᜀ(int A_0, int A_1, string A_2)
	{
		switch (0)
		{
		default:
		{
			int[][] array;
			for (;;)
			{
				if (true)
				{
				}
				int num = -1;
				int num2 = 0;
				int num3 = 0;
				array = new int[A_0][];
				int num4 = 0;
				int num5 = 7;
				for (;;)
				{
					int num6;
					int num7;
					string text;
					int num8;
					string text3;
					switch (num5)
					{
					case 0:
						num5 = 18;
						continue;
					case 1:
						goto IL_0190;
					case 2:
						goto IL_012C;
					case 3:
						if (num6 >= A_0)
						{
							num5 = 11;
							continue;
						}
						num7 = 0;
						num5 = 2;
						continue;
					case 4:
						goto IL_01F7;
					case 5:
						goto IL_0190;
					case 6:
						text = A_2;
						goto IL_0297;
					case 7:
						goto IL_0151;
					case 8:
						if (num2 != 0)
						{
							num5 = 16;
							continue;
						}
						num8 = A_2.IndexOf(',');
						num5 = 20;
						continue;
					case 9:
						goto IL_01F7;
					case 10:
						if (num4 >= A_0)
						{
							num5 = 22;
							continue;
						}
						array[num4] = new int[A_1];
						num4++;
						num5 = 13;
						continue;
					case 11:
						return array;
					case 12:
						num6++;
						num5 = 1;
						continue;
					case 13:
						goto IL_0151;
					case 14:
						if (num7 >= A_1)
						{
							num5 = 12;
							continue;
						}
						num5 = 8;
						continue;
					case 15:
						goto IL_02CE;
					case 16:
						array[num6][num7] = num3;
						num2--;
						num5 = 4;
						continue;
					case 17:
					{
						if (num == -1)
						{
							num5 = 15;
							continue;
						}
						string text2 = text3.Substring(num + 1);
						num2 = int.Parse(text2);
						text3 = text3.Substring(0, num);
						num3 = int.Parse(text3);
						array[num6][num7] = num3;
						num2--;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02CE;
						default:
							if (false)
							{
							}
							num5 = 9;
							continue;
						}
						break;
					}
					case 18:
						text = A_2.Substring(0, num8);
						goto IL_0297;
					case 19:
						goto IL_01F7;
					case 20:
						if (num8 != -1)
						{
							num5 = 0;
							continue;
						}
						num5 = 6;
						continue;
					case 21:
						goto IL_012C;
					case 22:
						num6 = 0;
						num5 = 5;
						continue;
					}
					break;
					IL_012C:
					num5 = 14;
					continue;
					IL_0151:
					num5 = 10;
					continue;
					IL_0190:
					num5 = 3;
					continue;
					IL_01F7:
					num7++;
					num5 = 21;
					continue;
					IL_0297:
					text3 = text;
					A_2 = A_2.Substring(num8 + 1);
					num = text3.IndexOf(':');
					num5 = 17;
					continue;
					IL_02CE:
					array[num6][num7] = int.Parse(text3);
					num5 = 19;
				}
			}
			return array;
		}
		}
	}

	// Token: 0x06003220 RID: 12832 RVA: 0x002959B4 File Offset: 0x002949B4
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u1C29()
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
		spr\u1C29.\u1717 = new int[] { 0, 81, 83 };
	}

	// Token: 0x0400278D RID: 10125
	private const int ᜀ = 4096;

	// Token: 0x0400278E RID: 10126
	private const int ᜁ = -1;

	// Token: 0x0400278F RID: 10127
	private const int ᜂ = -1;

	// Token: 0x04002790 RID: 10128
	private const int ᜃ = 0;

	// Token: 0x04002791 RID: 10129
	private const int ᜄ = 1;

	// Token: 0x04002792 RID: 10130
	private const int ᜅ = 2;

	// Token: 0x04002793 RID: 10131
	private const int ᜆ = 4;

	// Token: 0x04002794 RID: 10132
	private const int ᜇ = 256;

	// Token: 0x04002795 RID: 10133
	private const int ᜈ = 257;

	// Token: 0x04002796 RID: 10134
	private const string ᜉ = "<<";

	// Token: 0x04002797 RID: 10135
	private StringBuilder ᜊ;

	// Token: 0x04002798 RID: 10136
	private int ᜋ;

	// Token: 0x04002799 RID: 10137
	private bool ᜌ;

	// Token: 0x0400279A RID: 10138
	private TextReader ᜍ;

	// Token: 0x0400279B RID: 10139
	private int ᜎ;

	// Token: 0x0400279C RID: 10140
	private int ᜏ;

	// Token: 0x0400279D RID: 10141
	private int ᜐ;

	// Token: 0x0400279E RID: 10142
	private int ᜑ;

	// Token: 0x0400279F RID: 10143
	private char[] \u1712;

	// Token: 0x040027A0 RID: 10144
	private int \u1713;

	// Token: 0x040027A1 RID: 10145
	private bool \u1714;

	// Token: 0x040027A2 RID: 10146
	private bool \u1715;

	// Token: 0x040027A3 RID: 10147
	private spr\u1C29.State \u1716;

	// Token: 0x040027A4 RID: 10148
	private static readonly int[] \u1717;

	// Token: 0x040027A5 RID: 10149
	private bool \u1718;

	// Token: 0x040027A6 RID: 10150
	private string[] \u1719;

	// Token: 0x040027A7 RID: 10151
	private int[] \u171A;

	// Token: 0x040027A8 RID: 10152
	private int[] \u171B;

	// Token: 0x040027A9 RID: 10153
	private int[] \u171C;

	// Token: 0x040027AA RID: 10154
	private int[][] \u171D;

	// Token: 0x020006AF RID: 1711
	private enum YYError
	{
		// Token: 0x040027AC RID: 10156
		Internal,
		// Token: 0x040027AD RID: 10157
		Match
	}

	// Token: 0x020006B0 RID: 1712
	private enum State
	{
		// Token: 0x040027AF RID: 10159
		HexString = 1,
		// Token: 0x040027B0 RID: 10160
		String,
		// Token: 0x040027B1 RID: 10161
		YYINITIAL = 0
	}
}
