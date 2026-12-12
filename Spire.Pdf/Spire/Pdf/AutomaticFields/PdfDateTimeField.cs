using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.AutomaticFields
{
	/// <summary>
	/// Represents date automated field.
	/// </summary>
	// Token: 0x02000EBD RID: 3773
	public class PdfDateTimeField : PdfStaticField
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06006E64 RID: 28260 RVA: 0x00596BFC File Offset: 0x00595BFC
		public PdfDateTimeField()
		{
			int num = 0;
			this.ᜀ = DateTime.Now;
			this.ᜁ = PdfNamedAction.b("\u1a7d\ue47fꖁꮃꆅ얇잉ꮋꆍ랏\ueb91\ued93\uef95\ue197몙\uf49b\uf69d螟颡莣쮥얧趩隫覭쎯솱", num);
			base..ctor();
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">A  object that specifies the font attributes (the family name, the size, and the style of the font) to use. </param>
		// Token: 0x06006E65 RID: 28261 RVA: 0x00596C38 File Offset: 0x00595C38
		public PdfDateTimeField(PdfFontBase font)
		{
			int num = 9;
			this.ᜀ = DateTime.Now;
			this.ᜁ = PdfNamedAction.b("\ue386\ued88겊ꊌꢎ\udc90\ude92는뢖뺘\ue29a\ue49c\ue69e\ud8a0莢춤쾦躨醪説슮\udcb0钲辴邶쪸좺", num);
			base..ctor(font);
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">A  object that specifies the font attributes (the family name, the size, and the style of the font) to use. </param>
		/// <param name="brush">A  object that is used to fill the string. </param>
		// Token: 0x06006E66 RID: 28262 RVA: 0x00596C74 File Offset: 0x00595C74
		public PdfDateTimeField(PdfFontBase font, PdfBrush brush)
		{
			int num = 19;
			this.ᜀ = DateTime.Now;
			this.ᜁ = PdfNamedAction.b("\uf590\uf792는뢖뺘횚킜뢞躠蒢\udca4\udea6킨튪趬잮\ud9b0钲辴邶풸횺骼薾\ue6c0냂뛄", num);
			base..ctor(font, brush);
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">A  object that specifies the font attributes (the family name, the size, and the style of the font) to use. </param>
		/// <param name="bounds">Specifies the location and size of the field.</param>
		// Token: 0x06006E67 RID: 28263 RVA: 0x00596CB4 File Offset: 0x00595CB4
		public PdfDateTimeField(PdfFontBase font, RectangleF bounds)
		{
			int num = 14;
			this.ᜀ = DateTime.Now;
			this.ᜁ = PdfNamedAction.b("\ue88b\uea8d랏붑뎓\udb95햗붙뎛릝\ud99f\udba1\udda3\udfa5袧슩쒫覭誯閱\ud9b3\udbb5龷肹鮻춽뎿", num);
			base..ctor(font, bounds);
		}

		/// <summary>
		/// Gets or sets the format string.
		/// </summary>
		/// <value>The format string.</value>
		// Token: 0x17000A1C RID: 2588
		// (get) Token: 0x06006E68 RID: 28264 RVA: 0x00596CF4 File Offset: 0x00595CF4
		// (set) Token: 0x06006E69 RID: 28265 RVA: 0x00596D38 File Offset: 0x00595D38
		public string DateFormatString
		{
			get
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
				return this.ᜁ;
			}
			set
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
				this.ᜁ = value;
			}
		}

		// Token: 0x06006E6A RID: 28266 RVA: 0x00596D7C File Offset: 0x00595D7C
		protected internal override string GetValue(PdfCanvas graphics)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return this.ᜀ.ToString(this.ᜁ);
		}

		// Token: 0x04005BDD RID: 23517
		private byte \u2460\u0095\u009A\u0090;

		// Token: 0x04005BDE RID: 23518
		private byte \u25D8\u009B\u0097\u0097;

		// Token: 0x04005BDF RID: 23519
		private DateTime ᜀ;

		// Token: 0x04005BE0 RID: 23520
		private float[] \u25D9\u0089\u0082\u009B;

		// Token: 0x04005BE1 RID: 23521
		private bool \u25D8\u00A6\u00AD\u00AE;

		// Token: 0x04005BE2 RID: 23522
		private int \u25D9\u0080\u0098\u0083;

		// Token: 0x04005BE3 RID: 23523
		private bool[] \u25D9\u008D\u0097\u00AD;

		// Token: 0x04005BE4 RID: 23524
		private string ᜁ;
	}
}
