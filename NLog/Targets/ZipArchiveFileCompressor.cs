using System;
using System.IO;
using System.IO.Compression;

namespace NLog.Targets
{
	/// <summary>
	/// Builtin IFileCompressor implementation utilizing the .Net4.5 specific <see cref="T:System.IO.Compression.ZipArchive" /> 
	/// and is used as the default value for <see cref="P:NLog.Targets.FileTarget.FileCompressor" /> on .Net4.5.
	/// So log files created via <see cref="T:NLog.Targets.FileTarget" /> can be zipped when archived
	/// w/o 3rd party zip library when run on .Net4.5 or higher.
	/// </summary>
	// Token: 0x02000188 RID: 392
	internal class ZipArchiveFileCompressor : IFileCompressor
	{
		/// <summary>
		/// Implements <see cref="M:NLog.Targets.IFileCompressor.CompressFile(System.String,System.String)" /> using the .Net4.5 specific <see cref="T:System.IO.Compression.ZipArchive" />
		/// </summary>
		// Token: 0x06000E88 RID: 3720 RVA: 0x0002388C File Offset: 0x00021A8C
		public void CompressFile(string fileName, string archiveFileName)
		{
			using (FileStream fileStream = new FileStream(archiveFileName, FileMode.Create))
			{
				using (ZipArchive zipArchive = new ZipArchive(fileStream, ZipArchiveMode.Create))
				{
					using (FileStream fileStream2 = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
					{
						ZipArchiveEntry zipArchiveEntry = zipArchive.CreateEntry(Path.GetFileName(fileName));
						using (Stream stream = zipArchiveEntry.Open())
						{
							fileStream2.CopyTo(stream);
						}
					}
				}
			}
		}
	}
}
