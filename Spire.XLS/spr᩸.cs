using System;
using System.IO;
using System.Xml;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Shapes;
using Spire.Xls.Core.Spreadsheet.XmlSerialization;

// Token: 0x020002CF RID: 719
internal class spr\u1A78 : spr\u2175
{
	// Token: 0x06002C2D RID: 11309 RVA: 0x00189C58 File Offset: 0x00188C58
	public override void ᜀ(XmlWriter A_0, XlsShape A_1, sprᡟ A_2, RelationsCollection A_3)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			int num2 = 15;
			for (;;)
			{
				Stream xmlDataStream;
				switch (num2)
				{
				case 0:
					goto IL_0243;
				case 1:
					goto IL_01B9;
				case 2:
					if (xmlDataStream != null)
					{
						num2 = 8;
						continue;
					}
					return;
				case 3:
				{
					sprᮋ sprᮋ;
					if (sprᮋ.ᜍ())
					{
						num2 = 11;
						continue;
					}
					this.ᜁ(A_0, RecordTableEnumerator.b("㝂⩄", num), A_1.RightColumn, A_1.RightColumnOffset, A_1.BottomRow, A_1.BottomRowOffset, A_1.Worksheet, RecordTableEnumerator.b("⭂ㅄ㍆㥈煊扌恎≐げ㵔㉖㑘㩚⹜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ卼ၾ\uf380\ue482ꪄ\ue386ﮈ\uea8a戴\ue68eﾐ\uf492\uf894ﮖ뚘ꦚ궜꾞鞠貢횤\ud7a6\udba8캪첬쮮슰\udbb2킴튶춸ﾺ쾼\udebe뛀ꫂꯄꃆ", num));
					num2 = 5;
					continue;
				}
				case 4:
					goto IL_02E0;
				case 5:
					goto IL_0243;
				case 6:
					if (xmlDataStream.Length > 0L)
					{
						num2 = 17;
						continue;
					}
					return;
				case 7:
					A_0.WriteStartElement(RecordTableEnumerator.b("ⱂ⭄≆\u0a48⹊⅌⍎ၐ㵒㙔㽖㙘⥚", num), RecordTableEnumerator.b("⭂ㅄ㍆㥈煊扌恎≐げ㵔㉖㑘㩚⹜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ卼ၾ\uf380\ue482ꪄ\ue386ﮈ\uea8a戴\ue68eﾐ\uf492\uf894ﮖ뚘ꦚ궜꾞鞠貢횤\ud7a6\udba8캪첬쮮슰\udbb2킴튶춸ﾺ쾼\udebe뛀ꫂꯄꃆ", num));
					num2 = 9;
					continue;
				case 8:
					num2 = 6;
					continue;
				case 9:
					goto IL_01BE;
				case 10:
					goto IL_0084;
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0243;
					default:
					{
						if (false)
						{
						}
						A_0.WriteStartElement(RecordTableEnumerator.b("♂㵄㍆", num), RecordTableEnumerator.b("⭂ㅄ㍆㥈煊扌恎≐げ㵔㉖㑘㩚⹜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ卼ၾ\uf380\ue482ꪄ\ue386ﮈ\uea8a戴\ue68eﾐ\uf492\uf894ﮖ뚘ꦚ궜꾞鞠貢횤\ud7a6\udba8캪첬쮮슰\udbb2킴튶춸ﾺ쾼\udebe뛀ꫂꯄꃆ", num));
						int num3 = (int)spr\u17FF.ᜀ((double)A_1.Width, MeasureUnits.EMU);
						A_0.WriteAttributeString(RecordTableEnumerator.b("⁂㵄", num), num3.ToString());
						num3 = (int)spr\u17FF.ᜀ((double)A_1.Height, MeasureUnits.EMU);
						A_0.WriteAttributeString(RecordTableEnumerator.b("⁂㱄", num), num3.ToString());
						A_0.WriteEndElement();
						num2 = 0;
						continue;
					}
					}
					break;
				case 12:
					if (A_1 == null)
					{
						num2 = 1;
						continue;
					}
					num2 = 18;
					continue;
				case 13:
				{
					sprᮋ sprᮋ;
					if (sprᮋ.ᜍ())
					{
						num2 = 7;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("㝂㉄⡆\u0a48⹊⅌⍎ၐ㵒㙔㽖㙘⥚", num), RecordTableEnumerator.b("⭂ㅄ㍆㥈煊扌恎≐げ㵔㉖㑘㩚⹜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ卼ၾ\uf380\ue482ꪄ\ue386ﮈ\uea8a戴\ue68eﾐ\uf492\uf894ﮖ뚘ꦚ궜꾞鞠貢횤\ud7a6\udba8캪첬쮮슰\udbb2킴튶춸ﾺ쾼\udebe뛀ꫂꯄꃆ", num));
					num2 = 14;
					continue;
				}
				case 14:
					goto IL_01BE;
				case 16:
					goto IL_0293;
				case 17:
				{
					sprᮋ sprᮋ = A_1.ClientAnchor;
					num2 = 13;
					continue;
				}
				case 18:
					if (A_2 == null)
					{
						num2 = 4;
						continue;
					}
					xmlDataStream = A_1.XmlDataStream;
					num2 = 2;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 10;
					continue;
				}
				num2 = 12;
				continue;
				IL_01BE:
				this.ᜁ(A_0, RecordTableEnumerator.b("╂㝄⡆⑈", num), A_1.LeftColumn, A_1.LeftColumnOffset, A_1.TopRow, A_1.TopRowOffset, A_1.Worksheet, RecordTableEnumerator.b("⭂ㅄ㍆㥈煊扌恎≐げ㵔㉖㑘㩚⹜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ卼ၾ\uf380\ue482ꪄ\ue386ﮈ\uea8a戴\ue68eﾐ\uf492\uf894ﮖ뚘ꦚ궜꾞鞠貢횤\ud7a6\udba8캪첬쮮슰\udbb2킴튶춸ﾺ쾼\udebe뛀ꫂꯄꃆ", num));
				num2 = 3;
				continue;
				IL_0243:
				xmlDataStream.Position = 0L;
				XmlReader xmlReader = UtilityMethods.ᜀ(xmlDataStream);
				A_0.WriteNode(xmlReader, false);
				A_0.WriteElementString(RecordTableEnumerator.b("⁂⥄⹆ⱈ╊㥌\u0b4eぐ❒㑔", num), RecordTableEnumerator.b("⭂ㅄ㍆㥈煊扌恎≐げ㵔㉖㑘㩚⹜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ卼ၾ\uf380\ue482ꪄ\ue386ﮈ\uea8a戴\ue68eﾐ\uf492\uf894ﮖ뚘ꦚ궜꾞鞠貢횤\ud7a6\udba8캪첬쮮슰\udbb2킴튶춸ﾺ쾼\udebe뛀ꫂꯄꃆ", num), string.Empty);
				A_0.WriteEndElement();
				num2 = 16;
			}
			IL_0084:
			throw new ArgumentNullException(RecordTableEnumerator.b("㑂㝄⹆㵈⹊㽌", num));
			IL_01B9:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("あⵄ♆㥈⹊", num));
			IL_0293:
			return;
			IL_02E0:
			throw new ArgumentNullException(RecordTableEnumerator.b("⭂⩄⭆ⵈ⹊㽌", num));
		}
		}
	}

	// Token: 0x06002C2E RID: 11310 RVA: 0x0018A024 File Offset: 0x00189024
	public override void ᜀ(XmlWriter A_0, Type A_1)
	{
		int num = 16;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		throw new Exception(RecordTableEnumerator.b("ቅ⁇⽉汋⍍㕏♑㱓㥕㱗穙㍛ⱝ䁟ൡᑣ\u0365\u1a67୩ᡫݭὯᱱ味ή୷婹ቻᅽ\uf47fꊁ\ued83\ueb85\uf887\ue689\ue98b\ue38d\uf58fﲑ\ue093\uf395ﲗ뒙", num));
	}

	// Token: 0x06002C2F RID: 11311 RVA: 0x0018A07C File Offset: 0x0018907C
	public new static string ᜀ(XlsShape A_0)
	{
		int num = 15;
		int num2 = 7;
		for (;;)
		{
			string text;
			switch (num2)
			{
			case 0:
				return text;
			case 1:
				goto IL_00A0;
			case 2:
				return text;
			case 3:
				return text;
			case 4:
				goto IL_0067;
			case 5:
				if (A_0.IsMoveWithCell)
				{
					if (true)
					{
					}
					num2 = 6;
					continue;
				}
				text = RecordTableEnumerator.b("⑄╆㩈⑊⅌㩎═㙒", num);
				num2 = 0;
				continue;
			case 6:
				num2 = 8;
				continue;
			case 8:
				if (A_0.IsSizeWithCell)
				{
					num2 = 1;
					continue;
				}
				text = RecordTableEnumerator.b("⩄⥆ⱈࡊ⡌⍎㵐", num);
				num2 = 3;
				continue;
			}
			if (A_0 != null)
			{
				num2 = 5;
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
				num2 = 4;
				continue;
			}
			IL_00A0:
			text = RecordTableEnumerator.b("ㅄう♈ࡊ⡌⍎㵐", num);
			num2 = 2;
		}
		IL_0067:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙄⽆⡈㭊⡌", num));
	}

	// Token: 0x06002C30 RID: 11312 RVA: 0x0018A1AC File Offset: 0x001891AC
	internal new void ᜁ(XmlWriter A_0, string A_1, int A_2, int A_3, int A_4, int A_5, XlsWorksheetBase A_6, string A_7)
	{
		int num = 11;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0086;
			case 2:
				goto IL_006C;
			case 3:
				num2 = 7;
				continue;
			case 4:
				if (A_6 is XlsWorksheet)
				{
					num2 = 2;
					continue;
				}
				goto IL_00E7;
			case 5:
				if (A_1 != null)
				{
					num2 = 3;
					continue;
				}
				goto IL_00CB;
			case 6:
				goto IL_0044;
			case 7:
				if (A_1.Length == 0)
				{
					num2 = 0;
					continue;
				}
				num2 = 4;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 6;
			}
			else
			{
				num2 = 5;
			}
		}
		IL_0044:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙀ㅂⱄ㍆ⱈ㥊", num));
		IL_006C:
		goto IL_009C;
		IL_0086:
		goto IL_00CB;
		IL_009C:
		this.ᜀ(A_0, A_1, A_2, A_3, A_4, A_5, A_6, A_7);
		return;
		IL_00CB:
		if (true)
		{
		}
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㕀≂≄\u0946⡈♊⡌", num));
		IL_00E7:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_009C;
		default:
			if (false)
			{
			}
			this.ᜀ(A_0, A_1, A_2, A_4, A_7);
			return;
		}
	}

	// Token: 0x06002C31 RID: 11313 RVA: 0x0018A2CC File Offset: 0x001892CC
	private new void ᜀ(XmlWriter A_0, string A_1, int A_2, int A_3, int A_4, int A_5, XlsWorksheetBase A_6, string A_7)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			int num2 = 8;
			XlsWorksheet xlsWorksheet;
			double num4;
			for (;;)
			{
				double num3;
				switch (num2)
				{
				case 0:
					goto IL_018B;
				case 1:
					num3 = (double)xlsWorksheet.GetColumnWidthPixels(A_2);
					goto IL_01A1;
				case 2:
					num2 = 12;
					continue;
				case 3:
					if (xlsWorksheet == null)
					{
						num2 = 13;
						continue;
					}
					num2 = 11;
					continue;
				case 4:
					if (A_0 == null)
					{
						num2 = 7;
						continue;
					}
					num2 = 10;
					continue;
				case 5:
					num2 = 14;
					continue;
				case 6:
					goto IL_0112;
				case 7:
					goto IL_0136;
				case 9:
					if (xlsWorksheet == null)
					{
						num2 = 5;
						continue;
					}
					num2 = 1;
					continue;
				case 10:
					goto IL_0208;
				case 11:
					goto IL_0153;
				case 12:
					if (A_1.Length == 0)
					{
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0208;
					default:
						if (false)
						{
						}
						xlsWorksheet = A_6 as XlsWorksheet;
						num4 = 0.0;
						num2 = 9;
						continue;
					}
					break;
				case 13:
					num2 = 6;
					continue;
				case 14:
					num3 = (double)1;
					goto IL_01A1;
				case 15:
					goto IL_0083;
				}
				if (A_6 == null)
				{
					num2 = 15;
					continue;
				}
				num2 = 4;
				continue;
				IL_01A1:
				num4 = num3;
				num4 = num4 * (double)A_3 / 1024.0;
				num4 = Math.Round(spr\u17FF.ᜀ(num4, MeasureUnits.EMU));
				A_2--;
				num2 = 3;
				continue;
				IL_0208:
				if (A_1 == null)
				{
					goto IL_01E8;
				}
				num2 = 2;
			}
			IL_0083:
			throw new ArgumentNullException(RecordTableEnumerator.b("伻嘽┿❁ぃ", num));
			IL_0112:
			double num5 = (double)1;
			goto IL_021C;
			IL_0136:
			throw new ArgumentNullException(RecordTableEnumerator.b("䬻䰽⤿㙁⅃㑅", num));
			IL_0153:
			num5 = (double)xlsWorksheet.GetRowHeightPixels(A_4);
			goto IL_021C;
			IL_018B:
			IL_01E8:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䠻弽✿\u0c41╃⭅ⵇ", num));
			IL_021C:
			double num6 = num5;
			num6 = num6 * (double)A_5 / 256.0;
			num6 = Math.Round(spr\u17FF.ᜀ(num6, MeasureUnits.EMU));
			A_4--;
			A_0.WriteStartElement(A_1, A_7);
			A_0.WriteElementString(RecordTableEnumerator.b("弻儽ⰿ", num), A_7, A_2.ToString());
			A_0.WriteElementString(RecordTableEnumerator.b("弻儽ⰿ\u0d41≃⁅", num), A_7, ((int)num4).ToString());
			A_0.WriteElementString(RecordTableEnumerator.b("主儽㜿", num), A_7, A_4.ToString());
			A_0.WriteElementString(RecordTableEnumerator.b("主儽㜿\u0d41≃⁅", num), A_7, ((int)num6).ToString());
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06002C32 RID: 11314 RVA: 0x0018A5A4 File Offset: 0x001895A4
	private new void ᜀ(XmlWriter A_0, string A_1, int A_2, int A_3, string A_4)
	{
		int num = 8;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1.Length == 0)
				{
					num2 = 5;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0046;
				default:
					goto IL_00BD;
				}
				break;
			case 2:
				goto IL_0046;
			case 3:
				goto IL_003C;
			case 4:
				if (A_1 != null)
				{
					num2 = 2;
					continue;
				}
				goto IL_0093;
			case 5:
				goto IL_005E;
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			num2 = 4;
			continue;
			IL_0046:
			num2 = 0;
		}
		IL_003C:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䤽㈿⭁ぃ⍅㩇", num));
		IL_005E:
		IL_0093:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䨽ℿ╁\u0a43❅╇⽉", num));
		IL_00BD:
		if (false)
		{
		}
		A_0.WriteStartElement(A_1, A_4);
		string text = this.ᜀ(A_2);
		A_0.WriteElementString(RecordTableEnumerator.b("䘽", num), A_4, text);
		text = this.ᜀ(A_3);
		A_0.WriteElementString(RecordTableEnumerator.b("䜽", num), A_4, text);
		A_0.WriteEndElement();
	}

	// Token: 0x06002C33 RID: 11315 RVA: 0x0018A6C4 File Offset: 0x001896C4
	private new string ᜀ(int A_0)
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
		return XmlConvert.ToString((double)A_0 / 1000.0);
	}

	// Token: 0x06002C34 RID: 11316 RVA: 0x0018A710 File Offset: 0x00189710
	public new static void ᜀ(XmlWriter A_0, string A_1, string A_2, int A_3, int A_4, int A_5, int A_6)
	{
		int num = 17;
		if (A_0 == null)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0024;
				}
			}
			IL_0024:
			if (true)
			{
			}
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("う㭈≊㥌⩎⍐", num));
		}
		A_0.WriteStartElement(RecordTableEnumerator.b("㽆⽈㥊⁌", num), A_1);
		A_0.WriteStartElement(RecordTableEnumerator.b("⡆⽈ⵊ", num), A_2);
		A_0.WriteAttributeString(RecordTableEnumerator.b("㽆", num), A_3.ToString());
		A_0.WriteAttributeString(RecordTableEnumerator.b("㹆", num), A_4.ToString());
		A_0.WriteEndElement();
		A_0.WriteStartElement(RecordTableEnumerator.b("≆ㅈ㽊", num), A_2);
		A_0.WriteAttributeString(RecordTableEnumerator.b("⑆ㅈ", num), A_5.ToString());
		A_0.WriteAttributeString(RecordTableEnumerator.b("⑆え", num), A_6.ToString());
		A_0.WriteEndElement();
		A_0.WriteEndElement();
	}

	// Token: 0x06002C35 RID: 11317 RVA: 0x0018A82C File Offset: 0x0018982C
	internal new static void ᜀ(XmlWriter A_0, string A_1, string A_2, int A_3, int A_4, int A_5, int A_6, IShape A_7)
	{
		int num = 19;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0076;
			case 1:
				if (A_7.Rotation != 0)
				{
					num2 = 2;
					continue;
				}
				goto IL_00EB;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0040;
				}
				if (false)
				{
				}
				A_0.WriteAttributeString(RecordTableEnumerator.b("㭈⑊㥌", num), (A_7.Rotation * 60000).ToString());
				num2 = 0;
				continue;
			case 4:
				goto IL_0040;
			}
			if (A_0 == null)
			{
				if (true)
				{
				}
				num2 = 4;
			}
			else
			{
				A_0.WriteStartElement(RecordTableEnumerator.b("ㅈⵊ㽌≎", num), A_1);
				num2 = 1;
			}
		}
		IL_0040:
		throw new ArgumentNullException(RecordTableEnumerator.b("㹈㥊\u244c㭎㑐⅒", num));
		IL_0076:
		IL_00EB:
		A_0.WriteStartElement(RecordTableEnumerator.b("♈ⵊ⭌", num), A_2);
		A_0.WriteAttributeString(RecordTableEnumerator.b("ㅈ", num), A_3.ToString());
		A_0.WriteAttributeString(RecordTableEnumerator.b("え", num), A_4.ToString());
		A_0.WriteEndElement();
		A_0.WriteStartElement(RecordTableEnumerator.b("ⱈ㍊㥌", num), A_2);
		A_0.WriteAttributeString(RecordTableEnumerator.b("⩈㍊", num), A_5.ToString());
		A_0.WriteAttributeString(RecordTableEnumerator.b("⩈㉊", num), A_6.ToString());
		A_0.WriteEndElement();
		A_0.WriteEndElement();
	}

	// Token: 0x06002C36 RID: 11318 RVA: 0x0018A9CC File Offset: 0x001899CC
	protected new void ᜀ(XmlWriter A_0, XlsShape A_1, sprᡟ A_2, string A_3)
	{
		int num = 4;
		switch (0)
		{
		default:
			for (;;)
			{
				A_0.WriteStartElement(RecordTableEnumerator.b("夹爻䠽ဿぁ", num), A_3);
				sprវ sprវ = A_2.ᜋ();
				int num2;
				sprវ.ᜅ(num2 = sprវ.\u171E() + 1);
				int num3 = num2;
				A_0.WriteAttributeString(RecordTableEnumerator.b("匹堻", num), num3.ToString());
				string name = A_1.Name;
				int num4 = 15;
				for (;;)
				{
					string alternativeText;
					switch (num4)
					{
					case 0:
						if (A_1.IsHyperlink)
						{
							num4 = 10;
							continue;
						}
						goto IL_02A6;
					case 1:
						if (!A_1.Visible)
						{
							num4 = 4;
							continue;
						}
						goto IL_014D;
					case 2:
						goto IL_0242;
					case 3:
						num4 = 12;
						continue;
					case 4:
						A_0.WriteAttributeString(RecordTableEnumerator.b("刹唻娽\u243f❁⩃", num), RecordTableEnumerator.b("ହ", num));
						num4 = 13;
						continue;
					case 5:
						goto IL_0198;
					case 6:
						A_0.WriteAttributeString(RecordTableEnumerator.b("帹夻䴽⌿ぁ", num), alternativeText);
						num4 = 5;
						continue;
					case 7:
						if (alternativeText != null)
						{
							num4 = 3;
							continue;
						}
						goto IL_0198;
					case 8:
						A_0.WriteAttributeString(RecordTableEnumerator.b("吹崻匽┿", num), name);
						num4 = 11;
						continue;
					case 9:
						num4 = 14;
						continue;
					case 10:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_025A;
						default:
						{
							if (false)
							{
							}
							A_0.WriteStartElement(RecordTableEnumerator.b("刹倻圽⸿⥁\u0743⩅ⅇ⥉❋", num), RecordTableEnumerator.b("刹䠻䨽〿硁歃楅㭇⥉\u244b⭍㵏㍑❓硕㝗⩙㥛そᡟཡࡣeݧᡩū\u0f6dѯű婳\u1975\u0a77ᵹ卻\u1a7d\uf27f\ue381\uf383\uef85\ue687\ued89\ue18b\ue28d뾏ꂑ꒓ꚕ꺗떙\uf19bﾝ즟첡", num));
							string text = A_2.ᜈ().ᜀ(A_1.ImageRelation);
							A_0.WriteAttributeString(RecordTableEnumerator.b("匹堻", num), RecordTableEnumerator.b("刹䠻䨽〿硁歃楅㭇⥉\u244b⭍㵏㍑❓硕㝗⩙㥛そᡟཡࡣeݧᡩū\u0f6dѯű婳\u1975\u0a77ᵹ卻ᅽ\ue67f\ue481\ued83\ue585\ued87캉\ue38b\ued8d\ue58fﾑ\uf193\uf895\uec97떙꺛꺝邟钡讣풥춧용춫\udaad\ud9af\uddb1\udab3억킷펹첻춽", num), text);
							A_0.WriteEndElement();
							num4 = 2;
							continue;
						}
						}
						break;
					case 11:
						goto IL_027F;
					case 12:
						goto IL_025A;
					case 13:
						goto IL_014D;
					case 14:
						if (name.Length > 0)
						{
							num4 = 8;
							continue;
						}
						goto IL_027F;
					case 15:
						if (name != null)
						{
							num4 = 9;
							continue;
						}
						goto IL_027F;
					}
					break;
					IL_014D:
					num4 = 0;
					continue;
					IL_0198:
					num4 = 1;
					continue;
					IL_025A:
					if (true)
					{
					}
					if (alternativeText.Length > 0)
					{
						num4 = 6;
						continue;
					}
					goto IL_0198;
					IL_027F:
					alternativeText = A_1.AlternativeText;
					num4 = 7;
				}
			}
			IL_0242:
			IL_02A6:
			A_0.WriteEndElement();
			return;
		}
	}

	// Token: 0x06002C37 RID: 11319 RVA: 0x0018AC88 File Offset: 0x00189C88
	protected new void ᜀ(XmlWriter A_0)
	{
		int num = 9;
		if (true)
		{
		}
		if (A_0 == null)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_002C;
				}
			}
			IL_002C:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䠾㍀⩂ㅄ≆㭈", num));
		}
		A_0.WriteStartElement(RecordTableEnumerator.b("伾㍀あㅄFⱈ⑊⁌", num), RecordTableEnumerator.b("圾㕀㝂㕄絆晈摊㹌ⱎ㥐㙒㡔㙖⩘畚㉜⽞Ѡ\u0d62ᵤ੦ը൪ɬᵮᱰቲŴѶ坸ᑺ\u0f7c\u187e꺀\ue782\uf784\ue686ﺈ\ue28a\ue38c\ue88eﲐﾒ몔ꖖꦘꮚꮜ낞철슢첤즦", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("伾㍀あㅄ", num), RecordTableEnumerator.b("䴾⑀⁂ㅄ", num));
		A_0.WriteStartElement(RecordTableEnumerator.b("帾㝀ག㙄㍆", num), RecordTableEnumerator.b("圾㕀㝂㕄絆晈摊㹌ⱎ㥐㙒㡔㙖⩘畚㉜⽞Ѡ\u0d62ᵤ੦ը൪ɬᵮᱰቲŴѶ坸ᑺ\u0f7c\u187e꺀\ue782\uf784\ue686ﺈ\ue28a\ue38c\ue88eﲐﾒ몔ꖖꦘꮚꮜ낞철슢첤즦", num));
		A_0.WriteEndElement();
		A_0.WriteEndElement();
	}

	// Token: 0x06002C38 RID: 11320 RVA: 0x0018AD58 File Offset: 0x00189D58
	protected new void ᜀ(XmlWriter A_0, XlsShape A_1, sprវ A_2, RelationsCollection A_3)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_003A;
			case 1:
			{
				spr\u1C26 spr_u1C = (spr\u1C26)A_1.Fill;
				spr\u1CFF.ᜀ(A_0, spr_u1C, A_2, A_3);
				num = 5;
				continue;
			}
			case 2:
				goto IL_00A8;
			case 4:
				if (A_1.HasLineFormat)
				{
					num = 0;
					continue;
				}
				goto IL_00A8;
			case 5:
				goto IL_0061;
			}
			if (A_1.HasFill)
			{
				num = 1;
				continue;
			}
			goto IL_0061;
			IL_003A:
			if (true)
			{
			}
			IShapeLineFormat line = A_1.Line;
			this.ᜀ(A_0, line, A_2.\u171C());
			num = 2;
			continue;
			IL_00A8:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_003A;
			default:
				goto IL_00BE;
			}
			IL_0061:
			num = 4;
		}
		IL_00BE:
		if (false)
		{
		}
	}

	// Token: 0x06002C39 RID: 11321 RVA: 0x0018AE2C File Offset: 0x00189E2C
	protected new void ᜀ(XmlWriter A_0, IShapeLineFormat A_1, IWorkbook A_2)
	{
		int num = 5;
		for (;;)
		{
			A_0.WriteStartElement(RecordTableEnumerator.b("场匼", num), RecordTableEnumerator.b("区䤼䬾ㅀ祂橄框㩈⡊╌⩎㱐㉒♔祖㙘⭚㡜ㅞᥠ\u0e62।Ŧ٨ᥪl\u0e6eհr孴ᡶ\u0b78ᱺ剼᭾\uf380\ue282\uf284\uee86\ue788\uec8a\ue08c\ue38e뺐ꆒꖔꞖ꾘뒚\uf09cﺞ좠춢", num));
			int num2 = (int)(A_1.Weight * 12700.0);
			A_0.WriteAttributeString(RecordTableEnumerator.b("䰺", num), num2.ToString());
			XLSXShapeLineStyle style = (XLSXShapeLineStyle)A_1.Style;
			A_0.WriteAttributeString(RecordTableEnumerator.b("堺值伾╀", num), style.ToString());
			int num3 = 0;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					if (true)
					{
					}
					if (A_1.Weight > 0.0)
					{
						num3 = 1;
						continue;
					}
					goto IL_00C7;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C7;
					default:
						if (false)
						{
						}
						spr\u1CFF.ᜀ(A_0, A_1.ForeColor, false, A_2, 1.0 - A_1.Transparency);
						num3 = 2;
						continue;
					}
					break;
				case 2:
					goto IL_014F;
				case 3:
					goto IL_0103;
				}
				break;
				IL_00C7:
				A_0.WriteElementString(RecordTableEnumerator.b("唺刼社⡀⽂⥄", num), RecordTableEnumerator.b("区䤼䬾ㅀ祂橄框㩈⡊╌⩎㱐㉒♔祖㙘⭚㡜ㅞᥠ\u0e62।Ŧ٨ᥪl\u0e6eհr孴ᡶ\u0b78ᱺ剼᭾\uf380\ue282\uf284\uee86\ue788\uec8a\ue08c\ue38e뺐ꆒꖔꞖ꾘뒚\uf09cﺞ좠춢", num), string.Empty);
				num3 = 3;
			}
		}
		IL_0103:
		IL_014F:
		A_0.WriteEndElement();
	}
}
