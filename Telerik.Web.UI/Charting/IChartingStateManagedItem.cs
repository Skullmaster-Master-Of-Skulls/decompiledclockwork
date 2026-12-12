using System;

namespace Telerik.Charting
{
	/// <summary>
	/// Common interface for a State managed collection items
	/// </summary>
	// Token: 0x020016D6 RID: 5846
	public interface IChartingStateManagedItem : IChartingStateManager
	{
		/// <summary>
		/// Sets item dirty state
		/// </summary>
		// Token: 0x0600E1BB RID: 57787
		void SetDirty();
	}
}
