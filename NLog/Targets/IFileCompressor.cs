using System;

namespace NLog.Targets
{
	/// <summary>
	/// <see cref="T:NLog.Targets.FileTarget" /> may be configured to compress archived files in a custom way
	/// by setting <see cref="P:NLog.Targets.FileTarget.FileCompressor" /> before logging your first event.
	/// </summary>
	// Token: 0x0200015E RID: 350
	public interface IFileCompressor
	{
		/// <summary>
		/// Create archiveFileName by compressing fileName.
		/// </summary>
		/// <param name="fileName">Absolute path to the log file to compress.</param>
		/// <param name="archiveFileName">Absolute path to the compressed archive file to create.</param>
		// Token: 0x06000D27 RID: 3367
		void CompressFile(string fileName, string archiveFileName);
	}
}
