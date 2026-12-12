using System;
using System.Collections.Generic;
using System.Linq;
using Hangfire.Annotations;
using Hangfire.Common;
using Hangfire.Storage;

namespace Hangfire.States
{
	// Token: 0x02000069 RID: 105
	public class ElectStateContext : StateContext
	{
		// Token: 0x06000377 RID: 887 RVA: 0x00008760 File Offset: 0x00006960
		public ElectStateContext([NotNull] ApplyStateContext applyContext)
		{
			if (applyContext == null)
			{
				throw new ArgumentNullException("applyContext");
			}
			this.BackgroundJob = applyContext.BackgroundJob;
			this._candidateState = applyContext.NewState;
			this.Storage = applyContext.Storage;
			this.Connection = applyContext.Connection;
			this.Transaction = applyContext.Transaction;
			this.CurrentState = applyContext.OldStateName;
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000378 RID: 888 RVA: 0x000087DC File Offset: 0x000069DC
		public override BackgroundJob BackgroundJob { get; }

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000379 RID: 889 RVA: 0x000087E4 File Offset: 0x000069E4
		[NotNull]
		public JobStorage Storage { get; }

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600037A RID: 890 RVA: 0x000087EC File Offset: 0x000069EC
		[NotNull]
		public IStorageConnection Connection { get; }

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x0600037B RID: 891 RVA: 0x000087F4 File Offset: 0x000069F4
		[NotNull]
		public IWriteOnlyTransaction Transaction { get; }

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x0600037C RID: 892 RVA: 0x000087FC File Offset: 0x000069FC
		// (set) Token: 0x0600037D RID: 893 RVA: 0x00008804 File Offset: 0x00006A04
		[NotNull]
		public IState CandidateState
		{
			get
			{
				return this._candidateState;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value", "The CandidateState property can not be set to null.");
				}
				if (this._candidateState != value)
				{
					this._traversedStates.Add(this._candidateState);
					this._candidateState = value;
				}
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x0600037E RID: 894 RVA: 0x00008840 File Offset: 0x00006A40
		// (set) Token: 0x0600037F RID: 895 RVA: 0x00008848 File Offset: 0x00006A48
		[CanBeNull]
		public string CurrentState { get; private set; }

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000380 RID: 896 RVA: 0x00008854 File Offset: 0x00006A54
		[NotNull]
		public IState[] TraversedStates
		{
			get
			{
				return this._traversedStates.ToArray<IState>();
			}
		}

		// Token: 0x06000381 RID: 897 RVA: 0x00008864 File Offset: 0x00006A64
		public void SetJobParameter<T>(string name, T value)
		{
			this.Connection.SetJobParameter(this.BackgroundJob.Id, name, JobHelper.ToJson(value));
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00008898 File Offset: 0x00006A98
		public T GetJobParameter<T>(string name)
		{
			return JobHelper.FromJson<T>(this.Connection.GetJobParameter(this.BackgroundJob.Id, name));
		}

		// Token: 0x040000FB RID: 251
		private readonly IList<IState> _traversedStates = new List<IState>();

		// Token: 0x040000FC RID: 252
		private IState _candidateState;
	}
}
