using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Web;

namespace Telerik.Web.UI.Widgets
{
	/// <summary>
	/// Provides storage independent mechanism for uploading files and 
	/// populating the content of the FileBrowser dialog controls.
	/// </summary>
	// Token: 0x0200132D RID: 4909
	public abstract class FileBrowserContentProvider
	{
		/// <summary>
		/// Creates a new instance of the class. Used internally by FileManager to create instances of the content provider.
		/// </summary>
		/// <param name="context">The current HttpContext.</param>
		/// <param name="searchPatterns">Search patterns for files. Allows wildcards.</param>
		/// <param name="viewPaths">The paths which will be displayed in the FileManager. You can disregard
		/// this value if you have custom mechanism for determining the rights for directory / file displaying.</param>
		/// <param name="uploadPaths">The paths which will allow uploading in the FileManager. You can disregard this
		/// value if you have custom mechanism for determining the rights for uploading.</param>
		/// <param name="deletePaths">The paths which will allow deleting in the dialog. You can disregard this
		/// value if you have custom mechanism for determining the rights for deleting.</param>
		/// <param name="selectedUrl">The selected url in the file browser. The file browser will navigate to the item
		/// which has this url.</param>
		/// <param name="selectedItemTag">The selected tag in the file browser. The file browser will navigate to the
		/// item which has this tag.</param>
		// Token: 0x0600CCFF RID: 52479 RVA: 0x002DAD73 File Offset: 0x002D8F73
		protected FileBrowserContentProvider(HttpContext context, string[] searchPatterns, string[] viewPaths, string[] uploadPaths, string[] deletePaths, string selectedUrl, string selectedItemTag)
			: this()
		{
			this._context = context;
			this._searchPatterns = searchPatterns;
			this._viewPaths = viewPaths;
			this._uploadPaths = uploadPaths;
			this._deletePaths = deletePaths;
			this._selectedUrl = selectedUrl;
			this._selectedItemTag = selectedItemTag;
		}

		/// <summary>
		/// Normalizes paths that contain parent references - /..
		/// </summary>
		/// <param name="path">The path that will be normalized</param>
		/// <returns>The normalized path that now points directly to its target</returns>
		// Token: 0x0600CD00 RID: 52480 RVA: 0x002DADB0 File Offset: 0x002D8FB0
		public string NormalizeRelativePath(string path)
		{
			FilePath filePath = new FilePath(this.PathSeparator);
			return filePath.NormalizeRelativePath(path);
		}

		/// <summary>
		/// Resolves a root directory with the given path in list mode.
		/// </summary>
		/// <param name="path">The virtual path of the directory.</param>
		/// <returns>A DirectoryItem array, containing the root directory and all child directories.</returns>
		// Token: 0x0600CD01 RID: 52481 RVA: 0x002DADD0 File Offset: 0x002D8FD0
		[Obsolete("This method is no longer used. Only Tree display mode is supported.")]
		public virtual DirectoryItem[] ResolveRootDirectoryAsList(string path)
		{
			return null;
		}

		/// <summary>
		/// Resolves a root directory with the given path in tree mode. This method populates the Directories collection in the returned <see cref="T:Telerik.Web.UI.Widgets.DirectoryItem">DirectoryItem</see>
		/// </summary>
		/// <param name="path">The virtual path of the directory.</param>
		/// <returns>A DirectoryItem, containing the root directory.</returns>
		// Token: 0x0600CD02 RID: 52482
		public abstract DirectoryItem ResolveRootDirectoryAsTree(string path);

		/// <summary>
		/// Resolves a directory with the given path. This method populates the Files collection in the returned <see cref="T:Telerik.Web.UI.Widgets.DirectoryItem">DirectoryItem</see>
		/// </summary>
		/// <param name="path">The virtual path of the directory.</param>
		/// <returns>A DirectoryItem, containing the directory.</returns>
		/// <remarks>
		/// Used mainly in the Ajax calls.
		/// </remarks>
		// Token: 0x0600CD03 RID: 52483
		public abstract DirectoryItem ResolveDirectory(string path);

		/// <summary>
		/// Get the name of the file with the given url.
		/// </summary>
		/// <param name="url">The url of the file.</param>
		/// <returns>String containing the file name.</returns>
		// Token: 0x0600CD04 RID: 52484
		public abstract string GetFileName(string url);

		/// <summary>
		/// Gets the virtual path of the item with the given url.
		/// </summary>
		/// <param name="url">The url of the item.</param>
		/// <returns>String containing the path of the item.</returns>
		// Token: 0x0600CD05 RID: 52485
		public abstract string GetPath(string url);

		/// <summary>
		/// Gets a read only Stream for accessing the file item with the given url.
		/// </summary>
		/// <param name="url">The url of the file.</param>
		/// <returns>Stream for accessing the contents of the file item with the given url.</returns>
		// Token: 0x0600CD06 RID: 52486
		public abstract Stream GetFile(string url);

		/// <summary>
		/// Stores an image with the given url and image format.
		/// </summary>
		/// <param name="bitmap">The Bitmap object to be stored.</param>
		/// <param name="url">The url of the bitmap.</param>
		/// <param name="format">The image format of the bitmap.</param>
		/// <returns>string.Empty when the operation was successful; otherwise an error message token.</returns>
		/// <remarks>
		/// Used when creating thumbnails in the ImageManager dialog.
		/// </remarks>
		// Token: 0x0600CD07 RID: 52487
		public abstract string StoreBitmap(Bitmap bitmap, string url, ImageFormat format);

		/// <summary>
		/// Creates a file item from a HttpPostedFile to the given path with the given name.
		/// </summary>
		/// <param name="file">The uploaded HttpPostedFile to store.</param>
		/// <param name="path">The virtual path where the file item should be created.</param>
		/// <param name="name">The name of the file item.</param>
		/// <param name="arguments">Additional values to be stored such as Description, DisplayName, etc.</param>
		/// <returns>String containing the full virtual path (including the file name) of the file item.</returns>
		/// <remarks>
		/// The default FileUploader control does not include the arguments parameter. If you need additional arguments
		/// you should create your own FileUploader control.
		/// </remarks>
		// Token: 0x0600CD08 RID: 52488 RVA: 0x002DADD3 File Offset: 0x002D8FD3
		[Obsolete("Please use the other overload of StoreFile()")]
		public virtual string StoreFile(HttpPostedFile file, string path, string name, params string[] arguments)
		{
			return string.Empty;
		}

		/// <summary>
		/// Creates a file item from a Telerik.Web.UI.UploadedFile in the given path with the given name.
		/// </summary>
		/// <param name="file">The UploadedFile instance to store.</param>
		/// <param name="path">The virtual path where the file item should be created.</param>
		/// <param name="name">The name of the file item.</param>
		/// <param name="arguments">Additional values to be stored such as Description, DisplayName, etc.</param>
		/// <returns>String containing the full virtual path (including the file name) of the file item.</returns>
		/// <remarks>
		/// The default FileUploader control does not include the arguments parameter. If you need additional arguments
		/// you should create your own FileUploader control.
		/// </remarks>
		// Token: 0x0600CD09 RID: 52489
		public abstract string StoreFile(UploadedFile file, string path, string name, params string[] arguments);

		/// <summary>
		/// Deletes the file item with the given virtual path.
		/// </summary>
		/// <param name="path">The virtual path of the file item.</param>
		/// <returns>string.Empty when the operation was successful; otherwise an error message token.</returns>
		// Token: 0x0600CD0A RID: 52490
		public abstract string DeleteFile(string path);

		/// <summary>
		/// Deletes the directory item with the given virtual path.
		/// </summary>
		/// <param name="path">The virtual path of the directory item.</param>
		/// <returns>string.Empty when the operation was successful; otherwise an error message token.</returns>
		// Token: 0x0600CD0B RID: 52491
		public abstract string DeleteDirectory(string path);

		/// <summary>
		/// Creates a directory item in the given path with the given name.
		/// </summary>
		/// <param name="path">The path where the directory item should be created.</param>
		/// <param name="name">The name of the new directory item.</param>
		/// <returns>string.Empty when the operation was successful; otherwise an error message token.</returns>
		// Token: 0x0600CD0C RID: 52492
		public abstract string CreateDirectory(string path, string name);

		/// <summary>
		/// Moves a file from a one virtual path to a new one. This method can also be used for renaming items.
		/// </summary>
		/// <param name="path">old virtual location</param>
		/// <param name="newPath">new virtual location</param>
		/// <returns>string.Empty when the operation was successful; otherwise an error message token.</returns>
		// Token: 0x0600CD0D RID: 52493 RVA: 0x002DADDA File Offset: 0x002D8FDA
		public virtual string MoveFile(string path, string newPath)
		{
			return string.Empty;
		}

		/// <summary>
		/// Moves a directory from a one virtual path to a new one. This method can also be used for renaming items.
		/// </summary>
		/// <param name="path">old virtual location</param>
		/// <param name="newPath">new virtual location</param>
		/// <returns>string.Empty when the operation was successful; otherwise an error message token.</returns>
		// Token: 0x0600CD0E RID: 52494 RVA: 0x002DADE1 File Offset: 0x002D8FE1
		public virtual string MoveDirectory(string path, string newPath)
		{
			return string.Empty;
		}

		/// <summary>
		/// Copies a file from a one virtual path to a new one.
		/// </summary>
		/// <param name="path">old virtual location</param>
		/// <param name="newPath">new virtual location</param>
		/// <returns>string.Empty when the operation was successful; otherwise an error message token.</returns>
		// Token: 0x0600CD0F RID: 52495 RVA: 0x002DADE8 File Offset: 0x002D8FE8
		public virtual string CopyFile(string path, string newPath)
		{
			return string.Empty;
		}

		/// <summary>
		/// Copies a directory from a one virtual path to a new one
		/// </summary>
		/// <param name="path">old virtual location</param>
		/// <param name="newPath">new virtual location</param>
		/// <returns>string.Empty when the operation was successful; otherwise an error message token.</returns>
		// Token: 0x0600CD10 RID: 52496 RVA: 0x002DADEF File Offset: 0x002D8FEF
		public virtual string CopyDirectory(string path, string newPath)
		{
			return string.Empty;
		}

		// Token: 0x0600CD11 RID: 52497 RVA: 0x002DADF8 File Offset: 0x002D8FF8
		public virtual FileItem GetFileItem(string path)
		{
			string path2 = this.GetPath(path);
			DirectoryItem directoryItem = this.ResolveDirectory(path2);
			if (directoryItem != null)
			{
				foreach (FileItem fileItem in directoryItem.Files)
				{
					if (path.EndsWith(fileItem.Name))
					{
						return fileItem;
					}
				}
			}
			return null;
		}

		// Token: 0x0600CD12 RID: 52498 RVA: 0x002DAE50 File Offset: 0x002D9050
		public FileBrowserRoot ResolveViewPaths()
		{
			ArrayList arrayList = new ArrayList();
			foreach (string text in this.ViewPaths)
			{
				DirectoryItem directoryItem = this.ResolveRootDirectoryAsTree(text);
				if (directoryItem != null)
				{
					arrayList.Add(directoryItem);
				}
			}
			return new FileBrowserRoot((DirectoryItem[])arrayList.ToArray(typeof(DirectoryItem)));
		}

		/// <summary>
		/// Gets a value indicating whether the ContentProvider can create directory items or not. The visibility of the 
		/// Create New Directory icon is controlled by the value of this property.
		/// </summary>
		// Token: 0x170041EE RID: 16878
		// (get) Token: 0x0600CD13 RID: 52499 RVA: 0x002DAEAE File Offset: 0x002D90AE
		public virtual bool CanCreateDirectory
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// The HttpContext object, set in the constructor of the class.
		/// </summary>
		// Token: 0x170041EF RID: 16879
		// (get) Token: 0x0600CD14 RID: 52500 RVA: 0x002DAEB1 File Offset: 0x002D90B1
		protected HttpContext Context
		{
			get
			{
				return this._context;
			}
		}

		/// <summary>
		/// Gets or sets the url of the selected item. The file browser will navigate to the item
		/// which has this url.
		/// </summary>
		// Token: 0x170041F0 RID: 16880
		// (get) Token: 0x0600CD15 RID: 52501 RVA: 0x002DAEB9 File Offset: 0x002D90B9
		// (set) Token: 0x0600CD16 RID: 52502 RVA: 0x002DAEC1 File Offset: 0x002D90C1
		protected string SelectedUrl
		{
			get
			{
				return this._selectedUrl;
			}
			set
			{
				this._selectedUrl = value;
			}
		}

		/// <summary>
		/// Gets or sets the tag of the selected item. The file browser will navigate to the item
		/// which has this tag. Used mainly in Database content providers, where the file items have
		/// special url for accessing.
		/// </summary>
		// Token: 0x170041F1 RID: 16881
		// (get) Token: 0x0600CD17 RID: 52503 RVA: 0x002DAECA File Offset: 0x002D90CA
		// (set) Token: 0x0600CD18 RID: 52504 RVA: 0x002DAED2 File Offset: 0x002D90D2
		[Obsolete("This property is no longer used")]
		protected string SelectedItemTag
		{
			get
			{
				return this._selectedItemTag;
			}
			set
			{
				this._selectedItemTag = value;
			}
		}

		/// <summary>
		/// Gets the search patterns for the file items to be displayed in the FileBrowser control. This property
		/// is set in the constructor of the class. Supports wildcards.
		/// </summary>
		// Token: 0x170041F2 RID: 16882
		// (get) Token: 0x0600CD19 RID: 52505 RVA: 0x002DAEDB File Offset: 0x002D90DB
		protected string[] SearchPatterns
		{
			get
			{
				return this._searchPatterns;
			}
		}

		/// <summary>
		/// Gets the paths which will be displayed in the dialog. This is passed by RadEditor and is 
		/// one of the values of ImagesPaths, DocumentsPaths, MediaPaths, FlashPaths, TemplatesPaths properties. 
		/// You can disregard this value if you have custom mechanism for determining the rights for 
		/// directory / file displaying.
		/// </summary>
		// Token: 0x170041F3 RID: 16883
		// (get) Token: 0x0600CD1A RID: 52506 RVA: 0x002DAEE3 File Offset: 0x002D90E3
		protected string[] ViewPaths
		{
			get
			{
				return this._viewPaths;
			}
		}

		/// <summary>
		/// Gets the paths which will allow uploading in the dialog. This is passed by RadEditor and is 
		/// one of the values of UploadImagesPaths, UploadDocumentsPaths, UploadMediaPaths, UploadFlashPaths, 
		/// UploadTemplatesPaths properties. You can disregard this value if you have custom mechanism for determining the rights
		/// for uploading.
		/// </summary>
		// Token: 0x170041F4 RID: 16884
		// (get) Token: 0x0600CD1B RID: 52507 RVA: 0x002DAEEB File Offset: 0x002D90EB
		protected string[] UploadPaths
		{
			get
			{
				return this._uploadPaths;
			}
		}

		/// <summary>
		/// The paths which will allow deleting in the dialog. This is passed by RadEditor and is 
		/// one of the values of DeleteImagesPaths, DeleteDocumentsPaths, DeleteMediaPaths, DeleteFlashPaths, 
		/// DeleteTemplatesPaths properties. You can disregard this value if you have custom mechanism for determining the rights
		/// for deleting.
		/// </summary>
		// Token: 0x170041F5 RID: 16885
		// (get) Token: 0x0600CD1C RID: 52508 RVA: 0x002DAEF3 File Offset: 0x002D90F3
		protected string[] DeletePaths
		{
			get
			{
				return this._deletePaths;
			}
		}

		/// <summary>
		/// Removes the protocol and the server names from the given url.
		/// </summary>
		/// <param name="url">Fully qualified url to a file or directory item.</param>
		/// <returns>The root based absolute path.</returns>
		/// <remarks>
		/// <p>
		/// Url: http://www.myserver.com/myapp/mydirectory/myfile
		/// Result: /myapp/mydirectory/myfile
		/// </p>
		/// <p>
		/// Url: www.myserver.com/myapp/mydirectory/myfile
		/// Result: /myapp/mydirectory/myfile
		/// </p>
		/// </remarks>
		// Token: 0x0600CD1D RID: 52509 RVA: 0x002DAEFC File Offset: 0x002D90FC
		public static string RemoveProtocolNameAndServerName(string url)
		{
			int num = url.IndexOf("//", StringComparison.OrdinalIgnoreCase);
			if (num >= 0)
			{
				num = url.IndexOf("/", num + 2, StringComparison.OrdinalIgnoreCase);
				if (num >= 0)
				{
					return url.Substring(num);
				}
			}
			return url;
		}

		// Token: 0x0600CD1E RID: 52510 RVA: 0x002DAF38 File Offset: 0x002D9138
		private bool CheckPermissionsInternal(string folderPath, PathPermissions permToCheck)
		{
			folderPath = folderPath.TrimEnd(new char[] { this.PathSeparator }) + this.PathSeparator;
			folderPath = this.NormalizeRelativePath(folderPath);
			string[] array;
			if ((permToCheck & PathPermissions.Upload) != (PathPermissions)0)
			{
				array = this.UploadPaths;
			}
			else if ((permToCheck & PathPermissions.Delete) != (PathPermissions)0)
			{
				array = this.DeletePaths;
			}
			else
			{
				array = this.ViewPaths;
			}
			foreach (string text in array)
			{
				if (!string.IsNullOrEmpty(text) && folderPath.StartsWith(text, StringComparison.OrdinalIgnoreCase))
				{
					string text2 = text.TrimEnd(new char[] { this.PathSeparator });
					bool flag;
					if (text2.Length == 0)
					{
						flag = true;
					}
					else
					{
						if (folderPath.Length <= text2.Length || folderPath[text2.Length] != this.PathSeparator)
						{
							goto IL_00C5;
						}
						flag = true;
					}
					return flag;
				}
				IL_00C5:;
			}
			return false;
		}

		/// <summary>
		/// Checks if the current configuration allows reading from the specified folder
		/// </summary>
		/// <param name="folderPath">The virtual path that will be checked</param>
		/// <returns>True if reading is allowed, otherwise false</returns>
		// Token: 0x0600CD1F RID: 52511 RVA: 0x002DB01B File Offset: 0x002D921B
		public virtual bool CheckReadPermissions(string folderPath)
		{
			return this.CheckPermissionsInternal(folderPath, PathPermissions.Read);
		}

		/// <summary>
		/// Checks if the current configuration allows deleting from the specified folder
		/// </summary>
		/// <param name="folderPath">the virtual path that will be checked</param>
		/// <returns>true if deleting is allowed, otherwise false</returns>
		// Token: 0x0600CD20 RID: 52512 RVA: 0x002DB025 File Offset: 0x002D9225
		public virtual bool CheckDeletePermissions(string folderPath)
		{
			return this.CheckPermissionsInternal(folderPath, PathPermissions.Delete);
		}

		/// <summary>
		/// Checks if the current configuration allows writing (uploading) to the specified folder
		/// </summary>
		/// <param name="folderPath">the virtual path that will be checked</param>
		/// <returns>true if writing is allowed, otherwise false</returns>
		// Token: 0x0600CD21 RID: 52513 RVA: 0x002DB02F File Offset: 0x002D922F
		public virtual bool CheckWritePermissions(string folderPath)
		{
			return this.CheckPermissionsInternal(folderPath, PathPermissions.Upload);
		}

		/// <summary>
		/// The character, used to separate parts of the virtual path (e.g. '/' is the path separator in /path1/path2/file)
		/// </summary>
		// Token: 0x170041F6 RID: 16886
		// (get) Token: 0x0600CD22 RID: 52514 RVA: 0x002DB039 File Offset: 0x002D9239
		public virtual char PathSeparator
		{
			get
			{
				return '/';
			}
		}

		// Token: 0x0600CD23 RID: 52515 RVA: 0x002DB03D File Offset: 0x002D923D
		protected FileBrowserContentProvider()
		{
		}

		// Token: 0x040036A7 RID: 13991
		private readonly HttpContext _context;

		// Token: 0x040036A8 RID: 13992
		private readonly string[] _searchPatterns;

		// Token: 0x040036A9 RID: 13993
		private readonly string[] _viewPaths;

		// Token: 0x040036AA RID: 13994
		private readonly string[] _uploadPaths;

		// Token: 0x040036AB RID: 13995
		private readonly string[] _deletePaths;

		// Token: 0x040036AC RID: 13996
		private string _selectedUrl = string.Empty;

		// Token: 0x040036AD RID: 13997
		private string _selectedItemTag = string.Empty;
	}
}
