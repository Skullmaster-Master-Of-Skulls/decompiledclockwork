using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Xml;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.XmlSerialization;

// Token: 0x0200057E RID: 1406
[spr\u2576(XmlSaveType.MSExcel)]
internal class sprỉ : spr\u2127
{
	// Token: 0x0600547B RID: 21627 RVA: 0x00349F94 File Offset: 0x00348F94
	public static long ᜀ(int A_0, long A_1)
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
		long num = (long)sprṔ.ᜀ(A_1);
		long num2 = (long)sprṔ.ᜁ(A_1);
		return (num << 32) + (num2 << 16) + (long)A_0;
	}

	// Token: 0x0600547C RID: 21628 RVA: 0x00349FEC File Offset: 0x00348FEC
	public static int ᜁ(long A_0)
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
		return (int)(A_0 & 65535L);
	}

	// Token: 0x0600547D RID: 21629 RVA: 0x0034A030 File Offset: 0x00349030
	public static long ᜀ(long A_0)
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
		int num = (int)((A_0 >> 32) & (long)((ulong)(-1)));
		int num2 = (int)((A_0 >> 16) & 65535L);
		return sprṔ.ᜀ(num2, num);
	}

	// Token: 0x0600547E RID: 21630 RVA: 0x0034A088 File Offset: 0x00349088
	public sprỉ()
	{
		int num = 10;
		this.៩ = new string[]
		{
			RecordTableEnumerator.b("⸿ⵁ⩃⍅", num),
			RecordTableEnumerator.b("㌿ⵁ⡃⽅ⱇ", num),
			RecordTableEnumerator.b("✿ぁ╃㽅敇罉籋", num),
			RecordTableEnumerator.b("✿ぁ╃㽅敇絉祋", num),
			RecordTableEnumerator.b("✿ぁ╃㽅敇硉祋", num),
			RecordTableEnumerator.b("⠿ⵁ㙃㱅敇㥉㡋㱍㥏≑ㅓ", num),
			RecordTableEnumerator.b("㘿❁㙃㉅敇㥉㡋㱍㥏≑ㅓ", num),
			RecordTableEnumerator.b("㈿❁㉃⍅㩇㥉⥋捍㑏㭑㕓ㅕ畗⥙⡛ⱝय़ቡţ", num),
			RecordTableEnumerator.b("\u243f⭁╃ⅅ敇㥉㡋㱍㥏≑ㅓ", num),
			RecordTableEnumerator.b("\u243f⭁╃ⅅ敇⥉㹋⅍⍏⅑", num),
			RecordTableEnumerator.b("㐿⩁ⵃ╅⍇杉⡋❍ㅏ㕑祓㕕⩗㕙⽛ⵝ", num),
			RecordTableEnumerator.b("㐿⩁ⵃ⡅敇≉⍋㱍⩏网❓≕⩗㍙ⱛ㭝", num),
			RecordTableEnumerator.b("㐿⩁ⵃ⡅敇㱉⥋㱍\u244f网❓≕⩗㍙ⱛ㭝", num),
			RecordTableEnumerator.b("㐿⩁ⵃ⡅敇㡉⥋㡍㕏⁑❓㍕畗㹙㕛㽝ݟ佡ᝣብ\u1a67\u0369ᱫ୭", num),
			RecordTableEnumerator.b("㐿⩁ⵃ⡅敇⹉╋⽍㝏网❓≕⩗㍙ⱛ㭝", num),
			RecordTableEnumerator.b("㐿⩁ⵃ⡅敇≉⍋㱍⩏网㝓\u2455㝗⥙⽛", num),
			RecordTableEnumerator.b("㐿⩁ⵃ⡅敇⹉╋⽍㝏网㝓\u2455㝗⥙⽛", num),
			RecordTableEnumerator.b("✿ぁ╃㽅敇等繋筍", num),
			RecordTableEnumerator.b("✿ぁ╃㽅敇穉穋籍敏", num)
		};
		this.\u17EA = new string[]
		{
			RecordTableEnumerator.b("⸿ⵁ⩃⍅", num),
			RecordTableEnumerator.b("渿睁㑃㉅桇㥉⍋≍㥏㙑", num),
			RecordTableEnumerator.b("焿汁瑃㙅㱇橉㽋⅍㱏㭑こ", num),
			RecordTableEnumerator.b("渿睁㑃㉅桇⹉ⵋ㵍㡏㝑こ", num),
			RecordTableEnumerator.b("渿睁㑃㉅桇⹉⍋㩍\u244f㝑こ", num),
			RecordTableEnumerator.b("焿汁煃㙅㱇橉㽋⅍㱏㭑こ", num),
			RecordTableEnumerator.b("爿汁瑃㙅㱇橉⡋⅍╏け㡓㍕", num),
			RecordTableEnumerator.b("渿睁㑃㉅桇≉ⵋ❍≏㹑㵓㡕㵗", num),
			RecordTableEnumerator.b("焿汁瑃㙅㱇橉⡋⽍⍏㩑ㅓ㉕", num),
			RecordTableEnumerator.b("渿睁㑃㉅桇⹉⍋㩍絏㙑㕓╕し", num),
			RecordTableEnumerator.b("焿汁瑃㙅㱇橉⡋⅍\u244f网こ㝕⭗㉙", num),
			RecordTableEnumerator.b("渿睁㑃㉅桇⹉⍋㩍絏㙑㭓≕畗㹙㵛ⵝ\u085f", num),
			RecordTableEnumerator.b("焿汁瑃㙅㱇橉⡋⅍\u244f网こ㥕ⱗ睙㡛㽝\u135f\u0a61", num),
			RecordTableEnumerator.b("焿汁瑃㙅㱇橉⡋⅍\u244f网こ㝕⭗㉙煛ⵝ\u0c5f\u0361\u0a63ብ൧\u0e69", num)
		};
		this.\u17F1 = new string[]
		{
			"",
			RecordTableEnumerator.b("\u0c3f❁㝃㕅᱇≉ⵋ⁍", num),
			RecordTableEnumerator.b("Կ㍁ㅃ❅⑇㥉", num),
			RecordTableEnumerator.b("\u0c3f❁㝃㕅᱇≉ⵋ⁍\u1f4f⁑ᅓ❕ⵗ㭙せ", num),
			RecordTableEnumerator.b("\u073fぁ⅃❅㱇⽉㹋ᩍ㡏㍑㩓", num),
			RecordTableEnumerator.b("пⵁ⅃㕅ه╉㡋\u0b4d⅏❑㕓㩕", num),
			RecordTableEnumerator.b("\u073fぁ⅃❅㱇⽉㹋ᩍ㡏㍑㩓ᥕ⩗Ὑⵛ⭝ş\u0e61", num)
		};
		this.\u17F2 = new Dictionary<long, int>();
		base..ctor();
	}

	// Token: 0x0600547F RID: 21631 RVA: 0x0034A38C File Offset: 0x0034938C
	private void ᜀ(XmlWriter A_0, INameRanges A_1, bool A_2)
	{
		int num = 4;
		int num2 = 6;
		for (;;)
		{
			int num3;
			switch (num2)
			{
			case 0:
				if (A_1 != null)
				{
					int count = A_1.Count;
					if (true)
					{
					}
					num2 = 12;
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
					num2 = 9;
					continue;
				}
				break;
			case 1:
				goto IL_0156;
			case 2:
				goto IL_013C;
			case 3:
				goto IL_0058;
			case 4:
				goto IL_00EB;
			case 5:
			{
				int count;
				if (num3 >= count)
				{
					num2 = 1;
					continue;
				}
				INamedRange namedRange = A_1[num3];
				num2 = 10;
				continue;
			}
			case 7:
				return;
			case 8:
			{
				INamedRange namedRange;
				this.ᜀ(A_0, namedRange);
				num2 = 4;
				continue;
			}
			case 9:
				goto IL_00E6;
			case 10:
			{
				INamedRange namedRange;
				if (namedRange.IsLocal == A_2)
				{
					num2 = 8;
					continue;
				}
				goto IL_00EB;
			}
			case 11:
				goto IL_013C;
			case 12:
			{
				int count;
				if (count == 0)
				{
					num2 = 7;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("䤹伻", num), RecordTableEnumerator.b("琹崻匽┿ㅁ", num), null);
				num3 = 0;
				num2 = 11;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			num2 = 0;
			continue;
			IL_00EB:
			num3++;
			num2 = 2;
			continue;
			IL_013C:
			num2 = 5;
		}
		IL_0058:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴹主圽㐿❁㙃", num));
		IL_00E6:
		throw new ArgumentNullException(RecordTableEnumerator.b("吹崻匽┿ㅁ", num));
		IL_0156:
		A_0.WriteEndElement();
	}

	// Token: 0x06005480 RID: 21632 RVA: 0x0034A53C File Offset: 0x0034953C
	private void ᜀ(XmlWriter A_0, INamedRange A_1)
	{
		int num = 7;
		int num2 = 2;
		for (;;)
		{
			string text;
			string text2;
			switch (num2)
			{
			case 0:
				text = RecordTableEnumerator.b("<᰾ፀق\u0344晆", num);
				num2 = 12;
				continue;
			case 1:
				goto IL_0069;
			case 3:
				if (A_1.Visible)
				{
					goto IL_027E;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01F5;
				default:
					if (false)
					{
					}
					num2 = 13;
					continue;
				}
				break;
			case 4:
				goto IL_0067;
			case 5:
				if (text.IndexOf(RecordTableEnumerator.b("Ḽ派рՂ", num)) != -1)
				{
					num2 = 0;
					continue;
				}
				goto IL_0185;
			case 6:
			{
				string valueR1C;
				text2 = valueR1C;
				goto IL_020B;
			}
			case 7:
				num2 = 15;
				continue;
			case 8:
			{
				string valueR1C;
				if (valueR1C != null)
				{
					num2 = 7;
					continue;
				}
				goto IL_0069;
			}
			case 9:
				goto IL_0180;
			case 10:
				text2 = RecordTableEnumerator.b("<᰾ፀق\u0344晆", num);
				goto IL_020B;
			case 11:
				goto IL_0279;
			case 12:
				goto IL_0185;
			case 13:
				A_0.WriteAttributeString(RecordTableEnumerator.b("丼䰾", num), RecordTableEnumerator.b("甼嘾╀❂⁄⥆", num), null, RecordTableEnumerator.b("\u0c3c", num));
				num2 = 9;
				continue;
			case 14:
			{
				if (A_1 == null)
				{
					num2 = 11;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("丼䰾", num), RecordTableEnumerator.b("猼帾ⱀ♂⅄ᕆ⡈╊⩌⩎", num), null);
				A_0.WriteAttributeString(RecordTableEnumerator.b("丼䰾", num), RecordTableEnumerator.b("猼帾ⱀ♂", num), null, A_1.Name);
				string valueR1C = A_1.ValueR1C1;
				num2 = 8;
				continue;
			}
			case 15:
			{
				string valueR1C;
				if (valueR1C.Length <= 0)
				{
					num2 = 1;
					continue;
				}
				goto IL_01F5;
			}
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			num2 = 14;
			continue;
			IL_0069:
			num2 = 10;
			continue;
			IL_0185:
			A_0.WriteAttributeString(RecordTableEnumerator.b("丼䰾", num), RecordTableEnumerator.b("漼娾❀♂㝄㑆ᵈ⑊", num), null, text);
			num2 = 3;
			continue;
			IL_01F5:
			if (true)
			{
			}
			num2 = 6;
			continue;
			IL_020B:
			text = text2;
			num2 = 5;
		}
		IL_0067:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨼䴾⡀㝂⁄㕆", num));
		IL_0180:
		goto IL_027E;
		IL_0279:
		throw new ArgumentNullException(RecordTableEnumerator.b("匼帾ⱀ♂", num));
		IL_027E:
		A_0.WriteEndElement();
	}

	// Token: 0x06005481 RID: 21633 RVA: 0x0034A7D0 File Offset: 0x003497D0
	private void ᜀ(XmlWriter A_0, sprᢖ A_1, List<spr\u192F> A_2)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			int num2 = 9;
			for (;;)
			{
				spr\u192F spr_u192F;
				switch (num2)
				{
				case 0:
				{
					int num3;
					int count;
					if (num3 >= count)
					{
						num2 = 14;
						continue;
					}
					spr_u192F = A_1.ᜁ(num3);
					int num4 = spr_u192F.ᜯ();
					num2 = 7;
					continue;
				}
				case 1:
				{
					if (A_1 == null)
					{
						num2 = 4;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("㑆㩈", num), RecordTableEnumerator.b("ᑆ㵈㉊⅌⩎≐", num), null);
					int num3 = 0;
					int count = A_1.Count;
					num2 = 5;
					continue;
				}
				case 2:
					goto IL_01AA;
				case 3:
					goto IL_0081;
				case 4:
					goto IL_0131;
				case 5:
					goto IL_01AA;
				case 6:
					if (A_2.Count > 0)
					{
						num2 = 11;
						continue;
					}
					goto IL_0231;
				case 7:
					if (spr_u192F.ᝇ())
					{
						num2 = 13;
						continue;
					}
					goto IL_0133;
				case 8:
					A_2.Add(spr_u192F);
					num2 = 12;
					continue;
				case 10:
					goto IL_007C;
				case 11:
					this.ᜀ(A_0, A_2);
					num2 = 15;
					continue;
				case 12:
					if (true)
					{
					}
					goto IL_0081;
				case 13:
					num2 = 16;
					continue;
				case 14:
					num2 = 6;
					continue;
				case 15:
					goto IL_0160;
				case 16:
				{
					int num4;
					if (num4 > spr_u192F.ᜌ())
					{
						num2 = 8;
						continue;
					}
					goto IL_0133;
				}
				}
				if (A_0 == null)
				{
					num2 = 10;
					continue;
				}
				num2 = 1;
				continue;
				IL_0081:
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
					int num3;
					num3++;
					break;
				}
				}
				num2 = 2;
				continue;
				IL_0133:
				this.ᜄ(A_0, spr_u192F);
				num2 = 3;
				continue;
				IL_01AA:
				num2 = 0;
			}
			IL_007C:
			throw new ArgumentNullException(RecordTableEnumerator.b("う㭈≊㥌⩎⍐", num));
			IL_0131:
			throw new ArgumentNullException(RecordTableEnumerator.b("㑆㵈㉊⅌⩎≐", num));
			IL_0160:
			IL_0231:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06005482 RID: 21634 RVA: 0x0034AA14 File Offset: 0x00349A14
	private void ᜄ(XmlWriter A_0, spr\u192F A_1)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			int num2 = 8;
			for (;;)
			{
				bool flag;
				string text;
				bool flag2;
				string text2;
				string text3;
				switch (num2)
				{
				case 0:
					A_0.WriteAttributeString(RecordTableEnumerator.b("䠺丼", num), RecordTableEnumerator.b("欺尼䴾⑀ⵂㅄ", num), null, RecordTableEnumerator.b("䠺", num) + A_1.ᜯ().ToString());
					num2 = 24;
					continue;
				case 1:
					flag = false;
					goto IL_01B0;
				case 2:
					if (A_1.\u171E() != sprỶ.TXFType.XF_CELL)
					{
						goto IL_02B9;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_034A;
					default:
						if (false)
						{
						}
						num2 = 25;
						continue;
					}
					break;
				case 3:
					A_0.WriteAttributeString(RecordTableEnumerator.b("䠺丼", num), RecordTableEnumerator.b("町尼刾⑀", num), null, text);
					flag2 = false;
					num2 = 4;
					continue;
				case 4:
					if (true)
					{
					}
					goto IL_02B9;
				case 5:
				{
					XlsStylesCollection xlsStylesCollection = (XlsStylesCollection)A_1.ᜎ().Styles;
					XlsStyle byXFIndex = xlsStylesCollection.GetByXFIndex(A_1.ᜠ());
					num2 = 26;
					continue;
				}
				case 6:
					if (!flag2)
					{
						num2 = 5;
						continue;
					}
					goto IL_02B9;
				case 7:
					goto IL_036D;
				case 9:
					flag = A_1.ᜯ() != 0;
					goto IL_01B0;
				case 10:
					num2 = 11;
					continue;
				case 11:
					if (text.Length > 0)
					{
						num2 = 3;
						continue;
					}
					goto IL_02B9;
				case 12:
					if (text != null)
					{
						num2 = 10;
						continue;
					}
					goto IL_02B9;
				case 13:
				{
					XlsStyle byXFIndex;
					text2 = byXFIndex.Name;
					goto IL_03BB;
				}
				case 14:
					if (A_1.ᜌ() != 0)
					{
						num2 = 27;
						continue;
					}
					num2 = 16;
					continue;
				case 15:
					num2 = 19;
					continue;
				case 16:
					text3 = RecordTableEnumerator.b("缺堼夾\u2040㙂⥄㍆", num);
					goto IL_0256;
				case 17:
					goto IL_00AB;
				case 18:
					if (A_1 == null)
					{
						num2 = 7;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("䠺丼", num), RecordTableEnumerator.b("栺䤼䘾ⵀ♂", num), null);
					num2 = 20;
					continue;
				case 19:
					text2 = null;
					goto IL_03BB;
				case 20:
					if (A_1.ᝇ())
					{
						num2 = 22;
						continue;
					}
					num2 = 1;
					continue;
				case 21:
					text3 = RecordTableEnumerator.b("䠺", num) + A_1.ᜌ().ToString();
					goto IL_0256;
				case 22:
					num2 = 9;
					continue;
				case 23:
					if (flag2)
					{
						num2 = 0;
						continue;
					}
					goto IL_03DE;
				case 24:
					goto IL_034A;
				case 25:
					num2 = 6;
					continue;
				case 26:
				{
					XlsStyle byXFIndex;
					if (byXFIndex == null)
					{
						num2 = 15;
						continue;
					}
					num2 = 13;
					continue;
				}
				case 27:
					num2 = 21;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 17;
					continue;
				}
				num2 = 18;
				continue;
				IL_01B0:
				flag2 = flag;
				num2 = 14;
				continue;
				IL_0256:
				string text4 = text3;
				A_0.WriteAttributeString(RecordTableEnumerator.b("䠺丼", num), RecordTableEnumerator.b("爺礼", num), null, text4);
				num2 = 2;
				continue;
				IL_02B9:
				num2 = 23;
				continue;
				IL_03BB:
				text = text2;
				num2 = 12;
			}
			IL_00AB:
			throw new ArgumentNullException(RecordTableEnumerator.b("䰺似嘾㕀♂㝄", num));
			IL_034A:
			goto IL_03DE;
			IL_036D:
			throw new ArgumentNullException(RecordTableEnumerator.b("崺刼䴾ⱀ≂ㅄ", num));
			IL_03DE:
			this.ᜃ(A_0, A_1);
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06005483 RID: 21635 RVA: 0x0034AE10 File Offset: 0x00349E10
	private void ᜀ(XmlWriter A_0, spr\u192F A_1, List<spr\u192F> A_2)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num2 = 7;
			for (;;)
			{
				string text;
				string text2;
				bool flag;
				bool flag2;
				string text3;
				switch (num2)
				{
				case 0:
					text = null;
					goto IL_03BB;
				case 1:
				{
					XlsStyle byXFIndex;
					text = byXFIndex.Name;
					goto IL_03BB;
				}
				case 2:
					A_0.WriteAttributeString(RecordTableEnumerator.b("䰾㉀", num), RecordTableEnumerator.b("焾\u2040⹂⁄", num), null, text2);
					flag = false;
					num2 = 3;
					continue;
				case 3:
					goto IL_02B9;
				case 4:
					goto IL_00AB;
				case 5:
					if (A_1.ᜌ() != 0)
					{
						num2 = 23;
						continue;
					}
					num2 = 25;
					continue;
				case 6:
					flag2 = false;
					goto IL_01A8;
				case 8:
					num2 = 0;
					continue;
				case 9:
					if (A_1 == null)
					{
						num2 = 18;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("䰾㉀", num), RecordTableEnumerator.b("氾㕀㩂⥄≆", num), null);
					num2 = 10;
					continue;
				case 10:
					if (A_1.ᝇ())
					{
						num2 = 26;
						continue;
					}
					num2 = 6;
					continue;
				case 11:
					if (flag)
					{
						num2 = 14;
						continue;
					}
					goto IL_03DE;
				case 12:
				{
					XlsStylesCollection xlsStylesCollection = (XlsStylesCollection)A_1.ᜎ().Styles;
					XlsStyle byXFIndex = xlsStylesCollection.GetByXFIndex(A_1.ᜠ());
					num2 = 24;
					continue;
				}
				case 13:
					num2 = 17;
					continue;
				case 14:
					A_0.WriteAttributeString(RecordTableEnumerator.b("䰾㉀", num), RecordTableEnumerator.b("漾\u2040ㅂ⁄⥆㵈", num), null, RecordTableEnumerator.b("䰾", num) + A_1.ᜯ().ToString());
					num2 = 20;
					continue;
				case 15:
					if (A_1.\u171E() != sprỶ.TXFType.XF_CELL)
					{
						goto IL_02B9;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_034A;
					default:
						if (false)
						{
						}
						num2 = 16;
						continue;
					}
					break;
				case 16:
					if (true)
					{
					}
					num2 = 21;
					continue;
				case 17:
					if (text2.Length > 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_02B9;
				case 18:
					goto IL_036D;
				case 19:
					flag2 = A_1.ᜯ() != 0;
					goto IL_01A8;
				case 20:
					goto IL_034A;
				case 21:
					if (!flag)
					{
						num2 = 12;
						continue;
					}
					goto IL_02B9;
				case 22:
					if (text2 != null)
					{
						num2 = 13;
						continue;
					}
					goto IL_02B9;
				case 23:
					num2 = 27;
					continue;
				case 24:
				{
					XlsStyle byXFIndex;
					if (byXFIndex == null)
					{
						num2 = 8;
						continue;
					}
					num2 = 1;
					continue;
				}
				case 25:
					text3 = RecordTableEnumerator.b("笾⑀╂⑄㉆╈㽊", num);
					goto IL_024E;
				case 26:
					num2 = 19;
					continue;
				case 27:
					text3 = RecordTableEnumerator.b("䰾", num) + A_1.ᜌ().ToString();
					goto IL_024E;
				}
				if (A_0 == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 9;
				continue;
				IL_01A8:
				flag = flag2;
				num2 = 5;
				continue;
				IL_024E:
				string text4 = text3;
				A_0.WriteAttributeString(RecordTableEnumerator.b("䰾㉀", num), RecordTableEnumerator.b("瘾Հ", num), null, text4);
				num2 = 15;
				continue;
				IL_02B9:
				num2 = 11;
				continue;
				IL_03BB:
				text2 = text;
				num2 = 22;
			}
			IL_00AB:
			throw new ArgumentNullException(RecordTableEnumerator.b("䠾㍀⩂ㅄ≆㭈", num));
			IL_034A:
			goto IL_03DE;
			IL_036D:
			throw new ArgumentNullException(RecordTableEnumerator.b("夾⹀ㅂ⡄♆㵈", num));
			IL_03DE:
			this.ᜃ(A_0, A_1);
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06005484 RID: 21636 RVA: 0x0034B20C File Offset: 0x0034A20C
	private void ᜃ(XmlWriter A_0, spr\u192F A_1)
	{
		int num = 14;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				this.ᜀ(A_0, A_1.ᜪ());
				num2 = 3;
				continue;
			case 1:
				goto IL_010A;
			case 2:
				goto IL_022B;
			case 3:
				return;
			case 4:
				this.ᜀ(A_0, A_1.ᜀ());
				num2 = 17;
				continue;
			case 5:
				if (A_1.\u1753())
				{
					num2 = 8;
					continue;
				}
				goto IL_0191;
			case 7:
				if (A_1.ᝀ())
				{
					num2 = 4;
					continue;
				}
				goto IL_0208;
			case 8:
				this.ᜀ(A_0, A_1);
				if (true)
				{
				}
				num2 = 20;
				continue;
			case 9:
				if (A_1.\u1717())
				{
					num2 = 11;
					continue;
				}
				goto IL_022B;
			case 10:
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				A_1.ᝇ();
				num2 = 7;
				continue;
			case 11:
				this.ᜂ(A_0, A_1);
				num2 = 2;
				continue;
			case 12:
				this.ᜀ(A_0, A_1.\u1715());
				num2 = 16;
				continue;
			case 13:
				if (A_1.\u173D())
				{
					num2 = 12;
					continue;
				}
				goto IL_01B7;
			case 14:
				goto IL_010C;
			case 15:
				if (!A_1.ᜦ())
				{
					goto IL_010C;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00B3;
				default:
					if (false)
					{
					}
					num2 = 18;
					continue;
				}
				break;
			case 16:
				goto IL_01B7;
			case 17:
				goto IL_0208;
			case 18:
				this.ᜁ(A_0, A_1);
				num2 = 14;
				continue;
			case 19:
				if (A_1.\u1719())
				{
					num2 = 0;
					continue;
				}
				return;
			case 20:
				goto IL_0191;
			case 21:
				goto IL_007C;
			}
			if (A_0 == null)
			{
				num2 = 21;
				continue;
			}
			num2 = 10;
			continue;
			IL_010C:
			num2 = 13;
			continue;
			IL_0191:
			num2 = 19;
			continue;
			IL_01B7:
			num2 = 5;
			continue;
			IL_0208:
			num2 = 9;
			continue;
			IL_022B:
			num2 = 15;
		}
		IL_007C:
		throw new ArgumentNullException(RecordTableEnumerator.b("㍃㑅ⅇ㹉⥋㱍", num));
		IL_00B3:
		throw new ArgumentNullException(RecordTableEnumerator.b("≃⥅㩇❉ⵋ㩍", num));
		IL_010A:
		goto IL_00B3;
	}

	// Token: 0x06005485 RID: 21637 RVA: 0x0034B488 File Offset: 0x0034A488
	private void ᜀ(XmlWriter A_0, IFont A_1)
	{
		int num = 13;
		int num2 = 20;
		for (;;)
		{
			string text;
			switch (num2)
			{
			case 0:
				A_0.WriteAttributeString(RecordTableEnumerator.b("あ㙄", num), RecordTableEnumerator.b("၂ⱄ㵆ⱈ", num), null, XmlConvert.ToString(A_1.Size));
				num2 = 18;
				continue;
			case 1:
				if (A_1.FontName != RecordTableEnumerator.b("ɂ㝄⹆⡈❊", num))
				{
					goto IL_0274;
				}
				goto IL_02FB;
			case 2:
				A_0.WriteAttributeString(RecordTableEnumerator.b("あ㙄", num), RecordTableEnumerator.b("\u0c42い㍆╈≊⍌⩎", num), null, RecordTableEnumerator.b("牂", num));
				num2 = 14;
				continue;
			case 3:
				goto IL_02F6;
			case 4:
				A_0.WriteAttributeString(RecordTableEnumerator.b("あ㙄", num), RecordTableEnumerator.b("၂ㅄ㕆⁈⁊⡌᭎㥐⅒㩔≖㹘㍚", num), null, RecordTableEnumerator.b("牂", num));
				num2 = 24;
				continue;
			case 5:
				goto IL_00A9;
			case 6:
				if (text != RecordTableEnumerator.b("\u0d42⩄⥆ⱈ", num))
				{
					num2 = 27;
					continue;
				}
				goto IL_0533;
			case 7:
				if (A_1.Underline != FontUnderlineType.None)
				{
					num2 = 29;
					continue;
				}
				goto IL_01CE;
			case 8:
				if (A_1.IsItalic)
				{
					num2 = 16;
					continue;
				}
				goto IL_049C;
			case 9:
				if (A_1 == null)
				{
					num2 = 10;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("あ㙄", num), RecordTableEnumerator.b("Ղ⩄⥆㵈", num), null);
				num2 = 11;
				continue;
			case 10:
				goto IL_04ED;
			case 11:
				if (A_1.IsBold)
				{
					num2 = 23;
					continue;
				}
				goto IL_024B;
			case 12:
				if (A_1.Size != 10.0)
				{
					num2 = 0;
					continue;
				}
				goto IL_01AB;
			case 13:
				if (!((XlsFont)A_1).MacOSShadow)
				{
					goto IL_0465;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0274;
				default:
					if (false)
					{
					}
					num2 = 28;
					continue;
				}
				break;
			case 14:
				goto IL_00EC;
			case 15:
				goto IL_024B;
			case 16:
				A_0.WriteAttributeString(RecordTableEnumerator.b("あ㙄", num), RecordTableEnumerator.b("\u0a42ㅄ♆╈≊⹌", num), null, RecordTableEnumerator.b("牂", num));
				num2 = 26;
				continue;
			case 17:
				if (A_1.IsStrikethrough)
				{
					num2 = 4;
					continue;
				}
				goto IL_0174;
			case 18:
				goto IL_01AB;
			case 19:
				goto IL_01CE;
			case 21:
				goto IL_02FB;
			case 22:
				A_0.WriteAttributeString(RecordTableEnumerator.b("あ㙄", num), RecordTableEnumerator.b("Ղ⩄⥆㵈Պⱌ≎㑐", num), null, A_1.FontName);
				num2 = 21;
				continue;
			case 23:
				A_0.WriteAttributeString(RecordTableEnumerator.b("あ㙄", num), RecordTableEnumerator.b("ł⩄⭆ⵈ", num), null, RecordTableEnumerator.b("牂", num));
				num2 = 15;
				continue;
			case 24:
				goto IL_0174;
			case 25:
				if (((XlsFont)A_1).MacOSOutlineFont)
				{
					num2 = 2;
					continue;
				}
				goto IL_00EC;
			case 26:
				goto IL_049C;
			case 27:
				A_0.WriteAttributeString(RecordTableEnumerator.b("あ㙄", num), RecordTableEnumerator.b("ᕂ⁄㕆㵈≊⹌⹎㵐ቒ㥔㹖㹘㕚", num), null, text);
				num2 = 3;
				continue;
			case 28:
				A_0.WriteAttributeString(RecordTableEnumerator.b("あ㙄", num), RecordTableEnumerator.b("၂ⵄ♆ⵈ⑊㩌", num), null, RecordTableEnumerator.b("牂", num));
				num2 = 30;
				continue;
			case 29:
				A_0.WriteAttributeString(RecordTableEnumerator.b("あ㙄", num), RecordTableEnumerator.b("ᙂ⭄⍆ⱈ㥊⅌♎㽐㙒", num), null, A_1.Underline.ToString());
				num2 = 19;
				continue;
			case 30:
				goto IL_0465;
			}
			if (A_0 == null)
			{
				num2 = 5;
				continue;
			}
			num2 = 9;
			continue;
			IL_00EC:
			num2 = 13;
			continue;
			IL_0174:
			num2 = 7;
			continue;
			IL_01AB:
			num2 = 17;
			continue;
			IL_01CE:
			text = this.ᜀ(A_1);
			num2 = 6;
			continue;
			IL_024B:
			num2 = 1;
			continue;
			IL_0274:
			num2 = 22;
			continue;
			IL_02FB:
			A_0.WriteAttributeString(RecordTableEnumerator.b("あ㙄", num), RecordTableEnumerator.b("B⩄⭆♈㥊", num), null, this.ᜀ(A_1.Color));
			num2 = 8;
			continue;
			IL_0465:
			if (true)
			{
			}
			num2 = 12;
			continue;
			IL_049C:
			num2 = 25;
		}
		IL_00A9:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑂㝄⹆㵈⹊㽌", num));
		IL_02F6:
		goto IL_0533;
		IL_04ED:
		throw new ArgumentNullException(RecordTableEnumerator.b("╂⩄⥆㵈", num));
		IL_0533:
		A_0.WriteEndElement();
	}

	// Token: 0x06005486 RID: 21638 RVA: 0x0034B9D0 File Offset: 0x0034A9D0
	private void ᜂ(XmlWriter A_0, spr\u192F A_1)
	{
		int num = 3;
		int num2 = 5;
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0098;
				default:
					if (false)
					{
					}
					A_0.WriteAttributeString(RecordTableEnumerator.b("䨸䠺", num), RecordTableEnumerator.b("椸䤺刼䬾⑀⁂ㅄ≆ⵈ", num), null, RecordTableEnumerator.b("स", num));
					num2 = 6;
					continue;
				}
				break;
			case 1:
				goto IL_011B;
			case 2:
				if (A_1.\u1755())
				{
					num2 = 8;
					continue;
				}
				goto IL_01AD;
			case 3:
				if (!A_1.ᝎ())
				{
					num2 = 0;
					continue;
				}
				goto IL_016F;
			case 4:
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("䨸䠺", num), RecordTableEnumerator.b("椸䤺刼䬾⑀⁂ㅄ⹆♈╊", num), null);
				num2 = 3;
				continue;
			case 6:
				goto IL_0098;
			case 7:
				goto IL_0159;
			case 8:
				A_0.WriteAttributeString(RecordTableEnumerator.b("䄸", num), RecordTableEnumerator.b("焸刺夼娾\u0740ⱂ㝄⩆㱈❊ⱌ", num), null, RecordTableEnumerator.b("࠸", num));
				num2 = 7;
				continue;
			case 9:
				goto IL_0057;
			}
			if (A_0 == null)
			{
				num2 = 9;
				continue;
			}
			num2 = 4;
			continue;
			IL_016F:
			num2 = 2;
			continue;
			IL_0098:
			goto IL_016F;
		}
		IL_0057:
		throw new ArgumentNullException(RecordTableEnumerator.b("丸䤺吼䬾⑀ㅂ", num));
		IL_011B:
		throw new ArgumentNullException(RecordTableEnumerator.b("弸吺似刾\u2040㝂", num));
		IL_0159:
		IL_01AD:
		A_0.WriteEndElement();
	}

	// Token: 0x06005487 RID: 21639 RVA: 0x0034BB90 File Offset: 0x0034AB90
	private void ᜁ(XmlWriter A_0, spr\u192F A_1)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			int num2 = 15;
			for (;;)
			{
				int num4;
				int num3;
				switch (num2)
				{
				case 0:
					goto IL_0139;
				case 1:
					goto IL_032A;
				case 2:
					num3 = num4;
					goto IL_041B;
				case 3:
					if (A_1.ᜋ() != HorizontalAlignType.General)
					{
						num2 = 6;
						continue;
					}
					goto IL_00C9;
				case 4:
					if (A_1.\u171A() != 0)
					{
						num2 = 27;
						continue;
					}
					goto IL_0206;
				case 5:
					num2 = 2;
					continue;
				case 6:
				{
					string text = this.ᜀ(A_1.ᜋ());
					A_0.WriteAttributeString(RecordTableEnumerator.b("㭇㥉", num), RecordTableEnumerator.b("G╉㹋❍⩏㵑㩓≕㥗㙙", num), null, text);
					num2 = 23;
					continue;
				}
				case 7:
					goto IL_00AF;
				case 8:
					num3 = 90 - num4;
					goto IL_041B;
				case 9:
					goto IL_03B2;
				case 10:
					if (A_1.ᝏ())
					{
						num2 = 11;
						continue;
					}
					goto IL_032A;
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0452;
					default:
						if (false)
						{
						}
						A_0.WriteAttributeString(RecordTableEnumerator.b("㭇㥉", num), RecordTableEnumerator.b("ᭇ≉㹋❍㹏㥑S㥕ṗ㍙⡛", num), null, RecordTableEnumerator.b("祇", num));
						num2 = 1;
						continue;
					}
					break;
				case 12:
					if (A_1.\u1733())
					{
						num2 = 19;
						continue;
					}
					goto IL_0499;
				case 13:
					if (num4 != 255)
					{
						num2 = 24;
						continue;
					}
					A_0.WriteAttributeString(RecordTableEnumerator.b("㭇㥉", num), RecordTableEnumerator.b("ṇ⽉㹋㩍㥏ㅑ㕓㩕\u0c57㽙\u245b⩝", num), null, RecordTableEnumerator.b("祇", num));
					num2 = 0;
					continue;
				case 14:
					goto IL_0206;
				case 16:
					if (A_1.\u171C() != ReadingOrderType.Context)
					{
						num2 = 18;
						continue;
					}
					goto IL_027D;
				case 17:
					if (A_1 == null)
					{
						num2 = 9;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("㭇㥉", num), RecordTableEnumerator.b("\u0947♉╋⥍㹏㽑ㅓ㡕ⱗ", num), null);
					num2 = 3;
					continue;
				case 18:
					A_0.WriteAttributeString(RecordTableEnumerator.b("㭇㥉", num), RecordTableEnumerator.b("ᩇ⽉ⵋ⩍㥏㱑㍓ᥕ⩗㹙㥛ⱝ", num), null, A_1.\u171C().ToString());
					num2 = 28;
					continue;
				case 19:
					A_0.WriteAttributeString(RecordTableEnumerator.b("㭇㥉", num), RecordTableEnumerator.b("\u1f47㡉ⵋ㹍я㝑ⱓ≕", num), null, RecordTableEnumerator.b("祇", num));
					num2 = 22;
					continue;
				case 20:
					goto IL_0452;
				case 21:
					num2 = 13;
					continue;
				case 22:
					goto IL_03F1;
				case 23:
					goto IL_00C9;
				case 24:
					num2 = 26;
					continue;
				case 25:
					if (num4 != 0)
					{
						num2 = 21;
						continue;
					}
					goto IL_0139;
				case 26:
					if (num4 <= 90)
					{
						num2 = 5;
						continue;
					}
					num2 = 8;
					continue;
				case 27:
					if (true)
					{
					}
					A_0.WriteAttributeString(RecordTableEnumerator.b("㭇㥉", num), RecordTableEnumerator.b("Ň⑉⡋⭍㹏♑", num), null, A_1.\u171A().ToString());
					num2 = 14;
					continue;
				case 28:
					goto IL_027D;
				}
				if (A_0 == null)
				{
					num2 = 7;
					continue;
				}
				num2 = 17;
				continue;
				IL_00C9:
				num2 = 4;
				continue;
				IL_0139:
				num2 = 10;
				continue;
				IL_0452:
				goto IL_0139;
				IL_0206:
				num2 = 16;
				continue;
				IL_027D:
				num4 = A_1.\u171B();
				num2 = 25;
				continue;
				IL_032A:
				string text2 = this.ᜀ(A_1.\u171D());
				A_0.WriteAttributeString(RecordTableEnumerator.b("㭇㥉", num), RecordTableEnumerator.b("ṇ⽉㹋㩍㥏ㅑ㕓㩕", num), null, text2);
				num2 = 12;
				continue;
				IL_041B:
				num4 = num3;
				A_0.WriteAttributeString(RecordTableEnumerator.b("㭇㥉", num), RecordTableEnumerator.b("ᩇ╉㡋⽍\u244f㝑", num), null, num4.ToString());
				num2 = 20;
			}
			IL_00AF:
			throw new ArgumentNullException(RecordTableEnumerator.b("㽇㡉╋㩍㕏⁑", num));
			IL_03B2:
			throw new ArgumentNullException(RecordTableEnumerator.b("⹇╉㹋⍍ㅏ♑", num));
			IL_03F1:
			IL_0499:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06005488 RID: 21640 RVA: 0x0034C03C File Offset: 0x0034B03C
	private void ᜀ(XmlWriter A_0, string A_1)
	{
		int num = 17;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_003C;
			case 1:
				goto IL_0065;
			case 2:
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				goto IL_00A1;
			}
			if (true)
			{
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
		IL_003C:
		throw new ArgumentNullException(RecordTableEnumerator.b("う㭈≊㥌⩎⍐", num));
		IL_0065:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_003C;
		default:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("㑆㵈㥊\u034c㩎㱐ㅒご╖", num));
		}
		IL_00A1:
		A_0.WriteStartElement(RecordTableEnumerator.b("㑆㩈", num), RecordTableEnumerator.b("\u0946㱈♊⽌⩎⍐ᕒ㩔╖㑘㩚⥜", num), null);
		A_0.WriteAttributeString(RecordTableEnumerator.b("㑆㩈", num), RecordTableEnumerator.b("ņ♈㥊⁌⹎═", num), null, A_1);
		A_0.WriteEndElement();
	}

	// Token: 0x06005489 RID: 21641 RVA: 0x0034C138 File Offset: 0x0034B138
	private void ᜀ(XmlWriter A_0, spr\u192F A_1)
	{
		int num = 5;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!A_1.\u173E())
				{
					num2 = 1;
					continue;
				}
				goto IL_0124;
			case 1:
			{
				string text = this.ᜀ(A_1.\u1732());
				A_0.WriteAttributeString(RecordTableEnumerator.b("䠺丼", num), RecordTableEnumerator.b("欺尼䬾㕀♂㝄⥆\u0a48⑊⅌⁎⍐", num), null, text);
				num2 = 2;
				continue;
			}
			case 2:
				goto IL_0124;
			case 3:
				if (!A_1.ᝑ())
				{
					num2 = 12;
					continue;
				}
				goto IL_015B;
			case 5:
			{
				string text2 = sprỉ.\u17F0[(int)A_1.ᜤ()];
				A_0.WriteAttributeString(RecordTableEnumerator.b("䠺丼", num), RecordTableEnumerator.b("欺尼䬾㕀♂㝄⥆", num), null, text2);
				num2 = 8;
				continue;
			}
			case 6:
				if (A_1.ᜤ() != ExcelPatternType.None)
				{
					num2 = 5;
					continue;
				}
				goto IL_0223;
			case 7:
				goto IL_005B;
			case 8:
				goto IL_01BA;
			case 9:
				if (true)
				{
				}
				goto IL_015B;
			case 10:
				goto IL_011F;
			case 11:
				if (A_1 == null)
				{
					num2 = 10;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("䠺丼", num), RecordTableEnumerator.b("爺匼䬾⑀ㅂⱄ⡆㭈", num), null);
				num2 = 3;
				continue;
			case 12:
			{
				string text3 = this.ᜀ(A_1.ᜰ());
				A_0.WriteAttributeString(RecordTableEnumerator.b("䠺丼", num), RecordTableEnumerator.b("砺刼匾⹀ㅂ", num), null, text3);
				num2 = 9;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 7;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0223;
			default:
				if (false)
				{
				}
				num2 = 11;
				continue;
			}
			IL_0124:
			num2 = 6;
			continue;
			IL_015B:
			num2 = 0;
		}
		IL_005B:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰺似嘾㕀♂㝄", num));
		IL_011F:
		throw new ArgumentNullException(RecordTableEnumerator.b("崺刼䴾ⱀ≂ㅄ", num));
		IL_01BA:
		IL_0223:
		A_0.WriteEndElement();
	}

	// Token: 0x0600548A RID: 21642 RVA: 0x0034C370 File Offset: 0x0034B370
	private void ᜀ(XmlWriter A_0, IBorders A_1)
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
				switch (num2)
				{
				case 0:
					goto IL_00D2;
				case 1:
				{
					IBorder border;
					if (border != null)
					{
						num2 = 4;
						continue;
					}
					goto IL_0107;
				}
				case 2:
					if (A_1 == null)
					{
						num2 = 9;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00E2;
					default:
					{
						if (false)
						{
						}
						A_0.WriteStartElement(RecordTableEnumerator.b("䨸䠺", num), RecordTableEnumerator.b("笸吺似嬾⑀ㅂ㙄", num), null);
						BordersLineType[] array = new BordersLineType[]
						{
							BordersLineType.DiagonalDown,
							BordersLineType.DiagonalUp,
							BordersLineType.EdgeBottom,
							BordersLineType.EdgeLeft,
							BordersLineType.EdgeRight,
							BordersLineType.EdgeTop
						};
						num3 = 0;
						int num4 = array.Length;
						num2 = 5;
						continue;
					}
					}
					break;
				case 3:
					goto IL_0061;
				case 4:
				{
					BordersLineType bordersLineType;
					int num5 = (int)bordersLineType;
					IBorder border;
					this.ᜀ(A_0, border, num5);
					num2 = 10;
					continue;
				}
				case 5:
					goto IL_00D2;
				case 6:
				{
					int num4;
					if (num3 >= num4)
					{
						goto IL_00E2;
					}
					BordersLineType[] array;
					BordersLineType bordersLineType = array[num3];
					IBorder border = A_1[bordersLineType];
					num2 = 1;
					continue;
				}
				case 8:
					goto IL_00EE;
				case 9:
					goto IL_00CD;
				case 10:
					goto IL_0107;
				}
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
				if (true)
				{
				}
				num2 = 2;
				continue;
				IL_00D2:
				num2 = 6;
				continue;
				IL_00E2:
				num2 = 8;
				continue;
				IL_0107:
				num3++;
				num2 = 0;
			}
			IL_0061:
			throw new ArgumentNullException(RecordTableEnumerator.b("丸䤺吼䬾⑀ㅂ", num));
			IL_00CD:
			throw new ArgumentNullException(RecordTableEnumerator.b("嬸吺似嬾⑀ㅂ㙄", num));
			IL_00EE:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x0600548B RID: 21643 RVA: 0x0034C53C File Offset: 0x0034B53C
	private void ᜀ(XmlWriter A_0, IBorder A_1, int A_2)
	{
		int num = 19;
		for (;;)
		{
			IL_0009:
			switch (0)
			{
			default:
			{
				int num2 = 5;
				for (;;)
				{
					if (true)
					{
					}
					string text;
					switch (num2)
					{
					case 0:
					{
						string text2;
						text = text2;
						goto IL_00AF;
					}
					case 1:
						if (A_2 != 5)
						{
							num2 = 17;
							continue;
						}
						goto IL_0199;
					case 2:
					{
						string text2;
						int num3;
						text = text2.Substring(num3 + 1);
						goto IL_00AF;
					}
					case 3:
					{
						string text2;
						int num3;
						A_0.WriteAttributeString(RecordTableEnumerator.b("㩈㡊", num), RecordTableEnumerator.b("Ṉ⹊\u244c⡎㥐❒", num), null, text2.Substring(0, num3));
						num2 = 16;
						continue;
					}
					case 4:
						if (A_1.LineStyle != LineStyleType.None)
						{
							num2 = 12;
							continue;
						}
						goto IL_02FC;
					case 6:
						if (A_1 == null)
						{
							num2 = 18;
							continue;
						}
						num2 = 1;
						continue;
					case 7:
						if (!A_1.ShowDiagonalLine)
						{
							num2 = 10;
							continue;
						}
						goto IL_01F9;
					case 8:
						goto IL_0199;
					case 9:
						goto IL_0089;
					case 10:
						return;
					case 11:
						if (A_2 == 6)
						{
							num2 = 8;
							continue;
						}
						goto IL_01F9;
					case 12:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0009;
						default:
						{
							if (false)
							{
							}
							string text2 = sprỉ.\u17EC[(int)A_1.LineStyle];
							int num3 = text2.IndexOf(RecordTableEnumerator.b("楈", num));
							num2 = 15;
							continue;
						}
						}
						break;
					case 13:
					{
						int num3;
						if (num3 != -1)
						{
							num2 = 3;
							continue;
						}
						goto IL_02FC;
					}
					case 14:
						num2 = 0;
						continue;
					case 15:
					{
						int num3;
						if (num3 == -1)
						{
							num2 = 14;
							continue;
						}
						num2 = 2;
						continue;
					}
					case 16:
						goto IL_0194;
					case 17:
						num2 = 11;
						continue;
					case 18:
						goto IL_0115;
					}
					if (A_0 == null)
					{
						num2 = 9;
						continue;
					}
					num2 = 6;
					continue;
					IL_00AF:
					string text3 = text;
					A_0.WriteAttributeString(RecordTableEnumerator.b("㩈㡊", num), RecordTableEnumerator.b("Ո≊⍌⩎ɐ❒ⱔ㭖㱘", num), null, text3);
					num2 = 13;
					continue;
					IL_0199:
					num2 = 7;
					continue;
					IL_01F9:
					A_0.WriteStartElement(RecordTableEnumerator.b("㩈㡊", num), RecordTableEnumerator.b("\u0b48⑊㽌⭎㑐⅒", num), null);
					string text4 = sprỉ.\u17EB[A_2];
					A_0.WriteAttributeString(RecordTableEnumerator.b("㩈㡊", num), RecordTableEnumerator.b("᥈⑊㹌♎═㩒㩔㥖", num), null, text4);
					string text5 = this.ᜀ(A_1.Color);
					A_0.WriteAttributeString(RecordTableEnumerator.b("㩈㡊", num), RecordTableEnumerator.b("\u0a48⑊⅌⁎⍐", num), null, text5);
					num2 = 4;
				}
				break;
			}
			}
		}
		IL_0089:
		throw new ArgumentNullException(RecordTableEnumerator.b("㹈㥊\u244c㭎㑐⅒", num));
		IL_0115:
		throw new ArgumentNullException(RecordTableEnumerator.b("⭈⑊㽌⭎㑐⅒", num));
		IL_0194:
		IL_02FC:
		A_0.WriteEndElement();
	}

	// Token: 0x0600548C RID: 21644 RVA: 0x0034C84C File Offset: 0x0034B84C
	private void ᜀ(XmlWriter A_0, IAutoFilters A_1)
	{
		int num = 8;
		int num2 = 9;
		for (;;)
		{
			int num3;
			IAutoFilter autoFilter;
			switch (num2)
			{
			case 0:
				this.ᜀ(A_0, A_1[num3]);
				num2 = 2;
				continue;
			case 1:
				if (autoFilter.IsFiltered)
				{
					num2 = 0;
					continue;
				}
				goto IL_00F0;
			case 2:
				goto IL_00F0;
			case 3:
				goto IL_0050;
			case 4:
			{
				int count;
				if (num3 >= count)
				{
					num2 = 7;
					continue;
				}
				goto IL_0070;
			}
			case 5:
				goto IL_00B8;
			case 6:
				if (A_1 == null)
				{
					num2 = 5;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0070;
				default:
				{
					if (true)
					{
					}
					if (false)
					{
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("䘽", num), RecordTableEnumerator.b("缽㔿㙁⭃Eⅇ♉㡋⭍≏", num), null);
					A_0.WriteAttributeString(RecordTableEnumerator.b("䘽", num), RecordTableEnumerator.b("氽ℿⱁ⍃⍅", num), null, ((XlsAutoFiltersCollection)A_1).AddressR1C1);
					num3 = 0;
					int count = A_1.Count;
					num2 = 10;
					continue;
				}
				}
				break;
			case 7:
				goto IL_00D7;
			case 8:
				goto IL_00BD;
			case 10:
				goto IL_00BD;
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			num2 = 6;
			continue;
			IL_0070:
			autoFilter = A_1[num3];
			num2 = 1;
			continue;
			IL_00BD:
			num2 = 4;
			continue;
			IL_00F0:
			num3++;
			num2 = 8;
		}
		IL_0050:
		throw new ArgumentNullException(RecordTableEnumerator.b("䤽㈿⭁ぃ⍅㩇", num));
		IL_00B8:
		throw new ArgumentNullException(RecordTableEnumerator.b("弽㔿㙁⭃⁅ⅇ♉㡋⭍≏⅑", num));
		IL_00D7:
		A_0.WriteEndElement();
	}

	// Token: 0x0600548D RID: 21645 RVA: 0x0034CA04 File Offset: 0x0034BA04
	private void ᜀ(XmlWriter A_0, IAutoFilter A_1)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			int num2 = 9;
			for (;;)
			{
				string text;
				XlsAutoFilter xlsAutoFilter;
				string text2;
				string text3;
				switch (num2)
				{
				case 0:
					num2 = 17;
					continue;
				case 1:
					goto IL_04B0;
				case 2:
					text = RecordTableEnumerator.b("縻儽㐿㙁⭃⭅", num);
					goto IL_02BA;
				case 3:
					goto IL_02B5;
				case 4:
					if (!xlsAutoFilter.HasFirstCondition)
					{
						goto IL_03BC;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0175;
					default:
						if (false)
						{
						}
						num2 = 8;
						continue;
					}
					break;
				case 5:
					if (xlsAutoFilter.IsTop10Items)
					{
						num2 = 12;
						continue;
					}
					goto IL_0215;
				case 6:
					text2 = RecordTableEnumerator.b("紻䬽㐿ⵁɃ⽅⑇㹉⥋㱍ᅏ㱑こ", num);
					goto IL_027F;
				case 7:
					goto IL_0426;
				case 8:
					if (true)
					{
					}
					A_0.WriteAttributeString(RecordTableEnumerator.b("䐻", num), RecordTableEnumerator.b("栻䜽〿❁", num), null, RecordTableEnumerator.b("缻䬽㌿㙁⭃⭅", num));
					this.ᜀ(A_0, xlsAutoFilter.FirstCondition);
					num2 = 25;
					continue;
				case 10:
					num2 = 2;
					continue;
				case 11:
					text = RecordTableEnumerator.b("栻儽〿", num);
					goto IL_02BA;
				case 12:
					num2 = 21;
					continue;
				case 13:
					A_0.WriteAttributeString(RecordTableEnumerator.b("䐻", num), RecordTableEnumerator.b("栻䜽〿❁", num), null, RecordTableEnumerator.b("縻刽ℿⱁ⽃㕅", num));
					num2 = 1;
					continue;
				case 14:
					A_0.WriteAttributeString(RecordTableEnumerator.b("䐻", num), RecordTableEnumerator.b("栻䜽〿❁", num), null, RecordTableEnumerator.b("爻儽⸿A⡃❅♇ⅉ㽋", num));
					num2 = 28;
					continue;
				case 15:
					goto IL_0175;
				case 16:
					if (xlsAutoFilter.IsNonBlanks)
					{
						num2 = 14;
						continue;
					}
					goto IL_00BB;
				case 17:
					text2 = RecordTableEnumerator.b("紻䬽㐿ⵁɃ⽅⑇㹉⥋㱍\u1f4f⁑", num);
					goto IL_027F;
				case 18:
					if (xlsAutoFilter.IsBlanks)
					{
						num2 = 13;
						continue;
					}
					goto IL_04B0;
				case 19:
					if (A_1 == null)
					{
						num2 = 29;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("䐻", num), RecordTableEnumerator.b("紻䬽㐿ⵁɃ⽅⑇㹉⥋㱍ፏ㵑㡓⍕㕗㑙", num), null);
					xlsAutoFilter = (XlsAutoFilter)A_1;
					A_0.WriteAttributeString(RecordTableEnumerator.b("䐻", num), RecordTableEnumerator.b("画倽\u243f❁㱃", num), null, xlsAutoFilter.Index.ToString());
					num2 = 5;
					continue;
				case 20:
					goto IL_0215;
				case 21:
					if (!xlsAutoFilter.ShowTopItem)
					{
						num2 = 10;
						continue;
					}
					num2 = 11;
					continue;
				case 22:
					if (xlsAutoFilter.IsTop10Percent)
					{
						num2 = 24;
						continue;
					}
					goto IL_0426;
				case 23:
					if (xlsAutoFilter.HasSecondCondition)
					{
						num2 = 26;
						continue;
					}
					goto IL_04D8;
				case 24:
					text3 += RecordTableEnumerator.b("氻嬽㈿⅁⅃⡅㱇", num);
					num2 = 7;
					continue;
				case 25:
					goto IL_03BC;
				case 26:
					num2 = 15;
					continue;
				case 27:
					goto IL_00B6;
				case 28:
					goto IL_00BB;
				case 29:
					goto IL_04AB;
				}
				if (A_0 == null)
				{
					num2 = 27;
					continue;
				}
				num2 = 19;
				continue;
				IL_00BB:
				num2 = 4;
				continue;
				IL_0175:
				if (!xlsAutoFilter.IsAnd)
				{
					num2 = 0;
					continue;
				}
				num2 = 6;
				continue;
				IL_0215:
				num2 = 18;
				continue;
				IL_027F:
				string text4 = text2;
				A_0.WriteStartElement(RecordTableEnumerator.b("䐻", num), text4, null);
				this.ᜀ(A_0, xlsAutoFilter.SecondCondition);
				A_0.WriteEndElement();
				num2 = 3;
				continue;
				IL_02BA:
				text3 = text;
				num2 = 22;
				continue;
				IL_03BC:
				num2 = 23;
				continue;
				IL_0426:
				A_0.WriteAttributeString(RecordTableEnumerator.b("䐻", num), RecordTableEnumerator.b("樻弽ⰿ㝁⅃", num), null, xlsAutoFilter.Top10Items.ToString());
				A_0.WriteAttributeString(RecordTableEnumerator.b("䐻", num), RecordTableEnumerator.b("栻䜽〿❁", num), null, text3);
				num2 = 20;
				continue;
				IL_04B0:
				num2 = 16;
			}
			IL_00B6:
			throw new ArgumentNullException(RecordTableEnumerator.b("䬻䰽⤿㙁⅃㑅", num));
			IL_02B5:
			goto IL_04D8;
			IL_04AB:
			throw new ArgumentNullException(RecordTableEnumerator.b("崻䬽㐿ⵁ≃⽅⑇㹉⥋㱍", num));
			IL_04D8:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x0600548E RID: 21646 RVA: 0x0034CEF0 File Offset: 0x0034BEF0
	private void ᜀ(XmlWriter A_0, IAutoFilterCondition A_1)
	{
		int num = 11;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0067;
			case 1:
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				goto IL_0099;
			case 2:
				goto IL_003E;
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
		IL_003E:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙀ㅂⱄ㍆ⱈ㥊", num));
		IL_0067:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_003E;
		default:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("≀ⱂ⭄⍆⁈㽊\u244c⁎㽐", num));
		}
		IL_0099:
		if (true)
		{
		}
		A_0.WriteStartElement(RecordTableEnumerator.b("㥀", num), RecordTableEnumerator.b("@㙂ㅄ⡆\u0f48≊⅌㭎㑐⅒ᙔ㡖㝘㽚㑜⭞ࡠ\u0c62\u0b64", num), null);
		string text = this.\u17F1[(int)A_1.ConditionOperator];
		string text2 = this.ᜀ(A_1);
		A_0.WriteAttributeString(RecordTableEnumerator.b("㥀", num), RecordTableEnumerator.b("เ㍂⁄㕆⡈㽊≌㵎", num), null, text);
		A_0.WriteAttributeString(RecordTableEnumerator.b("㥀", num), RecordTableEnumerator.b("ᝀ≂⥄㉆ⱈ", num), null, text2);
		A_0.WriteEndElement();
	}

	// Token: 0x0600548F RID: 21647 RVA: 0x0034D028 File Offset: 0x0034C028
	private void ᜀ(XmlWriter A_0, XlsWorksheet A_1, int A_2)
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			for (;;)
			{
				bool flag;
				XlsCellRecordCollection cellRecords;
				long num3;
				int num4;
				bool flag3;
				bool flag2;
				bool flag4;
				int num5;
				XlsHyperLinksCollection xlsHyperLinksCollection;
				spr\u1FBC spr_u1FBC;
				switch (num2)
				{
				case 0:
					num2 = 27;
					continue;
				case 1:
					num2 = 7;
					continue;
				case 2:
					if (!flag)
					{
						goto IL_03A8;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_049D;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				case 3:
					goto IL_00C2;
				case 4:
					goto IL_00FB;
				case 6:
					this.ᜀ(A_0, cellRecords, num3);
					num2 = 28;
					continue;
				case 7:
					if (cellRecords.ᜄ(num3).get_TypeCode() != TBIFFRecord.Blank)
					{
						num2 = 6;
						continue;
					}
					goto IL_03A8;
				case 8:
					A_0.WriteAttributeString(RecordTableEnumerator.b("䐶䨸", num), RecordTableEnumerator.b("縶圸强堼䜾", num), null, num4.ToString());
					num2 = 25;
					continue;
				case 9:
					flag2 = flag3;
					goto IL_03E4;
				case 10:
					if (flag3)
					{
						num2 = 4;
						continue;
					}
					goto IL_027D;
				case 11:
					if (!flag)
					{
						num2 = 0;
						continue;
					}
					goto IL_00FB;
				case 12:
					if (flag4)
					{
						num2 = 21;
						continue;
					}
					goto IL_02D9;
				case 13:
					num2 = 9;
					continue;
				case 14:
					flag2 = false;
					goto IL_03E4;
				case 15:
					goto IL_02F6;
				case 16:
					goto IL_049D;
				case 17:
					num2 = 20;
					continue;
				case 18:
					flag2 = true;
					goto IL_03E4;
				case 19:
					num2 = 10;
					continue;
				case 20:
				{
					spr\u25A6.ᜀ ᜀ;
					if (ᜀ != null)
					{
						num2 = 13;
						continue;
					}
					num2 = 18;
					continue;
				}
				case 21:
					this.ᜀ(A_0, A_1.Comments[A_2, num4], A_1.ParentWorkbook.InnerFonts, cellRecords.GetCellFont(num3));
					num2 = 24;
					continue;
				case 22:
					goto IL_027D;
				case 23:
					if (cellRecords.Contains(num3))
					{
						num2 = 17;
						continue;
					}
					num2 = 14;
					continue;
				case 24:
					goto IL_02D9;
				case 25:
					goto IL_020D;
				case 26:
					goto IL_02F6;
				case 27:
					if (!flag4)
					{
						num2 = 19;
						continue;
					}
					goto IL_00FB;
				case 28:
					goto IL_03A8;
				case 29:
					return;
				case 30:
					if (num5 + 1 != num4)
					{
						num2 = 8;
						continue;
					}
					goto IL_020D;
				case 31:
				{
					if (A_1 == null)
					{
						num2 = 16;
						continue;
					}
					cellRecords = A_1.CellRecords;
					xlsHyperLinksCollection = (XlsHyperLinksCollection)A_1.HyperLinks;
					spr_u1FBC = A_1.MergeCells;
					num5 = 0;
					num4 = A_1.FirstColumn;
					int lastColumn = A_1.LastColumn;
					num2 = 15;
					continue;
				}
				case 32:
				{
					int lastColumn;
					if (num4 > lastColumn)
					{
						num2 = 29;
						continue;
					}
					num3 = sprṔ.ᜀ(num4, A_2);
					Rectangle rectangle = spr_u1FBC.ᜁ(new Rectangle(num4 - 1, A_2 - 1, 0, 0));
					long num6 = sprṔ.ᜀ(rectangle.X + 1, rectangle.Y + 1);
					flag3 = num6 == num3;
					spr\u25A6.ᜀ ᜀ = spr_u1FBC.ᜃ(new Rectangle(num4 - 1, A_2 - 1, 0, 0));
					num2 = 23;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 31;
				continue;
				IL_00FB:
				if (true)
				{
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("琶尸场儼", num), null);
				num2 = 30;
				continue;
				IL_020D:
				num5 = num4;
				bool flag5 = this.ᜀ(A_0);
				this.ᜀ(A_0, num3, xlsHyperLinksCollection);
				this.ᜀ(A_0, num3, flag3, cellRecords, A_1);
				this.ᜀ(A_0, A_2, num4, spr_u1FBC, flag3);
				num2 = 2;
				continue;
				IL_027D:
				num4++;
				num2 = 26;
				continue;
				IL_02D9:
				A_0.WriteEndElement();
				this.ᜀ(A_0, flag5);
				num2 = 22;
				continue;
				IL_02F6:
				num2 = 32;
				continue;
				IL_03A8:
				num2 = 12;
				continue;
				IL_03E4:
				flag = flag2;
				flag4 = A_1.Comments[A_2, num4] != null;
				num2 = 11;
			}
			IL_00C2:
			throw new ArgumentNullException(RecordTableEnumerator.b("䀶䬸刺䤼娾㍀", num));
			IL_049D:
			throw new ArgumentNullException(RecordTableEnumerator.b("䐶儸帺堼䬾", num));
		}
		}
	}

	// Token: 0x06005490 RID: 21648 RVA: 0x0034D4D8 File Offset: 0x0034C4D8
	private void ᜀ(XmlWriter A_0, int A_1, int A_2, spr\u1FBC A_3, bool A_4)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
			{
				Rectangle rectangle = Rectangle.FromLTRB(A_2 - 1, A_1 - 1, A_2 - 1, A_1 - 1);
				this.ᜀ(A_0, A_3.ᜂ(rectangle));
				if (true)
				{
				}
				num = 2;
				continue;
			}
			case 2:
				goto IL_005B;
			}
			if (!A_4)
			{
				break;
			}
			num = 0;
		}
		IL_005B:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_005B;
		default:
			if (false)
			{
			}
			return;
		}
	}

	// Token: 0x06005491 RID: 21649 RVA: 0x0034D568 File Offset: 0x0034C568
	private void ᜀ(XmlWriter A_0, long A_1, XlsHyperLinksCollection A_2)
	{
		int num = 7;
		IHyperLink hyperlinkByCellIndex;
		string text;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_012D:
			text = hyperlinkByCellIndex.Address;
			goto IL_0135;
		default:
			if (false)
			{
			}
			goto IL_0059;
		}
		int num2;
		for (;;)
		{
			IL_0027:
			switch (num2)
			{
			case 0:
				num2 = 4;
				continue;
			case 1:
				if (hyperlinkByCellIndex != null)
				{
					num2 = 3;
					continue;
				}
				return;
			case 2:
				A_0.WriteAttributeString(RecordTableEnumerator.b("䔼", num), RecordTableEnumerator.b("甼派⑀╂ᙄ⑆㭈⹊⡌ⅎՐ㩒╔", num), null, hyperlinkByCellIndex.ScreenTip);
				num2 = 5;
				continue;
			case 3:
				num2 = 7;
				continue;
			case 4:
				if (hyperlinkByCellIndex.ScreenTip.Length != 0)
				{
					num2 = 2;
					continue;
				}
				return;
			case 5:
				return;
			case 6:
				goto IL_012D;
			case 7:
				if (hyperlinkByCellIndex.Type != HyperLinkType.Workbook)
				{
					num2 = 9;
					continue;
				}
				num2 = 10;
				continue;
			case 8:
				if (hyperlinkByCellIndex.ScreenTip != null)
				{
					num2 = 0;
					continue;
				}
				return;
			case 9:
				num2 = 6;
				continue;
			case 10:
				goto IL_00B0;
			}
			goto IL_0059;
		}
		IL_00B0:
		text = RecordTableEnumerator.b("Ḽ", num) + hyperlinkByCellIndex.Address;
		goto IL_0135;
		IL_0059:
		hyperlinkByCellIndex = A_2.GetHyperlinkByCellIndex(A_1);
		num2 = 1;
		goto IL_0027;
		IL_0135:
		string text2 = text;
		A_0.WriteAttributeString(RecordTableEnumerator.b("丼䰾", num), RecordTableEnumerator.b("甼派⑀╂", num), null, text2);
		if (true)
		{
		}
		num2 = 8;
		goto IL_0027;
	}

	// Token: 0x06005492 RID: 21650 RVA: 0x0034D6FC File Offset: 0x0034C6FC
	private void ᜀ(XmlWriter A_0, long A_1, bool A_2, XlsCellRecordCollection A_3, XlsWorksheet A_4)
	{
		int num = 11;
		XlsWorkbook parentWorkbook;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0132:
			parentWorkbook = A_4.ParentWorkbook;
			num2 = 3;
			break;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			goto IL_005D;
		}
		int num3;
		for (;;)
		{
			IL_002F:
			switch (num2)
			{
			case 0:
				if (num3 != -2147483648)
				{
					num2 = 7;
					continue;
				}
				return;
			case 1:
				num2 = 9;
				continue;
			case 2:
				goto IL_00E6;
			case 3:
				if (num3 != parentWorkbook.DefaultXFIndex)
				{
					num2 = 1;
					continue;
				}
				return;
			case 4:
				if (A_2)
				{
					num2 = 8;
					continue;
				}
				goto IL_0132;
			case 5:
				return;
			case 6:
				num2 = 0;
				continue;
			case 7:
				A_0.WriteAttributeString(RecordTableEnumerator.b("㉀あ", num), RecordTableEnumerator.b("ቀ㝂㱄⭆ⱈɊ\u094c", num), null, RecordTableEnumerator.b("㉀", num) + num3.ToString());
				num2 = 5;
				continue;
			case 8:
			{
				long num4 = sprỉ.ᜀ(A_4.Index, A_1);
				num3 = this.\u17F2[num4];
				num2 = 2;
				continue;
			}
			case 9:
				if (num3 != 0)
				{
					num2 = 6;
					continue;
				}
				return;
			}
			goto IL_005D;
		}
		IL_00E6:
		goto IL_0132;
		IL_005D:
		num3 = A_3.GetExtendedFormatIndex(A_1);
		num2 = 4;
		goto IL_002F;
	}

	// Token: 0x06005493 RID: 21651 RVA: 0x0034D868 File Offset: 0x0034C868
	private void ᜀ(XmlWriter A_0, bool A_1)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
			{
				XmlTextWriter xmlTextWriter;
				if (xmlTextWriter == null)
				{
					return;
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
					num = 4;
					continue;
				}
				break;
			}
			case 1:
			{
				XmlTextWriter xmlTextWriter = A_0 as XmlTextWriter;
				num = 0;
				continue;
			}
			case 3:
				return;
			case 4:
			{
				XmlTextWriter xmlTextWriter;
				xmlTextWriter.Formatting = Formatting.Indented;
				num = 3;
				continue;
			}
			}
			if (!A_1)
			{
				break;
			}
			num = 1;
		}
	}

	// Token: 0x06005494 RID: 21652 RVA: 0x0034D904 File Offset: 0x0034C904
	private bool ᜀ(XmlWriter A_0)
	{
		bool flag;
		for (;;)
		{
			IL_0030:
			flag = false;
			XmlTextWriter xmlTextWriter = A_0 as XmlTextWriter;
			int num = 2;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0076;
				default:
					if (false)
					{
					}
					switch (num)
					{
					case 0:
						goto IL_006A;
					case 1:
						flag = xmlTextWriter.Formatting != Formatting.None;
						xmlTextWriter.Formatting = Formatting.None;
						num = 0;
						continue;
					case 2:
						if (xmlTextWriter != null)
						{
							num = 1;
							continue;
						}
						goto IL_0076;
					}
					goto IL_0030;
				}
			}
		}
		IL_006A:
		IL_0076:
		if (true)
		{
		}
		return flag;
	}

	// Token: 0x06005495 RID: 21653 RVA: 0x0034D990 File Offset: 0x0034C990
	private void ᜀ(XmlWriter A_0, XlsCellRecordCollection A_1, long A_2)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			for (;;)
			{
				string text2;
				XmlSerializationCellType xmlSerializationCellType;
				IStyle style;
				spr\u223A spr_u223A;
				switch (num2)
				{
				case 0:
					return;
				case 1:
				{
					string text = this.ᜀ(text);
					A_0.WriteAttributeString(RecordTableEnumerator.b("䬷䤹", num), RecordTableEnumerator.b("縷唹主匽㔿⹁╃", num), null, text);
					XlsWorksheet xlsWorksheet;
					xmlSerializationCellType = this.ᜀ(xlsWorksheet, A_2, out text2);
					num2 = 4;
					continue;
				}
				case 2:
					num2 = 14;
					continue;
				case 3:
				{
					string text;
					if (text != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_0170;
				}
				case 4:
					goto IL_0129;
				case 6:
					if (xmlSerializationCellType == XmlSerializationCellType.String)
					{
						num2 = 11;
						continue;
					}
					goto IL_0129;
				case 7:
					goto IL_0124;
				case 8:
				{
					if (A_1 == null)
					{
						num2 = 7;
						continue;
					}
					NumberFormatInfo numberFormat = CultureInfo.InvariantCulture.NumberFormat;
					string text = A_1.GetFormula(A_2, true, numberFormat);
					style = null;
					spr_u223A = null;
					XlsWorksheet xlsWorksheet = (XlsWorksheet)A_1.sheet;
					num2 = 3;
					continue;
				}
				case 9:
				{
					string text;
					if (text != RecordTableEnumerator.b("Է\u1939渻笽ؿ捁", num))
					{
						num2 = 13;
						continue;
					}
					return;
				}
				case 10:
					goto IL_0129;
				case 11:
				{
					style = A_1.GetCellStyle(A_2);
					XlsWorksheet xlsWorksheet;
					spr_u223A = xlsWorksheet.ᜂ(A_2);
					num2 = 10;
					continue;
				}
				case 12:
					goto IL_009A;
				case 13:
					goto IL_015A;
				case 14:
				{
					string text;
					if (text.Length > 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_0170;
				}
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
					goto IL_015A;
				default:
					if (false)
					{
					}
					num2 = 12;
					continue;
				}
				IL_0129:
				num2 = 9;
				continue;
				IL_015A:
				this.ᜀ(A_0, xmlSerializationCellType, text2, style, spr_u223A, A_1, A_2);
				num2 = 0;
				continue;
				IL_0170:
				text2 = this.ᜀ(A_1, A_2, out xmlSerializationCellType);
				num2 = 6;
			}
			IL_009A:
			throw new ArgumentNullException(RecordTableEnumerator.b("伷䠹唻䨽┿ぁ", num));
			IL_0124:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("嬷弹倻刽㌿", num));
		}
		}
	}

	// Token: 0x06005496 RID: 21654 RVA: 0x0034DBE8 File Offset: 0x0034CBE8
	private XmlSerializationCellType ᜀ(IWorksheet A_0, long A_1, out string A_2)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			XmlSerializationCellType xmlSerializationCellType;
			for (;;)
			{
				int num2 = sprṔ.ᜁ(A_1);
				int num3 = sprṔ.ᜀ(A_1);
				IXLSRange ixlsrange = A_0[num2, num3];
				int num4 = 5;
				for (;;)
				{
					string formulaStringValue;
					switch (num4)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00D2;
						default:
							if (false)
							{
							}
							xmlSerializationCellType = XmlSerializationCellType.String;
							num4 = 11;
							continue;
						}
						break;
					case 1:
						xmlSerializationCellType = XmlSerializationCellType.DateTime;
						A_2 = XmlConvert.ToString(ixlsrange.FormulaDateTime, RecordTableEnumerator.b("㩂㱄㹆え晊LɎ籐㝒ㅔ\u0356ᅘፚ杜㉞ౠ奢ᙤᑦ", num));
						num4 = 10;
						continue;
					case 2:
						return xmlSerializationCellType;
					case 3:
						if (ixlsrange.HasFormulaErrorValue)
						{
							num4 = 8;
							continue;
						}
						if (true)
						{
						}
						A_2 = (formulaStringValue = ixlsrange.FormulaStringValue);
						num4 = 4;
						continue;
					case 4:
						goto IL_00D2;
					case 5:
						if (ixlsrange.HasFormulaBoolValue)
						{
							num4 = 13;
							continue;
						}
						num4 = 7;
						continue;
					case 6:
						return xmlSerializationCellType;
					case 7:
						if (ixlsrange.HasFormulaDateTime)
						{
							num4 = 1;
							continue;
						}
						num4 = 3;
						continue;
					case 8:
						xmlSerializationCellType = XmlSerializationCellType.Error;
						A_2 = ixlsrange.FormulaErrorValue;
						num4 = 6;
						continue;
					case 9:
						return xmlSerializationCellType;
					case 10:
						return xmlSerializationCellType;
					case 11:
						return xmlSerializationCellType;
					case 12:
					{
						double formulaNumberValue;
						A_2 = ((!double.IsNaN(formulaNumberValue)) ? XmlConvert.ToString(formulaNumberValue) : null);
						num4 = 9;
						continue;
					}
					case 13:
						xmlSerializationCellType = XmlSerializationCellType.Boolean;
						A_2 = XmlConvert.ToString(ixlsrange.FormulaBoolValue);
						num4 = 2;
						continue;
					}
					break;
					IL_00D2:
					if (formulaStringValue != null)
					{
						num4 = 0;
					}
					else
					{
						xmlSerializationCellType = XmlSerializationCellType.Number;
						double formulaNumberValue = ixlsrange.FormulaNumberValue;
						num4 = 12;
					}
				}
			}
			return xmlSerializationCellType;
		}
		}
	}

	// Token: 0x06005497 RID: 21655 RVA: 0x0034DDE4 File Offset: 0x0034CDE4
	private void ᜀ(XmlWriter A_0, XmlSerializationCellType A_1, string A_2, IStyle A_3, spr\u223A A_4, XlsCellRecordCollection A_5, long A_6)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num2 = 15;
			for (;;)
			{
				bool flag;
				string text;
				switch (num2)
				{
				case 0:
					goto IL_0247;
				case 1:
					if (A_3 != null)
					{
						num2 = 12;
						continue;
					}
					goto IL_01E5;
				case 2:
					num2 = 25;
					continue;
				case 3:
				{
					XlsWorksheet xlsWorksheet = (XlsWorksheet)A_5.sheet;
					A_0.WriteAttributeString(RecordTableEnumerator.b("㠿⽁⡃⡅㭇", num), null, null, RecordTableEnumerator.b("⠿㙁ぃ㙅片敉捋㥍❏║穓⅕歗瑙㍛ⱝݟ䵡っ㑥䝧㡩⥫\u2d6d嵯\u1a71s᭵ᑷ乹䱻", num));
					IFont cellFont = A_5.GetCellFont(A_6);
					XlsFontsCollection innerFonts = xlsWorksheet.ParentWorkbook.InnerFonts;
					this.ᜀ(A_0, A_4, A_2, innerFonts, cellFont);
					flag = true;
					num2 = 5;
					continue;
				}
				case 4:
					text = RecordTableEnumerator.b("瀿", num);
					goto IL_01D5;
				case 5:
					goto IL_01B2;
				case 6:
					num2 = 1;
					continue;
				case 7:
					if (!XmlConvert.ToBoolean(A_2))
					{
						num2 = 21;
						continue;
					}
					num2 = 19;
					continue;
				case 8:
					num2 = 7;
					continue;
				case 9:
					if (!flag)
					{
						num2 = 14;
						continue;
					}
					goto IL_03C9;
				case 10:
					if (A_1 == XmlSerializationCellType.String)
					{
						num2 = 11;
						continue;
					}
					goto IL_0108;
				case 11:
					if (true)
					{
					}
					num2 = 26;
					continue;
				case 12:
					num2 = 23;
					continue;
				case 13:
					if (A_1 == XmlSerializationCellType.Boolean)
					{
						num2 = 8;
						continue;
					}
					goto IL_0247;
				case 14:
					num2 = 13;
					continue;
				case 16:
					if (A_4.ᜆ() != 0)
					{
						num2 = 3;
						continue;
					}
					goto IL_01B2;
				case 17:
					if (A_4 != null)
					{
						num2 = 22;
						continue;
					}
					goto IL_01B2;
				case 18:
					goto IL_01AD;
				case 19:
					text = RecordTableEnumerator.b("焿", num);
					goto IL_01D5;
				case 20:
					A_0.WriteAttributeString(RecordTableEnumerator.b("㠿", num), RecordTableEnumerator.b("ᐿ⭁❃ⵅⵇ⹉", num), null, RecordTableEnumerator.b("焿", num));
					num2 = 29;
					continue;
				case 21:
					goto IL_022B;
				case 22:
					num2 = 16;
					continue;
				case 23:
					if (A_3.IsFirstSymbolApostrophe)
					{
						num2 = 20;
						continue;
					}
					goto IL_01E5;
				case 24:
					goto IL_025A;
				case 25:
					if (A_2.Length != 0)
					{
						num2 = 6;
						continue;
					}
					goto IL_01B2;
				case 26:
					if (A_2.Length == 0)
					{
						num2 = 18;
						continue;
					}
					goto IL_0108;
				case 27:
					if (A_1 == XmlSerializationCellType.String)
					{
						num2 = 2;
						continue;
					}
					goto IL_01B2;
				case 28:
					num2 = 10;
					continue;
				case 29:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_022B;
					default:
						if (false)
						{
						}
						goto IL_01E5;
					}
					break;
				}
				if (A_2 != null)
				{
					num2 = 28;
					continue;
				}
				break;
				IL_0108:
				A_0.WriteStartElement(RecordTableEnumerator.b("п⍁ぃ❅", num), null);
				flag = false;
				A_0.WriteAttributeString(RecordTableEnumerator.b("㌿ㅁ", num), RecordTableEnumerator.b("ᐿ㭁㑃⍅", num), null, A_1.ToString());
				num2 = 27;
				continue;
				IL_01B2:
				num2 = 9;
				continue;
				IL_01D5:
				A_2 = text;
				num2 = 0;
				continue;
				IL_01E5:
				num2 = 17;
				continue;
				IL_022B:
				num2 = 4;
				continue;
				IL_0247:
				A_0.WriteString(A_2);
				num2 = 24;
			}
			IL_01AD:
			return;
			IL_025A:
			IL_03C9:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06005498 RID: 21656 RVA: 0x0034E1C0 File Offset: 0x0034D1C0
	private void ᜀ(XmlWriter A_0, IWorksheets A_1)
	{
		int num = 7;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				int num3;
				int count;
				if (num3 >= count)
				{
					num2 = 4;
					continue;
				}
				this.ᜇ(A_0, (XlsWorksheet)A_1[num3]);
				num3++;
				num2 = 6;
				continue;
			}
			case 2:
				goto IL_00ED;
			case 3:
			{
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				int num3 = 0;
				int count = A_1.Count;
				num2 = 5;
				continue;
			}
			case 4:
				goto IL_00D2;
			case 5:
				goto IL_00B8;
			case 6:
				goto IL_00B8;
			case 7:
				goto IL_0051;
			}
			if (A_0 == null)
			{
				num2 = 7;
				continue;
			}
			num2 = 3;
			continue;
			IL_00B8:
			num2 = 0;
		}
		IL_0051:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return;
		default:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䨼䴾⡀㝂⁄㕆", num));
		}
		IL_00D2:
		return;
		IL_00ED:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䨼倾㍀⡂㙄⽆ⱈ⹊㥌㱎", num));
	}

	// Token: 0x06005499 RID: 21657 RVA: 0x0034E2E0 File Offset: 0x0034D2E0
	private void ᜇ(XmlWriter A_0, XlsWorksheet A_1)
	{
		int num = 18;
		int num2 = 5;
		for (;;)
		{
			XlsWorksheetConditionalFormats conditionalFormats;
			IAutoFilters autoFilters;
			INameRanges names;
			switch (num2)
			{
			case 0:
				goto IL_0097;
			case 1:
				goto IL_0064;
			case 2:
				this.ᜀ(A_0, conditionalFormats);
				num2 = 8;
				continue;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0081;
				}
				if (false)
				{
				}
				if (conditionalFormats.Count > 0)
				{
					num2 = 2;
					continue;
				}
				goto IL_025C;
			case 4:
				this.ᜀ(A_0, autoFilters);
				num2 = 7;
				continue;
			case 6:
				goto IL_0069;
			case 7:
				goto IL_00F1;
			case 8:
				goto IL_0177;
			case 9:
				A_0.WriteAttributeString(RecordTableEnumerator.b("㭇㥉", num), RecordTableEnumerator.b("ᩇ⍉⭋♍\u244f\u0651㭓\u1a55㵗㱙⡛", num), null, RecordTableEnumerator.b("祇", num));
				num2 = 0;
				continue;
			case 10:
				goto IL_00EC;
			case 11:
				goto IL_0081;
			case 12:
				this.ᜀ(A_0, names, true);
				num2 = 6;
				continue;
			case 13:
				if (A_1 == null)
				{
					num2 = 10;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("㭇㥉", num), RecordTableEnumerator.b("\u1f47╉㹋╍⍏㩑ㅓ㍕ⱗ", num), null);
				A_0.WriteAttributeString(RecordTableEnumerator.b("㭇㥉", num), RecordTableEnumerator.b("ه⭉⅋⭍", num), null, A_1.Name);
				num2 = 14;
				continue;
			case 14:
				if (A_1.IsRightToLeft)
				{
					num2 = 9;
					continue;
				}
				goto IL_0097;
			case 15:
				if (names.Count > 0)
				{
					num2 = 12;
					continue;
				}
				goto IL_0069;
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			num2 = 13;
			continue;
			IL_0069:
			this.ᜆ(A_0, A_1);
			if (true)
			{
			}
			num2 = 11;
			continue;
			IL_0081:
			if (autoFilters.Count > 0)
			{
				num2 = 4;
				continue;
			}
			goto IL_00F1;
			IL_0097:
			autoFilters = A_1.AutoFilters;
			conditionalFormats = A_1.ConditionalFormats;
			names = A_1.Names;
			num2 = 15;
			continue;
			IL_00F1:
			num2 = 3;
		}
		IL_0064:
		throw new ArgumentNullException(RecordTableEnumerator.b("㽇㡉╋㩍㕏⁑", num));
		IL_00EC:
		throw new ArgumentNullException(RecordTableEnumerator.b("㭇≉⥋⭍\u244f", num));
		IL_0177:
		IL_025C:
		this.ᜂ(A_0, A_1);
		this.ᜃ(A_0, A_1);
		A_0.WriteEndElement();
	}

	// Token: 0x0600549A RID: 21658 RVA: 0x0034E560 File Offset: 0x0034D560
	private void ᜆ(XmlWriter A_0, XlsWorksheet A_1)
	{
		int num = 2;
		int num2 = 5;
		for (;;)
		{
			float num3;
			switch (num2)
			{
			case 0:
				goto IL_0128;
			case 1:
				if (A_1 != null)
				{
					A_0.WriteStartElement(RecordTableEnumerator.b("䬷䤹", num), RecordTableEnumerator.b("氷嬹帻刽┿", num), null);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num2 = 8;
						continue;
					}
				}
				num2 = 0;
				continue;
			case 2:
				if ((double)num3 != 48.0)
				{
					num2 = 6;
					continue;
				}
				goto IL_01CF;
			case 3:
				A_0.WriteAttributeString(RecordTableEnumerator.b("䬷䤹", num), RecordTableEnumerator.b("簷弹娻弽㔿⹁ぃᑅ❇㵉ы⭍㥏㕑㱓≕", num), null, XmlConvert.ToString(A_1.DefaultRowHeight));
				num2 = 4;
				continue;
			case 4:
				goto IL_0177;
			case 5:
				if (true)
				{
				}
				break;
			case 6:
				A_0.WriteAttributeString(RecordTableEnumerator.b("䬷䤹", num), RecordTableEnumerator.b("簷弹娻弽㔿⹁ぃՅ❇♉㥋⍍㹏Ց㵓㉕ⱗ㉙", num), null, XmlConvert.ToString(num3));
				num2 = 9;
				continue;
			case 7:
				goto IL_0057;
			case 8:
				if (A_1.DefaultRowHeight != 12.75)
				{
					num2 = 3;
					continue;
				}
				goto IL_0177;
			case 9:
				goto IL_0161;
			}
			if (A_0 == null)
			{
				num2 = 7;
				continue;
			}
			num2 = 1;
			continue;
			IL_0177:
			num3 = (float)A_1.ReservedHandle.ᜀ((double)A_1.ColumnWidthToPixels(A_1.DefaultColumnWidth), MeasureUnits.Pixel, MeasureUnits.Point);
			num2 = 2;
		}
		IL_0057:
		throw new ArgumentNullException(RecordTableEnumerator.b("伷䠹唻䨽┿ぁ", num));
		IL_0128:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬷刹夻嬽㐿", num));
		IL_0161:
		IL_01CF:
		this.ᜅ(A_0, A_1);
		this.ᜄ(A_0, A_1);
		A_0.WriteEndElement();
	}

	// Token: 0x0600549B RID: 21659 RVA: 0x0034E754 File Offset: 0x0034D754
	private void ᜅ(XmlWriter A_0, XlsWorksheet A_1)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			int num2 = 2;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
				{
					if (A_1 == null)
					{
						num2 = 5;
						continue;
					}
					spr\u216E[] array = A_1.ColumnInformation;
					num3 = 1;
					num2 = 10;
					continue;
				}
				case 1:
					goto IL_0084;
				case 3:
				{
					int num4;
					if (num4 > 0)
					{
						num2 = 14;
						continue;
					}
					goto IL_01C9;
				}
				case 4:
				{
					float num5 = (float)A_1.ReservedHandle.ᜀ((double)num5, MeasureUnits.Pixel, MeasureUnits.Point);
					A_0.WriteAttributeString(RecordTableEnumerator.b("䨸䠺", num), RecordTableEnumerator.b("游刺夼䬾⥀", num), null, XmlConvert.ToString(num5));
					num2 = 18;
					continue;
				}
				case 5:
					goto IL_01C7;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01A9;
					default:
					{
						if (false)
						{
						}
						spr\u216E spr_u216E;
						if (spr_u216E != null)
						{
							num2 = 16;
							continue;
						}
						goto IL_0197;
					}
					}
					break;
				case 7:
					goto IL_01C9;
				case 8:
				{
					int num6;
					if (num6 <= 256)
					{
						if (true)
						{
						}
						num2 = 9;
						continue;
					}
					goto IL_0197;
				}
				case 9:
				{
					A_0.WriteStartElement(RecordTableEnumerator.b("䨸䠺", num), RecordTableEnumerator.b("稸吺儼䨾ⱀⵂ", num), null);
					int num6;
					A_0.WriteAttributeString(RecordTableEnumerator.b("䨸䠺", num), RecordTableEnumerator.b("瀸唺夼娾㥀", num), null, num6.ToString());
					spr\u216E spr_u216E;
					float num5 = (float)A_1.ColumnWidthToPixels((double)spr_u216E.ᜉ() / 256.0);
					int num4 = (int)(spr_u216E.ᜀ() - spr_u216E.ᜈ());
					this.ᜀ(A_0, spr_u216E, (int)spr_u216E.ᜀ(), A_1.ParentWorkbook);
					num2 = 3;
					continue;
				}
				case 10:
					goto IL_0225;
				case 11:
					return;
				case 12:
				{
					float num5;
					if ((double)num5 != A_1.DefaultColumnWidth)
					{
						num2 = 4;
						continue;
					}
					goto IL_02AA;
				}
				case 13:
				{
					spr\u216E[] array;
					if (num3 > array.Length - 1)
					{
						num2 = 11;
						continue;
					}
					spr\u216E spr_u216E = array[num3];
					num2 = 6;
					continue;
				}
				case 14:
				{
					int num4;
					A_0.WriteAttributeString(RecordTableEnumerator.b("䨸䠺", num), RecordTableEnumerator.b("樸䬺尼儾", num), null, num4.ToString());
					num2 = 7;
					continue;
				}
				case 15:
					goto IL_0197;
				case 16:
				{
					spr\u216E spr_u216E;
					int num6 = (int)(spr_u216E.ᜈ() + 1);
					num2 = 8;
					continue;
				}
				case 17:
					goto IL_0225;
				case 18:
					goto IL_02AA;
				}
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				goto IL_01A9;
				IL_0197:
				num3++;
				num2 = 17;
				continue;
				IL_01A9:
				num2 = 0;
				continue;
				IL_01C9:
				A_0.WriteAttributeString(RecordTableEnumerator.b("䨸䠺", num), RecordTableEnumerator.b("砸为䤼倾\u0740⩂ㅄ၆⁈⽊㥌❎", num), null, RecordTableEnumerator.b("स", num));
				num2 = 12;
				continue;
				IL_0225:
				num2 = 13;
				continue;
				IL_02AA:
				A_0.WriteEndElement();
				num2 = 15;
			}
			IL_0084:
			throw new ArgumentNullException(RecordTableEnumerator.b("丸䤺吼䬾⑀ㅂ", num));
			IL_01C7:
			throw new ArgumentNullException(RecordTableEnumerator.b("丸吺似吾ቀ⭂⁄≆㵈", num));
		}
		}
	}

	// Token: 0x0600549C RID: 21660 RVA: 0x0034EAB4 File Offset: 0x0034DAB4
	private void ᜄ(XmlWriter A_0, XlsWorksheet A_1)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			for (;;)
			{
				sprᱧ sprᱧ;
				int num3;
				int num4;
				XlsCellRecordCollection cellRecords;
				switch (num2)
				{
				case 0:
					goto IL_01ED;
				case 2:
					goto IL_0183;
				case 3:
					if (sprᱧ != null)
					{
						num2 = 16;
						continue;
					}
					goto IL_024D;
				case 4:
					if (num3 + 1 != num4)
					{
						num2 = 10;
						continue;
					}
					goto IL_01B5;
				case 5:
					goto IL_01B3;
				case 6:
					goto IL_01B5;
				case 7:
					return;
				case 8:
					if (cellRecords.ContainsRow(num4 - 1))
					{
						num2 = 15;
						continue;
					}
					goto IL_0183;
				case 9:
					goto IL_024D;
				case 10:
					if (true)
					{
					}
					A_0.WriteAttributeString(RecordTableEnumerator.b("䠺丼", num), RecordTableEnumerator.b("爺匼嬾⑀㭂", num), null, num4.ToString());
					num2 = 6;
					continue;
				case 11:
					goto IL_007C;
				case 12:
				{
					if (A_1 == null)
					{
						num2 = 5;
						continue;
					}
					cellRecords = A_1.CellRecords;
					num3 = 0;
					num4 = A_1.FirstRow;
					int lastRow = A_1.LastRow;
					num2 = 0;
					continue;
				}
				case 13:
				{
					int lastRow;
					if (num4 > lastRow)
					{
						num2 = 7;
						continue;
					}
					num2 = 8;
					continue;
				}
				case 14:
					goto IL_01ED;
				case 15:
					A_0.WriteStartElement(RecordTableEnumerator.b("椺刼䠾", num));
					num2 = 4;
					continue;
				case 16:
					A_0.WriteAttributeString(RecordTableEnumerator.b("䠺丼", num), RecordTableEnumerator.b("猺堼嘾♀⭂ㅄ", num), null, XmlConvert.ToString((double)sprᱧ.\u1718() / 20.0));
					A_0.WriteAttributeString(RecordTableEnumerator.b("䠺丼", num), RecordTableEnumerator.b("稺䠼䬾⹀Ղⱄ㍆ň⹊\u244c⡎㥐❒", num), null, RecordTableEnumerator.b("\u0b3a", num));
					this.ᜀ(A_0, sprᱧ, sprᱧ.\u171E(), A_1.ParentWorkbook);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01CC;
					default:
						if (false)
						{
						}
						num2 = 9;
						continue;
					}
					break;
				}
				if (A_0 == null)
				{
					num2 = 11;
					continue;
				}
				num2 = 12;
				continue;
				IL_0183:
				num4++;
				num2 = 14;
				continue;
				IL_01CC:
				num2 = 3;
				continue;
				IL_01B5:
				num3 = num4;
				sprᱧ = cellRecords.Table.ᜄ().ᜁ(num4 - 1);
				goto IL_01CC;
				IL_01ED:
				num2 = 13;
				continue;
				IL_024D:
				this.ᜀ(A_0, A_1, num4);
				A_0.WriteEndElement();
				num2 = 2;
			}
			IL_007C:
			throw new ArgumentNullException(RecordTableEnumerator.b("䰺似嘾㕀♂㝄", num));
			IL_01B3:
			throw new ArgumentNullException(RecordTableEnumerator.b("䠺唼娾⑀㝂", num));
		}
		}
	}

	// Token: 0x0600549D RID: 21661 RVA: 0x0034ED9C File Offset: 0x0034DD9C
	private void ᜀ(XmlWriter A_0, spr\u2502 A_1, int A_2, XlsWorkbook A_3)
	{
		int num = 0;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0061;
			case 1:
				goto IL_005C;
			case 2:
				goto IL_00AF;
			case 3:
			{
				int num3;
				if (num3 != 0)
				{
					num2 = 10;
					continue;
				}
				goto IL_0061;
			}
			case 4:
				num2 = 3;
				continue;
			case 6:
				return;
			case 7:
			{
				int num3;
				if (num3 != A_3.DefaultXFIndex)
				{
					num2 = 4;
					continue;
				}
				goto IL_0061;
			}
			case 8:
				goto IL_0151;
			case 9:
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00AF;
				default:
				{
					if (false)
					{
					}
					int num3 = (int)A_1.ᜃ();
					num2 = 7;
					continue;
				}
				}
				break;
			case 10:
				A_0.WriteAttributeString(RecordTableEnumerator.b("䔵䬷", num), RecordTableEnumerator.b("攵䰷䌹倻嬽\u093fف", num), null, RecordTableEnumerator.b("䔵", num) + A_1.ᜃ().ToString());
				num2 = 0;
				continue;
			case 11:
				num2 = 12;
				continue;
			case 12:
				if (true)
				{
				}
				if (A_1.ᜁ())
				{
					num2 = 8;
					continue;
				}
				return;
			case 13:
				if (!A_1.ᜂ())
				{
					num2 = 11;
					continue;
				}
				goto IL_0151;
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			num2 = 9;
			continue;
			IL_0061:
			num2 = 13;
			continue;
			IL_0151:
			A_0.WriteAttributeString(RecordTableEnumerator.b("䔵䬷", num), RecordTableEnumerator.b("縵儷帹堻嬽⸿", num), null, RecordTableEnumerator.b("\u0735", num));
			num2 = 6;
		}
		IL_005C:
		throw new ArgumentNullException(RecordTableEnumerator.b("䄵䨷匹䠻嬽㈿", num));
		IL_00AF:
		throw new ArgumentNullException(RecordTableEnumerator.b("䐵崷夹医䰽\u243f", num));
	}

	// Token: 0x0600549E RID: 21662 RVA: 0x0034EF98 File Offset: 0x0034DF98
	private void ᜀ(XmlWriter A_0, spr\u25A6.ᜀ A_1)
	{
		int num = 17;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				goto IL_00A1;
			case 1:
				goto IL_005A;
			case 3:
				goto IL_008B;
			}
			IL_0029:
			if (A_0 != null)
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
			goto IL_0029;
		}
		IL_005A:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("う㭈≊㥌⩎⍐", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕆ⱈⱊ\u244c⁎㽐", num));
		IL_00A1:
		int num3 = A_1.ᜇ() - A_1.ᜂ();
		int num4 = A_1.ᜃ() - A_1.ᜅ();
		A_0.WriteAttributeString(RecordTableEnumerator.b("㑆㩈", num), RecordTableEnumerator.b("\u0a46ⱈ㥊⩌⩎ᕐ㱒≔㥖", num), null, num3.ToString());
		A_0.WriteAttributeString(RecordTableEnumerator.b("㑆㩈", num), RecordTableEnumerator.b("\u0a46ⱈ㥊⩌⩎ၐげ❔㡖⩘⡚", num), null, num4.ToString());
	}

	// Token: 0x0600549F RID: 21663 RVA: 0x0034F0B8 File Offset: 0x0034E0B8
	private void ᜀ(XmlWriter A_0, IComment A_1, XlsFontsCollection A_2, IFont A_3)
	{
		int num = 4;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0266;
				default:
					goto IL_0079;
				}
				break;
			case 1:
				A_0.WriteAttributeString(RecordTableEnumerator.b("䤹伻", num), RecordTableEnumerator.b("椹吻儽㜿\u0341⡃ㅅ⥇㍉㽋", num), null, RecordTableEnumerator.b("ହ", num));
				num2 = 5;
				continue;
			case 3:
			{
				string author;
				if (author.Length != 0)
				{
					num2 = 13;
					continue;
				}
				goto IL_0096;
			}
			case 4:
			{
				string text;
				if (text.Length != 0)
				{
					num2 = 8;
					continue;
				}
				goto IL_0294;
			}
			case 5:
				goto IL_0131;
			case 6:
				goto IL_012C;
			case 7:
				goto IL_0292;
			case 8:
			{
				spr\u223A spr_u223A = ((RichTextString)A_1.RichText).TextObject;
				string text;
				this.ᜀ(A_0, spr_u223A, text, A_2, A_3);
				num2 = 10;
				continue;
			}
			case 9:
			{
				if (A_2 == null)
				{
					num2 = 7;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("䤹伻", num), RecordTableEnumerator.b("礹医匽ⴿ❁⩃㉅", num), null);
				string author = A_1.Author;
				string text = A_1.Text;
				num2 = 3;
				continue;
			}
			case 10:
				goto IL_0218;
			case 11:
				goto IL_0096;
			case 12:
				if (A_1 == null)
				{
					num2 = 6;
					continue;
				}
				num2 = 9;
				continue;
			case 13:
			{
				string author;
				A_0.WriteAttributeString(RecordTableEnumerator.b("䤹伻", num), RecordTableEnumerator.b("笹䤻䨽⠿ⵁ㙃", num), null, author);
				goto IL_0266;
			}
			case 14:
				if (A_1.IsVisible)
				{
					num2 = 1;
					continue;
				}
				goto IL_0131;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			num2 = 12;
			continue;
			IL_0096:
			num2 = 14;
			continue;
			IL_0131:
			A_0.WriteStartElement(RecordTableEnumerator.b("䤹伻", num), RecordTableEnumerator.b("縹崻䨽ℿ", num), null);
			A_0.WriteAttributeString(RecordTableEnumerator.b("䈹儻刽⸿ㅁ", num), null, null, RecordTableEnumerator.b("刹䠻䨽〿硁歃楅㽇㵉㭋恍❏慑穓㥕⩗㵙獛\u0a5d㉟䵡㙣⍥⭧䝩ѫ\u1a6dᵯṱ䁳䙵", num));
			num2 = 4;
			continue;
			IL_0266:
			num2 = 11;
		}
		IL_0079:
		if (true)
		{
		}
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䴹主圽㐿❁㙃", num));
		IL_012C:
		throw new ArgumentNullException(RecordTableEnumerator.b("夹医匽ⴿ❁⩃㉅", num));
		IL_0218:
		goto IL_0294;
		IL_0292:
		throw new ArgumentNullException(RecordTableEnumerator.b("尹医倽㐿ㅁ", num));
		IL_0294:
		A_0.WriteEndElement();
		A_0.WriteEndElement();
	}

	// Token: 0x060054A0 RID: 21664 RVA: 0x0034F368 File Offset: 0x0034E368
	private void ᜀ(XmlWriter A_0, spr\u223A A_1, string A_2, XlsFontsCollection A_3, IFont A_4)
	{
		int num = 12;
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
				int num5;
				SortedList<int, int> sortedList;
				int num7;
				IFont font;
				switch (num2)
				{
				case 1:
					if (num3 != 0)
					{
						num2 = 15;
						continue;
					}
					goto IL_0091;
				case 2:
					return;
				case 3:
					goto IL_0124;
				case 4:
					goto IL_021D;
				case 5:
					goto IL_021D;
				case 6:
					if (count - num4 != 1)
					{
						num2 = 16;
						continue;
					}
					num2 = 9;
					continue;
				case 7:
					goto IL_008C;
				case 8:
					goto IL_0115;
				case 9:
				{
					int length;
					num5 = length;
					goto IL_0175;
				}
				case 10:
				{
					if (A_2.Length == 0)
					{
						num2 = 18;
						continue;
					}
					sortedList = A_1.ᜇ();
					IList<int> values = sortedList.Values;
					IList<int> keys = sortedList.Keys;
					num3 = keys[0];
					bool flag = sortedList.Count > 0;
					num2 = 19;
					continue;
				}
				case 11:
				{
					if (num4 >= count)
					{
						num2 = 2;
						continue;
					}
					IList<int> values;
					int num6 = values[num4];
					IList<int> keys;
					num7 = keys[num4];
					font = A_3[num6];
					num2 = 6;
					continue;
				}
				case 12:
					if (A_3 == null)
					{
						num2 = 13;
						continue;
					}
					num2 = 10;
					continue;
				case 13:
					goto IL_00F4;
				case 14:
					goto IL_0091;
				case 15:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0115;
					default:
						if (false)
						{
						}
						this.ᜀ(A_0, A_4, A_2.Substring(0, num3));
						num2 = 14;
						continue;
					}
					break;
				case 16:
					if (true)
					{
					}
					num2 = 20;
					continue;
				case 17:
					return;
				case 18:
					goto IL_0270;
				case 19:
				{
					bool flag;
					if (!flag)
					{
						num2 = 17;
						continue;
					}
					int length = A_2.Length;
					num2 = 1;
					continue;
				}
				case 20:
				{
					IList<int> keys;
					num5 = keys[num4 + 1];
					goto IL_0175;
				}
				}
				if (A_0 == null)
				{
					num2 = 7;
					continue;
				}
				num2 = 8;
				continue;
				IL_0091:
				num4 = 0;
				count = sortedList.Count;
				num2 = 5;
				continue;
				IL_0115:
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 12;
				continue;
				IL_0175:
				num7 = num5;
				this.ᜀ(A_0, font, A_2.Substring(num3, num7 - num3));
				num3 = num7;
				num4++;
				num2 = 4;
				continue;
				IL_021D:
				num2 = 11;
			}
			IL_008C:
			throw new ArgumentNullException(RecordTableEnumerator.b("㕁㙃⽅㱇⽉㹋", num));
			IL_00F4:
			throw new ArgumentNullException(RecordTableEnumerator.b("с⭃⡅㱇㥉", num));
			IL_0124:
			throw new ArgumentNullException(RecordTableEnumerator.b("ぁぃ⁅", num));
			IL_0270:
			throw new ArgumentNullException(RecordTableEnumerator.b("㙁⅃㹅㱇", num));
		}
		}
	}

	// Token: 0x060054A1 RID: 21665 RVA: 0x0034F664 File Offset: 0x0034E664
	private void ᜀ(XmlWriter A_0, IFont A_1, string A_2)
	{
		int num = 2;
		if (true)
		{
		}
		int num2 = 19;
		StringBuilder stringBuilder;
		StringBuilder stringBuilder2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_01E7;
			case 1:
				this.ᜁ(RecordTableEnumerator.b("з椹䤻尽縿", num), RecordTableEnumerator.b("зᔹ漻䬽∿籁", num), stringBuilder, stringBuilder2);
				num2 = 20;
				continue;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01E7;
				default:
					if (false)
					{
					}
					this.ᜁ(RecordTableEnumerator.b("з猹Ȼ", num), RecordTableEnumerator.b("зᔹ画=", num), stringBuilder, stringBuilder2);
					num2 = 9;
					continue;
				}
				break;
			case 3:
				this.ᜁ(RecordTableEnumerator.b("з砹Ȼ", num), RecordTableEnumerator.b("зᔹ縻=", num), stringBuilder, stringBuilder2);
				num2 = 0;
				continue;
			case 4:
				goto IL_0083;
			case 5:
				if (A_1.IsSubscript)
				{
					num2 = 1;
					continue;
				}
				goto IL_02CF;
			case 6:
				return;
			case 7:
				if (A_1.IsItalic)
				{
					num2 = 2;
					continue;
				}
				goto IL_015D;
			case 8:
				goto IL_015B;
			case 9:
				goto IL_015D;
			case 10:
				this.ᜁ(RecordTableEnumerator.b("з椹Ȼ", num), RecordTableEnumerator.b("зᔹ漻=", num), stringBuilder, stringBuilder2);
				num2 = 16;
				continue;
			case 11:
				if (A_1.Underline == FontUnderlineType.Single)
				{
					num2 = 17;
					continue;
				}
				goto IL_0232;
			case 12:
				if (A_2.Length == 0)
				{
					num2 = 6;
					continue;
				}
				stringBuilder = this.ᜁ();
				stringBuilder2 = this.ᜀ();
				num2 = 15;
				continue;
			case 13:
				goto IL_0232;
			case 14:
				if (A_1 == null)
				{
					num2 = 8;
					continue;
				}
				num2 = 12;
				continue;
			case 15:
				if (A_1.IsBold)
				{
					num2 = 3;
					continue;
				}
				goto IL_028D;
			case 16:
				goto IL_020C;
			case 17:
				this.ᜁ(RecordTableEnumerator.b("з漹Ȼ", num), RecordTableEnumerator.b("зᔹ椻=", num), stringBuilder, stringBuilder2);
				num2 = 13;
				continue;
			case 18:
				if (A_1.IsStrikethrough)
				{
					num2 = 10;
					continue;
				}
				goto IL_020C;
			case 20:
				goto IL_01B3;
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			num2 = 14;
			continue;
			IL_015D:
			num2 = 11;
			continue;
			IL_020C:
			num2 = 5;
			continue;
			IL_0232:
			num2 = 18;
			continue;
			IL_028D:
			num2 = 7;
			continue;
			IL_01E7:
			goto IL_028D;
		}
		IL_0083:
		throw new ArgumentNullException();
		IL_015B:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨷丹娻洽㐿ぁⵃ⡅⽇", num));
		IL_01B3:
		IL_02CF:
		stringBuilder.Append(RecordTableEnumerator.b("з簹医倽㐿", num));
		stringBuilder2.Insert(0, RecordTableEnumerator.b("зᔹ稻儽⸿㙁穃", num));
		this.ᜀ(RecordTableEnumerator.b("䀷9缻儽ⰿⵁ㙃", num), this.ᜀ(A_1.Color), stringBuilder, stringBuilder2);
		this.ᜀ(RecordTableEnumerator.b("䀷9稻弽⌿❁", num), A_1.FontName, stringBuilder, stringBuilder2);
		this.ᜀ(RecordTableEnumerator.b("䀷9漻圽㨿❁", num), A_1.Size.ToString(), stringBuilder, stringBuilder2);
		stringBuilder.Append('>');
		A_0.WriteRaw(stringBuilder.ToString());
		A_2 = A_2.Replace(RecordTableEnumerator.b("ḷ", num), RecordTableEnumerator.b("ḷ嬹儻丽笿", num));
		A_2 = A_2.Replace(RecordTableEnumerator.b("㈷", num), RecordTableEnumerator.b("ḷ\u1939\u0d3b\u0e3d笿", num));
		A_0.WriteRaw(A_2);
		A_0.WriteRaw(stringBuilder2.ToString());
	}

	// Token: 0x060054A2 RID: 21666 RVA: 0x0034FA40 File Offset: 0x0034EA40
	private void ᜀ(XmlWriter A_0, XlsDataValidationTable A_1)
	{
		int num = 2;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				return;
			case 2:
				goto IL_008B;
			case 3:
				goto IL_0058;
			}
			if (A_0 == null)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_008B;
				default:
					if (false)
					{
					}
					num2 = 3;
					break;
				}
			}
			else
			{
				num2 = 1;
			}
		}
		IL_0058:
		throw new ArgumentNullException(RecordTableEnumerator.b("伷䠹唻䨽┿ぁ", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("尷䰹栻弽∿⹁⅃", num));
	}

	// Token: 0x060054A3 RID: 21667 RVA: 0x0034FAF0 File Offset: 0x0034EAF0
	private void ᜀ(XmlWriter A_0, IDataValidation A_1)
	{
		int num = 1;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0050;
			case 2:
				goto IL_0083;
			case 3:
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				return;
			}
			if (A_0 == null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0083;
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
				num2 = 3;
			}
		}
		IL_0050:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䀶䬸刺䤼娾㍀", num));
		IL_0083:
		throw new ArgumentNullException(RecordTableEnumerator.b("匶伸", num));
	}

	// Token: 0x060054A4 RID: 21668 RVA: 0x0034FBA0 File Offset: 0x0034EBA0
	private void ᜀ(XmlWriter A_0, XlsWorksheetConditionalFormats A_1)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					return;
				case 2:
				{
					int num3;
					int count;
					if (num3 >= count)
					{
						num2 = 1;
						continue;
					}
					XlsConditionalFormats xlsConditionalFormats = A_1[num3];
					A_0.WriteStartElement(RecordTableEnumerator.b("䀷", num), RecordTableEnumerator.b("笷唹刻娽⤿㙁ⵃ⥅♇⭉⁋ࡍ㽏⁑㥓㝕ⱗ⹙㕛そݟ", num), null);
					A_0.WriteStartElement(RecordTableEnumerator.b("䀷", num), RecordTableEnumerator.b("樷嬹刻夽┿", num), null);
					A_0.WriteString(xlsConditionalFormats.AddressR1C1);
					A_0.WriteEndElement();
					IConditionalFormats conditionalFormats = xlsConditionalFormats;
					this.ᜀ(A_0, conditionalFormats);
					A_0.WriteEndElement();
					num3++;
					num2 = 4;
					continue;
				}
				case 3:
					goto IL_0119;
				case 4:
					goto IL_0119;
				case 5:
					goto IL_006A;
				case 6:
				{
					if (A_1 == null)
					{
						num2 = 7;
						continue;
					}
					int num3 = 0;
					int count = A_1.Count;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0119;
					default:
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				}
				case 7:
					goto IL_0155;
				}
				if (true)
				{
				}
				if (A_0 == null)
				{
					num2 = 5;
					continue;
				}
				num2 = 6;
				continue;
				IL_0119:
				num2 = 2;
			}
			IL_006A:
			throw new ArgumentNullException(RecordTableEnumerator.b("伷䠹唻䨽┿ぁ", num));
			IL_0155:
			throw new ArgumentNullException(RecordTableEnumerator.b("嬷唹刻娽⤿㙁ⵃ⥅♇㥉", num));
		}
		}
	}

	// Token: 0x060054A5 RID: 21669 RVA: 0x0034FD38 File Offset: 0x0034ED38
	private void ᜀ(XmlWriter A_0, IConditionalFormats A_1)
	{
		int num = 3;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				int num3;
				int count;
				if (num3 >= count)
				{
					if (true)
					{
					}
					num2 = 2;
					continue;
				}
				IConditionalFormat conditionalFormat = A_1[num3];
				this.ᜀ(A_0, conditionalFormat);
				num3++;
				num2 = 3;
				continue;
			}
			case 2:
				return;
			case 3:
				goto IL_0096;
			case 4:
				goto IL_004E;
			case 5:
				if (A_1 == null)
				{
					num2 = 7;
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
					int num3 = 0;
					int count = A_1.Count;
					break;
				}
				}
				num2 = 6;
				continue;
			case 6:
				goto IL_0096;
			case 7:
				goto IL_00D3;
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			num2 = 5;
			continue;
			IL_0096:
			num2 = 0;
		}
		IL_004E:
		throw new ArgumentNullException(RecordTableEnumerator.b("丸䤺吼䬾⑀ㅂ", num));
		IL_00D3:
		throw new ArgumentNullException(RecordTableEnumerator.b("弸吺似刾\u2040㝂", num));
	}

	// Token: 0x060054A6 RID: 21670 RVA: 0x0034FE4C File Offset: 0x0034EE4C
	private void ᜀ(XmlWriter A_0, IConditionalFormat A_1)
	{
		int num = 3;
		int num2 = 8;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				string secondFormulaR1C;
				if (secondFormulaR1C != null)
				{
					num2 = 11;
					continue;
				}
				goto IL_028F;
			}
			case 1:
			{
				string secondFormulaR1C;
				if (secondFormulaR1C.Length > 0)
				{
					num2 = 12;
					continue;
				}
				goto IL_028F;
			}
			case 2:
				if (A_1.FormatType == ConditionalFormatType.CellValue)
				{
					num2 = 15;
					continue;
				}
				goto IL_00AA;
			case 3:
				goto IL_00A8;
			case 4:
			{
				A_0.WriteStartElement(RecordTableEnumerator.b("䄸", num), RecordTableEnumerator.b("漸娺儼䨾⑀牂", num), null);
				string firstFormulaR1C;
				A_0.WriteString(firstFormulaR1C);
				A_0.WriteEndElement();
				num2 = 3;
				continue;
			}
			case 5:
				goto IL_0182;
			case 6:
				goto IL_00AA;
			case 7:
				num2 = 9;
				continue;
			case 9:
			{
				string firstFormulaR1C;
				if (firstFormulaR1C.Length > 0)
				{
					num2 = 4;
					continue;
				}
				goto IL_0121;
			}
			case 10:
				goto IL_0068;
			case 11:
				num2 = 1;
				continue;
			case 12:
			{
				if (true)
				{
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("䄸", num), RecordTableEnumerator.b("漸娺儼䨾⑀煂", num), null);
				string secondFormulaR1C;
				A_0.WriteString(secondFormulaR1C);
				A_0.WriteEndElement();
				num2 = 5;
				continue;
			}
			case 13:
			{
				string firstFormulaR1C;
				if (firstFormulaR1C != null)
				{
					num2 = 7;
					continue;
				}
				goto IL_0121;
			}
			case 14:
			{
				if (A_1 == null)
				{
					num2 = 16;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("䄸", num), RecordTableEnumerator.b("稸吺匼嬾⡀㝂ⱄ⡆❈", num), null);
				string firstFormulaR1C = A_1.FirstFormulaR1C1;
				string secondFormulaR1C = A_1.SecondFormulaR1C1;
				num2 = 2;
				continue;
			}
			case 15:
				A_0.WriteStartElement(RecordTableEnumerator.b("䄸", num), RecordTableEnumerator.b("核为尼匾⡀╂ⱄ≆㭈", num), null);
				A_0.WriteString(A_1.Operator.ToString());
				A_0.WriteEndElement();
				num2 = 6;
				continue;
			case 16:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A8;
				}
				goto Block_6;
			}
			if (A_0 == null)
			{
				num2 = 10;
				continue;
			}
			num2 = 14;
			continue;
			IL_00AA:
			num2 = 13;
			continue;
			IL_0121:
			num2 = 0;
			continue;
			IL_00A8:
			goto IL_0121;
		}
		IL_0068:
		throw new ArgumentNullException(RecordTableEnumerator.b("丸䤺吼䬾⑀ㅂ", num));
		IL_0182:
		goto IL_028F;
		Block_6:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("娸吺匼嬾⡀㝂ⱄ⡆❈", num));
		IL_028F:
		A_0.WriteStartElement(RecordTableEnumerator.b("䄸", num), RecordTableEnumerator.b("缸吺似刾\u2040㝂", num), null);
		A_0.WriteAttributeString(RecordTableEnumerator.b("䄸", num), RecordTableEnumerator.b("樸伺䐼匾⑀", num), null, this.ᜀ(A_1));
		A_0.WriteEndElement();
		A_0.WriteEndElement();
	}

	// Token: 0x060054A7 RID: 21671 RVA: 0x00350144 File Offset: 0x0034F144
	private void ᜃ(XmlWriter A_0, XlsWorksheet A_1)
	{
		int num = 6;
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
					goto IL_0397;
				case 1:
					try
					{
						num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
							{
								XlsHPageBreak xlsHPageBreak;
								if (xlsHPageBreak.EndColumn > 1)
								{
									num2 = 10;
									continue;
								}
								goto IL_02E7;
							}
							case 1:
							{
								XlsHPageBreak xlsHPageBreak;
								if (xlsHPageBreak.StartColumn > 1)
								{
									num2 = 7;
									continue;
								}
								goto IL_0202;
							}
							case 3:
							{
								IEnumerator enumerator;
								if (!enumerator.MoveNext())
								{
									num2 = 14;
									continue;
								}
								XlsHPageBreak xlsHPageBreak = (XlsHPageBreak)enumerator.Current;
								A_0.WriteStartElement(RecordTableEnumerator.b("渻儽㜿A㙃⍅⥇ⅉ", num), RecordTableEnumerator.b("䤻䰽⸿硁㝃╅⁇⽉⅋⽍⍏网㥓㽕㭗⡙㍛ⵝཟѡ\u1063䭥୧թū呭Ὧᑱታή᭷ό䙻᭽\uf87f\ue181\ue183\uea85", num));
								string text = xlsHPageBreak.Row.ToString();
								A_0.WriteElementString(RecordTableEnumerator.b("渻儽㜿", num), RecordTableEnumerator.b("䤻䰽⸿硁㝃╅⁇⽉⅋⽍⍏网㥓㽕㭗⡙㍛ⵝཟѡ\u1063䭥୧թū呭Ὧᑱታή᭷ό䙻᭽\uf87f\ue181\ue183\uea85", num), text);
								num2 = 1;
								continue;
							}
							case 4:
							{
								XlsHPageBreak xlsHPageBreak;
								if (xlsHPageBreak.EndColumn <= 256)
								{
									num2 = 5;
									continue;
								}
								goto IL_02E7;
							}
							case 5:
							{
								XlsHPageBreak xlsHPageBreak;
								string text2 = Convert.ToString(xlsHPageBreak.EndColumn - 1);
								A_0.WriteElementString(RecordTableEnumerator.b("缻儽ⰿ\u0741⩃≅", num), RecordTableEnumerator.b("䤻䰽⸿硁㝃╅⁇⽉⅋⽍⍏网㥓㽕㭗⡙㍛ⵝཟѡ\u1063䭥୧թū呭Ὧᑱታή᭷ό䙻᭽\uf87f\ue181\ue183\uea85", num), text2);
								num2 = 9;
								continue;
							}
							case 6:
							{
								XlsHPageBreak xlsHPageBreak;
								string text3 = Convert.ToString(xlsHPageBreak.StartColumn - 1);
								A_0.WriteElementString(RecordTableEnumerator.b("缻儽ⰿᅁぃ❅㩇㹉", num), RecordTableEnumerator.b("䤻䰽⸿硁㝃╅⁇⽉⅋⽍⍏网㥓㽕㭗⡙㍛ⵝཟѡ\u1063䭥୧թū呭Ὧᑱታή᭷ό䙻᭽\uf87f\ue181\ue183\uea85", num), text3);
								num2 = 12;
								continue;
							}
							case 7:
								num2 = 13;
								continue;
							case 9:
								goto IL_02E7;
							case 10:
								num2 = 4;
								continue;
							case 11:
								goto IL_030A;
							case 12:
								goto IL_0202;
							case 13:
							{
								XlsHPageBreak xlsHPageBreak;
								if (xlsHPageBreak.StartColumn <= 256)
								{
									num2 = 6;
									continue;
								}
								goto IL_0202;
							}
							case 14:
								num2 = 11;
								continue;
							}
							IL_0155:
							num2 = 3;
							continue;
							goto IL_0155;
							IL_0202:
							num2 = 0;
							continue;
							IL_02E7:
							A_0.WriteEndElement();
							num2 = 8;
						}
						IL_030A:
						goto IL_03BF;
					}
					finally
					{
						for (;;)
						{
							for (;;)
							{
								IEnumerator enumerator;
								IDisposable disposable = enumerator as IDisposable;
								num2 = 1;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										disposable.Dispose();
										num2 = 2;
										continue;
									case 1:
										if (disposable == null)
										{
											goto IL_0373;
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
											num2 = 0;
											continue;
										}
										break;
									case 2:
										goto IL_0371;
									}
									break;
								}
							}
						}
						IL_0371:
						IL_0373:;
					}
					goto IL_0374;
					IL_03BF:
					A_0.WriteEndElement();
					num2 = 7;
					continue;
				case 2:
					if (A_1 == null)
					{
						num2 = 9;
						continue;
					}
					goto IL_0646;
				case 3:
				{
					A_0.WriteStartElement(RecordTableEnumerator.b("渻儽㜿A㙃⍅⥇ⅉ㽋", num), RecordTableEnumerator.b("䤻䰽⸿硁㝃╅⁇⽉⅋⽍⍏网㥓㽕㭗⡙㍛ⵝཟѡ\u1063䭥୧թū呭Ὧᑱታή᭷ό䙻᭽\uf87f\ue181\ue183\uea85", num));
					IEnumerator enumerator = A_1.HPageBreaks.GetEnumerator();
					num2 = 1;
					continue;
				}
				case 4:
					goto IL_0078;
				case 5:
					if (A_1.HPageBreaks.Count > 0)
					{
						num2 = 3;
						continue;
					}
					goto IL_074C;
				case 6:
					if (A_1.VPageBreaks.Count > 0)
					{
						num2 = 13;
						continue;
					}
					goto IL_0397;
				case 7:
					goto IL_03D1;
				case 8:
					num2 = 6;
					continue;
				case 9:
					goto IL_0392;
				case 10:
					if (A_1.HPageBreaks != null)
					{
						num2 = 11;
						continue;
					}
					goto IL_074C;
				case 11:
					num2 = 5;
					continue;
				case 12:
					if (A_1.VPageBreaks != null)
					{
						num2 = 8;
						continue;
					}
					goto IL_0397;
				case 13:
				{
					A_0.WriteStartElement(RecordTableEnumerator.b("缻儽ⰿA㙃⍅⥇ⅉ㽋", num), RecordTableEnumerator.b("䤻䰽⸿硁㝃╅⁇⽉⅋⽍⍏网㥓㽕㭗⡙㍛ⵝཟѡ\u1063䭥୧թū呭Ὧᑱታή᭷ό䙻᭽\uf87f\ue181\ue183\uea85", num));
					IEnumerator enumerator2 = A_1.VPageBreaks.GetEnumerator();
					num2 = 15;
					continue;
				}
				case 15:
					try
					{
						num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
							{
								XlsVPageBreak xlsVPageBreak;
								if (xlsVPageBreak.StartRow <= 65536)
								{
									num2 = 6;
									continue;
								}
								goto IL_04A5;
							}
							case 2:
							{
								IEnumerator enumerator2;
								if (!enumerator2.MoveNext())
								{
									num2 = 14;
									continue;
								}
								XlsVPageBreak xlsVPageBreak = (XlsVPageBreak)enumerator2.Current;
								A_0.WriteStartElement(RecordTableEnumerator.b("缻儽ⰿA㙃⍅⥇ⅉ", num), RecordTableEnumerator.b("䤻䰽⸿硁㝃╅⁇⽉⅋⽍⍏网㥓㽕㭗⡙㍛ⵝཟѡ\u1063䭥୧թū呭Ὧᑱታή᭷ό䙻᭽\uf87f\ue181\ue183\uea85", num));
								string text4 = Convert.ToString(xlsVPageBreak.Column - 1);
								A_0.WriteElementString(RecordTableEnumerator.b("缻儽ⰿ㝁⥃⡅", num), RecordTableEnumerator.b("䤻䰽⸿硁㝃╅⁇⽉⅋⽍⍏网㥓㽕㭗⡙㍛ⵝཟѡ\u1063䭥୧թū呭Ὧᑱታή᭷ό䙻᭽\uf87f\ue181\ue183\uea85", num), text4);
								num2 = 11;
								continue;
							}
							case 3:
								goto IL_05F8;
							case 4:
								num2 = 13;
								continue;
							case 5:
								goto IL_04A5;
							case 6:
							{
								XlsVPageBreak xlsVPageBreak;
								string text5 = Convert.ToString(xlsVPageBreak.StartRow - 1);
								A_0.WriteElementString(RecordTableEnumerator.b("渻儽㜿ᅁぃ❅㩇㹉", num), RecordTableEnumerator.b("䤻䰽⸿硁㝃╅⁇⽉⅋⽍⍏网㥓㽕㭗⡙㍛ⵝཟѡ\u1063䭥୧թū呭Ὧᑱታή᭷ό䙻᭽\uf87f\ue181\ue183\uea85", num), text5);
								num2 = 5;
								continue;
							}
							case 7:
							{
								XlsVPageBreak xlsVPageBreak;
								if (xlsVPageBreak.EndRow > 1)
								{
									num2 = 4;
									continue;
								}
								goto IL_0431;
							}
							case 9:
							{
								XlsVPageBreak xlsVPageBreak;
								string text6 = Convert.ToString(xlsVPageBreak.EndRow - 1);
								A_0.WriteElementString(RecordTableEnumerator.b("渻儽㜿\u0741⩃≅", num), RecordTableEnumerator.b("䤻䰽⸿硁㝃╅⁇⽉⅋⽍⍏网㥓㽕㭗⡙㍛ⵝཟѡ\u1063䭥୧թū呭Ὧᑱታή᭷ό䙻᭽\uf87f\ue181\ue183\uea85", num), text6);
								num2 = 10;
								continue;
							}
							case 10:
								goto IL_0431;
							case 11:
							{
								XlsVPageBreak xlsVPageBreak;
								if (xlsVPageBreak.StartRow > 1)
								{
									num2 = 12;
									continue;
								}
								goto IL_04A5;
							}
							case 12:
								num2 = 0;
								continue;
							case 13:
							{
								XlsVPageBreak xlsVPageBreak;
								if (xlsVPageBreak.EndRow <= 65536)
								{
									num2 = 9;
									continue;
								}
								goto IL_0431;
							}
							case 14:
								num2 = 3;
								continue;
							}
							goto IL_042C;
							IL_0431:
							A_0.WriteEndElement();
							num2 = 8;
							continue;
							IL_04A5:
							num2 = 7;
							continue;
							IL_05C6:
							num2 = 2;
							continue;
							IL_042C:
							goto IL_05C6;
						}
						IL_05F8:
						goto IL_00B2;
					}
					finally
					{
						for (;;)
						{
							IEnumerator enumerator2;
							IDisposable disposable2 = enumerator2 as IDisposable;
							num2 = 0;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									if (disposable2 != null)
									{
										num2 = 1;
										continue;
									}
									goto IL_0645;
								case 1:
									disposable2.Dispose();
									num2 = 2;
									continue;
								case 2:
									goto IL_0643;
								}
								break;
							}
						}
						IL_0643:
						IL_0645:;
					}
					goto IL_0646;
					IL_00B2:
					A_0.WriteEndElement();
					num2 = 0;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 4;
					continue;
				}
				IL_0374:
				num2 = 2;
				continue;
				IL_0397:
				num2 = 10;
				continue;
				IL_0646:
				A_0.WriteStartElement(RecordTableEnumerator.b("氻弽✿❁ك㑅ⵇ⭉❋㵍", num), RecordTableEnumerator.b("䤻䰽⸿硁㝃╅⁇⽉⅋⽍⍏网㥓㽕㭗⡙㍛ⵝཟѡ\u1063䭥୧թū呭Ὧᑱታή᭷ό䙻᭽\uf87f\ue181\ue183\uea85", num));
				num2 = 12;
			}
			IL_0078:
			throw new ArgumentNullException(RecordTableEnumerator.b("䬻䰽⤿㙁⅃㑅", num));
			IL_0392:
			throw new ArgumentNullException(RecordTableEnumerator.b("伻嘽┿❁ぃ", num));
			IL_03D1:
			if (true)
			{
			}
			IL_074C:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x060054A8 RID: 21672 RVA: 0x003508D8 File Offset: 0x0034F8D8
	private void ᜂ(XmlWriter A_0, XlsWorksheet A_1)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num2 = 8;
			for (;;)
			{
				int zoomScaleNormal;
				XlsPageSetup xlsPageSetup;
				int tabKnownColor;
				int zoomScalePageBreakView;
				switch (num2)
				{
				case 0:
				{
					int visibility = (int)A_1.Visibility;
					this.ᜀ(A_0, RecordTableEnumerator.b("丵", num), RecordTableEnumerator.b("怵儷䤹唻尽ⰿ❁", num), sprỉ.\u17EF[visibility]);
					num2 = 15;
					continue;
				}
				case 1:
					if (true)
					{
					}
					num2 = 21;
					continue;
				case 2:
					goto IL_02FF;
				case 3:
					if (zoomScaleNormal != 100)
					{
						num2 = 1;
						continue;
					}
					goto IL_03F8;
				case 4:
					goto IL_01F4;
				case 5:
					if (A_1 == null)
					{
						num2 = 12;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("丵", num), RecordTableEnumerator.b("愵圷䠹圻䴽⠿❁⅃㉅\u0747㩉㡋❍㽏㱑❓", num), null);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02FF;
					default:
						if (false)
						{
						}
						num2 = 28;
						continue;
					}
					break;
				case 6:
					goto IL_00BB;
				case 7:
					if (!xlsPageSetup.IsSettingsNotValid)
					{
						num2 = 23;
						continue;
					}
					goto IL_0493;
				case 9:
					goto IL_00B6;
				case 10:
					goto IL_02E7;
				case 11:
					if (A_1.ViewMode == ViewMode.Preview)
					{
						num2 = 13;
						continue;
					}
					goto IL_01F4;
				case 12:
					goto IL_037F;
				case 13:
					A_0.WriteStartElement(RecordTableEnumerator.b("攵倷唹䬻渽ℿ╁⅃х㩇⽉ⵋ╍\u0a4f㵑㭓㭕", num), RecordTableEnumerator.b("䌵䨷吹ػ䴽⌿⩁⅃⭅⥇㥉態⍍㥏ㅑ♓㥕⭗㕙㩛⩝䵟š\u0b63\u0b65剧թ੫\u086d\u196fᅱᅳ䱵ᵷɹύ᭽\uec7f", num));
					A_0.WriteEndElement();
					num2 = 4;
					continue;
				case 14:
					this.ᜀ(A_0, RecordTableEnumerator.b("丵", num), RecordTableEnumerator.b("氵圷唹儻", num), zoomScaleNormal.ToString());
					num2 = 24;
					continue;
				case 15:
					goto IL_0328;
				case 16:
					this.ᜀ(A_0, RecordTableEnumerator.b("丵", num), RecordTableEnumerator.b("戵夷堹缻儽ⰿⵁ㙃ཅ♇⹉⥋㙍", num), tabKnownColor.ToString());
					num2 = 27;
					continue;
				case 17:
					if (zoomScalePageBreakView != 0)
					{
						num2 = 20;
						continue;
					}
					goto IL_00BB;
				case 18:
					if (xlsPageSetup.IsFitToPage)
					{
						num2 = 25;
						continue;
					}
					goto IL_02EC;
				case 19:
					A_0.WriteStartElement(RecordTableEnumerator.b("爵儷䤹䰻刽ℿ㭁ᑃ❅⽇⽉\u0e4b㱍㕏㍑㽓", num), RecordTableEnumerator.b("䌵䨷吹ػ䴽⌿⩁⅃⭅⥇㥉態⍍㥏ㅑ♓㥕⭗㕙㩛⩝䵟š\u0b63\u0b65剧թ੫\u086d\u196fᅱᅳ䱵ᵷɹύ᭽\uec7f", num));
					A_0.WriteEndElement();
					num2 = 26;
					continue;
				case 20:
					this.ᜀ(A_0, RecordTableEnumerator.b("丵", num), RecordTableEnumerator.b("昵夷崹夻簽㈿❁╃ⵅቇ╉⍋⍍", num), zoomScalePageBreakView.ToString());
					num2 = 6;
					continue;
				case 21:
					if (zoomScaleNormal != 0)
					{
						num2 = 14;
						continue;
					}
					goto IL_03F8;
				case 22:
					if (A_1.DisplayPageBreaks)
					{
						num2 = 19;
						continue;
					}
					goto IL_0175;
				case 23:
					this.ᜀ(A_0, xlsPageSetup);
					num2 = 10;
					continue;
				case 24:
					goto IL_03F8;
				case 25:
					this.ᜀ(A_0, RecordTableEnumerator.b("丵", num), RecordTableEnumerator.b("瀵儷丹栻儽ဿ⍁⍃⍅", num));
					num2 = 29;
					continue;
				case 26:
					goto IL_0175;
				case 27:
					goto IL_0224;
				case 28:
					if (A_1.Visibility != WorksheetVisibility.Visible)
					{
						num2 = 0;
						continue;
					}
					goto IL_0328;
				case 29:
					goto IL_02EC;
				}
				if (A_0 == null)
				{
					num2 = 9;
					continue;
				}
				num2 = 5;
				continue;
				IL_00BB:
				this.ᜁ(A_0, xlsPageSetup);
				num2 = 22;
				continue;
				IL_0175:
				num2 = 11;
				continue;
				IL_01F4:
				this.ᜁ(A_0, A_1);
				num2 = 7;
				continue;
				IL_0224:
				zoomScaleNormal = A_1.ZoomScaleNormal;
				num2 = 3;
				continue;
				IL_02FF:
				if (tabKnownColor != -1)
				{
					num2 = 16;
					continue;
				}
				goto IL_0224;
				IL_02EC:
				tabKnownColor = (int)A_1.TabKnownColor;
				num2 = 2;
				continue;
				IL_0328:
				this.ᜀ(A_0, A_1);
				xlsPageSetup = (XlsPageSetup)A_1.PageSetup;
				num2 = 18;
				continue;
				IL_03F8:
				zoomScalePageBreakView = A_1.ZoomScalePageBreakView;
				num2 = 17;
			}
			IL_00B6:
			throw new ArgumentNullException(RecordTableEnumerator.b("䄵䨷匹䠻嬽㈿", num));
			IL_02E7:
			goto IL_0493;
			IL_037F:
			throw new ArgumentNullException(RecordTableEnumerator.b("䔵倷弹夻䨽", num));
			IL_0493:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x060054A9 RID: 21673 RVA: 0x00350D80 File Offset: 0x0034FD80
	private void ᜁ(XmlWriter A_0, IPageSetup A_1)
	{
		int num = 10;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0034;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0081;
				default:
					if (false)
					{
					}
					if (A_1 == null)
					{
						num2 = 3;
						continue;
					}
					goto IL_00A1;
				}
				break;
			case 3:
				goto IL_0081;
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
		IL_0034:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("㜿ぁⵃ㉅ⵇ㡉", num));
		IL_0081:
		throw new ArgumentNullException(RecordTableEnumerator.b("〿⍁⍃⍅ᭇ⽉㡋㭍⁏", num));
		IL_00A1:
		XlsPageSetup xlsPageSetup = (XlsPageSetup)A_1;
		A_0.WriteStartElement(RecordTableEnumerator.b("㠿", num), RecordTableEnumerator.b("ဿ⍁⍃⍅ᭇ⽉㡋㭍⁏", num), null);
		this.ᜀ(A_0, xlsPageSetup, true);
		this.ᜀ(A_0, xlsPageSetup, false);
		this.ᜁ(A_0, xlsPageSetup);
		this.ᜀ(A_0, xlsPageSetup);
		A_0.WriteEndElement();
	}

	// Token: 0x060054AA RID: 21674 RVA: 0x00350E80 File Offset: 0x0034FE80
	private void ᜀ(XmlWriter A_0, XlsPageSetup A_1, bool A_2)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num2 = 24;
			for (;;)
			{
				double num3;
				string text;
				bool flag;
				bool flag2;
				bool flag3;
				string text2;
				string text3;
				switch (num2)
				{
				case 0:
					num3 = A_1.FooterMarginInch;
					goto IL_012D;
				case 1:
					goto IL_02EF;
				case 2:
					text = A_1.FullFooterString;
					goto IL_01F1;
				case 3:
					num2 = 6;
					continue;
				case 4:
					flag = false;
					goto IL_01B1;
				case 5:
					num2 = 10;
					continue;
				case 6:
					if (flag2)
					{
						num2 = 25;
						continue;
					}
					return;
				case 7:
					if (true)
					{
					}
					text = A_1.FullHeaderString;
					goto IL_01F1;
				case 8:
					if (!A_2)
					{
						num2 = 5;
						continue;
					}
					num2 = 15;
					continue;
				case 9:
					if (!flag3)
					{
						num2 = 3;
						continue;
					}
					goto IL_031F;
				case 10:
					text2 = RecordTableEnumerator.b("眾⑀≂⅄≆㭈", num);
					goto IL_0212;
				case 11:
					if (!A_2)
					{
						num2 = 14;
						continue;
					}
					num2 = 0;
					continue;
				case 12:
					if (text3 != null)
					{
						num2 = 20;
						continue;
					}
					num2 = 4;
					continue;
				case 13:
					if (A_1 == null)
					{
						num2 = 1;
						continue;
					}
					num2 = 11;
					continue;
				case 14:
					num2 = 23;
					continue;
				case 15:
					text2 = RecordTableEnumerator.b("社⹀ⱂㅄ≆㭈", num);
					goto IL_0212;
				case 16:
					flag = text3.Length > 0;
					goto IL_01B1;
				case 17:
					num2 = 7;
					continue;
				case 18:
					goto IL_02F1;
				case 19:
					if (!A_2)
					{
						num2 = 17;
						continue;
					}
					num2 = 2;
					continue;
				case 20:
					num2 = 16;
					continue;
				case 21:
					goto IL_00AB;
				case 22:
					if (flag2)
					{
						num2 = 26;
						continue;
					}
					goto IL_02F1;
				case 23:
					num3 = A_1.HeaderMarginInch;
					goto IL_012D;
				case 25:
					goto IL_031F;
				case 26:
					A_0.WriteAttributeString(RecordTableEnumerator.b("䜾", num), RecordTableEnumerator.b("笾\u2040㝂⑄", num), null, text3);
					num2 = 18;
					continue;
				case 27:
					return;
				}
				IL_0099:
				if (A_0 == null)
				{
					num2 = 21;
					continue;
				}
				num2 = 13;
				continue;
				IL_012D:
				double num4 = num3;
				flag3 = num4 != 0.5;
				num2 = 19;
				continue;
				IL_01F1:
				text3 = text;
				num2 = 12;
				continue;
				IL_0212:
				string text4 = text2;
				A_0.WriteStartElement(RecordTableEnumerator.b("䜾", num), text4, null);
				A_0.WriteAttributeString(RecordTableEnumerator.b("䜾", num), RecordTableEnumerator.b("爾\u2040ㅂ≄⹆❈", num), null, XmlConvert.ToString(num4));
				num2 = 22;
				continue;
				IL_02F1:
				A_0.WriteEndElement();
				num2 = 27;
				continue;
				IL_031F:
				num2 = 8;
				continue;
				IL_01B1:
				flag2 = flag;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0099;
				default:
					if (false)
					{
					}
					num2 = 9;
					break;
				}
			}
			IL_00AB:
			throw new ArgumentNullException(RecordTableEnumerator.b("䠾㍀⩂ㅄ≆㭈", num));
			IL_02EF:
			throw new ArgumentNullException(RecordTableEnumerator.b("伾\u2040⑂⁄ᑆⱈ㽊㡌㽎", num));
		}
		}
	}

	// Token: 0x060054AB RID: 21675 RVA: 0x003511EC File Offset: 0x003501EC
	private void ᜁ(XmlWriter A_0, XlsPageSetup A_1)
	{
		int num = 1;
		int num2 = 14;
		for (;;)
		{
			PageOrientationType orientation;
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0240;
				default:
					goto IL_0111;
				}
				break;
			case 1:
				if (true)
				{
				}
				if (A_1.CenterHorizontally)
				{
					num2 = 12;
					continue;
				}
				goto IL_00D8;
			case 2:
				if (orientation != PageOrientationType.Portrait)
				{
					num2 = 3;
					continue;
				}
				goto IL_0069;
			case 3:
				A_0.WriteAttributeString(RecordTableEnumerator.b("伶", num), RecordTableEnumerator.b("砶䬸刺堼儾㕀≂ㅄ⹆♈╊", num), null, orientation.ToString());
				num2 = 7;
				continue;
			case 4:
				goto IL_0098;
			case 5:
				goto IL_00D3;
			case 6:
				if (!A_1.AutoFirstPageNumber)
				{
					num2 = 9;
					continue;
				}
				goto IL_0098;
			case 7:
				goto IL_0069;
			case 8:
				goto IL_00D8;
			case 9:
				A_0.WriteAttributeString(RecordTableEnumerator.b("伶", num), RecordTableEnumerator.b("搶䴸娺似䬾ᅀ≂≄≆\u0748㹊⁌ⵎ㑐⅒", num), null, A_1.FirstPageNumber.ToString());
				num2 = 4;
				continue;
			case 10:
				goto IL_01A8;
			case 11:
				A_0.WriteAttributeString(RecordTableEnumerator.b("伶", num), RecordTableEnumerator.b("琶尸唺䤼娾㍀ᕂ⁄㕆㵈≊⹌⹎㵐", num), null, RecordTableEnumerator.b("ض", num));
				num2 = 10;
				continue;
			case 12:
				A_0.WriteAttributeString(RecordTableEnumerator.b("伶", num), RecordTableEnumerator.b("琶尸唺䤼娾㍀\u0b42⩄㕆⁈ㅊ≌ⅎ═㉒㥔", num), null, RecordTableEnumerator.b("ض", num));
				num2 = 8;
				continue;
			case 13:
				if (A_1 == null)
				{
					num2 = 5;
					continue;
				}
				goto IL_0240;
			case 15:
				if (A_1.CenterVertically)
				{
					num2 = 11;
					continue;
				}
				goto IL_0290;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			num2 = 13;
			continue;
			IL_0069:
			num2 = 1;
			continue;
			IL_0098:
			num2 = 2;
			continue;
			IL_00D8:
			num2 = 15;
			continue;
			IL_0240:
			orientation = A_1.Orientation;
			A_0.WriteStartElement(RecordTableEnumerator.b("伶", num), RecordTableEnumerator.b("笶堸䈺刼䨾㕀", num), null);
			num2 = 6;
		}
		IL_00D3:
		throw new ArgumentNullException(RecordTableEnumerator.b("䜶堸尺堼氾⑀㝂い㝆", num));
		IL_0111:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䀶䬸刺䤼娾㍀", num));
		IL_01A8:
		IL_0290:
		A_0.WriteEndElement();
	}

	// Token: 0x060054AC RID: 21676 RVA: 0x00351490 File Offset: 0x00350490
	private void ᜀ(XmlWriter A_0, XlsPageSetup A_1)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			for (;;)
			{
				double topMargin;
				switch (num2)
				{
				case 0:
				{
					double rightMargin;
					if (rightMargin != 0.75)
					{
						num2 = 8;
						continue;
					}
					goto IL_00C9;
				}
				case 1:
					goto IL_01C6;
				case 2:
					goto IL_0118;
				case 3:
					goto IL_0078;
				case 4:
				{
					double leftMargin;
					if (leftMargin != 0.75)
					{
						num2 = 9;
						continue;
					}
					goto IL_007D;
				}
				case 6:
				{
					if (A_1 == null)
					{
						num2 = 2;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("㵄", num), RecordTableEnumerator.b("ᕄ♆⹈⹊L⹎⍐㑒㱔㥖⩘", num), null);
					double rightMargin = A_1.RightMargin;
					double leftMargin = A_1.LeftMargin;
					topMargin = A_1.TopMargin;
					double bottomMargin = A_1.BottomMargin;
					num2 = 0;
					continue;
				}
				case 7:
					A_0.WriteAttributeString(RecordTableEnumerator.b("㵄", num), RecordTableEnumerator.b("ᅄ⡆㥈", num), null, XmlConvert.ToString(topMargin));
					num2 = 1;
					continue;
				case 8:
				{
					double rightMargin;
					A_0.WriteAttributeString(RecordTableEnumerator.b("㵄", num), RecordTableEnumerator.b("ᝄ⹆⹈⍊㥌", num), null, XmlConvert.ToString(rightMargin));
					num2 = 11;
					continue;
				}
				case 9:
				{
					if (true)
					{
					}
					double leftMargin;
					A_0.WriteAttributeString(RecordTableEnumerator.b("㵄", num), RecordTableEnumerator.b("\u0944≆⽈㽊", num), null, XmlConvert.ToString(leftMargin));
					num2 = 13;
					continue;
				}
				case 10:
				{
					double bottomMargin;
					if (bottomMargin != 1.0)
					{
						num2 = 15;
						continue;
					}
					goto IL_011D;
				}
				case 11:
					goto IL_00C9;
				case 12:
					goto IL_0129;
				case 13:
					goto IL_007D;
				case 14:
					goto IL_011D;
				case 15:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0129;
					default:
					{
						if (false)
						{
						}
						double bottomMargin;
						A_0.WriteAttributeString(RecordTableEnumerator.b("㵄", num), RecordTableEnumerator.b("\u0744⡆㵈㽊≌≎", num), null, XmlConvert.ToString(bottomMargin));
						num2 = 14;
						continue;
					}
					}
					break;
				}
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 6;
				continue;
				IL_007D:
				num2 = 10;
				continue;
				IL_00C9:
				num2 = 4;
				continue;
				IL_011D:
				num2 = 12;
				continue;
				IL_0129:
				if (topMargin == 1.0)
				{
					goto IL_02BE;
				}
				num2 = 7;
			}
			IL_0078:
			throw new ArgumentNullException(RecordTableEnumerator.b("㉄㕆⁈㽊⡌㵎", num));
			IL_0118:
			throw new ArgumentNullException(RecordTableEnumerator.b("㕄♆⹈⹊Ṍ⩎═♒╔", num));
			IL_01C6:
			IL_02BE:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x060054AD RID: 21677 RVA: 0x00351764 File Offset: 0x00350764
	private void ᜁ(XmlWriter A_0, XlsWorksheet A_1)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			for (;;)
			{
				sprṫ sprṫ;
				List<spr\u21A4> list;
				switch (num2)
				{
				case 0:
					goto IL_0131;
				case 1:
					if (sprṫ.ᜁ())
					{
						num2 = 17;
						continue;
					}
					goto IL_01FA;
				case 2:
					if (A_1.WindowTwo.ᜐ() != 0)
					{
						num2 = 22;
						continue;
					}
					goto IL_0440;
				case 3:
				{
					int num3;
					if (num3 != 0)
					{
						num2 = 15;
						continue;
					}
					goto IL_00AC;
				}
				case 4:
				{
					if (A_1 == null)
					{
						num2 = 18;
						continue;
					}
					spr\u2408 spr_u = A_1.Pane;
					list = A_1.Selections;
					num2 = 0;
					continue;
				}
				case 6:
				{
					spr\u2408 spr_u;
					if (spr_u == null)
					{
						num2 = 21;
						continue;
					}
					int num3 = spr_u.ᜄ();
					int num4 = spr_u.ᜃ();
					num2 = 2;
					continue;
				}
				case 7:
				{
					int num4;
					if (num4 != 0)
					{
						num2 = 8;
						continue;
					}
					goto IL_0148;
				}
				case 8:
				{
					int num4;
					this.ᜀ(A_0, RecordTableEnumerator.b("䌺", num), RecordTableEnumerator.b("栺䴼匾⡀㝂ፄ≆㭈㽊\u244cⱎぐ㽒", num), num4.ToString());
					spr\u2408 spr_u;
					this.ᜀ(A_0, RecordTableEnumerator.b("䌺", num), RecordTableEnumerator.b("眺堼夾㕀B⩄⭆㱈♊⍌ᵎ㡐㑒㵔⍖क़㩚㍜㩞", num), spr_u.ᜅ().ToString());
					num2 = 11;
					continue;
				}
				case 9:
					goto IL_02F9;
				case 10:
					goto IL_02F4;
				case 11:
					goto IL_0148;
				case 12:
					if (list.Count > 1)
					{
						num2 = 25;
						continue;
					}
					goto IL_02F9;
				case 13:
					goto IL_00A7;
				case 14:
					goto IL_03B0;
				case 15:
				{
					int num3;
					this.ᜀ(A_0, RecordTableEnumerator.b("䌺", num), RecordTableEnumerator.b("栺䴼匾⡀㝂\u0d44⡆㭈≊㝌⁎㽐❒㑔㭖", num), num3.ToString());
					spr\u2408 spr_u;
					this.ᜀ(A_0, RecordTableEnumerator.b("䌺", num), RecordTableEnumerator.b("漺刼伾ፀⱂ㉄Ն♈㽊㥌⁎㱐\u0352㑔㥖㱘", num), spr_u.ᜀ().ToString());
					num2 = 19;
					continue;
				}
				case 16:
					this.ᜀ(A_0, RecordTableEnumerator.b("䌺", num), RecordTableEnumerator.b("紺似倾㭀♂⭄\u0946♈ᡊ㵌⍎㡐❒", num));
					num2 = 10;
					continue;
				case 17:
					this.ᜀ(A_0, RecordTableEnumerator.b("䌺", num), RecordTableEnumerator.b("紺似娾⑀㥂⁄ᝆ⡈╊⡌㱎", num));
					num2 = 26;
					continue;
				case 18:
					goto IL_03AB;
				case 19:
					goto IL_00AC;
				case 20:
					if (sprṫ.ᜀ())
					{
						num2 = 16;
						continue;
					}
					return;
				case 21:
					return;
				case 22:
					this.ᜀ(A_0, RecordTableEnumerator.b("䌺", num), RecordTableEnumerator.b("漺刼伾ፀⱂ㉄ᅆ⁈㡊\u244cⵎ㵐㙒", num), A_1.WindowTwo.ᜐ().ToString());
					num2 = 23;
					continue;
				case 23:
					goto IL_0440;
				case 24:
					num2 = 12;
					continue;
				case 25:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0131;
					default:
					{
						if (false)
						{
						}
						spr\u2408 spr_u;
						this.ᜀ(A_0, RecordTableEnumerator.b("䌺", num), RecordTableEnumerator.b("稺帼䬾⡀㕂⁄ᝆ⡈╊⡌", num), spr_u.ᜆ().ToString());
						num2 = 9;
						continue;
					}
					}
					break;
				case 26:
					goto IL_01FA;
				}
				if (A_0 == null)
				{
					num2 = 13;
					continue;
				}
				if (true)
				{
				}
				num2 = 4;
				continue;
				IL_00AC:
				num2 = 7;
				continue;
				IL_0131:
				if (list != null)
				{
					num2 = 24;
					continue;
				}
				goto IL_03B0;
				IL_0148:
				sprṫ = A_1.WindowTwo;
				num2 = 1;
				continue;
				IL_01FA:
				num2 = 20;
				continue;
				IL_02F9:
				this.ᜀ(A_0, list);
				num2 = 14;
				continue;
				IL_03B0:
				num2 = 6;
				continue;
				IL_0440:
				num2 = 3;
			}
			IL_00A7:
			throw new ArgumentNullException(RecordTableEnumerator.b("䰺似嘾㕀♂㝄", num));
			IL_02F4:
			return;
			IL_03AB:
			throw new ArgumentNullException(RecordTableEnumerator.b("䠺唼娾⑀㝂", num));
		}
		}
	}

	// Token: 0x060054AE RID: 21678 RVA: 0x00351BD8 File Offset: 0x00350BD8
	private void ᜀ(XmlWriter A_0, List<spr\u21A4> A_1)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			int num2 = 14;
			for (;;)
			{
				spr\u21A4 spr_u21A;
				int num3;
				switch (num2)
				{
				case 0:
					goto IL_0189;
				case 1:
					goto IL_0078;
				case 2:
					goto IL_01CE;
				case 3:
					this.ᜀ(A_0, RecordTableEnumerator.b("䌺", num), RecordTableEnumerator.b("稺帼䬾⡀㕂⁄ц♈❊", num), spr_u21A.ᜁ().ToString());
					num2 = 13;
					continue;
				case 4:
					if (spr_u21A.ᜁ() != 0)
					{
						num2 = 3;
						continue;
					}
					goto IL_007D;
				case 5:
					goto IL_02C8;
				case 6:
				{
					int count;
					if (num3 >= count)
					{
						num2 = 12;
						continue;
					}
					spr_u21A = A_1[num3];
					A_0.WriteStartElement(RecordTableEnumerator.b("䌺", num), RecordTableEnumerator.b("欺尼儾⑀", num), null);
					this.ᜀ(A_0, RecordTableEnumerator.b("䌺", num), RecordTableEnumerator.b("町䠼刾⍀♂㝄", num), spr_u21A.ᜀ().ToString());
					num2 = 4;
					continue;
				}
				case 7:
					goto IL_021A;
				case 8:
					if (spr_u21A.ᜂ() == 0)
					{
						goto IL_0153;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_021A;
					default:
						if (false)
						{
						}
						num2 = 7;
						continue;
					}
					break;
				case 9:
				{
					int count;
					if (count > 4)
					{
						num2 = 5;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("䌺", num), RecordTableEnumerator.b("欺尼儾⑀あ", num), null);
					num3 = 0;
					num2 = 2;
					continue;
				}
				case 10:
					goto IL_0153;
				case 11:
				{
					if (A_1 == null)
					{
						num2 = 0;
						continue;
					}
					if (true)
					{
					}
					int count = A_1.Count;
					num2 = 9;
					continue;
				}
				case 12:
					goto IL_01ED;
				case 13:
					goto IL_007D;
				case 15:
					goto IL_01CE;
				}
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				num2 = 11;
				continue;
				IL_007D:
				num2 = 8;
				continue;
				IL_0153:
				A_0.WriteEndElement();
				num3++;
				num2 = 15;
				continue;
				IL_01CE:
				num2 = 6;
				continue;
				IL_021A:
				this.ᜀ(A_0, RecordTableEnumerator.b("䌺", num), RecordTableEnumerator.b("稺帼䬾⡀㕂⁄ᕆ♈㱊", num), spr_u21A.ᜂ().ToString());
				num2 = 10;
			}
			IL_0078:
			throw new ArgumentNullException(RecordTableEnumerator.b("䰺似嘾㕀♂㝄", num));
			IL_0189:
			throw new ArgumentNullException(RecordTableEnumerator.b("娺似䴾ቀ♂⥄≆⩈㽊\u244c⁎㽐", num));
			IL_01ED:
			A_0.WriteEndElement();
			return;
			IL_02C8:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("稺似䴾\u2040㩂敄⑆⡈╊⍌⁎═獒㙔㡖㝘⽚㱜㙞འ䍢ࡤࡦ᭨\u0e6a䵬\u1b6eᥰቲ᭴坶䵸孺\u0e7c\u1a7e\ued80\ue682\ue684\uf386\ue088\ue48a\ue38c꾎\ue390\uf692\uf694\uf896\ueb98ﾚ\uee9c", num));
		}
		}
	}

	// Token: 0x060054AF RID: 21679 RVA: 0x00351EB8 File Offset: 0x00350EB8
	private void ᜀ(XmlWriter A_0, IPageSetup A_1)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			int num2 = 26;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_1.BlackAndWhite)
					{
						num2 = 28;
						continue;
					}
					goto IL_0212;
				case 1:
					if (A_1.PrintComments != PrintCommentType.NoComments)
					{
						num2 = 9;
						continue;
					}
					goto IL_02F2;
				case 2:
					goto IL_02C9;
				case 3:
					this.ᜀ(A_0, RecordTableEnumerator.b("䔼", num), RecordTableEnumerator.b("甼倾㍀⩂㽄⡆❈㽊ⱌ⍎\u0350㙒♔㡖㕘⹚⥜㙞\u0e60\u0d62", num), A_1.PrintQuality.ToString());
					num2 = 2;
					continue;
				case 4:
				{
					if (A_1 == null)
					{
						num2 = 39;
						continue;
					}
					int paperSize = (int)A_1.PaperSize;
					A_0.WriteStartElement(RecordTableEnumerator.b("䔼", num), RecordTableEnumerator.b("洼䴾⡀ⵂㅄ", num), null);
					num2 = 21;
					continue;
				}
				case 5:
					this.ᜀ(A_0, RecordTableEnumerator.b("䔼", num), RecordTableEnumerator.b("漼倾㙀B⩄⭆ň⹊ⱌ⭎㡐㵒㉔\u2456", num));
					num2 = 10;
					continue;
				case 6:
					num2 = 24;
					continue;
				case 7:
				{
					int paperSize;
					this.ᜀ(A_0, RecordTableEnumerator.b("䔼", num), RecordTableEnumerator.b("洼帾ㅀ♂㝄ᑆ⁈ㅊ⡌\u064e㽐㝒ご⽖", num), paperSize.ToString());
					num2 = 16;
					continue;
				}
				case 8:
					if (A_1.Zoom != 100)
					{
						num2 = 13;
						continue;
					}
					goto IL_012B;
				case 9:
				{
					int printComments = (int)A_1.PrintComments;
					this.ᜀ(A_0, RecordTableEnumerator.b("䔼", num), RecordTableEnumerator.b("縼倾ⱀ⹂⁄⥆㵈㡊Ō⹎⡐㱒\u2054⍖", num), sprỉ.\u17ED[printComments]);
					num2 = 35;
					continue;
				}
				case 10:
					goto IL_0196;
				case 11:
					goto IL_00F2;
				case 12:
					this.ᜀ(A_0, RecordTableEnumerator.b("䔼", num), RecordTableEnumerator.b("焼娾❀㝂ᅄ⡆ᭈ≊⩌❎═", num));
					num2 = 22;
					continue;
				case 13:
					this.ᜀ(A_0, RecordTableEnumerator.b("䔼", num), RecordTableEnumerator.b("渼尾\u2040⽂⁄", num), A_1.Zoom.ToString());
					num2 = 43;
					continue;
				case 14:
					if (A_1.FitToPagesTall != 1)
					{
						num2 = 37;
						continue;
					}
					goto IL_012B;
				case 15:
					this.ᜀ(A_0, RecordTableEnumerator.b("䔼", num), RecordTableEnumerator.b("礼䴾\u2040╂ㅄᙆ㱈⩊⅌♎═⩒", num));
					num2 = 41;
					continue;
				case 16:
					goto IL_0419;
				case 17:
					if (A_1.IsPrintGridlines)
					{
						num2 = 18;
						continue;
					}
					goto IL_0530;
				case 18:
					this.ᜀ(A_0, RecordTableEnumerator.b("䔼", num), RecordTableEnumerator.b("稼䴾⡀❂⥄⹆❈⹊㹌", num));
					num2 = 23;
					continue;
				case 19:
					if (A_1.Draft)
					{
						num2 = 15;
						continue;
					}
					goto IL_0483;
				case 20:
					goto IL_02D5;
				case 21:
					if (A_1.Copies != 1)
					{
						num2 = 32;
						continue;
					}
					goto IL_03A5;
				case 22:
					goto IL_0349;
				case 23:
					goto IL_0530;
				case 24:
					if (A_1.FitToPagesWide != 1)
					{
						num2 = 36;
						continue;
					}
					goto IL_04C7;
				case 25:
					if (A_1.IsFitToPage)
					{
						num2 = 6;
						continue;
					}
					num2 = 8;
					continue;
				case 27:
					if (A_1.PrintQuality <= 32767)
					{
						num2 = 3;
						continue;
					}
					goto IL_02C9;
				case 28:
					this.ᜀ(A_0, RecordTableEnumerator.b("䔼", num), RecordTableEnumerator.b("缼匾\u2040⁂⹄ن❈⽊ᩌ❎㡐❒ご", num));
					num2 = 44;
					continue;
				case 29:
					goto IL_06B9;
				case 30:
					if (A_1.Order == OrderType.OverThenDown)
					{
						num2 = 12;
						continue;
					}
					goto IL_06DF;
				case 31:
					goto IL_012B;
				case 32:
					this.ᜀ(A_0, RecordTableEnumerator.b("䔼", num), RecordTableEnumerator.b("猼䨾ⱀ⅂⁄㕆♈ⵊ\u0e4c⁎⅐㩒ご\u2456", num), A_1.Copies.ToString());
					num2 = 42;
					continue;
				case 33:
					goto IL_04C7;
				case 34:
				{
					int printErrors = (int)A_1.PrintErrors;
					this.ᜀ(A_0, RecordTableEnumerator.b("䔼", num), RecordTableEnumerator.b("洼䴾⡀ⵂㅄɆ㭈㥊≌㵎≐", num), sprỉ.\u17EE[printErrors]);
					num2 = 29;
					continue;
				}
				case 35:
					goto IL_02F2;
				case 36:
					this.ᜀ(A_0, RecordTableEnumerator.b("䔼", num), RecordTableEnumerator.b("笼嘾㕀ᑂⱄ⍆㵈⍊", num), A_1.FitToPagesWide.ToString());
					num2 = 33;
					continue;
				case 37:
					this.ᜀ(A_0, RecordTableEnumerator.b("䔼", num), RecordTableEnumerator.b("笼嘾㕀\u0b42⁄⹆⹈⍊㥌", num), A_1.FitToPagesTall.ToString());
					num2 = 31;
					continue;
				case 38:
					if (A_1.PrintErrors != PrintErrorsType.Displayed)
					{
						num2 = 34;
						continue;
					}
					goto IL_06B9;
				case 39:
					goto IL_064C;
				case 40:
					if (!A_1.IsPrintHeadings)
					{
						goto IL_0196;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02D5;
					default:
						if (false)
						{
						}
						num2 = 5;
						continue;
					}
					break;
				case 41:
					goto IL_0483;
				case 42:
					if (true)
					{
					}
					goto IL_03A5;
				case 43:
					goto IL_012B;
				case 44:
					goto IL_0212;
				}
				if (A_0 == null)
				{
					num2 = 11;
					continue;
				}
				num2 = 4;
				continue;
				IL_012B:
				num2 = 17;
				continue;
				IL_0196:
				num2 = 1;
				continue;
				IL_0212:
				num2 = 19;
				continue;
				IL_02C9:
				num2 = 20;
				continue;
				IL_02D5:
				if (A_1.PaperSize != PaperSizeType.PaperLetter)
				{
					num2 = 7;
					continue;
				}
				goto IL_0419;
				IL_02F2:
				num2 = 38;
				continue;
				IL_03A5:
				num2 = 27;
				continue;
				IL_0419:
				num2 = 25;
				continue;
				IL_0483:
				num2 = 40;
				continue;
				IL_04C7:
				num2 = 14;
				continue;
				IL_0530:
				num2 = 0;
				continue;
				IL_06B9:
				num2 = 30;
			}
			IL_00F2:
			throw new ArgumentNullException(RecordTableEnumerator.b("䨼䴾⡀㝂⁄㕆", num));
			IL_0349:
			goto IL_06DF;
			IL_064C:
			throw new ArgumentNullException(RecordTableEnumerator.b("䴼帾♀♂ᙄ≆㵈㹊㵌", num));
			IL_06DF:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x060054B0 RID: 21680 RVA: 0x003525AC File Offset: 0x003515AC
	private void ᜀ(XmlWriter A_0, XlsWorksheet A_1)
	{
		int num = 8;
		int num2 = 8;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				sprṫ sprṫ;
				if (sprṫ.\u1712())
				{
					num2 = 13;
					continue;
				}
				return;
			}
			case 1:
				this.ᜀ(A_0, RecordTableEnumerator.b("䘽", num), RecordTableEnumerator.b("稽⼿\u0c41⭃㉅\u0c47⍉㽋㹍㱏㍑ⵓṕ㵗㭙㡛㝝\u0e5fաᝣ", num));
				num2 = 5;
				continue;
			case 2:
				goto IL_017F;
			case 3:
			{
				if (A_1 == null)
				{
					num2 = 6;
					continue;
				}
				sprṫ sprṫ = A_1.WindowTwo;
				num2 = 10;
				continue;
			}
			case 4:
			{
				sprṫ sprṫ;
				if (!sprṫ.ᜏ())
				{
					num2 = 1;
					continue;
				}
				goto IL_00EA;
			}
			case 5:
				goto IL_00EA;
			case 6:
				goto IL_00E5;
			case 7:
				goto IL_0089;
			case 9:
			{
				sprṫ sprṫ;
				if (!sprṫ.\u1713())
				{
					num2 = 14;
					continue;
				}
				goto IL_0089;
			}
			case 10:
			{
				sprṫ sprṫ;
				if (sprṫ == null)
				{
					num2 = 12;
					continue;
				}
				num2 = 9;
				continue;
			}
			case 11:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0058;
				default:
					goto IL_0076;
				}
				break;
			case 12:
				return;
			case 13:
				this.ᜀ(A_0, RecordTableEnumerator.b("䘽", num), RecordTableEnumerator.b("洽┿⹁⅃╅㱇⽉⡋", num));
				num2 = 2;
				continue;
			case 14:
				this.ᜀ(A_0, RecordTableEnumerator.b("䘽", num), RecordTableEnumerator.b("稽⼿\u0c41⭃㉅\u0c47⍉㽋㹍㱏㍑ⵓᅕ⩗㍙㡛㉝य़ౡţᕥ", num));
				num2 = 7;
				continue;
			}
			goto IL_0055;
			IL_0058:
			num2 = 11;
			continue;
			IL_0055:
			if (A_0 == null)
			{
				goto IL_0058;
			}
			num2 = 3;
			continue;
			IL_0089:
			num2 = 4;
			continue;
			IL_00EA:
			num2 = 0;
		}
		IL_0076:
		if (true)
		{
		}
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䤽㈿⭁ぃ⍅㩇", num));
		IL_00E5:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴽⠿❁⅃㉅", num));
		IL_017F:;
	}

	// Token: 0x060054B1 RID: 21681 RVA: 0x003527B4 File Offset: 0x003517B4
	private void ᜀ(XmlWriter A_0, XlsWorkbook A_1)
	{
		int num = 8;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_017F;
			case 1:
			{
				int count;
				this.ᜀ(A_0, RecordTableEnumerator.b("䘽", num), RecordTableEnumerator.b("洽┿⹁⅃╅㱇⽉⡋ᵍ㡏㝑ㅓ≕⭗", num), count.ToString());
				num2 = 7;
				continue;
			}
			case 2:
				goto IL_004F;
			case 4:
			{
				int index;
				this.ᜀ(A_0, RecordTableEnumerator.b("䘽", num), RecordTableEnumerator.b("缽⌿㙁ⵃぅⵇ᥉\u244b⭍㕏♑", num), index.ToString());
				this.ᜀ(A_0, RecordTableEnumerator.b("䘽", num), RecordTableEnumerator.b("砽⤿ぁ㝃㉅ṇ⍉㽋❍㉏㹑ㅓՕし㽙㥛⩝", num), A_1.DisplayedTab.ToString());
				num2 = 0;
				continue;
			}
			case 5:
			{
				if (A_1 == null)
				{
					num2 = 9;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("䘽", num), RecordTableEnumerator.b("笽㠿⅁⅃⩅\u1f47╉㹋╍㉏㵑㭓㵕", num), null);
				int index = A_1.ActiveSheet.Index;
				int count = A_1.WorksheetGroup.Count;
				num2 = 6;
				continue;
			}
			case 6:
			{
				int index;
				if (index > 0)
				{
					num2 = 4;
					continue;
				}
				goto IL_017F;
			}
			case 7:
				goto IL_0169;
			case 8:
			{
				int count;
				if (count > 1)
				{
					num2 = 1;
					continue;
				}
				goto IL_01D5;
			}
			case 9:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_01BB;
				}
				break;
			}
			IL_0041:
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			num2 = 5;
			continue;
			goto IL_0041;
			IL_017F:
			num2 = 8;
		}
		IL_004F:
		throw new ArgumentNullException(RecordTableEnumerator.b("䤽㈿⭁ぃ⍅㩇", num));
		IL_0169:
		goto IL_01D5;
		IL_01BB:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("尽⼿ⵁ⽃", num));
		IL_01D5:
		if (true)
		{
		}
		A_0.WriteEndElement();
	}

	// Token: 0x060054B2 RID: 21682 RVA: 0x003529A4 File Offset: 0x003519A4
	private void ᜁ(XmlWriter A_0, IWorkbook A_1)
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
		throw new NotImplementedException();
	}

	// Token: 0x060054B3 RID: 21683 RVA: 0x003529E4 File Offset: 0x003519E4
	private void ᜀ(XmlWriter A_0, IWorkbook A_1)
	{
		int num = 3;
		int num2;
		List<spr\u192F> list;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_020B:
			if (A_1 == null)
			{
				num2 = 2;
			}
			else
			{
				XlsWorkbook xlsWorkbook = (XlsWorkbook)A_1;
				this.\u17F2.Clear();
				A_0.WriteStartElement(RecordTableEnumerator.b("游吺似吾⍀ⱂ⩄ⱆ", num), null);
				A_0.WriteAttributeString(RecordTableEnumerator.b("䄸嘺儼儾㉀", num), null, null, RecordTableEnumerator.b("䰸䤺匼Ծ㉀⁂ⵄ≆⑈⩊㹌扎㱐㩒㙔╖㙘⡚㉜㥞ᕠ乢٤ࡦѨ兪ɬ८ᝰ\u1a72ᙴቶ䍸ࡺർൾ\ue480\ue282\ue184\uf486\ue188\uee8a\ue88cﮎ", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("䄸嘺儼儾㉀", num), RecordTableEnumerator.b("䨸䠺", num), null, RecordTableEnumerator.b("䰸䤺匼Ծ㉀⁂ⵄ≆⑈⩊㹌扎㱐㩒㙔╖㙘⡚㉜㥞ᕠ乢٤ࡦѨ兪ɬ८ᝰ\u1a72ᙴቶ䍸ࡺർൾ\ue480\ue282\ue184\uf486\ue188\uee8a\ue88cﮎ", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("䄸嘺儼儾㉀", num), RecordTableEnumerator.b("䄸", num), null, RecordTableEnumerator.b("䰸䤺匼Ծ㉀⁂ⵄ≆⑈⩊㹌扎㱐㩒㙔╖㙘⡚㉜㥞ᕠ乢٤ࡦѨ兪ɬ८ᝰ\u1a72ᙴቶ䍸Ṻռ᱾\ue480\uef82", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("䄸嘺儼儾㉀", num), RecordTableEnumerator.b("嘸", num), null, RecordTableEnumerator.b("䰸䤺匼Ծ㉀⁂ⵄ≆⑈⩊㹌扎㱐㩒㙔╖㙘⡚㉜㥞ᕠ乢٤ࡦѨ兪ɬ८ᝰ\u1a72ᙴቶ䍸ᑺ᭼\u197e\ue880\ue082\ue084", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("䄸嘺儼儾㉀", num), RecordTableEnumerator.b("儸伺值匾", num), null, RecordTableEnumerator.b("儸伺䤼伾筀求橄う㹈㱊捌㡎扐絒㩔╖㹘瑚ड़൞习ㅢ\u2064⑦䑨\u036aᥬɮᵰ䝲䕴", num));
				list = this.ᜀ(A_1.Worksheets);
				if (true)
				{
				}
				num2 = 4;
			}
			break;
		case 1:
			goto IL_0029;
		default:
			goto IL_0029;
		}
		for (;;)
		{
			IL_0039:
			switch (num2)
			{
			case 0:
				this.ᜀ(A_0, ((XlsWorkbook)A_1).InnerExtFormats, list);
				num2 = 6;
				continue;
			case 2:
				goto IL_021C;
			case 3:
				goto IL_020B;
			case 4:
				if (A_1.Styles.Count > 0)
				{
					num2 = 0;
					continue;
				}
				goto IL_021E;
			case 5:
				goto IL_0069;
			case 6:
				goto IL_01FE;
			}
			if (A_0 == null)
			{
				num2 = 5;
			}
			else
			{
				num2 = 3;
			}
		}
		IL_0069:
		throw new ArgumentNullException(RecordTableEnumerator.b("丸䤺吼䬾⑀ㅂ", num));
		IL_01FE:
		goto IL_021E;
		IL_021C:
		throw new ArgumentNullException(RecordTableEnumerator.b("嬸吺刼吾", num));
		IL_021E:
		this.ᜀ(A_0, (XlsWorkbook)A_1);
		this.ᜀ(A_0, A_1.Names, false);
		this.ᜀ(A_0, A_1.Worksheets);
		this.\u17F2.Clear();
		A_0.WriteEndElement();
		return;
		IL_0029:
		if (false)
		{
		}
		num2 = 1;
		goto IL_0039;
	}

	// Token: 0x060054B4 RID: 21684 RVA: 0x00352C48 File Offset: 0x00351C48
	public void ᜂ(XmlWriter A_0, IWorkbook A_1)
	{
		int num = 13;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0080:
			if (A_1 != null)
			{
				A_0.WriteRaw(RecordTableEnumerator.b("罂穄㽆⑈❊浌㥎㑐⅒♔㹖㙘㕚恜絞偠䵢啤䕦器啪", num));
				A_0.WriteRaw(RecordTableEnumerator.b("罂穄⩆㩈⑊恌⹎⅐⍒㥔㹖㩘㩚⥜㙞\u0e60\u0d62䕤ᝦ᭨Ѫ੬ٮᕰ乲坴㉶Ÿ\u187a\u187c\u137e꾀킂\ued84\ue286\uec88ﾊ꾌낎꾐", num));
				this.ᜀ(A_0, A_1);
				return;
			}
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
				goto IL_0062;
			case 1:
				goto IL_008B;
			case 2:
				if (true)
				{
				}
				break;
			case 3:
				goto IL_0080;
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
		IL_0062:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑂㝄⹆㵈⹊㽌", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("⅂⩄⡆≈", num));
	}

	// Token: 0x060054B5 RID: 21685 RVA: 0x00352D28 File Offset: 0x00351D28
	private StringBuilder ᜁ()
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
		return this.ᜀ(ref this.\u17F3);
	}

	// Token: 0x060054B6 RID: 21686 RVA: 0x00352D70 File Offset: 0x00351D70
	private StringBuilder ᜀ()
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
		return this.ᜀ(ref this.\u17F4);
	}

	// Token: 0x060054B7 RID: 21687 RVA: 0x00352DB8 File Offset: 0x00351DB8
	private StringBuilder ᜀ(ref StringBuilder A_0)
	{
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
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					A_0 = new StringBuilder();
					num = 2;
					continue;
				case 1:
					goto IL_0064;
				case 2:
					goto IL_007D;
				}
				if (A_0 == null)
				{
					num = 0;
				}
				else
				{
					A_0.Length = 0;
					num = 1;
				}
			}
			IL_007D:
			break;
		}
		}
		IL_0064:
		return A_0;
	}

	// Token: 0x060054B8 RID: 21688 RVA: 0x00352E48 File Offset: 0x00351E48
	private string ᜀ(Color A_0)
	{
		int num = 3;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		string text = RecordTableEnumerator.b("ᨸ", num);
		return text + (A_0.ToArgb() & 16777215).ToString(RecordTableEnumerator.b("愸ഺ", num));
	}

	// Token: 0x060054B9 RID: 21689 RVA: 0x00352EC8 File Offset: 0x00351EC8
	private void ᜁ(string A_0, string A_1, StringBuilder A_2, StringBuilder A_3)
	{
		int num = 14;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0080:
			if (A_3 != null)
			{
				A_2.Append(A_0);
				A_3.Insert(0, A_1);
				return;
			}
			num2 = 1;
			break;
		default:
			if (false)
			{
			}
			num2 = 0;
			break;
		}
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_008C;
			case 2:
				goto IL_0080;
			case 3:
				goto IL_005A;
			}
			if (A_2 == null)
			{
				num2 = 3;
			}
			else
			{
				num2 = 2;
			}
		}
		IL_005A:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("♃㍅ⅇ♉⡋⭍≏ő⁓㝕⩗⹙", num));
		IL_008C:
		throw new ArgumentNullException(RecordTableEnumerator.b("♃㍅ⅇ♉⡋⭍≏ᝑ㩓㉕", num));
	}

	// Token: 0x060054BA RID: 21690 RVA: 0x00352F8C File Offset: 0x00351F8C
	private void ᜀ(string A_0, string A_1, StringBuilder A_2, StringBuilder A_3)
	{
		int num = 1;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0078:
			if (A_3 != null)
			{
				A_2.Append(RecordTableEnumerator.b("᜶", num));
				A_2.Append(A_0);
				A_2.Append(RecordTableEnumerator.b("ਸ਼\u1b38", num));
				A_2.Append(A_1);
				A_2.Append(RecordTableEnumerator.b("ᔶ\u1938", num));
				return;
			}
			if (true)
			{
			}
			num2 = 3;
			break;
		default:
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
				goto IL_0078;
			case 2:
				goto IL_005A;
			case 3:
				goto IL_008C;
			}
			if (A_2 == null)
			{
				num2 = 2;
			}
			else
			{
				num2 = 0;
			}
		}
		IL_005A:
		throw new ArgumentNullException(RecordTableEnumerator.b("唶䰸刺儼嬾⑀ㅂᙄ㍆⡈㥊㥌", num));
		IL_008C:
		throw new ArgumentNullException(RecordTableEnumerator.b("唶䰸刺儼嬾⑀ㅂD⥆ⵈ", num));
	}

	// Token: 0x060054BB RID: 21691 RVA: 0x0035308C File Offset: 0x0035208C
	private string ᜀ(IConditionalFormat A_0)
	{
		int num = 15;
		int num2 = 8;
		for (;;)
		{
			string text;
			string text2;
			string text3;
			switch (num2)
			{
			case 0:
				goto IL_00DD;
			case 1:
				goto IL_054B;
			case 2:
				text = RecordTableEnumerator.b("牄睆祈", num);
				goto IL_035E;
			case 3:
				text2 += this.ᜀ(RecordTableEnumerator.b("㝄⹆⹈⍊㥌", num), A_0.RightBorderColor, A_0.RightBorderStyle);
				num2 = 18;
				continue;
			case 4:
				goto IL_0525;
			case 5:
				if (A_0.IsBorderFormatPresent)
				{
					num2 = 28;
					continue;
				}
				return text2;
			case 6:
				num2 = 34;
				continue;
			case 7:
				goto IL_01F4;
			case 9:
				if (A_0.IsRightBorderModified)
				{
					num2 = 3;
					continue;
				}
				return text2;
			case 10:
				if (A_0.IsBottomBorderModified)
				{
					num2 = 19;
					continue;
				}
				goto IL_01F4;
			case 11:
				text2 += this.ᜀ(RecordTableEnumerator.b("ㅄ⡆㥈", num), A_0.TopBorderColor, A_0.TopBorderStyle);
				num2 = 1;
				continue;
			case 12:
				text3 = this.ᜀ(A_0.FontColor);
				text2 = text2 + RecordTableEnumerator.b("♄⡆╈⑊㽌畎", num) + text3 + RecordTableEnumerator.b("繄", num);
				num2 = 21;
				continue;
			case 13:
				if (A_0.IsItalic)
				{
					num2 = 36;
					continue;
				}
				goto IL_0435;
			case 14:
				if (A_0.IsLeftBorderModified)
				{
					num2 = 31;
					continue;
				}
				goto IL_0177;
			case 15:
				if (A_0.IsFontColorPresent)
				{
					num2 = 12;
					continue;
				}
				goto IL_0151;
			case 16:
				num2 = 30;
				continue;
			case 17:
				goto IL_0177;
			case 18:
				return text2;
			case 19:
				text2 += this.ᜀ(RecordTableEnumerator.b("❄⡆㵈㽊≌≎", num), A_0.BottomBorderColor, A_0.BottomBorderStyle);
				num2 = 7;
				continue;
			case 20:
				goto IL_0435;
			case 21:
				goto IL_0151;
			case 22:
				goto IL_0490;
			case 23:
				if (A_0.IsPatternFormatPresent)
				{
					num2 = 6;
					continue;
				}
				goto IL_03E0;
			case 24:
				if (A_0.IsStrikeThrough)
				{
					num2 = 35;
					continue;
				}
				goto IL_0525;
			case 25:
				if (A_0.IsTopBorderModified)
				{
					num2 = 11;
					continue;
				}
				goto IL_054B;
			case 26:
				if (!A_0.IsBold)
				{
					num2 = 16;
					continue;
				}
				num2 = 2;
				continue;
			case 27:
				text3 = this.ᜀ(A_0.BackColor);
				text2 = text2 + RecordTableEnumerator.b("❄♆⩈⁊⩌㵎㹐♒㭔㍖捘", num) + text3 + RecordTableEnumerator.b("繄", num);
				num2 = 22;
				continue;
			case 28:
				goto IL_00EA;
			case 29:
				goto IL_03E0;
			case 30:
				text = RecordTableEnumerator.b("煄睆祈", num);
				goto IL_035E;
			case 31:
				text2 += this.ᜀ(RecordTableEnumerator.b("⥄≆⽈㽊", num), A_0.LeftBorderColor, A_0.LeftBorderStyle);
				num2 = 17;
				continue;
			case 32:
				num2 = 15;
				continue;
			case 33:
				if (A_0.IsFontFormatPresent)
				{
					num2 = 32;
					continue;
				}
				goto IL_0525;
			case 34:
				if (A_0.IsBackgroundColorPresent)
				{
					num2 = 27;
					continue;
				}
				goto IL_0490;
			case 35:
				text2 += RecordTableEnumerator.b("ㅄ≆ㅈ㽊恌⍎㡐㵒ご穖ⵘ㍚⽜ぞᑠѢ\u0d64嵦\u1a68ɪ\u036c\u086eᵰᙲ乴", num);
				num2 = 4;
				continue;
			case 36:
				text2 += RecordTableEnumerator.b("⍄⡆❈㽊恌㱎═⩒㥔㉖捘㉚⥜㹞ൠ\u0a62٤屦", num);
				num2 = 20;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00EA:
				num2 = 25;
				continue;
			default:
				if (false)
				{
				}
				if (A_0 == null)
				{
					num2 = 0;
					continue;
				}
				text2 = "";
				num2 = 33;
				continue;
			}
			IL_0151:
			num2 = 26;
			continue;
			IL_0177:
			num2 = 10;
			continue;
			IL_01F4:
			num2 = 9;
			continue;
			IL_035E:
			text3 = text;
			text2 = text2 + RecordTableEnumerator.b("⍄⡆❈㽊恌㡎㑐㩒㉔㽖ⵘ慚", num) + text3 + RecordTableEnumerator.b("繄", num);
			num2 = 13;
			continue;
			IL_03E0:
			num2 = 5;
			continue;
			IL_0435:
			text3 = A_0.Underline.ToString();
			text2 = text2 + RecordTableEnumerator.b("ㅄ≆ㅈ㽊恌㩎㽐㝒ご╖㕘㉚㍜㩞䱠\u1062ᅤṦը\u0e6a坬", num) + text3 + RecordTableEnumerator.b("繄", num);
			num2 = 24;
			continue;
			IL_0490:
			int fillPattern = (int)A_0.FillPattern;
			text3 = this.៩[fillPattern] + RecordTableEnumerator.b("敄", num) + this.ᜀ(A_0.Color);
			text2 = text2 + RecordTableEnumerator.b("⡄㑆♈晊㵌⹎═❒ご╖㝘慚", num) + text3 + RecordTableEnumerator.b("繄", num);
			num2 = 29;
			continue;
			IL_0525:
			num2 = 23;
			continue;
			IL_054B:
			num2 = 14;
		}
		IL_00DD:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("♄⡆❈⽊", num));
	}

	// Token: 0x060054BC RID: 21692 RVA: 0x0035360C File Offset: 0x0035260C
	private string ᜀ(string A_0, Color A_1, LineStyleType A_2)
	{
		int num = 11;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		string text = RecordTableEnumerator.b("⍀ⱂ㝄⍆ⱈ㥊恌", num);
		text = text + A_0 + RecordTableEnumerator.b("筀", num);
		text = text + RecordTableEnumerator.b("慀", num) + this.\u17EA[(int)A_2];
		return text + RecordTableEnumerator.b("慀", num) + this.ᜀ(A_1) + RecordTableEnumerator.b("穀", num);
	}

	// Token: 0x060054BD RID: 21693 RVA: 0x003536C0 File Offset: 0x003526C0
	private string ᜀ(HorizontalAlignType A_0)
	{
		int num = 19;
		if (A_0 == HorizontalAlignType.General)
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
				break;
			}
			return RecordTableEnumerator.b("ࡈ㹊㥌⁎㱐㉒⅔㹖㩘", num);
		}
		return A_0.ToString();
	}

	// Token: 0x060054BE RID: 21694 RVA: 0x00353728 File Offset: 0x00352728
	private string ᜀ(VerticalAlignType A_0)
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
		return A_0.ToString();
	}

	// Token: 0x060054BF RID: 21695 RVA: 0x00353770 File Offset: 0x00352770
	private string ᜀ(IFont A_0)
	{
		int num = 16;
		string text;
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
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_0.IsSuperscript)
					{
						num2 = 4;
						continue;
					}
					return text;
				case 2:
					text = RecordTableEnumerator.b("ᕅ㵇⡉㽋ⵍ≏㭑\u2453≕", num);
					num2 = 6;
					continue;
				case 3:
					goto IL_00D0;
				case 4:
					text = RecordTableEnumerator.b("ᕅ㵇㩉⥋㱍⍏ㅑ♓㽕⡗⹙", num);
					num2 = 3;
					continue;
				case 5:
					if (A_0.IsSubscript)
					{
						num2 = 2;
						continue;
					}
					goto IL_006C;
				case 6:
					goto IL_006C;
				case 7:
					goto IL_006A;
				}
				if (A_0 == null)
				{
					num2 = 7;
					continue;
				}
				text = RecordTableEnumerator.b("ࡅ❇⑉⥋", num);
				num2 = 5;
				continue;
				IL_006C:
				num2 = 0;
			}
			IL_006A:
			throw new ArgumentNullException(RecordTableEnumerator.b("⁅❇⑉㡋", num));
			IL_00D0:
			if (true)
			{
			}
			break;
		}
		}
		return text;
	}

	// Token: 0x060054C0 RID: 21696 RVA: 0x00353890 File Offset: 0x00352890
	private string ᜀ(IAutoFilterCondition A_0)
	{
		int num = 8;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.DataType == FilterDataType.String)
				{
					num2 = 10;
					continue;
				}
				num2 = 2;
				continue;
			case 1:
				goto IL_0126;
			case 2:
				if (A_0.DataType == FilterDataType.FloatingPoint)
				{
					num2 = 11;
					continue;
				}
				num2 = 5;
				continue;
			case 3:
				goto IL_00BC;
			case 4:
				if (!A_0.Boolean)
				{
					num2 = 1;
					continue;
				}
				goto IL_0128;
			case 5:
				if (A_0.DataType != FilterDataType.ErrorCode)
				{
					num2 = 7;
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
					num2 = 3;
					continue;
				}
				break;
			case 7:
				if (A_0.DataType == FilterDataType.Boolean)
				{
					num2 = 9;
					continue;
				}
				goto IL_0188;
			case 8:
				goto IL_0054;
			case 9:
				num2 = 4;
				continue;
			case 10:
				goto IL_00E3;
			case 11:
				goto IL_0186;
			}
			if (A_0 == null)
			{
				num2 = 8;
			}
			else
			{
				num2 = 0;
			}
		}
		IL_0054:
		throw new ArgumentNullException(RecordTableEnumerator.b("崽⼿ⱁ⁃", num));
		IL_00BC:
		return A_0.ErrorCode.ToString();
		IL_00E3:
		return A_0.String;
		IL_0126:
		return RecordTableEnumerator.b("\u0e3d", num);
		IL_0128:
		if (true)
		{
		}
		return RecordTableEnumerator.b("༽", num);
		IL_0186:
		return A_0.Double.ToString();
		IL_0188:
		throw new ArgumentException(RecordTableEnumerator.b("欽⸿⍁㝃㕅ⅇⵉ≋⭍㑏牑㝓㥕㙗㹙㕛⩝ཟౡգ\u0a65䡧ṩᕫṭᕯ", num));
	}

	// Token: 0x060054C1 RID: 21697 RVA: 0x00353A38 File Offset: 0x00352A38
	private string ᜀ(XlsCellRecordCollection A_0, long A_1, out XmlSerializationCellType A_2)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			double numberWithoutFormula;
			int num2;
			DateTime dateTime;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0170:
				if (numberWithoutFormula != -1.7976931348623157E+308)
				{
					num2 = 8;
				}
				else
				{
					dateTime = A_0.GetDateTime(A_1);
					num2 = 1;
				}
				break;
			default:
				if (false)
				{
				}
				num2 = 3;
				break;
			}
			string error;
			string text;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					A_2 = XmlSerializationCellType.Boolean;
					num2 = 11;
					continue;
				case 1:
					if (dateTime != DateTime.MinValue)
					{
						num2 = 7;
						continue;
					}
					error = A_0.GetError(A_1);
					num2 = 2;
					continue;
				case 2:
					if (error != null)
					{
						num2 = 4;
						continue;
					}
					num2 = 9;
					continue;
				case 4:
					goto IL_01D7;
				case 5:
					if (text != null)
					{
						num2 = 6;
						continue;
					}
					numberWithoutFormula = A_0.GetNumberWithoutFormula(A_1);
					num2 = 10;
					continue;
				case 6:
					goto IL_010A;
				case 7:
					goto IL_014D;
				case 8:
					goto IL_0188;
				case 9:
				{
					bool flag;
					if (A_0.GetBool(A_1, out flag))
					{
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					goto IL_01FA;
				}
				case 10:
					goto IL_0170;
				case 11:
				{
					bool flag;
					if (!flag)
					{
						num2 = 12;
						continue;
					}
					goto IL_0111;
				}
				case 12:
					goto IL_01AC;
				case 13:
					goto IL_0089;
				}
				if (A_0 == null)
				{
					num2 = 13;
				}
				else
				{
					text = A_0.GetText(A_1);
					num2 = 5;
				}
			}
			IL_0089:
			throw new ArgumentNullException(RecordTableEnumerator.b("⭇⽉⁋≍", num));
			IL_010A:
			A_2 = XmlSerializationCellType.String;
			return text;
			IL_0111:
			return RecordTableEnumerator.b("祇", num);
			IL_014D:
			A_2 = XmlSerializationCellType.DateTime;
			return XmlConvert.ToString(dateTime, RecordTableEnumerator.b("ㅇ㍉㕋㝍絏ὑᥓ筕㱗㹙\u085bᙝ⡟塡\u0963\u0b65剧ᥩὫ", num));
			IL_0188:
			A_2 = XmlSerializationCellType.Number;
			return XmlConvert.ToString(numberWithoutFormula);
			IL_01AC:
			return RecordTableEnumerator.b("硇", num);
			IL_01D7:
			A_2 = XmlSerializationCellType.Error;
			return error;
			IL_01FA:
			throw new ApplicationException(RecordTableEnumerator.b("\u0b47⽉⁋≍灏㙑㭓╕㙗絙⡛繝\u035fൡ\u0a63ብ१\u0369ɫ乭ٯ፱ᡳ\u0375ᵷ", num));
		}
		}
	}

	// Token: 0x060054C2 RID: 21698 RVA: 0x00353C54 File Offset: 0x00352C54
	private void ᜀ(XmlWriter A_0, string A_1, string A_2)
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
		this.ᜀ(A_0, A_1, A_2, null);
	}

	// Token: 0x060054C3 RID: 21699 RVA: 0x00353C9C File Offset: 0x00352C9C
	private void ᜀ(XmlWriter A_0, string A_1, string A_2, string A_3)
	{
		int num = 6;
		int num2 = 6;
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
					goto IL_012D;
				case 1:
					goto IL_0184;
				case 2:
					goto IL_0074;
				case 3:
					goto IL_014D;
				case 4:
					num2 = 12;
					continue;
				case 5:
					num2 = 8;
					continue;
				case 7:
					if (A_3 != null)
					{
						num2 = 10;
						continue;
					}
					goto IL_0186;
				case 8:
					if (A_1.Length == 0)
					{
						num2 = 0;
						continue;
					}
					A_0.WriteStartElement(A_1, A_2, null);
					num2 = 7;
					continue;
				case 9:
					if (A_1 != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_0079;
				case 10:
					A_0.WriteString(A_3);
					if (true)
					{
					}
					num2 = 3;
					continue;
				case 11:
					goto IL_00B3;
				case 12:
					if (A_2.Length == 0)
					{
						num2 = 1;
						continue;
					}
					num2 = 9;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 11;
				continue;
			}
			IL_00B3:
			if (A_2 == null)
			{
				goto IL_014F;
			}
			num2 = 4;
		}
		IL_0074:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬻䰽⤿㙁⅃㑅", num));
		IL_0079:
		throw new ArgumentNullException(RecordTableEnumerator.b("伻䨽㈿ቁ㙃⍅⹇⍉㑋", num));
		IL_012D:
		goto IL_0079;
		IL_014D:
		goto IL_0186;
		IL_014F:
		throw new ArgumentNullException(RecordTableEnumerator.b("伻䨽㈿\u0c41╃⭅ⵇ", num));
		IL_0184:
		goto IL_014F;
		IL_0186:
		A_0.WriteEndElement();
	}

	// Token: 0x060054C4 RID: 21700 RVA: 0x00353E38 File Offset: 0x00352E38
	private void ᜀ(XmlWriter A_0, List<spr\u192F> A_1)
	{
		int num = 4;
		if (true)
		{
		}
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				int num3 = 0;
				int count = A_1.Count;
				num2 = 7;
				continue;
			}
			case 1:
			{
				int num3;
				int count;
				if (num3 >= count)
				{
					num2 = 6;
					continue;
				}
				this.ᜄ(A_0, A_1[num3]);
				num3++;
				num2 = 3;
				continue;
			}
			case 2:
				goto IL_00F0;
			case 3:
				goto IL_00BB;
			case 4:
				goto IL_004F;
			case 6:
				return;
			case 7:
				goto IL_00BB;
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			num2 = 0;
			continue;
			IL_00BB:
			num2 = 1;
		}
		for (;;)
		{
			IL_004F:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0097;
			}
		}
		IL_0097:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䴹主圽㐿❁㙃", num));
		IL_00F0:
		throw new ArgumentNullException(RecordTableEnumerator.b("嘹唻䴽㐿", num));
	}

	// Token: 0x060054C5 RID: 21701 RVA: 0x00353F50 File Offset: 0x00352F50
	private List<spr\u192F> ᜀ(IWorksheets A_0)
	{
		int num = 10;
		switch (0)
		{
		default:
			for (;;)
			{
				List<spr\u192F> list = new List<spr\u192F>();
				int num2 = 6;
				for (;;)
				{
					if (true)
					{
					}
					int num3;
					IList<spr\u192F> list2;
					switch (num2)
					{
					case 0:
						goto IL_0154;
					case 1:
						goto IL_0078;
					case 2:
						return list;
					case 3:
						goto IL_0154;
					case 4:
					{
						int count;
						if (num3 >= count)
						{
							num2 = 2;
							continue;
						}
						XlsWorksheet xlsWorksheet = (XlsWorksheet)A_0[num3];
						spr\u1FBC spr_u1FBC = xlsWorksheet.MergeCells;
						list2 = spr_u1FBC.ᜁ();
						int num4 = 0;
						int count2 = list2.Count;
						num2 = 5;
						continue;
					}
					case 5:
						goto IL_007D;
					case 6:
					{
						if (A_0 == null)
						{
							num2 = 1;
							continue;
						}
						num3 = 0;
						int count = A_0.Count;
						num2 = 0;
						continue;
					}
					case 7:
						goto IL_007D;
					case 8:
					{
						int num4;
						int count2;
						if (num4 < count2)
						{
							spr\u192F spr_u192F = list2[num4];
							spr\u1FBC spr_u1FBC;
							Rectangle rectangle = spr_u1FBC.ᜂ(num4);
							long num5 = sprṔ.ᜀ(rectangle.X + 1, rectangle.Y + 1);
							XlsWorksheet xlsWorksheet;
							long num6 = sprỉ.ᜀ(xlsWorksheet.Index, num5);
							int num7 = 5000 + this.\u17F2.Count;
							spr_u192F.ᜃ((int)((ushort)num7));
							this.\u17F2.Add(num6, num7);
							num4++;
							num2 = 7;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00B4;
						default:
							if (false)
							{
							}
							num2 = 9;
							continue;
						}
						break;
					}
					case 9:
						goto IL_00B4;
					}
					break;
					IL_007D:
					num2 = 8;
					continue;
					IL_00B4:
					list.AddRange(list2);
					num3++;
					num2 = 3;
					continue;
					IL_0154:
					num2 = 4;
				}
			}
			IL_0078:
			throw new ArgumentNullException(RecordTableEnumerator.b("㌿⩁⅃⍅㱇㥉", num));
		}
	}

	// Token: 0x060054C6 RID: 21702 RVA: 0x0035413C File Offset: 0x0035313C
	private string ᜀ(string A_0)
	{
		int num = 18;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return A_0;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					if (!A_0.EndsWith(RecordTableEnumerator.b("歇ᡉ\u094bࡍ", num)))
					{
						num2 = 0;
						continue;
					}
					goto IL_00C2;
				}
				break;
			case 3:
				if (A_0.Length == 0)
				{
					num2 = 5;
					continue;
				}
				num2 = 1;
				continue;
			case 4:
				num2 = 3;
				continue;
			case 5:
				goto IL_00BE;
			}
			if (A_0 == null)
			{
				goto IL_008C;
			}
			num2 = 4;
		}
		return A_0;
		IL_008C:
		throw new ArgumentNullException(RecordTableEnumerator.b("\u0e47╉㹋⍍╏㹑㕓", num));
		IL_00BE:
		goto IL_008C;
		IL_00C2:
		if (true)
		{
		}
		return RecordTableEnumerator.b("畇楉ṋ\u0b4dᙏ獑", num);
	}

	// Token: 0x060054C7 RID: 21703 RVA: 0x00354224 File Offset: 0x00353224
	// Note: this type is marked as 'beforefieldinit'.
	static sprỉ()
	{
		int num = 1;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		sprỉ.\u17EB = new string[]
		{
			"",
			"",
			"",
			"",
			"",
			RecordTableEnumerator.b("猶倸娺娼倾⽀≂⥄\u0b46ⱈⵊ㥌", num),
			RecordTableEnumerator.b("猶倸娺娼倾⽀≂⥄ᕆ⁈ⱊ╌㭎", num),
			RecordTableEnumerator.b("笶尸崺䤼", num),
			RecordTableEnumerator.b("挶嘸䬺", num),
			RecordTableEnumerator.b("甶嘸伺䤼倾ⱀ", num),
			RecordTableEnumerator.b("收倸尺唼䬾", num)
		};
		sprỉ.\u17EC = new string[]
		{
			RecordTableEnumerator.b("礶嘸唺堼", num),
			RecordTableEnumerator.b("ض\u1938砺刼儾㕀⩂⭄㉆♈㹊㹌", num),
			RecordTableEnumerator.b("Զ\u1938砺刼儾㕀⩂⭄㉆♈㹊㹌", num),
			RecordTableEnumerator.b("ض\u1938缺尼䰾⥀", num),
			RecordTableEnumerator.b("ض\u1938缺刼䬾", num),
			RecordTableEnumerator.b("ж\u1938砺刼儾㕀⩂⭄㉆♈㹊㹌", num),
			RecordTableEnumerator.b("ж\u1938缺刼䨾⍀⽂⁄", num),
			RecordTableEnumerator.b("琶嘸唺䤼嘾⽀㙂⩄㉆㩈", num),
			RecordTableEnumerator.b("Զ\u1938缺尼䰾⥀", num),
			RecordTableEnumerator.b("ض\u1938缺尼䰾⥀\u0742⩄㍆", num),
			RecordTableEnumerator.b("Զ\u1938缺尼䰾⥀\u0742⩄㍆", num),
			RecordTableEnumerator.b("ض\u1938缺尼䰾⥀\u0742⩄㍆\u0d48⑊㥌", num),
			RecordTableEnumerator.b("Զ\u1938缺尼䰾⥀\u0742⩄㍆\u0d48⑊㥌", num),
			RecordTableEnumerator.b("Զ\u1938栺儼帾⽀㝂ń♆㩈⍊\u094c⁎═", num)
		};
		sprỉ.\u17ED = new string[]
		{
			RecordTableEnumerator.b("縶圸欺儼帾≀♂", num),
			RecordTableEnumerator.b("礶嘸砺刼刾ⱀ♂⭄㍆㩈", num),
			RecordTableEnumerator.b("搶儸帺堼䬾рⵂ⅄", num)
		};
		sprỉ.\u17EE = new string[]
		{
			RecordTableEnumerator.b("夶嘸唺堼", num),
			RecordTableEnumerator.b("甶唸娺匼吾", num),
			RecordTableEnumerator.b("猶堸䠺唼", num),
			RecordTableEnumerator.b("礶砸", num)
		};
		sprỉ.\u17EF = new string[]
		{
			RecordTableEnumerator.b("制䬸䤺刼䴾", num),
			RecordTableEnumerator.b("搶儸帺堼䬾\u0940⩂⅄⍆ⱈ╊", num),
			RecordTableEnumerator.b("搶儸帺堼䬾ᝀ♂㝄㹆ň≊⥌⭎㑐㵒", num)
		};
		sprỉ.\u17F0 = new string[]
		{
			RecordTableEnumerator.b("礶嘸唺堼", num),
			RecordTableEnumerator.b("搶嘸场吼嬾", num),
			RecordTableEnumerator.b("瀶䬸娺䐼\u0a3e煀", num),
			RecordTableEnumerator.b("瀶䬸娺䐼࠾瑀", num),
			RecordTableEnumerator.b("瀶䬸娺䐼\u0d3e瑀", num),
			RecordTableEnumerator.b("缶嘸䤺䜼氾㕀ㅂⱄ㝆ⱈ", num),
			RecordTableEnumerator.b("愶尸䤺䤼氾㕀ㅂⱄ㝆ⱈ", num),
			RecordTableEnumerator.b("收尸䴺堼䴾㉀♂ń⹆⡈ⱊṌ㭎⍐㩒╔㉖", num),
			RecordTableEnumerator.b("猶倸娺娼氾㕀ㅂⱄ㝆ⱈ", num),
			RecordTableEnumerator.b("猶倸娺娼簾㍀ⱂ㙄㑆", num),
			RecordTableEnumerator.b("挶儸刺帼吾Հ⩂⑄⁆\u0a48㥊≌㱎≐", num),
			RecordTableEnumerator.b("挶儸刺匼眾⹀ㅂ㽄ᑆ㵈㥊\u244c㽎㑐", num),
			RecordTableEnumerator.b("挶儸刺匼椾⑀ㅂㅄᑆ㵈㥊\u244c㽎㑐", num),
			RecordTableEnumerator.b("挶儸刺匼派⑀㕂⁄㕆㩈⹊\u094c♎ぐ㑒\u0654⍖⭘㉚ⵜ㩞", num),
			RecordTableEnumerator.b("挶儸刺匼笾⡀≂≄ᑆ㵈㥊\u244c㽎㑐", num),
			RecordTableEnumerator.b("挶儸刺匼眾⹀ㅂ㽄ц㭈⑊㹌㱎", num),
			RecordTableEnumerator.b("挶儸刺匼笾⡀≂≄ц㭈⑊㹌㱎", num),
			RecordTableEnumerator.b("瀶䬸娺䐼\u0e3e獀療", num),
			RecordTableEnumerator.b("瀶䬸娺䐼\u0f3e着煂灄", num)
		};
	}

	// Token: 0x040027CE RID: 10190
	public const string ᜀ = "<?xml version=\"1.0\"?>";

	// Token: 0x040027CF RID: 10191
	public const string ᜁ = "<?mso-application progid=\"Excel.Sheet\"?>";

	// Token: 0x040027D0 RID: 10192
	internal const string ᜂ = "urn:schemas-microsoft-com:office:office";

	// Token: 0x040027D1 RID: 10193
	internal const string ᜃ = "urn:schemas-microsoft-com:office:excel";

	// Token: 0x040027D2 RID: 10194
	internal const string ᜄ = "urn:schemas-microsoft-com:office:spreadsheet";

	// Token: 0x040027D3 RID: 10195
	internal const string ᜅ = "http://www.w3.org/TR/REC-html40";

	// Token: 0x040027D4 RID: 10196
	internal const string ᜆ = "ss";

	// Token: 0x040027D5 RID: 10197
	internal const string ᜇ = "html";

	// Token: 0x040027D6 RID: 10198
	internal const string ᜈ = "o";

	// Token: 0x040027D7 RID: 10199
	internal const string ᜉ = "x";

	// Token: 0x040027D8 RID: 10200
	internal const string ᜊ = "xmlns:";

	// Token: 0x040027D9 RID: 10201
	internal const string ᜋ = "xmlns";

	// Token: 0x040027DA RID: 10202
	internal const string ᜌ = "urlset";

	// Token: 0x040027DB RID: 10203
	public const string ᜍ = "Workbook";

	// Token: 0x040027DC RID: 10204
	public const string ᜎ = "Worksheet";

	// Token: 0x040027DD RID: 10205
	public const string ᜏ = "Name";

	// Token: 0x040027DE RID: 10206
	public const string ᜐ = "Table";

	// Token: 0x040027DF RID: 10207
	public const string ᜑ = "Row";

	// Token: 0x040027E0 RID: 10208
	public const string \u1712 = "Cell";

	// Token: 0x040027E1 RID: 10209
	public const string \u1713 = "Data";

	// Token: 0x040027E2 RID: 10210
	public const string \u1714 = "Names";

	// Token: 0x040027E3 RID: 10211
	public const string \u1715 = "NamedRange";

	// Token: 0x040027E4 RID: 10212
	public const string \u1716 = "Styles";

	// Token: 0x040027E5 RID: 10213
	public const string \u1717 = "Style";

	// Token: 0x040027E6 RID: 10214
	public const string \u1718 = "Font";

	// Token: 0x040027E7 RID: 10215
	public const string \u1719 = "Protection";

	// Token: 0x040027E8 RID: 10216
	public const string \u171A = "Alignment";

	// Token: 0x040027E9 RID: 10217
	public const string \u171B = "NumberFormat";

	// Token: 0x040027EA RID: 10218
	public const string \u171C = "Interior";

	// Token: 0x040027EB RID: 10219
	public const string \u171D = "Borders";

	// Token: 0x040027EC RID: 10220
	public const string \u171E = "Border";

	// Token: 0x040027ED RID: 10221
	internal const string ᜟ = "AutoFilter";

	// Token: 0x040027EE RID: 10222
	internal const string ᜠ = "AutoFilterColumn";

	// Token: 0x040027EF RID: 10223
	internal const string ᜡ = "AutoFilterAnd";

	// Token: 0x040027F0 RID: 10224
	internal const string ᜢ = "AutoFilterCondition";

	// Token: 0x040027F1 RID: 10225
	internal const string ᜣ = "AutoFilterOr";

	// Token: 0x040027F2 RID: 10226
	public const string ᜤ = "Comment";

	// Token: 0x040027F3 RID: 10227
	internal const string ᜥ = "<B>";

	// Token: 0x040027F4 RID: 10228
	internal const string ᜦ = "</B>";

	// Token: 0x040027F5 RID: 10229
	internal const string ᜧ = "<I>";

	// Token: 0x040027F6 RID: 10230
	internal const string ᜨ = "</I>";

	// Token: 0x040027F7 RID: 10231
	internal const string ᜩ = "<U>";

	// Token: 0x040027F8 RID: 10232
	internal const string ᜪ = "</U>";

	// Token: 0x040027F9 RID: 10233
	internal const string ᜫ = "<S>";

	// Token: 0x040027FA RID: 10234
	internal const string ᜬ = "</S>";

	// Token: 0x040027FB RID: 10235
	internal const string ᜭ = "<Sub>";

	// Token: 0x040027FC RID: 10236
	internal const string ᜮ = "</Sub>";

	// Token: 0x040027FD RID: 10237
	internal const string ᜯ = "<Sup>";

	// Token: 0x040027FE RID: 10238
	internal const string ᜰ = "</Sup>";

	// Token: 0x040027FF RID: 10239
	internal const string ᜱ = "</Font>";

	// Token: 0x04002800 RID: 10240
	internal const string \u1732 = "<Font";

	// Token: 0x04002801 RID: 10241
	public const string \u1733 = "Span";

	// Token: 0x04002802 RID: 10242
	public const string \u1734 = "Column";

	// Token: 0x04002803 RID: 10243
	internal const string \u1735 = "ConditionalFormatting";

	// Token: 0x04002804 RID: 10244
	internal const string \u1736 = "Condition";

	// Token: 0x04002805 RID: 10245
	internal const string \u1737 = "Qualifier";

	// Token: 0x04002806 RID: 10246
	internal const string \u1738 = "Value1";

	// Token: 0x04002807 RID: 10247
	internal const string \u1739 = "Value2";

	// Token: 0x04002808 RID: 10248
	internal const string \u173A = "WorksheetOptions";

	// Token: 0x04002809 RID: 10249
	internal const string \u173B = "DisplayPageBreak";

	// Token: 0x0400280A RID: 10250
	internal const string \u173C = "ShowPageBreakZoom";

	// Token: 0x0400280B RID: 10251
	internal const string \u173D = "PageBreakZoom";

	// Token: 0x0400280C RID: 10252
	internal const string \u173E = "PageBreaks";

	// Token: 0x0400280D RID: 10253
	internal const string \u173F = "ColBreaks";

	// Token: 0x0400280E RID: 10254
	internal const string ᝀ = "ColBreak";

	// Token: 0x0400280F RID: 10255
	internal const string ᝁ = "Column";

	// Token: 0x04002810 RID: 10256
	internal const string ᝂ = "RowStart";

	// Token: 0x04002811 RID: 10257
	internal const string ᝃ = "RowEnd";

	// Token: 0x04002812 RID: 10258
	internal const string ᝄ = "RowBreaks";

	// Token: 0x04002813 RID: 10259
	internal const string ᝅ = "RowBreak";

	// Token: 0x04002814 RID: 10260
	internal const string ᝆ = "Row";

	// Token: 0x04002815 RID: 10261
	internal const string ᝇ = "ColStart";

	// Token: 0x04002816 RID: 10262
	internal const string ᝈ = "ColEnd";

	// Token: 0x04002817 RID: 10263
	internal const string ᝉ = "PageSetup";

	// Token: 0x04002818 RID: 10264
	internal const string ᝊ = "Footer";

	// Token: 0x04002819 RID: 10265
	internal const string ᝋ = "Header";

	// Token: 0x0400281A RID: 10266
	internal const string ᝌ = "Layout";

	// Token: 0x0400281B RID: 10267
	internal const string ᝍ = "PageMargins";

	// Token: 0x0400281C RID: 10268
	internal const string ᝎ = "Print";

	// Token: 0x0400281D RID: 10269
	internal const string ᝏ = "CommentsLayout";

	// Token: 0x0400281E RID: 10270
	internal const string ᝐ = "PrintErrors";

	// Token: 0x0400281F RID: 10271
	internal const string ᝑ = "FitToPage";

	// Token: 0x04002820 RID: 10272
	internal const string \u1752 = "LeftToRight";

	// Token: 0x04002821 RID: 10273
	internal const string \u1753 = "ActivePane";

	// Token: 0x04002822 RID: 10274
	public const string \u1754 = "TopRowVisible";

	// Token: 0x04002823 RID: 10275
	internal const string \u1755 = "SplitHorizontal";

	// Token: 0x04002824 RID: 10276
	internal const string \u1756 = "SplitVertical";

	// Token: 0x04002825 RID: 10277
	internal const string \u1757 = "TopRowBottomPane";

	// Token: 0x04002826 RID: 10278
	internal const string \u1758 = "LeftColumnRightPane";

	// Token: 0x04002827 RID: 10279
	internal const string \u1759 = "FreezePanes";

	// Token: 0x04002828 RID: 10280
	internal const string \u175A = "FrozenNoSplit";

	// Token: 0x04002829 RID: 10281
	internal const string \u175B = "Panes";

	// Token: 0x0400282A RID: 10282
	internal const string \u175C = "Pane";

	// Token: 0x0400282B RID: 10283
	internal const string \u175D = "Number";

	// Token: 0x0400282C RID: 10284
	internal const string \u175E = "ActiveCol";

	// Token: 0x0400282D RID: 10285
	internal const string \u175F = "ActiveRow";

	// Token: 0x0400282E RID: 10286
	internal const string ᝠ = "TabColorIndex";

	// Token: 0x0400282F RID: 10287
	internal const string ᝡ = "Zoom";

	// Token: 0x04002830 RID: 10288
	internal const string ᝢ = "DoNotDisplayGridlines";

	// Token: 0x04002831 RID: 10289
	internal const string ᝣ = "Visible";

	// Token: 0x04002832 RID: 10290
	internal const string ᝤ = "DoNotDisplayHeadings";

	// Token: 0x04002833 RID: 10291
	internal const string ᝥ = "ExcelWorkbook";

	// Token: 0x04002834 RID: 10292
	internal const string ᝦ = "ActiveSheet";

	// Token: 0x04002835 RID: 10293
	internal const string ᝧ = "Selected";

	// Token: 0x04002836 RID: 10294
	internal const string ᝨ = "SelectedSheets";

	// Token: 0x04002837 RID: 10295
	public const string ᝩ = "RightToLeft";

	// Token: 0x04002838 RID: 10296
	public const string ᝪ = "Index";

	// Token: 0x04002839 RID: 10297
	public const string ᝫ = "Type";

	// Token: 0x0400283A RID: 10298
	private const string ᝬ = "Ticked";

	// Token: 0x0400283B RID: 10299
	public const string \u176D = "Formula";

	// Token: 0x0400283C RID: 10300
	public const string ᝮ = "RefersTo";

	// Token: 0x0400283D RID: 10301
	public const string ᝯ = "ID";

	// Token: 0x0400283E RID: 10302
	public const string ᝰ = "Parent";

	// Token: 0x0400283F RID: 10303
	public const string \u1771 = "Bold";

	// Token: 0x04002840 RID: 10304
	public const string \u1772 = "FontName";

	// Token: 0x04002841 RID: 10305
	public const string \u1773 = "Color";

	// Token: 0x04002842 RID: 10306
	public const string \u1774 = "Italic";

	// Token: 0x04002843 RID: 10307
	public const string \u1775 = "Outline";

	// Token: 0x04002844 RID: 10308
	public const string \u1776 = "Shadow";

	// Token: 0x04002845 RID: 10309
	public const string \u1777 = "Size";

	// Token: 0x04002846 RID: 10310
	public const string \u1778 = "StrikeThrough";

	// Token: 0x04002847 RID: 10311
	public const string \u1779 = "Underline";

	// Token: 0x04002848 RID: 10312
	public const string \u177A = "Protected";

	// Token: 0x04002849 RID: 10313
	public const string \u177B = "HideFormula";

	// Token: 0x0400284A RID: 10314
	public const string \u177C = "Horizontal";

	// Token: 0x0400284B RID: 10315
	public const string \u177D = "Indent";

	// Token: 0x0400284C RID: 10316
	public const string \u177E = "ReadingOrder";

	// Token: 0x0400284D RID: 10317
	public const string \u177F = "Rotate";

	// Token: 0x0400284E RID: 10318
	public const string ក = "ShrinkToFit";

	// Token: 0x0400284F RID: 10319
	public const string ខ = "Vertical";

	// Token: 0x04002850 RID: 10320
	public const string គ = "VerticalText";

	// Token: 0x04002851 RID: 10321
	public const string ឃ = "WrapText";

	// Token: 0x04002852 RID: 10322
	public const string ង = "Format";

	// Token: 0x04002853 RID: 10323
	public const string ច = "PatternColor";

	// Token: 0x04002854 RID: 10324
	public const string ឆ = "Pattern";

	// Token: 0x04002855 RID: 10325
	public const string ជ = "Position";

	// Token: 0x04002856 RID: 10326
	private const string ឈ = "Range";

	// Token: 0x04002857 RID: 10327
	private const string ញ = "Operator";

	// Token: 0x04002858 RID: 10328
	private const string ដ = "Value";

	// Token: 0x04002859 RID: 10329
	public const string ឋ = "Author";

	// Token: 0x0400285A RID: 10330
	public const string ឌ = "ShowAlways";

	// Token: 0x0400285B RID: 10331
	public const string ឍ = "DefaultColumnWidth";

	// Token: 0x0400285C RID: 10332
	public const string ណ = "DefaultRowHeight";

	// Token: 0x0400285D RID: 10333
	public const string ត = "Width";

	// Token: 0x0400285E RID: 10334
	public const string ថ = "Hidden";

	// Token: 0x0400285F RID: 10335
	public const string ទ = "StyleID";

	// Token: 0x04002860 RID: 10336
	public const string ធ = "AutoFitWidth";

	// Token: 0x04002861 RID: 10337
	public const string ន = "AutoFitHeight";

	// Token: 0x04002862 RID: 10338
	public const string ប = "Height";

	// Token: 0x04002863 RID: 10339
	public const string ផ = "Face";

	// Token: 0x04002864 RID: 10340
	public const string ព = "LineStyle";

	// Token: 0x04002865 RID: 10341
	public const string ភ = "Weight";

	// Token: 0x04002866 RID: 10342
	public const string ម = "VerticalAlign";

	// Token: 0x04002867 RID: 10343
	public const string យ = "MergeAcross";

	// Token: 0x04002868 RID: 10344
	public const string រ = "MergeDown";

	// Token: 0x04002869 RID: 10345
	internal const string ល = "HRefScreenTip";

	// Token: 0x0400286A RID: 10346
	internal const string វ = "HRef";

	// Token: 0x0400286B RID: 10347
	internal const string ឝ = "Margin";

	// Token: 0x0400286C RID: 10348
	internal const string ឞ = "Top";

	// Token: 0x0400286D RID: 10349
	internal const string ស = "Right";

	// Token: 0x0400286E RID: 10350
	internal const string ហ = "Left";

	// Token: 0x0400286F RID: 10351
	internal const string ឡ = "Bottom";

	// Token: 0x04002870 RID: 10352
	internal const string អ = "CenterHorizontal";

	// Token: 0x04002871 RID: 10353
	internal const string ឣ = "CenterVertical";

	// Token: 0x04002872 RID: 10354
	internal const string ឤ = "Orientation";

	// Token: 0x04002873 RID: 10355
	internal const string ឥ = "StartPageNumber";

	// Token: 0x04002874 RID: 10356
	internal const string ឦ = "NumberofCopies";

	// Token: 0x04002875 RID: 10357
	public const int ឧ = 1;

	// Token: 0x04002876 RID: 10358
	internal const string ឨ = "HorizontalResolution";

	// Token: 0x04002877 RID: 10359
	internal const string ឩ = "PaperSizeIndex";

	// Token: 0x04002878 RID: 10360
	internal const string ឪ = "Scale";

	// Token: 0x04002879 RID: 10361
	internal const string ឫ = "FitWidth";

	// Token: 0x0400287A RID: 10362
	internal const string ឬ = "FitHeight";

	// Token: 0x0400287B RID: 10363
	internal const string ឭ = "Gridlines";

	// Token: 0x0400287C RID: 10364
	internal const string ឮ = "BlackAndWhite";

	// Token: 0x0400287D RID: 10365
	internal const string ឯ = "DraftQuality";

	// Token: 0x0400287E RID: 10366
	internal const string ឰ = "RowColHeadings";

	// Token: 0x0400287F RID: 10367
	private const string ឱ = ":";

	// Token: 0x04002880 RID: 10368
	private const string ឲ = ";";

	// Token: 0x04002881 RID: 10369
	private const string ឳ = "color";

	// Token: 0x04002882 RID: 10370
	private const string \u17B4 = "font-style";

	// Token: 0x04002883 RID: 10371
	private const string \u17B5 = "font-weight";

	// Token: 0x04002884 RID: 10372
	private const string \u17B6 = "700";

	// Token: 0x04002885 RID: 10373
	private const string \u17B7 = "400";

	// Token: 0x04002886 RID: 10374
	private const string \u17B8 = "font-style:italic;";

	// Token: 0x04002887 RID: 10375
	private const string \u17B9 = "text-line-through:single;";

	// Token: 0x04002888 RID: 10376
	private const string \u17BA = "text-underline-style";

	// Token: 0x04002889 RID: 10377
	private const string \u17BB = "background";

	// Token: 0x0400288A RID: 10378
	private const string \u17BC = "mso-pattern";

	// Token: 0x0400288B RID: 10379
	private const string \u17BD = "border-";

	// Token: 0x0400288C RID: 10380
	private const string \u17BE = "Arial";

	// Token: 0x0400288D RID: 10381
	private const string \u17BF = "None";

	// Token: 0x0400288E RID: 10382
	public const int \u17C0 = 8;

	// Token: 0x0400288F RID: 10383
	private const int \u17C1 = 5;

	// Token: 0x04002890 RID: 10384
	private const int \u17C2 = 6;

	// Token: 0x04002891 RID: 10385
	public const int \u17C3 = 0;

	// Token: 0x04002892 RID: 10386
	public const int \u17C4 = 90;

	// Token: 0x04002893 RID: 10387
	private const int \u17C5 = 10;

	// Token: 0x04002894 RID: 10388
	public const int \u17C6 = 255;

	// Token: 0x04002895 RID: 10389
	private const int \u17C7 = 5;

	// Token: 0x04002896 RID: 10390
	public const string \u17C8 = "Default";

	// Token: 0x04002897 RID: 10391
	private const string \u17C9 = "s";

	// Token: 0x04002898 RID: 10392
	private const string \u17CA = "None";

	// Token: 0x04002899 RID: 10393
	private const string \u17CB = "Subscript";

	// Token: 0x0400289A RID: 10394
	private const string \u17CC = "Superscript";

	// Token: 0x0400289B RID: 10395
	private const double \u17CD = 0.5;

	// Token: 0x0400289C RID: 10396
	private const int \u17CE = 100;

	// Token: 0x0400289D RID: 10397
	private const int \u17CF = 1;

	// Token: 0x0400289E RID: 10398
	private const int \u17D0 = 100;

	// Token: 0x0400289F RID: 10399
	private const string \u17D1 = "1";

	// Token: 0x040028A0 RID: 10400
	private const string \u17D2 = "0";

	// Token: 0x040028A1 RID: 10401
	private const string \u17D3 = "All";

	// Token: 0x040028A2 RID: 10402
	public const string \u17D4 = "#";

	// Token: 0x040028A3 RID: 10403
	private const string \u17D5 = "Bottom";

	// Token: 0x040028A4 RID: 10404
	private const string \u17D6 = "Top";

	// Token: 0x040028A5 RID: 10405
	private const string \u17D7 = "Percent";

	// Token: 0x040028A6 RID: 10406
	private const string \u17D8 = "Blanks";

	// Token: 0x040028A7 RID: 10407
	private const string \u17D9 = "Custom";

	// Token: 0x040028A8 RID: 10408
	private const string \u17DA = "NonBlanks";

	// Token: 0x040028A9 RID: 10409
	private const double \u17DB = 48.0;

	// Token: 0x040028AA RID: 10410
	internal const double ៜ = 12.75;

	// Token: 0x040028AB RID: 10411
	public const double \u17DD = 256.0;

	// Token: 0x040028AC RID: 10412
	public const double \u17DE = 20.0;

	// Token: 0x040028AD RID: 10413
	private const string \u17DF = "yyyy-MM-ddTHH:mm:ss";

	// Token: 0x040028AE RID: 10414
	private const int ០ = 5000;

	// Token: 0x040028AF RID: 10415
	private const string ១ = "&#10;";

	// Token: 0x040028B0 RID: 10416
	public const string ២ = "#REF";

	// Token: 0x040028B1 RID: 10417
	public const string ៣ = "#REF!";

	// Token: 0x040028B2 RID: 10418
	public const string ៤ = "=#REF!";

	// Token: 0x040028B3 RID: 10419
	public const int ៥ = 256;

	// Token: 0x040028B4 RID: 10420
	public const int ៦ = 0;

	// Token: 0x040028B5 RID: 10421
	public const long ៧ = 10000000000L;

	// Token: 0x040028B6 RID: 10422
	public const string ៨ = "FirstVisibleSheet";

	// Token: 0x040028B7 RID: 10423
	private readonly string[] ៩;

	// Token: 0x040028B8 RID: 10424
	private readonly string[] \u17EA;

	// Token: 0x040028B9 RID: 10425
	public static readonly string[] \u17EB;

	// Token: 0x040028BA RID: 10426
	public static readonly string[] \u17EC;

	// Token: 0x040028BB RID: 10427
	internal static readonly string[] \u17ED;

	// Token: 0x040028BC RID: 10428
	internal static readonly string[] \u17EE;

	// Token: 0x040028BD RID: 10429
	internal static readonly string[] \u17EF;

	// Token: 0x040028BE RID: 10430
	public static readonly string[] \u17F0;

	// Token: 0x040028BF RID: 10431
	private readonly string[] \u17F1;

	// Token: 0x040028C0 RID: 10432
	private Dictionary<long, int> \u17F2;

	// Token: 0x040028C1 RID: 10433
	private StringBuilder \u17F3;

	// Token: 0x040028C2 RID: 10434
	private StringBuilder \u17F4;
}
