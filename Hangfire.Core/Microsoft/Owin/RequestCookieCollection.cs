using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Owin
{
	// Token: 0x02000157 RID: 343
	internal class RequestCookieCollection : IEnumerable<KeyValuePair<string, string>>, IEnumerable
	{
		// Token: 0x06000984 RID: 2436 RVA: 0x0001EEF0 File Offset: 0x0001D0F0
		public RequestCookieCollection(IDictionary<string, string> store)
		{
			if (store == null)
			{
				throw new ArgumentNullException("store");
			}
			this.Store = store;
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000985 RID: 2437 RVA: 0x0001EF10 File Offset: 0x0001D110
		// (set) Token: 0x06000986 RID: 2438 RVA: 0x0001EF18 File Offset: 0x0001D118
		private IDictionary<string, string> Store { get; set; }

		// Token: 0x170002BF RID: 703
		public string this[string key]
		{
			get
			{
				string text;
				this.Store.TryGetValue(key, out text);
				return text;
			}
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x0001EF48 File Offset: 0x0001D148
		public IEnumerator<KeyValuePair<string, string>> GetEnumerator()
		{
			return this.Store.GetEnumerator();
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x0001EF58 File Offset: 0x0001D158
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}
	}
}
