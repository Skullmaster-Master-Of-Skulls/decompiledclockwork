using System;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x0200029D RID: 669
[Serializable]
internal class spr\u23DE : ApplicationException
{
	// Token: 0x0600275F RID: 10079 RVA: 0x00168014 File Offset: 0x00167014
	public spr\u23DE()
	{
		int num = 2;
		this..ctor(RecordTableEnumerator.b("笷嬹刻\u193d㐿扁⥃⥅ⱇ⍉⩋㝍灏⁑ㅓ㝕㱗睙㍛そ\u0c5f᭡䑣ɥ१ṩ൫䁭偯", num));
	}

	// Token: 0x06002760 RID: 10080 RVA: 0x00168040 File Offset: 0x00167040
	public spr\u23DE(string A_0)
	{
		int num = 17;
		base..ctor(RecordTableEnumerator.b("ц⡈╊橌㭎煐㹒㩔㍖じ㵚\u245c罞፠٢Ѥ\u0366䑨Ѫ\u036c\u036eࡰ卲ᅴᙶ൸\u1a7a卼彾", num) + A_0);
	}

	// Token: 0x06002761 RID: 10081 RVA: 0x00168070 File Offset: 0x00167070
	public spr\u23DE(string A_0, Exception A_1)
	{
		int num = 19;
		base..ctor(RecordTableEnumerator.b("\u0a48⩊⍌桎═獒㡔㡖㵘㉚㭜♞䅠ᅢd٦൨䙪ɬŮᵰੲ啴፶ᡸ\u0f7aᱼ兾ꆀ", num) + A_0, A_1);
	}

	// Token: 0x0400136D RID: 4973
	private const string ᜀ = "Can't modify read-only data. ";
}
