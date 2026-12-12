using System;

namespace Telerik.Charting
{
	/// <summary>
	/// The common interface for all chart elements support View State tracking
	/// </summary>
	// Token: 0x020016D5 RID: 5845
	public interface IChartingStateManager
	{
		/// <summary>
		/// Loads data from a View State
		/// </summary>
		/// <param name="state">View Sate to load data from</param>
		// Token: 0x0600E1B7 RID: 57783
		void LoadViewState(object state);

		/// <summary>
		/// Saves object data to a View State
		/// </summary>
		/// <returns>Saved View State</returns>
		// Token: 0x0600E1B8 RID: 57784
		object SaveViewState();

		/// <summary>
		/// Tracks view state changes
		/// </summary>
		// Token: 0x0600E1B9 RID: 57785
		void TrackViewState();

		// Token: 0x17004537 RID: 17719
		// (get) Token: 0x0600E1BA RID: 57786
		bool IsTrackingViewState { get; }
	}
}
