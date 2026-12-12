using System;
using System.Collections;
using System.Collections.Generic;

namespace Hangfire.SqlServer
{
	// Token: 0x02000022 RID: 34
	public class PersistentJobQueueProviderCollection : IEnumerable<IPersistentJobQueueProvider>, IEnumerable
	{
		// Token: 0x060000AF RID: 175 RVA: 0x0000469C File Offset: 0x0000289C
		public PersistentJobQueueProviderCollection(IPersistentJobQueueProvider defaultProvider)
		{
			if (defaultProvider == null)
			{
				throw new ArgumentNullException("defaultProvider");
			}
			this._defaultProvider = defaultProvider;
			this._providers.Add(this._defaultProvider);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x000046F8 File Offset: 0x000028F8
		public void Add(IPersistentJobQueueProvider provider, IEnumerable<string> queues)
		{
			if (provider == null)
			{
				throw new ArgumentNullException("provider");
			}
			if (queues == null)
			{
				throw new ArgumentNullException("queues");
			}
			this._providers.Add(provider);
			foreach (string text in queues)
			{
				this._providersByQueue.Add(text, provider);
			}
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00004780 File Offset: 0x00002980
		public IPersistentJobQueueProvider GetProvider(string queue)
		{
			if (!this._providersByQueue.ContainsKey(queue))
			{
				return this._defaultProvider;
			}
			return this._providersByQueue[queue];
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x000047A8 File Offset: 0x000029A8
		public IEnumerator<IPersistentJobQueueProvider> GetEnumerator()
		{
			return this._providers.GetEnumerator();
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x000047BC File Offset: 0x000029BC
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04000040 RID: 64
		private readonly List<IPersistentJobQueueProvider> _providers = new List<IPersistentJobQueueProvider>();

		// Token: 0x04000041 RID: 65
		private readonly Dictionary<string, IPersistentJobQueueProvider> _providersByQueue = new Dictionary<string, IPersistentJobQueueProvider>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04000042 RID: 66
		private readonly IPersistentJobQueueProvider _defaultProvider;
	}
}
