using System;

namespace System.Web.UI.Design
{
	/// <summary>Defines identifiers for settings of a <see cref="T:System.Web.UI.Design.UrlBuilder" />.</summary>
	// Token: 0x0200007D RID: 125
	[Flags]
	public enum UrlBuilderOptions
	{
		/// <summary>Use no additional options for the <see cref="T:System.Web.UI.Design.UrlBuilder" />.</summary>
		// Token: 0x0400019E RID: 414
		None = 0,
		/// <summary>Build a URL that references a path relative to the current path, rather than one that references a fully qualified, absolute path.</summary>
		// Token: 0x0400019F RID: 415
		NoAbsolute = 1
	}
}
