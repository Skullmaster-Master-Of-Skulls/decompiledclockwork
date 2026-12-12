using System;
using Hangfire.Annotations;
using Hangfire.Storage;

namespace Hangfire.States
{
	// Token: 0x02000068 RID: 104
	public class ApplyStateContext : StateContext
	{
		// Token: 0x0600036D RID: 877 RVA: 0x00008634 File Offset: 0x00006834
		public ApplyStateContext([NotNull] IWriteOnlyTransaction transaction, [NotNull] ElectStateContext context)
			: this(context.Storage, context.Connection, transaction, context.BackgroundJob, context.CandidateState, context.CurrentState)
		{
		}

		// Token: 0x0600036E RID: 878 RVA: 0x0000866C File Offset: 0x0000686C
		public ApplyStateContext([NotNull] JobStorage storage, [NotNull] IStorageConnection connection, [NotNull] IWriteOnlyTransaction transaction, [NotNull] BackgroundJob backgroundJob, [NotNull] IState newState, [CanBeNull] string oldStateName)
		{
			if (storage == null)
			{
				throw new ArgumentNullException("storage");
			}
			if (connection == null)
			{
				throw new ArgumentNullException("connection");
			}
			if (transaction == null)
			{
				throw new ArgumentNullException("transaction");
			}
			if (backgroundJob == null)
			{
				throw new ArgumentNullException("backgroundJob");
			}
			if (newState == null)
			{
				throw new ArgumentNullException("newState");
			}
			this.BackgroundJob = backgroundJob;
			this.Storage = storage;
			this.Connection = connection;
			this.Transaction = transaction;
			this.OldStateName = oldStateName;
			this.NewState = newState;
			this.JobExpirationTimeout = TimeSpan.FromDays(1.0);
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x0600036F RID: 879 RVA: 0x0000871C File Offset: 0x0000691C
		[NotNull]
		public JobStorage Storage { get; }

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000370 RID: 880 RVA: 0x00008724 File Offset: 0x00006924
		[NotNull]
		public IStorageConnection Connection { get; }

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000371 RID: 881 RVA: 0x0000872C File Offset: 0x0000692C
		[NotNull]
		public IWriteOnlyTransaction Transaction { get; }

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000372 RID: 882 RVA: 0x00008734 File Offset: 0x00006934
		public override BackgroundJob BackgroundJob { get; }

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000373 RID: 883 RVA: 0x0000873C File Offset: 0x0000693C
		[CanBeNull]
		public string OldStateName { get; }

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000374 RID: 884 RVA: 0x00008744 File Offset: 0x00006944
		[NotNull]
		public IState NewState { get; }

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000375 RID: 885 RVA: 0x0000874C File Offset: 0x0000694C
		// (set) Token: 0x06000376 RID: 886 RVA: 0x00008754 File Offset: 0x00006954
		public TimeSpan JobExpirationTimeout { get; set; }
	}
}
