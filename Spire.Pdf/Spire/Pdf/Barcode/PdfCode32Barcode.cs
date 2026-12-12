using System;
using System.Collections;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Barcode
{
	/// <summary>
	/// Represents a Code32 barcode.
	/// </summary>
	/// <remarks> Only the following symbols are allowed in a Code 32 barcode: 1 2 3 4 5 6 7 8 9 0. The barcode length is 9 digits (8 user defined digits + 1 check digit).
	/// Code 32 barcodes are also known as Italian Pharmacode barcodes. 
	/// </remarks>
	// Token: 0x02000D7D RID: 3453
	public class PdfCode32Barcode : PdfCode39Barcode
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x0600676F RID: 26479 RVA: 0x0053D0F0 File Offset: 0x0053C0F0
		public PdfCode32Barcode()
		{
			this.ᜀ();
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="text">The Barcode Text.</param>
		// Token: 0x06006770 RID: 26480 RVA: 0x0053D10C File Offset: 0x0053C10C
		public PdfCode32Barcode(string text)
			: this()
		{
			base.Text = text;
		}

		// Token: 0x06006771 RID: 26481 RVA: 0x0053D128 File Offset: 0x0053C128
		protected internal override char[] CalculateCheckDigit()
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
			int num = (int)(base.Text[0] - '0');
			int num2 = (int)('\u0002' * (base.Text[1] - '0'));
			int num3 = (int)(base.Text[2] - '0');
			int num4 = (int)('\u0002' * (base.Text[3] - '0'));
			int num5 = (int)(base.Text[4] - '0');
			int num6 = (int)('\u0002' * (base.Text[5] - '0'));
			int num7 = (int)(base.Text[6] - '0');
			int num8 = (int)('\u0002' * (base.Text[7] - '0'));
			int num9 = num2 / 10 + num4 / 10 + num6 / 10 + num8 / 10 + num2 % 10 + num4 % 10 + num6 % 10 + num8 % 10;
			int num10 = num + num3 + num5 + num7;
			int num11 = (num9 + num10) % 10;
			return new char[] { (char)(num11 + 48) };
		}

		// Token: 0x06006772 RID: 26482 RVA: 0x0053D248 File Offset: 0x0053C248
		protected string GetBarcodeSymbols()
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00A1:
				num = 5;
				break;
			default:
				if (false)
				{
				}
				goto IL_0048;
			}
			int num2;
			for (;;)
			{
				IL_001E:
				switch (num)
				{
				case 0:
					goto IL_0108;
				case 1:
					goto IL_00BD;
				case 2:
					if (base.EnableCheckDigit)
					{
						num = 0;
						continue;
					}
					goto IL_007F;
				case 3:
					if (this.ᜀ != null)
					{
						if (true)
						{
						}
						num = 4;
						continue;
					}
					goto IL_010A;
				case 4:
					num2 = 0;
					num = 6;
					continue;
				case 5:
					goto IL_007F;
				case 6:
					goto IL_00BD;
				case 7:
					if (num2 >= this.ᜀ.Length)
					{
						num = 8;
						continue;
					}
					num = 2;
					continue;
				case 8:
					goto IL_00DE;
				}
				goto IL_0048;
				IL_007F:
				num2++;
				num = 1;
				continue;
				IL_00BD:
				num = 7;
			}
			IL_00DE:
			goto IL_010A;
			IL_0108:
			string text;
			text += this.ᜀ[num2];
			goto IL_00A1;
			IL_010A:
			return this.GetDataToEncode(base.Text + text);
			IL_0048:
			text = "";
			this.ᜀ = this.CalculateCheckDigit();
			num = 3;
			goto IL_001E;
		}

		// Token: 0x06006773 RID: 26483 RVA: 0x0053D374 File Offset: 0x0053C374
		protected string GetDataToEncode(string originalData)
		{
			int num = 5;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					text = null;
					int num2 = int.Parse(originalData);
					int num3 = 0;
					for (;;)
					{
						int num4;
						IDictionaryEnumerator enumerator;
						switch (num3)
						{
						case 0:
							goto IL_019A;
						case 1:
							goto IL_01BD;
						case 2:
							if (true)
							{
							}
							if (num2 == 0)
							{
								num3 = 1;
								continue;
							}
							goto IL_0172;
						case 3:
							try
							{
								num3 = 3;
								for (;;)
								{
									switch (num3)
									{
									case 1:
										num3 = 4;
										continue;
									case 2:
									{
										spr\u24FC spr_u24FC;
										char c = spr_u24FC.ᜀ();
										text += c;
										num3 = 0;
										continue;
									}
									case 4:
										goto IL_0108;
									case 5:
									{
										spr\u24FC spr_u24FC;
										if (spr_u24FC.ᜂ() == num4)
										{
											num3 = 2;
											continue;
										}
										break;
									}
									case 6:
									{
										if (!enumerator.MoveNext())
										{
											num3 = 1;
											continue;
										}
										DictionaryEntry dictionaryEntry = (DictionaryEntry)enumerator.Current;
										spr\u24FC spr_u24FC = (spr\u24FC)dictionaryEntry.Value;
										num3 = 5;
										continue;
									}
									}
									IL_00BA:
									num3 = 6;
									continue;
									goto IL_00BA;
								}
								IL_0108:
								goto IL_019A;
							}
							finally
							{
								for (;;)
								{
									IDisposable disposable = enumerator as IDisposable;
									num3 = 1;
									for (;;)
									{
										switch (num3)
										{
										case 0:
											goto IL_016F;
										case 1:
											if (disposable != null)
											{
												goto IL_0138;
											}
											goto IL_0171;
										case 2:
											switch ((1 == 1) ? 1 : 0)
											{
											case 0:
											case 2:
												goto IL_0138;
											default:
												if (false)
												{
												}
												disposable.Dispose();
												num3 = 0;
												continue;
											}
											break;
										}
										break;
										IL_0138:
										num3 = 2;
									}
								}
								IL_016F:
								IL_0171:;
							}
							goto IL_0172;
						}
						break;
						IL_0172:
						num4 = num2 % 32;
						num2 /= 32;
						enumerator = base.BarcodeSymbols.GetEnumerator();
						num3 = 3;
						continue;
						IL_019A:
						num3 = 2;
					}
				}
				IL_01BD:
				return PdfNamedAction.b("뎂", num) + text;
			}
			}
		}

		// Token: 0x06006774 RID: 26484 RVA: 0x0053D564 File Offset: 0x0053C564
		protected override string GetTextToEncode()
		{
			int num = 13;
			int num2 = 9;
			string text2;
			for (;;)
			{
				string text;
				switch (num2)
				{
				case 0:
					goto IL_007A;
				case 1:
					num2 = 7;
					continue;
				case 2:
					if (true)
					{
					}
					if (base.ShowCheckDigit)
					{
						num2 = 11;
						continue;
					}
					goto IL_01D1;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007A;
					default:
						goto IL_0100;
					}
					break;
				case 4:
					text = base.Text.Trim(new char[] { '*' });
					goto IL_0179;
				case 5:
					if (!base.ExtendedText.Equals(string.Empty))
					{
						num2 = 1;
						continue;
					}
					num2 = 4;
					continue;
				case 6:
					goto IL_013E;
				case 7:
					text = base.ExtendedText.Trim(new char[] { '*' });
					goto IL_0179;
				case 8:
					base.Text += this.ᜀ[0];
					num2 = 12;
					continue;
				case 10:
					if (!this.Validate(base.Text))
					{
						num2 = 6;
						continue;
					}
					num2 = 5;
					continue;
				case 11:
					num2 = 0;
					continue;
				case 12:
					goto IL_00B8;
				}
				if (base.Text.Length != 8)
				{
					num2 = 3;
					continue;
				}
				num2 = 10;
				continue;
				IL_007A:
				if (base.EnableCheckDigit)
				{
					num2 = 8;
					continue;
				}
				break;
				IL_0179:
				text2 = text;
				text2 = this.GetBarcodeSymbols();
				num2 = 2;
			}
			IL_00B8:
			goto IL_01D1;
			IL_0100:
			if (false)
			{
			}
			throw new PdfBarcodeException(PdfNamedAction.b("즊\uec8cﶎ\uf290ﲒ\uf194\uf296릘쾚\uf89c\ue79e햠莢\ue9a4슦잨첪\ud9ac잮醰잲\uddb4횶춸鮺\udcbc춾꓀\ue3c2ꯄ\ua8c6뷈\uebca곌곎닐뛒ꗔꏖ볘뿚\ufddc뷞飠쏢釤迦胨飪췬跮郰臲雴飶鷸黺\uddfc賾焀昂昄渆漈戊渌渎攐稒稔礖㜘", num));
			IL_013E:
			throw new PdfBarcodeException(PdfNamedAction.b("좊\ue58c\uee8e\ue390\uf292\uf694\ue396ﲘ\ue99a\uee9c뾞캠얢薤\ue5a6좨\ud9aa캬삮햰횲閴\ue3b6\udcb8쎺즼龾ꋀꋂꯄ\ue7c6ꟈ\ua4ca만\uefce돐뛒\uf5d4ꓖ곘ꯚ규냞鏠韢胤菦짨觪铬쿮藰鯲鳴蓶\ud9f8駺鳼跾戀氂愄戆⤈砊紌樎爐稒猔縖稘稚検瘞丠䴢ତ", num));
			IL_01D1:
			base.Text = PdfNamedAction.b("쪊", num) + base.Text;
			return text2;
		}

		// Token: 0x06006775 RID: 26485 RVA: 0x0053D764 File Offset: 0x0053C764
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
			base.StartSymbol = '*';
			base.StopSymbol = '*';
			base.ValidatorExpression = PdfNamedAction.b("튋햍첏\uea91ꂓꞕ떗욙\ue49bꮝ\ue19fﺡ\udca3閥颧螩\uf0ab횭莯讱\ue8b3캵誷誹\ue0bb鎽鲿\ue8c1飃\ue8c5铇\ueec9郋\ue1cd賏六裓\uf3d5藗\uf1d9\uf8db", num);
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
			base.BarcodeSymbols['B'] = new spr\u24FC('B', 10, new byte[] { 1, 1, 3, 1, 1, 3, 1, 1, 3 });
			base.BarcodeSymbols['C'] = new spr\u24FC('C', 11, new byte[] { 3, 1, 3, 1, 1, 3, 1, 1, 1 });
			base.BarcodeSymbols['D'] = new spr\u24FC('D', 12, new byte[] { 1, 1, 1, 1, 3, 3, 1, 1, 3 });
			base.BarcodeSymbols['F'] = new spr\u24FC('F', 13, new byte[] { 1, 1, 3, 1, 3, 3, 1, 1, 1 });
			base.BarcodeSymbols['G'] = new spr\u24FC('G', 14, new byte[] { 1, 1, 1, 1, 1, 3, 3, 1, 3 });
			base.BarcodeSymbols['H'] = new spr\u24FC('H', 15, new byte[] { 3, 1, 1, 1, 1, 3, 3, 1, 1 });
			base.BarcodeSymbols['J'] = new spr\u24FC('J', 16, new byte[] { 1, 1, 1, 1, 3, 3, 3, 1, 1 });
			base.BarcodeSymbols['K'] = new spr\u24FC('K', 17, new byte[] { 3, 1, 1, 1, 1, 1, 1, 3, 3 });
			base.BarcodeSymbols['L'] = new spr\u24FC('L', 18, new byte[] { 1, 1, 3, 1, 1, 1, 1, 3, 3 });
			base.BarcodeSymbols['M'] = new spr\u24FC('M', 19, new byte[] { 3, 1, 3, 1, 1, 1, 1, 3, 1 });
			base.BarcodeSymbols['N'] = new spr\u24FC('N', 20, new byte[] { 1, 1, 1, 1, 3, 1, 1, 3, 3 });
			base.BarcodeSymbols['P'] = new spr\u24FC('P', 21, new byte[] { 1, 1, 3, 1, 3, 1, 1, 3, 1 });
			base.BarcodeSymbols['Q'] = new spr\u24FC('Q', 22, new byte[] { 1, 1, 1, 1, 1, 1, 3, 3, 3 });
			base.BarcodeSymbols['R'] = new spr\u24FC('R', 23, new byte[] { 3, 1, 1, 1, 1, 1, 3, 3, 1 });
			base.BarcodeSymbols['S'] = new spr\u24FC('S', 24, new byte[] { 1, 1, 3, 1, 1, 1, 3, 3, 1 });
			base.BarcodeSymbols['T'] = new spr\u24FC('T', 25, new byte[] { 1, 1, 1, 1, 3, 1, 3, 3, 1 });
			base.BarcodeSymbols['U'] = new spr\u24FC('U', 26, new byte[] { 3, 3, 1, 1, 1, 1, 1, 1, 3 });
			base.BarcodeSymbols['V'] = new spr\u24FC('V', 27, new byte[] { 1, 3, 3, 1, 1, 1, 1, 1, 3 });
			base.BarcodeSymbols['W'] = new spr\u24FC('W', 28, new byte[] { 3, 3, 3, 1, 1, 1, 1, 1, 1 });
			base.BarcodeSymbols['X'] = new spr\u24FC('X', 29, new byte[] { 1, 3, 1, 1, 3, 1, 1, 1, 3 });
			base.BarcodeSymbols['Y'] = new spr\u24FC('Y', 30, new byte[] { 3, 3, 1, 1, 3, 1, 1, 1, 1 });
			base.BarcodeSymbols['Z'] = new spr\u24FC('Z', 31, new byte[] { 1, 3, 3, 1, 3, 1, 1, 1, 1 });
			base.BarcodeSymbols['*'] = new spr\u24FC('*', 0, new byte[] { 1, 3, 1, 1, 3, 1, 3, 1, 1 });
		}

		// Token: 0x04004F1B RID: 20251
		private int \u25D9\u0084\u0091\u0087;

		// Token: 0x04004F1C RID: 20252
		private byte[] \u2609\u00B0\u0092\u0086;

		// Token: 0x04004F1D RID: 20253
		private char[] ᜀ;
	}
}
