using System;
using Hangfire.Annotations;
using Hangfire.Common;
using Hangfire.States;

namespace Hangfire
{
	/// <summary>
	/// Provides methods for creating all the types of background jobs and 
	/// changing their states.
	/// </summary>
	///
	/// <remarks>
	/// <para>Please see the <see cref="T:Hangfire.BackgroundJobClient" /> class for
	/// details regarding the implementation.</para>
	/// </remarks>
	// Token: 0x0200002F RID: 47
	public interface IBackgroundJobClient
	{
		/// <summary>
		/// Creates a new background job in a specified state.
		/// </summary>
		///
		/// <param name="job">Job that should be processed in background.</param>
		/// <param name="state">Initial state for a background job.</param>
		/// <returns>Unique identifier of a created background job <i>-or-</i> 
		///  <see langword="null" />, if it was not created.</returns>
		///
		/// <exception cref="T:System.ArgumentNullException"><paramref name="job" /> is null.</exception>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="state" /> is null.</exception>
		/// <exception cref="T:Hangfire.BackgroundJobClientException">Creation failed due to an exception.</exception>
		///
		/// <remarks>
		/// <para>The interface allows implementations to return <see langword="null" /> 
		/// value for this method when background job creation has been canceled
		/// by an implementation under the normal circumstances (not due to an
		/// exception). For example, the <see cref="T:Hangfire.Client.CreatingContext" /> class
		/// contains the <see cref="P:Hangfire.Client.CreatingContext.Canceled" /> property that
		/// may be used by a client filter to cancel a background job creation.
		/// </para>
		///
		/// <para>The interface allows implementations to create a background 
		/// job in a state other than specified. The given state instance also 
		/// may be modified. For example, <see cref="T:Hangfire.States.ElectStateContext" /> class
		/// contains public setter for the <see cref="P:Hangfire.States.ElectStateContext.CandidateState" />
		/// property allowing to choose completely different state by state
		/// election filters.</para>
		/// </remarks>
		// Token: 0x06000173 RID: 371
		[CanBeNull]
		string Create([NotNull] Job job, [NotNull] IState state);

		/// <summary>
		/// Attempts to change a state of a background job with a given
		/// identifier to a specified one.
		/// </summary>
		///
		/// <param name="jobId">Identifier of background job, whose state should be changed.</param>
		/// <param name="state">New state for a background job.</param>
		/// <param name="expectedState">Expected state assertion, or <see langword="null" /> if unneeded.</param>
		///
		/// <returns><see langword="true" />, if a <b>given</b> state was applied
		/// successfully otherwise <see langword="false" />.</returns>
		///
		/// <exception cref="T:System.ArgumentNullException"><paramref name="jobId" /> is null.</exception>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="state" /> is null.</exception>
		/// <exception cref="T:Hangfire.BackgroundJobClientException">State change failed due to an exception.</exception>
		///
		/// <remarks>
		/// <para>If <paramref name="expectedState" /> value is not null, state 
		/// change will be performed only if the current state name of a job 
		/// equal to the given value.</para>
		///
		/// <para>The interface allows implementations to change a state of a 
		/// background job to other than specified. The given state instance also
		/// may be modified. For example, <see cref="T:Hangfire.States.ElectStateContext" /> class
		/// contains public setter for the <see cref="P:Hangfire.States.ElectStateContext.CandidateState" />
		/// property allowing to choose completely different state by state
		/// election filters. If a state was changed, <see langword="false" /> 
		/// value will be returned.</para>
		/// </remarks>
		// Token: 0x06000174 RID: 372
		bool ChangeState([NotNull] string jobId, [NotNull] IState state, [CanBeNull] string expectedState);
	}
}
