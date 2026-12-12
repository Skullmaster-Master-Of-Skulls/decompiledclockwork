using System;
using System.IO;
using ICSharpCode.SharpZipLib.Core;

namespace ICSharpCode.SharpZipLib.Zip
{
	/// <summary>
	/// An <see cref="T:ICSharpCode.SharpZipLib.Zip.IArchiveStorage" /> implementation suitable for in memory streams.
	/// </summary>
	// Token: 0x0200002E RID: 46
	public class MemoryArchiveStorage : BaseArchiveStorage
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:ICSharpCode.SharpZipLib.Zip.MemoryArchiveStorage" /> class.
		/// </summary>
		// Token: 0x060001AE RID: 430 RVA: 0x00009784 File Offset: 0x00008784
		public MemoryArchiveStorage()
			: base(FileUpdateMode.Direct)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:ICSharpCode.SharpZipLib.Zip.MemoryArchiveStorage" /> class.
		/// </summary>
		/// <param name="updateMode">The <see cref="T:ICSharpCode.SharpZipLib.Zip.FileUpdateMode" /> to use</param>
		/// <remarks>This constructor is for testing as memory streams dont really require safe mode.</remarks>
		// Token: 0x060001AF RID: 431 RVA: 0x0000978D File Offset: 0x0000878D
		public MemoryArchiveStorage(FileUpdateMode updateMode)
			: base(updateMode)
		{
		}

		/// <summary>
		/// Get the stream returned by <see cref="M:ICSharpCode.SharpZipLib.Zip.MemoryArchiveStorage.ConvertTemporaryToFinal" /> if this was in fact called.
		/// </summary>
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x00009796 File Offset: 0x00008796
		public MemoryStream FinalStream
		{
			get
			{
				return this.finalStream_;
			}
		}

		/// <summary>
		/// Gets the temporary output <see cref="T:System.IO.Stream" />
		/// </summary>
		/// <returns>Returns the temporary output stream.</returns>
		// Token: 0x060001B1 RID: 433 RVA: 0x0000979E File Offset: 0x0000879E
		public override Stream GetTemporaryOutput()
		{
			this.temporaryStream_ = new MemoryStream();
			return this.temporaryStream_;
		}

		/// <summary>
		/// Converts the temporary <see cref="T:System.IO.Stream" /> to its final form.
		/// </summary>
		/// <returns>Returns a <see cref="T:System.IO.Stream" /> that can be used to read
		/// the final storage for the archive.</returns>
		// Token: 0x060001B2 RID: 434 RVA: 0x000097B1 File Offset: 0x000087B1
		public override Stream ConvertTemporaryToFinal()
		{
			if (this.temporaryStream_ == null)
			{
				throw new ZipException("No temporary stream has been created");
			}
			this.finalStream_ = new MemoryStream(this.temporaryStream_.ToArray());
			return this.finalStream_;
		}

		/// <summary>
		/// Make a temporary copy of the original stream.
		/// </summary>
		/// <param name="stream">The <see cref="T:System.IO.Stream" /> to copy.</param>
		/// <returns>Returns a temporary output <see cref="T:System.IO.Stream" /> that is a copy of the input.</returns>
		// Token: 0x060001B3 RID: 435 RVA: 0x000097E2 File Offset: 0x000087E2
		public override Stream MakeTemporaryCopy(Stream stream)
		{
			this.temporaryStream_ = new MemoryStream();
			stream.Position = 0L;
			StreamUtils.Copy(stream, this.temporaryStream_, new byte[4096]);
			return this.temporaryStream_;
		}

		/// <summary>
		/// Return a stream suitable for performing direct updates on the original source.
		/// </summary>
		/// <param name="stream">The original source stream</param>
		/// <returns>Returns a stream suitable for direct updating.</returns>
		/// <remarks>If the <paramref name="stream" /> passed is not null this is used;
		/// otherwise a new <see cref="T:System.IO.MemoryStream" /> is returned.</remarks>
		// Token: 0x060001B4 RID: 436 RVA: 0x00009814 File Offset: 0x00008814
		public override Stream OpenForDirectUpdate(Stream stream)
		{
			Stream stream2;
			if (stream == null || !stream.CanWrite)
			{
				stream2 = new MemoryStream();
				if (stream != null)
				{
					stream.Position = 0L;
					StreamUtils.Copy(stream, stream2, new byte[4096]);
					stream.Close();
				}
			}
			else
			{
				stream2 = stream;
			}
			return stream2;
		}

		/// <summary>
		/// Disposes this instance.
		/// </summary>
		// Token: 0x060001B5 RID: 437 RVA: 0x00009859 File Offset: 0x00008859
		public override void Dispose()
		{
			if (this.temporaryStream_ != null)
			{
				this.temporaryStream_.Close();
			}
		}

		// Token: 0x0400010C RID: 268
		private MemoryStream temporaryStream_;

		// Token: 0x0400010D RID: 269
		private MemoryStream finalStream_;
	}
}
