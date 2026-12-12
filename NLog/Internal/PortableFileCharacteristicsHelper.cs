using System;
using System.IO;

namespace NLog.Internal
{
	/// <summary>
	/// Portable implementation of <see cref="T:NLog.Internal.FileCharacteristicsHelper" />.
	/// </summary>
	// Token: 0x020000A6 RID: 166
	internal class PortableFileCharacteristicsHelper : FileCharacteristicsHelper
	{
		/// <summary>
		/// Gets the information about a file.
		/// </summary>
		/// <param name="fileName">Name of the file.</param>
		/// <param name="fileHandle">The file handle.</param>
		/// <returns>The file characteristics, if the file information was retrieved successfully, otherwise null.</returns>
		// Token: 0x06000538 RID: 1336 RVA: 0x0000B864 File Offset: 0x00009A64
		public override FileCharacteristics GetFileCharacteristics(string fileName, IntPtr fileHandle)
		{
			FileInfo fileInfo = new FileInfo(fileName);
			if (fileInfo.Exists)
			{
				return new FileCharacteristics(fileInfo.CreationTimeUtc, fileInfo.LastWriteTimeUtc, fileInfo.Length);
			}
			return null;
		}
	}
}
