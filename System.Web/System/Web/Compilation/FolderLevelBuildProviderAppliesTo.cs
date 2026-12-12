using System;

namespace System.Web.Compilation
{
	/// <summary>Represents an enumeration that specifies the target directory that a <see cref="T:System.Web.Configuration.FolderLevelBuildProvider" /> object applies to.</summary>
	// Token: 0x0200083D RID: 2109
	[Flags]
	public enum FolderLevelBuildProviderAppliesTo
	{
		/// <summary>Specifies that a <see cref="T:System.Web.Configuration.FolderLevelBuildProvider" /> object does not apply to any directory.</summary>
		// Token: 0x040033E4 RID: 13284
		None = 0,
		/// <summary>Specifies that a <see cref="T:System.Web.Configuration.FolderLevelBuildProvider" /> object applies to a folder that contains code.</summary>
		// Token: 0x040033E5 RID: 13285
		Code = 1,
		/// <summary>Specifies that a <see cref="T:System.Web.Configuration.FolderLevelBuildProvider" /> object applies to the Web content directory.</summary>
		// Token: 0x040033E6 RID: 13286
		WebReferences = 2,
		/// <summary>Specifies that a <see cref="T:System.Web.Configuration.FolderLevelBuildProvider" /> object applies to the local resources directory.</summary>
		// Token: 0x040033E7 RID: 13287
		LocalResources = 4,
		/// <summary>Specifies that a <see cref="T:System.Web.Configuration.FolderLevelBuildProvider" /> object applies to the global resources directory.</summary>
		// Token: 0x040033E8 RID: 13288
		GlobalResources = 8
	}
}
