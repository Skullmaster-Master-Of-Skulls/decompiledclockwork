using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Owin.Infrastructure;

namespace Microsoft.Owin
{
	// Token: 0x0200013C RID: 316
	internal class ReadableStringCollection : IReadableStringCollection, IEnumerable<KeyValuePair<string, string[]>>, IEnumerable
	{
		// Token: 0x0600085A RID: 2138 RVA: 0x0001C8E4 File Offset: 0x0001AAE4
		public ReadableStringCollection(IDictionary<string, string[]> store)
		{
			if (store == null)
			{
				throw new ArgumentNullException("store");
			}
			this.Store = store;
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x0600085B RID: 2139 RVA: 0x0001C904 File Offset: 0x0001AB04
		// (set) Token: 0x0600085C RID: 2140 RVA: 0x0001C90C File Offset: 0x0001AB0C
		private IDictionary<string, string[]> Store { get; set; }

		// Token: 0x17000270 RID: 624
		public string this[string key]
		{
			get
			{
				return this.Get(key);
			}
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x0001C924 File Offset: 0x0001AB24
		public string Get(string key)
		{
			return OwinHelpers.GetJoinedValue(this.Store, key);
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x0001C934 File Offset: 0x0001AB34
		public IList<string> GetValues(string key)
		{
			string[] array;
			this.Store.TryGetValue(key, out array);
			return array;
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x0001C958 File Offset: 0x0001AB58
		public IEnumerator<KeyValuePair<string, string[]>> GetEnumerator()
		{
			return this.Store.GetEnumerator();
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x0001C968 File Offset: 0x0001AB68
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}
	}
}
