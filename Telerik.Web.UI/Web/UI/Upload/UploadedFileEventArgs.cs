using System;

namespace Telerik.Web.UI.Upload
{
	/// <summary>
	/// 	UploadedFileEventArgs is the base class for the <see cref="T:Telerik.Web.UI.RadUpload">RadUpload</see> event data.
	/// </summary>
	// Token: 0x02001B73 RID: 7027
	public class UploadedFileEventArgs : EventArgs
	{
		/// <summary>Gets the currently processed <see cref="P:Telerik.Web.UI.Upload.UploadedFileEventArgs.UploadedFile">UploadedFile</see>.</summary>
		/// <value>
		/// 	<see cref="P:Telerik.Web.UI.Upload.UploadedFileEventArgs.UploadedFile">UploadedFile</see> object that contains information about
		///     the currently processed file.
		/// </value>
		/// <example>
		///     The following example demonstrates how to use the
		///     <see cref="P:Telerik.Web.UI.Upload.UploadedFileEventArgs.UploadedFile">UploadedFile</see> property to save a file in the
		///     FileExists event.
		///     <code lang="VB">
		/// Private Sub RadUpload1_FileExists(ByVal sender As Object, ByVal e As WebControls.UploadedFileEventArgs) Handles RadUpload1.FileExists
		///     Dim TheFile As Telerik.WebControls.UploadedFile = e.UploadedFile
		///
		///     e.UploadedFile.SaveAs(Path.Combine(RadUpload1.TargetFolder, TheFile.GetName + "1" + TheFile.GetExtension))
		/// End Sub
		///     </code>
		/// 	<code lang="CS">
		/// private void RadUpload1_FileExists(object sender, Telerik.WebControls.UploadedFileEventArgs e)
		/// {
		///     Telerik.WebControls.UploadedFile TheFile = e.UploadedFile;
		///
		///     TheFile.SaveAs(Path.Combine(RadUpload1.TargetFolder, TheFile.GetName() + "1" + TheFile.GetExtension()));
		/// }
		///     </code>
		/// </example>
		// Token: 0x17005322 RID: 21282
		// (get) Token: 0x0601107C RID: 69756 RVA: 0x003C279D File Offset: 0x003C099D
		public UploadedFile UploadedFile
		{
			get
			{
				return this._uploadedFile;
			}
		}

		// Token: 0x0601107D RID: 69757 RVA: 0x003C27A5 File Offset: 0x003C09A5
		internal UploadedFileEventArgs(UploadedFile uploadedFile)
		{
			this._uploadedFile = uploadedFile;
		}

		// Token: 0x04004C2E RID: 19502
		private UploadedFile _uploadedFile;
	}
}
