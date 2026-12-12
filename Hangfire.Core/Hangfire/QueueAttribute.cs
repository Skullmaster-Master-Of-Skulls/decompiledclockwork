using System;
using Hangfire.Common;
using Hangfire.States;

namespace Hangfire
{
	/// <summary>
	/// Represents attribute, that is used to determine queue name
	/// for background jobs. It can be applied to the methods and classes. 
	/// If the attribute is not applied neither to the method, nor the class, 
	/// then default queue will be used.
	/// </summary>
	///
	/// <example><![CDATA[
	///
	/// [Queue("high")]
	/// public class ErrorService
	/// {
	///     public void ReportError(string message) { }
	///
	///     [Queue("critical")]
	///     public void ReportFatal(string message) { }
	/// }
	///
	/// // Background job will be placed on the 'high' queue.
	/// BackgroundJob.Enqueue<ErrorService>(x => x.ReportError("Something bad happened"));
	///
	/// // Background job will be placed on the 'critical' queue.
	/// BackgroundJob.Enqueue<ErrorService>(x => x.ReportFatal("Really bad thing!"));
	///
	/// ]]></example>
	// Token: 0x02000037 RID: 55
	public sealed class QueueAttribute : JobFilterAttribute, IElectStateFilter
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.QueueAttribute" /> class
		/// using the specified queue name.
		/// </summary>
		/// <param name="queue">Queue name.</param>
		// Token: 0x060001C1 RID: 449 RVA: 0x000068F0 File Offset: 0x00004AF0
		public QueueAttribute(string queue)
		{
			this.Queue = queue;
			base.Order = int.MaxValue;
		}

		/// <summary>
		/// Gets the queue name that will be used for background jobs.
		/// </summary>
		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060001C2 RID: 450 RVA: 0x0000690C File Offset: 0x00004B0C
		public string Queue { get; }

		// Token: 0x060001C3 RID: 451 RVA: 0x00006914 File Offset: 0x00004B14
		public void OnStateElection(ElectStateContext context)
		{
			EnqueuedState enqueuedState = context.CandidateState as EnqueuedState;
			if (enqueuedState != null)
			{
				enqueuedState.Queue = this.Queue;
			}
		}
	}
}
