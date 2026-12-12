using System;
using System.Collections;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Barcode
{
	/// <summary>
	/// Represents a Code11 barcode.
	/// </summary>
	/// <remarks> Only the following symbols are allowed in a Code 11 barcode: 0 1 2 3 4 5 6 7 8 9 -</remarks>
	// Token: 0x02000D79 RID: 3449
	public class PdfCode11Barcode : PdfUnidimensionalBarcode
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06006758 RID: 26456 RVA: 0x00538E7C File Offset: 0x00537E7C
		public PdfCode11Barcode()
		{
			this.ᜀ();
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="text">The Barcode Text.</param>
		/// <param name="text">The Barcode Text.</param>
		// Token: 0x06006759 RID: 26457 RVA: 0x00538E98 File Offset: 0x00537E98
		public PdfCode11Barcode(string text)
			: this()
		{
			base.Text = text;
		}

		// Token: 0x0600675A RID: 26458 RVA: 0x00538EB4 File Offset: 0x00537EB4
		protected internal override char[] CalculateCheckDigit()
		{
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					text = base.Text;
					int num = 0;
					int num2 = 1;
					int num3 = 11;
					for (;;)
					{
						int num4;
						int num6;
						switch (num3)
						{
						case 0:
							if (num != 1)
							{
								num3 = 10;
								continue;
							}
							goto IL_01BD;
						case 1:
							num3 = 22;
							continue;
						case 2:
							goto IL_00BA;
						case 3:
							if (num2 == 10)
							{
								num3 = 16;
								continue;
							}
							goto IL_0250;
						case 4:
							if (num2 == 11)
							{
								num3 = 29;
								continue;
							}
							goto IL_0106;
						case 5:
							goto IL_02CB;
						case 6:
							if (num == -1)
							{
								num3 = 24;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_014F;
							default:
							{
								if (false)
								{
								}
								int[] array = new int[text.Length];
								int length = text.Length;
								num4 = length - 1;
								num3 = 31;
								continue;
							}
							}
							break;
						case 7:
							goto IL_00BA;
						case 8:
							goto IL_0250;
						case 9:
							num3 = 0;
							continue;
						case 10:
							num++;
							num3 = 15;
							continue;
						case 11:
							goto IL_022C;
						case 12:
						{
							if (num4 < 0)
							{
								num3 = 18;
								continue;
							}
							int[] array;
							array[num4] = num2;
							num2++;
							num3 = 4;
							continue;
						}
						case 13:
						{
							int num5;
							num5 %= 11;
							text += this.ᜁ(num5).ToString();
							num3 = 32;
							continue;
						}
						case 14:
							goto IL_031F;
						case 15:
							goto IL_022C;
						case 16:
							num3 = 25;
							continue;
						case 17:
							num2 = 1;
							num3 = 8;
							continue;
						case 18:
						{
							int num5 = 0;
							num6 = text.Length - 1;
							num3 = 7;
							continue;
						}
						case 19:
							if (num6 < 0)
							{
								num3 = 13;
								continue;
							}
							num3 = 30;
							continue;
						case 20:
							goto IL_022C;
						case 21:
							goto IL_0106;
						case 22:
							if (text.Length - base.Text.Length <= 2)
							{
								num3 = 9;
								continue;
							}
							goto IL_01BD;
						case 23:
							if (true)
							{
							}
							num2 = 1;
							num3 = 21;
							continue;
						case 24:
							goto IL_024B;
						case 25:
							if (num == 1)
							{
								num3 = 17;
								continue;
							}
							goto IL_0250;
						case 26:
							goto IL_031F;
						case 27:
						{
							int[] array;
							int num5;
							num5 += 10 * array[num6];
							num3 = 26;
							continue;
						}
						case 28:
							if (num == 0)
							{
								num3 = 23;
								continue;
							}
							goto IL_0106;
						case 29:
							goto IL_014F;
						case 30:
						{
							if (text[num6] == '-')
							{
								num3 = 27;
								continue;
							}
							int num7 = int.Parse(text[num6].ToString());
							int[] array;
							int num5;
							num5 += num7 * array[num6];
							num3 = 14;
							continue;
						}
						case 31:
							goto IL_02CB;
						case 32:
							if (text.Length >= 10)
							{
								num3 = 1;
								continue;
							}
							goto IL_01BD;
						}
						break;
						IL_00BA:
						num3 = 19;
						continue;
						IL_0106:
						num3 = 3;
						continue;
						IL_014F:
						num3 = 28;
						continue;
						IL_01BD:
						num = -1;
						num3 = 20;
						continue;
						IL_022C:
						num3 = 6;
						continue;
						IL_0250:
						num4--;
						num3 = 5;
						continue;
						IL_02CB:
						num3 = 12;
						continue;
						IL_031F:
						num6--;
						num3 = 2;
					}
				}
				IL_024B:
				return text.ToCharArray(base.Text.Length, text.Length - base.Text.Length);
			}
			}
		}

		// Token: 0x0600675B RID: 26459 RVA: 0x005392A0 File Offset: 0x005382A0
		private void ᜀ()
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
			base.StartSymbol = '*';
			base.StopSymbol = '*';
			base.ValidatorExpression = PdfNamedAction.b("펌풎춐\ueb92ꆔꚖ뒘잚\ue59cꪞ\ue0a0ﾢ\udda4钦馨蚪\uf1ac\ud7ae芰課\ue9b4쾶许论\ue1bc銾鷀\ue9c2駄\ue9c6闈\uefca里\ue0ce跐\uf8d2觔\uf2d6蓘\uf0da隆", num);
			base.BarcodeSymbols['0'] = new spr\u24FC('0', 0, new byte[] { 1, 1, 1, 1, 2 });
			base.BarcodeSymbols['1'] = new spr\u24FC('1', 1, new byte[] { 2, 1, 1, 1, 2 });
			base.BarcodeSymbols['2'] = new spr\u24FC('2', 2, new byte[] { 1, 2, 1, 1, 2 });
			base.BarcodeSymbols['3'] = new spr\u24FC('3', 3, new byte[] { 2, 2, 1, 1, 1 });
			base.BarcodeSymbols['4'] = new spr\u24FC('4', 4, new byte[] { 1, 1, 2, 1, 2 });
			base.BarcodeSymbols['5'] = new spr\u24FC('5', 5, new byte[] { 2, 1, 2, 1, 1 });
			base.BarcodeSymbols['6'] = new spr\u24FC('6', 6, new byte[] { 1, 2, 2, 1, 1 });
			base.BarcodeSymbols['7'] = new spr\u24FC('7', 7, new byte[] { 1, 1, 1, 2, 2 });
			base.BarcodeSymbols['8'] = new spr\u24FC('8', 8, new byte[] { 2, 1, 1, 2, 1 });
			base.BarcodeSymbols['9'] = new spr\u24FC('9', 9, new byte[] { 2, 1, 1, 1, 1 });
			base.BarcodeSymbols['-'] = new spr\u24FC('-', 10, new byte[] { 1, 1, 2, 1, 1 });
			base.BarcodeSymbols['*'] = new spr\u24FC('*', 0, new byte[] { 1, 1, 2, 2, 1 });
		}

		// Token: 0x0600675C RID: 26460 RVA: 0x00539510 File Offset: 0x00538510
		private char ᜁ(int A_0)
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
							goto IL_00CB;
						case 1:
							goto IL_00BD;
						case 2:
							num = 0;
							continue;
						case 4:
						{
							spr\u24FC spr_u24FC;
							if (spr_u24FC.ᜂ() == A_0)
							{
								num = 6;
								continue;
							}
							break;
						}
						case 5:
						{
							if (!enumerator.MoveNext())
							{
								num = 2;
								continue;
							}
							DictionaryEntry dictionaryEntry = (DictionaryEntry)enumerator.Current;
							spr\u24FC spr_u24FC = (spr\u24FC)dictionaryEntry.Value;
							num = 4;
							continue;
						}
						case 6:
						{
							spr\u24FC spr_u24FC;
							c = spr_u24FC.ᜀ();
							num = 1;
							continue;
						}
						}
						IL_0058:
						num = 5;
						continue;
						goto IL_0058;
					}
					IL_00BD:
					return c;
					IL_00CB:
					return '\0';
				}
				finally
				{
					for (;;)
					{
						IL_0101:
						IDisposable disposable = enumerator as IDisposable;
						int num = 2;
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
								switch (num)
								{
								case 0:
									goto IL_0139;
								case 1:
									disposable.Dispose();
									goto IL_0128;
								case 2:
									if (disposable != null)
									{
										num = 1;
										continue;
									}
									goto IL_013B;
								}
								goto IL_0101;
							}
							IL_0128:
							if (true)
							{
							}
							num = 0;
						}
					}
					IL_0139:
					IL_013B:;
				}
				return c;
			}
			}
		}

		// Token: 0x0600675D RID: 26461 RVA: 0x0053966C File Offset: 0x0053866C
		private spr\u24FC ᜀ(int A_0)
		{
			switch (0)
			{
			default:
			{
				IDictionaryEnumerator enumerator = base.BarcodeSymbols.GetEnumerator();
				spr\u24FC spr_u24FC;
				try
				{
					int num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00E5;
						case 1:
						{
							spr\u24FC spr_u24FC2;
							spr_u24FC = spr_u24FC2;
							num = 6;
							continue;
						}
						case 2:
							goto IL_00D9;
						case 4:
						{
							spr\u24FC spr_u24FC2;
							if (spr_u24FC2.ᜂ() == A_0)
							{
								num = 1;
								continue;
							}
							break;
						}
						case 5:
						{
							if (!enumerator.MoveNext())
							{
								num = 2;
								continue;
							}
							DictionaryEntry dictionaryEntry = (DictionaryEntry)enumerator.Current;
							spr\u24FC spr_u24FC2 = (spr\u24FC)dictionaryEntry.Value;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00D9;
							default:
								if (false)
								{
								}
								num = 4;
								continue;
							}
							break;
						}
						case 6:
							goto IL_00D7;
						}
						IL_0058:
						num = 5;
						continue;
						goto IL_0058;
						IL_00D9:
						num = 0;
					}
					IL_00D7:
					return spr_u24FC;
					IL_00E5:
					goto IL_001C;
				}
				finally
				{
					for (;;)
					{
						if (true)
						{
						}
						IDisposable disposable = enumerator as IDisposable;
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								disposable.Dispose();
								num = 2;
								continue;
							case 1:
								if (disposable != null)
								{
									num = 0;
									continue;
								}
								goto IL_0139;
							case 2:
								goto IL_0137;
							}
							break;
						}
					}
					IL_0137:
					IL_0139:;
				}
				return spr_u24FC;
				IL_001C:
				return null;
			}
			}
		}
	}
}
