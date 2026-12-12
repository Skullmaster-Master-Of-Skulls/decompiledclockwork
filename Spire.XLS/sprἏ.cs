using System;
using System.Globalization;
using System.Text.RegularExpressions;
using Spire.Xls.Core.FormatParser.FormatTokens;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x02000276 RID: 630
internal abstract class sprἏ : ICloneable
{
	// Token: 0x06002625 RID: 9765 RVA: 0x0015E344 File Offset: 0x0015D344
	public sprἏ()
	{
	}

	// Token: 0x06002626 RID: 9766
	public abstract int ᜀ(string A_0, int A_1);

	// Token: 0x06002627 RID: 9767 RVA: 0x0015E358 File Offset: 0x0015D358
	protected int ᜀ(Regex A_0, string A_1, int A_2)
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
		Match match;
		return this.ᜀ(A_0, A_1, A_2, out match);
	}

	// Token: 0x06002628 RID: 9768 RVA: 0x0015E3A0 File Offset: 0x0015D3A0
	protected int ᜀ(Regex A_0, string A_1, int A_2, out Match A_3)
	{
		int num = 11;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				this.ᜁ(A_3.Value);
				A_2 += this.ᜁ.Length;
				num2 = 10;
				continue;
			case 2:
				goto IL_0209;
			case 3:
				if (A_3.Index == A_2)
				{
					num2 = 1;
					continue;
				}
				return A_2;
			case 4:
			{
				int length;
				if (length == 0)
				{
					num2 = 2;
					continue;
				}
				num2 = 8;
				continue;
			}
			case 5:
			{
				int length;
				if (A_2 > length - 1)
				{
					num2 = 11;
					continue;
				}
				A_3 = A_0.Match(A_1, A_2);
				num2 = 6;
				continue;
			}
			case 6:
				if (A_3.Success)
				{
					num2 = 9;
					continue;
				}
				return A_2;
			case 7:
			{
				if (A_1 == null)
				{
					num2 = 14;
					continue;
				}
				int length = A_1.Length;
				num2 = 4;
				continue;
			}
			case 8:
				if (A_2 >= 0)
				{
					num2 = 12;
					continue;
				}
				goto IL_008B;
			case 9:
				goto IL_00F5;
			case 10:
				goto IL_0187;
			case 11:
				goto IL_01E1;
			case 12:
				if (true)
				{
				}
				num2 = 5;
				continue;
			case 13:
				goto IL_0086;
			case 14:
				goto IL_00F0;
			}
			if (A_0 != null)
			{
				num2 = 7;
				continue;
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
				num2 = 13;
				continue;
			}
			IL_00F5:
			num2 = 3;
		}
		IL_0086:
		throw new ArgumentNullException(RecordTableEnumerator.b("㍀♂≄≆ㅈ", num));
		IL_008B:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⡀ⵂ⅄≆ㅈ", num), RecordTableEnumerator.b("ࡀⵂ⅄≆ㅈ歊⅌⩎≐⁒畔⍖ㅘ㩚㍜罞兠䍢\u0a64ᕦ䥨౪Ὤ੮ၰݲ\u1074ն奸\u0f7aᕼṾ\uef80ꎂ\ue984\ue286\ue788\uec8a歷\ue78e뾐", num));
		IL_00F0:
		throw new ArgumentNullException(RecordTableEnumerator.b("❀ⱂ㝄⩆⡈㽊", num));
		IL_0187:
		return A_2;
		IL_01E1:
		goto IL_008B;
		IL_0209:
		throw new ArgumentException(RecordTableEnumerator.b("ቀ㝂㝄⹆❈ⱊ浌ⱎぐ㵒㭔㡖ⵘ筚㽜㩞䅠٢ࡤᝦᵨቪ䍬", num), RecordTableEnumerator.b("❀ⱂ㝄⩆⡈㽊", num));
	}

	// Token: 0x06002629 RID: 9769 RVA: 0x0015E5BC File Offset: 0x0015D5BC
	public virtual string ᜁ(ref double A_0)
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
		return this.ᜀ(ref A_0, false, null, null);
	}

	// Token: 0x0600262A RID: 9770
	public abstract string ᜀ(string A_0, bool A_1);

	// Token: 0x0600262B RID: 9771 RVA: 0x0015E604 File Offset: 0x0015D604
	public virtual string ᜂ(string A_0)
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
		return this.ᜀ(A_0, false);
	}

	// Token: 0x0600262C RID: 9772 RVA: 0x0015E648 File Offset: 0x0015D648
	public object ᜇ()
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
		return base.MemberwiseClone();
	}

	// Token: 0x0600262D RID: 9773
	public abstract string ᜀ(ref double A_0, bool A_1, CultureInfo A_2, sprᨠ A_3);

	// Token: 0x0600262E RID: 9774 RVA: 0x0015E68C File Offset: 0x0015D68C
	public string ᜈ()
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
		return this.ᜁ;
	}

	// Token: 0x0600262F RID: 9775 RVA: 0x0015E6D0 File Offset: 0x0015D6D0
	public void ᜁ(string A_0)
	{
		int num = 15;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00EB;
			case 2:
				if (A_0.Length == 0)
				{
					num2 = 0;
					continue;
				}
				if (true)
				{
				}
				num2 = 4;
				continue;
			case 3:
				goto IL_00C8;
			case 4:
				if (this.ᜁ != A_0)
				{
					num2 = 6;
					continue;
				}
				return;
			case 5:
				goto IL_0043;
			case 6:
				this.ᜁ = A_0;
				this.ᜃ();
				num2 = 3;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 5;
			}
			else
			{
				num2 = 2;
			}
		}
		IL_0043:
		IL_0092:
		throw new ArgumentNullException(RecordTableEnumerator.b("㍄♆╈㹊⡌", num));
		IL_00C8:
		return;
		IL_00EB:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0092;
		default:
			if (false)
			{
			}
			throw new ArgumentException(RecordTableEnumerator.b("ᙄ㍆㭈≊⍌⡎煐げ㑔㥖㝘㑚⥜罞\u0360٢䕤ɦѨ᭪ᥬ᙮彰", num), RecordTableEnumerator.b("㍄♆╈㹊⡌", num));
		}
	}

	// Token: 0x06002630 RID: 9776
	internal abstract TokenType ᜀ();

	// Token: 0x06002631 RID: 9777 RVA: 0x0015E7EC File Offset: 0x0015D7EC
	public int ᜀ(string[] A_0, string A_1, int A_2, bool A_3)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			for (;;)
			{
				int length;
				StringComparison stringComparison;
				StringComparison stringComparison2;
				switch (num2)
				{
				case 0:
					if (length == 0)
					{
						num2 = 7;
						continue;
					}
					num2 = 3;
					continue;
				case 2:
				{
					if (A_2 > length - 1)
					{
						num2 = 10;
						continue;
					}
					int num3 = 0;
					int num4 = A_0.Length;
					num2 = 12;
					continue;
				}
				case 3:
					if (A_2 >= 0)
					{
						num2 = 16;
						continue;
					}
					goto IL_0209;
				case 4:
					stringComparison = StringComparison.CurrentCulture;
					goto IL_011A;
				case 5:
					if (!A_3)
					{
						goto IL_00A2;
					}
					num2 = 11;
					continue;
				case 6:
					goto IL_007D;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A2;
					default:
						goto IL_0112;
					}
					break;
				case 8:
					goto IL_0153;
				case 9:
				{
					string text;
					if (string.Compare(A_1, A_2, text, 0, text.Length, stringComparison2) == 0)
					{
						num2 = 14;
						continue;
					}
					int num3;
					num3++;
					num2 = 8;
					continue;
				}
				case 10:
					goto IL_01F3;
				case 11:
					stringComparison = StringComparison.CurrentCultureIgnoreCase;
					goto IL_011A;
				case 12:
					goto IL_0153;
				case 13:
				{
					int num3;
					int num4;
					if (num3 >= num4)
					{
						if (true)
						{
						}
						num2 = 15;
						continue;
					}
					string text = A_0[num3];
					num2 = 5;
					continue;
				}
				case 14:
				{
					int num3;
					return num3;
				}
				case 15:
					return -1;
				case 16:
					num2 = 2;
					continue;
				case 17:
					num2 = 4;
					continue;
				}
				if (A_1 == null)
				{
					num2 = 6;
					continue;
				}
				length = A_1.Length;
				num2 = 0;
				continue;
				IL_00A2:
				num2 = 17;
				continue;
				IL_011A:
				stringComparison2 = stringComparison;
				num2 = 9;
				continue;
				IL_0153:
				num2 = 13;
			}
			IL_007D:
			throw new ArgumentNullException(RecordTableEnumerator.b("帷唹主匽ℿ㙁", num));
			IL_0112:
			if (false)
			{
			}
			throw new ArgumentException(RecordTableEnumerator.b("欷丹主圽⸿╁摃╅⥇⑉≋⅍\u244f牑㙓㍕硗㽙ㅛ⹝ᑟ᭡䩣", num), RecordTableEnumerator.b("帷唹主匽ℿ㙁", num));
			IL_01F3:
			IL_0209:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("儷吹堻嬽㠿", num), RecordTableEnumerator.b("焷吹堻嬽㠿扁⡃⍅㭇㥉汋㩍㡏㍑㩓癕桗穙㍛ⱝ䁟աᙣ\u0365१ṩ५ᱭ偯ٱᱳ\u1775ᙷ婹ࡻᙽ\ue17f\uec81ꒃ\ue085\ue787\uf889\ue18b\uef8d\ue48f늑\uf893\uf395\uf697ﶙ\ue89b\uf69d躟", num));
		}
		}
	}

	// Token: 0x06002632 RID: 9778 RVA: 0x0015EA28 File Offset: 0x0015DA28
	protected virtual void ᜃ()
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
	}

	// Token: 0x040012EA RID: 4842
	protected const RegexOptions ᜀ = RegexOptions.Compiled;

	// Token: 0x040012EB RID: 4843
	protected string ᜁ;
}
