using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Provides enumerated values to be used as paremeter in the GetHtml method.
	/// </summary>
	// Token: 0x02000299 RID: 665
	[Flags]
	public enum EditorStripHtmlOptions
	{
		/// <summary>Doesn't strip anything.</summary>
		// Token: 0x04000644 RID: 1604
		None = 0,
		/// <summary>Strips all comments elments.</summary>
		// Token: 0x04000645 RID: 1605
		Comments = 1,
		/// <summary>As if track changes are accepted</summary>
		// Token: 0x04000646 RID: 1606
		AcceptTrackChanges = 2,
		/// <summary>As if track changes are rejected</summary>
		// Token: 0x04000647 RID: 1607
		RejectTrackChanges = 4
	}
}
