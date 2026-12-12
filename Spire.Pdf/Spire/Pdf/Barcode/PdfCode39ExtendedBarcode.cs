using System;
using System.Collections;
using System.Text;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Barcode
{
	/// <summary>
	/// Represents a Code39 Extended barcode.
	/// Code 39 Extended is designed to encode 128 full ASCII characters.
	/// </summary>
	/// <remarks> All 128 ASCII characters can be encoded in an extended Code 39 barcode</remarks>
	// Token: 0x02000D7A RID: 3450
	public class PdfCode39ExtendedBarcode : PdfCode39Barcode
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x0600675E RID: 26462 RVA: 0x005397C4 File Offset: 0x005387C4
		public PdfCode39ExtendedBarcode()
		{
			this.ᜁ();
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="text">The Barcode text.</param>
		// Token: 0x0600675F RID: 26463 RVA: 0x005397E0 File Offset: 0x005387E0
		public PdfCode39ExtendedBarcode(string text)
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

		// Token: 0x06006760 RID: 26464 RVA: 0x00539860 File Offset: 0x00538860
		protected internal override char[] CalculateCheckDigit()
		{
			switch (0)
			{
			default:
			{
				int num = 8;
				int num3;
				for (;;)
				{
					int num2;
					string text;
					string text2;
					switch (num)
					{
					case 0:
						goto IL_00D1;
					case 1:
						num = 5;
						continue;
					case 2:
						goto IL_00AE;
					case 3:
						goto IL_00AE;
					case 4:
					{
						if (num2 >= text.Length)
						{
							num = 0;
							continue;
						}
						char c = text[num2];
						spr\u24FC spr_u24FC = base.BarcodeSymbols[c] as spr\u24FC;
						num3 += spr_u24FC.ᜂ();
						num2++;
						num = 2;
						continue;
					}
					case 5:
						text2 = base.ExtendedText;
						goto IL_0150;
					case 6:
						if (!base.ExtendedText.Equals(string.Empty))
						{
							num = 1;
							continue;
						}
						num = 9;
						continue;
					case 7:
						goto IL_0059;
					case 9:
						text2 = base.Text;
						goto IL_0150;
					}
					if (!base.EnableCheckDigit)
					{
						num = 7;
						continue;
					}
					num3 = 0;
					this.ᜀ();
					if (true)
					{
					}
					num = 6;
					continue;
					IL_00AE:
					num = 4;
					continue;
					IL_0150:
					string text3 = text2;
					text = text3;
					num2 = 0;
					num = 3;
				}
				IL_0059:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0168:
					num3 %= base.BarcodeSymbols.Count - 1;
					return new char[] { this.ᜀ(num3) };
				default:
					if (false)
					{
					}
					return null;
				}
				IL_00D1:
				goto IL_0168;
			}
			}
		}

		// Token: 0x06006761 RID: 26465 RVA: 0x005399FC File Offset: 0x005389FC
		private void ᜁ()
		{
			int num = 9;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			base.ᜂ();
			base.ValidatorExpression = PdfNamedAction.b("\ud986튈힊\uf58c뾎ꆐ뺒즔\uef96꺘\udd9a삜뒞薠", num);
			this.ᜀ = new Hashtable();
			this.ᜀ['\0'] = new char[] { '%', 'U' };
			this.ᜀ['\u0001'] = new char[] { '$', 'A' };
			this.ᜀ['\u0002'] = new char[] { '$', 'B' };
			this.ᜀ['\u0003'] = new char[] { '$', 'C' };
			this.ᜀ['\u0004'] = new char[] { '$', 'D' };
			this.ᜀ['\u0005'] = new char[] { '$', 'E' };
			this.ᜀ['\u0006'] = new char[] { '$', 'F' };
			this.ᜀ['\a'] = new char[] { '$', 'G' };
			this.ᜀ['\b'] = new char[] { '$', 'H' };
			this.ᜀ['\t'] = new char[] { '$', 'I' };
			this.ᜀ['\n'] = new char[] { '$', 'J' };
			this.ᜀ['\v'] = new char[] { '$', 'K' };
			this.ᜀ['\f'] = new char[] { '$', 'L' };
			this.ᜀ['\r'] = new char[] { '$', 'M' };
			this.ᜀ['\u000e'] = new char[] { '$', 'N' };
			this.ᜀ['\u000f'] = new char[] { '$', 'O' };
			this.ᜀ['\u0010'] = new char[] { '$', 'P' };
			this.ᜀ['\u0011'] = new char[] { '$', 'Q' };
			this.ᜀ['\u0012'] = new char[] { '$', 'R' };
			this.ᜀ['\u0013'] = new char[] { '$', 'S' };
			this.ᜀ['\u0014'] = new char[] { '$', 'T' };
			this.ᜀ['\u0015'] = new char[] { '$', 'U' };
			this.ᜀ['\u0016'] = new char[] { '$', 'V' };
			this.ᜀ['\u0017'] = new char[] { '$', 'W' };
			this.ᜀ['\u0018'] = new char[] { '$', 'X' };
			this.ᜀ['\u0019'] = new char[] { '$', 'Y' };
			this.ᜀ['\u001a'] = new char[] { '$', 'Z' };
			this.ᜀ['\u001b'] = new char[] { '%', 'A' };
			this.ᜀ['\u001c'] = new char[] { '%', 'B' };
			this.ᜀ['\u001d'] = new char[] { '%', 'C' };
			this.ᜀ['\u001e'] = new char[] { '%', 'D' };
			this.ᜀ['\u001f'] = new char[] { '%', 'E' };
			this.ᜀ[' '] = new char[] { ' ' };
			this.ᜀ['!'] = new char[] { '/', 'A' };
			this.ᜀ['"'] = new char[] { '/', 'B' };
			this.ᜀ['#'] = new char[] { '/', 'C' };
			this.ᜀ['$'] = new char[] { '/', 'D' };
			this.ᜀ['%'] = new char[] { '/', 'E' };
			this.ᜀ['&'] = new char[] { '/', 'F' };
			this.ᜀ['\''] = new char[] { '/', 'G' };
			this.ᜀ['('] = new char[] { '/', 'H' };
			this.ᜀ[')'] = new char[] { '/', 'I' };
			this.ᜀ['*'] = new char[] { '/', 'J' };
			this.ᜀ['+'] = new char[] { '/', 'K' };
			this.ᜀ[','] = new char[] { '/', 'L' };
			this.ᜀ['-'] = new char[] { '/', 'M' };
			this.ᜀ['.'] = new char[] { '/', 'N' };
			this.ᜀ['/'] = new char[] { '/', 'O' };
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
			this.ᜀ[':'] = new char[] { '/', 'Z' };
			this.ᜀ[';'] = new char[] { '%', 'F' };
			this.ᜀ['<'] = new char[] { '%', 'G' };
			this.ᜀ['='] = new char[] { '%', 'H' };
			this.ᜀ['>'] = new char[] { '%', 'I' };
			this.ᜀ['?'] = new char[] { '%', 'J' };
			this.ᜀ['@'] = new char[] { '%', 'V' };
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
			this.ᜀ['['] = new char[] { '%', 'K' };
			this.ᜀ['\\'] = new char[] { '%', 'L' };
			this.ᜀ[']'] = new char[] { '%', 'M' };
			this.ᜀ['^'] = new char[] { '%', 'N' };
			this.ᜀ['_'] = new char[] { '%', 'O' };
			this.ᜀ['`'] = new char[] { '%', 'W' };
			this.ᜀ['a'] = new char[] { '+', 'A' };
			this.ᜀ['b'] = new char[] { '+', 'B' };
			this.ᜀ['c'] = new char[] { '+', 'C' };
			this.ᜀ['d'] = new char[] { '+', 'D' };
			this.ᜀ['e'] = new char[] { '+', 'E' };
			this.ᜀ['f'] = new char[] { '+', 'F' };
			this.ᜀ['g'] = new char[] { '+', 'G' };
			this.ᜀ['h'] = new char[] { '+', 'H' };
			this.ᜀ['i'] = new char[] { '+', 'I' };
			this.ᜀ['j'] = new char[] { '+', 'J' };
			this.ᜀ['k'] = new char[] { '+', 'K' };
			this.ᜀ['l'] = new char[] { '+', 'L' };
			this.ᜀ['m'] = new char[] { '+', 'M' };
			this.ᜀ['n'] = new char[] { '+', 'N' };
			this.ᜀ['o'] = new char[] { '+', 'O' };
			this.ᜀ['p'] = new char[] { '+', 'P' };
			this.ᜀ['q'] = new char[] { '+', 'Q' };
			this.ᜀ['r'] = new char[] { '+', 'R' };
			this.ᜀ['s'] = new char[] { '+', 'S' };
			this.ᜀ['t'] = new char[] { '+', 'T' };
			this.ᜀ['u'] = new char[] { '+', 'U' };
			this.ᜀ['v'] = new char[] { '+', 'V' };
			this.ᜀ['w'] = new char[] { '+', 'W' };
			this.ᜀ['x'] = new char[] { '+', 'X' };
			this.ᜀ['y'] = new char[] { '+', 'Y' };
			this.ᜀ['z'] = new char[] { '+', 'Z' };
			this.ᜀ['{'] = new char[] { '%', 'P' };
			this.ᜀ['|'] = new char[] { '%', 'Q' };
			this.ᜀ['}'] = new char[] { '%', 'R' };
			this.ᜀ['~'] = new char[] { '%', 'S' };
			this.ᜀ['\u007f'] = new char[] { '%', 'T' };
		}

		// Token: 0x06006762 RID: 26466 RVA: 0x0053AC7C File Offset: 0x00539C7C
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
						{
							spr\u24FC spr_u24FC;
							if (spr_u24FC.ᜂ() == A_0)
							{
								num = 4;
								continue;
							}
							break;
						}
						case 1:
							goto IL_00CB;
						case 2:
							num = 1;
							continue;
						case 3:
						{
							if (!enumerator.MoveNext())
							{
								num = 2;
								continue;
							}
							DictionaryEntry dictionaryEntry = (DictionaryEntry)enumerator.Current;
							spr\u24FC spr_u24FC = (spr\u24FC)dictionaryEntry.Value;
							num = 0;
							continue;
						}
						case 4:
						{
							spr\u24FC spr_u24FC;
							c = spr_u24FC.ᜀ();
							num = 5;
							continue;
						}
						case 5:
							goto IL_00BD;
						}
						IL_0058:
						num = 3;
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
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									continue;
								default:
									if (false)
									{
									}
									disposable.Dispose();
									if (true)
									{
									}
									num = 2;
									continue;
								}
								break;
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
			}
			}
		}

		// Token: 0x06006763 RID: 26467 RVA: 0x0053ADD8 File Offset: 0x00539DD8
		private void ᜀ()
		{
			switch (0)
			{
			default:
			{
				string text2;
				for (;;)
				{
					string text = base.Text;
					text2 = "";
					string text3 = text;
					int num = 0;
					int num2 = 6;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00EF;
						case 1:
						{
							int num3;
							char[] array;
							if (num3 >= array.Length)
							{
								num2 = 3;
								continue;
							}
							char c = array[num3];
							text2 += c.ToString();
							num3++;
							num2 = 2;
							continue;
						}
						case 2:
							goto IL_0070;
						case 3:
							num++;
							num2 = 4;
							continue;
						case 4:
							goto IL_00C4;
						case 5:
							goto IL_0070;
						case 6:
							goto IL_00C4;
						case 7:
						{
							if (num >= text3.Length)
							{
								if (true)
								{
								}
								num2 = 0;
								continue;
							}
							char c2 = text3[num];
							char[] array2 = (char[])this.ᜀ[c2];
							char[] array = array2;
							int num3 = 0;
							num2 = 5;
							continue;
						}
						}
						break;
						IL_0070:
						num2 = 1;
						continue;
						IL_00C4:
						num2 = 7;
					}
				}
				IL_00EF:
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
				base.ExtendedText = text2;
				return;
			}
			}
		}

		// Token: 0x04004F15 RID: 20245
		private int \u25D8\u0099\u008C\u00A2;

		// Token: 0x04004F16 RID: 20246
		private long[] \u2593\u0081\u009D\u0087;

		// Token: 0x04004F17 RID: 20247
		private float \u25D9\u00A3ª\u00AC;

		// Token: 0x04004F18 RID: 20248
		private float \u2460\u0085\u008E\u0099;

		// Token: 0x04004F19 RID: 20249
		private long \u2593\u00A4\u0088\u00A0;

		// Token: 0x04004F1A RID: 20250
		private Hashtable ᜀ;
	}
}
