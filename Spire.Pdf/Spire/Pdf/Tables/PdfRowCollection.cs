using System;

namespace Spire.Pdf.Tables
{
	/// <summary>
	/// Represents the collection of the columns.
	/// </summary>
	// Token: 0x0200010F RID: 271
	public class PdfRowCollection : PdfCollection
	{
		/// <summary>
		/// Gets the  at the specified index.
		/// </summary>
		// Token: 0x170002B2 RID: 690
		public PdfRow this[int index]
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return base.List[index] as PdfRow;
			}
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x000AD360 File Offset: 0x000AC360
		internal PdfRowCollection()
		{
		}

		/// <summary>
		/// Adds the specified row.
		/// </summary>
		/// <param name="row">The row.</param> 
		// Token: 0x060008F4 RID: 2292 RVA: 0x000AD374 File Offset: 0x000AC374
		public void Add(PdfRow row)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			base.List.Add(row);
		}

		/// <summary>
		/// The array of values that are used to create the new row.
		/// </summary>
		// Token: 0x060008F5 RID: 2293 RVA: 0x000AD3BC File Offset: 0x000AC3BC
		public void Add(object[] values)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			PdfRow pdfRow = new PdfRow(values);
			base.List.Add(pdfRow);
		}
	}
}
