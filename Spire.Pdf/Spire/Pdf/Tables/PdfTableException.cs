using System;
using Spire.Pdf.Exceptions;

namespace Spire.Pdf.Tables
{
	/// <summary>
	/// Represents as a message deliverer from PdfLightTable class to the user.
	/// </summary>
	// Token: 0x02000110 RID: 272
	public class PdfTableException : PdfException
	{
		// Token: 0x060008F6 RID: 2294 RVA: 0x000AD40C File Offset: 0x000AC40C
		internal PdfTableException(string A_0)
			: base(A_0)
		{
		}
	}
}
