using System;
using System.Globalization;
using Spire.Xls.Core.FormatParser.FormatTokens;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x020002F8 RID: 760
internal class sprᦚ : sprἏ
{
	// Token: 0x06002EF8 RID: 12024 RVA: 0x001A3B34 File Offset: 0x001A2B34
	public override int ᜀ(string A_0, int A_1)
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
		throw new NotImplementedException();
	}

	// Token: 0x06002EF9 RID: 12025 RVA: 0x001A3B74 File Offset: 0x001A2B74
	public override string ᜀ(ref double A_0, bool A_1, CultureInfo A_2, sprᨠ A_3)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			string text;
			string text2;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0099:
				text = RecordTableEnumerator.b("\u0e3d瀿牁", num);
				text2 = this.ᜁ.Substring(sprᦚ.ᜂ);
				num2 = 3;
				break;
			default:
				if (false)
				{
				}
				goto IL_004C;
			}
			int length;
			int num4;
			for (;;)
			{
				IL_0035:
				switch (num2)
				{
				case 0:
				{
					int num3 = sprᦚ.ᜂ - length;
					num4 = (int)sprᨠ.ᜀ((double)num4 / Math.Pow(10.0, (double)num3));
					text = this.ᜁ.Substring(1, length - 1);
					num2 = 2;
					continue;
				}
				case 1:
					if (length < sprᦚ.ᜂ)
					{
						num2 = 0;
						continue;
					}
					goto IL_0099;
				case 2:
					goto IL_0108;
				case 3:
					goto IL_00C6;
				}
				goto IL_004C;
			}
			IL_00C6:
			IL_0108:
			return RecordTableEnumerator.b("\u103d", num) + num4.ToString(text) + text2;
			IL_004C:
			if (true)
			{
			}
			num4 = DateTime.FromOADate(A_0).Millisecond;
			length = this.ᜁ.Length;
			text = string.Empty;
			text2 = string.Empty;
			num2 = 1;
			goto IL_0035;
		}
		}
	}

	// Token: 0x06002EFA RID: 12026 RVA: 0x001A3CB4 File Offset: 0x001A2CB4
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

	// Token: 0x06002EFB RID: 12027 RVA: 0x001A3CF4 File Offset: 0x001A2CF4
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
		return TokenType.MilliSecond;
	}

	// Token: 0x06002EFC RID: 12028 RVA: 0x001A3D34 File Offset: 0x001A2D34
	// Note: this type is marked as 'beforefieldinit'.
	static sprᦚ()
	{
		int num = 1;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		sprᦚ.ᜂ = RecordTableEnumerator.b("\u0736स\u0b3a", num).Length;
	}

	// Token: 0x04001516 RID: 5398
	private new const string ᜀ = "000";

	// Token: 0x04001517 RID: 5399
	private new const string ᜁ = ".";

	// Token: 0x04001518 RID: 5400
	private new static readonly int ᜂ;
}
