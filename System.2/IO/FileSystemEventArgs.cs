using System;

namespace System.IO
{
	/// <summary>Provides data for the directory events: <see cref="E:System.IO.FileSystemWatcher.Changed" />, <see cref="E:System.IO.FileSystemWatcher.Created" />, <see cref="E:System.IO.FileSystemWatcher.Deleted" />.</summary>
	// Token: 0x020003FC RID: 1020
	public class FileSystemEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.IO.FileSystemEventArgs" /> class.</summary>
		/// <param name="changeType">One of the <see cref="T:System.IO.WatcherChangeTypes" /> values, which represents the kind of change detected in the file system.</param>
		/// <param name="directory">The root directory of the affected file or directory.</param>
		/// <param name="name">The name of the affected file or directory.</param>
		// Token: 0x06002649 RID: 9801 RVA: 0x000B086D File Offset: 0x000AEA6D
		public FileSystemEventArgs(WatcherChangeTypes changeType, string directory, string name)
		{
			this.changeType = changeType;
			this.name = name;
			if (!directory.EndsWith("\\", StringComparison.Ordinal))
			{
				directory += "\\";
			}
			this.fullPath = directory + name;
		}

		/// <summary>Gets the type of directory event that occurred.</summary>
		/// <returns>One of the <see cref="T:System.IO.WatcherChangeTypes" /> values that represents the kind of change detected in the file system.</returns>
		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x0600264A RID: 9802 RVA: 0x000B08AB File Offset: 0x000AEAAB
		public WatcherChangeTypes ChangeType
		{
			get
			{
				return this.changeType;
			}
		}

		/// <summary>Gets the fully qualifed path of the affected file or directory.</summary>
		/// <returns>The path of the affected file or directory.</returns>
		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x0600264B RID: 9803 RVA: 0x000B08B3 File Offset: 0x000AEAB3
		public string FullPath
		{
			get
			{
				return this.fullPath;
			}
		}

		/// <summary>Gets the name of the affected file or directory.</summary>
		/// <returns>The name of the affected file or directory.</returns>
		// Token: 0x17000977 RID: 2423
		// (get) Token: 0x0600264C RID: 9804 RVA: 0x000B08BB File Offset: 0x000AEABB
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x0400209E RID: 8350
		private WatcherChangeTypes changeType;

		// Token: 0x0400209F RID: 8351
		private string name;

		// Token: 0x040020A0 RID: 8352
		private string fullPath;
	}
}
