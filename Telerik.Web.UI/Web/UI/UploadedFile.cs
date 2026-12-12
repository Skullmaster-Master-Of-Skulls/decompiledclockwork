using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Web;

namespace Telerik.Web.UI
{
	/// <summary>
	/// 	<para>Provides a way to access individual files that have been uploaded by a client
	///     via a <strong>RadUpload</strong> control.</para>
	/// </summary>
	/// <remarks>
	/// 	<para>The <strong>UploadedFileCollection</strong> class provides access to all
	///     files uploaded from a client via single RadUpload instance as a file collection.
	///     <b>UploadedFile</b> provides properties and methods to get information on an
	///     individual file and to read and save the file. Files are uploaded in MIME
	///     multipart/form-data format and are <strong>NOT</strong> buffered in the server
	///     memory if the <strong>RadUploadModule</strong> is used.</para>
	/// 	<para>The <strong>RadUpload</strong> control must be used to select and upload
	///     files from a client.</para>
	/// 	<para>You can specify the maximum allowable upload file size in a machine.config or
	///     Web.config configuration file in the <b>maxRequestLength</b> attribute of the
	///     &lt;httpRuntime&gt; Element element.</para>
	/// </remarks>
	/// <example>
	///     Set the maximum allowable upload file size to 1000kB
	///     <code lang="VB">
	/// &lt;httpRuntime maxRequestLength="1000" /&gt;
	///     </code>
	/// 	<code lang="CS">
	/// &lt;httpRuntime maxRequestLength="1000" /&gt;
	///     </code>
	/// </example>
	// Token: 0x02000070 RID: 112
	public abstract class UploadedFile
	{
		/// <summary>Gets the size in bytes of an uploaded file.</summary>
		/// <value>The length of the file.</value>
		/// <example>
		///     This example validates the file size of an uploaded file. 
		///     <code lang="CS">
		/// bool isValid = true;
		/// if (file.ContentLength &gt; MaxFileSize)
		/// {
		///     isValid = false;
		/// }
		///     </code>
		/// 	<code lang="VB">
		/// Dim isValid As Boolean = True;
		/// If file.ContentLength &gt; MaxFileSize Then
		///     isValid = False;
		/// End If
		///     </code>
		/// </example>
		// Token: 0x170001AA RID: 426
		// (get) Token: 0x0600047B RID: 1147
		public abstract long ContentLength { get; }

		/// <summary>
		/// Gets the last modified date of the uploaded file.
		/// </summary>
		/// <remarks>The property is available only in RadAsyncUpload control when FileApi module is used</remarks>
		/// <value>
		/// Last modified date of the uploaded file.
		/// </value>
		// Token: 0x170001AB RID: 427
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x0000BA04 File Offset: 0x00009C04
		// (set) Token: 0x0600047D RID: 1149 RVA: 0x0000BA0C File Offset: 0x00009C0C
		public DateTime LastModifiedDate { get; internal set; }

		/// <summary>Gets the MIME content type of a file sent by a client.</summary>
		/// <value>The MIME content type of the uploaded file.</value>
		/// <example>
		///     The following example loops through all the files in the uploaded files collection
		///     and takes action when the MIME type of a file is <b>US-ASCII</b> . 
		///     <code lang="VB" title="1">
		/// Dim Loop1 As Integer
		///  Dim MyFileCollection As UploadedFileCollection = RadUpload1.UploadedFiles
		///
		///  For Loop1 = 0 To MyFileCollection.Count - 1
		///     If MyFileCollection(Loop1).ContentType = "video/mpeg" Then
		///        '...
		///     End If
		///  Next Loop1
		///     </code>
		/// 	<code lang="CS" title="2">
		/// UploadedFileCollection MyFileCollection = RadUpload1.UploadedFiles;
		///
		///  for (int Loop1 = 0; Loop1 &lt; MyFileCollection.Count; Loop1++)
		///  {
		///     if (MyFileCollection[Loop1].ContentType == "video/mpeg")
		///     {
		///        //...
		///     }
		///  }
		///     </code>
		/// </example>
		// Token: 0x170001AC RID: 428
		// (get) Token: 0x0600047E RID: 1150
		public abstract string ContentType { get; }

		/// <summary>
		/// Gets the fully-qualified name of the file on the client's computer (for example
		/// "C:\MyFiles\Test.txt").
		/// </summary>
		/// <value>A string containing the fully-qualified name of the file on the client's computer.</value>
		/// <example>
		///     The following example assigns the name of an uploaded file (the first file in the
		///     file collection) to a string variable. 
		///     <code lang="CS">
		/// UploadedFile MyUploadedFile = RadUpload1.UploadedFiles[0];
		/// string MyFileName = MyUploadedFile.FileName;
		///     </code>
		/// 	<code lang="VB">
		/// Dim MyUploadedFile As UploadedFile = RadUpload1.UploadedFiles(0)
		/// Dim MyFileName As String = MyUploadedFile.FileName
		///     </code>
		/// </example>
		// Token: 0x170001AD RID: 429
		// (get) Token: 0x0600047F RID: 1151
		// (set) Token: 0x06000480 RID: 1152
		public abstract string FileName { get; internal set; }

		/// <summary>
		/// Gets a Stream object which points to the uploaded file to prepare for reading the contents of the file.
		/// </summary>
		/// <value>
		/// A Stream pointing to the file.
		/// </value>
		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000481 RID: 1153
		public abstract Stream InputStream { get; }

		/// <summary>
		/// Returns the name and extension of the file on the client's computer.
		/// </summary>
		/// <value>
		/// A string consisting of the characters after the last directory character in file name on the client's computer.
		/// </value>
		/// <remarks>
		/// The separator characters used to determine the start of the 
		/// file name are DirectorySeparatorChar and AltDirectorySeparatorChar.
		/// </remarks>
		// Token: 0x06000482 RID: 1154 RVA: 0x0000BA15 File Offset: 0x00009C15
		public string GetName()
		{
			return Path.GetFileName(this.FileName);
		}

		/// <summary>
		/// Returns the name of the file on the client's computer without the extension.
		/// </summary>
		/// <value>
		/// A string containing the name of the file on the client's computer without the extension.
		/// </value>
		/// <remarks>
		/// A string containing the string returned by GetFileName, minus the last period (.) and all characters following it.
		/// </remarks>
		// Token: 0x06000483 RID: 1155 RVA: 0x0000BA22 File Offset: 0x00009C22
		public string GetNameWithoutExtension()
		{
			return Path.GetFileNameWithoutExtension(this.FileName);
		}

		/// <summary>
		/// Returns the extension of the file on the client's computer.
		/// </summary>
		/// <value>
		/// A string containing the extension of the file including the ".". If the file name does not have 
		/// extension information, GetExtension returns string.Empty.
		/// </value>
		/// <remarks>
		/// The extension of the file name is obtained by searching it for a period (.), starting with the last character 
		/// and continuing toward the start. If a period is found before a DirectorySeparatorChar or AltDirectorySeparatorChar 
		/// character, the returned string contains the period and the characters after it; otherwise, string.Empty is returned.
		/// </remarks>
		// Token: 0x06000484 RID: 1156 RVA: 0x0000BA2F File Offset: 0x00009C2F
		public string GetExtension()
		{
			return Path.GetExtension(this.FileName);
		}

		/// <summary>
		/// Returns the value of a custom field.
		/// </summary>
		/// <value>
		/// A string containing the value of the custom field with name <strong>fieldName</strong>
		/// </value>
		/// <param name="fieldName">The name of the field which value will be retrieved</param>
		/// <returns>Check the general help for more information and an example.</returns>
		// Token: 0x06000485 RID: 1157 RVA: 0x0000BA3C File Offset: 0x00009C3C
		public virtual string GetFieldValue(string fieldName)
		{
			Regex regex = new Regex("^([\\w\\d]+)file(\\d+)$");
			string text = regex.Replace(this.InputFieldName, string.Format("$1{0}$2", fieldName));
			return HttpContext.Current.Request.Form[text];
		}

		/// <summary>
		/// Returns the checked state of a custom field.
		/// </summary>
		/// <value>
		/// A string containing the checked state of the custom field with name <strong>fieldName</strong>
		/// </value>
		/// <param name="fieldName">The name of the field which checked state will be retrieved</param>
		/// <returns>Check the general help for more information and an example.</returns>
		// Token: 0x06000486 RID: 1158 RVA: 0x0000BA84 File Offset: 0x00009C84
		public bool GetIsFieldChecked(string fieldName)
		{
			string fieldValue = this.GetFieldValue(fieldName);
			return fieldValue != null && fieldValue.Length > 0;
		}

		/// <summary>Saves the contents of an uploaded file.</summary>
		/// <remarks>
		/// 	<para>The maximum allowed uploaded file size is 4MB by default. Maximum file size
		///     can be specified in the machine.config or Web.config configuration files in the
		///     maxRequestLength attribute of the &lt;httpRuntime&gt; element.</para>
		/// 	<para>The ASP.NET process must have proper rights for writing on the folder where
		///     the files are saved.</para>
		/// </remarks>
		/// <example>
		///     The following example saves all the files uploaded by the client to a folder named
		///     "C:\TempFiles" on the Web server's local disk. 
		///     <code lang="VB">
		/// Dim Loop1 As Integer
		/// Dim TempFileName As String
		/// Dim MyFileCollection As UploadedFileCollection = RadUpload1.UploadedFiles
		///
		/// For Loop1 = 0 To MyFileCollection.Count - 1
		///     ' Create a new file name.
		///     TempFileName = "C:\TempFiles\File_" &amp; CStr(Loop1)
		///     ' Save the file.
		///     MyFileCollection(Loop1).SaveAs(TempFileName)
		/// Next Loop1
		///     </code>
		/// 	<code lang="CS">
		/// String TempFileName;
		/// UploadedFileCollection MyFileCollection = RadUpload1.UploadedFiles;
		///
		/// for (int Loop1 = 0; Loop1 &lt; MyFileCollection.Count; Loop1++)
		/// {
		///     // Create a new file name.
		///     TempFileName = "C:\\TempFiles\\File_" + Loop1.ToString();
		///     // Save the file.
		///     MyFileCollection[Loop1].SaveAs(TempFileName);
		/// }
		///     </code>
		/// </example>
		// Token: 0x06000487 RID: 1159 RVA: 0x0000BAA7 File Offset: 0x00009CA7
		public void SaveAs(string fileName)
		{
			this.SaveAs(fileName, true);
		}

		/// <summary>Saves the contents of an uploaded file.</summary>
		/// <remarks>
		/// 	<para>The maximum allowed uploaded file size is 4MB by default. Maximum file size
		///     can be specified in the machine.config or Web.config configuration files in the
		///     maxRequestLength attribute of the &lt;httpRuntime&gt; element.</para>
		/// 	<para>The ASP.NET process must have proper rights for writing on the folder where
		///     the files are saved.</para>
		/// </remarks>
		/// <example>
		///     The following example saves all the files uploaded by the client to a folder named
		///     "C:\TempFiles" on the Web server's local disk. The existing files are overwritten.
		///     <code lang="VB">
		/// Dim Loop1 As Integer
		/// Dim TempFileName As String
		/// Dim ShouldOverwrite As Boolean = True
		/// Dim MyFileCollection As UploadedFileCollection = RadUpload1.UploadedFiles
		///
		/// For Loop1 = 0 To MyFileCollection.Count - 1
		///     ' Create a new file name.
		///     TempFileName = "C:\TempFiles\File_" &amp; CStr(Loop1)
		///     ' Save the file.
		///     MyFileCollection(Loop1).SaveAs(TempFileName, ShouldOverwrite)
		/// Next Loop1
		///     </code>
		/// 	<code lang="CS">
		/// String TempFileName;
		/// bool ShouldOverwrite = true;
		/// UploadedFileCollection MyFileCollection = RadUpload1.UploadedFiles;
		///
		/// for (int Loop1 = 0; Loop1 &lt; MyFileCollection.Count; Loop1++)
		/// {
		///     // Create a new file name.
		///     TempFileName = "C:\\TempFiles\\File_" + Loop1.ToString();
		///     // Save the file.
		///     MyFileCollection[Loop1].SaveAs(TempFileName, ShouldOverwrite);
		/// }
		///     </code>
		/// </example>
		/// <param name="fileName">The name of the saved file.</param>
		/// <param name="overwrite">
		/// 	<strong>true</strong> to allow an existing file to be overwritten; otherwise, <strong>false</strong>.
		/// </param>
		// Token: 0x06000488 RID: 1160
		public abstract void SaveAs(string fileName, bool overwrite);

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000489 RID: 1161
		protected internal abstract string InputFieldName { get; }

		/// <summary>
		/// Creates a UploadedFile instance from HttpPostedFile instance.
		/// </summary>
		/// <param name="inputFieldName">The value of the name attribute of the file input field
		/// 	(equals the UniqueID of the FileUpload control)</param>
		/// <param name="file">The HttpPostedFile instance. Usually, you could get this from a 
		/// ASP:FileUpload control's PostedFile property</param>
		/// <returns></returns>
		// Token: 0x0600048A RID: 1162 RVA: 0x0000BAB1 File Offset: 0x00009CB1
		public static UploadedFile FromHttpPostedFile(string inputFieldName, HttpPostedFile file)
		{
			return new PostedFile(inputFieldName, file);
		}

		/// <summary>
		/// Creates a UploadedFile instance from HttpPostedFile instance.
		/// </summary>
		/// <param name="file">The HttpPostedFile instance. Usually, you could get this from a 
		/// ASP:FileUpload control's PostedFile property</param>
		/// <returns></returns>
		// Token: 0x0600048B RID: 1163 RVA: 0x0000BABA File Offset: 0x00009CBA
		public static UploadedFile FromHttpPostedFile(HttpPostedFile file)
		{
			return new PostedFile(string.Empty, file);
		}
	}
}
