using System;
using System.Collections.Generic;
using System.Xml;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Shapes;

// Token: 0x02000467 RID: 1127
internal class spr\u2104 : spr\u1A65
{
	// Token: 0x060044A9 RID: 17577 RVA: 0x0028E940 File Offset: 0x0028D940
	protected override int ᜀ()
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
		return 202;
	}

	// Token: 0x060044AA RID: 17578 RVA: 0x0028E980 File Offset: 0x0028D980
	protected override string ᜁ()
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
		return RecordTableEnumerator.b("礶嘸伺堼", num);
	}

	// Token: 0x060044AB RID: 17579 RVA: 0x0028E9D4 File Offset: 0x0028D9D4
	protected override void ᜀ(List<string> A_0, XlsShape A_1)
	{
		int num = 11;
		for (;;)
		{
			IL_001D:
			base.ᜀ(A_0, A_1);
			XlsComment xlsComment = A_1 as XlsComment;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					A_0.Add(RecordTableEnumerator.b("㝀⩂㙄⹆⭈≊⅌♎═⩒潔㽖じ㽚㥜㩞འ", num));
					num2 = 1;
					continue;
				case 1:
					goto IL_006C;
				case 2:
					if (!xlsComment.IsVisible)
					{
						num2 = 0;
						continue;
					}
					return;
				}
				goto IL_001D;
			}
			IL_006C:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0082;
			}
		}
		IL_0082:
		if (true)
		{
		}
		if (false)
		{
		}
	}

	// Token: 0x060044AC RID: 17580 RVA: 0x0028EA74 File Offset: 0x0028DA74
	protected override void ᜀ(XmlWriter A_0, XlsShape A_1)
	{
		int num = 19;
		int num2 = 3;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				switch (num2)
				{
				case 0:
					if (A_1 == null)
					{
						num2 = 1;
						continue;
					}
					goto IL_00A1;
				case 1:
					goto IL_0083;
				case 2:
					goto IL_005A;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 2;
			}
			else
			{
				num2 = 0;
			}
		}
		IL_005A:
		throw new ArgumentNullException(RecordTableEnumerator.b("㹈㥊\u244c㭎㑐⅒", num));
		IL_0083:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("㩈⍊ⱌ㽎㑐", num));
		IL_00A1:
		base.ᜀ(A_0, A_1);
		XlsComment xlsComment = A_1 as XlsComment;
		A_0.WriteElementString(RecordTableEnumerator.b("ᭈ⑊㩌", num), RecordTableEnumerator.b("㱈㥊⍌畎≐げ㵔㉖㑘㩚⹜牞ౠ\u0a62٤ᕦ٨ᡪɬ८հ干ᙴᡶᑸ䅺ቼ\u197e\ue780\uea82\ue684\ue286뎈\uee8a\uf58c\uec8e\uf490ﾒ", num), (xlsComment.Row - 1).ToString());
		A_0.WriteElementString(RecordTableEnumerator.b("\u0a48⑊⅌㩎㱐㵒", num), RecordTableEnumerator.b("㱈㥊⍌畎≐げ㵔㉖㑘㩚⹜牞ౠ\u0a62٤ᕦ٨ᡪɬ८հ干ᙴᡶᑸ䅺ቼ\u197e\ue780\uea82\ue684\ue286뎈\uee8a\uf58c\uec8e\uf490ﾒ", num), (xlsComment.Column - 1).ToString());
	}

	// Token: 0x060044AD RID: 17581 RVA: 0x0028EB98 File Offset: 0x0028DB98
	protected override void ᜁ(XmlWriter A_0, XlsShape A_1)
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
		base.ᜃ(A_0, A_1);
	}
}
