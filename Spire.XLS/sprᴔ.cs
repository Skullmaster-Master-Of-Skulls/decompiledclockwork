using System;
using System.Globalization;
using Spire.Xls.Core.FormatParser.FormatTokens;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x020004B1 RID: 1201
internal class sprᴔ : sprἏ
{
	// Token: 0x06004A3C RID: 19004 RVA: 0x002CDDB0 File Offset: 0x002CCDB0
	public override int ᜀ(string A_0, int A_1)
	{
		int num = 8;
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
			int num2 = 10;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_1 >= 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_0071;
				case 1:
					if (string.Compare(A_0, A_1, RecordTableEnumerator.b("礽┿ⱁ⅃㑅⥇♉", num), 0, RecordTableEnumerator.b("礽┿ⱁ⅃㑅⥇♉", num).Length, StringComparison.CurrentCultureIgnoreCase) == 0)
					{
						num2 = 8;
						continue;
					}
					return A_1;
				case 2:
					num2 = 9;
					continue;
				case 3:
					goto IL_00D9;
				case 4:
					return A_1;
				case 5:
					goto IL_00B4;
				case 6:
					goto IL_006C;
				case 7:
				{
					int length;
					if (length == 0)
					{
						num2 = 3;
						continue;
					}
					num2 = 0;
					continue;
				}
				case 8:
					A_1 += RecordTableEnumerator.b("礽┿ⱁ⅃㑅⥇♉", num).Length;
					num2 = 4;
					continue;
				case 9:
				{
					int length;
					if (A_1 > length - 1)
					{
						num2 = 5;
						continue;
					}
					num2 = 1;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 6;
				}
				else
				{
					int length = A_0.Length;
					num2 = 7;
				}
			}
			IL_006C:
			throw new ArgumentNullException(RecordTableEnumerator.b("堽⼿ぁ⥃❅㱇", num));
			IL_00D9:
			throw new ArgumentException(RecordTableEnumerator.b("洽㐿ぁⵃ⡅⽇橉⽋⽍㹏㱑㭓≕硗㡙㥛繝՟ཡᑣብᅧ", num), RecordTableEnumerator.b("堽⼿ぁ⥃❅㱇", num));
		}
		}
		IL_0071:
		if (true)
		{
		}
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("圽⸿♁⅃㹅", num), RecordTableEnumerator.b("眽⸿♁⅃㹅桇♉⥋㵍⍏牑⁓㹕㥗㑙籛湝䁟ൡᙣ䙥ཧᡩ५\u0f6dѯ\u1771ٳ噵౷ቹᵻၽꁿ\uee81\ue183\ue885\uef87ﺉ\ue48bꂍ", num));
		IL_00B4:
		goto IL_0071;
	}

	// Token: 0x06004A3D RID: 19005 RVA: 0x002CDF6C File Offset: 0x002CCF6C
	public override string ᜀ(ref double A_0, bool A_1, CultureInfo A_2, sprᨠ A_3)
	{
		int num = 14;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_009C:
			num2 = 1;
			break;
		default:
			if (false)
			{
			}
			goto IL_003D;
		}
		string text;
		for (;;)
		{
			IL_0027:
			switch (num2)
			{
			case 0:
				goto IL_0092;
			case 1:
				return text;
			case 2:
				num2 = 0;
				continue;
			case 3:
				if (text.Contains(RecordTableEnumerator.b("瑃桅硇穉籋繍", num)))
				{
					num2 = 2;
					continue;
				}
				goto IL_00A6;
			}
			goto IL_003D;
		}
		IL_0092:
		if (text.Length < 12)
		{
			goto IL_009C;
		}
		IL_00A6:
		return A_0.ToString(A_2);
		IL_003D:
		if (true)
		{
		}
		text = ((decimal)A_0).ToString();
		num2 = 3;
		goto IL_0027;
	}

	// Token: 0x06004A3E RID: 19006 RVA: 0x002CE028 File Offset: 0x002CD028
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
		return A_0;
	}

	// Token: 0x06004A3F RID: 19007 RVA: 0x002CE064 File Offset: 0x002CD064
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
		return TokenType.General;
	}

	// Token: 0x040021A2 RID: 8610
	private new const string ᜀ = "General";
}
