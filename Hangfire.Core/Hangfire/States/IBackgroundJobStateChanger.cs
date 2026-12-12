using System;

namespace Hangfire.States
{
	// Token: 0x02000061 RID: 97
	public interface IBackgroundJobStateChanger
	{
		/// <summary>
		/// Attempts to change the state of a job, respecting any applicable job filters and state handlers.
		/// </summary>
		/// <returns><c>Null</c> if a constraint has failed, otherwise the final applied state</returns>
		/// <remarks>Also ensures that the job data can be loaded for this job</remarks>
		// Token: 0x06000337 RID: 823
		IState ChangeState(StateChangeContext context);
	}
}
