using System;
using System.Globalization;
using System.Threading;
using Spire.CompoundFile.Doc;
using Spire.Doc;
using Spire.Doc.Documents;
using Spire.Doc.Fields;

// Token: 0x02000372 RID: 882
internal class sprអ
{
	// Token: 0x0600316F RID: 12655 RVA: 0x002DC060 File Offset: 0x002DB060
	public static void ᜀ(FormField A_0, spr\u258D A_1)
	{
		switch (0)
		{
		default:
		{
			DropDownFormField dropDownFormField;
			for (;;)
			{
				A_0.Name = A_1.ᜂ();
				int num = 10;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_02B2;
					case 1:
					{
						int num2;
						if (num2 >= A_1.ᜌ().Count)
						{
							num = 6;
							continue;
						}
						dropDownFormField.DropDownItems.Add(A_1.ᜌ()[num2]);
						num2++;
						num = 13;
						continue;
					}
					case 2:
						if (A_1.ᜉ() == FieldType.FieldFormCheckBox)
						{
							num = 0;
							continue;
						}
						num = 16;
						continue;
					case 3:
						goto IL_01C1;
					case 4:
					{
						TextFormField textFormField;
						if (textFormField.TextFieldType == TextFormFieldType.RegularText)
						{
							num = 15;
							continue;
						}
						return;
					}
					case 5:
						A_0.Help = A_1.ᜄ();
						A_0.MacroOnEnd = A_1.ᜈ();
						A_0.MacroOnStart = A_1.ᜅ();
						A_0.StatusBarHelp = A_1.ᜏ();
						A_0.InnerValue = A_1.\u1713();
						A_0.Params = (int)A_1.\u1716();
						num = 3;
						continue;
					case 6:
						num = 7;
						continue;
					case 7:
						if (A_1.ᜌ().Count > 0)
						{
							num = 12;
							continue;
						}
						return;
					case 8:
					{
						TextFormField textFormField = A_0 as TextFormField;
						textFormField.MaximumLength = A_1.ᜍ();
						textFormField.StringFormat = A_1.ᜎ();
						textFormField.TextFieldType = A_1.ᜊ();
						textFormField.DefaultText = A_1.ᜆ();
						num = 4;
						continue;
					}
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01C1;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							goto IL_02B7;
						}
						break;
					case 10:
						if (A_1.ᜂ() != null)
						{
							num = 5;
							continue;
						}
						return;
					case 11:
					{
						dropDownFormField = A_0 as DropDownFormField;
						dropDownFormField.DefaultDropDownValue = A_1.ᜐ();
						dropDownFormField.DropDownSelectedIndex = A_1.ᜁ();
						int num2 = 0;
						num = 9;
						continue;
					}
					case 12:
						goto IL_0254;
					case 13:
						goto IL_02B7;
					case 14:
						goto IL_0226;
					case 15:
					{
						TextFormField textFormField;
						textFormField.TextFormat = sprអ.ᜁ(A_1.ᜎ());
						num = 14;
						continue;
					}
					case 16:
						if (A_1.ᜉ() == FieldType.FieldFormTextInput)
						{
							num = 8;
							continue;
						}
						return;
					}
					break;
					IL_01C1:
					if (A_1.ᜉ() == FieldType.FieldFormDropDown)
					{
						num = 11;
						continue;
					}
					num = 2;
					continue;
					IL_02B7:
					num = 1;
				}
			}
			IL_0226:
			return;
			IL_0254:
			dropDownFormField.DropDownValue = A_1.\u1712();
			return;
			IL_02B2:
			CheckBoxFormField checkBoxFormField = A_0 as CheckBoxFormField;
			checkBoxFormField.CheckBoxSize = A_1.ᜋ() / 2;
			checkBoxFormField.DefaultCheckBoxValue = A_1.ᜑ();
			return;
		}
		}
	}

	// Token: 0x06003170 RID: 12656 RVA: 0x002DC350 File Offset: 0x002DB350
	public static void ᜀ(spr\u258D A_0, FormField A_1)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			DropDownFormField dropDownFormField;
			TextFormField textFormField;
			for (;;)
			{
				A_0.ᜆ(A_1.Help);
				A_0.ᜃ(A_1.MacroOnEnd);
				A_0.ᜄ(A_1.MacroOnStart);
				A_0.ᜀ((short)A_1.Params);
				A_0.ᜁ(A_1.Name);
				A_0.ᜇ(A_1.StatusBarHelp);
				A_0.ᜀ(A_1.InnerValue);
				int num2 = 16;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_018F;
						default:
							goto IL_02E5;
						}
						break;
					case 1:
						goto IL_0117;
					case 2:
						if (dropDownFormField.DropDownItems.Count > 0)
						{
							num2 = 12;
							continue;
						}
						return;
					case 3:
						A_0.ᜂ(dropDownFormField.DefaultDropDownValue);
						A_0.ᜃ(dropDownFormField.DropDownSelectedIndex);
						num2 = 2;
						continue;
					case 4:
						dropDownFormField = A_1 as DropDownFormField;
						num3 = 0;
						num2 = 1;
						continue;
					case 5:
						if (dropDownFormField.DropDownItems.Count <= dropDownFormField.DropDownSelectedIndex)
						{
							num2 = 15;
							continue;
						}
						goto IL_010A;
					case 6:
						if (num3 >= dropDownFormField.DropDownItems.Count)
						{
							if (true)
							{
							}
							num2 = 3;
							continue;
						}
						goto IL_018F;
					case 7:
						if (A_1.FormFieldType == FormFieldType.CheckBox)
						{
							num2 = 8;
							continue;
						}
						num2 = 14;
						continue;
					case 8:
						goto IL_0314;
					case 9:
						goto IL_0206;
					case 10:
						textFormField = A_1 as TextFormField;
						A_0.ᜁ(textFormField.MaximumLength);
						A_0.ᜀ(textFormField.TextFieldType);
						num2 = 11;
						continue;
					case 11:
						if (textFormField.TextFieldType == TextFormFieldType.RegularText)
						{
							num2 = 0;
							continue;
						}
						A_0.ᜅ(textFormField.StringFormat);
						A_0.ᜀ(textFormField.DefaultText);
						num2 = 9;
						continue;
					case 12:
						num2 = 5;
						continue;
					case 13:
						goto IL_0117;
					case 14:
						if (A_1.FormFieldType == FormFieldType.TextInput)
						{
							num2 = 10;
							continue;
						}
						return;
					case 15:
						goto IL_0361;
					case 16:
						if (A_1.FormFieldType == FormFieldType.DropDown)
						{
							num2 = 4;
							continue;
						}
						num2 = 7;
						continue;
					}
					break;
					IL_0117:
					num2 = 6;
					continue;
					IL_018F:
					A_0.ᜌ().Add(dropDownFormField.DropDownItems[num3].Text);
					num3++;
					num2 = 13;
				}
			}
			IL_010A:
			A_0.ᜂ(dropDownFormField.DropDownValue);
			return;
			IL_0206:
			return;
			IL_02E5:
			if (false)
			{
			}
			A_0.ᜅ(sprអ.ᜀ(textFormField));
			A_0.ᜀ(sprអ.ᜀ(textFormField.TextFormat, textFormField.DefaultText));
			textFormField.TextRange.Text = sprអ.ᜀ(textFormField.TextFormat, textFormField.TextRange.Text);
			return;
			IL_0314:
			CheckBoxFormField checkBoxFormField = A_1 as CheckBoxFormField;
			A_0.ᜄ(checkBoxFormField.CheckBoxSize * 2);
			A_0.ᜂ(checkBoxFormField.DefaultCheckBoxValue);
			return;
			IL_0361:
			throw new ArgumentException(ClipboardData.b("㕰Ų\u1a74ݶ㵸ᑺ\u0a7cᅾ좀\uf782\ue084\uea86ꦈﲊ\ue48cﮎ戀뎒ﲔ練ﶘﺚ\ue59c뾞", num) + dropDownFormField.DropDownSelectedIndex + ClipboardData.b("兰\u1772\u1a74ቶ\u0a78ᕺ婼\u0b7eꆀ\ue682ﶄ\uee86愈ﾊ", num));
		}
		}
	}

	// Token: 0x06003171 RID: 12657 RVA: 0x002DC6C4 File Offset: 0x002DB6C4
	private static TextFormat ᜁ(string A_0)
	{
		int num = 19;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!(A_0 == ClipboardData.b("㕸㑺⩼㩾펀삂쒄풆첈", num)))
				{
					num2 = 2;
					continue;
				}
				return TextFormat.Lowercase;
			case 1:
				num2 = 0;
				continue;
			case 2:
				goto IL_0124;
			case 4:
				goto IL_0061;
			case 5:
				num2 = 10;
				continue;
			case 6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0124;
				default:
					if (false)
					{
					}
					if (!(A_0 == ClipboardData.b("\u2d78㉺⥼㍾쒀ꎂ욄욆\uda88캊", num)))
					{
						num2 = 8;
						continue;
					}
					return TextFormat.Titlecase;
				}
				break;
			case 7:
				if (!(A_0 == ClipboardData.b("㽸㉺⽼Ȿ햀ꎂ욄욆\ud988슊\ud98c캎\udd90", num)))
				{
					num2 = 9;
					continue;
				}
				return TextFormat.FirstCapital;
			case 8:
				if (true)
				{
				}
				num2 = 4;
				continue;
			case 9:
				num2 = 6;
				continue;
			case 10:
				if (!(A_0 == ClipboardData.b("ⱸ⭺\u2d7c㩾펀삂쒄풆첈", num)))
				{
					num2 = 1;
					continue;
				}
				return TextFormat.Uppercase;
			}
			if (A_0 != null)
			{
				num2 = 5;
				continue;
			}
			return TextFormat.None;
			IL_0124:
			num2 = 7;
		}
		return TextFormat.Lowercase;
		IL_0061:
		return TextFormat.None;
	}

	// Token: 0x06003172 RID: 12658 RVA: 0x002DC82C File Offset: 0x002DB82C
	private static string ᜀ(TextFormField A_0)
	{
		int num = 2;
		for (;;)
		{
			TextFormat textFormat = A_0.TextFormat;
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
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch (textFormat)
						{
						case TextFormat.Uppercase:
							goto IL_00B6;
						case TextFormat.Lowercase:
							goto IL_0083;
						case TextFormat.FirstCapital:
							goto IL_0074;
						case TextFormat.Titlecase:
							goto IL_009F;
						default:
							num2 = 2;
							continue;
						}
						break;
					case 1:
						goto IL_009D;
					case 2:
						num2 = 1;
						continue;
					}
					break;
				}
				break;
			}
			}
		}
		IL_0074:
		return ClipboardData.b("\u2e67⍩㹫㵭⑯剱㝳㝵⡷㍹⡻㽽챿", num);
		IL_0083:
		return ClipboardData.b("⑧╩㭫⭭≯ㅱ㕳╵㵷", num);
		IL_009D:
		return string.Empty;
		IL_009F:
		if (true)
		{
		}
		return ClipboardData.b("㱧⍩㡫≭㕯剱㝳㝵⭷㽹", num);
		IL_00B6:
		return ClipboardData.b("㵧㩩㱫⭭≯ㅱ㕳╵㵷", num);
	}

	// Token: 0x06003173 RID: 12659 RVA: 0x002DC904 File Offset: 0x002DB904
	private static NumberFormat ᜀ(string A_0)
	{
		int num = 0;
		int num2 = 12;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 13;
				continue;
			case 1:
				if (!(A_0 == ClipboardData.b("䕥坧䥩屫䉭䁯䉱", num)))
				{
					num2 = 14;
					continue;
				}
				return NumberFormat.FloatingPointWithSpace;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00ED;
				default:
					goto IL_0158;
				}
				break;
			case 3:
				if (!(A_0 == ClipboardData.b("噥䑧婩屫", num)))
				{
					num2 = 0;
					continue;
				}
				return NumberFormat.FloatingPoint;
			case 4:
				num2 = 16;
				continue;
			case 5:
				num2 = 9;
				continue;
			case 6:
				num2 = 1;
				continue;
			case 7:
				num2 = 3;
				continue;
			case 8:
				goto IL_0113;
			case 9:
				goto IL_00ED;
			case 10:
				num2 = 11;
				continue;
			case 11:
				if (!(A_0 == ClipboardData.b("噥", num)))
				{
					num2 = 7;
					continue;
				}
				return NumberFormat.WholeNumber;
			case 13:
				if (!(A_0 == ClipboardData.b("噥䵧", num)))
				{
					num2 = 5;
					continue;
				}
				return NumberFormat.WholeNumberPercent;
			case 14:
				num2 = 8;
				continue;
			case 15:
				if (A_0.StartsWith(ClipboardData.b("䕥坧䥩屫䉭䁯䉱味", num)))
				{
					num2 = 2;
					continue;
				}
				return NumberFormat.None;
			case 16:
				if (!(A_0 == ClipboardData.b("䕥坧䥩屫", num)))
				{
					num2 = 6;
					continue;
				}
				goto IL_0163;
			}
			if (A_0 != null)
			{
				num2 = 10;
				continue;
			}
			goto IL_0113;
			IL_00ED:
			if (!(A_0 == ClipboardData.b("噥䑧婩屫䭭", num)))
			{
				num2 = 4;
				continue;
			}
			break;
			IL_0113:
			num2 = 15;
		}
		return NumberFormat.FloatingPointPercent;
		IL_0158:
		if (false)
		{
		}
		return NumberFormat.CurrencyFormat;
		IL_0163:
		if (true)
		{
		}
		return NumberFormat.WholeNumberWithSpace;
	}

	// Token: 0x06003174 RID: 12660 RVA: 0x002DCB20 File Offset: 0x002DBB20
	private static string ᜁ(NumberFormat A_0)
	{
		int num = 16;
		for (;;)
		{
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch (A_0)
					{
					case NumberFormat.WholeNumber:
						goto IL_00A1;
					case NumberFormat.FloatingPoint:
						goto IL_00E1;
					case NumberFormat.WholeNumberPercent:
						goto IL_00D2;
					case NumberFormat.FloatingPointPercent:
						goto IL_0092;
					case NumberFormat.WholeNumberWithSpace:
						goto IL_0083;
					case NumberFormat.FloatingPointWithSpace:
						goto IL_00C3;
					case NumberFormat.CurrencyFormat:
						goto IL_00B0;
					default:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num2 = 2;
							continue;
						}
						break;
					}
					break;
				case 1:
					goto IL_00C1;
				case 2:
					num2 = 1;
					continue;
				}
				break;
			}
		}
		IL_0083:
		return ClipboardData.b("啵䝷她䱻", num);
		IL_0092:
		return ClipboardData.b("䙵呷䩹䱻孽", num);
		IL_00A1:
		return ClipboardData.b("䙵", num);
		IL_00B0:
		return sprអ.ᜁ;
		IL_00C1:
		return string.Empty;
		IL_00C3:
		return ClipboardData.b("啵䝷她䱻剽끿늁", num);
		IL_00D2:
		return ClipboardData.b("䙵嵷", num);
		IL_00E1:
		return ClipboardData.b("䙵呷䩹䱻", num);
	}

	// Token: 0x06003175 RID: 12661 RVA: 0x002DCC24 File Offset: 0x002DBC24
	private static string ᜀ(NumberFormat A_0)
	{
		int num = 16;
		for (;;)
		{
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0055:
				switch (A_0)
				{
				case NumberFormat.WholeNumber:
				case NumberFormat.WholeNumberWithSpace:
					goto IL_00D1;
				case NumberFormat.FloatingPoint:
				case NumberFormat.FloatingPointWithSpace:
					goto IL_0092;
				case NumberFormat.WholeNumberPercent:
					goto IL_00E0;
				case NumberFormat.FloatingPointPercent:
					goto IL_0083;
				case NumberFormat.CurrencyFormat:
					goto IL_00AE;
				default:
					num2 = 0;
					break;
				}
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				num2 = 1;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 2;
					continue;
				case 1:
					goto IL_0055;
				case 2:
					goto IL_00AC;
				}
				break;
			}
		}
		IL_0083:
		return ClipboardData.b("䙵呷䩹䱻孽", num);
		IL_0092:
		return ClipboardData.b("䙵呷䩹䱻", num);
		IL_00AC:
		return string.Empty;
		IL_00AE:
		return ClipboardData.b("䙵呷䩹䱻幽", num) + sprអ.ᜀ.NumberFormat.CurrencySymbol;
		IL_00D1:
		return ClipboardData.b("䙵", num);
		IL_00E0:
		return ClipboardData.b("䙵嵷", num);
	}

	// Token: 0x06003176 RID: 12662 RVA: 0x002DCD28 File Offset: 0x002DBD28
	internal static string ᜀ(TextFormat A_0, string A_1)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			int num2 = 14;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					if (A_0 == TextFormat.FirstCapital)
					{
						num2 = 20;
						continue;
					}
					num2 = 7;
					continue;
				case 1:
				{
					int num4;
					if (num3 < num4 - 1)
					{
						num2 = 10;
						continue;
					}
					goto IL_0112;
				}
				case 2:
					if (A_0 == TextFormat.Uppercase)
					{
						num2 = 11;
						continue;
					}
					num2 = 15;
					continue;
				case 3:
				{
					int num5;
					string[] array;
					if (num5 >= array.Length)
					{
						num2 = 6;
						continue;
					}
					string text = array[num5];
					text[0].ToString().ToUpper() + text.Remove(0, 1);
					array[num5] = text;
					num5++;
					num2 = 17;
					continue;
				}
				case 4:
				{
					string[] array = A_1.Split(new char[] { ' ' });
					int num5 = 0;
					num2 = 8;
					continue;
				}
				case 5:
					goto IL_01C2;
				case 6:
				{
					A_1 = string.Empty;
					string[] array;
					int num4 = array.Length;
					num3 = 0;
					num2 = 5;
					continue;
				}
				case 7:
					if (A_0 == TextFormat.Titlecase)
					{
						num2 = 4;
						continue;
					}
					return A_1;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_025D;
					default:
						if (false)
						{
						}
						goto IL_029F;
					}
					break;
				case 9:
					return A_1;
				case 10:
					A_1 += ClipboardData.b("剱", num);
					num2 = 12;
					continue;
				case 11:
					goto IL_0258;
				case 12:
					goto IL_0112;
				case 13:
					num2 = 2;
					continue;
				case 15:
					if (A_0 == TextFormat.Lowercase)
					{
						num2 = 16;
						continue;
					}
					goto IL_025D;
				case 16:
					goto IL_01BD;
				case 17:
					goto IL_029F;
				case 18:
					goto IL_01C2;
				case 19:
				{
					int num4;
					if (num3 >= num4)
					{
						if (true)
						{
						}
						num2 = 9;
						continue;
					}
					string[] array;
					A_1 += array[num3];
					num2 = 1;
					continue;
				}
				case 20:
					goto IL_0279;
				}
				if (A_1 != string.Empty)
				{
					num2 = 13;
					continue;
				}
				return A_1;
				IL_0112:
				num3++;
				num2 = 18;
				continue;
				IL_01C2:
				num2 = 19;
				continue;
				IL_025D:
				num2 = 0;
				continue;
				IL_029F:
				num2 = 3;
			}
			IL_01BD:
			return A_1.ToLower();
			IL_0258:
			return A_1.ToUpper();
			IL_0279:
			return A_1[0].ToString().ToUpper() + A_1.Remove(0, 1);
		}
		}
	}

	// Token: 0x06003177 RID: 12663 RVA: 0x002DCFFC File Offset: 0x002DBFFC
	private static string ᜀ(string A_0, NumberFormat A_1, string A_2)
	{
		switch (0)
		{
		default:
		{
			int num = 10;
			double num2;
			string text;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0273;
				case 1:
					goto IL_0086;
				case 2:
					goto IL_0237;
				case 3:
					num2 *= 100.0;
					num2 = Math.Floor(num2);
					num2 /= 100.0;
					num = 12;
					continue;
				case 4:
					if (A_1 == NumberFormat.WholeNumberWithSpace)
					{
						num = 14;
						continue;
					}
					goto IL_0086;
				case 5:
					if (A_0 != string.Empty)
					{
						num = 13;
						continue;
					}
					goto IL_0187;
				case 6:
					try
					{
						num2 = Convert.ToDouble(A_2);
						goto IL_0120;
					}
					catch
					{
						return sprអ.ᜀ(A_1);
					}
					goto IL_00F8;
					IL_0120:
					num = 11;
					continue;
				case 7:
					if (true)
					{
					}
					text = text.Substring(1, text.Length - 1);
					num = 2;
					continue;
				case 8:
					goto IL_0081;
				case 9:
					if (num2 >= 1000.0)
					{
						return text;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return A_2;
					default:
						if (false)
						{
						}
						num = 7;
						continue;
					}
					break;
				case 11:
					switch (A_1)
					{
					case NumberFormat.WholeNumber:
					case NumberFormat.WholeNumberPercent:
						num = 17;
						continue;
					case NumberFormat.FloatingPoint:
					case NumberFormat.FloatingPointPercent:
						goto IL_00D8;
					case NumberFormat.WholeNumberWithSpace:
					case NumberFormat.FloatingPointWithSpace:
					case NumberFormat.CurrencyFormat:
						num = 4;
						continue;
					default:
						num = 16;
						continue;
					}
					break;
				case 12:
					goto IL_0216;
				case 13:
					goto IL_0185;
				case 14:
					goto IL_00F8;
				case 15:
					num = 5;
					continue;
				case 16:
					num = 15;
					continue;
				case 17:
					if (A_1 == NumberFormat.WholeNumberPercent)
					{
						num = 3;
						continue;
					}
					num2 = Math.Floor(num2);
					num = 0;
					continue;
				}
				if (A_1 == NumberFormat.None)
				{
					num = 8;
					continue;
				}
				A_2 = A_2.Replace('.', ',');
				num2 = 0.0;
				text = string.Empty;
				num = 6;
				continue;
				IL_0086:
				text = sprអ.ᜀ(A_0, num2);
				num = 9;
				continue;
				IL_00F8:
				num2 = Math.Floor(num2);
				num = 1;
			}
			IL_0081:
			return A_2;
			IL_00D8:
			return sprអ.ᜀ(A_0, num2);
			IL_0118:
			return sprអ.ᜀ(A_0, num2);
			IL_0185:
			return sprអ.ᜀ(A_0, num2);
			IL_0187:
			return string.Empty;
			IL_0216:
			goto IL_0118;
			IL_0237:
			return text;
			IL_0273:
			goto IL_0118;
		}
		}
	}

	// Token: 0x06003178 RID: 12664 RVA: 0x002DD294 File Offset: 0x002DC294
	private static string ᜀ(string A_0, double A_1)
	{
		double num2;
		for (;;)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0076:
				num = 2;
				break;
			default:
				if (false)
				{
				}
				num2 = 0.0;
				num = 0;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_0[A_0.Length - 1] == '%')
					{
						goto IL_0076;
					}
					num2 = Math.Round(A_1, 2);
					num = 7;
					continue;
				case 1:
					if (num2 > A_1)
					{
						num = 5;
						continue;
					}
					goto IL_00A7;
				case 2:
					A_1 *= 100.0;
					num2 = Math.Round(A_1, 2);
					num = 1;
					continue;
				case 3:
					goto IL_00A7;
				case 4:
					goto IL_00BE;
				case 5:
					num2 -= 0.01;
					num = 3;
					continue;
				case 6:
					num2 -= 0.01;
					if (true)
					{
					}
					num = 8;
					continue;
				case 7:
					if (num2 > A_1)
					{
						num = 6;
						continue;
					}
					goto IL_012E;
				case 8:
					goto IL_0110;
				}
				break;
				IL_00A7:
				num2 /= 100.0;
				num = 4;
			}
		}
		IL_00BE:
		IL_0110:
		IL_012E:
		return num2.ToString(A_0);
	}

	// Token: 0x0600317A RID: 12666 RVA: 0x002DD3F0 File Offset: 0x002DC3F0
	// Note: this type is marked as 'beforefieldinit'.
	static sprអ()
	{
		int num = 8;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		sprអ.ᜀ = Thread.CurrentThread.CurrentCulture;
		sprអ.ᜁ = string.Concat(new string[]
		{
			ClipboardData.b("䵭佯共䑳塵䡷䩹屻", num),
			sprអ.ᜀ.NumberFormat.CurrencySymbol,
			ClipboardData.b("啭塯共䭳啵䡷呹䱻乽ꁿ", num),
			sprអ.ᜀ.NumberFormat.CurrencySymbol,
			ClipboardData.b("䝭", num)
		});
	}

	// Token: 0x0400270A RID: 9994
	private static CultureInfo ᜀ;

	// Token: 0x0400270B RID: 9995
	private static string ᜁ;
}
