using System;
using System.Security.Permissions;

namespace System.Web.Caching
{
	/// <summary>Represents part of an output-cache entry, stored as a file.</summary>
	// Token: 0x02000881 RID: 2177
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Unrestricted)]
	[Serializable]
	public class FileResponseElement : ResponseElement
	{
		/// <summary>Gets the location of the file that contains data from a <see cref="T:System.Web.Caching.FileResponseElement" /> instance.</summary>
		/// <returns>The fully qualified path of the file.</returns>
		// Token: 0x17001CAF RID: 7343
		// (get) Token: 0x06006689 RID: 26249 RVA: 0x00169302 File Offset: 0x00167502
		public string Path
		{
			get
			{
				return this._path;
			}
		}

		/// <summary>Gets the position in the file where the data from a <see cref="T:System.Web.Caching.FileResponseElement" /> instance starts. </summary>
		/// <returns>The starting point of the data in the file.</returns>
		// Token: 0x17001CB0 RID: 7344
		// (get) Token: 0x0600668A RID: 26250 RVA: 0x0016930A File Offset: 0x0016750A
		public long Offset
		{
			get
			{
				return this._offset;
			}
		}

		/// <summary>Gets the size of the data, starting at the offset that contains the data for a <see cref="T:System.Web.Caching.FileResponseElement" /> instance.</summary>
		/// <returns>The size of the data.</returns>
		// Token: 0x17001CB1 RID: 7345
		// (get) Token: 0x0600668B RID: 26251 RVA: 0x00169312 File Offset: 0x00167512
		public long Length
		{
			get
			{
				return this._length;
			}
		}

		// Token: 0x0600668C RID: 26252 RVA: 0x0016931A File Offset: 0x0016751A
		private FileResponseElement()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Caching.FileResponseElement" /> class. </summary>
		/// <param name="path">The fully qualified path for the file.</param>
		/// <param name="offset">The position in the file where the string starts.</param>
		/// <param name="length">The length of the data, starting at the offset that represents the output-cache data in the file defined by <paramref name="path" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="path" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="offset" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="length" /> is less than zero.</exception>
		// Token: 0x0600668D RID: 26253 RVA: 0x00169324 File Offset: 0x00167524
		public FileResponseElement(string path, long offset, long length)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (offset < 0L)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (length < 0L)
			{
				throw new ArgumentOutOfRangeException("length");
			}
			this._path = path;
			this._offset = offset;
			this._length = length;
		}

		// Token: 0x040034E3 RID: 13539
		private string _path;

		// Token: 0x040034E4 RID: 13540
		private long _offset;

		// Token: 0x040034E5 RID: 13541
		private long _length;
	}
}
