using System;
using System.Collections.Generic;

namespace iTextSharp.text.pdf.events
{
	/// If you want to add more than one page event to a PdfPTable,
	/// you have to construct a PdfPTableEventForwarder, add the
	/// different events to this object and add the forwarder to
	/// the PdfWriter.
	// Token: 0x0200032E RID: 814
	public class PdfPTableEventForwarder : IPdfPTableEvent
	{
		/// Add a page event to the forwarder.
		/// @param event an event that has to be added to the forwarder.
		// Token: 0x06001D78 RID: 7544 RVA: 0x000B1065 File Offset: 0x000B0065
		public void AddTableEvent(IPdfPTableEvent eventa)
		{
			this.events.Add(eventa);
		}

		/// @see com.lowagie.text.pdf.PdfPTableEvent#tableLayout(com.lowagie.text.pdf.PdfPTable, float[][], float[], int, int, com.lowagie.text.pdf.PdfContentByte[])
		// Token: 0x06001D79 RID: 7545 RVA: 0x000B1074 File Offset: 0x000B0074
		public void TableLayout(PdfPTable table, float[][] widths, float[] heights, int headerRows, int rowStart, PdfContentByte[] canvases)
		{
			foreach (IPdfPTableEvent pdfPTableEvent in this.events)
			{
				pdfPTableEvent.TableLayout(table, widths, heights, headerRows, rowStart, canvases);
			}
		}

		/// ArrayList containing all the PageEvents that have to be executed. 
		// Token: 0x0400143F RID: 5183
		protected List<IPdfPTableEvent> events = new List<IPdfPTableEvent>();
	}
}
