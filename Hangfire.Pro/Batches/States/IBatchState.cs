using System;
using Hangfire.Annotations;

namespace Hangfire.Batches.States
{
	// Token: 0x02000028 RID: 40
	public interface IBatchState
	{
		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000126 RID: 294
		[NotNull]
		string Name { get; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000127 RID: 295
		[CanBeNull]
		string Reason { get; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000128 RID: 296
		bool IsFinal { get; }

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000129 RID: 297
		CreatedJobAction Action { get; }

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600012A RID: 298
		// (set) Token: 0x0600012B RID: 299
		DateTime CreatedAt { get; set; }
	}
}
