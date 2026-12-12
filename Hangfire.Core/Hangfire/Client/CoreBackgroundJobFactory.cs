using System;
using System.Collections.Generic;
using System.Linq;
using Hangfire.Annotations;
using Hangfire.Common;
using Hangfire.States;
using Hangfire.Storage;

namespace Hangfire.Client
{
	// Token: 0x0200010C RID: 268
	internal class CoreBackgroundJobFactory : IBackgroundJobFactory
	{
		// Token: 0x060006FA RID: 1786 RVA: 0x00017374 File Offset: 0x00015574
		public CoreBackgroundJobFactory([NotNull] IStateMachine stateMachine)
		{
			if (stateMachine == null)
			{
				throw new ArgumentNullException("stateMachine");
			}
			this._stateMachine = stateMachine;
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x00017394 File Offset: 0x00015594
		public BackgroundJob Create(CreateContext context)
		{
			Dictionary<string, string> dictionary = context.Parameters.ToDictionary<KeyValuePair<string, object>, string, string>((KeyValuePair<string, object> x) => x.Key, (KeyValuePair<string, object> x) => JobHelper.ToJson(x.Value));
			DateTime utcNow = DateTime.UtcNow;
			BackgroundJob backgroundJob = new BackgroundJob(context.Connection.CreateExpiredJob(context.Job, dictionary, utcNow, TimeSpan.FromDays(30.0)), context.Job, utcNow);
			if (context.InitialState != null)
			{
				using (IWriteOnlyTransaction writeOnlyTransaction = context.Connection.CreateWriteTransaction())
				{
					ApplyStateContext applyStateContext = new ApplyStateContext(context.Storage, context.Connection, writeOnlyTransaction, backgroundJob, context.InitialState, null);
					this._stateMachine.ApplyState(applyStateContext);
					writeOnlyTransaction.Commit();
				}
			}
			return backgroundJob;
		}

		// Token: 0x04000226 RID: 550
		private readonly IStateMachine _stateMachine;
	}
}
