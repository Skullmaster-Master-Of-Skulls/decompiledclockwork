using System;
using System.Collections;
using System.Text;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Barcode
{
	/// <summary>
	/// Represents a code93 extended barcode.
	/// </summary>
	/// <remarks> All 128 ASCII characters can be encoded in an extended Code 93 barcode. </remarks>
	// Token: 0x02000D7F RID: 3455
	public class PdfCode93ExtendedBarcode : PdfCode93Barcode
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x0600677B RID: 26491 RVA: 0x0053EC7C File Offset: 0x0053DC7C
		public PdfCode93ExtendedBarcode()
		{
			this.ᜁ();
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="text">The Barcode text.</param>
		// Token: 0x0600677C RID: 26492 RVA: 0x0053EC98 File Offset: 0x0053DC98
		public PdfCode93ExtendedBarcode(string text)
			: this()
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < text.Length; i++)
			{
				char[] array = (char[])this.ᜀ[text[i]];
				if (array != null)
				{
					for (int j = 0; j < array.Length; j++)
					{
						stringBuilder.Append(array[j]);
					}
				}
			}
			base.ExtendedText = stringBuilder.ToString();
			base.Text = text;
		}

		// Token: 0x0600677D RID: 26493 RVA: 0x0053ED18 File Offset: 0x0053DD18
		protected internal override char[] CalculateCheckDigit()
		{
			switch (0)
			{
			default:
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00BE:
					num = 1;
					break;
				default:
					if (false)
					{
					}
					num = 6;
					break;
				}
				for (;;)
				{
					string text;
					int num2;
					string text2;
					int num3;
					switch (num)
					{
					case 0:
						text = base.Text;
						goto IL_014D;
					case 1:
						text = base.ExtendedText;
						goto IL_014D;
					case 2:
						goto IL_00D4;
					case 3:
						if (!base.ExtendedText.Equals(string.Empty))
						{
							num = 9;
							continue;
						}
						num = 0;
						continue;
					case 4:
						goto IL_007D;
					case 5:
					{
						if (num2 >= text2.Length)
						{
							num = 7;
							continue;
						}
						char c = text2[num2];
						spr\u24FC spr_u24FC = base.BarcodeSymbols[c] as spr\u24FC;
						num3 += spr_u24FC.ᜂ();
						num2++;
						num = 2;
						continue;
					}
					case 7:
						goto IL_00F7;
					case 8:
						goto IL_00D4;
					case 9:
						goto IL_00BE;
					}
					if (!base.EnableCheckDigit)
					{
						if (true)
						{
						}
						num = 4;
						continue;
					}
					num3 = 0;
					this.ᜀ();
					num = 3;
					continue;
					IL_00D4:
					num = 5;
					continue;
					IL_014D:
					string text3 = text;
					text2 = text3;
					num2 = 0;
					num = 8;
				}
				IL_007D:
				return null;
				IL_00F7:
				char[] array = new char[1];
				return this.GetCheckSumSymbols();
			}
			}
		}

		// Token: 0x0600677E RID: 26494 RVA: 0x0053EE9C File Offset: 0x0053DE9C
		protected internal new char[] GetCheckSumSymbols()
		{
			switch (0)
			{
			default:
			{
				char[] array;
				string text3;
				char c2;
				for (;;)
				{
					string text = base.ExtendedText;
					array = new char[2];
					int num = 0;
					string text2 = text;
					int num2 = text2.Length;
					int num3 = 0;
					int num4 = 11;
					for (;;)
					{
						int num5;
						int num6;
						int num7;
						switch (num4)
						{
						case 0:
							goto IL_00F0;
						case 1:
							if (num5 >= num2)
							{
								num4 = 10;
								continue;
							}
							num6 = (num2 - num5) % 15;
							num4 = 14;
							continue;
						case 2:
						{
							char c;
							try
							{
								num4 = 2;
								for (;;)
								{
									switch (num4)
									{
									case 0:
										goto IL_03E3;
									case 1:
										goto IL_03EF;
									case 3:
									{
										spr\u24FC spr_u24FC;
										c = spr_u24FC.ᜀ();
										num4 = 0;
										continue;
									}
									case 4:
									{
										spr\u24FC spr_u24FC;
										if (spr_u24FC.ᜂ() == num)
										{
											num4 = 3;
											continue;
										}
										break;
									}
									case 5:
									{
										IDictionaryEnumerator enumerator;
										if (!enumerator.MoveNext())
										{
											num4 = 6;
											continue;
										}
										DictionaryEntry dictionaryEntry = (DictionaryEntry)enumerator.Current;
										spr\u24FC spr_u24FC = (spr\u24FC)dictionaryEntry.Value;
										num4 = 4;
										continue;
									}
									case 6:
										goto IL_03E3;
									}
									IL_03C3:
									num4 = 5;
									continue;
									goto IL_03C3;
									IL_03E3:
									num4 = 1;
								}
								IL_03EF:;
							}
							finally
							{
								for (;;)
								{
									IDictionaryEnumerator enumerator;
									IDisposable disposable = enumerator as IDisposable;
									num4 = 1;
									for (;;)
									{
										switch (num4)
										{
										case 0:
											disposable.Dispose();
											num4 = 2;
											continue;
										case 1:
											if (disposable != null)
											{
												num4 = 0;
												continue;
											}
											goto IL_0439;
										case 2:
											goto IL_0437;
										}
										break;
									}
								}
								IL_0437:
								IL_0439:;
							}
							text3 = base.ExtendedText;
							text3 += c;
							array[0] = c;
							text = text3;
							num = 0;
							text2 = text;
							num2 = text2.Length;
							num5 = 0;
							num4 = 13;
							continue;
						}
						case 3:
							goto IL_0082;
						case 4:
							if (num7 == 0)
							{
								num4 = 8;
								continue;
							}
							goto IL_00F0;
						case 5:
							try
							{
								num4 = 2;
								for (;;)
								{
									switch (num4)
									{
									case 0:
										goto IL_0257;
									case 1:
										goto IL_0257;
									case 3:
									{
										spr\u24FC spr_u24FC2;
										c2 = spr_u24FC2.ᜀ();
										num4 = 0;
										continue;
									}
									case 4:
									{
										spr\u24FC spr_u24FC2;
										if (spr_u24FC2.ᜂ() == num)
										{
											num4 = 3;
											continue;
										}
										break;
									}
									case 5:
										goto IL_0263;
									case 6:
									{
										IDictionaryEnumerator enumerator2;
										if (!enumerator2.MoveNext())
										{
											num4 = 1;
											continue;
										}
										DictionaryEntry dictionaryEntry2 = (DictionaryEntry)enumerator2.Current;
										spr\u24FC spr_u24FC2 = (spr\u24FC)dictionaryEntry2.Value;
										num4 = 4;
										continue;
									}
									}
									IL_0223:
									num4 = 6;
									continue;
									goto IL_0223;
									IL_0257:
									num4 = 5;
								}
								IL_0263:
								goto IL_0484;
							}
							finally
							{
								for (;;)
								{
									IL_0299:
									IDictionaryEnumerator enumerator2;
									IDisposable disposable2 = enumerator2 as IDisposable;
									num4 = 0;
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
											switch (num4)
											{
											case 0:
												if (disposable2 != null)
												{
													goto IL_02AF;
												}
												goto IL_02CC;
											case 1:
												disposable2.Dispose();
												num4 = 2;
												continue;
											case 2:
												goto IL_02CA;
											}
											goto IL_0299;
										}
										IL_02AF:
										num4 = 1;
									}
								}
								IL_02CA:
								IL_02CC:;
							}
							goto IL_02CD;
						case 6:
							goto IL_02CD;
						case 7:
							num6 = 15;
							num4 = 3;
							continue;
						case 8:
							num7 = 20;
							num4 = 0;
							continue;
						case 9:
						{
							num %= 47;
							char c = ' ';
							IDictionaryEnumerator enumerator = base.BarcodeSymbols.GetEnumerator();
							num4 = 2;
							continue;
						}
						case 10:
						{
							num %= 47;
							text += num;
							c2 = ' ';
							IDictionaryEnumerator enumerator2 = base.BarcodeSymbols.GetEnumerator();
							num4 = 5;
							continue;
						}
						case 11:
							goto IL_0193;
						case 12:
							if (num3 >= num2)
							{
								num4 = 9;
								continue;
							}
							num7 = (num2 - num3) % 20;
							num4 = 4;
							continue;
						case 13:
							goto IL_02CD;
						case 14:
							if (num6 == 0)
							{
								num4 = 7;
								continue;
							}
							goto IL_0082;
						case 15:
							goto IL_0193;
						}
						break;
						IL_0082:
						int num8 = (base.BarcodeSymbols[text2[num5]] as spr\u24FC).ᜂ();
						num += num8 * num6;
						num5++;
						num4 = 6;
						continue;
						IL_00F0:
						int num9 = (base.BarcodeSymbols[text2[num3]] as spr\u24FC).ᜂ();
						num += num9 * num7;
						num3++;
						if (true)
						{
						}
						num4 = 15;
						continue;
						IL_0193:
						num4 = 12;
						continue;
						IL_02CD:
						num4 = 1;
					}
				}
				IL_0484:
				text3 += c2;
				array[1] = c2;
				return array;
			}
			}
		}

		// Token: 0x0600677F RID: 26495 RVA: 0x0053F360 File Offset: 0x0053E360
		private void ᜁ()
		{
			int num = 8;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			base.ᜂ();
			base.ValidatorExpression = PdfNamedAction.b("\ud885펇횉\uf48b뺍ꂏ뾑좓\uee95꾗\udc99삛\ue69d邟銡슣쒥\uf4a7튩鲫麭횯횱\ue8b3캵袷誹\udabb\udbbd鲿\ue5c1㫃\ue1c5铇\uedc9ニ\ue9cd賏\uf5d1⧓\uf1d5藗\uf1d9\uf8db", num);
			this.ᜀ = new Hashtable();
			this.ᜀ['\0'] = new char[] { 'ü', 'U' };
			this.ᜀ['\u0001'] = new char[] { 'û', 'A' };
			this.ᜀ['\u0002'] = new char[] { 'û', 'B' };
			this.ᜀ['\u0003'] = new char[] { 'û', 'C' };
			this.ᜀ['\u0004'] = new char[] { 'û', 'D' };
			this.ᜀ['\u0005'] = new char[] { 'û', 'E' };
			this.ᜀ['\u0006'] = new char[] { 'û', 'F' };
			this.ᜀ['\a'] = new char[] { 'û', 'G' };
			this.ᜀ['\b'] = new char[] { 'û', 'H' };
			this.ᜀ['\t'] = new char[] { 'û', 'I' };
			this.ᜀ['\n'] = new char[] { 'û', 'J' };
			this.ᜀ['\v'] = new char[] { 'û', 'K' };
			this.ᜀ['\f'] = new char[] { 'û', 'L' };
			this.ᜀ['\r'] = new char[] { 'û', 'M' };
			this.ᜀ['\u000e'] = new char[] { 'û', 'N' };
			this.ᜀ['\u000f'] = new char[] { 'û', 'O' };
			this.ᜀ['\u0010'] = new char[] { 'û', 'P' };
			this.ᜀ['\u0011'] = new char[] { 'û', 'Q' };
			this.ᜀ['\u0012'] = new char[] { 'û', 'R' };
			this.ᜀ['\u0013'] = new char[] { 'û', 'S' };
			this.ᜀ['\u0014'] = new char[] { 'û', 'T' };
			this.ᜀ['\u0015'] = new char[] { 'û', 'U' };
			this.ᜀ['\u0016'] = new char[] { 'û', 'V' };
			this.ᜀ['\u0017'] = new char[] { 'û', 'W' };
			this.ᜀ['\u0018'] = new char[] { 'û', 'X' };
			this.ᜀ['\u0019'] = new char[] { 'û', 'Y' };
			this.ᜀ['\u001a'] = new char[] { 'û', 'Z' };
			this.ᜀ['\u001b'] = new char[] { 'ü', 'A' };
			this.ᜀ['\u001c'] = new char[] { 'ü', 'B' };
			this.ᜀ['\u001d'] = new char[] { 'ü', 'C' };
			this.ᜀ['\u001e'] = new char[] { 'ü', 'D' };
			this.ᜀ['\u001f'] = new char[] { 'ü', 'E' };
			this.ᜀ[' '] = new char[] { ' ' };
			this.ᜀ['!'] = new char[] { 'ý', 'A' };
			this.ᜀ['"'] = new char[] { 'ý', 'B' };
			this.ᜀ['#'] = new char[] { 'ý', 'C' };
			this.ᜀ['$'] = new char[] { 'ý', 'D' };
			this.ᜀ['%'] = new char[] { 'ý', 'E' };
			this.ᜀ['&'] = new char[] { 'ý', 'F' };
			this.ᜀ['\''] = new char[] { 'ý', 'G' };
			this.ᜀ['('] = new char[] { 'ý', 'H' };
			this.ᜀ[')'] = new char[] { 'ý', 'I' };
			this.ᜀ['*'] = new char[] { 'ý', 'J' };
			this.ᜀ['+'] = new char[] { 'ý', 'K' };
			this.ᜀ[','] = new char[] { 'ý', 'L' };
			this.ᜀ['-'] = new char[] { 'ý', 'M' };
			this.ᜀ['.'] = new char[] { 'ý', 'N' };
			this.ᜀ['/'] = new char[] { 'ý', 'O' };
			this.ᜀ['0'] = new char[] { '0' };
			this.ᜀ['1'] = new char[] { '1' };
			this.ᜀ['2'] = new char[] { '2' };
			this.ᜀ['3'] = new char[] { '3' };
			this.ᜀ['4'] = new char[] { '4' };
			this.ᜀ['5'] = new char[] { '5' };
			this.ᜀ['6'] = new char[] { '6' };
			this.ᜀ['7'] = new char[] { '7' };
			this.ᜀ['8'] = new char[] { '8' };
			this.ᜀ['9'] = new char[] { '9' };
			this.ᜀ[':'] = new char[] { 'ý', 'Z' };
			this.ᜀ[';'] = new char[] { 'ü', 'F' };
			this.ᜀ['<'] = new char[] { 'ü', 'G' };
			this.ᜀ['='] = new char[] { 'ü', 'H' };
			this.ᜀ['>'] = new char[] { 'ü', 'I' };
			this.ᜀ['?'] = new char[] { 'ü', 'J' };
			this.ᜀ['@'] = new char[] { 'ü', 'V' };
			this.ᜀ['A'] = new char[] { 'A' };
			this.ᜀ['B'] = new char[] { 'B' };
			this.ᜀ['C'] = new char[] { 'C' };
			this.ᜀ['D'] = new char[] { 'D' };
			this.ᜀ['E'] = new char[] { 'E' };
			this.ᜀ['F'] = new char[] { 'F' };
			this.ᜀ['G'] = new char[] { 'G' };
			this.ᜀ['H'] = new char[] { 'H' };
			this.ᜀ['I'] = new char[] { 'I' };
			this.ᜀ['J'] = new char[] { 'J' };
			this.ᜀ['K'] = new char[] { 'K' };
			this.ᜀ['L'] = new char[] { 'L' };
			this.ᜀ['M'] = new char[] { 'M' };
			this.ᜀ['N'] = new char[] { 'N' };
			this.ᜀ['O'] = new char[] { 'O' };
			this.ᜀ['P'] = new char[] { 'P' };
			this.ᜀ['Q'] = new char[] { 'Q' };
			this.ᜀ['R'] = new char[] { 'R' };
			this.ᜀ['S'] = new char[] { 'S' };
			this.ᜀ['T'] = new char[] { 'T' };
			this.ᜀ['U'] = new char[] { 'U' };
			this.ᜀ['V'] = new char[] { 'V' };
			this.ᜀ['W'] = new char[] { 'W' };
			this.ᜀ['X'] = new char[] { 'X' };
			this.ᜀ['Y'] = new char[] { 'Y' };
			this.ᜀ['Z'] = new char[] { 'Z' };
			this.ᜀ['['] = new char[] { 'ü', 'K' };
			this.ᜀ['\\'] = new char[] { 'ü', 'L' };
			this.ᜀ[']'] = new char[] { 'ü', 'M' };
			this.ᜀ['^'] = new char[] { 'ü', 'N' };
			this.ᜀ['_'] = new char[] { 'ü', 'O' };
			this.ᜀ['`'] = new char[] { 'ü', 'W' };
			this.ᜀ['a'] = new char[] { 'þ', 'A' };
			this.ᜀ['b'] = new char[] { 'þ', 'B' };
			this.ᜀ['c'] = new char[] { 'þ', 'C' };
			this.ᜀ['d'] = new char[] { 'þ', 'D' };
			this.ᜀ['e'] = new char[] { 'þ', 'E' };
			this.ᜀ['f'] = new char[] { 'þ', 'F' };
			this.ᜀ['g'] = new char[] { 'þ', 'G' };
			this.ᜀ['h'] = new char[] { 'þ', 'H' };
			this.ᜀ['i'] = new char[] { 'þ', 'I' };
			this.ᜀ['j'] = new char[] { 'þ', 'J' };
			this.ᜀ['k'] = new char[] { 'þ', 'K' };
			this.ᜀ['l'] = new char[] { 'þ', 'L' };
			this.ᜀ['m'] = new char[] { 'þ', 'M' };
			this.ᜀ['n'] = new char[] { 'þ', 'N' };
			this.ᜀ['o'] = new char[] { 'þ', 'O' };
			this.ᜀ['p'] = new char[] { 'þ', 'P' };
			this.ᜀ['q'] = new char[] { 'þ', 'Q' };
			this.ᜀ['r'] = new char[] { 'þ', 'R' };
			this.ᜀ['s'] = new char[] { 'þ', 'S' };
			this.ᜀ['t'] = new char[] { 'þ', 'T' };
			this.ᜀ['u'] = new char[] { 'þ', 'U' };
			this.ᜀ['v'] = new char[] { 'þ', 'V' };
			this.ᜀ['w'] = new char[] { 'þ', 'W' };
			this.ᜀ['x'] = new char[] { 'þ', 'X' };
			this.ᜀ['y'] = new char[] { 'þ', 'Y' };
			this.ᜀ['z'] = new char[] { 'þ', 'Z' };
			this.ᜀ['{'] = new char[] { 'ü', 'P' };
			this.ᜀ['|'] = new char[] { 'ü', 'Q' };
			this.ᜀ['}'] = new char[] { 'ü', 'R' };
			this.ᜀ['~'] = new char[] { 'ü', 'S' };
			this.ᜀ['\u007f'] = new char[] { 'ü', 'T' };
		}

		// Token: 0x06006780 RID: 26496 RVA: 0x005406F4 File Offset: 0x0053F6F4
		private char ᜀ(int A_0)
		{
			switch (0)
			{
			default:
			{
				IDictionaryEnumerator enumerator = base.BarcodeSymbols.GetEnumerator();
				char c;
				try
				{
					int num = 6;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0084;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0084;
							default:
							{
								if (false)
								{
								}
								if (!enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								DictionaryEntry dictionaryEntry = (DictionaryEntry)enumerator.Current;
								spr\u24FC spr_u24FC = (spr\u24FC)dictionaryEntry.Value;
								num = 5;
								continue;
							}
							}
							break;
						case 2:
						{
							spr\u24FC spr_u24FC;
							c = spr_u24FC.ᜀ();
							num = 3;
							continue;
						}
						case 3:
							goto IL_00D2;
						case 4:
							goto IL_00E0;
						case 5:
						{
							spr\u24FC spr_u24FC;
							if (spr_u24FC.ᜂ() == A_0)
							{
								num = 2;
								continue;
							}
							break;
						}
						}
						IL_004E:
						num = 1;
						continue;
						goto IL_004E;
						IL_0084:
						num = 4;
					}
					IL_00D2:
					goto IL_012D;
					IL_00E0:
					return '\0';
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (disposable != null)
								{
									num = 1;
									continue;
								}
								goto IL_012C;
							case 1:
								disposable.Dispose();
								num = 2;
								continue;
							case 2:
								goto IL_012A;
							}
							break;
						}
					}
					IL_012A:
					IL_012C:;
				}
				IL_012D:
				if (true)
				{
				}
				return c;
			}
			}
		}

		// Token: 0x06006781 RID: 26497 RVA: 0x00540854 File Offset: 0x0053F854
		private void ᜀ()
		{
			switch (0)
			{
			default:
			{
				string text2;
				for (;;)
				{
					IL_0041:
					string text = base.Text;
					text2 = "";
					string text3 = text;
					int num = 0;
					for (;;)
					{
						IL_0054:
						int num2 = 6;
						for (;;)
						{
							switch (num2)
							{
							case 0:
							{
								if (num >= text3.Length)
								{
									num2 = 2;
									continue;
								}
								char c = text3[num];
								char[] array = (char[])this.ᜀ[c];
								char[] array2 = array;
								int num3 = 0;
								num2 = 1;
								continue;
							}
							case 1:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0054;
								default:
									if (false)
									{
									}
									if (true)
									{
									}
									goto IL_0073;
								}
								break;
							case 2:
								goto IL_010E;
							case 3:
							{
								char[] array2;
								int num3;
								if (num3 >= array2.Length)
								{
									num2 = 5;
									continue;
								}
								char c2 = array2[num3];
								text2 += c2.ToString();
								num3++;
								num2 = 7;
								continue;
							}
							case 4:
								goto IL_00EB;
							case 5:
								num++;
								num2 = 4;
								continue;
							case 6:
								goto IL_00EB;
							case 7:
								goto IL_0073;
							}
							goto IL_0041;
							IL_0073:
							num2 = 3;
							continue;
							IL_00EB:
							num2 = 0;
						}
					}
				}
				IL_010E:
				base.ExtendedText = text2;
				return;
			}
			}
		}

		// Token: 0x04004F1E RID: 20254
		private byte \u25D8\u0088\u0085\u008D;

		// Token: 0x04004F1F RID: 20255
		private byte[] \u25D9\u00AD\u0098\u0096;

		// Token: 0x04004F20 RID: 20256
		private int \u2609\u00AB\u00A3\u00A1;

		// Token: 0x04004F21 RID: 20257
		private int[] \u2609\u00AF\u00A8\u0094;

		// Token: 0x04004F22 RID: 20258
		private byte[] \u25D9\u009C\u0080\u009D;

		// Token: 0x04004F23 RID: 20259
		private Hashtable ᜀ;
	}
}
