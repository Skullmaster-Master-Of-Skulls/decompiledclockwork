using System;

namespace iTextSharp.text.pdf.collection
{
	// Token: 0x02000330 RID: 816
	public class PdfTargetDictionary : PdfDictionary
	{
		/// Creates dictionary referring to a target document that is the parent of the current document.
		/// @param nested    null if this is the actual target, another target if this is only an intermediate target.
		// Token: 0x06001D82 RID: 7554 RVA: 0x000B1286 File Offset: 0x000B0286
		public PdfTargetDictionary(PdfTargetDictionary nested)
		{
			base.Put(PdfName.R, PdfName.P);
			if (nested != null)
			{
				this.AdditionalPath = nested;
			}
		}

		/// Creates a dictionary referring to a target document.
		/// @param child if false, this refers to the parent document; if true, this refers to a child document, and you'll have to specify where to find the child using the other methods of this class
		// Token: 0x06001D83 RID: 7555 RVA: 0x000B12A8 File Offset: 0x000B02A8
		public PdfTargetDictionary(bool child)
		{
			if (child)
			{
				base.Put(PdfName.R, PdfName.C);
				return;
			}
			base.Put(PdfName.R, PdfName.P);
		}

		/// If this dictionary refers to a child that is a document level attachment,
		/// you need to specify the name that was used to attach the document.
		/// @param   name    the name in the EmbeddedFiles name tree
		// Token: 0x1700052C RID: 1324
		// (set) Token: 0x06001D84 RID: 7556 RVA: 0x000B12D4 File Offset: 0x000B02D4
		public string EmbeddedFileName
		{
			set
			{
				base.Put(PdfName.N, new PdfString(value, null));
			}
		}

		/// If this dictionary refers to a child that is a file attachment added to a page,
		/// you need to specify the name of the page (or use setFileAttachmentPage to specify the page number).
		/// Once you have specified the page, you still need to specify the attachment using another method.
		/// @param name  the named destination referring to the page with the file attachment.
		// Token: 0x1700052D RID: 1325
		// (set) Token: 0x06001D85 RID: 7557 RVA: 0x000B12E8 File Offset: 0x000B02E8
		public string FileAttachmentPagename
		{
			set
			{
				base.Put(PdfName.P, new PdfString(value, null));
			}
		}

		/// If this dictionary refers to a child that is a file attachment added to a page,
		/// you need to specify the page number (or use setFileAttachmentPagename to specify a named destination).
		/// Once you have specified the page, you still need to specify the attachment using another method.
		/// @param page  the page number of the page with the file attachment.
		// Token: 0x1700052E RID: 1326
		// (set) Token: 0x06001D86 RID: 7558 RVA: 0x000B12FC File Offset: 0x000B02FC
		public int FileAttachmentPage
		{
			set
			{
				base.Put(PdfName.P, new PdfNumber(value));
			}
		}

		/// If this dictionary refers to a child that is a file attachment added to a page,
		/// you need to specify the page with setFileAttachmentPage or setFileAttachmentPageName,
		/// and then specify the name of the attachment added to this page (or use setFileAttachmentIndex).
		/// @param name      the name of the attachment
		// Token: 0x1700052F RID: 1327
		// (set) Token: 0x06001D87 RID: 7559 RVA: 0x000B130F File Offset: 0x000B030F
		public string FileAttachmentName
		{
			set
			{
				base.Put(PdfName.A, new PdfString(value, "UnicodeBig"));
			}
		}

		/// If this dictionary refers to a child that is a file attachment added to a page,
		/// you need to specify the page with setFileAttachmentPage or setFileAttachmentPageName,
		/// and then specify the index of the attachment added to this page (or use setFileAttachmentName).
		/// @param name      the name of the attachment
		// Token: 0x17000530 RID: 1328
		// (set) Token: 0x06001D88 RID: 7560 RVA: 0x000B1327 File Offset: 0x000B0327
		public int FileAttachmentIndex
		{
			set
			{
				base.Put(PdfName.A, new PdfNumber(value));
			}
		}

		/// If this dictionary refers to an intermediate target, you can
		/// add the next target in the sequence.
		/// @param nested    the next target in the sequence
		// Token: 0x17000531 RID: 1329
		// (set) Token: 0x06001D89 RID: 7561 RVA: 0x000B133A File Offset: 0x000B033A
		public PdfTargetDictionary AdditionalPath
		{
			set
			{
				base.Put(PdfName.T, value);
			}
		}
	}
}
