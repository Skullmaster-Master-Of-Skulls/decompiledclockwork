using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Owin
{
	/// <summary>
	/// Represents a wrapper for owin.RequestHeaders and owin.ResponseHeaders.
	/// </summary>
	// Token: 0x02000008 RID: 8
	public interface IHeaderDictionary : IReadableStringCollection, IDictionary<string, string[]>, ICollection<KeyValuePair<string, string[]>>, IEnumerable<KeyValuePair<string, string[]>>, IEnumerable
	{
		/// <summary>
		/// Get or sets the associated value from the collection as a single string.
		/// </summary>
		/// <param name="key">The header name.</param>
		/// <returns>the associated value from the collection as a single string or null if the key is not present.</returns>
		// Token: 0x17000004 RID: 4
		string this[string key] { get; set; }

		/// <summary>
		/// Get the associated values from the collection separated into individual values.
		/// Quoted values will not be split, and the quotes will be removed.
		/// </summary>
		/// <param name="key">The header name.</param>
		/// <returns>the associated values from the collection separated into individual values, or null if the key is not present.</returns>
		// Token: 0x06000015 RID: 21
		IList<string> GetCommaSeparatedValues(string key);

		/// <summary>
		/// Add a new value. Appends to the header if already present
		/// </summary>
		/// <param name="key">The header name.</param>
		/// <param name="value">The header value.</param>
		// Token: 0x06000016 RID: 22
		void Append(string key, string value);

		/// <summary>
		/// Add new values. Each item remains a separate array entry.
		/// </summary>
		/// <param name="key">The header name.</param>
		/// <param name="values">The header values.</param>
		// Token: 0x06000017 RID: 23
		void AppendValues(string key, params string[] values);

		/// <summary>
		/// Quotes any values containing comas, and then coma joins all of the values with any existing values.
		/// </summary>
		/// <param name="key">The header name.</param>
		/// <param name="values">The header values.</param>
		// Token: 0x06000018 RID: 24
		void AppendCommaSeparatedValues(string key, params string[] values);

		/// <summary>
		/// Sets a specific header value.
		/// </summary>
		/// <param name="key">The header name.</param>
		/// <param name="value">The header value.</param>
		// Token: 0x06000019 RID: 25
		void Set(string key, string value);

		/// <summary>
		/// Sets the specified header values without modification.
		/// </summary>
		/// <param name="key">The header name.</param>
		/// <param name="values">The header values.</param>
		// Token: 0x0600001A RID: 26
		void SetValues(string key, params string[] values);

		/// <summary>
		/// Quotes any values containing comas, and then coma joins all of the values.
		/// </summary>
		/// <param name="key">The header name.</param>
		/// <param name="values">The header values.</param>
		// Token: 0x0600001B RID: 27
		void SetCommaSeparatedValues(string key, params string[] values);
	}
}
