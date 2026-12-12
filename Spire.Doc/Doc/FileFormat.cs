using System;

namespace Spire.Doc
{
	/// <summary>
	/// Type of file format.
	/// </summary>
	// Token: 0x020000A4 RID: 164
	public enum FileFormat
	{
		/// <summary>
		/// Microsoft Word 97 - 2003 Binary Document. 
		/// </summary>
		// Token: 0x040009AC RID: 2476
		Doc,
		/// <summary>
		/// Microsoft Word 97 - 2003 Binary Document or Template.
		/// </summary>
		// Token: 0x040009AD RID: 2477
		Dot,
		/// <summary>
		/// Microsoft Word 2007 Document.
		/// </summary>
		// Token: 0x040009AE RID: 2478
		Docx,
		/// <summary>
		/// Microsoft Word 2010 Document
		/// </summary>
		// Token: 0x040009AF RID: 2479
		Docx2010,
		/// <summary>
		/// Microsoft Word 2007 Template format.
		/// </summary>
		// Token: 0x040009B0 RID: 2480
		Dotx,
		/// <summary>
		/// Microsoft Word 2010 Template format.
		/// </summary>
		// Token: 0x040009B1 RID: 2481
		Dotx2010,
		/// <summary>
		/// Microsoft Word 2007 macro enabled file format.
		/// </summary>
		// Token: 0x040009B2 RID: 2482
		Docm,
		/// <summary>
		/// Microsoft Word 2010 macro enabled file format.
		/// </summary>
		// Token: 0x040009B3 RID: 2483
		Docm2010,
		/// <summary>
		/// Microsoft Word 2007 macro enabled template format.
		/// </summary>
		// Token: 0x040009B4 RID: 2484
		Dotm,
		/// <summary>
		/// Microsoft Word 2010 macro enabled template format.
		/// </summary>
		// Token: 0x040009B5 RID: 2485
		Dotm2010,
		/// <summary>
		/// Rtf format
		/// </summary>
		// Token: 0x040009B6 RID: 2486
		Rtf,
		/// <summary>
		/// Xml file format.
		/// </summary>
		// Token: 0x040009B7 RID: 2487
		Xml,
		/// <summary>
		/// Text file format.
		/// </summary>
		// Token: 0x040009B8 RID: 2488
		Txt,
		/// <summary>
		/// Html format.
		/// </summary>
		// Token: 0x040009B9 RID: 2489
		Html,
		/// <summary>
		/// PDF format
		/// </summary>
		// Token: 0x040009BA RID: 2490
		PDF,
		/// <summary>
		/// EPub format
		/// </summary>
		// Token: 0x040009BB RID: 2491
		EPub,
		/// <summary>
		/// XPS format
		/// </summary>
		// Token: 0x040009BC RID: 2492
		XPS,
		/// <summary>
		/// WordprocessingML format
		/// </summary>
		// Token: 0x040009BD RID: 2493
		WordML,
		/// <summary>
		/// The document is in the Word 6 or Word 95 format. Spire.Doc does not currently support loading such documents. 
		/// </summary>
		// Token: 0x040009BE RID: 2494
		DocPre97,
		/// <summary>
		/// Instructs Spire.Doc to recognize the format automatically. 
		/// </summary>
		// Token: 0x040009BF RID: 2495
		Auto
	}
}
