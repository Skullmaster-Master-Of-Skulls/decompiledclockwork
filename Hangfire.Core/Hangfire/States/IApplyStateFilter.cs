using System;
using Hangfire.Storage;

namespace Hangfire.States
{
	/// <summary>
	/// Provides methods that are required for a state changed filter.
	/// </summary>
	// Token: 0x02000060 RID: 96
	public interface IApplyStateFilter
	{
		/// <summary>
		/// Called after the specified state was applied
		/// to the job within the given transaction.
		/// </summary>
		// Token: 0x06000335 RID: 821
		void OnStateApplied(ApplyStateContext context, IWriteOnlyTransaction transaction);

		/// <summary>
		/// Called when the state with specified state was 
		/// unapplied from the job within the given transaction.
		/// </summary>
		// Token: 0x06000336 RID: 822
		void OnStateUnapplied(ApplyStateContext context, IWriteOnlyTransaction transaction);
	}
}
