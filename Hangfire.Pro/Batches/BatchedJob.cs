using System;
using Hangfire.Annotations;
using Hangfire.States;

namespace Hangfire.Batches
{
	// Token: 0x02000012 RID: 18
	public class BatchedJob
	{
		// Token: 0x0600005E RID: 94 RVA: 0x00003D86 File Offset: 0x00001F86
		public BatchedJob([NotNull] BackgroundJob backgroundJob, [NotNull] IState initialState)
		{
			if (backgroundJob == null)
			{
				throw new ArgumentNullException("backgroundJob");
			}
			if (initialState == null)
			{
				throw new ArgumentNullException("initialState");
			}
			this.BackgroundJob = backgroundJob;
			this.InitialState = initialState;
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00003DB8 File Offset: 0x00001FB8
		[NotNull]
		public BackgroundJob BackgroundJob { get; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00003DC0 File Offset: 0x00001FC0
		[NotNull]
		public IState InitialState { get; }
	}
}
