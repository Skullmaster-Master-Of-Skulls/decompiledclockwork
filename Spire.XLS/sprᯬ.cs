using System;
using System.Collections.Generic;
using System.Xml;
using Spire.Xls.Core;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Shapes;

// Token: 0x020002D2 RID: 722
internal class spr\u1BEC : spr\u2316
{
	// Token: 0x06002C44 RID: 11332 RVA: 0x0018BC3C File Offset: 0x0018AC3C
	public override XlsShape ᜀ(XmlReader A_0, ShapeCollectionBase A_1)
	{
		int num = 17;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_003C;
			case 2:
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				goto IL_00A1;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_0054;
				}
				break;
			}
			if (A_0 == null)
			{
				if (true)
				{
				}
				num2 = 1;
			}
			else
			{
				num2 = 2;
			}
		}
		IL_003C:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕆ⱈ⩊⥌⩎⍐", num));
		IL_0054:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("㝆⡈㥊⡌ⅎ═", num));
		IL_00A1:
		A_0.Skip();
		return A_1.AppImplementation.ᜆ(A_1);
	}

	// Token: 0x06002C45 RID: 11333 RVA: 0x0018BD00 File Offset: 0x0018AD00
	protected override void ᜀ(XmlReader A_0, TextBoxShapeBase A_1)
	{
		int num = 2;
		int num2 = 1;
		XlsComment xlsComment;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_006A;
			case 2:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					goto IL_00E8;
				}
				goto IL_00A9;
			}
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00E8;
				default:
					if (false)
					{
					}
					xlsComment = A_1 as XlsComment;
					num2 = 2;
					continue;
				}
				break;
			case 4:
				num2 = 8;
				continue;
			case 5:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("樷唹䬻", num)))
				{
					num2 = 4;
					continue;
				}
				goto IL_0053;
			}
			case 6:
				num2 = 5;
				continue;
			case 7:
				num2 = 0;
				continue;
			case 8:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("笷唹倻䬽ⴿⱁ", num)))
				{
					num2 = 7;
					continue;
				}
				goto IL_00F8;
			}
			}
			if (A_0.NodeType == XmlNodeType.Element)
			{
				num2 = 3;
				continue;
			}
			goto IL_0138;
			IL_00E8:
			num2 = 6;
		}
		IL_0053:
		xlsComment.Row = A_0.ReadElementContentAsInt() + 1;
		return;
		IL_006A:
		if (true)
		{
		}
		IL_00A9:
		A_0.Skip();
		return;
		IL_00F8:
		xlsComment.Column = A_0.ReadElementContentAsInt() + 1;
		return;
		IL_0138:
		A_0.Skip();
	}

	// Token: 0x06002C46 RID: 11334 RVA: 0x0018BE4C File Offset: 0x0018AE4C
	protected override void ᜀ(TextBoxShapeBase A_0, Dictionary<string, string> A_1)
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
		XlsComment xlsComment = A_0 as XlsComment;
		this.ᜀ(xlsComment, A_1);
	}

	// Token: 0x06002C47 RID: 11335 RVA: 0x0018BE98 File Offset: 0x0018AE98
	private new void ᜀ(XlsComment A_0, Dictionary<string, string> A_1)
	{
		int num = 9;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0051:
			if (A_0 == null)
			{
				num2 = 1;
			}
			else
			{
				num2 = 0;
			}
			break;
		default:
			if (false)
			{
			}
			num2 = 4;
			break;
		}
		bool flag;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				flag = true;
				num2 = 2;
				continue;
			case 1:
				goto IL_005F;
			case 2:
			{
				string text;
				if (A_1.TryGetValue(RecordTableEnumerator.b("䤾⡀あⱄ╆⁈❊\u244c㭎⡐", num), out text))
				{
					num2 = 5;
					continue;
				}
				goto IL_010A;
			}
			case 3:
				goto IL_0108;
			case 5:
			{
				string text;
				flag = text != RecordTableEnumerator.b("圾⡀❂⅄≆❈", num);
				num2 = 6;
				continue;
			}
			case 6:
				goto IL_00E2;
			}
			break;
		}
		goto IL_0051;
		IL_005F:
		throw new ArgumentNullException(RecordTableEnumerator.b("尾⹀⹂⡄≆❈㽊", num));
		IL_00E2:
		goto IL_010A;
		IL_0108:
		throw new ArgumentNullException(RecordTableEnumerator.b("嬾⡀⁂ㅄᝆ㭈⑊㵌⩎⍐❒㱔㉖⩘", num));
		IL_010A:
		A_0.IsVisible = flag;
	}

	// Token: 0x06002C48 RID: 11336 RVA: 0x0018BFB8 File Offset: 0x0018AFB8
	protected override void ᜀ(TextBoxShapeBase A_0)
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
		base.ᜀ(A_0);
		XlsWorksheet xlsWorksheet = (XlsWorksheet)A_0.Worksheet;
		xlsWorksheet.InnerComments.ᜁ(A_0 as ICommentShape);
	}
}
