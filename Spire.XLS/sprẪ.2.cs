using System;
using Spire.Xls.Core.FormatParser.FormatTokens;

// Token: 0x02000494 RID: 1172
internal class sprẪ : spr\u20C6
{
	// Token: 0x06004842 RID: 18498 RVA: 0x002B9F58 File Offset: 0x002B8F58
	protected internal override string ᜀ(double A_0, int A_1, bool A_2)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				num = 3;
				continue;
			case 2:
				if (!this.ᜂ())
				{
					goto IL_00D5;
				}
				goto IL_006B;
			case 3:
				if (Math.Abs(A_0) >= 1.0)
				{
					num = 7;
					continue;
				}
				goto IL_006B;
			case 4:
				goto IL_0083;
			case 5:
				if (base.ᜅ())
				{
					num = 4;
					continue;
				}
				goto IL_00E2;
			case 6:
				goto IL_00E0;
			case 7:
				num = 2;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00D5:
				num = 6;
				continue;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				if (A_1 == 0)
				{
					num = 1;
					continue;
				}
				goto IL_0085;
			}
			IL_006B:
			num = 5;
		}
		IL_0083:
		return base.ᜀ(A_0, A_1, A_2);
		IL_0085:
		return base.ᜀ(A_0, A_1, A_2);
		IL_00E0:
		goto IL_0085;
		IL_00E2:
		return string.Empty;
	}

	// Token: 0x06004843 RID: 18499 RVA: 0x002BA04C File Offset: 0x002B904C
	internal override TokenType ᜀ()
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
		return TokenType.InsignificantDigit;
	}

	// Token: 0x06004844 RID: 18500 RVA: 0x002BA08C File Offset: 0x002B908C
	public override char ᜁ()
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
		return '#';
	}

	// Token: 0x06004845 RID: 18501 RVA: 0x002BA0CC File Offset: 0x002B90CC
	public bool ᜂ()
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
		return this.ᜁ;
	}

	// Token: 0x06004846 RID: 18502 RVA: 0x002BA110 File Offset: 0x002B9110
	public new void ᜀ(bool A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x040020D2 RID: 8402
	private new const char ᜀ = '#';

	// Token: 0x040020D3 RID: 8403
	private new bool ᜁ;
}
