using System;
using System.Collections.Generic;
using System.IO;

namespace Renci.SshNet.Abstractions
{
	// Token: 0x02000117 RID: 279
	internal class FileSystemAbstraction
	{
		/// <summary>
		/// Returns an enumerable collection of file information that matches a search pattern.
		/// </summary>
		/// <param name="directoryInfo"></param>
		/// <param name="searchPattern">The search string to match against the names of files.</param>
		/// <returns>
		/// An enumerable collection of files that matches <paramref name="searchPattern" />.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="directoryInfo" /> is <c>null</c>.</exception>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="searchPattern" /> is <c>null</c>.</exception>
		/// <exception cref="T:System.IO.DirectoryNotFoundException">The path represented by <paramref name="directoryInfo" /> does not exist or is not valid.</exception>
		// Token: 0x06000C10 RID: 3088 RVA: 0x000271C1 File Offset: 0x000253C1
		public static IEnumerable<FileInfo> EnumerateFiles(DirectoryInfo directoryInfo, string searchPattern)
		{
			if (directoryInfo == null)
			{
				throw new ArgumentNullException("directoryInfo");
			}
			return directoryInfo.GetFiles(searchPattern);
		}
	}
}
