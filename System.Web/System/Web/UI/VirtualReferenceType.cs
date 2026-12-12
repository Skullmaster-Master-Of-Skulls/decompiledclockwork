using System;

namespace System.Web.UI
{
	/// <summary>Specifies the type of resource referenced by a parsed virtual path.</summary>
	// Token: 0x020002DA RID: 730
	public enum VirtualReferenceType
	{
		/// <summary>The parsed virtual path references an ASP.NET page.</summary>
		// Token: 0x04001C19 RID: 7193
		Page,
		/// <summary>The parsed virtual path references an ASP.NET user control.</summary>
		// Token: 0x04001C1A RID: 7194
		UserControl,
		/// <summary>The parsed virtual path references a master page file.</summary>
		// Token: 0x04001C1B RID: 7195
		Master,
		/// <summary>The parsed virtual path references a code file that is compiled using a specific language compiler.</summary>
		// Token: 0x04001C1C RID: 7196
		SourceFile,
		/// <summary>The parsed virtual path references a resource that is not an ASP.NET page, master page, user control, or language-specific code file.</summary>
		// Token: 0x04001C1D RID: 7197
		Other
	}
}
