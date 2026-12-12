using System;
using System.Collections.Generic;

namespace iTextSharp.text.pdf.events
{
	/// If you want to add more than one event to a cell,
	/// you have to construct a PdfPCellEventForwarder, add the
	/// different events to this object and add the forwarder to
	/// the PdfPCell.
	// Token: 0x0200016A RID: 362
	public class PdfPCellEventForwarder : IPdfPCellEvent
	{
		/// Add a page event to the forwarder.
		/// @param event an event that has to be added to the forwarder.
		// Token: 0x06000DB3 RID: 3507 RVA: 0x0004AB4E File Offset: 0x00049B4E
		public void AddCellEvent(IPdfPCellEvent eventa)
		{
			this.events.Add(eventa);
		}

		/// @see com.lowagie.text.pdf.PdfPCellEvent#cellLayout(com.lowagie.text.pdf.PdfPCell, com.lowagie.text.Rectangle, com.lowagie.text.pdf.PdfContentByte[])
		// Token: 0x06000DB4 RID: 3508 RVA: 0x0004AB5C File Offset: 0x00049B5C
		public void CellLayout(PdfPCell cell, Rectangle position, PdfContentByte[] canvases)
		{
			foreach (IPdfPCellEvent pdfPCellEvent in this.events)
			{
				pdfPCellEvent.CellLayout(cell, position, canvases);
			}
		}

		/// ArrayList containing all the PageEvents that have to be executed. 
		// Token: 0x04000A0B RID: 2571
		protected List<IPdfPCellEvent> events = new List<IPdfPCellEvent>();
	}
}
