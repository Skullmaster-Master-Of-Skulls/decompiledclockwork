using System;
using System.IO;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000270 RID: 624
	public class CmsProcessableFile : CmsProcessable, CmsReadable
	{
		// Token: 0x06000F01 RID: 3841 RVA: 0x0003B30C File Offset: 0x0003A30C
		public CmsProcessableFile(FileInfo file)
			: this(file, 32768)
		{
		}

		// Token: 0x06000F02 RID: 3842 RVA: 0x0003B328 File Offset: 0x0003A328
		public CmsProcessableFile(FileInfo file, int bufSize)
		{
			this._file = file;
			this._bufSize = bufSize;
		}

		// Token: 0x06000F03 RID: 3843 RVA: 0x0003B34C File Offset: 0x0003A34C
		public virtual Stream GetInputStream()
		{
			return new FileStream(this._file.FullName, FileMode.Open, FileAccess.Read, FileShare.Read, this._bufSize);
		}

		// Token: 0x06000F04 RID: 3844 RVA: 0x0003B374 File Offset: 0x0003A374
		public virtual void Write(Stream zOut)
		{
			Stream inputStream = this.GetInputStream();
			Streams.PipeAll(inputStream, zOut);
			Platform.Dispose(inputStream);
		}

		// Token: 0x06000F05 RID: 3845 RVA: 0x0003B398 File Offset: 0x0003A398
		[Obsolete]
		public virtual object GetContent()
		{
			return this._file;
		}

		// Token: 0x04000960 RID: 2400
		private const int DefaultBufSize = 32768;

		// Token: 0x04000961 RID: 2401
		private readonly FileInfo _file;

		// Token: 0x04000962 RID: 2402
		private readonly int _bufSize;
	}
}
