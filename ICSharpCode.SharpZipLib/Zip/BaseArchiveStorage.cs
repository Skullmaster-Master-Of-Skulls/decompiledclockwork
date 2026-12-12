using System;
using System.IO;

namespace ICSharpCode.SharpZipLib.Zip
{
	/// <summary>
	/// An abstract <see cref="T:ICSharpCode.SharpZipLib.Zip.IArchiveStorage" /> suitable for extension by inheritance.
	/// </summary>
	// Token: 0x0200002C RID: 44
	public abstract class BaseArchiveStorage : IArchiveStorage
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:ICSharpCode.SharpZipLib.Zip.BaseArchiveStorage" /> class.
		/// </summary>
		/// <param name="updateMode">The update mode.</param>
		// Token: 0x0600019F RID: 415 RVA: 0x000094F1 File Offset: 0x000084F1
		protected BaseArchiveStorage(FileUpdateMode updateMode)
		{
			this.updateMode_ = updateMode;
		}

		/// <summary>
		/// Gets a temporary output <see cref="T:System.IO.Stream" />
		/// </summary>
		/// <returns>Returns the temporary output stream.</returns>
		/// <seealso cref="M:ICSharpCode.SharpZipLib.Zip.BaseArchiveStorage.ConvertTemporaryToFinal"></seealso>
		// Token: 0x060001A0 RID: 416
		public abstract Stream GetTemporaryOutput();

		/// <summary>
		/// Converts the temporary <see cref="T:System.IO.Stream" /> to its final form.
		/// </summary>
		/// <returns>Returns a <see cref="T:System.IO.Stream" /> that can be used to read
		/// the final storage for the archive.</returns>
		/// <seealso cref="M:ICSharpCode.SharpZipLib.Zip.BaseArchiveStorage.GetTemporaryOutput" />
		// Token: 0x060001A1 RID: 417
		public abstract Stream ConvertTemporaryToFinal();

		/// <summary>
		/// Make a temporary copy of a <see cref="T:System.IO.Stream" />.
		/// </summary>
		/// <param name="stream">The <see cref="T:System.IO.Stream" /> to make a copy of.</param>
		/// <returns>Returns a temporary output <see cref="T:System.IO.Stream" /> that is a copy of the input.</returns>
		// Token: 0x060001A2 RID: 418
		public abstract Stream MakeTemporaryCopy(Stream stream);

		/// <summary>
		/// Return a stream suitable for performing direct updates on the original source.
		/// </summary>
		/// <param name="stream">The <see cref="T:System.IO.Stream" /> to open for direct update.</param>
		/// <returns>Returns a stream suitable for direct updating.</returns>
		// Token: 0x060001A3 RID: 419
		public abstract Stream OpenForDirectUpdate(Stream stream);

		/// <summary>
		/// Disposes this instance.
		/// </summary>
		// Token: 0x060001A4 RID: 420
		public abstract void Dispose();

		/// <summary>
		/// Gets the update mode applicable.
		/// </summary>
		/// <value>The update mode.</value>
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x00009500 File Offset: 0x00008500
		public FileUpdateMode UpdateMode
		{
			get
			{
				return this.updateMode_;
			}
		}

		// Token: 0x04000108 RID: 264
		private FileUpdateMode updateMode_;
	}
}
