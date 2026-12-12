using System;
using System.Collections.Generic;
using Spire.CompoundFile.Doc;
using Spire.Doc;

// Token: 0x020003C5 RID: 965
internal class spr\u1C8B
{
	// Token: 0x06003673 RID: 13939 RVA: 0x0032F548 File Offset: 0x0032E548
	internal static Dictionary<string, FieldType> ᜃ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_0068;
			case 2:
				goto IL_005B;
			}
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_005B:
				spr\u1C8B.ᜁ();
				num = 1;
				break;
			default:
				if (false)
				{
				}
				if (spr\u1C8B.ᜀ != null)
				{
					goto IL_006A;
				}
				num = 2;
				break;
			}
		}
		IL_0068:
		IL_006A:
		return spr\u1C8B.ᜀ;
	}

	// Token: 0x06003674 RID: 13940 RVA: 0x0032F5C4 File Offset: 0x0032E5C4
	internal static Dictionary<FieldType, string> ᜂ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_005B;
			case 1:
				goto IL_0068;
			}
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_005B:
				spr\u1C8B.ᜀ();
				num = 1;
				break;
			default:
				if (false)
				{
				}
				if (spr\u1C8B.ᜁ != null)
				{
					goto IL_006A;
				}
				num = 0;
				break;
			}
		}
		IL_0068:
		IL_006A:
		return spr\u1C8B.ᜁ;
	}

	// Token: 0x06003675 RID: 13941 RVA: 0x0032F640 File Offset: 0x0032E640
	internal spr\u1C8B()
	{
	}

	// Token: 0x06003676 RID: 13942 RVA: 0x0032F654 File Offset: 0x0032E654
	internal static FieldType ᜀ(string A_0)
	{
		int num = 9;
		string text;
		for (;;)
		{
			char[] array = new char[] { ' ', '\u00a0', '"' };
			string[] array2 = A_0.TrimStart(new char[0]).Split(array);
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (text.StartsWith(ClipboardData.b("剮", num)))
					{
						num2 = 4;
						continue;
					}
					num2 = 3;
					continue;
				case 1:
					goto IL_0063;
				case 2:
					goto IL_0085;
				case 3:
					if (spr\u1C8B.ᜃ().ContainsKey(text))
					{
						num2 = 2;
						continue;
					}
					return FieldType.FieldUnknown;
				case 4:
					return FieldType.FieldExpression;
				case 5:
					if (array2.Length == 0)
					{
						num2 = 1;
						continue;
					}
					text = array2[0].ToUpper();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A4;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				}
				break;
			}
		}
		IL_0063:
		throw new Exception(string.Format(ClipboardData.b("㱮ŰᙲᙴṶὸቺ\u187c᭾ꆀ\ue582\uec84\ue286\ue588\uef8a\uee8c\ue08e\uf590\uf692떔ﺖ\uea98뮚\uf39c\uf09e햠莢펤욦얨슪즬膮", num), A_0));
		IL_0085:
		IL_00A4:
		return spr\u1C8B.ᜃ()[text];
	}

	// Token: 0x06003677 RID: 13943 RVA: 0x0032F784 File Offset: 0x0032E784
	internal static string ᜀ(FieldType A_0)
	{
		if (spr\u1C8B.ᜂ().ContainsKey(A_0))
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0035;
			}
			if (false)
			{
			}
			IL_0035:
			if (true)
			{
			}
			return spr\u1C8B.ᜂ()[A_0];
		}
		return null;
	}

	// Token: 0x06003678 RID: 13944 RVA: 0x0032F7DC File Offset: 0x0032E7DC
	internal static bool ᜀ(sprᝑ A_0)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_006B;
			case 1:
				return false;
			case 2:
				num = 5;
				continue;
			case 4:
				if (A_0.ᜈ() != FieldType.FieldFormCheckBox)
				{
					num = 2;
					continue;
				}
				return true;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return false;
				default:
					if (false)
					{
					}
					if (A_0.ᜈ() != FieldType.FieldFormDropDown)
					{
						num = 0;
						continue;
					}
					return true;
				}
				break;
			}
			if (A_0 == null)
			{
				num = 1;
			}
			else
			{
				if (true)
				{
				}
				num = 4;
			}
		}
		return false;
		IL_006B:
		return A_0.ᜈ() == FieldType.FieldFormTextInput;
	}

	// Token: 0x06003679 RID: 13945 RVA: 0x0032F898 File Offset: 0x0032E898
	private static void ᜁ()
	{
		int num = 19;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		spr\u1C8B.ᜀ = new Dictionary<string, FieldType>();
		spr\u1C8B.ᜀ.Add(ClipboardData.b("䑸", num), FieldType.FieldFormula);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㡸㽺⭼㹾쾀삂삄", num), FieldType.FieldAdvance);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㡸⡺㙼", num), FieldType.FieldAsk);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㡸\u2e7a⥼㝾캀톂", num), FieldType.FieldAuthor);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㡸\u2e7a⥼ま쾀횂좄", num), FieldType.FieldAutoNum);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㡸\u2e7a⥼ま쾀횂좄쮆캈잊", num), FieldType.FieldAutoNumLegal);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㡸\u2e7a⥼ま쾀횂좄좆\udc88\udf8a", num), FieldType.FieldAutoNumOutline);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㡸\u2e7a⥼ま햀욂\udd84펆", num), FieldType.FieldAutoText);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㡸\u2e7a⥼ま햀욂\udd84펆얈슊\ude8c\udb8e", num), FieldType.FieldAutoTextList);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㭸㩺⽼㱾캀잂삄", num), FieldType.FieldBarCode);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㩸㑺ぼ㉾쒀춂톄풆", num), FieldType.FieldComments);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㩸㑺ぼ⽾삀톂삄", num), FieldType.FieldCompare);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㩸⥺㡼㹾햀욂솄욆\udd88캊", num), FieldType.FieldCreateDate);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㵸㩺⥼㹾쎀슂횄슆", num), FieldType.FieldDatabase);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㵸㩺⥼㩾", num), FieldType.FieldDate);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㵸㑺㹼⽾펀첂햄슆\udb88\udf8a풌", num), FieldType.FieldDocProperty);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㵸㑺㹼⥾삀톂첄욆쮈잊좌", num), FieldType.FieldDocVariable);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㱸㽺㑼⭾햀쪂좄슆", num), FieldType.FieldEditTime);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㱸⩺", num), FieldType.FieldExpression);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㽸㉺ㅼ㩾쾀슂좄슆", num), FieldType.FieldFileName);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㽸㉺ㅼ㩾튀쪂\udf84슆", num), FieldType.FieldFileSize);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㽸㉺ㅼ㍾좀춂", num), FieldType.FieldFillIn);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㹸㑺⥼ま쎀횂톄펆욈얊", num), FieldType.FieldGoToButton);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("ㅸ≺\u2d7c㩾펀쾂첄즆슈", num), FieldType.FieldHyperlink);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("へ㵺", num), FieldType.FieldIf);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("へ㕺㹼㍾풀잂삄펆첈펊\ud98c", num), FieldType.FieldIncludeText);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("へ㕺㹼㍾풀잂삄힆삈좊\ud98c\uda8e쎐횒", num), FieldType.FieldIncludePicture);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("へ㕺㥼㩾\ud980", num), FieldType.FieldIndex);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("へ㕺㭼ま", num), FieldType.FieldInfo);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㉸㹺⑼⡾캀톂솄풆", num), FieldType.FieldKeyWord);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㕸㩺\u2e7c⭾튀슂펄슆춈즊풌", num), FieldType.FieldLastSavedBy);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㕸㉺㍼㑾", num), FieldType.FieldLink);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㕸㉺\u2e7c⭾쾀횂좄", num), FieldType.FieldListNum);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㑸㩺㹼\u2d7e캀솂킄펆\udd88쒊쎌", num), FieldType.FieldMacroButton);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㑸㹺⽼㡾쒀얂첄슆얈쾊", num), FieldType.FieldMergeField);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㑸㹺⽼㡾쒀톂삄쒆", num), FieldType.FieldMergeRec);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㑸㹺⽼㡾쒀킂삄횆", num), FieldType.FieldMergeSeq);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㝸㹺╼⭾", num), FieldType.FieldNext);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㝸㹺╼⭾좀얂", num), FieldType.FieldNextIf);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㝸㑺⥼㩾펀욂쎄", num), FieldType.FieldNoteRef);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㝸\u2e7aぼ㱾즀슂힄풆", num), FieldType.FieldNumChars);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㝸\u2e7aぼ⽾삀쒂삄풆", num), FieldType.FieldNumPages);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㝸\u2e7aぼ⡾캀톂솄풆", num), FieldType.FieldNumWords);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("⥸㩺㩼㩾", num), FieldType.FieldPage);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("⥸㩺㩼㩾펀욂쎄", num), FieldType.FieldPageRef);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("⥸⥺㑼ㅾ햀", num), FieldType.FieldPrint);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("⥸⥺㑼ㅾ햀잂쒄펆첈", num), FieldType.FieldPrintDate);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("⥸⥺㑼⥾삀힂삄", num), FieldType.FieldPrivate);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("⡸\u2e7a㉼⭾쒀", num), FieldType.FieldQuote);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("⭸㹺㭼", num), FieldType.FieldRef);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("⭸㽺", num), FieldType.FieldRefDoc);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("⭸㹺⭼ㅾ풀캂", num), FieldType.FieldRevisionNum);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("⩸㩺⭼㩾얀슂톄슆", num), FieldType.FieldSaveDate);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("⩸㹺㹼⭾좀첂쮄", num), FieldType.FieldSection);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("⩸㹺㹼⭾좀첂쮄힆좈첊좌\udc8e", num), FieldType.FieldSectionPages);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("⩸㹺ⱼ", num), FieldType.FieldSequence);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("⩸㹺⥼", num), FieldType.FieldSet);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("⩸ぺ㑼⽾좀얂", num), FieldType.FieldSkipIf);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("⩸⽺⑼㍾쒀톂삄솆", num), FieldType.FieldStyleRef);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("⩸\u2e7a㽼㕾쒀삂톄", num), FieldType.FieldSubject);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("⩸≺ぼ㵾캀쾂", num), FieldType.FieldSymbol);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("\u2d78㹺ぼ⽾춀슂톄슆", num), FieldType.FieldTemplate);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("\u2d78㉺ぼ㩾", num), FieldType.FieldTime);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("\u2d78㉺⥼㍾쒀", num), FieldType.FieldTitle);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("\u2d78㑺㱼", num), FieldType.FieldTOA);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("\u2d78㩺", num), FieldType.FieldTOAEntry);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("\u2d78㑺㹼", num), FieldType.FieldTOC);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("\u2d78㡺", num), FieldType.FieldTOCEntry);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("ⱸ⡺㡼\u2d7e삀잂솄햆첈\ud88a\ude8c", num), FieldType.FieldUserAddress);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("ⱸ⡺㡼\u2d7e좀춂첄펆삈쪊소\udc8e", num), FieldType.FieldUserInitials);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("ⱸ⡺㡼\u2d7e쾀슂좄슆", num), FieldType.FieldUserName);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("ⅸ㹺", num), FieldType.FieldIndexEntry);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("⩸㍺㱼⽾쒀", num), FieldType.FieldShape);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㡸㽺㥼㙾쾀", num), FieldType.FieldAddin);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㽸㑺⽼㉾슀쮂삄쒆슈즊슌힎", num), FieldType.FieldFormCheckBox);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㽸㑺⽼㉾얀톂쪄힆춈쒊\uda8c솎", num), FieldType.FieldFormDropDown);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㽸㑺⽼㉾햀욂\udd84펆", num), FieldType.FieldFormTextInput);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㩸㑺㍼⭾펀첂즄", num), FieldType.FieldOCX);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㱸㙺㽼㩾얀", num), FieldType.FieldEmbed);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㡸㽺㥼\u2d7e쒀킂횄얆얈쒊캌쒎", num), FieldType.FieldAddressBlock);
		spr\u1C8B.ᜀ.Add(ClipboardData.b("㭸㉺㥼㙾캀횂톄쮆삈얊좌", num), FieldType.FieldBidiOutline);
	}

	// Token: 0x0600367A RID: 13946 RVA: 0x0033011C File Offset: 0x0032F11C
	private static void ᜀ()
	{
		int num = 9;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0064;
			case 1:
				goto IL_007C;
			}
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0064:
				spr\u1C8B.ᜀ.Clear();
				spr\u1C8B.ᜀ = null;
				num2 = 1;
				break;
			default:
				if (false)
				{
				}
				if (spr\u1C8B.ᜀ == null)
				{
					goto IL_007E;
				}
				num2 = 0;
				break;
			}
		}
		IL_007C:
		IL_007E:
		spr\u1C8B.ᜁ = new Dictionary<FieldType, string>();
		spr\u1C8B.ᜁ.Add(FieldType.FieldFormula, ClipboardData.b("剮", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldAdvance, ClipboardData.b("\u2e6e㕰╲㑴㥶㩸㹺", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldAsk, ClipboardData.b("\u2e6e≰㡲", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldAuthor, ClipboardData.b("\u2e6e⑰❲㵴㡶⭸", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldAutoNum, ClipboardData.b("\u2e6e⑰❲㩴㥶ⱸ㙺", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldAutoNumLegal, ClipboardData.b("\u2e6e⑰❲㩴㥶ⱸ㙺ㅼ㡾춀", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldAutoNumOutline, ClipboardData.b("\u2e6e⑰❲㩴㥶ⱸ㙺㉼⩾햀", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldAutoText, ClipboardData.b("\u2e6e⑰❲㩴⍶㱸⍺⥼", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldAutoTextList, ClipboardData.b("\u2e6e⑰❲㩴⍶㱸⍺⥼㍾좀킂톄", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldBarCode, ClipboardData.b("\u2d6eばⅲ㙴㡶㵸㹺", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldComments, ClipboardData.b("Ɱ㹰㹲㡴㉶㝸⽺\u2e7c", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldCompare, ClipboardData.b("Ɱ㹰㹲╴㙶⭸㹺", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldCreateDate, ClipboardData.b("Ɱ⍰㙲㑴⍶㱸㽺㱼⭾쒀", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldDatabase, ClipboardData.b("⭮ば❲㑴㕶㡸⡺㡼", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldDate, ClipboardData.b("⭮ば❲ぴ", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldDocProperty, ClipboardData.b("⭮㹰ひ╴╶㙸⭺㡼\u2d7e햀\uda82", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldDocVariable, ClipboardData.b("⭮㹰ひ⍴㙶⭸㉺㱼㵾춀욂", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldEditTime, ClipboardData.b("⩮㕰㩲ⅴ⍶へ㙺㡼", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldExpression, ClipboardData.b("⩮⁰", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldFileName, ClipboardData.b("⥮㡰㽲ぴ㥶㡸㙺㡼", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldFileSize, ClipboardData.b("⥮㡰㽲ぴ⑶へⅺ㡼", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldFillIn, ClipboardData.b("⥮㡰㽲㥴㹶㝸", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldGoToButton, ClipboardData.b("⡮㹰❲㩴㕶ⱸ⽺⥼ま쾀", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldHyperlink, ClipboardData.b("❮⡰⍲ぴ╶㕸㉺㍼㑾", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldIf, ClipboardData.b("♮㝰", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldIncludeText, ClipboardData.b("♮㽰ひ㥴≶㵸㹺⥼㩾\ud980힂", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldIncludePicture, ClipboardData.b("♮㽰ひ㥴≶㵸㹺\u2d7c㙾슀힂킄햆첈", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldIndex, ClipboardData.b("♮㽰㝲ぴ⽶", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldInfo, ClipboardData.b("♮㽰㕲㩴", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldKeyWord, ClipboardData.b("⑮㑰⩲≴㡶⭸㽺\u2e7c", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldLastSavedBy, ClipboardData.b("⍮ば\u2072ⅴ⑶㡸\u2d7a㡼㭾쎀\uda82", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldLink, ClipboardData.b("⍮㡰㵲㹴", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldListNum, ClipboardData.b("⍮㡰\u2072ⅴ㥶ⱸ㙺", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldMacroButton, ClipboardData.b("≮ばひ❴㡶㭸\u2e7a⥼⭾캀춂", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldMergeField, ClipboardData.b("≮㑰ⅲ㉴㉶㽸㉺㡼㍾얀", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldMergeRec, ClipboardData.b("≮㑰ⅲ㉴㉶⭸㹺㹼", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldMergeSeq, ClipboardData.b("≮㑰ⅲ㉴㉶⩸㹺ⱼ", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldNext, ClipboardData.b("Ⅾ㑰⭲ⅴ", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldNextIf, ClipboardData.b("Ⅾ㑰⭲ⅴ㹶㽸", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldNoteRef, ClipboardData.b("Ⅾ㹰❲ぴ╶㱸㵺", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldNumChars, ClipboardData.b("Ⅾ⑰㹲㙴㽶㡸⥺\u2e7c", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldNumPages, ClipboardData.b("Ⅾ⑰㹲╴㙶㹸㹺\u2e7c", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldNumWords, ClipboardData.b("Ⅾ⑰㹲≴㡶⭸㽺\u2e7c", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldPage, ClipboardData.b("㽮ば㑲ぴ", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldPageRef, ClipboardData.b("㽮ば㑲ぴ╶㱸㵺", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldPrint, ClipboardData.b("㽮⍰㩲㭴⍶", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldPrintDate, ClipboardData.b("㽮⍰㩲㭴⍶㵸㩺⥼㩾", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldPrivate, ClipboardData.b("㽮⍰㩲⍴㙶\u2d78㹺", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldQuote, ClipboardData.b("㹮⑰㱲ⅴ㉶", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldRef, ClipboardData.b("㵮㑰㕲", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldRefDoc, ClipboardData.b("㵮㕰", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldRevisionNum, ClipboardData.b("㵮㑰╲㭴≶㑸", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldSaveDate, ClipboardData.b("㱮ば╲ぴ㍶㡸⽺㡼", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldSection, ClipboardData.b("㱮㑰ひⅴ㹶㙸㕺", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldSectionPages, ClipboardData.b("㱮㑰ひⅴ㹶㙸㕺\u2d7c㹾욀욂횄", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldSequence, ClipboardData.b("㱮㑰≲", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldSet, ClipboardData.b("㱮㑰❲", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldSkipIf, ClipboardData.b("㱮㩰㩲╴㹶㽸", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldStyleRef, ClipboardData.b("㱮╰⩲㥴㉶⭸㹺㭼", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldSubject, ClipboardData.b("㱮⑰ㅲ㽴㉶㩸⽺", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldSymbol, ClipboardData.b("㱮⡰㹲㝴㡶㕸", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldTemplate, ClipboardData.b("㭮㑰㹲╴㭶㡸⽺㡼", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldTime, ClipboardData.b("㭮㡰㹲ぴ", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldTitle, ClipboardData.b("㭮㡰❲㥴㉶", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldTOA, ClipboardData.b("㭮㹰㉲", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldTOAEntry, ClipboardData.b("㭮ば", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldTOC, ClipboardData.b("㭮㹰ひ", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldTOCEntry, ClipboardData.b("㭮㉰", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldUserAddress, ClipboardData.b("㩮≰㙲❴㙶㵸㽺⽼㩾튀킂", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldUserInitials, ClipboardData.b("㩮≰㙲❴㹶㝸㉺⥼㙾삀쾂횄", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldUserName, ClipboardData.b("㩮≰㙲❴㥶㡸㙺㡼", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldIndexEntry, ClipboardData.b("㝮㑰", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldShape, ClipboardData.b("㱮㥰㉲╴㉶", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldAddin, ClipboardData.b("\u2e6e㕰㝲㱴㥶", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldFormCheckBox, ClipboardData.b("⥮㹰ⅲ㡴㑶ㅸ㹺㹼㑾쎀첂\udd84", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldFormDropDown, ClipboardData.b("⥮㹰ⅲ㡴㍶⭸㑺\u2d7c㭾캀풂쮄", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldFormTextInput, ClipboardData.b("⥮㹰ⅲ㡴⍶㱸⍺⥼", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldOCX, ClipboardData.b("Ɱ㹰㵲ⅴ╶㙸㝺", num));
		spr\u1C8B.ᜁ.Add(FieldType.FieldEmbed, ClipboardData.b("⩮㱰ㅲぴ㍶", num));
	}

	// Token: 0x040029B0 RID: 10672
	[ThreadStatic]
	private static Dictionary<string, FieldType> ᜀ;

	// Token: 0x040029B1 RID: 10673
	[ThreadStatic]
	private static Dictionary<FieldType, string> ᜁ;
}
