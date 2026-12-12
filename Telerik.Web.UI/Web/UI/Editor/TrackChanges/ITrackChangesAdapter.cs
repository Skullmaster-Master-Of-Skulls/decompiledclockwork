using System;

namespace Telerik.Web.UI.Editor.TrackChanges
{
	/// <summary>
	/// Describes a common mechanism of accepting and rejecting track changes in RadEditor's content
	/// </summary>
	// Token: 0x02000B55 RID: 2901
	public interface ITrackChangesAdapter
	{
		// Token: 0x06006D5A RID: 27994
		string AcceptChanges();

		// Token: 0x06006D5B RID: 27995
		string RejectChanges();
	}
}
