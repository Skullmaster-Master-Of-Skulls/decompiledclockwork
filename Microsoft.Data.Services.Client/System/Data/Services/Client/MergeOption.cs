using System;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Used to specify a value synchronization strategy. 
	/// </summary>
	/// <remarks>
	/// Equivalent to System.Data.dll!System.Data.LoadOption
	/// Equivalent to System.Data.Linq.dll!System.Data.Linq.RefreshMode
	/// Equivalent to System.Data.Entity.dll!System.Data.Objects.MergeOption
	/// </remarks>
	// Token: 0x0200011A RID: 282
	public enum MergeOption
	{
		/// <summary>
		/// No current values are modified.
		/// </summary>
		/// <remarks>
		/// Equivalent to System.Data.Objects.MergeOption.AppendOnly
		/// Equivalent to System.Data.Linq.RefreshMode.KeepCurrentValues
		/// </remarks>
		// Token: 0x04000565 RID: 1381
		AppendOnly,
		/// <summary>
		/// All current values are overwritten with current store values,
		/// regardless of whether they have been changed.
		/// </summary>
		/// <remarks>
		/// Equivalent to System.Data.LoadOption.OverwriteChanges
		/// Equivalent to System.Data.Objects.MergeOption.OverwriteChanges
		/// Equivalent to System.Data.Linq.RefreshMode.OverwriteCurrentValues
		/// </remarks>
		// Token: 0x04000566 RID: 1382
		OverwriteChanges,
		/// <summary>
		/// Current values that have been changed are not modified, but
		/// any unchanged values are updated with the current store
		/// values.  No changes are lost in this merge.
		/// </summary>
		/// <remarks>
		/// Equivalent to System.Data.LoadOption.PreserveChanges
		/// Equivalent to System.Data.Objects.MergeOption.PreserveChanges
		/// Equivalent to System.Data.Linq.RefreshMode.KeepChanges
		/// </remarks>
		// Token: 0x04000567 RID: 1383
		PreserveChanges,
		/// <summary>
		/// Equivalent to System.Data.Objects.MergeOption.NoTracking
		/// </summary>
		// Token: 0x04000568 RID: 1384
		NoTracking
	}
}
