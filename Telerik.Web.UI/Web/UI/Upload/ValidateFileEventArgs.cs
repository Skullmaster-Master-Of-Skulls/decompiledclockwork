using System;

namespace Telerik.Web.UI.Upload
{
	/// <summary>
	///     Provides data for the <see cref="E:Telerik.Web.UI.RadUpload.ValidatingFile">ValidatingFile
	///     event</see> of the <see cref="T:Telerik.Web.UI.RadUpload">RadUpload</see> control.
	/// </summary>
	/// <remarks>
	/// 	<para>
	///         A ValidatingFileEventArgs is passed to the
	///         <see cref="E:Telerik.Web.UI.RadUpload.ValidatingFile">ValidatingFile event</see> handler to
	///         provide event data to the handler. The
	///         <see cref="E:Telerik.Web.UI.RadUpload.ValidatingFile">ValidatingFile event</see> event is raised
	///         when validation is performed on the server. This allows you to perform a custom
	///         server-side validation routine on a file of a
	///         <see cref="T:Telerik.Web.UI.RadUpload">RadUpload</see> control.
	///     </para>
	/// </remarks>
	// Token: 0x02001B75 RID: 7029
	public class ValidateFileEventArgs : UploadedFileEventArgs
	{
		/// <summary>
		///     Gets or sets whether the value specified by
		///     <see cref="P:Telerik.Web.UI.Upload.UploadedFileEventArgs.UploadedFile">UploadedFile property</see> passed
		///     validation.
		/// </summary>
		/// <value>
		/// 	<strong>true</strong> to indicate that the value specified by the
		///     <see cref="P:Telerik.Web.UI.Upload.UploadedFileEventArgs.UploadedFile">UploadedFile property</see> passed
		///     validation; otherwise, <b>false</b>
		/// </value>
		/// <remarks>
		/// 	<para>
		///         Once your validation routine finishes, use the <strong>IsValid</strong>
		///         property to indicate whether the value specified by the
		///         <see cref="P:Telerik.Web.UI.Upload.UploadedFileEventArgs.UploadedFile">UploadedFile property</see>
		///         passed validation. This value determines whether the file from the
		///         <see cref="T:Telerik.Web.UI.RadUpload">RadUpload</see> control passed validation.
		///     </para>
		/// </remarks>
		/// <example>
		///     This example demonstrates how to implement validation for filenames. 
		///     <code lang="VB">
		/// Private Sub RadUpload1_ValidatingFile(ByVal sender As Object, ByVal e As WebControls.ValidateFileEventArgs) Handles RadUpload1.ValidatingFile
		///     If e.UploadedFile.GetExtension.ToLower() = ".zip" Then
		///         'The zip files are not allowed for upload
		///         e.IsValid = False
		///     End If
		/// End Sub
		///     </code>
		/// 	<code lang="CS">
		/// private void RadUpload1_ValidatingFile(object sender, ValidateFileEventArgs e)
		/// {
		///     if (e.UploadedFile.GetExtension().ToLower() == ".zip")
		///     {
		///         //The zip files are not allowed for upload
		///         e.IsValid = false;
		///     }
		/// }
		///     </code>
		/// </example>
		// Token: 0x17005323 RID: 21283
		// (get) Token: 0x06011082 RID: 69762 RVA: 0x003C27B4 File Offset: 0x003C09B4
		// (set) Token: 0x06011083 RID: 69763 RVA: 0x003C27BC File Offset: 0x003C09BC
		public bool IsValid
		{
			get
			{
				return this._isValid;
			}
			set
			{
				this._isValid = value;
			}
		}

		/// <summary>
		/// Gets or sets whether the internal validation should continue validating the file
		/// specified by the <see cref="T:Telerik.Web.UI.UploadedFile">UploadedFile</see> property.
		/// </summary>
		/// <value>
		/// 	<strong>false</strong> to indicate that the internal validation should validate
		/// the file specified by the <see cref="T:Telerik.Web.UI.UploadedFile">UploadedFile</see> property; otherwise,
		/// <b>true</b>
		/// </value>
		/// <remarks>
		/// Once your validation routine finishes, use the <b>SkipInternalValidation</b>
		/// property to skip the internal validation provided by the <see cref="T:Telerik.Web.UI.RadUpload">RadUpload</see>
		/// control.
		/// </remarks>
		/// <example>
		///     This example demonstrates how to implement custom validation for specific file type.
		///
		///     <code lang="VB">
		/// Private Sub RadUpload1_ValidatingFile(ByVal sender As Object, ByVal e As WebControls.ValidateFileEventArgs) Handles RadUpload1.ValidatingFile
		///     If e.UploadedFile.GetExtension.ToLower = ".zip" Then
		///         Dim maxZipFileSize As Integer = 10000000 '~10MB
		///         If e.UploadedFile.ContentLength &gt; maxZipFileSize Then
		///             e.IsValid = False
		///         End If
		///         'The zip files are not validated for file size, extension and mime type
		///         e.SkipInternalValidation = True
		///     End If
		/// End Sub
		///     </code>
		/// 	<code lang="CS">
		/// private void RadUpload1_ValidatingFile(object sender, ValidateFileEventArgs e)
		/// {
		///     if (e.UploadedFile.GetExtension().ToLower() == ".zip")
		///     {
		///         int maxZipFileSize = 10000000; //~10MB
		///         if (e.UploadedFile.ContentLength &gt; maxZipFileSize)
		///         {
		///             e.IsValid = false;
		///         }
		///         //The zip files are not validated for file size, extension and content type
		///         e.SkipInternalValidation = true;
		///     }
		/// }
		///     </code>
		/// </example>
		/// <seealso cref="P:Telerik.Web.UI.RadUpload.MaxFileSize">MaxFileSize Property (Telerik.WebControls.RadUpload)</seealso>
		/// <seealso cref="P:Telerik.Web.UI.RadUpload.AllowedMimeTypes">AllowedMimeTypes Property (Telerik.WebControls.RadUpload)</seealso>
		/// <seealso cref="P:Telerik.Web.UI.RadUpload.AllowedFileExtensions">AllowedFileExtensions Property (Telerik.WebControls.RadUpload)</seealso>
		// Token: 0x17005324 RID: 21284
		// (get) Token: 0x06011084 RID: 69764 RVA: 0x003C27C5 File Offset: 0x003C09C5
		// (set) Token: 0x06011085 RID: 69765 RVA: 0x003C27CD File Offset: 0x003C09CD
		public bool SkipInternalValidation
		{
			get
			{
				return this._skipInternalValidation;
			}
			set
			{
				this._skipInternalValidation = value;
			}
		}

		// Token: 0x06011086 RID: 69766 RVA: 0x003C27D6 File Offset: 0x003C09D6
		internal ValidateFileEventArgs(UploadedFile uploadedFile)
			: base(uploadedFile)
		{
			this._isValid = true;
			this._skipInternalValidation = false;
		}

		// Token: 0x04004C2F RID: 19503
		private bool _isValid;

		// Token: 0x04004C30 RID: 19504
		private bool _skipInternalValidation;
	}
}
