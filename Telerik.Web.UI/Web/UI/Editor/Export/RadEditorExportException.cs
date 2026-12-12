using System;

namespace Telerik.Web.UI.Editor.Export
{
	/// <summary>The exception that is thrown when RadEditor export to Rtf/Docx functionality fails.</summary>
	// Token: 0x020002B5 RID: 693
	internal class RadEditorExportException : Exception
	{
		/// <summary>Initializes a new instance of the <see cref="T:Telerik.Web.UI.Editor.Export.RadEditorExportException" />
		/// class with a specified error message and the inner exception that caused the
		/// current exception.</summary>
		/// <param name="message">The error message that explains the reason for the exception.
		/// </param>
		/// <param name="innerException">The <see cref="T:System.Exception" /> that caused
		/// the current exception to be thrown.</param>
		// Token: 0x06001856 RID: 6230 RVA: 0x000504D6 File Offset: 0x0004E6D6
		public RadEditorExportException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
