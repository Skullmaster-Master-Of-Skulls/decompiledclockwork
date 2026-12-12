using System;
using System.Collections.Generic;
using System.Linq;
using Hangfire.Annotations;
using Hangfire.Storage;

namespace Hangfire.Batches.States
{
	// Token: 0x02000026 RID: 38
	internal sealed class ElectBatchStateContext
	{
		// Token: 0x0600011C RID: 284 RVA: 0x000068F4 File Offset: 0x00004AF4
		internal ElectBatchStateContext([NotNull] ApplyBatchStateContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			this.Storage = context.Storage;
			this.Connection = context.Connection;
			this.BatchId = context.BatchId;
			this.Batch = context.Batch;
			this.CurrentState = context.OldState;
			this.CandidateState = context.NewState;
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600011D RID: 285 RVA: 0x00006968 File Offset: 0x00004B68
		[NotNull]
		public JobStorage Storage { get; }

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600011E RID: 286 RVA: 0x00006970 File Offset: 0x00004B70
		[NotNull]
		public JobStorageConnection Connection { get; }

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600011F RID: 287 RVA: 0x00006978 File Offset: 0x00004B78
		[NotNull]
		public string BatchId { get; }

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000120 RID: 288 RVA: 0x00006980 File Offset: 0x00004B80
		[NotNull]
		public IReadOnlyDictionary<string, string> Batch { get; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000121 RID: 289 RVA: 0x00006988 File Offset: 0x00004B88
		[CanBeNull]
		public IBatchState CurrentState { get; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000122 RID: 290 RVA: 0x00006990 File Offset: 0x00004B90
		// (set) Token: 0x06000123 RID: 291 RVA: 0x00006998 File Offset: 0x00004B98
		[NotNull]
		public IBatchState CandidateState
		{
			get
			{
				return this._candidateState;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (this._candidateState != value)
				{
					if (this._candidateState != null)
					{
						this._traversedStates.Add(this._candidateState);
					}
					this._candidateState = value;
				}
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000124 RID: 292 RVA: 0x000069D1 File Offset: 0x00004BD1
		[NotNull]
		public IBatchState[] TraversedStates
		{
			get
			{
				return this._traversedStates.ToArray<IBatchState>();
			}
		}

		// Token: 0x04000068 RID: 104
		private readonly IList<IBatchState> _traversedStates = new List<IBatchState>();

		// Token: 0x04000069 RID: 105
		private IBatchState _candidateState;
	}
}
