using System;

namespace System.IO
{
	/// <summary>Changes that might occur to a file or directory.</summary>
	// Token: 0x02000406 RID: 1030
	[Flags]
	public enum WatcherChangeTypes
	{
		/// <summary>The creation of a file or folder.</summary>
		// Token: 0x040020D4 RID: 8404
		Created = 1,
		/// <summary>The deletion of a file or folder.</summary>
		// Token: 0x040020D5 RID: 8405
		Deleted = 2,
		/// <summary>The change of a file or folder. The types of changes include: changes to size, attributes, security settings, last write, and last access time.</summary>
		// Token: 0x040020D6 RID: 8406
		Changed = 4,
		/// <summary>The renaming of a file or folder.</summary>
		// Token: 0x040020D7 RID: 8407
		Renamed = 8,
		/// <summary>The creation, deletion, change, or renaming of a file or folder.</summary>
		// Token: 0x040020D8 RID: 8408
		All = 15
	}
}
