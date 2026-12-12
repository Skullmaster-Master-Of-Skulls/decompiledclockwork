using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Xml;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Interfaces;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Shapes;
using Spire.Xls.Core.Spreadsheet.XmlSerialization;

// Token: 0x0200041C RID: 1052
internal class spr\u247E : XlsObject
{
	// Token: 0x06003EC2 RID: 16066 RVA: 0x0022E0A0 File Offset: 0x0022D0A0
	static spr\u247E()
	{
		int num = 6;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		spr\u247E.\u171C = new Dictionary<string, HorizontalAlignType>(9);
		spr\u247E.\u171D = new Dictionary<string, VerticalAlignType>(7);
		spr\u247E.\u171E = new Dictionary<string, string>(10);
		spr\u247E.\u171C.Add(RecordTableEnumerator.b("紻䬽㐿ⵁ⥃❅㱇⍉⽋", num), HorizontalAlignType.General);
		spr\u247E.\u171C.Add(RecordTableEnumerator.b("瀻嬽☿㙁", num), HorizontalAlignType.Left);
		spr\u247E.\u171C.Add(RecordTableEnumerator.b("缻嬽⸿㙁⅃㑅", num), HorizontalAlignType.Center);
		spr\u247E.\u171C.Add(RecordTableEnumerator.b("渻圽✿⩁ぃ", num), HorizontalAlignType.Right);
		spr\u247E.\u171C.Add(RecordTableEnumerator.b("搻刽㌿сⵃ⩅⑇", num), HorizontalAlignType.Fill);
		spr\u247E.\u171C.Add(RecordTableEnumerator.b("瘻䬽㌿㙁ⵃ⁅ㅇ", num), HorizontalAlignType.Justify);
		spr\u247E.\u171C.Add(RecordTableEnumerator.b("缻嬽⸿㙁⅃㑅\u0947⥉㹋⅍⍏⅑ݓ㍕㑗㽙㽛⩝य़ൡ\u0a63", num), HorizontalAlignType.CenterAcrossSelection);
		spr\u247E.\u171C.Add(RecordTableEnumerator.b("砻圽㌿㙁㙃⽅⩇㽉㡋⭍㑏", num), HorizontalAlignType.Distributed);
		spr\u247E.\u171C.Add(RecordTableEnumerator.b("瘻䬽㌿㙁ⵃ⁅ㅇ\u0e49╋㵍\u244f⁑㵓㑕ⵗ⹙㥛㩝", num), HorizontalAlignType.General);
		spr\u247E.\u171D.Add(RecordTableEnumerator.b("紻䬽㐿ⵁ⥃❅㱇⍉⽋", num), VerticalAlignType.Bottom);
		spr\u247E.\u171D.Add(RecordTableEnumerator.b("栻儽〿", num), VerticalAlignType.Top);
		spr\u247E.\u171D.Add(RecordTableEnumerator.b("縻儽㐿㙁⭃⭅", num), VerticalAlignType.Bottom);
		spr\u247E.\u171D.Add(RecordTableEnumerator.b("缻嬽⸿㙁⅃㑅", num), VerticalAlignType.Center);
		spr\u247E.\u171D.Add(RecordTableEnumerator.b("瘻䬽㌿㙁ⵃ⁅ㅇ", num), VerticalAlignType.Justify);
		spr\u247E.\u171D.Add(RecordTableEnumerator.b("砻圽㌿㙁㙃⽅⩇㽉㡋⭍㑏", num), VerticalAlignType.Distributed);
		spr\u247E.\u171D.Add(RecordTableEnumerator.b("瘻䬽㌿㙁ⵃ⁅ㅇ\u0e49╋㵍\u244f⁑㵓㑕ⵗ⹙㥛㩝", num), VerticalAlignType.Bottom);
		spr\u247E.\u171E.Add(RecordTableEnumerator.b("稻圽㠿❁⁃", num), RecordTableEnumerator.b("\u0c3b\u103d瀿牁", num));
		spr\u247E.\u171E.Add(RecordTableEnumerator.b("漻䨽ℿⱁ⁃❅㩇⹉", num), RecordTableEnumerator.b("Ἳሽ挿慁瑃桅硇穉", num));
		spr\u247E.\u171E.Add(RecordTableEnumerator.b("氻嬽㈿⅁⅃⡅㱇", num), RecordTableEnumerator.b("\u0c3b\u103d瀿牁慃", num));
		spr\u247E.\u171E.Add(RecordTableEnumerator.b("漻崽⤿❁⩃㉅ⅇⱉ╋ⵍ", num), RecordTableEnumerator.b("\u0c3b\u103d瀿牁Ń浅硇", num));
		spr\u247E.\u171E.Add(RecordTableEnumerator.b("漻嘽⼿ぁぃ晅\u0c47⭉㡋⭍", num), RecordTableEnumerator.b("儻ᄽ\u243f流㵃㽅ㅇ㍉", num));
		spr\u247E.\u171E.Add(RecordTableEnumerator.b("焻嬽\u243f⭁ㅃ⭅桇\u0e49ⵋ㩍㕏", num), RecordTableEnumerator.b("堻戽洿⽁⥃⭅ᑇ杉㕋㝍", num));
		spr\u247E.\u171E.Add(RecordTableEnumerator.b("焻嬽\u243f⭁ㅃ⭅桇ṉ╋⍍㕏", num), RecordTableEnumerator.b("吻нⴿ⽁摃\u0745Շ敉\u1c4b\u034d", num));
		spr\u247E.\u171E.Add(RecordTableEnumerator.b("瀻儽⸿╁摃ቅⅇ❉⥋", num), RecordTableEnumerator.b("吻нⴿ⽁繃㕅㭇橉\u0d4b\u034d罏ɑᥓ", num));
		spr\u247E.\u171E.Add(RecordTableEnumerator.b("漻嘽⼿ぁぃ晅᱇⍉⅋⭍", num), RecordTableEnumerator.b("吻нⴿ⽁", num));
		spr\u247E.\u171E.Add(RecordTableEnumerator.b("笻嬽⸿❁㙃❅⑇橉ࡋ⽍\u244f㝑", num), RecordTableEnumerator.b("儻ᄽ\u243f流㵃㽅桇≉癋⍍㵏", num));
	}

	// Token: 0x06003EC3 RID: 16067 RVA: 0x0022E414 File Offset: 0x0022D414
	public spr\u247E(spr\u1DF5 A_0, object A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x06003EC4 RID: 16068 RVA: 0x0022E44C File Offset: 0x0022D44C
	private void ᜃ(XmlReader A_0, XlsWorkbook A_1)
	{
		int num = 9;
		int num2 = 11;
		for (;;)
		{
			XlsWorksheet xlsWorksheet;
			switch (num2)
			{
			case 0:
				num2 = 28;
				continue;
			case 1:
				goto IL_02F1;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_012B;
				default:
					if (false)
					{
					}
					goto IL_0429;
				}
				break;
			case 3:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("䨾㍀ⵂ罄㑆⩈⍊⡌≎ぐ⁒硔㩖じ㡚⽜ぞበ\u0c62\u0364፦䑨ࡪɬɮ䭰ᱲ፴ᅶၸ\u187a\u187c䕾\ue480ﮂ\ue684\ue286\ue588", num))
				{
					num2 = 25;
					continue;
				}
				goto IL_0497;
			case 4:
				if (A_0.Value != null)
				{
					num2 = 0;
					continue;
				}
				goto IL_0355;
			case 5:
				goto IL_02C9;
			case 6:
				goto IL_015C;
			case 7:
				num2 = 4;
				continue;
			case 8:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("䨾㍀ⵂ罄㑆⩈⍊⡌≎ぐ⁒硔㩖じ㡚⽜ぞበ\u0c62\u0364፦䑨ࡪɬɮ䭰ᱲ፴ᅶၸ\u187a\u187c䕾\ue480ﮂ\ue684\ue286\ue588", num))
				{
					num2 = 30;
					continue;
				}
				goto IL_015C;
			case 9:
				num2 = 3;
				continue;
			case 10:
				if (A_0.LocalName == RecordTableEnumerator.b("栾⹀ㅂ⹄㑆ⅈ⹊⡌㭎Ṑ⍒⅔㹖㙘㕚⹜", num))
				{
					num2 = 21;
					continue;
				}
				goto IL_015C;
			case 12:
				goto IL_00CD;
			case 13:
				if (A_0.IsEmptyElement)
				{
					num2 = 36;
					continue;
				}
				A_0.Read();
				num2 = 19;
				continue;
			case 14:
				if (A_0.LocalName == RecordTableEnumerator.b("焾\u2040⹂⁄㑆", num))
				{
					num2 = 23;
					continue;
				}
				goto IL_01D7;
			case 15:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("䨾㍀ⵂ罄㑆⩈⍊⡌≎ぐ⁒硔㩖じ㡚⽜ぞበ\u0c62\u0364፦䑨ࡪɬɮ䭰ᱲ፴ᅶၸ\u187a\u187c䕾\uf280\uf382\uf784\ue286\ue888\uef8aﺌ\ue78e\uf490\uf692\ue194", num))
				{
					num2 = 34;
					continue;
				}
				goto IL_0429;
			case 16:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("焾\u2040⹂⁄", num), RecordTableEnumerator.b("䨾㍀ⵂ罄㑆⩈⍊⡌≎ぐ⁒硔㩖じ㡚⽜ぞበ\u0c62\u0364፦䑨ࡪɬɮ䭰ᱲ፴ᅶၸ\u187a\u187c䕾\uf280\uf382\uf784\ue286\ue888\uef8aﺌ\ue78e\uf490\uf692\ue194", num)))
				{
					num2 = 7;
					continue;
				}
				goto IL_0355;
			case 17:
				this.ᜁ(A_0, xlsWorksheet.Names, xlsWorksheet.Index + 1);
				num2 = 22;
				continue;
			case 18:
				return;
			case 19:
				goto IL_02C9;
			case 20:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 18;
					continue;
				}
				num2 = 37;
				continue;
			case 21:
				num2 = 8;
				continue;
			case 22:
				goto IL_01D7;
			case 23:
				num2 = 31;
				continue;
			case 24:
				num2 = 15;
				continue;
			case 25:
				this.ᜉ(A_0, xlsWorksheet);
				num2 = 27;
				continue;
			case 26:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("派⡀⑂ⵄ㍆ᵈ⑊Ō⩎㝐❒", num), RecordTableEnumerator.b("䨾㍀ⵂ罄㑆⩈⍊⡌≎ぐ⁒硔㩖じ㡚⽜ぞበ\u0c62\u0364፦䑨ࡪɬɮ䭰ᱲ፴ᅶၸ\u187a\u187c䕾\uf280\uf382\uf784\ue286\ue888\uef8aﺌ\ue78e\uf490\uf692\ue194", num)))
				{
					num2 = 35;
					continue;
				}
				goto IL_02F1;
			case 27:
				if (true)
				{
				}
				goto IL_0497;
			case 28:
				if (A_0.Value.Length > 0)
				{
					num2 = 33;
					continue;
				}
				goto IL_0355;
			case 29:
				if (A_0.LocalName == RecordTableEnumerator.b("漾\u2040⑂⁄Ն㭈⹊ⱌ\u244e≐", num))
				{
					num2 = 9;
					continue;
				}
				goto IL_0497;
			case 30:
				this.ᜈ(A_0, xlsWorksheet);
				num2 = 6;
				continue;
			case 31:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("䨾㍀ⵂ罄㑆⩈⍊⡌≎ぐ⁒硔㩖じ㡚⽜ぞበ\u0c62\u0364፦䑨ࡪɬɮ䭰ᱲ፴ᅶၸ\u187a\u187c䕾\uf280\uf382\uf784\ue286\ue888\uef8aﺌ\ue78e\uf490\uf692\ue194", num))
				{
					num2 = 17;
					continue;
				}
				goto IL_01D7;
			case 32:
				if (A_1 == null)
				{
					num2 = 38;
					continue;
				}
				num2 = 16;
				continue;
			case 33:
				xlsWorksheet = (XlsWorksheet)A_1.Worksheets.Create(A_0.Value);
				num2 = 39;
				continue;
			case 34:
				goto IL_012B;
			case 35:
				xlsWorksheet.IsRightToLeft = XmlConvert.ToBoolean(A_0.Value);
				num2 = 1;
				continue;
			case 36:
				return;
			case 37:
				if (A_0.LocalName == RecordTableEnumerator.b("款\u2040⅂⥄≆", num))
				{
					num2 = 24;
					continue;
				}
				goto IL_0429;
			case 38:
				goto IL_04C9;
			case 39:
				num2 = 26;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 12;
				continue;
			}
			num2 = 32;
			continue;
			IL_012B:
			this.ᜊ(A_0, xlsWorksheet);
			num2 = 2;
			continue;
			IL_015C:
			num2 = 29;
			continue;
			IL_01D7:
			num2 = 10;
			continue;
			IL_02C9:
			num2 = 20;
			continue;
			IL_02F1:
			A_0.MoveToElement();
			num2 = 13;
			continue;
			IL_0429:
			num2 = 14;
			continue;
			IL_0497:
			A_0.Skip();
			num2 = 5;
		}
		IL_00CD:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴾⑀≂⅄≆㭈", num));
		IL_0355:
		throw new spr\u23EE(RecordTableEnumerator.b("栾⹀ㅂ⹄㑆ⅈ⹊⡌㭎", num), RecordTableEnumerator.b("栾⹀ㅂ⹄㑆ⅈ⹊⡌㭎煐㵒㑔㩖㱘筚㱜⭞ᕠᅢ\u0c64զᱨὪ\u086c佮ተቲ᭴坶\u1778ᑺॼ彾\ue380\ue682ꖄ\ue186\ue688ﺊ\ue38c\ueb8e뾐", num));
		IL_04C9:
		throw new ArgumentNullException(RecordTableEnumerator.b("崾⹀ⱂ⹄", num));
	}

	// Token: 0x06003EC5 RID: 16069 RVA: 0x0022E994 File Offset: 0x0022D994
	private void ᜊ(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 18;
		int num2 = 7;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_008F;
			case 1:
			{
				int num3 = this.ᜀ(A_0, A_1, num3);
				num2 = 12;
				continue;
			}
			case 2:
				num2 = 4;
				continue;
			case 3:
				if (A_0.LocalName == RecordTableEnumerator.b("ᩇ╉㭋", num))
				{
					num2 = 15;
					continue;
				}
				goto IL_0313;
			case 4:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("㵇㡉≋瑍⍏ㅑ㱓㍕㕗㭙⽛獝ൟୡݣᑥݧᥩ\u036b\u086dѯ影\u1773\u1975ᕷ䁹፻\u187d\ue67f\ueb81\ue783\ue385늇黎ﲋﲍ\uf58f\uf391\uf093\ue595\uf097ﾙ鍊\uea9d", num))
				{
					num2 = 1;
					continue;
				}
				goto IL_0179;
			case 5:
			{
				double num4 = XmlConvert.ToDouble(A_0.Value);
				num4 = base.ReservedHandle.ᜀ((double)((float)num4), MeasureUnits.Point, MeasureUnits.Pixel);
				num4 = A_1.PixelsToColumnWidth((double)((int)num4));
				A_1.DefaultColumnWidth = num4;
				num2 = 19;
				continue;
			}
			case 6:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("\u0c47⽉⩋⽍╏㹑⁓ѕ㝗ⵙᑛ㭝य़ա\u0c63ብ", num), RecordTableEnumerator.b("㵇㡉≋瑍⍏ㅑ㱓㍕㕗㭙⽛獝ൟୡݣᑥݧᥩ\u036b\u086dѯ影\u1773\u1975ᕷ䁹፻\u187d\ue67f\ueb81\ue783\ue385늇黎ﲋﲍ\uf58f\uf391\uf093\ue595\uf097ﾙ鍊\uea9d", num)))
				{
					num2 = 9;
					continue;
				}
				goto IL_0283;
			case 8:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("㵇㡉≋瑍⍏ㅑ㱓㍕㕗㭙⽛獝ൟୡݣᑥݧᥩ\u036b\u086dѯ影\u1773\u1975ᕷ䁹፻\u187d\ue67f\ueb81\ue783\ue385늇黎ﲋﲍ\uf58f\uf391\uf093\ue595\uf097ﾙ鍊\uea9d", num))
				{
					num2 = 25;
					continue;
				}
				goto IL_0313;
			case 9:
				A_1.DefaultRowHeight = XmlConvert.ToDouble(A_0.Value);
				A_1.StandardHeightFlag = true;
				num2 = 14;
				continue;
			case 10:
				goto IL_01F5;
			case 11:
				return;
			case 12:
				goto IL_0179;
			case 13:
				if (A_0.LocalName == RecordTableEnumerator.b("\u0b47╉⁋㭍㵏㱑", num))
				{
					num2 = 2;
					continue;
				}
				goto IL_0179;
			case 14:
				goto IL_0283;
			case 15:
				num2 = 8;
				continue;
			case 16:
				goto IL_013B;
			case 17:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("\u0c47⽉⩋⽍╏㹑⁓ᕕ㝗㙙⥛㍝\u0e5f㕡\u0d63ɥᱧɩ", num), RecordTableEnumerator.b("㵇㡉≋瑍⍏ㅑ㱓㍕㕗㭙⽛獝ൟୡݣᑥݧᥩ\u036b\u086dѯ影\u1773\u1975ᕷ䁹፻\u187d\ue67f\ueb81\ue783\ue385늇黎ﲋﲍ\uf58f\uf391\uf093\ue595\uf097ﾙ鍊\uea9d", num)))
				{
					num2 = 5;
					continue;
				}
				goto IL_02DE;
			case 18:
				goto IL_01F5;
			case 19:
				goto IL_02DE;
			case 20:
				if (A_1 == null)
				{
					num2 = 16;
					continue;
				}
				num2 = 6;
				continue;
			case 21:
			{
				if (A_0.IsEmptyElement)
				{
					num2 = 22;
					continue;
				}
				A_0.Read();
				int num5 = 0;
				int num3 = 0;
				num2 = 18;
				continue;
			}
			case 22:
				return;
			case 23:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 11;
					continue;
				}
				num2 = 3;
				continue;
			case 24:
				goto IL_0313;
			case 25:
			{
				int num5 = this.ᜁ(A_0, A_1, num5);
				num2 = 24;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			IL_0122:
			num2 = 20;
			continue;
			IL_0283:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0122;
			default:
				if (false)
				{
				}
				num2 = 17;
				continue;
			}
			IL_0179:
			A_0.Skip();
			num2 = 10;
			continue;
			IL_01F5:
			num2 = 23;
			continue;
			IL_02DE:
			A_0.MoveToElement();
			if (true)
			{
			}
			num2 = 21;
			continue;
			IL_0313:
			num2 = 13;
		}
		IL_008F:
		throw new ArgumentNullException(RecordTableEnumerator.b("㩇⽉ⵋ⩍㕏⁑", num));
		IL_013B:
		throw new ArgumentNullException(RecordTableEnumerator.b("㭇≉⥋⭍\u244f", num));
	}

	// Token: 0x06003EC6 RID: 16070 RVA: 0x0022ED24 File Offset: 0x0022DD24
	private int ᜁ(XmlReader A_0, XlsWorksheet A_1, int A_2)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			int num8;
			for (;;)
			{
				int num3;
				int num4;
				int num5;
				bool flag;
				bool flag3;
				switch (num2)
				{
				case 0:
					num3 = XmlConvert.ToInt32(A_0.Value);
					goto IL_02EB;
				case 2:
				{
					if (num4 > num5)
					{
						num2 = 19;
						continue;
					}
					sprᱧ sprᱧ = sprᜑ.ᜀ(A_1, num4 - 1, true);
					double num6 = Math.Min(num6, 409.5);
					sprᱧ.ᜃ((ushort)(num6 * 20.0));
					sprᱧ.ᜊ(true);
					int num7;
					sprᱧ.ᜀ((ushort)num7);
					sprᱧ.ᜅ(flag);
					num2 = 38;
					continue;
				}
				case 3:
				{
					if (A_1 == null)
					{
						num2 = 16;
						continue;
					}
					bool flag2 = false;
					num8 = 0;
					double num6 = A_1.DefaultRowHeight;
					int num7 = A_1.ParentWorkbook.DefaultXFIndex;
					int num9 = 0;
					num2 = 9;
					continue;
				}
				case 4:
				{
					bool flag2;
					if (flag2)
					{
						num2 = 33;
						continue;
					}
					goto IL_06DB;
				}
				case 5:
					goto IL_05E4;
				case 6:
				{
					bool flag2 = XmlConvert.ToBoolean(A_0.Value);
					num2 = 23;
					continue;
				}
				case 7:
					num2 = 4;
					continue;
				case 8:
					if (A_0.LocalName == RecordTableEnumerator.b("稸帺儼匾", num))
					{
						num2 = 32;
						continue;
					}
					goto IL_028B;
				case 9:
					if (!A_0.MoveToAttribute(RecordTableEnumerator.b("瀸唺夼娾㥀", num), RecordTableEnumerator.b("䰸䤺匼Ծ㉀⁂ⵄ≆⑈⩊㹌扎㱐㩒㙔╖㙘⡚㉜㥞ᕠ乢٤ࡦѨ兪ɬ८ᝰ\u1a72ᙴቶ䍸ࡺർൾ\ue480\ue282\ue184\uf486\ue188\uee8a\ue88cﮎ", num)))
					{
						num2 = 20;
						continue;
					}
					num2 = 0;
					continue;
				case 10:
					A_1.AutoFitRow(A_2);
					goto IL_02A9;
				case 11:
					flag3 = false;
					goto IL_043A;
				case 12:
					if (A_0.NamespaceURI == RecordTableEnumerator.b("䰸䤺匼Ծ㉀⁂ⵄ≆⑈⩊㹌扎㱐㩒㙔╖㙘⡚㉜㥞ᕠ乢٤ࡦѨ兪ɬ८ᝰ\u1a72ᙴቶ䍸ࡺർൾ\ue480\ue282\ue184\uf486\ue188\uee8a\ue88cﮎ", num))
					{
						num2 = 14;
						continue;
					}
					goto IL_028B;
				case 13:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02A9;
					default:
					{
						if (false)
						{
						}
						double num6;
						if (num6 == A_1.DefaultRowHeight)
						{
							num2 = 10;
							continue;
						}
						goto IL_06DB;
					}
					}
					break;
				case 14:
				{
					int num9 = this.ᜁ(A_0, A_1, A_2, num9);
					num2 = 22;
					continue;
				}
				case 15:
					goto IL_03E0;
				case 16:
					goto IL_05A7;
				case 17:
					goto IL_013D;
				case 18:
					goto IL_02B5;
				case 19:
					A_0.MoveToElement();
					num2 = 35;
					continue;
				case 20:
					num2 = 40;
					continue;
				case 21:
					if (A_1.FirstRow > num4)
					{
						num2 = 39;
						continue;
					}
					goto IL_0562;
				case 22:
					goto IL_028B;
				case 23:
					goto IL_039C;
				case 24:
					if (!A_0.MoveToAttribute(RecordTableEnumerator.b("焸刺夼嬾⑀ⵂ", num), RecordTableEnumerator.b("䰸䤺匼Ծ㉀⁂ⵄ≆⑈⩊㹌扎㱐㩒㙔╖㙘⡚㉜㥞ᕠ乢٤ࡦѨ兪ɬ८ᝰ\u1a72ᙴቶ䍸ࡺർൾ\ue480\ue282\ue184\uf486\ue188\uee8a\ue88cﮎ", num)))
					{
						num2 = 42;
						continue;
					}
					num2 = 36;
					continue;
				case 25:
					goto IL_010E;
				case 26:
					goto IL_0562;
				case 27:
				{
					double num6 = XmlConvert.ToDouble(A_0.Value);
					num2 = 29;
					continue;
				}
				case 28:
					num2 = 21;
					continue;
				case 29:
					goto IL_0247;
				case 30:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 7;
						continue;
					}
					num2 = 8;
					continue;
				case 31:
					goto IL_01D4;
				case 32:
					num2 = 12;
					continue;
				case 33:
					num2 = 13;
					continue;
				case 34:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("焸帺吼堾⥀㝂", num), RecordTableEnumerator.b("䰸䤺匼Ծ㉀⁂ⵄ≆⑈⩊㹌扎㱐㩒㙔╖㙘⡚㉜㥞ᕠ乢٤ࡦѨ兪ɬ८ᝰ\u1a72ᙴቶ䍸ࡺർൾ\ue480\ue282\ue184\uf486\ue188\uee8a\ue88cﮎ", num)))
					{
						num2 = 27;
						continue;
					}
					goto IL_0247;
				case 35:
					if (A_0.IsEmptyElement)
					{
						num2 = 17;
						continue;
					}
					A_0.Read();
					num2 = 37;
					continue;
				case 36:
					flag3 = XmlConvert.ToBoolean(A_0.Value);
					goto IL_043A;
				case 37:
					goto IL_05E4;
				case 38:
					if (A_1.FirstRow >= 0)
					{
						num2 = 28;
						continue;
					}
					goto IL_0142;
				case 39:
					goto IL_0142;
				case 40:
					num3 = ++A_2;
					goto IL_02EB;
				case 41:
					A_1.LastRow = num4;
					num2 = 45;
					continue;
				case 42:
					num2 = 11;
					continue;
				case 43:
					num8 = XmlConvert.ToInt32(A_0.Value);
					num2 = 51;
					continue;
				case 44:
					goto IL_01D4;
				case 45:
					goto IL_05AC;
				case 46:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("砸为䤼倾\u0740⩂ㅄཆⱈ≊⩌❎═", num), RecordTableEnumerator.b("䰸䤺匼Ծ㉀⁂ⵄ≆⑈⩊㹌扎㱐㩒㙔╖㙘⡚㉜㥞ᕠ乢٤ࡦѨ兪ɬ८ᝰ\u1a72ᙴቶ䍸ࡺർൾ\ue480\ue282\ue184\uf486\ue188\uee8a\ue88cﮎ", num)))
					{
						num2 = 6;
						continue;
					}
					goto IL_039C;
				case 47:
					if (A_1.LastRow < num4)
					{
						num2 = 41;
						continue;
					}
					goto IL_05AC;
				case 48:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("樸䬺尼儾", num), RecordTableEnumerator.b("䰸䤺匼Ծ㉀⁂ⵄ≆⑈⩊㹌扎㱐㩒㙔╖㙘⡚㉜㥞ᕠ乢٤ࡦѨ兪ɬ८ᝰ\u1a72ᙴቶ䍸ࡺർൾ\ue480\ue282\ue184\uf486\ue188\uee8a\ue88cﮎ", num)))
					{
						num2 = 43;
						continue;
					}
					goto IL_05C3;
				case 49:
				{
					int num7 = this.\u1717[A_0.Value];
					num2 = 15;
					continue;
				}
				case 50:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("樸伺䐼匾⑀\u0a42ń", num), RecordTableEnumerator.b("䰸䤺匼Ծ㉀⁂ⵄ≆⑈⩊㹌扎㱐㩒㙔╖㙘⡚㉜㥞ᕠ乢٤ࡦѨ兪ɬ८ᝰ\u1a72ᙴቶ䍸ࡺർൾ\ue480\ue282\ue184\uf486\ue188\uee8a\ue88cﮎ", num)))
					{
						num2 = 49;
						continue;
					}
					goto IL_03E0;
				case 51:
					goto IL_05C3;
				}
				if (A_0 == null)
				{
					num2 = 25;
					continue;
				}
				num2 = 3;
				continue;
				IL_0142:
				A_1.FirstRow = num4;
				num2 = 26;
				continue;
				IL_01D4:
				num2 = 2;
				continue;
				IL_0247:
				num2 = 24;
				continue;
				IL_028B:
				A_0.Skip();
				num2 = 5;
				continue;
				IL_02A9:
				num2 = 18;
				continue;
				IL_02EB:
				A_2 = num3;
				num2 = 34;
				continue;
				IL_039C:
				num2 = 48;
				continue;
				IL_03E0:
				num2 = 46;
				continue;
				IL_043A:
				flag = flag3;
				num2 = 50;
				continue;
				IL_0562:
				num2 = 47;
				continue;
				IL_05AC:
				num4++;
				num2 = 44;
				continue;
				IL_05C3:
				num4 = A_2;
				num5 = A_2 + num8;
				if (true)
				{
				}
				num2 = 31;
				continue;
				IL_05E4:
				num2 = 30;
			}
			IL_010E:
			throw new ArgumentNullException(RecordTableEnumerator.b("䬸帺尼嬾⑀ㅂ", num));
			IL_013D:
			return A_2 + num8;
			IL_02B5:
			goto IL_06DB;
			IL_05A7:
			throw new ArgumentNullException(RecordTableEnumerator.b("䨸区堼娾㕀", num));
			IL_06DB:
			return A_2 + num8;
		}
		}
	}

	// Token: 0x06003EC7 RID: 16071 RVA: 0x0022F410 File Offset: 0x0022E410
	private int ᜀ(XmlReader A_0, XlsWorksheet A_1, int A_2)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			int num2 = 10;
			int num5;
			for (;;)
			{
				int num6;
				int num7;
				int num8;
				switch (num2)
				{
				case 0:
				{
					double num3;
					if (num3 == A_1.DefaultColumnWidth)
					{
						num2 = 27;
						continue;
					}
					goto IL_04EA;
				}
				case 1:
					goto IL_00E0;
				case 2:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("漻䨽㤿⹁⅃ཅ\u0c47", num), RecordTableEnumerator.b("䤻䰽⸿硁㝃╅⁇⽉⅋⽍⍏网㥓㽕㭗⡙㍛ⵝཟѡ\u1063䭥୧թū呭Ὧᑱታή᭷ό䙻ൽ\uf07f\uf081\ue183\ue785\uec87黎\ue48b\ueb8d\uf58f\ue691", num)))
					{
						num2 = 4;
						continue;
					}
					goto IL_0172;
				case 3:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("漻丽ℿⱁ", num), RecordTableEnumerator.b("䤻䰽⸿硁㝃╅⁇⽉⅋⽍⍏网㥓㽕㭗⡙㍛ⵝཟѡ\u1063䭥୧թū呭Ὧᑱታή᭷ό䙻ൽ\uf07f\uf081\ue183\ue785\uec87黎\ue48b\ueb8d\uf58f\ue691", num)))
					{
						num2 = 8;
						continue;
					}
					goto IL_0450;
				case 4:
				{
					int num4 = this.\u1717[A_0.Value];
					num2 = 22;
					continue;
				}
				case 5:
					goto IL_01DF;
				case 6:
				{
					bool flag = XmlConvert.ToBoolean(A_0.Value);
					num2 = 5;
					continue;
				}
				case 7:
					if (!A_0.MoveToAttribute(RecordTableEnumerator.b("画倽\u243f❁㱃", num), RecordTableEnumerator.b("䤻䰽⸿硁㝃╅⁇⽉⅋⽍⍏网㥓㽕㭗⡙㍛ⵝཟѡ\u1063䭥୧թū呭Ὧᑱታή᭷ό䙻ൽ\uf07f\uf081\ue183\ue785\uec87黎\ue48b\ueb8d\uf58f\ue691", num)))
					{
						num2 = 29;
						continue;
					}
					num2 = 17;
					continue;
				case 8:
					num5 = XmlConvert.ToInt32(A_0.Value);
					num2 = 26;
					continue;
				case 9:
					num2 = 15;
					continue;
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0279;
					default:
						if (false)
						{
						}
						if (A_0.MoveToAttribute(RecordTableEnumerator.b("琻圽\u243f♁⅃⡅", num), RecordTableEnumerator.b("䤻䰽⸿硁㝃╅⁇⽉⅋⽍⍏网㥓㽕㭗⡙㍛ⵝཟѡ\u1063䭥୧թū呭Ὧᑱታή᭷ό䙻ൽ\uf07f\uf081\ue183\ue785\uec87黎\ue48b\ueb8d\uf58f\ue691", num)))
						{
							num2 = 12;
							continue;
						}
						goto IL_00E0;
					}
					break;
				case 12:
				{
					bool flag2 = XmlConvert.ToBoolean(A_0.Value);
					num2 = 1;
					continue;
				}
				case 13:
					if (true)
					{
					}
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("欻圽\u243f㙁ⱃ", num), RecordTableEnumerator.b("䤻䰽⸿硁㝃╅⁇⽉⅋⽍⍏网㥓㽕㭗⡙㍛ⵝཟѡ\u1063䭥୧թū呭Ὧᑱታή᭷ό䙻ൽ\uf07f\uf081\ue183\ue785\uec87黎\ue48b\ueb8d\uf58f\ue691", num)))
					{
						num2 = 21;
						continue;
					}
					goto IL_0296;
				case 14:
					goto IL_0138;
				case 15:
				{
					bool flag;
					if (flag)
					{
						num2 = 18;
						continue;
					}
					goto IL_04EA;
				}
				case 16:
					goto IL_0296;
				case 17:
					num6 = XmlConvert.ToInt32(A_0.Value);
					goto IL_0356;
				case 18:
					goto IL_0279;
				case 19:
					goto IL_00BE;
				case 20:
					goto IL_0291;
				case 21:
				{
					double num3 = XmlConvert.ToDouble(A_0.Value);
					num3 = base.ReservedHandle.ᜀ((double)((float)num3), MeasureUnits.Point, MeasureUnits.Pixel);
					num3 = A_1.PixelsToColumnWidth((double)((int)num3)) * 256.0;
					num2 = 16;
					continue;
				}
				case 22:
					goto IL_0172;
				case 23:
					goto IL_0138;
				case 24:
					num6 = ++A_2;
					goto IL_0356;
				case 25:
				{
					if (A_1 == null)
					{
						num2 = 30;
						continue;
					}
					double num3 = A_1.DefaultColumnWidth * 256.0;
					bool flag2 = false;
					bool flag = false;
					num5 = 0;
					int num4 = A_1.ParentWorkbook.DefaultXFIndex;
					num2 = 7;
					continue;
				}
				case 26:
					goto IL_0450;
				case 27:
					A_1.AutoFitColumn(A_2);
					num2 = 20;
					continue;
				case 28:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("紻䬽㐿ⵁɃ⽅㱇ᵉ╋⩍\u244f㩑", num), RecordTableEnumerator.b("䤻䰽⸿硁㝃╅⁇⽉⅋⽍⍏网㥓㽕㭗⡙㍛ⵝཟѡ\u1063䭥୧թū呭Ὧᑱታή᭷ό䙻ൽ\uf07f\uf081\ue183\ue785\uec87黎\ue48b\ueb8d\uf58f\ue691", num)))
					{
						num2 = 6;
						continue;
					}
					goto IL_01DF;
				case 29:
					num2 = 24;
					continue;
				case 30:
					goto IL_04E5;
				case 31:
				{
					if (num7 > num8)
					{
						num2 = 9;
						continue;
					}
					spr\u216E spr_u216E = (spr\u216E)spr\u175E.ᜀ(TBIFFRecord.ColumnInfo);
					spr_u216E.ᜄ((ushort)(num7 - 1));
					spr_u216E.ᜀ((ushort)(num7 - 1));
					bool flag2;
					spr_u216E.ᜄ(flag2);
					int num4;
					spr_u216E.ᜃ((ushort)num4);
					double num3;
					spr_u216E.ᜅ((ushort)num3);
					A_1.ColumnInformation[num7] = spr_u216E;
					num7++;
					num2 = 23;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 19;
					continue;
				}
				num2 = 25;
				continue;
				IL_00E0:
				num2 = 2;
				continue;
				IL_0138:
				num2 = 31;
				continue;
				IL_0172:
				num2 = 3;
				continue;
				IL_01DF:
				num2 = 11;
				continue;
				IL_0279:
				num2 = 0;
				continue;
				IL_0296:
				num2 = 28;
				continue;
				IL_0356:
				A_2 = num6;
				num2 = 13;
				continue;
				IL_0450:
				num7 = A_2;
				num8 = A_2 + num5;
				num2 = 14;
			}
			IL_00BE:
			throw new ArgumentNullException(RecordTableEnumerator.b("主嬽ℿ♁⅃㑅", num));
			IL_0291:
			goto IL_04EA;
			IL_04E5:
			throw new ArgumentNullException(RecordTableEnumerator.b("伻嘽┿❁ぃ", num));
			IL_04EA:
			A_0.MoveToElement();
			return A_2 + num5;
		}
		}
	}

	// Token: 0x06003EC8 RID: 16072 RVA: 0x0022F914 File Offset: 0x0022E914
	private int ᜁ(XmlReader A_0, XlsWorksheet A_1, int A_2, int A_3)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			int num2 = 40;
			int num5;
			for (;;)
			{
				XlsCellRecordCollection cellRecords;
				int num3;
				XmlSerializationCellType xmlSerializationCellType;
				spr\u223A spr_u223A;
				string text;
				int num4;
				string text2;
				string text3;
				switch (num2)
				{
				case 0:
					goto IL_03A8;
				case 1:
					num2 = 21;
					continue;
				case 2:
					goto IL_0526;
				case 3:
					goto IL_0220;
				case 4:
					goto IL_00EE;
				case 5:
					goto IL_0526;
				case 6:
					num2 = 34;
					continue;
				case 7:
					text = this.ᜀ(A_0, cellRecords, num3, out xmlSerializationCellType, out spr_u223A);
					num2 = 41;
					continue;
				case 8:
					A_0.Read();
					num2 = 30;
					continue;
				case 9:
					goto IL_05E6;
				case 10:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 32;
						continue;
					}
					num2 = 28;
					continue;
				case 11:
					if (!A_0.MoveToAttribute(RecordTableEnumerator.b("\u0e47╉㹋⍍╏㹑㕓", num), RecordTableEnumerator.b("㵇㡉≋瑍⍏ㅑ㱓㍕㕗㭙⽛獝ൟୡݣᑥݧᥩ\u036b\u086dѯ影\u1773\u1975ᕷ䁹፻\u187d\ue67f\ueb81\ue783\ue385늇黎ﲋﲍ\uf58f\uf391\uf093\ue595\uf097ﾙ鍊\uea9d", num)))
					{
						num2 = 23;
						continue;
					}
					num2 = 37;
					continue;
				case 12:
					if (A_0.NamespaceURI == RecordTableEnumerator.b("㵇㡉≋瑍⍏ㅑ㱓㍕㕗㭙⽛獝ൟୡݣᑥݧᥩ\u036b\u086dѯ影\u1773\u1975ᕷ䁹፻\u187d\ue67f\ueb81\ue783\ue385늇黎ﲋﲍ\uf58f\uf391\uf093\ue595\uf097ﾙ鍊\uea9d", num))
					{
						num2 = 36;
						continue;
					}
					goto IL_0220;
				case 13:
					num4 = XmlConvert.ToInt32(A_0.Value);
					goto IL_03AD;
				case 14:
					this.ᜀ(A_1, A_2, A_3, text2, num3, text, xmlSerializationCellType);
					num2 = 22;
					continue;
				case 15:
					if (text != null)
					{
						num2 = 27;
						continue;
					}
					cellRecords.SetBlank(A_2, A_3, num3);
					num2 = 35;
					continue;
				case 16:
					text3 = null;
					goto IL_042D;
				case 17:
					num2 = 12;
					continue;
				case 18:
					num3 = (A_1.GetDefaultRowStyle(A_2) as AddtionalFormatWrapper).ExtendedFormatIndex;
					num2 = 2;
					continue;
				case 19:
				{
					spr\u216E spr_u216E;
					if (spr_u216E != null)
					{
						num2 = 29;
						continue;
					}
					goto IL_0526;
				}
				case 20:
					goto IL_0526;
				case 21:
					num4 = ++A_3;
					goto IL_03AD;
				case 22:
					goto IL_0186;
				case 23:
					num2 = 16;
					continue;
				case 24:
					if (text2 != null)
					{
						num2 = 14;
						continue;
					}
					num2 = 15;
					continue;
				case 25:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0386;
					default:
					{
						if (false)
						{
						}
						int extendedFormatIndex;
						if (extendedFormatIndex != num3)
						{
							num2 = 18;
							continue;
						}
						num2 = 19;
						continue;
					}
					}
					break;
				case 26:
					num3 = this.ᜀ(A_1, A_0.Value);
					num2 = 20;
					continue;
				case 27:
					this.ᜀ(xmlSerializationCellType, text, cellRecords, A_2, A_3, num3, spr_u223A);
					num2 = 0;
					continue;
				case 28:
					if (A_0.LocalName == RecordTableEnumerator.b("\u0c47⭉㡋⽍", num))
					{
						num2 = 6;
						continue;
					}
					goto IL_04B3;
				case 29:
				{
					spr\u216E spr_u216E;
					num3 = (int)spr_u216E.ᜌ();
					num2 = 5;
					continue;
				}
				case 30:
					goto IL_0361;
				case 31:
				{
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("ᭇ㹉㕋≍㕏᭑ၓ", num), RecordTableEnumerator.b("㵇㡉≋瑍⍏ㅑ㱓㍕㕗㭙⽛獝ൟୡݣᑥݧᥩ\u036b\u086dѯ影\u1773\u1975ᕷ䁹፻\u187d\ue67f\ueb81\ue783\ue385늇黎ﲋﲍ\uf58f\uf391\uf093\ue595\uf097ﾙ鍊\uea9d", num)))
					{
						num2 = 26;
						continue;
					}
					if (true)
					{
					}
					spr\u216E spr_u216E = A_1.ColumnInformation[A_3];
					int extendedFormatIndex = (A_1.GetDefaultRowStyle(A_2) as AddtionalFormatWrapper).ExtendedFormatIndex;
					num2 = 25;
					continue;
				}
				case 32:
					goto IL_0386;
				case 33:
					if (A_0.LocalName == RecordTableEnumerator.b("\u0b47╉⅋⍍㕏㱑⁓", num))
					{
						num2 = 17;
						continue;
					}
					goto IL_0220;
				case 34:
					if (A_0.NamespaceURI == RecordTableEnumerator.b("㵇㡉≋瑍⍏ㅑ㱓㍕㕗㭙⽛獝ൟୡݣᑥݧᥩ\u036b\u086dѯ影\u1773\u1975ᕷ䁹፻\u187d\ue67f\ueb81\ue783\ue385늇黎ﲋﲍ\uf58f\uf391\uf093\ue595\uf097ﾙ鍊\uea9d", num))
					{
						num2 = 7;
						continue;
					}
					goto IL_04B3;
				case 35:
					goto IL_05C6;
				case 36:
				{
					XlsComment xlsComment = (XlsComment)A_1.InnerComments.AddComment(A_2, A_3);
					this.ᜀ(A_0, xlsComment, num3);
					num2 = 3;
					continue;
				}
				case 37:
					text3 = A_0.Value;
					goto IL_042D;
				case 38:
					if (!A_0.MoveToAttribute(RecordTableEnumerator.b("Ň⑉⡋⭍⡏", num), RecordTableEnumerator.b("㵇㡉≋瑍⍏ㅑ㱓㍕㕗㭙⽛獝ൟୡݣᑥݧᥩ\u036b\u086dѯ影\u1773\u1975ᕷ䁹፻\u187d\ue67f\ueb81\ue783\ue385늇黎ﲋﲍ\uf58f\uf391\uf093\ue595\uf097ﾙ鍊\uea9d", num)))
					{
						num2 = 1;
						continue;
					}
					num2 = 13;
					continue;
				case 39:
					if (!A_0.IsEmptyElement)
					{
						num2 = 8;
						continue;
					}
					goto IL_0302;
				case 41:
					goto IL_04B3;
				case 42:
					if (A_1 == null)
					{
						num2 = 9;
						continue;
					}
					num2 = 38;
					continue;
				case 43:
					goto IL_0361;
				}
				if (A_0 == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 42;
				continue;
				IL_0220:
				A_0.Skip();
				num2 = 43;
				continue;
				IL_0302:
				num2 = 24;
				continue;
				IL_0386:
				goto IL_0302;
				IL_0361:
				num2 = 10;
				continue;
				IL_03AD:
				A_3 = num4;
				num3 = A_1.ParentWorkbook.DefaultXFIndex;
				cellRecords = A_1.CellRecords;
				num2 = 31;
				continue;
				IL_042D:
				text2 = text3;
				this.ᜀ(A_0, A_1, A_2, A_3);
				A_0.MoveToElement();
				xmlSerializationCellType = XmlSerializationCellType.Number;
				spr_u223A = null;
				text = null;
				num2 = 39;
				continue;
				IL_04B3:
				num2 = 33;
				continue;
				IL_0526:
				num5 = this.ᜀ(A_0, A_1, A_2 - 1, A_3 - 1, num3);
				num2 = 11;
			}
			IL_00EE:
			throw new ArgumentNullException(RecordTableEnumerator.b("㩇⽉ⵋ⩍㕏⁑", num));
			IL_0186:
			IL_03A8:
			IL_05C6:
			goto IL_05EB;
			IL_05E6:
			throw new ArgumentNullException(RecordTableEnumerator.b("㭇≉⥋⭍\u244f", num));
			IL_05EB:
			return A_3 + num5;
		}
		}
	}

	// Token: 0x06003EC9 RID: 16073 RVA: 0x0022FF14 File Offset: 0x0022EF14
	private void ᜀ(XmlReader A_0, XlsWorksheet A_1, int A_2, int A_3)
	{
		int num = 0;
		switch (0)
		{
		default:
			for (;;)
			{
				int num2 = 26;
				for (;;)
				{
					string text;
					string text2;
					XlsHyperLink xlsHyperLink;
					string text4;
					switch (num2)
					{
					case 0:
						text = A_0.Value;
						goto IL_0213;
					case 1:
						goto IL_028C;
					case 2:
						if (text2.StartsWith(RecordTableEnumerator.b("樵搷", num)))
						{
							num2 = 7;
							continue;
						}
						num2 = 10;
						continue;
					case 3:
						goto IL_036B;
					case 4:
						num2 = 11;
						continue;
					case 5:
						goto IL_028C;
					case 6:
					{
						string text3;
						if (!FormulaUtil.IsCell3D(text2, false, out text3, out text3, out text3))
						{
							num2 = 24;
							continue;
						}
						goto IL_036B;
					}
					case 7:
						xlsHyperLink.Type = HyperLinkType.Unc;
						num2 = 8;
						continue;
					case 8:
						goto IL_028C;
					case 9:
						if (!A_0.MoveToAttribute(RecordTableEnumerator.b("縵樷弹娻洽⌿ぁ⅃⍅♇ṉ╋㹍", num), RecordTableEnumerator.b("䌵䨷吹ػ䴽⌿⩁⅃⭅⥇㥉態⍍㥏ㅑ♓㥕⭗㕙㩛⩝䵟š\u0b63\u0b65剧թ੫\u086d\u196fᅱᅳ䱵ᵷɹύ᭽\uec7f", num)))
						{
							num2 = 4;
							continue;
						}
						num2 = 22;
						continue;
					case 10:
						if (!text2.StartsWith(RecordTableEnumerator.b("嬵夷匹倻䨽⼿", num)))
						{
							num2 = 20;
							continue;
						}
						goto IL_0114;
					case 11:
						text4 = null;
						goto IL_0311;
					case 12:
					{
						IXLSRange ixlsrange = A_1[A_2, A_3];
						xlsHyperLink = (A_1.HyperLinks as XlsHyperLinksCollection).Add(ixlsrange) as XlsHyperLink;
						num2 = 6;
						continue;
					}
					case 13:
						num2 = 15;
						continue;
					case 14:
						goto IL_0114;
					case 15:
						text = null;
						goto IL_0213;
					case 16:
						if (text2 != null)
						{
							num2 = 12;
							continue;
						}
						return;
					case 17:
						goto IL_028C;
					case 18:
						goto IL_02A7;
					case 19:
						if (text2.IndexOf(RecordTableEnumerator.b("వ\u1737ᔹ", num)) != -1)
						{
							num2 = 14;
							continue;
						}
						xlsHyperLink.Type = HyperLinkType.File;
						num2 = 1;
						continue;
					case 20:
						num2 = 19;
						continue;
					case 21:
					{
						string text3;
						if (this.\u171B.IsCellRange3D(text2, false, out text3, out text3, out text3, out text3, out text3))
						{
							num2 = 3;
							continue;
						}
						num2 = 2;
						continue;
					}
					case 22:
						text4 = A_0.Value;
						goto IL_0311;
					case 23:
						if (true)
						{
						}
						if (!A_0.MoveToAttribute(RecordTableEnumerator.b("縵樷弹娻", num), RecordTableEnumerator.b("䌵䨷吹ػ䴽⌿⩁⅃⭅⥇㥉態⍍㥏ㅑ♓㥕⭗㕙㩛⩝䵟š\u0b63\u0b65剧թ੫\u086d\u196fᅱᅳ䱵୷\u0a79\u0e7b᭽\ue17f\ue681\uf783\uee85\ued87\uef89\uf88b", num)))
						{
							num2 = 13;
							continue;
						}
						num2 = 0;
						continue;
					case 24:
						num2 = 21;
						continue;
					case 25:
						goto IL_00A7;
					}
					if (A_1 == null)
					{
						num2 = 25;
						continue;
					}
					num2 = 23;
					continue;
					IL_0114:
					xlsHyperLink.Type = HyperLinkType.Url;
					num2 = 5;
					continue;
					IL_0213:
					text2 = text;
					num2 = 9;
					continue;
					IL_028C:
					xlsHyperLink.SetAddress(text2, false);
					string text5;
					xlsHyperLink.ScreenTip = text5;
					num2 = 18;
					continue;
					IL_0311:
					text5 = text4;
					num2 = 16;
					continue;
					IL_036B:
					xlsHyperLink.Type = HyperLinkType.Workbook;
					num2 = 17;
				}
				IL_00A7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_02D6;
				}
			}
			IL_02A7:
			return;
			IL_02D6:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䔵倷弹夻䨽", num));
		}
	}

	// Token: 0x06003ECA RID: 16074 RVA: 0x002302B0 File Offset: 0x0022F2B0
	private string ᜀ(XmlReader A_0, XlsCellRecordCollection A_1, int A_2, out XmlSerializationCellType A_3, out spr\u223A A_4)
	{
		int num = 18;
		int num2 = 4;
		string text;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				string value = A_0.Value;
				num2 = 6;
				continue;
			}
			case 1:
				if (!A_0.IsEmptyElement)
				{
					num2 = 3;
					continue;
				}
				return text;
			case 2:
				goto IL_0051;
			case 3:
				text = this.ᜀ(A_0, A_2, A_4);
				goto IL_00C4;
			case 5:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("᱇㍉㱋⭍", num), RecordTableEnumerator.b("㵇㡉≋瑍⍏ㅑ㱓㍕㕗㭙⽛獝ൟୡݣᑥݧᥩ\u036b\u086dѯ影\u1773\u1975ᕷ䁹፻\u187d\ue67f\ueb81\ue783\ue385늇黎ﲋﲍ\uf58f\uf391\uf093\ue595\uf097ﾙ鍊\uea9d", num)))
				{
					num2 = 0;
					continue;
				}
				goto IL_0165;
			case 6:
			{
				string value;
				A_3 = (XmlSerializationCellType)Enum.Parse(typeof(XmlSerializationCellType), value, true);
				A_0.MoveToElement();
				num2 = 1;
				continue;
			}
			case 7:
				goto IL_00D7;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (false)
				{
				}
				text = null;
				XlsFontsCollection innerFonts = this.\u1718.InnerFonts;
				int num3 = this.\u1718.InnerExtFormats.ᜁ(A_2).\u173B();
				A_4 = new spr\u223A(num3);
				num2 = 5;
				continue;
			}
			}
			IL_00C4:
			if (true)
			{
			}
			num2 = 7;
		}
		IL_0051:
		throw new ArgumentNullException(RecordTableEnumerator.b("㩇⽉ⵋ⩍㕏⁑", num));
		IL_00D7:
		return text;
		IL_0165:
		throw new spr\u23EE(RecordTableEnumerator.b("㱇⭉⹋≍㕏", num), RecordTableEnumerator.b("\u0b47⽉⁋≍灏♑ⵓ♕㵗穙㽛㽝\u0e5f䉡\u0a63॥ᱧ䩩\u0e6b୭偯ᑱ\u1b73\u0375ᙷṹ剻", num));
	}

	// Token: 0x06003ECB RID: 16075 RVA: 0x00230448 File Offset: 0x0022F448
	private int ᜀ(XmlReader A_0, XlsWorksheet A_1, int A_2, int A_3, int A_4)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			int num2 = 7;
			for (;;)
			{
				int num3;
				int num4;
				int num5;
				XlsCellRecordCollection cellRecords;
				switch (num2)
				{
				case 0:
					if (num3 == 0)
					{
						num2 = 6;
						continue;
					}
					goto IL_00D3;
				case 1:
					goto IL_0289;
				case 2:
					goto IL_017F;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_010B;
					default:
						if (false)
						{
						}
						goto IL_017F;
					}
					break;
				case 4:
					goto IL_008C;
				case 5:
					goto IL_0223;
				case 6:
					num2 = 12;
					continue;
				case 8:
					num4++;
					num2 = 16;
					continue;
				case 9:
					return num3;
				case 10:
					goto IL_010B;
				case 11:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("琸帺似堾⑀ɂ♄㕆♈㡊㹌", num), RecordTableEnumerator.b("䰸䤺匼Ծ㉀⁂ⵄ≆⑈⩊㹌扎㱐㩒㙔╖㙘⡚㉜㥞ᕠ乢٤ࡦѨ兪ɬ८ᝰ\u1a72ᙴቶ䍸ࡺർൾ\ue480\ue282\ue184\uf486\ue188\uee8a\ue88cﮎ", num)))
					{
						num2 = 10;
						continue;
					}
					goto IL_01E5;
				case 12:
					if (num5 != 0)
					{
						num2 = 13;
						continue;
					}
					return num3;
				case 13:
					goto IL_00D3;
				case 14:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("琸帺似堾⑀\u0742⩄う❈", num), RecordTableEnumerator.b("䰸䤺匼Ծ㉀⁂ⵄ≆⑈⩊㹌扎㱐㩒㙔╖㙘⡚㉜㥞ᕠ乢٤ࡦѨ兪ɬ८ᝰ\u1a72ᙴቶ䍸ࡺർൾ\ue480\ue282\ue184\uf486\ue188\uee8a\ue88cﮎ", num)))
					{
						num2 = 17;
						continue;
					}
					goto IL_0289;
				case 15:
					cellRecords.Remove(A_2 + 1, A_3 + 1);
					num2 = 9;
					continue;
				case 16:
					goto IL_0223;
				case 17:
					num5 = XmlConvert.ToInt32(A_0.Value);
					num2 = 1;
					continue;
				case 18:
					goto IL_01E5;
				case 19:
				{
					if (num4 > A_2 + num5)
					{
						num2 = 15;
						continue;
					}
					int num6 = A_3;
					num2 = 2;
					continue;
				}
				case 20:
				{
					int num6;
					if (num6 > A_3 + num3)
					{
						num2 = 8;
						continue;
					}
					cellRecords.SetBlank(num4 + 1, num6 + 1, A_4);
					num6++;
					num2 = 3;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 4;
					continue;
				}
				num3 = 0;
				num5 = 0;
				num2 = 11;
				continue;
				IL_00D3:
				cellRecords = A_1.CellRecords;
				A_1.MergeCells.ᜀ(A_2, A_2 + num5, A_3, A_3 + num3, MergeOperationType.Leave);
				num4 = A_2;
				if (true)
				{
				}
				num2 = 5;
				continue;
				IL_010B:
				num3 = XmlConvert.ToInt32(A_0.Value);
				num2 = 18;
				continue;
				IL_017F:
				num2 = 20;
				continue;
				IL_01E5:
				num2 = 14;
				continue;
				IL_0223:
				num2 = 19;
				continue;
				IL_0289:
				num2 = 0;
			}
			IL_008C:
			throw new ArgumentNullException(RecordTableEnumerator.b("䬸帺尼嬾⑀ㅂ", num));
		}
		}
	}

	// Token: 0x06003ECC RID: 16076 RVA: 0x0023070C File Offset: 0x0022F70C
	private void ᜂ(XmlReader A_0, XlsWorkbook A_1)
	{
		int num = 17;
		int num2 = 14;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return;
			case 1:
				goto IL_0129;
			case 2:
				this.ᜁ(A_0, A_1);
				num2 = 6;
				continue;
			case 3:
				goto IL_007C;
			case 4:
				num2 = 12;
				continue;
			case 5:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 11;
					continue;
				}
				if (true)
				{
				}
				num2 = 13;
				continue;
			case 6:
				goto IL_00ED;
			case 7:
				goto IL_0129;
			case 8:
				if (A_1 == null)
				{
					num2 = 9;
					continue;
				}
				num2 = 10;
				continue;
			case 9:
				goto IL_00EB;
			case 10:
				if (A_0.IsEmptyElement)
				{
					num2 = 0;
					continue;
				}
				A_0.Read();
				num2 = 1;
				continue;
			case 11:
				return;
			case 12:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("㉆㭈╊睌㱎㉐㭒ご㩖㡘⡚灜㉞ࡠbᝤࡦ\u1a68Ѫ୬\u1b6e屰\u1072\u1a74\u1a76䍸ᑺ᭼\u197e\ue880\ue082\ue084붆愈ﮊﾌ\uea8e\uf090\uf792\ue694ﾖﲘﺚ\ue99c", num))
				{
					num2 = 2;
					continue;
				}
				goto IL_00ED;
			case 13:
				if (A_0.LocalName == RecordTableEnumerator.b("ᑆ㵈㉊⅌⩎", num))
				{
					num2 = 4;
					continue;
				}
				goto IL_00ED;
			}
			if (A_0 != null)
			{
				num2 = 8;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			default:
				if (false)
				{
				}
				num2 = 3;
				continue;
			}
			IL_00ED:
			A_0.Skip();
			num2 = 7;
			continue;
			IL_0129:
			num2 = 5;
		}
		IL_007C:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕆ⱈ⩊⥌⩎⍐", num));
		IL_00EB:
		throw new ArgumentNullException(RecordTableEnumerator.b("╆♈⑊♌", num));
	}

	// Token: 0x06003ECD RID: 16077 RVA: 0x002308E0 File Offset: 0x0022F8E0
	private void ᜁ(XmlReader A_0, XlsWorkbook A_1)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			int num2 = 47;
			string text;
			spr\u192F spr_u192F;
			string text3;
			sprᢖ sprᢖ;
			for (;;)
			{
				string text2;
				switch (num2)
				{
				case 0:
					if (text != RecordTableEnumerator.b("\u0742⁄ⅆ⡈㹊⅌㭎", num))
					{
						num2 = 21;
						continue;
					}
					goto IL_078B;
				case 1:
					text2 = A_0.Value;
					num2 = 34;
					continue;
				case 2:
					goto IL_0668;
				case 3:
					goto IL_0342;
				case 4:
					goto IL_0718;
				case 5:
					this.ᜄ(A_0, spr_u192F);
					num2 = 4;
					continue;
				case 6:
					goto IL_06A0;
				case 7:
					num2 = 10;
					continue;
				case 8:
					if (A_0.LocalName == RecordTableEnumerator.b("ፂ㝄⡆㵈⹊⹌㭎㡐㱒㭔", num))
					{
						num2 = 7;
						continue;
					}
					goto IL_01C4;
				case 9:
					if (true)
					{
					}
					if (A_0.NamespaceURI == RecordTableEnumerator.b("㙂㝄⥆獈㡊⹌❎㑐㹒㑔\u2456瑘㙚㑜㱞፠\u0c62ᙤࡦཨὪ䁬౮ṰṲ佴ᡶὸᵺᑼ᱾\ue480릂\uf684\uf786ﮈ\uee8a\uec8c\ueb8e\ue290ﮒ\uf094\uf296\ued98", num))
					{
						num2 = 54;
						continue;
					}
					goto IL_0750;
				case 10:
					if (A_0.NamespaceURI == RecordTableEnumerator.b("㙂㝄⥆獈㡊⹌❎㑐㹒㑔\u2456瑘㙚㑜㱞፠\u0c62ᙤࡦཨὪ䁬౮ṰṲ佴ᡶὸᵺᑼ᱾\ue480릂\uf684\uf786ﮈ\uee8a\uec8c\ueb8e\ue290ﮒ\uf094\uf296\ued98", num))
					{
						num2 = 51;
						continue;
					}
					goto IL_01C4;
				case 11:
					if (A_0.IsEmptyElement)
					{
						num2 = 33;
						continue;
					}
					A_0.Read();
					num2 = 16;
					continue;
				case 12:
					text3 = A_0.Value;
					num2 = 43;
					continue;
				case 13:
					num2 = 20;
					continue;
				case 14:
					spr_u192F.ᜀ(sprỶ.TXFType.XF_STYLE);
					goto IL_038B;
				case 15:
					goto IL_062D;
				case 16:
					if (text3 != null)
					{
						num2 = 45;
						continue;
					}
					goto IL_0231;
				case 17:
					num2 = 48;
					continue;
				case 18:
					num2 = 41;
					continue;
				case 19:
					goto IL_0231;
				case 20:
					if (A_0.NamespaceURI == RecordTableEnumerator.b("㙂㝄⥆獈㡊⹌❎㑐㹒㑔\u2456瑘㙚㑜㱞፠\u0c62ᙤࡦཨὪ䁬౮ṰṲ佴ᡶὸᵺᑼ᱾\ue480릂\uf684\uf786ﮈ\uee8a\uec8c\ueb8e\ue290ﮒ\uf094\uf296\ued98", num))
					{
						num2 = 28;
						continue;
					}
					goto IL_0668;
				case 21:
					goto IL_06FF;
				case 22:
					num2 = 0;
					continue;
				case 23:
					if (A_0.NamespaceURI == RecordTableEnumerator.b("㙂㝄⥆獈㡊⹌❎㑐㹒㑔\u2456瑘㙚㑜㱞፠\u0c62ᙤࡦཨὪ䁬౮ṰṲ佴ᡶὸᵺᑼ᱾\ue480릂\uf684\uf786ﮈ\uee8a\uec8c\ueb8e\ue290ﮒ\uf094\uf296\ued98", num))
					{
						num2 = 5;
						continue;
					}
					goto IL_0718;
				case 24:
					goto IL_0231;
				case 25:
					if (A_1 == null)
					{
						num2 = 36;
						continue;
					}
					sprᢖ = A_1.InnerExtFormats;
					text = null;
					text3 = null;
					text2 = null;
					num2 = 40;
					continue;
				case 26:
					if (text == RecordTableEnumerator.b("\u0742⁄ⅆ⡈㹊⅌㭎", num))
					{
						num2 = 14;
						continue;
					}
					goto IL_04A9;
				case 27:
					num2 = 23;
					continue;
				case 28:
					this.ᜆ(A_0, spr_u192F);
					num2 = 2;
					continue;
				case 29:
					if (A_0.LocalName == RecordTableEnumerator.b("ɂ⥄⹆⹈╊⁌⩎㽐❒", num))
					{
						num2 = 13;
						continue;
					}
					goto IL_0668;
				case 30:
					goto IL_011E;
				case 31:
					this.ᜅ(A_0, spr_u192F);
					num2 = 15;
					continue;
				case 32:
					goto IL_04A9;
				case 33:
					goto IL_04EC;
				case 34:
					goto IL_0180;
				case 35:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 22;
						continue;
					}
					num2 = 29;
					continue;
				case 36:
					goto IL_0628;
				case 37:
					text = A_0.Value;
					num2 = 3;
					continue;
				case 38:
					if (A_0.LocalName == RecordTableEnumerator.b("Ղ⩄⥆㵈", num))
					{
						num2 = 18;
						continue;
					}
					goto IL_062D;
				case 39:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("\u0d42⑄⩆ⱈ", num), RecordTableEnumerator.b("㙂㝄⥆獈㡊⹌❎㑐㹒㑔\u2456瑘㙚㑜㱞፠\u0c62ᙤࡦཨὪ䁬౮ṰṲ佴ᡶὸᵺᑼ᱾\ue480릂\uf684\uf786ﮈ\uee8a\uec8c\ueb8e\ue290ﮒ\uf094\uf296\ued98", num)))
					{
						num2 = 12;
						continue;
					}
					goto IL_04EE;
				case 40:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("\u0a42ń", num), RecordTableEnumerator.b("㙂㝄⥆獈㡊⹌❎㑐㹒㑔\u2456瑘㙚㑜㱞፠\u0c62ᙤࡦཨὪ䁬౮ṰṲ佴ᡶὸᵺᑼ᱾\ue480릂\uf684\uf786ﮈ\uee8a\uec8c\ueb8e\ue290ﮒ\uf094\uf296\ued98", num)))
					{
						num2 = 37;
						continue;
					}
					goto IL_0342;
				case 41:
					if (A_0.NamespaceURI == RecordTableEnumerator.b("㙂㝄⥆獈㡊⹌❎㑐㹒㑔\u2456瑘㙚㑜㱞፠\u0c62ᙤࡦཨὪ䁬౮ṰṲ佴ᡶὸᵺᑼ᱾\ue480릂\uf684\uf786ﮈ\uee8a\uec8c\ueb8e\ue290ﮒ\uf094\uf296\ued98", num))
					{
						num2 = 31;
						continue;
					}
					goto IL_062D;
				case 42:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("ፂ⑄㕆ⱈ╊㥌", num), RecordTableEnumerator.b("㙂㝄⥆獈㡊⹌❎㑐㹒㑔\u2456瑘㙚㑜㱞፠\u0c62ᙤࡦཨὪ䁬౮ṰṲ佴ᡶὸᵺᑼ᱾\ue480릂\uf684\uf786ﮈ\uee8a\uec8c\ueb8e\ue290ﮒ\uf094\uf296\ued98", num)))
					{
						num2 = 1;
						continue;
					}
					goto IL_0180;
				case 43:
					goto IL_04EE;
				case 44:
					if (A_0.LocalName == RecordTableEnumerator.b("\u0a42⭄㍆ⱈ㥊\u244c⁎⍐", num))
					{
						num2 = 27;
						continue;
					}
					goto IL_0718;
				case 45:
					spr_u192F.ᜈ(true);
					spr_u192F.ᜉ(true);
					spr_u192F.ᜍ(true);
					spr_u192F.ᜃ(true);
					spr_u192F.ᜋ(true);
					spr_u192F.ᜊ(true);
					num2 = 24;
					continue;
				case 46:
					if (A_0.LocalName == RecordTableEnumerator.b("\u0d42い⩆⭈⹊㽌\u094e㹐⅒㡔㙖ⵘ", num))
					{
						num2 = 55;
						continue;
					}
					goto IL_0750;
				case 48:
					if (A_0.NamespaceURI == RecordTableEnumerator.b("㙂㝄⥆獈㡊⹌❎㑐㹒㑔\u2456瑘㙚㑜㱞፠\u0c62ᙤࡦཨὪ䁬౮ṰṲ佴ᡶὸᵺᑼ᱾\ue480릂\uf684\uf786ﮈ\uee8a\uec8c\ueb8e\ue290ﮒ\uf094\uf296\ued98", num))
					{
						num2 = 53;
						continue;
					}
					goto IL_06A0;
				case 49:
					goto IL_0750;
				case 50:
					if (A_0.LocalName == RecordTableEnumerator.b("ł⩄㕆ⵈ⹊㽌㱎", num))
					{
						num2 = 17;
						continue;
					}
					goto IL_06A0;
				case 51:
					this.ᜂ(A_0, spr_u192F);
					num2 = 52;
					continue;
				case 52:
					goto IL_01C4;
				case 53:
					this.ᜁ(A_0, spr_u192F);
					num2 = 6;
					continue;
				case 54:
					this.ᜃ(A_0, spr_u192F);
					num2 = 49;
					continue;
				case 55:
					num2 = 9;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 30;
					continue;
				}
				num2 = 25;
				continue;
				IL_0180:
				num2 = 39;
				continue;
				IL_01C4:
				num2 = 50;
				continue;
				IL_0231:
				num2 = 35;
				continue;
				IL_0342:
				num2 = 42;
				continue;
				IL_038B:
				num2 = 32;
				continue;
				IL_04A9:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_038B;
				default:
					if (false)
					{
					}
					A_0.MoveToElement();
					num2 = 11;
					continue;
				}
				IL_04EE:
				spr_u192F = this.ᜀ(sprᢖ, text, text3, text2);
				num2 = 26;
				continue;
				IL_062D:
				num2 = 44;
				continue;
				IL_0668:
				num2 = 38;
				continue;
				IL_06A0:
				A_0.Skip();
				num2 = 19;
				continue;
				IL_0718:
				num2 = 46;
				continue;
				IL_0750:
				num2 = 8;
			}
			IL_011E:
			throw new ArgumentNullException(RecordTableEnumerator.b("ㅂ⁄♆ⵈ⹊㽌", num));
			IL_04EC:
			this.ᜀ(A_1, sprᢖ, spr_u192F, text, text3);
			return;
			IL_0628:
			throw new ArgumentNullException(RecordTableEnumerator.b("⅂⩄⡆≈", num));
			IL_06FF:
			this.ᜀ(A_1, sprᢖ, spr_u192F, text, text3);
			return;
			IL_078B:
			spr_u192F.ᜀ(sprỶ.TXFType.XF_CELL);
			return;
		}
		}
	}

	// Token: 0x06003ECE RID: 16078 RVA: 0x00231080 File Offset: 0x00230080
	private void ᜆ(XmlReader A_0, spr\u192F A_1)
	{
		int num = 8;
		int num2 = 7;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				A_1.ᜁ(XmlConvert.ToInt32(A_0.Value));
				num2 = 18;
				continue;
			case 1:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("氽⼿㙁╃㉅ⵇ", num), RecordTableEnumerator.b("䬽㈿ⱁ繃㕅⭇≉⥋⍍ㅏ⅑祓㭕ㅗ㥙⹛ㅝ\u135fൡɣብ䕧३\u036b\u036d䩯ᵱታၵᅷ\u1979\u197b䑽\uf37f\uf281\uf683\ue385\ue987\uee89ﾋ\ue68d\uf58f\uf791\ue093", num)))
				{
					num2 = 22;
					continue;
				}
				goto IL_02E0;
			case 2:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("洽⠿ぁⵃ⡅⍇ṉ⍋ࡍ㥏♑", num), RecordTableEnumerator.b("䬽㈿ⱁ繃㕅⭇≉⥋⍍ㅏ⅑祓㭕ㅗ㥙⹛ㅝ\u135fൡɣብ䕧३\u036b\u036d䩯ᵱታၵᅷ\u1979\u197b䑽\uf37f\uf281\uf683\ue385\ue987\uee89ﾋ\ue68d\uf58f\uf791\ue093", num)))
				{
					num2 = 10;
					continue;
				}
				goto IL_00C6;
			case 3:
				A_1.ᜅ(255);
				num2 = 27;
				continue;
			case 4:
				if (A_0.AttributeCount == 0)
				{
					num2 = 34;
					continue;
				}
				num2 = 1;
				continue;
			case 5:
				return;
			case 6:
				goto IL_04E4;
			case 8:
				A_1.ᜈ(false);
				num2 = 30;
				continue;
			case 9:
				if (XmlConvert.ToBoolean(A_0.Value))
				{
					num2 = 3;
					continue;
				}
				goto IL_035A;
			case 10:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01A2;
				default:
					if (false)
					{
					}
					A_1.ᜇ(XmlConvert.ToBoolean(A_0.Value));
					num2 = 20;
					continue;
				}
				break;
			case 11:
				num2 = 9;
				continue;
			case 12:
				goto IL_02E0;
			case 13:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("瘽⼿ぁⵃ㱅❇⑉㡋⽍㱏", num), RecordTableEnumerator.b("䬽㈿ⱁ繃㕅⭇≉⥋⍍ㅏ⅑祓㭕ㅗ㥙⹛ㅝ\u135fൡɣብ䕧३\u036b\u036d䩯ᵱታၵᅷ\u1979\u197b䑽\uf37f\uf281\uf683\ue385\ue987\uee89ﾋ\ue68d\uf58f\uf791\ue093", num)))
				{
					num2 = 21;
					continue;
				}
				goto IL_0287;
			case 14:
				A_1.ᜅ(XmlConvert.ToBoolean(A_0.Value));
				num2 = 23;
				continue;
			case 15:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("眽⸿♁⅃⡅㱇", num), RecordTableEnumerator.b("䬽㈿ⱁ繃㕅⭇≉⥋⍍ㅏ⅑祓㭕ㅗ㥙⹛ㅝ\u135fൡɣብ䕧३\u036b\u036d䩯ᵱታၵᅷ\u1979\u197b䑽\uf37f\uf281\uf683\ue385\ue987\uee89ﾋ\ue68d\uf58f\uf791\ue093", num)))
				{
					num2 = 0;
					continue;
				}
				goto IL_0108;
			case 16:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("栽┿ぁぃ⽅⭇⭉⁋ᩍ㕏⩑⁓", num), RecordTableEnumerator.b("䬽㈿ⱁ繃㕅⭇≉⥋⍍ㅏ⅑祓㭕ㅗ㥙⹛ㅝ\u135fൡɣብ䕧३\u036b\u036d䩯ᵱታၵᅷ\u1979\u197b䑽\uf37f\uf281\uf683\ue385\ue987\uee89ﾋ\ue68d\uf58f\uf791\ue093", num)))
				{
					num2 = 11;
					continue;
				}
				goto IL_035A;
			case 17:
				if (true)
				{
				}
				goto IL_049B;
			case 18:
				goto IL_0108;
			case 19:
				goto IL_00C1;
			case 20:
				goto IL_00C6;
			case 21:
				A_1.ᜀ(spr\u247E.\u171C[A_0.Value]);
				goto IL_01A2;
			case 22:
			{
				double num3 = 0.0;
				double.TryParse(A_0.Value, out num3);
				num2 = 32;
				continue;
			}
			case 23:
				goto IL_03D2;
			case 24:
				goto IL_0287;
			case 25:
				if (A_1.\u171E() == sprỶ.TXFType.XF_CELL)
				{
					num2 = 8;
					continue;
				}
				return;
			case 26:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("栽┿ぁぃ⽅⭇⭉⁋", num), RecordTableEnumerator.b("䬽㈿ⱁ繃㕅⭇≉⥋⍍ㅏ⅑祓㭕ㅗ㥙⹛ㅝ\u135fൡɣብ䕧३\u036b\u036d䩯ᵱታၵᅷ\u1979\u197b䑽\uf37f\uf281\uf683\ue385\ue987\uee89ﾋ\ue68d\uf58f\uf791\ue093", num)))
				{
					num2 = 33;
					continue;
				}
				goto IL_049B;
			case 27:
				goto IL_035A;
			case 28:
				goto IL_0414;
			case 29:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("氽┿⍁⁃⽅♇ⵉ\u034b㱍㑏㝑♓", num), RecordTableEnumerator.b("䬽㈿ⱁ繃㕅⭇≉⥋⍍ㅏ⅑祓㭕ㅗ㥙⹛ㅝ\u135fൡɣብ䕧३\u036b\u036d䩯ᵱታၵᅷ\u1979\u197b䑽\uf37f\uf281\uf683\ue385\ue987\uee89ﾋ\ue68d\uf58f\uf791\ue093", num)))
				{
					num2 = 31;
					continue;
				}
				goto IL_0414;
			case 30:
				goto IL_02DB;
			case 31:
				A_1.ᜀ((ReadingOrderType)Enum.Parse(typeof(ReadingOrderType), A_0.Value, true));
				num2 = 28;
				continue;
			case 32:
			{
				double num3;
				A_1.ᜅ((num3 < 0.0) ? ((int)(90.0 - num3)) : ((int)num3));
				num2 = 12;
				continue;
			}
			case 33:
				A_1.ᜀ(spr\u247E.\u171D[A_0.Value]);
				num2 = 17;
				continue;
			case 34:
				num2 = 5;
				continue;
			case 35:
				if (A_1 == null)
				{
					num2 = 6;
					continue;
				}
				num2 = 4;
				continue;
			case 36:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("椽㈿⍁㑃ቅⵇ㉉㡋", num), RecordTableEnumerator.b("䬽㈿ⱁ繃㕅⭇≉⥋⍍ㅏ⅑祓㭕ㅗ㥙⹛ㅝ\u135fൡɣብ䕧३\u036b\u036d䩯ᵱታၵᅷ\u1979\u197b䑽\uf37f\uf281\uf683\ue385\ue987\uee89ﾋ\ue68d\uf58f\uf791\ue093", num)))
				{
					num2 = 14;
					continue;
				}
				goto IL_03D2;
			}
			if (A_0 == null)
			{
				num2 = 19;
				continue;
			}
			num2 = 35;
			continue;
			IL_00C6:
			num2 = 16;
			continue;
			IL_0108:
			num2 = 29;
			continue;
			IL_01A2:
			num2 = 24;
			continue;
			IL_0287:
			num2 = 26;
			continue;
			IL_02E0:
			num2 = 36;
			continue;
			IL_035A:
			num2 = 13;
			continue;
			IL_03D2:
			num2 = 15;
			continue;
			IL_0414:
			num2 = 2;
			continue;
			IL_049B:
			A_0.MoveToElement();
			num2 = 25;
		}
		IL_00C1:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰽┿⍁⁃⍅㩇", num));
		IL_02DB:
		return;
		IL_04E4:
		throw new ArgumentNullException(RecordTableEnumerator.b("堽⼿ぁ⥃❅㱇", num));
	}

	// Token: 0x06003ECF RID: 16079 RVA: 0x002315D0 File Offset: 0x002305D0
	private void ᜅ(XmlReader A_0, spr\u192F A_1)
	{
		int num = 2;
		int num2 = 39;
		for (;;)
		{
			IFont font;
			switch (num2)
			{
			case 0:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("笷唹倻儽㈿", num), RecordTableEnumerator.b("䴷䠹刻н㌿⅁ⱃ⍅╇⭉㽋捍㵏㭑㝓\u2455㝗⥙㍛㡝ᑟ佡ݣ॥է偩\u036b\u086dᙯ\u1b71\u1773፵䉷ॹ౻౽\ue57f\ue381\ue083\uf585\ue087\uef89\ue98b揄", num)))
				{
					num2 = 41;
					continue;
				}
				goto IL_03AA;
			case 1:
				goto IL_03AA;
			case 2:
				if (A_0.AttributeCount == 0)
				{
					num2 = 25;
					continue;
				}
				font = new XlsFont(base.ReservedHandle, A_1.ᜎ().InnerFonts);
				num2 = 29;
				continue;
			case 3:
				if (A_1.ᜠ() == 0)
				{
					num2 = 4;
					continue;
				}
				font = A_1.ᜎ().InnerFonts.Add(font);
				A_1.ᜂ(((IInternalFont)font).Index);
				num2 = 31;
				continue;
			case 4:
			{
				XlsFont xlsFont = (XlsFont)font;
				xlsFont.CopyTo((XlsFont)A_1.ᜎ().InnerFonts[0]);
				A_1.ᜂ(((IInternalFont)A_1.ᜎ().InnerFonts[0]).Index);
				num2 = 21;
				continue;
			}
			case 5:
				goto IL_05A4;
			case 6:
				goto IL_02F5;
			case 7:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("欷丹主圽⬿❁၃⹅㩇╉㥋⥍㡏", num), RecordTableEnumerator.b("䴷䠹刻н㌿⅁ⱃ⍅╇⭉㽋捍㵏㭑㝓\u2455㝗⥙㍛㡝ᑟ佡ݣ॥է偩\u036b\u086dᙯ\u1b71\u1773፵䉷ॹ౻౽\ue57f\ue381\ue083\uf585\ue087\uef89\ue98b揄", num)))
				{
					num2 = 23;
					continue;
				}
				goto IL_05A4;
			case 8:
				goto IL_03B5;
			case 9:
				A_1.ᜉ(false);
				num2 = 6;
				continue;
			case 10:
				font.Size = (double)((int)XmlConvert.ToDouble(A_0.Value));
				num2 = 16;
				continue;
			case 11:
				goto IL_03EC;
			case 12:
				font.Underline = (FontUnderlineType)Enum.Parse(typeof(FontUnderlineType), A_0.Value, true);
				num2 = 13;
				continue;
			case 13:
				goto IL_04DB;
			case 14:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_03B5;
				default:
					goto IL_0622;
				}
				break;
			case 15:
				font.FontName = A_0.Value;
				num2 = 24;
				continue;
			case 16:
				goto IL_018E;
			case 17:
				goto IL_062D;
			case 18:
				goto IL_02FA;
			case 19:
				((XlsFont)font).MacOSShadow = XmlConvert.ToBoolean(A_0.Value);
				num2 = 17;
				continue;
			case 20:
				font = this.ᜀ(font, A_0.Value);
				num2 = 11;
				continue;
			case 21:
				goto IL_066F;
			case 22:
				font.IsBold = XmlConvert.ToBoolean(A_0.Value);
				num2 = 33;
				continue;
			case 23:
				font.IsStrikethrough = XmlConvert.ToBoolean(A_0.Value);
				num2 = 5;
				continue;
			case 24:
				goto IL_02FA;
			case 25:
				return;
			case 26:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("欷匹䘻嬽", num), RecordTableEnumerator.b("䴷䠹刻н㌿⅁ⱃ⍅╇⭉㽋捍㵏㭑㝓\u2455㝗⥙㍛㡝ᑟ佡ݣ॥է偩\u036b\u086dᙯ\u1b71\u1773፵䉷ॹ౻౽\ue57f\ue381\ue083\uf585\ue087\uef89\ue98b揄", num)))
				{
					num2 = 10;
					continue;
				}
				goto IL_018E;
			case 27:
				if (A_1.\u171E() == sprỶ.TXFType.XF_CELL)
				{
					num2 = 9;
					continue;
				}
				return;
			case 28:
				((XlsFont)font).MacOSOutlineFont = XmlConvert.ToBoolean(A_0.Value);
				num2 = 36;
				continue;
			case 29:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("稷唹倻娽", num), RecordTableEnumerator.b("䴷䠹刻н㌿⅁ⱃ⍅╇⭉㽋捍㵏㭑㝓\u2455㝗⥙㍛㡝ᑟ佡ݣ॥է偩\u036b\u086dᙯ\u1b71\u1773፵䉷ॹ౻౽\ue57f\ue381\ue083\uf585\ue087\uef89\ue98b揄", num)))
				{
					num2 = 22;
					continue;
				}
				goto IL_024D;
			case 30:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("眷伹䠻刽⤿ⱁ⅃", num), RecordTableEnumerator.b("䴷䠹刻н㌿⅁ⱃ⍅╇⭉㽋捍㵏㭑㝓\u2455㝗⥙㍛㡝ᑟ佡ݣ॥է偩\u036b\u086dᙯ\u1b71\u1773፵䉷ॹ౻౽\ue57f\ue381\ue083\uf585\ue087\uef89\ue98b揄", num)))
				{
					num2 = 28;
					continue;
				}
				goto IL_0203;
			case 31:
				goto IL_066F;
			case 32:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("洷吹堻嬽㈿⹁ⵃ⡅ⵇ", num), RecordTableEnumerator.b("䴷䠹刻н㌿⅁ⱃ⍅╇⭉㽋捍㵏㭑㝓\u2455㝗⥙㍛㡝ᑟ佡ݣ॥է偩\u036b\u086dᙯ\u1b71\u1773፵䉷ॹ౻౽\ue57f\ue381\ue083\uf585\ue087\uef89\ue98b揄", num)))
				{
					num2 = 12;
					continue;
				}
				goto IL_04DB;
			case 33:
				goto IL_024D;
			case 34:
				goto IL_00DD;
			case 35:
				if (A_1 == null)
				{
					num2 = 14;
					continue;
				}
				num2 = 2;
				continue;
			case 36:
				goto IL_0203;
			case 37:
				goto IL_053F;
			case 38:
				font.IsItalic = XmlConvert.ToBoolean(A_0.Value);
				num2 = 37;
				continue;
			case 40:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("欷刹崻娽⼿㕁", num), RecordTableEnumerator.b("䴷䠹刻н㌿⅁ⱃ⍅╇⭉㽋捍㵏㭑㝓\u2455㝗⥙㍛㡝ᑟ佡ݣ॥է偩\u036b\u086dᙯ\u1b71\u1773፵䉷ॹ౻౽\ue57f\ue381\ue083\uf585\ue087\uef89\ue98b揄", num)))
				{
					if (true)
					{
					}
					num2 = 19;
					continue;
				}
				goto IL_062D;
			case 41:
				font.Color = this.ᜀ(A_0.Value);
				num2 = 1;
				continue;
			case 42:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("渷弹主䨽⤿⅁╃⩅\u0947♉╋⥍㹏", num), RecordTableEnumerator.b("䴷䠹刻н㌿⅁ⱃ⍅╇⭉㽋捍㵏㭑㝓\u2455㝗⥙㍛㡝ᑟ佡ݣ॥է偩\u036b\u086dᙯ\u1b71\u1773፵䉷ॹ౻౽\ue57f\ue381\ue083\uf585\ue087\uef89\ue98b揄", num)))
				{
					num2 = 20;
					continue;
				}
				goto IL_03EC;
			case 43:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("焷丹崻刽⤿⅁", num), RecordTableEnumerator.b("䴷䠹刻н㌿⅁ⱃ⍅╇⭉㽋捍㵏㭑㝓\u2455㝗⥙㍛㡝ᑟ佡ݣ॥է偩\u036b\u086dᙯ\u1b71\u1773፵䉷ॹ౻౽\ue57f\ue381\ue083\uf585\ue087\uef89\ue98b揄", num)))
				{
					num2 = 38;
					continue;
				}
				goto IL_053F;
			}
			if (A_0 == null)
			{
				num2 = 34;
				continue;
			}
			num2 = 35;
			continue;
			IL_018E:
			num2 = 7;
			continue;
			IL_0203:
			num2 = 40;
			continue;
			IL_024D:
			num2 = 0;
			continue;
			IL_02FA:
			num2 = 43;
			continue;
			IL_03AA:
			num2 = 8;
			continue;
			IL_03B5:
			if (A_0.MoveToAttribute(RecordTableEnumerator.b("縷唹刻䨽฿⍁⥃⍅", num), RecordTableEnumerator.b("䴷䠹刻н㌿⅁ⱃ⍅╇⭉㽋捍㵏㭑㝓\u2455㝗⥙㍛㡝ᑟ佡ݣ॥է偩\u036b\u086dᙯ\u1b71\u1773፵䉷ॹ౻౽\ue57f\ue381\ue083\uf585\ue087\uef89\ue98b揄", num)))
			{
				num2 = 15;
				continue;
			}
			font.FontName = RecordTableEnumerator.b("礷䠹唻弽ⰿ", num);
			num2 = 18;
			continue;
			IL_03EC:
			num2 = 3;
			continue;
			IL_04DB:
			num2 = 42;
			continue;
			IL_053F:
			num2 = 30;
			continue;
			IL_05A4:
			num2 = 32;
			continue;
			IL_062D:
			num2 = 26;
			continue;
			IL_066F:
			A_0.MoveToElement();
			num2 = 27;
		}
		IL_00DD:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨷弹崻娽┿ぁ", num));
		IL_02F5:
		return;
		IL_0622:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("帷唹主匽ℿ㙁", num));
	}

	// Token: 0x06003ED0 RID: 16080 RVA: 0x00231C78 File Offset: 0x00230C78
	private void ᜄ(XmlReader A_0, spr\u192F A_1)
	{
		int num = 13;
		int num2 = 7;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_006F;
			case 1:
				if (A_0.AttributeCount == 0)
				{
					num2 = 15;
					continue;
				}
				num2 = 8;
				continue;
			case 2:
				A_1.ᜃ(this.ᜀ(A_0.Value));
				num2 = 12;
				continue;
			case 3:
				A_1.ᜍ(false);
				num2 = 10;
				continue;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0067;
				default:
					if (false)
					{
					}
					if (A_1.\u171E() == sprỶ.TXFType.XF_CELL)
					{
						num2 = 3;
						continue;
					}
					return;
				}
				break;
			case 5:
				goto IL_015A;
			case 6:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("ፂ⑄㍆㵈⹊㽌ⅎ", num), RecordTableEnumerator.b("㙂㝄⥆獈㡊⹌❎㑐㹒㑔\u2456瑘㙚㑜㱞፠\u0c62ᙤࡦཨὪ䁬౮ṰṲ佴ᡶὸᵺᑼ᱾\ue480릂\uf684\uf786ﮈ\uee8a\uec8c\ueb8e\ue290ﮒ\uf094\uf296\ued98", num)))
				{
					num2 = 13;
					continue;
				}
				goto IL_00E6;
			case 8:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("B⩄⭆♈㥊", num), RecordTableEnumerator.b("㙂㝄⥆獈㡊⹌❎㑐㹒㑔\u2456瑘㙚㑜㱞፠\u0c62ᙤࡦཨὪ䁬౮ṰṲ佴ᡶὸᵺᑼ᱾\ue480릂\uf684\uf786ﮈ\uee8a\uec8c\ueb8e\ue290ﮒ\uf094\uf296\ued98", num)))
				{
					num2 = 2;
					continue;
				}
				goto IL_021D;
			case 9:
				goto IL_00E6;
			case 10:
				goto IL_0193;
			case 11:
				if (A_1 == null)
				{
					num2 = 5;
					continue;
				}
				num2 = 1;
				continue;
			case 12:
				goto IL_021D;
			case 13:
				A_1.ᜀ((ExcelPatternType)Array.IndexOf<string>(sprỉ.\u17F0, A_0.Value));
				num2 = 9;
				continue;
			case 14:
				A_1.ᜂ(this.ᜀ(A_0.Value));
				num2 = 17;
				continue;
			case 15:
				return;
			case 16:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("ፂ⑄㍆㵈⹊㽌ⅎቐ㱒㥔㡖⭘", num), RecordTableEnumerator.b("㙂㝄⥆獈㡊⹌❎㑐㹒㑔\u2456瑘㙚㑜㱞፠\u0c62ᙤࡦཨὪ䁬౮ṰṲ佴ᡶὸᵺᑼ᱾\ue480릂\uf684\uf786ﮈ\uee8a\uec8c\ueb8e\ue290ﮒ\uf094\uf296\ued98", num)))
				{
					num2 = 14;
					continue;
				}
				goto IL_0074;
			case 17:
				goto IL_0074;
			}
			goto IL_0061;
			IL_0067:
			num2 = 0;
			continue;
			IL_0061:
			if (A_0 == null)
			{
				goto IL_0067;
			}
			num2 = 11;
			continue;
			IL_0074:
			num2 = 6;
			continue;
			IL_00E6:
			A_0.MoveToElement();
			if (true)
			{
			}
			num2 = 4;
			continue;
			IL_021D:
			num2 = 16;
		}
		IL_006F:
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅂ⁄♆ⵈ⹊㽌", num));
		IL_015A:
		throw new ArgumentNullException(RecordTableEnumerator.b("╂⩄㕆⑈⩊㥌", num));
		IL_0193:;
	}

	// Token: 0x06003ED1 RID: 16081 RVA: 0x00231EFC File Offset: 0x00230EFC
	private void ᜃ(XmlReader A_0, spr\u192F A_1)
	{
		int num = 14;
		int num2 = 4;
		for (;;)
		{
			string text;
			switch (num2)
			{
			case 0:
				goto IL_0060;
			case 1:
				goto IL_013D;
			case 2:
				if (A_1 == null)
				{
					num2 = 10;
					continue;
				}
				A_1.ᜁ(RecordTableEnumerator.b("\u0343⍅♇⽉㹋⽍㱏", num));
				num2 = 9;
				continue;
			case 3:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("Ƀ⥅㩇❉ⵋ㩍", num), RecordTableEnumerator.b("ㅃ㑅♇灉㽋ⵍ㡏㝑㥓㝕⭗睙ㅛ㝝\u035fၡ\u0b63ᕥݧ౩ᡫ䍭፯ᵱᥳ䱵\u1777ᱹ\u1a7b\u177d\ue37f\ue781뺃\uf585\uf887\uf889\ue98b\uef8d\uf48f\ue191ﲓ\uf395ﶗ\uee99", num)))
				{
					num2 = 7;
					continue;
				}
				goto IL_00D8;
			case 5:
				if (spr\u247E.\u171E.ContainsKey(text))
				{
					num2 = 11;
					continue;
				}
				goto IL_0117;
			case 6:
				if (true)
				{
				}
				goto IL_012B;
			case 7:
				text = A_0.Value;
				num2 = 5;
				continue;
			case 8:
				goto IL_00D8;
			case 9:
				if (A_0.AttributeCount != 0)
				{
					num2 = 3;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_012B;
				default:
					if (false)
					{
					}
					num2 = 14;
					continue;
				}
				break;
			case 10:
				goto IL_00D6;
			case 11:
				text = spr\u247E.\u171E[text];
				num2 = 12;
				continue;
			case 12:
				goto IL_0117;
			case 13:
				if (A_1.\u171E() == sprỶ.TXFType.XF_CELL)
				{
					num2 = 6;
					continue;
				}
				goto IL_01E6;
			case 14:
				return;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			num2 = 2;
			continue;
			IL_00D8:
			num2 = 13;
			continue;
			IL_0117:
			A_1.ᜁ(text);
			num2 = 8;
			continue;
			IL_012B:
			A_1.ᜃ(false);
			num2 = 1;
		}
		IL_0060:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙃⍅⥇⹉⥋㱍", num));
		IL_00D6:
		throw new ArgumentNullException(RecordTableEnumerator.b("≃⥅㩇❉ⵋ㩍", num));
		IL_013D:
		IL_01E6:
		A_0.MoveToElement();
	}

	// Token: 0x06003ED2 RID: 16082 RVA: 0x002320F8 File Offset: 0x002310F8
	private void ᜂ(XmlReader A_0, spr\u192F A_1)
	{
		int num = 14;
		int num2 = 7;
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				if (A_1 == null)
				{
					num2 = 13;
					continue;
				}
				num2 = 9;
				continue;
			case 1:
				goto IL_006B;
			case 2:
				A_1.ᜁ(XmlConvert.ToBoolean(A_0.Value));
				num2 = 4;
				continue;
			case 3:
				goto IL_0188;
			case 4:
				goto IL_0070;
			case 5:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("ᑃ㑅❇㹉⥋ⵍ\u244f㝑こ", num), RecordTableEnumerator.b("ㅃ㑅♇灉㽋ⵍ㡏㝑㥓㝕⭗睙ㅛ㝝\u035fၡ\u0b63ᕥݧ౩ᡫ䍭፯ᵱᥳ䱵\u1777ᱹ\u1a7b\u177d\ue37f\ue781뺃\uf585\uf887\uf889\ue98b\uef8d\uf48f\ue191ﲓ\uf395ﶗ\uee99", num)))
				{
					num2 = 2;
					continue;
				}
				goto IL_0070;
			case 6:
				goto IL_0110;
			case 8:
				return;
			case 9:
				if (A_0.AttributeCount != 0)
				{
					A_1.ᜋ(true);
					num2 = 5;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_014E;
				default:
					if (false)
					{
					}
					num2 = 8;
					continue;
				}
				break;
			case 10:
				if (A_1.\u171E() == sprỶ.TXFType.XF_CELL)
				{
					num2 = 12;
					continue;
				}
				return;
			case 11:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("\u0c43⽅ⱇ⽉\u0a4b⅍≏㽑⅓㩕㥗", num), RecordTableEnumerator.b("ㅃ㑅♇灉㽋ⵍ㡏㝑㥓㝕⭗睙ㅛ㝝\u035fၡ\u0b63ᕥݧ౩ᡫ䍭፯ᵱᥳ䱵\u1777ᱹ\u1a7b\u177d\ue37f\ue781뺃\ue385\uf087\ue989\ue98b\ue28d", num)))
				{
					num2 = 14;
					continue;
				}
				goto IL_0110;
			case 12:
				A_1.ᜋ(false);
				num2 = 3;
				continue;
			case 13:
				goto IL_010E;
			case 14:
				goto IL_014E;
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			num2 = 0;
			continue;
			IL_0070:
			num2 = 11;
			continue;
			IL_0110:
			A_0.MoveToElement();
			num2 = 10;
			continue;
			IL_014E:
			A_1.ᜆ(XmlConvert.ToBoolean(A_0.Value));
			num2 = 6;
		}
		IL_006B:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙃⍅⥇⹉⥋㱍", num));
		IL_010E:
		throw new ArgumentNullException(RecordTableEnumerator.b("≃⥅㩇❉ⵋ㩍", num));
		IL_0188:;
	}

	// Token: 0x06003ED3 RID: 16083 RVA: 0x00232304 File Offset: 0x00231304
	private void ᜁ(XmlReader A_0, spr\u192F A_1)
	{
		int num = 10;
		int num2 = 11;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_010A;
			case 1:
				return;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0124;
				default:
					if (false)
					{
					}
					if (A_0.NamespaceURI == RecordTableEnumerator.b("㔿ぁ⩃籅㭇⥉\u244b⭍㵏㍑❓筕㕗㍙㽛ⱝཟᅡ\u0b63eᱧ䝩ཫŭᵯ䡱\u1b73ၵṷ፹ύ᭽멿\uf181\uf483\uf485\ued87\ueb89\ue88bﶍ\uf88f\uf791\uf193\ue295", num))
					{
						num2 = 13;
						continue;
					}
					goto IL_0074;
				}
				break;
			case 3:
				goto IL_0136;
			case 4:
				if (A_0.LocalName == RecordTableEnumerator.b("ȿⵁ㙃≅ⵇ㡉", num))
				{
					num2 = 16;
					continue;
				}
				goto IL_0074;
			case 5:
				num2 = 9;
				continue;
			case 6:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 5;
					continue;
				}
				num2 = 4;
				continue;
			case 7:
				goto IL_0172;
			case 8:
				goto IL_0074;
			case 9:
				if (A_1.\u171E() == sprỶ.TXFType.XF_CELL)
				{
					num2 = 17;
					continue;
				}
				return;
			case 10:
				goto IL_006F;
			case 12:
				goto IL_0172;
			case 13:
				this.ᜀ(A_0, A_1);
				num2 = 8;
				continue;
			case 14:
				if (A_0.IsEmptyElement)
				{
					num2 = 1;
					continue;
				}
				A_0.Read();
				num2 = 7;
				continue;
			case 15:
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 14;
				continue;
			case 16:
				if (true)
				{
				}
				num2 = 2;
				continue;
			case 17:
				goto IL_0124;
			}
			if (A_0 == null)
			{
				num2 = 10;
				continue;
			}
			num2 = 15;
			continue;
			IL_0074:
			A_0.Skip();
			num2 = 12;
			continue;
			IL_0124:
			A_1.ᜊ(false);
			num2 = 3;
			continue;
			IL_0172:
			num2 = 6;
		}
		IL_006F:
		throw new ArgumentNullException(RecordTableEnumerator.b("㈿❁╃≅ⵇ㡉", num));
		IL_010A:
		throw new ArgumentNullException(RecordTableEnumerator.b("☿ⵁ㙃⭅⥇㹉", num));
		IL_0136:;
	}

	// Token: 0x06003ED4 RID: 16084 RVA: 0x00232528 File Offset: 0x00231528
	private void ᜀ(XmlReader A_0, spr\u192F A_1)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			int num2 = 7;
			IBorder border;
			string text;
			string text2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					border.Color = this.ᜀ(A_0.Value);
					num2 = 5;
					continue;
				case 1:
					goto IL_0074;
				case 2:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("焼嘾⽀♂ᙄ㍆え❊⡌", num), RecordTableEnumerator.b("䠼䴾⽀祂㙄⑆ⅈ⹊⁌⹎≐繒㡔㹖㩘⥚㉜ⱞ\u0e60բᅤ䩦੨Ѫl啮Ṱᕲ፴Ṷ\u1a78Ṻ䝼౾\uf180\uf182\ue084\ue686\ued88\uf88a\ue58c\uea8e\uf490\ue792", num)))
					{
						num2 = 6;
						continue;
					}
					goto IL_0192;
				case 3:
					return;
				case 4:
					goto IL_018D;
				case 5:
					goto IL_0079;
				case 6:
					goto IL_01E7;
				case 8:
					if (A_1 == null)
					{
						num2 = 4;
						continue;
					}
					num2 = 10;
					continue;
				case 9:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("縼倾ⵀⱂ㝄", num), RecordTableEnumerator.b("䠼䴾⽀祂㙄⑆ⅈ⹊⁌⹎≐繒㡔㹖㩘⥚㉜ⱞ\u0e60բᅤ䩦੨Ѫl啮Ṱᕲ፴Ṷ\u1a78Ṻ䝼౾\uf180\uf182\ue084\ue686\ued88\uf88a\ue58c\uea8e\uf490\ue792", num)))
					{
						num2 = 0;
						continue;
					}
					goto IL_0079;
				case 10:
					if (A_0.AttributeCount != 0)
					{
						A_1.ᜊ(true);
						A_0.MoveToAttribute(RecordTableEnumerator.b("洼倾㉀⩂ㅄ⹆♈╊", num), RecordTableEnumerator.b("䠼䴾⽀祂㙄⑆ⅈ⹊⁌⹎≐繒㡔㹖㩘⥚㉜ⱞ\u0e60բᅤ䩦੨Ѫl啮Ṱᕲ፴Ṷ\u1a78Ṻ䝼౾\uf180\uf182\ue084\ue686\ued88\uf88a\ue58c\uea8e\uf490\ue792", num));
						string value = A_0.Value;
						text = RecordTableEnumerator.b("猼倾⽀♂", num);
						text2 = RecordTableEnumerator.b("\u0d3c", num);
						int num3 = Array.IndexOf<string>(sprỉ.\u17EB, value);
						border = A_1.ᜪ()[(BordersLineType)num3];
						num2 = 9;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01E7;
					default:
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				case 11:
					goto IL_0192;
				case 12:
					goto IL_0219;
				case 13:
					text2 = A_0.Value;
					num2 = 12;
					continue;
				case 14:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("樼娾⡀⑂ⵄ㍆", num), RecordTableEnumerator.b("䠼䴾⽀祂㙄⑆ⅈ⹊⁌⹎≐繒㡔㹖㩘⥚㉜ⱞ\u0e60բᅤ䩦੨Ѫl啮Ṱᕲ፴Ṷ\u1a78Ṻ䝼౾\uf180\uf182\ue084\ue686\ued88\uf88a\ue58c\uea8e\uf490\ue792", num)))
					{
						num2 = 13;
						continue;
					}
					goto IL_0295;
				}
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				num2 = 8;
				continue;
				IL_0079:
				num2 = 2;
				continue;
				IL_0192:
				num2 = 14;
				continue;
				IL_01E7:
				text = A_0.Value;
				num2 = 11;
			}
			IL_0074:
			throw new ArgumentNullException(RecordTableEnumerator.b("似娾\u2040❂⁄㕆", num));
			IL_018D:
			throw new ArgumentNullException(RecordTableEnumerator.b("嬼倾㍀⹂⑄㍆", num));
			IL_0219:
			IL_0295:
			border.LineStyle = this.ᜀ(text, text2);
			A_0.MoveToElement();
			return;
		}
		}
	}

	// Token: 0x06003ED5 RID: 16085 RVA: 0x002327E0 File Offset: 0x002317E0
	private void ᜉ(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			int num2 = 13;
			for (;;)
			{
				Stack<KeyValuePair<string, List<object>>> stack;
				KeyValuePair<string, List<object>> keyValuePair;
				KeyValuePair<string, List<object>> keyValuePair3;
				switch (num2)
				{
				case 0:
					if (A_0.NodeType == XmlNodeType.Text)
					{
						num2 = 11;
						continue;
					}
					num2 = 15;
					continue;
				case 1:
					if (A_0.NodeType != XmlNodeType.Element)
					{
						num2 = 2;
						continue;
					}
					num2 = 19;
					continue;
				case 2:
					goto IL_0FB0;
				case 3:
					return;
				case 4:
					stack.Pop();
					num2 = 23;
					continue;
				case 5:
					num2 = 10;
					continue;
				case 6:
					if (true)
					{
					}
					stack.Push(keyValuePair);
					num2 = 20;
					continue;
				case 7:
					goto IL_10D3;
				case 8:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 6;
						continue;
					}
					goto IL_00F6;
				case 9:
					if (!A_0.Read())
					{
						num2 = 22;
						continue;
					}
					num2 = 17;
					continue;
				case 10:
					if (!(A_0.NamespaceURI == RecordTableEnumerator.b("㑀ㅂ⭄絆㩈⡊╌⩎㱐㉒♔穖㑘㉚㹜ⵞ\u0e60\u1062\u0a64Ŧᵨ䙪\u0e6cnᱰ䥲\u1a74ᅶὸቺṼ\u1a7e뮀\ue682ﶄ\ue486\uec88\ue78a", num)))
					{
						num2 = 7;
						continue;
					}
					goto IL_1129;
				case 11:
					goto IL_1129;
				case 12:
					if (A_0.NamespaceURI == RecordTableEnumerator.b("㑀ㅂ⭄絆㩈⡊╌⩎㱐㉒♔穖㑘㉚㹜ⵞ\u0e60\u1062\u0a64Ŧᵨ䙪\u0e6cnᱰ䥲\u1a74ᅶὸቺṼ\u1a7e뮀\ue682ﶄ\ue486\uec88\ue78a", num))
					{
						num2 = 4;
						continue;
					}
					goto IL_00F6;
				case 14:
					goto IL_00F6;
				case 15:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 25;
						continue;
					}
					goto IL_00F6;
				case 16:
					goto IL_00AB;
				case 17:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 5;
						continue;
					}
					goto IL_10D3;
				case 18:
				{
					if (A_0.IsEmptyElement)
					{
						num2 = 3;
						continue;
					}
					A_0 = A_0.ReadSubtree();
					stack = new Stack<KeyValuePair<string, List<object>>>();
					KeyValuePair<string, List<object>> keyValuePair2 = new KeyValuePair<string, List<object>>(string.Empty, new List<object>());
					stack.Push(keyValuePair2);
					num2 = 14;
					continue;
				}
				case 19:
					keyValuePair3 = new KeyValuePair<string, List<object>>(A_0.Name, new List<object>());
					goto IL_1175;
				case 20:
					goto IL_00F6;
				case 21:
					keyValuePair3 = new KeyValuePair<string, List<object>>(A_0.Value.Trim(), null);
					goto IL_1175;
				case 22:
				{
					KeyValuePair<string, List<object>> keyValuePair2;
					List<object>.Enumerator enumerator = keyValuePair2.Value.GetEnumerator();
					num2 = 24;
					continue;
				}
				case 23:
					goto IL_00F6;
				case 24:
					try
					{
						num2 = 2;
						for (;;)
						{
							List<object>.Enumerator enumerator;
							List<object>.Enumerator enumerator8;
							switch (num2)
							{
							case 0:
								num2 = 3;
								continue;
							case 1:
								try
								{
									num2 = 3;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											if (A_1.VPageBreaks is XlsVPageBreaksCollection)
											{
												num2 = 10;
												continue;
											}
											goto IL_08AA;
										case 1:
											goto IL_0817;
										case 2:
											try
											{
												num2 = 17;
												for (;;)
												{
													int num6;
													int num7;
													int num8;
													switch (num2)
													{
													case 0:
														try
														{
															num2 = 13;
															for (;;)
															{
																KeyValuePair<string, List<object>> keyValuePair4;
																List<object>.Enumerator enumerator3;
																switch (num2)
																{
																case 0:
																	num2 = 8;
																	continue;
																case 1:
																	goto IL_0658;
																case 2:
																	num2 = 3;
																	continue;
																case 3:
																{
																	string key;
																	if (!(key == RecordTableEnumerator.b("ɀⱂ⥄㉆⑈╊", num)))
																	{
																		num2 = 12;
																		continue;
																	}
																	List<object>.Enumerator enumerator2 = keyValuePair4.Value.GetEnumerator();
																	num2 = 5;
																	continue;
																}
																case 4:
																	num2 = 10;
																	continue;
																case 5:
																	try
																	{
																		num2 = 0;
																		for (;;)
																		{
																			switch (num2)
																			{
																			case 1:
																				num2 = 2;
																				continue;
																			case 2:
																				goto IL_0645;
																			case 4:
																			{
																				List<object>.Enumerator enumerator2;
																				if (!enumerator2.MoveNext())
																				{
																					num2 = 1;
																					continue;
																				}
																				KeyValuePair<string, List<object>> keyValuePair5 = (KeyValuePair<string, List<object>>)enumerator2.Current;
																				int? num3 = new int?(int.Parse(keyValuePair5.Key));
																				num2 = 3;
																				continue;
																			}
																			}
																			IL_061F:
																			num2 = 4;
																			continue;
																			goto IL_061F;
																		}
																		IL_0645:
																		break;
																	}
																	finally
																	{
																		List<object>.Enumerator enumerator2;
																		((IDisposable)enumerator2).Dispose();
																	}
																	goto Block_35;
																case 6:
																	try
																	{
																		num2 = 1;
																		for (;;)
																		{
																			switch (num2)
																			{
																			case 0:
																				goto IL_0599;
																			case 2:
																				num2 = 0;
																				continue;
																			case 4:
																				switch ((1 == 1) ? 1 : 0)
																				{
																				case 0:
																				case 2:
																					continue;
																				default:
																				{
																					if (false)
																					{
																					}
																					if (!enumerator3.MoveNext())
																					{
																						num2 = 2;
																						continue;
																					}
																					KeyValuePair<string, List<object>> keyValuePair6 = (KeyValuePair<string, List<object>>)enumerator3.Current;
																					int? num4 = new int?(int.Parse(keyValuePair6.Key));
																					num2 = 3;
																					continue;
																				}
																				}
																				break;
																			}
																			IL_0528:
																			num2 = 4;
																			continue;
																			goto IL_0528;
																		}
																		IL_0599:
																		break;
																	}
																	finally
																	{
																		((IDisposable)enumerator3).Dispose();
																	}
																	goto IL_05AC;
																case 7:
																{
																	List<object>.Enumerator enumerator4;
																	if (!enumerator4.MoveNext())
																	{
																		num2 = 0;
																		continue;
																	}
																	keyValuePair4 = (KeyValuePair<string, List<object>>)enumerator4.Current;
																	num2 = 15;
																	continue;
																}
																case 8:
																	goto IL_0725;
																case 9:
																	num2 = 14;
																	continue;
																case 11:
																{
																	string key;
																	if (!(key == RecordTableEnumerator.b("ፀⱂ㉄ᑆ㵈⩊㽌㭎", num)))
																	{
																		num2 = 9;
																		continue;
																	}
																	List<object>.Enumerator enumerator5 = keyValuePair4.Value.GetEnumerator();
																	num2 = 1;
																	continue;
																}
																case 12:
																	num2 = 11;
																	continue;
																case 14:
																{
																	string key;
																	if (!(key == RecordTableEnumerator.b("ፀⱂ㉄Ɇ❈⽊", num)))
																	{
																		num2 = 4;
																		continue;
																	}
																	goto IL_05AC;
																}
																case 15:
																{
																	string key;
																	if ((key = keyValuePair4.Key) != null)
																	{
																		num2 = 2;
																		continue;
																	}
																	break;
																}
																}
																goto IL_03E7;
																IL_05AC:
																enumerator3 = keyValuePair4.Value.GetEnumerator();
																num2 = 6;
																continue;
																IL_06E2:
																num2 = 7;
																continue;
																Block_35:
																try
																{
																	IL_0658:
																	num2 = 4;
																	for (;;)
																	{
																		switch (num2)
																		{
																		case 0:
																		{
																			List<object>.Enumerator enumerator5;
																			if (!enumerator5.MoveNext())
																			{
																				num2 = 1;
																				continue;
																			}
																			KeyValuePair<string, List<object>> keyValuePair7 = (KeyValuePair<string, List<object>>)enumerator5.Current;
																			int? num5 = new int?(int.Parse(keyValuePair7.Key));
																			num2 = 2;
																			continue;
																		}
																		case 1:
																			num2 = 3;
																			continue;
																		case 3:
																			goto IL_06D2;
																		}
																		IL_06AC:
																		num2 = 0;
																		continue;
																		goto IL_06AC;
																	}
																	IL_06D2:;
																}
																finally
																{
																	List<object>.Enumerator enumerator5;
																	((IDisposable)enumerator5).Dispose();
																}
																IL_03E7:
																goto IL_06E2;
															}
															IL_0725:
															goto IL_0264;
														}
														finally
														{
															List<object>.Enumerator enumerator4;
															((IDisposable)enumerator4).Dispose();
														}
														goto IL_0738;
														IL_0264:
														num2 = 12;
														continue;
													case 1:
														num6 = 65536;
														goto IL_0763;
													case 2:
													{
														int? num5;
														if (num5 != null)
														{
															num2 = 7;
															continue;
														}
														num2 = 6;
														continue;
													}
													case 3:
													{
														int? num4;
														num6 = num4.Value + 1;
														goto IL_0763;
													}
													case 5:
													{
														List<object>.Enumerator enumerator6;
														if (!enumerator6.MoveNext())
														{
															num2 = 14;
															continue;
														}
														KeyValuePair<string, List<object>> keyValuePair8 = (KeyValuePair<string, List<object>>)enumerator6.Current;
														num2 = 9;
														continue;
													}
													case 6:
														num7 = 1;
														goto IL_0738;
													case 7:
														num2 = 15;
														continue;
													case 8:
													{
														int? num3 = null;
														int? num5 = null;
														int? num4 = null;
														KeyValuePair<string, List<object>> keyValuePair8;
														List<object>.Enumerator enumerator4 = keyValuePair8.Value.GetEnumerator();
														num2 = 0;
														continue;
													}
													case 9:
													{
														KeyValuePair<string, List<object>> keyValuePair8;
														if (!(keyValuePair8.Key != RecordTableEnumerator.b("ɀⱂ⥄Ն㭈⹊ⱌ\u244e", num)))
														{
															num2 = 8;
															continue;
														}
														break;
													}
													case 10:
														num2 = 19;
														continue;
													case 11:
													{
														int? num4;
														if (num4 != null)
														{
															num2 = 13;
															continue;
														}
														num2 = 1;
														continue;
													}
													case 12:
													{
														int? num3;
														if (num3 != null)
														{
															num2 = 10;
															continue;
														}
														break;
													}
													case 13:
														num2 = 3;
														continue;
													case 14:
														num2 = 16;
														continue;
													case 15:
													{
														int? num5;
														num7 = num5.Value + 1;
														goto IL_0738;
													}
													case 16:
														goto IL_0804;
													case 18:
													{
														int? num3;
														num8 = num3.Value + 1;
														num2 = 2;
														continue;
													}
													case 19:
													{
														int? num3;
														if (num3.Value > 0)
														{
															num2 = 18;
															continue;
														}
														break;
													}
													}
													IL_036C:
													num2 = 5;
													continue;
													goto IL_036C;
													IL_0738:
													int num9 = num7;
													num2 = 11;
													continue;
													IL_0763:
													int num10 = num6;
													XlsVPageBreaksCollection xlsVPageBreaksCollection = A_1.VPageBreaks as XlsVPageBreaksCollection;
													XlsVPageBreak xlsVPageBreak = new XlsVPageBreak((spr\u2158)xlsVPageBreaksCollection.ReservedHandle, xlsVPageBreaksCollection);
													xlsVPageBreak.ᜀ(num8, num9, num10);
													xlsVPageBreaksCollection.ᜀ(xlsVPageBreak);
													num2 = 4;
												}
												IL_0804:
												break;
											}
											finally
											{
												List<object>.Enumerator enumerator6;
												((IDisposable)enumerator6).Dispose();
											}
											goto IL_0817;
										case 4:
											num2 = 0;
											continue;
										case 5:
										{
											KeyValuePair<string, List<object>> keyValuePair9;
											List<object>.Enumerator enumerator7 = keyValuePair9.Value.GetEnumerator();
											num2 = 12;
											continue;
										}
										case 6:
										{
											if (!enumerator8.MoveNext())
											{
												num2 = 9;
												continue;
											}
											KeyValuePair<string, List<object>> keyValuePair9 = (KeyValuePair<string, List<object>>)enumerator8.Current;
											num2 = 7;
											continue;
										}
										case 7:
										{
											KeyValuePair<string, List<object>> keyValuePair9;
											if (keyValuePair9.Key == RecordTableEnumerator.b("ɀⱂ⥄Ն㭈⹊ⱌ\u244e≐", num))
											{
												num2 = 4;
												continue;
											}
											goto IL_08AA;
										}
										case 8:
										{
											KeyValuePair<string, List<object>> keyValuePair9;
											if (keyValuePair9.Key == RecordTableEnumerator.b("ፀⱂ㉄Ն㭈⹊ⱌ\u244e≐", num))
											{
												num2 = 1;
												continue;
											}
											break;
										}
										case 9:
											goto IL_0F22;
										case 10:
										{
											KeyValuePair<string, List<object>> keyValuePair9;
											List<object>.Enumerator enumerator6 = keyValuePair9.Value.GetEnumerator();
											num2 = 2;
											continue;
										}
										case 11:
											if (A_1.HPageBreaks is XlsHPageBreaksCollection)
											{
												num2 = 5;
												continue;
											}
											break;
										case 12:
											try
											{
												num2 = 8;
												for (;;)
												{
													int num14;
													int num15;
													int num16;
													switch (num2)
													{
													case 0:
														try
														{
															num2 = 6;
															for (;;)
															{
																KeyValuePair<string, List<object>> keyValuePair10;
																List<object>.Enumerator enumerator12;
																switch (num2)
																{
																case 0:
																	num2 = 1;
																	continue;
																case 1:
																	goto IL_0E15;
																case 2:
																{
																	string key2;
																	if (!(key2 == RecordTableEnumerator.b("ፀⱂ㉄", num)))
																	{
																		num2 = 10;
																		continue;
																	}
																	List<object>.Enumerator enumerator9 = keyValuePair10.Value.GetEnumerator();
																	num2 = 8;
																	continue;
																}
																case 3:
																{
																	string key2;
																	if (!(key2 == RecordTableEnumerator.b("ɀⱂ⥄Ɇ❈⽊", num)))
																	{
																		num2 = 11;
																		continue;
																	}
																	List<object>.Enumerator enumerator10 = keyValuePair10.Value.GetEnumerator();
																	num2 = 12;
																	continue;
																}
																case 5:
																	try
																	{
																		num2 = 1;
																		for (;;)
																		{
																			switch (num2)
																			{
																			case 0:
																				goto IL_0B91;
																			case 3:
																				num2 = 0;
																				continue;
																			case 4:
																			{
																				List<object>.Enumerator enumerator11;
																				if (!enumerator11.MoveNext())
																				{
																					num2 = 3;
																					continue;
																				}
																				KeyValuePair<string, List<object>> keyValuePair11 = (KeyValuePair<string, List<object>>)enumerator11.Current;
																				int? num11 = new int?(int.Parse(keyValuePair11.Key));
																				num2 = 2;
																				continue;
																			}
																			}
																			IL_0B6B:
																			num2 = 4;
																			continue;
																			goto IL_0B6B;
																		}
																		IL_0B91:
																		break;
																	}
																	finally
																	{
																		List<object>.Enumerator enumerator11;
																		((IDisposable)enumerator11).Dispose();
																	}
																	goto Block_53;
																case 7:
																{
																	string key2;
																	if ((key2 = keyValuePair10.Key) != null)
																	{
																		num2 = 9;
																		continue;
																	}
																	break;
																}
																case 8:
																	try
																	{
																		num2 = 0;
																		for (;;)
																		{
																			switch (num2)
																			{
																			case 1:
																				goto IL_0DBF;
																			case 3:
																				num2 = 1;
																				continue;
																			case 4:
																			{
																				List<object>.Enumerator enumerator9;
																				if (!enumerator9.MoveNext())
																				{
																					num2 = 3;
																					continue;
																				}
																				KeyValuePair<string, List<object>> keyValuePair12 = (KeyValuePair<string, List<object>>)enumerator9.Current;
																				int? num12 = new int?(int.Parse(keyValuePair12.Key));
																				num2 = 2;
																				continue;
																			}
																			}
																			IL_0D6D:
																			num2 = 4;
																			continue;
																			goto IL_0D6D;
																		}
																		IL_0DBF:
																		break;
																	}
																	finally
																	{
																		List<object>.Enumerator enumerator9;
																		((IDisposable)enumerator9).Dispose();
																	}
																	goto IL_0DD2;
																case 9:
																	num2 = 2;
																	continue;
																case 10:
																	goto IL_0DD2;
																case 11:
																	num2 = 4;
																	continue;
																case 12:
																	goto IL_0BA4;
																case 13:
																{
																	string key2;
																	if (!(key2 == RecordTableEnumerator.b("ɀⱂ⥄ᑆ㵈⩊㽌㭎", num)))
																	{
																		num2 = 15;
																		continue;
																	}
																	List<object>.Enumerator enumerator11 = keyValuePair10.Value.GetEnumerator();
																	num2 = 5;
																	continue;
																}
																case 14:
																	if (!enumerator12.MoveNext())
																	{
																		num2 = 0;
																		continue;
																	}
																	goto IL_0C2E;
																case 15:
																	num2 = 3;
																	continue;
																}
																goto IL_0AF9;
																IL_0C2E:
																keyValuePair10 = (KeyValuePair<string, List<object>>)enumerator12.Current;
																num2 = 7;
																continue;
																Block_53:
																try
																{
																	IL_0BA4:
																	num2 = 2;
																	for (;;)
																	{
																		switch (num2)
																		{
																		case 1:
																			num2 = 3;
																			continue;
																		case 3:
																			goto IL_0C1E;
																		case 4:
																		{
																			List<object>.Enumerator enumerator10;
																			if (!enumerator10.MoveNext())
																			{
																				num2 = 1;
																				continue;
																			}
																			KeyValuePair<string, List<object>> keyValuePair13 = (KeyValuePair<string, List<object>>)enumerator10.Current;
																			int? num13 = new int?(int.Parse(keyValuePair13.Key));
																			num2 = 0;
																			continue;
																		}
																		}
																		IL_0BF8:
																		num2 = 4;
																		continue;
																		goto IL_0BF8;
																	}
																	IL_0C1E:
																	goto IL_0C9C;
																}
																finally
																{
																	List<object>.Enumerator enumerator10;
																	((IDisposable)enumerator10).Dispose();
																}
																goto IL_0C2E;
																IL_0C9C:
																num2 = 14;
																continue;
																IL_0AF9:
																goto IL_0C9C;
																IL_0DD2:
																num2 = 13;
															}
															IL_0E15:
															goto IL_0E6D;
														}
														finally
														{
															List<object>.Enumerator enumerator12;
															((IDisposable)enumerator12).Dispose();
														}
														goto IL_0E25;
														IL_0E6D:
														num2 = 19;
														continue;
													case 1:
														num2 = 17;
														continue;
													case 2:
													{
														int? num12;
														num14 = num12.Value + 1;
														num2 = 16;
														continue;
													}
													case 3:
														num15 = 256;
														goto IL_0E25;
													case 4:
													{
														int? num12 = null;
														int? num11 = null;
														int? num13 = null;
														KeyValuePair<string, List<object>> keyValuePair14;
														List<object>.Enumerator enumerator12 = keyValuePair14.Value.GetEnumerator();
														num2 = 0;
														continue;
													}
													case 5:
														num2 = 6;
														continue;
													case 6:
													{
														int? num12;
														if (num12.Value > 0)
														{
															num2 = 2;
															continue;
														}
														break;
													}
													case 7:
														num2 = 14;
														continue;
													case 9:
													{
														List<object>.Enumerator enumerator7;
														if (!enumerator7.MoveNext())
														{
															num2 = 13;
															continue;
														}
														KeyValuePair<string, List<object>> keyValuePair14 = (KeyValuePair<string, List<object>>)enumerator7.Current;
														num2 = 11;
														continue;
													}
													case 11:
													{
														KeyValuePair<string, List<object>> keyValuePair14;
														if (!(keyValuePair14.Key != RecordTableEnumerator.b("ፀⱂ㉄Ն㭈⹊ⱌ\u244e", num)))
														{
															num2 = 4;
															continue;
														}
														break;
													}
													case 12:
													{
														int? num13;
														if (num13 != null)
														{
															num2 = 7;
															continue;
														}
														num2 = 3;
														continue;
													}
													case 13:
														num2 = 18;
														continue;
													case 14:
													{
														int? num13;
														num15 = num13.Value + 1;
														goto IL_0E25;
													}
													case 15:
														num16 = 1;
														goto IL_0A48;
													case 16:
													{
														int? num11;
														if (num11 != null)
														{
															num2 = 1;
															continue;
														}
														num2 = 15;
														continue;
													}
													case 17:
													{
														int? num11;
														num16 = num11.Value + 1;
														goto IL_0A48;
													}
													case 18:
														goto IL_0F0F;
													case 19:
													{
														int? num12;
														if (num12 != null)
														{
															num2 = 5;
															continue;
														}
														break;
													}
													}
													goto IL_099E;
													IL_0A48:
													int num17 = num16;
													num2 = 12;
													continue;
													IL_0E25:
													int num18 = num15;
													XlsHPageBreaksCollection xlsHPageBreaksCollection = A_1.HPageBreaks as XlsHPageBreaksCollection;
													HPageBreak hpageBreak = new HPageBreak((spr\u2158)xlsHPageBreaksCollection.ReservedHandle, xlsHPageBreaksCollection);
													hpageBreak.ᜀ(num14, num17, num18);
													xlsHPageBreaksCollection.ᜀ(hpageBreak);
													num2 = 10;
													continue;
													IL_0E93:
													num2 = 9;
													continue;
													IL_099E:
													goto IL_0E93;
												}
												IL_0F0F:
												break;
											}
											finally
											{
												List<object>.Enumerator enumerator7;
												((IDisposable)enumerator7).Dispose();
											}
											goto IL_0F22;
										case 13:
											goto IL_0F2E;
										}
										goto IL_01DF;
										IL_0817:
										num2 = 11;
										continue;
										IL_08AA:
										num2 = 8;
										continue;
										IL_08E6:
										num2 = 6;
										continue;
										IL_01DF:
										goto IL_08E6;
										IL_0F22:
										num2 = 13;
									}
									IL_0F2E:
									break;
								}
								finally
								{
									((IDisposable)enumerator8).Dispose();
								}
								goto IL_0F3E;
							case 3:
								goto IL_0F9D;
							case 4:
								if (!enumerator.MoveNext())
								{
									num2 = 0;
									continue;
								}
								goto IL_0F3E;
							}
							goto IL_0190;
							IL_0F3E:
							KeyValuePair<string, List<object>> keyValuePair15 = (KeyValuePair<string, List<object>>)enumerator.Current;
							enumerator8 = keyValuePair15.Value.GetEnumerator();
							num2 = 1;
							continue;
							IL_0F6B:
							num2 = 4;
							continue;
							IL_0190:
							goto IL_0F6B;
						}
						IL_0F9D:
						goto IL_11C0;
					}
					finally
					{
						List<object>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					goto IL_0FB0;
				case 25:
					num2 = 12;
					continue;
				case 26:
					if (A_1 == null)
					{
						num2 = 27;
						continue;
					}
					A_0.MoveToElement();
					num2 = 18;
					continue;
				case 27:
					goto IL_1170;
				}
				if (A_0 == null)
				{
					num2 = 16;
					continue;
				}
				num2 = 26;
				continue;
				IL_00F6:
				num2 = 9;
				continue;
				IL_0FB0:
				num2 = 21;
				continue;
				IL_10D3:
				num2 = 0;
				continue;
				IL_1129:
				num2 = 1;
				continue;
				IL_1175:
				keyValuePair = keyValuePair3;
				stack.Peek().Value.Add(keyValuePair);
				num2 = 8;
			}
			IL_00AB:
			throw new ArgumentNullException(RecordTableEnumerator.b("㍀♂⑄⍆ⱈ㥊", num));
			IL_1170:
			throw new ArgumentNullException(RecordTableEnumerator.b("㉀⭂⁄≆㵈", num));
			IL_11C0:
			A_0.Close();
			return;
		}
		}
	}

	// Token: 0x06003ED6 RID: 16086 RVA: 0x00233AD8 File Offset: 0x00232AD8
	private void ᜈ(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 14;
		int num2 = 47;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0296;
			case 1:
				goto IL_020D;
			case 2:
				if (A_0.LocalName == RecordTableEnumerator.b("၃❅⩇\u0949⍋≍㽏⁑ᵓ㡕㱗㽙\u245b", num))
				{
					num2 = 29;
					continue;
				}
				goto IL_042C;
			case 3:
				goto IL_089A;
			case 4:
				if (A_0.LocalName == RecordTableEnumerator.b("ᝃ㙅⑇⍉㡋\u064d㽏⁑㵓ⱕ㝗㑙⡛㽝\u0c5f", num))
				{
					num2 = 39;
					continue;
				}
				goto IL_0743;
			case 5:
				this.ᜆ(A_0, A_1);
				num2 = 1;
				continue;
			case 6:
				goto IL_02E7;
			case 7:
				if (A_0.LocalName == RecordTableEnumerator.b("ṃ⥅❇❉", num))
				{
					num2 = 34;
					continue;
				}
				goto IL_049B;
			case 8:
				if (A_0.LocalName == RecordTableEnumerator.b("ᝃ⹅❇㵉\u1c4b⽍㝏㝑ᙓ\u2455㵗㭙㝛ѝཟൡ\u0963", num))
				{
					num2 = 73;
					continue;
				}
				goto IL_0A6B;
			case 9:
				A_0.Read();
				A_1.ActivePane = (int)XmlConvert.ToUInt16(A_0.Value);
				A_0.Skip();
				num2 = 37;
				continue;
			case 10:
				num2 = 61;
				continue;
			case 11:
				if (A_0.LocalName == RecordTableEnumerator.b("၃⥅㡇ᡉ⍋㥍\u064f㭑❓㽕㩗㙙㥛", num))
				{
					num2 = 10;
					continue;
				}
				goto IL_09C0;
			case 12:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("ㅃ㑅♇灉㽋ⵍ㡏㝑㥓㝕⭗睙ㅛ㝝\u035fၡ\u0b63ᕥݧ౩ᡫ䍭፯ᵱᥳ䱵\u1777ᱹ\u1a7b\u177d\ue37f\ue781뺃\ue385\uf087\ue989\ue98b\ue28d", num))
				{
					num2 = 92;
					continue;
				}
				goto IL_049B;
			case 13:
				goto IL_04D4;
			case 14:
				goto IL_0C52;
			case 15:
				goto IL_06BB;
			case 16:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("ㅃ㑅♇灉㽋ⵍ㡏㝑㥓㝕⭗睙ㅛ㝝\u035fၡ\u0b63ᕥݧ౩ᡫ䍭፯ᵱᥳ䱵\u1777ᱹ\u1a7b\u177d\ue37f\ue781뺃\ue385\uf087\ue989\ue98b\ue28d", num))
				{
					num2 = 74;
					continue;
				}
				goto IL_0A6B;
			case 17:
				A_1.DisplayPageBreaks = true;
				num2 = 24;
				continue;
			case 18:
				return;
			case 19:
				goto IL_0C52;
			case 20:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("ㅃ㑅♇灉㽋ⵍ㡏㝑㥓㝕⭗睙ㅛ㝝\u035fၡ\u0b63ᕥݧ౩ᡫ䍭፯ᵱᥳ䱵\u1777ᱹ\u1a7b\u177d\ue37f\ue781뺃\ue385\uf087\ue989\ue98b\ue28d", num))
				{
					num2 = 63;
					continue;
				}
				goto IL_06BB;
			case 21:
				if (A_0.LocalName == RecordTableEnumerator.b("Ƀ㑅❇ぉ⥋⁍ṏ㵑ݓ♕㑗㍙⡛", num))
				{
					num2 = 25;
					continue;
				}
				goto IL_0296;
			case 22:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("ㅃ㑅♇灉㽋ⵍ㡏㝑㥓㝕⭗睙ㅛ㝝\u035fၡ\u0b63ᕥݧ౩ᡫ䍭፯ᵱᥳ䱵\u1777ᱹ\u1a7b\u177d\ue37f\ue781뺃\ue385\uf087\ue989\ue98b\ue28d", num))
				{
					num2 = 9;
					continue;
				}
				goto IL_0462;
			case 23:
				goto IL_0A6B;
			case 24:
				goto IL_0A32;
			case 25:
				num2 = 57;
				continue;
			case 26:
				if (A_0.LocalName == RecordTableEnumerator.b("ቃ⽅㭇⍉⹋≍㕏", num))
				{
					num2 = 65;
					continue;
				}
				A_0.Skip();
				num2 = 85;
				continue;
			case 27:
				num2 = 31;
				continue;
			case 28:
				goto IL_049B;
			case 29:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0AF2;
				default:
					if (false)
					{
					}
					num2 = 36;
					continue;
				}
				break;
			case 30:
				if (A_1 == null)
				{
					num2 = 79;
					continue;
				}
				A_0.MoveToElement();
				num2 = 64;
				continue;
			case 31:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("ㅃ㑅♇灉㽋ⵍ㡏㝑㥓㝕⭗睙ㅛ㝝\u035fၡ\u0b63ᕥݧ౩ᡫ䍭፯ᵱᥳ䱵\u1777ᱹ\u1a7b\u177d\ue37f\ue781뺃\ue385\uf087\ue989\ue98b\ue28d", num))
				{
					num2 = 77;
					continue;
				}
				goto IL_03A6;
			case 32:
				goto IL_01A1;
			case 33:
				this.ᜂ(A_0, A_1);
				num2 = 48;
				continue;
			case 34:
				num2 = 12;
				continue;
			case 35:
				num2 = 91;
				continue;
			case 36:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("ㅃ㑅♇灉㽋ⵍ㡏㝑㥓㝕⭗睙ㅛ㝝\u035fၡ\u0b63ᕥݧ౩ᡫ䍭፯ᵱᥳ䱵\u1777ᱹ\u1a7b\u177d\ue37f\ue781뺃\ue385\uf087\ue989\ue98b\ue28d", num))
				{
					num2 = 56;
					continue;
				}
				goto IL_042C;
			case 37:
				goto IL_0462;
			case 38:
				if (A_0.LocalName == RecordTableEnumerator.b("၃⥅㡇ᡉ⍋㥍\u124f㵑⁓≕㝗㝙\u0c5b㽝\u0e5fݡ", num))
				{
					num2 = 27;
					continue;
				}
				goto IL_03A6;
			case 39:
				num2 = 69;
				continue;
			case 40:
				num2 = 46;
				continue;
			case 41:
				num2 = 20;
				continue;
			case 42:
				if (A_0.LocalName == RecordTableEnumerator.b("ࡃ⍅⹇㹉ཋ⅍㱏❑㥓㡕\u0a57㍙㭛㙝ᑟ㉡գࡥ൧", num))
				{
					num2 = 81;
					continue;
				}
				goto IL_02E7;
			case 43:
				num2 = 50;
				continue;
			case 44:
				A_1.WindowTwo.ᜈ(true);
				num2 = 0;
				continue;
			case 45:
				if (A_0.LocalName == RecordTableEnumerator.b("ᑃ❅♇⽉㽋", num))
				{
					num2 = 35;
					continue;
				}
				goto IL_05AA;
			case 46:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("ㅃ㑅♇灉㽋ⵍ㡏㝑㥓㝕⭗睙ㅛ㝝\u035fၡ\u0b63ᕥݧ౩ᡫ䍭፯ᵱᥳ䱵\u1777ᱹ\u1a7b\u177d\ue37f\ue781뺃\ue385\uf087\ue989\ue98b\ue28d", num))
				{
					num2 = 5;
					continue;
				}
				goto IL_020D;
			case 48:
				goto IL_05AA;
			case 49:
				goto IL_09C0;
			case 50:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("ㅃ㑅♇灉㽋ⵍ㡏㝑㥓㝕⭗睙ㅛ㝝\u035fၡ\u0b63ᕥݧ౩ᡫ䍭፯ᵱᥳ䱵\u1777ᱹ\u1a7b\u177d\ue37f\ue781뺃\ue385\uf087\ue989\ue98b\ue28d", num))
				{
					num2 = 78;
					continue;
				}
				goto IL_089A;
			case 51:
				A_0.Read();
				A_1.HorizontalSplit = (int)XmlConvert.ToUInt16(A_0.Value);
				A_0.Skip();
				num2 = 55;
				continue;
			case 52:
				num2 = 83;
				continue;
			case 53:
				A_0.Read();
				A_1.FirstVisibleColumn = (int)XmlConvert.ToUInt16(A_0.Value);
				A_0.Skip();
				num2 = 6;
				continue;
			case 54:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("ㅃ㑅♇灉㽋ⵍ㡏㝑㥓㝕⭗睙ㅛ㝝\u035fၡ\u0b63ᕥݧ౩ᡫ䍭፯ᵱᥳ䱵\u1777ᱹ\u1a7b\u177d\ue37f\ue781뺃\ue385\uf087\ue989\ue98b\ue28d", num))
				{
					num2 = 58;
					continue;
				}
				goto IL_0571;
			case 55:
				goto IL_0743;
			case 56:
				A_0.Read();
				A_1.TabKnownColor = (ExcelColors)Enum.Parse(typeof(ExcelColors), A_0.Value, true);
				A_0.Skip();
				num2 = 75;
				continue;
			case 57:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("ㅃ㑅♇灉㽋ⵍ㡏㝑㥓㝕⭗睙ㅛ㝝\u035fၡ\u0b63ᕥݧ౩ᡫ䍭፯ᵱᥳ䱵\u1777ᱹ\u1a7b\u177d\ue37f\ue781뺃\ue385\uf087\ue989\ue98b\ue28d", num))
				{
					num2 = 44;
					continue;
				}
				goto IL_0296;
			case 58:
				A_1.WindowTwo.ᜊ(true);
				num2 = 84;
				continue;
			case 59:
				return;
			case 60:
				num2 = 54;
				continue;
			case 61:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("ㅃ㑅♇灉㽋ⵍ㡏㝑㥓㝕⭗睙ㅛ㝝\u035fၡ\u0b63ᕥݧ౩ᡫ䍭፯ᵱᥳ䱵\u1777ᱹ\u1a7b\u177d\ue37f\ue781뺃\ue385\uf087\ue989\ue98b\ue28d", num))
				{
					num2 = 70;
					continue;
				}
				goto IL_09C0;
			case 62:
				num2 = 76;
				continue;
			case 63:
				A_0.Read();
				A_1.VerticalSplit = (int)XmlConvert.ToUInt16(A_0.Value);
				A_0.Skip();
				num2 = 15;
				continue;
			case 64:
				if (A_0.IsEmptyElement)
				{
					num2 = 59;
					continue;
				}
				A_0.Read();
				A_1.ZoomScalePageBreakView = 60;
				num2 = 19;
				continue;
			case 65:
				this.ᜇ(A_0, A_1);
				num2 = 14;
				continue;
			case 66:
				if (A_0.LocalName == RecordTableEnumerator.b("Ƀ㑅ⵇ⽉㙋⭍O㍑㩓㍕⭗", num))
				{
					num2 = 60;
					continue;
				}
				goto IL_0571;
			case 67:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 18;
					continue;
				}
				num2 = 2;
				continue;
			case 68:
				if (A_0.LocalName == RecordTableEnumerator.b("C⽅㭇㩉⁋⽍⥏ɑ㕓ㅕ㵗ᡙ⹛㭝şॡ", num))
				{
					num2 = 62;
					continue;
				}
				goto IL_0A32;
			case 69:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("ㅃ㑅♇灉㽋ⵍ㡏㝑㥓㝕⭗睙ㅛ㝝\u035fၡ\u0b63ᕥݧ౩ᡫ䍭፯ᵱᥳ䱵\u1777ᱹ\u1a7b\u177d\ue37f\ue781뺃\ue385\uf087\ue989\ue98b\ue28d", num))
				{
					num2 = 51;
					continue;
				}
				goto IL_0743;
			case 70:
				A_0.Read();
				A_1.WindowTwo.ᜃ(XmlConvert.ToUInt16(A_0.Value));
				A_0.Skip();
				num2 = 49;
				continue;
			case 71:
				if (A_0.LocalName == RecordTableEnumerator.b("ᑃ❅⽇⽉Ὃ⭍\u244f❑\u2453", num))
				{
					num2 = 40;
					continue;
				}
				goto IL_020D;
			case 72:
				if (A_0.LocalName == RecordTableEnumerator.b("ᑃ❅⽇⽉\u0e4b㱍㕏㍑㽓\u0c55㝗㕙ㅛ", num))
				{
					num2 = 52;
					continue;
				}
				goto IL_04D4;
			case 73:
				num2 = 16;
				continue;
			case 74:
				A_1.ViewMode = ViewMode.Preview;
				num2 = 23;
				continue;
			case 75:
				goto IL_042C;
			case 76:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("ㅃ㑅♇灉㽋ⵍ㡏㝑㥓㝕⭗睙ㅛ㝝\u035fၡ\u0b63ᕥݧ౩ᡫ䍭፯ᵱᥳ䱵\u1777ᱹ\u1a7b\u177d\ue37f\ue781뺃\ue385\uf087\ue989\ue98b\ue28d", num))
				{
					num2 = 17;
					continue;
				}
				goto IL_0A32;
			case 77:
				A_0.Read();
				A_1.FirstVisibleRow = (int)XmlConvert.ToUInt16(A_0.Value);
				A_0.Skip();
				num2 = 82;
				continue;
			case 78:
				this.ᜀ(A_0, A_1);
				num2 = 3;
				continue;
			case 79:
				goto IL_0710;
			case 80:
				num2 = 22;
				continue;
			case 81:
				num2 = 87;
				continue;
			case 82:
				goto IL_03A6;
			case 83:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("ㅃ㑅♇灉㽋ⵍ㡏㝑㥓㝕⭗睙ㅛ㝝\u035fၡ\u0b63ᕥݧ౩ᡫ䍭፯ᵱᥳ䱵\u1777ᱹ\u1a7b\u177d\ue37f\ue781뺃\ue385\uf087\ue989\ue98b\ue28d", num))
				{
					num2 = 86;
					continue;
				}
				goto IL_04D4;
			case 84:
				goto IL_0AF2;
			case 85:
				goto IL_0C52;
			case 86:
				A_0.Read();
				A_1.ZoomScalePageBreakView = XmlConvert.ToInt32(A_0.Value);
				A_0.Skip();
				num2 = 13;
				continue;
			case 87:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("ㅃ㑅♇灉㽋ⵍ㡏㝑㥓㝕⭗睙ㅛ㝝\u035fၡ\u0b63ᕥݧ౩ᡫ䍭፯ᵱᥳ䱵\u1777ᱹ\u1a7b\u177d\ue37f\ue781뺃\ue385\uf087\ue989\ue98b\ue28d", num))
				{
					num2 = 53;
					continue;
				}
				goto IL_02E7;
			case 88:
				if (A_0.LocalName == RecordTableEnumerator.b("ᝃ㙅⑇⍉㡋ᡍ㕏⁑⁓㽕㭗㭙せ", num))
				{
					num2 = 41;
					continue;
				}
				goto IL_06BB;
			case 89:
				if (A_0.LocalName == RecordTableEnumerator.b("ᑃ㑅ⅇ⑉㡋", num))
				{
					num2 = 43;
					continue;
				}
				goto IL_089A;
			case 90:
				if (A_0.LocalName == RecordTableEnumerator.b("Ճ╅㱇⍉㩋⭍O㍑㩓㍕", num))
				{
					num2 = 80;
					continue;
				}
				goto IL_0462;
			case 91:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("ㅃ㑅♇灉㽋ⵍ㡏㝑㥓㝕⭗睙ㅛ㝝\u035fၡ\u0b63ᕥݧ౩ᡫ䍭፯ᵱᥳ䱵\u1777ᱹ\u1a7b\u177d\ue37f\ue781뺃\ue385\uf087\ue989\ue98b\ue28d", num))
				{
					num2 = 33;
					continue;
				}
				goto IL_05AA;
			case 92:
				A_0.Read();
				A_1.Zoom = XmlConvert.ToInt32(A_0.Value);
				A_1.ZoomScaleNormal = A_1.Zoom;
				A_0.Skip();
				num2 = 28;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 32;
				continue;
			}
			num2 = 30;
			continue;
			IL_020D:
			num2 = 90;
			continue;
			IL_0296:
			num2 = 68;
			continue;
			IL_02E7:
			if (true)
			{
			}
			num2 = 66;
			continue;
			IL_03A6:
			num2 = 11;
			continue;
			IL_042C:
			num2 = 71;
			continue;
			IL_0462:
			num2 = 45;
			continue;
			IL_049B:
			num2 = 89;
			continue;
			IL_04D4:
			num2 = 8;
			continue;
			IL_0571:
			num2 = 21;
			continue;
			IL_0AF2:
			goto IL_0571;
			IL_05AA:
			num2 = 4;
			continue;
			IL_06BB:
			num2 = 42;
			continue;
			IL_0743:
			num2 = 38;
			continue;
			IL_089A:
			num2 = 26;
			continue;
			IL_09C0:
			num2 = 88;
			continue;
			IL_0A32:
			num2 = 72;
			continue;
			IL_0A6B:
			num2 = 7;
			continue;
			IL_0C52:
			num2 = 67;
		}
		IL_01A1:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙃⍅⥇⹉⥋㱍", num));
		IL_0710:
		throw new ArgumentNullException(RecordTableEnumerator.b("㝃⹅ⵇ⽉㡋", num));
	}

	// Token: 0x06003ED7 RID: 16087 RVA: 0x0023475C File Offset: 0x0023375C
	private void ᜇ(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 15;
		int num2 = 3;
		int num3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_005B;
			case 1:
				if (num3 < 0)
				{
					num2 = 2;
					continue;
				}
				goto IL_00E1;
			case 2:
				goto IL_008E;
			case 4:
				goto IL_00DF;
			case 5:
			{
				if (A_1 == null)
				{
					num2 = 4;
					continue;
				}
				string text = A_0.ReadElementContentAsString();
				num3 = Array.IndexOf<string>(sprỉ.\u17EF, text);
				num2 = 1;
				continue;
			}
			}
			if (A_0 == null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00C0;
				default:
					if (false)
					{
					}
					num2 = 0;
					break;
				}
			}
			else
			{
				num2 = 5;
			}
		}
		IL_005B:
		throw new ArgumentNullException(RecordTableEnumerator.b("㝄≆⡈⽊⡌㵎", num));
		IL_008E:
		if (true)
		{
		}
		IL_00C0:
		throw new XmlException();
		IL_00DF:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙄⽆ⱈ⹊㥌", num));
		IL_00E1:
		A_1.Visibility = (WorksheetVisibility)num3;
	}

	// Token: 0x06003ED8 RID: 16088 RVA: 0x00234854 File Offset: 0x00233854
	private void ᜆ(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 14;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 13;
				continue;
			case 1:
				return;
			case 2:
				goto IL_017D;
			case 3:
				return;
			case 4:
				if (A_1 == null)
				{
					num2 = 8;
					continue;
				}
				A_0.MoveToElement();
				num2 = 14;
				continue;
			case 5:
				num2 = 26;
				continue;
			case 7:
				goto IL_0190;
			case 8:
				goto IL_013F;
			case 9:
				num2 = 21;
				continue;
			case 10:
				goto IL_031E;
			case 11:
				goto IL_0093;
			case 12:
				this.ᜄ(A_0, A_1);
				num2 = 17;
				continue;
			case 13:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("ㅃ㑅♇灉㽋ⵍ㡏㝑㥓㝕⭗睙ㅛ㝝\u035fၡ\u0b63ᕥݧ౩ᡫ䍭፯ᵱᥳ䱵\u1777ᱹ\u1a7b\u177d\ue37f\ue781뺃\ue385\uf087\ue989\ue98b\ue28d", num))
				{
					num2 = 12;
					continue;
				}
				goto IL_02E5;
			case 14:
				if (A_0.IsEmptyElement)
				{
					num2 = 1;
					continue;
				}
				A_0.Read();
				num2 = 25;
				continue;
			case 15:
				if (!(A_0.LocalName == RecordTableEnumerator.b("Ƀ⥅❇㹉⥋㱍", num)))
				{
					num2 = 5;
					continue;
				}
				goto IL_0190;
			case 16:
				this.ᜃ(A_0, A_1);
				num2 = 2;
				continue;
			case 17:
				goto IL_02E5;
			case 18:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					this.ᜅ(A_0, A_1);
					num2 = 10;
					continue;
				}
				break;
			case 19:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 3;
					continue;
				}
				num2 = 15;
				continue;
			case 20:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("ㅃ㑅♇灉㽋ⵍ㡏㝑㥓㝕⭗睙ㅛ㝝\u035fၡ\u0b63ᕥݧ౩ᡫ䍭፯ᵱᥳ䱵\u1777ᱹ\u1a7b\u177d\ue37f\ue781뺃\ue385\uf087\ue989\ue98b\ue28d", num))
				{
					num2 = 18;
					continue;
				}
				goto IL_031E;
			case 21:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("ㅃ㑅♇灉㽋ⵍ㡏㝑㥓㝕⭗睙ㅛ㝝\u035fၡ\u0b63ᕥݧ౩ᡫ䍭፯ᵱᥳ䱵\u1777ᱹ\u1a7b\u177d\ue37f\ue781뺃\ue385\uf087\ue989\ue98b\ue28d", num))
				{
					num2 = 16;
					continue;
				}
				goto IL_017D;
			case 22:
				if (A_0.LocalName == RecordTableEnumerator.b("ࡃ❅ㅇ╉㥋㩍", num))
				{
					num2 = 0;
					continue;
				}
				goto IL_02E5;
			case 23:
				if (A_0.LocalName == RecordTableEnumerator.b("ᑃ❅⽇⽉ŋ⽍≏㕑㵓㡕⭗", num))
				{
					num2 = 9;
					continue;
				}
				goto IL_017D;
			case 24:
				goto IL_020A;
			case 25:
				goto IL_020A;
			case 26:
				if (true)
				{
				}
				if (A_0.LocalName == RecordTableEnumerator.b("\u0c43⍅⥇⹉⥋㱍", num))
				{
					num2 = 7;
					continue;
				}
				goto IL_031E;
			}
			IL_0085:
			if (A_0 == null)
			{
				num2 = 11;
				continue;
			}
			num2 = 4;
			continue;
			goto IL_0085;
			IL_017D:
			A_0.Skip();
			num2 = 24;
			continue;
			IL_0190:
			num2 = 20;
			continue;
			IL_020A:
			num2 = 19;
			continue;
			IL_02E5:
			num2 = 23;
			continue;
			IL_031E:
			num2 = 22;
		}
		IL_0093:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙃⍅⥇⹉⥋㱍", num));
		IL_013F:
		throw new ArgumentNullException(RecordTableEnumerator.b("㝃⹅ⵇ⽉㡋", num));
	}

	// Token: 0x06003ED9 RID: 16089 RVA: 0x00234BB8 File Offset: 0x00233BB8
	private void ᜅ(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 18;
		int num2 = 0;
		XlsPageSetup xlsPageSetup;
		for (;;)
		{
			switch (num2)
			{
			case 1:
			{
				string localName;
				if (localName == RecordTableEnumerator.b("G⽉ⵋ⩍㕏⁑", num))
				{
					num2 = 8;
					continue;
				}
				return;
			}
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007B;
				default:
					if (false)
					{
					}
					xlsPageSetup.FooterMarginInch = XmlConvert.ToDouble(A_0.Value);
					num2 = 10;
					continue;
				}
				break;
			case 3:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("\u0c47⭉㡋⽍", num), RecordTableEnumerator.b("㵇㡉≋瑍⍏ㅑ㱓㍕㕗㭙⽛獝ൟୡݣᑥݧᥩ\u036b\u086dѯ影\u1773\u1975ᕷ䁹፻\u187d\ue67f\ueb81\ue783\ue385늇\uef89\uf48b\ued8d\uf58fﺑ", num)))
				{
					num2 = 6;
					continue;
				}
				return;
			case 4:
				goto IL_011C;
			case 5:
				goto IL_00F9;
			case 6:
				xlsPageSetup.FullHeaderString = A_0.Value;
				num2 = 13;
				continue;
			case 7:
				num2 = 17;
				continue;
			case 8:
				num2 = 12;
				continue;
			case 9:
				xlsPageSetup.HeaderMarginInch = XmlConvert.ToDouble(A_0.Value);
				num2 = 4;
				continue;
			case 10:
				goto IL_00BC;
			case 11:
				goto IL_007B;
			case 12:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("Շ⭉㹋⥍㥏㱑", num), RecordTableEnumerator.b("㵇㡉≋瑍⍏ㅑ㱓㍕㕗㭙⽛獝ൟୡݣᑥݧᥩ\u036b\u086dѯ影\u1773\u1975ᕷ䁹፻\u187d\ue67f\ueb81\ue783\ue385늇\uef89\uf48b\ued8d\uf58fﺑ", num)))
				{
					num2 = 9;
					continue;
				}
				goto IL_011C;
			case 13:
				return;
			case 14:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("\u0c47⭉㡋⽍", num), RecordTableEnumerator.b("㵇㡉≋瑍⍏ㅑ㱓㍕㕗㭙⽛獝ൟୡݣᑥݧᥩ\u036b\u086dѯ影\u1773\u1975ᕷ䁹፻\u187d\ue67f\ueb81\ue783\ue385늇\uef89\uf48b\ued8d\uf58fﺑ", num)))
				{
					num2 = 5;
					continue;
				}
				return;
			case 15:
			{
				if (A_1 == null)
				{
					num2 = 16;
					continue;
				}
				string localName = A_0.LocalName;
				xlsPageSetup = (XlsPageSetup)A_1.PageSetup;
				num2 = 18;
				continue;
			}
			case 16:
				goto IL_0177;
			case 17:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("Շ⭉㹋⥍㥏㱑", num), RecordTableEnumerator.b("㵇㡉≋瑍⍏ㅑ㱓㍕㕗㭙⽛獝ൟୡݣᑥݧᥩ\u036b\u086dѯ影\u1773\u1975ᕷ䁹፻\u187d\ue67f\ueb81\ue783\ue385늇\uef89\uf48b\ued8d\uf58fﺑ", num)))
				{
					num2 = 2;
					continue;
				}
				goto IL_00BC;
			case 18:
			{
				string localName;
				if (localName == RecordTableEnumerator.b("\u0e47╉⍋㩍㕏⁑", num))
				{
					num2 = 7;
					continue;
				}
				num2 = 1;
				continue;
			}
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 11;
				continue;
			}
			num2 = 15;
			continue;
			IL_00BC:
			num2 = 14;
			continue;
			IL_011C:
			num2 = 3;
		}
		IL_007B:
		throw new ArgumentNullException(RecordTableEnumerator.b("㩇⽉ⵋ⩍㕏⁑", num));
		IL_00F9:
		xlsPageSetup.FullFooterString = A_0.Value;
		return;
		IL_0177:
		throw new ArgumentNullException(RecordTableEnumerator.b("㭇≉⥋⭍\u244f", num));
	}

	// Token: 0x06003EDA RID: 16090 RVA: 0x00234E94 File Offset: 0x00233E94
	private void ᜄ(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 12;
		int num2 = 13;
		for (;;)
		{
			IPageSetup pageSetup;
			switch (num2)
			{
			case 0:
				pageSetup.CenterHorizontally = XmlConvert.ToBoolean(A_0.Value);
				num2 = 7;
				continue;
			case 1:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("Ł⅃⡅㱇⽉㹋ᡍ㕏⁑⁓㽕㭗㭙せ", num), RecordTableEnumerator.b("㝁㙃⡅片㥉⽋♍㕏㽑㕓╕畗㝙㕛㵝\u125fൡᝣ॥\u0e67ṩ䅫൭Ὧά乳\u1975ṷᱹᕻᵽ\ue57f뢁\ue183ﺅ\ueb87\uef89\ue08b", num)))
				{
					num2 = 5;
					continue;
				}
				return;
			case 2:
				if (true)
				{
				}
				goto IL_00AB;
			case 3:
				goto IL_006C;
			case 4:
				pageSetup.Orientation = (PageOrientationType)Enum.Parse(typeof(PageOrientationType), A_0.Value, true);
				num2 = 3;
				continue;
			case 5:
				pageSetup.CenterVertically = XmlConvert.ToBoolean(A_0.Value);
				num2 = 9;
				continue;
			case 6:
				goto IL_0122;
			case 7:
				goto IL_0127;
			case 8:
				if (A_1 != null)
				{
					pageSetup = A_1.PageSetup;
					pageSetup.Orientation = PageOrientationType.Portrait;
					num2 = 14;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0283;
				default:
					if (false)
					{
					}
					num2 = 6;
					continue;
				}
				break;
			case 9:
				return;
			case 10:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("Ł⅃⡅㱇⽉㹋\u064d㽏⁑㵓ⱕ㝗㑙⡛㽝\u0c5f", num), RecordTableEnumerator.b("㝁㙃⡅片㥉⽋♍㕏㽑㕓╕畗㝙㕛㵝\u125fൡᝣ॥\u0e67ṩ䅫൭Ὧά乳\u1975ṷᱹᕻᵽ\ue57f뢁\ue183ﺅ\ueb87\uef89\ue08b", num)))
				{
					num2 = 0;
					continue;
				}
				goto IL_0127;
			case 11:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("\u0d41㙃⽅ⵇ⑉㡋⽍\u244f㭑㭓㡕", num), RecordTableEnumerator.b("㝁㙃⡅片㥉⽋♍㕏㽑㕓╕畗㝙㕛㵝\u125fൡᝣ॥\u0e67ṩ䅫൭Ὧά乳\u1975ṷᱹᕻᵽ\ue57f뢁\ue183ﺅ\ueb87\uef89\ue08b", num)))
				{
					num2 = 4;
					continue;
				}
				goto IL_006C;
			case 12:
				goto IL_0283;
			case 14:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("ᅁぃ❅㩇㹉\u1c4b⽍㝏㝑ᩓ⍕㕗㡙㥛ⱝ", num), RecordTableEnumerator.b("㝁㙃⡅片㥉⽋♍㕏㽑㕓╕畗㝙㕛㵝\u125fൡᝣ॥\u0e67ṩ䅫൭Ὧά乳\u1975ṷᱹᕻᵽ\ue57f뢁\ue183ﺅ\ueb87\uef89\ue08b", num)))
				{
					num2 = 12;
					continue;
				}
				goto IL_00AB;
			case 15:
				goto IL_0067;
			}
			if (A_0 == null)
			{
				num2 = 15;
				continue;
			}
			num2 = 8;
			continue;
			IL_006C:
			num2 = 10;
			continue;
			IL_00AB:
			num2 = 11;
			continue;
			IL_0127:
			num2 = 1;
			continue;
			IL_0283:
			pageSetup.AutoFirstPageNumber = false;
			pageSetup.FirstPageNumber = XmlConvert.ToInt32(A_0.Value);
			num2 = 2;
		}
		IL_0067:
		throw new ArgumentNullException(RecordTableEnumerator.b("ぁ⅃❅ⱇ⽉㹋", num));
		IL_0122:
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅁⱃ⍅ⵇ㹉", num));
	}

	// Token: 0x06003EDB RID: 16091 RVA: 0x0023512C File Offset: 0x0023412C
	private void ᜃ(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 5;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("椺吼堾⥀㝂", num), RecordTableEnumerator.b("为似儾筀あ♄⽆ⱈ♊ⱌ㱎籐㹒㱔㑖⭘㑚⹜ぞݠᝢ䡤Ѧ٨٪坬nᝰᕲᱴᑶᱸ䅺\u187cݾ\ue280\ue682\ue984", num)))
				{
					num2 = 10;
					continue;
				}
				goto IL_00AB;
			case 2:
			{
				XlsPageSetup xlsPageSetup;
				xlsPageSetup.TopMargin = XmlConvert.ToDouble(A_0.Value);
				num2 = 3;
				continue;
			}
			case 3:
				return;
			case 4:
				goto IL_012A;
			case 5:
				goto IL_00AB;
			case 6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0135;
				default:
					if (false)
					{
					}
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("眺堼夾㕀", num), RecordTableEnumerator.b("为似儾筀あ♄⽆ⱈ♊ⱌ㱎籐㹒㱔㑖⭘㑚⹜ぞݠᝢ䡤Ѧ٨٪坬nᝰᕲᱴᑶᱸ䅺\u187cݾ\ue280\ue682\ue984", num)))
					{
						num2 = 9;
						continue;
					}
					goto IL_006C;
				}
				break;
			case 7:
			{
				XlsPageSetup xlsPageSetup;
				xlsPageSetup.BottomMargin = XmlConvert.ToDouble(A_0.Value);
				num2 = 4;
				continue;
			}
			case 8:
				goto IL_0125;
			case 9:
			{
				XlsPageSetup xlsPageSetup;
				xlsPageSetup.LeftMargin = XmlConvert.ToDouble(A_0.Value);
				num2 = 13;
				continue;
			}
			case 10:
			{
				if (true)
				{
				}
				XlsPageSetup xlsPageSetup;
				xlsPageSetup.RightMargin = XmlConvert.ToDouble(A_0.Value);
				num2 = 5;
				continue;
			}
			case 11:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("示刼䬾㕀ⱂ⡄", num), RecordTableEnumerator.b("为似儾筀あ♄⽆ⱈ♊ⱌ㱎籐㹒㱔㑖⭘㑚⹜ぞݠᝢ䡤Ѧ٨٪坬nᝰᕲᱴᑶᱸ䅺\u187cݾ\ue280\ue682\ue984", num)))
				{
					num2 = 7;
					continue;
				}
				goto IL_012A;
			case 12:
			{
				if (A_1 == null)
				{
					num2 = 8;
					continue;
				}
				XlsPageSetup xlsPageSetup = (XlsPageSetup)A_1.PageSetup;
				num2 = 1;
				continue;
			}
			case 13:
				goto IL_006C;
			case 14:
				goto IL_0135;
			case 15:
				goto IL_0067;
			}
			if (A_0 == null)
			{
				num2 = 15;
				continue;
			}
			num2 = 12;
			continue;
			IL_006C:
			num2 = 11;
			continue;
			IL_00AB:
			num2 = 6;
			continue;
			IL_012A:
			num2 = 14;
			continue;
			IL_0135:
			if (!A_0.MoveToAttribute(RecordTableEnumerator.b("漺刼伾", num), RecordTableEnumerator.b("为似儾筀あ♄⽆ⱈ♊ⱌ㱎籐㹒㱔㑖⭘㑚⹜ぞݠᝢ䡤Ѧ٨٪坬nᝰᕲᱴᑶᱸ䅺\u187cݾ\ue280\ue682\ue984", num)))
			{
				return;
			}
			num2 = 2;
		}
		IL_0067:
		throw new ArgumentNullException(RecordTableEnumerator.b("䤺堼帾╀♂㝄", num));
		IL_0125:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠺唼娾⑀㝂", num));
	}

	// Token: 0x06003EDC RID: 16092 RVA: 0x002353AC File Offset: 0x002343AC
	private void ᜂ(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 17;
		int num2 = 8;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0060;
			case 1:
				if (A_1 == null)
				{
					num2 = 11;
					continue;
				}
				if (true)
				{
				}
				A_0.MoveToElement();
				num2 = 9;
				continue;
			case 2:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("㉆㭈╊睌㱎㉐㭒ご㩖㡘⡚灜㉞ࡠbᝤࡦ\u1a68Ѫ୬\u1b6e屰\u1072\u1a74\u1a76䍸ᑺ᭼\u197e\ue880\ue082\ue084붆\uec88\uf38a\uee8c\uea8e\ufd90", num))
				{
					num2 = 4;
					continue;
				}
				goto IL_00C1;
			case 3:
				goto IL_00C1;
			case 4:
				this.ᜁ(A_0, A_1);
				num2 = 3;
				continue;
			case 5:
				goto IL_00FD;
			case 6:
				goto IL_01C6;
			case 7:
				goto IL_00FD;
			case 9:
				if (A_0.IsEmptyElement)
				{
					num2 = 6;
					continue;
				}
				A_0.Read();
				num2 = 7;
				continue;
			case 10:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 13;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					num2 = 14;
					continue;
				}
				break;
			case 11:
				goto IL_00BF;
			case 12:
				num2 = 2;
				continue;
			case 13:
				return;
			case 14:
				if (A_0.LocalName == RecordTableEnumerator.b("ᝆ⡈╊⡌", num))
				{
					num2 = 12;
					continue;
				}
				goto IL_00C1;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			num2 = 1;
			continue;
			IL_00C1:
			A_0.Skip();
			num2 = 5;
			continue;
			IL_00FD:
			num2 = 10;
		}
		IL_0060:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕆ⱈ⩊⥌⩎⍐", num));
		IL_00BF:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑆ⅈ⹊⡌㭎", num));
		IL_01C6:;
	}

	// Token: 0x06003EDD RID: 16093 RVA: 0x00235584 File Offset: 0x00234584
	private void ᜁ(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 3;
		int num2 = 1;
		spr\u21A4 spr_u21A;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.LocalName == RecordTableEnumerator.b("眸为值崾⑀ㅂ", num))
				{
					num2 = 13;
					continue;
				}
				goto IL_00BE;
			case 2:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("䰸䤺匼Ծ㉀⁂ⵄ≆⑈⩊㹌扎㱐㩒㙔╖㙘⡚㉜㥞ᕠ乢٤ࡦѨ兪ɬ८ᝰ\u1a72ᙴቶ䍸Ṻռ᱾\ue480\uef82", num))
				{
					num2 = 22;
					continue;
				}
				goto IL_00BE;
			case 3:
				if (A_0.LocalName == RecordTableEnumerator.b("砸堺䤼嘾㝀♂ᝄ⡆㹈", num))
				{
					num2 = 24;
					continue;
				}
				goto IL_01A8;
			case 4:
				if (A_0.IsEmptyElement)
				{
					num2 = 18;
					continue;
				}
				A_0.Read();
				spr_u21A = (spr\u21A4)spr\u175E.ᜀ(TBIFFRecord.Selection);
				num2 = 16;
				continue;
			case 5:
				goto IL_0170;
			case 6:
				if (A_1 == null)
				{
					num2 = 5;
					continue;
				}
				A_0.MoveToElement();
				num2 = 4;
				continue;
			case 7:
				A_0.Read();
				spr_u21A.ᜀ(XmlConvert.ToUInt16(A_0.Value));
				A_0.Skip();
				num2 = 10;
				continue;
			case 8:
				if (A_0.LocalName == RecordTableEnumerator.b("砸堺䤼嘾㝀♂ل⡆╈", num))
				{
					num2 = 9;
					continue;
				}
				goto IL_0175;
			case 9:
				num2 = 19;
				continue;
			case 10:
				goto IL_0175;
			case 11:
				goto IL_0270;
			case 12:
				goto IL_01A8;
			case 13:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00BE;
				default:
					if (false)
					{
					}
					num2 = 2;
					continue;
				}
				break;
			case 14:
				A_0.Read();
				spr_u21A.ᜂ(XmlConvert.ToUInt16(A_0.Value));
				A_0.Skip();
				num2 = 12;
				continue;
			case 15:
				goto IL_008B;
			case 16:
				goto IL_024D;
			case 17:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("䰸䤺匼Ծ㉀⁂ⵄ≆⑈⩊㹌扎㱐㩒㙔╖㙘⡚㉜㥞ᕠ乢٤ࡦѨ兪ɬ८ᝰ\u1a72ᙴቶ䍸Ṻռ᱾\ue480\uef82", num))
				{
					num2 = 14;
					continue;
				}
				goto IL_01A8;
			case 18:
				goto IL_011F;
			case 19:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("䰸䤺匼Ծ㉀⁂ⵄ≆⑈⩊㹌扎㱐㩒㙔╖㙘⡚㉜㥞ᕠ乢٤ࡦѨ兪ɬ८ᝰ\u1a72ᙴቶ䍸Ṻռ᱾\ue480\uef82", num))
				{
					num2 = 7;
					continue;
				}
				goto IL_0175;
			case 20:
				goto IL_00BE;
			case 21:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 11;
					continue;
				}
				num2 = 0;
				continue;
			case 22:
				A_0.Read();
				spr_u21A.ᜀ(XmlConvert.ToByte(A_0.Value));
				A_0.Skip();
				num2 = 20;
				continue;
			case 23:
				goto IL_024D;
			case 24:
				num2 = 17;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 15;
				continue;
			}
			num2 = 6;
			continue;
			IL_00BE:
			num2 = 8;
			continue;
			IL_0175:
			num2 = 3;
			continue;
			IL_01A8:
			A_0.Skip();
			num2 = 23;
			continue;
			IL_024D:
			num2 = 21;
		}
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬸帺尼嬾⑀ㅂ", num));
		IL_011F:
		if (true)
		{
		}
		return;
		IL_0170:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨸区堼娾㕀", num));
		IL_0270:
		spr_u21A.ᜀ(new spr\u21A4.ᜀ[]
		{
			new spr\u21A4.ᜀ(spr_u21A.ᜂ(), spr_u21A.ᜂ(), (byte)spr_u21A.ᜁ(), (byte)spr_u21A.ᜁ())
		});
		A_1.Selections.Add(spr_u21A);
	}

	// Token: 0x06003EDE RID: 16094 RVA: 0x00235944 File Offset: 0x00234944
	private void ᜀ(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 3;
		int num2 = 49;
		for (;;)
		{
			XlsPageSetup xlsPageSetup;
			switch (num2)
			{
			case 0:
				if (A_0.LocalName == RecordTableEnumerator.b("缸刺䤼栾⡀❂ㅄ⽆", num))
				{
					num2 = 47;
					continue;
				}
				goto IL_07BE;
			case 1:
			{
				A_0.Read();
				int num3 = Array.IndexOf<string>(sprỉ.\u17ED, A_0.Value);
				num2 = 5;
				continue;
			}
			case 2:
				xlsPageSetup.IsPrintGridlines = true;
				num2 = 69;
				continue;
			case 3:
				goto IL_02F7;
			case 4:
				if (A_0.LocalName == RecordTableEnumerator.b("眸为值崾⑀ㅂ⩄ⅆ\u0a48⑊㵌♎㑐⁒", num))
				{
					num2 = 77;
					continue;
				}
				goto IL_03AA;
			case 5:
			{
				int num3;
				if (num3 != -1)
				{
					num2 = 37;
					continue;
				}
				goto IL_082E;
			}
			case 6:
				if (A_0.IsEmptyElement)
				{
					num2 = 31;
					continue;
				}
				A_0.Read();
				xlsPageSetup = (XlsPageSetup)A_1.PageSetup;
				xlsPageSetup.PaperSize = PaperSizeType.PaperLetter;
				num2 = 24;
				continue;
			case 7:
				num2 = 45;
				continue;
			case 8:
				goto IL_08B1;
			case 9:
				if (A_0.LocalName == RecordTableEnumerator.b("甸帺嬼䬾ᕀⱂᝄ⹆⹈⍊㥌", num))
				{
					num2 = 30;
					continue;
				}
				goto IL_0347;
			case 10:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("䰸䤺匼Ծ㉀⁂ⵄ≆⑈⩊㹌扎㱐㩒㙔╖㙘⡚㉜㥞ᕠ乢٤ࡦѨ兪ɬ८ᝰ\u1a72ᙴቶ䍸Ṻռ᱾\ue480\uef82", num))
				{
					num2 = 42;
					continue;
				}
				goto IL_087B;
			case 11:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("䰸䤺匼Ծ㉀⁂ⵄ≆⑈⩊㹌扎㱐㩒㙔╖㙘⡚㉜㥞ᕠ乢٤ࡦѨ兪ɬ८ᝰ\u1a72ᙴቶ䍸Ṻռ᱾\ue480\uef82", num))
				{
					num2 = 12;
					continue;
				}
				goto IL_035D;
			case 12:
				goto IL_047F;
			case 13:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("䰸䤺匼Ծ㉀⁂ⵄ≆⑈⩊㹌扎㱐㩒㙔╖㙘⡚㉜㥞ᕠ乢٤ࡦѨ兪ɬ८ᝰ\u1a72ᙴቶ䍸Ṻռ᱾\ue480\uef82", num))
				{
					num2 = 1;
					continue;
				}
				goto IL_01FF;
			case 14:
			{
				int num4;
				xlsPageSetup.PrintErrors = (PrintErrorsType)num4;
				num2 = 74;
				continue;
			}
			case 15:
				num2 = 43;
				continue;
			case 16:
				goto IL_082E;
			case 17:
				if (A_0.LocalName == RecordTableEnumerator.b("稸吺值刾⑀ⵂㅄ㑆Ո⩊㑌⁎\u2450❒", num))
				{
					num2 = 22;
					continue;
				}
				goto IL_01FF;
			case 18:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("䰸䤺匼Ծ㉀⁂ⵄ≆⑈⩊㹌扎㱐㩒㙔╖㙘⡚㉜㥞ᕠ乢٤ࡦѨ兪ɬ८ᝰ\u1a72ᙴቶ䍸Ṻռ᱾\ue480\uef82", num))
				{
					num2 = 73;
					continue;
				}
				goto IL_0A57;
			case 19:
				goto IL_087B;
			case 20:
				A_0.Read();
				xlsPageSetup.FitToPagesWide = XmlConvert.ToInt32(A_0.Value);
				A_0.Skip();
				num2 = 58;
				continue;
			case 21:
				goto IL_035D;
			case 22:
				num2 = 13;
				continue;
			case 23:
				xlsPageSetup.Draft = true;
				num2 = 72;
				continue;
			case 24:
				goto IL_0993;
			case 25:
				A_1.PageSetup.Order = OrderType.OverThenDown;
				num2 = 76;
				continue;
			case 26:
				goto IL_0993;
			case 27:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("䰸䤺匼Ծ㉀⁂ⵄ≆⑈⩊㹌扎㱐㩒㙔╖㙘⡚㉜㥞ᕠ乢٤ࡦѨ兪ɬ८ᝰ\u1a72ᙴቶ䍸Ṻռ᱾\ue480\uef82", num))
				{
					num2 = 68;
					continue;
				}
				goto IL_03AA;
			case 28:
				num2 = 44;
				continue;
			case 29:
				goto IL_02AA;
			case 30:
				num2 = 48;
				continue;
			case 31:
				return;
			case 32:
				if (A_1 == null)
				{
					num2 = 39;
					continue;
				}
				A_0.MoveToElement();
				num2 = 6;
				continue;
			case 33:
				if (A_0.LocalName == RecordTableEnumerator.b("焸吺似嘾㭀ⱂ⭄㍆⡈❊Ὄ⩎≐㱒㥔≖ⵘ㉚㉜ㅞ", num))
				{
					num2 = 28;
					continue;
				}
				goto IL_02F7;
			case 34:
				num2 = 11;
				continue;
			case 35:
				A_0.Read();
				xlsPageSetup.PaperSize = (PaperSizeType)XmlConvert.ToInt16(A_0.Value);
				A_0.Skip();
				num2 = 71;
				continue;
			case 36:
				if (A_0.LocalName == RecordTableEnumerator.b("紸䤺尼夾㕀ቂい♆╈≊㥌㙎", num))
				{
					num2 = 53;
					continue;
				}
				goto IL_09BB;
			case 37:
			{
				int num3;
				xlsPageSetup.PrintComments = (PrintCommentType)num3;
				num2 = 16;
				continue;
			}
			case 38:
				if (A_0.LocalName == RecordTableEnumerator.b("椸䤺吼儾㕀ق㝄㕆♈㥊㹌", num))
				{
					num2 = 60;
					continue;
				}
				goto IL_02AA;
			case 39:
				goto IL_069D;
			case 40:
				if (A_0.LocalName == RecordTableEnumerator.b("笸场尼尾⩀ɂ⭄⍆Ṉ⍊\u244c㭎㑐", num))
				{
					num2 = 80;
					continue;
				}
				goto IL_0A57;
			case 41:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("䰸䤺匼Ծ㉀⁂ⵄ≆⑈⩊㹌扎㱐㩒㙔╖㙘⡚㉜㥞ᕠ乢٤ࡦѨ兪ɬ८ᝰ\u1a72ᙴቶ䍸Ṻռ᱾\ue480\uef82", num))
				{
					num2 = 51;
					continue;
				}
				goto IL_02AA;
			case 42:
				A_0.Read();
				xlsPageSetup.Zoom = XmlConvert.ToInt32(A_0.Value);
				A_0.Skip();
				num2 = 19;
				continue;
			case 43:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("䰸䤺匼Ծ㉀⁂ⵄ≆⑈⩊㹌扎㱐㩒㙔╖㙘⡚㉜㥞ᕠ乢٤ࡦѨ兪ɬ८ᝰ\u1a72ᙴቶ䍸Ṻռ᱾\ue480\uef82", num))
				{
					num2 = 2;
					continue;
				}
				goto IL_062C;
			case 44:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("䰸䤺匼Ծ㉀⁂ⵄ≆⑈⩊㹌扎㱐㩒㙔╖㙘⡚㉜㥞ᕠ乢٤ࡦѨ兪ɬ८ᝰ\u1a72ᙴቶ䍸Ṻռ᱾\ue480\uef82", num))
				{
					num2 = 66;
					continue;
				}
				goto IL_02F7;
			case 45:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("䰸䤺匼Ծ㉀⁂ⵄ≆⑈⩊㹌扎㱐㩒㙔╖㙘⡚㉜㥞ᕠ乢٤ࡦѨ兪ɬ८ᝰ\u1a72ᙴቶ䍸Ṻռ᱾\ue480\uef82", num))
				{
					num2 = 35;
					continue;
				}
				goto IL_059A;
			case 46:
				goto IL_0A57;
			case 47:
				num2 = 57;
				continue;
			case 48:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("䰸䤺匼Ծ㉀⁂ⵄ≆⑈⩊㹌扎㱐㩒㙔╖㙘⡚㉜㥞ᕠ乢٤ࡦѨ兪ɬ८ᝰ\u1a72ᙴቶ䍸Ṻռ᱾\ue480\uef82", num))
				{
					num2 = 25;
					continue;
				}
				goto IL_0347;
			case 50:
				goto IL_03AA;
			case 51:
			{
				A_0.Read();
				int num4 = Array.IndexOf<string>(sprỉ.\u17EE, A_0.Value);
				num2 = 52;
				continue;
			}
			case 52:
			{
				int num4;
				if (num4 != -1)
				{
					num2 = 14;
					continue;
				}
				goto IL_0452;
			}
			case 53:
				num2 = 75;
				continue;
			case 54:
				goto IL_0171;
			case 55:
				if (A_0.LocalName == RecordTableEnumerator.b("缸刺䤼眾⑀⩂≄⽆㵈", num))
				{
					num2 = 34;
					continue;
				}
				goto IL_035D;
			case 56:
				num2 = 10;
				continue;
			case 57:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("䰸䤺匼Ծ㉀⁂ⵄ≆⑈⩊㹌扎㱐㩒㙔╖㙘⡚㉜㥞ᕠ乢٤ࡦѨ兪ɬ८ᝰ\u1a72ᙴቶ䍸Ṻռ᱾\ue480\uef82", num))
				{
					num2 = 20;
					continue;
				}
				goto IL_07BE;
			case 58:
				goto IL_07BE;
			case 59:
				return;
			case 60:
				num2 = 41;
				continue;
			case 61:
				num2 = 64;
				continue;
			case 62:
				if (A_0.LocalName == RecordTableEnumerator.b("欸吺䨼簾⹀⽂\u0d44≆⡈⽊\u244cⅎ㙐⁒", num))
				{
					num2 = 61;
					continue;
				}
				goto IL_08B1;
			case 63:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 59;
					continue;
				}
				num2 = 4;
				continue;
			case 64:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("䰸䤺匼Ծ㉀⁂ⵄ≆⑈⩊㹌扎㱐㩒㙔╖㙘⡚㉜㥞ᕠ乢٤ࡦѨ兪ɬ८ᝰ\u1a72ᙴቶ䍸Ṻռ᱾\ue480\uef82", num))
				{
					num2 = 67;
					continue;
				}
				goto IL_08B1;
			case 65:
				if (A_0.LocalName == RecordTableEnumerator.b("樸堺尼匾⑀", num))
				{
					num2 = 56;
					continue;
				}
				goto IL_087B;
			case 66:
				A_0.Read();
				xlsPageSetup.PrintQuality = XmlConvert.ToInt32(A_0.Value);
				A_0.Skip();
				num2 = 3;
				continue;
			case 67:
				xlsPageSetup.IsPrintGridlines = true;
				num2 = 8;
				continue;
			case 68:
				A_0.Read();
				xlsPageSetup.Copies = XmlConvert.ToInt32(A_0.Value);
				A_0.Read();
				if (true)
				{
				}
				num2 = 50;
				continue;
			case 69:
				goto IL_062C;
			case 70:
				goto IL_01FF;
			case 71:
				goto IL_059A;
			case 72:
				goto IL_09BB;
			case 73:
				xlsPageSetup.BlackAndWhite = true;
				num2 = 46;
				continue;
			case 74:
				goto IL_0452;
			case 75:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("䰸䤺匼Ծ㉀⁂ⵄ≆⑈⩊㹌扎㱐㩒㙔╖㙘⡚㉜㥞ᕠ乢٤ࡦѨ兪ɬ८ᝰ\u1a72ᙴቶ䍸Ṻռ᱾\ue480\uef82", num))
				{
					num2 = 23;
					continue;
				}
				goto IL_09BB;
			case 76:
				goto IL_0347;
			case 77:
				num2 = 27;
				continue;
			case 78:
				if (A_0.LocalName == RecordTableEnumerator.b("縸䤺吼嬾ⵀ⩂⭄≆㩈", num))
				{
					num2 = 15;
					continue;
				}
				goto IL_062C;
			case 79:
				if (A_0.LocalName == RecordTableEnumerator.b("椸娺䴼娾㍀၂ⱄ㵆ⱈɊ⍌⭎㑐⭒", num))
				{
					num2 = 7;
					continue;
				}
				goto IL_059A;
			case 80:
				num2 = 18;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 54;
				continue;
			}
			num2 = 32;
			continue;
			IL_01FF:
			num2 = 38;
			continue;
			IL_02AA:
			num2 = 9;
			continue;
			IL_02F7:
			num2 = 79;
			continue;
			IL_0347:
			A_0.Skip();
			num2 = 26;
			continue;
			IL_035D:
			num2 = 65;
			continue;
			IL_03AA:
			num2 = 33;
			continue;
			IL_0452:
			A_0.Skip();
			num2 = 29;
			continue;
			IL_047F:
			A_0.Read();
			xlsPageSetup.FitToPagesTall = XmlConvert.ToInt32(A_0.Value);
			A_0.Skip();
			num2 = 21;
			continue;
			IL_062C:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_047F;
			default:
				if (false)
				{
				}
				num2 = 40;
				continue;
			}
			IL_059A:
			num2 = 0;
			continue;
			IL_07BE:
			num2 = 55;
			continue;
			IL_082E:
			A_0.Skip();
			num2 = 70;
			continue;
			IL_087B:
			num2 = 78;
			continue;
			IL_08B1:
			num2 = 17;
			continue;
			IL_0993:
			num2 = 63;
			continue;
			IL_09BB:
			num2 = 62;
			continue;
			IL_0A57:
			num2 = 36;
		}
		IL_0171:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬸帺尼嬾⑀ㅂ", num));
		IL_069D:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨸区堼娾㕀", num));
	}

	// Token: 0x06003EDF RID: 16095 RVA: 0x002363E0 File Offset: 0x002353E0
	private void ᜁ(XmlReader A_0, INameRanges A_1, int A_2)
	{
		int num = 14;
		int num2 = 14;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_015D;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0150;
				default:
					goto IL_008D;
				}
				break;
			case 2:
				goto IL_015B;
			case 3:
				num2 = 17;
				continue;
			case 4:
				if (A_1 == null)
				{
					goto IL_0150;
				}
				num2 = 18;
				continue;
			case 5:
				goto IL_0098;
			case 6:
				this.ᜀ(A_0, A_1, A_2);
				num2 = 5;
				continue;
			case 7:
			{
				INamedRange namedRange;
				if (namedRange != null)
				{
					num2 = 15;
					continue;
				}
				return;
			}
			case 8:
			{
				IWorksheet parentWorksheet;
				if (parentWorksheet != null)
				{
					num2 = 11;
					continue;
				}
				return;
			}
			case 9:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 10;
					continue;
				}
				num2 = 16;
				continue;
			case 10:
			{
				INamedRange namedRange = A_1[RecordTableEnumerator.b("\u1b43Eⅇ♉㡋⭍≏ᙑ㕓≕㥗㡙㵛ⵝ՟", num)];
				IWorksheet parentWorksheet = A_1.ParentWorksheet;
				num2 = 7;
				continue;
			}
			case 11:
			{
				if (true)
				{
				}
				INamedRange namedRange;
				IWorksheet parentWorksheet;
				parentWorksheet.AutoFilters.Range = namedRange.RefersToRange;
				num2 = 19;
				continue;
			}
			case 12:
				return;
			case 13:
				goto IL_015D;
			case 15:
				num2 = 8;
				continue;
			case 16:
				if (A_0.LocalName == RecordTableEnumerator.b("\u0a43❅╇⽉⡋ᱍㅏ㱑㍓㍕", num))
				{
					num2 = 3;
					continue;
				}
				goto IL_0098;
			case 17:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("ㅃ㑅♇灉㽋ⵍ㡏㝑㥓㝕⭗睙ㅛ㝝\u035fၡ\u0b63ᕥݧ౩ᡫ䍭፯ᵱᥳ䱵\u1777ᱹ\u1a7b\u177d\ue37f\ue781뺃\uf585\uf887\uf889\ue98b\uef8d\uf48f\ue191ﲓ\uf395ﶗ\uee99", num))
				{
					num2 = 6;
					continue;
				}
				goto IL_0098;
			case 18:
				if (A_0.IsEmptyElement)
				{
					num2 = 12;
					continue;
				}
				A_0.Read();
				num2 = 0;
				continue;
			case 19:
				goto IL_019E;
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			num2 = 4;
			continue;
			IL_0098:
			A_0.Skip();
			num2 = 13;
			continue;
			IL_0150:
			num2 = 2;
			continue;
			IL_015D:
			num2 = 9;
		}
		IL_008D:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("㙃⍅⥇⹉⥋㱍", num));
		IL_015B:
		throw new ArgumentNullException(RecordTableEnumerator.b("⩃❅╇⽉㽋\u0d4d㽏㹑㡓", num));
		IL_019E:;
	}

	// Token: 0x06003EE0 RID: 16096 RVA: 0x00236654 File Offset: 0x00235654
	private void ᜀ(XmlReader A_0, INameRanges A_1, int A_2)
	{
		int num = 7;
		int num2 = 11;
		string text;
		XlsName xlsName;
		for (;;)
		{
			sprῚ sprῚ;
			switch (num2)
			{
			case 0:
				goto IL_00AC;
			case 1:
				if (text[0] == '=')
				{
					num2 = 7;
					continue;
				}
				goto IL_022D;
			case 2:
				goto IL_0054;
			case 3:
				goto IL_0214;
			case 4:
				sprῚ.ᜂ(XmlConvert.ToBoolean(A_0.Value));
				num2 = 5;
				continue;
			case 5:
				goto IL_00B1;
			case 6:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("甼嘾╀❂⁄⥆", num), RecordTableEnumerator.b("䠼䴾⽀祂㙄⑆ⅈ⹊⁌⹎≐繒㡔㹖㩘⥚㉜ⱞ\u0e60բᅤ䩦੨Ѫl啮Ṱᕲ፴Ṷ\u1a78Ṻ䝼౾\uf180\uf182\ue084\ue686\ued88\uf88a\ue58c\uea8e\uf490\ue792", num)))
				{
					num2 = 4;
					continue;
				}
				goto IL_00B1;
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007C;
				}
				if (false)
				{
				}
				text = A_0.Value.Substring(1);
				num2 = 9;
				continue;
			case 8:
				if (A_2 < 0)
				{
					num2 = 3;
					continue;
				}
				sprῚ = (sprῚ)spr\u175E.ᜀ(TBIFFRecord.Name);
				num2 = 6;
				continue;
			case 9:
				goto IL_01F8;
			case 10:
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 8;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			num2 = 10;
			continue;
			IL_00B1:
			A_0.MoveToAttribute(RecordTableEnumerator.b("猼帾ⱀ♂", num), RecordTableEnumerator.b("䠼䴾⽀祂㙄⑆ⅈ⹊⁌⹎≐繒㡔㹖㩘⥚㉜ⱞ\u0e60բᅤ䩦੨Ѫl啮Ṱᕲ፴Ṷ\u1a78Ṻ䝼౾\uf180\uf182\ue084\ue686\ued88\uf88a\ue58c\uea8e\uf490\ue792", num));
			sprῚ.ᜆ(A_0.Value);
			A_0.MoveToAttribute(RecordTableEnumerator.b("漼娾❀♂㝄㑆ᵈ⑊", num), RecordTableEnumerator.b("䠼䴾⽀祂㙄⑆ⅈ⹊⁌⹎≐繒㡔㹖㩘⥚㉜ⱞ\u0e60բᅤ䩦੨Ѫl啮Ṱᕲ፴Ṷ\u1a78Ṻ䝼౾\uf180\uf182\ue084\ue686\ued88\uf88a\ue58c\uea8e\uf490\ue792", num));
			this.\u1719.Add(A_0.Value);
			sprῚ.ᜀ((ushort)A_2);
			xlsName = new XlsName(base.ReservedHandle, A_1, sprῚ);
			text = A_0.Value;
			num2 = 1;
		}
		IL_0054:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("似娾\u2040❂⁄㕆", num));
		IL_007C:
		throw new ArgumentNullException(RecordTableEnumerator.b("丼圾⑀♂ㅄๆ❈⽊⡌㝎", num));
		IL_00AC:
		throw new ArgumentNullException(RecordTableEnumerator.b("匼帾ⱀ♂㙄ц♈❊⅌", num));
		IL_01F8:
		goto IL_022D;
		IL_0214:
		goto IL_007C;
		IL_022D:
		xlsName.ᜀ(this.\u171B.ᜀ(text, null, null, 0, 0, true));
		A_1.Add(xlsName);
		A_0.MoveToElement();
	}

	// Token: 0x06003EE1 RID: 16097 RVA: 0x002368B4 File Offset: 0x002358B4
	private void ᜀ(XmlReader A_0, XlsComment A_1, int A_2)
	{
		int num = 9;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0116;
			case 1:
				if (A_0.LocalName == RecordTableEnumerator.b("笾\u2040㝂⑄", num))
				{
					num2 = 15;
					continue;
				}
				goto IL_01D0;
			case 2:
				goto IL_0292;
			case 3:
				goto IL_012C;
			case 4:
				return;
			case 5:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("績㑀㝂ⵄ⡆㭈", num), RecordTableEnumerator.b("䨾㍀ⵂ罄㑆⩈⍊⡌≎ぐ⁒硔㩖じ㡚⽜ぞበ\u0c62\u0364፦䑨ࡪɬɮ䭰ᱲ፴ᅶၸ\u187a\u187c䕾\uf280\uf382\uf784\ue286\ue888\uef8aﺌ\ue78e\uf490\uf692\ue194", num)))
				{
					num2 = 11;
					continue;
				}
				goto IL_0253;
			case 7:
				goto IL_0083;
			case 8:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("氾⥀ⱂ㉄ن╈㱊ⱌ㙎≐", num), RecordTableEnumerator.b("䨾㍀ⵂ罄㑆⩈⍊⡌≎ぐ⁒硔㩖じ㡚⽜ぞበ\u0c62\u0364፦䑨ࡪɬɮ䭰ᱲ፴ᅶၸ\u187a\u187c䕾\uf280\uf382\uf784\ue286\ue888\uef8aﺌ\ue78e\uf490\uf692\ue194", num)))
				{
					num2 = 20;
					continue;
				}
				goto IL_0292;
			case 9:
				goto IL_01D0;
			case 10:
			{
				spr\u223A spr_u223A = ((RichTextString)A_1.RichText).TextObject;
				this.ᜁ(A_0, A_2, spr_u223A);
				num2 = 9;
				continue;
			}
			case 11:
				A_1.Author = A_0.Value;
				num2 = 17;
				continue;
			case 12:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("䨾㍀ⵂ罄㑆⩈⍊⡌≎ぐ⁒硔㩖じ㡚⽜ぞበ\u0c62\u0364፦䑨ࡪɬɮ䭰ᱲ፴ᅶၸ\u187a\u187c䕾\uf280\uf382\uf784\ue286\ue888\uef8aﺌ\ue78e\uf490\uf692\ue194", num))
				{
					num2 = 10;
					continue;
				}
				goto IL_01D0;
			case 13:
				goto IL_012C;
			case 14:
				return;
			case 15:
				num2 = 12;
				continue;
			case 16:
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01D0;
				default:
					if (false)
					{
					}
					num2 = 5;
					continue;
				}
				break;
			case 17:
				goto IL_0253;
			case 18:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 4;
					continue;
				}
				num2 = 1;
				continue;
			case 19:
				if (A_0.IsEmptyElement)
				{
					num2 = 14;
					continue;
				}
				A_0.Read();
				num2 = 3;
				continue;
			case 20:
				A_1.IsVisible = XmlConvert.ToBoolean(A_0.Value);
				num2 = 2;
				continue;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 7;
				continue;
			}
			num2 = 16;
			continue;
			IL_012C:
			num2 = 18;
			continue;
			IL_01D0:
			A_0.Skip();
			num2 = 13;
			continue;
			IL_0253:
			num2 = 8;
			continue;
			IL_0292:
			A_1.ShapeType = ExcelShapeType.Comment;
			A_0.MoveToElement();
			num2 = 19;
		}
		IL_0083:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴾⑀≂⅄≆㭈", num));
		IL_0116:
		throw new ArgumentNullException(RecordTableEnumerator.b("尾⹀⹂⡄≆❈㽊", num));
	}

	// Token: 0x06003EE2 RID: 16098 RVA: 0x00236B88 File Offset: 0x00235B88
	private void ᜁ(XmlReader A_0, int A_1, spr\u223A A_2)
	{
		int num = 13;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				return;
			case 2:
				goto IL_003E;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0086;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					if (A_0.IsEmptyElement)
					{
						num2 = 1;
						continue;
					}
					goto IL_009A;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 2;
			}
			else
			{
				A_0.MoveToElement();
				num2 = 3;
			}
		}
		IL_003E:
		IL_0086:
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅂ⁄♆ⵈ⹊㽌", num));
		IL_009A:
		this.ᜀ(A_0, A_1, A_2);
	}

	// Token: 0x06003EE3 RID: 16099 RVA: 0x00236C3C File Offset: 0x00235C3C
	public void ᜄ(XmlReader A_0, XlsWorkbook A_1)
	{
		int num = 11;
		int num2 = 17;
		for (;;)
		{
			bool flag;
			bool flag2;
			bool flag3;
			bool flag4;
			bool flag5;
			bool flag6;
			switch (num2)
			{
			case 0:
				flag = true;
				goto IL_0325;
			case 1:
				goto IL_044B;
			case 2:
				flag2 = A_0.NodeType != XmlNodeType.ProcessingInstruction;
				goto IL_034A;
			case 3:
				goto IL_03DC;
			case 4:
				goto IL_0336;
			case 5:
				if (!flag3)
				{
					num2 = 18;
					continue;
				}
				num2 = 26;
				continue;
			case 6:
				goto IL_044B;
			case 7:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 25;
					continue;
				}
				num2 = 30;
				continue;
			case 8:
				flag4 = !(XmlConvert.DecodeName(A_0.Value) == RecordTableEnumerator.b("ㅀㅂ⩄⁆⁈⽊灌济ᑐ⭒㙔㉖㕘畚\u0e5c㝞Ѡ٢ᅤ䕦", num));
				goto IL_028C;
			case 9:
				if (!A_0.EOF)
				{
					num2 = 41;
					continue;
				}
				flag3 = true;
				num2 = 32;
				continue;
			case 10:
				if (!flag3)
				{
					num2 = 33;
					continue;
				}
				num2 = 36;
				continue;
			case 11:
				flag5 = true;
				goto IL_0493;
			case 12:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("㝀♂㝄㑆⁈⑊⍌", num)))
				{
					num2 = 27;
					continue;
				}
				goto IL_044B;
			case 13:
				goto IL_03F8;
			case 14:
				goto IL_03DC;
			case 15:
				flag5 = !(A_0.Name == RecordTableEnumerator.b("㥀⹂⥄", num));
				goto IL_0493;
			case 16:
				goto IL_00F1;
			case 18:
				num2 = 21;
				continue;
			case 19:
				goto IL_01EF;
			case 20:
				if (A_0.NodeType == XmlNodeType.Whitespace)
				{
					num2 = 4;
					continue;
				}
				goto IL_03A4;
			case 21:
				flag6 = !(A_0.Name == RecordTableEnumerator.b("ⱀあ⩄橆⡈㭊㵌⍎㡐げ㑔⍖じ㑚㍜", num));
				goto IL_03FD;
			case 22:
				num2 = 23;
				continue;
			case 23:
				flag = A_0.LocalName != RecordTableEnumerator.b("ᙀⱂ㝄ⱆ⭈⑊≌\u244e", num);
				goto IL_0325;
			case 24:
				if (!flag3)
				{
					num2 = 22;
					continue;
				}
				num2 = 0;
				continue;
			case 25:
				num2 = 24;
				continue;
			case 26:
				flag6 = true;
				goto IL_03FD;
			case 27:
				flag3 |= !(XmlConvert.DecodeName(A_0.Value) == RecordTableEnumerator.b("灀浂畄", num));
				num2 = 1;
				continue;
			case 28:
				if (flag3)
				{
					num2 = 13;
					continue;
				}
				goto IL_04C5;
			case 29:
				if (A_1 == null)
				{
					num2 = 19;
					continue;
				}
				flag3 = false;
				num2 = 35;
				continue;
			case 30:
				if (!flag3)
				{
					num2 = 38;
					continue;
				}
				num2 = 31;
				continue;
			case 31:
				flag2 = true;
				goto IL_034A;
			case 32:
				goto IL_03DC;
			case 33:
				num2 = 8;
				continue;
			case 34:
				num2 = 15;
				continue;
			case 35:
				if (!A_0.EOF)
				{
					num2 = 39;
					continue;
				}
				flag3 = true;
				num2 = 6;
				continue;
			case 36:
				flag4 = true;
				goto IL_028C;
			case 37:
				if (!flag3)
				{
					num2 = 34;
					continue;
				}
				num2 = 11;
				continue;
			case 38:
				num2 = 2;
				continue;
			case 39:
				A_0.Read();
				flag3 = A_0.NodeType != XmlNodeType.XmlDeclaration;
				num2 = 37;
				continue;
			case 40:
				goto IL_03A4;
			case 41:
				A_0.Read();
				num2 = 20;
				continue;
			}
			if (A_0 != null)
			{
				if (true)
				{
				}
				num2 = 29;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0336;
			default:
				if (false)
				{
				}
				num2 = 16;
				continue;
			}
			IL_028C:
			flag3 = flag4;
			num2 = 14;
			continue;
			IL_0325:
			flag3 = flag;
			num2 = 3;
			continue;
			IL_0336:
			A_0.Read();
			num2 = 40;
			continue;
			IL_034A:
			flag3 = flag2;
			num2 = 5;
			continue;
			IL_03A4:
			num2 = 7;
			continue;
			IL_03DC:
			num2 = 28;
			continue;
			IL_03FD:
			flag3 = flag6;
			num2 = 10;
			continue;
			IL_044B:
			num2 = 9;
			continue;
			IL_0493:
			flag3 = flag5;
			num2 = 12;
		}
		IL_00F1:
		throw new ArgumentNullException(RecordTableEnumerator.b("㍀♂⑄⍆ⱈ㥊", num));
		IL_01EF:
		throw new ArgumentNullException(RecordTableEnumerator.b("⍀ⱂ⩄ⱆ", num));
		IL_03F8:
		throw new spr\u23EE(RecordTableEnumerator.b("㉀㝂㝄⹆⩈㽊", num), RecordTableEnumerator.b("ࡀⵂ㍄♆╈≊⥌潎㝐㩒㥔㉖祘㵚㉜ⵞౠɢᅤ䥦", num));
		IL_04C5:
		this.ᜀ(A_0, A_1);
	}

	// Token: 0x06003EE4 RID: 16100 RVA: 0x00237118 File Offset: 0x00236118
	private void ᜀ(XmlReader A_0, XlsWorkbook A_1)
	{
		int num = 5;
		int num2 = 7;
		int num3;
		int num4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 6;
				continue;
			case 1:
				goto IL_012F;
			case 2:
				this.ᜁ(A_0, A_1.Names, 0);
				num2 = 32;
				continue;
			case 3:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("为似儾筀あ♄⽆ⱈ♊ⱌ㱎籐㹒㱔㑖⭘㑚⹜ぞݠᝢ䡤Ѧ٨٪坬nᝰᕲᱴᑶᱸ䅺\u187cݾ\ue280\ue682\ue984", num))
				{
					num2 = 13;
					continue;
				}
				goto IL_0437;
			case 4:
			{
				bool flag;
				if (!flag)
				{
					num2 = 9;
					continue;
				}
				goto IL_0691;
			}
			case 5:
				if (A_0.LocalName == RecordTableEnumerator.b("紺吼䴾㉀㝂ፄ⹆㩈≊⽌⍎㑐R㵔㉖㱘⽚", num))
				{
					num2 = 0;
					continue;
				}
				goto IL_012F;
			case 6:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("为似儾筀あ♄⽆ⱈ♊ⱌ㱎籐㹒㱔㑖⭘㑚⹜ぞݠᝢ䡤Ѧ٨٪坬nᝰᕲᱴᑶᱸ䅺\u187cݾ\ue280\ue682\ue984", num))
				{
					num2 = 39;
					continue;
				}
				goto IL_012F;
			case 8:
				if (A_0.LocalName == RecordTableEnumerator.b("栺䤼䘾ⵀ♂㙄", num))
				{
					num2 = 15;
					continue;
				}
				goto IL_04F9;
			case 9:
				goto IL_068C;
			case 10:
				if (A_0.LocalName == RecordTableEnumerator.b("氺刼䴾⩀あⵄ≆ⱈ㽊", num))
				{
					num2 = 24;
					continue;
				}
				goto IL_00F6;
			case 11:
				if (A_0.LocalName == RecordTableEnumerator.b("稺帼䬾⡀㕂⁄ᑆⅈ⹊⡌㭎", num))
				{
					num2 = 26;
					continue;
				}
				goto IL_0437;
			case 12:
				num2 = 25;
				continue;
			case 13:
				A_0.Read();
				num3 = XmlConvert.ToInt32(A_0.Value);
				A_0.Skip();
				num2 = 14;
				continue;
			case 14:
				goto IL_0437;
			case 15:
				num2 = 18;
				continue;
			case 16:
				if (!(A_0.LocalName != RecordTableEnumerator.b("氺刼䴾⩀⅂⩄⡆≈", num)))
				{
					num2 = 12;
					continue;
				}
				goto IL_0361;
			case 17:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 45;
					continue;
				}
				num2 = 11;
				continue;
			case 18:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("为似儾筀あ♄⽆ⱈ♊ⱌ㱎籐㹒㱔㑖⭘㑚⹜ぞݠᝢ䡤Ѧ٨٪坬nᝰᕲᱴᑶᱸ䅺\u0e7c\u0f7e\uf380\ue682\ue484\ue386愈\ue38a\ue88c\uea8e\ue590", num))
				{
					num2 = 36;
					continue;
				}
				goto IL_04F9;
			case 19:
				goto IL_0236;
			case 20:
				num2 = 4;
				continue;
			case 21:
				A_0.MoveToElement();
				num2 = 44;
				continue;
			case 22:
				A_0.Read();
				num2 = 37;
				continue;
			case 23:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("为似儾筀あ♄⽆ⱈ♊ⱌ㱎籐㹒㱔㑖⭘㑚⹜ぞݠᝢ䡤Ѧ٨٪坬nᝰᕲᱴᑶᱸ䅺\u0e7c\u0f7e\uf380\ue682\ue484\ue386愈\ue38a\ue88c\uea8e\ue590", num))
				{
					num2 = 41;
					continue;
				}
				goto IL_00F6;
			case 24:
				num2 = 23;
				continue;
			case 25:
			{
				if (A_0.IsEmptyElement)
				{
					num2 = 42;
					continue;
				}
				A_0.Read();
				bool flag = false;
				this.\u1719.Clear();
				num3 = 0;
				num4 = 0;
				num2 = 19;
				continue;
			}
			case 26:
				num2 = 3;
				continue;
			case 27:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 20;
					continue;
				}
				num2 = 40;
				continue;
			case 28:
				goto IL_04F9;
			case 29:
				goto IL_00F1;
			case 30:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("为似儾筀あ♄⽆ⱈ♊ⱌ㱎籐㹒㱔㑖⭘㑚⹜ぞݠᝢ䡤Ѧ٨٪坬nᝰᕲᱴᑶᱸ䅺\u0e7c\u0f7e\uf380\ue682\ue484\ue386愈\ue38a\ue88c\uea8e\ue590", num))
				{
					num2 = 2;
					continue;
				}
				goto IL_02C0;
			case 31:
				goto IL_060D;
			case 32:
				goto IL_02C0;
			case 33:
				if (A_0.LocalName == RecordTableEnumerator.b("町尼刾⑀あ", num))
				{
					num2 = 47;
					continue;
				}
				goto IL_02C0;
			case 34:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("为似儾筀あ♄⽆ⱈ♊ⱌ㱎籐㹒㱔㑖⭘㑚⹜ぞݠᝢ䡤Ѧ٨٪坬nᝰᕲᱴᑶᱸ䅺\u187cݾ\ue280\ue682\ue984", num))
				{
					num2 = 21;
					continue;
				}
				goto IL_0470;
			case 35:
				goto IL_0236;
			case 36:
				this.ᜂ(A_0, A_1);
				num2 = 28;
				continue;
			case 37:
				goto IL_064B;
			case 38:
				goto IL_00F6;
			case 39:
				A_0.Read();
				num4 = XmlConvert.ToInt32(A_0.Value);
				A_0.Skip();
				num2 = 1;
				continue;
			case 40:
				if (A_0.LocalName == RecordTableEnumerator.b("縺䔼尾⑀⽂ቄ⡆㭈⁊⽌⁎㹐㡒", num))
				{
					num2 = 43;
					continue;
				}
				goto IL_0470;
			case 41:
			{
				this.ᜃ(A_0, A_1);
				bool flag = true;
				goto IL_0226;
			}
			case 42:
				goto IL_03A4;
			case 43:
				num2 = 34;
				continue;
			case 44:
				if (!A_0.IsEmptyElement)
				{
					if (true)
					{
					}
					num2 = 22;
					continue;
				}
				goto IL_0470;
			case 45:
				goto IL_0470;
			case 46:
				goto IL_064B;
			case 47:
				num2 = 30;
				continue;
			case 48:
				if (A_1 == null)
				{
					num2 = 31;
					continue;
				}
				this.\u1718 = A_1;
				this.\u171B = new FormulaUtil(this.\u1718.AppImplementation, this.\u1718, NumberFormatInfo.InvariantInfo, ',', ';');
				A_0.MoveToContent();
				num2 = 16;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 29;
				continue;
			}
			num2 = 48;
			continue;
			IL_00F6:
			num2 = 8;
			continue;
			IL_012F:
			A_0.Skip();
			num2 = 46;
			continue;
			IL_0226:
			num2 = 38;
			continue;
			IL_02C0:
			A_0.Skip();
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0226;
			default:
				if (false)
				{
				}
				num2 = 35;
				continue;
			}
			IL_0236:
			num2 = 27;
			continue;
			IL_0437:
			num2 = 5;
			continue;
			IL_0470:
			num2 = 10;
			continue;
			IL_04F9:
			num2 = 33;
			continue;
			IL_064B:
			num2 = 17;
		}
		IL_00F1:
		throw new ArgumentNullException(RecordTableEnumerator.b("䤺堼帾╀♂㝄", num));
		IL_0361:
		throw new spr\u23EE(RecordTableEnumerator.b("夺刼倾⩀", num), RecordTableEnumerator.b("氺刼䴾⩀⅂⩄⡆≈歊⍌⁎㕐㙒畔㑖㡘㕚絜ㅞ\u0e60ᝢ䕤զ౨䭪୬nѰᵲᅴ奶", num));
		IL_03A4:
		goto IL_0361;
		IL_060D:
		throw new ArgumentNullException(RecordTableEnumerator.b("夺刼倾⩀", num));
		IL_068C:
		throw new spr\u23EE(RecordTableEnumerator.b("夺刼倾⩀", num), RecordTableEnumerator.b("氺刼䴾⩀あⵄ≆ⱈ㽊浌ⅎ㹐㝒ご睖㩘㩚㍜罞འ\u0c62ᅤ䝦୨\u0e6a䵬८Ṱٲ᭴፶坸", num));
		IL_0691:
		this.ᜁ(A_1);
		this.ᜀ(A_1);
		A_1.ActiveSheetIndex = num3;
		A_1.DisplayedTab = num4;
	}

	// Token: 0x06003EE5 RID: 16101 RVA: 0x002377D4 File Offset: 0x002367D4
	private spr\u192F ᜀ(sprᢖ A_0, string A_1, string A_2, string A_3)
	{
		int num = 16;
		int num2;
		spr\u192F spr_u192F;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0164:
			if (A_2 == null)
			{
				num2 = 2;
			}
			else
			{
				spr_u192F = (spr\u192F)A_0.ᜁ(0).\u1758();
				spr_u192F.ᜄ(spr_u192F.ᜎ().MaxXFCount);
				num2 = 3;
			}
			break;
		default:
			if (false)
			{
			}
			num2 = 9;
			break;
		}
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				goto IL_01CB;
			case 1:
			{
				int num3 = this.\u1717[A_3];
				spr\u192F spr_u192F2 = A_0.ᜁ(num3);
				spr_u192F = (spr\u192F)spr_u192F2.\u1758();
				spr_u192F.ᜄ(num3);
				num2 = 0;
				continue;
			}
			case 2:
				A_0.ᜁ(0);
				spr_u192F = (spr\u192F)this.\u1718.CreateExtFormat(false);
				num2 = 10;
				continue;
			case 3:
				goto IL_01CB;
			case 4:
				if (A_3 != null)
				{
					num2 = 1;
					continue;
				}
				num2 = 6;
				continue;
			case 5:
				goto IL_007A;
			case 6:
				goto IL_0164;
			case 7:
				goto IL_00C7;
			case 8:
				if (A_1 == RecordTableEnumerator.b("Ʌⵇⱉⵋ㭍㱏♑", num))
				{
					num2 = 7;
					continue;
				}
				num2 = 4;
				continue;
			case 10:
				goto IL_01CB;
			case 11:
				goto IL_01D6;
			}
			if (A_1 == "")
			{
				num2 = 5;
				continue;
			}
			num2 = 8;
			continue;
			IL_01CB:
			num2 = 11;
		}
		IL_007A:
		throw new spr\u23EE(RecordTableEnumerator.b("㕅㱇㍉⁋⭍", num), RecordTableEnumerator.b("ཅ♇㱉ⵋ≍㥏㙑瑓さㅗ㙙㥛繝\u065fൡᙣ\u0b65१ṩ䉫", num));
		IL_00C7:
		this.\u1717.Add(RecordTableEnumerator.b("Ʌⵇⱉⵋ㭍㱏♑", num), A_0.ᜀ().DefaultXFIndex);
		return A_0.ᜁ(0);
		IL_01D6:
		spr_u192F.ᜀ((A_2 == null || A_2 == RecordTableEnumerator.b("Ʌⵇⱉⵋ㭍㱏♑", num)) ? sprỶ.TXFType.XF_STYLE : sprỶ.TXFType.XF_CELL);
		return spr_u192F;
	}

	// Token: 0x06003EE6 RID: 16102 RVA: 0x002379E4 File Offset: 0x002369E4
	private void ᜀ(XlsWorkbook A_0, sprᢖ A_1, spr\u192F A_2, string A_3, string A_4)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			int num2 = 4;
			XlsStylesCollection xlsStylesCollection;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_1 == null)
					{
						num2 = 6;
						continue;
					}
					num2 = 9;
					continue;
				case 1:
					goto IL_01F9;
				case 2:
					if (A_2 == null)
					{
						num2 = 10;
						continue;
					}
					num2 = 0;
					continue;
				case 3:
					xlsStylesCollection = A_0.InnerStyles;
					num2 = 12;
					continue;
				case 5:
					if (A_2.\u171E() == sprỶ.TXFType.XF_CELL)
					{
						num2 = 3;
						continue;
					}
					return;
				case 6:
					goto IL_0219;
				case 7:
					A_2 = A_1.ᜁ(A_2);
					this.\u1717.Add(A_3, A_2.ᜌ());
					num2 = 5;
					continue;
				case 8:
					goto IL_0069;
				case 9:
					if (A_3 != RecordTableEnumerator.b("ń≆⽈⩊㡌⍎═", num))
					{
						num2 = 7;
						continue;
					}
					return;
				case 10:
					goto IL_00F3;
				case 11:
					goto IL_009C;
				case 12:
				{
					if (xlsStylesCollection.ᜁ(A_4))
					{
						num2 = 11;
						continue;
					}
					sprᬐ sprᬐ = (sprᬐ)spr\u175E.ᜀ(TBIFFRecord.Style);
					sprᬐ.ᜀ((ushort)A_2.ᜌ());
					sprᬐ.ᜀ(A_4);
					XlsStyle xlsStyle = base.AppImplementation.ᜀ(A_0, sprᬐ);
					xlsStylesCollection.Add(xlsStyle);
					num2 = 1;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 8;
				}
				else
				{
					num2 = 2;
				}
			}
			IL_0069:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("❄⡆♈⁊", num));
			IL_009C:
			XlsStyle xlsStyle2 = (XlsStyle)xlsStylesCollection[A_4];
			spr\u192F spr_u192F = A_1.ᜁ(xlsStyle2.Index);
			A_2.ᜇ(spr_u192F);
			AddtionalFormatWrapper addtionalFormatWrapper = (AddtionalFormatWrapper)xlsStylesCollection[A_4];
			addtionalFormatWrapper.UpdateFont();
			return;
			IL_00F3:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				break;
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("⍄⡆㭈♊ⱌ㭎", num));
			IL_01F9:
			return;
			IL_0219:
			throw new ArgumentNullException(RecordTableEnumerator.b("♄⡆╈❊", num));
		}
		}
	}

	// Token: 0x06003EE7 RID: 16103 RVA: 0x00237C34 File Offset: 0x00236C34
	private Color ᜀ(string A_0)
	{
		int num = 16;
		int num2 = 1;
		int num3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0095;
			case 2:
				if (A_0.Length == 0)
				{
					num2 = 5;
					continue;
				}
				if (true)
				{
				}
				num3 = A_0.IndexOf(RecordTableEnumerator.b("故", num));
				num2 = 3;
				continue;
			case 3:
				if (num3 != -1)
				{
					num2 = 0;
					continue;
				}
				goto IL_00E9;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00C9;
				default:
					if (false)
					{
					}
					num2 = 2;
					continue;
				}
				break;
			case 5:
				goto IL_00C9;
			}
			if (A_0 == null)
			{
				goto IL_0097;
			}
			num2 = 4;
		}
		IL_0095:
		A_0 = A_0.Substring(num3 + 1);
		int num4 = int.Parse(A_0, NumberStyles.HexNumber);
		return spr\u1D39.ᜀ(num4);
		IL_0097:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕅㱇㡉ཋ⅍㱏㵑♓", num));
		IL_00C9:
		goto IL_0097;
		IL_00E9:
		return Color.FromName(A_0);
	}

	// Token: 0x06003EE8 RID: 16104 RVA: 0x00237D30 File Offset: 0x00236D30
	private IFont ᜀ(IFont A_0, string A_1)
	{
		int num = 17;
		if (true)
		{
		}
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0095:
			A_0.IsSubscript = true;
			num2 = 1;
			break;
		default:
			if (false)
			{
			}
			num2 = 2;
			break;
		}
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00D6;
			case 1:
				goto IL_006A;
			case 3:
				A_0.IsSuperscript = true;
				num2 = 0;
				continue;
			case 4:
				goto IL_0068;
			case 5:
				if (A_1 == RecordTableEnumerator.b("ᑆ㱈⥊㹌ⱎ⍐㩒╔⍖", num))
				{
					num2 = 7;
					continue;
				}
				goto IL_006A;
			case 6:
				if (A_1 == RecordTableEnumerator.b("ᑆ㱈㭊⡌㵎≐げ❔㹖⥘⽚", num))
				{
					num2 = 3;
					continue;
				}
				return A_0;
			case 7:
				goto IL_0107;
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			num2 = 5;
			continue;
			IL_006A:
			num2 = 6;
		}
		IL_0068:
		throw new ArgumentNullException(RecordTableEnumerator.b("ⅆ♈╊㥌", num));
		IL_00D6:
		return A_0;
		IL_0107:
		goto IL_0095;
	}

	// Token: 0x06003EE9 RID: 16105 RVA: 0x00237E48 File Offset: 0x00236E48
	private void ᜀ(XmlSerializationCellType A_0, string A_1, XlsCellRecordCollection A_2, int A_3, int A_4, int A_5, spr\u223A A_6)
	{
		int num = 18;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch (A_0)
				{
				case XmlSerializationCellType.Number:
					goto IL_00D6;
				case XmlSerializationCellType.DateTime:
					goto IL_0054;
				case XmlSerializationCellType.Boolean:
					goto IL_007F;
				case XmlSerializationCellType.String:
					goto IL_015D;
				case XmlSerializationCellType.Error:
					goto IL_00E9;
				default:
					num2 = 6;
					continue;
				}
				break;
			case 1:
				if (A_1.Length == 0)
				{
					num2 = 4;
					continue;
				}
				goto IL_010B;
			case 2:
				num2 = 1;
				continue;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_010B;
				default:
					goto IL_00CE;
				}
				break;
			case 5:
				goto IL_0124;
			case 6:
				num2 = 8;
				continue;
			case 7:
				if (A_2 == null)
				{
					num2 = 5;
					continue;
				}
				num2 = 0;
				continue;
			case 8:
				goto IL_0079;
			}
			if (A_1 != null)
			{
				num2 = 2;
				continue;
			}
			return;
			IL_010B:
			num2 = 7;
		}
		IL_0054:
		DateTime dateTime = XmlConvert.ToDateTime(A_1, XmlDateTimeSerializationMode.Unspecified);
		double num3 = UtilityMethods.ᜀ(dateTime);
		A_2.SetNumberValue(A_3, A_4, num3, A_5);
		return;
		IL_0079:
		goto IL_015D;
		IL_007F:
		if (true)
		{
		}
		A_2.SetBooleanValue(A_3, A_4, XmlConvert.ToBoolean(A_1), A_5);
		return;
		IL_00CE:
		if (false)
		{
		}
		return;
		IL_00D6:
		A_2.SetNumberValue(A_3, A_4, XmlConvert.ToDouble(A_1), A_5);
		return;
		IL_00E9:
		A_2.SetErrorValue(A_3, A_4, A_1, A_5);
		return;
		IL_0124:
		throw new ArgumentNullException(RecordTableEnumerator.b("⭇⽉⁋≍⍏", num));
		IL_015D:
		A_2.ᜀ(A_3, A_4, A_5, A_6);
	}

	// Token: 0x06003EEA RID: 16106 RVA: 0x00237FC0 File Offset: 0x00236FC0
	private int ᜀ(XlsWorksheet A_0, string A_1)
	{
		int num = 19;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1.Length != 0)
				{
					num2 = 1;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005B;
				default:
					if (false)
					{
					}
					num2 = 3;
					continue;
				}
				break;
			case 1:
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				goto IL_00C6;
			case 2:
				goto IL_005B;
			case 3:
				goto IL_00A8;
			case 5:
				num2 = 0;
				continue;
			}
			if (A_1 == null)
			{
				goto IL_005D;
			}
			num2 = 5;
		}
		IL_005B:
		throw new ArgumentNullException(RecordTableEnumerator.b("㩈⍊⡌⩎═", num));
		IL_005D:
		throw new ArgumentNullException(RecordTableEnumerator.b("㩈㽊㽌᥎ぐ㽒\u2054㉖", num));
		IL_00A8:
		if (true)
		{
		}
		goto IL_005D;
		IL_00C6:
		sprᢖ sprᢖ = A_0.ParentWorkbook.InnerExtFormats;
		spr\u192F spr_u192F = sprᢖ.ᜁ(this.\u1717[A_1]);
		spr_u192F = spr_u192F.ᜭ();
		int num3 = spr_u192F.ᜌ();
		this.\u1717[A_1] = num3;
		return num3;
	}

	// Token: 0x06003EEB RID: 16107 RVA: 0x002380D0 File Offset: 0x002370D0
	private LineStyleType ᜀ(string A_0, string A_1)
	{
		int num = 17;
		for (;;)
		{
			IL_0009:
			int num2 = 1;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					num2 = 3;
					continue;
				case 2:
					if (A_0.Length == 0)
					{
						num2 = 8;
						continue;
					}
					num2 = 10;
					continue;
				case 3:
					if (A_1.Length == 0)
					{
						num2 = 7;
						continue;
					}
					num2 = 11;
					continue;
				case 4:
					return LineStyleType.None;
				case 5:
					goto IL_00B8;
				case 6:
					num2 = 2;
					continue;
				case 7:
					goto IL_0173;
				case 8:
					goto IL_011D;
				case 9:
					A_0 = A_1 + RecordTableEnumerator.b("杆", num) + A_0;
					num2 = 5;
					continue;
				case 10:
					if (A_1 != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_0090;
				case 11:
					if (A_1 != RecordTableEnumerator.b("睆", num))
					{
						num2 = 9;
						continue;
					}
					goto IL_00B8;
				case 12:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						if (num3 <= 0)
						{
							num2 = 4;
							continue;
						}
						return (LineStyleType)num3;
					}
					break;
				}
				if (A_0 != null)
				{
					if (true)
					{
					}
					num2 = 6;
					continue;
				}
				goto IL_00A4;
				IL_00B8:
				num3 = Array.IndexOf<string>(sprỉ.\u17EC, A_0);
				num2 = 12;
			}
		}
		IL_0090:
		throw new ArgumentNullException(RecordTableEnumerator.b("うⱈ≊⩌❎═", num));
		IL_00A4:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑆㵈㉊⅌⩎", num));
		IL_011D:
		goto IL_00A4;
		IL_0173:
		goto IL_0090;
	}

	// Token: 0x06003EEC RID: 16108 RVA: 0x00238274 File Offset: 0x00237274
	private void ᜁ(XlsWorkbook A_0)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num2 = 4;
			for (;;)
			{
				string text;
				int num3;
				int count;
				sprឦ sprឦ;
				sprῚ sprῚ;
				switch (num2)
				{
				case 0:
					goto IL_0106;
				case 1:
					goto IL_0066;
				case 2:
					goto IL_0106;
				case 3:
					if (text[0] != '=')
					{
						goto IL_006B;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 7;
						continue;
					}
					break;
				case 5:
					if (num3 >= count)
					{
						num2 = 8;
						continue;
					}
					sprῚ = sprឦ.ᜂ(num3);
					text = this.\u1719[num3];
					num2 = 3;
					continue;
				case 6:
					goto IL_006B;
				case 7:
					text = text.Substring(1);
					num2 = 6;
					continue;
				case 8:
					return;
				}
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				sprឦ = A_0.InnerNamesColection;
				num3 = 0;
				count = this.\u1719.Count;
				num2 = 0;
				continue;
				IL_006B:
				sprῚ.ᜀ(this.\u171B.ᜀ(text, null, null, 0, 0, true));
				num3++;
				num2 = 2;
				continue;
				IL_0106:
				num2 = 5;
			}
			IL_0066:
			throw new ArgumentNullException(RecordTableEnumerator.b("崾⹀ⱂ⹄", num));
		}
		}
	}

	// Token: 0x06003EED RID: 16109 RVA: 0x002383E8 File Offset: 0x002373E8
	private string ᜀ(XmlReader A_0, int A_1, spr\u223A A_2)
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			int num2 = 18;
			for (;;)
			{
				XlsFont xlsFont;
				XlsFontsCollection innerFonts;
				StringBuilder stringBuilder;
				switch (num2)
				{
				case 0:
					xlsFont = this.ᜀ(A_0, xlsFont.Clone(innerFonts), A_0.LocalName, true);
					num2 = 13;
					continue;
				case 1:
					xlsFont = this.ᜀ(A_0, xlsFont.Clone(innerFonts), A_0.LocalName, false);
					num2 = 5;
					continue;
				case 2:
					goto IL_00A5;
				case 3:
					num2 = 6;
					continue;
				case 4:
				{
					if (stringBuilder.Length <= 0)
					{
						num2 = 14;
						continue;
					}
					string text;
					return text;
				}
				case 5:
					goto IL_00CC;
				case 6:
					if (!(A_0.LocalName != RecordTableEnumerator.b("\u0d48⩊㥌⹎", num)))
					{
						num2 = 16;
						continue;
					}
					goto IL_00F6;
				case 7:
					goto IL_00A5;
				case 8:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 1;
						continue;
					}
					goto IL_00CC;
				case 9:
					goto IL_00A0;
				case 10:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 3;
						continue;
					}
					goto IL_00F6;
				case 11:
					xlsFont = (XlsFont)innerFonts.Add(xlsFont);
					A_2.ᜇ().Add(stringBuilder.Length, xlsFont.Index);
					stringBuilder.Append(A_0.Value);
					num2 = 15;
					continue;
				case 12:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 0;
						continue;
					}
					goto IL_01BB;
				case 13:
					goto IL_01BB;
				case 14:
					goto IL_0156;
				case 15:
					goto IL_02C3;
				case 16:
				{
					string text2;
					A_2.ᜁ(text2 = stringBuilder.ToString());
					string text = text2;
					num2 = 4;
					continue;
				}
				case 17:
					if (A_0.NodeType == XmlNodeType.Text)
					{
						goto IL_010E;
					}
					goto IL_02C3;
				case 18:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_010E;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				}
				if (A_0 == null)
				{
					num2 = 9;
					continue;
				}
				innerFonts = this.\u1718.InnerFonts;
				int num3 = this.\u1718.InnerExtFormats.ᜁ(A_1).\u173B();
				xlsFont = (XlsFont)innerFonts[num3];
				stringBuilder = new StringBuilder();
				xlsFont = xlsFont.Clone(this.\u1718.InnerFonts);
				A_0.Read();
				num2 = 2;
				continue;
				IL_00A5:
				num2 = 10;
				continue;
				IL_00CC:
				num2 = 12;
				continue;
				IL_00F6:
				num2 = 17;
				continue;
				IL_010E:
				num2 = 11;
				continue;
				IL_01BB:
				if (true)
				{
				}
				A_0.Read();
				num2 = 7;
				continue;
				IL_02C3:
				num2 = 8;
			}
			IL_00A0:
			throw new ArgumentNullException(RecordTableEnumerator.b("㭈⹊ⱌ⭎㑐⅒", num));
			IL_0156:
			return null;
		}
		}
	}

	// Token: 0x06003EEE RID: 16110 RVA: 0x002386E4 File Offset: 0x002376E4
	private XlsFont ᜀ(XmlReader A_0, XlsFont A_1, string A_2, bool A_3)
	{
		int num = 2;
		int num2 = 7;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_025A;
				default:
					if (false)
					{
					}
					if (spr\u22D2.ᝉ == null)
					{
						num2 = 16;
						continue;
					}
					goto IL_02FE;
				}
				break;
			case 1:
				num2 = 0;
				continue;
			case 2:
				num2 = 21;
				continue;
			case 3:
				num2 = 20;
				continue;
			case 4:
				return A_1;
			case 5:
				return A_1;
			case 6:
				goto IL_007C;
			case 8:
				if (A_2 != null)
				{
					num2 = 1;
					continue;
				}
				return A_1;
			case 9:
				return A_1;
			case 10:
				return A_1;
			case 11:
				if (A_0 == null)
				{
					num2 = 19;
					continue;
				}
				if (true)
				{
				}
				num2 = 8;
				continue;
			case 12:
				goto IL_00AB;
			case 13:
				goto IL_02FE;
			case 14:
				return A_1;
			case 15:
				return A_1;
			case 16:
				spr\u22D2.ᝉ = new Dictionary<string, int>(7)
				{
					{
						RecordTableEnumerator.b("稷", num),
						0
					},
					{
						RecordTableEnumerator.b("焷", num),
						1
					},
					{
						RecordTableEnumerator.b("洷", num),
						2
					},
					{
						RecordTableEnumerator.b("欷伹帻", num),
						3
					},
					{
						RecordTableEnumerator.b("欷伹䰻", num),
						4
					},
					{
						RecordTableEnumerator.b("欷", num),
						5
					},
					{
						RecordTableEnumerator.b("縷唹刻䨽", num),
						6
					}
				};
				num2 = 13;
				continue;
			case 17:
			{
				int num3;
				if (spr\u22D2.ᝉ.TryGetValue(A_2, out num3))
				{
					num2 = 2;
					continue;
				}
				return A_1;
			}
			case 18:
				A_1.Underline = (A_3 ? FontUnderlineType.None : FontUnderlineType.Single);
				num2 = 4;
				continue;
			case 19:
				goto IL_00CC;
			case 20:
				return A_1;
			case 21:
			{
				int num3;
				switch (num3)
				{
				case 0:
					A_1.IsBold = !A_3;
					goto IL_025A;
				case 1:
					A_1.IsItalic = !A_3;
					num2 = 10;
					continue;
				case 2:
					num2 = 18;
					continue;
				case 3:
					A_1.IsSubscript = !A_3;
					num2 = 12;
					continue;
				case 4:
					A_1.IsSuperscript = !A_3;
					num2 = 14;
					continue;
				case 5:
					A_1.IsStrikethrough = !A_3;
					num2 = 15;
					continue;
				case 6:
					A_1 = this.ᜀ(A_0, A_1);
					num2 = 9;
					continue;
				default:
					num2 = 3;
					continue;
				}
				break;
			}
			}
			if (A_1 == null)
			{
				num2 = 6;
				continue;
			}
			num2 = 11;
			continue;
			IL_025A:
			num2 = 5;
			continue;
			IL_02FE:
			num2 = 17;
		}
		IL_007C:
		throw new ArgumentNullException(RecordTableEnumerator.b("帷唹刻䨽", num));
		IL_00AB:
		return A_1;
		IL_00CC:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨷弹崻娽┿ぁ", num));
	}

	// Token: 0x06003EEF RID: 16111 RVA: 0x00238A24 File Offset: 0x00237A24
	private XlsFont ᜀ(XmlReader A_0, XlsFont A_1)
	{
		int num = 14;
		int num2 = 7;
		for (;;)
		{
			int num3;
			int attributeCount;
			switch (num2)
			{
			case 0:
				if (A_0.LocalName == RecordTableEnumerator.b("Ƀ❅⭇⽉", num))
				{
					num2 = 13;
					continue;
				}
				goto IL_00EA;
			case 1:
				goto IL_014D;
			case 2:
				if (!(A_0.LocalName == RecordTableEnumerator.b("\u0743⥅⑇╉㹋", num)))
				{
					goto IL_00A3;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0106;
				default:
					if (false)
					{
					}
					num2 = 16;
					continue;
				}
				break;
			case 3:
				goto IL_00A3;
			case 4:
				goto IL_0070;
			case 5:
				A_1.Size = (double)XmlConvert.ToInt32(A_0.Value);
				if (true)
				{
				}
				num2 = 4;
				continue;
			case 6:
				goto IL_0117;
			case 8:
				goto IL_006B;
			case 9:
				goto IL_0106;
			case 10:
				goto IL_014D;
			case 11:
				goto IL_00EA;
			case 12:
				if (A_0.LocalName == RecordTableEnumerator.b("ᝃ⽅㉇⽉", num))
				{
					num2 = 5;
					continue;
				}
				goto IL_0070;
			case 13:
				A_1.FontName = A_0.Value;
				num2 = 11;
				continue;
			case 14:
				if (num3 >= attributeCount)
				{
					num2 = 15;
					continue;
				}
				A_0.MoveToAttribute(num3);
				num2 = 2;
				continue;
			case 15:
				goto IL_0167;
			case 16:
				A_1.Color = this.ᜀ(A_0.Value);
				num2 = 3;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 8;
				continue;
			}
			num2 = 9;
			continue;
			IL_0070:
			num2 = 0;
			continue;
			IL_00A3:
			num2 = 12;
			continue;
			IL_00EA:
			num3++;
			num2 = 10;
			continue;
			IL_0106:
			if (A_1 == null)
			{
				num2 = 6;
				continue;
			}
			A_1.Color = spr\u1D39.ᜀ;
			A_1.Size = 10.0;
			num3 = 0;
			attributeCount = A_0.AttributeCount;
			num2 = 1;
			continue;
			IL_014D:
			num2 = 14;
		}
		IL_006B:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙃⍅⥇⹉⥋㱍", num));
		IL_0117:
		throw new ArgumentNullException(RecordTableEnumerator.b("≃⥅♇㹉", num));
		IL_0167:
		A_0.MoveToElement();
		return A_1;
	}

	// Token: 0x06003EF0 RID: 16112 RVA: 0x00238C84 File Offset: 0x00237C84
	private void ᜀ(XlsWorksheet A_0, int A_1, int A_2, string A_3, int A_4, string A_5, XmlSerializationCellType A_6)
	{
		int num = 16;
		int num2 = 3;
		for (;;)
		{
			IL_0013:
			switch (num2)
			{
			case 0:
				goto IL_00B4;
			case 1:
				while (A_3.IndexOf('!') != -1)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 4;
						goto IL_0013;
					}
				}
				goto IL_0134;
			case 2:
				goto IL_0047;
			case 4:
				goto IL_0093;
			case 5:
				if (A_3 != null)
				{
					num2 = 6;
					continue;
				}
				goto IL_0120;
			case 6:
				num2 = 7;
				continue;
			case 7:
			{
				if (A_3.Length == 0)
				{
					num2 = 0;
					continue;
				}
				XlsCellRecordCollection cellRecords = A_0.CellRecords;
				num2 = 1;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 2;
			}
			else
			{
				num2 = 5;
			}
		}
		IL_0047:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕅⁇⽉⥋㩍", num));
		IL_0093:
		long num3 = sprỉ.ᜀ(A_0.Index, sprṔ.ᜀ(A_2, A_1));
		this.\u171A.Add(num3, new spr\u247E.ᜀ(A_3, A_5, A_6, A_4));
		return;
		IL_00B4:
		IL_0120:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕅㱇㡉\u0a4b⅍≏㽑⅓㩕㥗", num));
		IL_0134:
		this.ᜀ(A_0, A_1, A_2, A_3, A_5, A_6, A_4);
	}

	// Token: 0x06003EF1 RID: 16113 RVA: 0x00238DD8 File Offset: 0x00237DD8
	private void ᜀ(XlsWorksheet A_0, int A_1, int A_2, string A_3, string A_4, XmlSerializationCellType A_5, int A_6)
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
		XlsCellRecordCollection cellRecords = A_0.CellRecords;
		spr᱒ spr᱒ = (spr᱒)spr\u175E.ᜀ(TBIFFRecord.Formula);
		A_3 = UtilityMethods.ᜀ(A_3);
		spr᱒.ᜁ(this.\u171B.ᜀ(A_3, A_0, null, A_1 - 1, A_2 - 1, true));
		spr᱒.ᜇ(A_1 - 1);
		spr᱒.ᜆ(A_2 - 1);
		spr᱒.ᜁ((ushort)A_6);
		cellRecords.ᜁ(A_1, A_2, spr᱒);
		this.ᜀ(A_0, A_1, A_2, A_4, A_5);
	}

	// Token: 0x06003EF2 RID: 16114 RVA: 0x00238E7C File Offset: 0x00237E7C
	private void ᜀ(XlsWorksheet A_0, int A_1, int A_2, string A_3, XmlSerializationCellType A_4)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch (A_4)
				{
				case XmlSerializationCellType.Number:
					goto IL_00D4;
				case XmlSerializationCellType.DateTime:
					goto IL_00B0;
				case XmlSerializationCellType.Boolean:
					goto IL_003D;
				case XmlSerializationCellType.String:
					goto IL_004D;
				case XmlSerializationCellType.Error:
					goto IL_00C9;
				default:
					num = 3;
					continue;
				}
				break;
			case 2:
				return;
			case 3:
				num = 4;
				continue;
			case 4:
				goto IL_00EF;
			}
			if (true)
			{
			}
			if (A_3 == null)
			{
				num = 2;
			}
			else
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_003D;
				default:
					if (false)
					{
					}
					num = 0;
					break;
				}
			}
		}
		return;
		IL_003D:
		A_0.SetFormulaBoolValue(A_1, A_2, XmlConvert.ToBoolean(A_3));
		return;
		IL_004D:
		A_0.SetFormulaStringValue(A_1, A_2, A_3);
		return;
		IL_00B0:
		DateTime dateTime = XmlConvert.ToDateTime(A_3, XmlDateTimeSerializationMode.Unspecified);
		A_0[A_1, A_2].FormulaDateTime = dateTime;
		return;
		IL_00C9:
		A_0.SetFormulaErrorValue(A_1, A_2, A_3);
		return;
		IL_00D4:
		A_0.SetFormulaNumberValue(A_1, A_2, XmlConvert.ToDouble(A_3));
		return;
		IL_00EF:
		throw new XmlException();
	}

	// Token: 0x06003EF3 RID: 16115 RVA: 0x00238F80 File Offset: 0x00237F80
	private void ᜀ(XlsWorkbook A_0)
	{
		int num = 1;
		int num2;
		Dictionary<long, spr\u247E.ᜀ>.Enumerator enumerator;
		XlsWorksheetsCollection innerWorksheets;
		FormulaUtil formulaUtil;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_01E0:
			try
			{
				num2 = 7;
				for (;;)
				{
					string text;
					int num3;
					int num5;
					int num6;
					spr\u247E.ᜀ value;
					switch (num2)
					{
					case 0:
						goto IL_013B;
					case 1:
						num2 = 2;
						continue;
					case 2:
						goto IL_019E;
					case 3:
						if (text[0] == '=')
						{
							num2 = 4;
							continue;
						}
						goto IL_013B;
					case 4:
						text = UtilityMethods.ᜀ(text);
						num2 = 0;
						continue;
					case 6:
					{
						if (!enumerator.MoveNext())
						{
							num2 = 1;
							continue;
						}
						KeyValuePair<long, spr\u247E.ᜀ> keyValuePair = enumerator.Current;
						long key = keyValuePair.Key;
						num3 = sprỉ.ᜁ(key);
						long num4 = sprỉ.ᜀ(key);
						num5 = sprṔ.ᜁ(num4);
						num6 = sprṔ.ᜀ(num4);
						value = keyValuePair.Value;
						text = value.ᜀ;
						num2 = 3;
						continue;
					}
					}
					IL_0115:
					num2 = 6;
					continue;
					goto IL_0115;
					IL_013B:
					XlsWorksheet xlsWorksheet = (XlsWorksheet)innerWorksheets[num3];
					this.ᜀ(xlsWorksheet, num5, num6, text, value.ᜁ, value.ᜂ, value.ᜃ);
					num2 = 5;
				}
				IL_019E:
				goto IL_01F9;
			}
			finally
			{
				((IDisposable)enumerator).Dispose();
			}
			goto IL_01AE;
			IL_01F9:
			formulaUtil.NumberFormat = null;
			return;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				num2 = 1;
				break;
			}
			break;
		}
		for (;;)
		{
			IL_0048:
			switch (num2)
			{
			case 0:
				goto IL_01E0;
			case 2:
				goto IL_0072;
			}
			if (true)
			{
			}
			if (A_0 != null)
			{
				goto IL_01AE;
			}
			num2 = 2;
		}
		IL_0072:
		throw new ArgumentNullException(RecordTableEnumerator.b("唶嘸吺嘼", num));
		IL_01AE:
		formulaUtil = A_0.FormulaUtil;
		innerWorksheets = A_0.InnerWorksheets;
		formulaUtil.NumberFormat = NumberFormatInfo.InvariantInfo;
		enumerator = this.\u171A.GetEnumerator();
		num2 = 0;
		goto IL_0048;
	}

	// Token: 0x04001C88 RID: 7304
	private const string ᜀ = "version=\"1.0\"";

	// Token: 0x04001C89 RID: 7305
	private const string ᜁ = "xml";

	// Token: 0x04001C8A RID: 7306
	private const string ᜂ = "progid=\"Excel.Sheet\"";

	// Token: 0x04001C8B RID: 7307
	private const string ᜃ = "mso-application";

	// Token: 0x04001C8C RID: 7308
	private const string ᜄ = "urn:schemas-microsoft-com:office:office";

	// Token: 0x04001C8D RID: 7309
	private const string ᜅ = "urn:schemas-microsoft-com:office:excel";

	// Token: 0x04001C8E RID: 7310
	private const string ᜆ = "urn:schemas-microsoft-com:office:spreadsheet";

	// Token: 0x04001C8F RID: 7311
	private const string ᜇ = "http://www.w3.org/TR/REC-html40";

	// Token: 0x04001C90 RID: 7312
	private const string ᜈ = "Subscript";

	// Token: 0x04001C91 RID: 7313
	private const string ᜉ = "Superscript";

	// Token: 0x04001C92 RID: 7314
	private const string ᜊ = "B";

	// Token: 0x04001C93 RID: 7315
	private const string ᜋ = "I";

	// Token: 0x04001C94 RID: 7316
	private const string ᜌ = "U";

	// Token: 0x04001C95 RID: 7317
	private const string ᜍ = "S";

	// Token: 0x04001C96 RID: 7318
	private const string ᜎ = "Span";

	// Token: 0x04001C97 RID: 7319
	private const string ᜏ = "Sub";

	// Token: 0x04001C98 RID: 7320
	private const string ᜐ = "Sup";

	// Token: 0x04001C99 RID: 7321
	private const string ᜑ = "Font";

	// Token: 0x04001C9A RID: 7322
	private const int \u1712 = 10;

	// Token: 0x04001C9B RID: 7323
	private const string \u1713 = "None";

	// Token: 0x04001C9C RID: 7324
	private const string \u1714 = "Arial";

	// Token: 0x04001C9D RID: 7325
	private const string \u1715 = "version";

	// Token: 0x04001C9E RID: 7326
	private const string \u1716 = "1.0";

	// Token: 0x04001C9F RID: 7327
	private Dictionary<string, int> \u1717 = new Dictionary<string, int>();

	// Token: 0x04001CA0 RID: 7328
	private XlsWorkbook \u1718;

	// Token: 0x04001CA1 RID: 7329
	private List<string> \u1719 = new List<string>();

	// Token: 0x04001CA2 RID: 7330
	private Dictionary<long, spr\u247E.ᜀ> \u171A = new Dictionary<long, spr\u247E.ᜀ>();

	// Token: 0x04001CA3 RID: 7331
	private FormulaUtil \u171B;

	// Token: 0x04001CA4 RID: 7332
	private static Dictionary<string, HorizontalAlignType> \u171C;

	// Token: 0x04001CA5 RID: 7333
	private static Dictionary<string, VerticalAlignType> \u171D;

	// Token: 0x04001CA6 RID: 7334
	private static Dictionary<string, string> \u171E;

	// Token: 0x0200041D RID: 1053
	private class ᜀ
	{
		// Token: 0x06003EF4 RID: 16116 RVA: 0x002391AC File Offset: 0x002381AC
		public ᜀ(string A_0, string A_1, XmlSerializationCellType A_2, int A_3)
		{
			this.ᜀ = A_0;
			this.ᜁ = A_1;
			this.ᜂ = A_2;
			this.ᜃ = A_3;
		}

		// Token: 0x04001CA7 RID: 7335
		public string ᜀ;

		// Token: 0x04001CA8 RID: 7336
		public string ᜁ;

		// Token: 0x04001CA9 RID: 7337
		public XmlSerializationCellType ᜂ;

		// Token: 0x04001CAA RID: 7338
		public int ᜃ;
	}
}
