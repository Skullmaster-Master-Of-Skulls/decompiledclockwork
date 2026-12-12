using System;

namespace ICSharpCode.SharpZipLib.Core
{
	/// <summary>
	/// Event arguments for directories.
	/// </summary>
	// Token: 0x0200005E RID: 94
	public class DirectoryEventArgs : ScanEventArgs
	{
		/// <summary>
		/// Initialize an instance of <see cref="T:ICSharpCode.SharpZipLib.Core.DirectoryEventArgs"></see>.
		/// </summary>
		/// <param name="name">The name for this directory.</param>
		/// <param name="hasMatchingFiles">Flag value indicating if any matching files are contained in this directory.</param>
		// Token: 0x060003F1 RID: 1009 RVA: 0x000162B2 File Offset: 0x000152B2
		public DirectoryEventArgs(string name, bool hasMatchingFiles)
			: base(name)
		{
			this.hasMatchingFiles_ = hasMatchingFiles;
		}

		/// <summary>
		/// Get a value indicating if the directory contains any matching files or not.
		/// </summary>
		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x000162C2 File Offset: 0x000152C2
		public bool HasMatchingFiles
		{
			get
			{
				return this.hasMatchingFiles_;
			}
		}

		// Token: 0x040002CC RID: 716
		private bool hasMatchingFiles_;
	}
}
