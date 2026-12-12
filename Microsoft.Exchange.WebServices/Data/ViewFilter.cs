using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the view filter for queries.
	/// </summary>
	// Token: 0x02000250 RID: 592
	public enum ViewFilter
	{
		/// <summary>
		/// Show all item (no filter)
		/// </summary>
		// Token: 0x04001274 RID: 4724
		[RequiredServerVersion(ExchangeVersion.Exchange2013)]
		All,
		/// <summary>
		/// Item has flag
		/// </summary>
		// Token: 0x04001275 RID: 4725
		[RequiredServerVersion(ExchangeVersion.Exchange2013)]
		Flagged,
		/// <summary>
		/// Item has attachment
		/// </summary>
		// Token: 0x04001276 RID: 4726
		[RequiredServerVersion(ExchangeVersion.Exchange2013)]
		HasAttachment,
		/// <summary>
		/// Item is to or cc me
		/// </summary>
		// Token: 0x04001277 RID: 4727
		[RequiredServerVersion(ExchangeVersion.Exchange2013)]
		ToOrCcMe,
		/// <summary>
		/// Item is unread
		/// </summary>
		// Token: 0x04001278 RID: 4728
		[RequiredServerVersion(ExchangeVersion.Exchange2013)]
		Unread,
		/// <summary>
		/// Active task items
		/// </summary>
		// Token: 0x04001279 RID: 4729
		[RequiredServerVersion(ExchangeVersion.Exchange2013)]
		TaskActive,
		/// <summary>
		/// Overdue task items
		/// </summary>
		// Token: 0x0400127A RID: 4730
		[RequiredServerVersion(ExchangeVersion.Exchange2013)]
		TaskOverdue,
		/// <summary>
		/// Completed task items
		/// </summary>
		// Token: 0x0400127B RID: 4731
		[RequiredServerVersion(ExchangeVersion.Exchange2013)]
		TaskCompleted,
		/// <summary>
		/// Suggestions (aka Predicted Actions) from the Inference engine
		/// </summary>
		// Token: 0x0400127C RID: 4732
		[RequiredServerVersion(ExchangeVersion.Exchange2013)]
		Suggestions,
		/// <summary>
		/// Respond suggestions
		/// </summary>
		// Token: 0x0400127D RID: 4733
		[RequiredServerVersion(ExchangeVersion.Exchange2013)]
		SuggestionsRespond,
		/// <summary>
		/// Delete suggestions
		/// </summary>
		// Token: 0x0400127E RID: 4734
		[RequiredServerVersion(ExchangeVersion.Exchange2013)]
		SuggestionsDelete
	}
}
