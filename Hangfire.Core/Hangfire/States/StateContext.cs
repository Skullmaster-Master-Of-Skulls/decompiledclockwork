using System;
using Hangfire.Annotations;
using Hangfire.Common;

namespace Hangfire.States
{
	/// <exclude />
	// Token: 0x0200006A RID: 106
	[Obsolete("This class is here for compatibility reasons. Will be removed in 2.0.0.")]
	public abstract class StateContext
	{
		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000383 RID: 899
		[NotNull]
		public abstract BackgroundJob BackgroundJob { get; }

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000384 RID: 900 RVA: 0x000088C8 File Offset: 0x00006AC8
		[NotNull]
		[Obsolete("Please use BackgroundJob property instead. Will be removed in 2.0.0.")]
		public string JobId
		{
			get
			{
				return this.BackgroundJob.Id;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000385 RID: 901 RVA: 0x000088D8 File Offset: 0x00006AD8
		[CanBeNull]
		[Obsolete("Please use BackgroundJob property instead. Will be removed in 2.0.0.")]
		public Job Job
		{
			get
			{
				return this.BackgroundJob.Job;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000386 RID: 902 RVA: 0x000088E8 File Offset: 0x00006AE8
		[Obsolete("Please use BackgroundJob property instead. Will be removed in 2.0.0.")]
		public DateTime CreatedAt
		{
			get
			{
				return this.BackgroundJob.CreatedAt;
			}
		}
	}
}
