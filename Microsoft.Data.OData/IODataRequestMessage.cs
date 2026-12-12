using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Interface for synchronous OData request messages.
	/// </summary>
	// Token: 0x0200025F RID: 607
	public interface IODataRequestMessage
	{
		/// <summary>Gets an enumerable over all the headers for this message.</summary>
		/// <returns>An enumerable over all the headers for this message.</returns>
		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06001409 RID: 5129
		IEnumerable<KeyValuePair<string, string>> Headers { get; }

		/// <summary>Gets or sets the request URL for this request message.</summary>
		/// <returns>The request URL for this request message.</returns>
		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x0600140A RID: 5130
		// (set) Token: 0x0600140B RID: 5131
		Uri Url { get; set; }

		/// <summary>Gets or sets the HTTP method used for this request message.</summary>
		/// <returns>The HTTP method used for this request message.</returns>
		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x0600140C RID: 5132
		// (set) Token: 0x0600140D RID: 5133
		string Method { get; set; }

		/// <summary>Returns a value of an HTTP header.</summary>
		/// <returns>The value of the HTTP header, or null if no such header was present on the message.</returns>
		/// <param name="headerName">The name of the header to get.</param>
		// Token: 0x0600140E RID: 5134
		string GetHeader(string headerName);

		/// <summary>Sets the value of an HTTP header.</summary>
		/// <param name="headerName">The name of the header to set.</param>
		/// <param name="headerValue">The value of the HTTP header or 'null' if the header should be removed.</param>
		// Token: 0x0600140F RID: 5135
		void SetHeader(string headerName, string headerValue);

		/// <summary>Gets the stream backing for this message.</summary>
		/// <returns>The stream backing for this message.</returns>
		// Token: 0x06001410 RID: 5136
		Stream GetStream();
	}
}
