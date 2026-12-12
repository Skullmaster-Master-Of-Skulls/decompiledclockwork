using System;

namespace Hangfire.States
{
	/// <summary>
	/// Provides a mechanism for running state election and state applying processes.
	/// </summary>
	///
	/// <seealso cref="T:Hangfire.States.StateMachine" />
	// Token: 0x0200005C RID: 92
	public interface IStateMachine
	{
		/// <summary>
		/// Performs the state applying process, where a current background job
		/// will be moved to the elected state.
		/// </summary>
		/// <param name="context">The context of a state applying process.</param>
		// Token: 0x06000323 RID: 803
		IState ApplyState(ApplyStateContext context);
	}
}
