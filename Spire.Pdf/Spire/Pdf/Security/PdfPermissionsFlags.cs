using System;

namespace Spire.Pdf.Security
{
	/// <summary>
	/// Specifies the available permissions set for the signature.
	/// </summary>
	// Token: 0x02000D3B RID: 3387
	[Flags]
	public enum PdfPermissionsFlags
	{
		/// <summary>
		/// Default value.
		/// </summary>
		// Token: 0x04004D58 RID: 19800
		Default = 0,
		/// <summary>
		/// Print the document.
		/// </summary>
		// Token: 0x04004D59 RID: 19801
		Print = 4,
		/// <summary>
		/// Edit content.
		/// </summary>
		// Token: 0x04004D5A RID: 19802
		EditContent = 8,
		/// <summary>
		/// Copy content.
		/// </summary>
		// Token: 0x04004D5B RID: 19803
		CopyContent = 16,
		/// <summary>
		/// Add or modify text annotations, fill in interactive form fields.
		/// </summary>
		// Token: 0x04004D5C RID: 19804
		EditAnnotations = 32,
		/// <summary>
		/// Fill form fields. (Only for 128 bits key).
		/// </summary>
		// Token: 0x04004D5D RID: 19805
		FillFields = 256,
		/// <summary>
		/// Copy accessibility content.
		/// </summary>
		// Token: 0x04004D5E RID: 19806
		AccessibilityCopyContent = 512,
		/// <summary>
		/// Assemble document permission. (Only for 128 bits key).
		/// </summary>
		// Token: 0x04004D5F RID: 19807
		AssembleDocument = 1024,
		/// <summary>
		/// Full quality print.
		/// </summary>
		// Token: 0x04004D60 RID: 19808
		FullQualityPrint = 2048
	}
}
