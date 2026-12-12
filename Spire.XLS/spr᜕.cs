using System;
using System.Xml;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Shapes;
using Spire.Xls.Core.Spreadsheet.XmlSerialization;

// Token: 0x020004B9 RID: 1209
internal class spr\u1715 : spr\u2175
{
	// Token: 0x06004AAF RID: 19119 RVA: 0x002D4300 File Offset: 0x002D3300
	public override void ᜀ(XmlWriter A_0, XlsShape A_1, sprᡟ A_2, RelationsCollection A_3)
	{
		int num = 15;
		switch (0)
		{
		default:
			for (;;)
			{
				IL_002C:
				if (true)
				{
				}
				XlsComboBoxShape xlsComboBoxShape = A_1 as XlsComboBoxShape;
				for (;;)
				{
					IL_003B:
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (xlsComboBoxShape.ComboType != ExcelComboType.AutoFilter)
							{
								num2 = 2;
								continue;
							}
							return;
						case 1:
							return;
						case 2:
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_003B;
							}
							if (false)
							{
							}
							A_0.WriteStartElement(RecordTableEnumerator.b("㙄⽆⡈㭊⡌", num), RecordTableEnumerator.b("い㕆❈煊㹌ⱎ㥐㙒㡔㙖⩘癚ぜ㙞ɠᅢ\u0a64ᑦ٨൪ᥬ䉮ተᱲᡴ䵶\u0f78ᙺᅼ", num));
							string text = '#' + string.Format(RecordTableEnumerator.b("ᩄ㽆祈筊経罎๐❒⹔杖\u2458", num), A_1.InnerSpRecord.\u1714());
							string text2 = string.Format(RecordTableEnumerator.b("ᩄ㽆祈筊経罎๐⁒⹔杖\u2458", num), A_1.ShapeId);
							A_0.WriteAttributeString(RecordTableEnumerator.b("ⱄ⍆", num), text2);
							A_0.WriteAttributeString(RecordTableEnumerator.b("ㅄ㹆㥈⹊", num), text);
							string text3 = RecordTableEnumerator.b("⡄♆㭈ⱊ\u244cⅎ籐㽒ごㅖⵘ慚", num) + A_1.Left.ToString();
							string text4 = RecordTableEnumerator.b("⡄♆㭈ⱊ\u244cⅎ籐❒㩔❖捘", num) + A_1.Top.ToString();
							string text5 = RecordTableEnumerator.b("㉄⹆ⵈ㽊╌畎", num) + A_1.Width.ToString();
							string text6 = RecordTableEnumerator.b("ⵄ≆⁈ⱊ╌㭎歐", num) + A_1.Height.ToString();
							string text7 = string.Format(RecordTableEnumerator.b("㹄睆㑈灊㙌繎ⱐ桒⹔敖\u2458恚♜汞ᱠ", num), new object[] { text3, text4, text5, text6 });
							A_0.WriteAttributeString(RecordTableEnumerator.b("㙄㍆え❊⡌", num), text7);
							this.ᜀ(A_0, A_1 as XlsComboBoxShape);
							A_0.WriteEndElement();
							num2 = 1;
							continue;
						}
						}
						goto IL_002C;
					}
				}
			}
			return;
		}
	}

	// Token: 0x06004AB0 RID: 19120 RVA: 0x002D4528 File Offset: 0x002D3528
	public override void ᜀ(XmlWriter A_0, Type A_1)
	{
		int num = 0;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		A_0.WriteStartElement(RecordTableEnumerator.b("䔵倷嬹䰻嬽㐿㭁㑃⍅", num), RecordTableEnumerator.b("䌵䨷吹ػ䴽⌿⩁⅃⭅⥇㥉態⍍㥏ㅑ♓㥕⭗㕙㩛⩝䵟š\u0b63\u0b65剧ᱩūɭ", num));
		string text = string.Format(RecordTableEnumerator.b("椵䀷ਹ\u0c3b\u0e3d瀿ᵁぃ㵅硇㝉", num), 201);
		A_0.WriteAttributeString(RecordTableEnumerator.b("張尷", num), text);
		A_0.WriteAttributeString(RecordTableEnumerator.b("唵圷唹主娽㌿⭁㹃⍅", num), RecordTableEnumerator.b("еषహ\u0c3b\u0e3d氿灁畃灅硇穉", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("䔵䠷丹", num), RecordTableEnumerator.b("䌵䨷吹ػ䴽⌿⩁⅃⭅⥇㥉態⍍㥏ㅑ♓㥕⭗㕙㩛⩝䵟š\u0b63\u0b65剧թ੫\u086d\u196fᅱᅳ䱵\u1777ᱹ\u1a7b\u177d\ue37f\ue781", num), 201.ToString());
		A_0.WriteAttributeString(RecordTableEnumerator.b("䘵夷丹吻", num), RecordTableEnumerator.b("嬵ᐷ嘹\u103bఽ焿瑁瑃癅㩇硉絋硍恏扑硓㩕橗歙橛湝偟乡ᱣ\u0365", num));
		A_0.WriteEndElement();
	}

	// Token: 0x06004AB1 RID: 19121 RVA: 0x002D463C File Offset: 0x002D363C
	private new void ᜀ(XmlWriter A_0, XlsComboBoxShape A_1)
	{
		int num = 15;
		switch (0)
		{
		default:
			for (;;)
			{
				IL_0044:
				A_0.WriteStartElement(RecordTableEnumerator.b("ل⭆⁈⹊⍌㭎ᕐ㉒⅔㙖", num), RecordTableEnumerator.b("い㕆❈煊㹌ⱎ㥐㙒㡔㙖⩘癚ぜ㙞ɠᅢ\u0a64ᑦ٨൪ᥬ䉮ተᱲᡴ䵶ᙸᵺ᭼ᙾ\ue280\ue682뾄\ue286\uf188\ue88a\ue88c\ue38e", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("\u0a44╆⍈⹊⹌㭎Ր⩒╔㉖", num), RecordTableEnumerator.b("ń㕆♈㭊", num));
				A_0.WriteElementString(RecordTableEnumerator.b("ᙄ⹆㍈⹊ᩌ♎═㭒ᙔ㉖㕘㝚⹜", num), RecordTableEnumerator.b("い㕆❈煊㹌ⱎ㥐㙒㡔㙖⩘癚ぜ㙞ɠᅢ\u0a64ᑦ٨൪ᥬ䉮ተᱲᡴ䵶ᙸᵺ᭼ᙾ\ue280\ue682뾄\ue286\uf188\ue88a\ue88c\ue38e", num), (!A_1.IsSizeWithCell).ToString());
				string text = spr\u2175.ᜀ(A_1);
				A_0.WriteElementString(RecordTableEnumerator.b("ф⥆⩈⍊≌㵎", num), RecordTableEnumerator.b("い㕆❈煊㹌ⱎ㥐㙒㡔㙖⩘癚ぜ㙞ɠᅢ\u0a64ᑦ٨൪ᥬ䉮ተᱲᡴ䵶ᙸᵺ᭼ᙾ\ue280\ue682뾄\ue286\uf188\ue88a\ue88c\ue38e", num), text);
				A_0.WriteElementString(RecordTableEnumerator.b("ф㉆㵈⑊Ō♎㽐㙒", num), RecordTableEnumerator.b("い㕆❈煊㹌ⱎ㥐㙒㡔㙖⩘癚ぜ㙞ɠᅢ\u0a64ᑦ٨൪ᥬ䉮ተᱲᡴ䵶ᙸᵺ᭼ᙾ\ue280\ue682뾄\ue286\uf188\ue88a\ue88c\ue38e", num), RecordTableEnumerator.b("\u0344♆╈㡊⡌", num));
				IXLSRange linkedCell = A_1.LinkedCell;
				int num2 = 2;
				for (;;)
				{
					IXLSRange listFillRange;
					switch (num2)
					{
					case 0:
						A_0.WriteElementString(RecordTableEnumerator.b("\u0344⩆╈⩊Ō♎㽐㡒", num), RecordTableEnumerator.b("い㕆❈煊㹌ⱎ㥐㙒㡔㙖⩘癚ぜ㙞ɠᅢ\u0a64ᑦ٨൪ᥬ䉮ተᱲᡴ䵶ᙸᵺ᭼ᙾ\ue280\ue682뾄\ue286\uf188\ue88a\ue88c\ue38e", num), linkedCell.RangeAddress);
						num2 = 1;
						continue;
					case 1:
						goto IL_023C;
					case 2:
						if (linkedCell != null)
						{
							num2 = 0;
							continue;
						}
						goto IL_023C;
					case 3:
						goto IL_013F;
					case 4:
						A_0.WriteElementString(RecordTableEnumerator.b("\u0344⩆╈⩊Ὄ⹎㽐㑒ご", num), RecordTableEnumerator.b("い㕆❈煊㹌ⱎ㥐㙒㡔㙖⩘癚ぜ㙞ɠᅢ\u0a64ᑦ٨൪ᥬ䉮ተᱲᡴ䵶ᙸᵺ᭼ᙾ\ue280\ue682뾄\ue286\uf188\ue88a\ue88c\ue38e", num), listFillRange.RangeAddressLocal);
						num2 = 3;
						continue;
					case 5:
						if (listFillRange != null)
						{
							num2 = 4;
							continue;
						}
						goto IL_013F;
					case 6:
						if (!A_1.Display3DShading)
						{
							num2 = 8;
							continue;
						}
						goto IL_03AA;
					case 7:
						goto IL_0237;
					case 8:
						A_0.WriteElementString(RecordTableEnumerator.b("\u0b44⡆ᵈ⍊㽌⩎㑐\u1752杔", num), RecordTableEnumerator.b("い㕆❈煊㹌ⱎ㥐㙒㡔㙖⩘癚ぜ㙞ɠᅢ\u0a64ᑦ٨൪ᥬ䉮ተᱲᡴ䵶ᙸᵺ᭼ᙾ\ue280\ue682뾄\ue286\uf188\ue88a\ue88c\ue38e", num), string.Empty);
						num2 = 7;
						continue;
					}
					break;
					IL_013F:
					A_0.WriteElementString(RecordTableEnumerator.b("ᙄ≆╈", num), RecordTableEnumerator.b("い㕆❈煊㹌ⱎ㥐㙒㡔㙖⩘癚ぜ㙞ɠᅢ\u0a64ᑦ٨൪ᥬ䉮ተᱲᡴ䵶ᙸᵺ᭼ᙾ\ue280\ue682뾄\ue286\uf188\ue88a\ue88c\ue38e", num), A_1.SelectedIndex.ToString());
					num2 = 6;
					continue;
					IL_023C:
					A_0.WriteElementString(RecordTableEnumerator.b("ፄ♆╈", num), RecordTableEnumerator.b("い㕆❈煊㹌ⱎ㥐㙒㡔㙖⩘癚ぜ㙞ɠᅢ\u0a64ᑦ٨൪ᥬ䉮ተᱲᡴ䵶ᙸᵺ᭼ᙾ\ue280\ue682뾄\ue286\uf188\ue88a\ue88c\ue38e", num), RecordTableEnumerator.b("睄", num));
					A_0.WriteElementString(RecordTableEnumerator.b("ࡄ⹆❈", num), RecordTableEnumerator.b("い㕆❈煊㹌ⱎ㥐㙒㡔㙖⩘癚ぜ㙞ɠᅢ\u0a64ᑦ٨൪ᥬ䉮ተᱲᡴ䵶ᙸᵺ᭼ᙾ\ue280\ue682뾄\ue286\uf188\ue88a\ue88c\ue38e", num), RecordTableEnumerator.b("畄", num));
					A_0.WriteElementString(RecordTableEnumerator.b("ࡄ♆ㅈ", num), RecordTableEnumerator.b("い㕆❈煊㹌ⱎ㥐㙒㡔㙖⩘癚ぜ㙞ɠᅢ\u0a64ᑦ٨൪ᥬ䉮ተᱲᡴ䵶ᙸᵺ᭼ᙾ\ue280\ue682뾄\ue286\uf188\ue88a\ue88c\ue38e", num), RecordTableEnumerator.b("睄", num));
					A_0.WriteElementString(RecordTableEnumerator.b("\u0c44⥆⩈", num), RecordTableEnumerator.b("い㕆❈煊㹌ⱎ㥐㙒㡔㙖⩘癚ぜ㙞ɠᅢ\u0a64ᑦ٨൪ᥬ䉮ተᱲᡴ䵶ᙸᵺ᭼ᙾ\ue280\ue682뾄\ue286\uf188\ue88a\ue88c\ue38e", num), RecordTableEnumerator.b("瑄", num));
					A_0.WriteElementString(RecordTableEnumerator.b("ᕄ♆⹈⹊", num), RecordTableEnumerator.b("い㕆❈煊㹌ⱎ㥐㙒㡔㙖⩘癚ぜ㙞ɠᅢ\u0a64ᑦ٨൪ᥬ䉮ተᱲᡴ䵶ᙸᵺ᭼ᙾ\ue280\ue682뾄\ue286\uf188\ue88a\ue88c\ue38e", num), RecordTableEnumerator.b("組", num));
					A_0.WriteElementString(RecordTableEnumerator.b("ń㽆", num), RecordTableEnumerator.b("い㕆❈煊㹌ⱎ㥐㙒㡔㙖⩘癚ぜ㙞ɠᅢ\u0a64ᑦ٨൪ᥬ䉮ተᱲᡴ䵶ᙸᵺ᭼ᙾ\ue280\ue682뾄\ue286\uf188\ue88a\ue88c\ue38e", num), RecordTableEnumerator.b("瑄牆", num));
					listFillRange = A_1.ListFillRange;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0044;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 5;
						break;
					}
				}
			}
			IL_0237:
			IL_03AA:
			A_0.WriteElementString(RecordTableEnumerator.b("ᙄ≆╈Ὂ㑌㽎㑐", num), RecordTableEnumerator.b("い㕆❈煊㹌ⱎ㥐㙒㡔㙖⩘癚ぜ㙞ɠᅢ\u0a64ᑦ٨൪ᥬ䉮ተᱲᡴ䵶ᙸᵺ᭼ᙾ\ue280\ue682뾄\ue286\uf188\ue88a\ue88c\ue38e", num), spr\u1B68.SelectionTypes.Single.ToString());
			A_0.WriteElementString(RecordTableEnumerator.b("\u0944цᵈ", num), RecordTableEnumerator.b("い㕆❈煊㹌ⱎ㥐㙒㡔㙖⩘癚ぜ㙞ɠᅢ\u0a64ᑦ٨൪ᥬ䉮ተᱲᡴ䵶ᙸᵺ᭼ᙾ\ue280\ue682뾄\ue286\uf188\ue88a\ue88c\ue38e", num), RecordTableEnumerator.b("\u0b44⡆㭈♊ⱌ⍎", num));
			A_0.WriteElementString(RecordTableEnumerator.b("ń㕆♈㭊Ṍ㭎⡐㽒ご", num), RecordTableEnumerator.b("い㕆❈煊㹌ⱎ㥐㙒㡔㙖⩘癚ぜ㙞ɠᅢ\u0a64ᑦ٨൪ᥬ䉮ተᱲᡴ䵶ᙸᵺ᭼ᙾ\ue280\ue682뾄\ue286\uf188\ue88a\ue88c\ue38e", num), spr\u1B68.DropStyles.Combo.ToString());
			A_0.WriteElementString(RecordTableEnumerator.b("ń㕆♈㭊Ō♎㽐㙒♔", num), RecordTableEnumerator.b("い㕆❈煊㹌ⱎ㥐㙒㡔㙖⩘癚ぜ㙞ɠᅢ\u0a64ᑦ٨൪ᥬ䉮ተᱲᡴ䵶ᙸᵺ᭼ᙾ\ue280\ue682뾄\ue286\uf188\ue88a\ue88c\ue38e", num), A_1.DropDownLines.ToString());
			A_0.WriteEndElement();
			return;
		}
	}
}
