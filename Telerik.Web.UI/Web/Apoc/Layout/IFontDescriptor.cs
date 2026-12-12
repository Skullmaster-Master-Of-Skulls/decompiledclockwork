using System;
using System.Diagnostics.CodeAnalysis;
using Telerik.Pdf.Gdi;

namespace Telerik.Web.Apoc.Layout
{
	/// <summary>
	///     A font descriptor specifies metrics and other attributes of a 
	///     font, as distinct from the metrics of individual glyphs.
	/// </summary>
	/// <remarks>
	///     See page 355 of PDF 1.4 specification for more information.
	/// </remarks>
	// Token: 0x020015EB RID: 5611
	public interface IFontDescriptor
	{
		/// <summary>
		///     Gets a collection of flags providing various font characteristics.
		/// </summary>
		// Token: 0x17004315 RID: 17173
		// (get) Token: 0x0600DA98 RID: 55960
		int Flags { get; }

		/// <summary>
		///     Gets the smallest rectangle that will encompass the shape that 
		///     would result if all glyhs of the font were placed with their 
		///     origins coincident.
		/// </summary>
		// Token: 0x17004316 RID: 17174
		// (get) Token: 0x0600DA99 RID: 55961
		[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays")]
		int[] FontBBox { get; }

		/// <summary>
		///     Gets the main italic angle of the font expressed in tenths of 
		///     a degree counterclockwise from the vertical.
		/// </summary>
		// Token: 0x17004317 RID: 17175
		// (get) Token: 0x0600DA9A RID: 55962
		int ItalicAngle { get; }

		/// <summary>
		///     TODO: The thickness, measured horizontally, of the dominant vertical 
		///     stems of the glyphs in the font.
		/// </summary>
		// Token: 0x17004318 RID: 17176
		// (get) Token: 0x0600DA9B RID: 55963
		int StemV { get; }

		/// <summary>
		///     Gets a value that indicates whether this font has kerning support.
		/// </summary>
		/// <returns></returns>
		// Token: 0x17004319 RID: 17177
		// (get) Token: 0x0600DA9C RID: 55964
		bool HasKerningInfo { get; }

		/// <summary>
		///     Gets a value that indicates whether this font program may be legally 
		///     embedded within a document.
		/// </summary>
		/// <returns></returns>
		// Token: 0x1700431A RID: 17178
		// (get) Token: 0x0600DA9D RID: 55965
		bool IsEmbeddable { get; }

		/// <summary>
		///     Gets a value that indicates whether this font program my be subsetted.
		/// </summary>
		/// <returns></returns>
		// Token: 0x1700431B RID: 17179
		// (get) Token: 0x0600DA9E RID: 55966
		bool IsSubsettable { get; }

		/// <summary>
		///     Gets a byte array representing a font program to be embedded 
		///     in a document.
		/// </summary>
		/// <remarks>
		///     If <see cref="P:Telerik.Web.Apoc.Layout.IFontDescriptor.IsEmbeddable" /> is <b>false</b> it is acceptable 
		///     for this method to return null.
		/// </remarks>
		// Token: 0x1700431C RID: 17180
		// (get) Token: 0x0600DA9F RID: 55967
		[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays")]
		byte[] FontData { get; }

		/// <summary>
		///     Gets kerning information for this font.
		/// </summary>
		/// <remarks>
		///     If <see cref="P:Telerik.Web.Apoc.Layout.IFontDescriptor.HasKerningInfo" /> is <b>false</b> it is acceptable 
		///     for this method to return null.
		/// </remarks>
		// Token: 0x1700431D RID: 17181
		// (get) Token: 0x0600DAA0 RID: 55968
		GdiKerningPairs KerningInfo { get; }
	}
}
