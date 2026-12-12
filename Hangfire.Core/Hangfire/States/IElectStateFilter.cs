using System;

namespace Hangfire.States
{
	/// <summary>
	/// Defines methods that are required for a state changing filter.
	/// </summary>
	// Token: 0x0200005B RID: 91
	public interface IElectStateFilter
	{
		/// <summary>
		/// Called when the current state of the job is being changed to the
		/// specified candidate state.
		/// This state change could be intercepted and the final state could
		/// be changed through setting the different state in the context 
		/// in an implementation of this method.
		/// </summary>
		// Token: 0x06000322 RID: 802
		void OnStateElection(ElectStateContext context);
	}
}
