using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using Microsoft.Data.OData;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Collection for header name/value pairs which is known to be case insensitive.
	/// </summary>
	// Token: 0x02000085 RID: 133
	internal class HeaderCollection
	{
		/// <summary>
		/// Initializes a new instance of <see cref="T:System.Data.Services.Client.HeaderCollection" />.
		/// </summary>
		/// <param name="headers">The initial set of headers for the collection.</param>
		// Token: 0x06000490 RID: 1168 RVA: 0x000136F9 File Offset: 0x000118F9
		internal HeaderCollection(IEnumerable<KeyValuePair<string, string>> headers)
			: this()
		{
			this.SetHeaders(headers);
		}

		/// <summary>
		/// Initializes a new instance of <see cref="T:System.Data.Services.Client.HeaderCollection" />.
		/// </summary>
		/// <param name="responseMessage">The response message to pull the headers from.</param>
		// Token: 0x06000491 RID: 1169 RVA: 0x00013708 File Offset: 0x00011908
		internal HeaderCollection(IODataResponseMessage responseMessage)
			: this()
		{
			if (responseMessage != null)
			{
				this.SetHeaders(responseMessage.Headers);
			}
		}

		/// <summary>
		/// Initializes a new instance of <see cref="T:System.Data.Services.Client.HeaderCollection" />.
		/// </summary>
		/// <param name="headers">The initial set of headers for the collection.</param>
		// Token: 0x06000492 RID: 1170 RVA: 0x00013720 File Offset: 0x00011920
		internal HeaderCollection(WebHeaderCollection headers)
			: this()
		{
			foreach (string text in headers.AllKeys)
			{
				this.SetHeader(text, headers[text]);
			}
		}

		/// <summary>
		/// Initializes a new instance of <see cref="T:System.Data.Services.Client.HeaderCollection" /> which is empty.
		/// </summary>
		// Token: 0x06000493 RID: 1171 RVA: 0x0001375A File Offset: 0x0001195A
		internal HeaderCollection()
		{
			this.headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		}

		/// <summary>
		/// Gets the underlying dictionary the headers are stored in. Should only be used when absolutely necessary for maintaining public API.
		/// </summary>
		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x00013772 File Offset: 0x00011972
		internal IDictionary<string, string> UnderlyingDictionary
		{
			get
			{
				return this.headers;
			}
		}

		/// <summary>
		/// Gets the names of all the headers in the collection.
		/// </summary>
		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000495 RID: 1173 RVA: 0x0001377A File Offset: 0x0001197A
		internal IEnumerable<string> HeaderNames
		{
			get
			{
				return this.headers.Keys;
			}
		}

		/// <summary>
		/// Adds default system headers
		/// Currently it sets User-Agent header as default system header
		/// </summary>
		// Token: 0x06000496 RID: 1174 RVA: 0x00013787 File Offset: 0x00011987
		internal void SetDefaultHeaders()
		{
			this.SetUserAgent();
		}

		/// <summary>
		/// Tries to get the value of the header with the given name, if it is in the collection.
		/// </summary>
		/// <param name="headerName">The header name to look for.</param>
		/// <param name="headerValue">The header value, if it was in the collection.</param>
		/// <returns>Whether or not the header was in the collection.</returns>
		// Token: 0x06000497 RID: 1175 RVA: 0x0001378F File Offset: 0x0001198F
		internal bool TryGetHeader(string headerName, out string headerValue)
		{
			return this.headers.TryGetValue(headerName, out headerValue);
		}

		/// <summary>
		/// Gets the value of the header, or null if it is not in the collection.
		/// </summary>
		/// <param name="headerName">The header name to look for.</param>
		/// <returns>The header value or null.</returns>
		// Token: 0x06000498 RID: 1176 RVA: 0x000137A0 File Offset: 0x000119A0
		internal string GetHeader(string headerName)
		{
			string text;
			if (!this.TryGetHeader(headerName, out text))
			{
				return null;
			}
			return text;
		}

		/// <summary>
		/// Sets a header value. Will remove the header from the underlying dictionary if the new value is null.
		/// </summary>
		/// <param name="headerName">The header name to set.</param>
		/// <param name="headerValue">The new value of the header.</param>
		// Token: 0x06000499 RID: 1177 RVA: 0x000137BB File Offset: 0x000119BB
		internal void SetHeader(string headerName, string headerValue)
		{
			if (headerValue == null)
			{
				this.headers.Remove(headerName);
				return;
			}
			this.headers[headerName] = headerValue;
		}

		/// <summary>
		/// Sets multiple header values at once.
		/// </summary>
		/// <param name="headersToSet">The headers to set.</param>
		// Token: 0x0600049A RID: 1178 RVA: 0x000137DB File Offset: 0x000119DB
		internal void SetHeaders(IEnumerable<KeyValuePair<string, string>> headersToSet)
		{
			this.headers.SetRange<string, string>(headersToSet);
		}

		/// <summary>
		/// Gets an enumeration of the header values in the collection.
		/// </summary>
		/// <returns>An enumeration of the header values in the collection.</returns>
		// Token: 0x0600049B RID: 1179 RVA: 0x000137E9 File Offset: 0x000119E9
		internal IEnumerable<KeyValuePair<string, string>> AsEnumerable()
		{
			return this.headers.AsEnumerable<KeyValuePair<string, string>>();
		}

		/// <summary>
		/// Sets the request DataServiceVersion and MaxDataServiceVersion.
		/// </summary>
		/// <param name="requestVersion">DSV to set the request to.</param>
		/// <param name="maxProtocolVersion">Max protocol version, which MDSV will essentially be set to.</param>
		// Token: 0x0600049C RID: 1180 RVA: 0x000137F8 File Offset: 0x000119F8
		internal void SetRequestVersion(Version requestVersion, Version maxProtocolVersion)
		{
			if (requestVersion != null)
			{
				if (requestVersion > maxProtocolVersion)
				{
					string text = Strings.Context_RequestVersionIsBiggerThanProtocolVersion(requestVersion.ToString(), maxProtocolVersion.ToString());
					throw Error.InvalidOperation(text);
				}
				if (requestVersion.Major > 0)
				{
					Version dataServiceVersion = this.GetDataServiceVersion();
					if (dataServiceVersion == null || requestVersion > dataServiceVersion)
					{
						this.SetHeader("DataServiceVersion", requestVersion + ";NetFx");
					}
				}
			}
			this.SetHeader("MaxDataServiceVersion", maxProtocolVersion + ";NetFx");
		}

		/// <summary>
		/// Sets the header if it was previously unset.
		/// </summary>
		/// <param name="headerToSet">The header to set.</param>
		/// <param name="headerValue">The new header value.</param>
		// Token: 0x0600049D RID: 1181 RVA: 0x0001387E File Offset: 0x00011A7E
		internal void SetHeaderIfUnset(string headerToSet, string headerValue)
		{
			if (this.GetHeader(headerToSet) == null)
			{
				this.SetHeader(headerToSet, headerValue);
			}
		}

		/// <summary>
		/// Sets UserAgent header
		/// </summary>
		// Token: 0x0600049E RID: 1182 RVA: 0x00013891 File Offset: 0x00011A91
		internal void SetUserAgent()
		{
			this.SetHeader("User-Agent", "Microsoft ADO.NET Data Services");
		}

		/// <summary>
		/// Creates a copy of the current header collection which uses a different dictionary to store headers.
		/// </summary>
		/// <returns>A copy of the current headers.</returns>
		// Token: 0x0600049F RID: 1183 RVA: 0x000138A3 File Offset: 0x00011AA3
		internal HeaderCollection Copy()
		{
			return new HeaderCollection(this.headers);
		}

		/// <summary>
		/// Gets the DataServiceVersion as a Version object if it is encoded as a proper version string with an optional Util.VersionSuffix ending.
		/// </summary>
		/// <returns>The DataServiceVersion header as a Version object.</returns>
		// Token: 0x060004A0 RID: 1184 RVA: 0x000138B0 File Offset: 0x00011AB0
		private Version GetDataServiceVersion()
		{
			string text;
			if (!this.TryGetHeader("DataServiceVersion", out text))
			{
				return null;
			}
			if (text.EndsWith(";NetFx", StringComparison.OrdinalIgnoreCase))
			{
				text = text.Substring(0, text.IndexOf(";NetFx", StringComparison.Ordinal));
			}
			return Version.Parse(text);
		}

		/// <summary>
		/// Case-insensitive dictionary for storing the header name/value pairs.
		/// </summary>
		// Token: 0x040002EA RID: 746
		private readonly IDictionary<string, string> headers;
	}
}
