using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Xml;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Interfaces;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Charts;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Shapes;
using Spire.Xls.Core.Spreadsheet.XmlReaders;
using Spire.Xls.Core.Spreadsheet.XmlReaders.Shapes;
using Spire.Xls.Core.Spreadsheet.XmlSerialization;

// Token: 0x0200023E RID: 574
internal class spr\u1AA0
{
	// Token: 0x060022A9 RID: 8873 RVA: 0x00137068 File Offset: 0x00136068
	static spr\u1AA0()
	{
		int num = 15;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		spr\u1AA0.ᜅ = new Dictionary<KeyValuePair<string, string>, ChartLinePatternType>();
		spr\u1AA0.ᜅ.Add(new KeyValuePair<string, string>(RecordTableEnumerator.b("㙄⡆╈≊⥌", num), string.Empty), ChartLinePatternType.Solid);
		spr\u1AA0.ᜅ.Add(new KeyValuePair<string, string>(RecordTableEnumerator.b("⥄⁆\u0d48⩊㹌❎", num), string.Empty), ChartLinePatternType.Dash);
		spr\u1AA0.ᜅ.Add(new KeyValuePair<string, string>(RecordTableEnumerator.b("㙄㹆㩈ཊⱌ㱎㥐", num), string.Empty), ChartLinePatternType.Dot);
		spr\u1AA0.ᜅ.Add(new KeyValuePair<string, string>(RecordTableEnumerator.b("⅄♆㩈⍊", num), string.Empty), ChartLinePatternType.DashDot);
		spr\u1AA0.ᜅ.Add(new KeyValuePair<string, string>(RecordTableEnumerator.b("⥄⁆\u0d48⩊㹌❎ᕐ㱒⅔ፖ㙘⽚", num), string.Empty), ChartLinePatternType.DashDotDot);
		spr\u1AA0.ᜅ.Add(new KeyValuePair<string, string>(RecordTableEnumerator.b("㙄⡆╈≊⥌", num), RecordTableEnumerator.b("㕄⑆㵈籊硌", num)), ChartLinePatternType.DarkGray);
		spr\u1AA0.ᜅ.Add(new KeyValuePair<string, string>(RecordTableEnumerator.b("㙄⡆╈≊⥌", num), RecordTableEnumerator.b("㕄⑆㵈繊経", num)), ChartLinePatternType.MediumGray);
		spr\u1AA0.ᜅ.Add(new KeyValuePair<string, string>(RecordTableEnumerator.b("㙄⡆╈≊⥌", num), RecordTableEnumerator.b("㕄⑆㵈祊硌", num)), ChartLinePatternType.LightGray);
	}

	// Token: 0x060022AA RID: 8874 RVA: 0x001371EC File Offset: 0x001361EC
	public static void ᜀ(XlsWorkbook A_0)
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
		spr\u1AA0.ᜆ = A_0;
	}

	// Token: 0x060022AB RID: 8875 RVA: 0x00137230 File Offset: 0x00136230
	public static void ᜀ(XmlReader A_0, sprᮟ A_1, sprវ A_2, RelationsCollection A_3)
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
		spr\u1AA0.ᜀ(A_0, A_1, A_2, A_3, null);
	}

	// Token: 0x060022AC RID: 8876 RVA: 0x00137280 File Offset: 0x00136280
	public static void ᜀ(XmlReader A_0, sprᮟ A_1, sprវ A_2, RelationsCollection A_3, float? A_4)
	{
		int num = 3;
		for (;;)
		{
			IL_0009:
			int num2 = 9;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_004C;
				case 1:
					A_0.Read();
					num2 = 7;
					continue;
				case 2:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 8;
						continue;
					}
					if (true)
					{
					}
					spr\u1AA0.ᜀ(A_0, A_1, A_3, A_2, A_4);
					num2 = 5;
					continue;
				case 3:
					goto IL_00B7;
				case 4:
					if (!A_0.IsEmptyElement)
					{
						num2 = 1;
						continue;
					}
					goto IL_012D;
				case 5:
					goto IL_00B9;
				case 6:
					if (A_1 == null)
					{
						num2 = 3;
						continue;
					}
					num2 = 4;
					continue;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						goto IL_00B9;
					}
					break;
				case 8:
					goto IL_00D9;
				}
				if (A_0 == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 6;
				continue;
				IL_00B9:
				num2 = 2;
			}
		}
		IL_004C:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬸帺尼嬾⑀ㅂ", num));
		IL_00B7:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴸帺䔼䬾@ㅂ⁄♆", num));
		IL_00D9:
		IL_012D:
		A_0.Read();
	}

	// Token: 0x060022AD RID: 8877 RVA: 0x001373C4 File Offset: 0x001363C4
	public static void ᜀ(XmlReader A_0, sprᮟ A_1, RelationsCollection A_2, sprវ A_3, float? A_4)
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			int num2 = 4;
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
						goto IL_0267;
					case 1:
						num2 = 2;
						continue;
					case 2:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							if (true)
							{
							}
							num2 = 10;
							continue;
						}
						goto IL_01FF;
					}
					case 3:
						num2 = 0;
						continue;
					case 5:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("嬶堸䈺刼䨾㕀", num)))
						{
							num2 = 6;
							continue;
						}
						goto IL_0236;
					}
					case 6:
						num2 = 7;
						continue;
					case 7:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("䐶䤸欺似", num)))
						{
							num2 = 14;
							continue;
						}
						goto IL_01BB;
					}
					case 8:
						num2 = 16;
						continue;
					case 9:
						num2 = 5;
						continue;
					case 10:
						num2 = 13;
						continue;
					case 11:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("䌶䄸欺似", num)))
						{
							num2 = 8;
							continue;
						}
						((XlsChartTextArea)A_1).ParagraphType = ChartParagraphType.Default;
						num2 = 15;
						continue;
					}
					case 12:
						return;
					case 13:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("䌶䄸", num)))
						{
							num2 = 9;
							continue;
						}
						goto IL_024B;
					}
					case 14:
						goto IL_016F;
					case 15:
						goto IL_00F2;
					case 16:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("堶伸帺似匾\u2040㩂", num)))
						{
							num2 = 3;
							continue;
						}
						Stream stream = ShapeParser.ReadNodeAsStream(A_0);
						((XlsChartTextArea)A_1).OverlayStream = stream;
						num2 = 12;
						continue;
					}
					}
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 1;
						continue;
					}
					goto IL_02D6;
				}
				IL_016F:
				num2 = 11;
			}
			IL_00F2:
			spr\u2306 spr_u = A_3.\u1718();
			float? num3 = A_4;
			spr\u1AA0.ᜀ(A_0, A_1, spr_u, (num3 != null) ? new double?((double)num3.GetValueOrDefault()) : null);
			return;
			IL_01BB:
			IChartFrameFormat frameFormat = A_1.FrameFormat;
			spr\u1772 spr_u2 = new spr\u1A7B(frameFormat.Border as XlsChartBorder, frameFormat.Interior as XlsChartInterior, frameFormat.Fill as spr\u1C26, frameFormat.Shadow, frameFormat.Format3D);
			spr\u1AA0.ᜀ(A_0, spr_u2, A_3, A_2);
			return;
			IL_01FF:
			A_0.Skip();
			return;
			IL_0236:
			Stream stream2 = ShapeParser.ReadNodeAsStream(A_0);
			A_1.ᜀ(stream2);
			return;
			IL_024B:
			spr\u1AA0.ᜂ(A_0, A_1, A_3.\u1718(), A_4);
			return;
			IL_0267:
			goto IL_01FF;
			IL_02D6:
			A_0.Skip();
			return;
		}
		}
	}

	// Token: 0x060022AE RID: 8878 RVA: 0x001376B0 File Offset: 0x001366B0
	private static void ᜀ(XmlReader A_0, sprᮟ A_1, spr\u2306 A_2, double? A_3)
	{
		int num = 6;
		int num2 = 16;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 == null)
				{
					num2 = 12;
					continue;
				}
				num2 = 20;
				continue;
			case 1:
				goto IL_01C8;
			case 2:
				goto IL_0220;
			case 3:
				if (A_3 != null)
				{
					num2 = 7;
					continue;
				}
				goto IL_0220;
			case 4:
				goto IL_0254;
			case 5:
				goto IL_01CD;
			case 6:
				if (true)
				{
				}
				goto IL_017B;
			case 7:
				A_1.Size = A_3.Value;
				num2 = 2;
				continue;
			case 8:
				if (!(A_0.LocalName != RecordTableEnumerator.b("堻嬽☿၁ᑃ㑅", num)))
				{
					num2 = 21;
					continue;
				}
				A_0.Read();
				num2 = 5;
				continue;
			case 9:
				goto IL_01CD;
			case 10:
				num2 = 8;
				continue;
			case 11:
				if (A_0.LocalName != RecordTableEnumerator.b("䠻䘽ဿぁ", num))
				{
					A_0.Read();
					num2 = 18;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0254;
				default:
					if (false)
					{
					}
					num2 = 1;
					continue;
				}
				break;
			case 12:
				goto IL_014F;
			case 13:
				if (A_0.LocalName != RecordTableEnumerator.b("䠻䘽ဿぁ", num))
				{
					num2 = 10;
					continue;
				}
				goto IL_0154;
			case 14:
				goto IL_0113;
			case 15:
				if (A_0.NodeType != XmlNodeType.EndElement)
				{
					num2 = 22;
					continue;
				}
				goto IL_0154;
			case 17:
				goto IL_0083;
			case 18:
				goto IL_017B;
			case 19:
				if (A_0.LocalName == RecordTableEnumerator.b("堻嬽☿၁ᑃ㑅", num))
				{
					num2 = 4;
					continue;
				}
				goto IL_02EF;
			case 20:
				if (A_0.LocalName != RecordTableEnumerator.b("䠻䘽ဿぁ", num))
				{
					num2 = 14;
					continue;
				}
				A_0.Read();
				num2 = 9;
				continue;
			case 21:
				goto IL_0154;
			case 22:
				num2 = 13;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 17;
				continue;
			}
			num2 = 0;
			continue;
			IL_0154:
			num2 = 3;
			continue;
			IL_017B:
			num2 = 11;
			continue;
			IL_01CD:
			num2 = 15;
			continue;
			IL_0220:
			num2 = 19;
			continue;
			IL_0254:
			spr\u1AA0.ᜀ(A_0, A_1, A_2, null);
			num2 = 6;
		}
		IL_0083:
		throw new ArgumentNullException(RecordTableEnumerator.b("主嬽ℿ♁⅃㑅", num));
		IL_0113:
		throw new XmlException(RecordTableEnumerator.b("椻倽┿㩁㑃⍅⭇㹉⥋⩍灏⩑㥓㩕硗⹙㵛㥝", num));
		IL_014F:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠻嬽㠿㙁Ƀ⥅㩇❉ⵋ㩍\u244f㭑㩓ㅕ", num));
		IL_01C8:
		IL_02EF:
		A_0.Read();
	}

	// Token: 0x060022AF RID: 8879 RVA: 0x001379B4 File Offset: 0x001369B4
	public static string ᜄ(XmlReader A_0)
	{
		int num = 15;
		int num2 = 1;
		string value;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00BE;
				default:
					if (false)
					{
					}
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㍄♆╈", num)))
					{
						num2 = 4;
						continue;
					}
					goto IL_00B8;
				}
				break;
			case 2:
				goto IL_0040;
			case 3:
				goto IL_005B;
			case 4:
				value = A_0.Value;
				num2 = 3;
				continue;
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
		IL_0040:
		throw new ArgumentNullException(RecordTableEnumerator.b("㝄≆⡈⽊⡌㵎", num));
		IL_005B:
		goto IL_00BE;
		IL_00B8:
		throw new XmlException();
		IL_00BE:
		A_0.Read();
		return value;
	}

	// Token: 0x060022B0 RID: 8880 RVA: 0x00137A88 File Offset: 0x00136A88
	public static bool ᜃ(XmlReader A_0)
	{
		int num = 16;
		if (A_0 == null)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0050;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("㑅ⵇ⭉⡋⭍≏", num));
		}
		IL_0050:
		string text = spr\u1AA0.ᜄ(A_0);
		return XmlConvert.ToBoolean(text);
	}

	// Token: 0x060022B1 RID: 8881 RVA: 0x00137AF4 File Offset: 0x00136AF4
	public static int ᜂ(XmlReader A_0)
	{
		int num = 14;
		if (A_0 == null)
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
				throw new ArgumentNullException(RecordTableEnumerator.b("㙃⍅⥇⹉⥋㱍", num));
			}
		}
		string text = spr\u1AA0.ᜄ(A_0);
		return XmlConvert.ToInt32(text);
	}

	// Token: 0x060022B2 RID: 8882 RVA: 0x00137B60 File Offset: 0x00136B60
	public static double ᜁ(XmlReader A_0)
	{
		int num = 13;
		if (A_0 == null)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0050;
			}
			if (false)
			{
			}
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("ㅂ⁄♆ⵈ⹊㽌", num));
		}
		IL_0050:
		string text = spr\u1AA0.ᜄ(A_0);
		return XmlConvert.ToDouble(text);
	}

	// Token: 0x060022B3 RID: 8883 RVA: 0x00137BCC File Offset: 0x00136BCC
	public static void ᜀ(XmlReader A_0, XlsChartBorder A_1, spr\u2306 A_2)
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
		spr\u1AA0.ᜀ(A_0, A_1, false, A_2);
	}

	// Token: 0x060022B4 RID: 8884 RVA: 0x00137C10 File Offset: 0x00136C10
	public static void ᜀ(XmlReader A_0, IShapeFill A_1, spr\u2306 A_2)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			for (;;)
			{
				string text;
				XLSXGradientPattern xlsxgradientPattern;
				string text2;
				switch (num2)
				{
				case 1:
					goto IL_01FD;
				case 2:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("⁁⍃Յ⑇㡉", num)))
					{
						num2 = 26;
						continue;
					}
					A_0.Read();
					int num3;
					int num4;
					int num5;
					Color color = spr\u1AA0.ᜀ(A_0, out num3, out num4, out num5, A_2);
					A_1.BackColor = color;
					A_0.Read();
					num2 = 20;
					continue;
				}
				case 3:
					goto IL_01FD;
				case 4:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 27;
						continue;
					}
					A_0.Skip();
					num2 = 3;
					continue;
				case 5:
					A_0.Read();
					num2 = 19;
					continue;
				case 6:
					num2 = 22;
					continue;
				case 7:
					goto IL_0227;
				case 8:
					text = A_0.Value;
					goto IL_0284;
				case 9:
					if (!A_0.MoveToAttribute(RecordTableEnumerator.b("㉁㙃㕅㱇", num)))
					{
						num2 = 11;
						continue;
					}
					num2 = 8;
					continue;
				case 10:
					xlsxgradientPattern = XLSXGradientPattern.dashDnDiag;
					goto IL_0330;
				case 11:
					num2 = 29;
					continue;
				case 12:
					xlsxgradientPattern = (XLSXGradientPattern)Enum.Parse(typeof(XLSXGradientPattern), text2, false);
					goto IL_0330;
				case 13:
					goto IL_0222;
				case 14:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 6;
						continue;
					}
					goto IL_01E9;
				}
				case 15:
					if (A_0.LocalName != RecordTableEnumerator.b("㉁╃㉅㱇\u0c49╋≍㱏", num))
					{
						num2 = 25;
						continue;
					}
					num2 = 9;
					continue;
				case 16:
					goto IL_01FD;
				case 17:
					goto IL_01E9;
				case 18:
					num2 = 2;
					continue;
				case 19:
					goto IL_01FD;
				case 20:
					goto IL_01FD;
				case 21:
					if (text2 == null)
					{
						num2 = 7;
						continue;
					}
					num2 = 12;
					continue;
				case 22:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("⑁⍃Յ⑇㡉", num)))
					{
						num2 = 18;
						continue;
					}
					A_0.Read();
					int num3;
					int num4;
					int num5;
					Color color = spr\u1AA0.ᜀ(A_0, out num3, out num4, out num5, A_2);
					A_1.ForeColor = color;
					A_0.Read();
					num2 = 16;
					continue;
				}
				case 23:
					if (!A_0.IsEmptyElement)
					{
						num2 = 5;
						continue;
					}
					goto IL_03D9;
				case 24:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 13;
						continue;
					}
					num2 = 4;
					continue;
				case 25:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0227;
					default:
						goto IL_0176;
					}
					break;
				case 26:
					if (true)
					{
					}
					num2 = 17;
					continue;
				case 27:
					num2 = 14;
					continue;
				case 28:
					goto IL_00B6;
				case 29:
					text = null;
					goto IL_0284;
				}
				if (A_0 == null)
				{
					num2 = 28;
					continue;
				}
				num2 = 15;
				continue;
				IL_01E9:
				A_0.Skip();
				num2 = 1;
				continue;
				IL_01FD:
				num2 = 24;
				continue;
				IL_0227:
				num2 = 10;
				continue;
				IL_0284:
				text2 = text;
				num2 = 21;
				continue;
				IL_0330:
				XLSXGradientPattern xlsxgradientPattern2 = xlsxgradientPattern;
				GradientPatternType gradientPatternType = (GradientPatternType)xlsxgradientPattern2;
				A_1.Pattern = gradientPatternType;
				A_0.MoveToElement();
				num2 = 23;
			}
			IL_00B6:
			throw new ArgumentNullException(RecordTableEnumerator.b("ぁ⅃❅ⱇ⽉㹋", num));
			IL_0176:
			if (false)
			{
			}
			throw new XmlException(RecordTableEnumerator.b("ᝁ⩃⍅ぇ㩉⥋ⵍ\u244f㝑こ癕⁗㝙せ繝ᑟ\u0361\u0363䡥", num));
			IL_0222:
			IL_03D9:
			A_0.Read();
			return;
		}
		}
	}

	// Token: 0x060022B5 RID: 8885 RVA: 0x00138000 File Offset: 0x00137000
	public static void ᜀ(XmlReader A_0, XlsChartInterior A_1, spr\u2306 A_2, out int A_3)
	{
		int num = 14;
		if (A_1 == null)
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
				throw new ArgumentNullException(RecordTableEnumerator.b("ⵃ⡅㱇⽉㹋❍㽏⁑", num));
			}
		}
		spr\u1AA0.ᜀ(A_0, A_2, A_1.ForegroundColorObject, out A_3);
		A_1.UseDefaultFormat = false;
	}

	// Token: 0x060022B6 RID: 8886 RVA: 0x00138074 File Offset: 0x00137074
	public static void ᜀ(XmlReader A_0, XlsChartInterior A_1, spr\u2306 A_2)
	{
		int num = 8;
		if (A_1 == null)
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
				throw new ArgumentNullException(RecordTableEnumerator.b("圽⸿㙁⅃㑅ⅇ╉㹋", num));
			}
		}
		int num2;
		spr\u1AA0.ᜀ(A_0, A_2, A_1.ForegroundColorObject, out num2);
	}

	// Token: 0x060022B7 RID: 8887 RVA: 0x001380E0 File Offset: 0x001370E0
	internal static void ᜀ(XmlReader A_0, spr\u2306 A_1, OColor A_2)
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
		int num = 100000;
		spr\u1AA0.ᜀ(A_0, A_1, A_2, out num);
	}

	// Token: 0x060022B8 RID: 8888 RVA: 0x0013812C File Offset: 0x0013712C
	public static void ᜀ(XmlReader A_0, spr\u2306 A_1, OColor A_2, out int A_3)
	{
		int num = 5;
		int num2 = 13;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0150;
			case 1:
				goto IL_0173;
			case 2:
				num2 = 14;
				continue;
			case 3:
				num2 = 4;
				continue;
			case 4:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("䠺似堾⍀B⥄㕆", num)))
				{
					num2 = 18;
					continue;
				}
				goto IL_008C;
			}
			case 5:
				goto IL_0150;
			case 6:
				goto IL_0141;
			case 7:
				num2 = 9;
				continue;
			case 8:
				if (A_0.LocalName != RecordTableEnumerator.b("䠺刼匾⡀❂\u0344⹆╈❊", num))
				{
					num2 = 6;
					continue;
				}
				A_3 = 100000;
				num2 = 21;
				continue;
			case 9:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 3;
					continue;
				}
				goto IL_00F3;
			}
			case 10:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_008C;
				default:
					if (false)
					{
					}
					A_0.Read();
					num2 = 5;
					continue;
				}
				break;
			case 11:
				goto IL_0150;
			case 12:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 1;
					continue;
				}
				num2 = 20;
				continue;
			case 14:
				goto IL_00F3;
			case 15:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("䠺帼圾⑀⹂⁄ц╈㥊", num)))
				{
					num2 = 2;
					continue;
				}
				A_2.ᜀ(spr\u1AA0.ᜁ(A_0, out A_3, A_1));
				num2 = 17;
				continue;
			}
			case 16:
				goto IL_0150;
			case 17:
				goto IL_0150;
			case 18:
				num2 = 15;
				continue;
			case 19:
				goto IL_0087;
			case 20:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 7;
					continue;
				}
				A_0.Read();
				num2 = 0;
				continue;
			case 21:
				if (!A_0.IsEmptyElement)
				{
					num2 = 10;
					continue;
				}
				goto IL_02A1;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 19;
				continue;
			}
			num2 = 8;
			continue;
			IL_008C:
			int num3;
			int num4;
			A_2.ᜀ(spr\u1AA0.ᜁ(A_0, out A_3, out num3, out num4, A_1));
			num2 = 16;
			continue;
			IL_00F3:
			A_0.Skip();
			num2 = 11;
			continue;
			IL_0150:
			num2 = 12;
		}
		IL_0087:
		throw new ArgumentNullException(RecordTableEnumerator.b("䤺堼帾╀♂㝄", num));
		IL_0141:
		throw new XmlException(RecordTableEnumerator.b("渺匼娾㥀㍂⁄⑆㵈⹊⥌潎⥐㹒㥔睖ⵘ㩚㩜煞", num));
		IL_0173:
		IL_02A1:
		A_0.Read();
	}

	// Token: 0x060022B9 RID: 8889 RVA: 0x001383E4 File Offset: 0x001373E4
	public static Color ᜅ(XmlReader A_0, spr\u2306 A_1)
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
		int num;
		int num2;
		int num3;
		return spr\u1AA0.ᜁ(A_0, out num, out num2, out num3, A_1);
	}

	// Token: 0x060022BA RID: 8890 RVA: 0x0013842C File Offset: 0x0013742C
	public static Color ᜁ(XmlReader A_0, out int A_1, out int A_2, out int A_3, spr\u2306 A_4)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num2 = 20;
			Color color;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 3;
					continue;
				case 1:
				{
					if (A_0.LocalName != RecordTableEnumerator.b("㌿ぁ⍃⑅\u0b47♉㹋", num))
					{
						num2 = 16;
						continue;
					}
					bool isEmptyElement = A_0.IsEmptyElement;
					color = spr\u1D39.ᜂ;
					A_1 = 100000;
					A_2 = -1;
					A_3 = -1;
					num2 = 19;
					continue;
				}
				case 2:
					num2 = 28;
					continue;
				case 3:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 34;
						continue;
					}
					goto IL_023F;
				}
				case 4:
					goto IL_01A5;
				case 5:
					goto IL_01A5;
				case 6:
					A_0.Read();
					num2 = 17;
					continue;
				case 7:
					goto IL_00CA;
				case 8:
					goto IL_01A5;
				case 9:
					goto IL_023F;
				case 10:
					goto IL_01A5;
				case 11:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("ℿ⹁㑃⹅⥇", num)))
					{
						num2 = 25;
						continue;
					}
					A_1 = spr\u1AA0.ᜂ(A_0);
					num2 = 14;
					continue;
				}
				case 12:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_022E;
					default:
					{
						if (false)
						{
						}
						string value = A_0.Value;
						int num3 = int.Parse(value, NumberStyles.HexNumber, null);
						color = spr\u1D39.ᜀ(num3);
						num2 = 13;
						continue;
					}
					}
					break;
				case 13:
					A_0.MoveToElement();
					A_0.Read();
					num2 = 23;
					continue;
				case 14:
					goto IL_01A5;
				case 15:
					num2 = 21;
					continue;
				case 16:
					goto IL_0426;
				case 17:
					goto IL_026E;
				case 18:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("⤿ⱁ㉃Ņ⥇❉⅋⽍", num)))
					{
						num2 = 15;
						continue;
					}
					A_0.Skip();
					num2 = 31;
					continue;
				}
				case 19:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㘿⍁⡃", num)))
					{
						num2 = 12;
						continue;
					}
					goto IL_02B9;
				case 21:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("㐿⭁⩃㉅", num)))
					{
						num2 = 29;
						continue;
					}
					A_2 = spr\u1AA0.ᜂ(A_0);
					num2 = 22;
					continue;
				}
				case 22:
					goto IL_01A5;
				case 23:
				{
					bool isEmptyElement;
					if (!isEmptyElement)
					{
						goto IL_022E;
					}
					return color;
				}
				case 24:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("㌿⩁╃≅ⵇ", num)))
					{
						num2 = 32;
						continue;
					}
					A_3 = spr\u1AA0.ᜂ(A_0);
					num2 = 4;
					continue;
				}
				case 25:
					num2 = 27;
					continue;
				case 26:
					if (true)
					{
					}
					num2 = 18;
					continue;
				case 27:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("✿⍁⥃⭅⥇", num)))
					{
						num2 = 26;
						continue;
					}
					A_0.Skip();
					num2 = 10;
					continue;
				}
				case 28:
					goto IL_01A5;
				case 29:
					num2 = 24;
					continue;
				case 30:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 0;
						continue;
					}
					A_0.Skip();
					num2 = 8;
					continue;
				case 31:
					goto IL_01A5;
				case 32:
					num2 = 9;
					continue;
				case 33:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 6;
						continue;
					}
					num2 = 30;
					continue;
				case 34:
					num2 = 11;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 7;
					continue;
				}
				num2 = 1;
				continue;
				IL_01A5:
				num2 = 33;
				continue;
				IL_022E:
				num2 = 2;
				continue;
				IL_023F:
				color = spr\u1AA0.ᜀ(A_0, color, A_4, out A_1);
				num2 = 5;
			}
			IL_00CA:
			throw new ArgumentNullException(RecordTableEnumerator.b("㈿❁╃≅ⵇ㡉", num));
			IL_026E:
			return color;
			IL_02B9:
			throw new XmlException();
			IL_0426:
			throw new XmlException(RecordTableEnumerator.b("ᔿⱁ⅃㹅㡇⽉⽋⭍㑏牑ⱓ㭕㑗穙⡛㽝ݟ䱡", num));
		}
		}
	}

	// Token: 0x060022BB RID: 8891 RVA: 0x001388B8 File Offset: 0x001378B8
	public static Color ᜄ(XmlReader A_0, spr\u2306 A_1)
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
		int num;
		return spr\u1AA0.ᜁ(A_0, out num, A_1);
	}

	// Token: 0x060022BC RID: 8892 RVA: 0x001388FC File Offset: 0x001378FC
	public static Color ᜁ(XmlReader A_0, out int A_1, spr\u2306 A_2)
	{
		int num = 5;
		int num2 = 7;
		Color color;
		for (;;)
		{
			string text;
			switch (num2)
			{
			case 0:
				goto IL_0141;
			case 1:
				goto IL_0141;
			case 2:
				goto IL_0141;
			case 3:
				goto IL_0088;
			case 4:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䴺尼匾", num)))
				{
					num2 = 9;
					continue;
				}
				goto IL_00AB;
			case 5:
			{
				if (A_0.LocalName != RecordTableEnumerator.b("䠺帼圾⑀⹂⁄ц╈㥊", num))
				{
					num2 = 15;
					continue;
				}
				bool isEmptyElement = A_0.IsEmptyElement;
				A_1 = 100000;
				text = null;
				num2 = 4;
				continue;
			}
			case 6:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 10;
					continue;
				}
				A_0.Skip();
				num2 = 1;
				continue;
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_012A;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 8:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 11;
					continue;
				}
				num2 = 6;
				continue;
			case 9:
				text = A_0.Value;
				num2 = 13;
				continue;
			case 10:
				goto IL_012A;
			case 11:
				goto IL_0164;
			case 12:
			{
				bool isEmptyElement;
				if (!isEmptyElement)
				{
					num2 = 14;
					continue;
				}
				goto IL_01F3;
			}
			case 13:
				goto IL_00AB;
			case 14:
				A_0.Read();
				num2 = 0;
				continue;
			case 15:
				goto IL_010F;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			num2 = 5;
			continue;
			IL_00AB:
			color = A_2.ᜎ(text);
			A_0.MoveToElement();
			num2 = 12;
			continue;
			IL_012A:
			color = spr\u1AA0.ᜀ(A_0, color, A_2, out A_1);
			num2 = 2;
			continue;
			IL_0141:
			num2 = 8;
		}
		IL_0088:
		throw new ArgumentNullException();
		IL_010F:
		throw new XmlException(RecordTableEnumerator.b("渺匼娾㥀㍂⁄⑆㵈⹊⥌潎⥐㹒㥔睖ⵘ㩚㩜", num));
		IL_0164:
		IL_01F3:
		A_0.Read();
		return color;
	}

	// Token: 0x060022BD RID: 8893 RVA: 0x00138B04 File Offset: 0x00137B04
	internal static Color ᜀ(XmlReader A_0, out int A_1, spr\u2306 A_2)
	{
		int num = 6;
		int num2 = 14;
		Color color;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 12;
					continue;
				}
				A_0.Skip();
				num2 = 4;
				continue;
			case 1:
				goto IL_008B;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00E7;
				default:
					if (false)
					{
					}
					goto IL_014C;
				}
				break;
			case 3:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("倻弽㌿㙁\u0743⩅㩇", num)))
				{
					num2 = 10;
					continue;
				}
				color = spr\u1D39.ᜂ;
				num2 = 13;
				continue;
			case 4:
				goto IL_014C;
			case 5:
				if (!A_0.IsEmptyElement)
				{
					num2 = 15;
					continue;
				}
				goto IL_0212;
			case 6:
				goto IL_0177;
			case 7:
				goto IL_0110;
			case 8:
				goto IL_014C;
			case 9:
				goto IL_00E7;
			case 10:
			{
				string value = A_0.Value;
				int num3 = int.Parse(value, NumberStyles.HexNumber, null);
				color = spr\u1D39.ᜀ(num3);
				num2 = 1;
				continue;
			}
			case 11:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					if (true)
					{
					}
					num2 = 6;
					continue;
				}
				num2 = 0;
				continue;
			case 12:
				color = spr\u1AA0.ᜀ(A_0, color, A_2, out A_1);
				num2 = 8;
				continue;
			case 13:
				goto IL_008B;
			case 15:
				A_0.Read();
				num2 = 2;
				continue;
			case 16:
				goto IL_0068;
			}
			if (A_0 == null)
			{
				num2 = 16;
				continue;
			}
			num2 = 9;
			continue;
			IL_008B:
			A_0.MoveToElement();
			num2 = 5;
			continue;
			IL_00E7:
			if (A_0.LocalName != RecordTableEnumerator.b("伻䜽㌿Ł⡃㑅", num))
			{
				num2 = 7;
				continue;
			}
			A_1 = 100000;
			num2 = 3;
			continue;
			IL_014C:
			num2 = 11;
		}
		IL_0068:
		throw new ArgumentNullException();
		IL_0110:
		throw new XmlException(RecordTableEnumerator.b("椻倽┿㩁㑃⍅⭇㹉⥋⩍灏⩑㥓㩕硗⹙㵛㥝", num));
		IL_0177:
		IL_0212:
		A_0.Read();
		return color;
	}

	// Token: 0x060022BE RID: 8894 RVA: 0x00138D2C File Offset: 0x00137D2C
	private static Color ᜀ(XmlReader A_0, Color A_1, spr\u2306 A_2, out int A_3)
	{
		int num = 12;
		switch (0)
		{
		default:
			for (;;)
			{
				A_3 = 100000;
				int num2 = 10;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 7;
						continue;
					case 1:
						goto IL_0223;
					case 2:
						goto IL_00F3;
					case 3:
						goto IL_02C3;
					case 4:
						goto IL_030A;
					case 5:
						goto IL_00AE;
					case 6:
						goto IL_0148;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_030A;
						default:
							if (false)
							{
							}
							if (spr\u22D2.ᜎ == null)
							{
								num2 = 9;
								continue;
							}
							goto IL_00F8;
						}
						break;
					case 8:
						goto IL_00F8;
					case 9:
						spr\u22D2.ᜎ = new Dictionary<string, int>(6)
						{
							{
								RecordTableEnumerator.b("⹁ㅃ⭅Շ╉⡋", num),
								0
							},
							{
								RecordTableEnumerator.b("⹁ㅃ⭅\u0747ⱉ⩋", num),
								1
							},
							{
								RecordTableEnumerator.b("ㅁ╃㉅Շ╉⡋", num),
								2
							},
							{
								RecordTableEnumerator.b("㙁ⵃ⡅㱇", num),
								3
							},
							{
								RecordTableEnumerator.b("ㅁⱃ❅ⱇ⽉", num),
								4
							},
							{
								RecordTableEnumerator.b("⍁⡃㙅⁇⭉", num),
								5
							}
						};
						num2 = 8;
						continue;
					case 10:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 0;
							continue;
						}
						goto IL_0228;
					}
					case 11:
						goto IL_023A;
					case 12:
					{
						int num3;
						switch (num3)
						{
						case 0:
						{
							int num4 = spr\u1AA0.ᜂ(A_0);
							double num5;
							double num6;
							double num7;
							spr\u2306.ᜀ(A_1, out num5, out num6, out num7);
							num6 *= (double)num4 / 100000.0;
							A_1 = spr\u2306.ᜁ(num5, num6, num7);
							num2 = 14;
							continue;
						}
						case 1:
						{
							int num8 = spr\u1AA0.ᜂ(A_0);
							double num5;
							double num6;
							double num7;
							spr\u2306.ᜀ(A_1, out num5, out num6, out num7);
							num6 += (double)(255 * num8) / 100000.0;
							A_1 = spr\u2306.ᜁ(num5, num6, num7);
							num2 = 2;
							continue;
						}
						case 2:
						{
							int num9 = spr\u1AA0.ᜂ(A_0);
							double num5;
							double num6;
							double num7;
							spr\u2306.ᜀ(A_1, out num5, out num6, out num7);
							num7 *= (double)num9 / 100000.0;
							A_1 = spr\u2306.ᜁ(num5, num6, num7);
							num2 = 1;
							continue;
						}
						case 3:
						{
							double num10 = spr\u1AA0.ᜁ(A_0);
							A_1 = spr\u2306.ᜀ(A_1, num10);
							num2 = 5;
							continue;
						}
						case 4:
						{
							int num11 = spr\u1AA0.ᜂ(A_0);
							double num12 = (double)num11 / 100000.0;
							A_1 = A_2.ᜁ(A_1, num12);
							num2 = 3;
							continue;
						}
						case 5:
							A_3 = spr\u1AA0.ᜂ(A_0);
							num2 = 6;
							continue;
						default:
							num2 = 13;
							continue;
						}
						break;
					}
					case 13:
						num2 = 16;
						continue;
					case 14:
						return A_1;
					case 15:
					{
						string localName;
						int num3;
						if (spr\u22D2.ᜎ.TryGetValue(localName, out num3))
						{
							num2 = 4;
							continue;
						}
						goto IL_0228;
					}
					case 16:
						goto IL_0228;
					}
					break;
					IL_00F8:
					num2 = 15;
					continue;
					IL_0228:
					A_0.Skip();
					num2 = 11;
					continue;
					IL_030A:
					num2 = 12;
				}
			}
			IL_00AE:
			IL_00F3:
			IL_0148:
			IL_0223:
			IL_023A:
			return A_1;
			IL_02C3:
			if (true)
			{
			}
			return A_1;
		}
	}

	// Token: 0x060022BF RID: 8895 RVA: 0x00139080 File Offset: 0x00138080
	private static void ᜀ(XmlReader A_0, XlsChartBorder A_1, bool A_2, spr\u2306 A_3)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			int num2 = 8;
			for (;;)
			{
				bool flag;
				int num4;
				string text;
				switch (num2)
				{
				case 0:
					goto IL_0156;
				case 1:
					spr\u22D2.ᜏ = new Dictionary<string, int>(10)
					{
						{
							RecordTableEnumerator.b("圸吺笼嘾ⵀ⽂", num),
							0
						},
						{
							RecordTableEnumerator.b("䬸吺䠼儾╀", num),
							1
						},
						{
							RecordTableEnumerator.b("吸刺䤼娾㍀", num),
							2
						},
						{
							RecordTableEnumerator.b("嬸帺䬼娾ⵀ", num),
							3
						},
						{
							RecordTableEnumerator.b("䨸吺儼嘾╀Ղⱄ⭆╈", num),
							4
						},
						{
							RecordTableEnumerator.b("䤸䤺丼䬾Հ≂㙄⽆", num),
							5
						},
						{
							RecordTableEnumerator.b("䤸娺䤼䬾\u0740⩂⥄⭆", num),
							6
						},
						{
							RecordTableEnumerator.b("常䤺尼嬾\u0740⩂⥄⭆", num),
							7
						},
						{
							RecordTableEnumerator.b("儸帺尼嬾рⵂ⅄", num),
							8
						},
						{
							RecordTableEnumerator.b("䴸娺吼匾рⵂ⅄", num),
							9
						}
					};
					num2 = 22;
					continue;
				case 2:
				{
					if (A_0.LocalName != RecordTableEnumerator.b("唸唺", num))
					{
						num2 = 5;
						continue;
					}
					bool isEmptyElement = A_0.IsEmptyElement;
					num2 = 38;
					continue;
				}
				case 3:
				{
					KeyValuePair<string, string> keyValuePair;
					ChartLinePatternType chartLinePatternType;
					if (spr\u1AA0.ᜅ.TryGetValue(keyValuePair, out chartLinePatternType))
					{
						num2 = 25;
						continue;
					}
					goto IL_073C;
				}
				case 4:
					if (flag)
					{
						num2 = 18;
						continue;
					}
					goto IL_073C;
				case 5:
					goto IL_05B5;
				case 6:
					goto IL_065A;
				case 7:
					goto IL_0156;
				case 9:
					goto IL_00FA;
				case 10:
					goto IL_05C6;
				case 11:
					goto IL_0156;
				case 12:
					num2 = 20;
					continue;
				case 13:
					goto IL_0156;
				case 14:
					goto IL_0277;
				case 15:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 23;
						continue;
					}
					A_0.Skip();
					num2 = 32;
					continue;
				case 16:
					goto IL_0695;
				case 17:
					A_0.Read();
					num2 = 21;
					continue;
				case 18:
					A_1.Pattern = ChartLinePatternType.Solid;
					num2 = 30;
					continue;
				case 19:
					goto IL_021C;
				case 20:
					if (spr\u22D2.ᜏ == null)
					{
						num2 = 1;
						continue;
					}
					goto IL_027C;
				case 21:
					goto IL_0156;
				case 22:
					goto IL_027C;
				case 23:
					num2 = 26;
					continue;
				case 24:
				{
					bool isEmptyElement;
					if (!isEmptyElement)
					{
						num2 = 17;
						continue;
					}
					flag = true;
					A_1.UseDefaultLineColor = true;
					num2 = 39;
					continue;
				}
				case 25:
				{
					ChartLinePatternType chartLinePatternType;
					A_1.Pattern = chartLinePatternType;
					num2 = 14;
					continue;
				}
				case 26:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 12;
						continue;
					}
					goto IL_0399;
				}
				case 27:
					goto IL_0156;
				case 28:
					num2 = 16;
					continue;
				case 29:
				{
					int num3;
					switch (num3)
					{
					case 0:
						A_1.Pattern = ChartLinePatternType.None;
						A_0.Read();
						num2 = 44;
						continue;
					case 1:
						A_1.JoinType = XLSXBorderJoinType.Round;
						A_0.Read();
						num2 = 40;
						continue;
					case 2:
						A_1.JoinType = XLSXBorderJoinType.Mitter;
						A_0.Read();
						num2 = 43;
						continue;
					case 3:
						A_1.JoinType = XLSXBorderJoinType.Bevel;
						A_0.Read();
						num2 = 41;
						continue;
					case 4:
						A_1.OColor.AfterChange += A_1.ᜃ;
						spr\u1AA0.ᜀ(A_0, A_3, A_1.Color, out num4);
						A_1.Transparency = (double)(1f - (float)num4 / 100000f);
						A_1.OColor.AfterChange -= A_1.ᜃ;
						A_1.UseDefaultFormat = false;
						flag = true;
						num2 = 11;
						continue;
					case 5:
						text = spr\u1AA0.ᜄ(A_0);
						num2 = 7;
						continue;
					case 6:
						A_0.Skip();
						num2 = 0;
						continue;
					case 7:
					{
						A_1.UseDefaultFormat = false;
						GradientStops gradientStops = spr\u1AA0.ᜂ(A_0, A_3);
						spr\u1AA0.ᜀ(gradientStops, A_1.Fill);
						A_1.Fill.ᜀ(gradientStops);
						A_1.HasLineProperties = true;
						num2 = 27;
						continue;
					}
					case 8:
						if (true)
						{
						}
						A_0.Skip();
						num2 = 13;
						continue;
					case 9:
						A_0.Skip();
						num2 = 46;
						continue;
					default:
						num2 = 35;
						continue;
					}
					break;
				}
				case 30:
					if (text != null)
					{
						num2 = 36;
						continue;
					}
					goto IL_073C;
				case 31:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 28;
						continue;
					}
					num2 = 15;
					continue;
				case 32:
					goto IL_0156;
				case 33:
				{
					string localName;
					int num3;
					if (spr\u22D2.ᜏ.TryGetValue(localName, out num3))
					{
						num2 = 45;
						continue;
					}
					goto IL_0399;
				}
				case 34:
					Math.Round((double)int.Parse(A_0.Value) / 12700.0);
					A_1.LineWeightString = A_0.Value;
					A_1.Weight = ChartLineWeightType.Hairline;
					num2 = 37;
					continue;
				case 35:
					num2 = 10;
					continue;
				case 36:
				{
					KeyValuePair<string, string> keyValuePair = new KeyValuePair<string, string>(text, string.Empty);
					num2 = 3;
					continue;
				}
				case 37:
					goto IL_021C;
				case 38:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (A_0.MoveToAttribute(RecordTableEnumerator.b("丸", num)))
						{
							num2 = 34;
							continue;
						}
						A_1.Weight = ChartLineWeightType.Hairline;
						num2 = 19;
						continue;
					}
					break;
				case 39:
					goto IL_0695;
				case 40:
					goto IL_0156;
				case 41:
					goto IL_0156;
				case 42:
					if (A_1 == null)
					{
						num2 = 6;
						continue;
					}
					num2 = 2;
					continue;
				case 43:
					goto IL_0156;
				case 44:
					goto IL_0156;
				case 45:
					num2 = 29;
					continue;
				case 46:
					goto IL_0156;
				}
				IL_00E8:
				if (A_0 == null)
				{
					num2 = 9;
					continue;
				}
				num2 = 42;
				continue;
				goto IL_00E8;
				IL_0156:
				num2 = 31;
				continue;
				IL_021C:
				num4 = 100000;
				flag = false;
				text = null;
				num2 = 24;
				continue;
				IL_027C:
				num2 = 33;
				continue;
				IL_0695:
				num2 = 4;
			}
			IL_00FA:
			throw new ArgumentNullException(RecordTableEnumerator.b("䬸帺尼嬾⑀ㅂ", num));
			IL_0277:
			goto IL_073C;
			IL_0399:
			throw new NotImplementedException();
			IL_05B5:
			throw new XmlException(RecordTableEnumerator.b("永唺堼䜾ㅀ♂♄㍆ⱈ⽊浌㝎㱐㽒畔⍖㡘㱚", num));
			IL_05C6:
			goto IL_0399;
			IL_065A:
			throw new ArgumentNullException(RecordTableEnumerator.b("嬸吺似嬾⑀ㅂ", num));
			IL_073C:
			A_0.Read();
			return;
		}
		}
	}

	// Token: 0x060022C0 RID: 8896 RVA: 0x001397D0 File Offset: 0x001387D0
	public static void ᜀ(XmlReader A_0, IShapeFill A_1, RelationsCollection A_2, sprវ A_3)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			int num2 = 22;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0309;
					default:
						if (false)
						{
						}
						if (A_1 == null)
						{
							if (true)
							{
							}
							num2 = 12;
							continue;
						}
						num2 = 2;
						continue;
					}
					break;
				case 1:
				{
					string value = A_0.Value;
					sprᦨ sprᦨ = A_2[value];
					string text = A_2.ItemPath;
					int num3 = text.LastIndexOf('/');
					text = text.Substring(0, num3);
					num3 = text.LastIndexOf('/');
					text = text.Substring(0, num3);
					text = sprវ.ᜀ(text, sprᦨ.ᜂ());
					Image image = A_3.ᜋ(text);
					A_1.CustomPicture(image, RecordTableEnumerator.b("唻匽ℿ╁⅃", num));
					num2 = 13;
					continue;
				}
				case 2:
					if (A_0.LocalName != RecordTableEnumerator.b("帻刽⤿㉁Ƀ⽅⑇♉", num))
					{
						num2 = 24;
						continue;
					}
					A_0.Read();
					num2 = 8;
					continue;
				case 3:
					num2 = 23;
					continue;
				case 4:
					num2 = 25;
					continue;
				case 5:
					num2 = 20;
					continue;
				case 6:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 26;
						continue;
					}
					num2 = 17;
					continue;
				case 7:
					goto IL_0283;
				case 8:
					goto IL_0283;
				case 9:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("夻匽∿❁⁃", num), RecordTableEnumerator.b("吻䨽㐿㉁繃楅杇㥉⽋♍㕏㽑㕓╕癗㕙ⱛ㭝\u0e5f\u1a61\u0963\u0a65\u0e67թṫ\u036dᅯٱݳ塵\u1777ࡹ᭻兽\uef7f\ue481\ue283\uef85\ueb87\uef89좋\ue18d\uf38f\ue791煉\uf395\uf697\uee99뎛겝邟銡銣覥\udaa7쾩삫쾭쒯\udbb1\udbb3\ud8b5쮷특햻캽뎿", num)))
					{
						num2 = 1;
						continue;
					}
					goto IL_0378;
				case 10:
					goto IL_0283;
				case 11:
					num2 = 19;
					continue;
				case 12:
					goto IL_034B;
				case 13:
					goto IL_0378;
				case 14:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("伻䨽㈿❁ぃ╅⁇", num)))
					{
						num2 = 3;
						continue;
					}
					goto IL_026F;
				}
				case 15:
					goto IL_00A7;
				case 16:
					goto IL_0283;
				case 17:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 11;
						continue;
					}
					A_0.Skip();
					num2 = 16;
					continue;
				case 18:
					num2 = 14;
					continue;
				case 19:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 4;
						continue;
					}
					goto IL_026F;
				}
				case 20:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("䠻圽ⰿ❁", num)))
					{
						num2 = 18;
						continue;
					}
					(A_1 as spr\u1C26).ᜀ(true);
					A_0.Skip();
					num2 = 21;
					continue;
				}
				case 21:
					goto IL_0283;
				case 23:
					goto IL_026F;
				case 24:
					goto IL_0190;
				case 25:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("帻刽⤿㉁", num)))
					{
						num2 = 5;
						continue;
					}
					num2 = 9;
					continue;
				}
				case 26:
					goto IL_02A8;
				}
				if (A_0 == null)
				{
					num2 = 15;
					continue;
				}
				goto IL_0309;
				IL_026F:
				A_0.Skip();
				num2 = 10;
				continue;
				IL_0283:
				num2 = 6;
				continue;
				IL_0309:
				num2 = 0;
				continue;
				IL_0378:
				A_0.MoveToElement();
				A_0.Skip();
				num2 = 7;
			}
			IL_00A7:
			throw new ArgumentNullException(RecordTableEnumerator.b("主嬽ℿ♁⅃㑅", num));
			IL_0190:
			throw new XmlException(RecordTableEnumerator.b("椻倽┿㩁㑃⍅⭇㹉⥋⩍灏⩑㥓㩕硗⹙㵛㥝也", num));
			IL_02A8:
			A_0.Read();
			return;
			IL_034B:
			throw new ArgumentNullException(RecordTableEnumerator.b("搻刽㌿сⵃ⩅⑇", num));
		}
		}
	}

	// Token: 0x060022C1 RID: 8897 RVA: 0x00139BC4 File Offset: 0x00138BC4
	private static void ᜂ(XmlReader A_0, sprᮟ A_1, spr\u2306 A_2, float? A_3)
	{
		int num = 5;
		int num2 = 17;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0168;
			case 1:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 5;
					continue;
				}
				A_0.Skip();
				num2 = 8;
				continue;
			case 2:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 10;
					continue;
				}
				num2 = 1;
				continue;
			case 3:
				goto IL_0159;
			case 4:
				goto IL_007F;
			case 5:
				num2 = 7;
				continue;
			case 6:
				if (true)
				{
				}
				num2 = 20;
				continue;
			case 7:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 9;
					continue;
				}
				goto IL_012D;
			}
			case 8:
				goto IL_0168;
			case 9:
				num2 = 21;
				continue;
			case 10:
				goto IL_018B;
			case 11:
				goto IL_0168;
			case 12:
				goto IL_0168;
			case 13:
				goto IL_0128;
			case 14:
				num2 = 16;
				continue;
			case 15:
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_021E;
				default:
					if (false)
					{
					}
					num2 = 19;
					continue;
				}
				break;
			case 16:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("䠺䤼䴾ፀ♂⍄", num)))
				{
					num2 = 6;
					continue;
				}
				spr\u1AA0.ᜀ(A_0, A_1);
				num2 = 0;
				continue;
			}
			case 18:
				goto IL_0168;
			case 19:
				if (A_0.LocalName != RecordTableEnumerator.b("伺䔼", num))
				{
					num2 = 13;
					continue;
				}
				A_0.Read();
				num2 = 11;
				continue;
			case 20:
				goto IL_012D;
			case 21:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("䤺吼尾⥀", num)))
				{
					num2 = 14;
					continue;
				}
				spr\u1AA0.ᜁ(A_0, A_1, A_2, A_3);
				num2 = 18;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			num2 = 15;
			continue;
			IL_012D:
			A_0.Skip();
			num2 = 12;
			continue;
			IL_0168:
			num2 = 2;
		}
		IL_007F:
		throw new ArgumentNullException(RecordTableEnumerator.b("䤺堼帾╀♂㝄", num));
		IL_0128:
		goto IL_021E;
		IL_0159:
		throw new ArgumentNullException(RecordTableEnumerator.b("伺堼䜾㕀ɂ㝄≆⡈", num));
		IL_018B:
		A_0.Read();
		return;
		IL_021E:
		throw new XmlException(RecordTableEnumerator.b("渺匼娾㥀㍂⁄⑆㵈⹊⥌潎⥐㹒㥔睖ⵘ㩚㩜煞", num));
	}

	// Token: 0x060022C2 RID: 8898 RVA: 0x00139E6C File Offset: 0x00138E6C
	private static void ᜀ(XmlReader A_0, sprᮟ A_1)
	{
		int num = 10;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				if (true)
				{
				}
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 19;
					continue;
				}
				goto IL_00D0;
			}
			case 1:
				goto IL_0168;
			case 2:
				goto IL_018B;
			case 3:
				goto IL_0168;
			case 5:
				num2 = 0;
				continue;
			case 6:
				(A_1 as XlsChartTextArea).IsFormula = true;
				num2 = 21;
				continue;
			case 7:
				goto IL_013D;
			case 8:
				goto IL_0168;
			case 9:
			{
				string localName;
				if (localName == RecordTableEnumerator.b("☿", num))
				{
					num2 = 13;
					continue;
				}
				goto IL_00D0;
			}
			case 10:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 2;
					continue;
				}
				num2 = 17;
				continue;
			case 11:
				if (A_1 is XlsChartTextArea)
				{
					num2 = 6;
					continue;
				}
				num2 = 14;
				continue;
			case 12:
				goto IL_01EE;
			case 13:
				num2 = 11;
				continue;
			case 14:
				if (A_1 is XlsChartDataLabels)
				{
					num2 = 15;
					continue;
				}
				goto IL_01EE;
			case 15:
				(A_1 as XlsChartDataLabels).HasFormula = true;
				num2 = 12;
				continue;
			case 16:
				if (A_0.LocalName != RecordTableEnumerator.b("㌿㙁㙃ᑅⵇⱉ", num))
				{
					num2 = 7;
					continue;
				}
				A_0.Read();
				num2 = 18;
				continue;
			case 17:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 5;
					continue;
				}
				A_0.Skip();
				num2 = 1;
				continue;
			case 18:
				goto IL_0168;
			case 19:
				num2 = 9;
				continue;
			case 20:
				goto IL_007F;
			case 21:
				goto IL_01EE;
			}
			if (A_0 == null)
			{
				num2 = 20;
				continue;
			}
			num2 = 16;
			continue;
			IL_00D0:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_022B;
			default:
				if (false)
				{
				}
				A_0.Skip();
				num2 = 3;
				continue;
			}
			IL_0168:
			num2 = 10;
			continue;
			IL_01EE:
			A_1.Text = A_0.ReadElementContentAsString();
			num2 = 8;
		}
		IL_007F:
		goto IL_022B;
		IL_013D:
		throw new XmlException(RecordTableEnumerator.b("ᔿⱁ⅃㹅㡇⽉⽋㩍㕏㙑瑓⹕㕗㙙籛⩝şա䩣", num));
		IL_018B:
		A_0.Read();
		return;
		IL_022B:
		throw new ArgumentNullException(RecordTableEnumerator.b("㈿❁╃≅ⵇ㡉", num));
	}

	// Token: 0x060022C3 RID: 8899 RVA: 0x0013A118 File Offset: 0x00139118
	private static void ᜁ(XmlReader A_0, sprᮟ A_1, spr\u2306 A_2, float? A_3)
	{
		int num = 17;
		int num2 = 21;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_01BC;
			case 1:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 6;
					continue;
				}
				num2 = 23;
				continue;
			case 2:
				goto IL_01A9;
			case 3:
				num2 = 7;
				continue;
			case 4:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("╆♈⽊㑌\u1f4e⍐", num)))
				{
					num2 = 5;
					continue;
				}
				spr\u1AA0.ᜁ(A_0, A_1);
				num2 = 12;
				continue;
			}
			case 5:
				num2 = 20;
				continue;
			case 6:
				goto IL_01DF;
			case 7:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 8;
					continue;
				}
				goto IL_01A9;
			}
			case 8:
				num2 = 4;
				continue;
			case 9:
				goto IL_024E;
			case 10:
				goto IL_009E;
			case 11:
				num2 = 2;
				continue;
			case 12:
				goto IL_01BC;
			case 13:
				goto IL_01BC;
			case 14:
				goto IL_01BC;
			case 15:
				A_1.Text += '\n';
				num2 = 27;
				continue;
			case 16:
				goto IL_00E5;
			case 17:
				goto IL_033D;
			case 18:
				goto IL_01BC;
			case 19:
				num2 = 24;
				continue;
			case 20:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("⭆㩈㽊Ṍ㭎⡐㽒ご", num)))
				{
					num2 = 19;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01AF;
				default:
					if (false)
					{
					}
					spr\u1AA0.ᜀ(A_0, A_1);
					num2 = 14;
					continue;
				}
				break;
			}
			case 22:
				goto IL_01BC;
			case 23:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 3;
					continue;
				}
				if (true)
				{
				}
				A_0.Skip();
				num2 = 18;
				continue;
			case 24:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("㝆", num)))
				{
					num2 = 11;
					continue;
				}
				num2 = 26;
				continue;
			}
			case 25:
			{
				if (A_0.LocalName != RecordTableEnumerator.b("㕆⁈⡊╌", num))
				{
					num2 = 9;
					continue;
				}
				A_0.Read();
				bool flag = true;
				num2 = 13;
				continue;
			}
			case 26:
			{
				bool flag;
				if (!flag)
				{
					num2 = 15;
					continue;
				}
				flag = false;
				num2 = 16;
				continue;
			}
			case 27:
				goto IL_00E5;
			case 28:
				if (A_1 == null)
				{
					num2 = 17;
					continue;
				}
				num2 = 25;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 10;
				continue;
			}
			num2 = 28;
			continue;
			IL_00E5:
			spr\u1AA0.ᜀ(A_0, A_1, A_2, A_3);
			num2 = 0;
			continue;
			IL_01AF:
			num2 = 22;
			continue;
			IL_01A9:
			A_0.Skip();
			goto IL_01AF;
			IL_01BC:
			num2 = 1;
		}
		IL_009E:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕆ⱈ⩊⥌⩎⍐", num));
		IL_01DF:
		A_0.Read();
		return;
		IL_024E:
		throw new XmlException(RecordTableEnumerator.b("ቆ❈⹊㕌㽎㑐げ⅔㉖㵘筚╜㉞ൠ䍢ᅤ٦\u0e68䕪", num));
		IL_033D:
		throw new ArgumentNullException(RecordTableEnumerator.b("㍆ⱈ㍊㥌\u0e4e⍐㙒㑔", num));
	}

	// Token: 0x060022C4 RID: 8900 RVA: 0x0013A488 File Offset: 0x00139488
	private static void ᜁ(XmlReader A_0, IChartTextArea A_1)
	{
		int num = 18;
		int num2 = 4;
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
				num2 = 2;
				continue;
			case 1:
				goto IL_00C3;
			case 2:
				if (A_0.LocalName != RecordTableEnumerator.b("⩇╉⡋㝍O⁑", num))
				{
					num2 = 8;
					continue;
				}
				num2 = 5;
				continue;
			case 3:
				goto IL_00FD;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0107;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 5:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("㩇╉㡋", num)))
				{
					num2 = 6;
					continue;
				}
				goto IL_0160;
			case 6:
			{
				int num3 = XmlConvert.ToInt32(A_0.Value);
				A_1.TextRotationAngle = num3 / 60000;
				A_0.MoveToElement();
				num2 = 3;
				continue;
			}
			case 7:
				goto IL_0064;
			case 8:
				goto IL_00A8;
			}
			if (A_0 == null)
			{
				num2 = 7;
			}
			else
			{
				num2 = 0;
			}
		}
		IL_0064:
		goto IL_0107;
		IL_00A8:
		throw new XmlException(RecordTableEnumerator.b("ᵇ⑉⥋㙍⁏㝑㝓≕㵗㹙籛♝ൟ\u0e61䑣ብ१൩䉫", num));
		IL_00C3:
		throw new ArgumentNullException(RecordTableEnumerator.b("㱇⽉㑋㩍ᅏ⁑ㅓ㝕", num));
		IL_00FD:
		if (true)
		{
		}
		goto IL_0160;
		IL_0107:
		throw new ArgumentNullException(RecordTableEnumerator.b("㩇⽉ⵋ⩍㕏⁑", num));
		IL_0160:
		A_0.Skip();
	}

	// Token: 0x060022C5 RID: 8901 RVA: 0x0013A5FC File Offset: 0x001395FC
	private static void ᜀ(XmlReader A_0, IChartTextArea A_1)
	{
		int num = 16;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_003F;
			case 1:
				goto IL_00F7;
			case 2:
				if (true)
				{
				}
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				num2 = 4;
				continue;
			case 3:
				goto IL_0079;
			case 4:
				if (A_0.LocalName != RecordTableEnumerator.b("⩅㭇㹉Ὃ㩍⥏㹑ㅓ", num))
				{
					num2 = 3;
					continue;
				}
				goto IL_00F9;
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
		IL_003F:
		goto IL_008F;
		IL_0079:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_008F:
			throw new ArgumentNullException(RecordTableEnumerator.b("㑅ⵇ⭉⡋⭍≏", num));
		default:
			if (false)
			{
			}
			throw new XmlException(RecordTableEnumerator.b("ፅ♇⽉㑋㹍㕏ㅑ⁓㍕㱗穙\u245b㍝\u0c5f䉡\u1063ݥཧ䑩", num));
		}
		IL_00F7:
		throw new ArgumentNullException(RecordTableEnumerator.b("㉅ⵇ㉉㡋ཌྷ≏㝑㕓", num));
		IL_00F9:
		A_0.Skip();
	}

	// Token: 0x060022C6 RID: 8902 RVA: 0x0013A708 File Offset: 0x00139708
	private static void ᜀ(XmlReader A_0, sprᮟ A_1, spr\u2306 A_2, float? A_3)
	{
		int num = 10;
		int num2 = 19;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				if (A_0.LocalName != RecordTableEnumerator.b("〿", num))
				{
					num2 = 23;
					continue;
				}
				A_0.Read();
				TextSettings textSettings = null;
				List<sprᜰ.ᜀ> list = null;
				num2 = 17;
				continue;
			}
			case 1:
				num2 = 12;
				continue;
			case 2:
				goto IL_01CF;
			case 3:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("〿ቁ㙃", num)))
				{
					num2 = 11;
					continue;
				}
				TextSettings textSettings = spr\u1AA0.ᜁ(A_0, A_2, A_3);
				num2 = 20;
				continue;
			}
			case 4:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 24;
					continue;
				}
				num2 = 7;
				continue;
			case 5:
				if (A_1 == null)
				{
					num2 = 21;
					continue;
				}
				num2 = 0;
				continue;
			case 6:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					if (true)
					{
					}
					num2 = 9;
					continue;
				}
				goto IL_0107;
			}
			case 7:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 13;
					continue;
				}
				A_0.Skip();
				num2 = 10;
				continue;
			case 8:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("㈿", num)))
				{
					num2 = 18;
					continue;
				}
				TextSettings textSettings;
				List<sprᜰ.ᜀ> list = spr\u1AA0.ᜀ(A_0, A_1, A_2, textSettings, list);
				num2 = 2;
				continue;
			}
			case 9:
				num2 = 3;
				continue;
			case 10:
				goto IL_01CF;
			case 11:
				num2 = 8;
				continue;
			case 12:
				if ((A_1 as XlsChartTextArea).ChartAlRuns != null)
				{
					num2 = 15;
					continue;
				}
				goto IL_01CF;
			case 13:
				num2 = 6;
				continue;
			case 14:
				goto IL_008F;
			case 15:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0102;
				default:
				{
					if (false)
					{
					}
					List<sprᜰ.ᜀ> list = new List<sprᜰ.ᜀ>((A_1 as XlsChartTextArea).ChartAlRuns.ᜀ());
					num2 = 22;
					continue;
				}
				}
				break;
			case 16:
				goto IL_0107;
			case 17:
				if (A_1 is XlsChartTextArea)
				{
					num2 = 1;
					continue;
				}
				goto IL_01CF;
			case 18:
				num2 = 16;
				continue;
			case 20:
				goto IL_01CF;
			case 21:
				goto IL_0136;
			case 22:
				goto IL_01CF;
			case 23:
				goto IL_0102;
			case 24:
				goto IL_01EF;
			case 25:
				goto IL_01CF;
			}
			if (A_0 == null)
			{
				num2 = 14;
				continue;
			}
			num2 = 5;
			continue;
			IL_0107:
			A_0.Skip();
			num2 = 25;
			continue;
			IL_01CF:
			num2 = 4;
		}
		IL_008F:
		throw new ArgumentNullException(RecordTableEnumerator.b("㈿❁╃≅ⵇ㡉", num));
		IL_0102:
		throw new XmlException(RecordTableEnumerator.b("ᔿⱁ⅃㹅㡇⽉⽋㩍㕏㙑瑓⹕㕗㙙籛⩝şա䩣", num));
		IL_0136:
		throw new ArgumentNullException(RecordTableEnumerator.b("㐿❁㱃㉅\u0947㡉⥋⽍", num));
		IL_01EF:
		A_0.Read();
	}

	// Token: 0x060022C7 RID: 8903 RVA: 0x0013AA24 File Offset: 0x00139A24
	private static TextSettings ᜁ(XmlReader A_0, spr\u2306 A_1, float? A_2)
	{
		int num = 13;
		int num2 = 10;
		TextSettings textSettings;
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				textSettings = spr\u1AA0.ᜀ(A_0, A_1, A_2);
				num2 = 3;
				continue;
			case 1:
				goto IL_0157;
			case 2:
				num2 = 5;
				continue;
			case 3:
				goto IL_0111;
			case 4:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 2;
					continue;
				}
				A_0.Skip();
				num2 = 11;
				continue;
			case 5:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 13;
					continue;
				}
				goto IL_006E;
			}
			case 6:
				goto IL_0111;
			case 7:
				if (!A_0.IsEmptyElement)
				{
					num2 = 15;
					continue;
				}
				goto IL_01B9;
			case 8:
				goto IL_0111;
			case 9:
			{
				string localName;
				if (localName == RecordTableEnumerator.b("❂⁄ⅆᭈᭊ㽌", num))
				{
					num2 = 0;
					continue;
				}
				goto IL_006E;
			}
			case 11:
				goto IL_0111;
			case 12:
				goto IL_006C;
			case 13:
				num2 = 9;
				continue;
			case 14:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					goto IL_014C;
				}
				num2 = 4;
				continue;
			case 15:
				A_0.Read();
				num2 = 6;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 12;
				continue;
			}
			textSettings = null;
			num2 = 7;
			continue;
			IL_006E:
			A_0.Skip();
			num2 = 8;
			continue;
			IL_0111:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_014C:
				num2 = 1;
				break;
			default:
				if (false)
				{
				}
				num2 = 14;
				break;
			}
		}
		IL_006C:
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅂ⁄♆ⵈ⹊㽌", num));
		IL_0157:
		IL_01B9:
		A_0.Read();
		return textSettings;
	}

	// Token: 0x060022C8 RID: 8904 RVA: 0x0013ABF4 File Offset: 0x00139BF4
	internal static TextSettings ᜃ(XmlReader A_0, spr\u2306 A_1)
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
		return spr\u1AA0.ᜀ(A_0, A_1, null);
	}

	// Token: 0x060022C9 RID: 8905 RVA: 0x0013AC40 File Offset: 0x00139C40
	internal static TextSettings ᜀ(XmlReader A_0, spr\u2306 A_1, float? A_2)
	{
		int num = 5;
		int num2 = 25;
		TextSettings textSettings;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 31;
					continue;
				}
				A_0.Skip();
				if (true)
				{
				}
				num2 = 32;
				continue;
			case 1:
				if (!A_0.IsEmptyElement)
				{
					num2 = 34;
					continue;
				}
				goto IL_04E1;
			case 2:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䠺䜼", num)))
				{
					num2 = 29;
					continue;
				}
				goto IL_0410;
			case 3:
				goto IL_03AF;
			case 4:
				num2 = 33;
				continue;
			case 5:
				goto IL_0340;
			case 6:
				goto IL_0250;
			case 7:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("伺䐼伾⑀╂⑄⑆ⱈ", num)))
				{
					num2 = 12;
					continue;
				}
				goto IL_0127;
			case 8:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("刺", num)))
				{
					num2 = 22;
					continue;
				}
				goto IL_029D;
			case 9:
				goto IL_0410;
			case 10:
				goto IL_022D;
			case 11:
				goto IL_0127;
			case 12:
			{
				textSettings.ActualFontName = A_0.Value;
				string text = spr\u1AA0.ᜁ(A_0.Value.ToString());
				textSettings.FontName = text;
				num2 = 11;
				continue;
			}
			case 13:
				textSettings.Bold = new bool?(XmlConvert.ToBoolean(A_0.Value));
				num2 = 23;
				continue;
			case 14:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("夺", num)))
				{
					num2 = 13;
					continue;
				}
				goto IL_02DB;
			case 15:
				goto IL_022D;
			case 16:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 6;
					continue;
				}
				num2 = 0;
				continue;
			case 17:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("场尼儾♀", num)))
				{
					num2 = 37;
					continue;
				}
				goto IL_03AF;
			case 18:
				num2 = 5;
				continue;
			case 19:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䠺䤼䴾⡀⡂⁄", num)))
				{
					num2 = 21;
					continue;
				}
				goto IL_0255;
			case 20:
				goto IL_0255;
			case 21:
				textSettings.Striked = new bool?(A_0.Value != RecordTableEnumerator.b("唺刼氾㕀ㅂⱄⱆⱈ", num));
				num2 = 20;
				continue;
			case 22:
				textSettings.Italic = new bool?(XmlConvert.ToBoolean(A_0.Value));
				num2 = 28;
				continue;
			case 23:
				goto IL_02DB;
			case 24:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 4;
					continue;
				}
				goto IL_0340;
			}
			case 26:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("䠺刼匾⡀❂\u0344⹆╈❊", num)))
				{
					num2 = 18;
					continue;
				}
				spr\u1AA0.ᜀ(A_0, textSettings, A_1);
				num2 = 27;
				continue;
			}
			case 27:
				goto IL_022D;
			case 28:
				goto IL_029D;
			case 29:
				textSettings.FontSize = new float?(XmlConvert.ToSingle(A_0.Value) / 100f);
				num2 = 9;
				continue;
			case 30:
				goto IL_040B;
			case 31:
				num2 = 24;
				continue;
			case 32:
				goto IL_022D;
			case 33:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("场尼䬾⡀ⵂ", num)))
				{
					num2 = 30;
					continue;
				}
				textSettings.HasLatin = new bool?(true);
				num2 = 7;
				continue;
			}
			case 34:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_040B;
				default:
					if (false)
					{
					}
					A_0.Read();
					num2 = 10;
					continue;
				}
				break;
			case 35:
				goto IL_00C5;
			case 36:
				goto IL_022D;
			case 37:
				textSettings.Language = A_0.Value;
				num2 = 3;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 35;
				continue;
			}
			textSettings = new TextSettings();
			textSettings.FontSize = A_2;
			num2 = 14;
			continue;
			IL_0127:
			A_0.MoveToElement();
			A_0.Skip();
			num2 = 15;
			continue;
			IL_022D:
			num2 = 16;
			continue;
			IL_0255:
			num2 = 17;
			continue;
			IL_029D:
			num2 = 2;
			continue;
			IL_02DB:
			num2 = 8;
			continue;
			IL_0340:
			A_0.Skip();
			num2 = 36;
			continue;
			IL_03AF:
			A_0.MoveToElement();
			num2 = 1;
			continue;
			IL_040B:
			num2 = 26;
			continue;
			IL_0410:
			num2 = 19;
		}
		IL_00C5:
		throw new ArgumentNullException(RecordTableEnumerator.b("䤺堼帾╀♂㝄", num));
		IL_0250:
		IL_04E1:
		A_0.Read();
		return textSettings;
	}

	// Token: 0x060022CA RID: 8906 RVA: 0x0013B138 File Offset: 0x0013A138
	internal static string ᜁ(string A_0)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			XlsFont xlsFont;
			for (;;)
			{
				xlsFont = null;
				int num2 = 4;
				for (;;)
				{
					string[] array;
					switch (num2)
					{
					case 0:
					{
						string text;
						if ((text = array[1]) != null)
						{
							num2 = 8;
							continue;
						}
						goto IL_01F5;
					}
					case 1:
						if (true)
						{
						}
						num2 = 10;
						continue;
					case 2:
					{
						string text;
						if (!(text == RecordTableEnumerator.b("刽㐿", num)))
						{
							num2 = 17;
							continue;
						}
						spr\u1AA0.ᜆ.MajorFonts.TryGetValue(RecordTableEnumerator.b("刽㐿", num), out xlsFont);
						num2 = 3;
						continue;
					}
					case 3:
						goto IL_00D1;
					case 4:
						if (!(A_0 == RecordTableEnumerator.b("ᔽⴿ⡁楃⩅㱇", num)))
						{
							num2 = 16;
							continue;
						}
						goto IL_012F;
					case 5:
						num2 = 0;
						continue;
					case 6:
						num2 = 9;
						continue;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A0;
						default:
						{
							if (false)
							{
							}
							string text;
							if (!(text == RecordTableEnumerator.b("崽㌿", num)))
							{
								num2 = 6;
								continue;
							}
							spr\u1AA0.ᜆ.MajorFonts.TryGetValue(RecordTableEnumerator.b("崽㌿", num), out xlsFont);
							num2 = 15;
							continue;
						}
						}
						break;
					case 8:
						num2 = 2;
						continue;
					case 9:
						goto IL_01F3;
					case 10:
						if (A_0 == RecordTableEnumerator.b("ᔽⴿ⡁楃⍅⥇", num))
						{
							num2 = 14;
							continue;
						}
						return A_0;
					case 11:
						goto IL_0291;
					case 12:
						num2 = 7;
						continue;
					case 13:
						if (array[0] == RecordTableEnumerator.b("ᔽⴿ⡁", num))
						{
							num2 = 5;
							continue;
						}
						goto IL_01F5;
					case 14:
						goto IL_012F;
					case 15:
						goto IL_01A7;
					case 16:
						goto IL_00A0;
					case 17:
						num2 = 19;
						continue;
					case 18:
						if (!(A_0 == RecordTableEnumerator.b("ᔽⴿ⡁楃╅㭇", num)))
						{
							num2 = 1;
							continue;
						}
						goto IL_012F;
					case 19:
					{
						string text;
						if (!(text == RecordTableEnumerator.b("嬽ℿ", num)))
						{
							num2 = 12;
							continue;
						}
						spr\u1AA0.ᜆ.MajorFonts.TryGetValue(RecordTableEnumerator.b("嬽ℿ", num), out xlsFont);
						num2 = 11;
						continue;
					}
					}
					break;
					IL_00A0:
					num2 = 18;
					continue;
					IL_012F:
					array = A_0.Split(new char[] { '-' });
					num2 = 13;
				}
			}
			IL_00D1:
			IL_01A7:
			IL_01F3:
			IL_01F5:
			return xlsFont.FontName;
			IL_0291:
			goto IL_01F5;
		}
		}
	}

	// Token: 0x060022CB RID: 8907 RVA: 0x0013B438 File Offset: 0x0013A438
	private static void ᜀ(XmlReader A_0, TextSettings A_1, spr\u2306 A_2)
	{
		int num = 7;
		int num2 = 11;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00B6;
			case 1:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 10;
					continue;
				}
				goto IL_0066;
			}
			case 2:
				goto IL_00B6;
			case 3:
				A_1.FontColor = new Color?(spr\u1AA0.ᜅ(A_0, A_2));
				num2 = 13;
				continue;
			case 4:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					goto IL_00CB;
				}
				num2 = 5;
				continue;
			case 5:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 7;
					continue;
				}
				A_0.Skip();
				num2 = 2;
				continue;
			case 6:
				if (true)
				{
				}
				A_0.Read();
				num2 = 0;
				continue;
			case 7:
				num2 = 1;
				continue;
			case 8:
				goto IL_00D6;
			case 9:
				goto IL_00B6;
			case 10:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00CB;
				default:
					if (false)
					{
					}
					num2 = 12;
					continue;
				}
				break;
			case 12:
			{
				string localName;
				if (localName == RecordTableEnumerator.b("丼䴾♀⅂ل⭆㭈", num))
				{
					num2 = 3;
					continue;
				}
				goto IL_0066;
			}
			case 13:
				goto IL_00B6;
			}
			if (!A_0.IsEmptyElement)
			{
				num2 = 6;
				continue;
			}
			break;
			IL_0066:
			A_0.Skip();
			num2 = 9;
			continue;
			IL_00B6:
			num2 = 4;
			continue;
			IL_00CB:
			num2 = 8;
		}
		IL_00D6:
		A_0.Read();
	}

	// Token: 0x060022CC RID: 8908 RVA: 0x0013B5D8 File Offset: 0x0013A5D8
	private static List<sprᜰ.ᜀ> ᜀ(XmlReader A_0, sprᮟ A_1, spr\u2306 A_2, TextSettings A_3, List<sprᜰ.ᜀ> A_4)
	{
		int num = 0;
		int num2 = 28;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 30;
				continue;
			case 1:
				if (A_4 != null)
				{
					num2 = 21;
					continue;
				}
				goto IL_01E4;
			case 2:
				goto IL_0279;
			case 3:
				num2 = 24;
				continue;
			case 4:
				(A_1 as XlsChartTextArea).ChartAlRuns.ᜀ(A_4.ToArray());
				num2 = 26;
				continue;
			case 5:
				if (A_1 == null)
				{
					num2 = 12;
					continue;
				}
				num2 = 8;
				continue;
			case 6:
			{
				ushort num3 = (ushort)A_1.Text.Length;
				num2 = 27;
				continue;
			}
			case 7:
				if (A_1 is XlsChartTextArea)
				{
					num2 = 25;
					continue;
				}
				goto IL_01E4;
			case 8:
				if (A_0.LocalName != RecordTableEnumerator.b("䐵", num))
				{
					goto IL_026E;
				}
				A_0.Read();
				spr\u1AA0.ᜀ(A_1, A_3);
				num2 = 14;
				continue;
			case 9:
				if (A_1.Text != null)
				{
					num2 = 6;
					continue;
				}
				goto IL_00AE;
			case 10:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("䐵样䠹", num)))
				{
					num2 = 3;
					continue;
				}
				spr\u1AA0.ᜀ(A_0, A_1, A_2, A_3);
				num2 = 22;
				continue;
			}
			case 11:
				goto IL_01D1;
			case 12:
				goto IL_0391;
			case 13:
				goto IL_0207;
			case 14:
				goto IL_01E4;
			case 15:
				num2 = 10;
				continue;
			case 16:
				num2 = 11;
				continue;
			case 17:
				if ((A_1 as XlsChartTextArea).ChartAlRuns != null)
				{
					num2 = 4;
					continue;
				}
				goto IL_01E4;
			case 18:
				goto IL_01E4;
			case 19:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 13;
					continue;
				}
				num2 = 20;
				continue;
			case 20:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 0;
					continue;
				}
				A_0.Skip();
				num2 = 18;
				continue;
			case 21:
			{
				ushort num3;
				A_4.Add(new sprᜰ.ᜀ(num3, (ushort)A_1.Font.Index));
				num2 = 7;
				continue;
			}
			case 22:
				goto IL_01E4;
			case 23:
				goto IL_01E4;
			case 24:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("䈵", num)))
				{
					num2 = 16;
					continue;
				}
				ushort num3 = 0;
				num2 = 9;
				continue;
			}
			case 25:
				num2 = 17;
				continue;
			case 26:
				goto IL_01E4;
			case 27:
				goto IL_00AE;
			case 29:
				goto IL_00A9;
			case 30:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 15;
					continue;
				}
				goto IL_01D1;
			}
			}
			if (A_0 == null)
			{
				num2 = 29;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_026E;
			default:
				if (false)
				{
				}
				num2 = 5;
				continue;
			}
			IL_00AE:
			A_1.Text += A_0.ReadElementContentAsString();
			num2 = 1;
			continue;
			IL_01D1:
			A_0.Skip();
			num2 = 23;
			continue;
			IL_01E4:
			num2 = 19;
			continue;
			IL_026E:
			num2 = 2;
		}
		IL_00A9:
		throw new ArgumentNullException(RecordTableEnumerator.b("䐵崷嬹堻嬽㈿", num));
		IL_0207:
		A_0.Read();
		return A_4;
		IL_0279:
		if (true)
		{
		}
		throw new XmlException(RecordTableEnumerator.b("挵嘷弹䐻丽┿⅁ぃ⍅ⱇ橉㑋⍍㱏牑⁓㝕㽗瑙", num));
		IL_0391:
		throw new ArgumentNullException(RecordTableEnumerator.b("䈵崷䈹䠻缽㈿❁╃", num));
	}

	// Token: 0x060022CD RID: 8909 RVA: 0x0013B9AC File Offset: 0x0013A9AC
	public static void ᜀ(XmlReader A_0, sprᮟ A_1, spr\u2306 A_2, TextSettings A_3)
	{
		int num = 6;
		int num2 = 38;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_05B6;
			case 1:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("帻", num)))
				{
					num2 = 31;
					continue;
				}
				goto IL_0254;
			case 2:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("唻", num)))
				{
					num2 = 26;
					continue;
				}
				goto IL_0376;
			case 3:
				if (!A_0.IsEmptyElement)
				{
					num2 = 23;
					continue;
				}
				goto IL_06A3;
			case 4:
				goto IL_00FD;
			case 5:
				A_1.Underline = FontUnderlineType.Double;
				num2 = 6;
				continue;
			case 6:
				goto IL_0227;
			case 7:
				goto IL_0211;
			case 8:
				if (A_1 is XlsChartTextArea)
				{
					num2 = 41;
					continue;
				}
				goto IL_02D1;
			case 9:
				goto IL_0227;
			case 10:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("倻弽㐿⭁⩃", num)))
				{
					num2 = 35;
					continue;
				}
				A_1.Font.HasLatin = true;
				num2 = 13;
				continue;
			}
			case 11:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 24;
					continue;
				}
				num2 = 48;
				continue;
			case 12:
				goto IL_03DB;
			case 13:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䠻䜽〿❁≃❅⭇⽉", num)))
				{
					num2 = 15;
					continue;
				}
				goto IL_0181;
			case 14:
				if (A_0.Value == RecordTableEnumerator.b("伻倽✿", num))
				{
					num2 = 34;
					continue;
				}
				num2 = 28;
				continue;
			case 15:
				A_1.Font.ActualFontName = A_0.Value;
				A_1.FontName = spr\u1AA0.ᜁ(A_0.Value);
				A_0.MoveToElement();
				num2 = 37;
				continue;
			case 16:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("倻弽⸿╁", num)))
				{
					num2 = 32;
					continue;
				}
				goto IL_014D;
			case 17:
				num2 = 46;
				continue;
			case 18:
				num2 = 7;
				continue;
			case 19:
				num2 = 14;
				continue;
			case 20:
				num2 = 10;
				continue;
			case 21:
			{
				XlsFont xlsFont;
				A_1.FontName = xlsFont.FontName;
				num2 = 25;
				continue;
			}
			case 22:
			{
				XlsFont xlsFont;
				if (spr\u1AA0.ᜆ.MinorFonts.TryGetValue(RecordTableEnumerator.b("倻弽㐿⭁⩃", num), out xlsFont))
				{
					num2 = 21;
					continue;
				}
				goto IL_014D;
			}
			case 23:
				A_0.Read();
				num2 = 44;
				continue;
			case 24:
				goto IL_02F4;
			case 25:
				goto IL_014D;
			case 26:
				A_1.IsItalic = XmlConvert.ToBoolean(A_0.Value);
				num2 = 49;
				continue;
			case 27:
				goto IL_05C7;
			case 28:
				if (A_0.Value == RecordTableEnumerator.b("堻尽ⰿ", num))
				{
					num2 = 5;
					continue;
				}
				goto IL_0227;
			case 29:
				goto IL_02D1;
			case 30:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("伻䐽", num)))
				{
					num2 = 42;
					continue;
				}
				goto IL_03DB;
			case 31:
				A_1.IsBold = XmlConvert.ToBoolean(A_0.Value);
				num2 = 47;
				continue;
			case 32:
			{
				A_1.Font.Language = A_0.Value;
				XlsFont xlsFont = null;
				num2 = 22;
				continue;
			}
			case 33:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("伻䨽㈿⭁⽃⍅", num)))
				{
					num2 = 50;
					continue;
				}
				goto IL_040F;
			case 34:
				A_1.Underline = FontUnderlineType.Single;
				num2 = 9;
				continue;
			case 35:
				num2 = 45;
				continue;
			case 36:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䤻", num)))
				{
					num2 = 19;
					continue;
				}
				goto IL_0227;
			case 37:
				goto IL_0181;
			case 39:
				goto IL_040F;
			case 40:
				goto IL_02D1;
			case 41:
				if (true)
				{
				}
				(A_1 as XlsChartTextArea).IsAutoColor = false;
				num2 = 51;
				continue;
			case 42:
				A_1.Size = (double)int.Parse(A_0.Value) / 100.0;
				num2 = 12;
				continue;
			case 43:
				goto IL_02D1;
			case 44:
				goto IL_02D1;
			case 45:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("伻儽ⰿ⭁⁃Eⅇ♉⁋", num)))
				{
					num2 = 18;
					continue;
				}
				OColor ocolor = A_1.ᜀ();
				spr\u1AA0.ᜀ(A_0, A_2, ocolor);
				A_1.Color = ocolor.ᜁ(A_2.ᜁ().Workbook);
				num2 = 8;
				continue;
			}
			case 46:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 20;
					continue;
				}
				goto IL_0211;
			}
			case 47:
				goto IL_0254;
			case 48:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_05B6;
				default:
					if (false)
					{
					}
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 17;
						continue;
					}
					A_0.Skip();
					num2 = 29;
					continue;
				}
				break;
			case 49:
				goto IL_0376;
			case 50:
				A_1.IsStrikethrough = A_0.Value != RecordTableEnumerator.b("刻儽ጿ㙁㙃⽅⍇⽉", num);
				num2 = 39;
				continue;
			case 51:
				goto IL_02D1;
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			num2 = 0;
			continue;
			IL_014D:
			num2 = 1;
			continue;
			IL_0181:
			A_0.Skip();
			num2 = 40;
			continue;
			IL_0211:
			A_0.Skip();
			num2 = 43;
			continue;
			IL_0227:
			A_0.MoveToElement();
			num2 = 3;
			continue;
			IL_0254:
			num2 = 2;
			continue;
			IL_02D1:
			num2 = 11;
			continue;
			IL_0376:
			num2 = 33;
			continue;
			IL_03DB:
			num2 = 36;
			continue;
			IL_040F:
			num2 = 30;
			continue;
			IL_05B6:
			if (A_1 == null)
			{
				num2 = 27;
			}
			else
			{
				spr\u1AA0.ᜀ(A_1, A_3);
				num2 = 16;
			}
		}
		IL_00FD:
		throw new ArgumentNullException(RecordTableEnumerator.b("主嬽ℿ♁⅃㑅", num));
		IL_02F4:
		goto IL_06A3;
		IL_05C7:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠻嬽㠿㙁Ճ㑅ⵇ⭉", num));
		IL_06A3:
		A_0.Skip();
	}

	// Token: 0x060022CE RID: 8910 RVA: 0x0013C06C File Offset: 0x0013B06C
	internal static void ᜀ(IInternalFont A_0, TextSettings A_1)
	{
		int num = 7;
		int num2 = 30;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				A_0.IsBold = A_1.Bold.Value;
				num2 = 26;
				continue;
			case 1:
				A_0.IsStrikethrough = A_1.Striked.Value;
				num2 = 32;
				continue;
			case 2:
				A_0.Size = (double)A_1.FontSize.Value;
				num2 = 8;
				continue;
			case 3:
				if (A_1.Bold != null)
				{
					num2 = 0;
					continue;
				}
				goto IL_0163;
			case 4:
				if (A_1.FontSize != null)
				{
					num2 = 2;
					continue;
				}
				goto IL_0346;
			case 5:
				return;
			case 6:
				A_0.Font.HasLatin = A_1.HasLatin.Value;
				num2 = 20;
				continue;
			case 7:
				if (A_1.FontName != null)
				{
					num2 = 35;
					continue;
				}
				goto IL_02C3;
			case 8:
				goto IL_0346;
			case 9:
				if (A_1.HasEastAsianFont != null)
				{
					num2 = 23;
					continue;
				}
				goto IL_01B6;
			case 10:
				if (A_1.HasLatin != null)
				{
					num2 = 6;
					continue;
				}
				goto IL_045E;
			case 11:
				A_0.Font.Color = A_1.FontColor.Value;
				num2 = 16;
				continue;
			case 12:
				if (A_1.ActualFontName != null)
				{
					num2 = 27;
					continue;
				}
				return;
			case 13:
				goto IL_02C3;
			case 14:
				goto IL_013B;
			case 15:
				goto IL_01B6;
			case 16:
				goto IL_018B;
			case 17:
			{
				A_0.Font.Language = A_1.Language;
				XlsFont xlsFont = null;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0341;
				default:
					if (false)
					{
					}
					num2 = 25;
					continue;
				}
				break;
			}
			case 18:
				A_0.Font.\u1716 = A_1;
				num2 = 3;
				continue;
			case 19:
				if (A_1.Italic != null)
				{
					num2 = 34;
					continue;
				}
				goto IL_0110;
			case 20:
				goto IL_045E;
			case 21:
				goto IL_0341;
			case 22:
			{
				XlsFont xlsFont;
				A_0.FontName = xlsFont.FontName;
				num2 = 24;
				continue;
			}
			case 23:
				A_0.Font.HasEastAsianFont = A_1.HasEastAsianFont.Value;
				num2 = 15;
				continue;
			case 24:
				goto IL_0412;
			case 25:
			{
				XlsFont xlsFont;
				if (spr\u1AA0.ᜆ.MinorFonts.TryGetValue(RecordTableEnumerator.b("儼帾㕀⩂⭄", num), out xlsFont))
				{
					num2 = 22;
					continue;
				}
				goto IL_0412;
			}
			case 26:
				goto IL_0163;
			case 27:
				A_0.Font.ActualFontName = A_1.ActualFontName.ToString();
				num2 = 5;
				continue;
			case 28:
				A_0.Font.HasComplexScripts = A_1.HasComplexScripts.Value;
				num2 = 14;
				continue;
			case 29:
				if (A_1.FontColor != null)
				{
					num2 = 11;
					continue;
				}
				goto IL_018B;
			case 30:
				if (true)
				{
				}
				break;
			case 31:
				if (A_1.Language != null)
				{
					num2 = 17;
					continue;
				}
				goto IL_0412;
			case 32:
				goto IL_03EF;
			case 33:
				if (A_1.Striked != null)
				{
					num2 = 1;
					continue;
				}
				goto IL_03EF;
			case 34:
				A_0.IsItalic = A_1.Italic.Value;
				num2 = 21;
				continue;
			case 35:
				A_0.FontName = A_1.FontName;
				num2 = 13;
				continue;
			case 36:
				if (A_1.HasComplexScripts != null)
				{
					num2 = 28;
					continue;
				}
				goto IL_013B;
			}
			if (A_1 != null)
			{
				num2 = 18;
				continue;
			}
			break;
			IL_0110:
			num2 = 4;
			continue;
			IL_0341:
			goto IL_0110;
			IL_013B:
			num2 = 9;
			continue;
			IL_0163:
			num2 = 19;
			continue;
			IL_018B:
			num2 = 10;
			continue;
			IL_01B6:
			num2 = 12;
			continue;
			IL_02C3:
			num2 = 33;
			continue;
			IL_0346:
			num2 = 7;
			continue;
			IL_03EF:
			num2 = 31;
			continue;
			IL_0412:
			num2 = 29;
			continue;
			IL_045E:
			num2 = 36;
		}
	}

	// Token: 0x060022CF RID: 8911 RVA: 0x0013C504 File Offset: 0x0013B504
	public static GradientStops ᜂ(XmlReader A_0, spr\u2306 A_1)
	{
		int num = 10;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 13;
					continue;
				}
				A_0.Read();
				num2 = 21;
				continue;
			case 1:
			{
				if (true)
				{
				}
				if (A_0.LocalName != RecordTableEnumerator.b("✿ぁ╃≅\u0e47⍉⁋≍", num))
				{
					num2 = 18;
					continue;
				}
				GradientStops gradientStops = null;
				A_0.Read();
				num2 = 6;
				continue;
			}
			case 2:
				goto IL_017F;
			case 3:
				num2 = 7;
				continue;
			case 5:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 11;
					continue;
				}
				goto IL_0119;
			}
			case 6:
				goto IL_017F;
			case 7:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("ⰿ⭁⩃", num)))
				{
					num2 = 16;
					continue;
				}
				GradientStops gradientStops;
				gradientStops.GradientType = GradientType.Liniar;
				A_0.MoveToAttribute(RecordTableEnumerator.b("ℿⱁ⍃", num));
				gradientStops.Angle = int.Parse(A_0.Value);
				A_0.Read();
				num2 = 2;
				continue;
			}
			case 8:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("✿ㅁࡃ㕅㱇", num)))
				{
					num2 = 3;
					continue;
				}
				GradientStops gradientStops = spr\u1AA0.ᜁ(A_0, A_1);
				num2 = 17;
				continue;
			}
			case 9:
				goto IL_017F;
			case 10:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("〿⍁ぃ⹅", num)))
				{
					num2 = 12;
					continue;
				}
				GradientStops gradientStops;
				spr\u1AA0.ᜀ(A_0, gradientStops);
				num2 = 9;
				continue;
			}
			case 11:
				num2 = 8;
				continue;
			case 12:
				num2 = 19;
				continue;
			case 13:
				num2 = 5;
				continue;
			case 14:
				goto IL_017F;
			case 15:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 20;
					continue;
				}
				num2 = 0;
				continue;
			case 16:
				num2 = 10;
				continue;
			case 17:
				goto IL_017F;
			case 18:
				goto IL_0165;
			case 19:
				goto IL_0119;
			case 20:
				goto IL_01A2;
			case 21:
				goto IL_017F;
			case 22:
				goto IL_0083;
			}
			if (A_0 == null)
			{
				num2 = 22;
				continue;
			}
			num2 = 1;
			continue;
			IL_0119:
			A_0.Skip();
			num2 = 14;
			continue;
			IL_017F:
			num2 = 15;
		}
		IL_0083:
		throw new ArgumentNullException(RecordTableEnumerator.b("㈿❁╃≅ⵇ㡉", num));
		IL_0165:
		throw new XmlException(RecordTableEnumerator.b("ᔿⱁ⅃㹅㡇⽉⽋㩍㕏㙑瑓⹕㕗㙙籛⩝şա䩣", num));
		IL_01A2:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0083;
		default:
		{
			if (false)
			{
			}
			A_0.Read();
			GradientStops gradientStops;
			return gradientStops;
		}
		}
	}

	// Token: 0x060022D0 RID: 8912 RVA: 0x0013C7FC File Offset: 0x0013B7FC
	private static void ᜀ(XmlReader A_0, GradientStops A_1)
	{
		int num = 15;
		switch (0)
		{
		default:
			for (;;)
			{
				bool isEmptyElement = A_0.IsEmptyElement;
				A_0.MoveToAttribute(RecordTableEnumerator.b("㕄♆㵈⍊", num));
				A_1.GradientType = (GradientType)Enum.Parse(typeof(GradientType), A_0.Value, true);
				int num2 = 5;
				for (;;)
				{
					int num3;
					int num4;
					int num5;
					int num6;
					switch (num2)
					{
					case 0:
						num3 = 0;
						goto IL_02B4;
					case 1:
						num3 = int.Parse(A_0.Value);
						goto IL_02B4;
					case 2:
						num2 = 14;
						continue;
					case 3:
						num4 = int.Parse(A_0.Value);
						goto IL_024F;
					case 4:
						num4 = 0;
						goto IL_024F;
					case 5:
						if (!isEmptyElement)
						{
							num2 = 20;
							continue;
						}
						return;
					case 6:
						num2 = 4;
						continue;
					case 7:
						if (!A_0.MoveToAttribute(RecordTableEnumerator.b("㝄", num)))
						{
							num2 = 2;
							continue;
						}
						num2 = 16;
						continue;
					case 8:
						if (!A_0.MoveToAttribute(RecordTableEnumerator.b("❄", num)))
						{
							num2 = 6;
							continue;
						}
						num2 = 3;
						continue;
					case 9:
						goto IL_01A5;
					case 10:
						if (!A_0.MoveToAttribute(RecordTableEnumerator.b("⥄", num)))
						{
							num2 = 9;
							continue;
						}
						num2 = 1;
						continue;
					case 11:
						if (!A_0.MoveToAttribute(RecordTableEnumerator.b("ㅄ", num)))
						{
							num2 = 19;
							continue;
						}
						num2 = 12;
						continue;
					case 12:
						num5 = int.Parse(A_0.Value);
						goto IL_027D;
					case 13:
						return;
					case 14:
						num6 = 0;
						goto IL_0111;
					case 15:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01A5;
						default:
							if (false)
							{
							}
							num5 = 0;
							goto IL_027D;
						}
						break;
					case 16:
						num6 = int.Parse(A_0.Value);
						goto IL_0111;
					case 17:
						num2 = 10;
						continue;
					case 18:
						if (A_0.LocalName == RecordTableEnumerator.b("⍄⹆╈❊᥌⁎\u0350㙒㙔⍖", num))
						{
							num2 = 17;
							continue;
						}
						return;
					case 19:
						num2 = 15;
						continue;
					case 20:
						A_0.Read();
						num2 = 18;
						continue;
					}
					break;
					IL_0111:
					int num7 = num6;
					num2 = 8;
					continue;
					IL_01A5:
					num2 = 0;
					continue;
					IL_024F:
					int num8 = num4;
					int num9;
					int num10;
					A_1.FillToRect = Rectangle.FromLTRB(num9, num10, num7, num8);
					A_0.Read();
					A_0.Read();
					num2 = 13;
					continue;
					IL_027D:
					num10 = num5;
					num2 = 7;
					continue;
					IL_02B4:
					num9 = num3;
					if (true)
					{
					}
					num2 = 11;
				}
			}
			return;
		}
	}

	// Token: 0x060022D1 RID: 8913 RVA: 0x0013CAFC File Offset: 0x0013BAFC
	private static GradientStops ᜁ(XmlReader A_0, spr\u2306 A_1)
	{
		int num = 2;
		int num2 = 2;
		GradientStops gradientStops;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0146;
			case 1:
			{
				string localName;
				if (localName == RecordTableEnumerator.b("強䤹", num))
				{
					goto IL_01D4;
				}
				goto IL_0132;
			}
			case 3:
				goto IL_0146;
			case 4:
				num2 = 1;
				continue;
			case 5:
				goto IL_00E9;
			case 6:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 4;
					continue;
				}
				goto IL_0132;
			}
			case 7:
				goto IL_0146;
			case 8:
				if (A_0.LocalName != RecordTableEnumerator.b("強䤹瀻䴽㐿", num))
				{
					num2 = 5;
					continue;
				}
				A_0.Read();
				gradientStops = new GradientStops();
				num2 = 7;
				continue;
			case 9:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01D4;
				default:
					goto IL_0118;
				}
				break;
			case 10:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 12;
					continue;
				}
				num2 = 11;
				continue;
			case 11:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 13;
					continue;
				}
				A_0.Read();
				num2 = 0;
				continue;
			case 12:
				goto IL_0170;
			case 13:
				num2 = 6;
				continue;
			case 14:
				goto IL_0146;
			case 15:
			{
				XlsGradientStop xlsGradientStop = spr\u1AA0.ᜀ(A_0, A_1);
				gradientStops.Add(xlsGradientStop);
				num2 = 3;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 9;
				continue;
			}
			num2 = 8;
			continue;
			IL_0132:
			A_0.Read();
			num2 = 14;
			continue;
			IL_0146:
			num2 = 10;
			continue;
			IL_01D4:
			num2 = 15;
		}
		IL_00E9:
		throw new XmlException(RecordTableEnumerator.b("洷吹夻䘽〿❁❃㉅ⵇ⹉汋㙍㵏㹑瑓≕㥗㵙牛", num));
		IL_0118:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䨷弹崻娽┿ぁ", num));
		IL_0170:
		A_0.Read();
		return gradientStops;
	}

	// Token: 0x060022D2 RID: 8914 RVA: 0x0013CD14 File Offset: 0x0013BD14
	private static XlsGradientStop ᜀ(XmlReader A_0, spr\u2306 A_1)
	{
		int num = 15;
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
					goto IL_0054;
				case 2:
					for (;;)
					{
						num3 = XmlConvert.ToInt32(A_0.Value);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_00E1;
						}
					}
					IL_00E1:
					if (false)
					{
					}
					num2 = 3;
					continue;
				case 3:
					goto IL_00F3;
				case 4:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㕄⡆㩈", num)))
					{
						num2 = 2;
						continue;
					}
					goto IL_0130;
				case 5:
					goto IL_012B;
				case 6:
					if (A_0.LocalName != RecordTableEnumerator.b("≄㑆", num))
					{
						num2 = 5;
						continue;
					}
					num3 = -1;
					num2 = 4;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 0;
				}
				else
				{
					num2 = 6;
				}
			}
			IL_0054:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("㝄≆⡈⽊⡌㵎", num));
			IL_00F3:
			goto IL_0130;
			IL_012B:
			throw new XmlException(RecordTableEnumerator.b("၄⥆ⱈ㍊㵌⩎㉐❒ご㍖祘⍚ぜ㍞䅠ᝢѤf䝨", num));
			IL_0130:
			A_0.Read();
			int num4;
			int num5;
			int num6;
			Color color = spr\u1AA0.ᜀ(A_0, out num4, out num5, out num6, A_1);
			A_0.Read();
			return new XlsGradientStop(color, num3, num4, num5, num6);
		}
		}
	}

	// Token: 0x060022D3 RID: 8915 RVA: 0x0013CE84 File Offset: 0x0013BE84
	private static Color ᜀ(XmlReader A_0, out int A_1, out int A_2, out int A_3, spr\u2306 A_4)
	{
		int num = 9;
		int num2 = 6;
		for (;;)
		{
			Color color;
			string localName;
			switch (num2)
			{
			case 0:
				return color;
			case 1:
				goto IL_0060;
			case 2:
				num2 = 4;
				continue;
			case 3:
				goto IL_0137;
			case 4:
				if (!(localName == RecordTableEnumerator.b("䰾㡀あل⭆㭈", num)))
				{
					num2 = 7;
					continue;
				}
				color = spr\u1AA0.ᜀ(A_0, out A_1, A_4);
				num2 = 11;
				continue;
			case 5:
				num2 = 3;
				continue;
			case 7:
				num2 = 12;
				continue;
			case 8:
				if (!(localName == RecordTableEnumerator.b("䰾㍀⑂❄ц╈㥊", num)))
				{
					num2 = 5;
					continue;
				}
				color = spr\u1AA0.ᜁ(A_0, out A_1, out A_2, out A_3, A_4);
				num2 = 13;
				continue;
			case 9:
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 10;
					continue;
				}
				goto IL_010E;
			case 10:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0137;
				default:
					if (false)
					{
					}
					num2 = 8;
					continue;
				}
				break;
			case 11:
				return color;
			case 12:
				goto IL_010E;
			case 13:
				return color;
			case 14:
				return color;
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			color = spr\u1D39.ᜂ;
			A_1 = -1;
			A_2 = -1;
			A_3 = -1;
			num2 = 9;
			continue;
			IL_0137:
			if (!(localName == RecordTableEnumerator.b("䰾≀⭂⁄⩆ⱈࡊ⅌㵎", num)))
			{
				num2 = 2;
				continue;
			}
			color = spr\u1AA0.ᜁ(A_0, out A_1, A_4);
			num2 = 14;
			continue;
			IL_010E:
			A_0.Skip();
			if (true)
			{
			}
			num2 = 0;
		}
		IL_0060:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴾⑀≂⅄≆㭈", num));
	}

	// Token: 0x060022D4 RID: 8916 RVA: 0x0013D070 File Offset: 0x0013C070
	private static void ᜀ(GradientStops A_0, spr\u1C26 A_1)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			int num2 = 10;
			GradientColorType gradientColorType;
			bool flag;
			for (;;)
			{
				GradientPresetType gradientPresetType;
				switch (num2)
				{
				case 0:
					if (gradientPresetType >= (GradientPresetType)0)
					{
						num2 = 11;
						continue;
					}
					goto IL_0112;
				case 1:
					goto IL_00BC;
				case 2:
					goto IL_0071;
				case 3:
					gradientColorType = GradientColorType.TwoColor;
					A_1.ᜁ(false);
					num2 = 9;
					continue;
				case 4:
					goto IL_01D4;
				case 5:
					if (gradientColorType < GradientColorType.OneColor)
					{
						num2 = 4;
						continue;
					}
					goto IL_0112;
				case 6:
					if (gradientColorType < GradientColorType.OneColor)
					{
						num2 = 3;
						continue;
					}
					goto IL_00C1;
				case 7:
					if (A_1 == null)
					{
						num2 = 1;
						continue;
					}
					gradientPresetType = GradientPresetType.GradBrass;
					flag = false;
					gradientColorType = spr\u1AA0.ᜃ(A_0);
					A_1.ᜁ(true);
					num2 = 5;
					continue;
				case 8:
					goto IL_0112;
				case 9:
					goto IL_00C1;
				case 11:
					gradientColorType = GradientColorType.Preset;
					A_1.PresetGradient(gradientPresetType);
					num2 = 8;
					continue;
				case 12:
					goto IL_018A;
				case 13:
					if (gradientColorType != GradientColorType.Preset)
					{
						num2 = 14;
						continue;
					}
					goto IL_0201;
				case 14:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01D4;
					default:
						if (false)
						{
						}
						spr\u1AA0.ᜀ(A_1.ᜁ(), A_0[0]);
						spr\u1AA0.ᜀ(A_1.ᜀ(), A_0[A_0.Count - 1]);
						A_1.FillType = ShapeFillType.Gradient;
						A_1.GradientColorType = gradientColorType;
						num2 = 12;
						continue;
					}
					break;
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 7;
				continue;
				IL_00C1:
				num2 = 13;
				continue;
				IL_0112:
				if (true)
				{
				}
				num2 = 6;
				continue;
				IL_01D4:
				gradientPresetType = spr\u1AA0.ᜀ(A_0, out flag);
				num2 = 0;
			}
			IL_0071:
			throw new ArgumentNullException(RecordTableEnumerator.b("尺似帾╀⩂⁄⥆㵈ᡊ㥌⁎⅐⁒", num));
			IL_00BC:
			throw new ArgumentNullException(RecordTableEnumerator.b("挺儼䰾\u0740⩂⥄⭆", num));
			IL_018A:
			IL_0201:
			A_1.FillType = ShapeFillType.Gradient;
			A_1.GradientVariant = spr\u1AA0.ᜀ(A_0, A_1.GradientStyle = spr\u1AA0.ᜂ(A_0), gradientColorType, flag);
			spr\u1AA0.ᜀ(A_0, gradientColorType, A_1);
			return;
		}
		}
	}

	// Token: 0x060022D5 RID: 8917 RVA: 0x0013D2AC File Offset: 0x0013C2AC
	internal static void ᜀ(XlsChartTextArea A_0)
	{
		int num = 2;
		switch (0)
		{
		default:
			for (;;)
			{
				bool flag = A_0.Font.Language != null;
				bool flag2 = A_0.FontName != RecordTableEnumerator.b("笷嬹倻圽∿ぁⵃ", num);
				bool flag3 = A_0.Size != 10.0;
				bool isBold = A_0.IsBold;
				bool isItalic = A_0.IsItalic;
				bool flag4 = A_0.Underline != FontUnderlineType.None;
				bool isSuperscript = A_0.IsSuperscript;
				bool isSubscript = A_0.IsSubscript;
				bool isStrikethrough = A_0.IsStrikethrough;
				bool flag5 = A_0.Font.HasLatin;
				bool flag6 = !A_0.IsAutoColor;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 3;
						continue;
					case 1:
						if (!flag)
						{
							num2 = 4;
							continue;
						}
						goto IL_021E;
					case 2:
						if (!flag3)
						{
							num2 = 10;
							continue;
						}
						goto IL_021E;
					case 3:
						if (!isSubscript)
						{
							num2 = 12;
							continue;
						}
						goto IL_021E;
					case 4:
						num2 = 14;
						continue;
					case 5:
						if (!isItalic)
						{
							num2 = 18;
							continue;
						}
						goto IL_021E;
					case 6:
						if (!isStrikethrough)
						{
							num2 = 19;
							continue;
						}
						goto IL_021E;
					case 7:
						num2 = 8;
						continue;
					case 8:
						if (!isSuperscript)
						{
							num2 = 0;
							continue;
						}
						goto IL_021E;
					case 9:
						if (true)
						{
						}
						goto IL_021E;
					case 10:
						num2 = 20;
						continue;
					case 11:
						return;
					case 12:
						num2 = 6;
						continue;
					case 13:
						num2 = 2;
						continue;
					case 14:
						if (!flag2)
						{
							num2 = 13;
							continue;
						}
						goto IL_021E;
					case 15:
						if (!flag5)
						{
							num2 = 21;
							continue;
						}
						goto IL_021E;
					case 16:
						num2 = 5;
						continue;
					case 17:
						if (!flag4)
						{
							num2 = 7;
							continue;
						}
						goto IL_021E;
					case 18:
						num2 = 17;
						continue;
					case 19:
						goto IL_01FD;
					case 20:
						if (!isBold)
						{
							num2 = 16;
							continue;
						}
						goto IL_021E;
					case 21:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01FD;
						default:
							if (false)
							{
							}
							num2 = 22;
							continue;
						}
						break;
					case 22:
						if (flag6)
						{
							num2 = 9;
							continue;
						}
						return;
					}
					break;
					IL_01FD:
					num2 = 15;
					continue;
					IL_021E:
					((sprᮟ)A_0).ᜀ(ChartParagraphType.Default);
					num2 = 11;
				}
			}
			return;
		}
	}

	// Token: 0x060022D6 RID: 8918 RVA: 0x0013D57C File Offset: 0x0013C57C
	private static void ᜀ(OColor A_0, XlsGradientStop A_1)
	{
		OColor ocolor;
		for (;;)
		{
			IL_0014:
			ocolor = A_1.OColor;
			int tint = A_1.Tint;
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (tint >= 0)
					{
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0014;
						}
						if (false)
						{
						}
						num = 2;
						continue;
					}
					goto IL_0093;
				case 1:
					goto IL_0091;
				case 2:
				{
					double num2 = (double)tint / 100000.0;
					ocolor = spr\u2306.ᜀ(ocolor.ᜁ(null), num2);
					num = 1;
					continue;
				}
				}
				break;
			}
		}
		IL_0091:
		IL_0093:
		A_0.ᜀ(ocolor, true);
	}

	// Token: 0x060022D7 RID: 8919 RVA: 0x0013D624 File Offset: 0x0013C624
	internal static void ᜀ(XmlReader A_0, spr\u1772 A_1, sprវ A_2, RelationsCollection A_3)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num2 = 64;
			for (;;)
			{
				string text;
				spr\u2306 spr_u;
				string text3;
				string text4;
				switch (num2)
				{
				case 0:
					goto IL_0A87;
				case 1:
					goto IL_0278;
				case 2:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("吵崷䰹夻刽ȿ", num)))
					{
						num2 = 40;
						continue;
					}
					num2 = 39;
					continue;
				}
				case 3:
					goto IL_0A87;
				case 4:
					goto IL_0A87;
				case 5:
					if (!A_0.IsEmptyElement)
					{
						num2 = 24;
						continue;
					}
					goto IL_082A;
				case 6:
					goto IL_0A24;
				case 7:
					goto IL_02DD;
				case 8:
					text = A_0.Value;
					num2 = 72;
					continue;
				case 9:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䘵䨷䤹䠻猽ℿ㙁⅃㑅ⅇ⭉⁋", num)))
					{
						num2 = 47;
						continue;
					}
					A_1.ᜅ().MaterialType = XLSXChartMaterialType.None;
					num2 = 63;
					continue;
				case 10:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 61;
						continue;
					}
					A_0.Skip();
					num2 = 78;
					continue;
				case 11:
					goto IL_02DD;
				case 12:
				{
					string localName2;
					int num3;
					if (spr\u22D2.ᜐ.TryGetValue(localName2, out num3))
					{
						num2 = 65;
						continue;
					}
					goto IL_0994;
				}
				case 13:
					spr\u22D2.ᜐ = new Dictionary<string, int>(9)
					{
						{
							RecordTableEnumerator.b("娵嘷", num),
							0
						},
						{
							RecordTableEnumerator.b("䔵圷嘹唻娽ؿ⭁⡃⩅", num),
							1
						},
						{
							RecordTableEnumerator.b("䘵夷丹䠻砽⤿⹁⡃", num),
							2
						},
						{
							RecordTableEnumerator.b("儵䨷嬹堻砽⤿⹁⡃", num),
							3
						},
						{
							RecordTableEnumerator.b("吵吷匹䰻砽⤿⹁⡃", num),
							4
						},
						{
							RecordTableEnumerator.b("堵圷簹唻刽ⰿ", num),
							5
						},
						{
							RecordTableEnumerator.b("匵帷尹夻崽㐿แ㝃㉅", num),
							6
						},
						{
							RecordTableEnumerator.b("䔵嬷弹刻嬽猿♁", num),
							7
						},
						{
							RecordTableEnumerator.b("䔵䠷ह堻", num),
							8
						}
					};
					num2 = 70;
					continue;
				case 14:
					num2 = 20;
					continue;
				case 15:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䄵", num)))
					{
						num2 = 29;
						continue;
					}
					goto IL_02A7;
				case 16:
					goto IL_0A87;
				case 17:
					if (!A_0.IsEmptyElement)
					{
						num2 = 28;
						continue;
					}
					goto IL_0B2A;
				case 18:
					goto IL_0A87;
				case 19:
					goto IL_0994;
				case 20:
					if (spr\u22D2.ᜐ == null)
					{
						num2 = 13;
						continue;
					}
					goto IL_06B2;
				case 21:
				{
					XlsChartInterior xlsChartInterior;
					if (xlsChartInterior != null)
					{
						num2 = 41;
						continue;
					}
					goto IL_0278;
				}
				case 22:
					num2 = 2;
					continue;
				case 23:
					goto IL_02DD;
				case 24:
					A_0.Read();
					num2 = 23;
					continue;
				case 25:
				{
					int num3;
					switch (num3)
					{
					case 0:
						spr\u1AA0.ᜀ(A_0, A_1.ᜁ(), spr_u);
						num2 = 0;
						continue;
					case 1:
					{
						int num4;
						spr\u1AA0.ᜀ(A_0, A_1.ᜂ(), spr_u, out num4);
						A_1.ᜃ().Transparency = (double)(1f - (float)num4 / 100000f);
						num2 = 44;
						continue;
					}
					case 2:
						spr\u1AA0.ᜀ(A_0, A_1.ᜃ(), spr_u);
						num2 = 73;
						continue;
					case 3:
					{
						GradientStops gradientStops = spr\u1AA0.ᜂ(A_0, spr_u);
						spr\u1AA0.ᜀ(gradientStops, A_1.ᜃ());
						A_1.ᜃ().ᜀ(gradientStops);
						A_1.ᜂ().UseDefaultFormat = false;
						num2 = 46;
						continue;
					}
					case 4:
						spr\u1AA0.ᜀ(A_0, A_1.ᜃ(), A_3, A_2);
						num2 = 18;
						continue;
					case 5:
						num2 = 53;
						continue;
					case 6:
						spr\u1AA0.ᜀ(A_0, A_1.ᜄ(), A_3, A_2, spr_u);
						num2 = 68;
						continue;
					case 7:
						spr\u1AA0.ᜀ(A_0, A_1.ᜅ(), A_3, A_2);
						num2 = 16;
						continue;
					case 8:
					{
						string text2 = RecordTableEnumerator.b("堵䴷嘹倻", num);
						num2 = 9;
						continue;
					}
					default:
						num2 = 37;
						continue;
					}
					break;
				}
				case 26:
					goto IL_0182;
				case 27:
					if (A_1.ᜀ())
					{
						num2 = 79;
						continue;
					}
					goto IL_0A87;
				case 28:
					A_0.Read();
					num2 = 27;
					continue;
				case 29:
					text = A_0.Value;
					num2 = 62;
					continue;
				case 30:
					goto IL_0AAC;
				case 31:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 42;
						continue;
					}
					A_0.Skip();
					num2 = 56;
					continue;
				case 32:
					text3 = A_0.Value;
					num2 = 75;
					continue;
				case 33:
					if (A_0.LocalName != RecordTableEnumerator.b("䔵䠷樹主", num))
					{
						num2 = 76;
						continue;
					}
					num2 = 34;
					continue;
				case 34:
				{
					if (A_1 == null)
					{
						num2 = 71;
						continue;
					}
					XlsChartInterior xlsChartInterior = A_1.ᜂ();
					int num4 = 100000;
					num2 = 21;
					continue;
				}
				case 35:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("帵", num)))
					{
						num2 = 69;
						continue;
					}
					goto IL_087F;
				case 36:
					goto IL_0A87;
				case 37:
					num2 = 19;
					continue;
				case 38:
					text3 = A_0.Value;
					num2 = 74;
					continue;
				case 39:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䄵", num)))
					{
						num2 = 8;
						continue;
					}
					goto IL_064D;
				case 40:
					goto IL_0A53;
				case 41:
				{
					XlsChartInterior xlsChartInterior;
					xlsChartInterior.Pattern = ExcelPatternType.None;
					xlsChartInterior.UseDefaultFormat = true;
					num2 = 1;
					continue;
				}
				case 42:
					text = RecordTableEnumerator.b("堵䴷嘹倻", num);
					text4 = RecordTableEnumerator.b("堵䴷嘹倻", num);
					text3 = RecordTableEnumerator.b("堵䴷嘹倻", num);
					num2 = 49;
					continue;
				case 43:
					goto IL_02DD;
				case 44:
					goto IL_0A87;
				case 45:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0A53;
					default:
						if (false)
						{
						}
						num2 = 50;
						continue;
					}
					break;
				case 46:
					goto IL_0A87;
				case 47:
				{
					string text2 = A_0.Value;
					A_1.ᜅ().MaterialType = spr\u1AA0.ᜀ(text2, A_0);
					num2 = 6;
					continue;
				}
				case 48:
				{
					string localName2;
					if ((localName2 = A_0.LocalName) != null)
					{
						num2 = 14;
						continue;
					}
					goto IL_0994;
				}
				case 49:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 45;
						continue;
					}
					goto IL_051F;
				}
				case 50:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("吵崷䰹夻刽ᐿ", num)))
					{
						num2 = 22;
						continue;
					}
					num2 = 15;
					continue;
				}
				case 51:
					text4 = A_0.Value;
					num2 = 59;
					continue;
				case 52:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 30;
						continue;
					}
					num2 = 10;
					continue;
				case 53:
					if (A_1.ᜃ() != null)
					{
						num2 = 58;
						continue;
					}
					goto IL_0A87;
				case 54:
					goto IL_082A;
				case 55:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䘵䨷䤹䠻", num)))
					{
						num2 = 38;
						continue;
					}
					goto IL_09AB;
				case 56:
					goto IL_02DD;
				case 57:
					goto IL_087F;
				case 58:
					A_1.ᜃ().FillType = ShapeFillType.Pattern;
					A_1.ᜃ().Pattern = (GradientPatternType)0;
					A_1.ᜂ().Pattern = ExcelPatternType.None;
					A_0.Skip();
					if (true)
					{
					}
					num2 = 36;
					continue;
				case 59:
					goto IL_0187;
				case 60:
					goto IL_0A87;
				case 61:
					num2 = 48;
					continue;
				case 62:
					goto IL_02A7;
				case 63:
					goto IL_0A24;
				case 65:
					num2 = 25;
					continue;
				case 66:
					goto IL_051F;
				case 67:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 54;
						continue;
					}
					num2 = 31;
					continue;
				case 68:
					goto IL_0A87;
				case 69:
					text4 = A_0.Value;
					num2 = 57;
					continue;
				case 70:
					goto IL_06B2;
				case 71:
					goto IL_0A82;
				case 72:
					goto IL_064D;
				case 73:
					goto IL_0A87;
				case 74:
					goto IL_09AB;
				case 75:
					goto IL_040C;
				case 76:
					goto IL_0732;
				case 77:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("帵", num)))
					{
						num2 = 51;
						continue;
					}
					goto IL_0187;
				case 78:
					goto IL_0A87;
				case 79:
					A_1.ᜁ().UseDefaultFormat = true;
					num2 = 4;
					continue;
				case 80:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䘵䨷䤹䠻", num)))
					{
						num2 = 32;
						continue;
					}
					goto IL_040C;
				}
				if (A_0 == null)
				{
					num2 = 26;
					continue;
				}
				num2 = 33;
				continue;
				IL_0187:
				num2 = 55;
				continue;
				IL_0278:
				spr_u = A_2.\u1718();
				num2 = 17;
				continue;
				IL_02A7:
				num2 = 77;
				continue;
				IL_02DD:
				num2 = 67;
				continue;
				IL_040C:
				A_1.ᜅ().BevelBottomType = spr\u1AA0.ᜀ(text, text4, text3, A_0);
				num2 = 11;
				continue;
				IL_051F:
				A_0.Skip();
				num2 = 43;
				continue;
				IL_064D:
				num2 = 35;
				continue;
				IL_06B2:
				num2 = 12;
				continue;
				IL_082A:
				A_0.Read();
				num2 = 60;
				continue;
				IL_087F:
				num2 = 80;
				continue;
				IL_0994:
				A_0.Skip();
				num2 = 3;
				continue;
				IL_09AB:
				A_1.ᜅ().BevelTopType = spr\u1AA0.ᜀ(text, text4, text3, A_0);
				num2 = 7;
				continue;
				IL_0A24:
				A_0.MoveToElement();
				num2 = 5;
				continue;
				IL_0A53:
				num2 = 66;
				continue;
				IL_0A87:
				num2 = 52;
			}
			IL_0182:
			throw new ArgumentNullException(RecordTableEnumerator.b("䐵崷嬹堻嬽㈿", num));
			IL_0732:
			throw new XmlException(RecordTableEnumerator.b("挵嘷弹䐻丽┿⅁ぃ⍅ⱇ橉㑋⍍㱏牑⁓㝕㽗瑙", num));
			IL_0A82:
			throw new ArgumentNullException(RecordTableEnumerator.b("夵娷倹夻崽㐿Ձ⅃㉅㱇⽉㹋", num));
			IL_0AAC:
			IL_0B2A:
			A_0.Read();
			return;
		}
		}
	}

	// Token: 0x060022D8 RID: 8920 RVA: 0x0013E164 File Offset: 0x0013D164
	private static void ᜀ(XmlReader A_0, Format3D A_1, RelationsCollection A_2, sprវ A_3)
	{
		int num = 0;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_018D;
			case 1:
				goto IL_01AD;
			case 2:
			{
				string localName;
				if (localName == RecordTableEnumerator.b("娵儷崹吻䨽ሿ⭁⍃", num))
				{
					num2 = 8;
					continue;
				}
				goto IL_01DA;
			}
			case 3:
				num2 = 13;
				continue;
			case 4:
				goto IL_015A;
			case 6:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 1;
					continue;
				}
				num2 = 14;
				continue;
			case 7:
				A_0.Read();
				num2 = 9;
				continue;
			case 8:
			{
				A_0.MoveToAttribute(RecordTableEnumerator.b("䐵儷崹", num));
				string value = A_0.Value;
				A_1.LightingType = spr\u1AA0.ᜀ(value);
				num2 = 15;
				continue;
			}
			case 9:
				goto IL_018D;
			case 10:
				if (!A_0.IsEmptyElement)
				{
					num2 = 7;
					continue;
				}
				goto IL_0237;
			case 11:
				goto IL_018D;
			case 12:
				if (A_0.LocalName != RecordTableEnumerator.b("䔵嬷弹刻嬽猿♁", num))
				{
					num2 = 4;
					continue;
				}
				num2 = 10;
				continue;
			case 13:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00FD;
					}
					if (false)
					{
					}
					num2 = 16;
					continue;
				}
				goto IL_01DA;
			}
			case 14:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 3;
					continue;
				}
				A_0.Skip();
				num2 = 11;
				continue;
			case 15:
				if (true)
				{
				}
				goto IL_018D;
			case 16:
				goto IL_00FD;
			case 17:
				goto IL_006F;
			}
			if (A_0 == null)
			{
				num2 = 17;
				continue;
			}
			num2 = 12;
			continue;
			IL_00FD:
			num2 = 2;
			continue;
			IL_018D:
			num2 = 6;
			continue;
			IL_01DA:
			A_0.Skip();
			num2 = 0;
		}
		IL_006F:
		throw new ArgumentNullException(RecordTableEnumerator.b("䐵崷嬹堻嬽㈿", num));
		IL_015A:
		throw new XmlException(RecordTableEnumerator.b("挵嘷弹䐻丽┿⅁ぃ⍅ⱇ橉㑋⍍㱏牑⁓㝕㽗瑙", num));
		IL_01AD:
		IL_0237:
		A_0.Read();
	}

	// Token: 0x060022D9 RID: 8921 RVA: 0x0013E3B0 File Offset: 0x0013D3B0
	internal static XLSXChartLightingType ᜀ(string A_0)
	{
		XLSXChartLightingType xlsxchartLightingType;
		for (;;)
		{
			IL_0024:
			xlsxchartLightingType = XLSXChartLightingType.ThreePoint;
			int num = 0;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0056:
				goto IL_00A0;
			default:
				if (false)
				{
				}
				num2 = 1;
				break;
			}
			for (;;)
			{
				IL_0002:
				switch (num2)
				{
				case 0:
					if (num >= spr\u1CFF.ᜆ.GetLength(0))
					{
						num2 = 2;
						continue;
					}
					num2 = 3;
					continue;
				case 1:
					goto IL_0056;
				case 2:
					return xlsxchartLightingType;
				case 3:
					if (A_0.Equals(spr\u1CFF.ᜆ[num][0]))
					{
						num2 = 6;
						continue;
					}
					if (true)
					{
					}
					num++;
					num2 = 5;
					continue;
				case 4:
					return xlsxchartLightingType;
				case 5:
					goto IL_006C;
				case 6:
					xlsxchartLightingType = (XLSXChartLightingType)num;
					num2 = 4;
					continue;
				}
				goto IL_0024;
			}
			IL_006C:
			IL_00A0:
			num2 = 0;
			goto IL_0002;
		}
		return xlsxchartLightingType;
	}

	// Token: 0x060022DA RID: 8922 RVA: 0x0013E484 File Offset: 0x0013D484
	internal static XLSXChartBevelType ᜀ(string A_0, string A_1, string A_2, XmlReader A_3)
	{
		int num = 14;
		XLSXChartBevelType xlsxchartBevelType;
		for (;;)
		{
			xlsxchartBevelType = XLSXChartBevelType.None;
			int num2 = 3;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					goto IL_0188;
				case 1:
					xlsxchartBevelType = XLSXChartBevelType.Circle;
					A_3.Skip();
					num2 = 7;
					continue;
				case 2:
					num2 = 4;
					continue;
				case 3:
					if (A_0.Equals(RecordTableEnumerator.b("⩃㍅⑇♉", num)))
					{
						num2 = 11;
						continue;
					}
					goto IL_01AE;
				case 4:
					if (A_2.Equals(RecordTableEnumerator.b("⩃㍅⑇♉", num)))
					{
						num2 = 1;
						continue;
					}
					goto IL_01AE;
				case 5:
					goto IL_0188;
				case 6:
					return xlsxchartBevelType;
				case 7:
					return xlsxchartBevelType;
				case 8:
					if (A_1.Equals(spr\u1CFF.ᜄ[num3][1]))
					{
						num2 = 15;
						continue;
					}
					goto IL_00FB;
				case 9:
					if (!A_1.Equals(RecordTableEnumerator.b("⩃㍅⑇♉", num)))
					{
						goto IL_01AE;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0167;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				case 10:
					if (A_0.Equals(spr\u1CFF.ᜄ[num3][0]))
					{
						num2 = 13;
						continue;
					}
					goto IL_00FB;
				case 11:
					num2 = 9;
					continue;
				case 12:
					goto IL_0167;
				case 13:
					num2 = 8;
					continue;
				case 14:
					return xlsxchartBevelType;
				case 15:
					num2 = 12;
					continue;
				case 16:
					if (num3 >= spr\u1CFF.ᜄ.GetLength(0))
					{
						num2 = 6;
						continue;
					}
					num2 = 10;
					continue;
				case 17:
					xlsxchartBevelType = (XLSXChartBevelType)num3;
					num2 = 14;
					continue;
				}
				break;
				IL_00FB:
				num3++;
				num2 = 5;
				continue;
				IL_0167:
				if (A_2.Equals(spr\u1CFF.ᜄ[num3][2]))
				{
					num2 = 17;
					continue;
				}
				goto IL_00FB;
				IL_0188:
				num2 = 16;
				continue;
				IL_01AE:
				if (true)
				{
				}
				num3 = 0;
				num2 = 0;
			}
		}
		return xlsxchartBevelType;
	}

	// Token: 0x060022DB RID: 8923 RVA: 0x0013E6A8 File Offset: 0x0013D6A8
	internal static XLSXChartMaterialType ᜀ(string A_0, XmlReader A_1)
	{
		XLSXChartMaterialType xlsxchartMaterialType;
		for (;;)
		{
			IL_0024:
			xlsxchartMaterialType = XLSXChartMaterialType.None;
			int num = 0;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0056:
				goto IL_009C;
			default:
				if (false)
				{
				}
				num2 = 4;
				break;
			}
			for (;;)
			{
				IL_0002:
				switch (num2)
				{
				case 0:
					return xlsxchartMaterialType;
				case 1:
					return xlsxchartMaterialType;
				case 2:
					if (A_0.Equals(spr\u1CFF.ᜅ[num][0]))
					{
						num2 = 3;
						continue;
					}
					num++;
					num2 = 6;
					continue;
				case 3:
				{
					int num3 = num + 1;
					xlsxchartMaterialType = (XLSXChartMaterialType)num3;
					num2 = 0;
					continue;
				}
				case 4:
					goto IL_0056;
				case 5:
					if (num >= spr\u1CFF.ᜅ.GetLength(0))
					{
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					num2 = 2;
					continue;
				case 6:
					goto IL_0064;
				}
				goto IL_0024;
			}
			IL_0064:
			IL_009C:
			num2 = 5;
			goto IL_0002;
		}
		return xlsxchartMaterialType;
	}

	// Token: 0x060022DC RID: 8924 RVA: 0x0013E780 File Offset: 0x0013D780
	private static void ᜀ(XmlReader A_0, ChartShadow A_1, RelationsCollection A_2, sprវ A_3, spr\u2306 A_4)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			int num2 = 15;
			for (;;)
			{
				string text;
				string text2;
				string text3;
				string text4;
				string text5;
				string text6;
				string text7;
				string text8;
				switch (num2)
				{
				case 0:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("嬸场䠼䴾ፀ≂⅄", num)))
					{
						num2 = 57;
						continue;
					}
					goto IL_053E;
				case 1:
					if (text.Equals(RecordTableEnumerator.b("圸为儼匾", num)))
					{
						num2 = 33;
						continue;
					}
					goto IL_03B6;
				case 2:
					goto IL_072D;
				case 3:
					text2 = A_0.Value;
					num2 = 5;
					continue;
				case 4:
					goto IL_08E6;
				case 5:
					goto IL_063E;
				case 6:
					if (!text3.Equals(RecordTableEnumerator.b("圸为儼匾", num)))
					{
						num2 = 9;
						continue;
					}
					goto IL_087B;
				case 7:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 40;
						continue;
					}
					A_0.Skip();
					num2 = 14;
					continue;
				case 8:
					num2 = 28;
					continue;
				case 9:
					goto IL_0226;
				case 10:
					goto IL_08E6;
				case 11:
					text4 = A_0.Value;
					num2 = 39;
					continue;
				case 12:
					text5 = A_0.Value;
					num2 = 69;
					continue;
				case 13:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("崸刺似", num)))
					{
						num2 = 12;
						continue;
					}
					goto IL_06B2;
				case 14:
					goto IL_08E6;
				case 16:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("崸刺似", num)))
					{
						num2 = 44;
						continue;
					}
					goto IL_0250;
				case 17:
					num2 = 6;
					continue;
				case 18:
					goto IL_0162;
				case 19:
					goto IL_0639;
				case 20:
					text6 = A_0.Value;
					num2 = 62;
					continue;
				case 21:
					if (text == RecordTableEnumerator.b("圸为儼匾", num))
					{
						num2 = 34;
						continue;
					}
					goto IL_08B2;
				case 22:
					text7 = A_0.Value;
					num2 = 31;
					continue;
				case 23:
					num2 = 35;
					continue;
				case 24:
					goto IL_0250;
				case 25:
					goto IL_08E6;
				case 26:
					if (A_0.LocalName != RecordTableEnumerator.b("尸崺嬼娾≀㝂\u0944㑆㵈", num))
					{
						num2 = 19;
						continue;
					}
					num2 = 59;
					continue;
				case 27:
					if (true)
					{
					}
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䨸䈺", num)))
					{
						num2 = 30;
						continue;
					}
					goto IL_0571;
				case 28:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("倸唺匼娾㍀၂ⵄ⍆㹈", num)))
					{
						num2 = 72;
						continue;
					}
					num2 = 32;
					continue;
				}
				case 29:
					num2 = 61;
					continue;
				case 30:
					text8 = A_0.Value;
					num2 = 67;
					continue;
				case 31:
					goto IL_019D;
				case 32:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("嬸场䠼䴾ፀ≂⅄", num)))
					{
						num2 = 20;
						continue;
					}
					goto IL_0804;
				case 33:
					goto IL_068A;
				case 34:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_08F2;
					default:
						if (false)
						{
						}
						num2 = 51;
						continue;
					}
					break;
				case 35:
					if (text6.Equals(RecordTableEnumerator.b("༸࠺࠼\u0f3e煀", num)))
					{
						num2 = 17;
						continue;
					}
					goto IL_087B;
				case 36:
					if (text == RecordTableEnumerator.b("圸为儼匾", num))
					{
						num2 = 23;
						continue;
					}
					goto IL_087B;
				case 37:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 29;
						continue;
					}
					goto IL_072D;
				}
				case 38:
					goto IL_08E6;
				case 39:
					goto IL_02A5;
				case 40:
					text6 = RecordTableEnumerator.b("圸为儼匾", num);
					text3 = RecordTableEnumerator.b("圸为儼匾", num);
					text8 = RecordTableEnumerator.b("圸为儼匾", num);
					text4 = RecordTableEnumerator.b("圸为儼匾", num);
					text5 = RecordTableEnumerator.b("圸为儼匾", num);
					text2 = RecordTableEnumerator.b("圸为儼匾", num);
					text7 = RecordTableEnumerator.b("圸为儼匾", num);
					text = RecordTableEnumerator.b("圸为儼匾", num);
					num2 = 37;
					continue;
				case 41:
					text = A_0.Value;
					num2 = 52;
					continue;
				case 42:
					goto IL_053E;
				case 43:
					goto IL_08E6;
				case 44:
					text5 = A_0.Value;
					num2 = 24;
					continue;
				case 45:
					if (text3.Equals(RecordTableEnumerator.b("8\u0b3a\u0d3c\u0f3e煀", num)))
					{
						num2 = 71;
						continue;
					}
					goto IL_03B6;
				case 46:
					num2 = 45;
					continue;
				case 47:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("堸场娼儾", num)))
					{
						num2 = 3;
						continue;
					}
					goto IL_063E;
				case 48:
					goto IL_0413;
				case 49:
					goto IL_08B2;
				case 50:
					goto IL_0503;
				case 51:
					if (!text6.Equals(RecordTableEnumerator.b("స\u0b3aԼ\u0f3e煀", num)))
					{
						num2 = 49;
						continue;
					}
					goto IL_0226;
				case 52:
					goto IL_03E0;
				case 53:
					goto IL_08F2;
				case 54:
					text3 = A_0.Value;
					num2 = 50;
					continue;
				case 55:
					text4 = A_0.Value;
					num2 = 48;
					continue;
				case 56:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䬸吺䤼栾⡀㝂ⵄᑆⅈ⩊㵌⩎", num)))
					{
						num2 = 22;
						continue;
					}
					goto IL_019D;
				case 57:
					text6 = A_0.Value;
					num2 = 42;
					continue;
				case 58:
					goto IL_08E6;
				case 59:
					if (!A_0.IsEmptyElement)
					{
						num2 = 68;
						continue;
					}
					goto IL_097A;
				case 60:
					if (text.Equals(RecordTableEnumerator.b("圸为儼匾", num)))
					{
						num2 = 46;
						continue;
					}
					goto IL_068A;
				case 61:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("嘸为䤼娾㍀၂ⵄ⍆㹈", num)))
					{
						num2 = 8;
						continue;
					}
					num2 = 0;
					continue;
				}
				case 62:
					goto IL_0804;
				case 63:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䨸䌺", num)))
					{
						num2 = 54;
						continue;
					}
					goto IL_0503;
				case 64:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("券䌺", num)))
					{
						num2 = 41;
						continue;
					}
					goto IL_03E0;
				case 65:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("崸刺丼䬾", num)))
					{
						num2 = 11;
						continue;
					}
					goto IL_02A5;
				case 66:
					goto IL_090B;
				case 67:
					goto IL_0571;
				case 68:
					A_0.Read();
					num2 = 43;
					continue;
				case 69:
					goto IL_06B2;
				case 70:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("崸刺丼䬾", num)))
					{
						num2 = 55;
						continue;
					}
					goto IL_0413;
				case 71:
					num2 = 1;
					continue;
				case 72:
					num2 = 2;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 18;
					continue;
				}
				num2 = 26;
				continue;
				IL_019D:
				num2 = 21;
				continue;
				IL_08F2:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 66;
					continue;
				}
				num2 = 7;
				continue;
				IL_0226:
				A_1.ShadowOuterType = spr\u1AA0.ᜀ(text6, text3, text8, text4, text5, text2, text7, A_1, A_0, A_4);
				num2 = 38;
				continue;
				IL_0250:
				A_1.ShadowInnerType = spr\u1AA0.ᜀ(text6, text4, text5, A_0, A_1, A_4);
				num2 = 10;
				continue;
				IL_02A5:
				num2 = 16;
				continue;
				IL_03B6:
				A_1.ShadowOuterType = spr\u1AA0.ᜀ(text6, text3, text8, text4, text5, text2, text7, A_1, A_0, A_4);
				num2 = 58;
				continue;
				IL_03E0:
				num2 = 70;
				continue;
				IL_0413:
				num2 = 13;
				continue;
				IL_0503:
				num2 = 27;
				continue;
				IL_053E:
				num2 = 63;
				continue;
				IL_0571:
				num2 = 64;
				continue;
				IL_063E:
				num2 = 56;
				continue;
				IL_068A:
				A_1.ShadowPrespectiveType = spr\u1AA0.ᜀ(text6, text3, text8, text, text4, text5, text2, text7);
				num2 = 4;
				continue;
				IL_06B2:
				num2 = 47;
				continue;
				IL_072D:
				A_0.Skip();
				num2 = 25;
				continue;
				IL_0804:
				num2 = 65;
				continue;
				IL_087B:
				num2 = 60;
				continue;
				IL_08B2:
				num2 = 36;
				continue;
				IL_08E6:
				num2 = 53;
			}
			IL_0162:
			throw new ArgumentNullException(RecordTableEnumerator.b("䬸帺尼嬾⑀ㅂ", num));
			IL_0639:
			throw new XmlException(RecordTableEnumerator.b("永唺堼䜾ㅀ♂♄㍆ⱈ⽊浌㝎㱐㽒畔⍖㡘㱚獜", num));
			IL_090B:
			IL_097A:
			A_0.Read();
			return;
		}
		}
	}

	// Token: 0x060022DD RID: 8925 RVA: 0x0013F110 File Offset: 0x0013E110
	internal static XLSXChartShadowOuterType ᜀ(string A_0, string A_1, string A_2, string A_3, string A_4, string A_5, string A_6, ChartShadow A_7, XmlReader A_8, spr\u2306 A_9)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			XLSXChartShadowOuterType xlsxchartShadowOuterType;
			for (;;)
			{
				int num2 = 0;
				xlsxchartShadowOuterType = XLSXChartShadowOuterType.None;
				int num3 = 18;
				for (;;)
				{
					int num5;
					switch (num3)
					{
					case 0:
						if (A_5.Equals(RecordTableEnumerator.b("⭄㉆╈❊", num)))
						{
							num3 = 2;
							continue;
						}
						goto IL_02F0;
					case 1:
						if (num2 == spr\u1CFF.ᜁ.GetLength(0))
						{
							num3 = 10;
							continue;
						}
						return xlsxchartShadowOuterType;
					case 2:
						xlsxchartShadowOuterType = XLSXChartShadowOuterType.None;
						num3 = 21;
						continue;
					case 3:
						num3 = 11;
						continue;
					case 4:
						if (A_3.Equals(RecordTableEnumerator.b("⭄㉆╈❊", num)))
						{
							num3 = 8;
							continue;
						}
						goto IL_02F0;
					case 5:
						if (A_2.Equals(RecordTableEnumerator.b("⭄㉆╈❊", num)))
						{
							num3 = 23;
							continue;
						}
						goto IL_02F0;
					case 6:
						if (A_4.Equals(RecordTableEnumerator.b("⭄㉆╈❊", num)))
						{
							num3 = 13;
							continue;
						}
						goto IL_02F0;
					case 7:
					{
						int num4 = num5 + 1;
						xlsxchartShadowOuterType = (XLSXChartShadowOuterType)num4;
						num3 = 12;
						continue;
					}
					case 8:
						num3 = 6;
						continue;
					case 9:
						goto IL_0198;
					case 10:
						xlsxchartShadowOuterType = spr\u1AA0.ᜀ(A_0, A_1, A_3, A_4, A_5, A_6, A_7, A_8, A_9);
						num3 = 29;
						continue;
					case 11:
						if (A_1.Equals(RecordTableEnumerator.b("⭄㉆╈❊", num)))
						{
							num3 = 22;
							continue;
						}
						goto IL_02F0;
					case 12:
						goto IL_01FF;
					case 13:
						num3 = 0;
						continue;
					case 14:
						if (A_6.Equals(spr\u1CFF.ᜁ[num5][6]))
						{
							num3 = 7;
							continue;
						}
						goto IL_0188;
					case 15:
						goto IL_029C;
					case 16:
						num3 = 14;
						continue;
					case 17:
						if (A_1.Equals(spr\u1CFF.ᜁ[num5][1]))
						{
							num3 = 28;
							continue;
						}
						goto IL_0188;
					case 18:
						if (A_0.Equals(RecordTableEnumerator.b("⭄㉆╈❊", num)))
						{
							num3 = 3;
							continue;
						}
						goto IL_02F0;
					case 19:
						if (A_5.Equals(spr\u1CFF.ᜁ[num5][5]))
						{
							num3 = 16;
							continue;
						}
						goto IL_0188;
					case 20:
						if (A_2.Equals(spr\u1CFF.ᜁ[num5][2]))
						{
							num3 = 32;
							continue;
						}
						goto IL_0188;
					case 21:
						return xlsxchartShadowOuterType;
					case 22:
						num3 = 5;
						continue;
					case 23:
						num3 = 4;
						continue;
					case 24:
						if (A_0.Equals(spr\u1CFF.ᜁ[num5][0]))
						{
							num3 = 31;
							continue;
						}
						goto IL_0188;
					case 25:
						num3 = 19;
						continue;
					case 26:
						goto IL_01FF;
					case 27:
						if (A_3.Equals(spr\u1CFF.ᜁ[num5][3]))
						{
							if (true)
							{
							}
							num3 = 34;
							continue;
						}
						goto IL_0188;
					case 28:
						num3 = 20;
						continue;
					case 29:
						return xlsxchartShadowOuterType;
					case 30:
						if (num5 >= spr\u1CFF.ᜁ.GetLength(0))
						{
							num3 = 26;
							continue;
						}
						num2++;
						num3 = 24;
						continue;
					case 31:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0198;
						default:
							if (false)
							{
							}
							num3 = 17;
							continue;
						}
						break;
					case 32:
						num3 = 27;
						continue;
					case 33:
						if (A_4.Equals(spr\u1CFF.ᜁ[num5][4]))
						{
							num3 = 25;
							continue;
						}
						goto IL_0188;
					case 34:
						num3 = 33;
						continue;
					}
					break;
					IL_0188:
					num5++;
					num3 = 9;
					continue;
					IL_01FF:
					num3 = 1;
					continue;
					IL_029C:
					num3 = 30;
					continue;
					IL_0198:
					goto IL_029C;
					IL_02F0:
					num5 = 0;
					num3 = 15;
				}
			}
			return xlsxchartShadowOuterType;
		}
		}
	}

	// Token: 0x060022DE RID: 8926 RVA: 0x0013F560 File Offset: 0x0013E560
	internal static XLSXChartShadowOuterType ᜀ(string A_0, string A_1, string A_2, string A_3, string A_4, string A_5, ChartShadow A_6, XmlReader A_7, spr\u2306 A_8)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			XLSXChartShadowOuterType xlsxchartShadowOuterType;
			for (;;)
			{
				xlsxchartShadowOuterType = XLSXChartShadowOuterType.None;
				int num2 = 0;
				int num3 = 4;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						num3 = 52;
						continue;
					case 1:
						goto IL_0413;
					case 2:
					{
						string localName;
						if (localName == RecordTableEnumerator.b("⍁⡃㙅⁇⭉", num))
						{
							num3 = 0;
							continue;
						}
						goto IL_065E;
					}
					case 3:
						A_6.Angle = ((A_3 != RecordTableEnumerator.b("ⱁㅃ⩅⑇", num)) ? (Convert.ToInt32(A_3) / 60000) : 0);
						A_7.Read();
						num3 = 40;
						continue;
					case 4:
						goto IL_0183;
					case 5:
						if (A_7.MoveToAttribute(RecordTableEnumerator.b("㑁╃⩅", num)))
						{
							num3 = 35;
							continue;
						}
						goto IL_0413;
					case 6:
						goto IL_0688;
					case 7:
						goto IL_0618;
					case 8:
						if (!A_7.IsEmptyElement)
						{
							num3 = 10;
							continue;
						}
						goto IL_06B0;
					case 9:
					{
						string localName2;
						if (!(localName2 == RecordTableEnumerator.b("㉁㙃㕅㱇\u0949⁋㱍", num)))
						{
							num3 = 53;
							continue;
						}
						num3 = 5;
						continue;
					}
					case 10:
						A_7.Read();
						num3 = 54;
						continue;
					case 11:
						goto IL_0183;
					case 12:
					{
						string localName2;
						if ((localName2 = A_7.LocalName) != null)
						{
							num3 = 31;
							continue;
						}
						goto IL_06C6;
					}
					case 13:
						if (num2 >= spr\u1CFF.ᜁ.GetLength(0))
						{
							num3 = 51;
							continue;
						}
						num3 = 22;
						continue;
					case 14:
						A_6.Size = ((A_1 != RecordTableEnumerator.b("ⱁㅃ⩅⑇", num)) ? (Convert.ToInt32(A_1) / 1000) : 100);
						num3 = 28;
						continue;
					case 15:
						num3 = 48;
						continue;
					case 16:
						num3 = 2;
						continue;
					case 17:
					{
						string value = A_7.Value;
						A_6.Color = A_8.ᜎ(value);
						num3 = 21;
						continue;
					}
					case 18:
						num3 = 30;
						continue;
					case 19:
						goto IL_0716;
					case 20:
						if (A_7.NodeType == XmlNodeType.EndElement)
						{
							num3 = 34;
							continue;
						}
						num3 = 32;
						continue;
					case 21:
						goto IL_048D;
					case 22:
						if (A_4.Equals(spr\u1CFF.ᜁ[num2][5]))
						{
							num3 = 39;
							continue;
						}
						num2++;
						num3 = 11;
						continue;
					case 23:
					{
						string localName2;
						if (!(localName2 == RecordTableEnumerator.b("ㅁ❃⹅ⵇ❉⥋\u0d4d㱏⁑", num)))
						{
							num3 = 15;
							continue;
						}
						num3 = 49;
						continue;
					}
					case 24:
						if (A_7.MoveToAttribute(RecordTableEnumerator.b("㑁╃⩅", num)))
						{
							num3 = 29;
							continue;
						}
						goto IL_051E;
					case 25:
						A_6.Blur = ((A_0 != RecordTableEnumerator.b("ⱁㅃ⩅⑇", num)) ? (Convert.ToInt32(A_0) / 12700) : 0);
						num3 = 14;
						continue;
					case 26:
						goto IL_06F0;
					case 27:
						goto IL_06F0;
					case 28:
						A_6.Distance = ((A_2 != RecordTableEnumerator.b("ⱁㅃ⩅⑇", num)) ? (Convert.ToInt32(A_2) / 12700) : 0);
						num3 = 3;
						continue;
					case 29:
					{
						string value2 = A_7.Value;
						int num4 = int.Parse(value2, NumberStyles.HexNumber, null);
						A_6.Color = spr\u1D39.ᜀ(num4);
						num3 = 43;
						continue;
					}
					case 30:
						goto IL_06C6;
					case 31:
						num3 = 9;
						continue;
					case 32:
						if (A_7.NodeType == XmlNodeType.Element)
						{
							num3 = 42;
							continue;
						}
						A_7.Skip();
						num3 = 47;
						continue;
					case 33:
						goto IL_06F0;
					case 34:
						goto IL_06B0;
					case 35:
					{
						string value3 = A_7.Value;
						A_6.Color = A_8.ᜎ(value3);
						num3 = 1;
						continue;
					}
					case 36:
						if (A_7.NodeType == XmlNodeType.EndElement)
						{
							num3 = 19;
							continue;
						}
						num3 = 55;
						continue;
					case 37:
					{
						string localName;
						if ((localName = A_7.LocalName) != null)
						{
							num3 = 16;
							continue;
						}
						goto IL_065E;
					}
					case 38:
						goto IL_0688;
					case 39:
					{
						int num5 = num2 + 1;
						xlsxchartShadowOuterType = (XLSXChartShadowOuterType)num5;
						num3 = 45;
						continue;
					}
					case 40:
						goto IL_06F0;
					case 41:
						num3 = 12;
						continue;
					case 42:
						num3 = 37;
						continue;
					case 43:
						goto IL_051E;
					case 44:
						goto IL_06F0;
					case 45:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0618;
						default:
							if (false)
							{
							}
							goto IL_01AE;
						}
						break;
					case 46:
						goto IL_06F0;
					case 47:
						goto IL_0688;
					case 48:
					{
						string localName2;
						if (!(localName2 == RecordTableEnumerator.b("ㅁ㙃ⅅ⩇\u0949⁋㱍", num)))
						{
							num3 = 18;
							continue;
						}
						num3 = 24;
						continue;
					}
					case 49:
						if (A_7.MoveToAttribute(RecordTableEnumerator.b("㑁╃⩅", num)))
						{
							num3 = 17;
							continue;
						}
						goto IL_048D;
					case 50:
						goto IL_0688;
					case 51:
						goto IL_01AE;
					case 52:
						if (A_7.MoveToAttribute(RecordTableEnumerator.b("㑁╃⩅", num)))
						{
							num3 = 7;
							continue;
						}
						A_6.Transparency = 100000;
						num3 = 38;
						continue;
					case 53:
						num3 = 23;
						continue;
					case 54:
						goto IL_0688;
					case 55:
						if (A_7.NodeType == XmlNodeType.Element)
						{
							num3 = 41;
							continue;
						}
						A_7.Skip();
						num3 = 33;
						continue;
					}
					break;
					IL_0183:
					num3 = 13;
					continue;
					IL_01AE:
					A_6.HasCustomStyle = true;
					num3 = 25;
					continue;
					IL_0413:
					A_7.MoveToElement();
					spr\u1AA0.ᜀ(A_7, A_6);
					num3 = 46;
					continue;
					IL_048D:
					A_7.MoveToElement();
					spr\u1AA0.ᜀ(A_7, A_6);
					num3 = 27;
					continue;
					IL_051E:
					A_7.MoveToElement();
					num3 = 8;
					continue;
					IL_0618:
					A_6.Transparency = 100 - Convert.ToInt32(A_7.Value) / 1000;
					num3 = 6;
					continue;
					IL_065E:
					A_7.Skip();
					num3 = 50;
					continue;
					IL_0688:
					num3 = 20;
					continue;
					IL_06B0:
					A_7.Read();
					num3 = 26;
					continue;
					IL_06C6:
					A_7.Skip();
					num3 = 44;
					continue;
					IL_06F0:
					num3 = 36;
				}
			}
			IL_0716:
			if (true)
			{
			}
			A_7.Read();
			return xlsxchartShadowOuterType;
		}
		}
	}

	// Token: 0x060022DF RID: 8927 RVA: 0x0013FC98 File Offset: 0x0013EC98
	internal static void ᜀ(XmlReader A_0, ChartShadow A_1)
	{
		int num = 6;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_01A0;
			case 1:
				if (true)
				{
				}
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 15;
					continue;
				}
				num2 = 18;
				continue;
			case 2:
				goto IL_01A0;
			case 3:
				num2 = 13;
				continue;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_015F;
				default:
					if (false)
					{
					}
					A_1.Transparency = 100 - XmlConvert.ToInt32(A_0.Value) / 1000;
					num2 = 0;
					continue;
				}
				break;
			case 6:
				num2 = 17;
				continue;
			case 7:
				num2 = 11;
				continue;
			case 8:
				goto IL_011E;
			case 9:
				goto IL_01A0;
			case 10:
				if (A_0.LocalName != RecordTableEnumerator.b("䰻䰽㌿㙁\u0743⩅㩇", num))
				{
					goto IL_015F;
				}
				goto IL_026D;
			case 11:
				if (A_0.LocalName != RecordTableEnumerator.b("伻崽⠿❁⥃⍅\u0b47♉㹋", num))
				{
					num2 = 8;
					continue;
				}
				goto IL_026D;
			case 12:
				goto IL_01A0;
			case 13:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 19;
					continue;
				}
				goto IL_0208;
			}
			case 14:
				goto IL_0077;
			case 15:
				goto IL_01C8;
			case 16:
			{
				string localName;
				if (localName == RecordTableEnumerator.b("崻刽〿⩁╃", num))
				{
					num2 = 6;
					continue;
				}
				goto IL_0208;
			}
			case 17:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䨻弽ⰿ", num)))
				{
					num2 = 5;
					continue;
				}
				goto IL_01A0;
			case 18:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 3;
					continue;
				}
				A_0.Skip();
				num2 = 2;
				continue;
			case 19:
				num2 = 16;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 14;
				continue;
			}
			num2 = 10;
			continue;
			IL_015F:
			num2 = 7;
			continue;
			IL_01A0:
			num2 = 1;
			continue;
			IL_0208:
			A_0.Skip();
			num2 = 9;
			continue;
			IL_026D:
			A_0.Read();
			num2 = 12;
		}
		IL_0077:
		throw new ArgumentNullException(RecordTableEnumerator.b("主嬽ℿ♁⅃㑅", num));
		IL_011E:
		throw new XmlException(RecordTableEnumerator.b("椻倽┿㩁㑃⍅⭇㹉⥋⩍灏⩑㥓㩕硗⹙㵛㥝也", num));
		IL_01C8:
		A_0.Read();
	}

	// Token: 0x060022E0 RID: 8928 RVA: 0x0013FF30 File Offset: 0x0013EF30
	internal static string ᜀ(XmlReader A_0)
	{
		int num = 2;
		int num2 = 2;
		string text;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				text = A_0.Value;
				goto IL_0041;
			case 1:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("帷唹主匽ℿ㙁\u0743⥅ⱇ⽉", num)))
				{
					num2 = 0;
					continue;
				}
				return text;
			case 3:
				goto IL_0038;
			case 4:
				goto IL_0049;
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			text = null;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0041;
			}
			if (false)
			{
			}
			num2 = 1;
			continue;
			IL_0041:
			num2 = 4;
		}
		IL_0038:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨷弹崻娽┿ぁ", num));
		IL_0049:
		if (true)
		{
		}
		return text;
	}

	// Token: 0x060022E1 RID: 8929 RVA: 0x0013FFF8 File Offset: 0x0013EFF8
	internal static XLSXChartPrespectiveType ᜀ(string A_0, string A_1, string A_2, string A_3, string A_4, string A_5, string A_6, string A_7)
	{
		XLSXChartPrespectiveType xlsxchartPrespectiveType;
		for (;;)
		{
			xlsxchartPrespectiveType = XLSXChartPrespectiveType.None;
			int num = 0;
			int num2 = 16;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_01D6;
				case 1:
					num2 = 10;
					continue;
				case 2:
					if (true)
					{
					}
					num2 = 9;
					continue;
				case 3:
					num2 = 0;
					continue;
				case 4:
					num2 = 11;
					continue;
				case 5:
					xlsxchartPrespectiveType = (XLSXChartPrespectiveType)num;
					num2 = 17;
					continue;
				case 6:
					if (A_4.Equals(spr\u1CFF.ᜃ[num][2]))
					{
						num2 = 1;
						continue;
					}
					goto IL_0120;
				case 7:
					num2 = 6;
					continue;
				case 8:
					num2 = 13;
					continue;
				case 9:
					if (A_6.Equals(spr\u1CFF.ᜃ[num][6]))
					{
						num2 = 15;
						continue;
					}
					goto IL_0120;
				case 10:
					if (A_5.Equals(spr\u1CFF.ᜃ[num][1]))
					{
						num2 = 8;
						continue;
					}
					goto IL_0120;
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01D6;
					default:
						if (false)
						{
						}
						if (A_1.Equals(spr\u1CFF.ᜃ[num][4]))
						{
							num2 = 3;
							continue;
						}
						goto IL_0120;
					}
					break;
				case 12:
					goto IL_016F;
				case 13:
					if (A_3.Equals(spr\u1CFF.ᜃ[num][5]))
					{
						num2 = 2;
						continue;
					}
					goto IL_0120;
				case 14:
					if (A_0.Equals(spr\u1CFF.ᜃ[num][0]))
					{
						num2 = 4;
						continue;
					}
					goto IL_0120;
				case 15:
					num2 = 18;
					continue;
				case 16:
					goto IL_016F;
				case 17:
					return xlsxchartPrespectiveType;
				case 18:
					if (A_7.Equals(spr\u1CFF.ᜃ[num][7]))
					{
						num2 = 5;
						continue;
					}
					goto IL_0120;
				case 19:
					if (num >= spr\u1CFF.ᜃ.GetLength(0))
					{
						num2 = 20;
						continue;
					}
					num2 = 14;
					continue;
				case 20:
					return xlsxchartPrespectiveType;
				}
				break;
				IL_0120:
				num++;
				num2 = 12;
				continue;
				IL_01D6:
				if (A_2.Equals(spr\u1CFF.ᜃ[num][3]))
				{
					num2 = 7;
					continue;
				}
				goto IL_0120;
				IL_016F:
				num2 = 19;
			}
		}
		return xlsxchartPrespectiveType;
	}

	// Token: 0x060022E2 RID: 8930 RVA: 0x00140260 File Offset: 0x0013F260
	internal static XLSXChartShadowInnerType ᜀ(string A_0, string A_1, string A_2, XmlReader A_3, ChartShadow A_4, spr\u2306 A_5)
	{
		int num = 0;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0149:
			num2 = 2;
			break;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			switch (0)
			{
			default:
				goto IL_00A2;
			}
			break;
		}
		XLSXChartShadowInnerType xlsxchartShadowInnerType;
		int num5;
		for (;;)
		{
			IL_0047:
			int num3;
			switch (num2)
			{
			case 0:
				if (A_1.Equals(spr\u1CFF.ᜂ[num3][1]))
				{
					num2 = 5;
					continue;
				}
				goto IL_00D9;
			case 1:
				num2 = 10;
				continue;
			case 2:
				xlsxchartShadowInnerType = spr\u1AA0.ᜀ(A_0, A_1, A_2, A_4, A_3, true, A_5);
				num2 = 9;
				continue;
			case 3:
				goto IL_0225;
			case 4:
			{
				int num4 = num3;
				num4++;
				xlsxchartShadowInnerType = (XLSXChartShadowInnerType)num4;
				num2 = 19;
				continue;
			}
			case 5:
				num2 = 12;
				continue;
			case 6:
				xlsxchartShadowInnerType = XLSXChartShadowInnerType.None;
				num2 = 20;
				continue;
			case 7:
				goto IL_0225;
			case 8:
				if (num3 >= spr\u1CFF.ᜂ.GetLength(0))
				{
					num2 = 17;
					continue;
				}
				num5++;
				num2 = 11;
				continue;
			case 9:
				return xlsxchartShadowInnerType;
			case 10:
				if (A_2.Equals(RecordTableEnumerator.b("堵䴷嘹倻", num)))
				{
					num2 = 6;
					continue;
				}
				goto IL_0281;
			case 11:
				if (A_0.Equals(spr\u1CFF.ᜂ[num3][0]))
				{
					num2 = 16;
					continue;
				}
				goto IL_00D9;
			case 12:
				if (A_2.Equals(spr\u1CFF.ᜂ[num3][2]))
				{
					num2 = 4;
					continue;
				}
				goto IL_00D9;
			case 13:
				goto IL_0138;
			case 14:
				num2 = 18;
				continue;
			case 15:
				if (A_0.Equals(RecordTableEnumerator.b("堵䴷嘹倻", num)))
				{
					num2 = 14;
					continue;
				}
				goto IL_0281;
			case 16:
				num2 = 0;
				continue;
			case 17:
				goto IL_012C;
			case 18:
				if (A_1.Equals(RecordTableEnumerator.b("堵䴷嘹倻", num)))
				{
					num2 = 1;
					continue;
				}
				goto IL_0281;
			case 19:
				goto IL_012C;
			case 20:
				goto IL_0127;
			}
			goto IL_00A2;
			IL_00D9:
			num3++;
			num2 = 7;
			continue;
			IL_012C:
			num2 = 13;
			continue;
			IL_0225:
			num2 = 8;
			continue;
			IL_0281:
			num3 = 0;
			num2 = 3;
		}
		IL_0127:
		return xlsxchartShadowInnerType;
		IL_0138:
		if (num5 == spr\u1CFF.ᜂ.GetLength(0))
		{
			goto IL_0149;
		}
		return xlsxchartShadowInnerType;
		IL_00A2:
		num5 = 0;
		xlsxchartShadowInnerType = XLSXChartShadowInnerType.None;
		num2 = 15;
		goto IL_0047;
	}

	// Token: 0x060022E3 RID: 8931 RVA: 0x00140500 File Offset: 0x0013F500
	internal static XLSXChartShadowInnerType ᜀ(string A_0, string A_1, string A_2, ChartShadow A_3, XmlReader A_4, bool A_5, spr\u2306 A_6)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			XLSXChartShadowInnerType xlsxchartShadowInnerType;
			for (;;)
			{
				xlsxchartShadowInnerType = XLSXChartShadowInnerType.InsideBottom;
				A_3.HasCustomStyle = A_5;
				A_3.Blur = Convert.ToInt32(A_0) / 12700;
				A_3.Distance = Convert.ToInt32(A_1) / 12700;
				A_3.Angle = Convert.ToInt32(A_2) / 60000;
				A_4.Read();
				int num2 = 6;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("㭇⥉\u244b⭍㵏㝑\u1753㩕⩗", num)))
						{
							num2 = 3;
							continue;
						}
						num2 = 20;
						continue;
					}
					case 1:
						A_3.Transparency = 100 - Convert.ToInt32(A_4.Value) / 1000;
						num2 = 29;
						continue;
					case 2:
						A_4.Read();
						num2 = 33;
						continue;
					case 3:
						num2 = 14;
						continue;
					case 4:
						goto IL_0481;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0183;
						default:
							if (false)
							{
							}
							goto IL_0295;
						}
						break;
					case 6:
						goto IL_0295;
					case 7:
					{
						string localName2;
						if ((localName2 = A_4.LocalName) != null)
						{
							num2 = 30;
							continue;
						}
						goto IL_04D9;
					}
					case 8:
						goto IL_0183;
					case 9:
					{
						string value = A_4.Value;
						A_3.Color = A_6.ᜎ(value);
						num2 = 27;
						continue;
					}
					case 10:
						goto IL_0295;
					case 11:
						if (A_4.NodeType == XmlNodeType.Element)
						{
							num2 = 31;
							continue;
						}
						A_4.Skip();
						num2 = 28;
						continue;
					case 12:
						if (A_4.NodeType == XmlNodeType.EndElement)
						{
							num2 = 13;
							continue;
						}
						num2 = 40;
						continue;
					case 13:
						goto IL_02BB;
					case 14:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("㭇㡉⭋ⱍፏ㹑♓", num)))
						{
							num2 = 8;
							continue;
						}
						num2 = 16;
						continue;
					}
					case 15:
						if (A_4.NodeType == XmlNodeType.EndElement)
						{
							num2 = 17;
							continue;
						}
						num2 = 11;
						continue;
					case 16:
						if (A_4.MoveToAttribute(RecordTableEnumerator.b("㹇⭉⁋", num)))
						{
							num2 = 23;
							continue;
						}
						goto IL_0522;
					case 17:
						goto IL_027F;
					case 18:
						goto IL_0295;
					case 19:
						goto IL_0522;
					case 20:
						if (A_4.MoveToAttribute(RecordTableEnumerator.b("㹇⭉⁋", num)))
						{
							num2 = 9;
							continue;
						}
						goto IL_02C0;
					case 21:
					{
						string localName;
						if ((localName = A_4.LocalName) != null)
						{
							num2 = 44;
							continue;
						}
						goto IL_022A;
					}
					case 22:
						goto IL_0194;
					case 23:
					{
						string value2 = A_4.Value;
						int num3 = int.Parse(value2, NumberStyles.HexNumber, null);
						A_3.Color = spr\u1D39.ᜀ(num3);
						num2 = 19;
						continue;
					}
					case 24:
					{
						string localName2;
						if (localName2 == RecordTableEnumerator.b("⥇♉㱋♍ㅏ", num))
						{
							num2 = 41;
							continue;
						}
						goto IL_04D9;
					}
					case 25:
						num2 = 0;
						continue;
					case 26:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("㡇㡉㽋㩍ፏ㹑♓", num)))
						{
							num2 = 25;
							continue;
						}
						num2 = 42;
						continue;
					}
					case 27:
						goto IL_02C0;
					case 28:
						goto IL_0194;
					case 29:
						goto IL_0194;
					case 30:
						num2 = 24;
						continue;
					case 31:
						num2 = 7;
						continue;
					case 32:
						goto IL_0295;
					case 33:
						goto IL_0194;
					case 34:
					{
						string value3 = A_4.Value;
						A_3.Color = A_6.ᜎ(value3);
						num2 = 4;
						continue;
					}
					case 35:
						num2 = 21;
						continue;
					case 36:
						goto IL_0295;
					case 37:
						goto IL_0194;
					case 38:
						if (A_4.MoveToAttribute(RecordTableEnumerator.b("㹇⭉⁋", num)))
						{
							num2 = 1;
							continue;
						}
						A_3.Transparency = 100000;
						num2 = 37;
						continue;
					case 39:
						if (!A_4.IsEmptyElement)
						{
							if (true)
							{
							}
							num2 = 2;
							continue;
						}
						goto IL_027F;
					case 40:
						if (A_4.NodeType == XmlNodeType.Element)
						{
							num2 = 35;
							continue;
						}
						A_4.Skip();
						num2 = 32;
						continue;
					case 41:
						num2 = 38;
						continue;
					case 42:
						if (A_4.MoveToAttribute(RecordTableEnumerator.b("㹇⭉⁋", num)))
						{
							num2 = 34;
							continue;
						}
						goto IL_0481;
					case 43:
						goto IL_022A;
					case 44:
						num2 = 26;
						continue;
					}
					break;
					IL_0183:
					num2 = 43;
					continue;
					IL_0194:
					num2 = 15;
					continue;
					IL_022A:
					A_4.Skip();
					num2 = 36;
					continue;
					IL_027F:
					A_4.Read();
					num2 = 10;
					continue;
					IL_0295:
					num2 = 12;
					continue;
					IL_02C0:
					A_4.MoveToElement();
					spr\u1AA0.ᜀ(A_4, A_3);
					num2 = 5;
					continue;
					IL_0481:
					A_4.MoveToElement();
					spr\u1AA0.ᜀ(A_4, A_3);
					num2 = 18;
					continue;
					IL_04D9:
					A_4.Skip();
					num2 = 22;
					continue;
					IL_0522:
					A_4.MoveToElement();
					num2 = 39;
				}
			}
			IL_02BB:
			A_4.Read();
			return xlsxchartShadowInnerType;
		}
		}
	}

	// Token: 0x060022E4 RID: 8932 RVA: 0x00140AF8 File Offset: 0x0013FAF8
	private static GradientColorType ᜃ(GradientStops A_0)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num2 = 6;
			for (;;)
			{
				GradientColorType gradientColorType;
				int count;
				GradientColorType gradientColorType2;
				GradientColorType gradientColorType3;
				switch (num2)
				{
				case 0:
					goto IL_0080;
				case 1:
					gradientColorType = GradientColorType.OneColor;
					goto IL_0216;
				case 2:
					if (count == 2)
					{
						num2 = 9;
						continue;
					}
					num2 = 15;
					continue;
				case 3:
					num2 = 14;
					continue;
				case 4:
					gradientColorType = GradientColorType.TwoColor;
					goto IL_0216;
				case 5:
				{
					XlsGradientStop xlsGradientStop;
					XlsGradientStop xlsGradientStop2;
					if (!(xlsGradientStop.OColor == xlsGradientStop2.OColor))
					{
						num2 = 3;
						continue;
					}
					num2 = 7;
					continue;
				}
				case 7:
					gradientColorType2 = GradientColorType.OneColor;
					goto IL_01CD;
				case 8:
				{
					XlsGradientStop xlsGradientStop3;
					XlsGradientStop xlsGradientStop4;
					if (!(xlsGradientStop3.OColor == xlsGradientStop4.OColor))
					{
						num2 = 11;
						continue;
					}
					num2 = 1;
					continue;
				}
				case 9:
				{
					XlsGradientStop xlsGradientStop3 = A_0[0];
					XlsGradientStop xlsGradientStop4 = A_0[1];
					num2 = 8;
					continue;
				}
				case 10:
					return gradientColorType3;
				case 11:
					num2 = 4;
					continue;
				case 12:
				{
					XlsGradientStop xlsGradientStop = A_0[0];
					XlsGradientStop xlsGradientStop2 = A_0[1];
					XlsGradientStop xlsGradientStop5 = A_0[2];
					num2 = 17;
					continue;
				}
				case 13:
					return gradientColorType3;
				case 14:
					gradientColorType2 = GradientColorType.TwoColor;
					goto IL_01CD;
				case 15:
					if (count == 3)
					{
						goto IL_00CA;
					}
					return gradientColorType3;
				case 16:
					num2 = 5;
					continue;
				case 17:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00CA;
					default:
					{
						if (false)
						{
						}
						XlsGradientStop xlsGradientStop;
						XlsGradientStop xlsGradientStop5;
						if (xlsGradientStop.OColor == xlsGradientStop5.OColor)
						{
							num2 = 16;
							continue;
						}
						return gradientColorType3;
					}
					}
					break;
				}
				if (A_0 == null)
				{
					num2 = 0;
					continue;
				}
				gradientColorType3 = (GradientColorType)(-1);
				count = A_0.Count;
				num2 = 2;
				continue;
				IL_00CA:
				num2 = 12;
				continue;
				IL_01CD:
				gradientColorType3 = gradientColorType2;
				num2 = 13;
				continue;
				IL_0216:
				gradientColorType3 = gradientColorType;
				num2 = 10;
			}
			IL_0080:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("✿ぁ╃≅ⅇ⽉≋㩍\u034f♑㭓♕⭗", num));
		}
		}
	}

	// Token: 0x060022E5 RID: 8933 RVA: 0x00140D3C File Offset: 0x0013FD3C
	private static GradientVariantsType ᜀ(GradientStops A_0, GradientStyleType A_1, GradientColorType A_2, bool A_3)
	{
		int num = 9;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0134:
			num2 = 9;
			break;
		default:
			if (true)
			{
			}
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
			GradientVariantsType gradientVariantsType;
			GradientVariantsType gradientVariantsType2;
			bool flag;
			bool isDoubled;
			switch (num2)
			{
			case 0:
				num2 = 8;
				continue;
			case 2:
				num2 = 10;
				continue;
			case 3:
				return gradientVariantsType;
			case 4:
				goto IL_0097;
			case 5:
				gradientVariantsType2 = GradientVariantsType.ShadingVariants1;
				goto IL_0154;
			case 6:
				return gradientVariantsType;
			case 7:
				return gradientVariantsType;
			case 8:
				return gradientVariantsType;
			case 9:
				if (!flag)
				{
					num2 = 2;
					continue;
				}
				num2 = 5;
				continue;
			case 10:
				gradientVariantsType2 = GradientVariantsType.ShadingVariants2;
				goto IL_0154;
			case 11:
				switch (A_1)
				{
				case GradientStyleType.Horizontal:
				case GradientStyleType.Vertical:
				case GradientStyleType.Diagonl_Up:
					gradientVariantsType = spr\u1AA0.ᜀ(flag, isDoubled);
					num2 = 12;
					continue;
				case GradientStyleType.Diagonl_Down:
					gradientVariantsType = spr\u1AA0.ᜁ(flag, isDoubled);
					num2 = 6;
					continue;
				case GradientStyleType.From_Corner:
					gradientVariantsType = spr\u1AA0.ᜀ(A_0.FillToRect);
					num2 = 7;
					continue;
				case GradientStyleType.From_Center:
					goto IL_0134;
				default:
					num2 = 0;
					continue;
				}
				break;
			case 12:
				return gradientVariantsType;
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			gradientVariantsType = GradientVariantsType.ShadingVariants1;
			flag = spr\u1AA0.ᜀ(A_0, A_2, A_3);
			isDoubled = A_0.IsDoubled;
			num2 = 11;
			continue;
			IL_0154:
			gradientVariantsType = gradientVariantsType2;
			num2 = 3;
		}
		IL_0097:
		throw new ArgumentNullException(RecordTableEnumerator.b("堾㍀≂⅄⹆ⱈ╊㥌ᱎ═㱒╔\u2456", num));
	}

	// Token: 0x060022E6 RID: 8934 RVA: 0x00140EE8 File Offset: 0x0013FEE8
	private static GradientVariantsType ᜁ(bool A_0, bool A_1)
	{
		int num = 8;
		GradientVariantsType gradientVariantsType;
		for (;;)
		{
			switch (num)
			{
			case 0:
				gradientVariantsType = GradientVariantsType.ShadingVariants3;
				num = 7;
				continue;
			case 1:
				goto IL_009B;
			case 2:
				if (A_0)
				{
					num = 10;
					continue;
				}
				gradientVariantsType = GradientVariantsType.ShadingVariants2;
				num = 9;
				continue;
			case 3:
				if (A_1)
				{
					num = 6;
					continue;
				}
				goto IL_00C5;
			case 4:
				goto IL_0085;
			case 5:
				return gradientVariantsType;
			case 6:
				gradientVariantsType = GradientVariantsType.ShadingVariants4;
				num = 4;
				continue;
			case 7:
				goto IL_0076;
			case 9:
				goto IL_0091;
			case 10:
				gradientVariantsType = GradientVariantsType.ShadingVariants1;
				num = 5;
				continue;
			case 11:
				if (!A_1)
				{
					num = 2;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_009B;
				default:
					if (false)
					{
					}
					num = 0;
					continue;
				}
				break;
			}
			if (A_0)
			{
				num = 1;
				continue;
			}
			goto IL_00C5;
			IL_009B:
			num = 3;
			continue;
			IL_00C5:
			num = 11;
		}
		IL_0076:
		IL_0085:
		return gradientVariantsType;
		IL_0091:
		if (true)
		{
		}
		return gradientVariantsType;
	}

	// Token: 0x060022E7 RID: 8935 RVA: 0x00140FF8 File Offset: 0x0013FFF8
	private static GradientVariantsType ᜀ(bool A_0, bool A_1)
	{
		int num = 4;
		GradientVariantsType gradientVariantsType;
		for (;;)
		{
			switch (num)
			{
			case 0:
				gradientVariantsType = GradientVariantsType.ShadingVariants3;
				num = 1;
				continue;
			case 1:
				return gradientVariantsType;
			case 2:
				if (!A_1)
				{
					num = 8;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0093;
				default:
					if (false)
					{
					}
					num = 0;
					continue;
				}
				break;
			case 3:
				return gradientVariantsType;
			case 5:
				return gradientVariantsType;
			case 6:
				gradientVariantsType = GradientVariantsType.ShadingVariants4;
				num = 5;
				continue;
			case 7:
				goto IL_0093;
			case 8:
				if (A_0)
				{
					num = 10;
					continue;
				}
				gradientVariantsType = GradientVariantsType.ShadingVariants1;
				num = 3;
				continue;
			case 9:
				if (A_1)
				{
					num = 6;
					continue;
				}
				goto IL_00BD;
			case 10:
				gradientVariantsType = GradientVariantsType.ShadingVariants2;
				num = 11;
				continue;
			case 11:
				return gradientVariantsType;
			}
			if (A_0)
			{
				num = 7;
				continue;
			}
			goto IL_00BD;
			IL_0093:
			num = 9;
			continue;
			IL_00BD:
			if (true)
			{
			}
			num = 2;
		}
		return gradientVariantsType;
	}

	// Token: 0x060022E8 RID: 8936 RVA: 0x00141108 File Offset: 0x00140108
	private static GradientVariantsType ᜀ(Rectangle A_0)
	{
		switch (0)
		{
		default:
		{
			GradientVariantsType gradientVariantsType;
			for (;;)
			{
				Rectangle[] u171A = XlsShapeFill.\u171A;
				gradientVariantsType = GradientVariantsType.ShadingVariants1;
				int num = 0;
				int num2 = u171A.Length;
				int num3 = 3;
				for (;;)
				{
					if (true)
					{
					}
					switch (num3)
					{
					case 0:
						gradientVariantsType = (GradientVariantsType)num;
						num3 = 6;
						continue;
					case 1:
						return gradientVariantsType;
					case 2:
						goto IL_00C4;
					case 3:
						goto IL_00C4;
					case 4:
						if (u171A[num] == A_0)
						{
							num3 = 0;
							continue;
						}
						goto IL_0054;
					case 5:
						if (num >= num2)
						{
							num3 = 1;
							continue;
						}
						num3 = 4;
						continue;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0054;
						default:
							goto IL_0084;
						}
						break;
					}
					break;
					IL_0054:
					num++;
					num3 = 2;
					continue;
					IL_00C4:
					num3 = 5;
				}
			}
			IL_0084:
			if (false)
			{
			}
			return gradientVariantsType;
		}
		}
	}

	// Token: 0x060022E9 RID: 8937 RVA: 0x001411F8 File Offset: 0x001401F8
	private static bool ᜀ(GradientStops A_0, GradientColorType A_1, bool A_2)
	{
		int num = 19;
		int num2 = 10;
		for (;;)
		{
			bool flag;
			switch (num2)
			{
			case 0:
				if (A_0[0].Shade <= 0)
				{
					num2 = 1;
					continue;
				}
				goto IL_0072;
			case 1:
				num2 = 5;
				continue;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A8;
				default:
					goto IL_006A;
				}
				break;
			case 3:
				return flag;
			case 4:
				switch (A_1)
				{
				case GradientColorType.OneColor:
					num2 = 0;
					continue;
				case GradientColorType.TwoColor:
					flag = false;
					if (true)
					{
					}
					num2 = 6;
					continue;
				case GradientColorType.Preset:
					flag = A_2;
					num2 = 3;
					continue;
				default:
					num2 = 7;
					continue;
				}
				break;
			case 5:
				if (A_0[0].Tint > 0)
				{
					num2 = 8;
					continue;
				}
				return flag;
			case 6:
				return flag;
			case 7:
				num2 = 11;
				continue;
			case 8:
				goto IL_0072;
			case 9:
				return flag;
			case 11:
				return flag;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			goto IL_00A8;
			IL_0072:
			flag = true;
			num2 = 9;
			continue;
			IL_00A8:
			flag = false;
			num2 = 4;
		}
		IL_006A:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("⹈㥊ⱌ⭎㡐㙒㭔⍖\u0a58⽚㉜⽞በ", num));
	}

	// Token: 0x060022EA RID: 8938 RVA: 0x0014135C File Offset: 0x0014035C
	private static GradientStyleType ᜂ(GradientStops A_0)
	{
		int num = 1;
		int num2 = 0;
		GradientStyleType gradientStyleType;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				return gradientStyleType;
			case 2:
			{
				GradientType gradientType;
				switch (gradientType)
				{
				case GradientType.Liniar:
					gradientStyleType = spr\u1AA0.ᜀ(A_0);
					num2 = 3;
					continue;
				case GradientType.Circle:
					return gradientStyleType;
				case GradientType.Rect:
					gradientStyleType = spr\u1AA0.ᜁ(A_0);
					num2 = 5;
					continue;
				default:
					num2 = 4;
					continue;
				}
				break;
			}
			case 3:
				goto IL_0051;
			case 4:
				num2 = 1;
				continue;
			case 5:
				return gradientStyleType;
			case 6:
				goto IL_0040;
			}
			if (A_0 == null)
			{
				num2 = 6;
			}
			else
			{
				gradientStyleType = GradientStyleType.Horizontal;
				GradientType gradientType = A_0.GradientType;
				num2 = 2;
			}
		}
		IL_0040:
		throw new ArgumentNullException(RecordTableEnumerator.b("倶䬸娺夼嘾⑀ⵂㅄᑆ㵈⑊㵌㱎", num));
		IL_0051:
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
		return gradientStyleType;
	}

	// Token: 0x060022EB RID: 8939 RVA: 0x00141450 File Offset: 0x00140450
	private static GradientStyleType ᜁ(GradientStops A_0)
	{
		int num = 7;
		if (true)
		{
		}
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0088;
			case 1:
				if (!(A_0.FillToRect == XlsShapeFill.\u1719))
				{
					num2 = 0;
					continue;
				}
				return GradientStyleType.From_Center;
			case 3:
				goto IL_003C;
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
		throw new ArgumentNullException(RecordTableEnumerator.b("娼䴾\u2040❂ⱄ≆❈㽊Ṍ㭎㹐⍒♔", num));
		IL_0088:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_003C;
		}
		if (false)
		{
		}
		return GradientStyleType.From_Corner;
	}

	// Token: 0x060022EC RID: 8940 RVA: 0x001414FC File Offset: 0x001404FC
	private static GradientStyleType ᜀ(GradientStops A_0)
	{
		int num = 5;
		int num2 = 7;
		GradientStyleType gradientStyleType;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				gradientStyleType = GradientStyleType.Diagonl_Down;
				num2 = 1;
				continue;
			case 1:
				goto IL_00FD;
			case 2:
			{
				int angle;
				if (angle <= 5400000)
				{
					num2 = 9;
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
					num2 = 5;
					continue;
				}
				break;
			}
			case 3:
				goto IL_00DA;
			case 4:
				return gradientStyleType;
			case 5:
			{
				int angle;
				if (angle <= 18900000)
				{
					num2 = 0;
					continue;
				}
				gradientStyleType = GradientStyleType.Diagonl_Up;
				num2 = 3;
				continue;
			}
			case 6:
				goto IL_009C;
			case 8:
				goto IL_0054;
			case 9:
				gradientStyleType = GradientStyleType.Horizontal;
				num2 = 6;
				continue;
			case 10:
			{
				int angle;
				if (angle == 0)
				{
					num2 = 11;
					continue;
				}
				num2 = 2;
				continue;
			}
			case 11:
				gradientStyleType = GradientStyleType.Vertical;
				num2 = 4;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 8;
			}
			else
			{
				int angle = A_0.Angle;
				num2 = 10;
			}
		}
		IL_0054:
		throw new ArgumentNullException(RecordTableEnumerator.b("尺似帾╀⩂⁄⥆㵈ᡊ㥌⁎⅐⁒", num));
		IL_009C:
		IL_00DA:
		return gradientStyleType;
		IL_00FD:
		if (true)
		{
		}
		return gradientStyleType;
	}

	// Token: 0x060022ED RID: 8941 RVA: 0x00141648 File Offset: 0x00140648
	private static GradientPresetType ᜀ(GradientStops A_0, out bool A_1)
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			GradientPresetType gradientPresetType;
			for (;;)
			{
				GradientStops gradientStops2;
				int num3;
				int num4;
				GradientPresetType[] array;
				switch (num2)
				{
				case 0:
					goto IL_0141;
				case 2:
					A_0 = A_0.ShrinkGradientStops();
					num2 = 6;
					continue;
				case 3:
					return gradientPresetType;
				case 4:
					goto IL_0071;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0179;
					default:
						goto IL_009B;
					}
					break;
				case 6:
					goto IL_0160;
				case 7:
				{
					GradientStops gradientStops;
					if (gradientStops.ᜀ(gradientStops2))
					{
						num2 = 14;
						continue;
					}
					num3++;
					num2 = 0;
					continue;
				}
				case 8:
					return gradientPresetType;
				case 9:
					if (A_0.IsDoubled)
					{
						num2 = 2;
						continue;
					}
					goto IL_0160;
				case 10:
				{
					GradientStops gradientStops;
					if (gradientStops.ᜀ(A_0))
					{
						num2 = 11;
						continue;
					}
					num2 = 7;
					continue;
				}
				case 11:
				{
					GradientPresetType gradientPresetType2;
					gradientPresetType = gradientPresetType2;
					num2 = 3;
					continue;
				}
				case 12:
				{
					if (num3 >= num4)
					{
						num2 = 8;
						continue;
					}
					GradientPresetType gradientPresetType2 = array[num3];
					GradientStops gradientStops = XlsShapeFill.ᜀ(gradientPresetType2);
					num2 = 10;
					continue;
				}
				case 13:
					goto IL_0141;
				case 14:
				{
					A_1 = true;
					GradientPresetType gradientPresetType2;
					gradientPresetType = gradientPresetType2;
					num2 = 5;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 4;
					continue;
				}
				array = (GradientPresetType[])Enum.GetValues(typeof(GradientPresetType));
				num2 = 9;
				continue;
				IL_0141:
				num2 = 12;
				continue;
				IL_0179:
				if (true)
				{
				}
				num2 = 13;
				continue;
				IL_0160:
				A_1 = false;
				gradientPresetType = (GradientPresetType)(-1);
				gradientStops2 = A_0.Clone();
				gradientStops2.InvertGradientStops();
				num3 = 0;
				num4 = array.Length;
				goto IL_0179;
			}
			IL_0071:
			throw new ArgumentNullException(RecordTableEnumerator.b("倶䬸娺夼嘾⑀ⵂㅄᑆ㵈⑊㵌㱎", num));
			IL_009B:
			if (false)
			{
			}
			return gradientPresetType;
		}
		}
	}

	// Token: 0x060022EE RID: 8942 RVA: 0x00141840 File Offset: 0x00140840
	private static void ᜀ(GradientStops A_0, GradientColorType A_1, IShapeFill A_2)
	{
		int num = 2;
		int num2 = 8;
		for (;;)
		{
			double num5;
			switch (num2)
			{
			case 0:
				goto IL_013B;
			case 1:
			{
				int num3 = Math.Max(A_0[0].Tint, A_0[1].Tint);
				int num4 = Math.Max(A_0[0].Shade, A_0[1].Shade);
				num2 = 11;
				continue;
			}
			case 2:
			{
				int num3;
				num5 = 1.0 - (double)num3 / 100000.0;
				num2 = 0;
				continue;
			}
			case 3:
				goto IL_013B;
			case 4:
				goto IL_005C;
			case 5:
				if (A_1 == GradientColorType.OneColor)
				{
					num2 = 1;
					continue;
				}
				return;
			case 6:
				return;
			case 7:
				goto IL_013B;
			case 9:
				goto IL_00D0;
			case 10:
				if (A_2 == null)
				{
					num2 = 9;
					continue;
				}
				num2 = 5;
				continue;
			case 11:
			{
				int num4;
				if (num4 > 0)
				{
					num2 = 12;
					continue;
				}
				num2 = 13;
				continue;
			}
			case 12:
			{
				int num4;
				num5 = (double)num4 / 100000.0;
				if (true)
				{
				}
				num2 = 7;
				continue;
			}
			case 13:
			{
				int num3;
				if (num3 <= 0)
				{
					num5 = 0.5;
					num2 = 3;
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
					num2 = 2;
					continue;
				}
				break;
			}
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			num2 = 10;
			continue;
			IL_013B:
			A_2.GradientDegree = num5;
			num2 = 6;
		}
		IL_005C:
		throw new ArgumentNullException(RecordTableEnumerator.b("強䠹崻娽⤿❁⩃㉅ᭇ㹉⍋㹍⍏", num));
		IL_00D0:
		throw new ArgumentNullException(RecordTableEnumerator.b("怷嘹伻砽⤿⹁⡃", num));
	}

	// Token: 0x04001207 RID: 4615
	private const string ᜀ = "null";

	// Token: 0x04001208 RID: 4616
	private const int ᜁ = 100;

	// Token: 0x04001209 RID: 4617
	private const int ᜂ = 0;

	// Token: 0x0400120A RID: 4618
	private const int ᜃ = 0;

	// Token: 0x0400120B RID: 4619
	private const int ᜄ = 0;

	// Token: 0x0400120C RID: 4620
	private static Dictionary<KeyValuePair<string, string>, ChartLinePatternType> ᜅ;

	// Token: 0x0400120D RID: 4621
	private static XlsWorkbook ᜆ;
}
