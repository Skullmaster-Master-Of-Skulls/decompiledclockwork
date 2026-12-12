using System;

namespace Telerik.Web.UI.PivotGrid.Core.Fields
{
	/// <summary>
	/// Handles creation and lookup of <see cref="T:Telerik.Web.UI.PivotGrid.Core.Fields.IPivotFieldInfo" /> instances.
	/// </summary>
	// Token: 0x02000CB4 RID: 3252
	public interface IFieldDescriptionProvider
	{
		/// <summary>
		/// Occurs when an asynchronous GetDescriptionsData operation completes.
		/// </summary>
		// Token: 0x1400012B RID: 299
		// (add) Token: 0x060079BD RID: 31165
		// (remove) Token: 0x060079BE RID: 31166
		event EventHandler<GetDescriptionsDataCompletedEventArgs> GetDescriptionsDataAsyncCompleted;

		/// <summary>
		/// Gets whether a GetDescriptionsData request is in progress.
		/// </summary>
		// Token: 0x17002735 RID: 10037
		// (get) Token: 0x060079BF RID: 31167
		bool IsBusy { get; }

		/// <summary>
		/// Retrieves information about all available field descriptions.
		/// This method does not block the calling thread.
		/// </summary>
		// Token: 0x060079C0 RID: 31168
		void GetDescriptionsDataAsync(object state);
	}
}
