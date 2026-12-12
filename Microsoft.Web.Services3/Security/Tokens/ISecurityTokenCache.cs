using System;
using System.Collections;

namespace Microsoft.Web.Services3.Security.Tokens
{
	// Token: 0x0200022E RID: 558
	public interface ISecurityTokenCache : IEnumerable
	{
		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06001029 RID: 4137
		// (remove) Token: 0x0600102A RID: 4138
		event EventHandler Changed;

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x0600102B RID: 4139
		bool IsSynchronized { get; }

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x0600102C RID: 4140
		object SyncRoot { get; }

		// Token: 0x17000400 RID: 1024
		SecurityToken this[string identifier] { get; }

		// Token: 0x0600102E RID: 4142
		void Add(string identifier, SecurityToken token);

		// Token: 0x0600102F RID: 4143
		void Clear();

		// Token: 0x06001030 RID: 4144
		bool Contains(string identifier);

		// Token: 0x06001031 RID: 4145
		void Remove(string identifier);
	}
}
