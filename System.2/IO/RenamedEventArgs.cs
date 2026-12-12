using System;
using System.Security.Permissions;

namespace System.IO
{
	/// <summary>Provides data for the <see cref="E:System.IO.FileSystemWatcher.Renamed" /> event.</summary>
	// Token: 0x02000403 RID: 1027
	public class RenamedEventArgs : FileSystemEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.IO.RenamedEventArgs" /> class.</summary>
		/// <param name="changeType">One of the <see cref="T:System.IO.WatcherChangeTypes" /> values.</param>
		/// <param name="directory">The name of the affected file or directory.</param>
		/// <param name="name">The name of the affected file or directory.</param>
		/// <param name="oldName">The old name of the affected file or directory.</param>
		// Token: 0x0600268D RID: 9869 RVA: 0x000B1B35 File Offset: 0x000AFD35
		public RenamedEventArgs(WatcherChangeTypes changeType, string directory, string name, string oldName)
			: base(changeType, directory, name)
		{
			if (!directory.EndsWith("\\", StringComparison.Ordinal))
			{
				directory += "\\";
			}
			this.oldName = oldName;
			this.oldFullPath = directory + oldName;
		}

		/// <summary>Gets the previous fully qualified path of the affected file or directory.</summary>
		/// <returns>The previous fully qualified path of the affected file or directory.</returns>
		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x0600268E RID: 9870 RVA: 0x000B1B71 File Offset: 0x000AFD71
		public string OldFullPath
		{
			get
			{
				new FileIOPermission(FileIOPermissionAccess.Read, Path.GetPathRoot(this.oldFullPath)).Demand();
				return this.oldFullPath;
			}
		}

		/// <summary>Gets the old name of the affected file or directory.</summary>
		/// <returns>The previous name of the affected file or directory.</returns>
		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x0600268F RID: 9871 RVA: 0x000B1B8F File Offset: 0x000AFD8F
		public string OldName
		{
			get
			{
				return this.oldName;
			}
		}

		// Token: 0x040020CC RID: 8396
		private string oldName;

		// Token: 0x040020CD RID: 8397
		private string oldFullPath;
	}
}
