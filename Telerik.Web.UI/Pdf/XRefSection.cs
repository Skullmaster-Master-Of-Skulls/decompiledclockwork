using System;

namespace Telerik.Pdf
{
	/// <summary>
	///     A single section in a PDF file's cross-reference table.
	/// </summary>
	/// <remarks>
	///     The cross-reference table is described in section 3.4.3 of
	///     the PDF specification.
	/// </remarks>
	// Token: 0x0200167B RID: 5755
	internal class XRefSection
	{
		/// <summary>
		///     Adds an entry to the section.
		/// </summary>
		// Token: 0x0600DE8D RID: 56973 RVA: 0x00309BC3 File Offset: 0x00307DC3
		internal void Add(PdfObjectId objectId, long offset)
		{
			this.subsection.Add(objectId, offset);
		}

		/// <summary>
		///     Writes the cross reference section to the passed PDF writer.
		/// </summary>
		// Token: 0x0600DE8E RID: 56974 RVA: 0x00309BD2 File Offset: 0x00307DD2
		internal void Write(PdfWriter writer)
		{
			writer.WriteKeywordLine(Keyword.XRef);
			this.subsection.Write(writer);
		}

		/// <summary>
		///     Right now we only support a single subsection.
		/// </summary>
		// Token: 0x04004001 RID: 16385
		private XRefSubSection subsection = new XRefSubSection();
	}
}
