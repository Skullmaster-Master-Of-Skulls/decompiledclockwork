using System;
using System.Collections.Generic;
using System.Xml;
using Spire.Xls;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Shapes;
using Spire.Xls.Core.Spreadsheet.XmlSerialization;

// Token: 0x020003B0 RID: 944
internal abstract class spr\u1A65 : spr\u2175
{
	// Token: 0x06003956 RID: 14678
	protected new abstract int ᜀ();

	// Token: 0x06003957 RID: 14679
	protected new abstract string ᜁ();

	// Token: 0x06003958 RID: 14680 RVA: 0x00200FEC File Offset: 0x001FFFEC
	public override void ᜀ(XmlWriter A_0, Type A_1)
	{
		int num = 18;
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
			if (A_0 != null)
			{
				A_0.WriteStartElement(RecordTableEnumerator.b("㭇≉ⵋ㹍㕏♑ⵓ♕㵗", num), RecordTableEnumerator.b("㵇㡉≋瑍⍏ㅑ㱓㍕㕗㭙⽛獝ൟୡݣᑥݧᥩ\u036b\u086dѯ影\u1773\u1975ᕷ䁹\u0a7b\u137d\uec7f", num));
				string text = string.Format(RecordTableEnumerator.b("ᝇ㉉籋繍恏扑\u0b53≕⍗橙⅛", num), this.ᜀ());
				A_0.WriteAttributeString(RecordTableEnumerator.b("ⅇ⹉", num), text);
				A_0.WriteAttributeString(RecordTableEnumerator.b("⭇╉⍋㱍㑏⅑㵓ⱕ㵗", num), RecordTableEnumerator.b("穇等穋繍恏繑晓杕湗橙汛", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("㭇㩉㡋", num), RecordTableEnumerator.b("㵇㡉≋瑍⍏ㅑ㱓㍕㕗㭙⽛獝ൟୡݣᑥݧᥩ\u036b\u086dѯ影\u1773\u1975ᕷ䁹፻\u187d\ue67f\ueb81\ue783\ue385늇\ue589\uea8b\ue88d憐\uf191\uf193", num), this.ᜀ().ToString());
				A_0.WriteAttributeString(RecordTableEnumerator.b("㡇⭉㡋♍", num), RecordTableEnumerator.b("╇晉⁋才扏捑打晕桗⡙湛潝噟剡呣䩥ѧ塩嵫塭䁯䉱塳\u0e75ᵷ", num));
				this.ᜀ(A_0);
				A_0.WriteEndElement();
				return;
			}
			break;
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("㽇㡉╋㩍㕏⁑", num));
	}

	// Token: 0x06003959 RID: 14681 RVA: 0x00201120 File Offset: 0x00200120
	protected new virtual void ᜀ(XmlWriter A_0)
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
	}

	// Token: 0x0600395A RID: 14682 RVA: 0x0020115C File Offset: 0x0020015C
	public override void ᜀ(XmlWriter A_0, XlsShape A_1, sprᡟ A_2, RelationsCollection A_3)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			int num2 = 9;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_007C;
				case 1:
				{
					if (A_1 == null)
					{
						num2 = 6;
						continue;
					}
					TextBoxShapeBase textBoxShapeBase = A_1 as TextBoxShapeBase;
					A_0.WriteStartElement(RecordTableEnumerator.b("㭇≉ⵋ㹍㕏", num), RecordTableEnumerator.b("㵇㡉≋瑍⍏ㅑ㱓㍕㕗㭙⽛獝ൟୡݣᑥݧᥩ\u036b\u086dѯ影\u1773\u1975ᕷ䁹\u0a7b\u137d\uec7f", num));
					string text = '#' + string.Format(RecordTableEnumerator.b("ᝇ㉉籋繍恏扑\u0b53≕⍗橙⅛", num), A_1.InnerSpRecord.\u1714());
					string text2 = string.Format(RecordTableEnumerator.b("ᝇ㉉籋繍恏扑\u0b53╕⍗橙⅛", num), A_1.ShapeId);
					A_0.WriteAttributeString(RecordTableEnumerator.b("ⅇ⹉", num), text2);
					A_0.WriteAttributeString(RecordTableEnumerator.b("㱇㍉㱋⭍", num), text);
					this.ᜅ(A_0, A_1);
					goto IL_035E;
				}
				case 2:
				{
					TextBoxShapeBase textBoxShapeBase;
					string text3 = base.ᜁ(textBoxShapeBase.Fill.BackColor);
					A_0.WriteAttributeString(RecordTableEnumerator.b("⹇⍉⁋≍㍏㵑㡓㥕⩗", num), text3);
					num2 = 10;
					continue;
				}
				case 3:
				{
					TextBoxShapeBase textBoxShapeBase;
					if (textBoxShapeBase.Line.Weight > 0.0)
					{
						num2 = 12;
						continue;
					}
					goto IL_0390;
				}
				case 4:
					A_0.WriteAttributeString(RecordTableEnumerator.b("⹇⍉⁋≍㕏㙑", num), RecordTableEnumerator.b("⹇", num));
					num2 = 13;
					continue;
				case 5:
					goto IL_021A;
				case 6:
					goto IL_012D;
				case 7:
					goto IL_0132;
				case 8:
				{
					TextBoxShapeBase textBoxShapeBase;
					if (textBoxShapeBase.Line.BackColor != spr\u1D39.ᜂ)
					{
						num2 = 16;
						continue;
					}
					goto IL_0132;
				}
				case 10:
					goto IL_0284;
				case 11:
					A_0.WriteAttributeString(RecordTableEnumerator.b("㭇㹉㹋⅍㭏㝑こ", num), RecordTableEnumerator.b("⹇", num));
					num2 = 8;
					continue;
				case 12:
				{
					TextBoxShapeBase textBoxShapeBase;
					string text4 = textBoxShapeBase.Line.Weight.ToString() + RecordTableEnumerator.b("㡇㹉", num);
					A_0.WriteAttributeString(RecordTableEnumerator.b("㭇㹉㹋⅍㭏㝑⍓㍕ㅗ㵙㑛⩝", num), text4);
					num2 = 5;
					continue;
				}
				case 13:
				{
					TextBoxShapeBase textBoxShapeBase;
					if (textBoxShapeBase.FillColor != spr\u1D39.ᜂ)
					{
						num2 = 2;
						continue;
					}
					goto IL_0284;
				}
				case 14:
				{
					if (true)
					{
					}
					TextBoxShapeBase textBoxShapeBase;
					if (!textBoxShapeBase.HasLineFormat)
					{
						num2 = 11;
						continue;
					}
					goto IL_0390;
				}
				case 15:
				{
					TextBoxShapeBase textBoxShapeBase;
					if (!textBoxShapeBase.HasFill)
					{
						num2 = 4;
						continue;
					}
					goto IL_0284;
				}
				case 16:
				{
					TextBoxShapeBase textBoxShapeBase;
					string text5 = base.ᜁ(textBoxShapeBase.Line.BackColor);
					A_0.WriteAttributeString(RecordTableEnumerator.b("㭇㹉㹋⅍㭏㝑㝓㥕㑗㕙⹛", num), text5);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_035E;
					default:
						if (false)
						{
						}
						num2 = 7;
						continue;
					}
					break;
				}
				}
				if (A_0 == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 1;
				continue;
				IL_0132:
				num2 = 3;
				continue;
				IL_0284:
				num2 = 14;
				continue;
				IL_035E:
				num2 = 15;
			}
			IL_007C:
			throw new ArgumentNullException(RecordTableEnumerator.b("㽇㡉╋㩍㕏⁑", num));
			IL_012D:
			throw new ArgumentNullException(RecordTableEnumerator.b("㭇≉ⵋ㹍㕏", num));
			IL_021A:
			IL_0390:
			this.ᜁ(A_0, A_1);
			A_0.WriteStartElement(RecordTableEnumerator.b("㱇⽉㑋㩍㉏㵑ⱓ", num), RecordTableEnumerator.b("㵇㡉≋瑍⍏ㅑ㱓㍕㕗㭙⽛獝ൟୡݣᑥݧᥩ\u036b\u086dѯ影\u1773\u1975ᕷ䁹\u0a7b\u137d\uec7f", num));
			this.ᜆ(A_0, A_1);
			A_0.WriteStartElement(RecordTableEnumerator.b("ⱇ⍉㩋", num));
			A_0.WriteAttributeString(RecordTableEnumerator.b("㭇㹉㕋≍㕏", num), RecordTableEnumerator.b("㱇⽉㑋㩍絏㍑㡓㽕㽗㑙晛㉝՟ѡ\u1063", num));
			this.ᜂ(A_0, A_1);
			A_0.WriteEndElement();
			A_0.WriteEndElement();
			base.ᜀ(A_0, A_1, this.ᜁ());
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x0600395B RID: 14683 RVA: 0x0020158C File Offset: 0x0020058C
	protected virtual void ᜄ(XmlWriter A_0, XlsShape A_1)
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
	}

	// Token: 0x0600395C RID: 14684 RVA: 0x002015C8 File Offset: 0x002005C8
	protected new virtual void ᜁ(XmlWriter A_0, XlsShape A_1)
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
	}

	// Token: 0x0600395D RID: 14685 RVA: 0x00201604 File Offset: 0x00200604
	protected void ᜃ(XmlWriter A_0, XlsShape A_1)
	{
		int num = 7;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_006E:
			num2 = 1;
			break;
		default:
			if (false)
			{
			}
			num2 = 3;
			break;
		}
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				goto IL_0058;
			case 1:
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				goto IL_00A1;
			case 2:
				goto IL_008B;
			}
			if (A_0 != null)
			{
				goto IL_006E;
			}
			num2 = 0;
		}
		IL_0058:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨼䴾⡀㝂⁄㕆", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("丼圾\u2040㍂⁄", num));
		IL_00A1:
		A_0.WriteStartElement(RecordTableEnumerator.b("丼圾\u2040❂⩄う", num), RecordTableEnumerator.b("䠼䴾⽀祂㙄⑆ⅈ⹊⁌⹎≐繒㡔㹖㩘⥚㉜ⱞ\u0e60բᅤ䩦੨Ѫl啮ݰṲᥴ", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("刼儾", num), RecordTableEnumerator.b("䤼", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("帼倾ⵀⱂ㝄", num), RecordTableEnumerator.b("弼匾\u2040⁂⹄", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("刼崾㉀⁂い㕆ⱈ⽊", num), RecordTableEnumerator.b("䤼", num));
		A_0.WriteEndElement();
	}

	// Token: 0x0600395E RID: 14686 RVA: 0x00201740 File Offset: 0x00200740
	protected virtual void ᜂ(XmlWriter A_0, XlsShape A_1)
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
	}

	// Token: 0x0600395F RID: 14687 RVA: 0x0020177C File Offset: 0x0020077C
	internal void ᜆ(XmlWriter A_0, XlsShape A_1)
	{
		int num = 2;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_006E:
			num2 = 3;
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
				goto IL_008B;
			case 1:
				goto IL_0050;
			case 3:
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				goto IL_00A1;
			}
			if (A_0 != null)
			{
				goto IL_006E;
			}
			num2 = 1;
		}
		IL_0050:
		throw new ArgumentNullException(RecordTableEnumerator.b("伷䠹唻䨽┿ぁ", num));
		IL_008B:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䬷刹崻丽┿", num));
		IL_00A1:
		List<string> list = new List<string>();
		this.ᜀ(list, A_1);
		string text = UtilityMethods.ᜀ(RecordTableEnumerator.b("\u0337", num), list);
		A_0.WriteAttributeString(RecordTableEnumerator.b("䬷丹䔻刽┿", num), text);
	}

	// Token: 0x06003960 RID: 14688 RVA: 0x00201864 File Offset: 0x00200864
	internal void ᜅ(XmlWriter A_0, XlsShape A_1)
	{
		int num = 17;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_006E:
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
				goto IL_0058;
			case 1:
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				goto IL_00A1;
			case 2:
				if (true)
				{
				}
				break;
			case 3:
				goto IL_008B;
			}
			if (A_0 != null)
			{
				goto IL_006E;
			}
			num2 = 0;
		}
		IL_0058:
		throw new ArgumentNullException(RecordTableEnumerator.b("う㭈≊㥌⩎⍐", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑆ⅈ⩊㵌⩎", num));
		IL_00A1:
		List<string> list = new List<string>();
		this.ᜀ(list, A_1);
		spr\u1A65.ᜀ(A_0, list);
	}

	// Token: 0x06003961 RID: 14689 RVA: 0x00201928 File Offset: 0x00200928
	public new static void ᜀ(XmlWriter A_0, List<string> A_1)
	{
		int num = 5;
		for (;;)
		{
			IL_0009:
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					string text = UtilityMethods.ᜀ(RecordTableEnumerator.b(":", num), A_1);
					A_0.WriteAttributeString(RecordTableEnumerator.b("䠺䤼䘾ⵀ♂", num), text);
					num2 = 3;
					continue;
				}
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					break;
				case 3:
					return;
				case 4:
					if (true)
					{
					}
					if (A_1.Count > 0)
					{
						num2 = 0;
						continue;
					}
					return;
				}
				if (A_1 == null)
				{
					return;
				}
				num2 = 1;
			}
		}
	}

	// Token: 0x06003962 RID: 14690 RVA: 0x002019F8 File Offset: 0x002009F8
	protected new virtual void ᜀ(List<string> A_0, XlsShape A_1)
	{
		int num = 13;
		for (;;)
		{
			A_0.Add(RecordTableEnumerator.b("⹂㙄⡆摈⽊\u244c㵎㑐げ⅔㹖㙘㕚灜㹞ൠᝢ彤٦ᱨὪɬ", num));
			TextBoxShapeBase textBoxShapeBase = A_1 as TextBoxShapeBase;
			int num2 = 2;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					return;
				case 1:
				{
					TextRotationType textRotation = textBoxShapeBase.TextRotation;
					TextRotationType textRotationType = textRotation;
					num2 = 4;
					continue;
				}
				case 2:
					if (textBoxShapeBase != null)
					{
						num2 = 1;
						continue;
					}
					return;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_014F;
					default:
						goto IL_0170;
					}
					break;
				case 4:
				{
					TextRotationType textRotationType;
					switch (textRotationType)
					{
					case TextRotationType.TopToBottom:
						goto IL_00C0;
					case TextRotationType.CounterClockwise:
						goto IL_0063;
					case TextRotationType.Clockwise:
						A_0.Add(RecordTableEnumerator.b("⽂⑄㹆♈㹊㥌扎㝐㽒㩔⁖", num) + ':' + RecordTableEnumerator.b("㕂⁄㕆㵈≊⹌⹎㵐", num));
						num2 = 0;
						continue;
					}
					goto IL_014F;
				}
				}
				break;
				IL_014F:
				num2 = 3;
			}
		}
		IL_0063:
		A_0.Add(RecordTableEnumerator.b("⽂⑄㹆♈㹊㥌扎㝐㽒㩔⁖", num) + ':' + RecordTableEnumerator.b("㕂⁄㕆㵈≊⹌⹎㵐", num));
		A_0.Add(RecordTableEnumerator.b("⹂㙄⡆摈❊ⱌ㙎㹐♒⅔穖㽘㝚㉜⡞䱠ɢ।፦", num) + ':' + RecordTableEnumerator.b("⅂⩄㍆㵈⑊⁌扎═㱒硔⍖㙘⭚", num));
		return;
		IL_00C0:
		A_0.Add(RecordTableEnumerator.b("⽂⑄㹆♈㹊㥌扎㝐㽒㩔⁖", num) + ':' + RecordTableEnumerator.b("㕂⁄㕆㵈≊⹌⹎㵐", num));
		A_0.Add(RecordTableEnumerator.b("⹂㙄⡆摈❊ⱌ㙎㹐♒⅔穖㽘㝚㉜⡞䱠ɢ।፦", num) + ':' + RecordTableEnumerator.b("㝂⩄㝆摈㽊≌扎㍐㱒⅔⍖㙘㙚", num));
		return;
		IL_0170:
		if (false)
		{
		}
	}

	// Token: 0x06003963 RID: 14691 RVA: 0x00201BBC File Offset: 0x00200BBC
	protected override void ᜀ(XmlWriter A_0, XlsShape A_1)
	{
		int num = 6;
		int num2 = 10;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				if (A_1 == null)
				{
					num2 = 8;
					continue;
				}
				TextBoxShapeBase textBoxShapeBase = A_1 as TextBoxShapeBase;
				num2 = 5;
				continue;
			}
			case 1:
				goto IL_01C3;
			case 2:
				goto IL_0081;
			case 3:
				goto IL_012D;
			case 4:
			{
				TextBoxShapeBase textBoxShapeBase;
				A_0.WriteElementString(RecordTableEnumerator.b("栻嬽㠿㙁ቃ\u0745⑇⍉⭋⁍", num), RecordTableEnumerator.b("䤻䰽⸿硁㝃╅⁇⽉⅋⽍⍏网㥓㽕㭗⡙㍛ⵝཟѡ\u1063䭥୧թū呭Ὧᑱታή᭷ό䙻᭽\uf87f\ue181\ue183\uea85", num), textBoxShapeBase.VAlignment.ToString());
				num2 = 3;
				continue;
			}
			case 5:
			{
				TextBoxShapeBase textBoxShapeBase;
				if (textBoxShapeBase.HAlignment != CommentHAlignType.Left)
				{
					num2 = 12;
					continue;
				}
				goto IL_0164;
			}
			case 6:
			{
				TextBoxShapeBase textBoxShapeBase;
				if (textBoxShapeBase.VAlignment != CommentVAlignType.Top)
				{
					num2 = 4;
					continue;
				}
				goto IL_012D;
			}
			case 7:
				goto IL_0164;
			case 8:
				goto IL_0128;
			case 9:
			{
				TextBoxShapeBase textBoxShapeBase;
				if (!textBoxShapeBase.IsTextLocked)
				{
					num2 = 11;
					continue;
				}
				goto IL_0204;
			}
			case 10:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0128;
				}
				if (false)
				{
				}
				break;
			case 11:
				A_0.WriteElementString(RecordTableEnumerator.b("瀻儽⌿⥁၃⍅ぇ㹉", num), RecordTableEnumerator.b("䤻䰽⸿硁㝃╅⁇⽉⅋⽍⍏网㥓㽕㭗⡙㍛ⵝཟѡ\u1063䭥୧թū呭Ὧᑱታή᭷ό䙻᭽\uf87f\ue181\ue183\uea85", num), RecordTableEnumerator.b("稻弽ⰿㅁ⅃", num));
				num2 = 1;
				continue;
			case 12:
			{
				if (true)
				{
				}
				TextBoxShapeBase textBoxShapeBase;
				A_0.WriteElementString(RecordTableEnumerator.b("栻嬽㠿㙁\u0c43\u0745⑇⍉⭋⁍", num), RecordTableEnumerator.b("䤻䰽⸿硁㝃╅⁇⽉⅋⽍⍏网㥓㽕㭗⡙㍛ⵝཟѡ\u1063䭥୧թū呭Ὧᑱታή᭷ό䙻᭽\uf87f\ue181\ue183\uea85", num), textBoxShapeBase.HAlignment.ToString());
				num2 = 7;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			num2 = 0;
			continue;
			IL_012D:
			num2 = 9;
			continue;
			IL_0164:
			num2 = 6;
		}
		IL_0081:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬻䰽⤿㙁⅃㑅", num));
		IL_0128:
		throw new ArgumentNullException(RecordTableEnumerator.b("伻嘽ℿ㉁⅃", num));
		IL_01C3:
		IL_0204:
		base.ᜀ(A_0, A_1);
	}
}
