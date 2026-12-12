using System;

namespace Spire.Doc.Documents
{
	/// <summary>
	/// Specifies type of the ParagraphBase.
	/// </summary>
	// Token: 0x020004A6 RID: 1190
	public enum ParagraphItemType
	{
		/// <summary>
		/// ParagraphBase is a text.
		/// </summary>
		// Token: 0x0400308D RID: 12429
		TextRange,
		/// <summary>
		/// ParagraphBase is a picture.
		/// </summary>
		// Token: 0x0400308E RID: 12430
		Picture,
		/// <summary>
		/// ParagraphBase is a field.
		/// </summary>
		// Token: 0x0400308F RID: 12431
		Field,
		/// <summary>
		/// Paragraph item is field mark.
		/// </summary>
		// Token: 0x04003090 RID: 12432
		FieldMark,
		/// <summary>
		///
		/// </summary>
		// Token: 0x04003091 RID: 12433
		MergeField,
		/// <summary>
		///
		/// </summary>
		// Token: 0x04003092 RID: 12434
		FormField,
		/// <summary>
		///
		/// </summary>
		// Token: 0x04003093 RID: 12435
		CheckBox,
		/// <summary>
		///
		/// </summary>
		// Token: 0x04003094 RID: 12436
		TextFormField,
		/// <summary>
		///
		/// </summary>
		// Token: 0x04003095 RID: 12437
		DropDownFormField,
		/// <summary>
		///
		/// </summary>
		// Token: 0x04003096 RID: 12438
		SeqField,
		/// <summary>
		///
		/// </summary>
		// Token: 0x04003097 RID: 12439
		EmbedField,
		/// <summary>
		/// Paragraph item is form control field.
		/// </summary>
		// Token: 0x04003098 RID: 12440
		ControlField,
		/// <summary>
		/// ParagraphBase is a start of bookmark.
		/// </summary>
		// Token: 0x04003099 RID: 12441
		BookmarkStart,
		/// <summary>
		/// ParagraphBase is a end of bookmark.
		/// </summary>
		// Token: 0x0400309A RID: 12442
		BookmarkEnd,
		/// <summary>
		///
		/// </summary>
		// Token: 0x0400309B RID: 12443
		ShapeObject,
		/// <summary>
		///
		/// </summary>
		// Token: 0x0400309C RID: 12444
		InlineShapeObject,
		/// <summary>
		/// ParagraphBase is a comment.
		/// </summary>
		// Token: 0x0400309D RID: 12445
		Comment,
		/// <summary>
		/// ParagraphBase is a footnote.
		/// </summary>
		// Token: 0x0400309E RID: 12446
		Footnote,
		/// <summary>
		/// ParagraphBase is a textbox. 
		/// </summary>
		// Token: 0x0400309F RID: 12447
		TextBox,
		/// <summary>
		///
		/// </summary>
		///             Tab,
		/// <summary>
		/// PragraphItem is a break.
		/// </summary>
		// Token: 0x040030A0 RID: 12448
		Break,
		/// <summary>
		///
		/// </summary>    
		// Token: 0x040030A1 RID: 12449
		Symbol,
		/// <summary>
		///
		/// </summary>
		// Token: 0x040030A2 RID: 12450
		TOC,
		/// <summary>
		///
		/// </summary>
		// Token: 0x040030A3 RID: 12451
		OleObject
	}
}
