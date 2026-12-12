using System;
using System.Xml;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Parser.Biff_Records.Formula;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Shapes;

// Token: 0x0200034D RID: 845
internal class spr\u1DCB : spr\u2316
{
	// Token: 0x06003368 RID: 13160 RVA: 0x001DB748 File Offset: 0x001DA748
	public override XlsShape ᜀ(XmlReader A_0, ShapeCollectionBase A_1)
	{
		int num = 14;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_008B;
			case 1:
				if (A_1 == null)
				{
					goto IL_0083;
				}
				goto IL_00A1;
			case 3:
				goto IL_0058;
			}
			if (A_0 != null)
			{
				num2 = 1;
				continue;
			}
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				num2 = 3;
				continue;
			}
			IL_0083:
			num2 = 0;
		}
		IL_0058:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙃⍅⥇⹉⥋㱍", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("㝃⹅⥇㩉⥋㵍", num));
		IL_00A1:
		A_0.Skip();
		sprថ sprថ = A_1.AppImplementation.ᜉ(A_1 as spr\u1D9B);
		sprថ.ᜀ(true);
		return sprថ;
	}

	// Token: 0x06003369 RID: 13161 RVA: 0x001DB818 File Offset: 0x001DA818
	protected override void ᜀ(XmlReader A_0, TextBoxShapeBase A_1)
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			int num2 = 10;
			sprថ sprថ;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					string localName;
					if (localName == RecordTableEnumerator.b("琶儸帺帼吾⑀❂", num))
					{
						goto IL_016D;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0168;
					default:
						if (false)
						{
						}
						num2 = 6;
						continue;
					}
					break;
				}
				case 1:
					goto IL_00CC;
				case 2:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 4;
						continue;
					}
					goto IL_017A;
				}
				case 3:
					sprថ = A_1 as sprថ;
					num2 = 2;
					continue;
				case 4:
					goto IL_0168;
				case 5:
					num2 = 1;
					continue;
				case 6:
					num2 = 7;
					continue;
				case 7:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("然吸场尼猾⡀ⵂ⹄", num)))
					{
						num2 = 9;
						continue;
					}
					goto IL_006F;
				}
				case 8:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("礶嘸漺唼䴾⑀♂ń", num)))
					{
						num2 = 5;
						continue;
					}
					goto IL_0129;
				}
				case 9:
					num2 = 8;
					continue;
				}
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 3;
					continue;
				}
				goto IL_01E9;
				IL_0168:
				if (true)
				{
				}
				num2 = 0;
			}
			IL_006F:
			IWorksheet worksheet = sprថ.Worksheet as IWorksheet;
			XlsWorkbook parentWorkbook = sprថ.ParentWorkbook;
			string text = A_0.ReadElementContentAsString();
			FormulaUtil formulaUtil = parentWorkbook.DataHolder.\u1718().ᜀ();
			Ptg[] array = formulaUtil.ᜃ(text);
			sprỜ sprỜ = array[0] as sprỜ;
			sprថ.ᜀ(sprỜ.ᜀ(parentWorkbook, worksheet));
			return;
			IL_00CC:
			goto IL_017A;
			IL_0129:
			sprថ.ᜀ(false);
			return;
			IL_016D:
			sprថ.ᜁ((CheckState)A_0.ReadElementContentAsInt());
			return;
			IL_017A:
			A_0.Skip();
			return;
			IL_01E9:
			A_0.Skip();
			return;
		}
		}
	}

	// Token: 0x0600336A RID: 13162 RVA: 0x001DBA14 File Offset: 0x001DAA14
	protected override void ᜀ(TextBoxShapeBase A_0)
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
		base.ᜀ(A_0);
		XlsWorksheet xlsWorksheet = (XlsWorksheet)A_0.Worksheet;
		xlsWorksheet.TypedCheckBoxes.AddCheckBox(A_0 as ICheckBoxShape);
	}
}
