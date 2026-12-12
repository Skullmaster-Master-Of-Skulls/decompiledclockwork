using System;
using System.Globalization;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x02000277 RID: 631
internal abstract class sprṷ : sprἏ
{
	// Token: 0x06002633 RID: 9779 RVA: 0x0015EA64 File Offset: 0x0015DA64
	public sprṷ()
	{
	}

	// Token: 0x06002634 RID: 9780 RVA: 0x0015EA78 File Offset: 0x0015DA78
	public override int ᜀ(string A_0, int A_1)
	{
		int num = 9;
		int num2 = 8;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00D9;
			case 1:
				goto IL_00B7;
			case 2:
			{
				A_1++;
				char c;
				this.ᜁ = c.ToString();
				num2 = 7;
				continue;
			}
			case 3:
				goto IL_0050;
			case 4:
				num2 = 6;
				continue;
			case 5:
			{
				int length;
				if (length == 0)
				{
					num2 = 0;
					continue;
				}
				num2 = 10;
				continue;
			}
			case 6:
			{
				int length;
				if (A_1 > length - 1)
				{
					num2 = 1;
					continue;
				}
				char c = A_0[A_1];
				num2 = 9;
				continue;
			}
			case 7:
				return A_1;
			case 9:
			{
				char c;
				if (c == this.ᜁ())
				{
					num2 = 2;
					continue;
				}
				return A_1;
			}
			case 10:
				if (A_1 >= 0)
				{
					num2 = 4;
					continue;
				}
				goto IL_0071;
			}
			if (A_0 == null)
			{
				num2 = 3;
			}
			else
			{
				int length = A_0.Length;
				num2 = 5;
			}
		}
		IL_0050:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00D9:
			throw new ArgumentException(RecordTableEnumerator.b("氾㕀ㅂⱄ⥆⹈歊⹌⹎㽐㵒㩔⍖祘㥚㡜罞Ѡ\u0e62ᕤ፦\u1068", num), RecordTableEnumerator.b("夾⹀ㅂ⡄♆㵈", num));
		default:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("夾⹀ㅂ⡄♆㵈", num));
		}
		IL_0071:
		if (true)
		{
		}
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("嘾⽀❂⁄㽆", num), RecordTableEnumerator.b("瘾⽀❂⁄㽆楈❊⡌㱎≐獒⅔㽖㡘㕚絜潞䅠\u0c62ᝤ䝦\u0e68ᥪ\u086c\u0e6eհᙲݴ坶൸፺ᱼᅾꆀ\uef82\ue084\ue986\uee88ﾊ\ue58cꆎ", num));
		IL_00B7:
		goto IL_0071;
	}

	// Token: 0x06002635 RID: 9781 RVA: 0x0015EC14 File Offset: 0x0015DC14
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
		return this.ᜁ;
	}

	// Token: 0x06002636 RID: 9782 RVA: 0x0015EC58 File Offset: 0x0015DC58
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
		return this.ᜁ;
	}

	// Token: 0x06002637 RID: 9783
	public new abstract char ᜁ();
}
