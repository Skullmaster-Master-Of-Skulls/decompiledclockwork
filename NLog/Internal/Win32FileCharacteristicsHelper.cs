using System;

namespace NLog.Internal
{
	/// <summary>
	/// Win32-optimized implementation of <see cref="T:NLog.Internal.FileCharacteristicsHelper" />.
	/// </summary>
	// Token: 0x020000B8 RID: 184
	internal class Win32FileCharacteristicsHelper : FileCharacteristicsHelper
	{
		/// <summary>
		/// Gets the information about a file.
		/// </summary>
		/// <param name="fileName">Name of the file.</param>
		/// <param name="fileHandle">The file handle.</param>
		/// <returns>The file characteristics, if the file information was retrieved successfully, otherwise null.</returns>
		// Token: 0x0600057F RID: 1407 RVA: 0x0000C720 File Offset: 0x0000A920
		public override FileCharacteristics GetFileCharacteristics(string fileName, IntPtr fileHandle)
		{
			Win32FileNativeMethods.BY_HANDLE_FILE_INFORMATION by_HANDLE_FILE_INFORMATION;
			if (Win32FileNativeMethods.GetFileInformationByHandle(fileHandle, out by_HANDLE_FILE_INFORMATION))
			{
				return new FileCharacteristics(DateTime.FromFileTimeUtc(by_HANDLE_FILE_INFORMATION.ftCreationTime), DateTime.FromFileTimeUtc(by_HANDLE_FILE_INFORMATION.ftLastWriteTime), (long)((ulong)by_HANDLE_FILE_INFORMATION.nFileSizeLow + ((ulong)by_HANDLE_FILE_INFORMATION.nFileSizeHigh << 32)));
			}
			return null;
		}
	}
}
