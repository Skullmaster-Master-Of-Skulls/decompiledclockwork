using System;
using System.Linq.Expressions;
using Hangfire.Annotations;
using Hangfire.Batches;
using Hangfire.Common;
using Hangfire.States;

namespace Hangfire
{
	// Token: 0x02000002 RID: 2
	public static class BackgroundJobClientExtensions
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public static string AwaitBatch([NotNull] this IBackgroundJobClient client, [NotNull] string batchId, [InstantHandle] Expression<Action> methodCall, [CanBeNull] IState nextState = null, BatchContinuationOptions options = BatchContinuationOptions.OnlyOnSucceededState)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			AwaitingBatchState awaitingBatchState = new AwaitingBatchState(batchId, nextState ?? new EnqueuedState(), options);
			return client.Create(Job.FromExpression(methodCall), awaitingBatchState);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x0000208C File Offset: 0x0000028C
		public static string AwaitBatch<T>([NotNull] this IBackgroundJobClient client, [NotNull] string batchId, [NotNull] [InstantHandle] Expression<Action<T>> methodCall, [CanBeNull] IState nextState = null, BatchContinuationOptions options = BatchContinuationOptions.OnlyOnSucceededState)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			AwaitingBatchState awaitingBatchState = new AwaitingBatchState(batchId, nextState ?? new EnqueuedState(), options);
			return client.Create(Job.FromExpression<T>(methodCall), awaitingBatchState);
		}
	}
}
