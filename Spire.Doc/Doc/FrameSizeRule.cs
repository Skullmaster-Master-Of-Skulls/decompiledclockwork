using System;

namespace Spire.Doc
{
	/// <summary>
	/// Frame size rule.
	/// </summary>
	// Token: 0x020000CA RID: 202
	internal enum FrameSizeRule
	{
		/// <summary>
		///  Frame's width or height should be automatically.The w or h value is ignored.
		/// </summary>
		// Token: 0x04000C07 RID: 3079
		Auto,
		/// <summary>
		/// Frame's height should be at least the value of the h attribute.
		/// </summary>
		// Token: 0x04000C08 RID: 3080
		AtLeast,
		/// <summary>
		/// Frame's width or height should be exactly the value of the w or h attribute.
		/// </summary>
		// Token: 0x04000C09 RID: 3081
		Exact
	}
}
