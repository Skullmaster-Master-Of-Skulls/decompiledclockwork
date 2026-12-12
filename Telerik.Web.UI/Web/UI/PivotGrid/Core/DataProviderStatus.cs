using System;

namespace Telerik.Web.UI.PivotGrid.Core
{
	/// <summary>
	/// An <see cref="T:Telerik.Web.UI.PivotGrid.Core.IDataProvider" /> status.
	/// </summary>
	// Token: 0x02000C8E RID: 3214
	public enum DataProviderStatus
	{
		/// <summary>
		/// The provider is in uninitialized state.
		/// </summary>
		// Token: 0x040020F9 RID: 8441
		Uninitialized,
		/// <summary>
		/// The provider is initializing.
		/// </summary>
		// Token: 0x040020FA RID: 8442
		Initializing,
		/// <summary>
		/// The provider is ready for data processing.
		/// </summary>
		// Token: 0x040020FB RID: 8443
		Ready,
		/// <summary>
		/// The provider is currently retrieving data.
		/// </summary>
		// Token: 0x040020FC RID: 8444
		RetrievingData,
		/// <summary>
		/// The provider action was canceled.
		/// </summary>
		// Token: 0x040020FD RID: 8445
		Canceled,
		/// <summary>
		/// The provider has failed.
		/// </summary>
		// Token: 0x040020FE RID: 8446
		Faulted
	}
}
