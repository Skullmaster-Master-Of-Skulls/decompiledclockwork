using System;
using System.Collections;
using System.Text.RegularExpressions;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Barcode
{
	/// <summary>
	/// Represents a Code128A barcode.
	/// </summary>
	/// <remarks> Only the following symbols are allowed in a Code 128 A barcode: NUL (\x00) SOH (\x01) STX (\x02) ETX (\x03) EOT (\x04) ENQ (\x05) ACK (\x06) BEL (\x07) BS (\x08) HT (\x09) LF (\x0A) VT (\x0B) FF (\x0C) CR (\x0D) SO (\x0E) SI (\x0F) DLE (\x10) DC1 (\x11) DC2 (\x12) DC3 (\x13) DC4 (\x14) NAK (\x15) SYN (\x16) ETB (\x17) CAN (\x18) EM (\x19) SUB (\x1A) ESC (\x1B) FS (\x1C) GS (\x1D) RS (\x1E) US (\x1F) SPACE !  # $ % ' * + , - . 0 1 2 3 4 5 6 7 8 9 : ; ? @ A B C D E F G H I J K L M N O P Q R S T U V W X Y Z [ \ ]^ _ FNC1 (\xF0) FNC2 (\xF1) FNC3 (\xF2) FNC4  </remarks>
	// Token: 0x02000D77 RID: 3447
	public class PdfCode128ABarcode : PdfUnidimensionalBarcode
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x0600674D RID: 26445 RVA: 0x00536CD0 File Offset: 0x00535CD0
		public PdfCode128ABarcode()
		{
			this.Initialize();
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="text">The Barcode Text.</param>
		// Token: 0x0600674E RID: 26446 RVA: 0x00536CEC File Offset: 0x00535CEC
		public PdfCode128ABarcode(string text)
			: this()
		{
			base.Text = text;
		}

		// Token: 0x0600674F RID: 26447 RVA: 0x00536D08 File Offset: 0x00535D08
		protected internal override char[] CalculateCheckDigit()
		{
			int num = 12;
			switch (0)
			{
			default:
			{
				int num2 = 2;
				int num3;
				for (;;)
				{
					int num4;
					int num5;
					string text;
					string text2;
					switch (num2)
					{
					case 0:
						goto IL_00C4;
					case 1:
						if (!base.ExtendedText.Equals(string.Empty))
						{
							num2 = 7;
							continue;
						}
						num2 = 10;
						continue;
					case 3:
					{
						spr\u24FC spr_u24FC;
						if (spr_u24FC == null)
						{
							num2 = 9;
							continue;
						}
						num3 += spr_u24FC.ᜂ() * (num4 + 1);
						num4++;
						num5++;
						num2 = 5;
						continue;
					}
					case 4:
						goto IL_0099;
					case 5:
						goto IL_0099;
					case 6:
						text = base.ExtendedText;
						goto IL_0121;
					case 7:
						num2 = 6;
						continue;
					case 8:
						goto IL_0074;
					case 9:
						goto IL_01AC;
					case 10:
						text = base.Text;
						goto IL_0121;
					case 11:
					{
						if (num5 >= text2.Length)
						{
							num2 = 0;
							continue;
						}
						char c = text2[num5];
						spr\u24FC spr_u24FC = base.BarcodeSymbols[c] as spr\u24FC;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00C4;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					}
					}
					if (!base.EnableCheckDigit)
					{
						num2 = 8;
						continue;
					}
					num3 = 0;
					num2 = 1;
					continue;
					IL_0099:
					if (true)
					{
					}
					num2 = 11;
					continue;
					IL_0121:
					string text3 = text;
					num4 = 0;
					text2 = text3;
					num5 = 0;
					num2 = 4;
				}
				IL_0074:
				return null;
				IL_00C4:
				num3 += 103;
				num3 %= 103;
				return new char[] { this.ᜀ(num3) };
				IL_01AC:
				throw new PdfBarcodeException(PdfNamedAction.b("즉\ue48b\uef8d\ue28f\uf391\uf793\ue295ﶗ\ue899\uef9b뺝쾟쒡蒣\ue4a5즧\ud8a9쾫솭풯ힱ钳\ue2b5\uddb7승좻麽ꎿꏁ\uaac3\ue6c5ꛇꗉ룋\ueecd닏럑\uf4d3ꗕ귗\uaad9곛뇝鋟雡臣若죧裩闫컭蓯髱鷳藵\ud8f7飹鷻賽揿洁怃挅⠇礉簋欍猏笑爓缕笗笙栛眝伟䰡ਣ", num));
			}
			}
		}

		// Token: 0x06006750 RID: 26448 RVA: 0x00536EE4 File Offset: 0x00535EE4
		protected internal override bool Validate(string data)
		{
			for (;;)
			{
				Regex regex = new Regex(base.ValidatorExpression, RegexOptions.Compiled);
				MatchCollection matchCollection = regex.Matches(data);
				if (matchCollection.Count != data.Length)
				{
					return false;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0039;
				}
			}
			IL_0039:
			if (true)
			{
			}
			if (false)
			{
			}
			return true;
		}

		// Token: 0x06006751 RID: 26449 RVA: 0x00536F48 File Offset: 0x00535F48
		protected void Initialize()
		{
			int num = 17;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			base.StartSymbol = 'ù';
			base.StopSymbol = 'ÿ';
			base.ValidatorExpression = PdfNamedAction.b("풎醐銒鞔钖鶘麚鮜颞ꦠꪢ꾤겦ꖨꚪꎬꂮꆰꊲꞴ꒶궸꺺ꮼ\ua8be\ud9c0\udac2\udfc4\udcc6허훊폌탎\uf1d0\uf2d2\uf7d4\uf4d6\ufdd8ﻚﯜ\uf8de짠쫢쿤쳦엨웪쏬샮쇰싲쟴쓶췸컺쯼죾㤀㨂㼄㰆㔈㘊㌌『儐划圔吖崘帚嬜堞椠樢漤氦攨昪挬怮愰戲朴搶洸渺欼栾᥀ᩂὄ᱆ᕈᙊፌ၎ꅐꉒꝔꑖ굘\u065a", num);
			base.BarcodeSymbols['\0'] = new spr\u24FC('\0', 64, new byte[] { 1, 1, 1, 4, 2, 2 });
			base.BarcodeSymbols['\u0001'] = new spr\u24FC('\u0001', 65, new byte[] { 1, 2, 1, 1, 2, 4 });
			base.BarcodeSymbols['\u0002'] = new spr\u24FC('\u0002', 66, new byte[] { 1, 2, 1, 4, 2, 1 });
			base.BarcodeSymbols['\u0003'] = new spr\u24FC('\u0003', 67, new byte[] { 1, 4, 1, 1, 2, 2 });
			base.BarcodeSymbols['\u0004'] = new spr\u24FC('\u0004', 68, new byte[] { 1, 4, 1, 2, 2, 1 });
			base.BarcodeSymbols['\u0005'] = new spr\u24FC('\u0005', 69, new byte[] { 1, 1, 2, 2, 1, 4 });
			base.BarcodeSymbols['\u0006'] = new spr\u24FC('\u0006', 70, new byte[] { 1, 1, 2, 4, 1, 2 });
			base.BarcodeSymbols['\a'] = new spr\u24FC('\a', 71, new byte[] { 1, 2, 2, 1, 1, 4 });
			base.BarcodeSymbols['\b'] = new spr\u24FC('\b', 72, new byte[] { 1, 2, 2, 4, 1, 1 });
			base.BarcodeSymbols['\t'] = new spr\u24FC('\t', 73, new byte[] { 1, 4, 2, 1, 1, 2 });
			base.BarcodeSymbols['\n'] = new spr\u24FC('\n', 74, new byte[] { 1, 4, 2, 2, 1, 1 });
			base.BarcodeSymbols['\v'] = new spr\u24FC('\v', 75, new byte[] { 2, 4, 1, 2, 1, 1 });
			base.BarcodeSymbols['\f'] = new spr\u24FC('\f', 76, new byte[] { 2, 2, 1, 1, 1, 4 });
			base.BarcodeSymbols['\r'] = new spr\u24FC('\r', 77, new byte[] { 4, 1, 3, 1, 1, 1 });
			base.BarcodeSymbols['\u000e'] = new spr\u24FC('\u000e', 78, new byte[] { 2, 4, 1, 1, 1, 2 });
			base.BarcodeSymbols['\u000f'] = new spr\u24FC('\u000f', 79, new byte[] { 1, 3, 4, 1, 1, 1 });
			base.BarcodeSymbols['\u0010'] = new spr\u24FC('\u0010', 80, new byte[] { 1, 1, 1, 2, 4, 2 });
			base.BarcodeSymbols['\u0011'] = new spr\u24FC('\u0011', 81, new byte[] { 1, 2, 1, 1, 4, 2 });
			base.BarcodeSymbols['\u0012'] = new spr\u24FC('\u0012', 82, new byte[] { 1, 2, 1, 2, 4, 1 });
			base.BarcodeSymbols['\u0013'] = new spr\u24FC('\u0013', 83, new byte[] { 1, 1, 4, 2, 1, 2 });
			base.BarcodeSymbols['\u0014'] = new spr\u24FC('\u0014', 84, new byte[] { 1, 2, 4, 1, 1, 2 });
			base.BarcodeSymbols['\u0015'] = new spr\u24FC('\u0015', 85, new byte[] { 1, 2, 4, 2, 1, 1 });
			base.BarcodeSymbols['\u0016'] = new spr\u24FC('\u0016', 86, new byte[] { 4, 1, 1, 2, 1, 2 });
			base.BarcodeSymbols['\u0017'] = new spr\u24FC('\u0017', 87, new byte[] { 4, 2, 1, 1, 1, 2 });
			base.BarcodeSymbols['\u0018'] = new spr\u24FC('\u0018', 88, new byte[] { 4, 2, 1, 2, 1, 1 });
			base.BarcodeSymbols['\u0019'] = new spr\u24FC('\u0019', 89, new byte[] { 2, 1, 2, 1, 4, 1 });
			base.BarcodeSymbols['\u001a'] = new spr\u24FC('\u001a', 90, new byte[] { 2, 1, 4, 1, 2, 1 });
			base.BarcodeSymbols['\u001b'] = new spr\u24FC('\u001b', 91, new byte[] { 4, 1, 2, 1, 2, 1 });
			base.BarcodeSymbols['\u001c'] = new spr\u24FC('\u001c', 92, new byte[] { 1, 1, 1, 1, 4, 3 });
			base.BarcodeSymbols['\u001d'] = new spr\u24FC('\u001d', 93, new byte[] { 1, 1, 1, 3, 4, 1 });
			base.BarcodeSymbols['\u001e'] = new spr\u24FC('\u001e', 94, new byte[] { 1, 3, 1, 1, 4, 1 });
			base.BarcodeSymbols['\u001f'] = new spr\u24FC('\u001f', 95, new byte[] { 1, 1, 4, 1, 1, 3 });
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
			base.BarcodeSymbols['ð'] = new spr\u24FC('ð', 102, new byte[] { 4, 1, 1, 1, 3, 1 });
			base.BarcodeSymbols['ñ'] = new spr\u24FC('ñ', 97, new byte[] { 4, 1, 1, 1, 1, 3 });
			base.BarcodeSymbols['ò'] = new spr\u24FC('ò', 96, new byte[] { 1, 1, 4, 3, 1, 1 });
			base.BarcodeSymbols['ó'] = new spr\u24FC('ó', 101, new byte[] { 3, 1, 1, 1, 4, 1 });
			base.BarcodeSymbols['ô'] = new spr\u24FC('ô', 98, new byte[] { 4, 1, 1, 3, 1, 1 });
			base.BarcodeSymbols['ü'] = new spr\u24FC('ü', 99, new byte[] { 1, 1, 3, 1, 4, 1 });
			base.BarcodeSymbols['û'] = new spr\u24FC('û', 100, new byte[] { 1, 1, 4, 1, 3, 1 });
			base.BarcodeSymbols['ù'] = new spr\u24FC('ù', 103, new byte[] { 2, 1, 1, 4, 1, 2 });
			base.BarcodeSymbols['ÿ'] = new spr\u24FC('ÿ', -1, new byte[] { 2, 3, 3, 1, 1, 1, 2 });
		}

		// Token: 0x06006752 RID: 26450 RVA: 0x005381DC File Offset: 0x005371DC
		private char ᜀ(int A_0)
		{
			char c;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return c;
			}
			if (false)
			{
			}
			switch (0)
			{
			default:
			{
				IDictionaryEnumerator enumerator = base.BarcodeSymbols.GetEnumerator();
				try
				{
					int num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							spr\u24FC spr_u24FC;
							if (spr_u24FC.ᜂ() == A_0)
							{
								num = 1;
								continue;
							}
							break;
						}
						case 1:
						{
							spr\u24FC spr_u24FC;
							c = spr_u24FC.ᜀ();
							num = 6;
							continue;
						}
						case 2:
						{
							if (!enumerator.MoveNext())
							{
								num = 4;
								continue;
							}
							DictionaryEntry dictionaryEntry = (DictionaryEntry)enumerator.Current;
							spr\u24FC spr_u24FC = (spr\u24FC)dictionaryEntry.Value;
							num = 0;
							continue;
						}
						case 4:
							num = 5;
							continue;
						case 5:
							goto IL_00E7;
						case 6:
							goto IL_00D9;
						}
						IL_0074:
						num = 2;
						continue;
						goto IL_0074;
					}
					IL_00D9:
					break;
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
									num = 2;
									continue;
								}
								goto IL_013B;
							case 1:
								goto IL_0139;
							case 2:
								if (true)
								{
								}
								disposable.Dispose();
								num = 1;
								continue;
							}
							break;
						}
					}
					IL_0139:
					IL_013B:;
				}
				break;
			}
			}
			return c;
		}
	}
}
