using System;
using System.Collections;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Barcode
{
	/// <summary>
	/// Represents a Code93 barcode.
	/// </summary>
	/// <remarks> Only the following symbols are allowed in a Code 93 barcode: 1 2 3 4 5 6 7 8 9 0 A B C D E F G H I J K L M N O P Q R S T U V W X Y Z - . $ / + % SPACE
	/// All alphabetic characters are uppercase. If lowercase characters are required, then a Code 93 Extended barcode must be used.
	/// </remarks>
	// Token: 0x02000D7E RID: 3454
	public class PdfCode93Barcode : PdfUnidimensionalBarcode
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06006776 RID: 26486 RVA: 0x0053DD90 File Offset: 0x0053CD90
		public PdfCode93Barcode()
		{
			this.ᜂ();
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="text">The Barcode text.</param>
		// Token: 0x06006777 RID: 26487 RVA: 0x0053DDAC File Offset: 0x0053CDAC
		public PdfCode93Barcode(string text)
			: this()
		{
			base.Text = text;
		}

		// Token: 0x06006778 RID: 26488 RVA: 0x0053DDC8 File Offset: 0x0053CDC8
		internal void ᜂ()
		{
			int num = 5;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			base.StartSymbol = '*';
			base.StopSymbol = 'ÿ';
			base.ValidatorExpression = PdfNamedAction.b("\udd82\ude84\udb86\uf188뾊벌ꊎ춐\ueb92ꂔ횖얘\ue39a꺜꾞負ﾢ\udda4钦邨\uf7aa햬鶮膰\uefb2颴\uebb6鞸\ue7ba馼\ue3be\ueec0鿂\ueec4鯆\uecc8韊\uedcc鋎𢡄\uf7d2", num);
			base.BarcodeSymbols['0'] = new spr\u24FC('0', 0, new byte[] { 1, 3, 1, 1, 1, 2 });
			base.BarcodeSymbols['1'] = new spr\u24FC('1', 1, new byte[] { 1, 1, 1, 2, 1, 3 });
			base.BarcodeSymbols['2'] = new spr\u24FC('2', 2, new byte[] { 1, 1, 1, 3, 1, 2 });
			base.BarcodeSymbols['3'] = new spr\u24FC('3', 3, new byte[] { 1, 1, 1, 4, 1, 1 });
			base.BarcodeSymbols['4'] = new spr\u24FC('4', 4, new byte[] { 1, 2, 1, 1, 1, 2 });
			base.BarcodeSymbols['5'] = new spr\u24FC('5', 5, new byte[] { 1, 2, 1, 2, 1, 2 });
			base.BarcodeSymbols['6'] = new spr\u24FC('6', 6, new byte[] { 1, 2, 1, 3, 1, 1 });
			base.BarcodeSymbols['7'] = new spr\u24FC('7', 7, new byte[] { 1, 1, 1, 1, 1, 4 });
			base.BarcodeSymbols['8'] = new spr\u24FC('8', 8, new byte[] { 1, 3, 1, 2, 1, 1 });
			base.BarcodeSymbols['9'] = new spr\u24FC('9', 9, new byte[] { 1, 4, 1, 1, 1, 1 });
			base.BarcodeSymbols['A'] = new spr\u24FC('A', 10, new byte[] { 2, 1, 1, 1, 1, 3 });
			base.BarcodeSymbols['B'] = new spr\u24FC('B', 11, new byte[] { 2, 1, 1, 2, 1, 2 });
			base.BarcodeSymbols['C'] = new spr\u24FC('C', 12, new byte[] { 2, 1, 1, 3, 1, 1 });
			base.BarcodeSymbols['D'] = new spr\u24FC('D', 13, new byte[] { 2, 2, 1, 1, 1, 2 });
			base.BarcodeSymbols['E'] = new spr\u24FC('E', 14, new byte[] { 2, 2, 1, 2, 1, 1 });
			base.BarcodeSymbols['F'] = new spr\u24FC('F', 15, new byte[] { 2, 3, 1, 1, 1, 1 });
			base.BarcodeSymbols['G'] = new spr\u24FC('G', 16, new byte[] { 1, 1, 2, 1, 1, 3 });
			base.BarcodeSymbols['H'] = new spr\u24FC('H', 17, new byte[] { 1, 1, 2, 2, 1, 2 });
			base.BarcodeSymbols['I'] = new spr\u24FC('I', 18, new byte[] { 1, 1, 2, 3, 1, 1 });
			base.BarcodeSymbols['J'] = new spr\u24FC('J', 19, new byte[] { 1, 2, 2, 1, 1, 2 });
			base.BarcodeSymbols['K'] = new spr\u24FC('K', 20, new byte[] { 1, 3, 2, 1, 1, 1 });
			base.BarcodeSymbols['L'] = new spr\u24FC('L', 21, new byte[] { 1, 1, 1, 1, 2, 3 });
			base.BarcodeSymbols['M'] = new spr\u24FC('M', 22, new byte[] { 1, 1, 1, 2, 2, 2 });
			base.BarcodeSymbols['N'] = new spr\u24FC('N', 23, new byte[] { 1, 1, 1, 3, 2, 1 });
			base.BarcodeSymbols['O'] = new spr\u24FC('O', 24, new byte[] { 1, 2, 1, 1, 2, 2 });
			base.BarcodeSymbols['P'] = new spr\u24FC('P', 25, new byte[] { 1, 3, 1, 1, 2, 1 });
			base.BarcodeSymbols['Q'] = new spr\u24FC('Q', 26, new byte[] { 2, 1, 2, 1, 1, 2 });
			base.BarcodeSymbols['R'] = new spr\u24FC('R', 27, new byte[] { 2, 1, 2, 2, 1, 1 });
			base.BarcodeSymbols['S'] = new spr\u24FC('S', 28, new byte[] { 2, 1, 1, 1, 2, 2 });
			base.BarcodeSymbols['T'] = new spr\u24FC('T', 29, new byte[] { 2, 1, 1, 2, 2, 1 });
			base.BarcodeSymbols['U'] = new spr\u24FC('U', 30, new byte[] { 2, 2, 1, 1, 2, 1 });
			base.BarcodeSymbols['V'] = new spr\u24FC('V', 31, new byte[] { 2, 2, 2, 1, 1, 1 });
			base.BarcodeSymbols['W'] = new spr\u24FC('W', 32, new byte[] { 1, 1, 2, 1, 2, 2 });
			base.BarcodeSymbols['X'] = new spr\u24FC('X', 33, new byte[] { 1, 1, 2, 2, 2, 1 });
			base.BarcodeSymbols['Y'] = new spr\u24FC('Y', 34, new byte[] { 1, 2, 2, 1, 2, 1 });
			base.BarcodeSymbols['Z'] = new spr\u24FC('Z', 35, new byte[] { 1, 2, 3, 1, 1, 1 });
			base.BarcodeSymbols['-'] = new spr\u24FC('-', 36, new byte[] { 1, 2, 1, 1, 3, 1 });
			base.BarcodeSymbols['.'] = new spr\u24FC('.', 37, new byte[] { 3, 1, 1, 1, 1, 2 });
			base.BarcodeSymbols[' '] = new spr\u24FC(' ', 38, new byte[] { 3, 1, 1, 2, 1, 1 });
			base.BarcodeSymbols['$'] = new spr\u24FC('$', 39, new byte[] { 3, 2, 1, 1, 1, 1 });
			base.BarcodeSymbols['/'] = new spr\u24FC('/', 40, new byte[] { 1, 1, 2, 1, 3, 1 });
			base.BarcodeSymbols['+'] = new spr\u24FC('+', 41, new byte[] { 1, 1, 3, 1, 2, 1 });
			base.BarcodeSymbols['%'] = new spr\u24FC('%', 42, new byte[] { 2, 1, 1, 1, 3, 1 });
			base.BarcodeSymbols['*'] = new spr\u24FC('*', 0, new byte[] { 1, 1, 1, 1, 4, 1 });
			base.BarcodeSymbols['ÿ'] = new spr\u24FC('ÿ', 0, new byte[] { 1, 1, 1, 1, 4, 1, 1 });
			base.BarcodeSymbols['û'] = new spr\u24FC('û', 43, new byte[] { 1, 2, 1, 2, 2, 0 });
			base.BarcodeSymbols['ü'] = new spr\u24FC('ü', 44, new byte[] { 3, 1, 2, 1, 1, 1 });
			base.BarcodeSymbols['ý'] = new spr\u24FC('ý', 45, new byte[] { 3, 1, 1, 1, 2, 1 });
			base.BarcodeSymbols['þ'] = new spr\u24FC('þ', 46, new byte[] { 1, 2, 2, 2, 1, 1 });
		}

		// Token: 0x06006779 RID: 26489 RVA: 0x0053E6B4 File Offset: 0x0053D6B4
		protected internal override char[] CalculateCheckDigit()
		{
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					if (!base.ExtendedText.Equals(string.Empty))
					{
						num = 1;
						continue;
					}
					string text = base.Text;
					num = 3;
					continue;
				}
				case 1:
					if (true)
					{
					}
					base.ExtendedText;
					goto IL_0049;
				case 2:
					goto IL_0038;
				case 3:
					goto IL_00B4;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0049;
					default:
						goto IL_0067;
					}
					break;
				}
				if (!base.EnableCheckDigit)
				{
					num = 2;
					continue;
				}
				num = 0;
				continue;
				IL_0049:
				num = 4;
			}
			IL_0038:
			return null;
			IL_0067:
			if (false)
			{
			}
			IL_00B4:
			char[] array = new char[2];
			return this.GetCheckSumSymbols();
		}

		// Token: 0x0600677A RID: 26490 RVA: 0x0053E788 File Offset: 0x0053D788
		protected internal char[] GetCheckSumSymbols()
		{
			switch (0)
			{
			default:
			{
				char[] array;
				int num;
				string text3;
				char c2;
				for (;;)
				{
					string text = base.Text;
					array = new char[2];
					num = 0;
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
							if (num5 >= num2)
							{
								num4 = 5;
								continue;
							}
							num6 = (num2 - num5) % 15;
							num4 = 6;
							continue;
						case 1:
						{
							char c;
							try
							{
								num4 = 1;
								for (;;)
								{
									switch (num4)
									{
									case 0:
										goto IL_03E0;
									case 2:
									{
										spr\u24FC spr_u24FC;
										if (spr_u24FC.ᜂ() == num)
										{
											num4 = 5;
											continue;
										}
										break;
									}
									case 3:
									{
										IDictionaryEnumerator enumerator;
										if (!enumerator.MoveNext())
										{
											num4 = 0;
											continue;
										}
										DictionaryEntry dictionaryEntry = (DictionaryEntry)enumerator.Current;
										spr\u24FC spr_u24FC = (spr\u24FC)dictionaryEntry.Value;
										num4 = 2;
										continue;
									}
									case 4:
										goto IL_03E0;
									case 5:
									{
										spr\u24FC spr_u24FC;
										c = spr_u24FC.ᜀ();
										num4 = 4;
										continue;
									}
									case 6:
										goto IL_03EC;
									}
									IL_03C0:
									num4 = 3;
									continue;
									goto IL_03C0;
									IL_03E0:
									num4 = 6;
								}
								IL_03EC:;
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
											goto IL_0452;
										case 2:
											goto IL_0434;
										}
										break;
									}
								}
								IL_0434:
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
								IL_0452:;
							}
							text3 = base.Text;
							text3 += c;
							array[0] = c;
							text = text3;
							num = 0;
							text2 = text;
							num2 = text2.Length;
							num5 = 0;
							num4 = 14;
							continue;
						}
						case 2:
							goto IL_0082;
						case 3:
							goto IL_00F1;
						case 4:
							try
							{
								num4 = 1;
								for (;;)
								{
									switch (num4)
									{
									case 0:
										goto IL_0255;
									case 2:
										goto IL_0255;
									case 3:
										goto IL_0261;
									case 4:
									{
										spr\u24FC spr_u24FC2;
										if (spr_u24FC2.ᜂ() == num)
										{
											num4 = 5;
											continue;
										}
										break;
									}
									case 5:
									{
										spr\u24FC spr_u24FC2;
										c2 = spr_u24FC2.ᜀ();
										num4 = 0;
										continue;
									}
									case 6:
									{
										IDictionaryEnumerator enumerator2;
										if (!enumerator2.MoveNext())
										{
											num4 = 2;
											continue;
										}
										DictionaryEntry dictionaryEntry2 = (DictionaryEntry)enumerator2.Current;
										spr\u24FC spr_u24FC2 = (spr\u24FC)dictionaryEntry2.Value;
										num4 = 4;
										continue;
									}
									}
									IL_0221:
									num4 = 6;
									continue;
									goto IL_0221;
									IL_0255:
									num4 = 3;
								}
								IL_0261:
								goto IL_0493;
							}
							finally
							{
								for (;;)
								{
									IDictionaryEnumerator enumerator2;
									IDisposable disposable2 = enumerator2 as IDisposable;
									num4 = 1;
									for (;;)
									{
										switch (num4)
										{
										case 0:
											disposable2.Dispose();
											num4 = 2;
											continue;
										case 1:
											if (disposable2 != null)
											{
												num4 = 0;
												continue;
											}
											goto IL_02AE;
										case 2:
											goto IL_02AC;
										}
										break;
									}
								}
								IL_02AC:
								IL_02AE:;
							}
							goto IL_02AF;
						case 5:
						{
							num %= 47;
							text += num;
							c2 = ' ';
							IDictionaryEnumerator enumerator2 = base.BarcodeSymbols.GetEnumerator();
							num4 = 4;
							continue;
						}
						case 6:
							if (num6 == 0)
							{
								num4 = 12;
								continue;
							}
							goto IL_0082;
						case 7:
							if (num3 >= num2)
							{
								num4 = 15;
								continue;
							}
							num7 = (num2 - num3) % 20;
							if (true)
							{
							}
							num4 = 10;
							continue;
						case 8:
							goto IL_02AF;
						case 9:
							goto IL_0191;
						case 10:
							if (num7 == 0)
							{
								num4 = 13;
								continue;
							}
							goto IL_00F1;
						case 11:
							goto IL_0191;
						case 12:
							num6 = 15;
							num4 = 2;
							continue;
						case 13:
							num7 = 20;
							num4 = 3;
							continue;
						case 14:
							goto IL_02AF;
						case 15:
						{
							num %= 47;
							array[0] = Convert.ToChar(num);
							char c = ' ';
							IDictionaryEnumerator enumerator = base.BarcodeSymbols.GetEnumerator();
							num4 = 1;
							continue;
						}
						}
						break;
						IL_0082:
						int num8 = (base.BarcodeSymbols[text3[num5]] as spr\u24FC).ᜂ();
						num += num8 * num6;
						num5++;
						num4 = 8;
						continue;
						IL_00F1:
						int num9 = (base.BarcodeSymbols[base.Text[num3]] as spr\u24FC).ᜂ();
						num += num9 * num7;
						num3++;
						num4 = 9;
						continue;
						IL_0191:
						num4 = 7;
						continue;
						IL_02AF:
						num4 = 0;
					}
				}
				IL_0493:
				text3 += c2;
				array[1] = c2;
				base.Text += base.BarcodeSymbols[num];
				return array;
			}
			}
		}
	}
}
