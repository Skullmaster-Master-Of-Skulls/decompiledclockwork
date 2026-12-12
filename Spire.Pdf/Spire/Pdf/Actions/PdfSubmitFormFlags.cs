using System;

namespace Spire.Pdf.Actions
{
	/// <summary>
	/// Specifies the available data formats for submitting the form data.
	/// </summary>
	// Token: 0x02000F90 RID: 3984
	[Flags]
	public enum PdfSubmitFormFlags
	{
		/// <summary>
		/// If clear, the Fields array specifies which fields to
		/// include in the submission. 
		/// </summary>
		// Token: 0x04006181 RID: 24961
		IncludeExclude = 1,
		/// <summary>
		/// If set, all fields designated by the Fields array and the Include/
		/// Exclude flag are submitted, regardless of whether they have a value. 
		/// For fields without a value, only the
		/// field name is transmitted.
		/// </summary>
		// Token: 0x04006182 RID: 24962
		IncludeNoValueFields = 2,
		/// <summary>
		/// Meaningful only if the SubmitPDF and XFDF flags are clear. If set,
		/// field names and values are submitted in HTML Form format. If
		/// clear, they are submitted in Forms Data Format
		/// </summary>
		// Token: 0x04006183 RID: 24963
		ExportFormat = 4,
		/// <summary>
		/// If set, field names and values are submitted using an HTTP GET
		/// request. If clear, they are submitted using a POST request. This flag
		/// is meaningful only when the ExportFormat flag is set; if ExportFormat
		/// is clear, this flag must also be clear.
		/// </summary>
		// Token: 0x04006184 RID: 24964
		GetMethod = 8,
		/// <summary>
		/// If set, the coordinates of the mouse click that caused the submitform
		/// action are transmitted as part of the form data.
		/// </summary>
		// Token: 0x04006185 RID: 24965
		SubmitCoordinates = 16,
		/// <summary>
		/// Meaningful only if the SubmitPDF flags are clear. If set,
		/// field names and values are submitted as XML Forms Data Format .
		/// </summary>
		// Token: 0x04006186 RID: 24966
		Xfdf = 32,
		/// <summary>
		/// Meaningful only when the form is being submitted in
		/// Forms Data Format (that is, when both the XFDF and ExportFormat
		/// flags are clear). If set, the submitted FDF file includes the contents
		/// of all incremental updates to the underlying PDF document,
		/// as contained in the Differences entry in the FDF dictionary.
		/// If clear, the incremental updates are not included.
		/// </summary>
		// Token: 0x04006187 RID: 24967
		IncludeAppendSaves = 64,
		/// <summary>
		/// Meaningful only when the form is being submitted in
		/// Forms Data Format (that is, when both the XFDF and ExportFormat
		/// flags are clear). If set, the submitted FDF file includes all markup
		/// annotations in the underlying PDF document.
		/// If clear, markup annotations are not included.
		/// </summary>
		// Token: 0x04006188 RID: 24968
		IncludeAnnotations = 128,
		/// <summary>
		/// If set, the document is submitted as PDF, using the
		/// MIME content type application/pdf (described in Internet RFC
		/// 2045, Multipurpose Internet Mail Extensions (MIME), Part One:
		/// Format of Internet Message Bodies; see the Bibliography). If set, all
		/// other flags are ignored except GetMethod.
		/// </summary>
		// Token: 0x04006189 RID: 24969
		SubmitPdf = 256,
		/// <summary>
		/// If set, any submitted field values representing dates are
		/// converted to the standard format described.
		/// </summary>
		// Token: 0x0400618A RID: 24970
		CanonicalFormat = 512,
		/// <summary>
		/// Meaningful only when the form is being submitted in
		/// Forms Data Format (that is, when both the XFDF and
		/// ExportFormat flags are clear) and the IncludeAnnotations flag is
		/// set. If set, it includes only those markup annotations whose T entry
		/// matches the name of the current user, as determined
		/// by the remote server to which the form is being submitted.
		/// </summary>
		// Token: 0x0400618B RID: 24971
		ExclNonUserAnnots = 1024,
		/// <summary>
		/// Meaningful only when the form is being submitted in
		/// Forms Data Format (that is, when both the XFDF and ExportFormat
		/// flags are clear). If set, the submitted FDF excludes the F entry.
		/// </summary>
		// Token: 0x0400618C RID: 24972
		ExclFKey = 2048,
		/// <summary>
		/// Meaningful only when the form is being submitted in
		/// Forms Data Format (that is, when both the XFDF and ExportFormat
		/// flags are clear). If set, the F entry of the submitted FDF is a file
		/// specification containing an embedded file stream representing the
		/// PDF file from which the FDF is being submitted.
		/// </summary>
		// Token: 0x0400618D RID: 24973
		EmbedForm = 4096
	}
}
