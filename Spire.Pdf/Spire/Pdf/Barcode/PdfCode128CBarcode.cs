using System;
using System.Collections;
using System.Text;
using System.Text.RegularExpressions;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Barcode
{
	/// <summary>
	/// Represents a Code128C barcode.
	/// </summary>
	/// <remarks>Only the following symbols are allowed in a Code 128C barcode: 0 1 2 3 4 5 6 7 8 9 FNC1 (\xF0). Code 128 C encodes only numeric symbols at double density, each pair of digits is encoded using a single symbol.</remarks>
	// Token: 0x02000D7C RID: 3452
	public class PdfCode128CBarcode : PdfUnidimensionalBarcode
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06006767 RID: 26471 RVA: 0x0053B2D0 File Offset: 0x0053A2D0
		public PdfCode128CBarcode()
		{
			this.ᜀ();
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="text">The Barcode text.</param>
		// Token: 0x06006768 RID: 26472 RVA: 0x0053B2EC File Offset: 0x0053A2EC
		public PdfCode128CBarcode(string text)
			: this()
		{
			base.Text = text;
		}

		// Token: 0x06006769 RID: 26473 RVA: 0x0053B308 File Offset: 0x0053A308
		protected internal override char[] CalculateCheckDigit()
		{
			int num = 18;
			switch (0)
			{
			default:
			{
				string text;
				int num3;
				for (;;)
				{
					text = null;
					int num2 = 4;
					for (;;)
					{
						int num4;
						switch (num2)
						{
						case 0:
							goto IL_0282;
						case 1:
							goto IL_0064;
						case 2:
							goto IL_025E;
						case 3:
							goto IL_025E;
						case 4:
						{
							if (!base.EnableCheckDigit)
							{
								num2 = 1;
								continue;
							}
							num3 = 0;
							string text2 = base.Text;
							num2 = 7;
							continue;
						}
						case 5:
							goto IL_0284;
						case 6:
						{
							string text2;
							if (num4 >= text2.Length)
							{
								num2 = 0;
								continue;
							}
							int num5 = int.Parse(text2.Substring(num4, 2));
							IDictionaryEnumerator enumerator = base.BarcodeSymbols.GetEnumerator();
							if (true)
							{
							}
							num2 = 9;
							continue;
						}
						case 7:
						{
							string text2;
							if (text2.Length % 2 == 1)
							{
								num2 = 8;
								continue;
							}
							goto IL_0284;
						}
						case 8:
						{
							string text2 = PdfNamedAction.b("ꂏ", num) + text2;
							num2 = 5;
							continue;
						}
						case 9:
							try
							{
								num2 = 8;
								for (;;)
								{
									spr\u24FC spr_u24FC;
									switch (num2)
									{
									case 0:
										goto IL_0204;
									case 1:
										num2 = 3;
										continue;
									case 2:
										goto IL_0146;
									case 3:
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_0146;
										default:
											if (false)
											{
											}
											if (spr_u24FC != null)
											{
												num2 = 4;
												continue;
											}
											goto IL_0146;
										}
										break;
									case 4:
										num3 += spr_u24FC.ᜂ() * (num4 / 2 + 1);
										num2 = 2;
										continue;
									case 5:
									{
										int num5;
										if (spr_u24FC.ᜀ() == (char)num5)
										{
											num2 = 1;
											continue;
										}
										break;
									}
									case 6:
										goto IL_0210;
									case 7:
										goto IL_0204;
									case 9:
									{
										IDictionaryEnumerator enumerator;
										if (!enumerator.MoveNext())
										{
											num2 = 7;
											continue;
										}
										DictionaryEntry dictionaryEntry = (DictionaryEntry)enumerator.Current;
										spr_u24FC = (spr\u24FC)dictionaryEntry.Value;
										num2 = 5;
										continue;
									}
									}
									IL_0126:
									num2 = 9;
									continue;
									goto IL_0126;
									IL_0146:
									text += spr_u24FC.ᜀ();
									num2 = 0;
									continue;
									IL_0204:
									num2 = 6;
								}
								IL_0210:
								goto IL_00C9;
							}
							finally
							{
								for (;;)
								{
									IDictionaryEnumerator enumerator;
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
											goto IL_025D;
										case 1:
											disposable.Dispose();
											num2 = 2;
											continue;
										case 2:
											goto IL_025B;
										}
										break;
									}
								}
								IL_025B:
								IL_025D:;
							}
							goto IL_025E;
							IL_00C9:
							num4 += 2;
							num2 = 2;
							continue;
						}
						break;
						IL_025E:
						num2 = 6;
						continue;
						IL_0284:
						num4 = 0;
						num2 = 3;
					}
				}
				IL_0064:
				return null;
				IL_0282:
				num3 += 105;
				num3 %= 103;
				char c = this.ᜀ(num3);
				base.Text = text;
				return new char[] { c };
			}
			}
		}

		// Token: 0x0600676A RID: 26474 RVA: 0x0053B618 File Offset: 0x0053A618
		protected internal override bool Validate(string data)
		{
			Regex regex = new Regex(base.ValidatorExpression, RegexOptions.Compiled);
			MatchCollection matchCollection = regex.Matches(data);
			if (matchCollection.Count == data.Length)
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
				return true;
			}
			return false;
		}

		// Token: 0x0600676B RID: 26475 RVA: 0x0053B67C File Offset: 0x0053A67C
		protected override string GetTextToEncode()
		{
			int num = 11;
			switch (0)
			{
			default:
			{
				string text3;
				for (;;)
				{
					string text = base.Text;
					int num2 = 25;
					for (;;)
					{
						char[] array2;
						string text2;
						int num5;
						char[] array4;
						switch (num2)
						{
						case 0:
							goto IL_0233;
						case 1:
							num2 = 8;
							continue;
						case 2:
							goto IL_0444;
						case 3:
							goto IL_0108;
						case 4:
							goto IL_0550;
						case 5:
							goto IL_02E1;
						case 6:
						{
							char[] array = array2;
							int num3 = 0;
							num2 = 35;
							continue;
						}
						case 7:
							goto IL_017B;
						case 8:
							text2 = base.ExtendedText.Trim(new char[] { '*' });
							goto IL_0324;
						case 9:
							if (array2.Length == 0)
							{
								num2 = 2;
								continue;
							}
							num2 = 22;
							continue;
						case 10:
							goto IL_0180;
						case 11:
							goto IL_0378;
						case 12:
							if (!this.isCheckDigitAdded)
							{
								num2 = 6;
								continue;
							}
							goto IL_0233;
						case 13:
							if (!this.isCheckDigitAdded)
							{
								num2 = 42;
								continue;
							}
							goto IL_0285;
						case 14:
						{
							char[] array3 = array2;
							int num4 = 0;
							num2 = 23;
							continue;
						}
						case 15:
							if (base.ShowCheckDigit)
							{
								num2 = 14;
								continue;
							}
							goto IL_0567;
						case 16:
							goto IL_02BE;
						case 17:
							goto IL_04C3;
						case 18:
							goto IL_0103;
						case 19:
							goto IL_0285;
						case 20:
							if (!base.ExtendedText.Equals(string.Empty))
							{
								num2 = 1;
								continue;
							}
							num2 = 40;
							continue;
						case 21:
							if (base.ExtendedText.Equals(string.Empty))
							{
								num2 = 41;
								continue;
							}
							goto IL_0285;
						case 22:
							if (base.EnableCheckDigit)
							{
								num2 = 27;
								continue;
							}
							goto IL_0233;
						case 23:
							goto IL_02BE;
						case 24:
							goto IL_0108;
						case 25:
							if (!this.Validate(base.Text))
							{
								num2 = 18;
								continue;
							}
							num2 = 20;
							continue;
						case 26:
						{
							if (num5 >= array4.Length)
							{
								num2 = 11;
								continue;
							}
							char c = array4[num5];
							text3 += c.ToString();
							num5++;
							num2 = 24;
							continue;
						}
						case 27:
							num2 = 12;
							continue;
						case 28:
							if (!base.EnableCheckDigit)
							{
								num2 = 7;
								continue;
							}
							array2 = this.CalculateCheckDigit();
							num2 = 30;
							continue;
						case 29:
							if (!this.isCheckDigitAdded)
							{
								num2 = 32;
								continue;
							}
							return text3;
						case 30:
							if (array2 != null)
							{
								num2 = 39;
								continue;
							}
							return text3;
						case 31:
							if (base.ShowCheckDigit)
							{
								num2 = 37;
								continue;
							}
							goto IL_0285;
						case 32:
							num2 = 28;
							continue;
						case 33:
							goto IL_0180;
						case 34:
						{
							char[] array;
							int num3;
							if (num3 >= array.Length)
							{
								num2 = 0;
								continue;
							}
							char c2 = array[num3];
							text3 += c2.ToString();
							num3++;
							num2 = 17;
							continue;
						}
						case 35:
							goto IL_04C3;
						case 36:
							if (text3[text3.Length - 1] != array2[array2.Length - 1])
							{
								num2 = 4;
								continue;
							}
							goto IL_0378;
						case 37:
							num2 = 13;
							continue;
						case 38:
						{
							char[] array3;
							int num4;
							if (num4 >= array3.Length)
							{
								num2 = 5;
								continue;
							}
							char c3 = array3[num4];
							base.Text += c3.ToString();
							num4++;
							num2 = 16;
							continue;
						}
						case 39:
							num2 = 9;
							continue;
						case 40:
							text2 = base.Text.Trim(new char[] { '*' });
							goto IL_0324;
						case 41:
						{
							text3 = base.Text;
							char[] array5 = array2;
							int num6 = 0;
							if (true)
							{
							}
							num2 = 33;
							continue;
						}
						case 42:
							num2 = 36;
							continue;
						case 43:
						{
							char[] array5;
							int num6;
							if (num6 < array5.Length)
							{
								char c4 = array5[num6];
								text3 += c4.ToString();
								num6++;
								num2 = 10;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0550;
							default:
								if (false)
								{
								}
								num2 = 19;
								continue;
							}
							break;
						}
						}
						break;
						IL_0108:
						num2 = 26;
						continue;
						IL_0180:
						num2 = 43;
						continue;
						IL_0233:
						num2 = 31;
						continue;
						IL_0285:
						base.Text = text;
						num2 = 15;
						continue;
						IL_02BE:
						num2 = 38;
						continue;
						IL_0324:
						text3 = text2;
						num2 = 29;
						continue;
						IL_0378:
						this.isCheckDigitAdded = true;
						num2 = 21;
						continue;
						IL_04C3:
						num2 = 34;
						continue;
						IL_0550:
						array4 = array2;
						num5 = 0;
						num2 = 3;
					}
				}
				IL_0103:
				throw new PdfBarcodeException(PdfNamedAction.b("쪈\ue38a\uec8cﶎ\uf090\uf092\ue194\uf296\ueb98\ue89a붜\uf09e잠莢\ue7a4욦\udba8좪슬쮮풰鎲\ue1b4튶솸쾺鶼\udcbeꃀ귂\ue5c4꧆ꛈ뿊\uedcc귎듐\uf3d2ꛔꋖ꧘ꯚ닜귞闠蛢臤쟦诨鋪췬鯮駰髲蛴ퟶ鯸髺迼鳾渀朂怄✆稈笊栌氎砐甒簔琖砘漚琜瀞传ഢ", num));
				IL_017B:
				return text3;
				IL_02E1:
				goto IL_0567;
				IL_0444:
				return text3;
				IL_0567:
				this.isCheckDigitAdded = true;
				return text3;
			}
			}
		}

		// Token: 0x0600676C RID: 26476 RVA: 0x0053BBF8 File Offset: 0x0053ABF8
		protected string GetDataToEncode(string originalData)
		{
			int num = 4;
			switch (0)
			{
			default:
			{
				StringBuilder stringBuilder;
				for (;;)
				{
					stringBuilder = new StringBuilder();
					string text = originalData;
					int num2 = 6;
					for (;;)
					{
						int num3;
						switch (num2)
						{
						case 0:
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00B8;
							default:
								goto IL_0107;
							}
							break;
						case 1:
						{
							if (num3 >= text.Length)
							{
								num2 = 0;
								continue;
							}
							char c = (char)int.Parse(text.Substring(num3, 2));
							stringBuilder.Append(c);
							num3 += 2;
							num2 = 3;
							continue;
						}
						case 2:
							goto IL_0093;
						case 3:
							goto IL_00C6;
						case 4:
							text = PdfNamedAction.b("늁", num) + text;
							goto IL_00B8;
						case 5:
							goto IL_00C6;
						case 6:
							if (originalData.Length % 2 == 1)
							{
								num2 = 4;
								continue;
							}
							goto IL_0093;
						}
						break;
						IL_0093:
						num3 = 0;
						num2 = 5;
						continue;
						IL_00B8:
						num2 = 2;
						continue;
						IL_00C6:
						num2 = 1;
					}
				}
				IL_0107:
				if (false)
				{
				}
				return stringBuilder.ToString();
			}
			}
		}

		// Token: 0x0600676D RID: 26477 RVA: 0x0053BD18 File Offset: 0x0053AD18
		private void ᜀ()
		{
			int num = 14;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			base.StartSymbol = 'þ';
			base.StopSymbol = 'ÿ';
			base.ValidatorExpression = PdfNamedAction.b("힋뺍붏ꮑ즓", num);
			base.BarcodeSymbols['\0'] = new spr\u24FC('\0', 0, new byte[] { 2, 1, 2, 2, 2, 2 });
			base.BarcodeSymbols['\u0001'] = new spr\u24FC('\u0001', 1, new byte[] { 2, 2, 2, 1, 2, 2 });
			base.BarcodeSymbols['\u0002'] = new spr\u24FC('\u0002', 2, new byte[] { 2, 2, 2, 2, 2, 1 });
			base.BarcodeSymbols['\u0003'] = new spr\u24FC('\u0003', 3, new byte[] { 1, 2, 1, 2, 2, 3 });
			base.BarcodeSymbols['\u0004'] = new spr\u24FC('\u0004', 4, new byte[] { 1, 2, 1, 3, 2, 2 });
			base.BarcodeSymbols['\u0005'] = new spr\u24FC('\u0005', 5, new byte[] { 1, 3, 1, 2, 2, 2 });
			base.BarcodeSymbols['\u0006'] = new spr\u24FC('\u0006', 6, new byte[] { 1, 2, 2, 2, 1, 3 });
			base.BarcodeSymbols['\a'] = new spr\u24FC('\a', 7, new byte[] { 1, 2, 2, 3, 1, 2 });
			base.BarcodeSymbols['\b'] = new spr\u24FC('\b', 8, new byte[] { 1, 3, 2, 2, 1, 2 });
			base.BarcodeSymbols['\t'] = new spr\u24FC('\t', 9, new byte[] { 2, 2, 1, 2, 1, 3 });
			base.BarcodeSymbols['\n'] = new spr\u24FC('\n', 10, new byte[] { 2, 2, 1, 3, 1, 2 });
			base.BarcodeSymbols['\v'] = new spr\u24FC('\v', 11, new byte[] { 2, 3, 1, 2, 1, 2 });
			base.BarcodeSymbols['\f'] = new spr\u24FC('\f', 12, new byte[] { 1, 1, 2, 2, 3, 2 });
			base.BarcodeSymbols['\r'] = new spr\u24FC('\r', 13, new byte[] { 1, 2, 2, 1, 3, 2 });
			base.BarcodeSymbols['\u000e'] = new spr\u24FC('\u000e', 14, new byte[] { 1, 2, 2, 2, 3, 1 });
			base.BarcodeSymbols['\u000f'] = new spr\u24FC('\u000f', 15, new byte[] { 1, 1, 3, 2, 2, 2 });
			base.BarcodeSymbols['\u0010'] = new spr\u24FC('\u0010', 16, new byte[] { 1, 2, 3, 1, 2, 2 });
			base.BarcodeSymbols['\u0011'] = new spr\u24FC('\u0011', 17, new byte[] { 1, 2, 3, 2, 2, 1 });
			base.BarcodeSymbols['\u0012'] = new spr\u24FC('\u0012', 18, new byte[] { 2, 2, 3, 2, 1, 1 });
			base.BarcodeSymbols['\u0013'] = new spr\u24FC('\u0013', 19, new byte[] { 2, 2, 1, 1, 3, 2 });
			base.BarcodeSymbols['\u0014'] = new spr\u24FC('\u0014', 20, new byte[] { 2, 2, 1, 2, 3, 1 });
			base.BarcodeSymbols['\u0015'] = new spr\u24FC('\u0015', 21, new byte[] { 2, 1, 3, 2, 1, 2 });
			base.BarcodeSymbols['\u0016'] = new spr\u24FC('\u0016', 22, new byte[] { 2, 2, 3, 1, 1, 2 });
			base.BarcodeSymbols['\u0017'] = new spr\u24FC('\u0017', 23, new byte[] { 3, 1, 2, 1, 3, 1 });
			base.BarcodeSymbols['\u0018'] = new spr\u24FC('\u0018', 24, new byte[] { 3, 1, 1, 2, 2, 2 });
			base.BarcodeSymbols['\u0019'] = new spr\u24FC('\u0019', 25, new byte[] { 3, 2, 1, 1, 2, 2 });
			base.BarcodeSymbols['\u001a'] = new spr\u24FC('\u001a', 26, new byte[] { 3, 2, 1, 2, 2, 1 });
			base.BarcodeSymbols['\u001b'] = new spr\u24FC('\u001b', 27, new byte[] { 3, 1, 2, 2, 1, 2 });
			base.BarcodeSymbols['\u001c'] = new spr\u24FC('\u001c', 28, new byte[] { 3, 2, 2, 1, 1, 2 });
			base.BarcodeSymbols['\u001d'] = new spr\u24FC('\u001d', 29, new byte[] { 3, 2, 2, 2, 1, 1 });
			base.BarcodeSymbols['\u001e'] = new spr\u24FC('\u001e', 30, new byte[] { 2, 1, 2, 1, 2, 3 });
			base.BarcodeSymbols['\u001f'] = new spr\u24FC('\u001f', 31, new byte[] { 2, 1, 2, 3, 2, 1 });
			base.BarcodeSymbols[' '] = new spr\u24FC(' ', 32, new byte[] { 2, 3, 2, 1, 2, 1 });
			base.BarcodeSymbols['!'] = new spr\u24FC('!', 33, new byte[] { 1, 1, 1, 3, 2, 3 });
			base.BarcodeSymbols['"'] = new spr\u24FC('"', 34, new byte[] { 1, 3, 1, 1, 2, 3 });
			base.BarcodeSymbols['#'] = new spr\u24FC('#', 35, new byte[] { 1, 3, 1, 3, 2, 1 });
			base.BarcodeSymbols['$'] = new spr\u24FC('$', 36, new byte[] { 1, 1, 2, 3, 1, 3 });
			base.BarcodeSymbols['%'] = new spr\u24FC('%', 37, new byte[] { 1, 3, 2, 1, 1, 3 });
			base.BarcodeSymbols['&'] = new spr\u24FC('&', 38, new byte[] { 1, 3, 2, 3, 1, 1 });
			base.BarcodeSymbols['\''] = new spr\u24FC('\'', 39, new byte[] { 2, 1, 1, 3, 1, 3 });
			base.BarcodeSymbols['('] = new spr\u24FC('(', 40, new byte[] { 2, 3, 1, 1, 1, 3 });
			base.BarcodeSymbols[')'] = new spr\u24FC(')', 41, new byte[] { 2, 3, 1, 3, 1, 1 });
			base.BarcodeSymbols['*'] = new spr\u24FC('*', 42, new byte[] { 1, 1, 2, 1, 3, 3 });
			base.BarcodeSymbols['+'] = new spr\u24FC('+', 43, new byte[] { 1, 1, 2, 3, 3, 1 });
			base.BarcodeSymbols[','] = new spr\u24FC(',', 44, new byte[] { 1, 3, 2, 1, 3, 1 });
			base.BarcodeSymbols['-'] = new spr\u24FC('-', 45, new byte[] { 1, 1, 3, 1, 2, 3 });
			base.BarcodeSymbols['.'] = new spr\u24FC('.', 46, new byte[] { 1, 1, 3, 3, 2, 1 });
			base.BarcodeSymbols['/'] = new spr\u24FC('/', 47, new byte[] { 1, 3, 3, 1, 2, 1 });
			base.BarcodeSymbols['0'] = new spr\u24FC('0', 48, new byte[] { 3, 1, 3, 1, 2, 1 });
			base.BarcodeSymbols['1'] = new spr\u24FC('1', 49, new byte[] { 2, 1, 1, 3, 3, 1 });
			base.BarcodeSymbols['2'] = new spr\u24FC('2', 50, new byte[] { 2, 3, 1, 1, 3, 1 });
			base.BarcodeSymbols['3'] = new spr\u24FC('3', 51, new byte[] { 2, 1, 3, 1, 1, 3 });
			base.BarcodeSymbols['4'] = new spr\u24FC('4', 52, new byte[] { 2, 1, 3, 3, 1, 1 });
			base.BarcodeSymbols['5'] = new spr\u24FC('5', 53, new byte[] { 2, 1, 3, 1, 3, 1 });
			base.BarcodeSymbols['6'] = new spr\u24FC('6', 54, new byte[] { 3, 1, 1, 1, 2, 3 });
			base.BarcodeSymbols['7'] = new spr\u24FC('7', 55, new byte[] { 3, 1, 1, 3, 2, 1 });
			base.BarcodeSymbols['8'] = new spr\u24FC('8', 56, new byte[] { 3, 3, 1, 1, 2, 1 });
			base.BarcodeSymbols['9'] = new spr\u24FC('9', 57, new byte[] { 3, 1, 2, 1, 1, 3 });
			base.BarcodeSymbols[':'] = new spr\u24FC(':', 58, new byte[] { 3, 1, 2, 3, 1, 1 });
			base.BarcodeSymbols[';'] = new spr\u24FC(';', 59, new byte[] { 3, 3, 2, 1, 1, 1 });
			base.BarcodeSymbols['<'] = new spr\u24FC('<', 60, new byte[] { 3, 1, 4, 1, 1, 1 });
			base.BarcodeSymbols['='] = new spr\u24FC('=', 61, new byte[] { 2, 2, 1, 4, 1, 1 });
			base.BarcodeSymbols['>'] = new spr\u24FC('>', 62, new byte[] { 4, 3, 1, 1, 1, 1 });
			base.BarcodeSymbols['?'] = new spr\u24FC('?', 63, new byte[] { 1, 1, 1, 2, 2, 4 });
			base.BarcodeSymbols['@'] = new spr\u24FC('@', 64, new byte[] { 1, 1, 1, 4, 2, 2 });
			base.BarcodeSymbols['A'] = new spr\u24FC('A', 65, new byte[] { 1, 2, 1, 1, 2, 4 });
			base.BarcodeSymbols['B'] = new spr\u24FC('B', 66, new byte[] { 1, 2, 1, 4, 2, 1 });
			base.BarcodeSymbols['C'] = new spr\u24FC('C', 67, new byte[] { 1, 4, 1, 1, 2, 2 });
			base.BarcodeSymbols['D'] = new spr\u24FC('D', 68, new byte[] { 1, 4, 1, 2, 2, 1 });
			base.BarcodeSymbols['E'] = new spr\u24FC('E', 69, new byte[] { 1, 1, 2, 2, 1, 4 });
			base.BarcodeSymbols['F'] = new spr\u24FC('F', 70, new byte[] { 1, 1, 2, 4, 1, 2 });
			base.BarcodeSymbols['G'] = new spr\u24FC('G', 71, new byte[] { 1, 2, 2, 1, 1, 4 });
			base.BarcodeSymbols['H'] = new spr\u24FC('H', 72, new byte[] { 1, 2, 2, 4, 1, 1 });
			base.BarcodeSymbols['I'] = new spr\u24FC('I', 73, new byte[] { 1, 4, 2, 1, 1, 2 });
			base.BarcodeSymbols['J'] = new spr\u24FC('J', 74, new byte[] { 1, 4, 2, 2, 1, 1 });
			base.BarcodeSymbols['K'] = new spr\u24FC('K', 75, new byte[] { 2, 4, 1, 2, 1, 1 });
			base.BarcodeSymbols['L'] = new spr\u24FC('L', 76, new byte[] { 2, 2, 1, 1, 1, 4 });
			base.BarcodeSymbols['M'] = new spr\u24FC('M', 77, new byte[] { 4, 1, 3, 1, 1, 1 });
			base.BarcodeSymbols['N'] = new spr\u24FC('N', 78, new byte[] { 2, 4, 1, 1, 1, 2 });
			base.BarcodeSymbols['O'] = new spr\u24FC('O', 79, new byte[] { 1, 3, 4, 1, 1, 1 });
			base.BarcodeSymbols['P'] = new spr\u24FC('P', 80, new byte[] { 1, 1, 1, 2, 4, 2 });
			base.BarcodeSymbols['Q'] = new spr\u24FC('Q', 81, new byte[] { 1, 2, 1, 1, 4, 2 });
			base.BarcodeSymbols['R'] = new spr\u24FC('R', 82, new byte[] { 1, 2, 1, 2, 4, 1 });
			base.BarcodeSymbols['S'] = new spr\u24FC('S', 83, new byte[] { 1, 1, 4, 2, 1, 2 });
			base.BarcodeSymbols['T'] = new spr\u24FC('T', 84, new byte[] { 1, 2, 4, 1, 1, 2 });
			base.BarcodeSymbols['U'] = new spr\u24FC('U', 85, new byte[] { 1, 2, 4, 2, 1, 1 });
			base.BarcodeSymbols['V'] = new spr\u24FC('V', 86, new byte[] { 4, 1, 1, 2, 1, 2 });
			base.BarcodeSymbols['W'] = new spr\u24FC('W', 87, new byte[] { 4, 2, 1, 1, 1, 2 });
			base.BarcodeSymbols['X'] = new spr\u24FC('X', 88, new byte[] { 4, 2, 1, 2, 1, 1 });
			base.BarcodeSymbols['Y'] = new spr\u24FC('Y', 89, new byte[] { 2, 1, 2, 1, 4, 1 });
			base.BarcodeSymbols['Z'] = new spr\u24FC('Z', 90, new byte[] { 2, 1, 4, 1, 2, 1 });
			base.BarcodeSymbols['['] = new spr\u24FC('[', 91, new byte[] { 4, 1, 2, 1, 2, 1 });
			base.BarcodeSymbols['\\'] = new spr\u24FC('\\', 92, new byte[] { 1, 1, 1, 1, 4, 3 });
			base.BarcodeSymbols[']'] = new spr\u24FC(']', 93, new byte[] { 1, 1, 1, 3, 4, 1 });
			base.BarcodeSymbols['^'] = new spr\u24FC('^', 94, new byte[] { 1, 3, 1, 1, 4, 1 });
			base.BarcodeSymbols['_'] = new spr\u24FC('_', 95, new byte[] { 1, 1, 4, 1, 1, 3 });
			base.BarcodeSymbols['`'] = new spr\u24FC('`', 96, new byte[] { 1, 1, 4, 3, 1, 1 });
			base.BarcodeSymbols['a'] = new spr\u24FC('a', 97, new byte[] { 4, 1, 1, 1, 1, 3 });
			base.BarcodeSymbols['b'] = new spr\u24FC('b', 98, new byte[] { 4, 1, 1, 3, 1, 1 });
			base.BarcodeSymbols['c'] = new spr\u24FC('c', 99, new byte[] { 1, 1, 3, 1, 4, 1 });
			base.BarcodeSymbols['ð'] = new spr\u24FC('ð', 102, new byte[] { 4, 1, 1, 1, 3, 1 });
			base.BarcodeSymbols['ú'] = new spr\u24FC('ú', 101, new byte[] { 3, 1, 1, 1, 4, 1 });
			base.BarcodeSymbols['û'] = new spr\u24FC('û', 100, new byte[] { 1, 1, 4, 1, 3, 1 });
			base.BarcodeSymbols['þ'] = new spr\u24FC('þ', 105, new byte[] { 2, 1, 1, 2, 3, 2 });
			base.BarcodeSymbols['ÿ'] = new spr\u24FC('ÿ', -1, new byte[] { 2, 3, 3, 1, 1, 1, 2 });
		}

		// Token: 0x0600676E RID: 26478 RVA: 0x0053CF94 File Offset: 0x0053BF94
		private char ᜀ(int A_0)
		{
			for (;;)
			{
				switch (0)
				{
				default:
				{
					IDictionaryEnumerator enumerator = base.BarcodeSymbols.GetEnumerator();
					char c;
					try
					{
						int num = 3;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00E1;
							case 1:
							{
								if (!enumerator.MoveNext())
								{
									num = 4;
									continue;
								}
								DictionaryEntry dictionaryEntry = (DictionaryEntry)enumerator.Current;
								spr\u24FC spr_u24FC = (spr\u24FC)dictionaryEntry.Value;
								num = 5;
								continue;
							}
							case 2:
							{
								spr\u24FC spr_u24FC;
								c = spr_u24FC.ᜀ();
								num = 0;
								continue;
							}
							case 4:
								num = 6;
								continue;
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
							case 6:
								goto IL_00EF;
							}
							IL_007C:
							num = 1;
							continue;
							goto IL_007C;
						}
						IL_00E1:
						return c;
						IL_00EF:
						goto IL_001C;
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
									goto IL_013B;
								case 1:
									disposable.Dispose();
									num = 2;
									continue;
								case 2:
									goto IL_0139;
								}
								break;
							}
						}
						IL_0139:
						IL_013B:;
					}
					return c;
					IL_001C:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0044;
					}
					break;
				}
				}
			}
			IL_0044:
			if (false)
			{
			}
			return '\0';
		}
	}
}
