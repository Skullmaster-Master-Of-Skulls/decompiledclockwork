using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Interface for synchronous OData response messages.
	/// </summary>
	// Token: 0x02000260 RID: 608
	public interface IODataResponseMessage
	{
		/// <summary>Gets an enumerable over all the headers for this message.</summary>
		/// <returns>An enumerable over all the headers for this message.</returns>
		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06001411 RID: 5137
		IEnumerable<KeyValuePair<string, string>> Headers { get; }

		/// <summary>Gets or sets the result status code of the response message.</summary>
		/// <returns>The result status code of the response message.</returns>
		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06001412 RID: 5138
		// (set) Token: 0x06001413 RID: 5139
		int StatusCode { get; set; }

		/// <summary>Returns a value of an HTTP header.</summary>
		/// <returns>The value of the HTTP header, or null if no such header was present on the message.</returns>
		/// <param name="headerName">The name of the header to get.</param>
		// Token: 0x06001414 RID: 5140
		string GetHeader(string headerName);

		/// <summary>Sets the value of an HTTP header.</summary>
		/// <param name="headerName">The name of the header to set.</param>
		/// <param name="headerValue">The value of the HTTP header or 'null' if the header should be removed.</param>
		// Token: 0x06001415 RID: 5141
		void SetHeader(string headerName, string headerValue);

		/// <summary>Gets the stream backing for this message.</summary>
		/// <returns>The stream backing for this message.</returns>
		// Token: 0x06001416 RID: 5142
		Stream GetStream();
	}
}
