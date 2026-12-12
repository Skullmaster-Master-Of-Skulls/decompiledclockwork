using System;
using System.Collections;

namespace Telerik.Web.UI
{
	/// <summary>Provides access to and organizes files uploaded by a client.</summary>
	/// <remarks>
	/// Clients encode files and transmit them in the content body using multipart MIME
	/// format with an HTTP <b>Content-Type</b> header of <b>multipart/form-data</b>. RadUpload
	/// extracts the encoded file(s) from the content body into individual members of an
	/// <b>UploadedFileCollection</b>. Methods and properties of the
	/// <strong>UploadedFile</strong> class provide access to the contents and properties of
	/// each file.
	/// </remarks>
	// Token: 0x0200134D RID: 4941
	public sealed class UploadedFileCollection : CollectionBase
	{
		/// <summary>
		/// 	<para>Gets an individual <strong>UploadedFile</strong> object from the file
		///     collection.</para>
		/// 	<para>In C#, this property is the indexer for the
		///     <strong>UploadedFileCollection</strong> class.</para>
		/// </summary>
		/// <value>The <strong>UploadedFile</strong> specified by <i>index.</i></value>
		/// <example>
		///     The following example retrieves the first file object (index = 0) from the
		///     collection sent by the client and retrieves the name of the actual file represented
		///     by the object. 
		///     <code lang="VB">
		/// Dim MyUploadedFile As UploadedFile = RadUpload1.UploadedFiles(0)
		/// Dim MyFileName As String = UploadedFile.FileName
		///     </code>
		/// 	<code lang="CS">
		/// HttpPostedFile MyUploadedFile = RadUpload1.UploadedFiles[0];
		/// String MyFileName = MyUploadedFile.FileName;
		///     </code>
		/// </example>
		/// <seealso cref="T:Telerik.Web.UI.UploadedFile">UploadedFile Class</seealso>
		/// <param name="index">The index of the item to get from the file collection.</param>
		// Token: 0x17004263 RID: 16995
		public UploadedFile this[int index]
		{
			get
			{
				return (UploadedFile)base.InnerList[index];
			}
		}

		// Token: 0x17004264 RID: 16996
		public UploadedFile this[string id]
		{
			get
			{
				foreach (object obj in base.InnerList)
				{
					UploadedFile uploadedFile = (UploadedFile)obj;
					if (uploadedFile.InputFieldName == id)
					{
						return uploadedFile;
					}
				}
				return null;
			}
		}

		// Token: 0x0600CE71 RID: 52849 RVA: 0x002DEA74 File Offset: 0x002DCC74
		internal UploadedFile Add(UploadedFile obj)
		{
			base.InnerList.Add(obj);
			return obj;
		}

		// Token: 0x0600CE72 RID: 52850 RVA: 0x002DEA84 File Offset: 0x002DCC84
		internal UploadedFile Remove(UploadedFile obj)
		{
			foreach (object obj2 in base.InnerList)
			{
				UploadedFile uploadedFile = (UploadedFile)obj2;
				if (uploadedFile == obj)
				{
					base.InnerList.Remove(obj);
					break;
				}
			}
			return obj;
		}

		// Token: 0x0600CE73 RID: 52851 RVA: 0x002DEAEC File Offset: 0x002DCCEC
		internal UploadedFileCollection()
		{
		}
	}
}
