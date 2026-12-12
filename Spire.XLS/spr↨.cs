using System;
using System.IO;
using System.Xml;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Charts;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Shapes;
using Spire.Xls.Core.Spreadsheet.XmlSerialization;

// Token: 0x020002D0 RID: 720
internal class spr\u21A8 : spr\u1A78
{
	// Token: 0x06002C3B RID: 11323 RVA: 0x0018AFA4 File Offset: 0x00189FA4
	public override void ᜀ(XmlWriter A_0, XlsShape A_1, sprᡟ A_2, RelationsCollection A_3)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_2 == null)
					{
						num2 = 4;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C0;
					default:
						goto IL_00E7;
					}
					break;
				case 1:
					goto IL_00C0;
				case 3:
					goto IL_00CF;
				case 4:
					goto IL_0076;
				case 5:
					goto IL_005F;
				}
				if (A_0 == null)
				{
					if (true)
					{
					}
					num2 = 5;
					continue;
				}
				num2 = 1;
				continue;
				IL_00C0:
				if (A_1 == null)
				{
					num2 = 3;
				}
				else
				{
					num2 = 0;
				}
			}
			IL_005F:
			throw new ArgumentNullException(RecordTableEnumerator.b("㉄㕆⁈㽊⡌㵎", num));
			IL_0076:
			throw new ArgumentNullException(RecordTableEnumerator.b("ⵄ⡆╈⽊⡌㵎", num));
			IL_00CF:
			throw new ArgumentNullException(RecordTableEnumerator.b("㙄⽆⡈㭊⡌", num));
			IL_00E7:
			if (false)
			{
			}
			XlsChartShape xlsChartShape = (XlsChartShape)A_1;
			XlsChart xlsChart = xlsChartShape.ChartObject;
			string text2;
			string text = this.ᜀ(A_2, xlsChart, out text2);
			A_0.WriteStartElement(RecordTableEnumerator.b("ㅄう♈ࡊ⡌⍎㵐ቒ㭔㑖ㅘ㑚⽜", num), RecordTableEnumerator.b("ⵄ㍆㵈㭊睌恎繐⁒㙔㽖㱘㙚㱜ⱞ你\u0c62ᕤɦݨ፪l\u036eᝰᱲݴ\u1a76ᡸ\u0f7a\u0e7c兾\uee80\uf182\ue284ꢆ\ued88力\uec8c\uf88e\uf890ﶒ\uf294殺\uf598뒚꾜꾞醠関誤풦\ud9a8\ud9aa좬캮햰삲\uddb4튶\udcb8쾺寮춾ꃀ듂계꧆껈", num));
			base.ᜁ(A_0, RecordTableEnumerator.b("⍄㕆♈♊", num), A_1.LeftColumn, A_1.LeftColumnOffset, A_1.TopRow, A_1.TopRowOffset, A_1.Worksheet, RecordTableEnumerator.b("ⵄ㍆㵈㭊睌恎繐⁒㙔㽖㱘㙚㱜ⱞ你\u0c62ᕤɦݨ፪l\u036eᝰᱲݴ\u1a76ᡸ\u0f7a\u0e7c兾\uee80\uf182\ue284ꢆ\ued88力\uec8c\uf88e\uf890ﶒ\uf294殺\uf598뒚꾜꾞醠関誤풦\ud9a8\ud9aa좬캮햰삲\uddb4튶\udcb8쾺寮춾ꃀ듂계꧆껈", num));
			base.ᜁ(A_0, RecordTableEnumerator.b("ㅄ⡆", num), A_1.RightColumn, A_1.RightColumnOffset, A_1.BottomRow, A_1.BottomRowOffset, A_1.Worksheet, RecordTableEnumerator.b("ⵄ㍆㵈㭊睌恎繐⁒㙔㽖㱘㙚㱜ⱞ你\u0c62ᕤɦݨ፪l\u036eᝰᱲݴ\u1a76ᡸ\u0f7a\u0e7c兾\uee80\uf182\ue284ꢆ\ued88力\uec8c\uf88e\uf890ﶒ\uf294殺\uf598뒚꾜꾞醠関誤풦\ud9a8\ud9aa좬캮햰삲\uddb4튶\udcb8쾺寮춾ꃀ듂계꧆껈", num));
			this.ᜀ(A_0, xlsChartShape, text, A_2, false);
			A_0.WriteEndElement();
			A_2.ᜀ(xlsChart.Relations, text2.Substring(1));
			return;
		}
		}
	}

	// Token: 0x06002C3C RID: 11324 RVA: 0x0018B180 File Offset: 0x0018A180
	internal new string ᜀ(sprᡟ A_0, XlsChart A_1, out string A_2)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			int num2 = 2;
			sprវ sprវ;
			MemoryStream memoryStream;
			StreamWriter streamWriter;
			XmlWriter xmlWriter;
			spr\u2541 spr_u;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0112;
				case 1:
					if (A_1.DataHolder != null)
					{
						goto IL_0134;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0114;
					default:
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				case 3:
					sprវ.ᜁ(A_1, A_2);
					num2 = 0;
					continue;
				case 4:
					goto IL_0132;
				case 5:
					goto IL_005E;
				case 6:
					if (A_1 == null)
					{
						num2 = 4;
						continue;
					}
					if (true)
					{
					}
					memoryStream = new MemoryStream();
					streamWriter = new StreamWriter(memoryStream);
					xmlWriter = UtilityMethods.ᜀ(streamWriter);
					A_2 = spr\u21A8.ᜀ(A_0, A_1);
					spr_u = new spr\u2541();
					sprវ = A_0.ᜋ();
					num2 = 1;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 5;
					continue;
				}
				IL_0114:
				num2 = 6;
			}
			IL_005E:
			throw new ArgumentNullException(RecordTableEnumerator.b("⽆♈❊⥌⩎⍐", num));
			IL_0112:
			goto IL_0134;
			IL_0132:
			throw new ArgumentNullException(RecordTableEnumerator.b("⑆ⅈ⩊㽌㭎", num));
			IL_0134:
			spr_u.ᜁ(xmlWriter, A_1, A_2);
			xmlWriter.Flush();
			streamWriter.Flush();
			string text = UtilityMethods.ᜀ(A_2);
			sprវ.\u1714().ᜀ(text, memoryStream, true, FileAttributes.Archive);
			string text2 = A_0.ᜈ().GenerateRelationId();
			A_0.ᜈ()[text2] = new sprᦨ(A_2, RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢\u0a64ᝦ౨ժᕬɮᵰᕲ\u1a74նᑸ\u1a7aॼ౾꾀\uec82\uf784\ue086Ꚉ\ue48a\ueb8c\ue98e\uf890\uf092\uf094펖\uf698\uf89a\ue89c\uf29e쒠춢톤袦鮨鮪鶬馮麰솲킴\udbb6\ud8b8쾺풼킾꿀냂귄껆마룊\ue2cc곎말닒\ua7d4ꏖ", num));
			sprវ.ᜡ()[A_2] = RecordTableEnumerator.b("♆㥈㭊⅌♎㉐㉒⅔㹖㙘㕚牜⥞འݢ䭤ࡦᥨ\u0e6a\u036cᝮᱰὲ፴ᡶ\u0b78ᙺᱼ\u0b7e\uf280꺂\uea84\ue186\uef88\ue28a\uee8c\uea8e\uf590ﲒ\uf694\ue296\uf498ﺚ\uf39c\ueb9e辠잢\ud7a4욦\udea8슪쎬좮\udcb0\udfb2鮴풶톸\udaba쾼쮾\ueac0믂\ua8c4ꯆ", num);
			return text2;
		}
		}
	}

	// Token: 0x06002C3D RID: 11325 RVA: 0x0018B340 File Offset: 0x0018A340
	public new static string ᜀ(sprᡟ A_0, XlsChart A_1)
	{
		int num = 7;
		for (;;)
		{
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0034;
				case 2:
					goto IL_005D;
				case 3:
					if (A_1 == null)
					{
						num2 = 2;
						continue;
					}
					goto IL_0073;
				}
				if (A_0 == null)
				{
					num2 = 0;
				}
				else
				{
					num2 = 3;
				}
			}
			IL_0073:
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_009B;
			}
		}
		IL_0034:
		throw new ArgumentNullException(RecordTableEnumerator.b("唼倾ⵀ❂⁄㕆", num));
		IL_005D:
		throw new ArgumentNullException(RecordTableEnumerator.b("帼圾\u2040ㅂㅄ", num));
		IL_009B:
		if (false)
		{
		}
		sprវ sprវ = A_0.ᜋ();
		int num3;
		sprវ.ᜇ(num3 = sprវ.ᜎ() + 1);
		int num4 = num3;
		return string.Format(RecordTableEnumerator.b("ሼ䜾ⵀ求♄⽆⡈㥊㥌㱎繐げ㵔㙖⭘⽚♜潞ᱠ䵢ᵤ੦ը", num), num4);
	}

	// Token: 0x06002C3E RID: 11326 RVA: 0x0018B420 File Offset: 0x0018A420
	internal new void ᜀ(XmlWriter A_0, XlsChartShape A_1, string A_2, sprᡟ A_3, bool A_4)
	{
		int num = 19;
		int num2 = 7;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_02B3;
			case 1:
				goto IL_0102;
			case 2:
				if (!A_4)
				{
					num2 = 8;
					continue;
				}
				spr\u1A78.ᜀ(A_0, RecordTableEnumerator.b("ⅈ㽊㥌㽎歐籒穔\u2456㩘㍚㡜㉞`\u1062䭤ࡦᥨ\u0e6a\u036cᝮᱰὲ፴ᡶ\u0b78ᙺᱼ\u0b7e\uf280궂\uea84\uf586\uee88ꒊ\ue98cﶎ\uf090\ue492ﲔ練ﺘ\uf69a\uf19c낞鎠鎢閤醦蚨\ud8aa\uddac\uddae풰튲톴쒶톸\udeba\ud8bc쮾藀뇂꓄냆ꃈꗊ\uaacc", num), RecordTableEnumerator.b("ⅈ㽊㥌㽎歐籒穔\u2456㩘㍚㡜㉞`\u1062䭤ࡦᥨ\u0e6a\u036cᝮᱰὲ፴ᡶ\u0b78ᙺᱼ\u0b7e\uf280궂\uea84\uf586\uee88ꒊ\ue98cﶎ\uf090\ue492ﲔ練ﺘ\uf69a\uf19c낞鎠鎢閤醦蚨욪첬욮\udfb0", num), A_1.OffsetX, A_1.OffsetY, A_1.ExtentsX, A_1.ExtentsY);
				num2 = 4;
				continue;
			case 3:
				if (A_1 == null)
				{
					num2 = 6;
					continue;
				}
				num2 = 13;
				continue;
			case 4:
				if (true)
				{
				}
				goto IL_00D6;
			case 5:
				if (!A_4)
				{
					num2 = 1;
					continue;
				}
				return;
			case 6:
				goto IL_0123;
			case 8:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0102;
				}
				if (false)
				{
				}
				spr\u1A78.ᜀ(A_0, RecordTableEnumerator.b("ⅈ㽊㥌㽎歐籒穔\u2456㩘㍚㡜㉞`\u1062䭤ࡦᥨ\u0e6a\u036cᝮᱰὲ፴ᡶ\u0b78ᙺᱼ\u0b7e\uf280궂\uea84\uf586\uee88ꒊ\ue98cﶎ\uf090\ue492ﲔ練ﺘ\uf69a\uf19c낞鎠鎢閤醦蚨\ud8aa\uddac\uddae풰튲톴쒶톸\udeba\ud8bc쮾藀뇂꓄냆ꃈꗊ\uaacc", num), RecordTableEnumerator.b("ⅈ㽊㥌㽎歐籒穔\u2456㩘㍚㡜㉞`\u1062䭤ࡦᥨ\u0e6a\u036cᝮᱰὲ፴ᡶ\u0b78ᙺᱼ\u0b7e\uf280궂\uea84\uf586\uee88ꒊ\ue98cﶎ\uf090\ue492ﲔ練ﺘ\uf69a\uf19c낞鎠鎢閤醦蚨욪첬욮\udfb0", num), 0, 0, 0, 0);
				num2 = 9;
				continue;
			case 9:
				goto IL_00D6;
			case 10:
				if (A_3 == null)
				{
					num2 = 15;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("⹈㥊ⱌ㽎㥐㩒㙔ᅖ⭘㩚ぜ㩞", num), RecordTableEnumerator.b("ⅈ㽊㥌㽎歐籒穔\u2456㩘㍚㡜㉞`\u1062䭤ࡦᥨ\u0e6a\u036cᝮᱰὲ፴ᡶ\u0b78ᙺᱼ\u0b7e\uf280궂\uea84\uf586\uee88ꒊ\ue98cﶎ\uf090\ue492ﲔ練ﺘ\uf69a\uf19c낞鎠鎢閤醦蚨\ud8aa\uddac\uddae풰튲톴쒶톸\udeba\ud8bc쮾藀뇂꓄냆ꃈꗊ\uaacc", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("⑈⩊⹌㵎㹐", num), string.Empty);
				this.ᜀ(A_0, A_1, A_3);
				num2 = 2;
				continue;
			case 11:
				goto IL_006B;
			case 12:
				num2 = 16;
				continue;
			case 13:
				if (A_2 != null)
				{
					num2 = 12;
					continue;
				}
				goto IL_01E9;
			case 14:
				goto IL_01E4;
			case 15:
				goto IL_00BD;
			case 16:
				if (A_2.Length == 0)
				{
					num2 = 0;
					continue;
				}
				num2 = 10;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 11;
				continue;
			}
			num2 = 3;
			continue;
			IL_00D6:
			this.ᜀ(A_0, A_1, A_2);
			A_0.WriteEndElement();
			num2 = 5;
			continue;
			IL_0102:
			A_0.WriteElementString(RecordTableEnumerator.b("⩈❊\u244c⩎㽐❒ᅔ㙖ⵘ㩚", num), RecordTableEnumerator.b("ⅈ㽊㥌㽎歐籒穔\u2456㩘㍚㡜㉞`\u1062䭤ࡦᥨ\u0e6a\u036cᝮᱰὲ፴ᡶ\u0b78ᙺᱼ\u0b7e\uf280궂\uea84\uf586\uee88ꒊ\ue98cﶎ\uf090\ue492ﲔ練ﺘ\uf69a\uf19c낞鎠鎢閤醦蚨\ud8aa\uddac\uddae풰튲톴쒶톸\udeba\ud8bc쮾藀뇂꓄냆ꃈꗊ\uaacc", num), string.Empty);
			num2 = 14;
		}
		IL_006B:
		throw new ArgumentNullException(RecordTableEnumerator.b("㹈㥊\u244c㭎㑐⅒", num));
		IL_00BD:
		throw new ArgumentNullException(RecordTableEnumerator.b("ⅈ⑊⅌⭎㑐⅒", num));
		IL_0123:
		throw new ArgumentNullException(RecordTableEnumerator.b("⩈⍊ⱌ㵎═", num));
		IL_01E4:
		return;
		IL_01E9:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㩈㽊㽌ᵎ㑐㽒㑔⍖じ㑚㍜ᙞՠ", num));
		IL_02B3:
		goto IL_01E9;
	}

	// Token: 0x06002C3F RID: 11327 RVA: 0x0018B6E8 File Offset: 0x0018A6E8
	private new void ᜀ(XmlWriter A_0, XlsChartShape A_1, string A_2)
	{
		int num = 13;
		int num2 = 5;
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
				goto IL_00EB;
			case 1:
				goto IL_006E;
			case 2:
				goto IL_0051;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00EB;
				default:
					goto IL_0086;
				}
				break;
			case 4:
				num2 = 6;
				continue;
			case 6:
				if (A_2.Length == 0)
				{
					num2 = 1;
					continue;
				}
				goto IL_0109;
			case 7:
				if (A_2 != null)
				{
					num2 = 4;
					continue;
				}
				goto IL_00B4;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			num2 = 0;
			continue;
			IL_00EB:
			num2 = 7;
		}
		IL_0051:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑂㝄⹆㵈⹊㽌", num));
		IL_006E:
		goto IL_00B4;
		IL_0086:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("⁂ⵄ♆㭈㽊", num));
		IL_00B4:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("あㅄ㕆ᭈ⹊⅌⹎═㩒㩔㥖\u1058㽚", num));
		IL_0109:
		A_0.WriteStartElement(RecordTableEnumerator.b("⑂㝄♆㥈⍊\u244cⱎ", num), RecordTableEnumerator.b("⭂ㅄ㍆㥈煊扌恎≐げ㵔㉖㑘㩚⹜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ卼ၾ\uf380\ue482ꪄ\ue386ﮈ\uea8a戴\ue68eﾐ\uf492\uf894ﮖ뚘ꦚ궜꾞鞠貢좤욦삨얪", num));
		A_0.WriteStartElement(RecordTableEnumerator.b("⑂㝄♆㥈⍊\u244cⱎᕐ㉒⅔㙖", num), RecordTableEnumerator.b("⭂ㅄ㍆㥈煊扌恎≐げ㵔㉖㑘㩚⹜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ卼ၾ\uf380\ue482ꪄ\ue386ﮈ\uea8a戴\ue68eﾐ\uf492\uf894ﮖ뚘ꦚ궜꾞鞠貢좤욦삨얪", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("㙂㝄⹆", num), RecordTableEnumerator.b("⭂ㅄ㍆㥈煊扌恎≐げ㵔㉖㑘㩚⹜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ卼ၾ\uf380\ue482ꪄ\ue386ﮈ\uea8a戴\ue68eﾐ\uf492\uf894ﮖ뚘ꦚ궜꾞鞠貢욤쾦좨\ud9aa\ud9ac", num));
		A_0.WriteStartElement(RecordTableEnumerator.b("⁂", num), RecordTableEnumerator.b("⁂ⵄ♆㭈㽊", num), RecordTableEnumerator.b("⭂ㅄ㍆㥈煊扌恎≐げ㵔㉖㑘㩚⹜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ卼ၾ\uf380\ue482ꪄ\ue386ﮈ\uea8a戴\ue68eﾐ\uf492\uf894ﮖ뚘ꦚ궜꾞鞠貢욤쾦좨\ud9aa\ud9ac", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("⩂⅄", num), RecordTableEnumerator.b("⭂ㅄ㍆㥈煊扌恎≐げ㵔㉖㑘㩚⹜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ卼ၾ\uf380\ue482ꪄ\ue886\uef88\ued8a\ue48c\uec8e\uf490힒杖\uf496\uec98\uf69a\uf89c\uf19e햠貢鞤鞦馨鶪芬\uddae풰\udfb2풴쎶킸풺펼첾\ua9c0ꫂ뗄듆", num), A_2);
		A_0.WriteEndElement();
		A_0.WriteEndElement();
		A_0.WriteEndElement();
	}

	// Token: 0x06002C40 RID: 11328 RVA: 0x0018B8CC File Offset: 0x0018A8CC
	private new void ᜀ(XmlWriter A_0, XlsChartShape A_1, sprᡟ A_2)
	{
		int num = 3;
		for (;;)
		{
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_1 == null)
					{
						num2 = 1;
						continue;
					}
					goto IL_0085;
				case 1:
					goto IL_0065;
				case 2:
					goto IL_003C;
				}
				if (A_0 == null)
				{
					if (true)
					{
					}
					num2 = 2;
				}
				else
				{
					num2 = 0;
				}
			}
			IL_0085:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_009B;
			}
		}
		IL_003C:
		throw new ArgumentNullException(RecordTableEnumerator.b("丸䤺吼䬾⑀ㅂ", num));
		IL_0065:
		throw new ArgumentNullException(RecordTableEnumerator.b("娸区尼䴾㕀", num));
		IL_009B:
		if (false)
		{
		}
		A_0.WriteStartElement(RecordTableEnumerator.b("圸䴺稼䴾\u2040㍂ⵄ⹆⩈\u0d4a㽌⹎㱐㙒Ք╖", num), RecordTableEnumerator.b("儸伺䤼伾筀求橄㑆⩈⍊⡌≎ぐ⁒答㡖⥘㹚㍜❞ౠར\u0364ࡦ᭨٪౬\u1b6eɰ嵲\u1a74նṸ呺\u197cൾ\ue080\uf482\uec84\ue986\uee88\ue68a\ue18cꂎꎐꎒꖔꆖ뚘\ue89a\ued9c\ued9e쒠슢솤풦솨캪좬\udbae\uf5b0솲풴삶킸햺\udabc", num));
		base.ᜀ(A_0, A_1, A_2, RecordTableEnumerator.b("儸伺䤼伾筀求橄㑆⩈⍊⡌≎ぐ⁒答㡖⥘㹚㍜❞ౠར\u0364ࡦ᭨٪౬\u1b6eɰ嵲\u1a74նṸ呺\u197cൾ\ue080\uf482\uec84\ue986\uee88\ue68a\ue18cꂎꎐꎒꖔꆖ뚘\ue89a\ued9c\ued9e쒠슢솤풦솨캪좬\udbae\uf5b0솲풴삶킸햺\udabc", num));
		A_0.WriteElementString(RecordTableEnumerator.b("娸町䬼砾㍀≂㕄⽆⁈⡊\u0b4c㵎ぐ㹒ごݖ⭘", num), RecordTableEnumerator.b("儸伺䤼伾筀求橄㑆⩈⍊⡌≎ぐ⁒答㡖⥘㹚㍜❞ౠར\u0364ࡦ᭨٪౬\u1b6eɰ嵲\u1a74նṸ呺\u197cൾ\ue080\uf482\uec84\ue986\uee88\ue68a\ue18cꂎꎐꎒꖔꆖ뚘\ue89a\ued9c\ued9e쒠슢솤풦솨캪좬\udbae\uf5b0솲풴삶킸햺\udabc", num), string.Empty);
		A_0.WriteEndElement();
	}

	// Token: 0x04001467 RID: 5223
	public new const string ᜀ = "/xl/charts/chart{0}.xml";
}
