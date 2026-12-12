using System;
using System.Collections.Generic;

namespace iTextSharp.text.pdf
{
	/// Each font in the document will have an instance of this class
	///  where the characters used will be represented.
	///
	///  @author  Paulo Soares (psoares@consiste.pt)
	// Token: 0x02000287 RID: 647
	public class FontDetails
	{
		/// Each font used in a document has an instance of this class.
		/// This class stores the characters used in the document and other
		/// specifics unique to the current working document.
		/// @param fontName the font name
		/// @param indirectReference the indirect reference to the font
		/// @param baseFont the <CODE>BaseFont</CODE>
		// Token: 0x06001863 RID: 6243 RVA: 0x0008D444 File Offset: 0x0008C444
		internal FontDetails(PdfName fontName, PdfIndirectReference indirectReference, BaseFont baseFont)
		{
			this.fontName = fontName;
			this.indirectReference = indirectReference;
			this.baseFont = baseFont;
			this.fontType = baseFont.FontType;
			switch (this.fontType)
			{
			case 0:
			case 1:
				this.shortTag = new byte[256];
				return;
			case 2:
				this.cjkTag = new IntHashtable();
				this.cjkFont = (CJKFont)baseFont;
				return;
			case 3:
				this.longTag = new Dictionary<int, int[]>();
				this.ttu = (TrueTypeFontUnicode)baseFont;
				this.symbolic = baseFont.IsFontSpecific();
				return;
			default:
				return;
			}
		}

		/// Gets the indirect reference to this font.
		/// @return the indirect reference to this font
		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06001864 RID: 6244 RVA: 0x0008D4E9 File Offset: 0x0008C4E9
		internal PdfIndirectReference IndirectReference
		{
			get
			{
				return this.indirectReference;
			}
		}

		/// Gets the font name as it appears in the document body.
		/// @return the font name
		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06001865 RID: 6245 RVA: 0x0008D4F1 File Offset: 0x0008C4F1
		internal PdfName FontName
		{
			get
			{
				return this.fontName;
			}
		}

		/// Gets the <CODE>BaseFont</CODE> of this font.
		/// @return the <CODE>BaseFont</CODE> of this font
		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06001866 RID: 6246 RVA: 0x0008D4F9 File Offset: 0x0008C4F9
		internal BaseFont BaseFont
		{
			get
			{
				return this.baseFont;
			}
		}

		/// Converts the text into bytes to be placed in the document.
		/// The conversion is done according to the font and the encoding and the characters
		/// used are stored.
		/// @param text the text to convert
		/// @return the conversion
		// Token: 0x06001867 RID: 6247 RVA: 0x0008D504 File Offset: 0x0008C504
		internal byte[] ConvertToBytes(string text)
		{
			byte[] array = null;
			switch (this.fontType)
			{
			case 0:
			case 1:
			{
				array = this.baseFont.ConvertToBytes(text);
				int num = array.Length;
				for (int i = 0; i < num; i++)
				{
					this.shortTag[(int)(array[i] & byte.MaxValue)] = 1;
				}
				break;
			}
			case 2:
			{
				int length = text.Length;
				for (int j = 0; j < length; j++)
				{
					this.cjkTag[this.cjkFont.GetCidCode((int)text[j])] = 0;
				}
				array = this.baseFont.ConvertToBytes(text);
				break;
			}
			case 3:
			{
				int num2 = text.Length;
				char[] array2 = new char[num2];
				int num3 = 0;
				if (this.symbolic)
				{
					array = PdfEncodings.ConvertToBytes(text, "symboltt");
					num2 = array.Length;
					for (int k = 0; k < num2; k++)
					{
						int[] array3 = this.ttu.GetMetricsTT((int)(array[k] & byte.MaxValue));
						if (array3 != null)
						{
							this.longTag[array3[0]] = new int[]
							{
								array3[0],
								array3[1],
								(int)this.ttu.GetUnicodeDifferences((int)(array[k] & byte.MaxValue))
							};
							array2[num3++] = (char)array3[0];
						}
					}
				}
				else
				{
					for (int l = 0; l < num2; l++)
					{
						int num4;
						if (Utilities.IsSurrogatePair(text, l))
						{
							num4 = Utilities.ConvertToUtf32(text, l);
							l++;
						}
						else
						{
							num4 = (int)text[l];
						}
						int[] array3 = this.ttu.GetMetricsTT(num4);
						if (array3 != null)
						{
							int num5 = array3[0];
							int num6 = num5;
							if (!this.longTag.ContainsKey(num6))
							{
								this.longTag[num6] = new int[]
								{
									num5,
									array3[1],
									num4
								};
							}
							array2[num3++] = (char)num5;
						}
					}
				}
				string text2 = new string(array2, 0, num3);
				array = PdfEncodings.ConvertToBytes(text2, "UNICODEBIGUNMARKED");
				break;
			}
			case 4:
				array = this.baseFont.ConvertToBytes(text);
				break;
			case 5:
				return this.baseFont.ConvertToBytes(text);
			}
			return array;
		}

		/// Writes the font definition to the document.
		/// @param writer the <CODE>PdfWriter</CODE> of this document
		// Token: 0x06001868 RID: 6248 RVA: 0x0008D74C File Offset: 0x0008C74C
		internal void WriteFont(PdfWriter writer)
		{
			switch (this.fontType)
			{
			case 0:
			case 1:
			{
				int num = 0;
				while (num < 256 && this.shortTag[num] == 0)
				{
					num++;
				}
				int num2 = 255;
				while (num2 >= num && this.shortTag[num2] == 0)
				{
					num2--;
				}
				if (num > 255)
				{
					num = 255;
					num2 = 255;
				}
				this.baseFont.WriteFont(writer, this.indirectReference, new object[] { num, num2, this.shortTag, this.subset });
				return;
			}
			case 2:
				this.baseFont.WriteFont(writer, this.indirectReference, new object[] { this.cjkTag });
				return;
			case 3:
				this.baseFont.WriteFont(writer, this.indirectReference, new object[] { this.longTag, this.subset });
				break;
			case 4:
				break;
			case 5:
				this.baseFont.WriteFont(writer, this.indirectReference, null);
				return;
			default:
				return;
			}
		}

		/// Indicates if all the glyphs and widths for that particular
		/// encoding should be included in the document. Set to <CODE>false</CODE>
		/// to include all.
		/// @param subset new value of property subset
		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x0600186A RID: 6250 RVA: 0x0008D884 File Offset: 0x0008C884
		// (set) Token: 0x06001869 RID: 6249 RVA: 0x0008D87B File Offset: 0x0008C87B
		public bool Subset
		{
			get
			{
				return this.subset;
			}
			set
			{
				this.subset = value;
			}
		}

		/// The indirect reference to this font
		// Token: 0x04001064 RID: 4196
		private PdfIndirectReference indirectReference;

		/// The font name that appears in the document body stream
		// Token: 0x04001065 RID: 4197
		private PdfName fontName;

		/// The font
		// Token: 0x04001066 RID: 4198
		private BaseFont baseFont;

		/// The font if its an instance of <CODE>TrueTypeFontUnicode</CODE>
		// Token: 0x04001067 RID: 4199
		private TrueTypeFontUnicode ttu;

		// Token: 0x04001068 RID: 4200
		private CJKFont cjkFont;

		/// The array used with single byte encodings
		// Token: 0x04001069 RID: 4201
		private byte[] shortTag;

		/// The map used with double byte encodings. The key is Int(glyph) and the
		/// value is int[]{glyph, width, Unicode code}
		// Token: 0x0400106A RID: 4202
		private Dictionary<int, int[]> longTag;

		// Token: 0x0400106B RID: 4203
		private IntHashtable cjkTag;

		/// The font type
		// Token: 0x0400106C RID: 4204
		private int fontType;

		/// <CODE>true</CODE> if the font is symbolic
		// Token: 0x0400106D RID: 4205
		private bool symbolic;

		/// Indicates if all the glyphs and widths for that particular
		/// encoding should be included in the document.
		// Token: 0x0400106E RID: 4206
		protected bool subset = true;
	}
}
