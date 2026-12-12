using System;
using System.Xml;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Shapes;

// Token: 0x0200029A RID: 666
internal class spr\u229F : spr\u2316
{
	// Token: 0x0600273D RID: 10045 RVA: 0x00166B7C File Offset: 0x00165B7C
	public override XlsShape ᜀ(XmlReader A_0, ShapeCollectionBase A_1)
	{
		int num = 0;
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
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_008B;
				case 1:
					if (A_1 == null)
					{
						num2 = 0;
						continue;
					}
					goto IL_00A1;
				case 2:
					goto IL_0062;
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				break;
			}
			num2 = 1;
		}
		IL_0062:
		throw new ArgumentNullException(RecordTableEnumerator.b("䐵崷嬹堻嬽㈿", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("䔵倷嬹䰻嬽㌿", num));
		IL_00A1:
		A_0.Skip();
		return A_1.AppImplementation.ᜋ(A_1 as spr\u22F9);
	}

	// Token: 0x0600273E RID: 10046 RVA: 0x00166C44 File Offset: 0x00165C44
	protected override void ᜀ(XmlReader A_0, TextBoxShapeBase A_1)
	{
		int num = 4;
		int num2 = 0;
		RadioButton radioButton;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				num2 = 16;
				continue;
			case 2:
				goto IL_00EF;
			case 3:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("簹唻䰽㌿㙁ك㍅㱇㹉⍋⁍", num)))
				{
					num2 = 7;
					continue;
				}
				goto IL_00C6;
			}
			case 4:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("礹吻嬽⌿⥁⅃≅", num)))
				{
					num2 = 1;
					continue;
				}
				goto IL_006D;
			}
			case 5:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 14;
					continue;
				}
				goto IL_00FE;
			}
			case 6:
				if (true)
				{
				}
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 9;
				continue;
			case 7:
				num2 = 10;
				continue;
			case 8:
				goto IL_00FC;
			case 9:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 15;
					continue;
				}
				goto IL_024C;
			case 10:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("琹医樽⠿ぁ⅃⍅\u0c47", num)))
				{
					num2 = 13;
					continue;
				}
				goto IL_0176;
			}
			case 11:
				num2 = 3;
				continue;
			case 12:
				goto IL_0068;
			case 13:
				num2 = 8;
				continue;
			case 14:
				num2 = 4;
				continue;
			case 15:
				radioButton = A_1 as RadioButton;
				radioButton.Display3DShading = true;
				num2 = 5;
				continue;
			case 16:
			{
				string localName;
				if (localName == RecordTableEnumerator.b("簹儻刽ℿแⵃ⡅⍇", num))
				{
					goto IL_017E;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0060;
				default:
					if (false)
					{
					}
					num2 = 11;
					continue;
				}
				break;
			}
			}
			goto IL_005D;
			IL_0060:
			num2 = 12;
			continue;
			IL_005D:
			if (A_0 == null)
			{
				goto IL_0060;
			}
			num2 = 6;
		}
		IL_0068:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠹夻弽\u243f❁㙃", num));
		IL_006D:
		radioButton.CheckState = (CheckState)A_0.ReadElementContentAsInt();
		return;
		IL_00C6:
		radioButton.IsFirstButton = true;
		return;
		IL_00EF:
		throw new ArgumentNullException(RecordTableEnumerator.b("䤹吻弽〿❁㝃", num));
		IL_00FC:
		IL_00FE:
		A_0.Skip();
		return;
		IL_0176:
		radioButton.Display3DShading = false;
		return;
		IL_017E:
		IWorksheet worksheet = radioButton.Worksheet as IWorksheet;
		radioButton.LinkedCell = worksheet[A_0.ReadElementContentAsString()];
		return;
		IL_024C:
		A_0.Skip();
	}

	// Token: 0x0600273F RID: 10047 RVA: 0x00166EA4 File Offset: 0x00165EA4
	protected override void ᜀ(TextBoxShapeBase A_0)
	{
		int num = 16;
		while (A_0 == null)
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
				if (true)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("㕅⁇⭉㱋⭍⍏", num));
			}
		}
		base.ᜀ(A_0);
		XlsWorksheet xlsWorksheet = (XlsWorksheet)A_0.Worksheet;
		xlsWorksheet.TypedOptionButtons.AddRadioButton(A_0 as IRadioButton);
	}
}
