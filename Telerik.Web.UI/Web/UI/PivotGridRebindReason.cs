using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Enumeration that holds a list of the possible reasons for rebind
	/// </summary>
	// Token: 0x02000DFE RID: 3582
	[Flags]
	public enum PivotGridRebindReason
	{
		/// <summary>
		/// Not specified rebind reason
		/// </summary>
		// Token: 0x04002518 RID: 9496
		NotSpecified = 0,
		/// <summary>
		/// Initial load rebind reason
		/// </summary>
		// Token: 0x04002519 RID: 9497
		InitialLoad = 1,
		/// <summary>
		/// Explicit rebind reason
		/// </summary>
		// Token: 0x0400251A RID: 9498
		ExplicitRebind = 2,
		/// <summary>
		/// Postback event reason
		/// </summary>
		// Token: 0x0400251B RID: 9499
		PostBackEvent = 4,
		/// <summary>
		/// Postback (ViewState not persisted) event reason
		/// </summary>
		// Token: 0x0400251C RID: 9500
		PostbackViewStateNotPersisted = 8
	}
}
