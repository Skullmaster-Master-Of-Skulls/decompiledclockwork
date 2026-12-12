using System;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x02000247 RID: 583
[Serializable]
internal class spr\u23EE : ApplicationException
{
	// Token: 0x0600234D RID: 9037 RVA: 0x001473B4 File Offset: 0x001463B4
	public spr\u23EE()
	{
		int num = 16;
		base..ctor(RecordTableEnumerator.b("\u0345㩇㡉⍋㱍灏㵑㝓㕕ⵗ⡙㥛㩝䁟ᕡ\u0c63\u0365٧䩩ᱫ\u0f6dɯűᅳ塵", num));
	}

	// Token: 0x0600234E RID: 9038 RVA: 0x001473E0 File Offset: 0x001463E0
	public spr\u23EE(string A_0)
	{
		int num = 0;
		base..ctor(RecordTableEnumerator.b("猵䨷䠹医䰽怿ⵁ❃╅㵇㡉⥋⩍灏║㱓㍕㙗穙ⱛ㽝\u125fᅡţ䡥䙧䩩⡫୭ѯ፱ᵳ\u1a75ᵷṹ䙻幽", num) + A_0);
	}

	// Token: 0x0600234F RID: 9039 RVA: 0x00147410 File Offset: 0x00146410
	public spr\u23EE(string A_0, string A_1)
	{
		int num = 9;
		base..ctor(RecordTableEnumerator.b("稾㍀ㅂ⩄㕆楈⑊⹌ⱎ\u2450⅒ご㍖祘ⱚ㕜㩞འ䍢ᕤ٦᭨ᡪ\u086c佮䭰卲", num) + A_0 + RecordTableEnumerator.b("ᄾ慀\u0742⁄㍆⡈≊⅌⩎㕐楒畔", num) + A_1);
	}

	// Token: 0x04001221 RID: 4641
	private const string ᜀ = "Error occured when parse.";
}
