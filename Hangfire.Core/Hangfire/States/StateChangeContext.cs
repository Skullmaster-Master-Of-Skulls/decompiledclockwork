using System;
using System.Collections.Generic;
using System.Threading;
using Hangfire.Annotations;
using Hangfire.Storage;

namespace Hangfire.States
{
	// Token: 0x0200005E RID: 94
	public class StateChangeContext
	{
		// Token: 0x06000328 RID: 808 RVA: 0x000080B0 File Offset: 0x000062B0
		public StateChangeContext([NotNull] JobStorage storage, [NotNull] IStorageConnection connection, [NotNull] string backgroundJobId, [NotNull] IState newState)
			: this(storage, connection, backgroundJobId, newState, null)
		{
		}

		// Token: 0x06000329 RID: 809 RVA: 0x000080C0 File Offset: 0x000062C0
		public StateChangeContext([NotNull] JobStorage storage, [NotNull] IStorageConnection connection, [NotNull] string backgroundJobId, [NotNull] IState newState, [CanBeNull] params string[] expectedStates)
			: this(storage, connection, backgroundJobId, newState, expectedStates, CancellationToken.None)
		{
		}

		// Token: 0x0600032A RID: 810 RVA: 0x000080D4 File Offset: 0x000062D4
		public StateChangeContext([NotNull] JobStorage storage, [NotNull] IStorageConnection connection, [NotNull] string backgroundJobId, [NotNull] IState newState, [CanBeNull] IEnumerable<string> expectedStates, CancellationToken cancellationToken)
		{
			if (storage == null)
			{
				throw new ArgumentNullException("storage");
			}
			if (connection == null)
			{
				throw new ArgumentNullException("connection");
			}
			if (backgroundJobId == null)
			{
				throw new ArgumentNullException("backgroundJobId");
			}
			if (newState == null)
			{
				throw new ArgumentNullException("newState");
			}
			this.Storage = storage;
			this.Connection = connection;
			this.BackgroundJobId = backgroundJobId;
			this.NewState = newState;
			this.ExpectedStates = expectedStates;
			this.CancellationToken = cancellationToken;
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600032B RID: 811 RVA: 0x00008160 File Offset: 0x00006360
		public JobStorage Storage { get; }

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600032C RID: 812 RVA: 0x00008168 File Offset: 0x00006368
		public IStorageConnection Connection { get; }

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600032D RID: 813 RVA: 0x00008170 File Offset: 0x00006370
		public string BackgroundJobId { get; }

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600032E RID: 814 RVA: 0x00008178 File Offset: 0x00006378
		public IState NewState { get; }

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600032F RID: 815 RVA: 0x00008180 File Offset: 0x00006380
		public IEnumerable<string> ExpectedStates { get; }

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000330 RID: 816 RVA: 0x00008188 File Offset: 0x00006388
		public CancellationToken CancellationToken { get; }
	}
}
