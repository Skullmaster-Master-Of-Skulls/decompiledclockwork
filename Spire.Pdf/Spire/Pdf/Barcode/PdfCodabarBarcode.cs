using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Barcode
{
	/// <summary>
	///  Represents a Codabar barcode.
	/// </summary>
	///             <remarks> This symbology allows the encoding of strings of up to 16 digits, 10 numeric digits (0 through 9) and 
	/// 6 special non alpha characters ("+", "-", "$", "/", ":", "."). 
	/// </remarks>
	// Token: 0x02000D7B RID: 3451
	public class PdfCodabarBarcode : PdfUnidimensionalBarcode
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06006764 RID: 26468 RVA: 0x0053AF28 File Offset: 0x00539F28
		public PdfCodabarBarcode()
		{
			this.ᜀ();
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="text">The Barcode Text.</param>
		// Token: 0x06006765 RID: 26469 RVA: 0x0053AF44 File Offset: 0x00539F44
		public PdfCodabarBarcode(string text)
			: this()
		{
			base.Text = text;
		}

		// Token: 0x06006766 RID: 26470 RVA: 0x0053AF60 File Offset: 0x00539F60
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
			base.StartSymbol = 'A';
			base.StopSymbol = 'B';
			base.ValidatorExpression = PdfNamedAction.b("펌풎춐\uf792즔몖얘뾚솜ꖞﶠ貢捻覦\uf5a8肪\uf0ac蒮閰", num);
			base.BarcodeSymbols['0'] = new spr\u24FC('0', 0, new byte[] { 1, 1, 1, 1, 1, 2, 2 });
			base.BarcodeSymbols['1'] = new spr\u24FC('1', 0, new byte[] { 1, 1, 1, 1, 2, 2, 1 });
			base.BarcodeSymbols['2'] = new spr\u24FC('2', 0, new byte[] { 1, 1, 1, 2, 1, 1, 2 });
			base.BarcodeSymbols['3'] = new spr\u24FC('3', 0, new byte[] { 2, 2, 1, 1, 1, 1, 1 });
			base.BarcodeSymbols['4'] = new spr\u24FC('4', 0, new byte[] { 1, 1, 2, 1, 1, 2, 1 });
			base.BarcodeSymbols['5'] = new spr\u24FC('5', 0, new byte[] { 2, 1, 1, 1, 1, 2, 1 });
			base.BarcodeSymbols['6'] = new spr\u24FC('6', 0, new byte[] { 1, 2, 1, 1, 1, 1, 2 });
			base.BarcodeSymbols['7'] = new spr\u24FC('7', 0, new byte[] { 1, 2, 1, 1, 2, 1, 1 });
			base.BarcodeSymbols['8'] = new spr\u24FC('8', 0, new byte[] { 1, 2, 2, 1, 1, 1, 1 });
			base.BarcodeSymbols['9'] = new spr\u24FC('9', 0, new byte[] { 2, 1, 1, 2, 1, 1, 1 });
			base.BarcodeSymbols['-'] = new spr\u24FC('-', 0, new byte[] { 1, 1, 1, 2, 2, 1, 1 });
			base.BarcodeSymbols['$'] = new spr\u24FC('$', 0, new byte[] { 1, 1, 2, 2, 1, 1, 1 });
			base.BarcodeSymbols[':'] = new spr\u24FC(':', 0, new byte[] { 2, 1, 1, 1, 2, 1, 2 });
			base.BarcodeSymbols['/'] = new spr\u24FC('/', 0, new byte[] { 2, 1, 2, 1, 1, 1, 2 });
			base.BarcodeSymbols['.'] = new spr\u24FC('.', 0, new byte[] { 2, 1, 2, 1, 2, 1, 1 });
			base.BarcodeSymbols['+'] = new spr\u24FC('+', 0, new byte[] { 1, 1, 2, 1, 2, 1, 2 });
			base.BarcodeSymbols['A'] = new spr\u24FC('A', 0, new byte[] { 1, 1, 2, 2, 1, 2, 1 });
			base.BarcodeSymbols['B'] = new spr\u24FC('B', 0, new byte[] { 1, 1, 1, 2, 1, 2, 2 });
		}
	}
}
