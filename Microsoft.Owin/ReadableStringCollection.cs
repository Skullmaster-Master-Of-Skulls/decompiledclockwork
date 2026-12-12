using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Owin.Infrastructure;

namespace Microsoft.Owin
{
	/// <summary>
	/// Accessors for query, forms, etc.
	/// </summary>
	// Token: 0x02000005 RID: 5
	public class ReadableStringCollection : IReadableStringCollection, IEnumerable<KeyValuePair<string, string[]>>, IEnumerable
	{
		/// <summary>
		/// Create a new wrapper
		/// </summary>
		/// <param name="store"></param>
		// Token: 0x0600000A RID: 10 RVA: 0x00002280 File Offset: 0x00000480
		public ReadableStringCollection(IDictionary<string, string[]> store)
		{
			if (store == null)
			{
				throw new ArgumentNullException("store");
			}
			this.Store = store;
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000B RID: 11 RVA: 0x0000229D File Offset: 0x0000049D
		// (set) Token: 0x0600000C RID: 12 RVA: 0x000022A5 File Offset: 0x000004A5
		private IDictionary<string, string[]> Store { get; set; }

		/// <summary>
		/// Get the associated value from the collection.  Multiple values will be merged.
		/// Returns null if the key is not present.
		/// </summary>
		/// <param name="key"></param>
		/// <returns></returns>
		// Token: 0x17000003 RID: 3
		public string this[string key]
		{
			get
			{
				return this.Get(key);
			}
		}

		/// <summary>
		/// Get the associated value from the collection.  Multiple values will be merged.
		/// Returns null if the key is not present.
		/// </summary>
		/// <param name="key"></param>
		/// <returns></returns>
		// Token: 0x0600000E RID: 14 RVA: 0x000022B7 File Offset: 0x000004B7
		public string Get(string key)
		{
			return OwinHelpers.GetJoinedValue(this.Store, key);
		}

		/// <summary>
		/// Get the associated values from the collection in their original format.
		/// Returns null if the key is not present.
		/// </summary>
		/// <param name="key"></param>
		/// <returns></returns>
		// Token: 0x0600000F RID: 15 RVA: 0x000022C8 File Offset: 0x000004C8
		public IList<string> GetValues(string key)
		{
			string[] array;
			this.Store.TryGetValue(key, out array);
			return array;
		}

		/// <summary>
		///
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000010 RID: 16 RVA: 0x000022E5 File Offset: 0x000004E5
		public IEnumerator<KeyValuePair<string, string[]>> GetEnumerator()
		{
			return this.Store.GetEnumerator();
		}

		/// <summary>
		///
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000011 RID: 17 RVA: 0x000022F2 File Offset: 0x000004F2
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}
	}
}
