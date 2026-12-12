using System;
using System.Collections;

namespace Telerik.Pdf.Gdi.Font
{
	/// <summary>
	///     Utility class that stores a list of glyph indices and their 
	///     asociated subset indices.
	/// </summary>
	// Token: 0x02001613 RID: 5651
	public class IndexMappings
	{
		/// <summary>
		///     Class constructor.
		/// </summary>
		// Token: 0x0600DC1B RID: 56347 RVA: 0x00301E0B File Offset: 0x0030000B
		public IndexMappings()
		{
			this.glyphToSubset = new SortedList();
			this.subsetToGlyph = new SortedList();
		}

		/// <summary>
		///     Gets the number of glyph to subset index mappings.
		/// </summary>
		// Token: 0x1700435B RID: 17243
		// (get) Token: 0x0600DC1C RID: 56348 RVA: 0x00301E29 File Offset: 0x00300029
		public int Count
		{
			get
			{
				return this.glyphToSubset.Count;
			}
		}

		/// <summary>
		///     Determines whether a mapping exists for the supplied glyph index.
		/// </summary>
		/// <param name="glyphIndex"></param>
		/// <returns></returns>
		// Token: 0x0600DC1D RID: 56349 RVA: 0x00301E36 File Offset: 0x00300036
		public bool HasMapping(int glyphIndex)
		{
			return this.glyphToSubset.Contains(glyphIndex);
		}

		/// <summary>
		///     Returns the subset index for <i>glyphIndex</i>.  If a subset 
		///     index does not exist for <i>glyphIndex</i> one is generated.
		/// </summary>
		/// <param name="glyphIndex"></param>
		/// <returns>A subset index.</returns>
		// Token: 0x0600DC1E RID: 56350 RVA: 0x00301E4C File Offset: 0x0030004C
		public int Map(int glyphIndex)
		{
			int num;
			if (this.glyphToSubset.Contains(glyphIndex))
			{
				num = (int)this.glyphToSubset[glyphIndex];
			}
			else
			{
				num = this.glyphToSubset.Count;
				this.glyphToSubset.Add(glyphIndex, num);
				this.subsetToGlyph.Add(num, glyphIndex);
			}
			return num;
		}

		/// <summary>
		///     Adds the list of supplied glyph indices to the index mappings using 
		///     the next available subset index for each glyph index.
		/// </summary>
		/// <param name="glyphIndices"></param>
		// Token: 0x0600DC1F RID: 56351 RVA: 0x00301EC4 File Offset: 0x003000C4
		public void Add(params int[] glyphIndices)
		{
			foreach (int num in glyphIndices)
			{
				this.Map(num);
			}
		}

		/// <summary>
		///     Gets the subset index of <i>glyphIndex</i>.
		/// </summary>
		/// <param name="glyphIndex"></param>
		/// <returns>
		///     A glyph index or <b>-1</b> if a glyph to subset mapping does not exist.
		/// </returns>
		// Token: 0x0600DC20 RID: 56352 RVA: 0x00301EED File Offset: 0x003000ED
		public int GetSubsetIndex(int glyphIndex)
		{
			if (this.glyphToSubset.Contains(glyphIndex))
			{
				return (int)this.glyphToSubset[glyphIndex];
			}
			return -1;
		}

		/// <summary>
		///     Gets the glyph index of <i>subsetIndex</i>.
		/// </summary>
		/// <param name="subsetIndex"></param>
		/// <returns>
		///     A subset index or <b>-1</b> if a subset to glyph mapping does not exist.
		/// </returns>
		// Token: 0x0600DC21 RID: 56353 RVA: 0x00301F1A File Offset: 0x0030011A
		public int GetGlyphIndex(int subsetIndex)
		{
			if (this.subsetToGlyph.Contains(subsetIndex))
			{
				return (int)this.subsetToGlyph[subsetIndex];
			}
			return -1;
		}

		/// <summary>
		///     Gets a list of glyph indices sorted in ascending order.
		/// </summary>
		// Token: 0x1700435C RID: 17244
		// (get) Token: 0x0600DC22 RID: 56354 RVA: 0x00301F47 File Offset: 0x00300147
		public IList GlyphIndices
		{
			get
			{
				return new ArrayList(this.glyphToSubset.Keys);
			}
		}

		/// <summary>
		///     Gets a list of subset indices sorted in ascending order.
		/// </summary>
		// Token: 0x1700435D RID: 17245
		// (get) Token: 0x0600DC23 RID: 56355 RVA: 0x00301F59 File Offset: 0x00300159
		public IList SubsetIndices
		{
			get
			{
				return new ArrayList(this.subsetToGlyph.Keys);
			}
		}

		/// <summary>
		///     Maps a glyph index to a subset index.
		/// </summary>
		// Token: 0x04003D86 RID: 15750
		private SortedList glyphToSubset;

		/// <summary>
		///     Maps a subset index to glyph index.
		/// </summary>
		// Token: 0x04003D87 RID: 15751
		private SortedList subsetToGlyph;
	}
}
