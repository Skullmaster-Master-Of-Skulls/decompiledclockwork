using System;

namespace Spire.Doc.Documents
{
	/// <summary>
	/// Specifies the type of a Document object type.
	/// </summary>
	// Token: 0x020004A2 RID: 1186
	public enum DocumentObjectType
	{
		// Token: 0x04003048 RID: 12360
		Document,
		/// <summary>
		/// The text bodies
		/// </summary>
		// Token: 0x04003049 RID: 12361
		Section,
		// Token: 0x0400304A RID: 12362
		Body,
		// Token: 0x0400304B RID: 12363
		HeaderFooter,
		/// <summary>
		/// The text body items
		/// </summary>
		// Token: 0x0400304C RID: 12364
		Paragraph,
		// Token: 0x0400304D RID: 12365
		StructureDocumentTag,
		// Token: 0x0400304E RID: 12366
		StructureDocumentTagInline,
		// Token: 0x0400304F RID: 12367
		StructureDocumentTagRow,
		// Token: 0x04003050 RID: 12368
		StructureDocumentTagCell,
		// Token: 0x04003051 RID: 12369
		SDTBlockContent,
		// Token: 0x04003052 RID: 12370
		SDTInlineContent,
		// Token: 0x04003053 RID: 12371
		SDTRowContent,
		// Token: 0x04003054 RID: 12372
		SDTCellContent,
		// Token: 0x04003055 RID: 12373
		Table,
		// Token: 0x04003056 RID: 12374
		TableRow,
		// Token: 0x04003057 RID: 12375
		TableCell,
		/// <summary>
		/// The paragraph items
		/// </summary>
		// Token: 0x04003058 RID: 12376
		TextRange,
		// Token: 0x04003059 RID: 12377
		Picture,
		// Token: 0x0400305A RID: 12378
		Field,
		// Token: 0x0400305B RID: 12379
		FieldMark,
		// Token: 0x0400305C RID: 12380
		MergeField,
		// Token: 0x0400305D RID: 12381
		SeqField,
		// Token: 0x0400305E RID: 12382
		EmbededField,
		// Token: 0x0400305F RID: 12383
		ControlField,
		// Token: 0x04003060 RID: 12384
		TextFormField,
		// Token: 0x04003061 RID: 12385
		DropDownFormField,
		// Token: 0x04003062 RID: 12386
		CheckBox,
		// Token: 0x04003063 RID: 12387
		BookmarkStart,
		// Token: 0x04003064 RID: 12388
		BookmarkEnd,
		// Token: 0x04003065 RID: 12389
		Shape,
		// Token: 0x04003066 RID: 12390
		ShapeGroup,
		// Token: 0x04003067 RID: 12391
		ShapeLine,
		// Token: 0x04003068 RID: 12392
		ShapePath,
		// Token: 0x04003069 RID: 12393
		ShapeRect,
		// Token: 0x0400306A RID: 12394
		Comment,
		// Token: 0x0400306B RID: 12395
		Footnote,
		// Token: 0x0400306C RID: 12396
		TextBox,
		/// Tab,
		// Token: 0x0400306D RID: 12397
		Break,
		// Token: 0x0400306E RID: 12398
		Symbol,
		// Token: 0x0400306F RID: 12399
		TOC,
		// Token: 0x04003070 RID: 12400
		XmlParaItem,
		// Token: 0x04003071 RID: 12401
		Undefined,
		// Token: 0x04003072 RID: 12402
		CommentMark,
		// Token: 0x04003073 RID: 12403
		CommentEnd,
		// Token: 0x04003074 RID: 12404
		OleObject
	}
}
