using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Xml;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Charts;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.PivotTables;
using Spire.Xls.Core.Spreadsheet.XmlReaders.Shapes;
using Spire.Xls.Core.Spreadsheet.XmlSerialization;

// Token: 0x02000582 RID: 1410
internal class spr\u2541
{
	// Token: 0x060054F8 RID: 21752 RVA: 0x0035B11C File Offset: 0x0035A11C
	public void ᜁ(XmlWriter A_0, XlsChart A_1, string A_2)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			int num2 = 15;
			for (;;)
			{
				RelationsCollection relationsCollection;
				bool? flag;
				switch (num2)
				{
				case 0:
					goto IL_06B6;
				case 1:
					if (A_1.SupportWallsAndFloor)
					{
						num2 = 16;
						continue;
					}
					goto IL_0295;
				case 2:
					if (A_1.HasWalls)
					{
						num2 = 10;
						continue;
					}
					goto IL_0295;
				case 3:
					this.ᜀ(A_0, A_1.Floor, RecordTableEnumerator.b("嬼匾⹀ⱂ㝄", num), A_1);
					num2 = 8;
					continue;
				case 4:
					this.ᜄ(A_0, A_1, relationsCollection);
					num2 = 44;
					continue;
				case 5:
				{
					IChartFrameFormat chartArea = A_1.ChartArea;
					num2 = 43;
					continue;
				}
				case 6:
					if (A_1.PlotArea.IsBorderCornersRound)
					{
						num2 = 50;
						continue;
					}
					goto IL_0456;
				case 7:
					if (A_1.IsEmbeded)
					{
						num2 = 4;
						continue;
					}
					goto IL_07EF;
				case 8:
					goto IL_0370;
				case 9:
					A_0.WriteStartElement(RecordTableEnumerator.b("尼䨾㕀ⱂᅄ⹆㵈❊⡌\u0b4e㑐㽒ご⍖㱘㽚", num), RecordTableEnumerator.b("唼䬾㕀㍂罄框晈㡊⹌❎㑐㹒㑔\u2456睘㑚ⵜ㩞འ᭢ࡤ୦ཨѪὬɮၰݲٴ奶ᙸॺ\u1a7c偾\ue580\uf182\ue484\uf086\ue088\ue58a\uea8c\ue28e\ufd90벒ꞔꞖꦘ궚늜ﲞ즠슢\ud7a4펦", num));
					num2 = 13;
					continue;
				case 10:
					this.ᜀ(A_0, A_1.Walls, RecordTableEnumerator.b("丼嘾╀♂ቄ♆╈❊", num), A_1);
					this.ᜀ(A_0, A_1.Walls, RecordTableEnumerator.b("弼帾≀⡂ቄ♆╈❊", num), A_1);
					num2 = 11;
					continue;
				case 11:
					goto IL_0295;
				case 12:
					if (A_1 == null)
					{
						num2 = 31;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("帼", num), RecordTableEnumerator.b("帼圾\u2040ㅂㅄᑆ㥈⩊⹌⩎", num), RecordTableEnumerator.b("唼䬾㕀㍂罄框晈㡊⹌❎㑐㹒㑔\u2456睘㑚ⵜ㩞འ᭢ࡤ୦ཨѪὬɮၰݲٴ奶ᙸॺ\u1a7c偾\ue580\uf182\ue484\uf086\ue088\ue58a\uea8c\ue28e\ufd90벒ꞔꞖꦘ궚늜ﲞ즠슢\ud7a4펦", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("䔼刾ⵀⵂ㙄", num), RecordTableEnumerator.b("尼", num), null, RecordTableEnumerator.b("唼䬾㕀㍂罄框晈㡊⹌❎㑐㹒㑔\u2456睘㑚ⵜ㩞འ᭢ࡤ୦ཨѪὬɮၰݲٴ奶ᙸॺ\u1a7c偾\ue580\uf182\ue484\uf086\ue088\ue58a\uea8c\ue28e\ufd90벒ꞔꞖꦘ궚늜\uf29e삠쪢쮤", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("䔼刾ⵀⵂ㙄", num), RecordTableEnumerator.b("似", num), null, RecordTableEnumerator.b("唼䬾㕀㍂罄框晈㡊⹌❎㑐㹒㑔\u2456睘㑚ⵜ㩞འ᭢ࡤ୦ཨѪὬɮၰݲٴ奶ᙸॺ\u1a7c偾\uee80\ue582\ue384\uee86\uea88\uee8a즌\ue08e\uf290\ue692\uf894\uf296\uf798\uef9a늜궞醠鎢鎤袦\udba8캪솬캮얰\udab2\udab4\ud9b6쪸펺풼쾾닀", num));
					num2 = 29;
					continue;
				case 13:
					A_0.WriteAttributeString(RecordTableEnumerator.b("䬼帾ⵀ", num), A_1.HasAutoTitle.Value ? RecordTableEnumerator.b("\u0c3c", num) : RecordTableEnumerator.b("\u0d3c", num));
					A_0.WriteEndElement();
					num2 = 46;
					continue;
				case 14:
					goto IL_05E1;
				case 16:
					num2 = 22;
					continue;
				case 17:
					goto IL_010A;
				case 18:
					if (A_1.AlternateContent != null)
					{
						num2 = 37;
						continue;
					}
					goto IL_0398;
				case 19:
					if (A_1.Style > 0)
					{
						num2 = 32;
						continue;
					}
					goto IL_07A3;
				case 20:
					goto IL_01D4;
				case 21:
					if (A_1.HasChartArea)
					{
						num2 = 5;
						continue;
					}
					goto IL_02EA;
				case 22:
					if (A_1.HasFloor)
					{
						num2 = 3;
						continue;
					}
					goto IL_0370;
				case 23:
					num2 = 6;
					continue;
				case 24:
					if (A_1.Series.Count <= 0)
					{
						num2 = 36;
						continue;
					}
					goto IL_06B6;
				case 25:
					if (flag != null)
					{
						num2 = 9;
						continue;
					}
					goto IL_0161;
				case 26:
					if (A_1.HasLegend)
					{
						num2 = 49;
						continue;
					}
					goto IL_0735;
				case 27:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01D4;
					default:
						if (false)
						{
						}
						A_0.WriteElementString(RecordTableEnumerator.b("䴼䴾⹀㝂⁄⑆㵈≊≌ⅎ", num), RecordTableEnumerator.b("唼䬾㕀㍂罄框晈㡊⹌❎㑐㹒㑔\u2456睘㑚ⵜ㩞འ᭢ࡤ୦ཨѪὬɮၰݲٴ奶ᙸॺ\u1a7c偾\ue580\uf182\ue484\uf086\ue088\ue58a\uea8c\ue28e\ufd90벒ꞔꞖꦘ궚늜ﲞ즠슢\ud7a4펦", num), string.Empty);
						num2 = 14;
						continue;
					}
					break;
				case 28:
					if (A_1.InnerProtection != SheetProtectionType.None)
					{
						num2 = 27;
						continue;
					}
					goto IL_05E1;
				case 29:
					if (A_1.HasPlotArea)
					{
						num2 = 23;
						continue;
					}
					goto IL_0456;
				case 30:
					goto IL_042E;
				case 31:
					goto IL_01CF;
				case 32:
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("丼䬾㡀⽂⁄", num), A_1.Style.ToString());
					num2 = 33;
					continue;
				case 33:
					goto IL_07A3;
				case 34:
					goto IL_02EA;
				case 35:
					goto IL_03BE;
				case 36:
					num2 = 45;
					continue;
				case 37:
					A_1.AlternateContent.Position = 0L;
					ShapeParser.WriteNodeFromStream(A_0, A_1.AlternateContent);
					num2 = 41;
					continue;
				case 38:
					if (A_1.HasChartTitle)
					{
						num2 = 48;
						continue;
					}
					goto IL_01D4;
				case 39:
					goto IL_0735;
				case 40:
					goto IL_03BE;
				case 41:
					goto IL_0398;
				case 42:
				{
					IChartFrameFormat chartArea;
					spr\u1CFF.ᜀ(A_0, chartArea, A_1, chartArea.IsBorderCornersRound);
					num2 = 34;
					continue;
				}
				case 43:
				{
					IChartFrameFormat chartArea;
					if (chartArea != null)
					{
						num2 = 42;
						continue;
					}
					goto IL_02EA;
				}
				case 44:
					goto IL_01AC;
				case 45:
					if (!A_1.HasPivotTable)
					{
						num2 = 0;
						continue;
					}
					this.\u1713(A_0, A_1);
					num2 = 35;
					continue;
				case 46:
					goto IL_0161;
				case 47:
					goto IL_042E;
				case 48:
					spr\u1CFF.ᜀ(A_0, A_1.ChartTitleArea, A_1.ParentWorkbook, relationsCollection, 18.0);
					num2 = 20;
					continue;
				case 49:
					this.ᜀ(A_0, A_1.Legend, A_1);
					num2 = 39;
					continue;
				case 50:
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("似倾㑀ⵂ⅄≆ⵈࡊ≌㵎㽐㙒❔\u2456", num), true);
					num2 = 47;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 17;
					continue;
				}
				num2 = 12;
				continue;
				IL_0161:
				this.\u1715(A_0, A_1);
				num2 = 24;
				continue;
				IL_01D4:
				flag = A_1.HasAutoTitle;
				num2 = 25;
				continue;
				IL_0295:
				this.ᜃ(A_0, A_1, relationsCollection);
				if (true)
				{
				}
				num2 = 26;
				continue;
				IL_02EA:
				this.\u1717(A_0, A_1);
				this.ᜀ(A_0, A_1, A_2);
				this.\u1716(A_0, A_1);
				num2 = 7;
				continue;
				IL_0370:
				num2 = 2;
				continue;
				IL_0398:
				num2 = 19;
				continue;
				IL_03BE:
				num2 = 1;
				continue;
				IL_042E:
				num2 = 18;
				continue;
				IL_0456:
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("似倾㑀ⵂ⅄≆ⵈࡊ≌㵎㽐㙒❔\u2456", num), false);
				num2 = 30;
				continue;
				IL_05E1:
				A_0.WriteStartElement(RecordTableEnumerator.b("帼圾\u2040ㅂㅄ", num), RecordTableEnumerator.b("唼䬾㕀㍂罄框晈㡊⹌❎㑐㹒㑔\u2456睘㑚ⵜ㩞འ᭢ࡤ୦ཨѪὬɮၰݲٴ奶ᙸॺ\u1a7c偾\ue580\uf182\ue484\uf086\ue088\ue58a\uea8c\ue28e\ufd90벒ꞔꞖꦘ궚늜ﲞ즠슢\ud7a4펦", num));
				sprᡟ sprᡟ = A_1.DataHolder;
				sprᡟ.ᜋ();
				relationsCollection = A_1.Relations;
				num2 = 38;
				continue;
				IL_06B6:
				this.\u1712(A_0, A_1);
				num2 = 40;
				continue;
				IL_0735:
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("䴼匾⹀㝂ፄ⹆㩈ъ⍌⍎⡐", num), A_1.PlotVisibleOnly);
				XLSXChartPlotEmpty displayBlanksAs = (XLSXChartPlotEmpty)A_1.DisplayBlanksAs;
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("夼嘾㉀㍂\u0744⭆⡈╊♌㱎ၐ⁒", num), displayBlanksAs.ToString());
				A_0.WriteEndElement();
				num2 = 21;
				continue;
				IL_07A3:
				this.\u1714(A_0, A_1);
				num2 = 28;
			}
			IL_010A:
			throw new ArgumentNullException(RecordTableEnumerator.b("䨼䴾⡀㝂⁄㕆", num));
			IL_01AC:
			goto IL_07EF;
			IL_01CF:
			throw new ArgumentNullException(RecordTableEnumerator.b("帼圾\u2040ㅂㅄ", num));
			IL_07EF:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x060054F9 RID: 21753 RVA: 0x0035B920 File Offset: 0x0035A920
	private void \u1717(XmlWriter A_0, XlsChart A_1)
	{
		int num = 17;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0043;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0035;
				}
				goto Block_3;
			case 2:
			{
				Stream stream;
				stream.Position = 0L;
				ShapeParser.WriteNodeFromStream(A_0, stream);
				num2 = 3;
				continue;
			}
			case 3:
				return;
			case 5:
			{
				Stream stream;
				if (stream != null)
				{
					num2 = 2;
					continue;
				}
				return;
			}
			case 6:
			{
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				Stream stream = A_1.DefaultTextProperty;
				if (true)
				{
				}
				num2 = 5;
				continue;
			}
			}
			IL_0035:
			if (A_0 == null)
			{
				num2 = 0;
			}
			else
			{
				num2 = 6;
			}
		}
		IL_0043:
		throw new ArgumentNullException(RecordTableEnumerator.b("う㭈≊㥌⩎⍐", num));
		Block_3:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("⑆ⅈ⩊㽌㭎", num));
	}

	// Token: 0x060054FA RID: 21754 RVA: 0x0035BA24 File Offset: 0x0035AA24
	private void \u1716(XmlWriter A_0, XlsChart A_1)
	{
		int num = 1;
		int num2 = 19;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1.DisplayEntireFieldButtons)
				{
					num2 = 1;
					continue;
				}
				goto IL_04BE;
			case 1:
				A_0.WriteStartElement(RecordTableEnumerator.b("吶࠸༺", num), RecordTableEnumerator.b("匶䬸吺䴼放⹀ⵂ⁄㑆Ὀ≊㹌♎㍐㽒ご", num), RecordTableEnumerator.b("弶䴸伺䴼Ծ湀求㙄⑆ⅈ⹊⁌⹎≐絒㡔㹖㩘⥚㉜ⱞ\u0e60բᅤ䥦੨Ѫl䁮Ṱᕲ፴Ṷ\u1a78Ṻ剼᭾\uf380\ue282\uf284\uee86\ue788\uec8aꊌ붎ꆐꎒꊔ뢖ꆘ뒚꾜낞슠쮢쒤햦\udda8", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("䄶堸场", num), RecordTableEnumerator.b("ض", num));
				A_0.WriteEndElement();
				num2 = 12;
				continue;
			case 2:
				if (A_1.DisplayLegendFieldButtons)
				{
					num2 = 10;
					continue;
				}
				goto IL_032C;
			case 3:
				goto IL_0211;
			case 4:
				A_0.WriteStartElement(RecordTableEnumerator.b("吶࠸༺", num), RecordTableEnumerator.b("匶䬸吺䴼放⹀ⵂ⁄ņ⁈❊㥌⩎⍐", num), RecordTableEnumerator.b("弶䴸伺䴼Ծ湀求㙄⑆ⅈ⹊⁌⹎≐絒㡔㹖㩘⥚㉜ⱞ\u0e60բᅤ䥦੨Ѫl䁮Ṱᕲ፴Ṷ\u1a78Ṻ剼᭾\uf380\ue282\uf284\uee86\ue788\uec8aꊌ붎ꆐꎒꊔ뢖ꆘ뒚꾜낞슠쮢쒤햦\udda8", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("䄶堸场", num), RecordTableEnumerator.b("ض", num));
				A_0.WriteEndElement();
				num2 = 11;
				continue;
			case 5:
				goto IL_0352;
			case 6:
				if (A_1.DisplayAxisFieldButtons)
				{
					num2 = 9;
					continue;
				}
				goto IL_0216;
			case 7:
				A_0.WriteStartElement(RecordTableEnumerator.b("吶࠸༺", num), RecordTableEnumerator.b("匶䬸吺䴼放⹀ⵂ⁄\u0346⡈㽊ⱌ", num), RecordTableEnumerator.b("弶䴸伺䴼Ծ湀求㙄⑆ⅈ⹊⁌⹎≐絒㡔㹖㩘⥚㉜ⱞ\u0e60բᅤ䥦੨Ѫl䁮Ṱᕲ፴Ṷ\u1a78Ṻ剼᭾\uf380\ue282\uf284\uee86\ue788\uec8aꊌ붎ꆐꎒꊔ뢖ꆘ뒚꾜낞슠쮢쒤햦\udda8", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("䄶堸场", num), RecordTableEnumerator.b("ض", num));
				A_0.WriteEndElement();
				num2 = 5;
				continue;
			case 8:
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 16;
				continue;
			case 9:
				A_0.WriteStartElement(RecordTableEnumerator.b("吶࠸༺", num), RecordTableEnumerator.b("匶䬸吺䴼放⹀ⵂ⁄ц⡈㽊⡌⡎㹐⅒㱔㉖⩘", num), RecordTableEnumerator.b("弶䴸伺䴼Ծ湀求㙄⑆ⅈ⹊⁌⹎≐絒㡔㹖㩘⥚㉜ⱞ\u0e60բᅤ䥦੨Ѫl䁮Ṱᕲ፴Ṷ\u1a78Ṻ剼᭾\uf380\ue282\uf284\uee86\ue788\uec8aꊌ붎ꆐꎒꊔ뢖ꆘ뒚꾜낞슠쮢쒤햦\udda8", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("䄶堸场", num), RecordTableEnumerator.b("ض", num));
				A_0.WriteEndElement();
				goto IL_0169;
			case 10:
				A_0.WriteStartElement(RecordTableEnumerator.b("吶࠸༺", num), RecordTableEnumerator.b("匶䬸吺䴼放⹀ⵂ⁄ᑆⱈ㥊\u244c⩎≐", num), RecordTableEnumerator.b("弶䴸伺䴼Ծ湀求㙄⑆ⅈ⹊⁌⹎≐絒㡔㹖㩘⥚㉜ⱞ\u0e60բᅤ䥦੨Ѫl䁮Ṱᕲ፴Ṷ\u1a78Ṻ剼᭾\uf380\ue282\uf284\uee86\ue788\uec8aꊌ붎ꆐꎒꊔ뢖ꆘ뒚꾜낞슠쮢쒤햦\udda8", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("䄶堸场", num), RecordTableEnumerator.b("ض", num));
				A_0.WriteEndElement();
				num2 = 18;
				continue;
			case 11:
				goto IL_0498;
			case 12:
				goto IL_029F;
			case 13:
				if (A_1.DisplayValueFieldButtons)
				{
					num2 = 7;
					continue;
				}
				goto IL_0352;
			case 14:
				if (A_1.ShowReportFilterFieldButtons)
				{
					num2 = 4;
					continue;
				}
				goto IL_0498;
			case 15:
				goto IL_0216;
			case 16:
				if (!A_1.HasPivotTable)
				{
					num2 = 17;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("吶", num), RecordTableEnumerator.b("制䄸伺焼䰾㕀", num), RecordTableEnumerator.b("弶䴸伺䴼Ծ湀求㙄⑆ⅈ⹊⁌⹎≐絒㩔❖㱘㕚╜㉞ൠբ\u0a64ᕦѨ੪ᥬᱮ彰ᱲݴၶ噸ὺ\u0f7cṾ\uf680\uea82\ueb84\ue086\ue488\ue78aꊌ붎ꆐꎒꎔ뢖滛\uf39aﲜ\ued9e햠", num));
				A_0.WriteStartElement(RecordTableEnumerator.b("吶", num), RecordTableEnumerator.b("制䄸伺", num), RecordTableEnumerator.b("弶䴸伺䴼Ծ湀求㙄⑆ⅈ⹊⁌⹎≐絒㩔❖㱘㕚╜㉞ൠբ\u0a64ᕦѨ੪ᥬᱮ彰ᱲݴၶ噸ὺ\u0f7cṾ\uf680\uea82\ueb84\ue086\ue488\ue78aꊌ붎ꆐꎒꎔ뢖滛\uf39aﲜ\ued9e햠", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("䈶䬸刺", num), RecordTableEnumerator.b("䰶\u0e38\u033a\u0c3c績牀瑂灄煆摈ࡊ祌ൎ捐繒慔ᑖᡘᡚ灜晞╠啢卤䩦嵨\u2d6a啬\u2d6e㕰䭲䍴䑶乸㽺䱼䥾ﲀ", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("伶吸场匼䰾", num), RecordTableEnumerator.b("吶࠸༺", num), null, RecordTableEnumerator.b("弶䴸伺䴼Ծ湀求㙄⑆ⅈ⹊⁌⹎≐絒㡔㹖㩘⥚㉜ⱞ\u0e60բᅤ䥦੨Ѫl䁮Ṱᕲ፴Ṷ\u1a78Ṻ剼᭾\uf380\ue282\uf284\uee86\ue788\uec8aꊌ붎ꆐꎒꊔ뢖ꆘ뒚꾜낞슠쮢쒤햦\udda8", num));
				A_0.WriteStartElement(RecordTableEnumerator.b("吶࠸༺", num), RecordTableEnumerator.b("䜶倸䴺刼䬾เ㍂ㅄ⹆♈╊㹌", num), RecordTableEnumerator.b("弶䴸伺䴼Ծ湀求㙄⑆ⅈ⹊⁌⹎≐絒㡔㹖㩘⥚㉜ⱞ\u0e60բᅤ䥦੨Ѫl䁮Ṱᕲ፴Ṷ\u1a78Ṻ剼᭾\uf380\ue282\uf284\uee86\ue788\uec8aꊌ붎ꆐꎒꊔ뢖ꆘ뒚꾜낞슠쮢쒤햦\udda8", num));
				num2 = 14;
				continue;
			case 17:
				return;
			case 18:
				goto IL_032C;
			case 20:
				goto IL_00A4;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0169:
				num2 = 15;
				continue;
			}
			if (false)
			{
			}
			if (A_0 == null)
			{
				num2 = 20;
				continue;
			}
			num2 = 8;
			continue;
			IL_0216:
			num2 = 13;
			continue;
			IL_032C:
			num2 = 0;
			continue;
			IL_0352:
			num2 = 2;
			continue;
			IL_0498:
			num2 = 6;
		}
		IL_00A4:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䀶䬸刺䤼娾㍀", num));
		IL_0211:
		throw new ArgumentNullException(RecordTableEnumerator.b("吶儸娺似䬾", num));
		IL_029F:
		IL_04BE:
		A_0.WriteEndElement();
		A_0.WriteEndElement();
		A_0.WriteEndElement();
	}

	// Token: 0x060054FB RID: 21755 RVA: 0x0035BF04 File Offset: 0x0035AF04
	private void \u1715(XmlWriter A_0, XlsChart A_1)
	{
		int num = 7;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return;
			case 1:
				goto IL_0043;
			case 2:
			{
				Stream pivotFormatsStream;
				if (pivotFormatsStream != null)
				{
					num2 = 4;
					continue;
				}
				return;
			}
			case 4:
			{
				Stream pivotFormatsStream;
				pivotFormatsStream.Position = 0L;
				ShapeParser.WriteNodeFromStream(A_0, pivotFormatsStream);
				num2 = 0;
				continue;
			}
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_007A;
				}
				break;
			case 6:
			{
				if (true)
				{
				}
				if (A_0 == null)
				{
					num2 = 5;
					continue;
				}
				Stream pivotFormatsStream = A_1.PivotFormatsStream;
				num2 = 2;
				continue;
			}
			}
			if (A_1 == null)
			{
				num2 = 1;
			}
			else
			{
				num2 = 6;
			}
		}
		IL_0043:
		throw new ArgumentNullException(RecordTableEnumerator.b("帼圾\u2040ㅂㅄ", num));
		IL_007A:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䨼䴾⡀㝂⁄㕆", num));
	}

	// Token: 0x060054FC RID: 21756 RVA: 0x0035C008 File Offset: 0x0035B008
	private void \u1714(XmlWriter A_0, XlsChart A_1)
	{
		int num = 13;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
			{
				string text;
				if (text != null)
				{
					num2 = 5;
					continue;
				}
				return;
			}
			case 2:
				goto IL_0171;
			case 3:
			{
				IPivotTable pivotTable;
				if (pivotTable != null)
				{
					num2 = 7;
					continue;
				}
				goto IL_0171;
			}
			case 4:
			{
				if (A_0 == null)
				{
					goto IL_00C5;
				}
				IPivotTable pivotTable = A_1.PivotTable;
				string text = A_1.PreservedPivotSource;
				num2 = 3;
				continue;
			}
			case 5:
			{
				if (true)
				{
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("⁂", num), RecordTableEnumerator.b("㍂ⱄㅆ♈㽊Ṍ⁎\u2450⅒㙔㉖", num), RecordTableEnumerator.b("⭂ㅄ㍆㥈煊扌恎≐げ㵔㉖㑘㩚⹜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ卼ၾ\uf380\ue482ꪄ\ue386ﮈ\uea8a戴\ue68eﾐ\uf492\uf894ﮖ뚘ꦚ궜꾞鞠貢욤쾦좨\ud9aa\ud9ac", num));
				A_0.WriteStartElement(RecordTableEnumerator.b("⁂", num), RecordTableEnumerator.b("ⵂ⑄⩆ⱈ", num), RecordTableEnumerator.b("⭂ㅄ㍆㥈煊扌恎≐げ㵔㉖㑘㩚⹜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ卼ၾ\uf380\ue482ꪄ\ue386ﮈ\uea8a戴\ue68eﾐ\uf492\uf894ﮖ뚘ꦚ궜꾞鞠貢욤쾦좨\ud9aa\ud9ac", num));
				string text;
				A_0.WriteString(text);
				A_0.WriteEndElement();
				A_0.WriteEndElement();
				num2 = 9;
				continue;
			}
			case 6:
				goto IL_00D0;
			case 7:
			{
				IPivotTable pivotTable;
				string text = spr\u2541.ᜀ(pivotTable);
				num2 = 2;
				continue;
			}
			case 8:
				goto IL_0072;
			case 9:
				return;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00C5:
				num2 = 6;
				continue;
			default:
				if (false)
				{
				}
				if (A_1 == null)
				{
					num2 = 8;
					continue;
				}
				num2 = 4;
				continue;
			}
			IL_0171:
			num2 = 1;
		}
		IL_0072:
		throw new ArgumentNullException(RecordTableEnumerator.b("⁂ⵄ♆㭈㽊", num));
		IL_00D0:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑂㝄⹆㵈⹊㽌", num));
	}

	// Token: 0x060054FD RID: 21757 RVA: 0x0035C1B8 File Offset: 0x0035B1B8
	private static string ᜀ(IPivotTable A_0)
	{
		int num = 10;
		while (A_0 == null)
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
				if (false)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("〿⭁㉃⥅㱇ṉⵋⱍ㱏㝑", num));
			}
		}
		XlsPivotTable xlsPivotTable = A_0 as XlsPivotTable;
		IWorksheet worksheet = xlsPivotTable.Worksheet;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(RecordTableEnumerator.b("\u1b3f牁\u1943", num));
		stringBuilder.Append(worksheet.Name);
		stringBuilder.Append('!');
		stringBuilder.Append(A_0.Name);
		return stringBuilder.ToString();
	}

	// Token: 0x060054FE RID: 21758 RVA: 0x0035C268 File Offset: 0x0035B268
	private void ᜀ(XmlWriter A_0, XlsChart A_1, string A_2)
	{
		int num = 0;
		int num2 = 4;
		RelationsCollection relationsCollection;
		string text;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0103;
			case 1:
				if (A_1.DataHolder.ᜀ(A_1, relationsCollection, text, RecordTableEnumerator.b("圵䠷䨹倻圽⌿⍁ぃ⽅❇⑉捋㡍㹏㙑穓㥕⡗㽙㉛♝ൟ\u0e61ɣ॥\u1a67ݩ൫\u1a6d\u036f影\u1b73ၵṷ፹ύ᭽\ue47f\ued81\ue783\uf385\ue587\uef89\ue28b揄뺏\uf691\ue693\uf795\uef97\uf399\uf29b劣춟캡誣얥삧쮩\udeab\udaad쎯\udab1햳욵\uddb7즹鞻욽궿껁", num), RecordTableEnumerator.b("帵䰷丹䰻н漿流㝃╅⁇⽉⅋⽍⍏籑㭓♕㵗㑙\u245b㍝\u0c5fѡ\u0b63ᑥէ୩ᡫᵭ幯ᵱٳᅵ坷ᕹ\u1a7b\u187d\ue97f\ue181\ue183슅\ue787\ue989曆\ue38d\uf58fﲑ\ue093릕ꪗꪙ겛ꢝ辟킡솣쪥즧\udea9얫솭\udeaf솱\udcb3\udfb5좷즹鎻\uddbd\ua8bfꏁ뛃닅鷇막꧋볍菏뫑뗓ꛕ뷗꧙", num)))
				{
					num2 = 0;
					continue;
				}
				goto IL_01EC;
			case 2:
				return;
			case 3:
				goto IL_0050;
			case 5:
				if (text == null)
				{
					num2 = 10;
					continue;
				}
				goto IL_00BE;
			case 6:
				goto IL_00BE;
			case 7:
				if (A_1 == null)
				{
					num2 = 9;
					continue;
				}
				num2 = 8;
				continue;
			case 8:
			{
				if (A_1.Shapes.Count - A_1.VmlShapesCount <= 0)
				{
					num2 = 2;
					continue;
				}
				sprᡟ sprᡟ = A_1.DataHolder;
				relationsCollection = A_1.Relations;
				text = sprᡟ.ᜊ();
				num2 = 5;
				continue;
			}
			case 9:
				goto IL_00B9;
			case 10:
			{
				if (true)
				{
				}
				sprᡟ sprᡟ;
				sprᡟ.ᜃ(text = relationsCollection.GenerateRelationId());
				relationsCollection[text] = null;
				num2 = 6;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			num2 = 7;
			continue;
			IL_00BE:
			num2 = 1;
		}
		IL_0050:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return;
		default:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䄵䨷匹䠻嬽㈿", num));
		}
		IL_00B9:
		throw new ArgumentNullException(RecordTableEnumerator.b("唵倷嬹主䨽", num));
		IL_0103:
		A_0.WriteStartElement(RecordTableEnumerator.b("䌵䬷弹主洽⠿⍁㑃⍅㭇", num), RecordTableEnumerator.b("帵䰷丹䰻н漿流㝃╅⁇⽉⅋⽍⍏籑㭓♕㵗㑙\u245b㍝\u0c5fѡ\u0b63ᑥէ୩ᡫᵭ幯ᵱٳᅵ坷ṹ\u0e7bώ\uf77f\ueb81\uea83\ue185\ue587\ue689ꎋ벍ꂏꊑꊓ릕ﮗ\uf299ﶛ\uec9d풟", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("張尷", num), RecordTableEnumerator.b("帵䰷丹䰻н漿流㝃╅⁇⽉⅋⽍⍏籑㭓♕㵗㑙\u245b㍝\u0c5fѡ\u0b63ᑥէ୩ᡫᵭ幯ᵱٳᅵ坷ᕹ\u1a7b\u187d\ue97f\ue181\ue183슅\ue787\ue989曆\ue38d\uf58fﲑ\ue093릕ꪗꪙ겛ꢝ辟킡솣쪥즧\udea9얫솭\udeaf솱\udcb3\udfb5좷즹", num), text);
		A_0.WriteEndElement();
		return;
		IL_01EC:
		relationsCollection.Remove(text);
	}

	// Token: 0x060054FF RID: 21759 RVA: 0x0035C468 File Offset: 0x0035B468
	private void ᜄ(XmlWriter A_0, XlsChart A_1, RelationsCollection A_2)
	{
		int num = 16;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 == null)
				{
					if (true)
					{
					}
					num2 = 1;
					continue;
				}
				goto IL_00A1;
			case 1:
				goto IL_006F;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_0087;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 2;
			}
			else
			{
				num2 = 0;
			}
		}
		IL_006F:
		throw new ArgumentNullException(RecordTableEnumerator.b("╅⁇⭉㹋㩍", num));
		IL_0087:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅅ㩇⍉㡋⭍≏", num));
		IL_00A1:
		IChartPageSetup pageSetup = A_1.PageSetup;
		A_0.WriteStartElement(RecordTableEnumerator.b("㙅㩇⍉≋㩍\u034f㝑⁓≕ㅗ㑙㭛ⵝ", num), RecordTableEnumerator.b("⹅㱇㹉㱋瑍罏絑❓㕕し㽙ㅛ㽝\u135f䱡\u0b63ᙥ൧ѩᑫ\u036dᱯᑱ\u1b73ѵᕷ᭹ࡻൽ깿\ued81\uf683\ue185ꞇ\uee89ﺋ\uef8d\ue78fﮑ望\uf195\uf597\uf699뎛겝邟銡銣覥쮧슩춫\udcad쒯", num));
		spr\u171C spr_u171C = new spr\u1A61();
		spr\u1B7A.ᜄ(A_0, pageSetup, spr_u171C);
		spr\u1B7A.ᜀ(A_0, A_1, spr_u171C, A_2);
		A_1.DataHolder.ᜀ(A_1, A_2);
		A_0.WriteEndElement();
	}

	// Token: 0x06005500 RID: 21760 RVA: 0x0035C56C File Offset: 0x0035B56C
	private void ᜀ(XmlWriter A_0, IChartLegend A_1, XlsChart A_2)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			for (;;)
			{
				bool flag;
				int num3;
				int count;
				IChartLegendEntries legendEntries;
				IWorkbook workbook;
				switch (num2)
				{
				case 0:
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("倾㝀♂㝄⭆⡈㉊", num), RecordTableEnumerator.b("\u0e3e", num));
					num2 = 2;
					continue;
				case 2:
					goto IL_01BF;
				case 3:
					goto IL_0341;
				case 4:
				{
					LegendPositionType position;
					XLSXLegendPosition xlsxlegendPosition = (XLSXLegendPosition)position;
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("匾⑀⑂⁄⥆ⵈᭊ≌㱎", num), xlsxlegendPosition.ToString());
					num2 = 3;
					continue;
				}
				case 5:
					goto IL_01BF;
				case 6:
					goto IL_036B;
				case 7:
					A_0.WriteStartElement(RecordTableEnumerator.b("匾\u2040㩂⩄㉆㵈", num), RecordTableEnumerator.b("圾㕀㝂㕄絆晈摊㹌ⱎ㥐㙒㡔㙖⩘畚㉜⽞Ѡ\u0d62ᵤ੦ը൪ɬᵮᱰቲŴѶ坸ᑺ\u0f7c\u187e꺀\ue782\uf784\ue686ﺈ\ue28a\ue38c\ue88eﲐﾒ몔ꖖꦘꮚꮜ낞슠쮢쒤햦\udda8", num));
					A_0.WriteEndElement();
					num2 = 13;
					continue;
				case 8:
					if (!A_1.IncludeInLayout)
					{
						num2 = 0;
						continue;
					}
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("倾㝀♂㝄⭆⡈㉊", num), RecordTableEnumerator.b("\u0f3e", num));
					num2 = 5;
					continue;
				case 9:
					if (flag)
					{
						num2 = 22;
						continue;
					}
					goto IL_03C4;
				case 10:
				{
					if (A_2 == null)
					{
						num2 = 11;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("匾⑀⑂⁄⥆ⵈ", num), RecordTableEnumerator.b("圾㕀㝂㕄絆晈摊㹌ⱎ㥐㙒㡔㙖⩘畚㉜⽞Ѡ\u0d62ᵤ੦ը൪ɬᵮᱰቲŴѶ坸ᑺ\u0f7c\u187e꺀\ue782\uf784\ue686ﺈ\ue28a\ue38c\ue88eﲐﾒ몔ꖖꦘꮚꮜ낞슠쮢쒤햦\udda8", num));
					LegendPositionType position = A_1.Position;
					num2 = 21;
					continue;
				}
				case 11:
					goto IL_010D;
				case 12:
					goto IL_00BF;
				case 13:
					goto IL_036B;
				case 14:
					if (A_1 == null)
					{
						num2 = 23;
						continue;
					}
					num2 = 10;
					continue;
				case 15:
					goto IL_00BF;
				case 16:
				{
					Stream stream = (A_1 as XlsChartLegend).LayoutStream;
					num2 = 18;
					continue;
				}
				case 17:
					goto IL_029B;
				case 18:
				{
					Stream stream;
					if (stream == null)
					{
						num2 = 7;
						continue;
					}
					stream.Position = 0L;
					ShapeParser.WriteNodeFromStream(A_0, stream);
					num2 = 6;
					continue;
				}
				case 19:
					if (num3 >= count)
					{
						num2 = 16;
						continue;
					}
					this.ᜀ(A_0, legendEntries[num3], num3, workbook);
					num3++;
					num2 = 12;
					continue;
				case 20:
					goto IL_0098;
				case 21:
				{
					LegendPositionType position;
					if (position != LegendPositionType.NotDocked)
					{
						num2 = 4;
						continue;
					}
					goto IL_0341;
				}
				case 22:
					this.ᜀ(A_0, A_1.TextArea, workbook, 10.0);
					num2 = 17;
					continue;
				case 23:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008F;
					default:
						goto IL_017B;
					}
					break;
				}
				goto IL_0089;
				IL_008F:
				num2 = 20;
				continue;
				IL_0089:
				if (A_0 == null)
				{
					goto IL_008F;
				}
				num2 = 14;
				continue;
				IL_00BF:
				num2 = 19;
				continue;
				IL_01BF:
				spr\u1CFF.ᜀ(A_0, (A_1 as XlsChartLegend).FrameFormat, A_2, false);
				flag = ((sprᮟ)A_1.TextArea).ᜃ() == ChartParagraphType.Default;
				num2 = 9;
				continue;
				IL_0341:
				legendEntries = A_1.LegendEntries;
				workbook = A_2.Workbook;
				num3 = 0;
				count = legendEntries.Count;
				num2 = 15;
				continue;
				IL_036B:
				num2 = 8;
			}
			IL_0098:
			throw new ArgumentNullException(RecordTableEnumerator.b("䠾㍀⩂ㅄ≆㭈", num));
			IL_010D:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("尾⥀≂㝄㍆", num));
			IL_017B:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("匾⑀⑂⁄⥆ⵈ", num));
			IL_029B:
			IL_03C4:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06005501 RID: 21761 RVA: 0x0035C944 File Offset: 0x0035B944
	private void ᜀ(XmlWriter A_0, IChartLegendEntry A_1, int A_2, IWorkbook A_3)
	{
		int num = 6;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0063;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00E5;
				default:
					if (false)
					{
					}
					if (A_1 == null)
					{
						num2 = 3;
						continue;
					}
					num2 = 6;
					continue;
				}
				break;
			case 2:
				goto IL_0088;
			case 3:
				goto IL_011D;
			case 4:
				num2 = 13;
				continue;
			case 6:
				if (true)
				{
				}
				if (!A_1.IsDeleted)
				{
					num2 = 4;
					continue;
				}
				goto IL_0088;
			case 7:
				if (A_1.IsFormatted)
				{
					num2 = 8;
					continue;
				}
				goto IL_0180;
			case 8:
				this.ᜀ(A_0, A_1.TextArea, A_3, 10.0);
				num2 = 14;
				continue;
			case 9:
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("堻嬽ⰿ❁ぃ⍅", num), true);
				num2 = 12;
				continue;
			case 10:
				if (A_1.IsDeleted)
				{
					num2 = 9;
					continue;
				}
				goto IL_0068;
			case 11:
				return;
			case 12:
				goto IL_0068;
			case 13:
				if (A_1.IsFormatted)
				{
					num2 = 2;
					continue;
				}
				return;
			case 14:
				goto IL_0180;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			goto IL_00E5;
			IL_0068:
			num2 = 7;
			continue;
			IL_0088:
			A_0.WriteStartElement(RecordTableEnumerator.b("倻嬽✿❁⩃≅\u0d47⑉㡋㱍⥏", num), RecordTableEnumerator.b("吻䨽㐿㉁繃楅杇㥉⽋♍㕏㽑㕓╕癗㕙ⱛ㭝\u0e5f\u1a61\u0963\u0a65\u0e67թṫ\u036dᅯٱݳ塵\u1777ࡹ᭻兽\ue47f\uf081\ue583\uf185\ue187\ue489\ueb8b\ue38dﲏ붑ꚓꚕꢗ겙뎛ﶝ좟쎡횣튥", num));
			spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("唻娽㠿", num), A_2.ToString());
			num2 = 10;
			continue;
			IL_00E5:
			num2 = 1;
			continue;
			IL_0180:
			A_0.WriteEndElement();
			num2 = 11;
		}
		IL_0063:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬻䰽⤿㙁⅃㑅", num));
		IL_011D:
		throw new ArgumentNullException(RecordTableEnumerator.b("倻嬽✿❁⩃≅\u0d47⑉㡋㱍⥏", num));
	}

	// Token: 0x06005502 RID: 21762 RVA: 0x0035CB50 File Offset: 0x0035BB50
	private void \u1713(XmlWriter A_0, XlsChart A_1)
	{
		int num = 19;
		int num2 = 21;
		string text3;
		string text4;
		for (;;)
		{
			string text;
			string text2;
			switch (num2)
			{
			case 0:
				text = RecordTableEnumerator.b("灈筊", num);
				goto IL_0230;
			case 1:
				if (A_1.PivotChartType != ExcelChartType.Surface3D)
				{
					goto IL_0249;
				}
				goto IL_00F3;
			case 2:
				goto IL_028A;
			case 3:
				if (A_1.PivotChartType != ExcelChartType.Surface3DNoColor)
				{
					num2 = 10;
					continue;
				}
				goto IL_029A;
			case 4:
				if (!A_1.IsPivot3DChart)
				{
					num2 = 11;
					continue;
				}
				num2 = 19;
				continue;
			case 5:
				num2 = 17;
				continue;
			case 6:
				num2 = 3;
				continue;
			case 7:
				if (A_1.PivotChartType != ExcelChartType.Surface3DNoColor)
				{
					num2 = 8;
					continue;
				}
				goto IL_00F3;
			case 8:
				num2 = 16;
				continue;
			case 9:
				num2 = 0;
				continue;
			case 10:
				num2 = 2;
				continue;
			case 11:
				return;
			case 12:
				num2 = 7;
				continue;
			case 13:
				goto IL_008F;
			case 14:
				if (A_1 == null)
				{
					num2 = 15;
					continue;
				}
				num2 = 4;
				continue;
			case 15:
				goto IL_01D8;
			case 16:
				text2 = RecordTableEnumerator.b("祈", num);
				goto IL_01EE;
			case 17:
				if (A_1.PivotChartType != ExcelChartType.Surface3DNoColor)
				{
					num2 = 9;
					continue;
				}
				goto IL_0176;
			case 18:
				if (A_1.PivotChartType != ExcelChartType.Surface3D)
				{
					num2 = 6;
					continue;
				}
				goto IL_029A;
			case 19:
				if (A_1.PivotChartType != ExcelChartType.Surface3D)
				{
					num2 = 5;
					continue;
				}
				goto IL_0176;
			case 20:
				goto IL_02A5;
			case 22:
				text = RecordTableEnumerator.b("硈繊", num);
				goto IL_0230;
			case 23:
				text2 = RecordTableEnumerator.b("筈筊", num);
				goto IL_01EE;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 13;
				continue;
			}
			num2 = 14;
			continue;
			IL_00F3:
			num2 = 23;
			continue;
			IL_0176:
			num2 = 22;
			continue;
			IL_01EE:
			text3 = text2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0249:
				num2 = 12;
				continue;
			default:
				if (false)
				{
				}
				num2 = 18;
				continue;
			}
			IL_0230:
			text4 = text;
			num2 = 1;
			continue;
			IL_029A:
			num2 = 20;
		}
		IL_008F:
		throw new ArgumentNullException(RecordTableEnumerator.b("㹈㥊\u244c㭎㑐⅒", num));
		IL_01D8:
		throw new ArgumentNullException(RecordTableEnumerator.b("⩈⍊ⱌ㵎═", num));
		IL_028A:
		string text5 = RecordTableEnumerator.b("祈", num);
		goto IL_02B5;
		IL_02A5:
		text5 = RecordTableEnumerator.b("穈筊", num);
		IL_02B5:
		string text6 = text5;
		A_0.WriteStartElement(RecordTableEnumerator.b("㽈≊⡌㡎扐\u1752", num), RecordTableEnumerator.b("ⅈ㽊㥌㽎歐籒穔\u2456㩘㍚㡜㉞`\u1062䭤ࡦᥨ\u0e6a\u036cᝮᱰὲ፴ᡶ\u0b78ᙺᱼ\u0b7e\uf280궂\uea84\uf586\uee88ꒊ\ue98cﶎ\uf090\ue492ﲔ練ﺘ\uf69a\uf19c낞鎠鎢閤醦蚨좪얬캮쎰잲", num));
		spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("㭈⑊㥌ᝎ", num), text4);
		spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("㭈⑊㥌ᙎ", num), text3);
		spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("㭈\u0a4a⍌⡎ၐ⭒", num), false);
		spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("㥈⹊㽌㱎⅐㙒㙔⍖じⵚ㡜", num), text6);
		A_0.WriteEndElement();
	}

	// Token: 0x06005503 RID: 21763 RVA: 0x0035CE90 File Offset: 0x0035BE90
	private void \u1712(XmlWriter A_0, XlsChart A_1)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num2 = 14;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					if (!A_1.IsChart3D)
					{
						num2 = 7;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("䀵儷弹䬻ഽп", num), RecordTableEnumerator.b("帵䰷丹䰻н漿流㝃╅⁇⽉⅋⽍⍏籑㭓♕㵗㑙\u245b㍝\u0c5fѡ\u0b63ᑥէ୩ᡫᵭ幯ᵱٳᅵ坷ṹ\u0e7bώ\uf77f\ueb81\uea83\ue185\ue587\ue689ꎋ벍ꂏꊑꊓ릕ﮗ\uf299ﶛ\uec9d풟", num));
					XlsChartFormat xlsChartFormat = A_1.XlsChartFormat;
					num2 = 16;
					continue;
				}
				case 1:
					goto IL_00E7;
				case 2:
					goto IL_007C;
				case 3:
					goto IL_015D;
				case 4:
				{
					XlsChartFormat xlsChartFormat;
					if (!xlsChartFormat.IsDefaultRotation)
					{
						num2 = 6;
						continue;
					}
					goto IL_0276;
				}
				case 5:
					goto IL_01B3;
				case 6:
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("䐵圷丹攻", num), A_1.Rotation.ToString());
					num2 = 5;
					continue;
				case 7:
					return;
				case 8:
					if (A_1 != null)
					{
						num2 = 0;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0174;
					default:
						if (false)
						{
						}
						num2 = 10;
						continue;
					}
					break;
				case 9:
					num2 = 12;
					continue;
				case 10:
					goto IL_0158;
				case 11:
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("䐵圷丹搻", num), A_1.Elevation.ToString());
					num2 = 3;
					continue;
				case 12:
					if (!A_1.AutoScaling)
					{
						num2 = 13;
						continue;
					}
					goto IL_00E7;
				case 13:
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("帵样弹主崽┿ⱁぃ", num), A_1.HeightPercent.ToString());
					num2 = 1;
					continue;
				case 15:
					if (A_1.RightAngleAxes)
					{
						goto IL_0174;
					}
					goto IL_00E7;
				case 16:
				{
					XlsChartFormat xlsChartFormat;
					if (!xlsChartFormat.IsDefaultElevation)
					{
						num2 = 11;
						continue;
					}
					goto IL_015D;
				}
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 8;
				continue;
				IL_00E7:
				if (true)
				{
				}
				num2 = 4;
				continue;
				IL_015D:
				num2 = 15;
				continue;
				IL_0174:
				num2 = 9;
			}
			IL_007C:
			throw new ArgumentNullException(RecordTableEnumerator.b("䄵䨷匹䠻嬽㈿", num));
			IL_0158:
			throw new ArgumentNullException(RecordTableEnumerator.b("唵倷嬹主䨽", num));
			IL_01B3:
			IL_0276:
			spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("刵崷䨹䠻嘽ဿ❁㙃╅ⵇ⑉㡋", num), A_1.DepthPercent.ToString());
			spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("䐵礷吹嬻缽㠿", num), A_1.RightAngleAxes);
			spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("䘵崷䠹伻丽┿⅁ぃ⽅㹇⽉", num), (A_1.Perspective * 2).ToString());
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06005504 RID: 21764 RVA: 0x0035D17C File Offset: 0x0035C17C
	private void ᜀ(XmlWriter A_0, IChartErrorBars A_1, string A_2, IWorkbook A_3, XlsChartSerie A_4)
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			int num2 = 13;
			for (;;)
			{
				IChartBorder border;
				XLSXErrorBarType type;
				switch (num2)
				{
				case 0:
					num2 = 16;
					continue;
				case 1:
					if (A_1 == null)
					{
						num2 = 19;
						continue;
					}
					num2 = 4;
					continue;
				case 2:
					goto IL_00C2;
				case 3:
				{
					spr\u237B spr_u237B;
					this.ᜀ(A_0, A_1.MinusRange, spr_u237B.ᜄ(), A_4);
					num2 = 25;
					continue;
				}
				case 4:
					if (A_2 != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_01FE;
				case 5:
					num2 = 32;
					continue;
				case 6:
					if (border != null)
					{
						num2 = 20;
						continue;
					}
					goto IL_04E6;
				case 7:
					goto IL_0111;
				case 8:
					A_0.WriteStartElement(RecordTableEnumerator.b("㩈㭊ᵌ㵎", num), RecordTableEnumerator.b("ⅈ㽊㥌㽎歐籒穔\u2456㩘㍚㡜㉞`\u1062䭤ࡦᥨ\u0e6a\u036cᝮᱰὲ፴ᡶ\u0b78ᙺᱼ\u0b7e\uf280궂\uea84\uf586\uee88ꒊ\ue98cﶎ\uf090\ue492ﲔ練ﺘ\uf69a\uf19c낞鎠鎢閤醦蚨좪얬캮쎰잲", num));
					spr\u1CFF.ᜀ(A_0, border, A_3);
					A_0.WriteEndElement();
					num2 = 18;
					continue;
				case 9:
					goto IL_03BE;
				case 10:
				{
					spr\u237B spr_u237B;
					this.ᜀ(A_0, A_1.PlusRange, spr_u237B.ᜋ(), A_4);
					num2 = 7;
					continue;
				}
				case 11:
				{
					spr\u237B spr_u237B;
					if (!spr_u237B.ᜍ())
					{
						num2 = 3;
						continue;
					}
					this.ᜀ(A_0, spr_u237B.ᜄ(), false);
					num2 = 23;
					continue;
				}
				case 12:
					if (true)
					{
					}
					num2 = 22;
					continue;
				case 14:
					num2 = 31;
					continue;
				case 15:
					goto IL_049F;
				case 16:
				{
					if (A_2.Length == 0)
					{
						num2 = 24;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("ⱈ㥊㽌ൎぐ⅒♔", num), RecordTableEnumerator.b("ⅈ㽊㥌㽎歐籒穔\u2456㩘㍚㡜㉞`\u1062䭤ࡦᥨ\u0e6a\u036cᝮᱰὲ፴ᡶ\u0b78ᙺᱼ\u0b7e\uf280궂\uea84\uf586\uee88ꒊ\ue98cﶎ\uf090\ue492ﲔ練ﺘ\uf69a\uf19c낞鎠鎢閤醦蚨좪얬캮쎰잲", num));
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("ⱈ㥊㽌\u0b4e㡐⅒", num), A_2);
					ErrorBarIncludeType include = A_1.Include;
					string text = include.ToString().ToLower();
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("ⱈ㥊㽌ൎぐ⅒Ŕ⹖⥘㹚", num), text);
					spr\u237B spr_u237B = A_1 as spr\u237B;
					type = (XLSXErrorBarType)A_1.Type;
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("ⱈ㥊㽌᥎ぐ㽒Ŕ⹖⥘㹚", num), type.ToString());
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("❈⑊ࡌⅎ㕐ၒ㑔❖", num), !A_1.HasCap);
					num2 = 9;
					continue;
				}
				case 17:
				{
					spr\u237B spr_u237B;
					if (!spr_u237B.ᜎ())
					{
						num2 = 10;
						continue;
					}
					this.ᜀ(A_0, spr_u237B.ᜋ(), false);
					num2 = 21;
					continue;
				}
				case 18:
					goto IL_02A5;
				case 19:
					return;
				case 20:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_03BE;
					default:
						if (false)
						{
						}
						num2 = 28;
						continue;
					}
					break;
				case 21:
					goto IL_0111;
				case 22:
				{
					ErrorBarIncludeType include;
					if (include == ErrorBarIncludeType.Both)
					{
						num2 = 30;
						continue;
					}
					goto IL_0212;
				}
				case 23:
					goto IL_0150;
				case 24:
					goto IL_014B;
				case 25:
					goto IL_0150;
				case 26:
				{
					ErrorBarIncludeType include;
					if (include != ErrorBarIncludeType.Minus)
					{
						num2 = 12;
						continue;
					}
					goto IL_00C7;
				}
				case 27:
					goto IL_0212;
				case 28:
					if (!border.UseDefaultFormat)
					{
						num2 = 8;
						continue;
					}
					goto IL_04E6;
				case 29:
					goto IL_0439;
				case 30:
					goto IL_00C7;
				case 31:
				{
					ErrorBarIncludeType include;
					if (include == ErrorBarIncludeType.Both)
					{
						num2 = 29;
						continue;
					}
					goto IL_049F;
				}
				case 32:
				{
					ErrorBarIncludeType include;
					if (include != ErrorBarIncludeType.Plus)
					{
						num2 = 14;
						continue;
					}
					goto IL_0439;
				}
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 1;
				continue;
				IL_00C7:
				A_0.WriteStartElement(RecordTableEnumerator.b("⑈≊⍌㩎≐", num), RecordTableEnumerator.b("ⅈ㽊㥌㽎歐籒穔\u2456㩘㍚㡜㉞`\u1062䭤ࡦᥨ\u0e6a\u036cᝮᱰὲ፴ᡶ\u0b78ᙺᱼ\u0b7e\uf280궂\uea84\uf586\uee88ꒊ\ue98cﶎ\uf090\ue492ﲔ練ﺘ\uf69a\uf19c낞鎠鎢閤醦蚨좪얬캮쎰잲", num));
				num2 = 11;
				continue;
				IL_0111:
				A_0.WriteEndElement();
				num2 = 15;
				continue;
				IL_0150:
				A_0.WriteEndElement();
				num2 = 27;
				continue;
				IL_0212:
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("㽈⩊⅌", num), XmlConvert.ToString(A_1.NumberValue));
				border = A_1.Border;
				num2 = 6;
				continue;
				IL_03BE:
				if (type == XLSXErrorBarType.cust)
				{
					num2 = 5;
					continue;
				}
				goto IL_0212;
				IL_0439:
				A_0.WriteStartElement(RecordTableEnumerator.b("㥈❊㡌㱎", num), RecordTableEnumerator.b("ⅈ㽊㥌㽎歐籒穔\u2456㩘㍚㡜㉞`\u1062䭤ࡦᥨ\u0e6a\u036cᝮᱰὲ፴ᡶ\u0b78ᙺᱼ\u0b7e\uf280궂\uea84\uf586\uee88ꒊ\ue98cﶎ\uf090\ue492ﲔ練ﺘ\uf69a\uf19c낞鎠鎢閤醦蚨좪얬캮쎰잲", num));
				num2 = 17;
				continue;
				IL_049F:
				num2 = 26;
			}
			IL_00C2:
			throw new ArgumentNullException(RecordTableEnumerator.b("㹈㥊\u244c㭎㑐⅒", num));
			IL_014B:
			IL_01FE:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ⵈ≊㽌⩎㉐❒㱔㡖㝘", num));
			IL_02A5:
			IL_04E6:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06005505 RID: 21765 RVA: 0x0035D678 File Offset: 0x0035C678
	private void ᜀ(XmlWriter A_0, IChartTrendLines A_1, IWorkbook A_2)
	{
		int num = 18;
		int num2 = 6;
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
					goto IL_0049;
				default:
					goto IL_00BD;
				}
				break;
			case 1:
				goto IL_008D;
			case 2:
			{
				int count;
				if (num3 >= count)
				{
					num2 = 0;
					continue;
				}
				goto IL_0049;
			}
			case 3:
				goto IL_008D;
			case 4:
			{
				if (A_1 == null)
				{
					num2 = 7;
					continue;
				}
				num3 = 0;
				int count = A_1.Count;
				num2 = 3;
				continue;
			}
			case 5:
				goto IL_0047;
			case 7:
				return;
			}
			if (A_0 == null)
			{
				num2 = 5;
				continue;
			}
			num2 = 4;
			continue;
			IL_0049:
			this.ᜀ(A_0, A_1[num3], A_2);
			num3++;
			if (true)
			{
			}
			num2 = 1;
			continue;
			IL_008D:
			num2 = 2;
		}
		IL_0047:
		throw new ArgumentNullException(RecordTableEnumerator.b("㽇㡉╋㩍㕏⁑", num));
		IL_00BD:
		if (false)
		{
		}
	}

	// Token: 0x06005506 RID: 21766 RVA: 0x0035D77C File Offset: 0x0035C77C
	private void ᜀ(XmlWriter A_0, IChartTrendLine A_1, IWorkbook A_2)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			int num2 = 25;
			for (;;)
			{
				string text;
				IChartBorder border;
				switch (num2)
				{
				case 0:
					text = RecordTableEnumerator.b("唹主娽┿ぁ", num);
					num2 = 12;
					continue;
				case 1:
					goto IL_01EB;
				case 2:
					A_0.WriteStartElement(RecordTableEnumerator.b("䤹䰻渽㈿", num), RecordTableEnumerator.b("刹䠻䨽〿硁歃楅㭇⥉\u244b⭍㵏㍑❓硕㝗⩙㥛そᡟཡࡣeݧᡩū\u0f6dѯű婳\u1975\u0a77ᵹ卻\u1a7d\uf27f\ue381\uf383\uef85\ue687\ued89\ue18b\ue28d뾏ꂑ꒓ꚕ꺗떙ﾛ\uf69d솟킡킣", num));
					spr\u1CFF.ᜀ(A_0, A_1.Border, A_2);
					A_0.WriteEndElement();
					num2 = 1;
					continue;
				case 3:
					goto IL_045A;
				case 4:
					goto IL_0196;
				case 5:
					goto IL_0287;
				case 6:
					if (!A_1.InterceptIsAuto)
					{
						num2 = 28;
						continue;
					}
					goto IL_0287;
				case 7:
					if (A_1.DisplayEquation)
					{
						num2 = 10;
						continue;
					}
					goto IL_04AA;
				case 8:
					if (A_1.Type == TrendLineType.Moving_Average)
					{
						num2 = 24;
						continue;
					}
					goto IL_0196;
				case 9:
					num2 = 7;
					continue;
				case 10:
					goto IL_02E0;
				case 11:
					if (A_1.Type != TrendLineType.Polynomial)
					{
						num2 = 8;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_045A;
					default:
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				case 12:
					goto IL_0196;
				case 13:
					spr\u1CFF.ᜀ(A_0, text, A_1.Order.ToString());
					num2 = 16;
					continue;
				case 14:
					goto IL_0389;
				case 15:
				{
					if (A_1 == null)
					{
						num2 = 14;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("丹主嬽⸿♁⡃⽅♇⽉", num), RecordTableEnumerator.b("刹䠻䨽〿硁歃楅㭇⥉\u244b⭍㵏㍑❓硕㝗⩙㥛そᡟཡࡣeݧᡩū\u0f6dѯű婳\u1975\u0a77ᵹ卻\u1a7d\uf27f\ue381\uf383\uef85\ue687\ued89\ue18b\ue28d뾏ꂑ꒓ꚕ꺗떙ﾛ\uf69d솟킡킣", num));
					string name = A_1.Name;
					num2 = 27;
					continue;
				}
				case 16:
					goto IL_03D4;
				case 17:
					if (true)
					{
					}
					num2 = 22;
					continue;
				case 18:
					goto IL_02F9;
				case 19:
					if (border != null)
					{
						num2 = 26;
						continue;
					}
					goto IL_01EB;
				case 20:
				{
					string name;
					A_0.WriteElementString(RecordTableEnumerator.b("吹崻匽┿", num), RecordTableEnumerator.b("刹䠻䨽〿硁歃楅㭇⥉\u244b⭍㵏㍑❓硕㝗⩙㥛そᡟཡࡣeݧᡩū\u0f6dѯű婳\u1975\u0a77ᵹ卻\u1a7d\uf27f\ue381\uf383\uef85\ue687\ued89\ue18b\ue28d뾏ꂑ꒓ꚕ꺗떙ﾛ\uf69d솟킡킣", num), name);
					num2 = 3;
					continue;
				}
				case 21:
					if (!A_1.DisplayRSquared)
					{
						num2 = 9;
						continue;
					}
					goto IL_02E0;
				case 22:
					if (!A_1.NameIsAuto)
					{
						num2 = 20;
						continue;
					}
					goto IL_045A;
				case 23:
					goto IL_00BA;
				case 24:
					text = RecordTableEnumerator.b("䨹夻䰽⤿ⵁ⁃", num);
					num2 = 4;
					continue;
				case 26:
					num2 = 30;
					continue;
				case 27:
				{
					string name;
					if (name != null)
					{
						num2 = 17;
						continue;
					}
					goto IL_045A;
				}
				case 28:
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("匹刻䨽┿ぁ❃⍅㡇㹉", num), XmlConvert.ToString(A_1.Intercept));
					num2 = 5;
					continue;
				case 29:
					if (text != null)
					{
						num2 = 13;
						continue;
					}
					goto IL_03D4;
				case 30:
					if (!border.UseDefaultFormat)
					{
						num2 = 2;
						continue;
					}
					goto IL_01EB;
				}
				if (A_0 == null)
				{
					num2 = 23;
					continue;
				}
				num2 = 15;
				continue;
				IL_0196:
				num2 = 29;
				continue;
				IL_01EB:
				XLSXTrendlineType type = (XLSXTrendlineType)A_1.Type;
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("丹主嬽⸿♁⡃⽅♇⽉ᡋ㝍⁏㝑", num), type.ToString());
				text = null;
				num2 = 11;
				continue;
				IL_0287:
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("帹唻䴽〿၁ᝃ㝅㩇", num), A_1.DisplayRSquared);
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("帹唻䴽〿\u0741㕃", num), A_1.DisplayEquation);
				num2 = 21;
				continue;
				IL_02E0:
				this.ᜀ(A_0, A_1.DataLabel);
				num2 = 18;
				continue;
				IL_03D4:
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("尹医䰽㜿⍁㙃≅", num), XmlConvert.ToString(A_1.Forward));
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("堹崻崽⬿㕁╃㑅ⱇ", num), XmlConvert.ToString(A_1.Backward));
				num2 = 6;
				continue;
				IL_045A:
				border = A_1.Border;
				num2 = 19;
			}
			IL_00BA:
			throw new ArgumentNullException(RecordTableEnumerator.b("䴹主圽㐿❁㙃", num));
			IL_02F9:
			goto IL_04AA;
			IL_0389:
			throw new ArgumentNullException(RecordTableEnumerator.b("丹主嬽⸿♁⡃⽅♇⽉", num));
			IL_04AA:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06005507 RID: 21767 RVA: 0x0035DC3C File Offset: 0x0035CC3C
	private void ᜀ(XmlWriter A_0, IChartTextArea A_1)
	{
		int num = 14;
		int num2 = 1;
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
				switch (num2)
				{
				case 0:
					goto IL_008B;
				case 1:
					if (true)
					{
					}
					break;
				case 2:
					if (A_1 == null)
					{
						num2 = 0;
						continue;
					}
					goto IL_00A1;
				case 3:
					goto IL_0062;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 3;
			}
			else
			{
				num2 = 2;
			}
		}
		IL_0062:
		throw new ArgumentNullException(RecordTableEnumerator.b("㍃㑅ⅇ㹉⥋㱍", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("⁃❅㱇⭉K⽍㉏㝑㡓ၕ㝗⡙ㅛ㽝ᑟ", num));
		IL_00A1:
		A_0.WriteStartElement(RecordTableEnumerator.b("ぃ㑅ⵇ⑉⡋≍㥏㱑ㅓ\u1a55㩗㙙", num), RecordTableEnumerator.b("ⱃ㉅㱇㩉癋慍罏⅑㝓㹕㵗㝙㵛ⵝ也ൡᑣ\u0365٧ቩūɭᙯᵱٳ᭵\u1977\u0e79\u0f7b偽\uef7f\uf081\ue383ꦅ\uec87\uf889\ued8b轢憐ﲑ\uf393ﮕ\uf497떙꺛꺝邟钡讣얥삧쮩\udeab\udaad", num));
		A_0.WriteElementString(RecordTableEnumerator.b("⡃❅ㅇ╉㥋㩍", num), RecordTableEnumerator.b("ⱃ㉅㱇㩉癋慍罏⅑㝓㹕㵗㝙㵛ⵝ也ൡᑣ\u0365٧ቩūɭᙯᵱٳ᭵\u1977\u0e79\u0f7b偽\uef7f\uf081\ue383ꦅ\uec87\uf889\ued8b轢憐ﲑ\uf393ﮕ\uf497떙꺛꺝邟钡讣얥삧쮩\udeab\udaad", num), string.Empty);
		A_0.WriteStartElement(RecordTableEnumerator.b("⩃㍅╇\u0c49⅋㩍", num), RecordTableEnumerator.b("ⱃ㉅㱇㩉癋慍罏⅑㝓㹕㵗㝙㵛ⵝ也ൡᑣ\u0365٧ቩūɭᙯᵱٳ᭵\u1977\u0e79\u0f7b偽\uef7f\uf081\ue383ꦅ\uec87\uf889\ued8b轢憐ﲑ\uf393ﮕ\uf497떙꺛꺝邟钡讣얥삧쮩\udeab\udaad", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("≃⥅㩇❉ⵋ㩍ፏ㵑こ㍕", num), RecordTableEnumerator.b("\u0343⍅♇⽉㹋⽍㱏", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("㝃⥅㵇㡉⽋⭍ᱏ㭑㩓㵕㵗㹙", num), RecordTableEnumerator.b("瑃", num));
		A_0.WriteEndElement();
		A_0.WriteEndElement();
	}

	// Token: 0x06005508 RID: 21768 RVA: 0x0035DDA8 File Offset: 0x0035CDA8
	private void ᜀ(XmlWriter A_0, IChartWallOrFloor A_1, string A_2, XlsChart A_3)
	{
		int num = 12;
		int num2 = 10;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_2 != null)
				{
					if (true)
					{
					}
					num2 = 9;
					continue;
				}
				goto IL_0075;
			case 1:
				if (A_1 == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 0;
				continue;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A2;
				default:
				{
					if (false)
					{
					}
					XlsChartWallOrFloor xlsChartWallOrFloor;
					if (xlsChartWallOrFloor.Thickness != -1)
					{
						num2 = 6;
						continue;
					}
					goto IL_01D6;
				}
				}
				break;
			case 3:
				goto IL_01D1;
			case 4:
				goto IL_00A2;
			case 5:
				spr\u1CFF.ᜀ(A_0, A_1, A_3, false);
				num2 = 7;
				continue;
			case 6:
			{
				XlsChartWallOrFloor xlsChartWallOrFloor;
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("㙁ⱃ⽅⭇ⅉ≋⭍⍏⅑", num), xlsChartWallOrFloor.Thickness.ToString());
				num2 = 8;
				continue;
			}
			case 7:
				goto IL_00A7;
			case 8:
				goto IL_0174;
			case 9:
				num2 = 11;
				continue;
			case 11:
			{
				if (A_2.Length == 0)
				{
					num2 = 3;
					continue;
				}
				XlsChartWallOrFloor xlsChartWallOrFloor = (XlsChartWallOrFloor)A_1;
				A_0.WriteStartElement(A_2, RecordTableEnumerator.b("⩁ぃ㉅㡇灉捋慍⍏ㅑ㱓㍕㕗㭙⽛灝ཟቡţࡥ\u1067ݩk\u086dὯqᥳ\u1775౷ॹ剻ᅽ\uf27f\ue581ꮃ\ue285慎\ueb89ﮋ\ue78dﺏ\uf591煉歹랗ꢙ겛꺝隟趡잣캥즧\ud8a9\ud8ab", num));
				num2 = 13;
				continue;
			}
			case 12:
				goto IL_005C;
			case 13:
			{
				XlsChartWallOrFloor xlsChartWallOrFloor;
				if (xlsChartWallOrFloor.HasShapeProperties)
				{
					num2 = 5;
					continue;
				}
				goto IL_00A7;
			}
			}
			if (A_0 == null)
			{
				num2 = 12;
				continue;
			}
			num2 = 1;
			continue;
			IL_00A7:
			num2 = 2;
		}
		IL_005C:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕁㙃⽅㱇⽉㹋", num));
		IL_0075:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⽁╃⽅♇ṉⵋ⥍ṏ㍑㥓㍕", num));
		IL_00A2:
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅁㅃ㑅⹇⭉⽋⭍", num));
		IL_0174:
		goto IL_01D6;
		IL_01D1:
		goto IL_0075;
		IL_01D6:
		A_0.WriteEndElement();
	}

	// Token: 0x06005509 RID: 21769 RVA: 0x0035DF94 File Offset: 0x0035CF94
	private void ᜃ(XmlWriter A_0, XlsChart A_1, RelationsCollection A_2)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			for (;;)
			{
				int num3;
				int count;
				int num4;
				switch (num2)
				{
				case 1:
					if (num3 == 0)
					{
						num2 = 19;
						continue;
					}
					goto IL_0246;
				case 2:
					goto IL_036A;
				case 3:
				{
					A_0.WriteStartElement(RecordTableEnumerator.b("⑅⥇㡉ཋ♍ㅏ⁑⁓", num), RecordTableEnumerator.b("⹅㱇㹉㱋瑍罏絑❓㕕し㽙ㅛ㽝\u135f䱡\u0b63ᙥ൧ѩᑫ\u036dᱯᑱ\u1b73ѵᕷ᭹ࡻൽ깿\ued81\uf683\ue185ꞇ\uee89ﺋ\uef8d\ue78fﮑ望\uf195\uf597\uf699뎛겝邟銡銣覥쮧슩춫\udcad쒯", num));
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("⑅⥇㡉ࡋ❍≏", num), RecordTableEnumerator.b("╅❇♉", num));
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("ⅅ㩇╉㥋㹍㥏㱑㍓", num), RecordTableEnumerator.b("╅⑇㽉㽋㩍㕏⁑ㅓ㉕", num));
					XlsChartAxis xlsChartAxis = (XlsChartAxis)A_1.PrimaryCategoryAxis;
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("❅ぇ\u0349⡋", num), xlsChartAxis.AxisId.ToString());
					A_1.SerializedAxisIds.Add(xlsChartAxis.AxisId);
					xlsChartAxis = (XlsChartAxis)A_1.PrimaryValueAxis;
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("❅ぇ\u0349⡋", num), xlsChartAxis.AxisId.ToString());
					A_1.SerializedAxisIds.Add(xlsChartAxis.AxisId);
					A_0.WriteEndElement();
					num2 = 7;
					continue;
				}
				case 4:
					goto IL_0341;
				case 5:
					goto IL_03D2;
				case 6:
					goto IL_03B4;
				case 7:
					goto IL_0266;
				case 8:
					if (count == 0)
					{
						num2 = 13;
						continue;
					}
					goto IL_0266;
				case 9:
				{
					IChartFrameFormat plotArea = A_1.PlotArea;
					spr\u1CFF.ᜀ(A_0, plotArea, A_1, plotArea.IsBorderCornersRound);
					num2 = 2;
					continue;
				}
				case 10:
				{
					Stream stream;
					if (stream == null)
					{
						num2 = 23;
						continue;
					}
					stream.Position = 0L;
					ShapeParser.WriteNodeFromStream(A_0, stream);
					num2 = 6;
					continue;
				}
				case 11:
					if (A_1.HasPlotArea)
					{
						num2 = 9;
						continue;
					}
					goto IL_041E;
				case 12:
					if (!A_1.HasPivotTable)
					{
						num2 = 3;
						continue;
					}
					goto IL_0246;
				case 13:
					num2 = 15;
					continue;
				case 14:
				{
					if (A_1 == null)
					{
						if (true)
						{
						}
						num2 = 21;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("㙅⑇╉㡋ཌྷ≏㝑㕓", num), RecordTableEnumerator.b("⹅㱇㹉㱋瑍罏絑❓㕕し㽙ㅛ㽝\u135f䱡\u0b63ᙥ൧ѩᑫ\u036dᱯᑱ\u1b73ѵᕷ᭹ࡻൽ깿\ued81\uf683\ue185ꞇ\uee89ﺋ\uef8d\ue78fﮑ望\uf195\uf597\uf699뎛겝邟銡銣覥쮧슩춫\udcad쒯", num));
					Stream stream = A_1.InnerPlotArea.LayoutStream;
					goto IL_01F1;
				}
				case 15:
					if (A_1.HasPivotTable)
					{
						num2 = 4;
						continue;
					}
					goto IL_0266;
				case 16:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01F1;
					default:
						if (false)
						{
						}
						goto IL_03D2;
					}
					break;
				case 17:
					goto IL_0098;
				case 18:
					if (num3 == count)
					{
						num2 = 20;
						continue;
					}
					num3 += this.ᜀ(A_0, A_1, num4);
					num4++;
					num2 = 16;
					continue;
				case 19:
					num2 = 12;
					continue;
				case 20:
					num2 = 1;
					continue;
				case 21:
					goto IL_0241;
				case 22:
					goto IL_03B4;
				case 23:
					A_0.WriteElementString(RecordTableEnumerator.b("⩅⥇㍉⍋㭍\u244f", num), RecordTableEnumerator.b("⹅㱇㹉㱋瑍罏絑❓㕕し㽙ㅛ㽝\u135f䱡\u0b63ᙥ൧ѩᑫ\u036dᱯᑱ\u1b73ѵᕷ᭹ࡻൽ깿\ued81\uf683\ue185ꞇ\uee89ﺋ\uef8d\ue78fﮑ望\uf195\uf597\uf699뎛겝邟銡銣覥쮧슩춫\udcad쒯", num), string.Empty);
					num2 = 22;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 17;
					continue;
				}
				num2 = 14;
				continue;
				IL_01F1:
				num2 = 10;
				continue;
				IL_0246:
				num2 = 8;
				continue;
				IL_0266:
				this.ᜁ(A_0, A_1, A_2);
				this.ᜀ(A_0, A_1);
				num2 = 11;
				continue;
				IL_03B4:
				count = A_1.Series.Count;
				num3 = 0;
				num4 = 0;
				num2 = 5;
				continue;
				IL_03D2:
				num2 = 18;
			}
			IL_0098:
			throw new ArgumentNullException(RecordTableEnumerator.b("ㅅ㩇⍉㡋⭍≏", num));
			IL_0241:
			throw new ArgumentNullException(RecordTableEnumerator.b("╅⁇⭉㹋㩍", num));
			IL_0341:
			this.ᜂ(A_0, A_1, A_2);
			return;
			IL_036A:
			IL_041E:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x0600550A RID: 21770 RVA: 0x0035E3C8 File Offset: 0x0035D3C8
	private void ᜂ(XmlWriter A_0, XlsChart A_1, RelationsCollection A_2)
	{
		int num = 6;
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜆ(A_0, A_1);
				string text = A_1.PivotChartType.ToString();
				bool flag = text.Contains(RecordTableEnumerator.b("氻圽┿", num));
				bool flag2 = text.Contains(RecordTableEnumerator.b("砻儽㔿╁ⱃ⡅㵇㹉", num));
				int num2 = 10;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_01BC;
					case 1:
						if (!flag2)
						{
							num2 = 8;
							continue;
						}
						goto IL_01E1;
					case 2:
						num2 = 12;
						continue;
					case 3:
					{
						IChartFrameFormat plotArea = A_1.PlotArea;
						spr\u1CFF.ᜀ(A_0, plotArea, A_1, plotArea.IsBorderCornersRound);
						num2 = 0;
						continue;
					}
					case 4:
						if (flag)
						{
							goto IL_01E1;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0216;
						default:
							if (false)
							{
							}
							num2 = 6;
							continue;
						}
						break;
					case 5:
					{
						XlsChartAxis xlsChartAxis = (XlsChartAxis)A_1.PrimarySerieAxis;
						spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("崻䘽\u093f♁", num), xlsChartAxis.AxisId.ToString());
						num2 = 14;
						continue;
					}
					case 6:
						num2 = 1;
						continue;
					case 7:
						goto IL_01E1;
					case 8:
						this.ᜀ(A_0, A_1, A_2);
						this.ᜀ(A_0, A_1);
						num2 = 7;
						continue;
					case 9:
						if (A_1.HasPlotArea)
						{
							num2 = 3;
							continue;
						}
						goto IL_028F;
					case 10:
						if (!flag)
						{
							num2 = 2;
							continue;
						}
						goto IL_0210;
					case 11:
					{
						XlsChartAxis xlsChartAxis = (XlsChartAxis)A_1.PrimaryCategoryAxis;
						spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("崻䘽\u093f♁", num), xlsChartAxis.AxisId.ToString());
						xlsChartAxis = (XlsChartAxis)A_1.PrimaryValueAxis;
						spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("崻䘽\u093f♁", num), xlsChartAxis.AxisId.ToString());
						num2 = 13;
						continue;
					}
					case 12:
						if (!flag2)
						{
							num2 = 11;
							continue;
						}
						goto IL_0210;
					case 13:
						if (text.Contains(RecordTableEnumerator.b("漻䬽㈿⑁╃╅ⵇ", num)))
						{
							num2 = 5;
							continue;
						}
						goto IL_0210;
					case 14:
						goto IL_0210;
					}
					break;
					IL_01E1:
					num2 = 9;
					continue;
					IL_0216:
					num2 = 4;
					continue;
					IL_0210:
					A_0.WriteEndElement();
					goto IL_0216;
				}
			}
			IL_01BC:
			IL_028F:
			if (true)
			{
			}
			A_0.WriteEndElement();
			return;
		}
	}

	// Token: 0x0600550B RID: 21771 RVA: 0x0035E674 File Offset: 0x0035D674
	private void ᜑ(XmlWriter A_0, XlsChart A_1)
	{
		int num = 14;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_007C;
			case 1:
				goto IL_00C2;
			case 2:
				goto IL_00EE;
			case 4:
			{
				string text;
				if (!text.Contains(RecordTableEnumerator.b("ك❅㩇", num)))
				{
					num2 = 5;
					continue;
				}
				num2 = 1;
				continue;
			}
			case 5:
				num2 = 0;
				continue;
			case 6:
			{
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("♃❅㩇\u0949\u244b⽍≏♑", num), RecordTableEnumerator.b("ⱃ㉅㱇㩉癋慍罏⅑㝓㹕㵗㝙㵛ⵝ也ൡᑣ\u0365٧ቩūɭᙯᵱٳ᭵\u1977\u0e79\u0f7b偽\uef7f\uf081\ue383ꦅ\uec87\uf889\ued8b轢憐ﲑ\uf393ﮕ\uf497떙꺛꺝邟钡讣얥삧쮩\udeab\udaad", num));
				string text = A_1.PivotChartType.ToString();
				num2 = 4;
				continue;
			}
			case 7:
				goto IL_0072;
			}
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00C2;
			default:
				if (false)
				{
				}
				if (A_0 == null)
				{
					num2 = 7;
				}
				else
				{
					num2 = 6;
				}
				break;
			}
		}
		IL_0072:
		throw new ArgumentNullException(RecordTableEnumerator.b("㍃㑅ⅇ㹉⥋㱍", num));
		IL_007C:
		string text2 = RecordTableEnumerator.b("❃⥅⑇", num);
		goto IL_0157;
		IL_00C2:
		text2 = RecordTableEnumerator.b("♃❅㩇", num);
		goto IL_0157;
		IL_00EE:
		throw new ArgumentNullException(RecordTableEnumerator.b("❃⹅⥇㡉㡋", num));
		IL_0157:
		string text3 = text2;
		spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("♃❅㩇\u0e49╋㱍", num), text3);
		this.ᜎ(A_0, A_1);
	}

	// Token: 0x0600550C RID: 21772 RVA: 0x0035E7F8 File Offset: 0x0035D7F8
	private int \u1717(XmlWriter A_0, XlsChart A_1, XlsChartSerie A_2)
	{
		int num = 15;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
			{
				int num2 = 1;
				int num3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (A_1 == null)
						{
							if (true)
							{
							}
							num2 = 2;
							continue;
						}
						A_0.WriteStartElement(RecordTableEnumerator.b("❄♆㭈ࡊ╌⹎⍐❒", num), RecordTableEnumerator.b("ⵄ㍆㵈㭊睌恎繐⁒㙔㽖㱘㙚㱜ⱞ你\u0c62ᕤɦݨ፪l\u036eᝰᱲݴ\u1a76ᡸ\u0f7a\u0e7c兾\uee80\uf182\ue284ꢆ\ued88力\uec8c\uf88e\uf890ﶒ\uf294殺\uf598뒚꾜꾞醠関誤쒦솨쪪\udfac\udbae", num));
						num3 = this.\u1713(A_0, A_1, A_2);
						IChartFormat options = A_2.Format.Options;
						int gapWidth = options.GapWidth;
						spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("≄♆㥈\u1c4a\u244c⭎═㭒", num), gapWidth.ToString());
						int num4 = options.Overlap;
						num2 = 6;
						continue;
					}
					case 2:
						goto IL_0141;
					case 3:
					{
						int num4 = 100;
						num2 = 7;
						continue;
					}
					case 4:
						goto IL_0174;
					case 5:
						goto IL_007C;
					case 6:
					{
						int num4;
						if (num4 == -65436)
						{
							num2 = 3;
							continue;
						}
						goto IL_018A;
					}
					case 7:
						goto IL_018A;
					case 8:
					{
						int num4;
						spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("⩄ㅆⱈ㥊⅌⹎⅐", num), num4.ToString());
						num2 = 4;
						continue;
					}
					case 9:
					{
						int num4;
						if (num4 != 0)
						{
							num2 = 8;
							continue;
						}
						goto IL_01BB;
					}
					}
					if (A_0 == null)
					{
						num2 = 5;
						continue;
					}
					num2 = 0;
					continue;
					IL_018A:
					num2 = 9;
				}
				IL_007C:
				break;
				IL_0141:
				throw new ArgumentNullException(RecordTableEnumerator.b("♄⽆⡈㥊㥌", num));
				IL_0174:
				IL_01BB:
				this.\u1716(A_0, A_1, A_2);
				A_0.WriteEndElement();
				return num3;
			}
			}
			break;
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("㉄㕆⁈㽊⡌㵎", num));
	}

	// Token: 0x0600550D RID: 21773 RVA: 0x0035E9D0 File Offset: 0x0035D9D0
	private void \u1716(XmlWriter A_0, XlsChart A_1, XlsChartSerie A_2)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			int num2 = 7;
			for (;;)
			{
				IChartValueAxis chartValueAxis;
				IChartCategoryAxis chartCategoryAxis;
				XlsChartAxis xlsChartAxis;
				switch (num2)
				{
				case 0:
					if (A_1 == null)
					{
						num2 = 10;
						continue;
					}
					num2 = 15;
					continue;
				case 1:
					num2 = 6;
					continue;
				case 2:
					chartValueAxis = A_1.PrimaryValueAxis;
					goto IL_00DB;
				case 3:
					goto IL_02BE;
				case 4:
					if (A_1.IsSeriesAxisAvail)
					{
						num2 = 16;
						continue;
					}
					return;
				case 5:
					num2 = 13;
					continue;
				case 6:
					chartValueAxis = A_1.SecondaryValueAxis;
					goto IL_00DB;
				case 8:
					goto IL_0084;
				case 9:
				{
					bool usePrimaryAxis;
					if (!usePrimaryAxis)
					{
						num2 = 5;
						continue;
					}
					goto IL_026A;
				}
				case 10:
					goto IL_0170;
				case 11:
				{
					bool usePrimaryAxis;
					if (!usePrimaryAxis)
					{
						num2 = 1;
						continue;
					}
					num2 = 2;
					continue;
				}
				case 12:
					goto IL_01C4;
				case 13:
					chartCategoryAxis = A_1.SecondaryCategoryAxis;
					goto IL_029A;
				case 14:
					if (true)
					{
					}
					chartCategoryAxis = A_1.PrimaryCategoryAxis;
					goto IL_029A;
				case 15:
				{
					if (A_2 == null)
					{
						num2 = 18;
						continue;
					}
					bool usePrimaryAxis = A_2.UsePrimaryAxis;
					num2 = 9;
					continue;
				}
				case 16:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_026A;
					default:
						if (false)
						{
						}
						xlsChartAxis = (XlsChartAxis)A_1.PrimarySerieAxis;
						spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("堸䌺琼嬾", num), xlsChartAxis.AxisId.ToString());
						num2 = 12;
						continue;
					}
					break;
				case 17:
					if (xlsChartAxis == null)
					{
						num2 = 3;
						continue;
					}
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("堸䌺琼嬾", num), xlsChartAxis.AxisId.ToString());
					A_1.SerializedAxisIds.Add(xlsChartAxis.AxisId);
					num2 = 11;
					continue;
				case 18:
					goto IL_01E7;
				}
				if (A_0 == null)
				{
					num2 = 8;
					continue;
				}
				num2 = 0;
				continue;
				IL_00DB:
				xlsChartAxis = (XlsChartAxis)chartValueAxis;
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("堸䌺琼嬾", num), xlsChartAxis.AxisId.ToString());
				A_1.SerializedAxisIds.Add(xlsChartAxis.AxisId);
				num2 = 4;
				continue;
				IL_026A:
				num2 = 14;
				continue;
				IL_029A:
				xlsChartAxis = (XlsChartAxis)chartCategoryAxis;
				num2 = 17;
			}
			IL_0084:
			throw new ArgumentNullException(RecordTableEnumerator.b("丸䤺吼䬾⑀ㅂ", num));
			IL_0170:
			throw new ArgumentNullException(RecordTableEnumerator.b("娸区尼䴾㕀", num));
			IL_01C4:
			return;
			IL_01E7:
			throw new ArgumentNullException(RecordTableEnumerator.b("弸刺似䰾㕀၂⁄㕆⁈⹊㹌", num));
			IL_02BE:
			throw new ArgumentNullException(RecordTableEnumerator.b("堸䌺吼䰾", num));
		}
		}
	}

	// Token: 0x0600550E RID: 21774 RVA: 0x0035ECC0 File Offset: 0x0035DCC0
	private void ᜐ(XmlWriter A_0, XlsChart A_1)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			int num2 = 4;
			for (;;)
			{
				ExcelChartType pivotChartType;
				BaseFormatType baseFormatType;
				TopFormatType topFormatType;
				string text2;
				switch (num2)
				{
				case 0:
					goto IL_017D;
				case 1:
					switch (pivotChartType)
					{
					case ExcelChartType.CylinderClustered:
					case ExcelChartType.CylinderStacked:
					case ExcelChartType.Cylinder100PercentStacked:
					case ExcelChartType.CylinderBarClustered:
					case ExcelChartType.CylinderBarStacked:
					case ExcelChartType.CylinderBar100PercentStacked:
					case ExcelChartType.Cylinder3DClustered:
						baseFormatType = BaseFormatType.Circle;
						topFormatType = TopFormatType.Straight;
						num2 = 12;
						continue;
					case ExcelChartType.ConeClustered:
					case ExcelChartType.ConeStacked:
					case ExcelChartType.Cone100PercentStacked:
					case ExcelChartType.ConeBarClustered:
					case ExcelChartType.ConeBarStacked:
					case ExcelChartType.ConeBar100PercentStacked:
					case ExcelChartType.Cone3DClustered:
						baseFormatType = BaseFormatType.Circle;
						topFormatType = TopFormatType.Sharp;
						num2 = 13;
						continue;
					case ExcelChartType.PyramidClustered:
					case ExcelChartType.PyramidStacked:
					case ExcelChartType.Pyramid100PercentStacked:
					case ExcelChartType.PyramidBarClustered:
					case ExcelChartType.PyramidBarStacked:
					case ExcelChartType.PyramidBar100PercentStacked:
					case ExcelChartType.Pyramid3DClustered:
						baseFormatType = BaseFormatType.Rectangle;
						topFormatType = TopFormatType.Sharp;
						num2 = 10;
						continue;
					default:
						num2 = 5;
						continue;
					}
					break;
				case 2:
				{
					IL_016B:
					if (A_1 == null)
					{
						num2 = 0;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("♃❅㩇祉ࡋ\u0d4d㡏㍑♓≕", num), RecordTableEnumerator.b("ⱃ㉅㱇㩉癋慍罏⅑㝓㹕㵗㝙㵛ⵝ也ൡᑣ\u0365٧ቩūɭᙯᵱٳ᭵\u1977\u0e79\u0f7b偽\uef7f\uf081\ue383ꦅ\uec87\uf889\ued8b轢憐ﲑ\uf393ﮕ\uf497떙꺛꺝邟钡讣얥삧쮩\udeab\udaad", num));
					string text = A_1.PivotChartType.ToString();
					num2 = 7;
					continue;
				}
				case 3:
					goto IL_0094;
				case 5:
					num2 = 14;
					continue;
				case 6:
					text2 = RecordTableEnumerator.b("♃❅㩇", num);
					goto IL_0292;
				case 7:
				{
					string text;
					if (!text.Contains(RecordTableEnumerator.b("ك❅㩇", num)))
					{
						num2 = 17;
						continue;
					}
					num2 = 6;
					continue;
				}
				case 8:
					goto IL_02E3;
				case 9:
				{
					string text;
					if (text.Contains(RecordTableEnumerator.b("ᑃ㽅㩇⭉⅋❍㑏", num)))
					{
						num2 = 8;
						continue;
					}
					return;
				}
				case 10:
					goto IL_0193;
				case 11:
				{
					string text;
					if (!text.Contains(RecordTableEnumerator.b("\u0743⥅♇⽉", num)))
					{
						num2 = 18;
						continue;
					}
					goto IL_02E3;
				}
				case 12:
					goto IL_0193;
				case 13:
					goto IL_0193;
				case 14:
					goto IL_018E;
				case 15:
					text2 = RecordTableEnumerator.b("❃⥅⑇", num);
					goto IL_0292;
				case 16:
					return;
				case 17:
					num2 = 15;
					continue;
				case 18:
					num2 = 20;
					continue;
				case 19:
					num2 = 9;
					continue;
				case 20:
				{
					string text;
					if (!text.Contains(RecordTableEnumerator.b("\u0743㽅⑇⍉≋⩍㕏⁑", num)))
					{
						num2 = 19;
						continue;
					}
					goto IL_02E3;
				}
				}
				if (true)
				{
				}
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 2;
				continue;
				IL_0193:
				this.ᜀ(A_0, baseFormatType, topFormatType);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_016B;
				default:
					if (false)
					{
					}
					num2 = 16;
					continue;
				}
				IL_0292:
				string text3 = text2;
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("♃❅㩇\u0e49╋㱍", num), text3);
				this.ᜎ(A_0, A_1);
				num2 = 11;
				continue;
				IL_02E3:
				pivotChartType = A_1.PivotChartType;
				num2 = 1;
			}
			IL_0094:
			throw new ArgumentNullException(RecordTableEnumerator.b("㍃㑅ⅇ㹉⥋㱍", num));
			IL_017D:
			throw new ArgumentNullException(RecordTableEnumerator.b("❃⹅⥇㡉㡋", num));
			IL_018E:
			throw new ArgumentException(RecordTableEnumerator.b("ぃ㽅㡇⽉", num));
		}
		}
	}

	// Token: 0x0600550F RID: 21775 RVA: 0x0035F034 File Offset: 0x0035E034
	private int \u1715(XmlWriter A_0, XlsChart A_1, XlsChartSerie A_2)
	{
		int num = 4;
		int num2 = 1;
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
				switch (num2)
				{
				case 0:
					goto IL_005A;
				case 2:
					goto IL_008B;
				case 3:
					if (A_1 == null)
					{
						if (true)
						{
						}
						num2 = 2;
						continue;
					}
					goto IL_00A1;
				}
				break;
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
		IL_005A:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴹主圽㐿❁㙃", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("夹吻弽㈿㙁", num));
		IL_00A1:
		A_0.WriteStartElement(RecordTableEnumerator.b("堹崻䰽猿ف\u0743⹅⥇㡉㡋", num), RecordTableEnumerator.b("刹䠻䨽〿硁歃楅㭇⥉\u244b⭍㵏㍑❓硕㝗⩙㥛そᡟཡࡣeݧᡩū\u0f6dѯű婳\u1975\u0a77ᵹ卻\u1a7d\uf27f\ue381\uf383\uef85\ue687\ued89\ue18b\ue28d뾏ꂑ꒓ꚕ꺗떙ﾛ\uf69d솟킡킣", num));
		int num3 = this.\u1713(A_0, A_1, A_2);
		IChartFormat options = A_2.Format.Options;
		int gapWidth = options.GapWidth;
		spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("崹崻丽\u173f⭁⁃㉅⁇", num), gapWidth.ToString());
		this.ᜏ(A_0, A_1);
		this.\u1714(A_0, A_1, A_2);
		this.\u1716(A_0, A_1, A_2);
		A_0.WriteEndElement();
		return num3;
	}

	// Token: 0x06005510 RID: 21776 RVA: 0x0035F160 File Offset: 0x0035E160
	private void ᜏ(XmlWriter A_0, XlsChart A_1)
	{
		int num = 5;
		int num2 = 0;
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
				switch (num2)
				{
				case 1:
					if (A_1 == null)
					{
						num2 = 3;
						continue;
					}
					goto IL_0099;
				case 2:
					goto IL_005A;
				case 3:
					goto IL_0083;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 2;
			}
			else
			{
				num2 = 1;
			}
		}
		IL_005A:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰺似嘾㕀♂㝄", num));
		IL_0083:
		throw new ArgumentNullException(RecordTableEnumerator.b("堺唼帾㍀㝂", num));
		IL_0099:
		if (true)
		{
		}
		spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("尺尼伾Հ♂㕄㍆ⅈ", num), A_1.GapDepth.ToString());
	}

	// Token: 0x06005511 RID: 21777 RVA: 0x0035F230 File Offset: 0x0035E230
	private void ᜀ(XmlWriter A_0, BaseFormatType A_1, TopFormatType A_2)
	{
		int num = 5;
		int num2 = 17;
		string text4;
		for (;;)
		{
			string text;
			string text2;
			string text3;
			switch (num2)
			{
			case 0:
				num2 = 1;
				continue;
			case 1:
				text = RecordTableEnumerator.b("䬺䐼䴾\u2040⹂ⱄ⍆ᵈ⑊L⹎⥐", num);
				goto IL_01D0;
			case 2:
				switch (A_2)
				{
				case TopFormatType.Straight:
					num2 = 11;
					continue;
				case TopFormatType.Sharp:
					num2 = 19;
					continue;
				case TopFormatType.Trunc:
					num2 = 15;
					continue;
				default:
					num2 = 16;
					continue;
				}
				break;
			case 3:
				goto IL_01DC;
			case 4:
				text2 = RecordTableEnumerator.b("堺䐼匾⡀ⵂ⅄≆㭈", num);
				goto IL_01F9;
			case 5:
				text = RecordTableEnumerator.b("堺刼儾⑀ᝂ⩄\u0a46⡈㍊", num);
				goto IL_01D0;
			case 6:
				goto IL_0077;
			case 7:
				IL_018A:
				text3 = RecordTableEnumerator.b("䬺䐼䴾\u2040⹂ⱄ⍆", num);
				goto IL_00ED;
			case 8:
				num2 = 7;
				continue;
			case 9:
				goto IL_0229;
			case 10:
				text2 = RecordTableEnumerator.b("夺刼䜾", num);
				goto IL_01F9;
			case 11:
				if (A_1 != BaseFormatType.Circle)
				{
					num2 = 13;
					continue;
				}
				num2 = 4;
				continue;
			case 12:
				goto IL_0127;
			case 13:
				num2 = 10;
				continue;
			case 14:
				text3 = RecordTableEnumerator.b("堺刼儾⑀", num);
				goto IL_00ED;
			case 15:
				if (A_1 != BaseFormatType.Circle)
				{
					num2 = 0;
					continue;
				}
				num2 = 5;
				continue;
			case 16:
				num2 = 12;
				continue;
			case 18:
				goto IL_00F9;
			case 19:
				if (A_1 != BaseFormatType.Circle)
				{
					num2 = 8;
					continue;
				}
				num2 = 14;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 6;
				continue;
			}
			text4 = null;
			num2 = 2;
			continue;
			IL_00ED:
			text4 = text3;
			num2 = 18;
			continue;
			IL_01F9:
			text4 = text2;
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_018A;
			default:
				if (false)
				{
				}
				num2 = 9;
				continue;
			}
			IL_01D0:
			text4 = text;
			num2 = 3;
		}
		IL_0077:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰺似嘾㕀♂㝄", num));
		IL_00F9:
		IL_0127:
		IL_01DC:
		IL_0229:
		spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("䠺唼帾ㅀ♂", num), text4);
	}

	// Token: 0x06005512 RID: 21778 RVA: 0x0035F480 File Offset: 0x0035E480
	private void \u1714(XmlWriter A_0, XlsChart A_1, XlsChartSerie A_2)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2 = 10;
			string text4;
			for (;;)
			{
				string text;
				string text2;
				string text3;
				switch (num2)
				{
				case 0:
					goto IL_0213;
				case 1:
					text = RecordTableEnumerator.b("丽㤿ぁ╃⭅ⅇ⹉", num);
					goto IL_0287;
				case 2:
				{
					if (true)
					{
					}
					TopFormatType topFormatType;
					switch (topFormatType)
					{
					case TopFormatType.Straight:
						num2 = 13;
						continue;
					case TopFormatType.Sharp:
						num2 = 9;
						continue;
					case TopFormatType.Trunc:
						num2 = 18;
						continue;
					default:
						num2 = 17;
						continue;
					}
					break;
				}
				case 3:
					goto IL_0090;
				case 4:
					text2 = RecordTableEnumerator.b("崽㤿⹁ⵃ⡅ⱇ⽉㹋", num);
					goto IL_0206;
				case 5:
					goto IL_01E0;
				case 6:
					text2 = RecordTableEnumerator.b("尽⼿㩁", num);
					goto IL_0206;
				case 7:
					num2 = 6;
					continue;
				case 8:
					goto IL_0178;
				case 9:
				{
					BaseFormatType barType;
					if (barType != BaseFormatType.Circle)
					{
						num2 = 11;
						continue;
					}
					num2 = 21;
					continue;
				}
				case 11:
					num2 = 1;
					continue;
				case 12:
					goto IL_0166;
				case 13:
				{
					BaseFormatType barType;
					if (barType != BaseFormatType.Circle)
					{
						num2 = 7;
						continue;
					}
					num2 = 4;
					continue;
				}
				case 14:
					goto IL_0294;
				case 15:
					text3 = RecordTableEnumerator.b("崽⼿ⱁ⅃ቅ❇\u0749ⵋ㙍", num);
					goto IL_016B;
				case 16:
				{
					if (A_1 == null)
					{
						num2 = 12;
						continue;
					}
					XlsChartSerieDataFormat xlsChartSerieDataFormat = A_2.Format as XlsChartSerieDataFormat;
					TopFormatType barTopType = xlsChartSerieDataFormat.BarTopType;
					BaseFormatType barType = xlsChartSerieDataFormat.BarType;
					text4 = null;
					TopFormatType topFormatType = barTopType;
					num2 = 2;
					continue;
				}
				case 17:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02B5;
					default:
						if (false)
						{
						}
						num2 = 5;
						continue;
					}
					break;
				case 18:
				{
					BaseFormatType barType;
					if (barType != BaseFormatType.Circle)
					{
						num2 = 20;
						continue;
					}
					num2 = 15;
					continue;
				}
				case 19:
					text3 = RecordTableEnumerator.b("丽㤿ぁ╃⭅ⅇ⹉ᡋ⅍ᵏ㍑ⱓ", num);
					goto IL_016B;
				case 20:
					num2 = 19;
					continue;
				case 21:
					text = RecordTableEnumerator.b("崽⼿ⱁ⅃", num);
					goto IL_0287;
				}
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 16;
				continue;
				IL_016B:
				text4 = text3;
				num2 = 8;
				continue;
				IL_0206:
				text4 = text2;
				num2 = 0;
				continue;
				IL_0287:
				text4 = text;
				num2 = 14;
			}
			IL_0090:
			throw new ArgumentNullException(RecordTableEnumerator.b("䤽㈿⭁ぃ⍅㩇", num));
			IL_0166:
			throw new ArgumentNullException(RecordTableEnumerator.b("崽⠿⍁㙃㉅", num));
			IL_0178:
			IL_01E0:
			IL_0213:
			IL_0294:
			IL_02B5:
			spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("䴽⠿⍁㑃⍅", num), text4);
			return;
		}
		}
	}

	// Token: 0x06005513 RID: 21779 RVA: 0x0035F758 File Offset: 0x0035E758
	private int \u1713(XmlWriter A_0, XlsChart A_1, XlsChartSerie A_2)
	{
		int num = 2;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 5;
				continue;
			case 1:
			{
				string text;
				if (!text.Contains(RecordTableEnumerator.b("稷嬹主", num)))
				{
					num2 = 0;
					continue;
				}
				num2 = 7;
				continue;
			}
			case 3:
				goto IL_0044;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A4;
				default:
				{
					if (false)
					{
					}
					if (A_1 == null)
					{
						num2 = 6;
						continue;
					}
					string text = A_2.SerieType.ToString();
					num2 = 1;
					continue;
				}
				}
				break;
			case 5:
				goto IL_004E;
			case 6:
				goto IL_00D9;
			case 7:
				goto IL_0091;
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			IL_00A4:
			num2 = 4;
		}
		IL_0044:
		throw new ArgumentNullException(RecordTableEnumerator.b("伷䠹唻䨽┿ぁ", num));
		IL_004E:
		string text2 = RecordTableEnumerator.b("嬷唹倻", num);
		goto IL_0135;
		IL_0091:
		text2 = RecordTableEnumerator.b("娷嬹主", num);
		goto IL_0135;
		IL_00D9:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("嬷刹崻䰽㐿", num));
		IL_0135:
		string text3 = text2;
		spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("娷嬹主稽⤿ぁ", num), text3);
		this.ᜎ(A_0, A_2);
		this.ᜌ(A_0, A_2);
		return this.ᜀ(A_0, A_1, A_2, new spr\u2541.ᜀ(this.ᜋ));
	}

	// Token: 0x06005514 RID: 21780 RVA: 0x0035F8D8 File Offset: 0x0035E8D8
	private int ᜀ(XmlWriter A_0, XlsChart A_1, XlsChartSerie A_2, spr\u2541.ᜀ A_3)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			for (;;)
			{
				IList<IChartSerie> list;
				int num3;
				int num4;
				int count;
				IList<IChartSerie> list3;
				IChartSeries chartSeries;
				switch (num2)
				{
				case 0:
					if (A_1 == null)
					{
						num2 = 6;
						continue;
					}
					goto IL_0089;
				case 1:
					goto IL_009E;
				case 2:
					if (A_2 == null)
					{
						num2 = 1;
						continue;
					}
					num2 = 15;
					continue;
				case 3:
					list = A_1.Series;
					goto IL_0224;
				case 4:
				{
					XlsChartSerie xlsChartSerie;
					A_3(A_0, xlsChartSerie);
					num3++;
					num2 = 18;
					continue;
				}
				case 6:
					goto IL_0173;
				case 7:
					goto IL_0084;
				case 8:
				{
					IList<IChartSerie> list2;
					if (list2.Count != A_1.Series.Count)
					{
						num2 = 9;
						continue;
					}
					num2 = 10;
					continue;
				}
				case 9:
					num2 = 3;
					continue;
				case 10:
				{
					IList<IChartSerie> list2;
					list = list2;
					goto IL_0224;
				}
				case 11:
					goto IL_0283;
				case 12:
				{
					if (num4 >= count)
					{
						num2 = 16;
						continue;
					}
					XlsChartSerie xlsChartSerie = (XlsChartSerie)list3[num4];
					num2 = 17;
					continue;
				}
				case 13:
					goto IL_010F;
				case 14:
					goto IL_0283;
				case 15:
				{
					if (A_3 == null)
					{
						num2 = 13;
						continue;
					}
					int chartGroup = A_2.ChartGroup;
					IList<IChartSerie> list2 = A_1.Series.AdditionOrder;
					chartSeries = A_1.Series;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0089;
					default:
						if (false)
						{
						}
						num2 = 8;
						continue;
					}
					break;
				}
				case 16:
					return num3;
				case 17:
				{
					XlsChartSerie xlsChartSerie;
					int chartGroup;
					if (xlsChartSerie.ChartGroup == chartGroup)
					{
						num2 = 4;
						continue;
					}
					goto IL_00A3;
				}
				case 18:
					goto IL_00A3;
				}
				if (A_0 == null)
				{
					num2 = 7;
					continue;
				}
				num2 = 0;
				continue;
				IL_0089:
				num2 = 2;
				continue;
				IL_00A3:
				num4++;
				num2 = 11;
				continue;
				IL_0224:
				list3 = list;
				int num5 = this.ᜀ(A_2, list3, chartSeries);
				A_2 = list3[num5] as XlsChartSerie;
				A_3(A_0, A_2);
				num3 = 1;
				num4 = num5 + 1;
				count = list3.Count;
				if (true)
				{
				}
				num2 = 14;
				continue;
				IL_0283:
				num2 = 12;
			}
			IL_0084:
			throw new ArgumentNullException(RecordTableEnumerator.b("䰺似嘾㕀♂㝄", num));
			IL_009E:
			throw new ArgumentNullException(RecordTableEnumerator.b("崺吼䴾㉀㝂ᙄ≆㭈≊⡌㱎", num));
			IL_010F:
			throw new ArgumentNullException(RecordTableEnumerator.b("䠺堼䴾⡀≂⥄⹆㍈⩊㥌⁎⍐", num));
			IL_0173:
			throw new ArgumentNullException(RecordTableEnumerator.b("堺唼帾㍀㝂", num));
		}
		}
	}

	// Token: 0x06005515 RID: 21781 RVA: 0x0035FB90 File Offset: 0x0035EB90
	private int ᜀ(XlsChartSerie A_0, IList<IChartSerie> A_1, IChartSeries A_2)
	{
		int num;
		for (;;)
		{
			num = -1;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					if (true)
					{
					}
					if (A_2 == A_1)
					{
						num2 = 7;
						continue;
					}
					int num3 = 0;
					int count = A_1.Count;
					num2 = 5;
					continue;
				}
				case 1:
				{
					int num3;
					int count;
					if (num3 >= count)
					{
						num2 = 2;
						continue;
					}
					num2 = 4;
					continue;
				}
				case 2:
					return num;
				case 3:
				{
					int num3;
					num = num3;
					num2 = 6;
					continue;
				}
				case 4:
				{
					int num3;
					if ((A_1[num3] as XlsChartSerie).ChartGroup == A_0.ChartGroup)
					{
						num2 = 3;
						continue;
					}
					num3++;
					num2 = 8;
					continue;
				}
				case 5:
					goto IL_00BF;
				case 6:
					return num;
				case 7:
					num = A_0.Index;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return num;
					default:
						if (false)
						{
						}
						num2 = 9;
						continue;
					}
					break;
				case 8:
					goto IL_00BF;
				case 9:
					return num;
				}
				break;
				IL_00BF:
				num2 = 1;
			}
		}
		return num;
	}

	// Token: 0x06005516 RID: 21782 RVA: 0x0035FCA8 File Offset: 0x0035ECA8
	private void ᜎ(XmlWriter A_0, XlsChartSerie A_1)
	{
		int num = 15;
		int num2 = 6;
		string text;
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				goto IL_0100;
			case 1:
				text = RecordTableEnumerator.b("㙄㍆⡈⡊♌⩎㕐", num);
				num2 = 0;
				continue;
			case 2:
				goto IL_0064;
			case 3:
				goto IL_01B6;
			case 4:
			{
				ExcelChartType serieType;
				if (!XlsChart.ᜃ(serieType))
				{
					text = RecordTableEnumerator.b("㙄㍆⡈╊⥌⹎⍐㝒", num);
					num2 = 12;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_019C;
				default:
					if (false)
					{
					}
					num2 = 1;
					continue;
				}
				break;
			}
			case 5:
			{
				if (A_1 == null)
				{
					num2 = 7;
					continue;
				}
				ExcelChartType serieType = A_1.SerieType;
				num2 = 10;
				continue;
			}
			case 7:
				goto IL_00E1;
			case 8:
				goto IL_019C;
			case 9:
				goto IL_0133;
			case 10:
			{
				ExcelChartType serieType;
				if (XlsChart.ᜅ(serieType))
				{
					num2 = 8;
					continue;
				}
				num2 = 13;
				continue;
			}
			case 11:
				text = RecordTableEnumerator.b("㕄≆㭈⡊⡌ⅎ═R⅔㙖㩘ず㡜㭞", num);
				num2 = 9;
				continue;
			case 12:
				goto IL_0152;
			case 13:
			{
				ExcelChartType serieType;
				if (XlsChart.ᜄ(serieType))
				{
					num2 = 11;
					continue;
				}
				num2 = 4;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			num2 = 5;
			continue;
			IL_019C:
			text = RecordTableEnumerator.b("♄⭆㱈㡊㥌⩎⍐㙒ㅔ", num);
			num2 = 3;
		}
		IL_0064:
		throw new ArgumentNullException(RecordTableEnumerator.b("㉄㕆⁈㽊⡌㵎", num));
		IL_00E1:
		throw new ArgumentNullException(RecordTableEnumerator.b("⍄⹆㭈㡊㥌ᱎ㑐⅒㱔㉖⩘", num));
		IL_0100:
		IL_0133:
		IL_0152:
		IL_01B6:
		spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("≄㕆♈㹊㵌♎㽐㑒", num), text);
	}

	// Token: 0x06005517 RID: 21783 RVA: 0x0035FE84 File Offset: 0x0035EE84
	private void ᜎ(XmlWriter A_0, XlsChart A_1)
	{
		int num = 1;
		int num2 = 11;
		string text;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_019C;
			case 1:
				text = RecordTableEnumerator.b("䜶尸䤺帼娾⽀㝂ᙄ㍆⡈⡊♌⩎㕐", num);
				if (true)
				{
				}
				num2 = 9;
				continue;
			case 2:
			{
				ExcelChartType pivotChartType;
				if (XlsChart.ᜄ(pivotChartType))
				{
					num2 = 1;
					continue;
				}
				num2 = 3;
				continue;
			}
			case 3:
			{
				ExcelChartType pivotChartType;
				if (!XlsChart.ᜃ(pivotChartType))
				{
					text = RecordTableEnumerator.b("䐶䴸娺匼嬾\u2040ㅂ⅄", num);
					num2 = 12;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_019C;
				default:
					if (false)
					{
					}
					num2 = 8;
					continue;
				}
				break;
			}
			case 4:
			{
				ExcelChartType pivotChartType;
				if (XlsChart.ᜅ(pivotChartType))
				{
					num2 = 0;
					continue;
				}
				num2 = 2;
				continue;
			}
			case 5:
			{
				if (A_1 == null)
				{
					num2 = 10;
					continue;
				}
				ExcelChartType pivotChartType = A_1.PivotChartType;
				num2 = 4;
				continue;
			}
			case 6:
				goto IL_005C;
			case 7:
				goto IL_00F8;
			case 8:
				text = RecordTableEnumerator.b("䐶䴸娺帼吾⑀❂", num);
				num2 = 7;
				continue;
			case 9:
				goto IL_0133;
			case 10:
				goto IL_00D9;
			case 12:
				goto IL_0152;
			case 13:
				goto IL_01B6;
			}
			if (A_0 == null)
			{
				num2 = 6;
				continue;
			}
			num2 = 5;
			continue;
			IL_019C:
			text = RecordTableEnumerator.b("吶唸为丼䬾⑀ㅂ⁄⍆", num);
			num2 = 13;
		}
		IL_005C:
		throw new ArgumentNullException(RecordTableEnumerator.b("䀶䬸刺䤼娾㍀", num));
		IL_00D9:
		throw new ArgumentNullException(RecordTableEnumerator.b("儶倸䤺丼䬾ቀ♂㝄⹆ⱈ㡊", num));
		IL_00F8:
		IL_0133:
		IL_0152:
		IL_01B6:
		spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("倶䬸吺䠼伾⡀ⵂ≄", num), text);
	}

	// Token: 0x06005518 RID: 21784 RVA: 0x00360060 File Offset: 0x0035F060
	private void ᜍ(XmlWriter A_0, XlsChart A_1)
	{
		int num = 12;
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
					num2 = 0;
					continue;
				}
				goto IL_00A1;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_008D;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					break;
				}
				break;
			case 3:
				goto IL_0062;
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
		IL_0062:
		goto IL_008D;
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("⅁ⱃ❅㩇㹉", num));
		IL_008D:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕁㙃⽅㱇⽉㹋", num));
		IL_00A1:
		A_0.WriteStartElement(RecordTableEnumerator.b("⍁㙃⍅⥇祉ࡋ\u0d4d㡏㍑♓≕", num), RecordTableEnumerator.b("⩁ぃ㉅㡇灉捋慍⍏ㅑ㱓㍕㕗㭙⽛灝ཟቡţࡥ\u1067ݩk\u086dὯqᥳ\u1775౷ॹ剻ᅽ\uf27f\ue581ꮃ\ue285慎\ueb89ﮋ\ue78dﺏ\uf591煉歹랗ꢙ겛꺝隟趡잣캥즧\ud8a9\ud8ab", num));
		this.ᜎ(A_0, A_1);
	}

	// Token: 0x06005519 RID: 21785 RVA: 0x00360138 File Offset: 0x0035F138
	private int \u1712(XmlWriter A_0, XlsChart A_1, XlsChartSerie A_2)
	{
		int num = 18;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				goto IL_00A1;
			case 1:
				goto IL_0062;
			case 2:
				goto IL_008B;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_008D;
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
				if (true)
				{
				}
				num2 = 1;
			}
			else
			{
				num2 = 0;
			}
		}
		IL_0062:
		goto IL_008D;
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("⭇≉ⵋ㱍\u244f", num));
		IL_008D:
		throw new ArgumentNullException(RecordTableEnumerator.b("㽇㡉╋㩍㕏⁑", num));
		IL_00A1:
		A_0.WriteStartElement(RecordTableEnumerator.b("⥇㡉⥋⽍捏ᙑ\u1753㹕㥗⡙⡛", num), RecordTableEnumerator.b("⁇㹉㡋㹍橏絑筓╕㭗㉙㥛㍝şᅡ䩣॥ᡧཀྵɫ᙭ᵯṱታ\u1975\u0a77\u1779ᵻ\u0a7d\uf37f겁\ueb83\uf485\uef87ꖉ\ue88bﲍ\uf18f\ue591ﶓ\uf895ﾗ\uf799\uf09b놝銟銡钣邥螧즩쒫쾭슯욱", num));
		int num3 = this.ᜐ(A_0, A_1, A_2);
		this.\u1716(A_0, A_1, A_2);
		A_0.WriteEndElement();
		return num3;
	}

	// Token: 0x0600551A RID: 21786 RVA: 0x00360224 File Offset: 0x0035F224
	private void ᜌ(XmlWriter A_0, XlsChart A_1)
	{
		int num = 9;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0050;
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
					break;
				}
				break;
			case 2:
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				goto IL_00A1;
			case 3:
				goto IL_008B;
			}
			if (A_0 == null)
			{
				num2 = 0;
			}
			else
			{
				num2 = 2;
			}
		}
		IL_0050:
		if (true)
		{
		}
		goto IL_008D;
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("尾⥀≂㝄㍆", num));
		IL_008D:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠾㍀⩂ㅄ≆㭈", num));
		IL_00A1:
		A_0.WriteStartElement(RecordTableEnumerator.b("帾㍀♂⑄цⅈ⩊㽌㭎", num), RecordTableEnumerator.b("圾㕀㝂㕄絆晈摊㹌ⱎ㥐㙒㡔㙖⩘畚㉜⽞Ѡ\u0d62ᵤ੦ը൪ɬᵮᱰቲŴѶ坸ᑺ\u0f7c\u187e꺀\ue782\uf784\ue686ﺈ\ue28a\ue38c\ue88eﲐﾒ몔ꖖꦘꮚꮜ낞슠쮢쒤햦\udda8", num));
		this.ᜎ(A_0, A_1);
	}

	// Token: 0x0600551B RID: 21787 RVA: 0x003602FC File Offset: 0x0035F2FC
	private int ᜑ(XmlWriter A_0, XlsChart A_1, XlsChartSerie A_2)
	{
		int num = 0;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0062;
			case 1:
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				goto IL_00A1;
			case 2:
				goto IL_008B;
			case 3:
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
					break;
				}
				break;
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
		IL_0062:
		goto IL_008D;
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("唵倷嬹主䨽", num));
		IL_008D:
		throw new ArgumentNullException(RecordTableEnumerator.b("䄵䨷匹䠻嬽㈿", num));
		IL_00A1:
		A_0.WriteStartElement(RecordTableEnumerator.b("圵䨷弹崻紽⠿⍁㙃㉅", num), RecordTableEnumerator.b("帵䰷丹䰻н漿流㝃╅⁇⽉⅋⽍⍏籑㭓♕㵗㑙\u245b㍝\u0c5fѡ\u0b63ᑥէ୩ᡫᵭ幯ᵱٳᅵ坷ṹ\u0e7bώ\uf77f\ueb81\uea83\ue185\ue587\ue689ꎋ벍ꂏꊑꊓ릕ﮗ\uf299ﶛ\uec9d풟", num));
		int num3 = this.ᜐ(A_0, A_1, A_2);
		this.\u1716(A_0, A_1, A_2);
		A_0.WriteEndElement();
		return num3;
	}

	// Token: 0x0600551C RID: 21788 RVA: 0x003603E8 File Offset: 0x0035F3E8
	private int ᜐ(XmlWriter A_0, XlsChart A_1, XlsChartSerie A_2)
	{
		int num = 18;
		int num2 = 1;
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
					if (false)
					{
					}
					break;
				}
				break;
			case 2:
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				goto IL_00A1;
			case 3:
				goto IL_0062;
			}
			if (A_0 == null)
			{
				if (true)
				{
				}
				num2 = 3;
			}
			else
			{
				num2 = 2;
			}
		}
		IL_0062:
		goto IL_008D;
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("⭇≉ⵋ㱍\u244f", num));
		IL_008D:
		throw new ArgumentNullException(RecordTableEnumerator.b("㽇㡉╋㩍㕏⁑", num));
		IL_00A1:
		this.ᜎ(A_0, A_2);
		this.ᜌ(A_0, A_2);
		return this.ᜀ(A_0, A_1, A_2, new spr\u2541.ᜀ(this.ᜄ));
	}

	// Token: 0x0600551D RID: 21789 RVA: 0x003604C0 File Offset: 0x0035F4C0
	private int ᜏ(XmlWriter A_0, XlsChart A_1, XlsChartSerie A_2)
	{
		int num = 15;
		if (true)
		{
		}
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0048;
			case 1:
				if (A_1 == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 3;
				continue;
			case 3:
				if (!A_1.IsChartStock)
				{
					num2 = 6;
					continue;
				}
				goto IL_00F0;
			case 4:
				goto IL_00C5;
			case 5:
				goto IL_00AA;
			case 6:
				this.ᜎ(A_0, A_2);
				this.ᜌ(A_0, A_2);
				num2 = 5;
				continue;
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
		IL_0048:
		throw new ArgumentNullException(RecordTableEnumerator.b("㉄㕆⁈㽊⡌㵎", num));
		IL_00AA:
		goto IL_00F0;
		IL_00C5:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0048;
		default:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("♄⽆⡈㥊㥌", num));
		}
		IL_00F0:
		return this.ᜀ(A_0, A_1, A_2, new spr\u2541.ᜀ(this.ᜈ));
	}

	// Token: 0x0600551E RID: 21790 RVA: 0x003605D4 File Offset: 0x0035F5D4
	private void ᜋ(XmlWriter A_0, XlsChart A_1)
	{
		int num = 4;
		int num2 = 3;
		for (;;)
		{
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
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_008D;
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
				num2 = 2;
			}
			else
			{
				num2 = 1;
			}
		}
		IL_0062:
		goto IL_008D;
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("夹吻弽㈿㙁", num));
		IL_008D:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴹主圽㐿❁㙃", num));
		IL_00A1:
		A_0.WriteStartElement(RecordTableEnumerator.b("嘹唻倽┿煁CՅ⁇⭉㹋㩍", num), RecordTableEnumerator.b("刹䠻䨽〿硁歃楅㭇⥉\u244b⭍㵏㍑❓硕㝗⩙㥛そᡟཡࡣeݧᡩū\u0f6dѯű婳\u1975\u0a77ᵹ卻\u1a7d\uf27f\ue381\uf383\uef85\ue687\ued89\ue18b\ue28d뾏ꂑ꒓ꚕ꺗떙ﾛ\uf69d솟킡킣", num));
		this.ᜎ(A_0, A_1);
		spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("圹崻䰽⬿❁㙃", num), RecordTableEnumerator.b("ହ", num));
	}

	// Token: 0x0600551F RID: 21791 RVA: 0x003606D0 File Offset: 0x0035F6D0
	private int ᜎ(XmlWriter A_0, XlsChart A_1, XlsChartSerie A_2)
	{
		int num = 19;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0083;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0085;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 2:
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				goto IL_00A1;
			case 3:
				goto IL_0050;
			}
			if (A_0 == null)
			{
				num2 = 3;
			}
			else
			{
				num2 = 2;
			}
		}
		IL_0050:
		goto IL_0085;
		IL_0083:
		throw new ArgumentNullException(RecordTableEnumerator.b("⩈⍊ⱌ㵎═", num));
		IL_0085:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("㹈㥊\u244c㭎㑐⅒", num));
		IL_00A1:
		A_0.WriteStartElement(RecordTableEnumerator.b("╈≊⍌⩎扐\u1752ᙔ㽖㡘⥚⥜", num), RecordTableEnumerator.b("ⅈ㽊㥌㽎歐籒穔\u2456㩘㍚㡜㉞`\u1062䭤ࡦᥨ\u0e6a\u036cᝮᱰὲ፴ᡶ\u0b78ᙺᱼ\u0b7e\uf280궂\uea84\uf586\uee88ꒊ\ue98cﶎ\uf090\ue492ﲔ練ﺘ\uf69a\uf19c낞鎠鎢閤醦蚨좪얬캮쎰잲", num));
		int num3 = this.ᜏ(A_0, A_1, A_2);
		this.\u1716(A_0, A_1, A_2);
		A_0.WriteEndElement();
		return num3;
	}

	// Token: 0x06005520 RID: 21792 RVA: 0x003607BC File Offset: 0x0035F7BC
	private void ᜊ(XmlWriter A_0, XlsChart A_1)
	{
		int num = 1;
		int num2 = 1;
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
					num2 = 2;
					continue;
				}
				goto IL_0085;
			case 2:
				goto IL_0065;
			case 3:
				goto IL_003C;
			}
			if (A_0 == null)
			{
				num2 = 3;
			}
			else
			{
				num2 = 0;
			}
		}
		IL_003C:
		throw new ArgumentNullException(RecordTableEnumerator.b("䀶䬸刺䤼娾㍀", num));
		IL_0065:
		throw new ArgumentNullException(RecordTableEnumerator.b("吶儸娺似䬾", num));
		IL_0085:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0065;
		default:
		{
			if (false)
			{
			}
			string text = RecordTableEnumerator.b("嬶倸唺堼簾⥀≂㝄㍆", num);
			A_0.WriteStartElement(text, RecordTableEnumerator.b("弶䴸伺䴼Ծ湀求㙄⑆ⅈ⹊⁌⹎≐絒㩔❖㱘㕚╜㉞ൠբ\u0a64ᕦѨ੪ᥬᱮ彰ᱲݴၶ噸ὺ\u0f7cṾ\uf680\uea82\ueb84\ue086\ue488\ue78aꊌ붎ꆐꎒꎔ뢖滛\uf39aﲜ\ued9e햠", num));
			this.ᜎ(A_0, A_1);
			spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("娶堸䤺嘼娾㍀", num), RecordTableEnumerator.b("ض", num));
			return;
		}
		}
	}

	// Token: 0x06005521 RID: 21793 RVA: 0x003608B8 File Offset: 0x0035F8B8
	private int ᜍ(XmlWriter A_0, XlsChart A_1, XlsChartSerie A_2)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			int num2 = 18;
			for (;;)
			{
				XlsChartFormat xlsChartFormat;
				string text;
				XlsChartSerieDataFormat xlsChartSerieDataFormat;
				switch (num2)
				{
				case 0:
					if (A_1.DropLinesStream != null)
					{
						num2 = 7;
						continue;
					}
					goto IL_02B1;
				case 1:
					goto IL_0081;
				case 2:
					num2 = 5;
					continue;
				case 3:
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("唷嬹主唽┿ぁ", num), RecordTableEnumerator.b("ष", num));
					num2 = 4;
					continue;
				case 4:
					goto IL_01B1;
				case 5:
					if (xlsChartFormat.LineStyle == DropLineStyleType.HiLow)
					{
						num2 = 9;
						continue;
					}
					goto IL_00D6;
				case 6:
					goto IL_00B8;
				case 7:
					A_1.DropLinesStream.Position = 0L;
					ShapeParser.WriteNodeFromStream(A_0, A_1.DropLinesStream, true);
					num2 = 14;
					continue;
				case 8:
					text = RecordTableEnumerator.b("吷匹刻嬽\u033f⩁╃㑅㱇", num);
					goto IL_0133;
				case 9:
					A_0.WriteElementString(RecordTableEnumerator.b("倷匹瀻儽㜿แⵃ⡅ⵇ㥉", num), RecordTableEnumerator.b("倷丹䠻丽稿流歃㕅⭇≉⥋⍍ㅏ⅑穓㥕⡗㽙㉛♝ൟ\u0e61ɣ॥\u1a67ݩ൫\u1a6d\u036f山\u1b73ѵί啹\u187b౽\ue17f\uf581\ued83\ue885\uef87\ue789\ue08bꆍꊏꊑ꒓ꂕ랗蓮\uf49bﾝ튟횡", num), string.Empty);
					num2 = 13;
					continue;
				case 10:
					if (true)
					{
					}
					text = RecordTableEnumerator.b("䬷丹医崽⬿Łⱃ❅㩇㹉", num);
					goto IL_0133;
				case 11:
					if (xlsChartSerieDataFormat.IsMarker)
					{
						num2 = 3;
						continue;
					}
					goto IL_01B1;
				case 12:
					if (A_1 == null)
					{
						num2 = 6;
						continue;
					}
					num2 = 15;
					continue;
				case 13:
					goto IL_00D6;
				case 14:
					goto IL_0249;
				case 15:
					if (!A_1.IsChartStock)
					{
						num2 = 16;
						continue;
					}
					num2 = 10;
					continue;
				case 16:
					num2 = 8;
					continue;
				case 17:
					if (xlsChartFormat.IsChartChartLine)
					{
						num2 = 2;
						continue;
					}
					goto IL_00D6;
				}
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				num2 = 12;
				continue;
				IL_00D6:
				num2 = 0;
				continue;
				IL_0133:
				string text2 = text;
				A_0.WriteStartElement(text2, RecordTableEnumerator.b("倷丹䠻丽稿流歃㕅⭇≉⥋⍍ㅏ⅑穓㥕⡗㽙㉛♝ൟ\u0e61ɣ॥\u1a67ݩ൫\u1a6d\u036f山\u1b73ѵί啹\u187b౽\ue17f\uf581\ued83\ue885\uef87\ue789\ue08bꆍꊏꊑ꒓ꂕ랗蓮\uf49bﾝ튟횡", num));
				int num3 = this.ᜏ(A_0, A_1, A_2);
				this.ᜀ(A_0, A_1, A_2);
				xlsChartSerieDataFormat = (XlsChartSerieDataFormat)A_2.Format;
				num2 = 11;
				continue;
				IL_01B1:
				xlsChartFormat = (XlsChartFormat)A_2.Format.Options;
				num2 = 17;
			}
			IL_0081:
			throw new ArgumentNullException(RecordTableEnumerator.b("伷䠹唻䨽┿ぁ", num));
			IL_00B8:
			throw new ArgumentNullException(RecordTableEnumerator.b("嬷刹崻䰽㐿", num));
			IL_0249:
			IL_02B1:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00B8;
			default:
			{
				if (false)
				{
				}
				this.\u1716(A_0, A_1, A_2);
				A_0.WriteEndElement();
				int num3;
				return num3;
			}
			}
			break;
		}
		}
	}

	// Token: 0x06005522 RID: 21794 RVA: 0x00360BA4 File Offset: 0x0035FBA4
	private int ᜌ(XmlWriter A_0, XlsChart A_1, XlsChartSerie A_2)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			int num2 = 2;
			int num3;
			for (;;)
			{
				IChartFormat options;
				BubbleSizeType sizeRepresents;
				switch (num2)
				{
				case 0:
					goto IL_0094;
				case 1:
					goto IL_0176;
				case 3:
					num2 = 10;
					continue;
				case 4:
				{
					int bubbleScale;
					if (bubbleScale != 100)
					{
						num2 = 12;
						continue;
					}
					goto IL_0094;
				}
				case 5:
					if (true)
					{
					}
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("㭇≉⍋㥍ṏ㝑㍓ᑕⵗ㡙㹛㉝՟ᅡ", num), RecordTableEnumerator.b("祇", num));
					num2 = 7;
					continue;
				case 6:
				{
					if (A_1 == null)
					{
						num2 = 8;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("⩇㽉⹋ⱍ㱏㝑\u1753㹕㥗⡙⡛", num), RecordTableEnumerator.b("⁇㹉㡋㹍橏絑筓╕㭗㉙㥛㍝şᅡ䩣॥ᡧཀྵɫ᙭ᵯṱታ\u1975\u0a77\u1779ᵻ\u0a7d\uf37f겁\ueb83\uf485\uef87ꖉ\ue88bﲍ\uf18f\ue591ﶓ\uf895ﾗ\uf799\uf09b놝銟銡钣邥螧즩쒫쾭슯욱", num));
					this.ᜌ(A_0, A_2);
					num3 = this.ᜀ(A_0, A_1, A_2, new spr\u2541.ᜀ(this.ᜅ));
					options = A_2.Format.Options;
					int bubbleScale = options.BubbleScale;
					num2 = 4;
					continue;
				}
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A5;
					default:
						if (false)
						{
						}
						goto IL_0072;
					}
					break;
				case 8:
					goto IL_00D1;
				case 9:
					if (sizeRepresents != BubbleSizeType.Area)
					{
						num2 = 3;
						continue;
					}
					num2 = 1;
					continue;
				case 10:
					goto IL_00E2;
				case 11:
					if (options.ShowNegativeBubbles)
					{
						goto IL_00A5;
					}
					goto IL_0072;
				case 12:
				{
					int bubbleScale;
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("⩇㽉⹋ⱍ㱏㝑ݓ㕕㥗㙙㥛", num), bubbleScale.ToString());
					num2 = 0;
					continue;
				}
				case 13:
					goto IL_006D;
				}
				if (A_0 == null)
				{
					num2 = 13;
					continue;
				}
				num2 = 6;
				continue;
				IL_0072:
				sizeRepresents = options.SizeRepresents;
				num2 = 9;
				continue;
				IL_0094:
				num2 = 11;
				continue;
				IL_00A5:
				num2 = 5;
			}
			IL_006D:
			throw new ArgumentNullException(RecordTableEnumerator.b("㽇㡉╋㩍㕏⁑", num));
			IL_00D1:
			throw new ArgumentNullException(RecordTableEnumerator.b("⭇≉ⵋ㱍\u244f", num));
			IL_00E2:
			string text = RecordTableEnumerator.b("㽇", num);
			goto IL_023E;
			IL_0176:
			text = RecordTableEnumerator.b("⥇㡉⥋⽍", num);
			IL_023E:
			string text2 = text;
			spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("㭇⍉㙋⭍ɏ㝑\u2453\u2455㵗⥙㥛そᑟᅡ", num), text2);
			this.\u1716(A_0, A_1, A_2);
			A_0.WriteEndElement();
			return num3;
		}
		}
	}

	// Token: 0x06005523 RID: 21795 RVA: 0x00360E18 File Offset: 0x0035FE18
	private void ᜉ(XmlWriter A_0, XlsChart A_1)
	{
		int num = 8;
		int num2 = 2;
		for (;;)
		{
			bool flag;
			bool flag2;
			switch (num2)
			{
			case 0:
			{
				ExcelChartType pivotChartType;
				if (pivotChartType != ExcelChartType.Surface3DNoColor)
				{
					num2 = 6;
					continue;
				}
				num2 = 5;
				continue;
			}
			case 1:
				goto IL_00B1;
			case 3:
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("䤽⤿ぁ⅃⁅㩇⭉⅋⭍", num), RecordTableEnumerator.b("༽", num));
				num2 = 7;
				continue;
			case 4:
			{
				ExcelChartType pivotChartType;
				flag = pivotChartType == ExcelChartType.SurfaceContourNoColor;
				goto IL_0104;
			}
			case 5:
				flag = true;
				goto IL_0104;
			case 6:
				num2 = 4;
				continue;
			case 7:
				goto IL_00E3;
			case 8:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_0066;
				}
				break;
			case 9:
			{
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("䴽㔿ぁ≃❅⭇⽉ཋ♍ㅏ⁑⁓", num), RecordTableEnumerator.b("嘽㐿㙁㑃籅杇敉㽋ⵍ㡏㝑㥓㝕⭗瑙㍛⹝՟ౡᱣ\u0b65ѧ౩\u036bᱭᵯ፱sյ噷ᕹ\u0e7b\u197d꽿\ue681\uf683\ue785ﾇ\ue389\ue28b\ue98dﶏﺑ뮓꒕ꢗꪙꪛ놝쎟쪡얣풥\udca7", num));
				ExcelChartType pivotChartType = A_1.PivotChartType;
				num2 = 0;
				continue;
			}
			case 10:
				if (flag2)
				{
					num2 = 3;
					continue;
				}
				return;
			}
			if (A_0 == null)
			{
				num2 = 8;
				continue;
			}
			num2 = 9;
			continue;
			IL_0104:
			flag2 = flag;
			num2 = 10;
		}
		IL_0066:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䤽㈿⭁ぃ⍅㩇", num));
		IL_00B1:
		throw new ArgumentNullException(RecordTableEnumerator.b("崽⠿⍁㙃㉅", num));
		IL_00E3:
		if (true)
		{
		}
	}

	// Token: 0x06005524 RID: 21796 RVA: 0x00360FA8 File Offset: 0x0035FFA8
	private int ᜋ(XmlWriter A_0, XlsChart A_1, XlsChartSerie A_2)
	{
		int num = 0;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0034;
			case 1:
				goto IL_0065;
			case 2:
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				goto IL_0085;
			}
			if (A_0 == null)
			{
				num2 = 0;
			}
			else
			{
				if (true)
				{
				}
				num2 = 2;
			}
		}
		IL_0034:
		throw new ArgumentNullException(RecordTableEnumerator.b("䄵䨷匹䠻嬽㈿", num));
		IL_0065:
		throw new ArgumentNullException(RecordTableEnumerator.b("唵倷嬹主䨽", num));
		IL_0085:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0065;
		default:
		{
			if (false)
			{
			}
			A_0.WriteStartElement(RecordTableEnumerator.b("䔵䴷䠹娻弽⌿❁\u0743⹅⥇㡉㡋", num), RecordTableEnumerator.b("帵䰷丹䰻н漿流㝃╅⁇⽉⅋⽍⍏籑㭓♕㵗㑙\u245b㍝\u0c5fѡ\u0b63ᑥէ୩ᡫᵭ幯ᵱٳᅵ坷ṹ\u0e7bώ\uf77f\ueb81\uea83\ue185\ue587\ue689ꎋ벍ꂏꊑꊓ릕ﮗ\uf299ﶛ\uec9d풟", num));
			int num3 = this.ᜉ(A_0, A_1, A_2);
			this.\u1716(A_0, A_1, A_2);
			A_0.WriteEndElement();
			return num3;
		}
		}
	}

	// Token: 0x06005525 RID: 21797 RVA: 0x00361094 File Offset: 0x00360094
	private void ᜈ(XmlWriter A_0, XlsChart A_1)
	{
		int num = 11;
		int num2 = 5;
		for (;;)
		{
			bool flag;
			bool flag2;
			switch (num2)
			{
			case 0:
			{
				ExcelChartType pivotChartType;
				if (pivotChartType != ExcelChartType.Surface3DNoColor)
				{
					num2 = 6;
					continue;
				}
				num2 = 7;
				continue;
			}
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_0066;
				}
				break;
			case 2:
			{
				if (true)
				{
				}
				ExcelChartType pivotChartType;
				flag = pivotChartType == ExcelChartType.SurfaceContourNoColor;
				goto IL_0104;
			}
			case 3:
				goto IL_00B9;
			case 4:
				return;
			case 6:
				num2 = 2;
				continue;
			case 7:
				flag = true;
				goto IL_0104;
			case 8:
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("㙀⩂㝄≆⽈㥊ⱌ≎㑐", num), RecordTableEnumerator.b("灀", num));
				num2 = 4;
				continue;
			case 9:
				if (flag2)
				{
					num2 = 8;
					continue;
				}
				return;
			case 10:
			{
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("㉀㙂㝄ⅆ⡈⡊⡌籎ᕐၒ㵔㙖⭘⽚", num), RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\ue184\uf586\ue888ﲊ\ue48c\ue18e\uf690ﺒ璉뢖ꮘꮚ궜ꦞ躠삢춤욦\udba8\udfaa", num));
				ExcelChartType pivotChartType = A_1.PivotChartType;
				num2 = 0;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			num2 = 10;
			continue;
			IL_0104:
			flag2 = flag;
			num2 = 9;
		}
		IL_0066:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("㙀ㅂⱄ㍆ⱈ㥊", num));
		IL_00B9:
		throw new ArgumentNullException(RecordTableEnumerator.b("≀⭂⑄㕆㵈", num));
	}

	// Token: 0x06005526 RID: 21798 RVA: 0x00361224 File Offset: 0x00360224
	private int ᜊ(XmlWriter A_0, XlsChart A_1, XlsChartSerie A_2)
	{
		int num = 11;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				goto IL_0085;
			case 2:
				goto IL_0034;
			case 3:
				goto IL_0065;
			}
			if (A_0 == null)
			{
				num2 = 2;
			}
			else
			{
				num2 = 1;
			}
		}
		IL_0034:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("㙀ㅂⱄ㍆ⱈ㥊", num));
		IL_0065:
		throw new ArgumentNullException(RecordTableEnumerator.b("≀⭂⑄㕆㵈", num));
		IL_0085:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0065;
		default:
		{
			if (false)
			{
			}
			A_0.WriteStartElement(RecordTableEnumerator.b("㉀㙂㝄ⅆ⡈⡊⡌籎ᕐၒ㵔㙖⭘⽚", num), RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\ue184\uf586\ue888ﲊ\ue48c\ue18e\uf690ﺒ璉뢖ꮘꮚ궜ꦞ躠삢춤욦\udba8\udfaa", num));
			int num3 = this.ᜉ(A_0, A_1, A_2);
			this.\u1716(A_0, A_1, A_2);
			A_0.WriteEndElement();
			return num3;
		}
		}
	}

	// Token: 0x06005527 RID: 21799 RVA: 0x00361310 File Offset: 0x00360310
	private int ᜉ(XmlWriter A_0, XlsChart A_1, XlsChartSerie A_2)
	{
		int num = 0;
		int num2 = 1;
		for (;;)
		{
			bool flag;
			bool flag2;
			switch (num2)
			{
			case 0:
				num2 = 5;
				continue;
			case 2:
				if (flag)
				{
					num2 = 4;
					continue;
				}
				goto IL_0155;
			case 3:
			{
				if (A_1 == null)
				{
					num2 = 6;
					continue;
				}
				ExcelChartType serieType = A_2.SerieType;
				num2 = 10;
				continue;
			}
			case 4:
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("䄵儷䠹夻堽㈿⍁⥃⍅", num), RecordTableEnumerator.b("\u0735", num));
				num2 = 9;
				continue;
			case 5:
			{
				ExcelChartType serieType;
				flag2 = serieType == ExcelChartType.SurfaceContourNoColor;
				goto IL_00FB;
			}
			case 6:
				goto IL_00B3;
			case 7:
				flag2 = true;
				goto IL_00FB;
			case 8:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_006E;
				}
				break;
			case 9:
				goto IL_00E5;
			case 10:
			{
				ExcelChartType serieType;
				if (serieType != ExcelChartType.Surface3DNoColor)
				{
					num2 = 0;
					continue;
				}
				num2 = 7;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 8;
				continue;
			}
			num2 = 3;
			continue;
			IL_00FB:
			flag = flag2;
			num2 = 2;
		}
		IL_006E:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䄵䨷匹䠻嬽㈿", num));
		IL_00B3:
		throw new ArgumentNullException(RecordTableEnumerator.b("唵倷嬹主䨽", num));
		IL_00E5:
		IL_0155:
		int num3 = this.ᜀ(A_0, A_1, A_2, new spr\u2541.ᜀ(this.ᜋ));
		this.ᜇ(A_0, A_1);
		return num3;
	}

	// Token: 0x06005528 RID: 21800 RVA: 0x00361494 File Offset: 0x00360494
	private void ᜇ(XmlWriter A_0, XlsChart A_1)
	{
		for (;;)
		{
			Stream stream = A_1.PreservedBandFormats;
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					num = 2;
					continue;
				case 1:
					return;
				case 2:
					if (stream.Length > 0L)
					{
						num = 4;
						continue;
					}
					return;
				case 3:
					if (stream != null)
					{
						num = 0;
						continue;
					}
					return;
				case 4:
					stream.Position = 0L;
					ShapeParser.WriteNodeFromStream(A_0, stream);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						num = 1;
						continue;
					}
					break;
				}
				break;
			}
		}
	}

	// Token: 0x06005529 RID: 21801 RVA: 0x00361544 File Offset: 0x00360544
	private int ᜀ(XmlWriter A_0, XlsChart A_1, int A_2)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			int num2 = 28;
			int num3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0256;
				case 1:
					goto IL_02B1;
				case 2:
					return num3;
				case 3:
					goto IL_0165;
				case 4:
					goto IL_02E9;
				case 5:
					goto IL_0181;
				case 6:
					goto IL_0126;
				case 7:
					goto IL_019D;
				case 8:
				{
					ExcelChartType serieType;
					switch (serieType)
					{
					case ExcelChartType.ColumnClustered:
					case ExcelChartType.ColumnStacked:
					case ExcelChartType.Column100PercentStacked:
					case ExcelChartType.BarClustered:
					case ExcelChartType.BarStacked:
					case ExcelChartType.Bar100PercentStacked:
					{
						XlsChartSerie xlsChartSerie;
						num3 = this.\u1717(A_0, A_1, xlsChartSerie);
						num2 = 4;
						continue;
					}
					case ExcelChartType.Column3DClustered:
					case ExcelChartType.Column3DStacked:
					case ExcelChartType.Column3D100PercentStacked:
					case ExcelChartType.Column3D:
					case ExcelChartType.Bar3DClustered:
					case ExcelChartType.Bar3DStacked:
					case ExcelChartType.Bar3D100PercentStacked:
					case ExcelChartType.CylinderClustered:
					case ExcelChartType.CylinderStacked:
					case ExcelChartType.Cylinder100PercentStacked:
					case ExcelChartType.CylinderBarClustered:
					case ExcelChartType.CylinderBarStacked:
					case ExcelChartType.CylinderBar100PercentStacked:
					case ExcelChartType.Cylinder3DClustered:
					case ExcelChartType.ConeClustered:
					case ExcelChartType.ConeStacked:
					case ExcelChartType.Cone100PercentStacked:
					case ExcelChartType.ConeBarClustered:
					case ExcelChartType.ConeBarStacked:
					case ExcelChartType.ConeBar100PercentStacked:
					case ExcelChartType.Cone3DClustered:
					case ExcelChartType.PyramidClustered:
					case ExcelChartType.PyramidStacked:
					case ExcelChartType.Pyramid100PercentStacked:
					case ExcelChartType.PyramidBarClustered:
					case ExcelChartType.PyramidBarStacked:
					case ExcelChartType.PyramidBar100PercentStacked:
					case ExcelChartType.Pyramid3DClustered:
					{
						XlsChartSerie xlsChartSerie;
						num3 = this.\u1715(A_0, A_1, xlsChartSerie);
						num2 = 17;
						continue;
					}
					case ExcelChartType.Line:
					case ExcelChartType.LineStacked:
					case ExcelChartType.Line100PercentStacked:
					case ExcelChartType.LineMarkers:
					case ExcelChartType.LineMarkersStacked:
					case ExcelChartType.LineMarkers100PercentStacked:
					{
						XlsChartSerie xlsChartSerie;
						num3 = this.ᜍ(A_0, A_1, xlsChartSerie);
						num2 = 7;
						continue;
					}
					case ExcelChartType.Line3D:
					{
						XlsChartSerie xlsChartSerie;
						num3 = this.ᜎ(A_0, A_1, xlsChartSerie);
						num2 = 29;
						continue;
					}
					case ExcelChartType.Pie:
					case ExcelChartType.PieExploded:
					{
						XlsChartSerie xlsChartSerie;
						num3 = this.ᜆ(A_0, A_1, xlsChartSerie);
						num2 = 26;
						continue;
					}
					case ExcelChartType.Pie3D:
					case ExcelChartType.Pie3DExploded:
					{
						XlsChartSerie xlsChartSerie;
						num3 = this.ᜅ(A_0, A_1, xlsChartSerie);
						num2 = 12;
						continue;
					}
					case ExcelChartType.PieOfPie:
					case ExcelChartType.PieBar:
					{
						XlsChartSerie xlsChartSerie;
						num3 = this.ᜄ(A_0, A_1, xlsChartSerie);
						num2 = 23;
						continue;
					}
					case ExcelChartType.ScatterMarkers:
					case ExcelChartType.ScatterSmoothedLineMarkers:
					case ExcelChartType.ScatterSmoothedLine:
					case ExcelChartType.ScatterLineMarkers:
					case ExcelChartType.ScatterLine:
					{
						XlsChartSerie xlsChartSerie;
						num3 = this.ᜇ(A_0, A_1, xlsChartSerie);
						num2 = 13;
						continue;
					}
					case ExcelChartType.Area:
					case ExcelChartType.AreaStacked:
					case ExcelChartType.Area100PercentStacked:
					{
						XlsChartSerie xlsChartSerie;
						num3 = this.ᜑ(A_0, A_1, xlsChartSerie);
						num2 = 3;
						continue;
					}
					case ExcelChartType.Area3D:
					case ExcelChartType.Area3DStacked:
					case ExcelChartType.Area3D100PercentStacked:
					{
						XlsChartSerie xlsChartSerie;
						num3 = this.\u1712(A_0, A_1, xlsChartSerie);
						num2 = 10;
						continue;
					}
					case ExcelChartType.Doughnut:
					case ExcelChartType.DoughnutExploded:
					{
						XlsChartSerie xlsChartSerie;
						num3 = this.ᜂ(A_0, A_1, xlsChartSerie);
						num2 = 1;
						continue;
					}
					case ExcelChartType.Radar:
					case ExcelChartType.RadarMarkers:
					case ExcelChartType.RadarFilled:
					{
						XlsChartSerie xlsChartSerie;
						num3 = this.ᜈ(A_0, A_1, xlsChartSerie);
						num2 = 6;
						continue;
					}
					case ExcelChartType.Surface3D:
					case ExcelChartType.Surface3DNoColor:
					{
						XlsChartSerie xlsChartSerie;
						num3 = this.ᜊ(A_0, A_1, xlsChartSerie);
						num2 = 14;
						continue;
					}
					case ExcelChartType.SurfaceContour:
					case ExcelChartType.SurfaceContourNoColor:
					{
						XlsChartSerie xlsChartSerie;
						num3 = this.ᜋ(A_0, A_1, xlsChartSerie);
						num2 = 5;
						continue;
					}
					case ExcelChartType.Bubble:
					case ExcelChartType.Bubble3D:
					{
						XlsChartSerie xlsChartSerie;
						num3 = this.ᜌ(A_0, A_1, xlsChartSerie);
						num2 = 2;
						continue;
					}
					case ExcelChartType.StockHighLowClose:
					case ExcelChartType.StockOpenHighLowClose:
					case ExcelChartType.StockVolumeHighLowClose:
					case ExcelChartType.StockVolumeOpenHighLowClose:
					{
						XlsChartSerie xlsChartSerie;
						num3 = this.ᜃ(A_0, A_1, xlsChartSerie);
						num2 = 9;
						continue;
					}
					default:
						num2 = 11;
						continue;
					}
					break;
				}
				case 9:
					goto IL_01EA;
				case 10:
					goto IL_02CD;
				case 11:
					num2 = 30;
					continue;
				case 12:
					goto IL_0321;
				case 13:
					goto IL_00DA;
				case 14:
					goto IL_01CE;
				case 15:
				{
					XlsChartSerie xlsChartSerie2;
					if (xlsChartSerie2.ChartGroup == A_2)
					{
						num2 = 22;
						continue;
					}
					int num4;
					num4++;
					num2 = 0;
					continue;
				}
				case 16:
				{
					if (A_1 == null)
					{
						num2 = 18;
						continue;
					}
					XlsChartSeries xlsChartSeries = A_1.Series;
					XlsChartSerie xlsChartSerie = null;
					int num4 = 0;
					int count = xlsChartSeries.Count;
					num2 = 20;
					continue;
				}
				case 17:
					goto IL_0305;
				case 18:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0272;
					default:
						goto IL_033C;
					}
					break;
				case 19:
					goto IL_00BE;
				case 20:
					goto IL_0256;
				case 21:
					goto IL_0274;
				case 22:
				{
					XlsChartSerie xlsChartSerie2;
					XlsChartSerie xlsChartSerie = xlsChartSerie2;
					num2 = 21;
					continue;
				}
				case 23:
					return num3;
				case 24:
				{
					int num4;
					int count;
					if (num4 >= count)
					{
						num2 = 31;
						continue;
					}
					XlsChartSeries xlsChartSeries;
					XlsChartSerie xlsChartSerie2 = (XlsChartSerie)xlsChartSeries[num4];
					num2 = 15;
					continue;
				}
				case 25:
				{
					XlsChartSerie xlsChartSerie;
					if (xlsChartSerie != null)
					{
						num2 = 27;
						continue;
					}
					return num3;
				}
				case 26:
					return num3;
				case 27:
				{
					XlsChartSerie xlsChartSerie;
					ExcelChartType serieType = xlsChartSerie.SerieType;
					num2 = 8;
					continue;
				}
				case 29:
					goto IL_00F6;
				case 30:
					goto IL_0205;
				case 31:
					goto IL_0272;
				}
				if (A_0 == null)
				{
					num2 = 19;
					continue;
				}
				num2 = 16;
				continue;
				IL_0256:
				num2 = 24;
				continue;
				IL_0274:
				num3 = 0;
				num2 = 25;
				continue;
				IL_0272:
				goto IL_0274;
			}
			IL_00BE:
			throw new ArgumentNullException(RecordTableEnumerator.b("䨼䴾⡀㝂⁄㕆", num));
			IL_00DA:
			IL_00F6:
			IL_0126:
			IL_0165:
			IL_0181:
			IL_019D:
			IL_01CE:
			IL_01EA:
			IL_0205:
			IL_02B1:
			IL_02CD:
			IL_02E9:
			IL_0305:
			IL_0321:
			return num3;
			IL_033C:
			if (true)
			{
			}
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("帼圾\u2040ㅂㅄ", num));
		}
		}
	}

	// Token: 0x0600552A RID: 21802 RVA: 0x00361A74 File Offset: 0x00360A74
	private void ᜆ(XmlWriter A_0, XlsChart A_1)
	{
		int num = 3;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				ExcelChartType pivotChartType;
				switch (pivotChartType)
				{
				case ExcelChartType.ColumnClustered:
				case ExcelChartType.ColumnStacked:
				case ExcelChartType.Column100PercentStacked:
				case ExcelChartType.BarClustered:
				case ExcelChartType.BarStacked:
				case ExcelChartType.Bar100PercentStacked:
					goto IL_0247;
				case ExcelChartType.Column3DClustered:
				case ExcelChartType.Column3DStacked:
				case ExcelChartType.Column3D100PercentStacked:
				case ExcelChartType.Column3D:
				case ExcelChartType.Bar3DClustered:
				case ExcelChartType.Bar3DStacked:
				case ExcelChartType.Bar3D100PercentStacked:
				case ExcelChartType.CylinderClustered:
				case ExcelChartType.CylinderStacked:
				case ExcelChartType.Cylinder100PercentStacked:
				case ExcelChartType.CylinderBarClustered:
				case ExcelChartType.CylinderBarStacked:
				case ExcelChartType.CylinderBar100PercentStacked:
				case ExcelChartType.Cylinder3DClustered:
				case ExcelChartType.ConeClustered:
				case ExcelChartType.ConeStacked:
				case ExcelChartType.Cone100PercentStacked:
				case ExcelChartType.ConeBarClustered:
				case ExcelChartType.ConeBarStacked:
				case ExcelChartType.ConeBar100PercentStacked:
				case ExcelChartType.Cone3DClustered:
				case ExcelChartType.PyramidClustered:
				case ExcelChartType.PyramidStacked:
				case ExcelChartType.Pyramid100PercentStacked:
				case ExcelChartType.PyramidBarClustered:
				case ExcelChartType.PyramidBarStacked:
				case ExcelChartType.PyramidBar100PercentStacked:
				case ExcelChartType.Pyramid3DClustered:
					goto IL_028E;
				case ExcelChartType.Line:
				case ExcelChartType.LineStacked:
				case ExcelChartType.Line100PercentStacked:
				case ExcelChartType.LineMarkers:
				case ExcelChartType.LineMarkersStacked:
				case ExcelChartType.LineMarkers100PercentStacked:
					goto IL_02A9;
				case ExcelChartType.Line3D:
					goto IL_00D7;
				case ExcelChartType.Pie:
				case ExcelChartType.PieExploded:
					goto IL_0075;
				case ExcelChartType.Pie3D:
				case ExcelChartType.Pie3DExploded:
					goto IL_02A0;
				case ExcelChartType.PieOfPie:
				case ExcelChartType.PieBar:
					goto IL_00C5;
				case ExcelChartType.ScatterMarkers:
				case ExcelChartType.ScatterSmoothedLineMarkers:
				case ExcelChartType.ScatterSmoothedLine:
				case ExcelChartType.ScatterLineMarkers:
				case ExcelChartType.ScatterLine:
				case ExcelChartType.Bubble:
				case ExcelChartType.Bubble3D:
				case ExcelChartType.StockHighLowClose:
				case ExcelChartType.StockOpenHighLowClose:
				case ExcelChartType.StockVolumeHighLowClose:
				case ExcelChartType.StockVolumeOpenHighLowClose:
					return;
				case ExcelChartType.Area:
				case ExcelChartType.AreaStacked:
				case ExcelChartType.Area100PercentStacked:
					goto IL_006C;
				case ExcelChartType.Area3D:
				case ExcelChartType.Area3DStacked:
				case ExcelChartType.Area3D100PercentStacked:
					goto IL_0297;
				case ExcelChartType.Doughnut:
				case ExcelChartType.DoughnutExploded:
					goto IL_00A8;
				case ExcelChartType.Radar:
				case ExcelChartType.RadarMarkers:
				case ExcelChartType.RadarFilled:
					goto IL_0229;
				case ExcelChartType.Surface3D:
				case ExcelChartType.Surface3DNoColor:
					goto IL_00CE;
				case ExcelChartType.SurfaceContour:
				case ExcelChartType.SurfaceContourNoColor:
					this.ᜉ(A_0, A_1);
					num2 = 4;
					continue;
				default:
					num2 = 3;
					continue;
				}
				break;
			}
			case 2:
				goto IL_0281;
			case 3:
				return;
			case 4:
				goto IL_0245;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0091;
				default:
					goto IL_0061;
				}
				break;
			case 6:
			{
				ExcelChartType pivotChartType = A_1.PivotChartType;
				num2 = 0;
				continue;
			}
			case 7:
				if (A_1.HasPivotTable)
				{
					goto IL_0091;
				}
				return;
			case 8:
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 7;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 5;
				continue;
			}
			num2 = 8;
			continue;
			IL_0091:
			num2 = 6;
		}
		IL_0061:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("丸䤺吼䬾⑀ㅂ", num));
		IL_006C:
		this.ᜌ(A_0, A_1);
		return;
		IL_0075:
		this.ᜄ(A_0, A_1);
		return;
		IL_00A8:
		this.ᜁ(A_0, A_1);
		return;
		IL_00C5:
		this.ᜂ(A_0, A_1);
		return;
		IL_00CE:
		this.ᜈ(A_0, A_1);
		return;
		IL_00D7:
		this.ᜋ(A_0, A_1);
		return;
		IL_0229:
		this.ᜅ(A_0, A_1);
		return;
		IL_0245:
		return;
		IL_0247:
		this.ᜑ(A_0, A_1);
		return;
		IL_0281:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("娸区尼䴾㕀", num));
		IL_028E:
		this.ᜐ(A_0, A_1);
		return;
		IL_0297:
		this.ᜍ(A_0, A_1);
		return;
		IL_02A0:
		this.ᜃ(A_0, A_1);
		return;
		IL_02A9:
		this.ᜊ(A_0, A_1);
	}

	// Token: 0x0600552B RID: 21803 RVA: 0x00361D34 File Offset: 0x00360D34
	private void ᜅ(XmlWriter A_0, XlsChart A_1)
	{
		int num = 8;
		int num2 = 2;
		for (;;)
		{
			IL_0013:
			switch (num2)
			{
			case 0:
				goto IL_008B;
			case 1:
				goto IL_0034;
			case 3:
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				goto IL_00A1;
			}
			while (A_0 != null)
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
					if (false)
					{
					}
					num2 = 3;
					goto IL_0013;
				}
			}
			num2 = 1;
		}
		IL_0034:
		throw new ArgumentNullException(RecordTableEnumerator.b("䤽㈿⭁ぃ⍅㩇", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("崽⠿⍁㙃㉅", num));
		IL_00A1:
		A_0.WriteStartElement(RecordTableEnumerator.b("䰽ℿ♁╃㑅\u0b47≉ⵋ㱍\u244f", num), RecordTableEnumerator.b("嘽㐿㙁㑃籅杇敉㽋ⵍ㡏㝑㥓㝕⭗瑙㍛⹝՟ౡᱣ\u0b65ѧ౩\u036bᱭᵯ፱sյ噷ᕹ\u0e7b\u197d꽿\ue681\uf683\ue785ﾇ\ue389\ue28b\ue98dﶏﺑ뮓꒕ꢗꪙꪛ놝쎟쪡얣풥\udca7", num));
		XLSXRadarStyle pivotChartType = (XLSXRadarStyle)A_1.PivotChartType;
		spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("䰽ℿ♁╃㑅ᭇ㹉㕋≍㕏", num), pivotChartType.ToString());
	}

	// Token: 0x0600552C RID: 21804 RVA: 0x00361E2C File Offset: 0x00360E2C
	private int ᜈ(XmlWriter A_0, XlsChart A_1, XlsChartSerie A_2)
	{
		int num = 9;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_003C;
			case 1:
				goto IL_008B;
			case 3:
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				goto IL_00A1;
			}
			for (;;)
			{
				if (true)
				{
				}
				if (A_0 == null)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0068;
				}
			}
			num2 = 0;
			continue;
			IL_0068:
			if (false)
			{
			}
			num2 = 3;
		}
		IL_003C:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠾㍀⩂ㅄ≆㭈", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("尾⥀≂㝄㍆", num));
		IL_00A1:
		A_0.WriteStartElement(RecordTableEnumerator.b("䴾\u2040❂⑄㕆\u0a48⍊ⱌ㵎═", num), RecordTableEnumerator.b("圾㕀㝂㕄絆晈摊㹌ⱎ㥐㙒㡔㙖⩘畚㉜⽞Ѡ\u0d62ᵤ੦ը൪ɬᵮᱰቲŴѶ坸ᑺ\u0f7c\u187e꺀\ue782\uf784\ue686ﺈ\ue28a\ue38c\ue88eﲐﾒ몔ꖖꦘꮚꮜ낞슠쮢쒤햦\udda8", num));
		XLSXRadarStyle serieType = (XLSXRadarStyle)A_2.SerieType;
		spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("䴾\u2040❂⑄㕆ᩈ㽊㑌⍎㑐", num), serieType.ToString());
		this.ᜌ(A_0, A_2);
		int num3 = this.ᜀ(A_0, A_1, A_2, new spr\u2541.ᜀ(this.ᜆ));
		this.\u1716(A_0, A_1, A_2);
		A_0.WriteEndElement();
		return num3;
	}

	// Token: 0x0600552D RID: 21805 RVA: 0x00361F50 File Offset: 0x00360F50
	private int ᜇ(XmlWriter A_0, XlsChart A_1, XlsChartSerie A_2)
	{
		int num = 6;
		int num2 = 3;
		for (;;)
		{
			IL_0013:
			switch (num2)
			{
			case 0:
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				goto IL_0099;
			case 1:
				goto IL_0083;
			case 2:
				goto IL_0034;
			}
			while (A_0 != null)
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
					num2 = 0;
					goto IL_0013;
				}
			}
			num2 = 2;
		}
		IL_0034:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬻䰽⤿㙁⅃㑅", num));
		IL_0083:
		throw new ArgumentNullException(RecordTableEnumerator.b("弻嘽ℿぁぃ", num));
		IL_0099:
		if (true)
		{
		}
		A_0.WriteStartElement(RecordTableEnumerator.b("伻崽ℿ㙁ぃ⍅㩇\u0949\u244b⽍≏♑", num), RecordTableEnumerator.b("吻䨽㐿㉁繃楅杇㥉⽋♍㕏㽑㕓╕癗㕙ⱛ㭝\u0e5f\u1a61\u0963\u0a65\u0e67թṫ\u036dᅯٱݳ塵\u1777ࡹ᭻兽\ue47f\uf081\ue583\uf185\ue187\ue489\ueb8b\ue38dﲏ붑ꚓꚕꢗ겙뎛ﶝ좟쎡횣튥", num));
		XLSXScatterStyle serieType = (XLSXScatterStyle)A_2.SerieType;
		spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("伻崽ℿ㙁ぃ⍅㩇᥉㡋㝍㱏㝑", num), serieType.ToString());
		this.ᜌ(A_0, A_2);
		int num3 = this.ᜀ(A_0, A_1, A_2, new spr\u2541.ᜀ(this.ᜇ));
		this.ᜀ(A_0, A_1, A_2);
		this.\u1716(A_0, A_1, A_2);
		A_0.WriteEndElement();
		return num3;
	}

	// Token: 0x0600552E RID: 21806 RVA: 0x00362080 File Offset: 0x00361080
	private void ᜄ(XmlWriter A_0, XlsChart A_1)
	{
		int num = 19;
		int num2 = 0;
		for (;;)
		{
			IL_0013:
			switch (num2)
			{
			case 1:
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				goto IL_00A1;
			case 2:
				goto IL_008B;
			case 3:
				goto IL_0034;
			}
			while (A_0 != null)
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
					num2 = 1;
					goto IL_0013;
				}
			}
			num2 = 3;
		}
		IL_0034:
		throw new ArgumentNullException(RecordTableEnumerator.b("㹈㥊\u244c㭎㑐⅒", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("⩈⍊ⱌ㵎═", num));
		IL_00A1:
		A_0.WriteStartElement(RecordTableEnumerator.b("㥈≊⡌\u0c4e㥐㉒❔⍖", num), RecordTableEnumerator.b("ⅈ㽊㥌㽎歐籒穔\u2456㩘㍚㡜㉞`\u1062䭤ࡦᥨ\u0e6a\u036cᝮᱰὲ፴ᡶ\u0b78ᙺᱼ\u0b7e\uf280궂\uea84\uf586\uee88ꒊ\ue98cﶎ\uf090\ue492ﲔ練ﺘ\uf69a\uf19c낞鎠鎢閤醦蚨좪얬캮쎰잲", num));
		spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("㽈⩊㽌㙎ቐ㱒㥔㡖⭘⡚", num), true);
	}

	// Token: 0x0600552F RID: 21807 RVA: 0x00362168 File Offset: 0x00361168
	private int ᜆ(XmlWriter A_0, XlsChart A_1, XlsChartSerie A_2)
	{
		int num = 3;
		int num2 = 1;
		for (;;)
		{
			IL_0013:
			switch (num2)
			{
			case 0:
				goto IL_008B;
			case 2:
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				goto IL_00A1;
			case 3:
				goto IL_0034;
			}
			while (A_0 != null)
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
					num2 = 2;
					goto IL_0013;
				}
			}
			num2 = 3;
		}
		IL_0034:
		throw new ArgumentNullException(RecordTableEnumerator.b("丸䤺吼䬾⑀ㅂ", num));
		IL_008B:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("娸区尼䴾㕀", num));
		IL_00A1:
		A_0.WriteStartElement(RecordTableEnumerator.b("䤸刺堼簾⥀≂㝄㍆", num), RecordTableEnumerator.b("儸伺䤼伾筀求橄㑆⩈⍊⡌≎ぐ⁒答㡖⥘㹚㍜❞ౠར\u0364ࡦ᭨٪౬\u1b6eɰ嵲\u1a74նṸ呺\u197cൾ\ue080\uf482\uec84\ue986\uee88\ue68a\ue18cꂎꎐꎒꖔꆖ뚘\uf89a\uf59cﺞ펠힢", num));
		int num3 = this.ᜁ(A_0, A_1, A_2);
		IChartFormat options = A_2.Format.Options;
		int firstSliceAngle = options.FirstSliceAngle;
		spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("弸刺似䰾㕀၂⥄⹆⩈⹊\u0c4cⅎ㙐", num), firstSliceAngle.ToString());
		A_0.WriteEndElement();
		return num3;
	}

	// Token: 0x06005530 RID: 21808 RVA: 0x00362278 File Offset: 0x00361278
	private void ᜃ(XmlWriter A_0, XlsChart A_1)
	{
		int num = 2;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_003C;
			case 2:
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				goto IL_00A1;
			case 3:
				goto IL_008B;
			}
			for (;;)
			{
				if (true)
				{
				}
				if (A_0 == null)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0068;
				}
			}
			num2 = 1;
			continue;
			IL_0068:
			if (false)
			{
			}
			num2 = 2;
		}
		IL_003C:
		throw new ArgumentNullException(RecordTableEnumerator.b("伷䠹唻䨽┿ぁ", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("嬷刹崻䰽㐿", num));
		IL_00A1:
		A_0.WriteStartElement(RecordTableEnumerator.b("䠷匹夻ഽпŁⱃ❅㩇㹉", num), RecordTableEnumerator.b("倷丹䠻丽稿流歃㕅⭇≉⥋⍍ㅏ⅑穓㥕⡗㽙㉛♝ൟ\u0e61ɣ॥\u1a67ݩ൫\u1a6d\u036f山\u1b73ѵί啹\u187b౽\ue17f\uf581\ued83\ue885\uef87\ue789\ue08bꆍꊏꊑ꒓ꂕ랗蓮\uf49bﾝ튟횡", num));
		spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("丷嬹主䜽\u033fⵁ⡃⥅㩇㥉", num), true);
	}

	// Token: 0x06005531 RID: 21809 RVA: 0x00362360 File Offset: 0x00361360
	private int ᜅ(XmlWriter A_0, XlsChart A_1, XlsChartSerie A_2)
	{
		int num = 16;
		if (true)
		{
		}
		int num2 = 2;
		for (;;)
		{
			IL_001B:
			switch (num2)
			{
			case 0:
				goto IL_003C;
			case 1:
				goto IL_008B;
			case 3:
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				goto IL_00A1;
			}
			while (A_0 != null)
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
					num2 = 3;
					goto IL_001B;
				}
			}
			num2 = 0;
		}
		IL_003C:
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅅ㩇⍉㡋⭍≏", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("╅⁇⭉㹋㩍", num));
		IL_00A1:
		A_0.WriteStartElement(RecordTableEnumerator.b("㙅ⅇ⽉罋\u0a4dፏ㩑㕓\u2455ⱗ", num), RecordTableEnumerator.b("⹅㱇㹉㱋瑍罏絑❓㕕し㽙ㅛ㽝\u135f䱡\u0b63ᙥ൧ѩᑫ\u036dᱯᑱ\u1b73ѵᕷ᭹ࡻൽ깿\ued81\uf683\ue185ꞇ\uee89ﺋ\uef8d\ue78fﮑ望\uf195\uf597\uf699뎛겝邟銡銣覥쮧슩춫\udcad쒯", num));
		int num3 = this.ᜁ(A_0, A_1, A_2);
		A_0.WriteEndElement();
		return num3;
	}

	// Token: 0x06005532 RID: 21810 RVA: 0x00362444 File Offset: 0x00361444
	private void ᜂ(XmlWriter A_0, XlsChart A_1)
	{
		int num = 2;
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
				A_0.WriteStartElement(RecordTableEnumerator.b("圷尹氻圽┿Łⱃ❅㩇㹉", num), RecordTableEnumerator.b("倷丹䠻丽稿流歃㕅⭇≉⥋⍍ㅏ⅑穓㥕⡗㽙㉛♝ൟ\u0e61ɣ॥\u1a67ݩ൫\u1a6d\u036f山\u1b73ѵί啹\u187b౽\ue17f\uf581\ued83\ue885\uef87\ue789\ue08bꆍꊏꊑ꒓ꂕ랗蓮\uf49bﾝ튟횡", num));
				num2 = 7;
				continue;
			case 1:
				goto IL_00E6;
			case 2:
				goto IL_0047;
			case 4:
				goto IL_0051;
			case 5:
				num2 = 4;
				continue;
			case 6:
				goto IL_00BD;
			case 7:
				if (true)
				{
				}
				if (A_1.PivotChartType != ExcelChartType.PieOfPie)
				{
					num2 = 5;
					continue;
				}
				num2 = 6;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 2;
			}
			else
			{
				num2 = 0;
			}
		}
		IL_0047:
		throw new ArgumentNullException(RecordTableEnumerator.b("伷䠹唻䨽┿ぁ", num));
		IL_0051:
		string text = RecordTableEnumerator.b("娷嬹主", num);
		goto IL_013A;
		IL_00BD:
		text = RecordTableEnumerator.b("䠷匹夻", num);
		goto IL_013A;
		IL_00E6:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_00BD;
		default:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("嬷刹崻䰽㐿", num));
		}
		IL_013A:
		string text2 = text;
		spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("圷尹氻圽┿ᙁ㵃㙅ⵇ", num), text2);
		spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("丷嬹主䜽\u033fⵁ⡃⥅㩇㥉", num), true);
	}

	// Token: 0x06005533 RID: 21811 RVA: 0x003625B8 File Offset: 0x003615B8
	private int ᜄ(XmlWriter A_0, XlsChart A_1, XlsChartSerie A_2)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			int num2 = 9;
			IChartFormat options;
			int num3;
			for (;;)
			{
				string text;
				int splitValue;
				switch (num2)
				{
				case 0:
					goto IL_00C6;
				case 1:
					goto IL_0061;
				case 2:
					text = RecordTableEnumerator.b("弼帾㍀", num);
					goto IL_014F;
				case 3:
					if (A_2.SerieType != ExcelChartType.PieOfPie)
					{
						num2 = 5;
						continue;
					}
					num2 = 4;
					continue;
				case 4:
					text = RecordTableEnumerator.b("䴼嘾⑀", num);
					goto IL_014F;
				case 5:
					num2 = 2;
					continue;
				case 6:
				{
					XLSXSplitType splitType = (XLSXSplitType)options.SplitType;
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("丼伾ⵀ⩂ㅄፆえ㭊⡌", num), splitType.ToString());
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("丼伾ⵀ⩂ㅄᝆ♈㡊", num), splitValue.ToString());
					num2 = 7;
					continue;
				}
				case 7:
					goto IL_011A;
				case 8:
					if (A_1 == null)
					{
						num2 = 0;
						continue;
					}
					if (true)
					{
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("刼夾ᅀ⩂⁄цⅈ⩊㽌㭎", num), RecordTableEnumerator.b("唼䬾㕀㍂罄框晈㡊⹌❎㑐㹒㑔\u2456睘㑚ⵜ㩞འ᭢ࡤ୦ཨѪὬɮၰݲٴ奶ᙸॺ\u1a7c偾\ue580\uf182\ue484\uf086\ue088\ue58a\uea8c\ue28e\ufd90벒ꞔꞖꦘ궚늜ﲞ즠슢\ud7a4펦", num));
					num2 = 3;
					continue;
				case 10:
					if (splitValue != 0)
					{
						num2 = 6;
						continue;
					}
					goto IL_022D;
				}
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				num2 = 8;
				continue;
				IL_014F:
				string text2 = text;
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("刼夾ᅀ⩂⁄ፆえ㭊⡌", num), text2);
				num3 = this.ᜁ(A_0, A_1, A_2);
				options = A_2.Format.Options;
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("娼帾ㅀᑂⱄ⍆㵈⍊", num), options.GapWidth.ToString());
				splitValue = options.SplitValue;
				num2 = 10;
			}
			IL_0061:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_011A:
				goto IL_022D;
			default:
				if (false)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("䨼䴾⡀㝂⁄㕆", num));
			}
			IL_00C6:
			throw new ArgumentNullException(RecordTableEnumerator.b("帼圾\u2040ㅂㅄ", num));
			IL_022D:
			spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("丼娾≀ⱂ⭄⍆᥈≊⡌ᱎ㡐⥒ご", num), options.PieSecondSize.ToString());
			A_0.WriteElementString(RecordTableEnumerator.b("丼娾㍀གⱄ⥆ⱈ㡊", num), RecordTableEnumerator.b("唼䬾㕀㍂罄框晈㡊⹌❎㑐㹒㑔\u2456睘㑚ⵜ㩞འ᭢ࡤ୦ཨѪὬɮၰݲٴ奶ᙸॺ\u1a7c偾\ue580\uf182\ue484\uf086\ue088\ue58a\uea8c\ue28e\ufd90벒ꞔꞖꦘ궚늜ﲞ즠슢\ud7a4펦", num), string.Empty);
			A_0.WriteEndElement();
			return num3;
		}
		}
	}

	// Token: 0x06005534 RID: 21812 RVA: 0x00362844 File Offset: 0x00361844
	private int ᜃ(XmlWriter A_0, XlsChart A_1, XlsChartSerie A_2)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			int num2 = 6;
			XlsChartSeries xlsChartSeries;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					XlsChartFormat xlsChartFormat;
					if (xlsChartFormat.IsChartChartLine)
					{
						num2 = 7;
						continue;
					}
					goto IL_01FF;
				}
				case 1:
				{
					XlsChartFormat xlsChartFormat;
					if (xlsChartFormat.LineStyle != DropLineStyleType.HiLow)
					{
						goto IL_01FF;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C9;
					default:
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					break;
				}
				case 2:
					goto IL_00E9;
				case 3:
					goto IL_0071;
				case 4:
					A_0.WriteElementString(RecordTableEnumerator.b("倷匹瀻儽㜿แⵃ⡅ⵇ㥉", num), RecordTableEnumerator.b("倷丹䠻丽稿流歃㕅⭇≉⥋⍍ㅏ⅑穓㥕⡗㽙㉛♝ൟ\u0e61ɣ॥\u1a67ݩ൫\u1a6d\u036f山\u1b73ѵί啹\u187b౽\ue17f\uf581\ued83\ue885\uef87\ue789\ue08bꆍꊏꊑ꒓ꂕ랗蓮\uf49bﾝ튟횡", num), string.Empty);
					num2 = 10;
					continue;
				case 5:
				{
					if (A_1 == null)
					{
						num2 = 2;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("䬷丹医崽⬿Łⱃ❅㩇㹉", num), RecordTableEnumerator.b("倷丹䠻丽稿流歃㕅⭇≉⥋⍍ㅏ⅑穓㥕⡗㽙㉛♝ൟ\u0e61ɣ॥\u1a67ݩ൫\u1a6d\u036f山\u1b73ѵί啹\u187b౽\ue17f\uf581\ued83\ue885\uef87\ue789\ue08bꆍꊏꊑ꒓ꂕ랗蓮\uf49bﾝ튟횡", num));
					xlsChartSeries = A_1.Series;
					int num3 = 0;
					int count = xlsChartSeries.Count;
					num2 = 8;
					continue;
				}
				case 7:
					num2 = 1;
					continue;
				case 8:
					goto IL_0145;
				case 9:
				{
					int num3;
					int count;
					if (num3 >= count)
					{
						num2 = 12;
						continue;
					}
					XlsChartSerie xlsChartSerie = (XlsChartSerie)xlsChartSeries[num3];
					this.ᜈ(A_0, xlsChartSerie);
					num3++;
					num2 = 11;
					continue;
				}
				case 10:
					goto IL_01A6;
				case 11:
					goto IL_00C9;
				case 12:
				{
					XlsChartFormat xlsChartFormat = A_1.PrimaryFormats[0];
					num2 = 0;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 5;
				continue;
				IL_0145:
				num2 = 9;
				continue;
				IL_00C9:
				goto IL_0145;
			}
			IL_0071:
			throw new ArgumentNullException(RecordTableEnumerator.b("伷䠹唻䨽┿ぁ", num));
			IL_00E9:
			throw new ArgumentNullException(RecordTableEnumerator.b("嬷刹崻䰽㐿", num));
			IL_01A6:
			IL_01FF:
			this.ᜀ(A_0, A_1, A_2);
			this.\u1716(A_0, A_1, A_2);
			A_0.WriteEndElement();
			return xlsChartSeries.Count;
		}
		}
	}

	// Token: 0x06005535 RID: 21813 RVA: 0x00362A70 File Offset: 0x00361A70
	private void ᜁ(XmlWriter A_0, XlsChart A_1)
	{
		int num = 17;
		int num2 = 2;
		for (;;)
		{
			IL_0013:
			switch (num2)
			{
			case 0:
				goto IL_008B;
			case 1:
				goto IL_0034;
			case 3:
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				goto IL_00A1;
			}
			while (A_0 != null)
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
					num2 = 3;
					goto IL_0013;
				}
			}
			num2 = 1;
		}
		IL_0034:
		throw new ArgumentNullException(RecordTableEnumerator.b("う㭈≊㥌⩎⍐", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("⑆ⅈ⩊㽌㭎", num));
		IL_00A1:
		A_0.WriteStartElement(RecordTableEnumerator.b("⍆♈㹊⩌❎㽐♒⅔ᑖㅘ㩚⽜⭞", num), RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢\u0a64ᝦ౨ժᕬɮᵰᕲ\u1a74նᑸ\u1a7aॼ౾꾀\uec82\uf784\ue086Ꚉ\uef8aﾌ\uee8e\ue690朗ﮔ\uf096\uf498\uf79a늜궞醠鎢鎤袦쪨쎪첬\uddae얰", num));
		spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("ㅆ⡈㥊㑌\u0c4e㹐㽒㩔╖⩘", num), true);
		spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("⽆♈❊⡌ᱎ㡐⥒ご", num), RecordTableEnumerator.b("牆祈", num));
	}

	// Token: 0x06005536 RID: 21814 RVA: 0x00362B78 File Offset: 0x00361B78
	private int ᜂ(XmlWriter A_0, XlsChart A_1, XlsChartSerie A_2)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num2 = 0;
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
					switch (num2)
					{
					case 1:
						goto IL_006B;
					case 2:
						if (A_1 == null)
						{
							if (true)
							{
							}
							num2 = 3;
							continue;
						}
						goto IL_00B4;
					case 3:
						goto IL_009E;
					}
					break;
				}
				if (A_0 == null)
				{
					num2 = 1;
				}
				else
				{
					num2 = 2;
				}
			}
			IL_006B:
			throw new ArgumentNullException(RecordTableEnumerator.b("㜿ぁⵃ㉅ⵇ㡉", num));
			IL_009E:
			throw new ArgumentNullException(RecordTableEnumerator.b("⌿⩁╃㑅㱇", num));
			IL_00B4:
			A_0.WriteStartElement(RecordTableEnumerator.b("\u243fⵁㅃⅅ⁇⑉㥋㩍ፏ㩑㕓\u2455ⱗ", num), RecordTableEnumerator.b("⠿㙁ぃ㙅片敉捋㵍㍏㩑ㅓ㭕㥗⥙牛ㅝ\u105fݡ\u0a63ṥէ٩੫ŭɯάᕳɵ୷呹፻౽\ue77f궁\ue083\uf485\ue987ﶉ\ue58b\ue08d\uf78fﾑ\uf893릕ꪗꪙ겛ꢝ辟송첣장\udaa7\udea9", num));
			int num3 = this.ᜁ(A_0, A_1, A_2);
			IChartFormat options = A_2.Format.Options;
			int firstSliceAngle = options.FirstSliceAngle;
			spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("☿⭁㙃㕅㱇᥉⁋❍㍏㝑ᕓ㡕㽗", num), firstSliceAngle.ToString());
			int doughnutHoleSize = options.DoughnutHoleSize;
			spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("⠿ⵁ⡃⍅ᭇ⍉㙋⭍", num), doughnutHoleSize.ToString());
			A_0.WriteEndElement();
			return num3;
		}
		}
	}

	// Token: 0x06005537 RID: 21815 RVA: 0x00362CBC File Offset: 0x00361CBC
	private int ᜁ(XmlWriter A_0, XlsChart A_1, XlsChartSerie A_2)
	{
		int num = 10;
		int num2 = 2;
		for (;;)
		{
			IL_001B:
			switch (num2)
			{
			case 0:
				goto IL_008B;
			case 1:
				goto IL_003C;
			case 2:
				if (true)
				{
				}
				break;
			case 3:
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				goto IL_00A1;
			}
			while (A_0 != null)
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
					num2 = 3;
					goto IL_001B;
				}
			}
			num2 = 1;
		}
		IL_003C:
		throw new ArgumentNullException(RecordTableEnumerator.b("㜿ぁⵃ㉅ⵇ㡉", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("⌿⩁╃㑅㱇", num));
		IL_00A1:
		this.ᜌ(A_0, A_2);
		return this.ᜀ(A_0, A_1, A_2, new spr\u2541.ᜀ(this.ᜊ));
	}

	// Token: 0x06005538 RID: 21816 RVA: 0x00362D88 File Offset: 0x00361D88
	private void ᜀ(XmlWriter A_0, IChartDataLabels A_1, XlsChartSerie A_2)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			XlsChart parentChart;
			for (;;)
			{
				XlsChartDataPointsCollection xlsChartDataPointsCollection;
				switch (num2)
				{
				case 1:
					goto IL_0284;
				case 2:
					try
					{
						num2 = 8;
						for (;;)
						{
							switch (num2)
							{
							case 0:
							{
								IEnumerator enumerator;
								if (!enumerator.MoveNext())
								{
									num2 = 6;
									continue;
								}
								XlsChartDataPoint xlsChartDataPoint = (XlsChartDataPoint)enumerator.Current;
								goto IL_00D0;
							}
							case 1:
								num2 = 7;
								continue;
							case 2:
								goto IL_015B;
							case 3:
							{
								XlsChartDataPoint xlsChartDataPoint;
								this.ᜀ(A_0, xlsChartDataPoint.DataLabels, xlsChartDataPoint.Index, parentChart);
								num2 = 5;
								continue;
							}
							case 4:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00D0;
								default:
								{
									if (false)
									{
									}
									XlsChartDataPoint xlsChartDataPoint;
									if (!xlsChartDataPoint.IsDefault)
									{
										num2 = 1;
										continue;
									}
									break;
								}
								}
								break;
							case 6:
								num2 = 2;
								continue;
							case 7:
							{
								XlsChartDataPoint xlsChartDataPoint;
								if (xlsChartDataPoint.HasDataLabels)
								{
									num2 = 3;
									continue;
								}
								break;
							}
							}
							goto IL_00A3;
							IL_00D0:
							num2 = 4;
							continue;
							IL_012D:
							num2 = 0;
							continue;
							IL_00A3:
							goto IL_012D;
						}
						IL_015B:
						goto IL_0223;
					}
					finally
					{
						for (;;)
						{
							IEnumerator enumerator;
							IDisposable disposable = enumerator as IDisposable;
							num2 = 0;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									if (disposable != null)
									{
										num2 = 2;
										continue;
									}
									goto IL_01A7;
								case 1:
									goto IL_01A5;
								case 2:
									disposable.Dispose();
									num2 = 1;
									continue;
								}
								break;
							}
						}
						IL_01A5:
						IL_01A7:;
					}
					goto IL_01A8;
				case 3:
					goto IL_02F6;
				case 4:
					if (xlsChartDataPointsCollection.DeninedDPCount > 0)
					{
						num2 = 6;
						continue;
					}
					goto IL_0223;
				case 5:
					goto IL_0068;
				case 6:
				{
					IEnumerator enumerator = xlsChartDataPointsCollection.GetEnumerator();
					num2 = 2;
					continue;
				}
				case 7:
					if (A_1 == null)
					{
						num2 = 9;
						continue;
					}
					num2 = 8;
					continue;
				case 8:
					if (A_2 == null)
					{
						num2 = 3;
						continue;
					}
					goto IL_01A8;
				case 9:
					goto IL_0221;
				case 10:
					if ((A_2.DataPoints.DefaultDataPoint.DataLabels as XlsChartDataLabels).NumberFormat != null)
					{
						num2 = 11;
						continue;
					}
					goto IL_02F8;
				case 11:
					this.ᜍ(A_0, A_2);
					num2 = 1;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 5;
					continue;
				}
				num2 = 7;
				continue;
				IL_01A8:
				A_0.WriteStartElement(RecordTableEnumerator.b("\u243fแ♃⩅㭇", num), RecordTableEnumerator.b("⠿㙁ぃ㙅片敉捋㵍㍏㩑ㅓ㭕㥗⥙牛ㅝ\u105fݡ\u0a63ṥէ٩੫ŭɯάᕳɵ୷呹፻౽\ue77f궁\ue083\uf485\ue987ﶉ\ue58b\ue08d\uf78fﾑ\uf893릕ꪗꪙ겛ꢝ辟송첣장\udaa7\udea9", num));
				parentChart = A_2.ParentChart;
				xlsChartDataPointsCollection = (XlsChartDataPointsCollection)A_2.DataPoints;
				num2 = 4;
				continue;
				IL_0223:
				num2 = 10;
			}
			IL_0068:
			throw new ArgumentNullException(RecordTableEnumerator.b("㜿ぁⵃ㉅ⵇ㡉", num));
			IL_0221:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("\u243f⍁ぃ❅ч⭉⹋⭍㱏⅑", num));
			IL_0284:
			goto IL_02F8;
			IL_02F6:
			throw new ArgumentNullException(RecordTableEnumerator.b("㌿❁㙃⽅ⵇ㥉", num));
			IL_02F8:
			this.ᜀ(A_0, A_1, parentChart);
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06005539 RID: 21817 RVA: 0x003630AC File Offset: 0x003620AC
	private void ᜍ(XmlWriter A_0, XlsChartSerie A_1)
	{
		int num = 18;
		int num2 = 0;
		for (;;)
		{
			IL_0013:
			switch (num2)
			{
			case 1:
				goto IL_008B;
			case 2:
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				goto IL_00A1;
			case 3:
				goto IL_0034;
			}
			while (A_0 != null)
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
					num2 = 2;
					goto IL_0013;
				}
			}
			num2 = 3;
		}
		IL_0034:
		throw new ArgumentNullException(RecordTableEnumerator.b("㽇㡉╋㩍㕏⁑", num));
		IL_008B:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("㭇⽉㹋❍㕏⅑", num));
		IL_00A1:
		A_0.WriteStartElement(RecordTableEnumerator.b("♇㽉⅋ࡍ㵏♑", num), RecordTableEnumerator.b("⁇㹉㡋㹍橏絑筓╕㭗㉙㥛㍝şᅡ䩣॥ᡧཀྵɫ᙭ᵯṱታ\u1975\u0a77\u1779ᵻ\u0a7d\uf37f겁\ueb83\uf485\uef87ꖉ\ue88bﲍ\uf18f\ue591ﶓ\uf895ﾗ\uf799\uf09b놝銟銡钣邥螧즩쒫쾭슯욱", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("⹇╉㹋⍍ㅏ♑\u1753㥕㱗㽙", num), (A_1.DataPoints.DefaultDataPoint.DataLabels as XlsChartDataLabels).NumberFormat);
		A_0.WriteEndElement();
	}

	// Token: 0x0600553A RID: 21818 RVA: 0x003631B0 File Offset: 0x003621B0
	private void ᜀ(XmlWriter A_0, IChartDataLabels A_1, int A_2, XlsChart A_3)
	{
		int num = 8;
		int num2 = 8;
		for (;;)
		{
			sprᮟ sprᮟ;
			switch (num2)
			{
			case 0:
				if (A_1 == null)
				{
					goto IL_00F4;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("娽\u0c3f⁁⡃", num), RecordTableEnumerator.b("嘽㐿㙁㑃籅杇敉㽋ⵍ㡏㝑㥓㝕⭗瑙㍛⹝՟ౡᱣ\u0b65ѧ౩\u036bᱭᵯ፱sյ噷ᕹ\u0e7b\u197d꽿\ue681\uf683\ue785ﾇ\ue389\ue28b\ue98dﶏﺑ뮓꒕ꢗꪙꪛ놝쎟쪡얣풥\udca7", num));
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("圽\u243f㩁", num), A_2.ToString());
				num2 = 2;
				continue;
			case 1:
				goto IL_016B;
			case 2:
				if ((A_1 as XlsChartDataLabels).IsDelete)
				{
					num2 = 3;
					continue;
				}
				goto IL_016B;
			case 3:
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("娽┿⹁⅃㉅ⵇ", num), true);
				num2 = 1;
				continue;
			case 4:
				goto IL_00FF;
			case 5:
				if (!string.IsNullOrEmpty(sprᮟ.Text))
				{
					num2 = 6;
					continue;
				}
				goto IL_01AE;
			case 6:
			{
				XlsWorkbook parentWorkbook = A_3.ParentWorkbook;
				spr\u1CFF.ᜁ(A_0, sprᮟ);
				spr\u1CFF.ᜂ(A_0, sprᮟ, parentWorkbook, 10.0);
				num2 = 7;
				continue;
			}
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00F4;
				default:
					goto IL_014F;
				}
				break;
			case 8:
				if (true)
				{
				}
				break;
			case 9:
				goto IL_0057;
			}
			if (A_0 == null)
			{
				num2 = 9;
				continue;
			}
			num2 = 0;
			continue;
			IL_00F4:
			num2 = 4;
			continue;
			IL_016B:
			sprᮟ = A_1 as sprᮟ;
			num2 = 5;
		}
		IL_0057:
		throw new ArgumentNullException(RecordTableEnumerator.b("䤽㈿⭁ぃ⍅㩇", num));
		IL_00FF:
		throw new ArgumentNullException(RecordTableEnumerator.b("娽ℿ㙁╃\u0a45⥇⡉⥋≍⍏", num));
		IL_014F:
		if (false)
		{
		}
		IL_01AE:
		this.ᜀ(A_0, A_1, A_3);
		A_0.WriteEndElement();
	}

	// Token: 0x0600553B RID: 21819 RVA: 0x0036337C File Offset: 0x0036237C
	private void ᜀ(XmlWriter A_0, IChartDataLabels A_1, XlsChart A_2)
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			int num2 = 36;
			for (;;)
			{
				DataLabelPositionType position;
				string delimiter;
				switch (num2)
				{
				case 0:
					goto IL_042E;
				case 1:
					num2 = 14;
					continue;
				case 2:
					goto IL_0480;
				case 3:
					goto IL_018D;
				case 4:
					if (!A_1.HasCategoryName)
					{
						num2 = 1;
						continue;
					}
					goto IL_0655;
				case 5:
					num2 = 17;
					continue;
				case 6:
					if (A_2.DestinationType == ExcelChartType.ScatterLineMarkers)
					{
						num2 = 39;
						continue;
					}
					goto IL_03DE;
				case 7:
					num2 = 56;
					continue;
				case 8:
				{
					XLSXDataLabelPos xlsxdataLabelPos = (XLSXDataLabelPos)position;
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("匶甸夺儼漾⹀あ", num), xlsxdataLabelPos.ToString());
					num2 = 3;
					continue;
				}
				case 9:
					if (position != DataLabelPositionType.Automatic)
					{
						num2 = 8;
						continue;
					}
					goto IL_018D;
				case 10:
					if (A_2.DestinationType == ExcelChartType.ScatterLineMarkers)
					{
						num2 = 21;
						continue;
					}
					goto IL_0741;
				case 11:
					goto IL_0268;
				case 12:
					num2 = 16;
					continue;
				case 13:
					if (A_2.DestinationType == ExcelChartType.ScatterLineMarkers)
					{
						num2 = 41;
						continue;
					}
					goto IL_0480;
				case 14:
					if (A_2.DestinationType == ExcelChartType.ScatterLineMarkers)
					{
						num2 = 27;
						continue;
					}
					goto IL_0268;
				case 15:
					goto IL_03B3;
				case 16:
					if (!A_1.HasLegendKey)
					{
						num2 = 43;
						continue;
					}
					goto IL_03B3;
				case 17:
					if (!A_1.HasPercentage)
					{
						num2 = 46;
						continue;
					}
					goto IL_05BC;
				case 18:
					goto IL_038C;
				case 19:
					if (A_2.IsChartPie)
					{
						num2 = 7;
						continue;
					}
					goto IL_06D1;
				case 20:
					num2 = 50;
					continue;
				case 21:
					goto IL_020D;
				case 22:
					num2 = 4;
					continue;
				case 23:
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("䐶儸吺䨼猾⑀≂⅄≆㭈\u074a\u244cⅎ㑐⁒", num), A_2.XlsChartFormat.IsShowLeaderLines);
					num2 = 25;
					continue;
				case 24:
					num2 = 31;
					continue;
				case 25:
					goto IL_06D1;
				case 26:
					if (!(A_1 as XlsChartDataLabels).ᜉ)
					{
						num2 = 24;
						continue;
					}
					goto IL_031B;
				case 27:
					goto IL_0655;
				case 28:
					if (A_2.XlsChartFormat.IsShowLeaderLines)
					{
						num2 = 23;
						continue;
					}
					goto IL_06D1;
				case 29:
					num2 = 48;
					continue;
				case 30:
					if (!(A_1 as XlsChartDataLabels).ᜋ)
					{
						num2 = 22;
						continue;
					}
					goto IL_0655;
				case 31:
					if (!A_1.HasValue)
					{
						num2 = 29;
						continue;
					}
					goto IL_031B;
				case 32:
					goto IL_0136;
				case 33:
					num2 = 28;
					continue;
				case 34:
					if (!(A_1 as XlsChartDataLabels).ᜊ)
					{
						num2 = 20;
						continue;
					}
					goto IL_01BA;
				case 35:
					goto IL_0741;
				case 37:
				{
					if (A_1 == null)
					{
						num2 = 45;
						continue;
					}
					spr\u1CFF.ᜀ(A_0, (A_1 as XlsChartDataLabels).FrameFormat, A_2, false);
					bool flag = ((XlsChartDataLabels)A_1).ParagraphType == ChartParagraphType.Default;
					num2 = 60;
					continue;
				}
				case 38:
					if (delimiter != null)
					{
						num2 = 49;
						continue;
					}
					return;
				case 39:
					goto IL_01BA;
				case 40:
					if (!(A_1 as XlsChartDataLabels).ᜎ)
					{
						num2 = 55;
						continue;
					}
					goto IL_020D;
				case 41:
					goto IL_05BC;
				case 42:
					num2 = 10;
					continue;
				case 43:
					num2 = 58;
					continue;
				case 44:
					goto IL_04AD;
				case 45:
					goto IL_0602;
				case 46:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_06FB;
					default:
						if (false)
						{
						}
						num2 = 13;
						continue;
					}
					break;
				case 47:
					if (!(A_1 as XlsChartDataLabels).ᜍ)
					{
						num2 = 12;
						continue;
					}
					goto IL_03B3;
				case 48:
					if (A_2.DestinationType == ExcelChartType.ScatterLineMarkers)
					{
						num2 = 59;
						continue;
					}
					goto IL_042E;
				case 49:
					A_0.WriteElementString(RecordTableEnumerator.b("䐶尸䬺尼䴾\u2040㝂⩄㕆", num), RecordTableEnumerator.b("弶䴸伺䴼Ծ湀求㙄⑆ⅈ⹊⁌⹎≐絒㩔❖㱘㕚╜㉞ൠբ\u0a64ᕦѨ੪ᥬᱮ彰ᱲݴၶ噸ὺ\u0f7cṾ\uf680\uea82\ueb84\ue086\ue488\ue78aꊌ붎ꆐꎒꎔ뢖滛\uf39aﲜ\ued9e햠", num), delimiter);
					num2 = 52;
					continue;
				case 50:
					if (!A_1.HasSeriesName)
					{
						num2 = 53;
						continue;
					}
					goto IL_01BA;
				case 51:
					if (!A_1.HasBubbleSize)
					{
						num2 = 42;
						continue;
					}
					goto IL_020D;
				case 52:
					goto IL_0316;
				case 53:
					num2 = 6;
					continue;
				case 54:
					if (!(A_1 as XlsChartDataLabels).ᜌ)
					{
						num2 = 5;
						continue;
					}
					goto IL_05BC;
				case 55:
					num2 = 51;
					continue;
				case 56:
					if (A_2.ChartType != ExcelChartType.PieOfPie)
					{
						num2 = 33;
						continue;
					}
					goto IL_06D1;
				case 57:
					goto IL_03DE;
				case 58:
					if (A_2.DestinationType == ExcelChartType.ScatterLineMarkers)
					{
						num2 = 15;
						continue;
					}
					goto IL_04AD;
				case 59:
					goto IL_031B;
				case 60:
				{
					bool flag;
					if (flag)
					{
						num2 = 61;
						continue;
					}
					goto IL_038C;
				}
				case 61:
					this.ᜀ(A_0, A_1, A_2.Workbook, 10.0);
					num2 = 18;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 32;
					continue;
				}
				num2 = 37;
				continue;
				IL_018D:
				num2 = 47;
				continue;
				IL_01BA:
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("䐶儸吺䨼氾⑀ㅂ\u0b44♆⑈⹊", num), A_1.HasSeriesName);
				num2 = 57;
				continue;
				IL_020D:
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("䐶儸吺䨼紾㑀⅂❄⭆ⱈᡊ\u244c㕎㑐", num), A_1.HasBubbleSize);
				num2 = 35;
				continue;
				IL_0268:
				num2 = 54;
				continue;
				IL_031B:
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("䐶儸吺䨼椾\u2040⽂", num), A_1.HasValue);
				num2 = 0;
				continue;
				IL_038C:
				position = A_1.Position;
				num2 = 9;
				continue;
				IL_03B3:
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("䐶儸吺䨼猾⑀⑂⁄⥆ⵈJ⡌㙎", num), A_1.HasLegendKey);
				num2 = 44;
				continue;
				IL_03DE:
				num2 = 19;
				continue;
				IL_042E:
				num2 = 30;
				continue;
				IL_0480:
				num2 = 40;
				continue;
				IL_04AD:
				num2 = 26;
				continue;
				IL_05BC:
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("䐶儸吺䨼漾⑀ㅂ♄≆❈㽊", num), A_1.HasPercentage);
				num2 = 2;
				continue;
				IL_0655:
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("䐶儸吺䨼簾\u2040㝂\u0b44♆⑈⹊", num), A_1.HasCategoryName);
				num2 = 11;
				continue;
				IL_06D1:
				delimiter = A_1.Delimiter;
				num2 = 38;
				continue;
				IL_0741:
				num2 = 34;
			}
			IL_0136:
			throw new ArgumentNullException(RecordTableEnumerator.b("䀶䬸刺䤼娾㍀", num));
			IL_0316:
			return;
			IL_0602:
			IL_06FB:
			throw new ArgumentNullException(RecordTableEnumerator.b("匶堸伺尼猾\u2040⅂⁄⭆㩈", num));
		}
		}
	}

	// Token: 0x0600553C RID: 21820 RVA: 0x00363AF8 File Offset: 0x00362AF8
	private void ᜀ(XmlWriter A_0, IChartTextArea A_1, IWorkbook A_2, double A_3)
	{
		int num = 9;
		for (;;)
		{
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_1 == null)
					{
						num2 = 2;
						continue;
					}
					goto IL_00C5;
				case 1:
					goto IL_00C3;
				case 2:
					goto IL_005B;
				case 3:
					if (A_2 == null)
					{
						num2 = 1;
						continue;
					}
					num2 = 0;
					continue;
				case 4:
					goto IL_0046;
				}
				if (A_0 == null)
				{
					num2 = 4;
				}
				else
				{
					num2 = 3;
				}
			}
			IL_00C3:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0073;
			}
		}
		IL_0046:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠾㍀⩂ㅄ≆㭈", num));
		IL_005B:
		if (true)
		{
		}
		return;
		IL_0073:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("崾⹀ⱂ⹄", num));
		IL_00C5:
		A_0.WriteStartElement(RecordTableEnumerator.b("䬾㥀ፂ㝄", num), RecordTableEnumerator.b("圾㕀㝂㕄絆晈摊㹌ⱎ㥐㙒㡔㙖⩘畚㉜⽞Ѡ\u0d62ᵤ੦ը൪ɬᵮᱰቲŴѶ坸ᑺ\u0f7c\u187e꺀\ue782\uf784\ue686ﺈ\ue28a\ue38c\ue88eﲐﾒ몔ꖖꦘꮚꮜ낞슠쮢쒤햦\udda8", num));
		A_0.WriteStartElement(RecordTableEnumerator.b("崾⹀❂㱄ᝆ㭈", num), RecordTableEnumerator.b("圾㕀㝂㕄絆晈摊㹌ⱎ㥐㙒㡔㙖⩘畚㉜⽞Ѡ\u0d62ᵤ੦ը൪ɬᵮᱰቲŴѶ坸ᑺ\u0f7c\u187e꺀\ue782\uf784\ue686ﺈ\ue28a\ue38c\ue88eﲐﾒ몔ꖖꦘꮚꮜ낞철슢첤즦", num));
		A_0.WriteEndElement();
		A_0.WriteStartElement(RecordTableEnumerator.b("匾㉀㝂ᙄ㍆え❊⡌", num), RecordTableEnumerator.b("圾㕀㝂㕄絆晈摊㹌ⱎ㥐㙒㡔㙖⩘畚㉜⽞Ѡ\u0d62ᵤ੦ը൪ɬᵮᱰቲŴѶ坸ᑺ\u0f7c\u187e꺀\ue782\uf784\ue686ﺈ\ue28a\ue38c\ue88eﲐﾒ몔ꖖꦘꮚꮜ낞철슢첤즦", num));
		A_0.WriteEndElement();
		A_0.WriteStartElement(RecordTableEnumerator.b("伾", num), RecordTableEnumerator.b("圾㕀㝂㕄絆晈摊㹌ⱎ㥐㙒㡔㙖⩘畚㉜⽞Ѡ\u0d62ᵤ੦ը൪ɬᵮᱰቲŴѶ坸ᑺ\u0f7c\u187e꺀\ue782\uf784\ue686ﺈ\ue28a\ue38c\ue88eﲐﾒ몔ꖖꦘꮚꮜ낞철슢첤즦", num));
		A_0.WriteStartElement(RecordTableEnumerator.b("伾ᅀㅂ", num), RecordTableEnumerator.b("圾㕀㝂㕄絆晈摊㹌ⱎ㥐㙒㡔㙖⩘畚㉜⽞Ѡ\u0d62ᵤ੦ը൪ɬᵮᱰቲŴѶ坸ᑺ\u0f7c\u187e꺀\ue782\uf784\ue686ﺈ\ue28a\ue38c\ue88eﲐﾒ몔ꖖꦘꮚꮜ낞철슢첤즦", num));
		spr\u1CFF.ᜀ(A_0, A_1, RecordTableEnumerator.b("嬾⑀╂ᝄᝆ㭈", num), A_2, A_3);
		A_0.WriteEndElement();
		A_0.WriteEndElement();
		A_0.WriteEndElement();
	}

	// Token: 0x0600553D RID: 21821 RVA: 0x00363CAC File Offset: 0x00362CAC
	private void ᜌ(XmlWriter A_0, XlsChartSerie A_1)
	{
		int num = 4;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0062;
			case 1:
				if (A_1 == null)
				{
					goto IL_0083;
				}
				goto IL_00A1;
			case 3:
				goto IL_008B;
			}
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0083:
				num2 = 3;
				break;
			default:
				if (false)
				{
				}
				if (A_0 == null)
				{
					num2 = 0;
				}
				else
				{
					num2 = 1;
				}
				break;
			}
		}
		IL_0062:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴹主圽㐿❁㙃", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("尹唻䰽㌿㙁ᝃ⍅㩇⍉⥋㵍", num));
		IL_00A1:
		bool isVaryColor = A_1.Format.Options.IsVaryColor;
		spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("䰹崻䰽㤿Ł⭃⩅❇㡉㽋", num), isVaryColor);
	}

	// Token: 0x0600553E RID: 21822 RVA: 0x00363D80 File Offset: 0x00362D80
	private void ᜋ(XmlWriter A_0, XlsChartSerie A_1)
	{
		int num = 16;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if ((A_1.DataPoints.DefaultDataPoint as XlsChartDataPoint).HasDataLabels)
				{
					num2 = 1;
					continue;
				}
				goto IL_0115;
			case 1:
				if (true)
				{
				}
				this.ᜀ(A_0, A_1.DataPoints.DefaultDataPoint.DataLabels, A_1);
				num2 = 6;
				continue;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (A_1 == null)
					{
						num2 = 4;
						continue;
					}
					this.ᜃ(A_0, A_1);
					num2 = 0;
					continue;
				}
				break;
			case 4:
				goto IL_0110;
			case 5:
				goto IL_0043;
			case 6:
				goto IL_00D6;
			}
			IL_0035:
			if (A_0 == null)
			{
				num2 = 5;
				continue;
			}
			num2 = 2;
			continue;
			goto IL_0035;
		}
		IL_0043:
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅅ㩇⍉㡋⭍≏", num));
		IL_00D6:
		goto IL_0115;
		IL_0110:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕅ⵇ㡉╋⭍⍏", num));
		IL_0115:
		this.ᜀ(A_0, A_1.TrendLines, A_1.ParentBook);
		this.ᜉ(A_0, A_1);
		this.ᜂ(A_0, A_1);
		this.ᜁ(A_0, A_1);
		A_0.WriteEndElement();
	}

	// Token: 0x0600553F RID: 21823 RVA: 0x00363ED4 File Offset: 0x00362ED4
	private void ᜊ(XmlWriter A_0, XlsChartSerie A_1)
	{
		int num = 16;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0056;
			case 1:
				this.ᜀ(A_0, A_1.DataPoints.DefaultDataPoint.DataLabels, A_1);
				num2 = 9;
				continue;
			case 2:
				goto IL_012D;
			case 3:
			{
				int percent;
				if (percent != 0)
				{
					num2 = 7;
					continue;
				}
				goto IL_012D;
			}
			case 4:
				if ((A_1.DataPoints.DefaultDataPoint as XlsChartDataPoint).HasDataLabels)
				{
					num2 = 1;
					continue;
				}
				goto IL_0170;
			case 6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0097;
				default:
					goto IL_00E4;
				}
				break;
			case 7:
			{
				int percent;
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("⍅ぇ㩉⁋⅍⍏㭑㭓㡕", num), percent.ToString());
				num2 = 2;
				continue;
			}
			case 8:
			{
				if (A_1 == null)
				{
					num2 = 6;
					continue;
				}
				this.ᜃ(A_0, A_1);
				int percent = A_1.Format.Percent;
				goto IL_0097;
			}
			case 9:
				goto IL_010F;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			num2 = 8;
			continue;
			IL_0097:
			num2 = 3;
			continue;
			IL_012D:
			num2 = 4;
		}
		IL_0056:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅅ㩇⍉㡋⭍≏", num));
		IL_00E4:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("㕅ⵇ㡉╋⭍⍏", num));
		IL_010F:
		IL_0170:
		this.ᜀ(A_0, A_1.TrendLines, A_1.ParentBook);
		this.ᜉ(A_0, A_1);
		this.ᜂ(A_0, A_1);
		this.ᜁ(A_0, A_1);
		A_0.WriteEndElement();
	}

	// Token: 0x06005540 RID: 21824 RVA: 0x00364084 File Offset: 0x00363084
	private void ᜉ(XmlWriter A_0, XlsChartSerie A_1)
	{
		int num = 11;
		if (true)
		{
		}
		int num2 = 7;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				if (A_1 == null)
				{
					num2 = 9;
					continue;
				}
				IWorkbook workbook = A_1.ParentBook;
				goto IL_0094;
			}
			case 1:
				if (A_1.HasErrorBarsX)
				{
					num2 = 8;
					continue;
				}
				goto IL_012C;
			case 2:
				goto IL_012C;
			case 3:
				goto IL_005E;
			case 4:
			{
				IWorkbook workbook;
				this.ᜀ(A_0, A_1.ErrorBarsY, RecordTableEnumerator.b("㡀", num), workbook, A_1);
				num2 = 6;
				continue;
			}
			case 5:
				if (A_1.HasErrorBarsY)
				{
					num2 = 4;
					continue;
				}
				return;
			case 6:
				return;
			case 8:
			{
				IWorkbook workbook;
				this.ᜀ(A_0, A_1.ErrorBarsX, RecordTableEnumerator.b("㥀", num), workbook, A_1);
				num2 = 2;
				continue;
			}
			case 9:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0094;
				default:
					goto IL_00E6;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			num2 = 0;
			continue;
			IL_0094:
			num2 = 1;
			continue;
			IL_012C:
			num2 = 5;
		}
		IL_005E:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙀ㅂⱄ㍆ⱈ㥊", num));
		IL_00E6:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("㉀♂㝄⹆ⱈ㡊", num));
	}

	// Token: 0x06005541 RID: 21825 RVA: 0x003641F4 File Offset: 0x003631F4
	private void ᜈ(XmlWriter A_0, XlsChartSerie A_1)
	{
		int num = 7;
		int num2 = 1;
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				goto IL_00D6;
			case 2:
				goto IL_004B;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (A_1 == null)
					{
						num2 = 6;
						continue;
					}
					this.ᜃ(A_0, A_1);
					num2 = 4;
					continue;
				}
				break;
			case 4:
				if ((A_1.DataPoints.DefaultDataPoint as XlsChartDataPoint).HasDataLabels)
				{
					num2 = 5;
					continue;
				}
				goto IL_0115;
			case 5:
				this.ᜀ(A_0, A_1.DataPoints.DefaultDataPoint.DataLabels, A_1);
				num2 = 0;
				continue;
			case 6:
				goto IL_0110;
			}
			IL_003D:
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			num2 = 3;
			continue;
			goto IL_003D;
		}
		IL_004B:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨼䴾⡀㝂⁄㕆", num));
		IL_00D6:
		goto IL_0115;
		IL_0110:
		throw new ArgumentNullException(RecordTableEnumerator.b("丼娾㍀⩂⁄㑆", num));
		IL_0115:
		this.ᜀ(A_0, A_1.TrendLines, A_1.ParentBook);
		this.ᜉ(A_0, A_1);
		this.ᜂ(A_0, A_1);
		this.ᜁ(A_0, A_1);
		XlsChartSerieDataFormat xlsChartSerieDataFormat = (XlsChartSerieDataFormat)A_1.Format;
		spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("丼刾⹀ⱂㅄ⽆", num), xlsChartSerieDataFormat.IsSmoothed);
		A_0.WriteEndElement();
	}

	// Token: 0x06005542 RID: 21826 RVA: 0x00364370 File Offset: 0x00363370
	private void ᜇ(XmlWriter A_0, XlsChartSerie A_1)
	{
		int num = 12;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 == null)
				{
					goto IL_007B;
				}
				goto IL_0099;
			case 1:
				goto IL_005A;
			case 3:
				goto IL_0083;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_007B:
				num2 = 3;
				break;
			default:
				if (false)
				{
				}
				if (A_0 == null)
				{
					num2 = 1;
				}
				else
				{
					num2 = 0;
				}
				break;
			}
		}
		IL_005A:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕁㙃⽅㱇⽉㹋", num));
		IL_0083:
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅁ⅃㑅ⅇ⽉㽋", num));
		IL_0099:
		if (true)
		{
		}
		this.ᜃ(A_0, A_1);
		this.ᜀ(A_0, A_1.DataPoints.DefaultDataPoint.DataLabels, A_1);
		this.ᜀ(A_0, A_1.TrendLines, A_1.ParentBook);
		this.ᜉ(A_0, A_1);
		this.ᜁ(A_0, A_1, RecordTableEnumerator.b("㩁ቃ❅⑇", num));
		this.ᜀ(A_0, A_1, RecordTableEnumerator.b("㭁ቃ❅⑇", num));
		XlsChartSerieDataFormat xlsChartSerieDataFormat = (XlsChartSerieDataFormat)A_1.Format;
		spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("ㅁ⥃⥅❇㹉\u244b", num), true);
		A_0.WriteEndElement();
	}

	// Token: 0x06005543 RID: 21827 RVA: 0x003644AC File Offset: 0x003634AC
	private void ᜆ(XmlWriter A_0, XlsChartSerie A_1)
	{
		int num = 12;
		int num2 = 2;
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				goto IL_0110;
			case 1:
				goto IL_00D6;
			case 3:
				if ((A_1.DataPoints.DefaultDataPoint as XlsChartDataPoint).HasDataLabels)
				{
					num2 = 4;
					continue;
				}
				goto IL_0115;
			case 4:
				this.ᜀ(A_0, A_1.DataPoints.DefaultDataPoint.DataLabels, A_1);
				num2 = 1;
				continue;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (A_1 == null)
					{
						num2 = 0;
						continue;
					}
					this.ᜃ(A_0, A_1);
					num2 = 3;
					continue;
				}
				break;
			case 6:
				goto IL_004B;
			}
			IL_003D:
			if (A_0 == null)
			{
				num2 = 6;
				continue;
			}
			num2 = 5;
			continue;
			goto IL_003D;
		}
		IL_004B:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕁㙃⽅㱇⽉㹋", num));
		IL_00D6:
		goto IL_0115;
		IL_0110:
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅁ⅃㑅ⅇ⽉㽋", num));
		IL_0115:
		this.ᜂ(A_0, A_1);
		this.ᜁ(A_0, A_1);
		A_0.WriteEndElement();
	}

	// Token: 0x06005544 RID: 21828 RVA: 0x003645E4 File Offset: 0x003635E4
	private void ᜅ(XmlWriter A_0, XlsChartSerie A_1)
	{
		int num = 4;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_004C;
			case 1:
				if (A_1 == null)
				{
					num2 = 8;
					continue;
				}
				this.ᜃ(A_0, A_1);
				num2 = 3;
				continue;
			case 3:
				if ((A_1.DataPoints.DefaultDataPoint as XlsChartDataPoint).HasDataLabels)
				{
					num2 = 6;
					continue;
				}
				goto IL_013F;
			case 4:
				goto IL_013F;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("堹䤻尽∿⹁⅃畅\u0c47", num), RecordTableEnumerator.b("ହ", num));
					num2 = 7;
					continue;
				}
				break;
			case 6:
				this.ᜀ(A_0, A_1.DataPoints.DefaultDataPoint.DataLabels, A_1);
				if (true)
				{
				}
				num2 = 4;
				continue;
			case 7:
				goto IL_011C;
			case 8:
				goto IL_00CE;
			case 9:
				if (A_1.SerieType == ExcelChartType.Bubble3D)
				{
					num2 = 5;
					continue;
				}
				goto IL_01E1;
			}
			IL_0041:
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			num2 = 1;
			continue;
			goto IL_0041;
			IL_013F:
			this.ᜀ(A_0, A_1.TrendLines, A_1.ParentBook);
			this.ᜉ(A_0, A_1);
			this.ᜁ(A_0, A_1, RecordTableEnumerator.b("䈹樻弽ⰿ", num));
			this.ᜀ(A_0, A_1, RecordTableEnumerator.b("䌹樻弽ⰿ", num));
			this.ᜁ(A_0, A_1.Bubbles, A_1.EnteredDirectlyBubbles, RecordTableEnumerator.b("堹䤻尽∿⹁⅃ᕅⅇぉ⥋", num), A_1);
			num2 = 9;
		}
		IL_004C:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴹主圽㐿❁㙃", num));
		IL_00CE:
		throw new ArgumentNullException(RecordTableEnumerator.b("䤹夻䰽⤿❁㝃", num));
		IL_011C:
		IL_01E1:
		A_0.WriteEndElement();
	}

	// Token: 0x06005545 RID: 21829 RVA: 0x003647D8 File Offset: 0x003637D8
	private void ᜄ(XmlWriter A_0, XlsChartSerie A_1)
	{
		int num = 6;
		for (;;)
		{
			IL_0009:
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0113;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						if ((A_1.DataPoints.DefaultDataPoint as XlsChartDataPoint).HasDataLabels)
						{
							num2 = 5;
							continue;
						}
						goto IL_0115;
					}
					break;
				case 2:
					goto IL_0043;
				case 4:
					goto IL_00F5;
				case 5:
					this.ᜀ(A_0, A_1.DataPoints.DefaultDataPoint.DataLabels, A_1);
					num2 = 4;
					continue;
				case 6:
					if (A_1 == null)
					{
						num2 = 0;
						continue;
					}
					this.ᜃ(A_0, A_1);
					num2 = 1;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 2;
				}
				else
				{
					num2 = 6;
				}
			}
		}
		IL_0043:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬻䰽⤿㙁⅃㑅", num));
		IL_00F5:
		goto IL_0115;
		IL_0113:
		throw new ArgumentNullException(RecordTableEnumerator.b("伻嬽㈿⭁⅃㕅", num));
		IL_0115:
		this.ᜀ(A_0, A_1.TrendLines, A_1.ParentBook);
		this.ᜉ(A_0, A_1);
		this.ᜂ(A_0, A_1);
		this.ᜁ(A_0, A_1);
		A_0.WriteEndElement();
	}

	// Token: 0x06005546 RID: 21830 RVA: 0x0036492C File Offset: 0x0036392C
	private void ᜃ(XmlWriter A_0, XlsChartSerie A_1)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			for (;;)
			{
				string text;
				bool flag;
				XlsChartDataPointsCollection xlsChartDataPointsCollection;
				XlsChartSerieDataFormat dataFormatOrNull;
				string nameOrFormula;
				switch (num2)
				{
				case 1:
					text = RecordTableEnumerator.b("ਹ", num);
					goto IL_0499;
				case 2:
					goto IL_050E;
				case 3:
					goto IL_00B4;
				case 4:
					goto IL_014E;
				case 5:
				{
					bool? invertNegaColor;
					if (invertNegaColor != null)
					{
						num2 = 23;
						continue;
					}
					goto IL_02EB;
				}
				case 6:
					goto IL_00AF;
				case 7:
				{
					if (A_1 == null)
					{
						num2 = 9;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("䤹夻䰽", num), RecordTableEnumerator.b("刹䠻䨽〿硁歃楅㭇⥉\u244b⭍㵏㍑❓硕㝗⩙㥛そᡟཡࡣeݧᡩū\u0f6dѯű婳\u1975\u0a77ᵹ卻\u1a7d\uf27f\ue381\uf383\uef85\ue687\ued89\ue18b\ue28d뾏ꂑ꒓ꚕ꺗떙ﾛ\uf69d솟킡킣", num));
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("匹堻䘽", num), A_1.Number.ToString());
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("唹主娽┿ぁ", num), A_1.Index.ToString());
					bool? invertNegaColor = A_1.InvertNegaColor;
					num2 = 5;
					continue;
				}
				case 8:
					try
					{
						num2 = 6;
						for (;;)
						{
							XlsChartDataPoint xlsChartDataPoint;
							switch (num2)
							{
							case 0:
								if (!xlsChartDataPoint.IsDefault)
								{
									num2 = 5;
									continue;
								}
								break;
							case 2:
								goto IL_029D;
							case 3:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_025F;
								default:
									if (false)
									{
									}
									num2 = 2;
									continue;
								}
								break;
							case 4:
							{
								IEnumerator enumerator;
								if (!enumerator.MoveNext())
								{
									num2 = 3;
									continue;
								}
								xlsChartDataPoint = (XlsChartDataPoint)enumerator.Current;
								num2 = 0;
								continue;
							}
							case 5:
								goto IL_025F;
							}
							IL_0219:
							num2 = 4;
							continue;
							goto IL_0219;
							IL_025F:
							this.ᜀ(A_0, xlsChartDataPoint);
							num2 = 1;
						}
						IL_029D:
						return;
					}
					finally
					{
						for (;;)
						{
							IEnumerator enumerator;
							IDisposable disposable = enumerator as IDisposable;
							num2 = 0;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									if (disposable != null)
									{
										num2 = 1;
										continue;
									}
									goto IL_02EA;
								case 1:
									disposable.Dispose();
									num2 = 2;
									continue;
								case 2:
									goto IL_02E8;
								}
								break;
							}
						}
						IL_02E8:
						IL_02EA:;
					}
					goto IL_02EB;
				case 9:
					goto IL_0509;
				case 10:
				{
					bool? invertNegaColor2;
					flag = invertNegaColor2 != null;
					goto IL_0430;
				}
				case 11:
					goto IL_00B4;
				case 12:
					if (xlsChartDataPointsCollection.DeninedDPCount > 0)
					{
						num2 = 27;
						continue;
					}
					return;
				case 13:
					if (dataFormatOrNull != null)
					{
						num2 = 19;
						continue;
					}
					goto IL_014E;
				case 14:
					if (nameOrFormula.Length > 0)
					{
						num2 = 28;
						continue;
					}
					goto IL_01A9;
				case 15:
					if (nameOrFormula[0] == '=')
					{
						num2 = 22;
						continue;
					}
					goto IL_01A9;
				case 16:
				{
					bool? invertNegaColor2;
					if (invertNegaColor2.GetValueOrDefault())
					{
						num2 = 25;
						continue;
					}
					num2 = 26;
					continue;
				}
				case 17:
					nameOrFormula = A_1.NameOrFormula;
					A_0.WriteStartElement(RecordTableEnumerator.b("丹䐻", num), RecordTableEnumerator.b("刹䠻䨽〿硁歃楅㭇⥉\u244b⭍㵏㍑❓硕㝗⩙㥛そᡟཡࡣeݧᡩū\u0f6dѯű婳\u1975\u0a77ᵹ卻\u1a7d\uf27f\ue381\uf383\uef85\ue687\ued89\ue18b\ue28d뾏ꂑ꒓ꚕ꺗떙ﾛ\uf69d솟킡킣", num));
					num2 = 14;
					continue;
				case 18:
					goto IL_02EB;
				case 19:
					spr\u1CFF.ᜀ(A_0, dataFormatOrNull, A_1.ParentChart, false, true);
					num2 = 4;
					continue;
				case 20:
					text = RecordTableEnumerator.b("ହ", num);
					goto IL_0499;
				case 21:
					if (!A_1.IsDefaultName)
					{
						num2 = 17;
						continue;
					}
					goto IL_050E;
				case 22:
					this.ᜀ(A_0, nameOrFormula, A_1);
					num2 = 11;
					continue;
				case 23:
				{
					bool? invertNegaColor2 = A_1.InvertNegaColor;
					num2 = 16;
					continue;
				}
				case 24:
					num2 = 1;
					continue;
				case 25:
					num2 = 10;
					continue;
				case 26:
					flag = false;
					goto IL_0430;
				case 27:
				{
					IEnumerator enumerator = xlsChartDataPointsCollection.GetEnumerator();
					num2 = 8;
					continue;
				}
				case 28:
					num2 = 15;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 6;
					continue;
				}
				num2 = 7;
				continue;
				IL_00B4:
				A_0.WriteEndElement();
				num2 = 2;
				continue;
				IL_014E:
				this.ᜀ(A_0, A_1);
				xlsChartDataPointsCollection = (XlsChartDataPointsCollection)A_1.DataPoints;
				if (true)
				{
				}
				num2 = 12;
				continue;
				IL_01A9:
				A_0.WriteStartElement(RecordTableEnumerator.b("䰹", num), RecordTableEnumerator.b("刹䠻䨽〿硁歃楅㭇⥉\u244b⭍㵏㍑❓硕㝗⩙㥛そᡟཡࡣeݧᡩū\u0f6dѯű婳\u1975\u0a77ᵹ卻\u1a7d\uf27f\ue381\uf383\uef85\ue687\ued89\ue18b\ue28d뾏ꂑ꒓ꚕ꺗떙ﾛ\uf69d솟킡킣", num));
				A_0.WriteString(nameOrFormula);
				A_0.WriteEndElement();
				num2 = 3;
				continue;
				IL_02EB:
				A_1.ᜈ();
				num2 = 21;
				continue;
				IL_0430:
				if (!flag)
				{
					num2 = 24;
					continue;
				}
				num2 = 20;
				continue;
				IL_0499:
				string text2 = text;
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("匹刻䠽┿ぁぃཅ⹇щ⥋⥍ㅏ♑㵓⁕㵗", num), text2);
				num2 = 18;
				continue;
				IL_050E:
				XlsChartDataPoint xlsChartDataPoint2 = (XlsChartDataPoint)A_1.DataPoints.DefaultDataPoint;
				dataFormatOrNull = xlsChartDataPoint2.DataFormatOrNull;
				num2 = 13;
			}
			IL_00AF:
			throw new ArgumentNullException(RecordTableEnumerator.b("䴹主圽㐿❁㙃", num));
			IL_0509:
			throw new ArgumentNullException(RecordTableEnumerator.b("䤹夻䰽⤿❁㝃", num));
		}
		}
	}

	// Token: 0x06005547 RID: 21831 RVA: 0x00364E94 File Offset: 0x00363E94
	private void ᜀ(XmlWriter A_0, XlsChartDataPoint A_1)
	{
		int num = 13;
		int num2 = 5;
		XlsChartSerieDataFormat dataFormatOrNull;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return;
			case 1:
				num2 = 2;
				continue;
			case 2:
				if (!dataFormatOrNull.IsFormatted)
				{
					goto IL_0059;
				}
				goto IL_00FA;
			case 3:
				if (dataFormatOrNull == null)
				{
					return;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0059;
				default:
					if (false)
					{
					}
					num2 = 1;
					continue;
				}
				break;
			case 4:
				goto IL_0044;
			case 6:
				if (true)
				{
				}
				if (A_1 == null)
				{
					num2 = 7;
					continue;
				}
				dataFormatOrNull = A_1.DataFormatOrNull;
				num2 = 3;
				continue;
			case 7:
				goto IL_00AD;
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			num2 = 6;
			continue;
			IL_0059:
			num2 = 0;
		}
		IL_0044:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑂㝄⹆㵈⹊㽌", num));
		IL_00AD:
		throw new ArgumentNullException(RecordTableEnumerator.b("❂⑄㍆⡈ᭊ≌♎㽐❒", num));
		IL_00FA:
		A_0.WriteStartElement(RecordTableEnumerator.b("❂ᕄ㍆", num), RecordTableEnumerator.b("⭂ㅄ㍆㥈煊扌恎≐げ㵔㉖㑘㩚⹜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ卼ၾ\uf380\ue482ꪄ\ue386ﮈ\uea8a戴\ue68eﾐ\uf492\uf894ﮖ뚘ꦚ궜꾞鞠貢욤쾦좨\ud9aa\ud9ac", num));
		spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("⩂⅄㽆", num), A_1.Index.ToString());
		spr\u1CFF.ᜀ(A_0, dataFormatOrNull, dataFormatOrNull.ParentXlsChart, false);
		this.ᜀ(A_0, dataFormatOrNull);
		A_0.WriteEndElement();
	}

	// Token: 0x06005548 RID: 21832 RVA: 0x00364FFC File Offset: 0x00363FFC
	private void ᜁ(XmlWriter A_0, XlsChartSerie A_1, string A_2)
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
		this.ᜁ(A_0, A_1.CategoryLabels, A_1.EnteredDirectlyCategoryLabels, A_2, A_1);
	}

	// Token: 0x06005549 RID: 21833 RVA: 0x0036504C File Offset: 0x0036404C
	private void ᜂ(XmlWriter A_0, XlsChartSerie A_1)
	{
		int num = 7;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.ᜁ(A_0, A_1.CategoryLabels, A_1.EnteredDirectlyCategoryLabels, RecordTableEnumerator.b("帼帾㕀", num), A_1);
	}

	// Token: 0x0600554A RID: 21834 RVA: 0x003650B4 File Offset: 0x003640B4
	private void ᜁ(XmlWriter A_0, XlsChartSerie A_1)
	{
		int num = 8;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		this.ᜁ(A_0, A_1.Values, A_1.EnteredDirectlyValues, RecordTableEnumerator.b("䠽ℿ⹁", num), A_1);
	}

	// Token: 0x0600554B RID: 21835 RVA: 0x0036511C File Offset: 0x0036411C
	private void ᜀ(XmlWriter A_0, XlsChartSerie A_1, string A_2)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.ᜁ(A_0, A_1.Values, A_1.EnteredDirectlyValues, A_2, A_1);
	}

	// Token: 0x0600554C RID: 21836 RVA: 0x0036516C File Offset: 0x0036416C
	private void ᜁ(XmlWriter A_0, IXLSRange A_1, object[] A_2, string A_3, XlsChartSerie A_4)
	{
		int num = 15;
		int num2 = 23;
		for (;;)
		{
			bool flag;
			bool flag2;
			bool flag3;
			bool flag4;
			bool flag5;
			switch (num2)
			{
			case 0:
				if (A_3 != null)
				{
					num2 = 58;
					continue;
				}
				goto IL_06DE;
			case 1:
				if (!flag)
				{
					num2 = 4;
					continue;
				}
				goto IL_043B;
			case 2:
			{
				XlsWorkbook xlsWorkbook;
				if (!xlsWorkbook.IsCreated)
				{
					num2 = 39;
					continue;
				}
				goto IL_0552;
			}
			case 3:
				if (!flag2)
				{
					num2 = 36;
					continue;
				}
				goto IL_043B;
			case 4:
				this.ᜀ(A_0, A_1, A_2, A_3, A_4);
				num2 = 15;
				continue;
			case 5:
				num2 = 59;
				continue;
			case 6:
				if (A_0 == null)
				{
					num2 = 13;
					continue;
				}
				num2 = 0;
				continue;
			case 7:
			{
				XlsWorkbook xlsWorkbook;
				if (!xlsWorkbook.IsLoaded)
				{
					num2 = 26;
					continue;
				}
				goto IL_03D9;
			}
			case 8:
				if (A_1 != null)
				{
					num2 = 60;
					continue;
				}
				goto IL_02EF;
			case 9:
				flag3 = true;
				goto IL_06A6;
			case 10:
				if (flag)
				{
					num2 = 65;
					continue;
				}
				goto IL_02EF;
			case 11:
			{
				XlsWorkbook xlsWorkbook = A_1.Worksheet.Workbook as XlsWorkbook;
				num2 = 64;
				continue;
			}
			case 12:
				if (A_1.Worksheet != null)
				{
					num2 = 11;
					continue;
				}
				goto IL_059A;
			case 13:
				goto IL_0504;
			case 14:
				if (A_1 is XlsRange)
				{
					num2 = 30;
					continue;
				}
				num2 = 51;
				continue;
			case 15:
				goto IL_0521;
			case 16:
				flag4 = true;
				goto IL_023C;
			case 17:
				goto IL_056A;
			case 18:
				num2 = 43;
				continue;
			case 19:
				if (flag2)
				{
					num2 = 55;
					continue;
				}
				goto IL_03FF;
			case 20:
				num2 = 62;
				continue;
			case 21:
				return;
			case 22:
				goto IL_06D9;
			case 24:
			{
				XlsWorkbook xlsWorkbook;
				if (xlsWorkbook != null)
				{
					num2 = 35;
					continue;
				}
				num2 = 27;
				continue;
			}
			case 25:
				goto IL_066F;
			case 26:
				num2 = 40;
				continue;
			case 27:
				if (A_1 != null)
				{
					num2 = 20;
					continue;
				}
				goto IL_0267;
			case 28:
				num2 = 19;
				continue;
			case 29:
				num2 = 46;
				continue;
			case 30:
				num2 = 68;
				continue;
			case 31:
				num2 = 12;
				continue;
			case 32:
				goto IL_019B;
			case 33:
				if (A_1 != null)
				{
					num2 = 28;
					continue;
				}
				goto IL_03FF;
			case 34:
				goto IL_0552;
			case 35:
				num2 = 2;
				continue;
			case 36:
				num2 = 1;
				continue;
			case 37:
				this.ᜀ(A_0, A_2, false);
				num2 = 63;
				continue;
			case 38:
				num2 = 3;
				continue;
			case 39:
				num2 = 73;
				continue;
			case 40:
			{
				XlsWorkbook xlsWorkbook;
				if (xlsWorkbook.Loading)
				{
					num2 = 67;
					continue;
				}
				goto IL_07B5;
			}
			case 41:
				goto IL_0318;
			case 42:
				if (A_1 != null)
				{
					num2 = 18;
					continue;
				}
				goto IL_0718;
			case 43:
				if (A_3 == RecordTableEnumerator.b("♄♆㵈", num))
				{
					num2 = 45;
					continue;
				}
				goto IL_0718;
			case 44:
				goto IL_0318;
			case 45:
				this.ᜀ(A_0, A_1, A_2);
				num2 = 25;
				continue;
			case 46:
				flag4 = (A_1 as spr\u20A6).ᜄ();
				goto IL_023C;
			case 47:
				if (A_1 is spr\u20A6)
				{
					num2 = 5;
					continue;
				}
				num2 = 14;
				continue;
			case 48:
				if (A_2 == null)
				{
					num2 = 21;
					continue;
				}
				goto IL_04E8;
			case 49:
				if (A_1 != null)
				{
					num2 = 38;
					continue;
				}
				goto IL_043B;
			case 50:
				this.ᜁ(A_0, A_1, A_2, A_4);
				num2 = 22;
				continue;
			case 51:
				if (!(A_1 as XlsRange).IsNumReference)
				{
					num2 = 75;
					continue;
				}
				num2 = 66;
				continue;
			case 52:
				num2 = 48;
				continue;
			case 53:
				if (A_2 != null)
				{
					if (true)
					{
					}
					num2 = 72;
					continue;
				}
				goto IL_07B5;
			case 54:
				goto IL_0630;
			case 55:
				this.ᜁ(A_0, A_1, A_2, A_4);
				num2 = 71;
				continue;
			case 56:
			{
				if (A_3.Length == 0)
				{
					num2 = 57;
					continue;
				}
				XlsWorkbook xlsWorkbook = null;
				num2 = 76;
				continue;
			}
			case 57:
				goto IL_038D;
			case 58:
				num2 = 56;
				continue;
			case 59:
				if (!(A_1 as spr\u20A6).ᜀ())
				{
					num2 = 29;
					continue;
				}
				num2 = 16;
				continue;
			case 60:
				num2 = 10;
				continue;
			case 61:
				flag3 = (A_1 as XlsRange).IsStringReference;
				goto IL_06A6;
			case 62:
				if (A_3 != RecordTableEnumerator.b("♄♆㵈", num))
				{
					num2 = 50;
					continue;
				}
				goto IL_0267;
			case 63:
				goto IL_076B;
			case 64:
				goto IL_059A;
			case 65:
				this.ᜀ(A_0, A_1, A_2);
				num2 = 54;
				continue;
			case 66:
				flag5 = true;
				goto IL_01EC;
			case 67:
				goto IL_03D9;
			case 68:
				if (!(A_1 as XlsRange).IsNumReference)
				{
					num2 = 74;
					continue;
				}
				num2 = 9;
				continue;
			case 69:
				if (A_2 != null)
				{
					num2 = 37;
					continue;
				}
				goto IL_07B5;
			case 70:
				goto IL_0318;
			case 71:
				goto IL_0436;
			case 72:
				this.ᜀ(A_0, A_2, false);
				num2 = 77;
				continue;
			case 73:
			{
				XlsWorkbook xlsWorkbook;
				if (xlsWorkbook.IsConverted)
				{
					num2 = 34;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_019B;
				default:
					if (false)
					{
					}
					num2 = 7;
					continue;
				}
				break;
			}
			case 74:
				num2 = 61;
				continue;
			case 75:
				num2 = 32;
				continue;
			case 76:
				if (A_1 != null)
				{
					num2 = 31;
					continue;
				}
				goto IL_059A;
			case 77:
				goto IL_0617;
			}
			if (A_1 == null)
			{
				num2 = 52;
				continue;
			}
			goto IL_04E8;
			IL_01EC:
			flag2 = flag5;
			flag = (A_1 as XlsRange).IsMultiReference;
			num2 = 41;
			continue;
			IL_019B:
			flag5 = (A_1 as XlsName).IsStringReference;
			goto IL_01EC;
			IL_023C:
			flag2 = flag4;
			flag = (A_1 as spr\u20A6).ᝏ();
			num2 = 44;
			continue;
			IL_0267:
			num2 = 42;
			continue;
			IL_02EF:
			num2 = 53;
			continue;
			IL_0318:
			num2 = 49;
			continue;
			IL_03D9:
			num2 = 47;
			continue;
			IL_03FF:
			num2 = 8;
			continue;
			IL_043B:
			num2 = 33;
			continue;
			IL_04E8:
			num2 = 6;
			continue;
			IL_0552:
			this.ᜀ(A_0, A_1, A_2, A_3, A_4);
			num2 = 17;
			continue;
			IL_059A:
			A_0.WriteStartElement(A_3, RecordTableEnumerator.b("ⵄ㍆㵈㭊睌恎繐⁒㙔㽖㱘㙚㱜ⱞ你\u0c62ᕤɦݨ፪l\u036eᝰᱲݴ\u1a76ᡸ\u0f7a\u0e7c兾\uee80\uf182\ue284ꢆ\ued88力\uec8c\uf88e\uf890ﶒ\uf294殺\uf598뒚꾜꾞醠関誤쒦솨쪪\udfac\udbae", num));
			num2 = 24;
			continue;
			IL_06A6:
			flag2 = flag3;
			flag = (A_1 as XlsRange).IsMultiReference;
			num2 = 70;
			continue;
			IL_0718:
			num2 = 69;
		}
		IL_038D:
		goto IL_06DE;
		IL_0436:
		goto IL_07B5;
		IL_0504:
		throw new ArgumentNullException(RecordTableEnumerator.b("㉄㕆⁈㽊⡌㵎", num));
		IL_0521:
		IL_056A:
		IL_0617:
		IL_0630:
		IL_066F:
		IL_06D9:
		goto IL_07B5;
		IL_06DE:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ㅄ♆⹈Պⱌ≎㑐", num));
		IL_076B:
		IL_07B5:
		A_0.WriteEndElement();
	}

	// Token: 0x0600554D RID: 21837 RVA: 0x00365934 File Offset: 0x00364934
	private void ᜀ(XmlWriter A_0, IXLSRange A_1, object[] A_2, string A_3, XlsChartSerie A_4)
	{
		int num = 7;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_2 != null)
				{
					num2 = 5;
					continue;
				}
				return;
			case 1:
				goto IL_010C;
			case 2:
				goto IL_008D;
			case 4:
				if (A_3 == RecordTableEnumerator.b("帼帾㕀", num))
				{
					num2 = 2;
					continue;
				}
				goto IL_010E;
			case 5:
				this.ᜀ(A_0, A_2, false);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0137;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					num2 = 9;
					continue;
				}
				break;
			case 6:
				num2 = 7;
				continue;
			case 7:
				if (A_3 != RecordTableEnumerator.b("帼帾㕀", num))
				{
					num2 = 1;
					continue;
				}
				goto IL_012C;
			case 8:
				num2 = 4;
				continue;
			case 9:
				goto IL_00DD;
			case 10:
				goto IL_0137;
			}
			if (A_1 != null)
			{
				num2 = 6;
				continue;
			}
			goto IL_012C;
			IL_010E:
			num2 = 0;
			continue;
			IL_0137:
			if (A_1 != null)
			{
				num2 = 8;
				continue;
			}
			goto IL_010E;
			IL_012C:
			num2 = 10;
		}
		IL_008D:
		this.ᜀ(A_0, A_1, A_4);
		return;
		IL_00DD:
		return;
		IL_010C:
		this.ᜁ(A_0, A_1, A_2, A_4);
	}

	// Token: 0x0600554E RID: 21838 RVA: 0x00365A8C File Offset: 0x00364A8C
	private void ᜁ(XmlWriter A_0, IXLSRange A_1, object[] A_2, XlsChartSerie A_3)
	{
		int num = 12;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_005C;
			case 2:
				goto IL_005E;
			case 3:
				if (A_1.Worksheet != null)
				{
					num2 = 4;
					continue;
				}
				goto IL_005E;
			case 4:
			{
				bool flag = this.ᜀ(A_1);
				num2 = 2;
				continue;
			}
			case 5:
				goto IL_0079;
			case 6:
			{
				if (true)
				{
				}
				bool flag;
				if (flag)
				{
					num2 = 5;
					continue;
				}
				goto IL_00E0;
			}
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0079;
			default:
			{
				if (false)
				{
				}
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				bool flag = A_1.HasString;
				num2 = 3;
				continue;
			}
			}
			IL_005E:
			num2 = 6;
		}
		IL_005C:
		throw new ArgumentNullException(RecordTableEnumerator.b("ぁ╃⡅⽇⽉", num));
		IL_0079:
		this.ᜀ(A_0, A_1, A_3);
		return;
		IL_00E0:
		this.ᜀ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x0600554F RID: 21839 RVA: 0x00365B84 File Offset: 0x00364B84
	private bool ᜀ(IXLSRange A_0)
	{
		for (;;)
		{
			XlsWorkbook xlsWorkbook = A_0.Worksheet.Workbook as XlsWorkbook;
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_008A;
				case 1:
					if (!xlsWorkbook.IsCreated)
					{
						num = 6;
						continue;
					}
					goto IL_008C;
				case 2:
					if (A_0 is XlsRange)
					{
						num = 0;
						continue;
					}
					num = 8;
					continue;
				case 3:
					goto IL_00E3;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_011C;
					default:
						goto IL_00A9;
					}
					break;
				case 5:
					goto IL_011C;
				case 6:
					num = 7;
					continue;
				case 7:
					if (xlsWorkbook.IsConverted)
					{
						num = 3;
						continue;
					}
					num = 5;
					continue;
				case 8:
					if (A_0 is XlsRange)
					{
						num = 4;
						continue;
					}
					return false;
				case 9:
					goto IL_0132;
				}
				break;
				IL_011C:
				if (A_0 is spr\u20A6)
				{
					num = 9;
				}
				else
				{
					if (true)
					{
					}
					num = 2;
				}
			}
		}
		IL_008A:
		return (A_0 as XlsRange).IsStringReference;
		IL_008C:
		return A_0.HasString;
		IL_00A9:
		if (false)
		{
		}
		return (A_0 as XlsRange).IsStringReference;
		IL_00E3:
		goto IL_008C;
		IL_0132:
		return (A_0 as spr\u20A6).ᜄ();
	}

	// Token: 0x06005550 RID: 21840 RVA: 0x00365CC8 File Offset: 0x00364CC8
	private void ᜀ(XmlWriter A_0, IXLSRange A_1, object[] A_2, XlsChartSerie A_3)
	{
		int num = 18;
		int num2 = 1;
		for (;;)
		{
			string text;
			string text2;
			switch (num2)
			{
			case 0:
				if (A_3.NumRefFormula != null)
				{
					num2 = 13;
					continue;
				}
				goto IL_01F8;
			case 2:
			{
				ICombinedRange combinedRange;
				text = combinedRange.RangeGlobalAddress2007;
				goto IL_0117;
			}
			case 3:
				goto IL_0077;
			case 4:
			{
				ICombinedRange combinedRange;
				if (combinedRange != null)
				{
					num2 = 18;
					continue;
				}
				goto IL_0133;
			}
			case 5:
			{
				ICombinedRange combinedRange;
				if (combinedRange == null)
				{
					num2 = 10;
					continue;
				}
				num2 = 2;
				continue;
			}
			case 6:
				goto IL_01F8;
			case 7:
				goto IL_0190;
			case 8:
				A_0.WriteElementString(RecordTableEnumerator.b("♇㽉⅋\u0d4dㅏㅑ㱓㍕", num), RecordTableEnumerator.b("⁇㹉㡋㹍橏絑筓╕㭗㉙㥛㍝şᅡ䩣॥ᡧཀྵɫ᙭ᵯṱታ\u1975\u0a77\u1779ᵻ\u0a7d\uf37f겁\ueb83\uf485\uef87ꖉ\ue88bﲍ\uf18f\ue591ﶓ\uf895ﾗ\uf799\uf09b놝銟銡钣邥螧즩쒫쾭슯욱", num), string.Empty);
				num2 = 14;
				continue;
			case 9:
				goto IL_0133;
			case 10:
				num2 = 12;
				continue;
			case 11:
				if (A_2 == null)
				{
					num2 = 8;
					continue;
				}
				this.ᜀ(A_0, A_2, true);
				num2 = 15;
				continue;
			case 12:
				text = A_1.RangeAddressLocal;
				goto IL_0117;
			case 13:
				IL_0155:
				text2 = A_3.NumRefFormula;
				num2 = 6;
				continue;
			case 14:
				goto IL_00E7;
			case 15:
				goto IL_01A9;
			case 16:
				A_2 = null;
				num2 = 9;
				continue;
			case 17:
			{
				ICombinedRange combinedRange;
				if (!(combinedRange is spr\u20A6))
				{
					num2 = 16;
					continue;
				}
				goto IL_0133;
			}
			case 18:
				num2 = 17;
				continue;
			case 19:
			{
				if (A_1 == null)
				{
					num2 = 7;
					continue;
				}
				ICombinedRange combinedRange = A_1 as ICombinedRange;
				num2 = 5;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			num2 = 19;
			continue;
			IL_0117:
			text2 = text;
			num2 = 4;
			continue;
			IL_0133:
			num2 = 0;
			continue;
			IL_01F8:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0155;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("♇㽉⅋ᱍ㕏㑑", num), RecordTableEnumerator.b("⁇㹉㡋㹍橏絑筓╕㭗㉙㥛㍝şᅡ䩣॥ᡧཀྵɫ᙭ᵯṱታ\u1975\u0a77\u1779ᵻ\u0a7d\uf37f겁\ueb83\uf485\uef87ꖉ\ue88bﲍ\uf18f\ue591ﶓ\uf895ﾗ\uf799\uf09b놝銟銡钣邥螧즩쒫쾭슯욱", num));
				A_0.WriteElementString(RecordTableEnumerator.b("⹇", num), RecordTableEnumerator.b("⁇㹉㡋㹍橏絑筓╕㭗㉙㥛㍝şᅡ䩣॥ᡧཀྵɫ᙭ᵯṱታ\u1975\u0a77\u1779ᵻ\u0a7d\uf37f겁\ueb83\uf485\uef87ꖉ\ue88bﲍ\uf18f\ue591ﶓ\uf895ﾗ\uf799\uf09b놝銟銡钣邥螧즩쒫쾭슯욱", num), text2);
				num2 = 11;
				break;
			}
		}
		IL_0077:
		throw new ArgumentNullException(RecordTableEnumerator.b("㽇㡉╋㩍㕏⁑", num));
		IL_00E7:
		goto IL_0282;
		IL_0190:
		throw new ArgumentNullException(RecordTableEnumerator.b("㩇⭉≋⥍㕏", num));
		IL_01A9:
		IL_0282:
		A_0.WriteEndElement();
	}

	// Token: 0x06005551 RID: 21841 RVA: 0x00365F60 File Offset: 0x00364F60
	private void ᜀ(XmlWriter A_0, IXLSRange A_1, XlsChartSerie A_2)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.ᜀ(A_0, ((XlsRange)A_1).RangeGlobalAddress, A_2);
	}

	// Token: 0x06005552 RID: 21842 RVA: 0x00365FB0 File Offset: 0x00364FB0
	private void ᜀ(XmlWriter A_0, string A_1, XlsChartSerie A_2)
	{
		int num = 17;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1[0] == '=')
				{
					num2 = 7;
					continue;
				}
				goto IL_00C5;
			case 1:
				goto IL_004C;
			case 2:
				goto IL_00C5;
			case 3:
				goto IL_00A5;
			case 4:
				goto IL_0090;
			case 6:
				if (A_2.StrRefFormula == null)
				{
					goto IL_011D;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0085;
				default:
					if (false)
					{
					}
					num2 = 9;
					continue;
				}
				break;
			case 7:
				A_1 = UtilityMethods.ᜀ(A_1);
				num2 = 2;
				continue;
			case 8:
				goto IL_0085;
			case 9:
				if (true)
				{
				}
				A_1 = A_2.StrRefFormula;
				num2 = 3;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			num2 = 8;
			continue;
			IL_0085:
			if (A_1 == null)
			{
				num2 = 4;
				continue;
			}
			num2 = 0;
			continue;
			IL_00C5:
			num2 = 6;
		}
		IL_004C:
		throw new ArgumentNullException(RecordTableEnumerator.b("う㭈≊㥌⩎⍐", num));
		IL_0090:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕆⡈╊⩌⩎", num));
		IL_00A5:
		IL_011D:
		A_0.WriteStartElement(RecordTableEnumerator.b("㑆㵈㥊Ὄ⩎㝐", num), RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢\u0a64ᝦ౨ժᕬɮᵰᕲ\u1a74նᑸ\u1a7aॼ౾꾀\uec82\uf784\ue086Ꚉ\uef8aﾌ\uee8e\ue690朗ﮔ\uf096\uf498\uf79a늜궞醠鎢鎤袦쪨쎪첬\uddae얰", num));
		A_0.WriteElementString(RecordTableEnumerator.b("ⅆ", num), RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢\u0a64ᝦ౨ժᕬɮᵰᕲ\u1a74նᑸ\u1a7aॼ౾꾀\uec82\uf784\ue086Ꚉ\uef8aﾌ\uee8e\ue690朗ﮔ\uf096\uf498\uf79a늜궞醠鎢鎤袦쪨쎪첬\uddae얰", num), A_1);
		A_0.WriteElementString(RecordTableEnumerator.b("㑆㵈㥊\u0e4c⹎㉐㭒ご", num), RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢\u0a64ᝦ౨ժᕬɮᵰᕲ\u1a74նᑸ\u1a7aॼ౾꾀\uec82\uf784\ue086Ꚉ\uef8aﾌ\uee8e\ue690朗ﮔ\uf096\uf498\uf79a늜궞醠鎢鎤袦쪨쎪첬\uddae얰", num), string.Empty);
		A_0.WriteEndElement();
	}

	// Token: 0x06005553 RID: 21843 RVA: 0x0036614C File Offset: 0x0036514C
	private void ᜀ(XmlWriter A_0, IXLSRange A_1, object[] A_2)
	{
		int num = 1;
		int num2 = 9;
		for (;;)
		{
			string text;
			switch (num2)
			{
			case 0:
				A_0.WriteElementString(RecordTableEnumerator.b("娶䰸场䤼嘾\u0d40㕂⥄ᑆ㵈㥊\u0e4c⹎㉐㭒ご", num), RecordTableEnumerator.b("弶䴸伺䴼Ծ湀求㙄⑆ⅈ⹊⁌⹎≐絒㩔❖㱘㕚╜㉞ൠբ\u0a64ᕦѨ੪ᥬᱮ彰ᱲݴၶ噸ὺ\u0f7cṾ\uf680\uea82\ueb84\ue086\ue488\ue78aꊌ붎ꆐꎒꎔ뢖滛\uf39aﲜ\ued9e햠", num), string.Empty);
				num2 = 10;
				continue;
			case 1:
				text = A_1.RangeGlobalAddress;
				goto IL_0152;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_011E;
				default:
					goto IL_00F6;
				}
				break;
			case 3:
				goto IL_0129;
			case 4:
				if (A_2 == null)
				{
					num2 = 0;
					continue;
				}
				this.ᜀ(A_0, A_2, true);
				num2 = 7;
				continue;
			case 5:
			{
				ICombinedRange combinedRange;
				text = combinedRange.RangeGlobalAddress2007;
				goto IL_0152;
			}
			case 6:
			{
				if (A_1 == null)
				{
					goto IL_011E;
				}
				ICombinedRange combinedRange = A_1 as ICombinedRange;
				num2 = 8;
				continue;
			}
			case 7:
				goto IL_00AE;
			case 8:
			{
				ICombinedRange combinedRange;
				if (combinedRange == null)
				{
					if (true)
					{
					}
					num2 = 11;
					continue;
				}
				num2 = 5;
				continue;
			}
			case 10:
				goto IL_008B;
			case 11:
				num2 = 1;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			num2 = 6;
			continue;
			IL_011E:
			num2 = 3;
			continue;
			IL_0152:
			string text2 = text;
			A_0.WriteStartElement(RecordTableEnumerator.b("娶䰸场䤼嘾\u0d40㕂⥄ᑆ㵈㥊Ὄ⩎㝐", num), RecordTableEnumerator.b("弶䴸伺䴼Ծ湀求㙄⑆ⅈ⹊⁌⹎≐絒㩔❖㱘㕚╜㉞ൠբ\u0a64ᕦѨ੪ᥬᱮ彰ᱲݴၶ噸ὺ\u0f7cṾ\uf680\uea82\ueb84\ue086\ue488\ue78aꊌ붎ꆐꎒꎔ뢖滛\uf39aﲜ\ued9e햠", num));
			A_0.WriteElementString(RecordTableEnumerator.b("儶", num), RecordTableEnumerator.b("弶䴸伺䴼Ծ湀求㙄⑆ⅈ⹊⁌⹎≐絒㩔❖㱘㕚╜㉞ൠբ\u0a64ᕦѨ੪ᥬᱮ彰ᱲݴၶ噸ὺ\u0f7cṾ\uf680\uea82\ueb84\ue086\ue488\ue78aꊌ붎ꆐꎒꎔ뢖滛\uf39aﲜ\ued9e햠", num), text2);
			num2 = 4;
		}
		IL_008B:
		IL_00AE:
		goto IL_01CC;
		IL_00F6:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䀶䬸刺䤼娾㍀", num));
		IL_0129:
		throw new ArgumentNullException(RecordTableEnumerator.b("䔶堸唺娼娾", num));
		IL_01CC:
		A_0.WriteEndElement();
	}

	// Token: 0x06005554 RID: 21844 RVA: 0x0036632C File Offset: 0x0036532C
	private void ᜁ(XmlWriter A_0, XlsChart A_1, RelationsCollection A_2)
	{
		for (;;)
		{
			spr\u2433 spr_u = new spr\u2433();
			int num = 11;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02BA;
					default:
						goto IL_01C7;
					}
					break;
				case 1:
					goto IL_02BA;
				case 2:
					goto IL_01D2;
				case 3:
					num = 10;
					continue;
				case 4:
					if (A_1.IsValueAxisAvail)
					{
						num = 15;
						continue;
					}
					goto IL_01D2;
				case 5:
					goto IL_0175;
				case 6:
					if (Array.IndexOf<int>(A_1.SerializedAxisIds.ToArray(), (A_1.PrimaryCategoryAxis as XlsChartAxis).AxisId) >= 0)
					{
						num = 21;
						continue;
					}
					goto IL_0111;
				case 7:
					spr_u.ᜀ(A_0, A_1.PrimarySerieAxis, A_2);
					num = 0;
					continue;
				case 8:
					if (A_1.IsSecondaryValueAxisAvail)
					{
						num = 14;
						continue;
					}
					goto IL_0137;
				case 9:
					num = 6;
					continue;
				case 10:
					if (Array.IndexOf<int>(A_1.SerializedAxisIds.ToArray(), (A_1.SecondaryCategoryAxis as XlsChartAxis).AxisId) >= 0)
					{
						num = 18;
						continue;
					}
					goto IL_0175;
				case 11:
					if (A_1.IsCategoryAxisAvail)
					{
						num = 9;
						continue;
					}
					goto IL_0111;
				case 12:
					if (A_1.IsSecondaryCategoryAxisAvail)
					{
						num = 3;
						continue;
					}
					goto IL_0175;
				case 13:
					if (Array.IndexOf<int>(A_1.SerializedAxisIds.ToArray(), (A_1.PrimaryValueAxis as XlsChartAxis).AxisId) >= 0)
					{
						num = 1;
						continue;
					}
					goto IL_01D2;
				case 14:
					if (true)
					{
					}
					num = 22;
					continue;
				case 15:
					num = 13;
					continue;
				case 16:
					spr_u.ᜀ(A_0, A_1.SecondaryValueAxis, A_2);
					num = 20;
					continue;
				case 17:
					goto IL_0111;
				case 18:
					spr_u.ᜀ(A_0, A_1.SecondaryCategoryAxis, A_2);
					num = 5;
					continue;
				case 19:
					if (A_1.IsSeriesAxisAvail)
					{
						num = 7;
						continue;
					}
					return;
				case 20:
					goto IL_0137;
				case 21:
					spr_u.ᜀ(A_0, A_1.PrimaryCategoryAxis, A_2);
					num = 17;
					continue;
				case 22:
					if (Array.IndexOf<int>(A_1.SerializedAxisIds.ToArray(), (A_1.SecondaryValueAxis as XlsChartAxis).AxisId) >= 0)
					{
						num = 16;
						continue;
					}
					goto IL_0137;
				}
				break;
				IL_0111:
				num = 4;
				continue;
				IL_0137:
				num = 19;
				continue;
				IL_0175:
				num = 8;
				continue;
				IL_01D2:
				num = 12;
				continue;
				IL_02BA:
				spr_u.ᜀ(A_0, A_1.PrimaryValueAxis, A_2);
				num = 2;
			}
		}
		IL_01C7:
		if (false)
		{
		}
	}

	// Token: 0x06005555 RID: 21845 RVA: 0x00366614 File Offset: 0x00365614
	private void ᜀ(XmlWriter A_0, XlsChart A_1, RelationsCollection A_2)
	{
		for (;;)
		{
			spr\u2433 spr_u = new spr\u2433();
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					spr_u.ᜀ(A_0, A_1.PrimarySerieAxis, A_2);
					num = 6;
					continue;
				case 1:
					spr_u.ᜀ(A_0, A_1.PrimaryCategoryAxis, A_2);
					num = 7;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0045;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						goto IL_004F;
					}
					break;
				case 3:
					if (A_1.IsValueAxisAvail)
					{
						num = 8;
						continue;
					}
					goto IL_004F;
				case 4:
					if (A_1.IsCategoryAxisAvail)
					{
						goto IL_0045;
					}
					goto IL_00EB;
				case 5:
					if (A_1.IsPivot3DChart)
					{
						num = 0;
						continue;
					}
					return;
				case 6:
					return;
				case 7:
					goto IL_00EB;
				case 8:
					spr_u.ᜀ(A_0, A_1.PrimaryValueAxis, A_2);
					num = 2;
					continue;
				}
				break;
				IL_0045:
				num = 1;
				continue;
				IL_004F:
				num = 5;
				continue;
				IL_00EB:
				num = 3;
			}
		}
	}

	// Token: 0x06005556 RID: 21846 RVA: 0x00366734 File Offset: 0x00365734
	private void ᜀ(XmlWriter A_0, XlsChartSerie A_1)
	{
		int num = 16;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007B;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 1:
				if (A_1 == null)
				{
					goto IL_007B;
				}
				goto IL_00A1;
			case 2:
				goto IL_0050;
			case 3:
				goto IL_0083;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			num2 = 1;
			continue;
			IL_007B:
			num2 = 3;
		}
		IL_0050:
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅅ㩇⍉㡋⭍≏", num));
		IL_0083:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("㕅ⵇ㡉╋⭍⍏", num));
		IL_00A1:
		XlsChartSerieDataFormat xlsChartSerieDataFormat = (XlsChartSerieDataFormat)A_1.Format;
		this.ᜀ(A_0, xlsChartSerieDataFormat);
	}

	// Token: 0x06005557 RID: 21847 RVA: 0x003667F8 File Offset: 0x003657F8
	private void ᜀ(XmlWriter A_0, XlsChartSerieDataFormat A_1)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			int num2 = 2;
			for (;;)
			{
				IWorkbook parentWorkbook;
				double num3;
				switch (num2)
				{
				case 0:
					if (!A_1.IsSupportFill)
					{
						num2 = 4;
						continue;
					}
					num2 = 28;
					continue;
				case 1:
					goto IL_03D2;
				case 3:
					A_1.MarkerLineStream.Position = 0L;
					ShapeParser.WriteNodeFromStream(A_0, A_1.MarkerLineStream);
					num2 = 19;
					continue;
				case 4:
					num2 = 9;
					continue;
				case 5:
					if (!A_1.MarkerFormat.ᜀ())
					{
						num2 = 33;
						continue;
					}
					goto IL_01FC;
				case 6:
				{
					spr\u208B spr_u208B = new spr\u208B();
					spr_u208B.ᜁ(A_0, A_1.MarkerGradient, parentWorkbook);
					num2 = 21;
					continue;
				}
				case 7:
					if (!A_1.MarkerFormat.ᜇ())
					{
						num2 = 29;
						continue;
					}
					goto IL_04B8;
				case 8:
					if (A_1.IsMarker)
					{
						num2 = 24;
						continue;
					}
					goto IL_028F;
				case 9:
					num3 = 0.0;
					goto IL_025F;
				case 10:
					if (A_1.EffectListStream != null)
					{
						num2 = 20;
						continue;
					}
					goto IL_00FA;
				case 11:
					goto IL_0447;
				case 12:
					goto IL_028A;
				case 13:
					if (true)
					{
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("圹崻䰽⬿❁㙃", num), RecordTableEnumerator.b("刹䠻䨽〿硁歃楅㭇⥉\u244b⭍㵏㍑❓硕㝗⩙㥛そᡟཡࡣeݧᡩū\u0f6dѯű婳\u1975\u0a77ᵹ卻\u1a7d\uf27f\ue381\uf383\uef85\ue687\ued89\ue18b\ue28d뾏ꂑ꒓ꚕ꺗떙ﾛ\uf69d솟킡킣", num));
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("䤹䔻匽∿ⵁ⡃", num), XLSXChartMarkerType.none.ToString());
					A_0.WriteEndElement();
					num2 = 1;
					continue;
				case 14:
					if (A_1.MarkerFormat.ᜀ())
					{
						num2 = 25;
						continue;
					}
					goto IL_046F;
				case 15:
					if (A_1.IsMarkerSupported)
					{
						num2 = 13;
						continue;
					}
					return;
				case 16:
					num2 = 5;
					continue;
				case 17:
					goto IL_00FA;
				case 18:
					if (A_1.MarkerLineStream != null)
					{
						num2 = 3;
						continue;
					}
					spr\u2541.ᜀ(A_0, A_1.MarkerForegroundColor, parentWorkbook, A_1.MarkerFormat.ᜅ(), A_1.MarkerTransparencyValue);
					num2 = 11;
					continue;
				case 19:
					goto IL_0447;
				case 20:
					ShapeParser.WriteNodeFromStream(A_0, A_1.EffectListStream);
					num2 = 17;
					continue;
				case 21:
					goto IL_046F;
				case 22:
					num2 = 8;
					continue;
				case 23:
					if (A_1.MarkerGradient != null)
					{
						num2 = 6;
						continue;
					}
					num2 = 0;
					continue;
				case 24:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_028A;
					default:
						if (false)
						{
						}
						num2 = 26;
						continue;
					}
					break;
				case 25:
					A_0.WriteElementString(RecordTableEnumerator.b("吹医砽⤿⹁⡃", num), RecordTableEnumerator.b("刹䠻䨽〿硁歃楅㭇⥉\u244b⭍㵏㍑❓硕㝗⩙㥛そᡟཡࡣeݧᡩū\u0f6dѯű婳\u1975\u0a77ᵹ卻\u1a7d\uf27f\ue381\uf383\uef85\ue687\ued89\ue18b\ue28d뾏ꂑ꒓ꚕ꺗떙\uf19bﾝ즟첡", num), string.Empty);
					num2 = 31;
					continue;
				case 26:
					if (!A_1.IsAutoMarker)
					{
						num2 = 30;
						continue;
					}
					return;
				case 27:
					if (A_1.EffectListStream == null)
					{
						num2 = 16;
						continue;
					}
					goto IL_01FC;
				case 28:
					num3 = A_1.Fill.Transparency;
					goto IL_025F;
				case 29:
					A_0.WriteStartElement(RecordTableEnumerator.b("䤹䰻渽㈿", num), RecordTableEnumerator.b("刹䠻䨽〿硁歃楅㭇⥉\u244b⭍㵏㍑❓硕㝗⩙㥛そᡟཡࡣeݧᡩū\u0f6dѯű婳\u1975\u0a77ᵹ卻\u1a7d\uf27f\ue381\uf383\uef85\ue687\ued89\ue18b\ue28d뾏ꂑ꒓ꚕ꺗떙ﾛ\uf69d솟킡킣", num));
					parentWorkbook = A_1.ParentXlsChart.ParentWorkbook;
					num2 = 27;
					continue;
				case 30:
				{
					A_0.WriteStartElement(RecordTableEnumerator.b("圹崻䰽⬿❁㙃", num), RecordTableEnumerator.b("刹䠻䨽〿硁歃楅㭇⥉\u244b⭍㵏㍑❓硕㝗⩙㥛そᡟཡࡣeݧᡩū\u0f6dѯű婳\u1975\u0a77ᵹ卻\u1a7d\uf27f\ue381\uf383\uef85\ue687\ued89\ue18b\ue28d뾏ꂑ꒓ꚕ꺗떙ﾛ\uf69d솟킡킣", num));
					XLSXChartMarkerType markerStyle = (XLSXChartMarkerType)A_1.MarkerStyle;
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("䤹䔻匽∿ⵁ⡃", num), markerStyle.ToString());
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("䤹唻䐽┿", num), A_1.MarkerSize.ToString());
					num2 = 7;
					continue;
				}
				case 31:
					goto IL_046F;
				case 32:
					goto IL_010C;
				case 33:
					num2 = 23;
					continue;
				}
				if (A_1.IsMarkerSupported)
				{
					num2 = 22;
					continue;
				}
				goto IL_028F;
				IL_00FA:
				A_0.WriteEndElement();
				num2 = 32;
				continue;
				IL_01FC:
				num2 = 14;
				continue;
				IL_025F:
				double num4 = num3;
				spr\u1CFF.ᜀ(A_0, A_1.MarkerBackgroundColor, false, parentWorkbook, 1.0 - num4);
				num2 = 12;
				continue;
				IL_028F:
				num2 = 15;
				continue;
				IL_0447:
				num2 = 10;
				continue;
				IL_046F:
				num2 = 18;
				continue;
				IL_028A:
				goto IL_046F;
			}
			IL_010C:
			goto IL_04B8;
			IL_03D2:
			return;
			IL_04B8:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06005558 RID: 21848 RVA: 0x00366D00 File Offset: 0x00365D00
	internal static void ᜀ(XmlWriter A_0, Color A_1, IWorkbook A_2)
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
		spr\u2541.ᜀ(A_0, A_1, A_2, false);
	}

	// Token: 0x06005559 RID: 21849 RVA: 0x00366D44 File Offset: 0x00365D44
	internal static void ᜀ(XmlWriter A_0, Color A_1, IWorkbook A_2, bool A_3, double A_4)
	{
		int num = 7;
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
		for (;;)
		{
			A_0.WriteStartElement(RecordTableEnumerator.b("儼儾", num), RecordTableEnumerator.b("唼䬾㕀㍂罄框晈㡊⹌❎㑐㹒㑔\u2456睘㑚ⵜ㩞འ᭢ࡤ୦ཨѪὬɮၰݲٴ奶ᙸॺ\u1a7c偾\ue580\uf182\ue484\uf086\ue088\ue58a\uea8c\ue28e\ufd90벒ꞔꞖꦘ궚늜\uf29e삠쪢쮤", num));
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00B8;
				case 1:
					if (true)
					{
					}
					if (!A_3)
					{
						num2 = 3;
						continue;
					}
					A_0.WriteElementString(RecordTableEnumerator.b("匼倾\u0740⩂⥄⭆", num), RecordTableEnumerator.b("唼䬾㕀㍂罄框晈㡊⹌❎㑐㹒㑔\u2456睘㑚ⵜ㩞འ᭢ࡤ୦ཨѪὬɮၰݲٴ奶ᙸॺ\u1a7c偾\ue580\uf182\ue484\uf086\ue088\ue58a\uea8c\ue28e\ufd90벒ꞔꞖꦘ궚늜\uf29e삠쪢쮤", num), string.Empty);
					num2 = 0;
					continue;
				case 2:
					goto IL_00D5;
				case 3:
					spr\u1CFF.ᜀ(A_0, A_1, false, A_2, A_4);
					num2 = 2;
					continue;
				}
				break;
			}
		}
		IL_00B8:
		IL_00D5:
		A_0.WriteEndElement();
	}

	// Token: 0x0600555A RID: 21850 RVA: 0x00366E30 File Offset: 0x00365E30
	internal static void ᜀ(XmlWriter A_0, Color A_1, IWorkbook A_2, bool A_3)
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
		spr\u2541.ᜀ(A_0, A_1, A_2, A_3, 1.0);
	}

	// Token: 0x0600555B RID: 21851 RVA: 0x00366E80 File Offset: 0x00365E80
	private void ᜀ(XmlWriter A_0, XlsChart A_1, XlsChartSerie A_2)
	{
		int num = 2;
		for (;;)
		{
			switch (0)
			{
			default:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0037;
				}
				break;
			}
		}
		IL_0037:
		if (true)
		{
		}
		if (false)
		{
		}
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_018E;
			case 2:
				goto IL_016E;
			case 3:
			{
				XlsChartFormat xlsChartFormat;
				if (xlsChartFormat.IsDropBar)
				{
					num2 = 5;
					continue;
				}
				return;
			}
			case 4:
				goto IL_0082;
			case 5:
			{
				XlsChartFormat xlsChartFormat;
				IChartDropBar firstDropBar = xlsChartFormat.FirstDropBar;
				IChartDropBar secondDropBar = xlsChartFormat.SecondDropBar;
				A_0.WriteStartElement(RecordTableEnumerator.b("䴷䨹砻儽㜿ⱁك❅㩇㥉", num), RecordTableEnumerator.b("倷丹䠻丽稿流歃㕅⭇≉⥋⍍ㅏ⅑穓㥕⡗㽙㉛♝ൟ\u0e61ɣ॥\u1a67ݩ൫\u1a6d\u036f山\u1b73ѵί啹\u187b౽\ue17f\uf581\ued83\ue885\uef87\ue789\ue08bꆍꊏꊑ꒓ꂕ랗蓮\uf49bﾝ튟횡", num));
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("強嬹䰻椽⤿♁ぃ⹅", num), firstDropBar.GapWidth.ToString());
				this.ᜀ(A_0, firstDropBar, RecordTableEnumerator.b("䴷䨹縻弽㈿ㅁ", num), A_1);
				this.ᜀ(A_0, secondDropBar, RecordTableEnumerator.b("尷唹䬻倽ȿ⍁㙃㕅", num), A_1);
				A_0.WriteEndElement();
				num2 = 2;
				continue;
			}
			case 6:
			{
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				XlsChartFormat xlsChartFormat = (XlsChartFormat)A_2.Format.Options;
				num2 = 3;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 4;
			}
			else
			{
				num2 = 6;
			}
		}
		IL_0082:
		throw new ArgumentNullException(RecordTableEnumerator.b("伷䠹唻䨽┿ぁ", num));
		IL_016E:
		return;
		IL_018E:
		throw new ArgumentNullException(RecordTableEnumerator.b("嬷刹崻䰽㐿", num));
	}

	// Token: 0x0600555C RID: 21852 RVA: 0x00367020 File Offset: 0x00366020
	private void ᜀ(XmlWriter A_0, IChartDropBar A_1, string A_2, XlsChart A_3)
	{
		int num = 3;
		for (;;)
		{
			IL_0009:
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_008F;
				case 1:
					num2 = 3;
					continue;
				case 2:
					if (A_1 == null)
					{
						num2 = 6;
						continue;
					}
					num2 = 7;
					continue;
				case 3:
					if (A_2.Length == 0)
					{
						num2 = 0;
						continue;
					}
					goto IL_0106;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 5:
					goto IL_006A;
				case 6:
					goto IL_00E6;
				case 7:
					if (A_2 != null)
					{
						num2 = 1;
						continue;
					}
					goto IL_00B9;
				}
				if (A_0 == null)
				{
					num2 = 5;
				}
				else
				{
					num2 = 2;
				}
			}
		}
		IL_006A:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("丸䤺吼䬾⑀ㅂ", num));
		IL_008F:
		IL_00B9:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䴸娺娼焾\u2040⹂⁄", num));
		IL_00E6:
		throw new ArgumentNullException(RecordTableEnumerator.b("崸䤺刼伾\u0340≂㝄", num));
		IL_0106:
		A_0.WriteStartElement(A_2, RecordTableEnumerator.b("儸伺䤼伾筀求橄㑆⩈⍊⡌≎ぐ⁒答㡖⥘㹚㍜❞ౠར\u0364ࡦ᭨٪౬\u1b6eɰ嵲\u1a74նṸ呺\u197cൾ\ue080\uf482\uec84\ue986\uee88\ue68a\ue18cꂎꎐꎒꖔꆖ뚘\uf89a\uf59cﺞ펠힢", num));
		spr\u1CFF.ᜀ(A_0, A_1, A_3, false);
		A_0.WriteEndElement();
	}

	// Token: 0x0600555D RID: 21853 RVA: 0x00367158 File Offset: 0x00366158
	internal void ᜃ(XmlWriter A_0, XlsChart A_1, string A_2)
	{
		int num = 9;
		for (;;)
		{
			IL_0009:
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 4;
					continue;
				case 1:
					if (A_1 == null)
					{
						num2 = 3;
						continue;
					}
					num2 = 6;
					continue;
				case 2:
					goto IL_006A;
				case 3:
					goto IL_00E6;
				case 4:
					if (A_2.Length == 0)
					{
						num2 = 7;
						continue;
					}
					goto IL_0106;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 6:
					if (A_2 != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_00B1;
				case 7:
					goto IL_0087;
				}
				if (A_0 == null)
				{
					num2 = 2;
				}
				else
				{
					num2 = 1;
				}
			}
		}
		IL_006A:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠾㍀⩂ㅄ≆㭈", num));
		IL_0087:
		IL_00B1:
		if (true)
		{
		}
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("嬾㍀≂㉄⹆❈ⱊὌ⩎㵐㉒⅔㹖㙘㕚", num));
		IL_00E6:
		throw new ArgumentNullException(RecordTableEnumerator.b("尾⥀≂㝄㍆", num));
		IL_0106:
		A_0.WriteStartDocument();
		A_0.WriteStartElement(RecordTableEnumerator.b("尾⥀≂㝄㍆㩈⍊⡌⩎═", num), RecordTableEnumerator.b("圾㕀㝂㕄絆晈摊㹌ⱎ㥐㙒㡔㙖⩘畚㉜⽞Ѡ\u0d62ᵤ੦ը൪ɬᵮᱰቲŴѶ坸ᑺ\u0f7c\u187e꺀\uf082\uf584\uf586\uec88\uea8a\ue98cﲎ戀\uf692\uf094\ue396\uf498\uf79a늜궞醠鎢鎤袦쒨쪪쒬솮", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("䜾ⱀ⽂⭄㑆", num), RecordTableEnumerator.b("䴾", num), null, RecordTableEnumerator.b("圾㕀㝂㕄絆晈摊㹌ⱎ㥐㙒㡔㙖⩘畚㉜⽞Ѡ\u0d62ᵤ੦ը൪ɬᵮᱰቲŴѶ坸ᑺ\u0f7c\u187e꺀\uec82\ue384\ue186\ue088\ue88a\ue88c쮎ﺐ\uf092\ue094殺ﲘ\uf59a\ue99c낞鎠鎢閤醦蚨\ud9aa좬쎮킰잲\udcb4\ud8b6ힸ좺햼횾뇀냂", num));
		A_0.WriteElementString(RecordTableEnumerator.b("䰾⥀♂⁄㍆᥈㥊", num), string.Empty);
		A_0.WriteStartElement(RecordTableEnumerator.b("䰾⥀♂⁄㍆Ὀ≊⡌㡎≐", num));
		A_0.WriteStartElement(RecordTableEnumerator.b("䰾⥀♂⁄㍆Ὀ≊⡌㡎", num));
		spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("䔾⹀ⱂ⡄ᑆ⩈⩊⅌⩎", num), A_1.Zoom, 100);
		A_0.WriteAttributeString(RecordTableEnumerator.b("䠾⹀ㅂ⹄╆♈⑊♌᥎㡐㙒≔Ṗ㵘", num), RecordTableEnumerator.b("\u0f3e", num));
		spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("䔾⹀ⱂ⡄ፆ♈\u0d4a\u244c㭎", num), A_1.ZoomToFit, false);
		A_0.WriteEndElement();
		A_0.WriteEndElement();
		XlsWorkbook parentWorkbook = A_1.ParentWorkbook;
		spr\u1B7A spr_u1B7A = parentWorkbook.DataHolder.ᜍ();
		spr_u1B7A.ᜁ(A_0, A_1);
		spr\u171C spr_u171C = new spr\u1CDC();
		spr\u1B7A.ᜂ(A_0, A_1.PageSetup, spr_u171C);
		spr\u1B7A.ᜁ(A_0, A_1.PageSetup, spr_u171C);
		spr\u1B7A.ᜀ(A_0, A_1.PageSetupBase, spr_u171C);
		A_0.WriteStartElement(RecordTableEnumerator.b("嬾㍀≂㉄⹆❈ⱊ", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("嘾╀", num), RecordTableEnumerator.b("圾㕀㝂㕄絆晈摊㹌ⱎ㥐㙒㡔㙖⩘畚㉜⽞Ѡ\u0d62ᵤ੦ը൪ɬᵮᱰቲŴѶ坸ᑺ\u0f7c\u187e꺀\uec82\ue384\ue186\ue088\ue88a\ue88c쮎ﺐ\uf092\ue094殺ﲘ\uf59a\ue99c낞鎠鎢閤醦蚨\ud9aa좬쎮킰잲\udcb4\ud8b6ힸ좺햼횾뇀냂", num), A_2);
		A_0.WriteEndElement();
		spr_u1B7A.ᜀ(A_0, A_1);
		spr\u1B7A.ᜀ(A_0, A_1, new spr\u1A61(), null);
		A_0.WriteEndElement();
	}

	// Token: 0x0600555E RID: 21854 RVA: 0x0036740C File Offset: 0x0036640C
	public void ᜂ(XmlWriter A_0, XlsChart A_1, string A_2)
	{
		int num = 11;
		int num4;
		for (;;)
		{
			int num2 = 3;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					goto IL_0202;
				case 1:
					num2 = 5;
					continue;
				case 2:
					goto IL_0082;
				case 4:
					num3 = 8666049;
					goto IL_022C;
				case 5:
					goto IL_006E;
				case 6:
					num3 = (int)A_1.Width;
					goto IL_022C;
				case 7:
					num2 = 6;
					continue;
				case 8:
					if (A_1.Width > 0.0)
					{
						num2 = 7;
						continue;
					}
					num2 = 4;
					continue;
				case 9:
					goto IL_0061;
				case 10:
					if (A_1 == null)
					{
						num2 = 0;
						continue;
					}
					if (true)
					{
					}
					A_0.WriteStartDocument(true);
					A_0.WriteStartElement(RecordTableEnumerator.b("㥀❂㝄", num), RecordTableEnumerator.b("㙀あń㕆", num), RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\ue184\uf586\ue888ﲊ\ue48c\ue18e\uf690ﺒ璉뢖ꮘꮚ궜ꦞ躠킢햤햦첨쪪즬\udcae\ud9b0횲킴쎶ﶸ즺\udcbc좾\ua8c0귂ꋄ", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("㥀⹂⥄⥆㩈", num), RecordTableEnumerator.b("\u2040", num), null, RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\ue184\uf586\ue888ﲊ\ue48c\ue18e\uf690ﺒ璉뢖ꮘꮚ궜ꦞ躠캢쒤캦잨", num));
					A_0.WriteStartElement(RecordTableEnumerator.b("\u2040⅂㙄⡆╈㹊㥌⩎ၐ㵒㙔㽖㙘⥚", num), RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\ue184\uf586\ue888ﲊ\ue48c\ue18e\uf690ﺒ璉뢖ꮘꮚ궜ꦞ躠킢햤햦첨쪪즬\udcae\ud9b0횲킴쎶ﶸ즺\udcbc좾\ua8c0귂ꋄ", num));
					A_0.WriteStartElement(RecordTableEnumerator.b("ㅀⱂ㙄", num), RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\ue184\uf586\ue888ﲊ\ue48c\ue18e\uf690ﺒ璉뢖ꮘꮚ궜ꦞ躠킢햤햦첨쪪즬\udcae\ud9b0횲킴쎶ﶸ즺\udcbc좾\ua8c0귂ꋄ", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("㥀", num), RecordTableEnumerator.b("煀", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("㡀", num), RecordTableEnumerator.b("煀", num));
					A_0.WriteEndElement();
					num2 = 8;
					continue;
				case 11:
					if (A_1.Height > 0.0)
					{
						num2 = 1;
						continue;
					}
					num2 = 2;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 9;
					continue;
				}
				num2 = 10;
				continue;
				IL_022C:
				num4 = num3;
				num2 = 11;
			}
			IL_0082:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0098;
			}
		}
		IL_0061:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙀ㅂⱄ㍆ⱈ㥊", num));
		IL_006E:
		int num5 = (int)A_1.Height;
		goto IL_026E;
		IL_0098:
		if (false)
		{
		}
		num5 = 6293304;
		goto IL_026E;
		IL_0202:
		throw new ArgumentNullException(RecordTableEnumerator.b("≀⭂⑄㕆㵈", num));
		IL_026E:
		int num6 = num5;
		spr\u1B7A.ᜀ(A_0, new Size(num4, num6));
		A_0.WriteStartElement(RecordTableEnumerator.b("♀ㅂ⑄㝆ⅈ≊⹌\u094e⍐㉒㡔㉖", num), RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\ue184\uf586\ue888ﲊ\ue48c\ue18e\uf690ﺒ璉뢖ꮘꮚ궜ꦞ躠킢햤햦첨쪪즬\udcae\ud9b0횲킴쎶ﶸ즺\udcbc좾\ua8c0귂ꋄ", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("ⱀ≂♄㕆♈", num), string.Empty);
		A_0.WriteStartElement(RecordTableEnumerator.b("⽀㕂Ʉ㕆⡈㭊╌♎㉐ᕒ❔㙖㑘㹚൜ⵞ", num), RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\ue184\uf586\ue888ﲊ\ue48c\ue18e\uf690ﺒ璉뢖ꮘꮚ궜ꦞ躠킢햤햦첨쪪즬\udcae\ud9b0횲킴쎶ﶸ즺\udcbc좾\ua8c0귂ꋄ", num));
		A_0.WriteStartElement(RecordTableEnumerator.b("≀\u0d42㍄ᝆ㭈", num), RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\ue184\uf586\ue888ﲊ\ue48c\ue18e\uf690ﺒ璉뢖ꮘꮚ궜ꦞ躠킢햤햦첨쪪즬\udcae\ud9b0횲킴쎶ﶸ즺\udcbc좾\ua8c0귂ꋄ", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("⡀❂", num), RecordTableEnumerator.b("獀", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("⽀≂⡄≆", num), A_1.Name);
		A_0.WriteEndElement();
		A_0.WriteStartElement(RecordTableEnumerator.b("≀\u0d42㍄F㭈⩊㵌❎㡐げፔ╖㡘㙚㡜ཞ፠", num), RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\ue184\uf586\ue888ﲊ\ue48c\ue18e\uf690ﺒ璉뢖ꮘꮚ궜ꦞ躠킢햤햦첨쪪즬\udcae\ud9b0횲킴쎶ﶸ즺\udcbc좾\ua8c0귂ꋄ", num));
		A_0.WriteStartElement(RecordTableEnumerator.b("♀ㅂ⑄㝆ⅈ≊⹌\u094e⍐㉒㡔㉖ᕘ㑚㹜㑞በ", num), RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\ue184\uf586\ue888ﲊ\ue48c\ue18e\uf690ﺒ璉뢖ꮘꮚ궜ꦞ躠캢쒤캦잨", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("⽀ⱂɄ㕆㥈", num), RecordTableEnumerator.b("灀", num));
		A_0.WriteEndElement();
		A_0.WriteEndElement();
		A_0.WriteEndElement();
		spr\u1A78.ᜀ(A_0, RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\ue184\uf586\ue888ﲊ\ue48c\ue18e\uf690ﺒ璉뢖ꮘꮚ궜ꦞ躠킢햤햦첨쪪즬\udcae\ud9b0횲킴쎶ﶸ즺\udcbc좾\ua8c0귂ꋄ", num), RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\ue184\uf586\ue888ﲊ\ue48c\ue18e\uf690ﺒ璉뢖ꮘꮚ궜ꦞ躠캢쒤캦잨", num), 0, 0, 0, 0);
		A_0.WriteStartElement(RecordTableEnumerator.b("♀ㅂ⑄㝆ⅈ≊⹌", num), RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\ue184\uf586\ue888ﲊ\ue48c\ue18e\uf690ﺒ璉뢖ꮘꮚ궜ꦞ躠캢쒤캦잨", num));
		A_0.WriteStartElement(RecordTableEnumerator.b("♀ㅂ⑄㝆ⅈ≊⹌\u0b4eぐ❒㑔", num), RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\ue184\uf586\ue888ﲊ\ue48c\ue18e\uf690ﺒ璉뢖ꮘꮚ궜ꦞ躠캢쒤캦잨", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("㑀ㅂⱄ", num), RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\ue184\uf586\ue888ﲊ\ue48c\ue18e\uf690ﺒ璉뢖ꮘꮚ궜ꦞ躠삢춤욦\udba8\udfaa", num));
		A_0.WriteStartElement(RecordTableEnumerator.b("≀", num), RecordTableEnumerator.b("≀⭂⑄㕆㵈", num), RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\ue184\uf586\ue888ﲊ\ue48c\ue18e\uf690ﺒ璉뢖ꮘꮚ궜ꦞ躠삢춤욦\udba8\udfaa", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("⡀❂", num), RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\uea84\ue186\uef88\ue28a\uee8c\uea8e햐ﲒ\uf694\ue296\uf498ﺚ\uf39c\ueb9e躠醢閤鞦龨蒪\udfac쪮\uddb0튲솴\udeb6횸햺캼ힾ\ua8c0돂뛄", num), A_2);
		A_0.WriteEndElement();
		A_0.WriteEndElement();
		A_0.WriteEndElement();
		A_0.WriteEndElement();
		A_0.WriteElementString(RecordTableEnumerator.b("≀⽂ⱄ≆❈㽊\u094c⹎═㉒", num), RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\ue184\uf586\ue888ﲊ\ue48c\ue18e\uf690ﺒ璉뢖ꮘꮚ궜ꦞ躠킢햤햦첨쪪즬\udcae\ud9b0횲킴쎶ﶸ즺\udcbc좾\ua8c0귂ꋄ", num), string.Empty);
		A_0.WriteEndElement();
		A_0.WriteEndElement();
	}

	// Token: 0x0600555F RID: 21855 RVA: 0x003678F8 File Offset: 0x003668F8
	private void ᜀ(XmlWriter A_0, XlsChart A_1)
	{
		int num = 9;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1.HasDataTable)
				{
					num2 = 7;
					continue;
				}
				return;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					goto IL_0168;
				}
				break;
			case 3:
				goto IL_0163;
			case 4:
			{
				IChartDataTable dataTable;
				XlsWorkbook parentWorkbook = ((dataTable as ChartDataTableXls).Parent as XlsChart).ParentWorkbook;
				this.ᜀ(A_0, dataTable.TextArea, parentWorkbook, 10.0);
				num2 = 2;
				continue;
			}
			case 5:
				goto IL_0057;
			case 6:
			{
				bool flag;
				if (!flag)
				{
					num2 = 4;
					continue;
				}
				goto IL_0168;
			}
			case 7:
			{
				IChartDataTable dataTable = A_1.DataTable;
				A_0.WriteStartElement(RecordTableEnumerator.b("嬾ᕀ≂❄⭆ⱈ", num), RecordTableEnumerator.b("圾㕀㝂㕄絆晈摊㹌ⱎ㥐㙒㡔㙖⩘畚㉜⽞Ѡ\u0d62ᵤ੦ը൪ɬᵮᱰቲŴѶ坸ᑺ\u0f7c\u187e꺀\ue782\uf784\ue686ﺈ\ue28a\ue38c\ue88eﲐﾒ몔ꖖꦘꮚꮜ낞슠쮢쒤햦\udda8", num));
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("䰾⥀ⱂ㉄ཆ♈㥊㝌ൎ㹐⅒ㅔ㉖⭘", num), dataTable.HasHorzBorder);
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("䰾⥀ⱂ㉄ᅆⱈ㥊㥌ൎ㹐⅒ㅔ㉖⭘", num), dataTable.HasVertBorder);
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("䰾⥀ⱂ㉄ࡆ㱈㽊⅌♎㽐㙒", num), dataTable.HasBorders);
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("䰾⥀ⱂ㉄\u0c46ⱈ㉊㹌", num), dataTable.ShowSeriesKeys);
				bool flag = ((sprᮟ)dataTable.TextArea).ᜃ() != ChartParagraphType.Default;
				num2 = 6;
				continue;
			}
			case 8:
				return;
			case 9:
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 0;
				continue;
			}
			IL_0041:
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 5;
				continue;
			}
			num2 = 9;
			continue;
			goto IL_0041;
			IL_0168:
			A_0.WriteEndElement();
			num2 = 8;
		}
		IL_0057:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠾㍀⩂ㅄ≆㭈", num));
		IL_0163:
		throw new ArgumentNullException(RecordTableEnumerator.b("尾⥀≂㝄㍆", num));
	}

	// Token: 0x06005560 RID: 21856 RVA: 0x00367B04 File Offset: 0x00366B04
	private void ᜀ(XmlWriter A_0, object[] A_1, bool A_2)
	{
		int num = 10;
		int num2 = 15;
		for (;;)
		{
			int num3;
			int num4;
			string text;
			string text2;
			string text3;
			switch (num2)
			{
			case 0:
				goto IL_013B;
			case 1:
				num2 = 14;
				continue;
			case 2:
				if (num3 >= num4)
				{
					num2 = 18;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("〿㙁", num), RecordTableEnumerator.b("⠿㙁ぃ㙅片敉捋㵍㍏㩑ㅓ㭕㥗⥙牛ㅝ\u105fݡ\u0a63ṥէ٩੫ŭɯάᕳɵ୷呹፻౽\ue77f궁\ue083\uf485\ue987ﶉ\ue58b\ue08d\uf78fﾑ\uf893릕ꪗꪙ겛ꢝ辟송첣장\udaa7\udea9", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("⤿♁㱃", num), num3.ToString());
				A_0.WriteStartElement(RecordTableEnumerator.b("㘿", num), RecordTableEnumerator.b("⠿㙁ぃ㙅片敉捋㵍㍏㩑ㅓ㭕㥗⥙牛ㅝ\u105fݡ\u0a63ṥէ٩੫ŭɯάᕳɵ୷呹፻౽\ue77f궁\ue083\uf485\ue987ﶉ\ue58b\ue08d\uf78fﾑ\uf893릕ꪗꪙ겛ꢝ辟송첣장\udaa7\udea9", num));
				A_0.WriteString(this.ᜀ(A_1[num3]));
				A_0.WriteEndElement();
				A_0.WriteEndElement();
				num3++;
				num2 = 5;
				continue;
			case 3:
				text = RecordTableEnumerator.b("㌿㙁㙃Յ⥇⥉\u244b⭍", num);
				goto IL_02CA;
			case 4:
				goto IL_0077;
			case 5:
				goto IL_015B;
			case 6:
				if (A_2)
				{
					num2 = 9;
					continue;
				}
				num2 = 7;
				continue;
			case 7:
				if (!(A_1[0] is string))
				{
					if (true)
					{
					}
					num2 = 1;
					continue;
				}
				num2 = 13;
				continue;
			case 8:
				goto IL_00DF;
			case 9:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_019A;
				default:
					if (false)
					{
					}
					num2 = 10;
					continue;
				}
				break;
			case 10:
				if (!(A_1[0] is string))
				{
					num2 = 12;
					continue;
				}
				num2 = 3;
				continue;
			case 11:
				goto IL_00DF;
			case 12:
				num2 = 16;
				continue;
			case 13:
				text2 = RecordTableEnumerator.b("㌿㙁㙃\u0a45ⅇ㹉", num);
				goto IL_0249;
			case 14:
				text2 = RecordTableEnumerator.b("⸿㝁⥃\u0a45ⅇ㹉", num);
				goto IL_0249;
			case 16:
				text = RecordTableEnumerator.b("⸿㝁⥃Յ⥇⥉\u244b⭍", num);
				goto IL_02CA;
			case 17:
				goto IL_015B;
			case 18:
				goto IL_0175;
			case 19:
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				text3 = null;
				goto IL_019A;
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			num2 = 19;
			continue;
			IL_00DF:
			A_0.WriteStartElement(text3, RecordTableEnumerator.b("⠿㙁ぃ㙅片敉捋㵍㍏㩑ㅓ㭕㥗⥙牛ㅝ\u105fݡ\u0a63ṥէ٩੫ŭɯάᕳɵ୷呹፻౽\ue77f궁\ue083\uf485\ue987ﶉ\ue58b\ue08d\uf78fﾑ\uf893릕ꪗꪙ겛ꢝ辟송첣장\udaa7\udea9", num));
			num4 = A_1.Length;
			spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("〿㙁\u0743⥅㵇⑉㡋", num), num4.ToString());
			num3 = 0;
			num2 = 17;
			continue;
			IL_015B:
			num2 = 2;
			continue;
			IL_019A:
			num2 = 6;
			continue;
			IL_0249:
			text3 = text2;
			num2 = 8;
			continue;
			IL_02CA:
			text3 = text;
			num2 = 11;
		}
		IL_0077:
		throw new ArgumentNullException(RecordTableEnumerator.b("㜿ぁⵃ㉅ⵇ㡉", num));
		IL_013B:
		throw new ArgumentNullException(RecordTableEnumerator.b("㘿⍁⡃㍅ⵇ㥉", num));
		IL_0175:
		A_0.WriteEndElement();
	}

	// Token: 0x06005561 RID: 21857 RVA: 0x00367DF4 File Offset: 0x00366DF4
	private string ᜀ(object A_0)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_005C:
			if (A_0 is double)
			{
				num = 3;
			}
			else
			{
				num = 2;
			}
			break;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			goto IL_0052;
		}
		string text;
		for (;;)
		{
			IL_0030:
			switch (num)
			{
			case 0:
				return text;
			case 1:
				return text;
			case 2:
				if (A_0 is float)
				{
					num = 4;
					continue;
				}
				text = A_0.ToString();
				num = 6;
				continue;
			case 3:
				text = XmlConvert.ToString((double)A_0);
				num = 0;
				continue;
			case 4:
				text = XmlConvert.ToString((float)A_0);
				num = 1;
				continue;
			case 5:
				goto IL_005C;
			case 6:
				return text;
			}
			goto IL_0052;
		}
		return text;
		IL_0052:
		text = null;
		num = 5;
		goto IL_0030;
	}

	// Token: 0x04002907 RID: 10503
	public const int ᜀ = 8666049;

	// Token: 0x04002908 RID: 10504
	public const int ᜁ = 6293304;

	// Token: 0x02000583 RID: 1411
	// (Invoke) Token: 0x06005564 RID: 21860
	private delegate void ᜀ(XmlWriter A_0, XlsChartSerie A_1);
}
