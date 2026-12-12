using System;

namespace iTextSharp.text.pdf.interfaces
{
	/// A PDF page can have an open and/or close action.
	// Token: 0x020000D6 RID: 214
	public interface IPdfPageActions
	{
		/// Sets the open and close page additional action.
		/// @param actionType the action type. It can be <CODE>PdfWriter.PAGE_OPEN</CODE>
		/// or <CODE>PdfWriter.PAGE_CLOSE</CODE>
		/// @param action the action to perform
		/// @throws DocumentException if the action type is invalid
		// Token: 0x06000764 RID: 1892
		void SetPageAction(PdfName actionType, PdfAction action);

		/// Sets the display duration for the page (for presentations)
		/// @param seconds   the number of seconds to display the page
		// Token: 0x17000183 RID: 387
		// (set) Token: 0x06000765 RID: 1893
		int Duration { set; }

		/// Sets the transition for the page
		/// @param transition   the Transition object
		// Token: 0x17000184 RID: 388
		// (set) Token: 0x06000766 RID: 1894
		PdfTransition Transition { set; }
	}
}
