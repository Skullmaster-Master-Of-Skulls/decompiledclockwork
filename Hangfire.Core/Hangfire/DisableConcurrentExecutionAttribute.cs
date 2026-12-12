using System;
using Hangfire.Common;
using Hangfire.Server;

namespace Hangfire
{
	// Token: 0x0200002E RID: 46
	public class DisableConcurrentExecutionAttribute : JobFilterAttribute, IServerFilter
	{
		// Token: 0x0600016F RID: 367 RVA: 0x00005F8C File Offset: 0x0000418C
		public DisableConcurrentExecutionAttribute(int timeoutInSeconds)
		{
			if (timeoutInSeconds < 0)
			{
				throw new ArgumentException("Timeout argument value should be greater that zero.");
			}
			this._timeoutInSeconds = timeoutInSeconds;
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00005FB0 File Offset: 0x000041B0
		public void OnPerforming(PerformingContext filterContext)
		{
			string resource = DisableConcurrentExecutionAttribute.GetResource(filterContext.BackgroundJob.Job);
			TimeSpan timeSpan = TimeSpan.FromSeconds((double)this._timeoutInSeconds);
			IDisposable disposable = filterContext.Connection.AcquireDistributedLock(resource, timeSpan);
			filterContext.Items["DistributedLock"] = disposable;
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00006000 File Offset: 0x00004200
		public void OnPerformed(PerformedContext filterContext)
		{
			if (!filterContext.Items.ContainsKey("DistributedLock"))
			{
				throw new InvalidOperationException("Can not release a distributed lock: it was not acquired.");
			}
			((IDisposable)filterContext.Items["DistributedLock"]).Dispose();
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0000603C File Offset: 0x0000423C
		private static string GetResource(Job job)
		{
			return string.Format("{0}.{1}", job.Type.ToGenericTypeString(), job.Method.Name);
		}

		// Token: 0x04000065 RID: 101
		private readonly int _timeoutInSeconds;
	}
}
