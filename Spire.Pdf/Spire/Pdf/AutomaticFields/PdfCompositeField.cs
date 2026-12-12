using System;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.AutomaticFields
{
	/// <summary>
	/// Represents class which can concatenate multiple automatic fields into single string.
	/// </summary>
	// Token: 0x02000EB9 RID: 3769
	public class PdfCompositeField : PdfMultipleValueField
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>  
		// Token: 0x06006E46 RID: 28230 RVA: 0x00596220 File Offset: 0x00595220
		public PdfCompositeField()
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">A object that specifies the font attributes (the family name, the size, and the style of the font) to use. </param>
		// Token: 0x06006E47 RID: 28231 RVA: 0x00596240 File Offset: 0x00595240
		public PdfCompositeField(PdfFontBase font)
			: base(font)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		/// <param name="brush">The brush.</param>
		// Token: 0x06006E48 RID: 28232 RVA: 0x00596260 File Offset: 0x00595260
		public PdfCompositeField(PdfFontBase font, PdfBrush brush)
			: base(font, brush)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">A  object that specifies the font attributes (the family name, the size, and the style of the font) to use. </param>
		/// <param name="text">The wide-character string to be drawn.</param>
		// Token: 0x06006E49 RID: 28233 RVA: 0x00596280 File Offset: 0x00595280
		public PdfCompositeField(PdfFontBase font, string text)
			: base(font)
		{
			this.Text = text;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">A  object that specifies the font attributes (the family name, the size, and the style of the font) to use. </param>
		/// <param name="text">The wide-character string to be drawn.</param>
		/// <param name="brush">A  object that is used to fill the string. </param> 
		// Token: 0x06006E4A RID: 28234 RVA: 0x005962A8 File Offset: 0x005952A8
		public PdfCompositeField(PdfFontBase font, PdfBrush brush, string text)
			: base(font, brush)
		{
			this.Text = text;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="text">The wide-character string to be drawn.</param>
		/// <param name="list">The list of  objects.</param>
		// Token: 0x06006E4B RID: 28235 RVA: 0x005962D0 File Offset: 0x005952D0
		public PdfCompositeField(string text, params PdfAutomaticField[] list)
		{
			this.ᜀ = list;
			this.Text = text;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">A  object that specifies the font attributes (the family name, the size, and the style of the font) to use.</param>
		/// <param name="text">The wide-character string to be drawn.</param>
		/// <param name="list">The list of  objects.</param>
		// Token: 0x06006E4C RID: 28236 RVA: 0x005962FC File Offset: 0x005952FC
		public PdfCompositeField(PdfFontBase font, string text, params PdfAutomaticField[] list)
			: base(font)
		{
			this.Text = text;
			this.ᜀ = list;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">A  object that specifies the font attributes (the family name, the size, and the style of the font) to use.</param>
		/// <param name="brush">A  object that is used to fill the string. </param>
		/// <param name="text">The wide-character string to be drawn.</param>
		/// <param name="list">The list of  objects.</param>
		// Token: 0x06006E4D RID: 28237 RVA: 0x0059632C File Offset: 0x0059532C
		public PdfCompositeField(PdfFontBase font, PdfBrush brush, string text, params PdfAutomaticField[] list)
			: base(font, brush)
		{
			this.Text = text;
			this.ᜀ = list;
		}

		/// <summary>
		/// Gets or sets the text.
		/// </summary>
		/// <value>The wide-character string to be drawn.</value>
		// Token: 0x17000A19 RID: 2585
		// (get) Token: 0x06006E4E RID: 28238 RVA: 0x0059635C File Offset: 0x0059535C
		// (set) Token: 0x06006E4F RID: 28239 RVA: 0x005963A0 File Offset: 0x005953A0
		public string Text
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
				int num = 5;
				if (value == null)
				{
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						throw new ArgumentNullException(PdfNamedAction.b("힂\ue084ﾆﶈ", num));
					}
				}
				this.ᜁ = value;
			}
		}

		/// <summary>
		/// Gets or sets the automatic fields.
		/// </summary>
		/// <value>The automatic fields.</value>
		// Token: 0x17000A1A RID: 2586
		// (get) Token: 0x06006E50 RID: 28240 RVA: 0x00596404 File Offset: 0x00595404
		// (set) Token: 0x06006E51 RID: 28241 RVA: 0x00596448 File Offset: 0x00595448
		public PdfAutomaticField[] AutomaticFields
		{
			get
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
				return this.ᜀ;
			}
			set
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
				this.ᜀ = value;
			}
		}

		// Token: 0x06006E52 RID: 28242 RVA: 0x0059648C File Offset: 0x0059548C
		protected internal override string GetValue(PdfCanvas graphics)
		{
			string[] array;
			for (;;)
			{
				IL_0000:
				switch (0)
				{
				default:
					for (;;)
					{
						array = null;
						int num = 6;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (true)
								{
								}
								num = 4;
								continue;
							case 1:
								goto IL_009A;
							case 2:
							{
								int num2;
								PdfAutomaticField[] array2;
								if (num2 >= array2.Length)
								{
									num = 1;
									continue;
								}
								PdfAutomaticField pdfAutomaticField = array2[num2];
								int num3;
								array[num3++] = pdfAutomaticField.GetValue(graphics);
								num2++;
								num = 7;
								continue;
							}
							case 3:
							{
								array = new string[this.ᜀ.Length];
								int num3 = 0;
								PdfAutomaticField[] array2 = this.ᜀ;
								int num2 = 0;
								num = 5;
								continue;
							}
							case 4:
								if (this.ᜀ.Length > 0)
								{
									num = 3;
									continue;
								}
								goto IL_0128;
							case 5:
								goto IL_007E;
							case 6:
								if (this.ᜀ == null)
								{
									goto IL_0128;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0000;
								default:
									if (false)
									{
									}
									num = 0;
									continue;
								}
								break;
							case 7:
								goto IL_007E;
							}
							break;
							IL_007E:
							num = 2;
						}
					}
					break;
				}
			}
			IL_009A:
			return string.Format(this.ᜁ, array);
			IL_0128:
			return this.ᜁ;
		}

		// Token: 0x04005BD3 RID: 23507
		private new PdfAutomaticField[] ᜀ;

		// Token: 0x04005BD4 RID: 23508
		private bool[] \u2609\u009F\u00A2\u0083;

		// Token: 0x04005BD5 RID: 23509
		private string \u2593\u0095\u00AD\u00A6;

		// Token: 0x04005BD6 RID: 23510
		private new string ᜁ = string.Empty;
	}
}
