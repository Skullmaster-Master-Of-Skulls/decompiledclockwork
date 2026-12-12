using System;
using System.Collections.Generic;
using Hangfire.Annotations;
using Hangfire.Common;
using Hangfire.States;
using Hangfire.Storage;

namespace Hangfire.Batches
{
	// Token: 0x0200000D RID: 13
	public class AwaitingBatchState : IState
	{
		// Token: 0x0600003C RID: 60 RVA: 0x000033A8 File Offset: 0x000015A8
		public AwaitingBatchState([NotNull] string batchId, [NotNull] IState nextState)
			: this(batchId, nextState, BatchContinuationOptions.OnlyOnSucceededState)
		{
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000033B4 File Offset: 0x000015B4
		public AwaitingBatchState([NotNull] string batchId, [NotNull] IState nextState, BatchContinuationOptions options)
		{
			if (batchId == null)
			{
				throw new ArgumentNullException("batchId");
			}
			if (nextState == null)
			{
				throw new ArgumentNullException("nextState");
			}
			if (nextState is AwaitingBatchState || nextState is AwaitingState)
			{
				throw new ArgumentException(string.Format("Neither {0}, nor {1} are supported as a next state for a continuation.", "AwaitingBatchState", "AwaitingState"), "nextState");
			}
			this.BatchId = batchId;
			this.NextState = nextState;
			this.Options = options;
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600003E RID: 62 RVA: 0x00003427 File Offset: 0x00001627
		public string Name
		{
			get
			{
				return AwaitingBatchState.StateName;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600003F RID: 63 RVA: 0x0000342E File Offset: 0x0000162E
		// (set) Token: 0x06000040 RID: 64 RVA: 0x00003436 File Offset: 0x00001636
		public string Reason { get; set; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000041 RID: 65 RVA: 0x0000343F File Offset: 0x0000163F
		public bool IsFinal
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00003442 File Offset: 0x00001642
		public bool IgnoreJobLoadException
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00003445 File Offset: 0x00001645
		[NotNull]
		public string BatchId { get; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000044 RID: 68 RVA: 0x0000344D File Offset: 0x0000164D
		[NotNull]
		public IState NextState { get; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00003455 File Offset: 0x00001655
		public BatchContinuationOptions Options { get; }

		// Token: 0x06000046 RID: 70 RVA: 0x00003460 File Offset: 0x00001660
		public Dictionary<string, string> SerializeData()
		{
			return new Dictionary<string, string>
			{
				{ "BatchId", this.BatchId },
				{
					"NextState",
					this.NextState.Name
				},
				{
					"Options",
					this.Options.ToString("G")
				}
			};
		}

		// Token: 0x04000017 RID: 23
		public static readonly string StateName = "AwaitingBatch";

		// Token: 0x02000045 RID: 69
		internal class Handler : IStateHandler
		{
			// Token: 0x0600019D RID: 413 RVA: 0x0000B8C5 File Offset: 0x00009AC5
			public void Apply(ApplyStateContext context, IWriteOnlyTransaction transaction)
			{
				transaction.AddToSet("awaiting-batch", context.BackgroundJob.Id, (double)JobHelper.ToTimestamp(DateTime.UtcNow));
			}

			// Token: 0x0600019E RID: 414 RVA: 0x0000B8E8 File Offset: 0x00009AE8
			public void Unapply(ApplyStateContext context, IWriteOnlyTransaction transaction)
			{
				transaction.RemoveFromSet("awaiting-batch", context.BackgroundJob.Id);
			}

			// Token: 0x17000075 RID: 117
			// (get) Token: 0x0600019F RID: 415 RVA: 0x0000B900 File Offset: 0x00009B00
			public string StateName
			{
				get
				{
					return AwaitingBatchState.StateName;
				}
			}
		}
	}
}
