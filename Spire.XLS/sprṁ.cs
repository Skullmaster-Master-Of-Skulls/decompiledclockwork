using System;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x02000307 RID: 775
[Serializable]
internal class sprṁ : ApplicationException
{
	// Token: 0x06002FD0 RID: 12240 RVA: 0x001B3990 File Offset: 0x001B2990
	public sprṁ()
	{
		int num = 6;
		base..ctor(RecordTableEnumerator.b("画倽㘿⍁⡃⽅ⱇ橉㹋⽍㹏㕑ㅓ硕硗", num));
	}

	// Token: 0x06002FD1 RID: 12241 RVA: 0x001B39BC File Offset: 0x001B29BC
	public sprṁ(string A_0)
	{
		int num = 12;
		base..ctor(RecordTableEnumerator.b("\u0b41⩃ぅ⥇♉╋⩍灏⁑㕓㡕㽗㽙牛繝", num) + A_0);
	}

	// Token: 0x06002FD2 RID: 12242 RVA: 0x001B39EC File Offset: 0x001B29EC
	public sprṁ(string A_0, Exception A_1)
	{
		int num = 1;
		base..ctor(RecordTableEnumerator.b("縶圸䴺尼匾⡀❂敄㕆⡈╊⩌⩎罐獒", num) + A_0, A_1);
	}

	// Token: 0x04001558 RID: 5464
	private const string ᜀ = "Invalid range. ";
}
