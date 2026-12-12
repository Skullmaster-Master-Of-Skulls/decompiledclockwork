using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Owin
{
	/// <summary>
	/// A wrapper for the request Cookie header
	/// </summary>
	// Token: 0x0200002A RID: 42
	public class RequestCookieCollection : IEnumerable<KeyValuePair<string, string>>, IEnumerable
	{
		/// <summary>
		/// Create a new wrapper
		/// </summary>
		/// <param name="store"></param>
		// Token: 0x0600013F RID: 319 RVA: 0x000050B7 File Offset: 0x000032B7
		public RequestCookieCollection(IDictionary<string, string> store)
		{
			if (store == null)
			{
				throw new ArgumentNullException("store");
			}
			this.Store = store;
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000140 RID: 320 RVA: 0x000050D4 File Offset: 0x000032D4
		// (set) Token: 0x06000141 RID: 321 RVA: 0x000050DC File Offset: 0x000032DC
		private IDictionary<string, string> Store { get; set; }

		/// <summary>
		/// Returns null rather than throwing KeyNotFoundException
		/// </summary>
		/// <param name="key"></param>
		/// <returns></returns>
		// Token: 0x17000054 RID: 84
		public string this[string key]
		{
			get
			{
				string text;
				this.Store.TryGetValue(key, out text);
				return text;
			}
		}

		/// <summary>
		///
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000143 RID: 323 RVA: 0x00005105 File Offset: 0x00003305
		public IEnumerator<KeyValuePair<string, string>> GetEnumerator()
		{
			return this.Store.GetEnumerator();
		}

		/// <summary>
		///
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000144 RID: 324 RVA: 0x00005112 File Offset: 0x00003312
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}
	}
}
