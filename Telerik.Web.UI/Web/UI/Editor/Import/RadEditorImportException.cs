using System;

namespace Telerik.Web.UI.Editor.Import
{
	/// <summary>The exception that is thrown when RadEditor import Rtf/Docx functionality fails.</summary>
	// Token: 0x020002B6 RID: 694
	internal class RadEditorImportException : Exception
	{
		/// <summary>Initializes a new instance of the <see cref="T:Telerik.Web.UI.Editor.Import.RadEditorImportException" />
		/// class with a specified error message and the inner exception that caused the
		/// current exception.</summary>
		/// <param name="message">The error message that explains the reason for the exception.
		/// </param>
		/// <param name="innerException">The <see cref="T:System.Exception" /> that caused
		/// the current exception to be thrown.</param>
		// Token: 0x06001857 RID: 6231 RVA: 0x000504E0 File Offset: 0x0004E6E0
		public RadEditorImportException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
