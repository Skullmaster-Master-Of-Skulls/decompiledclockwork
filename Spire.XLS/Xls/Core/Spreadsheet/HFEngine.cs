using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using Spire.Xls.Core.Spreadsheet.Collections;

namespace Spire.Xls.Core.Spreadsheet
{
	// Token: 0x0200063C RID: 1596
	public class HFEngine : RichTextString, IHFEngine
	{
		// Token: 0x06006169 RID: 24937 RVA: 0x003D9B94 File Offset: 0x003D8B94
		internal HFEngine(spr\u1DF5 A_0, object A_1)
			: base(A_0, A_1)
		{
			this.ᜁ = new spr\u223A();
		}

		// Token: 0x0600616A RID: 24938 RVA: 0x003D9BC0 File Offset: 0x003D8BC0
		public void Parse(string strText)
		{
			int num = 7;
			switch (0)
			{
			default:
			{
				int num2 = 6;
				for (;;)
				{
					int num3;
					int num4;
					StringBuilder stringBuilder;
					XlsFont defaultFont;
					switch (num2)
					{
					case 0:
						goto IL_010C;
					case 1:
						goto IL_010C;
					case 2:
						if (true)
						{
						}
						goto IL_010C;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0073;
						default:
						{
							if (false)
							{
							}
							if (num3 >= 0)
							{
								num2 = 7;
								continue;
							}
							string text = strText.Substring(num4);
							stringBuilder.Append(text);
							this.ᜀ(stringBuilder, defaultFont);
							int length;
							num4 = length;
							num2 = 0;
							continue;
						}
						}
						break;
					case 4:
						goto IL_014D;
					case 5:
						return;
					case 7:
						goto IL_0073;
					case 8:
					{
						if (strText.Length == 0)
						{
							num2 = 4;
							continue;
						}
						num4 = 0;
						int length = strText.Length;
						this.ᜁ = new spr\u223A();
						this.ᜌ.Clear();
						this.ᜌ.Add(this.DefaultFont);
						defaultFont = this.DefaultFont;
						stringBuilder = new StringBuilder(length);
						num2 = 1;
						continue;
					}
					case 9:
						num2 = 8;
						continue;
					case 10:
					{
						int length;
						if (num4 >= length)
						{
							num2 = 5;
							continue;
						}
						num3 = strText.IndexOf(RecordTableEnumerator.b("\u1b3c", num), num4);
						num2 = 3;
						continue;
					}
					}
					if (strText != null)
					{
						num2 = 9;
						continue;
					}
					break;
					IL_0073:
					string text2 = strText.Substring(num4, num3 - num4);
					stringBuilder.Append(text2);
					num4 = num3 + 1;
					this.ᜀ(strText, stringBuilder, ref num4, ref defaultFont);
					num2 = 2;
					continue;
					IL_010C:
					num2 = 10;
				}
				IL_0105:
				this.Clear();
				return;
				IL_014D:
				goto IL_0105;
			}
			}
		}

		// Token: 0x0600616B RID: 24939 RVA: 0x003D9D98 File Offset: 0x003D8D98
		public string GetHeaderFooterString()
		{
			StringBuilder stringBuilder;
			int num;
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
					for (;;)
					{
						stringBuilder = new StringBuilder();
						SortedList<int, int> sortedList = this.ᜁ.ᜇ();
						IList<int> keys = sortedList.Keys;
						IList<int> values = sortedList.Values;
						XlsFont xlsFont = null;
						num = 0;
						int num2 = 0;
						int num3 = this.ᜁ.ᜆ();
						int num4 = 2;
						for (;;)
						{
							if (true)
							{
							}
							switch (num4)
							{
							case 0:
								goto IL_008F;
							case 1:
								goto IL_00B4;
							case 2:
								goto IL_008F;
							case 3:
							{
								if (num2 >= num3)
								{
									num4 = 1;
									continue;
								}
								int num5 = values[num2];
								int num6 = keys[num2];
								XlsFont xlsFont2 = this.ᜌ[num5];
								this.ᜀ(stringBuilder, num, num6);
								this.ᜅ(stringBuilder, xlsFont, xlsFont2);
								num = num6;
								xlsFont = xlsFont2;
								num2++;
								num4 = 0;
								continue;
							}
							}
							break;
							IL_008F:
							num4 = 3;
						}
					}
					break;
				}
				break;
			}
			IL_00B4:
			this.ᜀ(stringBuilder, num, this.ᜁ.ᜏ().Length);
			return stringBuilder.ToString();
		}

		// Token: 0x0600616C RID: 24940 RVA: 0x003D9ED0 File Offset: 0x003D8ED0
		private void ᜀ(string A_0, StringBuilder A_1, ref int A_2, ref XlsFont A_3)
		{
			int num = 13;
			switch (0)
			{
			default:
			{
				int num2 = 14;
				int num3;
				char c;
				FontUnderlineType underline;
				FontUnderlineType underline2;
				for (;;)
				{
					char c2;
					int length;
					switch (num2)
					{
					case 0:
						goto IL_02A6;
					case 1:
						goto IL_02C9;
					case 2:
						return;
					case 3:
						goto IL_02A6;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num3 = 0;
							num2 = 3;
							continue;
						}
						break;
					case 5:
						c = A_0[A_2];
						num2 = 0;
						continue;
					case 6:
						if (c2 != 'E')
						{
							num2 = 8;
							continue;
						}
						this.ᜀ(A_1, A_3);
						A_3 = A_3.TypedClone();
						underline = A_3.Underline;
						num2 = 15;
						continue;
					case 7:
						num2 = 6;
						continue;
					case 8:
						num2 = 9;
						continue;
					case 9:
						switch (c2)
						{
						case 'S':
							goto IL_0300;
						case 'T':
						case 'V':
						case 'W':
							goto IL_035E;
						case 'U':
							this.ᜀ(A_1, A_3);
							A_3 = A_3.TypedClone();
							underline2 = A_3.Underline;
							num2 = 10;
							continue;
						case 'X':
							goto IL_032F;
						case 'Y':
							goto IL_01A6;
						default:
							num2 = 13;
							continue;
						}
						break;
					case 10:
						goto IL_00FE;
					case 11:
						goto IL_02E6;
					case 12:
						if (char.IsDigit(c))
						{
							if (true)
							{
							}
							num2 = 4;
							continue;
						}
						goto IL_040A;
					case 13:
						num2 = 16;
						continue;
					case 15:
						goto IL_0138;
					case 16:
						goto IL_035E;
					case 17:
					{
						int num4;
						int num5;
						string text = A_0.Substring(num4, num5 - num4);
						this.ᜀ(A_1, A_3);
						A_3 = A_3.TypedClone();
						this.ᜀ(A_3, text);
						A_2 = num5 + 1;
						num2 = 2;
						continue;
					}
					case 18:
					{
						int num5;
						if (num5 != -1)
						{
							num2 = 17;
							continue;
						}
						goto IL_035E;
					}
					case 19:
					{
						if (c2 != '"')
						{
							num2 = 7;
							continue;
						}
						int num4 = A_2 + 1;
						int num5 = A_0.IndexOf('"', num4);
						num2 = 18;
						continue;
					}
					case 20:
						num2 = 11;
						continue;
					case 21:
						if (A_2 < length)
						{
							num2 = 5;
							continue;
						}
						goto IL_00B3;
					case 22:
						if (!char.IsDigit(c))
						{
							num2 = 1;
							continue;
						}
						num3 = 10 * num3 + (int)c - 48;
						A_2++;
						num2 = 21;
						continue;
					}
					if (A_0 == null)
					{
						num2 = 20;
						continue;
					}
					length = A_0.Length;
					c = A_0[A_2];
					c2 = c;
					num2 = 19;
					continue;
					IL_02A6:
					num2 = 22;
					continue;
					IL_035E:
					num2 = 12;
				}
				IL_00B3:
				this.ᜀ(A_1, A_3);
				A_3 = A_3.TypedClone();
				A_3.Size = (double)num3;
				return;
				IL_00FE:
				A_3.Underline = ((underline2 == FontUnderlineType.SingleAccounting) ? FontUnderlineType.None : FontUnderlineType.SingleAccounting);
				A_2++;
				return;
				IL_0138:
				A_3.Underline = ((underline == FontUnderlineType.DoubleAccounting) ? FontUnderlineType.None : FontUnderlineType.DoubleAccounting);
				A_2++;
				return;
				IL_01A6:
				this.ᜀ(A_1, A_3);
				A_3 = A_3.TypedClone();
				A_3.IsSubscript = !A_3.IsSubscript;
				A_2++;
				return;
				IL_02C9:
				goto IL_00B3;
				IL_02E6:
				throw new ArgumentNullException(RecordTableEnumerator.b("あㅄ㕆ᵈ⹊㕌㭎", num));
				IL_0300:
				this.ᜀ(A_1, A_3);
				A_3 = A_3.TypedClone();
				A_3.IsStrikethrough = !A_3.IsStrikethrough;
				A_2++;
				return;
				IL_032F:
				this.ᜀ(A_1, A_3);
				A_3 = A_3.TypedClone();
				A_3.IsSuperscript = !A_3.IsSuperscript;
				A_2++;
				return;
				IL_040A:
				A_1.Append(RecordTableEnumerator.b("敂", num));
				A_1.Append(c);
				A_2++;
				return;
			}
			}
		}

		// Token: 0x0600616D RID: 24941 RVA: 0x003DA30C File Offset: 0x003D930C
		private void ᜀ(StringBuilder A_0, XlsFont A_1)
		{
			for (;;)
			{
				for (;;)
				{
					int length = this.ᜁ.ᜏ().Length;
					spr\u223A spr_u223A = this.ᜁ;
					spr_u223A.ᜁ(spr_u223A.ᜏ() + A_0.ToString());
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							return;
						case 1:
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
								int num2 = this.AddFont(A_1);
								this.ᜁ.ᜀ(length, length + A_0.Length - 1, num2);
								A_0.Length = 0;
								if (true)
								{
								}
								num = 0;
								continue;
							}
							}
							break;
						case 2:
							if (A_0.Length > 0)
							{
								num = 1;
								continue;
							}
							return;
						}
						break;
					}
				}
			}
		}

		// Token: 0x0600616E RID: 24942 RVA: 0x003DA3D8 File Offset: 0x003D93D8
		protected override int AddFont(IFont fontToAdd)
		{
			int num = 19;
			int num2 = 7;
			for (;;)
			{
				int num3;
				int count;
				switch (num2)
				{
				case 0:
					goto IL_0091;
				case 1:
					goto IL_0047;
				case 2:
					goto IL_0091;
				case 3:
				{
					XlsFont xlsFont;
					if (xlsFont == fontToAdd)
					{
						num2 = 5;
						continue;
					}
					num3++;
					num2 = 2;
					continue;
				}
				case 4:
					goto IL_00D9;
				case 5:
					return num3;
				case 6:
					if (num3 < count)
					{
						XlsFont xlsFont = this.ᜌ[num3];
						num2 = 3;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0047;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					break;
				}
				if (fontToAdd == null)
				{
					num2 = 1;
					continue;
				}
				fontToAdd = ((XlsFont)fontToAdd).Font;
				num3 = 0;
				count = this.ᜌ.Count;
				num2 = 0;
				continue;
				IL_0091:
				num2 = 6;
			}
			IL_0047:
			throw new ArgumentNullException(RecordTableEnumerator.b("⽈⑊⍌㭎Ր㱒ᑔ㍖㵘", num));
			IL_00D9:
			this.ᜌ.Add((XlsFont)fontToAdd);
			return this.ᜌ.Count - 1;
		}

		// Token: 0x0600616F RID: 24943 RVA: 0x003DA508 File Offset: 0x003D9508
		private void ᜀ(XlsFont A_0, string A_1)
		{
			int num = 18;
			switch (0)
			{
			default:
			{
				int num2 = 9;
				string text;
				ENUMLOGFONTEX enumlogfontex;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (A_1.Length == 0)
						{
							num2 = 1;
							continue;
						}
						int num3 = A_1.IndexOf(',');
						text = null;
						num2 = 10;
						continue;
					}
					case 1:
						goto IL_0173;
					case 2:
						goto IL_014D;
					case 3:
						goto IL_007D;
					case 4:
						if (enumlogfontex != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_0175;
					case 5:
						if (A_1 != null)
						{
							num2 = 6;
							continue;
						}
						return;
					case 6:
						num2 = 0;
						continue;
					case 7:
						goto IL_0122;
					case 8:
					{
						if (true)
						{
						}
						int num3;
						text = A_1.Substring(num3 + 1);
						A_1 = A_1.Substring(0, num3);
						num2 = 7;
						continue;
					}
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 10:
					{
						int num3;
						if (num3 >= 0)
						{
							num2 = 8;
							continue;
						}
						goto IL_0122;
					}
					}
					if (A_0 == null)
					{
						num2 = 3;
						continue;
					}
					num2 = 5;
					continue;
					IL_0122:
					enumlogfontex = this.ᜀ(A_1, text);
					A_0.FontName = A_1;
					num2 = 4;
				}
				IL_007D:
				throw new ArgumentNullException(RecordTableEnumerator.b("⹇╉≋㩍", num));
				IL_014D:
				LOGFONT logFont = enumlogfontex.LogFont;
				Font font = Font.FromLogFont(logFont);
				HFEngine.ᜀ(font, A_0);
				return;
				IL_0173:
				return;
				IL_0175:
				text = text.ToLower();
				A_0.IsBold = text.IndexOf(RecordTableEnumerator.b("⩇╉⁋⩍", num)) >= 0;
				A_0.IsItalic = text.IndexOf(RecordTableEnumerator.b("ⅇ㹉ⵋ≍㥏ㅑ", num)) >= 0;
				return;
			}
			}
		}

		// Token: 0x06006170 RID: 24944 RVA: 0x003DA6D4 File Offset: 0x003D96D4
		internal ENUMLOGFONTEX ᜀ(string A_0, string A_1)
		{
			switch (0)
			{
			default:
			{
				LOGFONT logfont;
				for (;;)
				{
					if (true)
					{
					}
					logfont = new LOGFONT();
					int length = A_0.Length;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0094;
						case 1:
							goto IL_007D;
						case 2:
							if (A_0[length - 1] == '\0')
							{
								goto IL_0096;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_007D;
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
						IL_007D:
						A_0 += '\0';
						num = 0;
					}
				}
				IL_0094:
				IL_0096:
				logfont.lfFaceName = A_0;
				logfont.lfCharSet = 1;
				Graphics innerGraphics = this.ᜂ.InnerGraphics;
				IntPtr hdc = innerGraphics.GetHdc();
				HFEngine.ᜀ ᜀ = new HFEngine.ᜀ();
				ᜀ.ᜀ = A_1;
				object obj = ᜀ;
				API.EnumFontFamiliesEx(hdc, logfont, new EnumFontFamExProc(HFEngine.ᜀ), ref obj, 0);
				innerGraphics.ReleaseHdc(hdc);
				return ᜀ.ᜁ;
			}
			}
		}

		// Token: 0x06006171 RID: 24945 RVA: 0x003DA7D0 File Offset: 0x003D97D0
		private static int ᜀ(ENUMLOGFONTEX A_0, IntPtr A_1, int A_2, ref object A_3)
		{
			HFEngine.ᜀ ᜀ;
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0074:
				if (string.Compare(A_0.Style, ᜀ.ᜀ, StringComparison.CurrentCultureIgnoreCase) != 0)
				{
					return 1;
				}
				num = 3;
				break;
			default:
				if (false)
				{
				}
				goto IL_0034;
			}
			for (;;)
			{
				IL_001E:
				switch (num)
				{
				case 0:
					return 0;
				case 1:
					goto IL_0074;
				case 2:
					if (ᜀ == null)
					{
						num = 0;
						continue;
					}
					num = 1;
					continue;
				case 3:
					goto IL_0090;
				}
				goto IL_0034;
			}
			return 0;
			IL_0090:
			if (true)
			{
			}
			ᜀ.ᜁ = A_0;
			return 0;
			IL_0034:
			ᜀ = A_3 as HFEngine.ᜀ;
			num = 2;
			goto IL_001E;
		}

		// Token: 0x06006172 RID: 24946 RVA: 0x003DA874 File Offset: 0x003D9874
		private static void ᜀ(Font A_0, XlsFont A_1)
		{
			int num = 17;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0076;
					default:
						goto IL_0054;
					}
					break;
				case 2:
					goto IL_003C;
				case 3:
					goto IL_0076;
				}
				if (true)
				{
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 3;
				continue;
				IL_0076:
				if (A_1 != null)
				{
					goto IL_00A1;
				}
				num2 = 0;
			}
			IL_003C:
			throw new ArgumentNullException(RecordTableEnumerator.b("㑆♈㹊㽌ⱎ㑐ᕒ㩔㥖ⵘ", num));
			IL_0054:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("⍆ⱈ㡊㥌\u094e㹐㵒⅔", num));
			IL_00A1:
			A_1.IsBold = A_0.Bold;
			A_1.IsItalic = A_0.Italic;
		}

		// Token: 0x06006173 RID: 24947 RVA: 0x003DA93C File Offset: 0x003D993C
		private void ᜀ(StringBuilder A_0, int A_1, int A_2)
		{
			int num = 9;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0034;
				case 1:
					goto IL_005B;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005B;
					default:
						goto IL_004C;
					}
					break;
				}
				if (A_0 == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 1;
				continue;
				IL_005B:
				if (A_1 < A_2)
				{
					goto IL_008F;
				}
				if (true)
				{
				}
				num2 = 2;
			}
			IL_0034:
			throw new ArgumentNullException(RecordTableEnumerator.b("崾㑀⩂⥄⍆ⱈ㥊", num));
			IL_004C:
			if (false)
			{
			}
			return;
			IL_008F:
			A_0.Append(this.ᜁ.ᜏ(), A_1, A_2 - A_1);
		}

		// Token: 0x06006174 RID: 24948 RVA: 0x003DA9F0 File Offset: 0x003D99F0
		private void ᜅ(StringBuilder A_0, XlsFont A_1, XlsFont A_2)
		{
			int num = 6;
			if (true)
			{
			}
			if (A_0 != null)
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
					this.ᜄ(A_0, A_1, A_2);
					this.ᜀ(A_0, A_1, A_2);
					this.ᜃ(A_0, A_1, A_2);
					this.ᜂ(A_0, A_1, A_2);
					this.ᜁ(A_0, A_1, A_2);
					return;
				}
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("帻䬽⤿⹁⁃⍅㩇", num));
		}

		// Token: 0x06006175 RID: 24949 RVA: 0x003DAA7C File Offset: 0x003D9A7C
		private void ᜄ(StringBuilder A_0, XlsFont A_1, XlsFont A_2)
		{
			int num = 11;
			int num2 = 32;
			for (;;)
			{
				bool flag;
				bool flag2;
				switch (num2)
				{
				case 0:
					if (A_1.IsItalic)
					{
						num2 = 6;
						continue;
					}
					goto IL_040F;
				case 1:
					if (!A_1.IsBold)
					{
						num2 = 13;
						continue;
					}
					goto IL_0263;
				case 2:
					if (!flag)
					{
						num2 = 34;
						continue;
					}
					goto IL_01DB;
				case 3:
					A_0.Append(RecordTableEnumerator.b("⍀ⱂ⥄⍆", num));
					num2 = 33;
					continue;
				case 4:
					if (!A_2.IsBold)
					{
						goto IL_032B;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0340;
					default:
						if (false)
						{
						}
						num2 = 23;
						continue;
					}
					break;
				case 5:
					goto IL_00BD;
				case 6:
					goto IL_0263;
				case 7:
					num2 = 8;
					continue;
				case 8:
					if (A_1.IsBold == A_2.IsBold)
					{
						num2 = 9;
						continue;
					}
					goto IL_01DB;
				case 9:
					num2 = 10;
					continue;
				case 10:
					if (A_1.IsItalic == A_2.IsItalic)
					{
						num2 = 24;
						continue;
					}
					goto IL_01DB;
				case 11:
					if (flag)
					{
						num2 = 18;
						continue;
					}
					goto IL_0127;
				case 12:
					goto IL_034B;
				case 13:
					num2 = 0;
					continue;
				case 14:
					num2 = 4;
					continue;
				case 15:
					if (A_2.IsItalic)
					{
						num2 = 14;
						continue;
					}
					goto IL_040F;
				case 16:
					if (A_1.FontName == A_2.FontName)
					{
						num2 = 7;
						continue;
					}
					goto IL_01DB;
				case 17:
					return;
				case 18:
					num2 = 25;
					continue;
				case 19:
					if (flag2)
					{
						num2 = 22;
						continue;
					}
					num2 = 2;
					continue;
				case 20:
					if (!flag)
					{
						num2 = 29;
						continue;
					}
					goto IL_040F;
				case 21:
					goto IL_032B;
				case 22:
					goto IL_0143;
				case 23:
					A_0.Append(' ');
					num2 = 21;
					continue;
				case 24:
					return;
				case 25:
					if (flag2)
					{
						num2 = 17;
						continue;
					}
					goto IL_0127;
				case 26:
					if (!A_2.IsBold)
					{
						num2 = 35;
						continue;
					}
					goto IL_039F;
				case 27:
					if (A_2.IsItalic)
					{
						num2 = 28;
						continue;
					}
					num2 = 20;
					continue;
				case 28:
					goto IL_039F;
				case 29:
					num2 = 1;
					continue;
				case 30:
					if (A_2.IsBold)
					{
						num2 = 3;
						continue;
					}
					goto IL_0187;
				case 31:
					goto IL_028C;
				case 33:
					goto IL_0187;
				case 34:
					num2 = 16;
					continue;
				case 35:
					num2 = 27;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 5;
					continue;
				}
				flag = A_1 == null;
				flag2 = A_2 == null;
				num2 = 11;
				continue;
				IL_0127:
				num2 = 19;
				continue;
				IL_0187:
				if (true)
				{
				}
				num2 = 15;
				continue;
				IL_01DB:
				A_0.Append(RecordTableEnumerator.b("杀", num));
				A_0.Append('"');
				A_0.Append(A_2.FontName);
				num2 = 26;
				continue;
				IL_0263:
				A_0.Append(',');
				A_0.Append(RecordTableEnumerator.b("㍀♂≄㉆╈⩊㽌", num));
				num2 = 31;
				continue;
				IL_0340:
				num2 = 12;
				continue;
				IL_032B:
				A_0.Append(RecordTableEnumerator.b("⡀㝂⑄⭆⁈⡊", num));
				goto IL_0340;
				IL_039F:
				A_0.Append(',');
				num2 = 30;
			}
			IL_00BD:
			throw new ArgumentNullException(RecordTableEnumerator.b("⍀㙂ⱄ⭆ⵈ⹊㽌", num));
			IL_0143:
			throw new ArgumentNullException(RecordTableEnumerator.b("≀㙂㝄ņ♈╊㥌", num));
			IL_028C:
			IL_034B:
			IL_040F:
			A_0.Append('"');
		}

		// Token: 0x06006176 RID: 24950 RVA: 0x003DAEA4 File Offset: 0x003D9EA4
		private void ᜃ(StringBuilder A_0, XlsFont A_1, XlsFont A_2)
		{
			int num = 5;
			int num2 = 6;
			for (;;)
			{
				bool flag;
				bool flag2;
				FontUnderlineType underline;
				switch (num2)
				{
				case 0:
					if (flag)
					{
						num2 = 15;
						continue;
					}
					goto IL_01B6;
				case 1:
					num2 = 13;
					continue;
				case 2:
					if (flag2)
					{
						num2 = 10;
						continue;
					}
					goto IL_01B6;
				case 3:
					if (flag)
					{
						num2 = 5;
						continue;
					}
					num2 = 4;
					continue;
				case 4:
					if (!flag2)
					{
						num2 = 9;
						continue;
					}
					goto IL_011B;
				case 5:
					goto IL_01CF;
				case 7:
					goto IL_006B;
				case 8:
					if (A_1.Underline == A_2.Underline)
					{
						num2 = 11;
						continue;
					}
					goto IL_011B;
				case 9:
					num2 = 8;
					continue;
				case 10:
					num2 = 0;
					continue;
				case 11:
					goto IL_0220;
				case 12:
					num2 = 14;
					continue;
				case 13:
					goto IL_01B4;
				case 14:
					for (;;)
					{
						switch (underline)
						{
						case FontUnderlineType.SingleAccounting:
							goto IL_014F;
						case FontUnderlineType.DoubleAccounting:
							goto IL_018A;
						default:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_009F;
							}
							break;
						}
					}
					IL_009F:
					if (false)
					{
					}
					num2 = 1;
					continue;
				case 15:
					return;
				case 16:
					switch (underline)
					{
					case FontUnderlineType.None:
						goto IL_00E9;
					case FontUnderlineType.Single:
						goto IL_014F;
					case FontUnderlineType.Double:
						goto IL_018A;
					default:
						num2 = 12;
						continue;
					}
					break;
				}
				if (A_0 == null)
				{
					num2 = 7;
					continue;
				}
				flag2 = A_1 == null;
				flag = A_2 == null;
				num2 = 2;
				continue;
				IL_011B:
				underline = A_2.Underline;
				num2 = 16;
				continue;
				IL_01B6:
				num2 = 3;
			}
			IL_006B:
			throw new ArgumentNullException(RecordTableEnumerator.b("夺䠼嘾ⵀ❂⁄㕆", num));
			IL_00E9:
			this.ᜃ(A_0, null, A_1);
			return;
			IL_014F:
			A_0.Append(RecordTableEnumerator.b("ᴺ", num));
			A_0.Append('U');
			return;
			IL_018A:
			A_0.Append(RecordTableEnumerator.b("ᴺ", num));
			A_0.Append('E');
			return;
			IL_01B4:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("为匼嬾⑀ㅂ⥄⹆❈⹊", num));
			IL_01CF:
			throw new ArgumentNullException(RecordTableEnumerator.b("堺䠼䴾\u0740ⱂ⭄㍆", num));
			IL_0220:
			if (true)
			{
			}
		}

		// Token: 0x06006177 RID: 24951 RVA: 0x003DB0EC File Offset: 0x003DA0EC
		private new void ᜂ(StringBuilder A_0, XlsFont A_1, XlsFont A_2)
		{
			int num = 2;
			int num2 = 2;
			for (;;)
			{
				bool flag;
				bool flag2;
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					if (flag)
					{
						num2 = 17;
						continue;
					}
					goto IL_01DE;
				case 1:
					goto IL_0152;
				case 3:
					goto IL_01F7;
				case 4:
					num2 = 13;
					continue;
				case 5:
					return;
				case 6:
					goto IL_01B0;
				case 7:
					if (flag)
					{
						num2 = 3;
						continue;
					}
					num2 = 16;
					continue;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0075;
					default:
						if (false)
						{
						}
						if (A_1.IsSuperscript == A_2.IsSuperscript)
						{
							num2 = 4;
							continue;
						}
						goto IL_0134;
					}
					break;
				case 9:
					goto IL_006F;
				case 10:
					goto IL_0075;
				case 11:
					if (flag2)
					{
						num2 = 15;
						continue;
					}
					goto IL_01DE;
				case 12:
					if (A_2.IsSuperscript)
					{
						num2 = 1;
						continue;
					}
					num2 = 14;
					continue;
				case 13:
					if (A_1.IsSubscript == A_2.IsSubscript)
					{
						num2 = 5;
						continue;
					}
					goto IL_0134;
				case 14:
					if (A_2.IsSubscript)
					{
						num2 = 6;
						continue;
					}
					goto IL_0221;
				case 15:
					num2 = 0;
					continue;
				case 16:
					if (!flag2)
					{
						num2 = 10;
						continue;
					}
					goto IL_0134;
				case 17:
					return;
				}
				if (A_0 == null)
				{
					num2 = 9;
					continue;
				}
				flag2 = A_1 == null;
				flag = A_2 == null;
				num2 = 11;
				continue;
				IL_0075:
				num2 = 8;
				continue;
				IL_0134:
				num2 = 12;
				continue;
				IL_01DE:
				num2 = 7;
			}
			IL_006F:
			throw new ArgumentNullException(RecordTableEnumerator.b("娷伹唻刽\u243f❁㙃", num));
			IL_0152:
			A_0.Append(RecordTableEnumerator.b("ḷ", num));
			A_0.Append('X');
			return;
			IL_01B0:
			A_0.Append(RecordTableEnumerator.b("ḷ", num));
			A_0.Append('Y');
			return;
			IL_01F7:
			throw new ArgumentNullException(RecordTableEnumerator.b("嬷伹主砽⼿ⱁぃ", num));
			IL_0221:
			this.ᜂ(A_0, null, A_1);
		}

		// Token: 0x06006178 RID: 24952 RVA: 0x003DB324 File Offset: 0x003DA324
		private new void ᜁ(StringBuilder A_0, XlsFont A_1, XlsFont A_2)
		{
			int num = 7;
			int num2 = 9;
			for (;;)
			{
				bool flag;
				bool flag2;
				switch (num2)
				{
				case 0:
					num2 = 12;
					continue;
				case 1:
					if (A_1.IsStrikethrough != A_2.IsStrikethrough)
					{
						num2 = 4;
						continue;
					}
					return;
				case 2:
					goto IL_00E6;
				case 3:
					goto IL_013C;
				case 4:
					goto IL_0104;
				case 5:
					if (flag)
					{
						num2 = 14;
						continue;
					}
					goto IL_0123;
				case 6:
					if (flag2)
					{
						num2 = 0;
						continue;
					}
					goto IL_0197;
				case 7:
					goto IL_0064;
				case 8:
					if (flag2)
					{
						num2 = 11;
						continue;
					}
					goto IL_0123;
				case 10:
					if (flag)
					{
						num2 = 3;
						continue;
					}
					num2 = 15;
					continue;
				case 11:
					goto IL_00C3;
				case 12:
					if (!A_2.IsStrikethrough)
					{
						num2 = 2;
						continue;
					}
					goto IL_0197;
				case 13:
					num2 = 1;
					continue;
				case 14:
					return;
				case 15:
					if (flag2)
					{
						goto IL_0104;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C3;
					default:
						if (false)
						{
						}
						num2 = 13;
						continue;
					}
					break;
				}
				if (A_0 == null)
				{
					num2 = 7;
					continue;
				}
				flag2 = A_1 == null;
				flag = A_2 == null;
				num2 = 8;
				continue;
				IL_00C3:
				num2 = 5;
				continue;
				IL_0104:
				num2 = 6;
				continue;
				IL_0123:
				num2 = 10;
			}
			IL_0064:
			throw new ArgumentNullException(RecordTableEnumerator.b("弼䨾⡀⽂⅄≆㭈", num));
			IL_00E6:
			if (true)
			{
			}
			return;
			IL_013C:
			throw new ArgumentNullException(RecordTableEnumerator.b("帼䨾㍀Ղ⩄⥆㵈", num));
			IL_0197:
			A_0.Append(RecordTableEnumerator.b("\u1b3c", num));
			A_0.Append('S');
		}

		// Token: 0x06006179 RID: 24953 RVA: 0x003DB4F0 File Offset: 0x003DA4F0
		private void ᜀ(StringBuilder A_0, XlsFont A_1, XlsFont A_2)
		{
			int num = 18;
			int num2 = 9;
			for (;;)
			{
				if (true)
				{
				}
				bool flag;
				bool flag2;
				switch (num2)
				{
				case 0:
					if (A_1.Size == A_2.Size)
					{
						num2 = 3;
						continue;
					}
					goto IL_0147;
				case 1:
					num2 = 0;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B4;
					default:
						goto IL_00A2;
					}
					break;
				case 3:
					return;
				case 4:
					num2 = 7;
					continue;
				case 5:
					if (!flag)
					{
						num2 = 1;
						continue;
					}
					goto IL_0147;
				case 6:
					return;
				case 7:
					if (flag2)
					{
						num2 = 6;
						continue;
					}
					goto IL_0079;
				case 8:
					if (flag2)
					{
						num2 = 2;
						continue;
					}
					num2 = 5;
					continue;
				case 10:
					if (flag)
					{
						num2 = 4;
						continue;
					}
					goto IL_0079;
				case 11:
					goto IL_005C;
				}
				if (A_0 == null)
				{
					num2 = 11;
					continue;
				}
				flag = A_1 == null;
				flag2 = A_2 == null;
				goto IL_00B4;
				IL_0079:
				num2 = 8;
				continue;
				IL_00B4:
				num2 = 10;
			}
			IL_005C:
			throw new ArgumentNullException(RecordTableEnumerator.b("⩇㽉╋≍㑏㝑♓", num));
			IL_00A2:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("⭇㽉㹋ࡍ㽏㱑⁓", num));
			IL_0147:
			A_0.Append(RecordTableEnumerator.b("湇", num));
			A_0.Append(A_2.Size);
		}

		// Token: 0x0600617A RID: 24954 RVA: 0x003DB668 File Offset: 0x003DA668
		protected override XlsFont GetFontByIndex(int iFontIndex)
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
			return this.ᜌ[iFontIndex];
		}

		// Token: 0x0600617B RID: 24955 RVA: 0x003DB6B0 File Offset: 0x003DA6B0
		public override void Clear()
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
			base.Clear();
			this.ᜌ.Clear();
		}

		// Token: 0x0600617C RID: 24956 RVA: 0x003DB6FC File Offset: 0x003DA6FC
		public override void EndUpdate()
		{
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					int length = this.ᜁ.ᜏ().Length;
					goto IL_0070;
				}
				case 1:
				{
					int length;
					if (length > 0)
					{
						num = 2;
						continue;
					}
					goto IL_00A2;
				}
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0070;
					default:
					{
						if (false)
						{
						}
						int length;
						base.SetRichTextFont(0, length - 1, this.DefaultFont);
						num = 3;
						continue;
					}
					}
					break;
				case 3:
					goto IL_005D;
				}
				if (this.ᜁ.ᜆ() == 0)
				{
					num = 0;
					continue;
				}
				break;
				IL_0070:
				num = 1;
			}
			IL_005D:
			IL_00A2:
			if (true)
			{
			}
		}

		// Token: 0x04002E9A RID: 11930
		private new const string ᜀ = "&";

		// Token: 0x04002E9B RID: 11931
		private new const char ᜁ = 'U';

		// Token: 0x04002E9C RID: 11932
		private new const char ᜂ = 'E';

		// Token: 0x04002E9D RID: 11933
		private new const char ᜃ = 'S';

		// Token: 0x04002E9E RID: 11934
		private const char ᜄ = 'Y';

		// Token: 0x04002E9F RID: 11935
		private const char ᜅ = 'X';

		// Token: 0x04002EA0 RID: 11936
		private const char ᜆ = '"';

		// Token: 0x04002EA1 RID: 11937
		private const char ᜇ = ',';

		// Token: 0x04002EA2 RID: 11938
		private const string ᜈ = "bold";

		// Token: 0x04002EA3 RID: 11939
		private new const string ᜉ = "italic";

		// Token: 0x04002EA4 RID: 11940
		private const string ᜊ = "regular";

		// Token: 0x04002EA5 RID: 11941
		private const char ᜋ = ' ';

		// Token: 0x04002EA6 RID: 11942
		private List<XlsFont> ᜌ = new List<XlsFont>();

		// Token: 0x0200063D RID: 1597
		private new class ᜀ
		{
			// Token: 0x04002EA7 RID: 11943
			public string ᜀ;

			// Token: 0x04002EA8 RID: 11944
			public ENUMLOGFONTEX ᜁ;
		}
	}
}
