using System;
using System.Xml;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Shapes;
using Spire.Xls.Core.Spreadsheet.XmlSerialization;

// Token: 0x0200051C RID: 1308
internal class sprᲊ : spr\u1A78
{
	// Token: 0x06004F5F RID: 20319 RVA: 0x00300534 File Offset: 0x002FF534
	public override void ᜀ(XmlWriter A_0, XlsShape A_1, sprᡟ A_2, RelationsCollection A_3)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			XlsBitmapShape xlsBitmapShape;
			string text2;
			string text3;
			for (;;)
			{
				bool flag;
				string text;
				switch (num2)
				{
				case 0:
					A_0.WriteAttributeString(RecordTableEnumerator.b("尸强吼䬾@あ", num), spr\u1A78.ᜀ(xlsBitmapShape));
					num2 = 3;
					continue;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00DE;
					default:
						goto IL_0136;
					}
					break;
				case 2:
					goto IL_00F0;
				case 3:
					goto IL_011B;
				case 4:
					goto IL_0150;
				case 6:
					if (flag)
					{
						num2 = 8;
						continue;
					}
					text = RecordTableEnumerator.b("䴸䰺刼簾⑀⽂⥄ن❈⡊╌⁎⍐", num);
					text2 = RecordTableEnumerator.b("儸伺䤼伾筀求橄㑆⩈⍊⡌≎ぐ⁒答㡖⥘㹚㍜❞ౠར\u0364ࡦ᭨٪౬\u1b6eɰ嵲\u1a74նṸ呺\u197cൾ\ue080\uf482\uec84\ue986\uee88\ue68a\ue18cꂎꎐꎒꖔꆖ뚘\ue89a\ued9c\ued9e쒠슢솤풦솨캪좬\udbae\uf5b0솲풴삶킸햺\udabc", num);
					num2 = 10;
					continue;
				case 7:
					if (!flag)
					{
						num2 = 0;
						continue;
					}
					goto IL_01DB;
				case 8:
					if (true)
					{
					}
					text = RecordTableEnumerator.b("䬸帺儼氾⡀㥂⁄ن❈⡊╌⁎⍐", num);
					text2 = RecordTableEnumerator.b("儸伺䤼伾筀求橄㑆⩈⍊⡌≎ぐ⁒答㡖⥘㹚㍜❞ౠར\u0364ࡦ᭨٪౬\u1b6eɰ嵲\u1a74նṸ呺\u197cൾ\ue080\uf482\uec84\ue986\uee88\ue68a\ue18cꂎꎐꎒꖔꆖ뚘\uf89a\uf59cﺞ펠힢\ue1a4햦좨\udcaa쒬솮횰", num);
					num2 = 4;
					continue;
				case 9:
					goto IL_00DE;
				case 10:
					goto IL_0150;
				}
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				xlsBitmapShape = A_1 as XlsBitmapShape;
				num2 = 9;
				continue;
				IL_00DE:
				if (xlsBitmapShape == null)
				{
					num2 = 2;
					continue;
				}
				A_2.ᜋ();
				text3 = this.ᜀ(A_2, xlsBitmapShape, A_3);
				flag = !(A_1.Worksheet is XlsWorksheet);
				num2 = 6;
				continue;
				IL_0150:
				A_0.WriteStartElement(text, text2);
				num2 = 7;
			}
			IL_00F0:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䤸刺帼䬾㑀ㅂ⁄", num));
			IL_011B:
			goto IL_01DB;
			IL_0136:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("丸䤺吼䬾⑀ㅂ", num));
			IL_01DB:
			base.ᜁ(A_0, RecordTableEnumerator.b("弸䤺刼刾", num), A_1.LeftColumn, A_1.LeftColumnOffset, A_1.TopRow, A_1.TopRowOffset, A_1.Worksheet, text2);
			base.ᜁ(A_0, RecordTableEnumerator.b("䴸吺", num), A_1.RightColumn, A_1.RightColumnOffset, A_1.BottomRow, A_1.BottomRowOffset, A_1.Worksheet, text2);
			this.ᜀ(A_0, xlsBitmapShape, text3, A_2, text2);
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06004F60 RID: 20320 RVA: 0x00300798 File Offset: 0x002FF798
	private new void ᜀ(XmlWriter A_0, XlsBitmapShape A_1, string A_2, sprᡟ A_3, string A_4)
	{
		int num = 1;
		int num2 = 3;
		for (;;)
		{
			string macro;
			switch (num2)
			{
			case 0:
				goto IL_005C;
			case 1:
				goto IL_0216;
			case 2:
				num2 = 9;
				continue;
			case 4:
				if (A_1 == null)
				{
					if (true)
					{
					}
					num2 = 11;
					continue;
				}
				num2 = 10;
				continue;
			case 5:
				goto IL_01A5;
			case 6:
				goto IL_00C7;
			case 7:
				goto IL_0061;
			case 8:
				if (macro != null)
				{
					num2 = 7;
					continue;
				}
				goto IL_00C7;
			case 9:
				if (A_2.Length != 0)
				{
					A_0.WriteStartElement(RecordTableEnumerator.b("䜶倸堺", num), A_4);
					macro = A_1.Macro;
					num2 = 8;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0061;
				default:
					if (false)
					{
					}
					num2 = 1;
					continue;
				}
				break;
			case 10:
				if (A_2 != null)
				{
					num2 = 2;
					continue;
				}
				goto IL_0080;
			case 11:
				goto IL_00C2;
			case 12:
				if (A_4 == RecordTableEnumerator.b("弶䴸伺䴼Ծ湀求㙄⑆ⅈ⹊⁌⹎≐絒㩔❖㱘㕚╜㉞ൠբ\u0a64ᕦѨ੪ᥬᱮ彰ᱲݴၶ噸ὺ\u0f7cṾ\uf680\uea82\ueb84\ue086\ue488\ue78aꊌ붎ꆐꎒꎔ뢖\uea98\ueb9a\uef9c爵삠잢횤쾦첨캪\ud9ac\uebae쎰튲슴\udeb6ힸ\udcba", num))
				{
					num2 = 13;
					continue;
				}
				return;
			case 13:
				A_0.WriteStartElement(RecordTableEnumerator.b("吶唸刺堼儾㕀\u0742⑄㍆⡈", num), RecordTableEnumerator.b("弶䴸伺䴼Ծ湀求㙄⑆ⅈ⹊⁌⹎≐絒㩔❖㱘㕚╜㉞ൠբ\u0a64ᕦѨ੪ᥬᱮ彰ᱲݴၶ噸ὺ\u0f7cṾ\uf680\uea82\ueb84\ue086\ue488\ue78aꊌ붎ꆐꎒꎔ뢖\uea98\ueb9a\uef9c爵삠잢횤쾦첨캪\ud9ac\uebae쎰튲슴\udeb6ힸ\udcba", num));
				A_0.WriteEndElement();
				num2 = 5;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			num2 = 4;
			continue;
			IL_0061:
			A_0.WriteAttributeString(RecordTableEnumerator.b("娶堸堺似倾", num), macro);
			num2 = 6;
			continue;
			IL_00C7:
			this.ᜀ(A_0, A_1, A_3, A_4);
			this.ᜀ(A_0, A_1, A_2, A_4);
			this.ᜁ(A_0, A_1, A_4);
			A_0.WriteEndElement();
			num2 = 12;
		}
		IL_005C:
		throw new ArgumentNullException(RecordTableEnumerator.b("䀶䬸刺䤼娾㍀", num));
		IL_0080:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䔶尸场尼䬾⡀ⱂ⭄ๆⵈ", num));
		IL_00C2:
		throw new ArgumentNullException(RecordTableEnumerator.b("䜶倸堺䤼䨾㍀♂", num));
		IL_01A5:
		return;
		IL_0216:
		goto IL_0080;
	}

	// Token: 0x06004F61 RID: 20321 RVA: 0x003009C0 File Offset: 0x002FF9C0
	private new void ᜁ(XmlWriter A_0, XlsBitmapShape A_1, string A_2)
	{
		int num = 7;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00B1;
			case 1:
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 4;
				continue;
			case 2:
				goto IL_0056;
			case 3:
				goto IL_003C;
			case 4:
				while (A_1.ShapePropertiesStream == null)
				{
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_00D1;
					}
				}
				num2 = 2;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 3;
			}
			else
			{
				num2 = 1;
			}
		}
		IL_003C:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨼䴾⡀㝂⁄㕆", num));
		IL_0056:
		spr\u1B7A.ᜀ(A_0, A_1.ShapePropertiesStream, null);
		return;
		IL_00B1:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴼嘾≀㝂い㕆ⱈ", num));
		IL_00D1:
		if (false)
		{
		}
		A_0.WriteStartElement(RecordTableEnumerator.b("丼伾ᅀㅂ", num), A_2);
		spr\u1A78.ᜀ(A_0, RecordTableEnumerator.b("唼䬾㕀㍂罄框晈㡊⹌❎㑐㹒㑔\u2456睘㑚ⵜ㩞འ᭢ࡤ୦ཨѪὬɮၰݲٴ奶ᙸॺ\u1a7c偾\ue580\uf182\ue484\uf086\ue088\ue58a\uea8c\ue28e\ufd90벒ꞔꞖꦘ궚늜\uf29e삠쪢쮤", num), RecordTableEnumerator.b("唼䬾㕀㍂罄框晈㡊⹌❎㑐㹒㑔\u2456睘㑚ⵜ㩞འ᭢ࡤ୦ཨѪὬɮၰݲٴ奶ᙸॺ\u1a7c偾\ue580\uf182\ue484\uf086\ue088\ue58a\uea8c\ue28e\ufd90벒ꞔꞖꦘ궚늜\uf29e삠쪢쮤", num), 0, 1, 2076450, 1557338, A_1);
		base.ᜀ(A_0);
		A_0.WriteEndElement();
	}

	// Token: 0x06004F62 RID: 20322 RVA: 0x00300AF8 File Offset: 0x002FFAF8
	private new void ᜀ(XmlWriter A_0, XlsBitmapShape A_1, sprᡟ A_2, string A_3)
	{
		int num = 0;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_003E;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_008D;
				default:
					if (false)
					{
					}
					if (A_1 == null)
					{
						num2 = 2;
						continue;
					}
					goto IL_00A1;
				}
				break;
			case 2:
				goto IL_0083;
			}
			if (A_0 == null)
			{
				num2 = 0;
			}
			else
			{
				num2 = 1;
			}
		}
		IL_003E:
		goto IL_008D;
		IL_0083:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䘵儷夹䠻䬽㈿❁", num));
		IL_008D:
		throw new ArgumentNullException(RecordTableEnumerator.b("䄵䨷匹䠻嬽㈿", num));
		IL_00A1:
		A_0.WriteStartElement(RecordTableEnumerator.b("堵丷樹唻崽ဿぁ", num), A_3);
		base.ᜀ(A_0, A_1, A_2, A_3);
		this.ᜀ(A_0, A_1, A_3);
		A_0.WriteEndElement();
	}

	// Token: 0x06004F63 RID: 20323 RVA: 0x00300BD8 File Offset: 0x002FFBD8
	private new void ᜀ(XmlWriter A_0, XlsBitmapShape A_1, string A_2)
	{
		int num = 13;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_008B;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_008D;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					if (A_1 == null)
					{
						num2 = 0;
						continue;
					}
					goto IL_00A1;
				}
				break;
			case 3:
				goto IL_003E;
			}
			if (A_0 == null)
			{
				num2 = 3;
			}
			else
			{
				num2 = 1;
			}
		}
		IL_003E:
		goto IL_008D;
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("㍂ⱄ⑆㵈㹊㽌⩎", num));
		IL_008D:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑂㝄⹆㵈⹊㽌", num));
		IL_00A1:
		A_0.WriteStartElement(RecordTableEnumerator.b("⁂\u0b44ㅆ᥈≊⹌\u1f4e⍐", num), A_2);
		A_0.WriteStartElement(RecordTableEnumerator.b("㍂ⱄ⑆Ո⑊⹌\u244e≐", num), RecordTableEnumerator.b("⭂ㅄ㍆㥈煊扌恎≐げ㵔㉖㑘㩚⹜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ卼ၾ\uf380\ue482ꪄ\ue386ﮈ\uea8a戴\ue68eﾐ\uf492\uf894ﮖ뚘ꦚ궜꾞鞠貢좤욦삨얪", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("ⵂ⩄цⅈ⩊⍌⡎㑐ቒ♔❖㱘㡚⥜", num), RecordTableEnumerator.b("牂", num));
		A_0.WriteEndElement();
		A_0.WriteEndElement();
	}

	// Token: 0x06004F64 RID: 20324 RVA: 0x00300CEC File Offset: 0x002FFCEC
	private new void ᜀ(XmlWriter A_0, XlsBitmapShape A_1, string A_2, string A_3)
	{
		int num = 8;
		int num2 = 8;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1.BlipSubNodesStream != null)
				{
					num2 = 5;
					continue;
				}
				goto IL_00CC;
			case 1:
				if (A_2 != null)
				{
					num2 = 6;
					continue;
				}
				goto IL_0085;
			case 2:
				goto IL_0223;
			case 3:
				if (A_1 == null)
				{
					if (true)
					{
					}
					num2 = 10;
					continue;
				}
				num2 = 1;
				continue;
			case 4:
				if (A_1.SourceRectStream != null)
				{
					num2 = 9;
					continue;
				}
				goto IL_0228;
			case 5:
				goto IL_0061;
			case 6:
				num2 = 7;
				continue;
			case 7:
				if (A_2.Length != 0)
				{
					A_0.WriteStartElement(RecordTableEnumerator.b("尽ⰿ⭁㑃Eⅇ♉⁋", num), A_3);
					A_0.WriteStartElement(RecordTableEnumerator.b("尽ⰿ⭁㑃", num), RecordTableEnumerator.b("嘽㐿㙁㑃籅杇敉㽋ⵍ㡏㝑㥓㝕⭗瑙㍛⹝՟ౡᱣ\u0b65ѧ౩\u036bᱭᵯ፱sյ噷ᕹ\u0e7b\u197d꽿\ue681\uf683\ue785ﾇ\ue389\ue28b\ue98dﶏﺑ뮓꒕ꢗꪙꪛ놝춟쎡춣좥", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("嬽ⴿ⁁⅃≅", num), RecordTableEnumerator.b("嘽㐿㙁㑃籅杇敉㽋ⵍ㡏㝑㥓㝕⭗瑙㍛⹝՟ౡᱣ\u0b65ѧ౩\u036bᱭᵯ፱sյ噷ᕹ\u0e7b\u197d꽿\ued81\ue283\ue085\ue187\ue989\ue98b쪍ﾏ\uf191\ue193ﮕﶗ\uf499\ue89b놝銟銡钣邥螧\ud8a9즫슭톯욱\uddb3\ud9b5횷즹풻ힽ낿뇁", num), A_2);
					num2 = 0;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0061;
				default:
					if (false)
					{
					}
					num2 = 2;
					continue;
				}
				break;
			case 9:
				spr\u1B7A.ᜀ(A_0, A_1.SourceRectStream, RecordTableEnumerator.b("䰽⼿ⵁぃ", num));
				num2 = 13;
				continue;
			case 10:
				goto IL_00C7;
			case 11:
				goto IL_00CC;
			case 12:
				goto IL_005C;
			case 13:
				goto IL_01B2;
			}
			if (A_0 == null)
			{
				num2 = 12;
				continue;
			}
			num2 = 3;
			continue;
			IL_0061:
			spr\u1B7A.ᜀ(A_0, A_1.BlipSubNodesStream, RecordTableEnumerator.b("䰽⼿ⵁぃ", num));
			num2 = 11;
			continue;
			IL_00CC:
			A_0.WriteEndElement();
			num2 = 4;
		}
		IL_005C:
		throw new ArgumentNullException(RecordTableEnumerator.b("䤽㈿⭁ぃ⍅㩇", num));
		IL_0085:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䰽┿⹁╃㉅ⅇ╉≋ݍ㑏", num));
		IL_00C7:
		throw new ArgumentNullException(RecordTableEnumerator.b("丽⤿⅁ぃ㍅㩇⽉", num));
		IL_01B2:
		goto IL_0228;
		IL_0223:
		goto IL_0085;
		IL_0228:
		A_0.WriteStartElement(RecordTableEnumerator.b("䴽㐿ぁ⅃㉅⭇≉", num), RecordTableEnumerator.b("嘽㐿㙁㑃籅杇敉㽋ⵍ㡏㝑㥓㝕⭗瑙㍛⹝՟ౡᱣ\u0b65ѧ౩\u036bᱭᵯ፱sյ噷ᕹ\u0e7b\u197d꽿\ue681\uf683\ue785ﾇ\ue389\ue28b\ue98dﶏﺑ뮓꒕ꢗꪙꪛ놝춟쎡춣좥", num));
		A_0.WriteElementString(RecordTableEnumerator.b("堽⤿⹁⡃ᑅⵇ⥉㡋", num), RecordTableEnumerator.b("嘽㐿㙁㑃籅杇敉㽋ⵍ㡏㝑㥓㝕⭗瑙㍛⹝՟ౡᱣ\u0b65ѧ౩\u036bᱭᵯ፱sյ噷ᕹ\u0e7b\u197d꽿\ue681\uf683\ue785ﾇ\ue389\ue28b\ue98dﶏﺑ뮓꒕ꢗꪙꪛ놝춟쎡춣좥", num), string.Empty);
		A_0.WriteEndElement();
		A_0.WriteEndElement();
	}

	// Token: 0x06004F65 RID: 20325 RVA: 0x00300F78 File Offset: 0x002FFF78
	public override void ᜀ(XmlWriter A_0, Type A_1)
	{
		int num = 9;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		throw new Exception(RecordTableEnumerator.b("款⥀♂敄⩆ⱈ㽊╌⁎㕐獒㩔╖祘㑚ⵜ㩞፠ɢᅤ\u0e66٨ժ䵬ٮɰ卲᭴ᡶ൸孺ᑼቾ\uf180\uef82\ue084\uea86\uec88\ue58a歷\uea8e\uf590붒", num));
	}

	// Token: 0x06004F66 RID: 20326 RVA: 0x00300FD0 File Offset: 0x002FFFD0
	public new string ᜀ(sprᡟ A_0, XlsBitmapShape A_1, RelationsCollection A_2)
	{
		int num = 16;
		int num2 = 5;
		string text2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_004D;
			case 1:
			{
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				RelationsCollection relationsCollection = A_0.ᜈ();
				string text = '/' + A_0.ᜋ().ᜃ((int)(A_1.BlipId - 1U));
				text2 = relationsCollection.FindRelationByTarget(text);
				num2 = 6;
				continue;
			}
			case 2:
				goto IL_0130;
			case 3:
				goto IL_00F6;
			case 4:
			{
				RelationsCollection relationsCollection;
				text2 = relationsCollection.GenerateRelationId();
				string text;
				relationsCollection[text2] = new sprᦨ(text, RecordTableEnumerator.b("⹅㱇㹉㱋瑍罏絑❓㕕し㽙ㅛ㽝\u135f䱡\u0b63ᙥ൧ѩᑫ\u036dᱯᑱ\u1b73ѵᕷ᭹ࡻൽ깿\ued81\uf683\ue185ꞇ\ue589\uea8b\ue88d憐\uf191\uf193튕\uf797蓮\ue99b\uf39d얟첡킣覥骧骩鲫颭龯삱톳\udab5\ud9b7캹햻톽꺿뇁곃꿅룇막\ue3cbꟍ뷏돑돓돕", num));
				goto IL_00E3;
			}
			case 6:
				if (text2 == null)
				{
					num2 = 4;
					continue;
				}
				return text2;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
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
				num2 = 1;
				continue;
			}
			IL_00E3:
			if (true)
			{
			}
			num2 = 3;
		}
		IL_004D:
		throw new ArgumentNullException(RecordTableEnumerator.b("⹅❇♉⡋⭍≏", num));
		IL_00F6:
		return text2;
		IL_0130:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙅ⅇ⥉㡋㭍≏㝑", num));
	}
}
