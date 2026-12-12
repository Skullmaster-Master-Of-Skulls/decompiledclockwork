using System;
using System.Collections;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Barcode
{
	/// <summary>
	/// Represents a Code128B Barcode.
	/// </summary>
	/// <remarks> Only the following symbols are allowed in a Code 128 B barcode:SPACE ! " # $ % ' ( ) * + , - . / 0 12 3 4 5 6 7 8 9 : ; ? @ A B C D E F G H I J K L M N O P Q R S T U V W X Y Z [ \ ]^ _ ` a b c d e f g h i j k l m n o p q r s t u v w x y z { | } ~ DEL (\x7F) FNC1 (\xF0) FNC2 (\xF1) FNC3 (\xF2) FNC4 (\xF3) SHIFT (\xF4). </remarks>
	// Token: 0x02000D83 RID: 3459
	public class PdfCode128BBarcode : PdfUnidimensionalBarcode
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x0600678E RID: 26510 RVA: 0x00540D24 File Offset: 0x0053FD24
		public PdfCode128BBarcode()
		{
			this.ᜀ();
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="text">The Barcode text.</param>
		// Token: 0x0600678F RID: 26511 RVA: 0x00540D40 File Offset: 0x0053FD40
		public PdfCode128BBarcode(string text)
			: this()
		{
			base.Text = text;
		}

		// Token: 0x06006790 RID: 26512 RVA: 0x00540D5C File Offset: 0x0053FD5C
		protected internal override char[] CalculateCheckDigit()
		{
			int num = 1;
			switch (0)
			{
			default:
			{
				int num2 = 6;
				int num3;
				for (;;)
				{
					string text;
					int num4;
					int num5;
					string text2;
					switch (num2)
					{
					case 0:
						text = base.ExtendedText;
						goto IL_0146;
					case 1:
					{
						spr\u24FC spr_u24FC;
						if (spr_u24FC == null)
						{
							num2 = 4;
							continue;
						}
						num3 += spr_u24FC.ᜂ() * (num4 + 1);
						num4++;
						num5++;
						num2 = 5;
						continue;
					}
					case 2:
						text = base.Text;
						goto IL_0146;
					case 3:
					{
						if (num5 >= text2.Length)
						{
							num2 = 9;
							continue;
						}
						char c = text2[num5];
						spr\u24FC spr_u24FC = base.BarcodeSymbols[c] as spr\u24FC;
						num2 = 1;
						continue;
					}
					case 4:
						goto IL_01B5;
					case 5:
						goto IL_0095;
					case 7:
						goto IL_006D;
					case 8:
						num2 = 0;
						continue;
					case 9:
						goto IL_00C3;
					case 10:
						if (!base.ExtendedText.Equals(string.Empty))
						{
							num2 = 8;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_015B;
						default:
							if (false)
							{
							}
							num2 = 2;
							continue;
						}
						break;
					case 11:
						goto IL_015B;
					}
					if (!base.EnableCheckDigit)
					{
						num2 = 7;
						continue;
					}
					num3 = 0;
					num2 = 10;
					continue;
					IL_0095:
					if (true)
					{
					}
					num2 = 3;
					continue;
					IL_015B:
					goto IL_0095;
					IL_0146:
					string text3 = text;
					num4 = 0;
					text2 = text3;
					num5 = 0;
					num2 = 11;
				}
				IL_006D:
				return null;
				IL_00C3:
				num3 += 104;
				num3 %= 103;
				return new char[] { this.ᜀ(num3) };
				IL_01B5:
				throw new PdfBarcodeException(PdfNamedAction.b("㱾\ue980\ue282\uf784\ue686\uea88ﾊ\ue88cﶎ\ue290뎒杖\uf196릘\ud99aﲜ\ued9e슠첢솤슦覨ﾪ좬\ud7ae얰鎲횴횶ힸ鮺펼킾뗀\ue3c2Ꞔꋆ\ue9c8룊료뿎ꇐ볒\ua7d4ꏖ볘뿚\ufddc뷞飠쏢釤迦胨飪췬跮郰臲雴飶鷸黺\uddfc賾焀昂昄渆漈戊渌渎攐稒稔礖㜘", num));
			}
			}
		}

		// Token: 0x06006791 RID: 26513 RVA: 0x00540F40 File Offset: 0x0053FF40
		private void ᜀ()
		{
			int num = 6;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			base.StartSymbol = 'ý';
			base.StopSymbol = 'ÿ';
			base.ValidatorExpression = PdfNamedAction.b("\uda83\udd85풇\uf289벋뺍붏캑\uec93ꆕ\ude97잙", num);
			base.BarcodeSymbols[' '] = new spr\u24FC(' ', 0, new byte[] { 2, 1, 2, 2, 2, 2 });
			base.BarcodeSymbols['!'] = new spr\u24FC('!', 1, new byte[] { 2, 2, 2, 1, 2, 2 });
			base.BarcodeSymbols['"'] = new spr\u24FC('"', 2, new byte[] { 2, 2, 2, 2, 2, 1 });
			base.BarcodeSymbols['#'] = new spr\u24FC('#', 3, new byte[] { 1, 2, 1, 2, 2, 3 });
			base.BarcodeSymbols['$'] = new spr\u24FC('$', 4, new byte[] { 1, 2, 1, 3, 2, 2 });
			base.BarcodeSymbols['%'] = new spr\u24FC('%', 5, new byte[] { 1, 3, 1, 2, 2, 2 });
			base.BarcodeSymbols['&'] = new spr\u24FC('&', 6, new byte[] { 1, 2, 2, 2, 1, 3 });
			base.BarcodeSymbols['\''] = new spr\u24FC('\'', 7, new byte[] { 1, 2, 2, 3, 1, 2 });
			base.BarcodeSymbols['('] = new spr\u24FC('(', 8, new byte[] { 1, 3, 2, 2, 1, 2 });
			base.BarcodeSymbols[')'] = new spr\u24FC(')', 9, new byte[] { 2, 2, 1, 2, 1, 3 });
			base.BarcodeSymbols['*'] = new spr\u24FC('*', 10, new byte[] { 2, 2, 1, 3, 1, 2 });
			base.BarcodeSymbols['+'] = new spr\u24FC('+', 11, new byte[] { 2, 3, 1, 2, 1, 2 });
			base.BarcodeSymbols[','] = new spr\u24FC(',', 12, new byte[] { 1, 1, 2, 2, 3, 2 });
			base.BarcodeSymbols['-'] = new spr\u24FC('-', 13, new byte[] { 1, 2, 2, 1, 3, 2 });
			base.BarcodeSymbols['.'] = new spr\u24FC('.', 14, new byte[] { 1, 2, 2, 2, 3, 1 });
			base.BarcodeSymbols['/'] = new spr\u24FC('/', 15, new byte[] { 1, 1, 3, 2, 2, 2 });
			base.BarcodeSymbols['0'] = new spr\u24FC('0', 16, new byte[] { 1, 2, 3, 1, 2, 2 });
			base.BarcodeSymbols['1'] = new spr\u24FC('1', 17, new byte[] { 1, 2, 3, 2, 2, 1 });
			base.BarcodeSymbols['2'] = new spr\u24FC('2', 18, new byte[] { 2, 2, 3, 2, 1, 1 });
			base.BarcodeSymbols['3'] = new spr\u24FC('3', 19, new byte[] { 2, 2, 1, 1, 3, 2 });
			base.BarcodeSymbols['4'] = new spr\u24FC('4', 20, new byte[] { 2, 2, 1, 2, 3, 1 });
			base.BarcodeSymbols['5'] = new spr\u24FC('5', 21, new byte[] { 2, 1, 3, 2, 1, 2 });
			base.BarcodeSymbols['6'] = new spr\u24FC('6', 22, new byte[] { 2, 2, 3, 1, 1, 2 });
			base.BarcodeSymbols['7'] = new spr\u24FC('7', 23, new byte[] { 3, 1, 2, 1, 3, 1 });
			base.BarcodeSymbols['8'] = new spr\u24FC('8', 24, new byte[] { 3, 1, 1, 2, 2, 2 });
			base.BarcodeSymbols['9'] = new spr\u24FC('9', 25, new byte[] { 3, 2, 1, 1, 2, 2 });
			base.BarcodeSymbols[':'] = new spr\u24FC(':', 26, new byte[] { 3, 2, 1, 2, 2, 1 });
			base.BarcodeSymbols[';'] = new spr\u24FC(';', 27, new byte[] { 3, 1, 2, 2, 1, 2 });
			base.BarcodeSymbols['<'] = new spr\u24FC('<', 28, new byte[] { 3, 2, 2, 1, 1, 2 });
			base.BarcodeSymbols['='] = new spr\u24FC('=', 29, new byte[] { 3, 2, 2, 2, 1, 1 });
			base.BarcodeSymbols['>'] = new spr\u24FC('>', 30, new byte[] { 2, 1, 2, 1, 2, 3 });
			base.BarcodeSymbols['?'] = new spr\u24FC('?', 31, new byte[] { 2, 1, 2, 3, 2, 1 });
			base.BarcodeSymbols['@'] = new spr\u24FC('@', 32, new byte[] { 2, 3, 2, 1, 2, 1 });
			base.BarcodeSymbols['A'] = new spr\u24FC('A', 33, new byte[] { 1, 1, 1, 3, 2, 3 });
			base.BarcodeSymbols['B'] = new spr\u24FC('B', 34, new byte[] { 1, 3, 1, 1, 2, 3 });
			base.BarcodeSymbols['C'] = new spr\u24FC('C', 35, new byte[] { 1, 3, 1, 3, 2, 1 });
			base.BarcodeSymbols['D'] = new spr\u24FC('D', 36, new byte[] { 1, 1, 2, 3, 1, 3 });
			base.BarcodeSymbols['E'] = new spr\u24FC('E', 37, new byte[] { 1, 3, 2, 1, 1, 3 });
			base.BarcodeSymbols['F'] = new spr\u24FC('F', 38, new byte[] { 1, 3, 2, 3, 1, 1 });
			base.BarcodeSymbols['G'] = new spr\u24FC('G', 39, new byte[] { 2, 1, 1, 3, 1, 3 });
			base.BarcodeSymbols['H'] = new spr\u24FC('H', 40, new byte[] { 2, 3, 1, 1, 1, 3 });
			base.BarcodeSymbols['I'] = new spr\u24FC('I', 41, new byte[] { 2, 3, 1, 3, 1, 1 });
			base.BarcodeSymbols['J'] = new spr\u24FC('J', 42, new byte[] { 1, 1, 2, 1, 3, 3 });
			base.BarcodeSymbols['K'] = new spr\u24FC('K', 43, new byte[] { 1, 1, 2, 3, 3, 1 });
			base.BarcodeSymbols['L'] = new spr\u24FC('L', 44, new byte[] { 1, 3, 2, 1, 3, 1 });
			base.BarcodeSymbols['M'] = new spr\u24FC('M', 45, new byte[] { 1, 1, 3, 1, 2, 3 });
			base.BarcodeSymbols['N'] = new spr\u24FC('N', 46, new byte[] { 1, 1, 3, 3, 2, 1 });
			base.BarcodeSymbols['O'] = new spr\u24FC('O', 47, new byte[] { 1, 3, 3, 1, 2, 1 });
			base.BarcodeSymbols['P'] = new spr\u24FC('P', 48, new byte[] { 3, 1, 3, 1, 2, 1 });
			base.BarcodeSymbols['Q'] = new spr\u24FC('Q', 49, new byte[] { 2, 1, 1, 3, 3, 1 });
			base.BarcodeSymbols['R'] = new spr\u24FC('R', 50, new byte[] { 2, 3, 1, 1, 3, 1 });
			base.BarcodeSymbols['S'] = new spr\u24FC('S', 51, new byte[] { 2, 1, 3, 1, 1, 3 });
			base.BarcodeSymbols['T'] = new spr\u24FC('T', 52, new byte[] { 2, 1, 3, 3, 1, 1 });
			base.BarcodeSymbols['U'] = new spr\u24FC('U', 53, new byte[] { 2, 1, 3, 1, 3, 1 });
			base.BarcodeSymbols['V'] = new spr\u24FC('V', 54, new byte[] { 3, 1, 1, 1, 2, 3 });
			base.BarcodeSymbols['W'] = new spr\u24FC('W', 55, new byte[] { 3, 1, 1, 3, 2, 1 });
			base.BarcodeSymbols['X'] = new spr\u24FC('X', 56, new byte[] { 3, 3, 1, 1, 2, 1 });
			base.BarcodeSymbols['Y'] = new spr\u24FC('Y', 57, new byte[] { 3, 1, 2, 1, 1, 3 });
			base.BarcodeSymbols['Z'] = new spr\u24FC('Z', 58, new byte[] { 3, 1, 2, 3, 1, 1 });
			base.BarcodeSymbols['['] = new spr\u24FC('[', 59, new byte[] { 3, 3, 2, 1, 1, 1 });
			base.BarcodeSymbols['\\'] = new spr\u24FC('\\', 60, new byte[] { 3, 1, 4, 1, 1, 1 });
			base.BarcodeSymbols[']'] = new spr\u24FC(']', 61, new byte[] { 2, 2, 1, 4, 1, 1 });
			base.BarcodeSymbols['^'] = new spr\u24FC('^', 62, new byte[] { 4, 3, 1, 1, 1, 1 });
			base.BarcodeSymbols['_'] = new spr\u24FC('_', 63, new byte[] { 1, 1, 1, 2, 2, 4 });
			base.BarcodeSymbols['`'] = new spr\u24FC('`', 64, new byte[] { 1, 1, 1, 4, 2, 2 });
			base.BarcodeSymbols['a'] = new spr\u24FC('a', 65, new byte[] { 1, 2, 1, 1, 2, 4 });
			base.BarcodeSymbols['b'] = new spr\u24FC('b', 66, new byte[] { 1, 2, 1, 4, 2, 1 });
			base.BarcodeSymbols['c'] = new spr\u24FC('c', 67, new byte[] { 1, 4, 1, 1, 2, 2 });
			base.BarcodeSymbols['d'] = new spr\u24FC('d', 68, new byte[] { 1, 4, 1, 2, 2, 1 });
			base.BarcodeSymbols['e'] = new spr\u24FC('e', 69, new byte[] { 1, 1, 2, 2, 1, 4 });
			base.BarcodeSymbols['f'] = new spr\u24FC('f', 70, new byte[] { 1, 1, 2, 4, 1, 2 });
			base.BarcodeSymbols['g'] = new spr\u24FC('g', 71, new byte[] { 1, 2, 2, 1, 1, 4 });
			base.BarcodeSymbols['h'] = new spr\u24FC('h', 72, new byte[] { 1, 2, 2, 4, 1, 1 });
			base.BarcodeSymbols['i'] = new spr\u24FC('i', 73, new byte[] { 1, 4, 2, 1, 1, 2 });
			base.BarcodeSymbols['j'] = new spr\u24FC('j', 74, new byte[] { 1, 4, 2, 2, 1, 1 });
			base.BarcodeSymbols['k'] = new spr\u24FC('k', 75, new byte[] { 2, 4, 1, 2, 1, 1 });
			base.BarcodeSymbols['l'] = new spr\u24FC('l', 76, new byte[] { 2, 2, 1, 1, 1, 4 });
			base.BarcodeSymbols['m'] = new spr\u24FC('m', 77, new byte[] { 4, 1, 3, 1, 1, 1 });
			base.BarcodeSymbols['n'] = new spr\u24FC('n', 78, new byte[] { 2, 4, 1, 1, 1, 2 });
			base.BarcodeSymbols['o'] = new spr\u24FC('o', 79, new byte[] { 1, 3, 4, 1, 1, 1 });
			base.BarcodeSymbols['p'] = new spr\u24FC('p', 80, new byte[] { 1, 1, 1, 2, 4, 2 });
			base.BarcodeSymbols['q'] = new spr\u24FC('q', 81, new byte[] { 1, 2, 1, 1, 4, 2 });
			base.BarcodeSymbols['r'] = new spr\u24FC('r', 82, new byte[] { 1, 2, 1, 2, 4, 1 });
			base.BarcodeSymbols['s'] = new spr\u24FC('s', 83, new byte[] { 1, 1, 4, 2, 1, 2 });
			base.BarcodeSymbols['t'] = new spr\u24FC('t', 84, new byte[] { 1, 2, 4, 1, 1, 2 });
			base.BarcodeSymbols['u'] = new spr\u24FC('u', 85, new byte[] { 1, 2, 4, 2, 1, 1 });
			base.BarcodeSymbols['v'] = new spr\u24FC('v', 86, new byte[] { 4, 1, 1, 2, 1, 2 });
			base.BarcodeSymbols['w'] = new spr\u24FC('w', 87, new byte[] { 4, 2, 1, 1, 1, 2 });
			base.BarcodeSymbols['x'] = new spr\u24FC('x', 88, new byte[] { 4, 2, 1, 2, 1, 1 });
			base.BarcodeSymbols['y'] = new spr\u24FC('y', 89, new byte[] { 2, 1, 2, 1, 4, 1 });
			base.BarcodeSymbols['z'] = new spr\u24FC('z', 90, new byte[] { 2, 1, 4, 1, 2, 1 });
			base.BarcodeSymbols['{'] = new spr\u24FC('{', 91, new byte[] { 4, 1, 2, 1, 2, 1 });
			base.BarcodeSymbols['|'] = new spr\u24FC('|', 92, new byte[] { 1, 1, 1, 1, 4, 3 });
			base.BarcodeSymbols['}'] = new spr\u24FC('}', 93, new byte[] { 1, 1, 1, 3, 4, 1 });
			base.BarcodeSymbols['~'] = new spr\u24FC('~', 94, new byte[] { 1, 3, 1, 1, 4, 1 });
			base.BarcodeSymbols['\u007f'] = new spr\u24FC('\u007f', 95, new byte[] { 1, 1, 4, 1, 1, 3 });
			base.BarcodeSymbols['ð'] = new spr\u24FC('ð', 102, new byte[] { 4, 1, 1, 1, 3, 1 });
			base.BarcodeSymbols['ñ'] = new spr\u24FC('ñ', 97, new byte[] { 4, 1, 1, 1, 1, 3 });
			base.BarcodeSymbols['ò'] = new spr\u24FC('ò', 96, new byte[] { 1, 1, 4, 3, 1, 1 });
			base.BarcodeSymbols['ó'] = new spr\u24FC('ó', 100, new byte[] { 1, 1, 4, 1, 3, 1 });
			base.BarcodeSymbols['ô'] = new spr\u24FC('ô', 98, new byte[] { 4, 1, 1, 3, 1, 1 });
			base.BarcodeSymbols['ü'] = new spr\u24FC('ü', 99, new byte[] { 1, 1, 3, 1, 4, 1 });
			base.BarcodeSymbols['ú'] = new spr\u24FC('ú', 101, new byte[] { 3, 1, 1, 1, 4, 1 });
			base.BarcodeSymbols['ý'] = new spr\u24FC('ý', 104, new byte[] { 2, 1, 1, 2, 1, 4 });
			base.BarcodeSymbols['ÿ'] = new spr\u24FC('ÿ', -1, new byte[] { 2, 3, 3, 1, 1, 1, 2 });
		}

		// Token: 0x06006792 RID: 26514 RVA: 0x005421E8 File Offset: 0x005411E8
		private char ᜀ(int A_0)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0034;
			}
			if (false)
			{
			}
			switch (0)
			{
			default:
			{
				IL_0034:
				IDictionaryEnumerator enumerator = base.BarcodeSymbols.GetEnumerator();
				char c;
				try
				{
					int num = 4;
					for (;;)
					{
						switch (num)
						{
						case 0:
							num = 5;
							continue;
						case 1:
							goto IL_00D9;
						case 2:
						{
							spr\u24FC spr_u24FC;
							c = spr_u24FC.ᜀ();
							num = 1;
							continue;
						}
						case 3:
						{
							if (!enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							DictionaryEntry dictionaryEntry = (DictionaryEntry)enumerator.Current;
							spr\u24FC spr_u24FC = (spr\u24FC)dictionaryEntry.Value;
							num = 6;
							continue;
						}
						case 5:
							goto IL_00E7;
						case 6:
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
						IL_0074:
						num = 3;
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
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_0131;
							case 1:
								disposable.Dispose();
								num = 0;
								continue;
							case 2:
								if (disposable != null)
								{
									num = 1;
									continue;
								}
								goto IL_013B;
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
	}
}
