using System;
using System.IO;
using System.Web.Configuration;

namespace System.Web
{
	/// <summary>Provides access to individual files that have been uploaded by a client.</summary>
	// Token: 0x020000A9 RID: 169
	public sealed class HttpPostedFile
	{
		// Token: 0x06000A68 RID: 2664 RVA: 0x00017E58 File Offset: 0x00016058
		internal HttpPostedFile(string filename, string contentType, HttpInputStream stream)
		{
			this._filename = filename;
			this._contentType = contentType;
			this._stream = stream;
		}

		/// <summary>Gets the fully qualified name of the file on the client.</summary>
		/// <returns>The name of the client's file, including the directory path.</returns>
		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06000A69 RID: 2665 RVA: 0x00017E75 File Offset: 0x00016075
		public string FileName
		{
			get
			{
				return this._filename;
			}
		}

		/// <summary>Gets the MIME content type of a file sent by a client.</summary>
		/// <returns>The MIME content type of the uploaded file.</returns>
		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06000A6A RID: 2666 RVA: 0x00017E7D File Offset: 0x0001607D
		public string ContentType
		{
			get
			{
				return this._contentType;
			}
		}

		/// <summary>Gets the size of an uploaded file, in bytes.</summary>
		/// <returns>The file length, in bytes.</returns>
		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06000A6B RID: 2667 RVA: 0x00017E85 File Offset: 0x00016085
		public int ContentLength
		{
			get
			{
				return (int)this._stream.Length;
			}
		}

		/// <summary>Gets a <see cref="T:System.IO.Stream" /> object that points to an uploaded file to prepare for reading the contents of the file.</summary>
		/// <returns>A <see cref="T:System.IO.Stream" /> pointing to a file.</returns>
		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06000A6C RID: 2668 RVA: 0x00017E93 File Offset: 0x00016093
		public Stream InputStream
		{
			get
			{
				return this._stream;
			}
		}

		/// <summary>Saves the contents of an uploaded file.</summary>
		/// <param name="filename">The name of the saved file. </param>
		/// <exception cref="T:System.Web.HttpException">The <see cref="P:System.Web.Configuration.HttpRuntimeSection.RequireRootedSaveAsPath" /> property of the <see cref="T:System.Web.Configuration.HttpRuntimeSection" /> object is set to <see langword="true" />, but <paramref name="filename" /> is not an absolute path.</exception>
		// Token: 0x06000A6D RID: 2669 RVA: 0x00017E9C File Offset: 0x0001609C
		public void SaveAs(string filename)
		{
			if (!Path.IsPathRooted(filename))
			{
				HttpRuntimeSection httpRuntime = RuntimeConfig.GetConfig().HttpRuntime;
				if (httpRuntime.RequireRootedSaveAsPath)
				{
					throw new HttpException(SR.GetString("SaveAs_requires_rooted_path", new object[] { filename }));
				}
			}
			FileStream fileStream = new FileStream(filename, FileMode.Create);
			try
			{
				this._stream.WriteTo(fileStream);
				fileStream.Flush();
			}
			finally
			{
				fileStream.Close();
			}
		}

		// Token: 0x040003C8 RID: 968
		private string _filename;

		// Token: 0x040003C9 RID: 969
		private string _contentType;

		// Token: 0x040003CA RID: 970
		private HttpInputStream _stream;
	}
}
