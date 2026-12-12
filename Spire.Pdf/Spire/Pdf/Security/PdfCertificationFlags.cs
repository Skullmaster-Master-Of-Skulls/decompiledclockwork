using System;

namespace Spire.Pdf.Security
{
	/// <summary>
	/// Specifies the available permissions on certificated document.
	/// </summary>
	// Token: 0x02000D3E RID: 3390
	public enum PdfCertificationFlags
	{
		/// <summary>
		/// Disallow any changes to the document.
		/// </summary>
		// Token: 0x04004D69 RID: 19817
		ForbidChanges = 1,
		/// <summary>
		/// Only allow form fill-in actions on this document.
		/// </summary>
		// Token: 0x04004D6A RID: 19818
		AllowFormFill,
		/// <summary>
		/// Only allow commenting and form fill-in actions on this document.
		/// </summary>
		// Token: 0x04004D6B RID: 19819
		AllowComments
	}
}
