using System;
using System.Globalization;
using System.Text.RegularExpressions;
using Spire.Xls.Core.FormatParser.FormatTokens;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x020003AA RID: 938
internal class spr\u19EE : sprᭅ
{
	// Token: 0x060038E1 RID: 14561 RVA: 0x001FB3B4 File Offset: 0x001FA3B4
	public override int ᜀ(string A_0, int A_1, int A_2, int A_3)
	{
		int num = 13;
		int num2 = 9;
		for (;;)
		{
			int length;
			switch (num2)
			{
			case 0:
				return A_1;
			case 1:
				goto IL_00A6;
			case 2:
				num2 = 12;
				continue;
			case 3:
				goto IL_0122;
			case 4:
				if (A_2 >= 0)
				{
					num2 = 2;
					continue;
				}
				goto IL_0127;
			case 5:
				if (length == 0)
				{
					num2 = 15;
					continue;
				}
				num2 = 4;
				continue;
			case 6:
				if (A_2 != A_3)
				{
					num2 = 0;
					continue;
				}
				A_2++;
				num2 = 3;
				continue;
			case 7:
				goto IL_0067;
			case 8:
				if (true)
				{
				}
				this.ᜆ = this.ᜀ(A_0, A_2, A_3);
				num2 = 13;
				continue;
			case 10:
				goto IL_0239;
			case 11:
				return A_1;
			case 12:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A6;
				default:
					if (false)
					{
					}
					if (A_2 > length - 1)
					{
						num2 = 10;
						continue;
					}
					this.ᜆ = this.ᜁ(A_0, A_2);
					num2 = 1;
					continue;
				}
				break;
			case 13:
				if (this.ᜆ < 0)
				{
					num2 = 11;
					continue;
				}
				this.ᜆ += 7;
				A_2 = A_3 + 1;
				num2 = 14;
				continue;
			case 14:
				goto IL_0088;
			case 15:
				goto IL_010E;
			}
			if (A_0 == null)
			{
				num2 = 7;
				continue;
			}
			length = A_0.Length;
			num2 = 5;
			continue;
			IL_00A6:
			if (this.ᜆ < 0)
			{
				num2 = 8;
			}
			else
			{
				string text = spr\u19EE.ᜅ[this.ᜆ];
				A_2 += text.Length;
				this.ᜁ = text;
				num2 = 6;
			}
		}
		IL_0067:
		throw new ArgumentNullException(RecordTableEnumerator.b("╂⩄㕆⑈⩊㥌", num));
		IL_0088:
		return A_2;
		IL_010E:
		throw new ArgumentException(RecordTableEnumerator.b("၂ㅄ㕆⁈╊⩌潎㉐㉒㭔㥖㙘⽚絜㵞Ѡ䍢d੦ᥨὪᑬ䅮", num), RecordTableEnumerator.b("╂⩄㕆⑈⩊㥌", num));
		IL_0122:
		return A_2;
		IL_0127:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⩂⭄⍆ⱈ㍊", num), RecordTableEnumerator.b("\u0a42⭄⍆ⱈ㍊浌⍎㑐⁒♔睖ⵘ㍚㱜ㅞ䅠卢䕤ࡦ᭨䭪੬ᵮᑰቲŴቶ\u0b78孺ॼ\u177e\ue080\ued82ꖄ\uf386\ue188\uea8a\ue38c꾎\ufd90\uf692ﮔ\uf096\ued98\uf39a뎜", num));
		IL_0239:
		goto IL_0127;
	}

	// Token: 0x060038E2 RID: 14562 RVA: 0x001FB600 File Offset: 0x001FA600
	public override string ᜀ(ref double A_0, bool A_1, CultureInfo A_2, sprᨠ A_3)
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
		return string.Empty;
	}

	// Token: 0x060038E3 RID: 14563 RVA: 0x001FB640 File Offset: 0x001FA640
	public override string ᜀ(string A_0, bool A_1)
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
		return string.Empty;
	}

	// Token: 0x060038E4 RID: 14564 RVA: 0x001FB680 File Offset: 0x001FA680
	internal override TokenType ᜀ()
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
		return TokenType.Color;
	}

	// Token: 0x060038E5 RID: 14565 RVA: 0x001FB6C0 File Offset: 0x001FA6C0
	private new int ᜁ(string A_0, int A_1)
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
		return base.ᜀ(spr\u19EE.ᜅ, A_0, A_1, true);
	}

	// Token: 0x060038E6 RID: 14566 RVA: 0x001FB70C File Offset: 0x001FA70C
	private new int ᜀ(string A_0, int A_1, int A_2)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 17;
					continue;
				case 1:
				{
					bool flag;
					if (flag)
					{
						num2 = 14;
						continue;
					}
					return -1;
				}
				case 2:
				{
					int length;
					if (A_1 > length - 1)
					{
						num2 = 18;
						continue;
					}
					num2 = 8;
					continue;
				}
				case 3:
					goto IL_02D9;
				case 4:
				{
					int length2;
					int num3 = A_1 + length2;
					string text = A_0.Substring(num3, A_2 - num3);
					double num4;
					bool flag = double.TryParse(text, NumberStyles.Integer, null, out num4);
					num2 = 1;
					continue;
				}
				case 5:
				{
					int length2;
					if (string.Compare(A_0, A_1, RecordTableEnumerator.b("ɀⱂ⥄⡆㭈", num), 0, length2, StringComparison.CurrentCultureIgnoreCase) == 0)
					{
						num2 = 4;
						continue;
					}
					return -1;
				}
				case 6:
					goto IL_016D;
				case 8:
					if (A_2 >= 0)
					{
						num2 = 0;
						continue;
					}
					goto IL_00CC;
				case 9:
				{
					int length;
					if (length == 0)
					{
						num2 = 6;
						continue;
					}
					num2 = 12;
					continue;
				}
				case 10:
					goto IL_0131;
				case 11:
					goto IL_0088;
				case 12:
					if (A_1 >= 0)
					{
						num2 = 19;
						continue;
					}
					goto IL_0296;
				case 13:
					num2 = 16;
					continue;
				case 14:
				{
					double num4;
					int num5 = (int)num4;
					num2 = 15;
					continue;
				}
				case 15:
				{
					int num5;
					if (num5 >= 1)
					{
						num2 = 13;
						continue;
					}
					goto IL_0208;
				}
				case 16:
				{
					int num5;
					if (num5 > 56)
					{
						num2 = 10;
						continue;
					}
					return num5;
				}
				case 17:
				{
					int length;
					if (A_2 > length - 1)
					{
						num2 = 3;
						continue;
					}
					int length2 = RecordTableEnumerator.b("ɀⱂ⥄⡆㭈", num).Length;
					num2 = 5;
					continue;
				}
				case 18:
					goto IL_0280;
				case 19:
					num2 = 2;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 11;
				}
				else
				{
					if (true)
					{
					}
					int length = A_0.Length;
					num2 = 9;
				}
			}
			IL_0088:
			throw new ArgumentNullException(RecordTableEnumerator.b("❀ⱂ㝄⩆⡈㽊", num));
			IL_00CC:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⑀ⵂ⅄ๆ❈⽊⡌㝎", num), RecordTableEnumerator.b("рⵂ⅄ๆ❈⽊⡌㝎煐㽒ご\u2456⩘筚⥜㝞`\u0d62䕤坦䥨੪\u036c୮兰ᑲݴቶᡸ\u0f7a\u187cൾꆀ\uf782\ued84\ue686\ue788ꮊ\ue18c\uea8eﾐ\uf492\ue194ﾖ래", num));
			IL_0131:
			goto IL_0208;
			IL_016D:
			throw new ArgumentException(RecordTableEnumerator.b("ቀ㝂㝄⹆❈ⱊ浌ⱎぐ㵒㭔㡖ⵘ筚㽜㩞䅠٢ࡤᝦᵨቪ䍬", num), RecordTableEnumerator.b("❀ⱂ㝄⩆⡈㽊", num));
			IL_0208:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
			{
				int num5;
				return num5;
			}
			default:
				if (false)
				{
				}
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ɀⱂ⥄⡆㭈歊\u244cⅎ㕐㙒ⵔ", num));
			}
			IL_0280:
			IL_0296:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⡀ⵂ⅄≆ㅈ", num), RecordTableEnumerator.b("ࡀⵂ⅄≆ㅈ歊⅌⩎≐⁒畔⍖ㅘ㩚㍜罞兠䍢\u0a64ᕦ䥨౪Ὤ੮ၰݲ\u1074ն奸\u0f7aᕼṾ\uef80ꎂ\ue984\ue286\ue788\uec8a歷\ue78e뾐", num));
			IL_02D9:
			goto IL_00CC;
		}
		}
	}

	// Token: 0x060038E7 RID: 14567 RVA: 0x001FB9F8 File Offset: 0x001FA9F8
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u19EE()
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
		spr\u19EE.ᜄ = new Regex(RecordTableEnumerator.b("昼簾⹀⽂⩄㕆楈၊経扎桐๒織\u0a56", num));
		spr\u19EE.ᜅ = new string[]
		{
			RecordTableEnumerator.b("缼匾\u2040⁂⹄", num),
			RecordTableEnumerator.b("樼圾⡀㝂⁄", num),
			RecordTableEnumerator.b("漼娾╀", num),
			RecordTableEnumerator.b("稼䴾⑀♂⭄", num),
			RecordTableEnumerator.b("缼匾㑀♂", num),
			RecordTableEnumerator.b("搼娾ⵀ⽂⩄う", num),
			RecordTableEnumerator.b("瀼帾♀♂⭄㍆⡈", num),
			RecordTableEnumerator.b("縼䘾\u2040ⵂ", num)
		};
	}

	// Token: 0x04001903 RID: 6403
	private new const string ᜀ = "Color";

	// Token: 0x04001904 RID: 6404
	private new const int ᜁ = 1;

	// Token: 0x04001905 RID: 6405
	private new const int ᜂ = 56;

	// Token: 0x04001906 RID: 6406
	private new const int ᜃ = 7;

	// Token: 0x04001907 RID: 6407
	private static readonly Regex ᜄ;

	// Token: 0x04001908 RID: 6408
	private static readonly string[] ᜅ;

	// Token: 0x04001909 RID: 6409
	private int ᜆ = -1;
}
