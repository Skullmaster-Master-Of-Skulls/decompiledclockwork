using System;
using System.Globalization;
using System.Text.RegularExpressions;
using Spire.Xls.Core.FormatParser.FormatTokens;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x0200040D RID: 1037
internal class sprᲸ : sprἏ
{
	// Token: 0x06003E68 RID: 15976 RVA: 0x00229ACC File Offset: 0x00228ACC
	public override int ᜀ(string A_0, int A_1)
	{
		int num = 12;
		int num2;
		for (;;)
		{
			Match match;
			num2 = base.ᜀ(sprᲸ.ᜃ, A_0, A_1, out match);
			if (true)
			{
			}
			int num3 = 0;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					if (num2 != A_1)
					{
						num3 = 1;
						continue;
					}
					return num2;
				case 1:
					goto IL_0053;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0053;
					default:
						goto IL_00A6;
					}
					break;
				}
				break;
				IL_0053:
				string value = match.Groups[RecordTableEnumerator.b("แ⭃╅⥇♉⥋ݍᑏ", num)].Value;
				this.ᜄ = int.Parse(value, NumberStyles.HexNumber);
				num3 = 2;
			}
		}
		IL_00A6:
		if (false)
		{
		}
		return num2;
	}

	// Token: 0x06003E69 RID: 15977 RVA: 0x00229B88 File Offset: 0x00228B88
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

	// Token: 0x06003E6A RID: 15978 RVA: 0x00229BC8 File Offset: 0x00228BC8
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

	// Token: 0x06003E6B RID: 15979 RVA: 0x00229C08 File Offset: 0x00228C08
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
		return TokenType.Culture;
	}

	// Token: 0x06003E6C RID: 15980 RVA: 0x00229C48 File Offset: 0x00228C48
	public CultureInfo ᜂ()
	{
		CultureInfo cultureInfo;
		try
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			cultureInfo = new CultureInfo(this.ᜄ);
		}
		catch (Exception)
		{
			cultureInfo = CultureInfo.CurrentCulture;
		}
		if (true)
		{
		}
		return cultureInfo;
	}

	// Token: 0x06003E6D RID: 15981 RVA: 0x00229CAC File Offset: 0x00228CAC
	public new bool ᜁ()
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
		return this.ᜄ == 63488;
	}

	// Token: 0x06003E6E RID: 15982 RVA: 0x00229CF4 File Offset: 0x00228CF4
	// Note: this type is marked as 'beforefieldinit'.
	static sprᲸ()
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
		sprᲸ.ᜃ = new Regex(RecordTableEnumerator.b("ᑇᅉ။橍硏浑桓ᕕし㭙⹛㽝\u035fᙡţᑥ噧䑩卫䝭Ɐ影屳䥵䑷㙹፻ᵽ\ue17f\uee81\ue183쾅첇뒉힋뺍붏ꮑ햓뮕슗ﮙ놛\ue49dﶟ覡趣瘟\uf5a7", num), RegexOptions.Compiled);
	}

	// Token: 0x04001ABA RID: 6842
	private new const string ᜀ = "LocaleID";

	// Token: 0x04001ABB RID: 6843
	private new const string ᜁ = "Character";

	// Token: 0x04001ABC RID: 6844
	private new const int ᜂ = 63488;

	// Token: 0x04001ABD RID: 6845
	private new static readonly Regex ᜃ;

	// Token: 0x04001ABE RID: 6846
	private int ᜄ;
}
