using System;

namespace Hangfire.Storage
{
	// Token: 0x02000040 RID: 64
	public interface IFetchedJob : IDisposable
	{
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060001F8 RID: 504
		string JobId { get; }

		// Token: 0x060001F9 RID: 505
		void RemoveFromQueue();

		// Token: 0x060001FA RID: 506
		void Requeue();
	}
}
