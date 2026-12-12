using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Owin
{
	/// <summary>
	/// Accessors for headers, query, forms, etc.
	/// </summary>
	// Token: 0x02000004 RID: 4
	public interface IReadableStringCollection : IEnumerable<KeyValuePair<string, string[]>>, IEnumerable
	{
		/// <summary>
		/// Get the associated value from the collection.  Multiple values will be merged.
		/// Returns null if the key is not present.
		/// </summary>
		/// <param name="key"></param>
		/// <returns></returns>
		// Token: 0x17000001 RID: 1
		string this[string key] { get; }

		/// <summary>
		/// Get the associated value from the collection.  Multiple values will be merged.
		/// Returns null if the key is not present.
		/// </summary>
		/// <param name="key"></param>
		/// <returns></returns>
		// Token: 0x06000008 RID: 8
		string Get(string key);

		/// <summary>
		/// Get the associated values from the collection in their original format.
		/// Returns null if the key is not present.
		/// </summary>
		/// <param name="key"></param>
		/// <returns></returns>
		// Token: 0x06000009 RID: 9
		IList<string> GetValues(string key);
	}
}
