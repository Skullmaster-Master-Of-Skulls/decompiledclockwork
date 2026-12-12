using System;

namespace iTextSharp.text
{
	/// <summary>
	/// Interface for a text element.
	/// </summary>
	/// <seealso cref="T:iTextSharp.text.Anchor" />
	/// <seealso cref="T:iTextSharp.text.Cell" />
	/// <seealso cref="T:iTextSharp.text.Chapter" />
	/// <seealso cref="T:iTextSharp.text.Chunk" />
	/// <seealso cref="T:iTextSharp.text.Gif" />
	/// <seealso cref="T:iTextSharp.text.Graphic" />
	/// <seealso cref="T:iTextSharp.text.Header" />
	/// <seealso cref="T:iTextSharp.text.Image" />
	/// <seealso cref="T:iTextSharp.text.Jpeg" />
	/// <seealso cref="T:iTextSharp.text.List" />
	/// <seealso cref="T:iTextSharp.text.ListItem" />
	/// <seealso cref="T:iTextSharp.text.Meta" />
	/// <seealso cref="T:iTextSharp.text.Paragraph" />
	/// <seealso cref="T:iTextSharp.text.Phrase" />
	/// <seealso cref="T:iTextSharp.text.Rectangle" />
	/// <seealso cref="T:iTextSharp.text.Row" />
	/// <seealso cref="T:iTextSharp.text.Section" />
	/// <seealso cref="T:iTextSharp.text.Table" />
	// Token: 0x020000C4 RID: 196
	public class Element
	{
		/// <summary> This is a possible type of Element. </summary>
		// Token: 0x04000321 RID: 801
		public const int HEADER = 0;

		/// <summary> This is a possible type of Element. </summary>
		// Token: 0x04000322 RID: 802
		public const int TITLE = 1;

		/// <summary> This is a possible type of Element. </summary>
		// Token: 0x04000323 RID: 803
		public const int SUBJECT = 2;

		/// <summary> This is a possible type of Element. </summary>
		// Token: 0x04000324 RID: 804
		public const int KEYWORDS = 3;

		/// <summary> This is a possible type of Element. </summary>
		// Token: 0x04000325 RID: 805
		public const int AUTHOR = 4;

		/// <summary> This is a possible type of Element. </summary>
		// Token: 0x04000326 RID: 806
		public const int PRODUCER = 5;

		/// <summary> This is a possible type of Element. </summary>
		// Token: 0x04000327 RID: 807
		public const int CREATIONDATE = 6;

		/// <summary> This is a possible type of Element. </summary>
		// Token: 0x04000328 RID: 808
		public const int CREATOR = 7;

		/// <summary> This is a possible type of Element. </summary>
		// Token: 0x04000329 RID: 809
		public const int CHUNK = 10;

		/// <summary> This is a possible type of Element. </summary>
		// Token: 0x0400032A RID: 810
		public const int PHRASE = 11;

		/// <summary> This is a possible type of Element. </summary>
		// Token: 0x0400032B RID: 811
		public const int PARAGRAPH = 12;

		/// <summary> This is a possible type of Element </summary>
		// Token: 0x0400032C RID: 812
		public const int SECTION = 13;

		/// <summary> This is a possible type of Element </summary>
		// Token: 0x0400032D RID: 813
		public const int LIST = 14;

		/// <summary> This is a possible type of Element </summary>
		// Token: 0x0400032E RID: 814
		public const int LISTITEM = 15;

		/// <summary> This is a possible type of Element </summary>
		// Token: 0x0400032F RID: 815
		public const int CHAPTER = 16;

		/// <summary> This is a possible type of Element </summary>
		// Token: 0x04000330 RID: 816
		public const int ANCHOR = 17;

		/// <summary> This is a possible type of Element. </summary>
		// Token: 0x04000331 RID: 817
		public const int PTABLE = 23;

		/// <summary> This is a possible type of Element. </summary>
		// Token: 0x04000332 RID: 818
		public const int ANNOTATION = 29;

		/// <summary> This is a possible type of Element. </summary>
		// Token: 0x04000333 RID: 819
		public const int RECTANGLE = 30;

		/// <summary> This is a possible type of Element. </summary>
		// Token: 0x04000334 RID: 820
		public const int JPEG = 32;

		/// This is a possible type of <CODE>Element</CODE>. 
		// Token: 0x04000335 RID: 821
		public const int JPEG2000 = 33;

		/// <summary> This is a possible type of Element. </summary>
		// Token: 0x04000336 RID: 822
		public const int IMGRAW = 34;

		/// <summary> This is a possible type of Element. </summary>
		// Token: 0x04000337 RID: 823
		public const int IMGTEMPLATE = 35;

		/// This is a possible type of <CODE>Element</CODE>.
		/// @since	2.1.5
		// Token: 0x04000338 RID: 824
		public const int JBIG2 = 36;

		/// <summary> This is a possible type of <CODE>Element</CODE>. </summary>
		// Token: 0x04000339 RID: 825
		public const int MULTI_COLUMN_TEXT = 40;

		/// This is a possible type of <CODE>Element</CODE>. 
		// Token: 0x0400033A RID: 826
		public const int MARKED = 50;

		/// This is a possible type of <CODE>Element</CODE>.
		/// @since 2.1.2
		// Token: 0x0400033B RID: 827
		public const int YMARK = 55;

		/// <summary>
		/// A possible value for paragraph Element.  This
		/// specifies that the text is aligned to the left
		/// indent and extra whitespace should be placed on
		/// the right.
		/// </summary>
		// Token: 0x0400033C RID: 828
		public const int ALIGN_UNDEFINED = -1;

		/// <summary>
		/// A possible value for paragraph Element.  This
		/// specifies that the text is aligned to the left
		/// indent and extra whitespace should be placed on
		/// the right.
		/// </summary>
		// Token: 0x0400033D RID: 829
		public const int ALIGN_LEFT = 0;

		/// <summary>
		/// A possible value for paragraph Element.  This
		/// specifies that the text is aligned to the center
		/// and extra whitespace should be placed equally on
		/// the left and right.
		/// </summary>
		// Token: 0x0400033E RID: 830
		public const int ALIGN_CENTER = 1;

		/// <summary>
		/// A possible value for paragraph Element.  This
		/// specifies that the text is aligned to the right
		/// indent and extra whitespace should be placed on
		/// the left.
		/// </summary>
		// Token: 0x0400033F RID: 831
		public const int ALIGN_RIGHT = 2;

		/// <summary>
		/// A possible value for paragraph Element.  This
		/// specifies that extra whitespace should be spread
		/// out through the rows of the paragraph with the
		/// text lined up with the left and right indent
		/// except on the last line which should be aligned
		/// to the left.
		/// </summary>
		// Token: 0x04000340 RID: 832
		public const int ALIGN_JUSTIFIED = 3;

		/// <summary>
		/// A possible value for vertical Element.
		/// </summary>
		// Token: 0x04000341 RID: 833
		public const int ALIGN_TOP = 4;

		/// <summary>
		/// A possible value for vertical Element.
		/// </summary>
		// Token: 0x04000342 RID: 834
		public const int ALIGN_MIDDLE = 5;

		/// <summary>
		/// A possible value for vertical Element.
		/// </summary>
		// Token: 0x04000343 RID: 835
		public const int ALIGN_BOTTOM = 6;

		/// <summary>
		/// A possible value for vertical Element.
		/// </summary>
		// Token: 0x04000344 RID: 836
		public const int ALIGN_BASELINE = 7;

		/// <summary>
		/// Does the same as ALIGN_JUSTIFIED but the last line is also spread out.
		/// </summary>
		// Token: 0x04000345 RID: 837
		public const int ALIGN_JUSTIFIED_ALL = 8;

		/// <summary>
		/// Pure two-dimensional encoding (Group 4)
		/// </summary>
		// Token: 0x04000346 RID: 838
		public const int CCITTG4 = 256;

		/// <summary>
		/// Pure one-dimensional encoding (Group 3, 1-D)
		/// </summary>
		// Token: 0x04000347 RID: 839
		public const int CCITTG3_1D = 257;

		/// <summary>
		/// Mixed one- and two-dimensional encoding (Group 3, 2-D)
		/// </summary>
		// Token: 0x04000348 RID: 840
		public const int CCITTG3_2D = 258;

		/// <summary>
		/// A flag indicating whether 1-bits are to be interpreted as black pixels
		/// and 0-bits as white pixels,
		/// </summary>
		// Token: 0x04000349 RID: 841
		public const int CCITT_BLACKIS1 = 1;

		/// <summary>
		/// A flag indicating whether the filter expects extra 0-bits before each
		/// encoded line so that the line begins on a byte boundary.
		/// </summary>
		// Token: 0x0400034A RID: 842
		public const int CCITT_ENCODEDBYTEALIGN = 2;

		/// <summary>
		/// A flag indicating whether end-of-line bit patterns are required to be
		///  present in the encoding.
		/// </summary>
		// Token: 0x0400034B RID: 843
		public const int CCITT_ENDOFLINE = 4;

		/// <summary>
		/// A flag indicating whether the filter expects the encoded data to be
		/// terminated by an end-of-block pattern, overriding the Rows
		/// parameter. The use of this flag will set the key /EndOfBlock to false.
		/// </summary>
		// Token: 0x0400034C RID: 844
		public const int CCITT_ENDOFBLOCK = 8;
	}
}
