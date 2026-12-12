using System;
using System.Collections;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Barcode
{
	/// <summary>
	/// Represents a Code39 barcode.
	/// </summary>
	/// <remarks> Only the following symbols are allowed in a Code 39 barcode:Only the following symbols are allowed in a Code 39 barcode: 1 2 3 4 5 6 7 8 9 0 A B C D E F G H I J K L M N O P Q R S T U V W X Y Z - . $ / + % SPACE
	/// All alphabetic characters are uppercase. If lowercase characters are required, then a Code 39 Extended barcode must be used.
	/// </remarks>
	// Token: 0x02000D78 RID: 3448
	public class PdfCode39Barcode : PdfUnidimensionalBarcode
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06006753 RID: 26451 RVA: 0x00538338 File Offset: 0x00537338
		public PdfCode39Barcode()
		{
			this.ᜂ();
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="text">The Barcode text.</param>
		// Token: 0x06006754 RID: 26452 RVA: 0x00538354 File Offset: 0x00537354
		public PdfCode39Barcode(string text)
			: this()
		{
			base.Text = text;
		}

		// Token: 0x06006755 RID: 26453 RVA: 0x00538370 File Offset: 0x00537370
		internal void ᜂ()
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
			base.ValidatorExpression = PdfNamedAction.b("펌풎춐\ueb92ꆔꚖ뒘잚\ue59cꪞ\ue0a0ﾢ\udda4钦馨蚪\uf1ac\ud7ae芰課\ue9b4쾶许论\ue1bc銾鷀\uedc2駄\ue3c6闈\ue4ca里\ue4ce跐\uf6d2觔\uf7d6蓘\uf0da隆", num);
			base.BarcodeSymbols['0'] = new spr\u24FC('0', 0, new byte[] { 1, 1, 1, 3, 3, 1, 3, 1, 1 });
			base.BarcodeSymbols['1'] = new spr\u24FC('1', 1, new byte[] { 3, 1, 1, 3, 1, 1, 1, 1, 3 });
			base.BarcodeSymbols['2'] = new spr\u24FC('2', 2, new byte[] { 1, 1, 3, 3, 1, 1, 1, 1, 3 });
			base.BarcodeSymbols['3'] = new spr\u24FC('3', 3, new byte[] { 3, 1, 3, 3, 1, 1, 1, 1, 1 });
			base.BarcodeSymbols['4'] = new spr\u24FC('4', 4, new byte[] { 1, 1, 1, 3, 3, 1, 1, 1, 3 });
			base.BarcodeSymbols['5'] = new spr\u24FC('5', 5, new byte[] { 3, 1, 1, 3, 3, 1, 1, 1, 1 });
			base.BarcodeSymbols['6'] = new spr\u24FC('6', 6, new byte[] { 1, 1, 3, 3, 3, 1, 1, 1, 1 });
			base.BarcodeSymbols['7'] = new spr\u24FC('7', 7, new byte[] { 1, 1, 1, 3, 1, 1, 3, 1, 3 });
			base.BarcodeSymbols['8'] = new spr\u24FC('8', 8, new byte[] { 3, 1, 1, 3, 1, 1, 3, 1, 1 });
			base.BarcodeSymbols['9'] = new spr\u24FC('9', 9, new byte[] { 1, 1, 3, 3, 1, 1, 3, 1, 1 });
			base.BarcodeSymbols['A'] = new spr\u24FC('A', 10, new byte[] { 3, 1, 1, 1, 1, 3, 1, 1, 3 });
			base.BarcodeSymbols['B'] = new spr\u24FC('B', 11, new byte[] { 1, 1, 3, 1, 1, 3, 1, 1, 3 });
			base.BarcodeSymbols['C'] = new spr\u24FC('C', 12, new byte[] { 3, 1, 3, 1, 1, 3, 1, 1, 1 });
			base.BarcodeSymbols['D'] = new spr\u24FC('D', 13, new byte[] { 1, 1, 1, 1, 3, 3, 1, 1, 3 });
			base.BarcodeSymbols['E'] = new spr\u24FC('E', 14, new byte[] { 3, 1, 1, 1, 3, 3, 1, 1, 1 });
			base.BarcodeSymbols['F'] = new spr\u24FC('F', 15, new byte[] { 1, 1, 3, 1, 3, 3, 1, 1, 1 });
			base.BarcodeSymbols['G'] = new spr\u24FC('G', 16, new byte[] { 1, 1, 1, 1, 1, 3, 3, 1, 3 });
			base.BarcodeSymbols['H'] = new spr\u24FC('H', 17, new byte[] { 3, 1, 1, 1, 1, 3, 3, 1, 1 });
			base.BarcodeSymbols['I'] = new spr\u24FC('I', 18, new byte[] { 1, 1, 3, 1, 1, 3, 3, 1, 1 });
			base.BarcodeSymbols['J'] = new spr\u24FC('J', 19, new byte[] { 1, 1, 1, 1, 3, 3, 3, 1, 1 });
			base.BarcodeSymbols['K'] = new spr\u24FC('K', 20, new byte[] { 3, 1, 1, 1, 1, 1, 1, 3, 3 });
			base.BarcodeSymbols['L'] = new spr\u24FC('L', 21, new byte[] { 1, 1, 3, 1, 1, 1, 1, 3, 3 });
			base.BarcodeSymbols['M'] = new spr\u24FC('M', 22, new byte[] { 3, 1, 3, 1, 1, 1, 1, 3, 1 });
			base.BarcodeSymbols['N'] = new spr\u24FC('N', 23, new byte[] { 1, 1, 1, 1, 3, 1, 1, 3, 3 });
			base.BarcodeSymbols['O'] = new spr\u24FC('O', 24, new byte[] { 3, 1, 1, 1, 3, 1, 1, 3, 1 });
			base.BarcodeSymbols['P'] = new spr\u24FC('P', 25, new byte[] { 1, 1, 3, 1, 3, 1, 1, 3, 1 });
			base.BarcodeSymbols['Q'] = new spr\u24FC('Q', 26, new byte[] { 1, 1, 1, 1, 1, 1, 3, 3, 3 });
			base.BarcodeSymbols['R'] = new spr\u24FC('R', 27, new byte[] { 3, 1, 1, 1, 1, 1, 3, 3, 1 });
			base.BarcodeSymbols['S'] = new spr\u24FC('S', 28, new byte[] { 1, 1, 3, 1, 1, 1, 3, 3, 1 });
			base.BarcodeSymbols['T'] = new spr\u24FC('T', 29, new byte[] { 1, 1, 1, 1, 3, 1, 3, 3, 1 });
			base.BarcodeSymbols['U'] = new spr\u24FC('U', 30, new byte[] { 3, 3, 1, 1, 1, 1, 1, 1, 3 });
			base.BarcodeSymbols['V'] = new spr\u24FC('V', 31, new byte[] { 1, 3, 3, 1, 1, 1, 1, 1, 3 });
			base.BarcodeSymbols['W'] = new spr\u24FC('W', 32, new byte[] { 3, 3, 3, 1, 1, 1, 1, 1, 1 });
			base.BarcodeSymbols['X'] = new spr\u24FC('X', 33, new byte[] { 1, 3, 1, 1, 3, 1, 1, 1, 3 });
			base.BarcodeSymbols['Y'] = new spr\u24FC('Y', 34, new byte[] { 3, 3, 1, 1, 3, 1, 1, 1, 1 });
			base.BarcodeSymbols['Z'] = new spr\u24FC('Z', 35, new byte[] { 1, 3, 3, 1, 3, 1, 1, 1, 1 });
			base.BarcodeSymbols['-'] = new spr\u24FC('-', 36, new byte[] { 1, 3, 1, 1, 1, 1, 3, 1, 3 });
			base.BarcodeSymbols['.'] = new spr\u24FC('.', 37, new byte[] { 3, 3, 1, 1, 1, 1, 3, 1, 1 });
			base.BarcodeSymbols[' '] = new spr\u24FC(' ', 38, new byte[] { 1, 3, 3, 1, 1, 1, 3, 1, 1 });
			base.BarcodeSymbols['$'] = new spr\u24FC('$', 39, new byte[] { 1, 3, 1, 3, 1, 3, 1, 1, 1 });
			base.BarcodeSymbols['/'] = new spr\u24FC('/', 40, new byte[] { 1, 3, 1, 3, 1, 1, 1, 3, 1 });
			base.BarcodeSymbols['+'] = new spr\u24FC('+', 41, new byte[] { 1, 3, 1, 1, 1, 3, 1, 3, 1 });
			base.BarcodeSymbols['%'] = new spr\u24FC('%', 42, new byte[] { 1, 1, 1, 3, 1, 3, 1, 3, 1 });
			base.BarcodeSymbols['*'] = new spr\u24FC('*', 0, new byte[] { 1, 3, 1, 1, 3, 1, 3, 1, 1 });
		}

		// Token: 0x06006756 RID: 26454 RVA: 0x00538B8C File Offset: 0x00537B8C
		protected internal override char[] CalculateCheckDigit()
		{
			switch (0)
			{
			default:
			{
				int num = 9;
				int num3;
				for (;;)
				{
					int num2;
					string text;
					string text2;
					switch (num)
					{
					case 0:
						goto IL_00D5;
					case 1:
						goto IL_0059;
					case 2:
						goto IL_015D;
					case 3:
						if (true)
						{
						}
						if (!base.ExtendedText.Equals(string.Empty))
						{
							num = 4;
							continue;
						}
						num = 8;
						continue;
					case 4:
						num = 7;
						continue;
					case 5:
						goto IL_00B2;
					case 6:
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
						num = 5;
						continue;
					}
					case 7:
						text2 = base.ExtendedText;
						goto IL_014A;
					case 8:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_015D;
						default:
							if (false)
							{
							}
							text2 = base.Text;
							goto IL_014A;
						}
						break;
					}
					if (!base.EnableCheckDigit)
					{
						num = 1;
						continue;
					}
					num3 = 0;
					num = 3;
					continue;
					IL_00B2:
					num = 6;
					continue;
					IL_015D:
					goto IL_00B2;
					IL_014A:
					string text3 = text2;
					text = text3;
					num2 = 0;
					num = 2;
				}
				IL_0059:
				return null;
				IL_00D5:
				num3 %= base.BarcodeSymbols.Count - 1;
				return new char[] { this.ᜀ(num3) };
			}
			}
		}

		// Token: 0x06006757 RID: 26455 RVA: 0x00538D20 File Offset: 0x00537D20
		private char ᜀ(int A_0)
		{
			for (;;)
			{
				switch (0)
				{
				default:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					goto Block_0;
				}
			}
			Block_0:
			if (false)
			{
			}
			IDictionaryEnumerator enumerator = base.BarcodeSymbols.GetEnumerator();
			char c;
			try
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00D9;
					case 2:
						num = 6;
						continue;
					case 3:
					{
						spr\u24FC spr_u24FC;
						if (spr_u24FC.ᜂ() == A_0)
						{
							num = 4;
							continue;
						}
						break;
					}
					case 4:
					{
						spr\u24FC spr_u24FC;
						c = spr_u24FC.ᜀ();
						num = 0;
						continue;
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
						num = 3;
						continue;
					}
					case 6:
						goto IL_00E7;
					}
					IL_0074:
					num = 5;
					continue;
					goto IL_0074;
				}
				IL_00D9:
				return c;
				IL_00E7:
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
							disposable.Dispose();
							num = 2;
							continue;
						case 2:
							goto IL_0131;
						}
						break;
					}
				}
				IL_0131:
				if (true)
				{
				}
				IL_013B:;
			}
			return c;
		}
	}
}
