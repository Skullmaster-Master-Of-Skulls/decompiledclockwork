using System;
using System.Collections;

namespace Telerik.Pdf.Gdi
{
	/// <summary>
	///     Custom collection that maintains a list of Unicode ranges 
	///     a font supports and the glyph indices of each character.
	///     The list of ranges is obtained by invoking GetFontUnicodeRanges,
	///     however the associated glyph indices are lazily instantiated as 
	///     required to save memory.
	/// </summary>
	// Token: 0x02001632 RID: 5682
	public class GdiUnicodeRanges
	{
		/// <summary>
		///     Class constuctor.
		/// </summary>
		/// <param name="dc"></param>
		// Token: 0x0600DCEC RID: 56556 RVA: 0x00304794 File Offset: 0x00302994
		public GdiUnicodeRanges(GdiDeviceContent dc)
		{
			this.LoadRanges(dc);
		}

		/// <summary>
		///     Gets the number of unicode ranges.
		/// </summary>
		// Token: 0x170043AB RID: 17323
		// (get) Token: 0x0600DCED RID: 56557 RVA: 0x003047A3 File Offset: 0x003029A3
		public int Count
		{
			get
			{
				return this.unicodeRanges.Length;
			}
		}

		/// <summary>
		///     Loads all the unicode ranges.
		/// </summary>
		// Token: 0x0600DCEE RID: 56558 RVA: 0x003047B0 File Offset: 0x003029B0
		private void LoadRanges(GdiDeviceContent dc)
		{
			GlyphSet glyphSet = new GlyphSet();
			if (NativeMethods.GetFontUnicodeRanges(dc.Handle, glyphSet) == 0)
			{
				throw new Exception("Unable to retrieve unicode ranges.");
			}
			this.unicodeRanges = new UnicodeRange[glyphSet.cRanges];
			int i = 0;
			int num = 0;
			while (i < glyphSet.cRanges)
			{
				int num2 = (int)glyphSet.ranges[num++] + ((int)glyphSet.ranges[num++] << 8);
				int num3 = (int)glyphSet.ranges[num++] + ((int)glyphSet.ranges[num++] << 8);
				this.unicodeRanges[i] = new UnicodeRange(dc, num2, num2 + num3 - 1);
				i++;
			}
		}

		/// <summary>
		///     Locates the <see cref="T:Telerik.Pdf.Gdi.UnicodeRange" /> for the supplied character.
		/// </summary>
		/// <param name="c"></param>
		/// <returns>
		///     The <see cref="T:Telerik.Pdf.Gdi.UnicodeRange" /> object housing <i>c</i> or null 
		///     if a range does not exist for <i>c</i>.
		/// </returns>
		// Token: 0x0600DCEF RID: 56559 RVA: 0x00304854 File Offset: 0x00302A54
		internal UnicodeRange GetRange(char c)
		{
			int num = Array.BinarySearch(this.unicodeRanges, 0, this.unicodeRanges.Length, c, GdiUnicodeRanges.SearchComparer);
			if (num >= 0)
			{
				return this.unicodeRanges[num];
			}
			return null;
		}

		/// <summary>
		///     Translates the supplied character to a glyph index.
		/// </summary>
		/// <param name="c">Any unicode character.</param>
		/// <returns>
		///     A glyph index for <i>c</i> or 0 the supplied character does 
		///     not exist in the font selected into the device context.
		/// </returns>
		// Token: 0x0600DCF0 RID: 56560 RVA: 0x00304890 File Offset: 0x00302A90
		public int MapCharacter(char c)
		{
			UnicodeRange range = this.GetRange(c);
			if (range != null)
			{
				return range.MapCharacter(c);
			}
			return 0;
		}

		// Token: 0x04003E69 RID: 15977
		private static readonly IComparer SearchComparer = new UnicodeRangeComparer();

		/// <summary>
		///     List of unicode ranges in ascending numerical order.  The order 
		///     is important since a binary search is used to locate and 
		///     uicode range from a charcater.
		/// </summary>
		// Token: 0x04003E6A RID: 15978
		private UnicodeRange[] unicodeRanges;
	}
}
