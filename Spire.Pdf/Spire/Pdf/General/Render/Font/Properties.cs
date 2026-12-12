using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font
{
	// Token: 0x02000E3C RID: 3644
	public class Properties : Dictionary<object, object>
	{
		// Token: 0x06006C55 RID: 27733 RVA: 0x0058230C File Offset: 0x0058130C
		public Properties()
		{
		}

		// Token: 0x06006C56 RID: 27734 RVA: 0x00582320 File Offset: 0x00581320
		public Properties(Properties properties)
		{
			this.defaults = properties;
		}

		// Token: 0x06006C57 RID: 27735 RVA: 0x0058233C File Offset: 0x0058133C
		private void ᜀ(StringBuilder A_0, string A_1, bool A_2)
		{
			int num = 18;
			switch (0)
			{
			default:
				for (;;)
				{
					int num2 = 0;
					int num3 = 6;
					for (;;)
					{
						int num4;
						string text;
						char c;
						char c2;
						switch (num3)
						{
						case 0:
							goto IL_0388;
						case 1:
							if (num4 >= 4 - text.Length)
							{
								num3 = 30;
								continue;
							}
							A_0.Append(PdfNamedAction.b("ꂏ", num));
							num4++;
							num3 = 7;
							continue;
						case 2:
							goto IL_01B2;
						case 3:
							if (c >= ' ')
							{
								num3 = 15;
								continue;
							}
							goto IL_0357;
						case 4:
							goto IL_02B2;
						case 5:
							goto IL_01B2;
						case 6:
							if (!A_2)
							{
								num3 = 8;
								continue;
							}
							goto IL_0223;
						case 7:
							goto IL_0130;
						case 8:
							num3 = 17;
							continue;
						case 9:
							if (c <= '~')
							{
								num3 = 19;
								continue;
							}
							goto IL_0357;
						case 10:
							if (A_1[num2] == ' ')
							{
								num3 = 28;
								continue;
							}
							goto IL_0223;
						case 11:
							if (A_2)
							{
								num3 = 23;
								continue;
							}
							goto IL_03E1;
						case 12:
							goto IL_00E9;
						case 13:
							goto IL_03E1;
						case 14:
							if (num2 >= A_1.Length)
							{
								num3 = 18;
								continue;
							}
							c = A_1[num2];
							c2 = c;
							num3 = 4;
							continue;
						case 15:
							num3 = 9;
							continue;
						case 16:
							goto IL_01B2;
						case 17:
							if (num2 < A_1.Length)
							{
								num3 = 22;
								continue;
							}
							goto IL_0223;
						case 18:
							return;
						case 19:
							A_0.Append(c);
							num3 = 5;
							continue;
						case 20:
							goto IL_01B2;
						case 21:
							num3 = 11;
							continue;
						case 22:
							num3 = 10;
							continue;
						case 23:
							num3 = 32;
							continue;
						case 24:
							goto IL_0130;
						case 25:
							goto IL_01B2;
						case 26:
							if (PdfNamedAction.b("첏놑떓ꮕꊗ", num).IndexOf(c) < 0)
							{
								num3 = 21;
								continue;
							}
							goto IL_00E9;
						case 27:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_02B2;
							default:
								if (false)
								{
								}
								num3 = 0;
								continue;
							}
							break;
						case 28:
							A_0.Append(PdfNamedAction.b("첏늑", num));
							num2++;
							num3 = 31;
							continue;
						case 29:
							goto IL_0223;
						case 30:
							A_0.Append(text);
							num3 = 20;
							continue;
						case 31:
							if (true)
							{
							}
							goto IL_0223;
						case 32:
							if (c == ' ')
							{
								num3 = 12;
								continue;
							}
							goto IL_03E1;
						case 33:
							goto IL_01B2;
						}
						break;
						IL_00E9:
						A_0.Append('\\');
						num3 = 13;
						continue;
						IL_0130:
						num3 = 1;
						continue;
						IL_01B2:
						num2++;
						num3 = 29;
						continue;
						IL_02B2:
						switch (c2)
						{
						case '\t':
							A_0.Append(PdfNamedAction.b("첏\ue691", num));
							num3 = 16;
							continue;
						case '\n':
							A_0.Append(PdfNamedAction.b("첏ﲑ", num));
							num3 = 33;
							continue;
						case '\v':
							IL_0388:
							num3 = 26;
							continue;
						case '\f':
							A_0.Append(PdfNamedAction.b("첏\uf491", num));
							num3 = 2;
							continue;
						case '\r':
							A_0.Append(PdfNamedAction.b("첏\ue091", num));
							num3 = 25;
							continue;
						default:
							num3 = 27;
							continue;
						}
						IL_0223:
						num3 = 14;
						continue;
						IL_0357:
						text = Properties.RadixToString((int)c, 16);
						A_0.Append(PdfNamedAction.b("첏\ue791", num));
						num4 = 0;
						num3 = 24;
						continue;
						IL_03E1:
						num3 = 3;
					}
				}
				return;
			}
		}

		// Token: 0x06006C58 RID: 27736 RVA: 0x00582784 File Offset: 0x00581784
		public static string RadixToString(int i, int radix)
		{
			int num = 9;
			switch (0)
			{
			default:
			{
				int num2 = 1;
				char[] array;
				for (;;)
				{
					int num3;
					int num4;
					int num5;
					switch (num2)
					{
					case 0:
						num2 = 3;
						continue;
					case 2:
						if ((i /= radix) == 0)
						{
							num2 = 11;
							continue;
						}
						num3++;
						num2 = 20;
						continue;
					case 3:
						if (radix > Properties.ᜈ)
						{
							num2 = 12;
							continue;
						}
						goto IL_00D8;
					case 4:
						goto IL_00F6;
					case 5:
						num4 = num4 - 10 + 97;
						if (true)
						{
						}
						num2 = 18;
						continue;
					case 6:
						if ((num5 /= radix) == 0)
						{
							num2 = 10;
							continue;
						}
						goto IL_0147;
					case 7:
						goto IL_016B;
					case 8:
						if (num4 > 9)
						{
							num2 = 5;
							continue;
						}
						num4 += 48;
						num2 = 7;
						continue;
					case 9:
						if (i < 0)
						{
							num2 = 16;
							continue;
						}
						goto IL_0147;
					case 10:
						goto IL_0193;
					case 11:
						array = new char[num3];
						goto IL_01D6;
					case 12:
						goto IL_0135;
					case 13:
						goto IL_00D8;
					case 14:
						num3 = 1;
						num5 = -i;
						num2 = 15;
						continue;
					case 15:
						goto IL_00B0;
					case 16:
						array[0] = '-';
						num2 = 17;
						continue;
					case 17:
						goto IL_0147;
					case 18:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01D6;
						default:
							if (false)
							{
							}
							goto IL_016B;
						}
						break;
					case 19:
						if (i == 0)
						{
							num2 = 4;
							continue;
						}
						num3 = 2;
						num5 = i;
						num2 = 21;
						continue;
					case 20:
						goto IL_00B0;
					case 21:
						if (i >= 0)
						{
							num2 = 14;
							continue;
						}
						goto IL_00B0;
					}
					if (radix >= Properties.ᜇ)
					{
						num2 = 0;
						continue;
					}
					goto IL_0135;
					IL_00B0:
					num2 = 2;
					continue;
					IL_00D8:
					num2 = 19;
					continue;
					IL_0135:
					radix = 10;
					num2 = 13;
					continue;
					IL_0147:
					num4 = -(num5 % radix);
					num2 = 8;
					continue;
					IL_016B:
					array[--num3] = (char)num4;
					num2 = 6;
					continue;
					IL_01D6:
					num2 = 9;
				}
				IL_00F6:
				return PdfNamedAction.b("랆", num);
				IL_0193:
				return new string(array, 0, array.Length);
			}
			}
		}

		// Token: 0x06006C59 RID: 27737 RVA: 0x00582A04 File Offset: 0x00581A04
		public string GetProperty(string name)
		{
			string text3;
			try
			{
				for (;;)
				{
					object obj = base[name];
					int num = 1;
					for (;;)
					{
						string text;
						string text2;
						switch (num)
						{
						case 0:
							text = null;
							goto IL_00C6;
						case 1:
							if (!(obj is string))
							{
								num = 9;
								continue;
							}
							num = 4;
							continue;
						case 2:
							if (this.defaults != null)
							{
								num = 6;
								continue;
							}
							goto IL_00E5;
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00D5;
							default:
								if (false)
								{
								}
								num = 2;
								continue;
							}
							break;
						case 4:
							text = (string)obj;
							goto IL_00C6;
						case 5:
							if (text2 == null)
							{
								goto IL_00D5;
							}
							goto IL_00E5;
						case 6:
							text2 = this.defaults.GetProperty(name);
							num = 8;
							continue;
						case 7:
							goto IL_00F2;
						case 8:
							goto IL_00E5;
						case 9:
							num = 0;
							continue;
						}
						break;
						IL_00C6:
						text2 = text;
						num = 5;
						continue;
						IL_00D5:
						num = 3;
						continue;
						IL_00E5:
						text3 = text2;
						num = 7;
					}
				}
				IL_00F2:;
			}
			catch (KeyNotFoundException)
			{
				text3 = null;
			}
			if (true)
			{
			}
			return text3;
		}

		// Token: 0x06006C5A RID: 27738 RVA: 0x00582B30 File Offset: 0x00581B30
		public string GetProperty(string name, string defaultValue)
		{
			string text3;
			try
			{
				for (;;)
				{
					object obj = base[name];
					int num = 12;
					for (;;)
					{
						string text;
						string text2;
						switch (num)
						{
						case 0:
							text = (string)obj;
							goto IL_00DD;
						case 1:
							text = null;
							goto IL_00DD;
						case 2:
							if (text2 != null)
							{
								goto IL_00C2;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00D0;
							default:
								if (false)
								{
								}
								num = 7;
								continue;
							}
							break;
						case 3:
							num = 1;
							continue;
						case 4:
							goto IL_00C2;
						case 5:
							text3 = defaultValue;
							num = 10;
							continue;
						case 6:
							if (this.defaults != null)
							{
								num = 8;
								continue;
							}
							goto IL_00C2;
						case 7:
							num = 6;
							continue;
						case 8:
							text2 = this.defaults.GetProperty(name);
							num = 4;
							continue;
						case 9:
							if (text2 == null)
							{
								goto IL_00D0;
							}
							text3 = text2;
							num = 11;
							continue;
						case 10:
							goto IL_00B2;
						case 11:
							goto IL_0125;
						case 12:
							if (!(obj is string))
							{
								num = 3;
								continue;
							}
							num = 0;
							continue;
						}
						break;
						IL_00C2:
						num = 9;
						continue;
						IL_00D0:
						num = 5;
						continue;
						IL_00DD:
						text2 = text;
						num = 2;
					}
				}
				IL_00B2:
				IL_0125:;
			}
			catch (KeyNotFoundException)
			{
				text3 = defaultValue;
			}
			if (true)
			{
			}
			return text3;
		}

		// Token: 0x06006C5B RID: 27739 RVA: 0x00582C98 File Offset: 0x00581C98
		public void List(TextWriter pout)
		{
			int num = 9;
			switch (0)
			{
			default:
			{
				int num2 = 2;
				for (;;)
				{
					IEnumerator<object> enumerator;
					StringBuilder stringBuilder;
					switch (num2)
					{
					case 0:
						try
						{
							num2 = 6;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									num2 = 2;
									continue;
								case 1:
									num2 = 5;
									continue;
								case 2:
									goto IL_01DF;
								case 3:
									goto IL_0159;
								case 4:
								{
									if (!enumerator.MoveNext())
									{
										num2 = 0;
										continue;
									}
									string text = (string)enumerator.Current;
									stringBuilder.Append(text);
									stringBuilder.Append('=');
									string text2 = (string)base[text];
									Properties properties = this.defaults;
									num2 = 10;
									continue;
								}
								case 5:
								{
									string text2;
									if (text2.Length > 40)
									{
										num2 = 9;
										continue;
									}
									stringBuilder.Append(text2);
									num2 = 12;
									continue;
								}
								case 8:
									goto IL_01B0;
								case 9:
								{
									string text2;
									stringBuilder.Append(text2.Substring(0, 37));
									stringBuilder.Append(PdfNamedAction.b("ꦆꞈꖊ", num));
									num2 = 3;
									continue;
								}
								case 10:
									goto IL_01B0;
								case 11:
								{
									string text2;
									if (text2 != null)
									{
										num2 = 1;
										continue;
									}
									string text;
									Properties properties;
									text2 = (string)properties[text];
									properties = properties.defaults;
									num2 = 8;
									continue;
								}
								case 12:
									goto IL_0159;
								}
								IL_00CC:
								num2 = 4;
								continue;
								goto IL_00CC;
								IL_0159:
								pout.WriteLine(stringBuilder.ToString());
								stringBuilder.Length = 0;
								num2 = 7;
								continue;
								IL_01B0:
								num2 = 11;
							}
							IL_01DF:
							return;
						}
						finally
						{
							num2 = 1;
							for (;;)
							{
								switch (num2)
								{
								case 0:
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
									enumerator.Dispose();
									num2 = 2;
									continue;
								case 2:
									goto IL_023D;
								}
								if (enumerator == null)
								{
									break;
								}
								num2 = 0;
							}
							IL_023D:;
						}
						goto IL_0240;
					case 1:
						goto IL_0044;
					}
					if (pout == null)
					{
						num2 = 1;
						continue;
					}
					IL_0240:
					if (true)
					{
					}
					stringBuilder = new StringBuilder(80);
					enumerator = this.PropertyNames().GetEnumerator();
					num2 = 0;
				}
				IL_0044:
				throw new NullReferenceException();
			}
			}
		}

		// Token: 0x06006C5C RID: 27740 RVA: 0x00582F40 File Offset: 0x00581F40
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void Load(Stream ins)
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
			this.Load(new StreamReader(new BufferedStream(ins), Encoding.Default));
		}

		// Token: 0x06006C5D RID: 27741 RVA: 0x00582F94 File Offset: 0x00581F94
		public static int Digit(char ch, int radix)
		{
			int num;
			try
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
				num = (int)((ushort)Convert.ToInt32(new string(ch, 1), 16));
			}
			catch (Exception)
			{
				num = -1;
			}
			return num;
		}

		// Token: 0x06006C5E RID: 27742 RVA: 0x00582FF8 File Offset: 0x00581FF8
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void Load(TextReader ins)
		{
			int num = 6;
			switch (0)
			{
			default:
				for (;;)
				{
					int num2 = Properties.ᜄ;
					int num3 = 0;
					int num4 = 0;
					char[] array = new char[40];
					int num5 = 0;
					int num6 = -1;
					bool flag = true;
					char[] array2 = new char[256];
					int num7 = 0;
					int num8 = 0;
					int num9 = 24;
					for (;;)
					{
						char c2;
						string text;
						string text3;
						switch (num9)
						{
						case 0:
							num9 = 33;
							continue;
						case 1:
							goto IL_0DC5;
						case 2:
							num9 = 26;
							continue;
						case 3:
							num9 = 123;
							continue;
						case 4:
							num9 = 19;
							continue;
						case 5:
							num6 = num5;
							num2 = Properties.ᜄ;
							num9 = 87;
							continue;
						case 6:
							if (num6 == -1)
							{
								num9 = 51;
								continue;
							}
							goto IL_02A3;
						case 7:
						{
							char c;
							if (c != '\\')
							{
								num9 = 75;
								continue;
							}
							num9 = 44;
							continue;
						}
						case 8:
							num6 = num5;
							num9 = 41;
							continue;
						case 9:
							if (num8 == num7)
							{
								num9 = 42;
								continue;
							}
							goto IL_0BE2;
						case 10:
							if (c2 != '\r')
							{
								num9 = 66;
								continue;
							}
							goto IL_03F5;
						case 11:
							if (num6 >= 0)
							{
								num9 = 106;
								continue;
							}
							return;
						case 12:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_08C2;
							default:
								if (false)
								{
								}
								num9 = 35;
								continue;
							}
							break;
						case 13:
							num9 = 93;
							continue;
						case 14:
							num9 = 17;
							continue;
						case 15:
							try
							{
								for (;;)
								{
									num7 = ins.ReadBlock(array2, 0, 256);
									num9 = 1;
									for (;;)
									{
										switch (num9)
										{
										case 0:
											num8 = -1;
											num9 = 3;
											continue;
										case 1:
											if (num7 == 0)
											{
												num9 = 0;
												continue;
											}
											num8 = 0;
											num9 = 2;
											continue;
										case 2:
											goto IL_0ABD;
										case 3:
											goto IL_0AAC;
										}
										break;
									}
								}
								IL_0AAC:
								goto IL_03F5;
								IL_0ABD:
								goto IL_060D;
							}
							catch (ArgumentException)
							{
								num8 = -1;
								goto IL_03F5;
							}
							goto IL_0ACB;
						case 16:
							num2 = Properties.ᜁ;
							num9 = 121;
							continue;
						case 17:
						{
							char c3;
							if (c3 != '\n')
							{
								num9 = 73;
								continue;
							}
							num2 = Properties.ᜁ;
							num9 = 69;
							continue;
						}
						case 18:
							goto IL_03F5;
						case 19:
						{
							char c;
							switch (c)
							{
							case '!':
							case '#':
								num9 = 47;
								continue;
							case '"':
								goto IL_0CA2;
							default:
								num9 = 13;
								continue;
							}
							break;
						}
						case 20:
							num9 = 55;
							continue;
						case 21:
							text += PdfNamedAction.b("蒃", num);
							num9 = 1;
							continue;
						case 22:
							goto IL_03F5;
						case 23:
							if (num5 > 0)
							{
								num9 = 98;
								continue;
							}
							goto IL_0AE0;
						case 24:
							goto IL_03F5;
						case 25:
							goto IL_0794;
						case 26:
							if (num6 == -1)
							{
								num9 = 38;
								continue;
							}
							goto IL_052B;
						case 27:
							goto IL_06F7;
						case 28:
						{
							char c;
							if (c != '\r')
							{
								num9 = 4;
								continue;
							}
							goto IL_099F;
						}
						case 29:
						{
							char c;
							if (c != ':')
							{
								num9 = 118;
								continue;
							}
							goto IL_0B16;
						}
						case 30:
							if (c2 == '\n')
							{
								num9 = 86;
								continue;
							}
							goto IL_063F;
						case 31:
							goto IL_0676;
						case 32:
						{
							char[] array3 = new char[array.Length * 2];
							Array.Copy(array, 0, array3, 0, num5);
							array = array3;
							num9 = 60;
							continue;
						}
						case 33:
							if (num4 <= 4)
							{
								num9 = 48;
								continue;
							}
							goto IL_0C7D;
						case 34:
						{
							char c3;
							switch (c3)
							{
							case 'r':
								c2 = '\r';
								num9 = 114;
								continue;
							case 's':
								goto IL_08DB;
							case 't':
								c2 = '\t';
								num9 = 61;
								continue;
							case 'u':
								num2 = Properties.ᜆ;
								num4 = (num3 = 0);
								num9 = 63;
								continue;
							default:
								num9 = 50;
								continue;
							}
							break;
						}
						case 35:
						{
							char c;
							if (c != '\n')
							{
								num9 = 74;
								continue;
							}
							goto IL_099F;
						}
						case 36:
						{
							int num10 = Properties.Digit(c2, 16);
							num9 = 77;
							continue;
						}
						case 37:
							if (num2 == Properties.ᜀ)
							{
								num9 = 45;
								continue;
							}
							goto IL_09FD;
						case 38:
							goto IL_0ACB;
						case 39:
						{
							char c;
							if (c != '=')
							{
								num9 = 111;
								continue;
							}
							goto IL_0B16;
						}
						case 40:
							if (num2 == Properties.ᜆ)
							{
								num9 = 36;
								continue;
							}
							goto IL_07DF;
						case 41:
							goto IL_0255;
						case 42:
							try
							{
								for (;;)
								{
									num7 = ins.ReadBlock(array2, 0, 256);
									num9 = 3;
									for (;;)
									{
										switch (num9)
										{
										case 0:
											num9 = 1;
											continue;
										case 1:
											goto IL_0778;
										case 2:
											goto IL_0789;
										case 3:
											if (num7 == 0)
											{
												num9 = 0;
												continue;
											}
											num8 = 0;
											num9 = 2;
											continue;
										}
										break;
									}
								}
								IL_0778:
								goto IL_0906;
								IL_0789:
								goto IL_0BE2;
							}
							catch (ArgumentException)
							{
								goto IL_0906;
							}
							goto IL_0794;
							IL_0906:
							num9 = 84;
							continue;
						case 43:
							if (num5 > 0)
							{
								num9 = 2;
								continue;
							}
							goto IL_0882;
						case 44:
							if (num2 == Properties.ᜂ)
							{
								num9 = 8;
								continue;
							}
							goto IL_0255;
						case 45:
							num9 = 78;
							continue;
						case 46:
						{
							char c;
							if (c <= '#')
							{
								num9 = 12;
								continue;
							}
							num9 = 29;
							continue;
						}
						case 47:
							if (flag)
							{
								num9 = 112;
								continue;
							}
							goto IL_0CA2;
						case 48:
							goto IL_04AB;
						case 49:
							goto IL_03F5;
						case 50:
							num9 = 90;
							continue;
						case 51:
							num2 = Properties.ᜂ;
							num9 = 103;
							continue;
						case 52:
							num2 = Properties.ᜄ;
							num6 = num5;
							num9 = 22;
							continue;
						case 53:
							num9 = 88;
							continue;
						case 54:
							num9 = 76;
							continue;
						case 55:
							if (num5 != num6)
							{
								num9 = 3;
								continue;
							}
							goto IL_03F5;
						case 56:
						{
							if (num2 == Properties.ᜅ)
							{
								num9 = 115;
								continue;
							}
							char c = c2;
							num9 = 46;
							continue;
						}
						case 57:
							return;
						case 58:
						{
							char c3;
							if (c3 != 'b')
							{
								num9 = 113;
								continue;
							}
							c2 = '\b';
							num9 = 101;
							continue;
						}
						case 59:
						{
							char c3;
							if (c3 != 'n')
							{
								num9 = 92;
								continue;
							}
							c2 = '\n';
							num9 = 65;
							continue;
						}
						case 60:
							goto IL_0D38;
						case 61:
							goto IL_08DB;
						case 62:
							goto IL_0AE0;
						case 63:
							goto IL_03F5;
						case 64:
							goto IL_052B;
						case 65:
							goto IL_08DB;
						case 66:
							num9 = 30;
							continue;
						case 67:
							if (++num4 >= 4)
							{
								num9 = 122;
								continue;
							}
							goto IL_03F5;
						case 68:
							if (char.IsWhiteSpace(c2))
							{
								num9 = 53;
								continue;
							}
							goto IL_02A3;
						case 69:
							goto IL_03F5;
						case 70:
							num9 = 58;
							continue;
						case 71:
							if (num2 == Properties.ᜅ)
							{
								num9 = 21;
								continue;
							}
							goto IL_0DC5;
						case 72:
							if (num5 == array.Length)
							{
								num9 = 32;
								continue;
							}
							goto IL_0D38;
						case 73:
							num9 = 100;
							continue;
						case 74:
							num9 = 28;
							continue;
						case 75:
							num9 = 117;
							continue;
						case 76:
							if (num2 == Properties.ᜀ)
							{
								num9 = 81;
								continue;
							}
							goto IL_08DB;
						case 77:
						{
							int num10;
							if (num10 >= 0)
							{
								num9 = 89;
								continue;
							}
							num9 = 120;
							continue;
						}
						case 78:
							if (c2 == '\n')
							{
								num9 = 16;
								continue;
							}
							goto IL_09FD;
						case 79:
							num9 = 6;
							continue;
						case 80:
							if (num2 != Properties.ᜁ)
							{
								num9 = 54;
								continue;
							}
							goto IL_08B0;
						case 81:
							goto IL_08B0;
						case 82:
							goto IL_03F5;
						case 83:
							if (num2 == Properties.ᜂ)
							{
								num9 = 5;
								continue;
							}
							goto IL_0369;
						case 84:
							if (num2 == Properties.ᜆ)
							{
								num9 = 0;
								continue;
							}
							goto IL_0C7D;
						case 85:
							if (num6 == -1)
							{
								num9 = 25;
								continue;
							}
							goto IL_0AE0;
						case 86:
							num9 = 105;
							continue;
						case 87:
							goto IL_0369;
						case 88:
							if (num2 == Properties.ᜀ)
							{
								num9 = 124;
								continue;
							}
							goto IL_0676;
						case 89:
						{
							int num10;
							num3 = (num3 << 4) + num10;
							num9 = 67;
							continue;
						}
						case 90:
							goto IL_08DB;
						case 91:
							goto IL_03F5;
						case 92:
							num9 = 34;
							continue;
						case 93:
							goto IL_0CA2;
						case 94:
							if (num5 != 0)
							{
								num9 = 20;
								continue;
							}
							goto IL_03F5;
						case 95:
							goto IL_0B82;
						case 96:
							goto IL_08DB;
						case 97:
						{
							char c3;
							if (c3 != 'f')
							{
								num9 = 116;
								continue;
							}
							if (true)
							{
							}
							c2 = '\f';
							num9 = 107;
							continue;
						}
						case 98:
							num6 = num5;
							num9 = 62;
							continue;
						case 99:
							if (c2 == '\n')
							{
								num9 = 119;
								continue;
							}
							goto IL_03F5;
						case 100:
						{
							char c3;
							if (c3 != '\r')
							{
								num9 = 70;
								continue;
							}
							num2 = Properties.ᜀ;
							num9 = 18;
							continue;
						}
						case 101:
							goto IL_08DB;
						case 102:
							goto IL_0882;
						case 103:
							goto IL_03F5;
						case 104:
						{
							char c3;
							if (c3 <= 'b')
							{
								num9 = 14;
								continue;
							}
							num9 = 97;
							continue;
						}
						case 105:
							goto IL_03F5;
						case 106:
						{
							string text2 = new string(array, 0, num5);
							text3 = text2.Substring(0, num6);
							text = text2.Substring(num6);
							num9 = 71;
							continue;
						}
						case 107:
							goto IL_08DB;
						case 108:
							if (num8 == num7)
							{
								num9 = 15;
								continue;
							}
							goto IL_060D;
						case 109:
							if (num6 == -1)
							{
								num9 = 52;
								continue;
							}
							goto IL_0CA2;
						case 110:
							goto IL_08C2;
						case 111:
							num9 = 7;
							continue;
						case 112:
							goto IL_063F;
						case 113:
							num9 = 96;
							continue;
						case 114:
							goto IL_08DB;
						case 115:
						{
							num2 = Properties.ᜄ;
							char c3 = c2;
							num9 = 104;
							continue;
						}
						case 116:
							num9 = 59;
							continue;
						case 117:
							goto IL_0CA2;
						case 118:
							num9 = 39;
							continue;
						case 119:
							goto IL_07DF;
						case 120:
							if (num4 <= 4)
							{
								num9 = 95;
								continue;
							}
							goto IL_06F7;
						case 121:
							goto IL_03F5;
						case 122:
							num9 = 27;
							continue;
						case 123:
							if (num2 != Properties.ᜁ)
							{
								num9 = 79;
								continue;
							}
							goto IL_03F5;
						case 124:
							num2 = Properties.ᜁ;
							num9 = 31;
							continue;
						}
						break;
						IL_0255:
						num2 = Properties.ᜅ;
						num9 = 82;
						continue;
						IL_02A3:
						num9 = 80;
						continue;
						IL_0369:
						array[num5++] = c2;
						num9 = 49;
						continue;
						IL_03F5:
						num9 = 9;
						continue;
						IL_052B:
						string text4 = new string(array, 0, num5);
						base[text4.Substring(0, num6)] = text4.Substring(num6);
						num9 = 102;
						continue;
						IL_060D:
						c2 = array2[num8++];
						num9 = 10;
						continue;
						IL_063F:
						num9 = 108;
						continue;
						IL_0676:
						num9 = 94;
						continue;
						IL_06F7:
						num2 = Properties.ᜄ;
						array[num5++] = (char)num3;
						num9 = 99;
						continue;
						IL_0794:
						num9 = 23;
						continue;
						IL_07DF:
						num9 = 56;
						continue;
						IL_0882:
						num6 = -1;
						num5 = 0;
						num9 = 91;
						continue;
						IL_08B0:
						num2 = Properties.ᜄ;
						num9 = 110;
						continue;
						IL_08DB:
						flag = false;
						num9 = 83;
						continue;
						IL_08C2:
						goto IL_08DB;
						IL_099F:
						num9 = 37;
						continue;
						IL_09FD:
						num2 = Properties.ᜄ;
						flag = true;
						num9 = 43;
						continue;
						IL_0ACB:
						num6 = num5;
						num9 = 64;
						continue;
						IL_0AE0:
						num9 = 11;
						continue;
						IL_0B16:
						num9 = 109;
						continue;
						IL_0BE2:
						c2 = array2[num8++] & 'ÿ';
						num9 = 72;
						continue;
						IL_0C7D:
						num9 = 85;
						continue;
						IL_0CA2:
						num9 = 68;
						continue;
						IL_0D38:
						num9 = 40;
						continue;
						IL_0DC5:
						base[text3] = text;
						num9 = 57;
					}
				}
				IL_04AB:
				throw new ArgumentException(PdfNamedAction.b("\ue183ﺅ\uf887\uef89\uef8b揄\uf58f\uf691뒓\uf095\uf797\ue899\uf19bﾝ풟芡\uf8a3펥킧튩풫횭", num));
				IL_0B82:
				throw new ArgumentException(PdfNamedAction.b("\ued83\uea85\ue487\uef89\ueb8b\uef8dﲏ늑\uf793ﺕ聯\ue899ﶛﶝ풟잡횣", num));
			}
		}

		// Token: 0x06006C5F RID: 27743 RVA: 0x00583E00 File Offset: 0x00582E00
		public ICollection<object> PropertyNames()
		{
			switch (0)
			{
			default:
			{
				int num = 3;
				IDictionary<object, object> dictionary;
				for (;;)
				{
					Dictionary<object, object>.KeyCollection.Enumerator enumerator;
					switch (num)
					{
					case 0:
						goto IL_0157;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_004D;
						default:
							if (false)
							{
							}
							try
							{
								if (true)
								{
								}
								num = 3;
								for (;;)
								{
									switch (num)
									{
									case 0:
										num = 2;
										continue;
									case 1:
									{
										if (!enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										string text = (string)enumerator.Current;
										dictionary[text] = dictionary;
										num = 4;
										continue;
									}
									case 2:
										goto IL_0144;
									}
									IL_00FE:
									num = 1;
									continue;
									goto IL_00FE;
								}
								IL_0144:
								goto IL_0206;
							}
							finally
							{
								((IDisposable)enumerator).Dispose();
							}
							goto Block_3;
						}
						break;
					case 2:
						goto IL_004B;
					}
					if (this.defaults == null)
					{
						num = 2;
						continue;
					}
					dictionary = new Dictionary<object, object>(this.defaults.Count + base.Count);
					this.defaults.PropertyNames();
					IEnumerator<object> enumerator2 = this.defaults.PropertyNames().GetEnumerator();
					num = 0;
					continue;
					IL_004D:
					enumerator = base.Keys.GetEnumerator();
					num = 1;
					continue;
					Block_3:
					try
					{
						IL_0157:
						num = 0;
						for (;;)
						{
							switch (num)
							{
							case 1:
							{
								if (!enumerator2.MoveNext())
								{
									num = 4;
									continue;
								}
								string text2 = (string)enumerator2.Current;
								dictionary[text2] = dictionary;
								num = 3;
								continue;
							}
							case 2:
								goto IL_01C3;
							case 4:
								num = 2;
								continue;
							}
							IL_017F:
							num = 1;
							continue;
							goto IL_017F;
						}
						IL_01C3:
						goto IL_004D;
					}
					finally
					{
						num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								enumerator2.Dispose();
								num = 2;
								continue;
							case 2:
								goto IL_0203;
							}
							if (enumerator2 == null)
							{
								break;
							}
							num = 0;
						}
						IL_0203:;
					}
					goto IL_0206;
				}
				IL_004B:
				return base.Keys;
				IL_0206:
				return dictionary.Keys;
			}
			}
		}

		// Token: 0x06006C60 RID: 27744 RVA: 0x00584038 File Offset: 0x00583038
		public void Save(Stream outs, string comment)
		{
			try
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				this.Store(outs, comment);
			}
			catch (IOException)
			{
			}
			if (true)
			{
			}
		}

		// Token: 0x06006C61 RID: 27745 RVA: 0x00584090 File Offset: 0x00583090
		public object SetProperty(string name, string value)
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
			base[name] = value;
			return value;
		}

		// Token: 0x06006C62 RID: 27746 RVA: 0x005840D8 File Offset: 0x005830D8
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void Store(Stream outs, string comment)
		{
			int num = 15;
			switch (0)
			{
			default:
			{
				StreamWriter streamWriter;
				for (;;)
				{
					new BufferedStream(outs);
					streamWriter = new StreamWriter(outs, Encoding.Default);
					int num2 = 4;
					for (;;)
					{
						Dictionary<object, object>.Enumerator enumerator;
						StringBuilder stringBuilder;
						switch (num2)
						{
						case 0:
							goto IL_007A;
							try
							{
								for (;;)
								{
									IL_007A:
									num2 = 4;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											goto IL_0155;
										case 1:
											num2 = 0;
											continue;
										case 3:
											if (!enumerator.MoveNext())
											{
												num2 = 1;
												continue;
											}
											switch ((1 == 1) ? 1 : 0)
											{
											case 0:
											case 2:
												goto IL_007A;
											default:
											{
												if (false)
												{
												}
												KeyValuePair<object, object> keyValuePair = enumerator.Current;
												string text = (string)keyValuePair.Key;
												this.ᜀ(stringBuilder, text, true);
												stringBuilder.Append('=');
												this.ᜀ(stringBuilder, (string)keyValuePair.Value, false);
												stringBuilder.Append(Properties.ᜃ);
												streamWriter.Write(stringBuilder.ToString());
												stringBuilder.Length = 0;
												num2 = 2;
												continue;
											}
											}
											break;
										}
										IL_00A2:
										num2 = 3;
										continue;
										goto IL_00A2;
									}
								}
								IL_0155:
								goto IL_0235;
							}
							finally
							{
								((IDisposable)enumerator).Dispose();
							}
							goto IL_0168;
						case 1:
							goto IL_01E2;
						case 2:
							if (comment != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_01E2;
						case 3:
							goto IL_0168;
						case 4:
							if (Properties.ᜃ == null)
							{
								num2 = 5;
								continue;
							}
							goto IL_01C5;
						case 5:
							Properties.ᜃ = PdfNamedAction.b("ꊌ\ue18e", num);
							num2 = 6;
							continue;
						case 6:
							goto IL_01C5;
						}
						break;
						IL_0168:
						if (true)
						{
						}
						streamWriter.Write(PdfNamedAction.b("꺌", num));
						streamWriter.Write(comment);
						streamWriter.Write(Properties.ᜃ);
						num2 = 1;
						continue;
						IL_01C5:
						num2 = 2;
						continue;
						IL_01E2:
						streamWriter.Write(PdfNamedAction.b("꺌", num));
						streamWriter.Write(DateTime.Now);
						streamWriter.Write(Properties.ᜃ);
						stringBuilder = new StringBuilder(200);
						enumerator = base.GetEnumerator();
						num2 = 0;
					}
				}
				IL_0235:
				streamWriter.Flush();
				return;
			}
			}
		}

		// Token: 0x06006C63 RID: 27747 RVA: 0x00584330 File Offset: 0x00583330
		// Note: this type is marked as 'beforefieldinit'.
		static Properties()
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
			Properties.ᜀ = 3;
			Properties.ᜁ = 5;
			Properties.ᜂ = 4;
			Properties.ᜄ = 0;
			Properties.ᜅ = 1;
			Properties.ᜆ = 2;
			Properties.ᜇ = 2;
			Properties.ᜈ = 36;
		}

		// Token: 0x040056EF RID: 22255
		private long \u25D9\u0080\u008A\u0085;

		// Token: 0x040056F0 RID: 22256
		private static int ᜀ;

		// Token: 0x040056F1 RID: 22257
		protected Properties defaults;

		// Token: 0x040056F2 RID: 22258
		private bool \u2460\u009A\u0082\u0096;

		// Token: 0x040056F3 RID: 22259
		private static int ᜁ;

		// Token: 0x040056F4 RID: 22260
		private static int ᜂ;

		// Token: 0x040056F5 RID: 22261
		private static string ᜃ;

		// Token: 0x040056F6 RID: 22262
		private long[] \u2460\u0088\u00A1\u009F;

		// Token: 0x040056F7 RID: 22263
		private bool[] \u25D9\u00A4\u008B\u009F;

		// Token: 0x040056F8 RID: 22264
		private static int ᜄ;

		// Token: 0x040056F9 RID: 22265
		private static int ᜅ;

		// Token: 0x040056FA RID: 22266
		private static int ᜆ;

		// Token: 0x040056FB RID: 22267
		private bool \u2460\u0094\u009A\u00A4;

		// Token: 0x040056FC RID: 22268
		private static int ᜇ;

		// Token: 0x040056FD RID: 22269
		private static int ᜈ;
	}
}
