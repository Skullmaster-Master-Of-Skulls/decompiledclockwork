using System;

namespace Telerik.Pdf
{
	/// <summary>
	///     A PDF file's cross-reference table.
	/// </summary>
	/// <remarks>
	///     The cross-reference table is described in section 3.4.3 of
	///     the PDF specification.
	/// </remarks>
	// Token: 0x0200167E RID: 5758
	public class XRefTable
	{
		/// <summary>
		///     Adds an entry to the table.
		/// </summary>
		// Token: 0x0600DE95 RID: 56981 RVA: 0x00309DA7 File Offset: 0x00307FA7
		public void Add(PdfObjectId objectId, long offset)
		{
			this.section.Add(objectId, offset);
		}

		/// <summary>
		///     Writes the cross reference table to the passed PDF writer.
		/// </summary>
		// Token: 0x0600DE96 RID: 56982 RVA: 0x00309DB6 File Offset: 0x00307FB6
		public void Write(PdfWriter writer)
		{
			this.section.Write(writer);
		}

		/// <summary>
		///     Right now we only support a single section.
		/// </summary>
		// Token: 0x04004005 RID: 16389
		private XRefSection section = new XRefSection();
	}
}
